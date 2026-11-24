using System;
using System.Collections.Generic;
using UnityEngine;

public enum DeliveryRegionStatus { Exploring, Failed, Completed, Closed }

public enum DeliverySupplyState { Unavailable, Ready, TooFar, Full, Used, NoRecovery }

public readonly struct DeliverySupplyPreview
{
    public readonly int Before, MaxHealth, Nominal, Healed;
    public readonly DeliverySupplyState State;
    public int After => Before + Healed;
    internal DeliverySupplyPreview(int before, int maxHealth, int nominal, int healed, DeliverySupplyState state)
    { Before = before; MaxHealth = maxHealth; Nominal = nominal; Healed = healed; State = state; }
    public DeliverySupplyPreview WithState(DeliverySupplyState state) => new(Before, MaxHealth, Nominal, Healed, state);
}

public readonly struct DeliveryRegionToken
{
    public readonly Guid RunId;
    public readonly long EntryId;
    public readonly string RoomId;
    public DeliveryRegionToken(Guid runId, long entryId, string roomId)
    { RunId = runId; EntryId = entryId; RoomId = roomId; }
}

public sealed class DeliveryRegionEntry
{
    public DeliveryRegionToken Token { get; }
    public string DoorId { get; }
    public Vector2 Position { get; }
    public Vector2 Facing { get; }
    public bool RequiresEncounter { get; }
    public int EnemyCount { get; }
    public string EncounterId { get; }
    internal DeliveryRegionEntry(DeliveryRegionToken token, string doorId, Vector2 position, Vector2 facing, DeliveryRegionRoom room, bool spawn)
    { Token = token; DoorId = doorId; Position = position; Facing = facing; RequiresEncounter = spawn; EnemyCount = spawn ? room.enemyCount : 0; EncounterId = spawn ? room.encounterId : null; }
}

public readonly struct DeliveryRegionRoomState
{
    public readonly bool Visited, Cleared, Discovered, SupplyUsed;
    public readonly int EncounterStarts;
    internal DeliveryRegionRoomState(bool visited, bool cleared, bool discovered, bool supplyUsed, int starts)
    { Visited = visited; Cleared = cleared; Discovered = discovered; SupplyUsed = supplyUsed; EncounterStarts = starts; }
}

public readonly struct DeliveryRegionMapRoom
{
    public readonly string Id, Kind;
    public readonly int X, Y;
    public readonly bool Current, Visited, Cleared, SupplyUsed;
    internal DeliveryRegionMapRoom(DeliveryRegionRoom room, bool current, DeliveryRegionRoomState state)
    { Id = room.id; Kind = room.kind; X = room.x; Y = room.y; Current = current; Visited = state.Visited; Cleared = state.Cleared; SupplyUsed = state.SupplyUsed; }
}

public readonly struct DeliveryRegionMapDoor
{
    public readonly string Id, A, B;
    public readonly bool Open;
    internal DeliveryRegionMapDoor(DeliveryRegionDoor door, bool open) { Id = door.id; A = door.a; B = door.b; Open = open; }
}

public sealed class DeliveryRegionMapSnapshot
{
    public IReadOnlyList<DeliveryRegionMapRoom> Rooms { get; }
    public IReadOnlyList<DeliveryRegionMapDoor> Doors { get; }
    internal DeliveryRegionMapSnapshot(List<DeliveryRegionMapRoom> rooms, List<DeliveryRegionMapDoor> doors)
    { Rooms = rooms.AsReadOnly(); Doors = doors.AsReadOnly(); }
}

public sealed class DeliveryRegionRun
{
    private readonly DeliveryRegionDefinition data;
    private readonly HashSet<string> visited = new(), cleared = new(), discovered = new(), supplies = new();
    private readonly Dictionary<string, int> encounterStarts = new();
    private readonly HashSet<Guid> requests = new();
    private DeliveryRegionEntry pending;
    private DeliveryStoredAttack stored;
    private long entryId;
    private bool doorLatch;
    public Guid RunId { get; private set; }
    public string CurrentRoomId { get; private set; }
    public DeliveryRegionToken CurrentToken => new(RunId, entryId, CurrentRoomId);
    public int MaxHealth { get; }
    public int Health { get; private set; }
    public DeliveryRegionStatus Status { get; private set; }
    public bool EncounterActive { get; private set; }
    public bool TransitionPending => pending != null;
    public bool CompletionEligible => Status == DeliveryRegionStatus.Exploring && cleared.Contains(data.bossRoomId);
    public Vector2 ArrivalPosition { get; private set; }
    public Vector2 ArrivalFacing { get; private set; }
    // Defensive copy: callers cannot mutate the carry state through its mutable data DTO.
    public DeliveryStoredAttack StoredAttack => CopyStored(stored);

