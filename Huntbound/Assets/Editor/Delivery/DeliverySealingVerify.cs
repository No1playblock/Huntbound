using System;
using UnityEngine;

public static class DeliverySealingVerify
{
    private static int checks;
    private static long inputId;
    public static void Run()
    {
        checks = 0; inputId = 0;
        VerifyData(); VerifyMixedProfiles(); VerifyShotTimingAndAim(); VerifyContactAndDodge(); VerifyLifespanAndOwners();
        Debug.Log($"DELIVERY SEALING VERIFY {checks} PASS");
    }
    private static void Check(bool result, string message)
    { if (!result) throw new InvalidOperationException("FAIL " + message); checks++; Debug.Log("PASS " + message); }
    private static DeliveryConfig Config()
    {
        var config = DeliverySealerConfig.Load().ApplyTo(DeliveryConfig.Load());
        config.health = 100; config.enemyRest = 100; config.arena = new Vector2(6, 4);
        config.playerSpawn = new Vector2(2, 0); config.enemySpawn = Vector2.zero;
        return config;
    }
    private static DeliveryRun Shot(out DeliveryEnemy source, DeliveryConfig config = null)
    {
        var run = new DeliveryRun(config ?? Config()); source = run.Enemies[0];
        run.BeginEnemyAttack(source, "sealer-shot"); return run;
    }
    private static int Active(DeliveryRun run)
    { int result = 0; foreach (var shot in run.Projectiles) if (shot.Active) result++; return result; }
    private static DeliveryProjectile First(DeliveryRun run)
    { foreach (var shot in run.Projectiles) if (shot.Active) return shot; throw new InvalidOperationException("No active sealing projectile."); }
    private static void Reject(Action<DeliveryAttackDefinition> change, string reason)
    {
        var config = Config(); change(config.FindAttack("sealer-shot")); bool rejected = false;
        try { config.ValidateAttackData(); } catch (ArgumentException) { rejected = true; }
        Check(rejected, "SEAL01 rejects " + reason);
    }
    private static void VerifyData()
    {
        var shot = Config().FindAttack("sealer-shot");
        Check(shot.kind == "projectile" && !shot.absorbable && string.IsNullOrEmpty(shot.resendId) && shot.warningSeconds == .9f &&
            shot.speed == 4 && shot.lifetime == 2 && shot.width == .18f && shot.recoverySeconds == 1.5f && shot.aimLockSeconds == 0,
            "SEAL01 real sealer data defines one fixed-aim red projectile with explicit speed, lifetime, width and recovery.");
        Reject(value => value.speed = 0, "zero projectile speed");
        Reject(value => value.lifetime = -1, "negative projectile lifetime");
        Reject(value => value.width = 0, "zero projectile collision width");
        Reject(value => value.recoverySeconds = float.PositiveInfinity, "nonfinite projectile recovery");
        Reject(value => value.aimLockSeconds = .1f, "unsupported delayed aim lock");
        Reject(value => value.absorbable = true, "absorbable sealing projectile");
        Reject(value => value.resendId = "patrol-dash", "red projectile with a resend reference");
        Check(Array.TrueForAll(DeliveryConfig.Load().attacks, value => value.kind == "dash"), "SEAL01 standalone first delivery remains dash-only.");
    }
    private static void VerifyShotTimingAndAim()
    {
        var run = Shot(out var source); double warning = source.Attack.Definition.warningSeconds;
        Check(Active(run) == 0 && double.IsPositiveInfinity(run.ContactLead(source)) && run.AbsorbCandidate == null,
            "SEAL02 warning has no projectile yet and no dash absorption candidate.");
        run.Tick(warning - .001, Vector2.zero);
        Check(Active(run) == 0 && run.Health == 100, "SEAL02 a projectile cannot launch before warning expiry.");
        run.Tick(.001, Vector2.zero); var shot = First(run);
        Check(Active(run) == 1 && shot.Attack.Id == source.Attack.Id && shot.OwnerId == source.Id &&
            shot.Position == Vector2.zero && Vector2.Distance(shot.Velocity, Vector2.right * 4) < .001f,
            "SEAL02 exact warning expiry launches one attack-owned projectile at configured velocity.");
        Check(Math.Abs(shot.ExpiresAt - (run.Time + 2)) < .000001, "SEAL02 expiry is measured from actual launch time.");
        run.Tick(.1, Vector2.zero);
        Check(Mathf.Abs(shot.Position.x - .4f) < .001f && source.Position == Vector2.zero && Active(run) == 1,
            "SEAL02 projectile moves at speed4 while its sealer remains stationary.");
        var moving = Shot(out var fixedSource);
        moving.Tick(fixedSource.Attack.Definition.warningSeconds, Vector2.up); var locked = First(moving);
        Check(locked.Velocity == Vector2.right * 4 && moving.PlayerPosition.y > 0,
            "SEAL02 moving during warning does not retarget the direction locked at warning start.");
        moving.Tick(.5, Vector2.zero);
        Check(moving.Health == 100, "SEAL02 walking away from the fixed firing line avoids the real projectile.");
    }
    private static void VerifyMixedProfiles()
    {
        var sealer = DeliverySealerConfig.Load(); var original = DeliveryConfig.Load();
        var config = sealer.RegisterInto(original);
        Check(config.enemySprite == original.enemySprite && config.enemyPattern[0] == original.enemyPattern[0],
            "SEAL01 registering sealer attacks does not replace the default patrol actor or pattern.");
        var run = new DeliveryRun(config); var source = run.Enemies[0];
        var profile = JsonUtility.FromJson<DeliveryEnemyProfile>(JsonUtility.ToJson(sealer.profile));
        run.ConfigureEnemy(source, profile); var other = run.AddEnemy(new Vector2(2, 1));
        profile.pattern[0] = "patrol-ordinary"; profile.sprite = "verification-mutated-profile";
        Check(source.Profile.sprite == sealer.profile.sprite && source.Profile.pattern[0] == "sealer-shot" && other.Profile == null,
            "SEAL01 mixed owner keeps a defensive profile snapshot without changing another enemy.");
        source.NextEvent = other.NextEvent = .01; run.Tick(.01, Vector2.zero);
        Check(source.Attack.Definition.id == "sealer-shot" && other.Attack.Definition.id == original.enemyPattern[0],
            "SEAL01 actual mixed-room scheduling reads each owner's own attack pattern.");
    }
    private static double ContactAt(DeliveryEnemy source) => source.Attack.Definition.warningSeconds +
        (2d - source.Attack.Definition.width) / source.Attack.Definition.speed;
    private static void VerifyContactAndDodge()
    {
        var run = Shot(out var source); double contact = ContactAt(source);
        run.Tick(contact - .001, Vector2.zero);
        Check(run.Health == 100, "SEAL03 projectile does not damage before its continuous first contact.");
        run.Tick(.001, Vector2.zero);
        Check(run.Health == 82 && Active(run) == 0, "SEAL03 exact continuous contact consumes one projectile and applies damage18.");
        run.Tick(.2, Vector2.zero);
        Check(run.Health == 82, "SEAL03 a consumed projectile cannot damage again.");
        var dodge = Shot(out var dodgeSource);
        Check(dodge.Command(DeliveryAction.Dodge, ++inputId, ContactAt(dodgeSource), Vector2.up), "SEAL03 exact-contact dodge input is accepted.");
        dodge.Tick(0, Vector2.zero);
        Check(dodge.Health == 100, "SEAL03 exact-contact dodge takes priority over projectile damage.");
        var late = Shot(out var lateSource);
        late.Command(DeliveryAction.Dodge, ++inputId, ContactAt(lateSource) + .001, Vector2.up);
        Check(late.Health == 82, "SEAL03 late dodge cannot undo a projectile hit.");
        var special = Shot(out var specialSource);
        Check(!special.Command(DeliveryAction.Special, ++inputId, ContactAt(specialSource), Vector2.right),
            "SEAL03 special input cannot absorb a sealing projectile at contact.");
        special.Tick(0, Vector2.zero);
        Check(special.Health == 82 && !special.Envelope && !specialSource.Attack.Cancelled,
            "SEAL03 red projectile damage is neither stored nor cancelled by failed special input.");
        foreach (double delta in new[] { 1d / 30, 1d / 60, 1d / 120, .2, 2d })
        {
            var split = Shot(out _);
            while (split.Time < 2) split.Tick(Math.Min(delta, 2 - split.Time), Vector2.zero);
            Check(split.Health == 82, "SEAL03 continuous projectile collision is invariant at delta " + delta);
        }
        var twoConfig = Config(); twoConfig.playerSpawn = Vector2.zero; twoConfig.enemySpawn = Vector2.left * 2;
        var two = Shot(out _, twoConfig); var other = two.AddEnemy(Vector2.right * 2);
        two.BeginEnemyAttack(other, "sealer-shot"); two.Tick(1.4, Vector2.zero);
        Check(two.Health == 64 && Active(two) == 0, "SEAL03 two independent same-time shots each damage once.");
    }
    private static void VerifyLifespanAndOwners()
    {
        var config = Config(); config.arena = new Vector2(20, 10); config.playerSpawn = new Vector2(15, 0);
        var lifetime = Shot(out var source, config); double warning = source.Attack.Definition.warningSeconds;
        lifetime.Tick(warning + 1.999, Vector2.zero); var expiring = First(lifetime);
        Check(expiring.Active && lifetime.Health == 100, "SEAL04 projectile remains alive until its configured lifetime.");
        lifetime.Tick(.002, Vector2.zero);
        Check(!expiring.Active && Active(lifetime) == 0 && lifetime.Health == 100, "SEAL04 expiry removes a projectile before a distant player can be hit.");
        var wallConfig = Config(); wallConfig.enemySpawn = new Vector2(5, 0); wallConfig.playerSpawn = new Vector2(5.8f, 0);
        var wall = Shot(out var wallSource, wallConfig);
        wall.Tick(wallSource.Attack.Definition.warningSeconds, Vector2.up); var blocked = First(wall);
        wall.Tick(.3, Vector2.zero);
        Check(!blocked.Active && blocked.Position.x <= 6.001f && wall.Health == 100, "SEAL04 arena boundary stops a projectile before lifetime expiry.");
        var ownerConfig = Config(); ownerConfig.playerSpawn = new Vector2(.8f, 0); ownerConfig.enemyHealth = ownerConfig.attackDamage; ownerConfig.enemyGuard = 0;
        var orphan = Shot(out var owner, ownerConfig); var survivor = orphan.AddEnemy(new Vector2(0, 3)); survivor.NextEvent = 100;
        orphan.Tick(owner.Attack.Definition.warningSeconds, Vector2.zero); var orphaned = First(orphan);
        orphan.Command(DeliveryAction.Attack, ++inputId, orphan.Time, Vector2.left); orphan.Tick(.14, Vector2.zero);
        Check(owner.Health == 0 && orphaned.Active && survivor.Health > 0,
            "SEAL04 killing the source with an actual basic attack does not cancel its already fired projectile.");
        orphan.Tick(.03, Vector2.zero);
        Check(orphan.Health == 82 && !orphaned.Active, "SEAL04 an orphan projectile still resolves its one real contact hit.");
        var clear = Shot(out var clearOwner, ownerConfig); clear.AddEnemy(new Vector2(.1f, .1f)).NextEvent = 100;
        clear.Tick(clearOwner.Attack.Definition.warningSeconds, Vector2.zero); var clearedShot = First(clear);
        clear.Command(DeliveryAction.Attack, ++inputId, clear.Time, Vector2.left); clear.Tick(.14, Vector2.zero);
        Check(clear.State == DeliveryState.Won && clear.Health == 100 && !clearedShot.Active && Active(clear) == 0,
            "SEAL04 actual last-enemy clear discards airborne projectiles before stale damage can land.");
        var transition = Shot(out var transitionOwner); transition.Tick(transitionOwner.Attack.Definition.warningSeconds, Vector2.zero);
        var previous = First(transition); transition.ChangeRoom(); transition.Tick(1, Vector2.zero);
        Check(!previous.Active && transition.Health == 100 && Active(transition) == 0, "SEAL04 room change discards previous-generation projectile work.");
        var failure = Shot(out var failedOwner); failure.Tick(failedOwner.Attack.Definition.warningSeconds, Vector2.zero);
        var failedShot = First(failure); failure.Hurt(100);
        Check(failure.State == DeliveryState.Failed && !failedShot.Active, "SEAL04 lethal damage discards all active projectiles.");
        failure.Restart(); failure.Tick(.01, Vector2.zero);
        Check(failure.Health == 100 && Active(failure) == 0 && !failedShot.Active, "SEAL04 restart cannot revive a failed expedition's projectile.");
    }
}
