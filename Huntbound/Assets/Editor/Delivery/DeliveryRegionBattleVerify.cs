using System;
using UnityEngine;

public static class DeliveryRegionBattleVerify
{
    private static int checks;
    private static long inputId;

    public static void Run()
    {
        checks = 0; inputId = 0;
        VerifyRestoreEntry();
        VerifyStandaloneResult();
        VerifyLowerCarryAndConsume();
        VerifyFailureAndStaleCallbacks();
        VerifyBatchBoundary();
        Debug.Log($"DELIVERY REGION BATTLE VERIFY {checks} PASS");
    }

    private static void VerifyBatchBoundary()
    {
        var definition = DeliveryRegionDefinition.Load();
        var region = new DeliveryRegionRun(definition, 100);
        var adapter = new DeliveryRegionBattle(definition, region, Config());
        var entry = EnterLower(region);
        Check(adapter.TryStartEncounter(entry, Spawns(entry)), "B07 creates a fresh battle for batched input verification.");
        var token = region.CurrentToken;
        var inputs = new[] {
            new DeliveryInput(DeliveryAction.Attack, ++inputId, 0, Vector2.right),
            new DeliveryInput(DeliveryAction.Special, ++inputId, 0, Vector2.right),
            new DeliveryInput(DeliveryAction.Dodge, ++inputId, 0, Vector2.right)
        };
        Check(!adapter.TryCommandBatch(new DeliveryRegionToken(Guid.NewGuid(), token.EntryId, token.RoomId), inputs) &&
            adapter.TryCommandBatch(token, inputs) && adapter.Battle.Dodging && adapter.Battle.Step == 0 && !adapter.Battle.Envelope,
            "B07 token-checked batch preserves dodge-special-attack priority regardless of collection order.");
        adapter.RestartNewRun();
        Check(!adapter.TryCommandBatch(token, inputs), "B07 old room's queued batch cannot enter a new expedition.");
    }

    private static void VerifyStandaloneResult()
    {
        var battle = new DeliveryRun(Config());
        Absorb(battle); battle.Hurt(17);
        long source = battle.StoredAttack.SourceInstanceId;
        int callbacks = 0;
        battle.Finished += result =>
        {
            callbacks++;
            Check(result.State == DeliveryState.Won && result.Health == 83 && result.StoredAttack.SourceInstanceId == source &&
                battle.State == DeliveryState.Won && !battle.Envelope && ReferenceEquals(result, battle.Result),
                "B04 terminal callback observes the atomic pre-clear carry snapshot and standalone Won cleanup.");
        };
        PlaceForBasic(battle);
        Check(battle.Command(DeliveryAction.Attack, ++inputId, battle.Time, Vector2.right), "B04 standalone basic attack starts.");
        battle.Tick(.2, Vector2.zero);
        Check(callbacks == 1 && battle.State == DeliveryState.Won && !battle.Envelope,
            "B04 standalone victory still empties the envelope and emits one result.");
        var resultCopy = battle.Result.StoredAttack;
        int damage = resultCopy.Resend.damage; resultCopy.Resend.damage++;
        Check(battle.Result.StoredAttack.Resend.damage == damage, "B04 terminal carry result is a defensive snapshot.");
        battle.Deliver(); battle.Tick(1, Vector2.zero); battle.Close(); battle.Close();
        Check(callbacks == 1 && battle.Result.State == DeliveryState.Won && battle.Result.StoredAttack.SourceInstanceId == source,
            "B04 delivery and repeated close do not duplicate or replace the original terminal result.");
    }

    private static Vector2[] Spawns(DeliveryRegionEntry entry)
    {
        var points = new Vector2[entry.EnemyCount];
        for (int i = 0; i < points.Length; i++) points[i] = entry.Position + Vector2.right * (1.4f + i * .25f);
        return points;
    }

    private static DeliveryRegionEntry EnterLower(DeliveryRegionRun region)
    {
        Move(region, "WH_D01");
        return Move(region, "WH_D06");
    }

