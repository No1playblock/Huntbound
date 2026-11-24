using System;
using UnityEngine;

public static class DeliveryBossVerify
{
    private static int checks;
    private static long inputId;

    public static void Run()
    {
        checks = 0; inputId = 0;
        VerifyDataAndPattern();
        VerifyPulse();
        VerifyEvasion();
        VerifyGuardComparison();
        Debug.Log($"DELIVERY BOSS VERIFY {checks} PASS");
    }

    private static void Reject(Action<DeliveryConfig> change, string reason)
    {
        var config = BossConfig(); change(config); bool rejected = false;
        try { config.ValidateAttackData(); } catch (ArgumentException) { rejected = true; }
        Check(rejected, "BOSS00 rejects " + reason);
    }

    private static void VerifyDataAndPattern()
    {
        var config = BossConfig();
        var pulse = config.FindAttack("supervisor-pulse"); var dash = config.FindAttack("supervisor-dash");
        Check(pulse.kind == "pulse" && !pulse.absorbable && string.IsNullOrEmpty(pulse.resendId) && pulse.radius == 2 &&
            pulse.warningSeconds == .9f && pulse.damage == 18 && dash.kind == "dash" && dash.absorbable &&
            config.enemyHealth == 120 && config.enemyGuard == 48,
            "BOSS00 registered supervisor uses HP120 guard48, a red radius2 pulse and an absorbable dash.");
        Check(Array.TrueForAll(DeliveryConfig.Load().attacks, value => value.kind == "dash"),
            "BOSS00 first-delivery attacks remain dash-only.");
        Reject(value => value.FindAttack("supervisor-pulse").radius = 0, "zero pulse radius");
        Reject(value => value.FindAttack("supervisor-pulse").radius = float.NaN, "nonfinite pulse radius");
        Reject(value => value.FindAttack("supervisor-pulse").absorbable = true, "absorbable pulse");
        Reject(value => value.FindAttack("supervisor-pulse").resendId = "patrol-dash", "pulse with a resend definition");
        pulse.width = 0; config.ValidateAttackData();
        Check(pulse.width == 0, "BOSS00 pulse geometry does not require a dash width.");
        config.playerSpawn = new Vector2(-5, 3); config.enemySpawn = new Vector2(5, -3); config.enemyRest = .1f;
        var run = new DeliveryRun(config);
        string[] expected = { "supervisor-pulse", "supervisor-dash", "supervisor-pulse", "supervisor-dash" };
        long last = 0; int index = 0;
        for (int i = 0; i < 3000 && index < expected.Length; i++)
        {
            run.Tick(.01, Vector2.zero); var attack = run.Enemies[0].Attack;
            if (attack == null || attack.Id == last) continue;
            last = attack.Id;
            Check(attack.Definition.id == expected[index], "BOSS00 actual automatic pattern alternates at instance " + index);
            index++;
        }
        Check(index == expected.Length, "BOSS00 automatic simulation reaches four alternating attack instances.");
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException("FAIL " + message);
        checks++; Debug.Log("PASS " + message);
    }

    private static DeliveryConfig BossConfig()
    {
        var config = DeliverySupervisorConfig.Load().ApplyTo(DeliveryConfig.Load());
        config.enemyHealth = 120; config.enemyGuard = 48; config.health = 100; config.arena = new Vector2(6, 4);
        return config;
    }

    private static DeliveryRun Pulse(float distance, out DeliveryEnemy enemy, float radius = 2)
    {
        var config = BossConfig();
        config.FindAttack("supervisor-pulse").radius = radius;
        config.playerSpawn = new Vector2(distance, 0); config.enemySpawn = Vector2.zero; config.enemyRest = 100;
        var run = new DeliveryRun(config);
        enemy = run.Enemies[0];
        run.BeginEnemyAttack(enemy, "supervisor-pulse");
        return run;
    }

    private static void VerifyPulse()
    {
        foreach (float distance in new[] { 1.999f, 2f, 2.001f })
        {
            var run = Pulse(distance, out var enemy);
            double warning = enemy.Attack.Definition.warningSeconds;
            Check(double.IsPositiveInfinity(run.ContactLead(enemy)) && run.AbsorbCandidate == null,
                "BOSS01 pulse has no dash contact candidate at radius " + distance);
            run.Tick(warning - .001, Vector2.zero);
            Check(run.Health == 100, "BOSS01 pulse cannot deal damage before the warning ends at radius " + distance);
            run.Tick(.001, Vector2.zero);
            int expected = distance <= 2 ? 82 : 100;
            Check(run.Health == expected && enemy.Position == Vector2.zero,
                "BOSS01 warning boundary applies fixed-center radius damage without moving the boss: " + distance);
            run.Tick(1, Vector2.zero);
            Check(run.Health == expected, "BOSS01 pulse deals one hit per attack instance at radius " + distance);
        }
        var fixedCenter = Pulse(1, out var moved);
        Vector2 center = moved.ChargeFrom;
        moved.Position = new Vector2(4, 0);
        fixedCenter.Tick(moved.Attack.Definition.warningSeconds, Vector2.zero);
        Check(fixedCenter.Health == 82 && moved.ChargeFrom == center && moved.Position == new Vector2(4, 0),
            "BOSS02 warning center remains fixed even if its owner's current position changes.");
        var special = Pulse(1, out var red);
        Check(!special.Command(DeliveryAction.Special, ++inputId, red.Attack.Definition.warningSeconds, Vector2.left),
            "BOSS02 special cannot absorb a pulse at the exact impact boundary.");
        special.Tick(0, Vector2.zero);
        Check(!special.Envelope && !red.Attack.Cancelled && special.Health == 82,
            "BOSS02 failed special neither stores nor cancels the red pulse.");
        var large = Pulse(1, out _);
        large.Tick(4, Vector2.zero);
        Check(large.Health == 82, "BOSS02 a large delta resolves the pulse once without skipping or repeating damage.");
        foreach (double delta in new[] { 1d / 30, 1d / 60, 1d / 120, .2 })
        {
            var split = Pulse(1, out _);
            while (split.Time < 2) split.Tick(Math.Min(delta, 2 - split.Time), Vector2.zero);
            Check(split.Health == 82, "BOSS02 pulse health is invariant at delta " + delta);
        }
    }

