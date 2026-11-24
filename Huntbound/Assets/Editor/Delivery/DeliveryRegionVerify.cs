using System;
using System.Collections.Generic;
using UnityEngine;

public static class DeliveryRegionVerify
{
    private static int checks;

    public static void Run()
    {
        checks = 0;
        VerifyDefinition();
        VerifyDoorsAndPaths();
        VerifyAtomicTransitions();
        VerifyCarrySupplyAndRestart();
        Debug.Log($"DELIVERY REGION VERIFY {checks} PASS");
    }

    private static DeliveryRegionRun Start(int maxHealth = 100) => new(DeliveryRegionDefinition.Load(), maxHealth);

    private static DeliveryRegionEntry Move(DeliveryRegionRun run, string id)
    {
        var definition = DeliveryRegionDefinition.Load();
        var door = definition.Door(id);
        string from = run.CurrentRoomId;
        run.ReleaseDoorLatch(run.CurrentToken, Vector2.zero);
        Check(run.TryBeginDoor(run.CurrentToken, id, definition.DoorCenter(door.Side(from)), Guid.NewGuid(), out var entry),
            "R02 begins " + id + " from " + from);
        Check(run.TryCommitDoor(entry) && run.CurrentRoomId == door.Other(from) &&
            run.ArrivalPosition == door.Anchor(run.CurrentRoomId) &&
            run.ArrivalFacing == -(Vector2)DeliveryRegionDefinition.Direction(door.Side(run.CurrentRoomId)),
            "R02 commits correct room, opposite anchor and inward facing for " + id);
        return entry;
    }

    private static void Clear(DeliveryRegionRun run)
    {
        if (!run.EncounterActive) return;
        var token = run.CurrentToken;
        Check(!run.TryCompleteEncounter(token, 1) && !run.TryCompleteEncounter(token, -1),
            "R03 partial and invalid enemy counts cannot clear " + run.CurrentRoomId);
        Check(run.TryCompleteEncounter(token, 0) && !run.TryCompleteEncounter(token, 0),
            "R03 zero remaining clears exactly once " + run.CurrentRoomId);
    }

    private static void Path(DeliveryRegionRun run, params string[] doors)
    {
        foreach (string door in doors) { Clear(run); Move(run, door); }
    }

    private static bool MapRoom(DeliveryRegionRun run, string id)
    {
        foreach (var room in run.MapSnapshot().Rooms) if (room.Id == id) return true;
        return false;
    }

    private static bool MapDoor(DeliveryRegionRun run, string id)
    {
        foreach (var door in run.MapSnapshot().Doors) if (door.Id == id) return true;
        return false;
    }

    private static void VerifyDoorsAndPaths()
    {
        var run = Start();
        Check(run.CurrentRoomId == "WH_ENTRY" && run.RoomState("WH_ENTRY").Visited &&
            run.RoomState("WH_FORK").Discovered && !run.RoomState("WH_FORK").Visited &&
            !MapRoom(run, "WH_INSPECT") && !MapRoom(run, "WH_BOSS"),
            "R03 initial map separates current, visited and adjacent discovered rooms.");
        Path(run, "WH_D01", "WH_D02");
        Check(run.EncounterActive && !run.IsDoorOpen("WH_D02") && !run.IsDoorOpen("WH_D03"),
            "R03 first combat entry locks both doors.");
        Path(run, "WH_D03", "WH_D04", "WH_D04", "WH_D05");
        Check(!MapRoom(run, "WH_BOSS") && !MapDoor(run, "WH_D09") && !run.IsDoorOpen("WH_D09"),
            "R03 north inspection arrival alone keeps boss room and passage hidden.");
        var beforeClear = run.MapSnapshot();
        Clear(run);
        Check(MapRoom(run, "WH_BOSS") && MapDoor(run, "WH_D09") && run.IsDoorOpen("WH_D09") &&
            !run.RoomState("WH_BOSS").Visited && beforeClear.Rooms.Count + 1 == run.MapSnapshot().Rooms.Count,
            "R03 inspection clear reveals and opens the unvisited boss in one state change.");
        Move(run, "WH_D09");
        Check(run.EncounterActive && !run.CompletionEligible && !run.TryCompleteRegion(run.CurrentToken) && !run.IsDoorOpen("WH_D09"),
            "R03 boss arrival does not complete the region and escape stays locked.");
        Clear(run);
        Check(run.CompletionEligible, "R03 boss clear grants completion eligibility separately.");
        // Visit all nine undirected doors in both directions before final completion.
        Path(run, "WH_D09", "WH_D08", "WH_D07", "WH_D06", "WH_D01", "WH_D01",
            "WH_D06", "WH_D07", "WH_D08", "WH_D05", "WH_D03", "WH_D02");
        foreach (var room in DeliveryRegionDefinition.Load().rooms)
            Check(run.RoomState(room.id).Visited && run.RoomState(room.id).EncounterStarts == (room.HasEncounter ? 1 : 0),
                "R03 visited rooms never respawn encounters: " + room.id);
        Check(run.TryCompleteRegion(run.CurrentToken) && !run.TryCompleteRegion(run.CurrentToken) &&
            run.Status == DeliveryRegionStatus.Completed, "R03 final delivery can complete exactly once.");
        Check(!run.TryUseSupply(run.CurrentToken, Guid.NewGuid(), out _) &&
            !run.TryUpdateCombat(run.CurrentToken, 50, null), "R03 completed expeditions reject combat and supply.");

        var lower = Start();
        Path(lower, "WH_D01", "WH_D06", "WH_D07", "WH_D08");
        Check(!MapRoom(lower, "WH_BOSS") && !MapDoor(lower, "WH_D09"),
            "R03 south inspection arrival also keeps the boss hidden.");
        Clear(lower); Move(lower, "WH_D09");
        Check(lower.CurrentRoomId == "WH_BOSS" && !lower.RoomState("WH_UPPER").Visited &&
            !lower.RoomState("WH_SUPPLY").Visited, "R03 lower route reaches boss without upper route or supply.");
    }

