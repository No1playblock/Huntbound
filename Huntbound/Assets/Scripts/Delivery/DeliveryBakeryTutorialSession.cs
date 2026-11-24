using System;
using System.Collections.Generic;
using UnityEngine;

public enum DeliveryBakeryTutorialStatus { Exploring, Failed, Completed, Closed }

public readonly struct DeliveryBakeryTutorialToken
{
    public readonly Guid RunId;
    public readonly long EntryId;
    public readonly string RoomId;
    public DeliveryBakeryTutorialToken(Guid runId, long entryId, string roomId)
    { RunId = runId; EntryId = entryId; RoomId = roomId; }
}

// Memory-only expedition. The view owns input/feedback; this class owns room identity and battle replacement.
public sealed class DeliveryBakeryTutorialSession
{
    private readonly DeliveryBakeryTutorialContent content;
    private readonly DeliveryBakeryTutorialDefinition definition;
    private readonly DeliveryEquipmentCombatLoadout equipment;
    private readonly DeliveryBakeryTraversalDefinition traversal;
    private readonly HashSet<string> cleared = new(StringComparer.Ordinal);
    private readonly Dictionary<string, DeliveryBattleResult> clearResults = new(StringComparer.Ordinal);
    private readonly HashSet<Guid> doorRequests = new();
    private string arrivalDoorLatch, arrivalSide;
    private Vector2 arrivalPosition;
    private long entryId;
    private DeliveryRun finishedPresentation;
    public DeliveryRun Run { get; private set; }
    public Guid RunId { get; private set; }
    public string CurrentRoomId { get; private set; }
    public DeliveryBakeryTutorialStatus Status { get; private set; }
    public DeliveryBakeryTutorialToken CurrentToken => new(RunId, entryId, CurrentRoomId);
    public DeliveryBattleResult LastBattleResult { get; private set; }
    public int MaxHealth { get; }
    public int BasicHpBonus { get; }
    public int Health => Run.Health;
    public bool CanUseRoomActions => Status == DeliveryBakeryTutorialStatus.Exploring && Run.State == DeliveryState.Battle;
    public bool EncounterActive => CanUseRoomActions && !cleared.Contains(CurrentRoomId);
    public bool CompletionEligible => Status == DeliveryBakeryTutorialStatus.Exploring && cleared.Contains(definition.bossRoomId) && Health > 0;
    public bool TraversalEnabled => traversal != null;
    private readonly Dictionary<string, DeliveryWalkFootprint> footprints = new();
    internal int EnemyCountForRoom(string roomId) => definition.Room(roomId).encounter.enemies.Length;
    internal DeliveryWalkFootprint RoomFootprint(string roomId)
    {
        if (traversal == null) return null;
        if (!footprints.TryGetValue(roomId, out var footprint))
        {
            footprint = DeliveryWalkFootprint.Load(traversal.Room(roomId).walkFootprint)
                ?.ForDoors(Array.ConvertAll(RoomDoorsFor(roomId), door => door.exit), definition.doorWidth);
            footprints.Add(roomId, footprint);
        }
        return footprint;
    }
    public string CurrentFootprintResource => traversal?.Room(CurrentRoomId).walkFootprint;
    public int ClearedRoomCount => cleared.Count;
    public float DoorWidth => definition.doorWidth;

    public DeliveryBakeryTutorialSession(DeliveryBakeryTutorialContent source, int basicHpBonus = 0)
        : this(source, basicHpBonus, DeliveryEquipmentCombatLoadout.Empty) { }
    public DeliveryBakeryTutorialSession(DeliveryBakeryTutorialContent source, int basicHpBonus, DeliveryEquipmentCombatLoadout equipment)
        : this(source, basicHpBonus, equipment, null) { }
    public DeliveryBakeryTutorialSession(DeliveryBakeryTutorialContent source, int basicHpBonus, DeliveryEquipmentCombatLoadout equipment,
        DeliveryBakeryTraversalDefinition traversal)
    {
        if (basicHpBonus < 0) throw new ArgumentOutOfRangeException(nameof(basicHpBonus));
        BasicHpBonus = basicHpBonus;
        this.equipment = equipment ?? DeliveryEquipmentCombatLoadout.Empty;
        content = source ?? throw new ArgumentNullException(nameof(source));
        definition = content.Definition;
        if (traversal != null)
        {
            this.traversal = JsonUtility.FromJson<DeliveryBakeryTraversalDefinition>(JsonUtility.ToJson(traversal));
            this.traversal.Validate(definition);
        }
        // DeliveryRun.AddEnemy uses one room config for immutable MaxHealth. Do not silently misconfigure mixed profiles.
        foreach (var room in definition.rooms)
            foreach (var enemy in room.encounter.enemies)
                if (enemy.profileId != room.encounter.enemies[0].profileId)
                    throw new ArgumentException("Bakery session requires one shared profile per room; mixed per-enemy stats need a new Run API.");
        var first = definition.Room(definition.startRoomId).encounter.enemies[0];
        MaxHealth = CombatConfig(definition.startRoomId, first.id).health;
        RestartNewRun();
    }

