using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Code100;
using Des067;

namespace Delivery.Redelivery
{
    public enum ActivityKind { Redelivery, B, C }
    public enum ExecutionOutcome { Running, Eligible, Completed, Failed, Abandoned }
    public enum ItemRole { Part, Alloy, Fabric, Residue, Armor, Accessory }
    [Serializable] public sealed class RoleEntry { public string id; public ItemRole role; }
    [Serializable] public sealed class ActivityDefinition
    { public string id, gateId, contractId, executionId, executionHash; public int contractVersion, tier; public ActivityKind kind; }
    [Serializable] public sealed class ActivityCatalog
    { public int schemaVersion; public string id; public RecordDomain domain; public DeliveryGrowthV2Catalog ledger; public ActivityDefinition[] activities; public RoleEntry[] roles; }
    [Serializable] public sealed class ActivityStamp
    {
        public string profileId, catalogId, activityId, contractId, contractHash, runId, generation, executionId, executionHash;
        public string runtimeExecutionHash; // Optional for legacy redelivery; required for the explicit C contract.
        public int contractVersion, tier;
        public RecordDomain domain;
        public ActivityKind kind;
    }
    [Serializable] public sealed class ExecutionObservation { public ActivityStamp stamp; public ExecutionOutcome outcome; public bool alive, objectivesSatisfied, atEntry; }
    public interface IActivityExecution
    {
        ActivityStamp Stamp { get; }
        ExecutionObservation Observe();
        void ConfirmEnd();
        void AfterCommitted(Func<DeliveryGrowthV2Receipt> readSameReceipt);
    }
    [Serializable] public sealed class GateProof
    { public string profileId, chapterCatalogId, chapterPayloadHash, accessConfigHash, gateId; public RecordDomain domain; public long chapterRevision; public List<string> stageReceiptRefs = new(); }
    public sealed class ChapterActivityGateSource
    {
        private readonly ChapterCompletionWriter chapter;
        private readonly IFirstDeliveryReader first;
        private readonly AccessConfig access;
        public ChapterActivityGateSource(ChapterCompletionWriter chapter, IFirstDeliveryReader first, AccessConfig access)
        {
            this.chapter = chapter ?? throw new ArgumentNullException(nameof(chapter)); this.first = first ?? throw new ArgumentNullException(nameof(first));
            this.access = DeliveryGrowthV2Catalog.Copy(access);
            if (this.access?.access == null) throw new ArgumentException("Explicit INT055 access config required.");
            string[] ids = { "REDELIVERY_T1", "B_T1", "C_T1" };
            for (int i = 0; i < ids.Length; i++)
            {
                var gate = Array.Find(this.access.access, a => a.id == ids[i]); var expected = new HashSet<string>();
                for (int n = 1; n <= i + 2; n++) expected.Add("MAIN_1_" + n);
                if (gate?.requires == null || gate.requires.Length != expected.Count || !expected.SetEquals(gate.requires))
                    throw new ArgumentException("1-2/1-3/1-4 exact main prerequisites required.");
            }
        }
        public GateProof Read(string profile, RecordDomain domain, string gateId)
        {
            var snapshot = chapter.Snapshot;
            if (snapshot.profileId != profile || snapshot.domain != domain) throw new InvalidOperationException("Foreign chapter profile/domain.");
            var report = new StageAccessModel(access, new ChapterCompletionSource("new-main", chapter), new FirstDeliverySource("old-growth", first)).Evaluate(profile);
            var gate = report.access.Find(g => g.id == gateId);
            if (report.status != "Ready" || gate == null || !gate.unlocked) throw new InvalidOperationException("Exact committed main gate is locked/unavailable: " + gateId);
            var rule = Array.Find(access.access, g => g.id == gateId);
            var proof = new GateProof { profileId = profile, domain = domain, chapterCatalogId = snapshot.catalogId, chapterPayloadHash = snapshot.payloadHash,
                chapterRevision = snapshot.revision, accessConfigHash = report.configHash, gateId = gateId };
            foreach (string required in rule.requires)
            {
                var stage = report.stages.Find(s => s.id == required);
                if (stage == null || !stage.completed || stage.proof.Count == 0) throw new InvalidOperationException("Missing exact main receipt.");
                foreach (var fact in stage.proof) proof.stageReceiptRefs.Add(required + "|" + fact.sourceId + "|" + fact.runId + "|" + fact.contractHash);
            }
            return proof;
        }
    }
    [Serializable] public sealed class ActivityBinding
    { public ActivityStamp stamp; public GateProof gate; public long createdRevision; }
    [Serializable] public sealed class ActivityToken { public ActivityStamp stamp; public long createdRevision; }
    public sealed class RedeliveryActivitySettlement
    {
        [Serializable] private sealed class Bundle
        { public int format = 1; public string profileId, catalogId, payload; public RecordDomain domain; public List<ActivityBinding> bindings = new(); }
        private readonly ActivityCatalog catalog;
        private readonly string profile;
        private readonly ChapterActivityGateSource gates;
        private readonly ActivityKind allowedKind;
        private readonly BoundStore bound;
        private readonly DeliveryGrowthLedgerV2 ledger;
        private static T Copy<T>(T value) where T : class => DeliveryGrowthV2Catalog.Copy(value);
        private static bool GuidId(string s) => Guid.TryParseExact(s, "D", out var id) && id != Guid.Empty;
        private static bool Same(ActivityStamp a, ActivityStamp b) => JsonUtility.ToJson(a) == JsonUtility.ToJson(b);
        public static string Hash(object o) => DeliveryGrowthV2Catalog.Hash(o is Delivery.ChapterStages.ChapterStageDefinition stage ? stage.ExecutionHashJson() : JsonUtility.ToJson(o));
        private sealed class BoundStore : IDeliveryGrowthV2Store
        {
            private readonly RedeliveryActivitySettlement owner;
            private readonly IDeliveryGrowthV2Store atomic;
            public Bundle last;
            public ActivityBinding pending;
            public BoundStore(RedeliveryActivitySettlement owner, IDeliveryGrowthV2Store atomic) { this.owner = owner; this.atomic = atomic; }
            private Bundle Get(out string raw)
            {
                raw = atomic.Read();
                var b = raw == null ? new Bundle { profileId = owner.profile, catalogId = owner.catalog.id, domain = owner.catalog.domain } : JsonUtility.FromJson<Bundle>(raw);
                if (b == null || b.format != 1 || b.profileId != owner.profile || b.catalogId != owner.catalog.id || b.domain != owner.catalog.domain || b.bindings == null ||
                    raw != null && string.IsNullOrEmpty(b.payload)) throw new ArgumentException("Unknown/foreign activity container; never reset.");
                return b;
            }
            public string Read() { last = Get(out _); return last.payload; }
            public void CompareExchange(string expected, string next)
            {
                var b = Get(out var raw);
                if (b.payload != expected) throw new IOException("Concurrent activity state; reread SAME execution.");
                if (pending != null)
                {
                    if (b.bindings.Exists(v => v.stamp.runId == pending.stamp.runId)) throw new InvalidOperationException("Execution already registered.");
                    b.bindings.Add(Copy(pending));
                }
                b.payload = next;
                owner.ValidateBindings(b, JsonUtility.FromJson<DeliveryGrowthV2Snapshot>(next));
                atomic.CompareExchange(raw, JsonUtility.ToJson(b));
            }
        }
        public RedeliveryActivitySettlement(IDeliveryGrowthV2Store atomic, ActivityCatalog config, string profileId, RecordDomain domain, ChapterActivityGateSource gates)
            : this(atomic, config, profileId, domain, gates, ActivityKind.Redelivery) { }
        public RedeliveryActivitySettlement(IDeliveryGrowthV2Store atomic, ActivityCatalog config, string profileId, RecordDomain domain, ChapterActivityGateSource gates, ActivityKind allowedKind)
        {
            if (allowedKind != ActivityKind.Redelivery && allowedKind != ActivityKind.C) throw new ArgumentException("Only explicit C or the existing redelivery contract is supported.");
            if (!GuidId(profileId) || config == null || config.domain != domain || gates == null || atomic == null) throw new ArgumentException("Explicit same-domain activity context required.");
            catalog = Copy(config); profile = profileId; this.gates = gates; this.allowedKind = allowedKind; ValidateCatalog();
            bound = new BoundStore(this, atomic); ledger = new DeliveryGrowthLedgerV2(bound, catalog.ledger, profile); State();
        }
        private void ValidateCatalog()
        {
            if (catalog.schemaVersion != 1 || !Enum.IsDefined(typeof(RecordDomain), catalog.domain) || catalog.ledger == null || catalog.activities == null || catalog.activities.Length != 1 || catalog.activities[0]?.kind != allowedKind || catalog.roles == null)
                throw new ArgumentException("Incomplete tier-one activity registry.");
            string prefix = catalog.domain == RecordDomain.Test ? "TEST_" : "REM_";
            bool Id(string value) => value != null && value.StartsWith(prefix, StringComparison.Ordinal);
            if (!Id(catalog.id) || !Id(catalog.ledger.id)) throw new ArgumentException("Catalog domain identity mismatch.");
            catalog.ledger.Validate();
            foreach (var values in new[] { catalog.ledger.materialIds, catalog.ledger.equipmentIds, catalog.ledger.slotIds, catalog.ledger.rarityIds })
                foreach (string id in values) if (!Id(id)) throw new ArgumentException("Registered item/slot/rarity belongs to another domain.");
            if (catalog.ledger.recipes.Length != 0 || catalog.ledger.contracts.Length != 1) throw new ArgumentException("Completion reward contracts only.");
            var roles = new Dictionary<string, ItemRole>();
            foreach (var r in catalog.roles)
                if (r == null || !Id(r.id) || !Enum.IsDefined(typeof(ItemRole), r.role) || roles.ContainsKey(r.id)) throw new ArgumentException("Invalid role catalog."); else roles.Add(r.id, r.role);
            var kinds = new HashSet<ActivityKind>(); var ids = new HashSet<string>(); var keys = new HashSet<string>();
            foreach (var a in catalog.activities)
            {
                if (a == null || !Id(a.id) || !Id(a.contractId) || !Id(a.executionId) || a.executionHash == null || a.executionHash.Length != 64 || a.tier != 1 ||
                    !Enum.IsDefined(typeof(ActivityKind), a.kind) || !kinds.Add(a.kind) || !ids.Add(a.id) || !keys.Add(a.contractId + "#" + a.contractVersion)) throw new ArgumentException("Invalid/duplicate activity kind/tier.");
                string gate = a.kind == ActivityKind.Redelivery ? "REDELIVERY_T1" : a.kind == ActivityKind.B ? "B_T1" : "C_T1";
                if (a.gateId != gate) throw new ArgumentException("Activity must use its exact INT055 main gate.");
                var c = FindContract(a);
                if (c.tier != 1 || c.activityId != a.id || c.claimKey != "" || c.requiresCompletions.Length != 0 || !Id(c.completionId)) throw new ArgumentException("Repeat contract cannot embed fake main gates or first rewards.");
                var materialRoles = new HashSet<ItemRole>();
                foreach (var amount in c.materials) if (!roles.TryGetValue(amount.itemId, out var role) || !materialRoles.Add(role)) throw new ArgumentException("Missing/duplicate material role.");
                var specialized = a.kind == ActivityKind.Redelivery ? ItemRole.Alloy : a.kind == ActivityKind.B ? ItemRole.Fabric : ItemRole.Residue;
                if (c.materials.Length != 2 || !materialRoles.SetEquals(new[] { ItemRole.Part, specialized })) throw new ArgumentException("Wrong activity material family.");
                if (a.kind == ActivityKind.Redelivery ? c.equipment.Length != 0 : c.equipment.Length != 1) throw new ArgumentException("Wrong activity equipment count.");
                foreach (var item in c.equipment)
                    if (!roles.TryGetValue(item.definitionId, out var role) || role != (a.kind == ActivityKind.B ? ItemRole.Armor : ItemRole.Accessory)) throw new ArgumentException("Wrong equipment family.");
            }
        }
        private ActivityDefinition Mode(string id) => Array.Find(catalog.activities, a => a.id == id) ?? throw new ArgumentException("Unknown activity.");
        private DeliveryGrowthV2Contract FindContract(ActivityDefinition a) => Array.Find(catalog.ledger.contracts, c => c.id == a.contractId && c.version == a.contractVersion) ?? throw new ArgumentException("Unknown reward contract/version.");
        public ActivityDefinition Definition(string id) => Copy(Mode(id));
        public DeliveryGrowthV2Contract Contract(string id) => Copy(FindContract(Mode(id)));
        public string CatalogId => catalog.id;
        public RecordDomain Domain => catalog.domain;
        private static bool Hash64(string hash) => hash != null && hash.Length == 64 && System.Linq.Enumerable.All(hash, Uri.IsHexDigit);
        private bool HistoricalTerminal(DeliveryGrowthV2Run run) => allowedKind == ActivityKind.C && run != null &&
            (run.state == DeliveryGrowthV2RunState.Completed || run.state == DeliveryGrowthV2RunState.Failed || run.state == DeliveryGrowthV2RunState.Abandoned);
        private bool HistoricalStoredBinding(DeliveryGrowthV2Run run, ActivityStamp stamp) => HistoricalTerminal(run) ||
            allowedKind == ActivityKind.C && run != null && stamp != null &&
            (run.state == DeliveryGrowthV2RunState.Eligible || run.state == DeliveryGrowthV2RunState.Exploring) &&
            stamp.executionHash != Mode(stamp.activityId).executionHash &&
            DeliverySealProductCatalog.IsKnownHistoricalBase(stamp.executionHash);
        private void Stamp(ActivityStamp stamp, bool historicalTerminal = false)
        {
            if (stamp == null || stamp.profileId != profile || stamp.catalogId != catalog.id || stamp.domain != catalog.domain || !GuidId(stamp.runId) || !GuidId(stamp.generation)) throw new ArgumentException("Foreign activity profile/catalog/domain/run.");
            if (allowedKind == ActivityKind.C && (!Hash64(stamp.runtimeExecutionHash) || !Hash64(stamp.executionHash)))
                throw new ArgumentException("C requires the frozen runtime definition hash.");
            var a = Mode(stamp.activityId); var c = FindContract(a);
            if (stamp.kind != a.kind || stamp.tier != 1 || stamp.contractId != c.id || stamp.contractVersion != c.version || stamp.contractHash != Hash(c) ||
                stamp.executionId != a.executionId || (!historicalTerminal && stamp.executionHash != a.executionHash)) throw new ArgumentException("Execution/contract/activity/tier mismatch.");
        }
        private void ValidateBindings(Bundle b, DeliveryGrowthV2Snapshot state)
        {
            if (state == null || state.profileId != profile || state.catalogId != catalog.ledger.id || b.bindings.Count != state.runs.Count) throw new ArgumentException("Atomic execution/reward registration mismatch.");
            var ids = new HashSet<string>();
            foreach (var entry in b.bindings)
            {
                if (entry?.stamp == null) throw new ArgumentException("Missing execution binding.");
                var run = state.runs.Find(r => r.id == entry.stamp.runId);
                // A known frozen C definition may be read for existing recovery only.
                // Register/Require remain strict; unknown hashes and redelivery stay strict.
                Stamp(entry.stamp, HistoricalStoredBinding(run, entry.stamp)); var a = Mode(entry.stamp.activityId);
                if (!ids.Add(entry.stamp.runId) || run == null || run.contractHash != entry.stamp.contractHash || run.createdRevision != entry.createdRevision ||
                    entry.gate == null || entry.gate.profileId != profile || entry.gate.domain != catalog.domain || entry.gate.gateId != a.gateId ||
                    string.IsNullOrWhiteSpace(entry.gate.chapterCatalogId) || entry.gate.stageReceiptRefs == null || entry.gate.stageReceiptRefs.Count < (int)a.kind + 2)
                    throw new ArgumentException("Invalid frozen execution/gate evidence.");
                if (HistoricalTerminal(run))
                {
                    var receipt = state.receipts.Find(r => r.runId == run.id);
                    if (receipt == null || !SameReceipt(receipt, entry)) throw new ArgumentException("Original terminal C receipt mismatch.");
                }
            }
        }
        private DeliveryGrowthV2Snapshot State() { var s = ledger.Snapshot; ValidateBindings(bound.last, s); return s; }
        public DeliveryGrowthV2Snapshot Snapshot => State();
        public DeliveryGrowthV2Receipt Receipt(Guid run)
        { var s = State(); return Copy(s.receipts.Find(r => r.runId == run.ToString("D"))); }