    private static void VerifyEvasion()
    {
        var escaped = Pulse(1.9f, out var enemy);
        escaped.Tick(enemy.Attack.Definition.warningSeconds, Vector2.right);
        Check(escaped.PlayerPosition.x > 2 && escaped.Health == 100,
            "BOSS03 walking outside the actual radius during warning avoids pulse damage.");
        var exact = Pulse(1, out var exactEnemy);
        double impact = exactEnemy.Attack.Definition.warningSeconds;
        Check(exact.Command(DeliveryAction.Dodge, ++inputId, impact, Vector2.right),
            "BOSS03 dodge input is accepted at the exact pulse impact boundary.");
        exact.Tick(0, Vector2.zero);
        Check(exact.Health == 100, "BOSS03 exact-time dodge precedes pulse damage.");
        var expired = Pulse(1, out var expiredEnemy, 10);
        expired.Command(DeliveryAction.Dodge, ++inputId,
            expiredEnemy.Attack.Definition.warningSeconds - expired.Config.dodgeDuration, Vector2.zero);
        expired.Tick(expired.Config.dodgeDuration, Vector2.zero);
        Check(!expired.Dodging && expired.Health == 82,
            "BOSS03 pulse at the exact dodge expiration is no longer protected inside an oversized test radius.");
        var late = Pulse(1, out var lateEnemy);
        late.Command(DeliveryAction.Dodge, ++inputId, lateEnemy.Attack.Definition.warningSeconds + .001, Vector2.right);
        Check(late.Health == 82, "BOSS03 a dodge after the pulse cannot erase already applied damage.");
    }

    private static void Basic(DeliveryRun run)
    {
        run.Enemies[0].Position = run.PlayerPosition + Vector2.right * .7f;
        Check(run.Command(DeliveryAction.Attack, ++inputId, run.Time, Vector2.right), "BOSS04 basic hit begins.");
        run.Tick(run.Config.clips[0].duration + .01, Vector2.zero);
    }

    private static void VerifyGuardComparison()
    {
        var config = BossConfig(); config.enemyRest = 100; config.playerSpawn = Vector2.zero; config.enemySpawn = Vector2.right * .7f;
        var ordinary = new DeliveryRun(config);
        for (int i = 0; i < 4; i++) Basic(ordinary);
        Check(ordinary.Enemies[0].Guard == 0 && ordinary.Enemies[0].Health == 120,
            "BOSS04 four actual basic hits remove guard48 without spilling into HP.");
        for (int i = 0; i < 10; i++) Basic(ordinary);
        Check(ordinary.State == DeliveryState.Won, "BOSS04 ten further basic hits defeat supervisor HP120.");
        var returned = new DeliveryRun(config);
        returned.Enemies[0].Position = Vector2.right * 2.4f;
        var source = returned.BeginEnemyAttack(returned.Enemies[0], "supervisor-dash", false);
        Check(returned.Command(DeliveryAction.Special, ++inputId, .1, Vector2.right) && returned.Envelope && source.Cancelled,
            "BOSS04 actual supervisor dash can be absorbed and cancels its source.");
        returned.Tick(.5, Vector2.zero); returned.ReleaseSpecial();
        Check(returned.Command(DeliveryAction.Special, ++inputId, returned.Time, Vector2.right) && !returned.Envelope,
            "BOSS04 actual stored supervisor dash sends once after landing.");
        returned.Tick(returned.ActiveResend.duration + .01, Vector2.zero);
        Check(returned.Enemies[0].Guard == 24 && returned.Enemies[0].Health == 120,
            "BOSS04 one actual resend removes guard24 exactly once.");
        Basic(returned); Basic(returned);
        Check(returned.Enemies[0].Guard == 0 && returned.Enemies[0].Health == 120,
            "BOSS04 resend plus two basic hits removes guard48.");
        for (int i = 0; i < 10; i++) Basic(returned);
        Check(returned.State == DeliveryState.Won && returned.Result.StoredAttack == null,
            "BOSS04 resend route defeats the same HP120 without restoring consumed carry.");
    }
}