    public bool IsCleared(string roomId) { definition.Room(roomId); return cleared.Contains(roomId); }
    public DeliveryBakeryTutorialRoom CurrentRoom => content.Room(CurrentRoomId);
    public DeliveryRegionDoor NextDoor => content.NextDoor(CurrentRoomId);
    public DeliveryBakeryTraversalDoorView[] RoomDoors
        => RoomDoorsFor(CurrentRoomId);
    private DeliveryBakeryTraversalDoorView[] RoomDoorsFor(string roomId)
    {
        if (traversal == null) return Array.Empty<DeliveryBakeryTraversalDoorView>();
        var result = new List<DeliveryBakeryTraversalDoorView>();
        foreach (var door in traversal.doors)
            if (door.a == roomId || door.b == roomId)
                result.Add(new DeliveryBakeryTraversalDoorView(door, door.b == roomId));
        return result.ToArray();
    }
    public DeliveryBakeryTraversalDoorView[] AvailableDoors
    {
        get
        {
            var result = new List<DeliveryBakeryTraversalDoorView>();
            foreach (var door in RoomDoors) if (IsDoorOpen(door.id)) result.Add(door);
            return result.ToArray();
        }
    }
    public string DoorLabel(DeliveryBakeryTraversalDoorView door)
    {
        if (traversal == null || door == null) return "";
        string arrow = door.side == "E" ? "→" : door.side == "W" ? "←" : door.side == "N" ? "↑" : "↓";
        return string.Format(door.reverse ? traversal.returnLabel : traversal.forwardLabel, arrow);
    }
    public DeliveryBakeryTraversalDoorView DoorAtPlayer()
    {
        foreach (var door in AvailableDoors) if (AtTrigger(Run.PlayerPosition, door.exit, door.side)) return door;
        return null;
    }
    public int? RuntimeEnemyId(string contentEnemyId)
    {
        if (Run.NavigationOnly) return null;
        var enemies = definition.Room(CurrentRoomId).encounter.enemies;
        int index = Array.FindIndex(enemies, enemy => enemy.id == contentEnemyId);
        return index >= 0 && index < Run.Enemies.Count ? Run.Enemies[index].Id : null;
    }

    public void RestartNewRun()
    {
        if (Status == DeliveryBakeryTutorialStatus.Closed) throw new InvalidOperationException("Closed bakery session cannot restart.");
        var first = CreateBattle(definition.startRoomId, MaxHealth, null);
        Run?.Close();
        ClearFinishedPresentation();
        RunId = Guid.NewGuid(); entryId = 1;
        CurrentRoomId = definition.startRoomId;
        Status = DeliveryBakeryTutorialStatus.Exploring;
        cleared.Clear(); clearResults.Clear(); doorRequests.Clear(); LastBattleResult = null; arrivalDoorLatch = null;
        Run = first;
    }

