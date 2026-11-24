using System;
using UnityEngine;

public static class DeliveryVerify
{
    private static int checks;
    private static long sequence;
    private static DeliveryConfig Config()
    {
        var config = DeliveryConfig.Load();
        config.enemyRest = 100;
        config.playerSpawn = new Vector2(-.65f, 0);
        config.enemySpawn = new Vector2(.45f, 0);
        config.enemyGuard = 0;
        config.enemyHealth = 1000;
        return config;
    }
    private static DeliveryRun Target(DeliveryConfig config = null)
    {
        var run = new DeliveryRun(config ?? Config());
        run.Trace += text => Debug.Log("TRACE " + text);
        return run;
    }
    private static bool Input(DeliveryRun run, DeliveryAction action, double time, Vector2 direction = default)
        => run.Command(action, ++sequence, time, direction);
    private static void Check(bool result, string text)
    {
        if (!result) throw new InvalidOperationException("FAIL " + text);
        checks++;
        Debug.Log("PASS " + text);
    }

    public static void Run()
    {
        checks = 0;
        sequence = 0;
        var run = Target();
        Input(run, DeliveryAction.Attack, 0);
        run.Tick(.129, Vector2.zero);
        Check(run.Enemies[0].Health == 1000 && run.Frame == 3, "C01 before contact has no damage, frame4.");
        run.Tick(.001, Vector2.zero);
        Check(run.Enemies[0].Health == 988 && run.Frame == 4, "C01 130ms impact1 frame5.");
        run.Tick(.3, Vector2.zero);
        Check(run.Step == 0 && run.Enemies[0].Health == 988, "C01 solo430ms single hit and recovered.");
        run = Target();
        Input(run, DeliveryAction.Attack, 0); Input(run, DeliveryAction.Attack, .15);
        run.Tick(.09, Vector2.zero);
        Check(run.Step == 2 && run.Frame == 0, "C02 link240ms enters shared pose once.");
        run.Tick(.095, Vector2.zero);
        Check(run.Frame == 3 && run.Enemies[0].Health == 976, "C02 impact2 at335ms frame4.");
        run.Tick(.3, Vector2.zero);
        Check(run.Step == 0, "C02 chain635ms ends.");
        foreach (double tap in new[] { .079, .08, .081, .239, .24, .241 })
        {
            run = Target(); Input(run, DeliveryAction.Attack, 0);
            bool accepted = Input(run, DeliveryAction.Attack, tap);
            run.Tick(.7, Vector2.zero);
            bool linked = tap >= .08 && tap <= .24;
            Check(accepted == linked && run.Enemies[0].Health == (linked ? 976 : 988), $"C03 tap={tap:F3} inclusive window.");
        }
        foreach (double end in new[] { .430, .635 })
        {
            run = Target(); Input(run, DeliveryAction.Attack, 0);
            if (end > .5) Input(run, DeliveryAction.Attack, .15);
            Check(Input(run, DeliveryAction.Attack, end) && run.Step == 1, $"C03 new1 at exact end={end}.");
        }
        run = Target(); Input(run, DeliveryAction.Attack, 0);
        long duplicateId = ++sequence;
        Check(run.Command(DeliveryAction.Attack, duplicateId, .10, Vector2.right) &&
            !run.Command(DeliveryAction.Attack, duplicateId, .11, Vector2.right), "C04 duplicate ID suppressed.");
        Check(!Input(run, DeliveryAction.Attack, .12), "C04 only one follow stored.");
        run.Tick(.3, Vector2.zero);
        Check(!Input(run, DeliveryAction.Attack, run.Time), "C04 no third step.");
        run.Tick(1, Vector2.zero);
        Check(run.Step == 0 && run.Enemies[0].Health == 976, "C04 holding input produces no automatic repeat.");
        foreach (double dodge in new[] { .129, .130, .131, .180 })
        {
            run = Target(); Input(run, DeliveryAction.Attack, 0); Input(run, DeliveryAction.Attack, .10);
            Input(run, DeliveryAction.Dodge, dodge); run.Tick(1, Vector2.zero);
            Check(run.Enemies[0].Health == (dodge > .130 ? 988 : 1000) && run.Step == 0 && !run.Queued,
                $"C05 dodge={dodge} cancels pending hit and follow.");
        }
        foreach (Vector2 direction in new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down, new Vector2(1, 1).normalized })
        {
            var cfg = Config(); cfg.playerSpawn = Vector2.zero; cfg.enemySpawn = direction;
            run = Target(cfg); Input(run, DeliveryAction.Attack, 0, direction); Input(run, DeliveryAction.Attack, .15);
            run.Tick(.5, Vector2.zero);
            Check(run.Enemies[0].Health == 976, $"C06 XZ direction={direction} both front hits.");
        }
        foreach (float distance in new[] { 1.19f, 1.20f, 1.21f })
        foreach (float angle in new[] { 59f, 60f, 61f, 180f })
        {
            var cfg = Config(); cfg.playerSpawn = Vector2.zero;
            cfg.enemySpawn = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * distance;
            run = Target(cfg); Input(run, DeliveryAction.Attack, 0, Vector2.right); run.Tick(.13, Vector2.zero);
            Check((run.Enemies[0].Health < 1000) == (distance <= 1.20f && angle <= 60), $"C07 range={distance} angle={angle}.");
        }
        run = Target(); run.Enemies[0].Position = new Vector2(3, 0); Input(run, DeliveryAction.Attack, 0);
        Input(run, DeliveryAction.Attack, .15); run.Enemies[0].Position = run.PlayerPosition + Vector2.right;
        run.Tick(.185, Vector2.zero);
        Check(run.Enemies[0].Health == 988, "C08 whiff first can link to current-position second hit.");
        run = Target(); Input(run, DeliveryAction.Attack, 0, Vector2.right);
        run.Tick(.1, Vector2.up); Input(run, DeliveryAction.Attack, .15, Vector2.up); run.Tick(.09, Vector2.up);
        Check(run.Step == 2 && run.AttackForward == Vector2.up && Math.Abs(run.PlayerPosition.y - .24 * 3 * .35) < .001,
            "C09 attack35percent movement and second start resamples forward.");
        foreach (double t in new[] { .100, .129, .130, .165, .305, .334, .335, .370 })
        {
            run = Target(); Input(run, DeliveryAction.Attack, 0);
            if (t >= .24) Input(run, DeliveryAction.Attack, .15);
            run.Tick(t - run.Time, Vector2.zero);
            int expected = t < .13 ? 3 : t < .165 ? 4 : t < .24 ? 5 : t < .335 ? 2 : t < .37 ? 3 : 4;
            Check(run.Frame == expected, $"C10 time={t:F3} step={run.Step} frame={run.Frame + 1}.");
        }
        foreach (double dt in new[] { 1d / 30, 1d / 60, .7 })
        {
            run = Target(); var other = run.AddEnemy(run.PlayerPosition + new Vector2(.8f, .2f)); other.Guard = 0;
            Input(run, DeliveryAction.Attack, 0); Input(run, DeliveryAction.Attack, .10);
            while (run.Time < .7) run.Tick(Math.Min(dt, .7 - run.Time), Vector2.zero);
            for (int repeat = 0; repeat < 10; repeat++) run.Tick(0, Vector2.zero);
            Check(run.Enemies[0].Health == 976 && other.Health == 976, $"C11 dt={dt:F3} every target once per attack.");
        }
        VerifyAbsorption();
        VerifyResend();
        Complete(false); Complete(true);
        run = Target(); run.Reinforced = true; Input(run, DeliveryAction.Attack, 0); run.Tick(.13, Vector2.zero);
        Check(run.Enemies[0].Health == 1000 - run.Config.attackDamage - run.Config.reinforcedBonus && run.Frame == 4,
            "C12 reinforced baton changes damage only, preserves contact time/frame.");
        run = Target();
        Check(!Input(run, DeliveryAction.Attack, double.NaN) && !Input(run, DeliveryAction.Attack, double.PositiveInfinity) && run.Time == 0,
            "Invalid input times cannot advance or hang a run.");
        foreach (var clip in DeliveryConfig.Load().clips) foreach (string path in clip.sprites)
        {
            var sprite = Resources.Load<Sprite>(path);
            Check(sprite != null && sprite.rect.size == new Vector2(640, 640) && Vector2.Distance(sprite.pivot, new Vector2(299, 74)) < .01,
                "ART047 pivot and 640x640 " + path);
        }
        Debug.Log($"DELIVERY VERIFY {checks} PASS");
    }

    private static DeliveryRun Charge(float distance = 2.4f, float lateral = 0)
    {
        var config = Config();
        config.playerSpawn = Vector2.zero;
        config.enemySpawn = new Vector2(distance, lateral);
        var run = Target(config);
        MarkCharge(run, run.Enemies[0]);
        return run;
    }

    private static void MarkCharge(DeliveryRun run, DeliveryEnemy enemy)
    {
        run.BeginEnemyAttack(enemy, "patrol-marked", false);
        enemy.ChargeHit = false;
        enemy.PhaseStarted = run.Time;
        enemy.NextEvent = run.Time + run.Config.FindAttack("patrol-marked").duration;
        enemy.ChargeFrom = enemy.Position;
        enemy.ChargeTo = enemy.Position + Vector2.left * run.Config.FindAttack("patrol-marked").distance;
    }

    private static DeliveryRun Store()
    {
        var run = Charge();
        Check(Input(run, DeliveryAction.Special, .1), "A09 contact lead100ms accepts absorption.");
        run.ReleaseSpecial();
        run.Tick(run.Config.absorbFlipSeconds, Vector2.zero);
        return run;
    }

    private static void VerifyAbsorption()
    {
        foreach (double time in new[] { .009, .010, .011, .025, .199, .200, .201 })
        {
            var run = Charge();
            bool accepted = Input(run, DeliveryAction.Special, time);
            bool expected = time >= .010 && time <= .200;
            Check(accepted == expected && run.Envelope == expected,
                $"A01/A02 190ms lead inclusive boundary at {time:F3}.");
            run.Tick(.4, Vector2.zero);
            Check(run.Health == (expected ? run.Config.health : run.Config.health - run.Config.FindAttack("patrol-marked").damage),
                $"A02/A08 contact damage occurs once unless absorbed at {time:F3}.");
        }
        foreach (float lateral in new[] { .39f, .40f, .41f })
        {
            var run = Charge(2.4f, lateral);
            run.Tick(.15, Vector2.zero);
            Check(!double.IsPositiveInfinity(run.ContactLead(run.Enemies[0])) == (lateral <= .4f),
                $"A03 swept relative contact includes tangent at offset {lateral:F2}.");
            Check(Input(run, DeliveryAction.Special, run.Time) == (lateral <= .4f),
                $"A03 absorption uses the same tangent boundary {lateral:F2}.");
        }
        foreach (int reason in new[] { 0, 1, 2 })
        {
            var run = Charge();
            var enemy = run.Enemies[0];
            if (reason == 0) run.BeginEnemyAttack(enemy, "patrol-ordinary", false);
            if (reason == 1) enemy.ChargeTo = enemy.Position + Vector2.right * 3.5f;
            if (reason == 2) enemy.Phase = DeliveryEnemyPhase.Warning;
            Check(!Input(run, DeliveryAction.Special, .1) && !run.Envelope && !run.Absorbing,
                $"A04/A05 reject ordinary, receding or warning reason={reason}.");
        }
        {
            var run = Charge();
            Check(!Input(run, DeliveryAction.Special, .005), "A07 early press rejects without a pending absorption.");
            Check(!Input(run, DeliveryAction.Special, .011), "A07 held early press cannot retry automatically.");
            run.ReleaseSpecial();
            Check(Input(run, DeliveryAction.Special, .011) && run.Envelope && run.Absorbing, "A07 a fresh tap 6ms after an early failure absorbs inside the contact window.");
            run.ReleaseSpecial();
            Check(!Input(run, DeliveryAction.Special, .012) && run.Envelope && !run.Resending, "A07 tapping during absorption keeps the stored dash.");
        }
        foreach (float space in new[] { .8f, .3f, 0 })
        {
            var run = Charge();
            run.Config.arena.x = space;
            Check(Input(run, DeliveryAction.Special, .1), $"A10 wall space={space} still absorbs.");
            run.Tick(.3, Vector2.zero);
            Check(Vector2.Distance(run.PlayerPosition, new Vector2(-space, 0)) < .001f && run.Envelope && run.Absorbing,
                $"A10 rear wall clips retreat to {space} without losing the held action.");
            run.Tick(.12, Vector2.zero);
            Check(!run.Absorbing && run.Envelope && run.Health == run.Config.health,
                $"A10 wall space={space} reaches held state after landing.");
        }
        foreach (double hurtAfter in new[] { .179, .180, .181 })
        {
            var run = Charge();
            Input(run, DeliveryAction.Special, .1);
            run.Tick(hurtAfter, Vector2.zero);
            Vector2 beforeHit = run.PlayerPosition;
            run.Hurt(1);
            bool protectedHit = hurtAfter < .180;
            Check(run.Health == run.Config.health - (protectedHit ? 0 : 1) && run.Envelope && run.Absorbing &&
                run.Flipping == protectedHit, $"A11 other damage at {hurtAfter:F3} respects180ms protection and420ms lock.");
            if (!protectedHit)
            {
                run.Tick(.01, Vector2.zero);
                Check(run.PlayerPosition == beforeHit, "A11 nonlethal hit ends retreat at the current ground point.");
            }
            run.ReleaseSpecial();
            Check(!Input(run, DeliveryAction.Special, run.Time), "A11 injury cannot unlock an early resend.");
        }
        {
            var run = Charge();
            Input(run, DeliveryAction.Special, .1);
            Check(!Input(run, DeliveryAction.Attack, .11) && !Input(run, DeliveryAction.Dodge, .12),
                "A09 absorption locks attacks and dodges without queuing them.");
            run.ReleaseSpecial();
            Check(!Input(run, DeliveryAction.Special, .519), "A14 extra tap before420ms is discarded.");
            run.Tick(.001, Vector2.zero);
            Check(!Input(run, DeliveryAction.Special, run.Time) && run.Envelope,
                "A14 held prelanding press cannot consume the stored action at landing.");
            run.ReleaseSpecial();
            Check(Input(run, DeliveryAction.Special, run.Time, Vector2.right) && !run.Envelope,
                "A14 release then new press after landing consumes one action.");
        }
        {
            var run = Charge();
            Input(run, DeliveryAction.Attack, 0); Input(run, DeliveryAction.Attack, .08);
            Check(Input(run, DeliveryAction.Special, .1) && run.Step == 0 && !run.Queued && run.Envelope,
                "A12 successful absorb cancels pending basic impact and second strike.");
            run.Tick(.6, Vector2.zero);
            Check(run.Enemies[0].Health == 1000, "A12 cancelled basic attack has no delayed damage.");
        }
        foreach (double time in new[] { .129, .130, .131 })
        {
            var run = Charge();
            Input(run, DeliveryAction.Attack, 0, Vector2.right);
            Check(Input(run, DeliveryAction.Special, time), $"A12 absorb accepted around basic contact at {time:F3}.");
            run.Tick(.1, Vector2.zero);
            Check(run.Enemies[0].Health == (time > .130 ? 988 : 1000) && run.Envelope,
                $"A12 absorb cancels only the unprocessed basic impact at {time:F3}.");
        }
        foreach (float otherDistance in new[] { 2f, 2.4f })
        {
            var run = Charge();
            var other = run.AddEnemy(Vector2.right * otherDistance);
            MarkCharge(run, other);
            long id = ++sequence;
            Check(run.Command(DeliveryAction.Special, id, .1, Vector2.zero) &&
                !run.Command(DeliveryAction.Special, id, .1, Vector2.zero),
                "A17 duplicate input ID cannot consume another approaching attack.");
            bool firstSelected = otherDistance == 2.4f;
            Check(run.Envelope && (run.Enemies[0].Phase == DeliveryEnemyPhase.Rest) == firstSelected &&
                (other.Phase == DeliveryEnemyPhase.Rest) != firstSelected,
                $"A17 earliest contact wins; equal contact uses stable enemy order at distance {otherDistance}.");
        }
        foreach (double dt in new[] { 1d / 30, 1d / 60, 1d / 120, .2 })
        {
            var run = Charge();
            while (run.Time < .1 - .0000001) run.Tick(Math.Min(dt, .1 - run.Time), Vector2.zero);
            Input(run, DeliveryAction.Special, .1);
            while (run.Time < .7 - .0000001) run.Tick(Math.Min(dt, .7 - run.Time), Vector2.zero);
            Check(run.Envelope && !run.Absorbing && run.Health == 100 && Math.Abs(run.PlayerPosition.x + .8) < .001,
                $"A18 absorption results are invariant at dt={dt:F5}.");
        }
        {
            var run = Charge();
            run.SetMovement(Vector2.left);
            Check(run.ContactLead(run.Enemies[0]) > .2, "A06 retreating player delays contact relative to a stationary player.");
            run.SetMovement(Vector2.right);
            Check(run.ContactLead(run.Enemies[0]) < .2, "A06 approaching player advances the same shared contact.");
            run.SetMovement(Vector2.up);
            run.Enemies[0].ChargeTo = run.Enemies[0].Position + Vector2.right;
            Check(double.IsPositiveInfinity(run.ContactLead(run.Enemies[0])), "A06 crossing away from the path has no false nearest-distance absorption.");
        }
        {
            var run = Store();
            run.ChangeRoom();
            Check(run.Envelope && !run.Absorbing && run.Step == 0, "A16 room transfer preserves one unused stored action.");
            run.Restart(); run.Tick(.1, Vector2.zero);
            Check(!run.Envelope && !run.Absorbing && run.PlayerPosition == run.Config.playerSpawn && run.Health == 100,
                "A16 restart clears held action, flip and prior movement.");
            Input(run, DeliveryAction.Attack, run.Time); run.Close(); run.Tick(1, Vector2.right);
            Check(run.State == DeliveryState.Closed && run.Step == 0 && !run.Envelope,
                "A16 close cancels delayed attacks and stored action.");
        }
        foreach (bool specialFirst in new[] { false, true })
        foreach (bool dodgeReady in new[] { false, true })
        {
            var run = Charge();
            if (!dodgeReady)
            {
                run.Enemies[0].Phase = DeliveryEnemyPhase.Rest;
                run.Enemies[0].NextEvent = 100;
                Input(run, DeliveryAction.Dodge, 0, Vector2.up);
                run.Tick(.3, Vector2.zero);
                run.Enemies[0].Position = run.PlayerPosition + Vector2.right * 2.4f;
                MarkCharge(run, run.Enemies[0]);
            }
            double at = run.Time + .1;
            var special = new DeliveryInput(DeliveryAction.Special, ++sequence, at, Vector2.zero);
            var dodge = new DeliveryInput(DeliveryAction.Dodge, ++sequence, at, Vector2.up);
            var attack = new DeliveryInput(DeliveryAction.Attack, ++sequence, at, Vector2.right);
            run.CommandBatch(specialFirst ? new[] { special, attack, dodge } : new[] { dodge, attack, special });
            Check(run.Dodging == dodgeReady && run.Absorbing != dodgeReady && run.Envelope != dodgeReady && run.Step == 0,
                $"A13 batch priority independent of callback order specialFirst={specialFirst} dodgeReady={dodgeReady}.");
        }
        foreach (int transition in new[] { 0, 1, 2, 3 })
        {
            var run = Charge();
            Input(run, DeliveryAction.Special, .1);
            run.Tick(.19, Vector2.zero);
            Vector2 current = run.PlayerPosition;
            if (transition == 0) run.ChangeRoom();
            if (transition == 1) run.Restart();
            if (transition == 2) run.Close();
            if (transition == 3) run.Hurt(999);
            run.Tick(.1, Vector2.zero);
            Check(!run.Absorbing && !run.Flipping && (transition == 0 ? run.Envelope && run.PlayerPosition == current : !run.Envelope),
                $"A16 active flip is cancelled safely by room/restart/close/death transition={transition}.");
        }
    }

    private static void VerifyResend()
    {
        var run = Store();
        Check(Input(run, DeliveryAction.Special, run.Time, Vector2.right), "A15 stored action starts a single resend.");
        run.Tick(.18, Vector2.zero);
        int afterFirst = run.Enemies[0].Health;
        Check(afterFirst == 1000 - run.Config.FindResend("patrol-dash").damage, "A15 first resend deals configured damage once.");
        run.Hurt(1); run.Tick(.01, Vector2.zero);
        Check(run.Resending && run.Enemies[0].Health == afterFirst, "A15 damage during resend preserves target hit history.");
        run.ReleaseSpecial();
        Check(!Input(run, DeliveryAction.Special, run.Time), "A15 another press during resend cannot duplicate it.");
        Input(run, DeliveryAction.Dodge, run.Time, Vector2.up);
        run.Tick(1, Vector2.zero);
        Check(!run.Envelope && run.Enemies[0].Health == afterFirst, "A15 dodge cancellation has no envelope refund or second hit.");

        run = Store();
        Input(run, DeliveryAction.Special, run.Time, Vector2.right);
        run.Tick(.02, Vector2.zero);
        Vector2 roomEntry = run.PlayerPosition;
        run.ChangeRoom();
        run.Enemies[0].Position = roomEntry + Vector2.right * .3f;
        run.Tick(.05, Vector2.zero);
        Check(!run.Resending && !run.Envelope && run.PlayerPosition == roomEntry && run.Enemies[0].Health == 1000,
            "A16 room transfer cancels old resend movement and damage.");
    }
    private static void Complete(bool special)
    {
        var run = Target(DeliveryConfig.Load());
        int dodges = 0, resends = 0;
        for (int frame = 0; frame < 24000 && run.State == DeliveryState.Battle; frame++)
        {
            var enemy = run.Enemies[0];
            Vector2 toEnemy = enemy.Position - run.PlayerPosition;
            run.SetMovement(Vector2.zero);
            run.ReleaseSpecial();
            if (special && !run.Absorbing && (run.Envelope || enemy.Marked && run.ContactLead(enemy) <= .1))
            {
                bool sending = run.Envelope;
                if (Input(run, DeliveryAction.Special, run.Time, toEnemy) && sending) resends++;
            }
            if ((!special || !enemy.Marked) && enemy.Phase == DeliveryEnemyPhase.Warning &&
                run.Time - enemy.PhaseStarted > .6 && run.CanDodge)
            { Input(run, DeliveryAction.Dodge, run.Time, new Vector2(-toEnemy.y, toEnemy.x)); dodges++; }
            if (enemy.Phase == DeliveryEnemyPhase.Rest && toEnemy.magnitude < run.Config.range)
                Input(run, DeliveryAction.Attack, run.Time, toEnemy);
            run.Tick(.01, enemy.Phase == DeliveryEnemyPhase.Rest && toEnemy.magnitude > .8f ? toEnemy.normalized : Vector2.zero);
        }
        Check(run.State == DeliveryState.Won && (special ? resends > 0 : dodges > 0),
            $"C12/C13 complete path special={special} health={run.Health} dodges={dodges} resends={resends} t={run.Time:F2}.");
        run.Deliver(); Check(run.State == DeliveryState.Delivered, "C12 first delivery progress.");
    }
}