    private static void VerifyAtomicTransitions()
    {
        var run = Start();
        var token = run.CurrentToken;
        Guid request = Guid.NewGuid();
        Check(!run.TryBeginDoor(token, "WH_MISSING", new Vector2(6, 0), request, out _) &&
            !run.TryBeginDoor(token, "WH_D01", Vector2.zero, request, out _) &&
            !run.TryBeginDoor(token, "WH_D01", new Vector2(6, 0), Guid.Empty, out _) &&
            !run.TryBeginDoor(token, "WH_D01", new Vector2(float.NaN, 0), request, out _),
            "R04 unknown doors, absent trigger contact, empty IDs and nonfinite positions are rejected.");
        Check(run.TryBeginDoor(token, "WH_D01", new Vector2(6, 0), request, out var entry) &&
            run.TransitionPending && run.CurrentRoomId == "WH_ENTRY" && !run.RoomState("WH_FORK").Visited,
            "R04 begin reserves a transition without changing room or visits.");
        Check(!run.TryBeginDoor(token, "WH_D01", new Vector2(6, 0), Guid.NewGuid(), out _) &&
            !run.TryCompleteRegion(token) && !run.TryUpdateCombat(token, 20, null),
            "R04 pending transition rejects competing changes.");
        Check(run.TryCancelDoor(entry) && !run.TryCommitDoor(entry) && run.Health == 100 &&
            run.CurrentRoomId == "WH_ENTRY" && !run.RoomState("WH_FORK").Visited,
            "R04 cancel preserves source state and invalidates the reserved commit.");
        Check(!run.TryBeginDoor(token, "WH_D01", new Vector2(6, 0), request, out _),
            "R04 cancelled transition request cannot be replayed.");
        var committed = Move(run, "WH_D01");
        Check(!run.TryCommitDoor(committed) && !run.TryCancelDoor(committed) &&
            !run.TryBeginDoor(token, "WH_D02", new Vector2(0, 4), Guid.NewGuid(), out _),
            "R04 duplicate commit and previous entry token are rejected.");
        Check(!run.TryBeginDoor(run.CurrentToken, "WH_D01", new Vector2(-6, 0), Guid.NewGuid(), out _) &&
            !run.ReleaseDoorLatch(run.CurrentToken, new Vector2(-6, 0)) &&
            run.ReleaseDoorLatch(run.CurrentToken, Vector2.zero), "R04 latch requires leaving the arrival door trigger.");
        Check(!run.TryBeginDoor(run.CurrentToken, "WH_D05", new Vector2(6, 0), Guid.NewGuid(), out _),
            "R04 adjacent fork-inspection wall cannot use another room's door.");
        var forged = new DeliveryRegionToken(run.RunId, run.CurrentToken.EntryId, "WH_ENTRY");
        Check(!run.ReleaseDoorLatch(forged, Vector2.zero) &&
            !run.TryBeginDoor(forged, "WH_D01", new Vector2(-6, 0), Guid.NewGuid(), out _),
            "R04 correct run and entry with a wrong room is stale.");
        run.TryBeginDoor(run.CurrentToken, "WH_D01", new Vector2(-6, 0), Guid.NewGuid(), out var oldPending);
        run.RestartNewRun();
        Check(!run.TryCommitDoor(oldPending) && !run.TryCancelDoor(oldPending) && !run.TransitionPending,
            "R04 new expedition discards old pending transition objects.");
    }

