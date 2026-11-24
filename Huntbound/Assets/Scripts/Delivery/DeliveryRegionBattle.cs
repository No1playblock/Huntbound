using System;
using System.Collections.Generic;
using UnityEngine;

// Rule adapter only. The caller owns visuals and supplies validated encounter spawn positions.
public sealed class DeliveryRegionBattle
{
    private readonly DeliveryRegionRun region;
    private readonly DeliveryRegionDefinition definition;
    private readonly DeliveryConfig template;
    private readonly DeliverySupervisorConfig supervisor;
    private readonly HashSet<DeliveryRegionToken> started = new();
    private DeliveryRegionToken bound;
    private bool terminalApplied;
    public DeliveryRun Battle { get; private set; }
    public DeliveryRegionToken Token => bound;

    public DeliveryRegionBattle(DeliveryRegionDefinition definition, DeliveryRegionRun region, DeliveryConfig combatConfig, DeliverySupervisorConfig supervisor = null)
    {
        this.region = region ?? throw new ArgumentNullException(nameof(region));
        this.definition = DeliveryRegionDefinition.Parse(JsonUtility.ToJson(definition ?? throw new ArgumentNullException(nameof(definition))));
        template = DeliveryConfig.Parse(JsonUtility.ToJson(combatConfig ?? throw new ArgumentNullException(nameof(combatConfig))));
        this.supervisor = supervisor == null ? null : JsonUtility.FromJson<DeliverySupervisorConfig>(JsonUtility.ToJson(supervisor));
        this.supervisor?.ApplyTo(template);
    }

    public bool TryStartEncounter(DeliveryRegionEntry entry, IReadOnlyList<Vector2> spawns)
    {
        if (entry == null || !entry.RequiresEncounter || !Same(entry.Token, region.CurrentToken) ||
            region.Status != DeliveryRegionStatus.Exploring || !region.EncounterActive || region.TransitionPending ||
            started.Contains(entry.Token) || spawns == null || spawns.Count != entry.EnemyCount || spawns.Count == 0) return false;
        var room = definition.Room(entry.Token.RoomId);
        if (room.enemyCount != entry.EnemyCount || room.encounterId != entry.EncounterId || !room.HasEncounter) return false;
        foreach (Vector2 point in spawns)
            if (!float.IsFinite(point.x) || !float.IsFinite(point.y) || Math.Abs(point.x) >= definition.arena.x || Math.Abs(point.y) >= definition.arena.y) return false;

        var config = room.kind == "boss" && supervisor != null ? supervisor.ApplyTo(template) : DeliveryConfig.Parse(JsonUtility.ToJson(template));
        config.health = region.MaxHealth;
        config.arena = definition.arena;
        config.playerSpawn = entry.Position;
        config.initialForward = entry.Facing;
        config.enemySpawn = spawns[0];
        if (room.kind == "boss") { config.enemyHealth = room.bossHealth; config.enemyGuard = room.bossGuard; }
        var next = new DeliveryRun(config);
        if (!next.TryRestoreEntry(region.Health, region.StoredAttack)) return false;
        for (int i = 1; i < spawns.Count; i++) next.AddEnemy(spawns[i]);
        Detach();
        Battle = next; bound = entry.Token; terminalApplied = false;
        started.Add(bound);
        Battle.Finished += ApplyTerminal;
        return true;
    }

    public bool TryCommand(DeliveryRegionToken token, DeliveryAction action, long inputId, double at, Vector2 direction)
    {
        if (!Owns(token) || !region.EncounterActive || Battle.State != DeliveryState.Battle) return false;
        bool accepted = Battle.Command(action, inputId, at, direction);
        if (Battle.State == DeliveryState.Battle) TrySync(token);
        return accepted;
    }

    public bool TryTick(DeliveryRegionToken token, double delta, Vector2 direction)
    {
        if (!Owns(token) || !region.EncounterActive || Battle.State != DeliveryState.Battle) return false;
        Battle.Tick(delta, direction);
        if (Battle.State == DeliveryState.Battle) TrySync(token);
        return true;
    }

    public bool TryCommandBatch(DeliveryRegionToken token, IReadOnlyList<DeliveryInput> inputs)
    {
        if (!Owns(token) || !region.EncounterActive || Battle.State != DeliveryState.Battle || inputs == null || inputs.Count == 0) return false;
        Battle.CommandBatch(inputs);
        if (Battle.State == DeliveryState.Battle) TrySync(token);
        return true;
    }

    public bool TrySync(DeliveryRegionToken token)
    {
        if (!Owns(token) || terminalApplied || !region.EncounterActive) return false;
        if (Battle.Result != null) return ApplyResult(Battle.Result);
        return region.TryUpdateCombat(bound, Battle.Health, Battle.StoredAttack);
    }

    public bool TrySuspendForDoor(DeliveryRegionEntry entry)
    {
        if (Battle == null || entry == null || !region.TransitionPending || !Same(bound, region.CurrentToken) ||
            entry.Token.RunId != bound.RunId || entry.Token.EntryId != bound.EntryId + 1 ||
            !terminalApplied || Battle.State != DeliveryState.Won) return false;
        Detach();
        return true;
    }

    public void RestartNewRun()
    {
        Detach(); started.Clear(); region.RestartNewRun();
    }
    public void Close() { Detach(); region.Close(); }

    private bool Owns(DeliveryRegionToken token) => Battle != null && Same(bound, token) && Same(token, region.CurrentToken) &&
        region.Status == DeliveryRegionStatus.Exploring && !region.TransitionPending;
    private static bool Same(DeliveryRegionToken a, DeliveryRegionToken b) => a.RunId == b.RunId && a.EntryId == b.EntryId && a.RoomId == b.RoomId;
    private void ApplyTerminal(DeliveryBattleResult result) { ApplyResult(result); }
    private bool ApplyResult(DeliveryBattleResult result)
    {
        if (!Owns(bound) || terminalApplied || !region.EncounterActive || result == null ||
            !ReferenceEquals(result, Battle.Result)) return false;
        if (result.State != DeliveryState.Won && result.State != DeliveryState.Failed) return false;
        if (result.State == DeliveryState.Won && (result.Health <= 0 || Battle.Enemies.Exists(enemy => enemy.Health > 0))) return false;
        if (!region.TryUpdateCombat(bound, result.Health, result.StoredAttack)) return false;
        bool accepted = result.State == DeliveryState.Failed || region.TryCompleteEncounter(bound, 0);
        if (accepted) terminalApplied = true;
        return accepted;
    }
    private void Detach()
    {
        if (Battle == null) return;
        Battle.Finished -= ApplyTerminal;
        Battle.Close();
        Battle = null;
        bound = default;
        terminalApplied = false;
    }
}