    private static void VerifyLowerCarryAndConsume()
    {
        var definition = DeliveryRegionDefinition.Load();
        var region = new DeliveryRegionRun(definition, 100);
        var adapter = new DeliveryRegionBattle(definition, region, Config());
        var entry = EnterLower(region);
        var token = region.CurrentToken;
        Check(!adapter.TryStartEncounter(entry, null) && !adapter.TryStartEncounter(entry, new[] { Vector2.zero }) &&
            !adapter.TryStartEncounter(entry, new[] { new Vector2(float.NaN, 0), Vector2.zero }),
            "B05 incomplete and invalid spawn fixtures cannot start the lower encounter.");
        Check(adapter.TryStartEncounter(entry, Spawns(entry)) && adapter.Battle.Enemies.Count == 2 &&
            adapter.Battle.PlayerPosition == entry.Position && adapter.Battle.Forward == entry.Facing && adapter.Battle.Health == 100,
            "B05 lower encounter creates its two actual enemies at the entry anchor and inward facing.");
        var battle = adapter.Battle;
        Check(!adapter.TryStartEncounter(entry, Spawns(entry)) && ReferenceEquals(adapter.Battle, battle),
            "B05 duplicate encounter-start callback cannot replace the live battle.");
        battle.Hurt(17);
        Check(adapter.TrySync(token) && region.Health == 83 && region.EncounterActive,
            "B05 actual battle damage synchronizes without prematurely clearing a room.");
        Absorb(battle);
        Check(adapter.TrySync(token) && region.StoredAttack != null, "B05 actual absorbed carry synchronizes while enemies remain alive.");
        long source = region.StoredAttack.SourceInstanceId;
        PlaceForBasic(battle);
        Check(adapter.TryCommand(token, DeliveryAction.Attack, ++inputId, battle.Time, Vector2.right) &&
            adapter.TryTick(token, .2, Vector2.zero), "B05 lower enemies are hit by an actual basic attack.");
        Check(battle.Enemies.TrueForAll(enemy => enemy.Health == 0) && battle.State == DeliveryState.Won &&
            region.RoomState("WH_LOWER").Cleared && !region.EncounterActive && region.Status == DeliveryRegionStatus.Exploring &&
            region.Health == 83 && region.StoredAttack.SourceInstanceId == source && !battle.Envelope,
            "B05 actual lower victory carries HP and unused skill before standalone Won cleanup.");
        Check(!adapter.TrySync(token) && !adapter.TryTick(token, 1, Vector2.zero) &&
            !adapter.TryCommand(token, DeliveryAction.Attack, ++inputId, battle.Time, Vector2.right),
            "B05 a completed room cannot continue ticking, issuing commands or applying its terminal result.");
        region.ReleaseDoorLatch(token, Vector2.zero);
        Check(region.TryBeginDoor(token, "WH_D06", new Vector2(0, 4), Guid.NewGuid(), out var exit) &&
            adapter.TrySuspendForDoor(exit) && adapter.Battle == null && region.TryCommitDoor(exit),
            "B05 a reserved exit detaches and closes the old battle before transition commit.");
        var revisit = Move(region, "WH_D06");
        Check(!revisit.RequiresEncounter && !adapter.TryStartEncounter(revisit, Array.Empty<Vector2>()) &&
            region.RoomState("WH_LOWER").EncounterStarts == 1 && region.Health == 83 && region.StoredAttack.SourceInstanceId == source,
            "B05 living fork-lower round trip preserves carry and spawns no second encounter.");
        var yard = Move(region, "WH_D07");
        Check(adapter.TryStartEncounter(yard, Spawns(yard)) && adapter.Battle.Health == 83 &&
            adapter.Battle.StoredAttack.SourceInstanceId == source && adapter.Battle.Time == 0 && adapter.Battle.Step == 0 &&
            !adapter.Battle.Queued && !adapter.Battle.Absorbing && !adapter.Battle.Resending,
            "B05 next encounter restores carry without old animation, movement or queued combat work.");
        var nextToken = region.CurrentToken;
        Check(!adapter.TryCommand(token, DeliveryAction.Special, ++inputId, 0, Vector2.right) &&
            !adapter.TryTick(token, 1, Vector2.right) && !adapter.TrySync(token),
            "B05 previous room token cannot send the stored skill or tick the new encounter.");
        battle.Restart(); battle.Hurt(100);
        Check(region.Health == 83 && region.EncounterActive && region.StoredAttack.SourceInstanceId == source,
            "B05 detached old battle terminal callbacks cannot alter the current encounter.");
        Check(adapter.TryCommand(nextToken, DeliveryAction.Special, ++inputId, 0, Vector2.right) &&
            region.StoredAttack == null && adapter.TryTick(nextToken, 1, Vector2.zero),
            "B05 actual resend consumes carry immediately and advances through the yard enemies.");
        Check(adapter.Battle.Enemies.TrueForAll(enemy => enemy.Health == 0) && region.RoomState("WH_YARD").Cleared &&
            region.StoredAttack == null && adapter.Battle.Result.StoredAttack == null,
            "B05 consuming the skill on the winning attack cannot resurrect it in the next carry snapshot.");
        adapter.Close();
        Check(region.Status == DeliveryRegionStatus.Closed && adapter.Battle == null,
            "B05 adapter close detaches the battle and closes the expedition.");
    }

