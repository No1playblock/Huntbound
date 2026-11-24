using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryRegionDefinition
{
    public string id, startRoomId, bossRoomId, bossUnlockRoomId, retryPolicy, supplyRounding;
    public string progression;
    public bool IsLinear => progression == "linear";
    public int version;
    public float supplyFraction, doorWidth, triggerDepth;
    public Vector2 arena, startPosition, startFacing;
    public DeliveryRegionRoom[] rooms;
    public DeliveryRegionDoor[] doors;

    public static DeliveryRegionDefinition Load(string resource = "Delivery/WarehouseRegion")
    {
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing region resource: " + resource);
        return Parse(asset.text);
    }
    public static DeliveryRegionDefinition Parse(string json)
    {
        var result = JsonUtility.FromJson<DeliveryRegionDefinition>(json);
        if (result == null) throw new ArgumentException("Invalid Delivery/WarehouseRegion JSON.");
        result.Validate();
        return result;
    }
    public DeliveryRegionRoom Room(string roomId) => Array.Find(rooms, value => value.id == roomId) ??
        throw new ArgumentException($"WarehouseRegion missing room: {roomId}");
    public DeliveryRegionDoor Door(string doorId) => Array.Find(doors, value => value.id == doorId) ??
        throw new ArgumentException($"WarehouseRegion missing door: {doorId}");

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(id) || version <= 0 || retryPolicy != "NewRun" || supplyRounding != "floor" ||
            !string.IsNullOrEmpty(progression) && progression != "grid" && progression != "linear" ||
            !Positive(supplyFraction) || supplyFraction > 1 || !Positive(doorWidth) || !Positive(triggerDepth) ||
            !Positive(arena.x) || !Positive(arena.y) || doorWidth >= Math.Min(arena.x, arena.y) * 2 ||
            triggerDepth >= Math.Min(arena.x, arena.y) || !Inside(startPosition) || !Finite(startFacing) || startFacing.sqrMagnitude < .0001f ||
            rooms == null || rooms.Length == 0 || doors == null || doors.Length == 0)
            throw new ArgumentException("Invalid WarehouseRegion settings or NewRun policy.");
        var ids = new HashSet<string>();
        var positions = new HashSet<Vector2Int>();
        int bosses = 0;
        foreach (var room in rooms)
        {
            if (room == null || string.IsNullOrWhiteSpace(room.id) || !ids.Add(room.id) || !positions.Add(new Vector2Int(room.x, room.y)) ||
                room.kind != "safe" && room.kind != "supply" && room.kind != "combat" && room.kind != "boss" ||
                string.IsNullOrWhiteSpace(room.title)) throw new ArgumentException("Invalid or duplicate WarehouseRegion room.");
            if (room.HasEncounter && (string.IsNullOrWhiteSpace(room.encounterId) || room.enemyCount <= 0))
                throw new ArgumentException($"WarehouseRegion room {room.id} needs an encounter contract.");
            if (!room.HasEncounter && (!string.IsNullOrEmpty(room.encounterId) || room.enemyCount != 0))
                throw new ArgumentException($"WarehouseRegion safe room {room.id} cannot spawn an encounter.");
            if (room.kind == "boss")
            {
                bosses++;
                if (room.bossHealth <= 0 || room.bossGuard < 0) throw new ArgumentException("Invalid WarehouseRegion boss stats.");
            }
        }
        if (bosses != 1 || Room(startRoomId).HasEncounter || Room(bossRoomId).kind != "boss" ||
            !Room(bossUnlockRoomId).HasEncounter || bossRoomId == bossUnlockRoomId)
            throw new ArgumentException("Invalid WarehouseRegion start/boss/unlock rooms.");
        ids.Clear();
        var pairs = new HashSet<string>();
        foreach (var door in doors)
        {
            if (door == null || string.IsNullOrWhiteSpace(door.id) || !ids.Add(door.id) || door.a == door.b)
                throw new ArgumentException("Invalid or duplicate WarehouseRegion door.");
            var a = Room(door.a); var b = Room(door.b);
            string pair = string.CompareOrdinal(a.id, b.id) < 0 ? a.id + "|" + b.id : b.id + "|" + a.id;
            Vector2Int delta = new(b.x - a.x, b.y - a.y);
            if (!pairs.Add(pair) || Math.Abs(delta.x) + Math.Abs(delta.y) != 1 ||
                Direction(door.sideA) != delta || Direction(door.sideB) != -delta ||
                !ValidAnchor(door.anchorA, door.sideA) || !ValidAnchor(door.anchorB, door.sideB))
                throw new ArgumentException($"WarehouseRegion door {door.id} has invalid adjacency, sides or anchors.");
            if (!string.IsNullOrEmpty(door.requiresClear) && !Room(door.requiresClear).HasEncounter)
                throw new ArgumentException("WarehouseRegion clear requirement must reference an encounter room.");
            if ((door.a == bossRoomId || door.b == bossRoomId) && door.requiresClear != bossUnlockRoomId)
                throw new ArgumentException("Every WarehouseRegion boss entrance must require the inspection clear.");
        }
        if (Reachable(null).Count != rooms.Length || !Reachable(bossRoomId).Contains(bossUnlockRoomId))
            throw new ArgumentException("WarehouseRegion is disconnected or inspection requires passing through the boss.");
        // A lock may not require a room reachable only through that very lock.
        foreach (var door in doors)
            if (!string.IsNullOrEmpty(door.requiresClear) && !Reachable(null, door.id).Contains(door.requiresClear))
                throw new ArgumentException($"WarehouseRegion door {door.id} has a circular clear requirement.");
        var playable = new HashSet<string> { startRoomId };
        bool changed;
        do
        {
            changed = false;
            foreach (var door in doors)
            {
                if (!string.IsNullOrEmpty(door.requiresClear) && !playable.Contains(door.requiresClear)) continue;
                if (playable.Contains(door.a)) changed |= playable.Add(door.b);
                if (playable.Contains(door.b)) changed |= playable.Add(door.a);
            }
        } while (changed);
        if (playable.Count != rooms.Length) throw new ArgumentException("WarehouseRegion clear locks make progression impossible.");
        if (IsLinear) ValidateLinear();
    }

    private void ValidateLinear()
    {
        if (doors.Length != rooms.Length - 1) throw new ArgumentException("Linear region must have exactly one next link per non-final room.");
        foreach (var room in rooms)
        {
            int incoming = 0, outgoing = 0;
            foreach (var door in doors) { if (door.b == room.id) incoming++; if (door.a == room.id) outgoing++; }
            if (room.kind == "supply" || incoming != (room.id == startRoomId ? 0 : 1) || outgoing != (room.id == bossRoomId ? 0 : 1) ||
                string.IsNullOrWhiteSpace(room.objective) || string.IsNullOrWhiteSpace(room.clearedObjective))
                throw new ArgumentException("Invalid linear region objective or directed progress at " + room.id);
        }
        var seen = new HashSet<string>();
        string current = startRoomId;
        while (seen.Add(current) && current != bossRoomId)
            current = Array.Find(doors, door => door.a == current)?.b ?? throw new ArgumentException("Missing linear next exit.");
        if (current != bossRoomId || seen.Count != rooms.Length) throw new ArgumentException("Linear next exits must visit every room once and end at the boss.");
    }

    private HashSet<string> Reachable(string excludedRoom, string excludedDoor = null)
    {
        var seen = new HashSet<string> { startRoomId };
        var queue = new Queue<string>(); queue.Enqueue(startRoomId);
        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            foreach (var door in doors)
            {
                if (door.id == excludedDoor) continue;
                string next = door.Other(current);
                if (next != null && next != excludedRoom && seen.Add(next)) queue.Enqueue(next);
            }
        }
        return seen;
    }
    public static Vector2Int Direction(string side) => side switch
    {
        "N" => Vector2Int.up, "S" => Vector2Int.down, "E" => Vector2Int.right, "W" => Vector2Int.left,
        _ => throw new ArgumentException($"Invalid WarehouseRegion door side: {side}")
    };
    public Vector2 DoorCenter(string side)
    {
        Vector2Int direction = Direction(side);
        return new Vector2(direction.x * arena.x, direction.y * arena.y);
    }
    public bool AtDoor(Vector2 position, string side)
    {
        if (!Finite(position)) return false;
        Vector2 offset = position - DoorCenter(side);
        return side == "N" || side == "S"
            ? Math.Abs(offset.x) <= doorWidth * .5f && Math.Abs(offset.y) <= triggerDepth * .5f
            : Math.Abs(offset.y) <= doorWidth * .5f && Math.Abs(offset.x) <= triggerDepth * .5f;
    }
    private bool ValidAnchor(Vector2 anchor, string side)
    {
        if (!Inside(anchor) || AtDoor(anchor, side)) return false;
        Vector2Int direction = Direction(side);
        return direction.x != 0 ? anchor.x * direction.x > 0 && Math.Abs(anchor.y) <= doorWidth * .5f
            : anchor.y * direction.y > 0 && Math.Abs(anchor.x) <= doorWidth * .5f;
    }
    private bool Inside(Vector2 position) => Finite(position) && Math.Abs(position.x) < arena.x && Math.Abs(position.y) < arena.y;
    private static bool Positive(float value) => float.IsFinite(value) && value > 0;
    private static bool Finite(Vector2 value) => float.IsFinite(value.x) && float.IsFinite(value.y);
}

[Serializable]
public sealed class DeliveryRegionRoom
{
    public string id, title, kind, encounterId, objective, clearedObjective;
    public int x, y, enemyCount, bossHealth, bossGuard;
    public bool HasEncounter => kind == "combat" || kind == "boss";
}

[Serializable]
public sealed class DeliveryRegionDoor
{
    public string id, a, b, sideA, sideB, requiresClear;
    public Vector2 anchorA, anchorB;
    public string Other(string room) => room == a ? b : room == b ? a : null;
    public string Side(string room) => room == a ? sideA : room == b ? sideB : throw new ArgumentException("Room is not on this door.");
    public Vector2 Anchor(string room) => room == a ? anchorA : room == b ? anchorB : throw new ArgumentException("Room is not on this door.");
}
