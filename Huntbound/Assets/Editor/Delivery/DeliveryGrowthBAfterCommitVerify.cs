using System;
using System.IO;
using Delivery.RecoveryExpedition;
using UnityEngine;

public static class DeliveryGrowthBAfterCommitVerify
{
    private static string root;
    private static int checks;
    private static long input;
    private sealed class Store : IDeliveryGrowthV2Store
    {
        public IDeliveryGrowthV2Store inner;
        public int writes, reads, beforeAt, afterAt, readAt, settlementReadOffset;
        public string Read()
        {
            reads++;
            if (reads == readAt) { readAt = 0; throw new IOException("TEST read uncertainty"); }
            return inner.Read();
        }
        public void CompareExchange(string expected, string next)
        {
            if (writes + 1 == beforeAt) { beforeAt = 0; throw new IOException("TEST before commit"); }
            inner.CompareExchange(expected, next); writes++;
            if (settlementReadOffset > 0 && JsonUtility.FromJson<DeliveryGrowthV2Snapshot>(next).receipts.Count > 0)
            { readAt = reads + settlementReadOffset; settlementReadOffset = 0; }
            if (writes == afterAt) { afterAt = 0; throw new IOException("TEST after commit response"); }
        }
    }
    private sealed class Context
    {
        public Store store;
        public DeliveryGrowthBCVerification bridge;
    }
    private static void Check(bool pass, string description)
    { if (!pass) throw new InvalidOperationException("CODE095 FAIL: " + description); checks++; Debug.Log("CODE095 PASS: " + description); }
    private static void Io(Action action, string description)
    { bool caught = false; try { action(); } catch (IOException) { caught = true; } Check(caught, description); }
    private static RecoveryDefinition Route() => JsonUtility.FromJson<RecoveryDefinition>(File.ReadAllText(Path.Combine(root, "test-route.json")));
    private static IDeliveryGrowthV2Store Atomic(string path)
    {
        var atomic = new DeliveryProgressStore(path);
        return new DeliveryGrowthV2AtomicBridge(atomic.Read, atomic.CompareExchange);
    }
    private static Context New()
    {
        string profile = Guid.NewGuid().ToString("D");
        var files = new DeliveryGrowthV2ProfileFiles(Path.Combine(root, "close-profiles"), profile, Atomic);
        var store = new Store { inner = files.Open(files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2)) };
        var route = Route();
        var identity = new RecoveryStart { profileId = profile, runId = Guid.NewGuid().ToString("D"),
            loadout = new RecoveryStats { maximumHealth = 100, basicHp = 12, basicGuard = 12, resendHp = 24, resendGuard = 24 } };
        for (int seed = 0; seed < 100; seed++)
        {
            identity.seed = seed;
            if (new System.Collections.Generic.List<string>(new RecoveryRun(route, identity).OfferedBuffs).Contains("B_TEMP_HEALTH")) break;
        }
        var bridge = DeliveryGrowthBCVerification.BeginB(store,
            JsonUtility.FromJson<DeliveryGrowthV2Catalog>(File.ReadAllText(Path.Combine(root, "test-catalog.json"))), "TEST_B", 1, 1, route, identity,
            JsonUtility.FromJson<RecoveryBattleDefinition>(File.ReadAllText(Path.Combine(root, "test-battles.json"))));
        return new Context { bridge = bridge, store = store };
    }
    private static void Win(Context c, bool absorb = false)
    {
        var b = c.bridge.B; var token = b.Token;
        Check(b.TryStart(token) && c.bridge.ObserveCurrentBattle(), "observe actual B battle");
        if (absorb)
        {
            b.Battle.BeginEnemyAttack(b.Battle.Enemies[0], "patrol-marked", false);
            Check(b.TryCommand(token, DeliveryAction.Special, ++input, Vector2.right), "real attack absorbed");
            b.TryTick(token, .5, Vector2.zero);
            Check(b.Battle.Envelope, "real stored attack before victory");
        }
        for (int i = 0; i < 3000 && b.State == RecoveryState.Fighting; i++)
        {
            var enemy = b.Battle.Enemies.Find(e => e.Health > 0);
            Vector2 delta = enemy == null ? Vector2.zero : enemy.Position - b.Battle.PlayerPosition;
            b.TryCommand(token, DeliveryAction.Attack, ++input, delta.normalized);
            b.TryTick(token, .02, delta.magnitude > b.Battle.Config.range * .75f ? delta.normalized : Vector2.zero);
        }
        Check(b.State != RecoveryState.Fighting && b.Battle.Result?.State == DeliveryState.Won, "actual model damage victory");
    }
    private static RecoveryCommittedReceipt Projection(Context c, string profile = null, string run = null, string hash = null,
        string receipt = null, RecoveryCommitOutcome outcome = RecoveryCommitOutcome.Completed)
        => new(profile ?? c.bridge.ProfileId, run ?? c.bridge.RunId.ToString("D"), hash ?? c.bridge.FrozenContractHash,
            receipt ?? c.bridge.RunId.ToString("D"), outcome);
    private static void NoClose(Context c, RecoveryToken token, Func<RecoveryCommittedReceipt> reader, string label)
    {
        string before = JsonUtility.ToJson(c.bridge.B.Capture()), payload = c.store.Read(); int writes = c.store.writes;
        Check(!c.bridge.B.CloseAfterExternalCommit(token, c.bridge.FrozenContractHash, reader), label);
        Check(JsonUtility.ToJson(c.bridge.B.Capture()) == before && c.store.Read() == payload && c.store.writes == writes, label + " state/payload/writes unchanged");
    }
    private static void Ready(Context c)
    {
        int queries = 0;
        NoClose(c, c.bridge.B.Token, () => { queries++; return Projection(c); }, "initial battle cannot close");
        Check(queries == 0, "nonfinal state does not query commit reader");
        Win(c, true); NoClose(c, c.bridge.B.Token, () => Projection(c), "intermediate victory cannot close");
        var b = c.bridge.B;
        Check(b.ChooseBuff(b.Token, "B_TEMP_HEALTH") && b.ChooseBranch(b.Token, "safe"), "select real maximum-health temporary buff");
        while (b.State == RecoveryState.Moving)
        {
            Check(b.Advance(b.Token), "advance B route");
            if (b.State == RecoveryState.Supply) Check(b.ResolveSupply(b.Token, false), "skip optional supply");
            else Win(c);
        }
        Check(b.CompletionEligible && b.Capture().selectedBuff == "B_TEMP_HEALTH" && b.EffectiveStats.maximumHealth == 120 && b.Health == 120 &&
            b.StoredAttack != null && b.Capture().storedAction == "patrol-dash", "final eligible retains HP120/buff/envelope before durable settlement");
        Check(c.bridge.Snapshot.receipts.Count == 0, "final eligibility is not a settlement");
    }
    private static void BadReceipts(Context c)
    {
        var t = c.bridge.B.Token;
        NoClose(c, new RecoveryToken(Guid.NewGuid().ToString("D"), t.NodeId, t.Revision, t.EntryId), () => Projection(c), "foreign run token");
        NoClose(c, new RecoveryToken(t.RunId, "wrong-node", t.Revision, t.EntryId), () => Projection(c), "wrong node token");
        NoClose(c, new RecoveryToken(t.RunId, t.NodeId, t.Revision - 1, t.EntryId), () => Projection(c), "stale revision token");
        NoClose(c, new RecoveryToken(t.RunId, t.NodeId, t.Revision, t.EntryId + 1), () => Projection(c), "wrong entry token");
        NoClose(c, t, () => null, "unconfirmed missing receipt");
        NoClose(c, t, () => Projection(c, profile: Guid.NewGuid().ToString("D")), "foreign receipt profile");
        NoClose(c, t, () => Projection(c, run: Guid.NewGuid().ToString("D")), "foreign receipt run");
        NoClose(c, t, () => Projection(c, hash: new string('a', 64)), "wrong receipt contract");
        NoClose(c, t, () => Projection(c, receipt: Guid.NewGuid().ToString("D")), "wrong settlement receipt ID");
        foreach (var state in new[] { RecoveryCommitOutcome.Unknown, RecoveryCommitOutcome.Failed, RecoveryCommitOutcome.Abandoned })
            NoClose(c, t, () => Projection(c, outcome: state), "noncompleted receipt " + state);
        string before = JsonUtility.ToJson(c.bridge.B.Capture());
        Io(() => c.bridge.B.CloseAfterExternalCommit(t, c.bridge.FrozenContractHash, () => throw new IOException("TEST receipt unavailable")), "receipt read uncertainty propagates");
        Check(JsonUtility.ToJson(c.bridge.B.Capture()) == before, "receipt read error retains temporary effects and route");
    }
    private static void Closed(Context c, RecoveryToken finalToken)
    {
        var b = c.bridge.B; long revision = b.Capture().revision;
        var receipt = c.bridge.Confirm(c.bridge.RunId); var snapshot = b.Capture();
        Check(b.State == RecoveryState.Closed && snapshot.revision == revision + 1 && snapshot.commands.FindAll(x => x.kind == RecoveryCommandKind.ExternalCompletion).Count == 1,
            "one durable receipt advances route closure exactly once");
        Check(b.StoredAttack == null && snapshot.storedAction == "" && snapshot.selectedBuff == "" && b.Health == 100 && b.EffectiveStats.maximumHealth == 100,
            "close clears actual stored payload and temporary buff, clamps HP to baseline");
        Check(b.Battle.StoredAttack == null && !b.Battle.Queued && !b.Battle.Absorbing && !b.Battle.Resending, "battle transient actions remain cleared");
        Check(receipt.outcome == DeliveryGrowthV2RunState.Completed && receipt.rewardGranted && c.bridge.Snapshot.receipts.Count == 1 && c.bridge.Snapshot.equipment.Count == 1,
            "same ledger/run completed once");
        string closed = JsonUtility.ToJson(snapshot), payload = c.store.Read(); int writes = c.store.writes;
        Check(JsonUtility.ToJson(c.bridge.Confirm(c.bridge.RunId)) == JsonUtility.ToJson(receipt) && c.store.writes == writes && c.store.Read() == payload &&
            JsonUtility.ToJson(b.Capture()) == closed, "successful re-entry returns same receipt without writes or route progression");
        Check(b.CloseAfterExternalCommit(finalToken, c.bridge.FrozenContractHash, () =>
        {
            var saved = c.bridge.Snapshot.receipts.Find(r => r.id == receipt.id);
            return new RecoveryCommittedReceipt(saved.profileId, saved.runId, saved.contractHash, saved.id, RecoveryCommitOutcome.Completed);
        }) && JsonUtility.ToJson(b.Capture()) == closed, "exact original close request is idempotent");
        NoClose(c, b.Token, () => Projection(c), "post-close revision is not the original request token");
        c.store.readAt = c.store.reads + 2; // Initial Confirm receipt query succeeds; closure receipt reread fails.
        Io(() => c.bridge.Confirm(c.bridge.RunId), "closed-state receipt reread uncertainty");
        Check(JsonUtility.ToJson(b.Capture()) == closed && c.store.writes == writes, "closed uncertainty cannot create progress or payment");
        Check(JsonUtility.ToJson(c.bridge.Confirm(c.bridge.RunId)) == JsonUtility.ToJson(receipt) && JsonUtility.ToJson(b.Capture()) == closed, "same closed request recovers by requery");
    }
    private static void Fault(string mode)
    {
        var c = New(); Ready(c); var t = c.bridge.B.Token;
        switch (mode)
        {
            case "before-eligibility": c.store.beforeAt = c.store.writes + 1; break;
            case "after-eligibility": c.store.afterAt = c.store.writes + 1; break;
            case "before-settlement": c.store.beforeAt = c.store.writes + 2; break;
            case "after-settlement": c.store.afterAt = c.store.writes + 2; break;
            case "commit-readback": c.store.settlementReadOffset = 1; break;
            case "close-readback": c.store.settlementReadOffset = 2; break;
            case "initial-receipt-query": c.store.readAt = c.store.reads + 1; break;
        }
        Io(() => c.bridge.Confirm(c.bridge.RunId), mode + " injected");
        Check(c.bridge.B.CompletionEligible && c.bridge.B.Capture().revision == t.Revision && c.bridge.B.StoredAttack != null &&
            c.bridge.B.EffectiveStats.maximumHealth == 120, mode + " never closes/clears while commit unconfirmed");
        bool paid = mode == "after-settlement" || mode == "commit-readback" || mode == "close-readback";
        Check(c.bridge.Snapshot.receipts.Count == (paid ? 1 : 0), mode + " committed state distinguished from response");
        Closed(c, t);
    }
    private static void Terminal(bool fail)
    {
        var c = New(); var b = c.bridge.B;
        if (fail)
        {
            b.TryStart(b.Token); c.bridge.ObserveCurrentBattle(); b.Battle.Hurt(100); b.TryResolve(b.Token, b.Battle, b.Battle.Result); c.bridge.RecordFailure();
        }
        else c.bridge.Abandon();
        NoClose(c, b.Token, () => Projection(c), fail ? "failed route cannot close as success" : "abandoned route cannot close as success");
        Check(c.bridge.Snapshot.equipment.Count == 0 && c.bridge.Snapshot.balances.Count == 0, "failure/abandon still pays zero");
    }
    public static void RunBatch()
    {
        if (!Application.isBatchMode || !Application.dataPath.Replace('\\', '/').EndsWith("/evidence/CODE-095/Huntbound/Assets", StringComparison.Ordinal))
            throw new InvalidOperationException("Dedicated CODE095 batch project only.");
        root = Directory.GetParent(Application.dataPath).Parent.FullName; checks = 0; input = 0;
        DeliveryGrowthBCSettlementVerify.RunBatch(); // Reuses 215 real B/C regression conditions in THIS task root.
        var c = New(); Ready(c); BadReceipts(c); Closed(c, c.bridge.B.Token);
        foreach (string mode in new[] { "before-eligibility", "after-eligibility", "before-settlement", "after-settlement", "commit-readback", "close-readback", "initial-receipt-query" }) Fault(mode);
        Terminal(false); Terminal(true);
        File.WriteAllText(Path.Combine(root, "after-commit-result.txt"), "CODE095 AFTER COMMIT " + checks + " PASS\nReal B/model+V2 file store; TEST only. Existing B/C regression result is result.txt.\n");
    }
}
