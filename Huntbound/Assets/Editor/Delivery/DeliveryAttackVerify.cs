using System;
using UnityEngine;

public static class DeliveryAttackVerify
{
    private static int checks;
    private static long sequence;

    public static void Run()
    {
        checks = 0;
        sequence = 0;
        VerifyRegistration();
        VerifyCandidates();
        VerifySnapshotsAndConsumption();
        VerifyOtherAttackDamage();
        VerifyFrameRates();
        Debug.Log($"DELIVERY ATTACK VERIFY {checks} PASS");
    }

    private static DeliveryConfig Config()
    {
        var config = DeliveryConfig.Load();
        config.playerSpawn = Vector2.zero;
        config.enemySpawn = Vector2.right * 2.4f;
        config.enemyRest = 100;
        config.enemyHealth = 1000;
        config.enemyGuard = 0;
        return config;
    }

    private static DeliveryRun Start(DeliveryConfig config = null)
    {
        var run = new DeliveryRun(config ?? Config());
        run.Trace += message => Debug.Log("ATTACK TRACE " + message);
        return run;
    }

    private static DeliveryAttackDefinition Definition(DeliveryConfig config, bool absorbable) =>
        Array.Find(config.attacks, attack => attack.absorbable == absorbable);

    private static DeliveryAttackInstance Charge(DeliveryRun run, DeliveryEnemy enemy, bool absorbable) =>
        run.BeginEnemyAttack(enemy, Definition(run.Config, absorbable).id, false);

    private static bool Special(DeliveryRun run, double time, Vector2 direction = default) =>
        run.Command(DeliveryAction.Special, ++sequence, time, direction);

    private static void Check(bool result, string message)
    {
        if (!result) throw new InvalidOperationException("FAIL " + message);
        checks++;
        Debug.Log("PASS " + message);
    }

    private static void VerifyRegistration()
    {
        var original = DeliveryConfig.Load();
        Check(original.absorbLeadSeconds == .19f && original.absorbRetrySeconds == 0,
            "D01 first-room190ms absorption and zero retry remain configured.");
        Check(Array.Exists(original.attacks, attack => attack.absorbable) &&
            Array.Exists(original.attacks, attack => !attack.absorbable),
            "D01 both purple and red attack definitions are registered.");
        Reject(config => config.attacks[1].id = config.attacks[0].id, "duplicate attack ID");
        Reject(config => config.attacks[0].id = "", "blank attack ID");
        Reject(config => config.enemyPattern[0] = "verification-unknown-attack", "missing pattern reference");
        Reject(config => config.enemyPattern = Array.Empty<string>(), "empty enemy pattern");
        Reject(config => Definition(config, true).resendId = "verification-unknown-resend", "missing resend reference");
        Reject(config => Definition(config, true).resendId = "", "absorbable attack without resend");
        Reject(config => config.attacks[0].kind = "verification-unsupported", "unsupported attack geometry");
        Reject(config => config.attacks[0].duration = -1, "negative attack duration");
        Reject(config => config.attacks[0].width = 0, "zero attack width");
        Reject(config => config.attacks[0].distance = -1, "negative attack distance");
        Reject(config => Definition(config, true).signalStyleId = "danger", "purple attack with a red signal");
        Reject(config => Definition(config, false).resendId = config.resends[0].id, "red attack with a stored resend");
        Reject(config => config.resends[0].kind = "verification-unsupported", "unsupported resend geometry");
        Reject(config => config.resends[0].duration = 0, "zero resend duration");
        Reject(config => config.resends[0].width = -1, "negative resend width");
        Reject(config =>
        {
            var duplicate = JsonUtility.FromJson<DeliveryResendDefinition>(JsonUtility.ToJson(config.resends[0]));
            config.resends = new[] { config.resends[0], duplicate };
        }, "duplicate resend ID");
        var nonfinite = DeliveryConfig.Load();
        nonfinite.attacks[0].duration = float.PositiveInfinity;
        bool rejectedNonfinite = false;
        try { nonfinite.ValidateAttackData(); }
        catch (ArgumentException) { rejectedNonfinite = true; }
        Check(rejectedNonfinite, "D02 attack registration rejects nonfinite timing before execution.");
    }

