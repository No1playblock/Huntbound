using System;
using System.IO;
using System.Collections.Generic;
using Delivery.RecoveryExpedition;
using UnityEngine;

public static class DeliveryRecoveryBattleVerify
{
    private static string root;
    private static int checks;
    private static long input;
    private static RecoveryDefinition Route() => JsonUtility.FromJson<RecoveryDefinition>(File.ReadAllText(Path.Combine(root, "test-route.json")));
    private static RecoveryBattleDefinition Battles() => JsonUtility.FromJson<RecoveryBattleDefinition>(File.ReadAllText(Path.Combine(root, "test-battles.json")));
    private static RecoveryStart Identity(int seed = 0) => new RecoveryStart { profileId = "fe057d55-778a-4262-92fb-c2d0820c0001", runId = Guid.NewGuid().ToString("D"), seed = seed,
        loadout = new RecoveryStats { maximumHealth = 100, basicHp = 12, basicGuard = 12, resendHp = 24, resendGuard = 24 } };
    private static void Check(bool condition, string label)
    { if (!condition) throw new Exception("CODE085 FAIL: " + label); checks++; Debug.Log("CODE085 PASS: " + label); }
    private static void Reject(Action action, string label)
    { bool caught = false; try { action(); } catch (ArgumentException) { caught = true; } Check(caught, label); }
    public static void Run()
    {
        try
        {
            string path = Application.dataPath.Replace('\\', '/');
            if (!Application.isBatchMode || !path.EndsWith("/evidence/CODE-085/RulesProject/Assets", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("CODE085 requires its own isolated batch project.");
            root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
            checks = 0; input = 0;
            FullRoute("safe"); FullRoute("risk"); Effects(); Failure(); InvalidAndForeign(); SeedPlans();
            File.WriteAllText(Path.Combine(root, "result.txt"), checks + " PASS\nUnity rules using real DeliveryRun damage/absorb/results; TEST low-HP/slow-AI data; no Play/UI/product/rewards/APK.\n");
            Debug.Log("CODE085 RECOVERY BATTLE " + checks + " PASS");
            UnityEditor.EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); UnityEditor.EditorApplication.Exit(1); }
    }
    private static void Win(RecoveryBattleAdapter adapter)
    {
        var token = adapter.Token; var battle = adapter.Battle;
        int damageEvents = 0;
        battle.EnemyDamaged += hit => { if (hit.ActualHpDamage > 0) damageEvents++; };
        for (int i = 0; i < 3000 && adapter.State == RecoveryState.Fighting; i++)
        {
            DeliveryEnemy target = battle.Enemies.Find(e => e.Health > 0);
            if (target == null) { adapter.TryTick(token, .02, Vector2.zero); continue; }
            var delta = target.Position - battle.PlayerPosition;
            adapter.TryCommand(token, DeliveryAction.Attack, ++input, delta.normalized);
            adapter.TryTick(token, .02, delta.magnitude > battle.Config.range * .75f ? delta.normalized : Vector2.zero);
        }
        Check(adapter.State != RecoveryState.Fighting && battle.Result?.State == DeliveryState.Won && damageEvents > 0,
            "Actual basic damage kills mapped roster and advances current room");
    }
    private static RecoveryBattleAdapter AfterStart(string buff, string branch, out DeliveryBattleResult firstResult, out DeliveryRun firstBattle)
    {
        RecoveryBattleAdapter adapter = null;
        for (int seed = 0; seed < 100; seed++)
        {
            adapter = new RecoveryBattleAdapter(Route(), Identity(seed), Battles());
            if (buff == "" || new List<string>(adapter.OfferedBuffs).Contains(buff)) break;
        }
        var token = adapter.Token;
        Check(adapter.TryStart(token) && !adapter.TryStart(token), "One battle per room token");
        firstBattle = adapter.Battle;
        Check(!adapter.TryResolve(token, firstBattle, null), "Cannot report missing/unwon result");
        firstBattle.Hurt(17); // Explicit test injection through model API, not natural enemy contact.
        firstBattle.BeginEnemyAttack(firstBattle.Enemies[0], "patrol-marked", false);
        Check(adapter.TryCommand(token, DeliveryAction.Special, ++input, Vector2.right), "Existing marked dash absorbed");
        adapter.TryTick(token, .5, Vector2.zero);
        Check(firstBattle.Envelope, "Actual stored attack created");
        Win(adapter); firstResult = firstBattle.Result;
        Check(adapter.Health == 83 && adapter.StoredAttack?.Resend.id == "patrol-dash", "Actual terminal HP and full stored payload adopted");
        Check(!adapter.TryResolve(token, firstBattle, firstResult) && !adapter.TryTick(token, 1, Vector2.right), "Duplicate and cleared-room input rejected");
        Check(adapter.ChooseBuff(adapter.Token, buff) && !adapter.ChooseBuff(adapter.Token, buff), "Buff selected once");
        Check(adapter.ChooseBranch(adapter.Token, branch) && !adapter.ChooseBranch(adapter.Token, branch == "safe" ? "risk" : "safe"), "Branch latched once");
        return adapter;
    }
    private static void FullRoute(string branch)
    {
        var adapter = AfterStart("B_TEMP_BASIC", branch, out var firstResult, out var firstBattle);
        long sourceId = adapter.StoredAttack.SourceInstanceId;
        var exported = adapter.StoredAttack; exported.Resend.damage = 999;
        Check(adapter.StoredAttack.Resend.damage == 24, "Carry getter defensive");
        int fights = 1, supplies = 0;
        while (adapter.State == RecoveryState.Moving)
        {
            var previous = adapter.Token;
            Check(adapter.Advance(previous) && !adapter.Advance(previous), "Advance once with current revision");
            if (adapter.State == RecoveryState.Supply)
            {
                int oldHp = adapter.Health;
                Check(adapter.ResolveSupply(adapter.Token, true), "One supply use"); supplies++;
                Check(adapter.Health == Math.Min(100, oldHp + (branch == "safe" ? 30 : 10)) && adapter.StoredAttack.SourceInstanceId == sourceId, "Supply heals only defined amount and retains envelope");
                continue;
            }
            Check(adapter.TryStart(adapter.Token), "Mapped encounter starts"); fights++;
            var battle = adapter.Battle;
            int count = adapter.CurrentNode.encounter == "TEST_PATROL_2_SEALER_1" ? 3 :
                adapter.CurrentNode.encounter == "TEST_PATROL_1_SEALER_1" || adapter.CurrentNode.encounter == "TEST_PATROL_2" || adapter.CurrentNode.encounter == "TEST_SEALER_2" ? 2 : 1;
            Check(battle.Enemies.Count == count && battle.Enemies.TrueForAll(e => e.Profile != null), "Seed encounter binds exact typed roster");
            Check(battle.Health == adapter.Health && battle.StoredAttack.SourceInstanceId == sourceId && battle.StoredAttack.Resend.damage == 24, "Next room restores HP and unchanged base envelope");
            Check(battle.Config.attackDamage == 14 && battle.Config.resendHpBonus == 0, "Temporary basic HP applied once to every fresh battle");
            Check(battle.Time == 0 && battle.Step == 0 && !battle.Queued && !battle.Dodging && !battle.Absorbing && !battle.Resending && battle.Projectiles.Count == 0 && battle.DamageHits.Count == 0,
                "Fresh room clears previous live actions and feedback");
            Check(!adapter.TryResolve(adapter.Token, firstBattle, firstResult) && !adapter.TryResolve(adapter.Token, battle, firstResult), "Foreign source and real old result rejected");
            Check(!adapter.TryCommand(previous, DeliveryAction.Special, ++input, Vector2.right) && !adapter.ReleaseSpecial(previous), "Old token cannot resend or release in next room");
            Check(!adapter.CompletionEligible, "Boss arrival is not eligibility");
            Win(adapter);
        }
        Check(fights == 4 && supplies == 1 && adapter.CompletionEligible && adapter.State == RecoveryState.Eligible,
            "Exactly four actual victories plus one supply earn final eligibility; no payout");
    }
    private static void Effects()
    {
        foreach (string buff in new[] { "B_TEMP_BASIC", "B_TEMP_GUARD", "B_TEMP_RESEND", "B_TEMP_HEALTH" })
        {
            var a = AfterStart(buff, "risk", out _, out _);
            Check(a.Advance(a.Token) && a.TryStart(a.Token), "Effect enters actual combat");
            var b = a.Battle; var t = a.Token;
            int hpDamage = 0, guardDamage = 0;
            b.EnemyDamaged += h => { hpDamage += h.ActualHpDamage; guardDamage += h.ActualGuardDamage; };
            if (buff == "B_TEMP_RESEND")
            {
                Check(b.StoredAttack.Resend.damage == 24 && b.Config.resendHpBonus == 4, "Stored payload remains base; resend delta configured once");
                Check(a.TryCommand(t, DeliveryAction.Special, ++input, Vector2.right) && b.ActiveResend.damage == 28, "Actual resend applies 20 percent once");
                for (int i = 0; i < 100 && hpDamage == 0; i++) a.TryTick(t, .01, Vector2.zero);
                Check(hpDamage > 0 && !b.Envelope, "Carried resend executes real model damage and consumes one envelope");
                if (a.State == RecoveryState.Fighting) Win(a);
                Check(a.State == RecoveryState.Moving && a.StoredAttack == null, "Spent envelope is absent from actual terminal result");
                a.Advance(a.Token); a.ResolveSupply(a.Token, true); a.Advance(a.Token);
                Check(a.TryStart(a.Token) && !a.Battle.Envelope && a.Battle.Config.resendHpBonus == 4,
                    "Spent carry stays empty; next room does not compound temporary resend bonus");
            }
            else if (buff == "B_TEMP_HEALTH")
                Check(a.Health == 103 && b.Health == 103 && b.Config.health == 120, "Max HP gain applies current delta once at choice and entry");
            else
            {
                // Nonterminal fixture values are set on exposed test enemies solely to measure a full hit.
                foreach (var e in b.Enemies) { e.Health = 100; e.Guard = buff == "B_TEMP_GUARD" ? 100 : 0; }
                Check(a.TryCommand(t, DeliveryAction.Attack, ++input, Vector2.right), "Actual basic attack starts");
                for (int i = 0; i < 100 && hpDamage == 0 && guardDamage == 0; i++) a.TryTick(t, .01, Vector2.zero);
                Check(buff == "B_TEMP_BASIC" ? hpDamage == 14 * b.Enemies.Count : guardDamage == 15 * b.Enemies.Count, "Actual basic HP/guard damage uses selected effect");
            }
            Check(a.Abandon(a.Token) && a.StoredAttack == null && a.EffectiveStats.basicHp == 12 && a.EffectiveStats.maximumHealth == 100, "Abandon clears carry and temporary effects");
        }
    }
    private static void Failure()
    {
        var a = AfterStart("B_TEMP_HEALTH", "risk", out _, out _);
        a.Advance(a.Token); a.TryStart(a.Token);
        var t = a.Token; var b = a.Battle;
        b.Hurt(b.Health); // Existing model death path; test does not claim natural AI loss.
        Check(b.Result?.State == DeliveryState.Failed && a.TryResolve(t, b, b.Result), "Actual model death resolves once");
        Check(a.State == RecoveryState.Failed && a.Health == 0 && a.StoredAttack == null && !a.CompletionEligible && a.EffectiveStats.maximumHealth == 100, "Failure clears carry/buff without qualification");
        Check(!a.TryResolve(t, b, b.Result) && !a.TryStart(a.Token), "Failure cannot replay result or restart old room");
        var fresh = new RecoveryBattleAdapter(Route(), Identity(), Battles());
        Check(fresh.Health == 100 && fresh.StoredAttack == null && fresh.EffectiveStats.maximumHealth == 100, "New run has no failed-run temporary state");
    }
    private static void InvalidAndForeign()
    {
        var data = Battles(); data.testOnly = false;
        Reject(() => new RecoveryBattleAdapter(Route(), Identity(), data), "Product-marked definition rejected");
        data = Battles(); data.encounters[0].combat.resends[0].damage++;
        Reject(() => new RecoveryBattleAdapter(Route(), Identity(), data), "Ambiguous resend baseline rejected");
        data = Battles(); data.encounters[0].spawns[0].position.x = float.NaN;
        Reject(() => new RecoveryBattleAdapter(Route(), Identity(), data), "Nonfinite spawn rejected");
        data = Battles(); data.encounters[0].id = "foreign";
        Reject(() => new RecoveryBattleAdapter(Route(), Identity(), data), "Incomplete mapping rejected");
        data = Battles(); var a = new RecoveryBattleAdapter(Route(), Identity(), data); var other = new RecoveryBattleAdapter(Route(), Identity(), Battles());
        data.encounters[0].combat.health = 1;
        Check(a.TryStart(a.Token) && a.Battle.Config.health == 100, "Caller config mutation cannot change frozen session");
        Check(!a.TryTick(other.Token, .1, Vector2.zero) && !a.TryTick(a.Token, double.NaN, Vector2.zero) && !a.TryTick(a.Token, -.1, Vector2.zero), "Foreign token and invalid time rejected");
        var t = a.Token; a.Battle.Restart();
        Check(!a.TryTick(t, .1, Vector2.zero), "Externally restarted model generation cannot qualify bound room");
        var fake = new RecoveryBattleAdapter(Route(), Identity(), Battles()); fake.TryStart(fake.Token);
        // Deliberate hostile fixture: direct public enemy mutation is not a combat victory.
        fake.Battle.Enemies[0].Health = 0; fake.Battle.Tick(.02, Vector2.zero);
        Check(fake.Battle.Result?.State == DeliveryState.Won && !fake.TryResolve(fake.Token, fake.Battle, fake.Battle.Result) && !fake.CompletionEligible,
            "HP-zero fabricated win without model kill evidence rejected");
    }
    private static void SeedPlans()
    {
        var approaches = new HashSet<string>();
        for (int seed = 0; seed < 32; seed++)
        {
            var a = new RecoveryBattleAdapter(Route(), Identity(seed), Battles());
            var b = new RecoveryBattleAdapter(Route(), Identity(seed), Battles());
            var x = a.Capture(); var y = b.Capture(); approaches.Add(x.approach);
            Check(x.approach == y.approach && string.Join(",", x.offeredBuffs) == string.Join(",", y.offeredBuffs),
                "Seed " + seed + " maps to same approach/offers independent of run ID");
        }
        Check(approaches.Count == 3, "Seed sample covers all three mapped approach encounters");
    }
}