    private static DeliveryStoredAttack StoredFixture()
    {
        var config = DeliveryConfig.Load();
        config.playerSpawn = Vector2.zero; config.enemySpawn = new Vector2(2.4f, 0); config.enemyRest = 100;
        var battle = new DeliveryRun(config);
        battle.BeginEnemyAttack(battle.Enemies[0], Array.Find(config.attacks, value => value.absorbable).id, false);
        Check(battle.Command(DeliveryAction.Special, 1, .1, Vector2.right) && battle.StoredAttack != null,
            "R05 carry fixture obtains a real absorbed attack.");
        return battle.StoredAttack;
    }

    private static void VerifyCarrySupplyAndRestart()
    {
        var run = Start(103);
        Path(run, "WH_D01", "WH_D02", "WH_D03");
        Clear(run); Move(run, "WH_D04");
        Guid supply = Guid.NewGuid();
        Check(!run.TryUseSupply(run.CurrentToken, supply, out int fullHeal) && fullHeal == 0 &&
            !run.RoomState("WH_SUPPLY").SupplyUsed, "R05 full HP does not consume supply or its request.");
        Path(run, "WH_D04", "WH_D05");
        var stored = StoredFixture();
        int damage = stored.Resend.damage;
        Check(run.TryUpdateCombat(run.CurrentToken, 60, stored), "R05 active encounter accepts HP and unused stored attack.");
        stored.Resend.damage = damage + 99;
        Check(run.StoredAttack.Resend.damage == damage, "R05 incoming carry DTO is defensively copied.");
        var copy = run.StoredAttack; copy.Resend.damage += 999;
        Check(run.StoredAttack.Resend.damage == damage, "R05 returned carry DTO cannot mutate expedition storage.");
        Clear(run);
        var stale = run.CurrentToken;
        Path(run, "WH_D05", "WH_D04");
        Check(run.Health == 60 && run.StoredAttack.SourceInstanceId == stored.SourceInstanceId &&
            run.RoomState("WH_INSPECT").Cleared, "R05 living room transitions preserve HP, stored attack and clear state.");
        Check(run.TryUseSupply(run.CurrentToken, supply, out int healed) && healed == 30 && run.Health == 90,
            "R05 supply heals floor of thirty percent of maximum HP103, once actually used.");
        Check(!run.TryUseSupply(run.CurrentToken, supply, out _) &&
            !run.TryUseSupply(run.CurrentToken, Guid.NewGuid(), out _), "R05 duplicate and new requests cannot reuse consumed supply.");
        Check(!run.TryUpdateCombat(stale, 1, null) && !run.TryCompleteEncounter(stale, 0),
            "R05 old room combat callbacks cannot replace current HP or clear state.");
        Path(run, "WH_D04", "WH_D05", "WH_D09");
        var failedToken = run.CurrentToken;
        Guid oldRun = run.RunId;
        Check(run.TryUpdateCombat(failedToken, 0, run.StoredAttack) && run.Status == DeliveryRegionStatus.Failed &&
            !run.CompletionEligible && run.StoredAttack == null && !run.IsDoorOpen("WH_D09"),
            "R05 boss defeat ends the expedition without completion eligibility.");
        Check(!run.TryCompleteEncounter(failedToken, 0) && !run.TryCompleteRegion(failedToken) &&
            !run.TryUpdateCombat(failedToken, 103, null), "R05 defeated expedition rejects late victory and healing callbacks.");
        run.RestartNewRun();
        Check(run.RunId != oldRun && run.CurrentRoomId == "WH_ENTRY" && run.Health == 103 && run.StoredAttack == null &&
            !run.EncounterActive && !run.TransitionPending && !run.CompletionEligible,
            "R05 restart creates a new expedition at full HP with empty carry state.");
        foreach (var room in DeliveryRegionDefinition.Load().rooms)
        {
            var state = run.RoomState(room.id);
            Check(state.Visited == (room.id == "WH_ENTRY") && !state.Cleared && !state.SupplyUsed && state.EncounterStarts == 0,
                "R05 new expedition resets visits, clear, supply and encounter counts: " + room.id);
        }
        Check(!MapRoom(run, "WH_BOSS") && !MapDoor(run, "WH_D09") &&
            !run.TryUpdateCombat(failedToken, 0, null), "R05 boss is hidden again and old run tokens stay invalid.");
        Path(run, "WH_D01", "WH_D02");
        Check(run.EncounterActive && run.RoomState("WH_UPPER").EncounterStarts == 1,
            "R05 new expedition starts a fresh encounter exactly once.");
        Check(!run.TryUpdateCombat(run.CurrentToken, -1, null) && !run.TryUpdateCombat(run.CurrentToken, 104, null),
            "R05 negative and above-maximum combat HP are rejected.");
        run.TryUpdateCombat(run.CurrentToken, 99, null); Clear(run);
        Path(run, "WH_D03", "WH_D04");
        Check(run.TryUseSupply(run.CurrentToken, supply, out int capped) && capped == 4 && run.Health == 103,
            "R05 restarted supply request is valid again and healing caps at maximum HP.");
        run.Close();
        Check(run.Status == DeliveryRegionStatus.Closed && !run.TryUseSupply(run.CurrentToken, Guid.NewGuid(), out _) &&
            !run.TryCompleteRegion(run.CurrentToken), "R05 closed expeditions reject supply and completion.");
    }