    public bool Command(DeliveryBakeryTutorialToken token, DeliveryAction action, long inputId, double at, Vector2 direction)
    {
        SyncTerminal();
        if (!Accept(token) || !CanUseRoomActions || inputId <= 0 || !Finite(direction) || !double.IsFinite(at)) return false;
        bool accepted = Run.Command(action, inputId, at, direction);
        SyncTerminal();
        return accepted;
    }
    // True means the batch was dispatched; individual acceptance/order remains DeliveryRun's contract.
    public bool CommandBatch(DeliveryBakeryTutorialToken token, IReadOnlyList<DeliveryInput> inputs)
    {
        SyncTerminal();
        if (!Accept(token) || !CanUseRoomActions || inputs == null) return false;
        foreach (var input in inputs)
            if (input.id <= 0 || !Finite(input.direction) || !double.IsFinite(input.at)) return false;
        Run.CommandBatch(inputs);
        SyncTerminal();
        return true;
    }
    public bool ReleaseSpecial(DeliveryBakeryTutorialToken token)
    {
        if (!Accept(token)) return false;
        Run.ReleaseSpecial(); return true;
    }
    public bool Step(DeliveryBakeryTutorialToken token, double delta, Vector2 movement)
    {
        if (!double.IsFinite(delta) || delta < 0 || !Finite(movement)) throw new ArgumentOutOfRangeException(nameof(delta));
        SyncTerminal();
        if (!Accept(token)) return false;
        Run.Tick(delta, movement);
        RefreshArrivalLatch();
        SyncTerminal();
        return true;
    }

    public bool IsDoorOpen(string doorId)
    {
        SyncTerminal();
        if (traversal != null)
        {
            RefreshArrivalLatch();
            var edge = Array.Find(RoomDoors, value => value.id == doorId);
            var original = Array.Find(definition.doors, value => value.id == doorId);
            return Status == DeliveryBakeryTutorialStatus.Exploring && Run.NavigationOnly && edge != null && original != null &&
                arrivalDoorLatch != doorId && cleared.Contains(CurrentRoomId) && cleared.Contains(original.requiresClear);
        }
        var door = content.NextDoor(CurrentRoomId);
        return Status == DeliveryBakeryTutorialStatus.Exploring && Run.NavigationOnly && door != null && door.id == doorId &&
            cleared.Contains(CurrentRoomId) && cleared.Contains(door.requiresClear);
    }
    public bool AtNextDoor()
    {
        if (traversal != null) return DoorAtPlayer() != null;
        var door = content.NextDoor(CurrentRoomId);
        if (door == null) return false;
        var direction = DeliveryRegionDefinition.Direction(door.sideA);
        var center = new Vector2(direction.x * definition.arena.x, direction.y * definition.arena.y);
        var offset = Run.PlayerPosition - center;
        return direction.x != 0
            ? Math.Abs(offset.y) <= definition.doorWidth * .5f && Math.Abs(offset.x) <= definition.triggerDepth * .5f
            : Math.Abs(offset.x) <= definition.doorWidth * .5f && Math.Abs(offset.y) <= definition.triggerDepth * .5f;
    }
    public bool TryEnterDoor(DeliveryBakeryTutorialToken token, string doorId, Guid requestId)
    {
        SyncTerminal();
        if (!Accept(token) || requestId == Guid.Empty || doorRequests.Contains(requestId) || !IsDoorOpen(doorId) || !AtNextDoor()) return false;
        if (traversal != null)
        {
            var edge = DoorAtPlayer();
            if (edge == null || edge.id != doorId) return false;
            var targetRun = CreateBattle(edge.to, Run.Health, Run.StoredAttack, edge.arrival,
                DeliveryRegionDefinition.Direction(edge.side), cleared.Contains(edge.to));
            Run.Close(); Run = targetRun;
            ClearFinishedPresentation(); doorRequests.Add(requestId);
            CurrentRoomId = edge.to; entryId++; LastBattleResult = null;
            arrivalDoorLatch = doorId; arrivalPosition = edge.arrival;
            arrivalSide = edge.side == "E" ? "W" : edge.side == "W" ? "E" : edge.side == "N" ? "S" : "N";
            return true;
        }
        var door = content.NextDoor(CurrentRoomId);
        // Restore/copy carry before closing the old navigation run. A failed construction does not consume the request.
        var next = CreateBattle(door.b, Run.Health, Run.StoredAttack);
        Run.Close(); Run = next;
        ClearFinishedPresentation();
        doorRequests.Add(requestId);
        CurrentRoomId = door.b; entryId++;
        LastBattleResult = null;
        return true;
    }
    public bool TryComplete(DeliveryBakeryTutorialToken token)
    {
        SyncTerminal();
        if (!Accept(token) || !CompletionEligible) return false;
        Status = DeliveryBakeryTutorialStatus.Completed;
        Run.Close(); LastBattleResult = null;
        ClearFinishedPresentation();
        return true;
    }
    public void Close()
    {
        if (Status == DeliveryBakeryTutorialStatus.Closed) return;
        Status = DeliveryBakeryTutorialStatus.Closed;
        Run.Close(); LastBattleResult = null;
        ClearFinishedPresentation();
    }