    private static void Reject(Action<DeliveryConfig> mutate, string reason)
    {
        var config = DeliveryConfig.Load();
        mutate(config);
        bool rejected = false;
        try { DeliveryConfig.Parse(JsonUtility.ToJson(config)); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected, "D02 invalid attack registration rejects " + reason + ".");
    }

    private static void VerifyCandidates()
    {
        var run = Start();
        var first = Charge(run, run.Enemies[0], true);
        var secondOwner = run.AddEnemy(Vector2.right * 2.7f);
        var second = Charge(run, secondOwner, true);
        var redOwner = run.AddEnemy(Vector2.right * 1.9f);
        var red = Charge(run, redOwner, false);
        run.Tick(.1, Vector2.zero);
        var displayed = run.AbsorbCandidate;
        Check(ReferenceEquals(displayed, first) && first.Id != second.Id && second.Id != red.Id,
            "D03 earliest purple instance is the shared candidate although red contact is earlier.");
        Check(Special(run, run.Time), "D03 special accepts the displayed purple candidate.");
        Check(first.Cancelled && !second.Cancelled && !red.Cancelled &&
            run.StoredAttack?.SourceInstanceId == first.Id,
            "D03 only the selected original instance is cancelled and stored.");
        Check(run.AbsorbCandidate == null, "D03 stored-slot and flip states hide another absorption candidate.");

        run = Start();
        first = Charge(run, run.Enemies[0], true);
        secondOwner = run.AddEnemy(Vector2.right * 2.4f);
        second = Charge(run, secondOwner, true);
        run.Tick(.1, Vector2.zero);
        Check(ReferenceEquals(run.AbsorbCandidate, first) && first.OwnerId < second.OwnerId,
            "D04 equal-contact purple instances use stable owner ordering.");
        long input = ++sequence;
        Check(run.Command(DeliveryAction.Special, input, run.Time, Vector2.zero) &&
            !run.Command(DeliveryAction.Special, input, run.Time, Vector2.zero) &&
            first.Cancelled && !second.Cancelled,
            "D04 duplicate input cannot absorb a second concurrent instance.");

        run = Start();
        var ordinary = Charge(run, run.Enemies[0], false);
        run.Tick(.1, Vector2.zero);
        Check(run.AbsorbCandidate == null && !Special(run, run.Time) &&
            !ordinary.Cancelled && run.StoredAttack == null,
            "D05 a red attack remains dangerous and cannot enter the stored slot.");

        run = Start();
        first = Charge(run, run.Enemies[0], true);
        run.Tick(.1, Vector2.zero);
        Check(ReferenceEquals(run.AbsorbCandidate, first), "D05 initial displayed candidate references the live instance.");
        ordinary = Charge(run, run.Enemies[0], false);
        Check(first.Completed && run.AbsorbCandidate == null && !Special(run, run.Time) && !ordinary.Cancelled,
            "D05 replacing a pattern invalidates the old purple candidate before special is evaluated.");
        run = Start();
        first = Charge(run, run.Enemies[0], true);
        run.Tick(.1, Vector2.zero);
        run.Enemies[0].Health = 0;
        Check(run.AbsorbCandidate == null, "D05 a dead owner immediately leaves the shared candidate query.");
        run.Restart();
        var fresh = Charge(run, run.Enemies[0], true);
        Check(fresh.Id != first.Id && fresh.Generation != first.Generation,
            "D05 restart creates a fresh attack identity and generation.");
    }