    public DeliveryRegionRun(DeliveryRegionDefinition definition, int maxHealth)
    {
        if (definition == null || maxHealth <= 0) throw new ArgumentException("Region requires a definition and positive maximum HP.");
        data = DeliveryRegionDefinition.Parse(JsonUtility.ToJson(definition));
        MaxHealth = maxHealth;
        RestartNewRun();
    }

    public void RestartNewRun()
    {
        RunId = Guid.NewGuid(); entryId = 1;
        Status = DeliveryRegionStatus.Exploring; Health = MaxHealth; stored = null;
        visited.Clear(); cleared.Clear(); discovered.Clear(); supplies.Clear(); encounterStarts.Clear(); requests.Clear();
        pending = null; doorLatch = false; EncounterActive = false;
        CurrentRoomId = data.startRoomId;
        ArrivalPosition = data.startPosition; ArrivalFacing = data.startFacing.normalized;
        visited.Add(CurrentRoomId); Discover();
    }

    public DeliveryRegionRoomState RoomState(string roomId)
    {
        data.Room(roomId);
        return new DeliveryRegionRoomState(visited.Contains(roomId), cleared.Contains(roomId), discovered.Contains(roomId),
            supplies.Contains(roomId), encounterStarts.TryGetValue(roomId, out int count) ? count : 0);
    }

    public bool IsDoorOpen(string doorId)
    {
        var door = data.Door(doorId);
        if (data.IsLinear && door.a != CurrentRoomId) return false;
        if (Status != DeliveryRegionStatus.Exploring || !GateOpen(door)) return false;
        foreach (string room in new[] { door.a, door.b })
            if (visited.Contains(room) && data.Room(room).HasEncounter && !cleared.Contains(room)) return false;
        return true;
    }

    public bool TryBeginDoor(DeliveryRegionToken source, string doorId, Vector2 playerPosition, Guid requestId, out DeliveryRegionEntry entry)
    {
        entry = null;
        if (!Accept(source) || pending != null || EncounterActive || doorLatch || requestId == Guid.Empty || requests.Contains(requestId)) return false;
        var door = Array.Find(data.doors, value => value.id == doorId);
        string destination = door?.Other(CurrentRoomId);
        if (destination == null || !IsDoorOpen(doorId) || !data.AtDoor(playerPosition, door.Side(CurrentRoomId))) return false;
        var room = data.Room(destination);
        bool spawn = room.HasEncounter && !cleared.Contains(destination);
        entry = new DeliveryRegionEntry(new DeliveryRegionToken(RunId, entryId + 1, destination), door.id,
            door.Anchor(destination), -(Vector2)DeliveryRegionDefinition.Direction(door.Side(destination)), room, spawn);
        requests.Add(requestId);
        pending = entry;
        return true;
    }

    public bool TryCommitDoor(DeliveryRegionEntry entry)
    {
        if (Status != DeliveryRegionStatus.Exploring || pending == null || !ReferenceEquals(entry, pending) || entry.Token.RunId != RunId) return false;
        pending = null;
        entryId = entry.Token.EntryId; CurrentRoomId = entry.Token.RoomId;
        ArrivalPosition = entry.Position; ArrivalFacing = entry.Facing;
        visited.Add(CurrentRoomId); doorLatch = true;
        EncounterActive = entry.RequiresEncounter;
        if (EncounterActive) encounterStarts[CurrentRoomId] = 1;
        Discover();
        return true;
    }

    public bool TryCancelDoor(DeliveryRegionEntry entry)
    {
        if (pending == null || !ReferenceEquals(entry, pending)) return false;
        pending = null;
        return true;
    }

    public bool ReleaseDoorLatch(DeliveryRegionToken token, Vector2 playerPosition)
    {
        if (!Accept(token) || pending != null || !float.IsFinite(playerPosition.x) || !float.IsFinite(playerPosition.y) ||
            Math.Abs(playerPosition.x) >= data.arena.x || Math.Abs(playerPosition.y) >= data.arena.y) return false;
        foreach (var door in data.doors)
            if (door.Other(CurrentRoomId) != null && data.AtDoor(playerPosition, door.Side(CurrentRoomId))) return false;
        doorLatch = false;
        return true;
    }