    private DeliveryRun CreateBattle(string roomId, int health, DeliveryStoredAttack stored, Vector2? position = null,
        Vector2? forward = null, bool navigationOnly = false)
    {
        var room = definition.Room(roomId);
        var enemies = room.encounter.enemies;
        var config = CombatConfig(roomId, enemies[0].id);
        if (position.HasValue) config.playerSpawn = position.Value;
        if (forward.HasValue) config.initialForward = forward.Value;
        var run = new DeliveryRun(config, navigationOnly);
        if (!run.TryRestoreEntry(health, stored)) throw new InvalidOperationException("Cannot restore bakery battle entry.");
        if (navigationOnly) return run;
        for (int i = 1; i < enemies.Length; i++) run.AddEnemy(enemies[i].position);
        for (int i = 0; i < enemies.Length; i++) run.Enemies[i].NextEvent = enemies[i].initialDelaySeconds;
        return run;
    }
    private void SyncTerminal()
    {
        if (Status != DeliveryBakeryTutorialStatus.Exploring) return;
        if (Run.State == DeliveryState.Failed) { Status = DeliveryBakeryTutorialStatus.Failed; return; }
        if (Run.State == DeliveryState.Closed || Run.State == DeliveryState.Delivered) { Status = DeliveryBakeryTutorialStatus.Closed; return; }
        if (Run.NavigationOnly || Run.State != DeliveryState.Won) return;
        var result = Run.Result;
        if (result == null || result.State != DeliveryState.Won || result.Health <= 0)
            throw new InvalidOperationException("Bakery clear requires the Run's real winning result.");
        var config = CombatConfig(CurrentRoomId, definition.Room(CurrentRoomId).encounter.enemies[0].id);
        config.playerSpawn = Run.PlayerPosition; config.initialForward = Run.Forward;
        var navigation = new DeliveryRun(config, true);
        if (!navigation.TryRestoreEntry(result.Health, result.StoredAttack)) throw new InvalidOperationException("Cannot restore bakery clear navigation.");
        cleared.Add(CurrentRoomId); clearResults[CurrentRoomId] = result; LastBattleResult = result;
        ClearFinishedPresentation();
        finishedPresentation = Run; Run = navigation;
    }
    private bool Accept(DeliveryBakeryTutorialToken token) => Status == DeliveryBakeryTutorialStatus.Exploring &&
        token.RunId == RunId && token.EntryId == entryId && token.RoomId == CurrentRoomId;
    private static bool Finite(Vector2 value) => float.IsFinite(value.x) && float.IsFinite(value.y);
    private DeliveryConfig CombatConfig(string roomId, string enemyId)
    {
        var config = content.CreateEnemyConfig(roomId, enemyId);
        config.attackDamage = checked(config.attackDamage + BasicHpBonus);
        equipment.Apply(config);
        if (traversal != null) config.walkFootprint = RoomFootprint(roomId);
        return config;
    }
    private bool AtTrigger(Vector2 position, Vector2 center, string side)
    {
        var offset = position - center;
        return side == "E" || side == "W"
            ? Math.Abs(offset.x) <= definition.triggerDepth * .5f && Math.Abs(offset.y) <= definition.doorWidth * .5f
            : Math.Abs(offset.y) <= definition.triggerDepth * .5f && Math.Abs(offset.x) <= definition.doorWidth * .5f;
    }
    private void RefreshArrivalLatch()
    {
        if (arrivalDoorLatch != null && !AtTrigger(Run.PlayerPosition, arrivalPosition, arrivalSide)) arrivalDoorLatch = null;
    }
    private void ClearFinishedPresentation() { finishedPresentation?.Close(); finishedPresentation = null; }
}
