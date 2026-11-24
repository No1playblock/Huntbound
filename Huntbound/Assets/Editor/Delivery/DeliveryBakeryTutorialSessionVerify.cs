using System;
using UnityEditor;
using UnityEngine;

// In-memory rule fixtures; deliberately not a human input, real-layout difficulty, or view verification.
public static class DeliveryBakeryTutorialSessionVerify
{
    [MenuItem("Tools/Delivery/Verify Bakery Tutorial Session")]
    public static void Execute() => Debug.Log("Bakery session: " + Verify() + " checks passed (rule fixtures; no Play/save).");

    public static int Verify()
    {
        int checks = 0;
        void Check(bool pass, string label) { if (!pass) throw new InvalidOperationException(label); checks++; }
        var content = DeliveryBakeryTutorialLoader.Load();
        var definition = content.Definition;
        var session = new DeliveryBakeryTutorialSession(content);
        var firstRoom = content.Room(definition.startRoomId);
        var token = session.CurrentToken;
        Check(session.Run.Enemies.Count == 1 && session.EncounterActive && session.CurrentRoomId == definition.startRoomId, "first combat starts immediately");
        Check(!session.IsDoorOpen(session.NextDoor.id) && !session.TryComplete(token), "first door/completion locked");
        var firstEnemy = firstRoom.encounter.enemies[0];
        var firstConfig = content.CreateEnemyConfig(firstRoom.id, firstEnemy.id);
        Check(session.Run.Enemies[0].Health == firstConfig.enemyHealth && session.Run.Enemies[0].Guard == firstConfig.enemyGuard &&
            session.Run.Enemies[0].MaxHealth == firstConfig.enemyHealth, "first stats/max HP");
        double delay = firstEnemy.initialDelaySeconds;
        session.Step(token, delay - .001, Vector2.zero);
        Check(session.Run.Enemies[0].Phase == DeliveryEnemyPhase.Rest, "first warning not early");
        session.Step(token, .001, Vector2.zero);
        Check(session.Run.Enemies[0].Phase == DeliveryEnemyPhase.Warning, "first warning starts at data delay");
        session.RestartNewRun(); token = session.CurrentToken;
        session.Run.Hurt(7); // Controlled carry fixture, not an enemy/difficulty result.
        var enemy = session.Run.Enemies[0];
        enemy.Position = session.Run.PlayerPosition + Vector2.right;
        string marked = Array.Find(session.Run.Config.attacks, a => a.absorbable)?.id;
        if (marked == null) throw new InvalidOperationException("Fixture requires a marked attack from data.");
        session.Run.BeginEnemyAttack(enemy, marked, false);
        Check(session.Run.AbsorbAvailable, "real absorb candidate in controlled fixture");
        Check(session.Command(token, DeliveryAction.Special, 1, session.Run.Time, Vector2.right), "absorb accepted");
        session.Step(token, session.Run.Config.absorbFlipSeconds + .01, Vector2.zero);
        Check(session.Run.Envelope, "carry fixture has stored attack");
        WinFixture(session);
        Check(session.IsCleared(firstRoom.id) && session.Run.NavigationOnly && session.Run.Health == firstConfig.health - 7 && session.Run.Envelope,
            "actual winning result carries HP and stored attack to navigation");
        Check(session.Run.Step == 0 && !session.Run.Queued && session.Run.Projectiles.Count == 0, "clear removes attack queues/projectiles");
        var nav = session.Run;
        var stored = nav.StoredAttack;
        int damage = stored.Resend.damage;
        var door = session.NextDoor;
        Check(!session.TryEnterDoor(token, door.id, Guid.NewGuid()), "cannot enter remotely");
        WalkToDoor(session);
        var request = Guid.NewGuid();
        Check(session.TryEnterDoor(token, door.id, request), "first forward door accepted");
        Check(!session.TryEnterDoor(token, door.id, request) && !session.Command(token, DeliveryAction.Attack, 20, 0, Vector2.right), "stale door/input rejected");
        Check(session.Run.Enemies.Count == 2 && session.Health == firstConfig.health - 7 && session.Run.Envelope && nav.State == DeliveryState.Closed,
            "second room count/HP/carry and old Run closed");
        stored.Resend.damage++;
        Check(session.Run.StoredAttack.Resend.damage == damage, "carry is a copied value across rooms");
        var second = session.CurrentRoom;
        for (int i = 0; i < second.encounter.enemies.Length; i++)
        {
            var spawn = second.encounter.enemies[i];
            var config = content.CreateEnemyConfig(second.id, spawn.id);
            Check(session.Run.Enemies[i].Health == config.enemyHealth && session.Run.Enemies[i].Guard == config.enemyGuard &&
                session.Run.Enemies[i].MaxHealth == config.enemyHealth && session.Run.Enemies[i].Position == spawn.position &&
                session.Run.Enemies[i].NextEvent == spawn.initialDelaySeconds && session.RuntimeEnemyId(spawn.id) == session.Run.Enemies[i].Id,
                "second room independently initialized " + i);
        }
        token = session.CurrentToken;
        Check(!session.IsDoorOpen(session.NextDoor.id) && !session.TryEnterDoor(token, session.NextDoor.id, Guid.NewGuid()), "second door locked while alive");
        // Keep one enemy alive to prove partial clear does not open the door.
        session.Run.Enemies[0].Health = 0;
        session.Step(token, 0, Vector2.zero);
        Check(!session.IsDoorOpen(session.NextDoor.id) && !session.IsCleared(second.id), "one of two is not a room clear");
        WinFixture(session);
        Check(!session.CompletionEligible && !session.TryComplete(token), "second clear is not final completion");
        WalkToDoor(session); door = session.NextDoor;
        Check(!session.TryEnterDoor(token, door.id, request), "same request ID cannot cross a later door");
        Check(session.TryEnterDoor(token, door.id, Guid.NewGuid()), "boss door accepted after second clear");
        var boss = session.CurrentRoom.encounter.enemies[0];
        var bossConfig = content.CreateEnemyConfig(session.CurrentRoomId, boss.id);
        Check(session.Run.Enemies.Count == 1 && session.Run.Enemies[0].MaxHealth == bossConfig.enemyHealth &&
            session.Run.Enemies[0].Guard == bossConfig.enemyGuard && session.Run.Enemies[0].NextEvent == boss.initialDelaySeconds, "boss stats/count/delay");
        Check(!session.CompletionEligible && !session.TryComplete(session.CurrentToken), "boss arrival has no completion eligibility");
        WinFixture(session); token = session.CurrentToken;
        Check(session.CompletionEligible && session.Status == DeliveryBakeryTutorialStatus.Exploring && session.NextDoor == null, "boss clear waits for explicit completion");
        Check(session.TryComplete(token) && !session.TryComplete(token) && session.Status == DeliveryBakeryTutorialStatus.Completed &&
            session.Run.StoredAttack == null && session.LastBattleResult == null && session.Run.State == DeliveryState.Closed, "complete exactly once and clean carry");
        session.RestartNewRun(); var restarted = session.CurrentToken;
        Check(restarted.RunId != token.RunId && session.Run.Enemies.Count == 1 && session.Health == session.MaxHealth && !session.Run.Envelope &&
            !session.IsCleared(firstRoom.id), "new expedition resets first room/HP/carry/clears");
        session.Run.Hurt(int.MaxValue); session.Step(restarted, 0, Vector2.zero);
        Check(session.Status == DeliveryBakeryTutorialStatus.Failed && !session.CompletionEligible && !session.TryComplete(restarted), "failure cannot complete");
        session.RestartNewRun();
        Check(session.Run.Enemies.Count == 1 && session.Health == session.MaxHealth && !session.Run.Envelope &&
            !session.Command(restarted, DeliveryAction.Attack, 1, 0, Vector2.right), "failure restart resets and rejects old token");
        session.Close();
        Check(session.Status == DeliveryBakeryTutorialStatus.Closed && session.Run.State == DeliveryState.Closed &&
            !session.Step(session.CurrentToken, 0, Vector2.zero), "close stops session");
        return checks;
    }

