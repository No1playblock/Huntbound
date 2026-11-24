using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryBakeryTutorialDefinition
{
    public int schemaVersion, version;
    public string id, activityId, combatResource, progression, startRoomId, bossRoomId, bossUnlockRoomId, retryPolicy;
    public Vector2 arena, startPosition, startFacing;
    public float doorWidth, triggerDepth;
    public DeliveryBakeryTutorialProfile[] profiles;
    public DeliveryBakeryTutorialRoom[] rooms;
    public DeliveryRegionDoor[] doors;

    public void Validate()
    {
        Require(schemaVersion == 1 && version > 0 && Text(id) && Text(activityId) && Text(combatResource), "identity/version");
        Require(progression == "linear" && retryPolicy == "NewRun", "linear NewRun policy");
        Require(Positive(arena.x) && Positive(arena.y) && Positive(doorWidth) && doorWidth < Math.Min(arena.x, arena.y) * 2 &&
            Positive(triggerDepth) && triggerDepth < Math.Min(arena.x, arena.y) && Inside(startPosition) &&
            Finite(startFacing) && float.IsFinite(startFacing.sqrMagnitude) && startFacing.sqrMagnitude >= .0001f, "arena/start");
        Require(profiles != null && profiles.Length > 0 && rooms?.Length == 3 && doors?.Length == 2, "profiles/three rooms/two doors");
        var profileIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var profile in profiles)
            Require(profile != null && Text(profile.id) && profileIds.Add(profile.id) && Text(profile.resource) &&
                (profile.resourceType == "DeliveryConfig" || profile.resourceType == "DeliverySupervisorConfig") &&
                profile.health > 0 && profile.guard >= 0, "profile or resource type");
        var roomIds = new HashSet<string>(StringComparer.Ordinal);
        var positions = new HashSet<Vector2Int>();
        var encounterIds = new HashSet<string>(StringComparer.Ordinal);
        var enemyIds = new HashSet<string>(StringComparer.Ordinal);
        int bosses = 0;
        foreach (var room in rooms)
        {
            Require(room != null && Text(room.id) && roomIds.Add(room.id) && positions.Add(new Vector2Int(room.x, room.y)) &&
                Text(room.title) && Text(room.objective) && Text(room.clearedObjective) &&
                (room.kind == "combat" || room.kind == "boss"), "room identity/objectives/kind");
            var encounter = room.encounter;
            Require(encounter != null && Text(encounter.id) && encounterIds.Add(encounter.id) &&
                encounter.enemies != null && encounter.enemies.Length > 0, "encounter");
            if (room.kind == "boss") { bosses++; Require(encounter.enemies.Length == 1, "single boss"); }
            foreach (var enemy in encounter.enemies)
                Require(enemy != null && Text(enemy.id) && enemyIds.Add(enemy.id) && profileIds.Contains(enemy.profileId ?? "") &&
                    Inside(enemy.position) && Positive(enemy.initialDelaySeconds), "enemy id/profile/spawn/delay");
        }
        Require(bosses == 1 && Room(startRoomId).kind == "combat" && Room(bossRoomId).kind == "boss" &&
            Room(bossUnlockRoomId).kind == "combat" && bossRoomId != bossUnlockRoomId, "start/boss/unlock");
        var doorIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var door in doors)
        {
            Require(door != null && Text(door.id) && doorIds.Add(door.id) && door.a != door.b, "door identity");
            var a = Room(door.a); var b = Room(door.b);
            long dx = (long)b.x - a.x, dy = (long)b.y - a.y;
            Require(Math.Abs(dx) + Math.Abs(dy) == 1, "door adjacency");
            var delta = new Vector2Int((int)dx, (int)dy);
            Require(DeliveryRegionDefinition.Direction(door.sideA) == delta && DeliveryRegionDefinition.Direction(door.sideB) == -delta &&
                ValidAnchor(door.anchorA, door.sideA) && ValidAnchor(door.anchorB, door.sideB), "door side/arrival anchor");
            Require(door.requiresClear == a.id && (b.id != bossRoomId || door.requiresClear == bossUnlockRoomId), "door clear dependency");
        }
        foreach (var room in rooms)
        {
            int incoming = 0, outgoing = 0;
            foreach (var door in doors) { if (door.b == room.id) incoming++; if (door.a == room.id) outgoing++; }
            Require(incoming == (room.id == startRoomId ? 0 : 1) && outgoing == (room.id == bossRoomId ? 0 : 1), "directed degree");
        }
        var seen = new HashSet<string>(StringComparer.Ordinal);
        string current = startRoomId;
        var counts = new List<int>();
        while (seen.Add(current))
        {
            counts.Add(Room(current).encounter.enemies.Length);
            if (current == bossRoomId) break;
            current = Array.Find(doors, door => door.a == current)?.b ?? throw Error("missing next exit");
        }
        Require(current == bossRoomId && seen.Count == rooms.Length && counts[0] == 1 && counts[1] == 2 && counts[2] == 1,
            "reachable acyclic 1/2/1 order");
    }

    public DeliveryBakeryTutorialRoom Room(string roomId) =>
        Array.Find(rooms ?? Array.Empty<DeliveryBakeryTutorialRoom>(), room => room != null && room.id == roomId && Text(roomId)) ?? throw Error("unknown room: " + roomId);
    internal bool Inside(Vector2 value) => Finite(value) && Math.Abs(value.x) < arena.x && Math.Abs(value.y) < arena.y;
    private bool ValidAnchor(Vector2 value, string side)
    {
        if (!Inside(value)) return false;
        var direction = DeliveryRegionDefinition.Direction(side);
        if (direction.x != 0)
            return value.x * direction.x > 0 && Math.Abs(value.y) <= doorWidth * .5f && Math.Abs(value.x - direction.x * arena.x) > triggerDepth * .5f;
        return value.y * direction.y > 0 && Math.Abs(value.x) <= doorWidth * .5f && Math.Abs(value.y - direction.y * arena.y) > triggerDepth * .5f;
    }
    internal static bool Text(string value) => !string.IsNullOrWhiteSpace(value);
    private static bool Positive(float value) => float.IsFinite(value) && value > 0;
    private static bool Finite(Vector2 value) => float.IsFinite(value.x) && float.IsFinite(value.y);
    internal static ArgumentException Error(string field) => new("Invalid bakery tutorial: " + field);
    internal static void Require(bool condition, string field) { if (!condition) throw Error(field); }
}