    private static void Check(bool result, string message)
    {
        if (!result) throw new InvalidOperationException("FAIL " + message);
        checks++;
        Debug.Log("PASS " + message);
    }

    private static void Reject(Action<DeliveryRegionDefinition> change, string reason)
    {
        var definition = DeliveryRegionDefinition.Load();
        change(definition);
        bool rejected = false;
        try { definition.Validate(); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected, "R01 rejects " + reason);
    }

    private static void VerifyDefinition()
    {
        var definition = DeliveryRegionDefinition.Load();
        Check(definition.rooms.Length == 9 && definition.doors.Length == 9,
            "R01 warehouse defines exactly nine rooms and nine bidirectional doors.");
        string[] pairs = { "WH_ENTRY|WH_FORK", "WH_FORK|WH_UPPER", "WH_UPPER|WH_SHELF",
            "WH_SHELF|WH_SUPPLY", "WH_SHELF|WH_INSPECT", "WH_FORK|WH_LOWER",
            "WH_LOWER|WH_YARD", "WH_YARD|WH_INSPECT", "WH_INSPECT|WH_BOSS" };
        string[] sides = { "EW", "NS", "EW", "NS", "SN", "SN", "EW", "NS", "EW" };
        var anchors = new Dictionary<string, Vector2> { ["E"] = new(5, 0), ["W"] = new(-5, 0),
            ["N"] = new(0, 3), ["S"] = new(0, -3) };
        for (int i = 0; i < pairs.Length; i++)
        {
            var door = definition.Door("WH_D" + (i + 1).ToString("00"));
            Check(door.a + "|" + door.b == pairs[i], "R01 fixed door " + door.id + " has the agreed endpoints.");
            Check(door.sideA + door.sideB == sides[i] && door.anchorA == anchors[door.sideA] && door.anchorB == anchors[door.sideB],
                "R01 fixed door " + door.id + " has the agreed opposite walls and arrival anchors.");
        }
        Check(!Array.Exists(definition.doors, door => door.Other("WH_FORK") == "WH_INSPECT"),
            "R01 the adjacent fork-inspection wall is not a door.");
        Check(definition.Room("WH_BOSS").bossHealth == 120 && definition.Room("WH_BOSS").bossGuard == 48 &&
            definition.Door("WH_D09").requiresClear == "WH_INSPECT", "R01 boss stats and inspection clear gate match the fixture.");
        Check(definition.retryPolicy == "NewRun" && definition.supplyRounding == "floor" && definition.supplyFraction == .3f,
            "R01 retry policy and floor thirty-percent supply are explicit data.");
        Reject(value => value.rooms[1].id = value.rooms[0].id, "duplicate room IDs");
        Reject(value => { value.rooms[1].x = value.rooms[0].x; value.rooms[1].y = value.rooms[0].y; }, "duplicate grid coordinates");
        Reject(value => value.Room("WH_UPPER").enemyCount = 0, "combat rooms without enemies");
        Reject(value => value.Room("WH_ENTRY").enemyCount = 1, "safe rooms spawning enemies");
        Reject(value => value.doors[1].id = value.doors[0].id, "duplicate door IDs");
        Reject(value => value.doors[0].b = "WH_MISSING", "unknown destination rooms");
        Reject(value => value.doors[0].b = "WH_BOSS", "nonadjacent door endpoints");
        Reject(value => value.doors[0].sideA = "N", "wrong wall direction");
        Reject(value => value.doors[0].anchorB = new Vector2(7, 0), "outside destination anchors");
        Reject(value => value.doors[0].anchorB = new Vector2(-6, 0), "anchors inside the arrival trigger");
        Reject(value => value.doors[8].requiresClear = "", "unguarded boss entry");
        Reject(value => value.doors[0].requiresClear = "WH_INSPECT", "circular clear requirements");
        Reject(value => Array.Resize(ref value.doors, 8), "disconnected graphs");
        Reject(value => value.retryPolicy = "RoomSnapshot", "obsolete room retry policy");
        Reject(value => value.supplyRounding = "ceil", "unsupported supply rounding");
        Reject(value => value.supplyFraction = float.NaN, "nonfinite supply fraction");
        Reject(value => value.arena.x = float.PositiveInfinity, "nonfinite arena size");
    }
}
