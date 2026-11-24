#if UNITY_5_3_OR_NEWER
using System;
using System.Collections.Generic;
using Delivery.RecoveryExpedition;

// TEST composition only: no product loader, routing, default profile, rewards or migration.
public sealed class DeliveryGrowthBCVerification
{
    private readonly DeliveryGrowthLedgerV2 ledger;
    private readonly DeliveryGrowthV2Token token;
    private readonly string sourceHash;
    private readonly List<BattleProof> proofs = new();
    private DeliveryGrowthV2RunState? terminalIntent;
    private RecoveryToken? closingToken;
    public RecoveryBattleAdapter B { get; }
    public DeliverySealChallenge C { get; }
    public Guid RunId => Guid.Parse(token.RunId);
    public string ProfileId => token.ProfileId;
    public string FrozenContractHash => token.ContractHash;
    public DeliveryGrowthV2Snapshot Snapshot => ledger.Snapshot;
    private sealed class BattleProof
    {
        public DeliveryRun source;
        public DeliveryBattleResult result;
        public bool won, failed;
    }
    private DeliveryGrowthBCVerification(IDeliveryGrowthV2Store store, DeliveryGrowthV2Catalog catalog,
        string profile, string contract, int version, int tier, RecoveryBattleAdapter b, DeliverySealChallenge c, string hash)
    {
        TestCatalog(catalog);
        B = b; C = c; sourceHash = hash;
        string run = B != null ? B.Token.RunId : C.RunId.ToString("D");
        ledger = new DeliveryGrowthLedgerV2(store, catalog, profile);
        if (ledger.Snapshot.runs.Exists(r => r.id == run)) throw new ArgumentException("A fresh TEST execution identity is required; no session reconstruction.");
        token = ledger.BeginRun(Guid.Parse(run), contract, version, tier);
        if (C != null) ObserveCurrentBattle();
    }
    private static bool TestId(string id) => id != null && (id.StartsWith("TEST_", StringComparison.Ordinal) || id.StartsWith("TEST-", StringComparison.Ordinal));
    private static void TestCatalog(DeliveryGrowthV2Catalog catalog)
    {
        if (catalog == null) throw new ArgumentNullException(nameof(catalog));
        catalog.Validate();
        if (!TestId(catalog.id)) throw new ArgumentException("TEST catalog required.");
        foreach (var ids in new[] { catalog.materialIds, catalog.equipmentIds, catalog.slotIds, catalog.rarityIds })
            foreach (string id in ids) if (!TestId(id)) throw new ArgumentException("Only TEST identities may be registered.");
        foreach (var row in catalog.contracts)
            if (!TestId(row.id) || !TestId(row.activityId) || row.completionId != "" && !TestId(row.completionId) || row.claimKey != "" && !TestId(row.claimKey))
                throw new ArgumentException("Only TEST contracts/completions/claims may be registered.");
        foreach (var row in catalog.recipes) if (!TestId(row.id)) throw new ArgumentException("Only TEST recipes.");
    }
    public static DeliveryGrowthBCVerification BeginB(IDeliveryGrowthV2Store store, DeliveryGrowthV2Catalog catalog, string contract, int version,
        int tier, RecoveryDefinition route, RecoveryStart identity, RecoveryBattleDefinition battles)
    {
        Mode(catalog, contract, version, "TEST_B_");
        if (route == null || route.id == null || !route.id.Contains("TEST") || battles == null || !battles.testOnly)
            throw new ArgumentException("Explicit TEST B definitions required.");
        var session = new RecoveryBattleAdapter(route, identity, battles);
        return new DeliveryGrowthBCVerification(store, catalog, identity.profileId, contract, version, tier, session, null, session.Capture().contractHash);
    }
    public static DeliveryGrowthBCVerification BeginC(IDeliveryGrowthV2Store store, DeliveryGrowthV2Catalog catalog, string profile, string contract,
        int version, int tier, DeliverySealChallengeDefinition definition)
    {
        Mode(catalog, contract, version, "TEST_C_");
        var session = new DeliverySealChallenge(definition);
        return new DeliveryGrowthBCVerification(store, catalog, profile, contract, version, tier, null, session,
            DeliveryGrowthV2Catalog.Hash(UnityEngine.JsonUtility.ToJson(definition.Snapshot())));
    }
    private static void Mode(DeliveryGrowthV2Catalog catalog, string id, int version, string activityPrefix)
    {
        TestCatalog(catalog);
        var row = Array.Find(catalog.contracts, r => r.id == id && r.version == version);
        if (row == null || !row.activityId.StartsWith(activityPrefix, StringComparison.Ordinal))
            throw new ArgumentException("TEST activity family does not match B/C source.");
    }
    private void Identity()
    {
        if (B != null)
        {
            var snapshot = B.Capture();
            if (snapshot.start.profileId != token.ProfileId || snapshot.start.runId != token.RunId || snapshot.contractHash != sourceHash)
                throw new InvalidOperationException("B execution identity/route changed.");
        }
        else if (C.RunId.ToString("D") != token.RunId) throw new InvalidOperationException("C restarted; old settlement context cannot follow the new run.");
    }
    // Call once after each real battle is created, BEFORE any combat input. Missing proof fails closed.
    // This observes model callbacks; it never accepts a won bool or a caller-created result.
    public bool ObserveCurrentBattle()
    {
        Identity();
        var battle = B != null ? B.Battle : C.Battle;
        if (terminalIntent.HasValue || battle == null || battle.State != DeliveryState.Battle || proofs.Exists(p => ReferenceEquals(p.source, battle))) return false;
        int generation = battle.Generation;
        var roster = battle.Enemies.ToArray(); var killed = new HashSet<int>();
        var proof = new BattleProof { source = battle }; proofs.Add(proof);
        battle.EnemyDamaged += hit =>
        {
            if (hit.Generation == generation && hit.HpBefore > 0 && hit.HpAfter == 0) killed.Add(hit.EnemyId);
        };
        battle.Finished += result =>
        {
            if (!ReferenceEquals(result, battle.Result) || battle.Generation != generation) return;
            proof.result = result;
            proof.failed = result.State == DeliveryState.Failed && result.Health == 0 && battle.Health == 0;
            bool won = result.State == DeliveryState.Won && result.Health > 0 && result.Health == battle.Health && battle.Enemies.Count == roster.Length && roster.Length > 0;
            for (int i = 0; i < roster.Length; i++)
                won &= ReferenceEquals(roster[i], battle.Enemies[i]) && roster[i].Health == 0 && killed.Contains(roster[i].Id);
            proof.won = won;
        };
        return true;
    }
    private bool FinalProof()
    {
        var final = B != null ? B.Battle : C.Battle;
        int wins = proofs.FindAll(p => p.won).Count;
        if (!proofs.Exists(p => ReferenceEquals(p.source, final) && p.won && ReferenceEquals(p.result, final.Result))) return false;
        if (B != null)
        {
            var snapshot = B.Capture();
            int cleared = snapshot.commands.FindAll(c => c.kind == RecoveryCommandKind.BattleEnd && c.flag).Count;
            return B.CompletionEligible && B.Health > 0 && B.CurrentNode.kind == RecoveryNodeKind.Boss && cleared == wins;
        }
        return C.Health > 0 && C.ClearedRounds == C.TotalRounds && wins == C.TotalRounds &&
            (C.State == DeliverySealChallengeState.Eligible || C.State == DeliverySealChallengeState.Completed && C.Completion != null && C.Completion.RunId == RunId);
    }
    // Explicit user/test-controller finalisation. Re-read on I/O uncertainty using THIS context.
    public DeliveryGrowthV2Receipt Confirm(Guid expectedRun)
    {
        Identity();
        if (expectedRun != RunId || terminalIntent.HasValue && terminalIntent != DeliveryGrowthV2RunState.Completed)
            throw new InvalidOperationException("Foreign run or conflicting termination.");
        var receipt = ledger.Receipt(RunId);
        if (receipt != null)
        {
            if (!SameSettlement(receipt)) throw new InvalidOperationException("Not this successful settlement.");
            CloseBFromCommittedReceipt();
            return receipt;
        }
        if (!FinalProof()) throw new InvalidOperationException("Final real victory and survival required; intermediate states pay nothing.");
        if (C != null && C.State == DeliverySealChallengeState.Eligible && !C.TryConfirm(C.Token, out _))
            throw new InvalidOperationException("C explicit completion rejected.");
        terminalIntent = DeliveryGrowthV2RunState.Completed;
        ledger.MarkEligible(token);
        receipt = ledger.Complete(token);
        CloseBFromCommittedReceipt();
        return receipt;
    }
    private bool SameSettlement(DeliveryGrowthV2Receipt receipt) => receipt != null && receipt.kind == DeliveryGrowthV2ReceiptKind.Settlement &&
        receipt.id == token.RunId && receipt.runId == token.RunId && receipt.profileId == token.ProfileId &&
        receipt.contractHash == token.ContractHash && receipt.outcome == DeliveryGrowthV2RunState.Completed;
    private void CloseBFromCommittedReceipt()
    {
        if (B == null) return;
        if (B.State == RecoveryState.Eligible)
        {
            if (!FinalProof()) throw new InvalidOperationException("B lacks verified final execution proof.");
            closingToken ??= B.Token;
        }
        if (!closingToken.HasValue || !B.CloseAfterExternalCommit(closingToken.Value, token.ContractHash, () =>
        {
            var saved = ledger.Receipt(RunId); // Read back durable commit, never trust only Complete's return.
            return !SameSettlement(saved) ? null : new RecoveryCommittedReceipt(saved.profileId, saved.runId, saved.contractHash,
                saved.id, RecoveryCommitOutcome.Completed);
        })) throw new InvalidOperationException("B close requires the same durable completed receipt; retry original request.");
    }
    public DeliveryGrowthV2Receipt RecordFailure()
    {
        Identity();
        if (terminalIntent.HasValue && terminalIntent != DeliveryGrowthV2RunState.Failed) throw new InvalidOperationException("Conflicting termination.");
        if (!(B != null ? B.State == RecoveryState.Failed : C.State == DeliverySealChallengeState.Failed) || !proofs.Exists(p => p.failed))
            throw new InvalidOperationException("Actual failed battle required.");
        terminalIntent = DeliveryGrowthV2RunState.Failed;
        return ledger.EndRun(token, DeliveryGrowthV2RunState.Failed);
    }
    public DeliveryGrowthV2Receipt Abandon()
    {
        Identity();
        if (terminalIntent.HasValue && terminalIntent != DeliveryGrowthV2RunState.Abandoned) throw new InvalidOperationException("Conflicting termination.");
        if (!terminalIntent.HasValue)
        {
            if (B != null)
            {
                if (B.CompletionEligible || !B.Abandon(B.Token)) throw new InvalidOperationException("B cannot abandon this final state.");
            }
            else
            {
                if (C.State != DeliverySealChallengeState.Fighting && C.State != DeliverySealChallengeState.Preparing)
                    throw new InvalidOperationException("C cannot abandon this final state.");
                C.Close();
            }
            terminalIntent = DeliveryGrowthV2RunState.Abandoned;
        }
        return ledger.EndRun(token, DeliveryGrowthV2RunState.Abandoned);
    }
}
#endif