    private static void VerifyFailureAndStaleCallbacks()
    {
        var definition = DeliveryRegionDefinition.Load();
        var region = new DeliveryRegionRun(definition, 100);
        var adapter = new DeliveryRegionBattle(definition, region, Config());
        var entry = EnterLower(region);
        Check(adapter.TryStartEncounter(entry, Spawns(entry)), "B06 starts the failure fixture.");
        var battle = adapter.Battle;
        var token = region.CurrentToken;
        Absorb(battle); adapter.TrySync(token);
        Check(adapter.TryCommand(token, DeliveryAction.Attack, 909, battle.Time, Vector2.right),
            "B06 starts an attack before a lethal interrupt.");
        Check(adapter.TryCommand(token, DeliveryAction.Attack, 910, battle.Time + battle.Config.followFrom, Vector2.right) && battle.Queued,
            "B06 queues a real second attack before the lethal interrupt.");
        battle.Hurt(100);
        Check(region.Status == DeliveryRegionStatus.Failed && region.Health == 0 && region.StoredAttack == null &&
            !region.RoomState("WH_LOWER").Cleared && !region.CompletionEligible,
            "B06 actual lethal battle event fails the expedition without a clear or carry.");
        Check(!battle.Queued && battle.Step == 0, "B06 lethal termination discards the pending second hit.");
        Check(!adapter.TrySync(token) && !adapter.TryTick(token, 1, Vector2.zero) &&
            !adapter.TryCommand(token, DeliveryAction.Special, ++inputId, battle.Time, Vector2.right),
            "B06 failed expedition rejects late combat work.");
        Guid oldRun = region.RunId;
        adapter.RestartNewRun();
        Check(region.RunId != oldRun && region.CurrentRoomId == "WH_ENTRY" && region.Health == 100 &&
            region.StoredAttack == null && adapter.Battle == null && !region.RoomState("WH_LOWER").Visited &&
            region.RoomState("WH_LOWER").EncounterStarts == 0,
            "B06 retry creates a fresh expedition and removes the failed battle.");
        battle.Restart(); battle.Hurt(100);
        Check(region.Status == DeliveryRegionStatus.Exploring && region.Health == 100 && !adapter.TrySync(token),
            "B06 stale failed-battle callbacks cannot damage the new expedition.");
        var next = EnterLower(region);
        Check(!adapter.TryStartEncounter(entry, Spawns(entry)) && adapter.TryStartEncounter(next, Spawns(next)) &&
            region.RoomState("WH_LOWER").EncounterStarts == 1 && !adapter.Battle.Envelope && !adapter.Battle.Queued,
            "B06 old entry callbacks cannot start or replace the new expedition's lower encounter.");
        Check(adapter.TryCommand(region.CurrentToken, DeliveryAction.Attack, 909, 0, Vector2.right),
            "B06 prior expedition input IDs do not suppress a fresh battle's input.");
        adapter.Close();
    }