    private static void WinFixture(DeliveryBakeryTutorialSession session)
    {
        // Exercise real Attack/Damage/Finished; simplify target geometry/HP only for state-machine verification.
        foreach (var enemy in session.Run.Enemies)
        {
            if (enemy.Health <= 0) continue;
            enemy.Position = session.Run.PlayerPosition + Vector2.right * .25f;
            enemy.Guard = 0; enemy.Health = 1;
            enemy.Phase = DeliveryEnemyPhase.Rest; enemy.NextEvent = session.Run.Time + 1000;
        }
        var token = session.CurrentToken;
        session.Command(token, DeliveryAction.Attack, 1000, session.Run.Time, Vector2.right);
        session.Step(token, session.Run.Config.clips[0].ImpactTime + .001, Vector2.zero);
        if (!session.Run.NavigationOnly) throw new InvalidOperationException("Winning fixture did not reach clear navigation.");
    }
    private static void WalkToDoor(DeliveryBakeryTutorialSession session)
    {
        var definition = DeliveryBakeryTutorialLoader.Load().Definition;
        var side = DeliveryRegionDefinition.Direction(session.NextDoor.sideA);
        var target = new Vector2(side.x * definition.arena.x, side.y * definition.arena.y);
        for (int i = 0; i < 200 && !session.AtNextDoor(); i++)
            session.Step(session.CurrentToken, .02, (target - session.Run.PlayerPosition).normalized);
        if (!session.AtNextDoor()) throw new InvalidOperationException("Door movement fixture timed out.");
    }
}