    public bool TryUpdateCombat(DeliveryRegionToken token, int health, DeliveryStoredAttack envelope)
    {
        if (!Accept(token) || pending != null || !EncounterActive || health < 0 || health > MaxHealth) return false;
        // Region owns carry data, not the battle's mutable instance or input queues.
        var copy = CopyStored(envelope);
        Health = health; stored = copy;
        if (health == 0)
        {
            Status = DeliveryRegionStatus.Failed; stored = null; EncounterActive = false; pending = null;
        }
        return true;
    }

    public bool TryCompleteEncounter(DeliveryRegionToken token, int remainingEnemies)
    {
        if (!Accept(token) || pending != null || !EncounterActive || remainingEnemies != 0) return false;
        EncounterActive = false; cleared.Add(CurrentRoomId); Discover();
        return true;
    }

    public DeliverySupplyPreview PreviewSupply(DeliveryRegionToken token)
    {
        int nominal = (int)decimal.Floor(MaxHealth * (decimal)data.supplyFraction);
        var state = !Accept(token) || pending != null || data.Room(CurrentRoomId).kind != "supply" ? DeliverySupplyState.Unavailable :
            supplies.Contains(CurrentRoomId) ? DeliverySupplyState.Used : Health >= MaxHealth ? DeliverySupplyState.Full :
            nominal <= 0 ? DeliverySupplyState.NoRecovery : DeliverySupplyState.Ready;
        int healed = state == DeliverySupplyState.Ready ? Math.Min(MaxHealth - Health, nominal) : 0;
        return new DeliverySupplyPreview(Health, MaxHealth, nominal, healed, state);
    }

    public bool TryUseSupply(DeliveryRegionToken token, Guid requestId, out int healed)
    {
        healed = 0;
        if (requestId == Guid.Empty || requests.Contains(requestId)) return false;
        var preview = PreviewSupply(token);
        if (preview.State != DeliverySupplyState.Ready) return false;
        healed = preview.Healed;
        requests.Add(requestId); supplies.Add(CurrentRoomId); Health += healed;
        return true;
    }

    public bool TryCompleteRegion(DeliveryRegionToken token)
    {
        if (!Accept(token) || pending != null || !CompletionEligible) return false;
        Status = DeliveryRegionStatus.Completed; stored = null;
        return true; // Eligibility only: no currencies, inventory or persistent receipt is written here.
    }
    public void Close() { Status = DeliveryRegionStatus.Closed; stored = null; pending = null; EncounterActive = false; }

    public DeliveryRegionMapSnapshot MapSnapshot()
    {
        var rooms = new List<DeliveryRegionMapRoom>();
        var doors = new List<DeliveryRegionMapDoor>();
        foreach (var room in data.rooms)
            if (discovered.Contains(room.id)) rooms.Add(new DeliveryRegionMapRoom(room, CurrentRoomId == room.id, RoomState(room.id)));
        foreach (var door in data.doors)
            if (discovered.Contains(door.a) && discovered.Contains(door.b) && GateOpen(door))
                doors.Add(new DeliveryRegionMapDoor(door, IsDoorOpen(door.id)));
        return new DeliveryRegionMapSnapshot(rooms, doors);
    }
    private bool GateOpen(DeliveryRegionDoor door) => string.IsNullOrEmpty(door.requiresClear) || cleared.Contains(door.requiresClear);
    private bool Accept(DeliveryRegionToken token) => Status == DeliveryRegionStatus.Exploring && Health > 0 &&
        token.RunId == RunId && token.EntryId == entryId && token.RoomId == CurrentRoomId;
    private void Discover()
    {
        discovered.Add(CurrentRoomId);
        foreach (var door in data.doors)
        {
            bool touches = visited.Contains(door.a) || visited.Contains(door.b);
            if (!touches || !GateOpen(door)) continue;
            discovered.Add(door.a); discovered.Add(door.b);
        }
    }
    private static DeliveryStoredAttack CopyStored(DeliveryStoredAttack source)
    {
        if (source == null) return null;
        var resend = source.Resend;
        if (resend == null || resend.kind != "dash" || string.IsNullOrWhiteSpace(resend.id) ||
            !float.IsFinite(resend.duration) || resend.duration <= 0 || !float.IsFinite(resend.distance) || resend.distance <= 0 ||
            !float.IsFinite(resend.width) || resend.width <= 0 || resend.damage <= 0 || resend.guardDamage < 0)
            throw new ArgumentException("Invalid region stored dash contract.");
        var attack = new DeliveryAttackInstance(source.SourceInstanceId, 0, 0, new DeliveryAttackDefinition(), resend);
        return new DeliveryStoredAttack(attack);
    }
}
