using System;
using System.IO;
using System.Collections.Generic;
using Delivery.RecoveryExpedition;
using UnityEngine;

// Isolated batch only. External TEST catalogs are never registered in Resources.
public static class DeliveryGrowthBCSettlementVerify
{
    private static string root;
    private static int checks;
    private static long input;
    [Serializable] private sealed class ReloadCase
    { public string profile, run, receiptJson, fileHash; public int equipmentCount = 1, receiptCount = 1; }
    [Serializable] private sealed class ReloadCases { public List<ReloadCase> cases = new(); }
    private static ReloadCases reloads;
    private sealed class Store : IDeliveryGrowthV2Store
    {
        public IDeliveryGrowthV2Store inner;
        public int writes;
        public int throwAfterWrite;
        public string Read() => inner.Read();
        public void CompareExchange(string expected, string replacement)
        {
            inner.CompareExchange(expected, replacement); writes++;
            if (writes == throwAfterWrite) throw new IOException("TEST committed-response fault");
        }
    }
    private sealed class Context
    {
        public string profile;
        public Store store;
        public DeliveryGrowthV2ProfileFiles files;
        public DeliveryGrowthBCVerification bridge;
    }
    private static DeliveryGrowthV2Catalog Catalog() => JsonUtility.FromJson<DeliveryGrowthV2Catalog>(File.ReadAllText(Path.Combine(root, "test-catalog.json")));
    private static RecoveryDefinition Route() => JsonUtility.FromJson<RecoveryDefinition>(File.ReadAllText(Path.Combine(root, "test-route.json")));
    private static RecoveryBattleDefinition Battles() => JsonUtility.FromJson<RecoveryBattleDefinition>(File.ReadAllText(Path.Combine(root, "test-battles.json")));
    private static DeliverySealChallengeDefinition Challenge() => JsonUtility.FromJson<DeliverySealChallengeDefinition>(File.ReadAllText(Path.Combine(root, "test-challenge.json")));
    private static IDeliveryGrowthV2Store Atomic(string path)
    {
        var atomic = new DeliveryProgressStore(path);
        return new DeliveryGrowthV2AtomicBridge(atomic.Read, atomic.CompareExchange);
    }
    private static void Check(bool value, string label)
    { if (!value) throw new InvalidOperationException("CODE092 FAIL: " + label); checks++; Debug.Log("CODE092 PASS: " + label); }
    private static void Reject(Action action, string label)
    {
        bool rejected = false;
        try { action(); } catch (InvalidOperationException) { rejected = true; } catch (ArgumentException) { rejected = true; }
        Check(rejected, label);
    }
    private static Context New(bool b, DeliveryGrowthV2Catalog catalog = null)
    {
        var ctx = new Context { profile = Guid.NewGuid().ToString("D") };
        ctx.files = new DeliveryGrowthV2ProfileFiles(Path.Combine(root, "profiles"), ctx.profile, Atomic);
        var selection = ctx.files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2);
        ctx.store = new Store { inner = ctx.files.Open(selection) };
        catalog ??= Catalog();
        ctx.bridge = b ? DeliveryGrowthBCVerification.BeginB(ctx.store, catalog, "TEST_B", 1, 1, Route(),
            new RecoveryStart { profileId = ctx.profile, runId = Guid.NewGuid().ToString("D"), seed = 3,
                loadout = new RecoveryStats { maximumHealth = 100, basicHp = 12, basicGuard = 12, resendHp = 24, resendGuard = 24 } }, Battles()) :
            DeliveryGrowthBCVerification.BeginC(ctx.store, catalog, ctx.profile, "TEST_C", 1, 1, Challenge());
        return ctx;
    }
    private static void Zero(Context c, string label)
    {
        var s = c.bridge.Snapshot;
        Check(s.balances.Count == 0 && s.equipment.Count == 0 && !s.receipts.Exists(r => r.rewardGranted), label);
    }
    private static void UnpaidConfirm(Context c, string label)
    {
        string before = c.store.Read(); int writes = c.store.writes;
        Reject(() => c.bridge.Confirm(c.bridge.RunId), label);
        Check(c.store.Read() == before && c.store.writes == writes, label + " no ledger writes"); Zero(c, label + " zero payout");
    }
    private static void WinB(Context c)
    {
        var b = c.bridge.B; var token = b.Token;
        Check(b.TryStart(token) && c.bridge.ObserveCurrentBattle(), "B start and bind actual battle before input");
        Check(!c.bridge.ObserveCurrentBattle(), "B duplicate observation rejected");
        for (int i = 0; i < 3000 && b.State == RecoveryState.Fighting; i++)
        {
            var enemy = b.Battle.Enemies.Find(e => e.Health > 0);
            Vector2 direction = enemy == null ? Vector2.zero : enemy.Position - b.Battle.PlayerPosition;
            b.TryCommand(token, DeliveryAction.Attack, ++input, direction.normalized);
            b.TryTick(token, .02, direction.magnitude > b.Battle.Config.range * .75f ? direction.normalized : Vector2.zero);
        }
        Check(b.State != RecoveryState.Fighting && b.Battle.Result?.State == DeliveryState.Won, "B actual Attack/Tick victory");
    }
    private static void FinishB(Context c)
    {
        WinB(c); UnpaidConfirm(c, "B first room cannot settle");
        var b = c.bridge.B;
        Check(b.ChooseBuff(b.Token, "") && b.ChooseBranch(b.Token, "safe"), "B explicit no-buff and safe branch");
        while (b.State == RecoveryState.Moving)
        {
            Check(b.Advance(b.Token), "B next room");
            if (b.State == RecoveryState.Supply) Check(b.ResolveSupply(b.Token, false), "B explicit supply skip");
            else WinB(c);
            if (!b.CompletionEligible) UnpaidConfirm(c, "B intermediate boundary cannot settle");
        }
        Check(b.CompletionEligible && b.Health > 0, "B final real victory only grants eligibility");
        Zero(c, "B eligibility is still unpaid");
    }
    private static void WinC(Context c)
    {
        var s = c.bridge.C; var token = s.Token;
        c.bridge.ObserveCurrentBattle(); // Initial round is observed by constructor; later rounds are explicit.
        for (int i = 0; i < 3000 && s.State == DeliverySealChallengeState.Fighting; i++)
        {
            var delta = s.Battle.Enemies[0].Position - s.Battle.PlayerPosition;
            s.Command(token, DeliveryAction.Attack, ++input, delta.normalized);
            s.Tick(token, .02, delta.magnitude > s.Battle.Config.range * .75f ? delta.normalized : Vector2.zero);
        }
        Check(s.State != DeliverySealChallengeState.Fighting && s.Battle.Result?.State == DeliveryState.Won, "C actual Attack/Tick victory");
    }
    private static void FinishC(Context c)
    {
        WinC(c); Check(c.bridge.C.State == DeliverySealChallengeState.Preparing, "C round1 enters preparation");
        UnpaidConfirm(c, "C intermediate round cannot settle");
        c.bridge.C.Tick(c.bridge.C.Token, c.bridge.C.PreparationRemaining, Vector2.zero);
        WinC(c); Check(c.bridge.C.State == DeliverySealChallengeState.Eligible && c.bridge.C.Completion == null, "C final victory is eligible but not confirmed");
        Zero(c, "C eligibility is still unpaid");
    }
    private static void Reward(Context c, bool b)
    {
        var bridge = c.bridge; Guid run = bridge.RunId;
        int writes = c.store.writes;
        Reject(() => bridge.Confirm(Guid.NewGuid()), "foreign run rejected");
        Check(c.store.writes == writes, "foreign confirmation writes zero");
        var receipt = bridge.Confirm(run);
        Check(receipt.id == run.ToString("D") && receipt.runId == receipt.id && receipt.profileId == c.profile && receipt.contractHash == bridge.FrozenContractHash &&
            receipt.tier == 1 && receipt.contractVersion == 1 && receipt.rewardGranted && receipt.outcome == DeliveryGrowthV2RunState.Completed, "frozen execution/profile/contract/tier receipt");
        Check(receipt.materials.Count == 2 && receipt.materials.Exists(r => r.itemId == "TEST_PART" && r.delta == (b ? 9 : 7)) &&
            receipt.materials.Exists(r => r.itemId == (b ? "TEST_FABRIC" : "TEST_RESIDUE") && r.delta == (b ? 6 : 5)), "correct B/C TEST material vector");
        Check(receipt.equipment.Count == 1 && receipt.equipment[0].definitionId == (b ? "TEST_ARMOR" : "TEST_ACCESSORY") && receipt.equipment[0].tier == 1, "correct B armor / C accessory");
        Check(bridge.Snapshot.receipts.Count == 1 && bridge.Snapshot.equipment.Count == 1, "one atomic settlement and equipment instance");
        string payload = c.store.Read(), json = JsonUtility.ToJson(receipt); writes = c.store.writes;
        Check(JsonUtility.ToJson(bridge.Confirm(run)) == json && c.store.Read() == payload && c.store.writes == writes, "same receipt requery pays/writes zero");
        Reject(() => bridge.Abandon(), "success cannot turn into abandonment");
        var reopened = new DeliveryGrowthV2ProfileFiles(Path.Combine(root, "profiles"), c.profile, Atomic);
        var ledger = new DeliveryGrowthLedgerV2(reopened.Open(reopened.OpenExisting(DeliveryGrowthWriterVersion.V2)), Catalog(), c.profile);
        Check(JsonUtility.ToJson(ledger.Receipt(run)) == json, "real file close/reopen returns same receipt");
        reloads.cases.Add(new ReloadCase { profile = c.profile, run = run.ToString("D"), receiptJson = json, fileHash = HashFile(c.files.RecordPath) });
        if (b) Check(bridge.B.State == RecoveryState.Closed && !bridge.B.CompletionEligible, "B closes only after durable settlement");
        else Check(bridge.C.State == DeliverySealChallengeState.Completed && bridge.C.Completion.RunId == run, "C explicit completion matches receipt");
    }
    private static string HashFile(string path) => DeliveryGrowthV2Catalog.Hash(Convert.ToBase64String(File.ReadAllBytes(path)));
    private static void Terminal(bool b, bool abandon)
    {
        var c = New(b);
        if (abandon)
        {
            if (!b) WinC(c); // Explicit abandonment during the inter-round preparation.
            var r = c.bridge.Abandon(); Check(r.outcome == DeliveryGrowthV2RunState.Abandoned && !r.rewardGranted, "explicit abandon receipt zero");
            Check(JsonUtility.ToJson(c.bridge.Abandon()) == JsonUtility.ToJson(r), "abandon idempotent");
        }
        else
        {
            if (b) { Check(c.bridge.B.TryStart(c.bridge.B.Token) && c.bridge.ObserveCurrentBattle(), "B failure battle bound"); c.bridge.B.Battle.Hurt(100); Check(c.bridge.B.TryResolve(c.bridge.B.Token, c.bridge.B.Battle, c.bridge.B.Battle.Result), "B actual failed result resolved"); }
            else { WinC(c); c.bridge.C.Tick(c.bridge.C.Token, c.bridge.C.PreparationRemaining, Vector2.zero); c.bridge.ObserveCurrentBattle(); c.bridge.C.Battle.Hurt(100); c.bridge.C.Tick(c.bridge.C.Token, 0, Vector2.zero); }
            var r = c.bridge.RecordFailure(); Check(r.outcome == DeliveryGrowthV2RunState.Failed && !r.rewardGranted, "real lethal result failure receipt zero");
            Check(JsonUtility.ToJson(c.bridge.RecordFailure()) == JsonUtility.ToJson(r), "failure idempotent");
        }
        Zero(c, "failed/abandoned no materials or equipment");
        Reject(() => c.bridge.Confirm(c.bridge.RunId), "terminal failure/abandon cannot become success");
    }
    private static void Boundaries()
    {
        var c = New(false); c.bridge.C.Restart();
        Reject(() => c.bridge.Confirm(c.bridge.RunId), "C restart cannot borrow original execution"); Zero(c, "restart pays zero");
        var catalog = Catalog(); var b = New(true, catalog);
        catalog.contracts[0].materials[0].amount = 999; catalog.contracts[0].equipment[0].tier = 2;
        FinishB(b); Reward(b, true); // External edits must not change the already frozen contract.
        var missingProof = New(false);
        missingProof.bridge.C.Battle.Enemies[0].Health = 0;
        missingProof.bridge.C.Tick(missingProof.bridge.C.Token, .02, Vector2.zero);
        missingProof.bridge.C.Tick(missingProof.bridge.C.Token, missingProof.bridge.C.PreparationRemaining, Vector2.zero);
        missingProof.bridge.ObserveCurrentBattle(); WinC(missingProof);
        UnpaidConfirm(missingProof, "fabricated first-round HP0 lacks actual lethal model proof");
        Reject(() => DeliveryGrowthBCVerification.BeginC(c.store, Catalog(), c.profile, "TEST_B", 1, 1, Challenge()), "B contract cannot settle C source");
        Reject(() => DeliveryGrowthBCVerification.BeginC(c.store, Catalog(), c.profile, "TEST_C", 1, 2, Challenge()), "selected tier must match contract");
        var production = Catalog(); production.materialIds[0] = "REM_MAINTENANCE_PART";
        Reject(() => DeliveryGrowthBCVerification.BeginC(c.store, production, c.profile, "TEST_C", 1, 1, Challenge()), "production catalog identity rejected");
    }
    private static void Fault(bool afterSettlement)
    {
        var c = New(false); FinishC(c);
        c.store.throwAfterWrite = c.store.writes + (afterSettlement ? 2 : 1);
        bool uncertain = false;
        try { c.bridge.Confirm(c.bridge.RunId); } catch (IOException) { uncertain = true; }
        Check(uncertain, "committed response fault injected at eligibility/settlement");
        Reward(c, false);
    }
    private static void SharedProfile()
    {
        var b = New(true); FinishB(b); var br = b.bridge.Confirm(b.bridge.RunId);
        var c = new Context { profile = b.profile, store = b.store, files = b.files };
        c.bridge = DeliveryGrowthBCVerification.BeginC(c.store, Catalog(), c.profile, "TEST_C", 1, 1, Challenge());
        // C start/intermediate states must preserve B's already settled values, not reset them.
        var prior = c.bridge.Snapshot;
        Check(prior.equipment.Count == 1 && prior.balances.Exists(x => x.itemId == "TEST_PART" && x.quantity == 9), "same-profile C start preserves B payout");
        WinC(c);
        string before = c.store.Read(); int writes = c.store.writes;
        Reject(() => c.bridge.Confirm(c.bridge.RunId), "same-profile C middle cannot pay");
        Check(c.store.Read() == before && c.store.writes == writes, "same-profile intermediate preserves exact B ledger");
        c.bridge.C.Tick(c.bridge.C.Token, c.bridge.C.PreparationRemaining, Vector2.zero); WinC(c);
        var cr = c.bridge.Confirm(c.bridge.RunId); var s = c.bridge.Snapshot;
        Check(s.balances.Count == 3 && s.balances.Exists(x => x.itemId == "TEST_PART" && x.quantity == 16) &&
            s.balances.Exists(x => x.itemId == "TEST_FABRIC" && x.quantity == 6) && s.balances.Exists(x => x.itemId == "TEST_RESIDUE" && x.quantity == 5),
            "same TEST profile adds shared parts and retains separate fabric/residue");
        Check(s.receipts.Count == 2 && s.equipment.Count == 2 && br.id != cr.id && br.equipment[0].instanceId != cr.equipment[0].instanceId,
            "B/C retain separate receipts and armor/accessory instances");
        before = c.store.Read(); writes = c.store.writes;
        Check(JsonUtility.ToJson(b.bridge.Confirm(b.bridge.RunId)) == JsonUtility.ToJson(br) &&
            JsonUtility.ToJson(c.bridge.Confirm(c.bridge.RunId)) == JsonUtility.ToJson(cr) && c.store.Read() == before && c.store.writes == writes,
            "both old receipts requery after combined growth without rewriting current balances");
        foreach (var receipt in new[] { br, cr })
            reloads.cases.Add(new ReloadCase { profile = c.profile, run = receipt.runId, receiptJson = JsonUtility.ToJson(receipt),
                fileHash = HashFile(c.files.RecordPath), equipmentCount = 2, receiptCount = 2 });
    }
    public static void RunBatch()
    {
        Guard(); checks = 0; input = 0; reloads = new ReloadCases();
        var b = New(true); UnpaidConfirm(b, "B start no reward"); FinishB(b); Reward(b, true);
        var c = New(false); UnpaidConfirm(c, "C start no reward"); FinishC(c); Reward(c, false);
        Terminal(true, false); Terminal(true, true); Terminal(false, false); Terminal(false, true);
        Boundaries(); Fault(false); Fault(true); SharedProfile();
        File.WriteAllText(Path.Combine(root, "reload-cases.json"), JsonUtility.ToJson(reloads));
        File.WriteAllText(Path.Combine(root, "result.txt"), "CODE092 " + checks + " PASS\nUnity real model callbacks + TEST V2 atomic files; no Play/product routing/profiles/migration/APK.\n");
    }
    private static void Guard()
    {
        string path = Application.dataPath.Replace('\\', '/');
        if (!Application.isBatchMode || !path.EndsWith("/evidence/CODE-092/Huntbound/Assets", StringComparison.Ordinal) &&
            !path.EndsWith("/evidence/CODE-095/Huntbound/Assets", StringComparison.Ordinal))
            throw new InvalidOperationException("Only dedicated CODE092 isolated project.");
        root = Directory.GetParent(Application.dataPath).Parent.FullName;
    }
    public static void Readback()
    {
        Guard(); checks = 0;
        var cases = JsonUtility.FromJson<ReloadCases>(File.ReadAllText(Path.Combine(root, "reload-cases.json")));
        foreach (var c in cases.cases)
        {
            var files = new DeliveryGrowthV2ProfileFiles(Path.Combine(root, "profiles"), c.profile, Atomic);
            var ledger = new DeliveryGrowthLedgerV2(files.Open(files.OpenExisting(DeliveryGrowthWriterVersion.V2)), Catalog(), c.profile);
            Check(JsonUtility.ToJson(ledger.Receipt(Guid.Parse(c.run))) == c.receiptJson && ledger.Snapshot.equipment.Count == c.equipmentCount && ledger.Snapshot.receipts.Count == c.receiptCount, "new-process exact settlement receipt and item/receipt counts");
            Check(HashFile(files.RecordPath) == c.fileHash, "new-process read leaves original TEST record bytes unchanged");
        }
        File.WriteAllText(Path.Combine(root, "readback-result.txt"), "CODE092 PROCESS READBACK " + checks + " PASS\n");
    }
}