        internal ActivityToken ReadInterruptedExploration() => ReadInterrupted(DeliveryGrowthV2RunState.Exploring);

        internal ActivityToken ReadInterrupted(DeliveryGrowthV2RunState expectedState)
        {
            if (expectedState != DeliveryGrowthV2RunState.Exploring && expectedState != DeliveryGrowthV2RunState.Eligible)
                throw new ArgumentException("Interrupted run state required.");
            var state = State();
            var run = state.runs.SingleOrDefault(r => r.state == expectedState);
            if (run == null) return null;
            var entry = bound.last.bindings.Single(b => b.stamp.runId == run.id);
            return new ActivityToken { stamp = Copy(entry.stamp), createdRevision = entry.createdRevision };
        }

        internal bool CanAbandonInterruptedExploration(ActivityToken original) =>
            MatchesRegistration(original, ReadInterruptedExploration());

        private static bool MatchesRegistration(ActivityToken original, ActivityToken current) =>
            original != null && current != null && original.createdRevision == current.createdRevision && Same(original.stamp, current.stamp);

        internal DeliveryGrowthV2Receipt AbandonInterruptedExploration(ActivityToken original)
        {
            long revision = State().revision;
            if (!CanAbandonInterruptedExploration(original))
                throw new InvalidOperationException("The original redelivery exploration is no longer current.");
            return ledger.AbandonExploring(new DeliveryGrowthV2Token(profile, original.stamp.runId, original.stamp.contractHash), revision);
        }