[Serializable]
public sealed class DeliveryBakeryTutorialProfile
{
    public string id, resource, resourceType;
    public int health, guard;
}
[Serializable]
public sealed class DeliveryBakeryTutorialRoom
{
    public string id, title, kind, objective, clearedObjective;
    public int x, y;
    public DeliveryBakeryTutorialEncounter encounter;
}
[Serializable]
public sealed class DeliveryBakeryTutorialEncounter
{
    public string id;
    public DeliveryBakeryTutorialEnemy[] enemies;
}
[Serializable]
public sealed class DeliveryBakeryTutorialEnemy
{
    public string id, profileId;
    public Vector2 position;
    public float initialDelaySeconds;
}

// Frozen load result: every public DTO/config is a defensive copy. No live region or save is created.
public sealed class DeliveryBakeryTutorialContent
{
    private readonly string definitionJson;
    private readonly DeliveryBakeryTutorialDefinition data;
    private readonly Dictionary<string, string> configs;
    internal DeliveryBakeryTutorialContent(DeliveryBakeryTutorialDefinition definition, Dictionary<string, string> profileConfigs)
    {
        definitionJson = JsonUtility.ToJson(definition);
        data = JsonUtility.FromJson<DeliveryBakeryTutorialDefinition>(definitionJson);
        configs = new Dictionary<string, string>(profileConfigs, StringComparer.Ordinal);
    }
    public DeliveryBakeryTutorialDefinition Definition => JsonUtility.FromJson<DeliveryBakeryTutorialDefinition>(definitionJson);
    public DeliveryBakeryTutorialRoom Room(string roomId) => JsonUtility.FromJson<DeliveryBakeryTutorialRoom>(JsonUtility.ToJson(data.Room(roomId)));
    public DeliveryRegionDoor NextDoor(string roomId)
    {
        data.Room(roomId);
        var door = Array.Find(data.doors, value => value.a == roomId);
        return door == null ? null : JsonUtility.FromJson<DeliveryRegionDoor>(JsonUtility.ToJson(door));
    }
    public Vector2 ArrivalPosition(string roomId)
    {
        data.Room(roomId);
        return roomId == data.startRoomId ? data.startPosition : Array.Find(data.doors, door => door.b == roomId).anchorB;
    }
    public Vector2 ArrivalFacing(string roomId)
    {
        data.Room(roomId);
        return roomId == data.startRoomId ? data.startFacing.normalized : -(Vector2)DeliveryRegionDefinition.Direction(Array.Find(data.doors, door => door.b == roomId).sideB);
    }
    public DeliveryConfig CreateEnemyConfig(string roomId, string enemyId)
    {
        var enemy = Array.Find(data.Room(roomId).encounter.enemies, value => value.id == enemyId) ?? throw DeliveryBakeryTutorialDefinition.Error("unknown enemy: " + enemyId);
        var config = DeliveryConfig.Parse(configs[enemy.profileId]);
        config.arena = data.arena; config.playerSpawn = ArrivalPosition(roomId); config.initialForward = ArrivalFacing(roomId);
        config.enemySpawn = enemy.position;
        return DeliveryConfig.Parse(JsonUtility.ToJson(config));
    }
}