    private static void VerifySnapshotsAndConsumption()
    {
        var run = Start();
        var configured = Definition(run.Config, true);
        var original = Charge(run, run.Enemies[0], true);
        int damage = original.Definition.damage;
        float width = original.Definition.width;
        configured.absorbable = false;
        configured.damage += 99;
        configured.width += 2;
        Check(original.Definition.absorbable && original.Definition.damage == damage &&
            original.Definition.width == width,
            "D06 running attack owns a definition snapshot independent of later configuration edits.");
        run.Tick(.1, Vector2.zero);
        Check(ReferenceEquals(run.AbsorbCandidate, original) && Special(run, run.Time),
            "D06 the snapshot keeps display and absorption eligibility consistent.");
        var stored = run.StoredAttack;
        int resendDamage = stored.Resend.damage;
        string resendId = stored.Resend.id;
        Array.Find(run.Config.resends, resend => resend.id == resendId).damage += 100;
        run.Enemies[0].Health = 0;
        run.ChangeRoom();
        Check(ReferenceEquals(run.StoredAttack, stored) && stored.Resend.damage == resendDamage,
            "D07 stored resend survives source death and room transfer with its own unchanged snapshot.");

        var target = run.AddEnemy(run.PlayerPosition + Vector2.right);
        target.NextEvent = 100;
        run.ReleaseSpecial();
        Check(Special(run, run.Time, Vector2.right) && run.StoredAttack == null && run.Resending,
            "D08 a new deliberate press starts the stored resend and consumes one slot.");
        run.Tick(.05, Vector2.zero);
        int afterFirst = target.Health;
        Check(afterFirst == run.Config.enemyHealth - resendDamage,
            "D08 resend uses the stored damage snapshot and reaches the target.");
        run.Hurt(1);
        for (int frame = 0; frame < 30; frame++) run.Tick(.005, Vector2.zero);
        Check(target.Health == afterFirst && run.StoredAttack == null,
            "D08 the same resend cannot damage its target twice after injury or repeated ticks.");
        run.ReleaseSpecial();
        Check(!Special(run, run.Time), "D08 consumed action cannot be sent a second time.");
    }

    private static void VerifyOtherAttackDamage()
    {
        foreach (double contactAfter in new[] { .179, .180, .181 })
        {
            var run = Start();
            var selected = Charge(run, run.Enemies[0], true);
            Check(Special(run, .1), "D09 selected purple is absorbed before the red attack.");
            var redDefinition = Definition(run.Config, false);
            float redSpeed = redDefinition.distance / redDefinition.duration;
            float retreatSpeed = run.Config.absorbRetreatDistance / run.Config.absorbRetreatSeconds;
            float distance = redDefinition.width + (float)contactAfter * (redSpeed + retreatSpeed);
            var redOwner = run.AddEnemy(run.PlayerPosition - Vector2.right * distance);
            var red = Charge(run, redOwner, false);
            run.Tick(contactAfter + .00001, Vector2.zero);
            bool protectedContact = contactAfter + .0000001 < run.Config.absorbOtherInvulnSeconds;
            Check(run.Health == run.Config.health - (protectedContact ? 0 : red.Definition.damage) &&
                selected.Cancelled && !red.Cancelled && run.StoredAttack != null,
                $"D09 red contact after {contactAfter:F3}s preserves180ms protection boundary and stored slot.");
            Check(run.Absorbing && run.Flipping == protectedContact,
                "D09 post-protection red damage interrupts the flip without unlocking an early resend.");
        }
    }

    private static void VerifyFrameRates()
    {
        foreach (double dt in new[] { 1d / 30, 1d / 60, 1d / 120, .2 })
        {
            var run = Start();
            var first = Charge(run, run.Enemies[0], true);
            var second = Charge(run, run.AddEnemy(Vector2.right * 2.7f), true);
            var red = Charge(run, run.AddEnemy(Vector2.right * 1.9f), false);
            while (run.Time < .1 - .0000001) run.Tick(Math.Min(dt, .1 - run.Time), Vector2.zero);
            Check(ReferenceEquals(run.AbsorbCandidate, first) && Special(run, .1),
                $"D10 candidate and one absorption agree at dt={dt:F5}.");
            while (run.Time < .6 - .0000001) run.Tick(Math.Min(dt, .6 - run.Time), Vector2.zero);
            Check(first.Cancelled && !second.Cancelled && !red.Cancelled &&
                run.StoredAttack?.SourceInstanceId == first.Id,
                $"D10 frame delay cannot cancel or store unrelated attacks at dt={dt:F5}.");
        }
    }
}