        internal DeliveryGrowthV2Receipt CompleteInterruptedSeal(ActivityToken original)
        {
            if (allowedKind != ActivityKind.C || original?.stamp == null)
                throw new ArgumentException("Original eligible seal expedition required.");
            var state = State();
            var binding = bound.last.bindings.SingleOrDefault(b => b.stamp.runId == original.stamp.runId);
            if (binding == null || !MatchesRegistration(original,
                new ActivityToken { stamp = binding.stamp, createdRevision = binding.createdRevision }))
                throw new InvalidOperationException("Seal expedition no longer matches the original registration.");
            var prior = state.receipts.SingleOrDefault(r => r.runId == binding.stamp.runId);
            if (prior != null)
            {
                if (prior.outcome != DeliveryGrowthV2RunState.Completed || !SameReceipt(prior, binding))
                    throw new InvalidOperationException("Seal receipt no longer matches the original registration.");
                return Copy(prior);
            }
            gates.Read(profile, catalog.domain, Mode(binding.stamp.activityId).gateId);
            return ledger.CompleteEligible(V2(binding), state.revision);
        }

        public bool CanEnter(string activityId)
        {
            var a = Mode(activityId); var s = State();
            if (s.runs.Exists(r => r.state == DeliveryGrowthV2RunState.Exploring || r.state == DeliveryGrowthV2RunState.Eligible)) return false;
            try { gates.Read(profile, catalog.domain, a.gateId); return true; } catch (InvalidOperationException) { return false; }
        }
        private ActivityBinding Require(ActivityToken token, IActivityExecution execution, DeliveryGrowthV2Snapshot state)
        {
            if (token == null || execution == null) throw new ArgumentNullException();
            Stamp(token.stamp); var entry = bound.last.bindings.Find(b => b.stamp.runId == token.stamp.runId);
            if (entry == null || token.createdRevision != entry.createdRevision || !Same(token.stamp, entry.stamp) || !Same(execution.Stamp, entry.stamp)) throw new InvalidOperationException("Stale/foreign/restarted execution token.");
            return entry;
        }
        private DeliveryGrowthV2Token V2(ActivityBinding b) => new(profile, b.stamp.runId, b.stamp.contractHash);
        public ActivityToken Register(string activityId, IActivityExecution execution, long expectedRevision)
        {
            if (execution == null) throw new ArgumentNullException();
            var s = State(); var stamp = Copy(execution.Stamp); Stamp(stamp);
            if (stamp.activityId != activityId) throw new InvalidOperationException("Selected activity differs from actual execution.");
            var existing = bound.last.bindings.Find(b => b.stamp.runId == stamp.runId);
            if (existing != null)
            { if (!Same(existing.stamp, stamp)) throw new InvalidOperationException("Run already registered differently."); return new ActivityToken { stamp = Copy(stamp), createdRevision = existing.createdRevision }; }
            if (s.revision != expectedRevision || s.runs.Exists(r => r.state == DeliveryGrowthV2RunState.Exploring || r.state == DeliveryGrowthV2RunState.Eligible)) throw new InvalidOperationException("Stale approval or unresolved execution.");
            var o = execution.Observe();
            if (o == null || !Same(o.stamp, stamp) || o.outcome != ExecutionOutcome.Running || !o.alive || !o.atEntry) throw new InvalidOperationException("Bind a real running execution before combat.");
            var a = Mode(activityId); var proof = gates.Read(profile, catalog.domain, a.gateId);
            if (proof.stageReceiptRefs.Exists(reference => reference.Split('|')[2] == stamp.runId)) throw new InvalidOperationException("Repeat execution must not reuse a main/first-delivery run ID.");
            bound.pending = new ActivityBinding { stamp = stamp, gate = proof, createdRevision = checked(s.revision + 1) };
            try { ledger.BeginRun(Guid.Parse(stamp.runId), a.contractId, a.contractVersion, 1); }
            finally { bound.pending = null; }
            var after = State(); var saved = bound.last.bindings.Find(b => b.stamp.runId == stamp.runId);
            return new ActivityToken { stamp = Copy(saved.stamp), createdRevision = saved.createdRevision };
        }
        private bool SameReceipt(DeliveryGrowthV2Receipt receipt, ActivityBinding b) => receipt != null && receipt.profileId == profile && receipt.runId == b.stamp.runId && receipt.id == b.stamp.runId &&
            receipt.kind == DeliveryGrowthV2ReceiptKind.Settlement && receipt.contractId == b.stamp.contractId && receipt.contractVersion == b.stamp.contractVersion && receipt.tier == 1 && receipt.contractHash == b.stamp.contractHash;
        private void AfterCommit(ActivityBinding binding, IActivityExecution execution)
        {
            execution.AfterCommitted(() =>
            {
                var receipt = Receipt(Guid.Parse(binding.stamp.runId));
                if (!SameReceipt(receipt, binding) || receipt.outcome != DeliveryGrowthV2RunState.Completed) throw new InvalidOperationException("Exact durable activity completion receipt required.");
                return receipt;
            });
        }
        public DeliveryGrowthV2Receipt Confirm(ActivityToken token, IActivityExecution execution, long expectedRevision)
        {
            var s = State(); var binding = Require(token, execution, s); var prior = s.receipts.Find(r => r.runId == token.stamp.runId);
            if (prior != null)
            {
                if (!SameReceipt(prior, binding) || prior.outcome != DeliveryGrowthV2RunState.Completed) throw new InvalidOperationException("Terminal failure/abandon cannot become success.");
                AfterCommit(binding, execution); return Copy(prior);
            }
            var run = s.runs.Find(r => r.id == token.stamp.runId);
            if (expectedRevision != s.revision && !(run.state == DeliveryGrowthV2RunState.Eligible && expectedRevision == run.eligibleRevision - 1)) throw new InvalidOperationException("Stale completion approval.");
            gates.Read(profile, catalog.domain, Mode(token.stamp.activityId).gateId);
            var o = execution.Observe();
            if (o == null || !Same(o.stamp, binding.stamp) || !o.alive || !o.objectivesSatisfied || (o.outcome != ExecutionOutcome.Eligible && o.outcome != ExecutionOutcome.Completed))
                throw new InvalidOperationException("Final real objectives/survival required; intermediate states pay nothing.");
            execution.ConfirmEnd(); ledger.MarkEligible(V2(binding)); var receipt = ledger.Complete(V2(binding));
            AfterCommit(binding, execution); return receipt;
        }
        public DeliveryGrowthV2Receipt EndWithoutReward(ActivityToken token, IActivityExecution execution)
        {
            var s = State(); var b = Require(token, execution, s); var o = execution.Observe();
            if (o == null || !Same(o.stamp, b.stamp) || o.outcome != ExecutionOutcome.Failed && o.outcome != ExecutionOutcome.Abandoned) throw new InvalidOperationException("Observed failure/abandon required.");
            return ledger.EndRun(V2(b), o.outcome == ExecutionOutcome.Failed ? DeliveryGrowthV2RunState.Failed : DeliveryGrowthV2RunState.Abandoned);
        }
    }
}
