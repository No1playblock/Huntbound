using System;
using System.Collections.Generic;
using UnityEngine;

// Opt-in presentation/travel data for fresh first-delivery expeditions. The existing
// tutorial definition and growth payout contract remain byte-for-byte independent.
[Serializable]
public sealed class DeliveryBakeryTraversalDefinition
{
    public int schema;
    public string definitionId, forwardLabel, returnLabel;
    public DeliveryBakeryTraversalRoom[] rooms;
    public DeliveryBakeryTraversalDoor[] doors;

    public static DeliveryBakeryTraversalDefinition Load(string resource)
    {
        if (string.IsNullOrWhiteSpace(resource)) return null;
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing bakery traversal: " + resource);
        return JsonUtility.FromJson<DeliveryBakeryTraversalDefinition>(asset.text) ??
            throw new ArgumentException("Invalid bakery traversal: " + resource);
    }
    public void Validate(DeliveryBakeryTutorialDefinition source)
    {
        if (source == null || schema != 1 || definitionId != source.id || rooms == null || doors == null ||
            rooms.Length != source.rooms.Length || doors.Length != source.doors.Length ||
            string.IsNullOrWhiteSpace(forwardLabel) || string.IsNullOrWhiteSpace(returnLabel))
            throw new ArgumentException("Bakery traversal identity/count mismatch.");
        var roomIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var room in rooms)
        {
            if (room == null || string.IsNullOrWhiteSpace(room.roomId) || !roomIds.Add(room.roomId) ||
                string.IsNullOrWhiteSpace(room.walkFootprint)) throw new ArgumentException("Invalid bakery traversal room.");
            source.Room(room.roomId);
        }
        var doorIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var door in doors)
        {
            var original = door == null ? null : Array.Find(source.doors, value => value.id == door.id);
            if (original == null || !doorIds.Add(door.id) || door.a != original.a || door.b != original.b ||
                !roomIds.Contains(door.a) || !roomIds.Contains(door.b))
                throw new ArgumentException("Bakery traversal must retain door and room identities.");
            var a = DeliveryRegionDefinition.Direction(door.sideA);
            var b = DeliveryRegionDefinition.Direction(door.sideB);
            if (a != -b || !ValidEnd(door.exitA, door.arrivalA, a, source) ||
                !ValidEnd(door.exitB, door.arrivalB, b, source))
                throw new ArgumentException("Invalid bakery traversal endpoints: " + door.id);
        }
    }
    public DeliveryBakeryTraversalRoom Room(string id) => Array.Find(rooms, room => room.roomId == id) ??
        throw new ArgumentException("Missing bakery traversal room: " + id);
    private static bool ValidEnd(Vector2 exit, Vector2 arrival, Vector2 direction, DeliveryBakeryTutorialDefinition source)
    {
        if (!Finite(exit) || !Finite(arrival) || Math.Abs(exit.x) > source.arena.x || Math.Abs(exit.y) > source.arena.y ||
            Math.Abs(arrival.x) >= source.arena.x || Math.Abs(arrival.y) >= source.arena.y || Vector2.Dot(exit, direction) <= 0)
            return false;
        // Landing on the opposite trigger is supported: an arrival latch prevents
        // a stationary player from immediately taking the same door back.
        return Vector2.Dot(exit - arrival, direction) >= -.00001f &&
            Math.Abs(Vector2.Dot(exit - arrival, new Vector2(-direction.y, direction.x))) <= source.doorWidth * .5f;
    }
    private static bool Finite(Vector2 point) => float.IsFinite(point.x) && float.IsFinite(point.y);
}

[Serializable]
public sealed class DeliveryBakeryTraversalRoom
{
    public string roomId, walkFootprint;
}
[Serializable]
public sealed class DeliveryBakeryTraversalDoor
{
    public string id, a, b, sideA, sideB;
    public Vector2 exitA, exitB, arrivalA, arrivalB;
}

// A directed copy of one authored door. The view reads the same exit and side as
// actual trigger detection; it never reconstructs a separate boundary coordinate.
public sealed class DeliveryBakeryTraversalDoorView
{
    public readonly string id, from, to, side;
    public readonly Vector2 exit, arrival;
    public readonly bool reverse;
    public DeliveryBakeryTraversalDoorView(DeliveryBakeryTraversalDoor door, bool reverse)
    {
        this.reverse = reverse; id = door.id;
        from = reverse ? door.b : door.a; to = reverse ? door.a : door.b;
        side = reverse ? door.sideB : door.sideA;
        exit = reverse ? door.exitB : door.exitA;
        arrival = reverse ? door.arrivalA : door.arrivalB;
    }
}
