using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Read-only editor checks. No scenes, Play mode, progress or save APIs are used.
public static class DeliveryBakeryTutorialDefinitionVerify
{
    [MenuItem("Tools/Delivery/Verify Bakery Tutorial Data")]
    public static void Execute() => Debug.Log("Bakery tutorial loader: " + Verify() + " checks passed (data only; no Play).");

    public static int Verify()
    {
        int checks = 0;
        void Check(bool pass, string label) { if (!pass) throw new InvalidOperationException(label); checks++; }
        var asset = Resources.Load<TextAsset>("Delivery/BakeryTutorialRegion");
        if (asset == null) throw new ArgumentException("Missing bakery tutorial JSON.");
        string json = asset.text;
        var seed = JsonUtility.FromJson<DeliveryBakeryTutorialDefinition>(json);
        var sources = new Dictionary<string, string>();
        sources.Add(seed.combatResource, ResourceText(seed.combatResource));
        foreach (var profile in seed.profiles) sources[profile.resource] = ResourceText(profile.resource);
        string Read(string resource) => sources.TryGetValue(resource, out var text) ? text : throw new ArgumentException("Missing test resource: " + resource);
        var content = DeliveryBakeryTutorialLoader.Parse(json, Read);
        Check(JsonUtility.ToJson(content.Definition) == JsonUtility.ToJson(DeliveryBakeryTutorialLoader.Load().Definition), "injected/Resources loader agreement");
        var snapshot = content.Definition;
        int count = 0;
        foreach (var room in snapshot.rooms)
        {
            foreach (var enemy in room.encounter.enemies)
            {
                var profile = Array.Find(snapshot.profiles, p => p.id == enemy.profileId);
                var config = content.CreateEnemyConfig(room.id, enemy.id);
                Check(config.enemyHealth == profile.health && config.enemyGuard == profile.guard, "profile HP/guard " + enemy.id);
                Check(config.enemySpawn == enemy.position && config.playerSpawn == content.ArrivalPosition(room.id), "spawn/arrival " + enemy.id);
                var independent = content.CreateEnemyConfig(room.id, enemy.id);
                config.attacks[0].damage++;
                config.clips[0].starts[0] = 123;
                config.enemyHealth++;
                Check(independent.attacks[0].damage != config.attacks[0].damage && independent.clips[0].starts[0] == 0 &&
                    content.CreateEnemyConfig(room.id, enemy.id).enemyHealth == profile.health, "independent config " + enemy.id);
                count++;
            }
        }
        Check(count == 4, "total enemies");
        string roomId = snapshot.startRoomId;
        while (true)
        {
            var next = content.NextDoor(roomId);
            if (next == null) break;
            Check(next.a == roomId, "forward exit " + roomId);
            string destination = next.b;
            next.b = "mutated";
            Check(content.NextDoor(roomId).b == destination, "defensive door");
            roomId = destination;
        }
        Check(roomId == snapshot.bossRoomId, "ends at boss");
        var roomCopy = content.Room(snapshot.startRoomId);
        roomCopy.encounter.enemies[0].initialDelaySeconds = 999;
        snapshot.rooms[0].id = "mutated";
        Check(content.Room(seed.startRoomId).encounter.enemies[0].initialDelaySeconds != 999 && content.Definition.rooms[0].id == seed.startRoomId,
            "defensive definition/room");
        foreach (var source in sources) Check(source.Value == ResourceText(source.Key), "source unchanged " + source.Key);
        void Reject(string label, Action<DeliveryBakeryTutorialDefinition> mutate)
        {
            var bad = JsonUtility.FromJson<DeliveryBakeryTutorialDefinition>(json);
            mutate(bad);
            try { DeliveryBakeryTutorialLoader.Parse(JsonUtility.ToJson(bad), Read); }
            catch (ArgumentException) { checks++; return; }
            throw new InvalidOperationException("Expected rejection: " + label);
        }
        Reject("schema", d => d.schemaVersion++);
        Reject("null rooms", d => d.rooms = null);
        Reject("duplicate room", d => d.rooms[1].id = d.rooms[0].id);
        Reject("duplicate grid position", d => { d.rooms[1].x = d.rooms[0].x; d.rooms[1].y = d.rooms[0].y; });
        Reject("unknown start", d => d.startRoomId = "missing");
        Reject("safe first room", d => d.rooms[0].kind = "safe");
        Reject("missing objective", d => d.rooms[1].objective = "");
        Reject("duplicate encounter", d => d.rooms[1].encounter.id = d.rooms[0].encounter.id);
        Reject("duplicate enemy", d => d.rooms[1].encounter.enemies[0].id = d.rooms[0].encounter.enemies[0].id);
        Reject("unknown profile", d => d.rooms[1].encounter.enemies[0].profileId = "missing");
        Reject("null enemy", d => d.rooms[0].encounter.enemies[0] = null);
        Reject("boundary spawn", d => d.rooms[0].encounter.enemies[0].position.x = d.arena.x);
        Reject("zero delay", d => d.rooms[0].encounter.enemies[0].initialDelaySeconds = 0);
        Reject("zero health", d => d.profiles[0].health = 0);
        Reject("negative guard", d => d.profiles[0].guard = -1);
        Reject("duplicate profile", d => d.profiles[1].id = d.profiles[0].id);
        Reject("unknown resource type", d => d.profiles[0].resourceType = "missing");
        Reject("config profile differs from base", d => d.profiles[0].resource = d.profiles[1].resource);
        Reject("missing profile resource", d => d.profiles[0].resource = "missing");
        Reject("missing base resource", d => d.combatResource = "missing");
        Reject("duplicate door", d => d.doors[1].id = d.doors[0].id);
        Reject("unknown destination", d => d.doors[0].b = "missing");
        Reject("reversed door", d => { var a = d.doors[0].a; d.doors[0].a = d.doors[0].b; d.doors[0].b = a; });
        Reject("wrong side", d => d.doors[0].sideA = "W");
        Reject("trigger anchor", d => d.doors[0].anchorA.x = d.arena.x - d.triggerDepth * .25f);
        Reject("wrong boss gate", d => d.doors[1].requiresClear = d.startRoomId);
        Reject("circular clear", d => d.doors[0].requiresClear = d.bossRoomId);
        Reject("start at boundary", d => d.startPosition.x = d.arena.x);
        Reject("zero facing", d => d.startFacing = Vector2.zero);
        Reject("duplicate link/unreachable", d => { d.doors[1].a = d.doors[0].a; d.doors[1].b = d.doors[0].b; });
        var first = seed.rooms[0].encounter.enemies[0];
        sources[seed.combatResource] = "{}";
        Check(content.CreateEnemyConfig(seed.startRoomId, first.id).enemyHealth == seed.profiles[0].health, "loaded sources frozen");
        return checks;
    }
    private static string ResourceText(string resource)
    {
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing test TextAsset: " + resource);
        return asset.text;
    }
}
