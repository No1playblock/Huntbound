using System;
using System.IO;
using UnityEngine;

// Rule-only batch entry. Never opens a scene or writes a product profile.
public static class DeliverySealChallengeVerify
{
    private static int checks;
    private static long input;
    private static string root;
    public static void Run()
    {
        try
        {
            if (!Application.isBatchMode || !Application.dataPath.Replace('\\', '/').EndsWith(
                "/evidence/CODE-083/RulesProject/Assets", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("CODE-083 checker runs only in its isolated batch project.");
            root = Environment.GetEnvironmentVariable("SEAL_CHALLENGE_EVIDENCE");
            if (string.IsNullOrEmpty(root) || !Path.IsPathRooted(root) ||
                !Path.GetFullPath(root).Replace('\\', '/').EndsWith("/evidence/CODE-083", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Set absolute CODE-083 evidence root.");
            checks = 0; input = 0;
            var data = Load();
            Check(data.testOnly && data.rounds.Length == 2, "TEST-only two-round definition.");
            Check(data.rounds[0].combat.enemyHealth == 72 && data.rounds[1].combat.enemyHealth == 96,
                "DES-065 initial TEST numbers remain in external data.");
            RejectInvalid();
            CarryAndCompletion();
            CooldownAndPause();
            FailureAndRestart();
            Boundaries();
            Debug.Log($"CODE083 SEAL CHALLENGE {checks} PASS");
            File.WriteAllText(Path.Combine(root, "result.txt"), $"{checks} PASS\nRule-only Unity batch; TEST fixtures; no scene/UI/save/APK.\n");
            UnityEditor.EditorApplication.Exit(0);
        }
        catch (Exception ex) { Debug.LogException(ex); UnityEditor.EditorApplication.Exit(1); }
    }

    private static DeliverySealChallengeDefinition Load() =>
        JsonUtility.FromJson<DeliverySealChallengeDefinition>(File.ReadAllText(Path.Combine(root, "test-definition.json")));
    private static DeliverySealChallengeDefinition Fixture(double preparation = 3)
    {
        var data = Load(); data.preparationSeconds = preparation;
        foreach (var round in data.rounds)
        {
            // Explicit state-machine fixture: AI delayed, actual Run damage wins each round.
            round.combat.enemyRest = 1000;
            round.combat.enemyHealth = 12; round.combat.enemyGuard = 0;
            round.combat.playerSpawn = Vector2.zero; round.combat.enemySpawn = new Vector2(.8f, 0);
        }
        return data;
    }
    private static void Check(bool ok, string message)
    { if (!ok) throw new Exception("FAIL " + message); checks++; Debug.Log("PASS " + message); }
    private static void RejectInvalid()
    {
        var data = Load(); data.testOnly = false;
        Throws(() => new DeliverySealChallenge(data), "Product definition rejected.");
        data = Load(); data.rewardQuantity = 1;
        Throws(() => new DeliverySealChallenge(data), "Product reward amount rejected.");
        data = Load(); data.rounds[1].combat.health++;
        Throws(() => new DeliverySealChallenge(data), "Different maximum HP rejected.");
        data = Load(); data.rounds[1].combat.arena.x++;
        Throws(() => new DeliverySealChallenge(data), "Changing battlefield bounds between rounds rejected.");
        data = Load(); data.preparationSeconds = double.NaN;
        Throws(() => new DeliverySealChallenge(data), "Nonfinite preparation rejected.");
        data = Load(); data.rounds = new[] { data.rounds[0] };
        Throws(() => new DeliverySealChallenge(data), "One-round definition rejected.");
    }
    private static void Throws(Action action, string message)
    { bool rejected = false; try { action(); } catch (ArgumentException) { rejected = true; } Check(rejected, message); }

    private static void WinBasic(DeliverySealChallenge session)
    {
        var token = session.Token;
        for (int i = 0; i < 1500 && session.State == DeliverySealChallengeState.Fighting; i++)
        {
            var battle = session.Battle;
            Vector2 offset = battle.Enemies[0].Position - battle.PlayerPosition;
            if (offset.magnitude <= battle.Config.range * .85f)
                session.Command(token, DeliveryAction.Attack, ++input, offset.normalized);
            session.Tick(token, .02, offset.magnitude > battle.Config.range * .75f ? offset.normalized : Vector2.zero);
        }
        Check(session.State != DeliverySealChallengeState.Fighting, "Actual Run basic damage terminates round (no enemy HP mutation).");
    }

    private static void CarryAndCompletion()
    {
        var session = new DeliverySealChallenge(Fixture()); var token = session.Token; var old = session.Battle;
        Check(!session.TryConfirm(token, out _), "R1 has no completion qualification.");
        Check(!session.TryResolve(token, old, null), "Missing result rejected.");
        old.Hurt(17);
        old.BeginEnemyAttack(old.Enemies[0], "patrol-marked", false);
        Check(session.Command(token, DeliveryAction.Special, ++input, Vector2.right), "Real marked dash absorbed.");
        // Accepted Special is already held by the existing Run input contract.
        session.Tick(token, .5, Vector2.zero);
        Check(session.Battle.Envelope, "One real stored attack is held before R1 victory.");
        long sourceId = old.StoredAttack.SourceInstanceId;
        WinBasic(session);
        var result = old.Result;
        Check(result.State == DeliveryState.Won && result.Health == 83, "Reads actual Won pre-clear HP snapshot.");
        Check(session.State == DeliverySealChallengeState.Preparing && session.ClearedRounds == 1 && session.Completion == null,
            "R1 only enters preparation; no completion or intermediate reward.");
        Check(session.Health == 83 && session.MaxHealth == 100 && session.StoredAttack.SourceInstanceId == sourceId,
            "HP and one envelope carry without healing.");
        var copy = session.StoredAttack; copy.Resend.damage++;
        Check(session.StoredAttack.Resend.damage == result.StoredAttack.Resend.damage, "Carry getter is defensive.");
        Check(!session.TryResolve(token, old, result) && !session.TryConfirm(token, out _), "Duplicate R1/confirm rejected.");
        Check(!session.Command(token, DeliveryAction.Special, ++input, Vector2.right), "Preparation input is not queued.");
        double time = session.Time; double remaining = session.PreparationRemaining;
        session.Tick(token, 0, Vector2.zero);
        Check(session.Time == time && session.PreparationRemaining == remaining, "Zero model delta pauses preparation.");
        session.Tick(token, remaining, Vector2.zero);
        Check(session.RoundIndex == 1 && session.State == DeliverySealChallengeState.Fighting && !ReferenceEquals(old, session.Battle),
            "Second round uses a fresh Run in the same arena; no region/door session.");
        Check(session.Battle.Config.enemyPattern[0] == "supervisor-pulse" &&
            session.Battle.Config.FindAttack("supervisor-dash").absorbable,
            "R2 reuses the existing supervisor pulse and absorbable dash definitions.");
        Check(!session.TryResolve(session.Token, session.Battle, result), "Actual prior-round result cannot qualify the current Run.");
        Check(session.Battle.PlayerPosition == session.Battle.Config.playerSpawn && session.Battle.Health == 83 && session.Battle.Envelope,
            "Position reset differs from HP/envelope reset.");
        Check(session.Battle.Step == 0 && !session.Battle.Queued && !session.Battle.Dodging && !session.Battle.Absorbing &&
            !session.Battle.Resending && session.Battle.Projectiles.Count == 0 && session.Battle.DamageHits.Count == 0 &&
            session.Battle.ContactHits.Count == 0, "Old actions, projectiles and feedback do not leak.");
        Check(!session.Tick(token, 1, Vector2.right) && !session.ReleaseSpecial(token) &&
            !session.Command(token, DeliveryAction.Attack, ++input, Vector2.right) && !session.TryResolve(token, old, result),
            "Old round token rejects ticks, holds, input and results.");
        session.Tick(session.Token, .1, Vector2.zero);
        Check(session.Battle.Envelope && !session.Battle.Resending, "Old held input cannot auto-resend in R2.");
        Check(session.Command(session.Token, DeliveryAction.Special, ++input, Vector2.right), "Fresh input uses carried dash.");
        session.ReleaseSpecial(session.Token);
        session.Tick(session.Token, .4, Vector2.zero);
        Check(session.State == DeliverySealChallengeState.Eligible && session.ClearedRounds == 2 && session.Completion == null,
            "Actual resend final kill creates only final eligibility.");
        var finalToken = session.Token;
        Check(!session.TryConfirm(token, out _), "R1 token cannot confirm R2.");
        Check(session.TryConfirm(finalToken, out var completion) && completion.TestOnly && completion.ClearedRounds == 2 &&
            completion.RunId == session.RunId, "One explicit final completion, TEST-only/no product receipt.");
        Check(!session.TryConfirm(finalToken, out _) && !session.Tick(finalToken, 1, Vector2.zero), "Double confirmation/terminal ticking rejected.");
    }

    private static void CooldownAndPause()
    {
        var data = Fixture(.1); data.rounds[0].combat.dodgeCooldown = data.rounds[1].combat.dodgeCooldown = 5;
        var session = new DeliverySealChallenge(data);
        Check(session.Command(session.Token, DeliveryAction.Dodge, ++input, Vector2.right), "Starts dodge cooldown.");
        session.Tick(session.Token, .25, Vector2.zero); WinBasic(session);
        session.Tick(session.Token, session.PreparationRemaining, Vector2.zero);
        Check(!session.Command(session.Token, DeliveryAction.Dodge, ++input, Vector2.right), "Round transition does not reset remaining dodge cooldown.");
        session.Tick(session.Token, 5 - session.Time + .01, Vector2.zero);
        Check(session.Command(session.Token, DeliveryAction.Dodge, ++input, Vector2.right), "Only elapsed model time expires cooldown.");
    }

    private static void FailureAndRestart()
    {
        var session = new DeliverySealChallenge(Fixture()); var oldToken = session.Token; var old = session.Battle;
        old.Hurt(100); session.Tick(oldToken, 0, Vector2.zero);
        Check(session.State == DeliverySealChallengeState.Failed && session.Health == 0 && session.StoredAttack == null &&
            session.ClearedRounds == 0 && !session.TryConfirm(oldToken, out _), "Real lethal Run result fails with no qualification.");
        var run = session.RunId; session.Restart();
        Check(run != session.RunId && session.RoundIndex == 0 && session.Health == 100 && !session.Battle.Envelope &&
            session.Completion == null && session.ClearedRounds == 0, "Retry is a new R1 expedition with initial resources.");
        Check(!session.TryResolve(oldToken, old, old.Result) && !session.Command(oldToken, DeliveryAction.Attack, ++input, Vector2.right),
            "Prior expedition work rejected.");
        WinBasic(session); session.Tick(session.Token, session.PreparationRemaining, Vector2.zero);
        session.Battle.Hurt(100); session.Tick(session.Token, 0, Vector2.zero);
        Check(session.State == DeliverySealChallengeState.Failed && session.ClearedRounds == 1 && session.Completion == null,
            "R2 death never grants final eligibility.");
        session.Restart(); session.Close();
        Check(session.State == DeliverySealChallengeState.Closed && !session.TryConfirm(session.Token, out _), "Abandonment has no completion.");
    }

    private static void Boundaries()
    {
        var data = Fixture(); var session = new DeliverySealChallenge(data);
        data.rounds[0].combat.attackDamage = 999;
        Check(session.Battle.Config.attackDamage == 12, "Definition snapshot cannot be changed by caller.");
        Check(!session.Tick(session.Token, double.NaN, Vector2.zero) && !session.Tick(session.Token, -1, Vector2.zero), "Bad deltas rejected.");
        var foreign = new DeliveryRun(session.Battle.Config);
        Check(!session.TryResolve(session.Token, foreign, foreign.Result), "Foreign Run cannot resolve challenge.");
        session.Battle.Hurt(100);
        session.Battle.Enemies[0].Health = 0; // Explicit simultaneous-death fixture only.
        session.Tick(session.Token, 0, Vector2.zero);
        Check(session.State == DeliverySealChallengeState.Failed && !session.TryConfirm(session.Token, out _),
            "HP0 with enemy0 is failure, not eligibility (fixture).");
    }
}