    private static void VerifyRestoreEntry()
    {
        var stored = StoredFixture();
        int damage = stored.Resend.damage;
        var battle = new DeliveryRun(Config());
        Check(!battle.TryRestoreEntry(-1, stored) && !battle.TryRestoreEntry(0, stored) &&
            !battle.TryRestoreEntry(101, stored) && battle.Health == 100 && !battle.Envelope,
            "B03 invalid carry HP leaves the fresh battle unchanged.");
        Check(battle.TryRestoreEntry(73, stored) && battle.Health == 73 && battle.Envelope &&
            battle.StoredAttack.SourceInstanceId == stored.SourceInstanceId,
            "B03 fresh battle restores explicit HP and unused stored attack.");
        stored.Resend.damage += 500;
        Check(battle.StoredAttack.Resend.damage == damage,
            "B03 restoring carry data snapshots the caller's mutable DTO.");
        Check(!battle.TryRestoreEntry(100, null) && battle.Health == 73 && battle.Envelope,
            "B03 a restored entry cannot be restored twice.");
        var progressed = new DeliveryRun(Config());
        progressed.Tick(.01, Vector2.zero);
        Check(!progressed.TryRestoreEntry(50, null), "B03 a battle that advanced time rejects entry restore.");
        var hurt = new DeliveryRun(Config()); hurt.Hurt(1);
        Check(!hurt.TryRestoreEntry(50, null), "B03 an already damaged battle rejects entry restore.");
        var commanded = new DeliveryRun(Config());
        commanded.Command(DeliveryAction.Attack, ++inputId, 0, Vector2.right);
        Check(!commanded.TryRestoreEntry(50, null), "B03 a battle with active input rejects entry restore.");
        var empty = new DeliveryRun(Config());
        Check(empty.TryRestoreEntry(100, null) && !empty.Envelope,
            "B03 empty carry restoration is supported at full HP.");
    }

    private static void Check(bool result, string message)
    {
        if (!result) throw new InvalidOperationException("FAIL " + message);
        checks++;
        Debug.Log("PASS " + message);
    }

    private static DeliveryConfig Config()
    {
        var config = DeliveryConfig.Load();
        config.health = 100; config.enemyHealth = config.attackDamage; config.enemyGuard = 0;
        config.enemyRest = 100; config.playerSpawn = Vector2.zero;
        config.enemySpawn = new Vector2(2.4f, 0); config.initialForward = Vector2.right;
        return config;
    }

    private static DeliveryRegionEntry Move(DeliveryRegionRun region, string id)
    {
        var data = DeliveryRegionDefinition.Load();
        region.ReleaseDoorLatch(region.CurrentToken, Vector2.zero);
        Check(region.TryBeginDoor(region.CurrentToken, id, data.DoorCenter(data.Door(id).Side(region.CurrentRoomId)),
            Guid.NewGuid(), out var entry) && region.TryCommitDoor(entry), "B01 commits fixture door " + id);
        return entry;
    }

    private static DeliveryStoredAttack StoredFixture()
    {
        var battle = new DeliveryRun(Config());
        Absorb(battle);
        return battle.StoredAttack;
    }

    private static void Absorb(DeliveryRun battle)
    {
        var enemy = battle.Enemies[0];
        enemy.Position = battle.PlayerPosition + Vector2.right * 2.4f;
        battle.BeginEnemyAttack(enemy, Array.Find(battle.Config.attacks, value => value.absorbable).id, false);
        Check(battle.Command(DeliveryAction.Special, ++inputId, battle.Time + .1, Vector2.right) && battle.StoredAttack != null,
            "B02 obtains an unused stored attack through actual contact absorption.");
        battle.Tick(.5, Vector2.zero); battle.ReleaseSpecial();
    }

    private static void PlaceForBasic(DeliveryRun battle)
    {
        for (int i = 0; i < battle.Enemies.Count; i++)
        {
            var enemy = battle.Enemies[i];
            enemy.Position = battle.PlayerPosition + new Vector2(.7f + i * .1f, 0);
            enemy.Phase = DeliveryEnemyPhase.Rest; enemy.NextEvent = battle.Time + 100;
        }
    }
}