public static class DeliveryBakeryTutorialLoader
{
    public static DeliveryBakeryTutorialContent Load(string resource = "Delivery/BakeryTutorialRegion") => Parse(ReadResource(resource), ReadResource);
    public static DeliveryBakeryTutorialContent Parse(string json, Func<string, string> readResource)
    {
        if (readResource == null) throw new ArgumentNullException(nameof(readResource));
        var data = JsonUtility.FromJson<DeliveryBakeryTutorialDefinition>(json);
        if (data == null) throw DeliveryBakeryTutorialDefinition.Error("empty JSON");
        data.Validate();
        var baseConfig = DeliveryConfig.Parse(readResource(data.combatResource));
        var configs = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var profile in data.profiles)
        {
            DeliveryConfig config;
            string source = readResource(profile.resource);
            if (profile.resourceType == "DeliveryConfig")
            {
                DeliveryBakeryTutorialDefinition.Require(profile.resource == data.combatResource, "DeliveryConfig profile must use combatResource");
                config = DeliveryConfig.Parse(source);
            }
            else
            {
                var supervisor = JsonUtility.FromJson<DeliverySupervisorConfig>(source);
                if (supervisor == null) throw DeliveryBakeryTutorialDefinition.Error("empty supervisor resource");
                config = supervisor.ApplyTo(baseConfig);
            }
            config.enemyHealth = profile.health; config.enemyGuard = profile.guard;
            configs.Add(profile.id, JsonUtility.ToJson(DeliveryConfig.Parse(JsonUtility.ToJson(config))));
        }
        return new DeliveryBakeryTutorialContent(data, configs);
    }
    private static string ReadResource(string resource)
    {
        if (!DeliveryBakeryTutorialDefinition.Text(resource)) throw DeliveryBakeryTutorialDefinition.Error("empty resource path");
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw DeliveryBakeryTutorialDefinition.Error("missing TextAsset: " + resource);
        return asset.text;
    }
}
