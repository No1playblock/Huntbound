using System;
using System.Collections.Generic;
using System.Linq;
using Delivery.RecoveryExpedition;
#if UNITY_EDITOR
using System.IO;
using UnityEngine;
#endif

// Route/choice fixtures only. Reports trusted battle outcomes; never simulates/validates combat.
public static class DeliveryRecoveryExpeditionVerify
{
    private static int checks;
    private static RecoveryDefinition data;
    private static Func<RecoveryDefinition, RecoveryDefinition> copyDefinition;
    private static Func<RecoverySnapshot, RecoverySnapshot> copySnapshot;
    private static readonly string Profile = "fe057d55-778a-4262-92fb-c2d0820c0001";
    private static RecoveryStats Stats => new RecoveryStats { maximumHealth = 100, basicHp = 12, basicGuard = 12, resendHp = 24, resendGuard = 24 };
    private static void Check(bool value, string label) { if (!value) throw new InvalidOperationException("CODE082: " + label); checks++; }
    private static void Reject(Action action, string label)
    {
        bool rejected = false;
        try { action(); } catch (ArgumentException) { rejected = true; }
        Check(rejected, label);
    }
    private static RecoveryStart Identity(int seed = 1) => new RecoveryStart { profileId = Profile, runId = Guid.NewGuid().ToString("D"), seed = seed, loadout = Stats };
    private static RecoveryRun New(int seed = 1) => new RecoveryRun(data, Identity(seed));
    private static void Win(RecoveryRun r, int health = -1, string stored = "") => Check(r.FinishBattle(r.Token, r.CurrentNode.encounter, true, health < 0 ? r.Health : health, stored), "trusted victory accepted " + r.CurrentNode.id);
    private static RecoveryRun AtChoice(int seed = 1)
    { var r = New(seed); Win(r, 67); return r; }
    private static RecoveryRun WithBuff(string buff)
    {
        for (int seed = 0; seed < 100; seed++)
        { var r = AtChoice(seed); if (r.OfferedBuffs.Contains(buff)) { Check(r.ChooseBuff(r.Token, buff), "select offered " + buff); return r; } }
        throw new Exception("No fixture seed for buff.");
    }
    private static void ReachBoss(RecoveryRun r, string branch)
    {
        Check(r.ChooseBranch(r.Token, branch), "branch selected " + branch);
        while (r.CurrentNode.kind != RecoveryNodeKind.Boss)
        {
            Check(r.Advance(r.Token), "advance along selected route");
            if (r.CurrentNode.kind == RecoveryNodeKind.Boss) break;
            if (r.State == RecoveryState.Supply) Check(r.ResolveSupply(r.Token, false), "explicit supply skip");
            else Win(r);
        }
    }
    public static int RunAll(RecoveryDefinition definition, Func<RecoveryDefinition, RecoveryDefinition> definitionRoundTrip, Func<RecoverySnapshot, RecoverySnapshot> snapshotRoundTrip)
    {
        checks = 0; data = definition; copyDefinition = definitionRoundTrip; copySnapshot = snapshotRoundTrip;
        data.Validate(); Check(data.nodes.Count == 9, "fixture has nine nodes");
        DefinitionChecks(); Determinism(); Boundaries(); Effects(); RoutesAndRecovery(); Terminals(); SnapshotChecks();
        return checks;
    }
    private static void DefinitionChecks()
    {
        var mutations = new Action<RecoveryDefinition>[] {
            d => d.schemaVersion = 2, d => d.generatorVersion = 2, d => d.offerCount = 0,
            d => d.offerCount = 40, d => d.nodes[1].id = d.nodes[0].id,
            d => d.nodes[1].healBasisPoints = -1, d => d.nodes[1].encounter = "combat-in-supply",
            d => d.nodes[0].kind = (RecoveryNodeKind)99, d => d.branches[0].nodes[0] = d.startNode,
            d => d.approaches[0] = d.bossNode, d => d.buffs[0].basisPoints = 10001,
            d => d.buffs[0].effect = (RecoveryEffect)99, d => d.storedActions.Add(d.storedActions[0]),
            d => d.branches[0].nodes.Clear(), d => d.buffs[1].id = d.buffs[0].id
        };
        foreach (var mutation in mutations) { var d = copyDefinition(data); mutation(d); Reject(d.Validate, "bad definition rejected"); }
        var identity = Identity(); identity.runId = ""; Reject(() => new RecoveryRun(data, identity), "empty run ID rejected");
        identity = Identity(); identity.loadout.maximumHealth = 0; Reject(() => new RecoveryRun(data, identity), "invalid loadout rejected");
        var own = copyDefinition(data); var i = Identity(); var r = new RecoveryRun(own, i); string hash = r.ContractHash;
        own.buffs[0].basisPoints = 9999; own.nodes[0].encounter = "mutated"; i.seed = 999; i.loadout.basicHp = 99;
        Check(r.ContractHash == hash && r.EffectiveStats.basicHp == 12 && r.StartInfo.seed != 999 && r.CurrentNode.encounter == "TEST_PATROL_1", "definition and loadout frozen");
        var node = r.CurrentNode; node.encounter = "mutated-again"; Check(r.CurrentNode.encounter != node.encounter, "node view cannot mutate owner");
    }
    private static void Determinism()
    {
        var a = New(17); var b = New(17);
        Check(a.ApproachId == b.ApproachId && a.OfferedBuffs.SequenceEqual(b.OfferedBuffs), "same seed stable across run IDs");
        Check(a.ContractHash == copyDefinition(data).ContractHash(), "serializer round trip stable contract");
        var approaches = new HashSet<string>(); var offers = new HashSet<string>();
        for (int seed = 0; seed < 32; seed++) { var r = New(seed); approaches.Add(r.ApproachId); offers.Add(string.Join(",", r.OfferedBuffs)); }
        Check(approaches.Count == 3 && offers.Count > 1, "different seeds exercise different encounters/offers (not every seed unique)");
        var r0 = New(int.MinValue); var r1 = New(int.MinValue); Check(r0.OfferedBuffs.SequenceEqual(r1.OfferedBuffs), "negative seed deterministic");
        var snapshot = copySnapshot(a.Capture()); var restored = RecoveryRun.Restore(data, snapshot, a.StartInfo);
        Check(restored.ApproachId == a.ApproachId && restored.OfferedBuffs.SequenceEqual(a.OfferedBuffs), "fresh checkpoint restores generation");
        var changed = copyDefinition(data); changed.contentVersion++;
        Reject(() => RecoveryRun.Restore(changed, snapshot, a.StartInfo), "content version drift rejected");
    }
    private static void Boundaries()
    {
        var r = New(); var first = r.Token;
        Check(!r.Advance(first) && !r.ChooseBranch(first, "safe") && !r.ChooseBuff(first, "B_TEMP_BASIC"), "cannot skip live first battle");
        Check(!r.FinishBattle(first, "foreign", true, 90, ""), "foreign encounter rejected");
        Check(!r.FinishBattle(first, r.CurrentNode.encounter, true, 101, "") && !r.FinishBattle(first, r.CurrentNode.encounter, true, -1, ""), "invalid HP rejected without mutation");
        Check(!r.FinishBattle(first, r.CurrentNode.encounter, true, 90, "unknown-action") && !r.FinishBattle(first, r.CurrentNode.encounter, false, 90, ""), "invalid carry/outcome rejected");
        Win(r, 67, "patrol-dash");
        Check(!r.FinishBattle(first, "TEST_PATROL_1", true, 67, "") && !r.ChooseBuff(first, r.OfferedBuffs[0]), "stale command rejected after room victory");
        var choice = r.Token;
        Check(!r.ChooseBuff(choice, "NOT_OFFERED") && !r.ChooseBuff(choice, null), "unknown/null buff rejected");
        Check(r.ChooseBuff(choice, r.OfferedBuffs[0]) && !r.ChooseBuff(choice, r.OfferedBuffs[0]), "buff at most once");
        Check(r.StoredActionId == "patrol-dash", "buff/route selection preserves one stored action");
        var routeToken = r.Token;
        Check(r.ChooseBranch(routeToken, "safe") && !r.ChooseBranch(routeToken, "risk") && !r.ChooseBranch(r.Token, "risk"), "cannot switch to other branch");
        Check(r.PlannedRoute.Count == 5 && r.PlannedRoute.Distinct().Count() == 5, "route has exactly five unique rooms");
        Check(r.Advance(r.Token) && !r.Advance(routeToken), "old node input cannot advance new entry");
    }
    private static void Effects()
    {
        var basic = WithBuff("B_TEMP_BASIC"); Check(basic.EffectiveStats.basicHp == 14 && basic.EffectiveStats.basicGuard == 12 && basic.EffectiveStats.resendHp == 24, "basic HP-only floor");
        var guard = WithBuff("B_TEMP_GUARD"); Check(guard.EffectiveStats.basicGuard == 15 && guard.EffectiveStats.basicHp == 12 && guard.EffectiveStats.resendGuard == 24, "guard-only floor");
        var resend = WithBuff("B_TEMP_RESEND"); Check(resend.EffectiveStats.resendHp == 28 && resend.EffectiveStats.resendGuard == 24, "resend HP-only floor");
        var hp = WithBuff("B_TEMP_HEALTH"); Check(hp.Health == 87 && hp.EffectiveStats.maximumHealth == 120, "max health increases current once");
        var resumed = RecoveryRun.Restore(data, copySnapshot(hp.Capture()), hp.StartInfo);
        Check(resumed.Health == 87 && resumed.EffectiveStats.maximumHealth == 120 && !resumed.ChooseBuff(resumed.Token, "B_TEMP_HEALTH"), "restoring does not heal/select twice");
        Check(hp.ChooseBranch(hp.Token, "safe") && hp.Advance(hp.Token), "enter early supply");
        var supply = hp.Token;
        Check(hp.ResolveSupply(supply, true) && hp.Health == 120 && !hp.ResolveSupply(supply, true), "heal30percent of120 caps at120 once");
        Check(hp.Advance(hp.Token) && hp.EffectiveStats.maximumHealth == 120 && hp.Health == 120, "new room no extra max health growth");
        var skip = AtChoice(); Check(skip.ChooseBuff(skip.Token, ""), "explicit no-buff choice");
        Check(skip.SelectedBuffId == "" && skip.EffectiveStats.basicHp == 12 && !skip.ChooseBuff(skip.Token, skip.OfferedBuffs[0]), "skip consumes choice, no default buff");
        var full = New(); Win(full); Check(full.ChooseBuff(full.Token, "") && full.ChooseBranch(full.Token, "safe") && full.Advance(full.Token), "full health supply setup");
        Check(!full.ResolveSupply(full.Token, true) && full.State == RecoveryState.Supply && full.ResolveSupply(full.Token, false), "full health remains unused until explicit skip");
        var big = copyDefinition(data); big.offerCount = big.buffs.Count; var identity = Identity(); identity.loadout.maximumHealth = int.MaxValue / 2;
        var large = new RecoveryRun(big, identity); Win(large); Check(large.ChooseBuff(large.Token, "B_TEMP_HEALTH") && large.Health == large.EffectiveStats.maximumHealth, "large valid HP avoids intermediate overflow");
    }
    private static void RoutesAndRecovery()
    {
        foreach (string branch in new[] { "safe", "risk" })
        {
            var r = AtChoice(11); Check(r.ChooseBuff(r.Token, ""), "route fixture explicitly skips buff");
            Check(r.ChooseBranch(r.Token, branch), "fixed branch path");
            while (r.CurrentNode.kind != RecoveryNodeKind.Boss)
            {
                Check(r.Advance(r.Token), "route advance");
                var restored = RecoveryRun.Restore(data, copySnapshot(r.Capture()), r.StartInfo);
                Check(restored.State == r.State && restored.Health == r.Health && restored.CurrentNode.id == r.CurrentNode.id && restored.PlannedRoute.SequenceEqual(r.PlannedRoute), "checkpoint replay at each room");
                if (r.CurrentNode.kind == RecoveryNodeKind.Boss) break;
                if (r.State == RecoveryState.Supply)
                {
                    int before = r.Health; Check(r.ResolveSupply(r.Token, true), "one branch supply used");
                    Check(r.Health == before + (branch == "safe" ? 30 : 10), "branch-specific healing comes from data");
                }
                else Win(r);
            }
            Check(!r.CompletionEligible && r.ClearedNodes.Count == 3, "boss arrival alone not completion");
            Win(r);
            Check(r.CompletionEligible && r.VisitedNodes.Count == 5 && r.ClearedNodes.Count == 4, "only final boss makes five-room run eligible");
            Check(r.VisitedNodes.Contains(branch == "safe" ? "B1_REST_EARLY" : "B1_REST_LATE") && !r.VisitedNodes.Contains(branch == "safe" ? "B1_RISK_EARLY" : "B1_FIGHT_AFTER_REST"), "opposite branch never visited");
            var restoredFinal = RecoveryRun.Restore(data, copySnapshot(r.Capture()), r.StartInfo);
            Check(restoredFinal.CompletionEligible && !restoredFinal.ResolveInterruptedExploration() && !restoredFinal.Abandon(restoredFinal.Token), "eligible recovery cannot silently abandon");
        }
    }
    private static void Terminals()
    {
        var r = WithBuff("B_TEMP_HEALTH"); ReachBoss(r, "risk");
        var old = r.Token;
        Check(r.FinishBattle(old, r.CurrentNode.encounter, true, 0, "patrol-dash") && r.State == RecoveryState.Failed, "simultaneous last kill/player death fails");
        Check(r.SelectedBuffId == "" && r.StoredActionId == "" && r.Health == 0 && r.EffectiveStats.maximumHealth == 100, "failure clears temporary HP/carry");
        Check(!r.Advance(r.Token) && !r.CloseAfterExternalCommit(r.Token) && !r.ChooseBuff(old, "B_TEMP_HEALTH"), "terminal state rejects progress");
        var fresh = New(r.StartInfo.seed); Check(fresh.StartInfo.runId != r.StartInfo.runId && fresh.Health == 100 && fresh.SelectedBuffId == "" && fresh.StoredActionId == "", "new attempt resets identity/temporary state");
        var abandoned = WithBuff("B_TEMP_BASIC"); Check(abandoned.ResolveInterruptedExploration() && abandoned.State == RecoveryState.Abandoned && abandoned.SelectedBuffId == "", "interrupted exploring resolves zero-reward abandon");
        Check(!abandoned.ResolveInterruptedExploration(), "interruption idempotent");
        var eligible = WithBuff("B_TEMP_GUARD"); ReachBoss(eligible, "safe"); Win(eligible);
        Check(eligible.EffectiveStats.basicGuard == 15, "eligible retains pending-run buff for inspection");
        var t = eligible.Token; Check(eligible.CloseAfterExternalCommit(t) && eligible.State == RecoveryState.Closed && eligible.SelectedBuffId == "" && eligible.EffectiveStats.basicGuard == 12 && !eligible.CloseAfterExternalCommit(t), "external-commit cleanup once; no payout API");
    }
    private static void SnapshotChecks()
    {
        var r = WithBuff("B_TEMP_BASIC"); ReachBoss(r, "safe"); var good = copySnapshot(r.Capture());
        var identity = r.StartInfo; identity.profileId = Guid.NewGuid().ToString("D"); Reject(() => RecoveryRun.Restore(data, good, identity), "foreign profile refused");
        identity = r.StartInfo; identity.runId = Guid.NewGuid().ToString("D"); Reject(() => RecoveryRun.Restore(data, good, identity), "foreign run refused");
        identity = r.StartInfo; identity.seed++; Reject(() => RecoveryRun.Restore(data, good, identity), "foreign seed refused");
        identity = r.StartInfo; identity.loadout.basicHp++; Reject(() => RecoveryRun.Restore(data, good, identity), "foreign loadout refused");
        var changes = new Action<RecoverySnapshot>[] {
            s => s.schemaVersion++, s => s.health++, s => s.revision++, s => s.entryId++, s => s.node = "B1_START",
            s => s.branch = "risk", s => s.selectedBuff = "B_TEMP_HEALTH", s => s.approach = "B1_BOSS", s => s.offeredBuffs.Reverse(),
            s => s.commands[0].kind = (RecoveryCommandKind)100, s => s.commands.Add(s.commands[0]),
            s => s.commands.RemoveAt(0), s => s.commands[0].storedAction = "foreign", s => s.commands[0].health = 999,
            s => s.commands[1].health = 1, s => s.commands[2].argument = "risk", s => s.state = RecoveryState.Eligible,
            s => s.commands[0].entryId++, s => s.commands[0].node = "B1_BOSS", s => s.contractHash = "bad"
        };
        foreach (var change in changes) { var s = copySnapshot(good); change(s); Reject(() => RecoveryRun.Restore(data, s, r.StartInfo), "corrupt/reordered/duplicate checkpoint refused"); }
        var export = r.Capture(); export.commands.Clear(); export.offeredBuffs.Clear(); export.start.loadout.basicHp = 200;
        Check(r.Capture().commands.Count > 0 && r.EffectiveStats.basicHp == 14, "captured DTO cannot mutate live owner");
    }
#if UNITY_EDITOR
    [Serializable] private sealed class NativeResult { public int checks; public string contractHash, level; }
    public static void Run()
    {
        if (!Application.dataPath.Replace('\\', '/').Contains("/evidence/CODE-082/"))
            throw new InvalidOperationException("CODE082 requires its own isolated Unity project.");
        string file = Path.Combine(Application.dataPath, "Scripts/Delivery/RecoveryExpedition/Verification/B1.fixture.json");
        var definition = JsonUtility.FromJson<RecoveryDefinition>(File.ReadAllText(file));
        string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
        int count = RunAll(definition, d => JsonUtility.FromJson<RecoveryDefinition>(JsonUtility.ToJson(d)), s =>
        {
            string checkpoint = Path.Combine(output, "native-checkpoint.json");
            File.WriteAllText(checkpoint, JsonUtility.ToJson(s));
            return JsonUtility.FromJson<RecoverySnapshot>(File.ReadAllText(checkpoint));
        });
        File.WriteAllText(Path.Combine(output, "native-result.json"), JsonUtility.ToJson(new NativeResult
            { checks = count, contractHash = definition.ContractHash(), level = "native JsonUtility + checkpoint file; trusted battle fixtures; no Play/rewards" }, true));
        Debug.Log("CODE082 NATIVE ROUTE RULES " + count + " PASS (trusted battle fixtures; no Play/rewards)");
    }
#endif
}
