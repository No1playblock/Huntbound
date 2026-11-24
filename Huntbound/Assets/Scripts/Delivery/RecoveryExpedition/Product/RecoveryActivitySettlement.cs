using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Code100;
using Des067;
using Delivery.Redelivery;
namespace Delivery.RecoveryExpedition.Product
{
    public sealed class RecoveryRecordApproval
    {
        private readonly ActivityToken token;
        public ActivityToken Token => DeliveryGrowthV2Catalog.Copy(token);
        public long Revision { get; }
        public DeliveryGrowthV2RunState State { get; }
        internal RecoveryRecordApproval(ActivityToken token, long revision, DeliveryGrowthV2RunState state)
        { this.token = DeliveryGrowthV2Catalog.Copy(token); Revision = revision; State = state; }
    }
    public sealed class RecoveryActivitySettlement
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
        public static string Hash(object o) => DeliveryGrowthV2Catalog.Hash(JsonUtility.ToJson(o));
        private sealed class BoundStore : IDeliveryGrowthV2Store
        {
            private readonly RecoveryActivitySettlement owner;
            private readonly IDeliveryGrowthV2Store atomic;
            public Bundle last;
            public ActivityBinding pending;
            public BoundStore(RecoveryActivitySettlement owner, IDeliveryGrowthV2Store atomic) { this.owner = owner; this.atomic = atomic; }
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
        public RecoveryActivitySettlement(IDeliveryGrowthV2Store atomic, ActivityCatalog config, string profileId, RecordDomain domain, ChapterActivityGateSource gates)
            : this(atomic, config, profileId, domain, gates, ActivityKind.B) { }
        public RecoveryActivitySettlement(IDeliveryGrowthV2Store atomic, ActivityCatalog config, string profileId, RecordDomain domain, ChapterActivityGateSource gates, ActivityKind allowedKind)
        {
            if (allowedKind != ActivityKind.B) throw new ArgumentException("Only the explicit B contract is supported.");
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
        private bool HistoricalTerminal(DeliveryGrowthV2Run run) => allowedKind == ActivityKind.B && run != null &&
            (run.state == DeliveryGrowthV2RunState.Completed || run.state == DeliveryGrowthV2RunState.Failed || run.state == DeliveryGrowthV2RunState.Abandoned);
        private void Stamp(ActivityStamp stamp, bool historicalTerminal = false)
        {
            if (stamp == null || stamp.profileId != profile || stamp.catalogId != catalog.id || stamp.domain != catalog.domain || !GuidId(stamp.runId) || !GuidId(stamp.generation)) throw new ArgumentException("Foreign activity profile/catalog/domain/run.");
            if (allowedKind == ActivityKind.B && (!Hash64(stamp.runtimeExecutionHash) || !Hash64(stamp.executionHash)))
                throw new ArgumentException("B requires the frozen runtime definition hash.");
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
                // Settled B records retain their frozen execution identity after content edits. Reading
                // old payouts never executes that content. Registration and unresolved runs stay strict.
                Stamp(entry.stamp, HistoricalTerminal(run)); var a = Mode(entry.stamp.activityId);
                if (!ids.Add(entry.stamp.runId) || run == null || run.contractHash != entry.stamp.contractHash || run.createdRevision != entry.createdRevision ||
                    entry.gate == null || entry.gate.profileId != profile || entry.gate.domain != catalog.domain || entry.gate.gateId != a.gateId ||
                    string.IsNullOrWhiteSpace(entry.gate.chapterCatalogId) || entry.gate.stageReceiptRefs == null || entry.gate.stageReceiptRefs.Count < (int)a.kind + 2)
                    throw new ArgumentException("Invalid frozen execution/gate evidence.");
                if (HistoricalTerminal(run))
                {
                    var receipt = state.receipts.Find(r => r.runId == run.id);
                    if (receipt == null || !SameReceipt(receipt, entry)) throw new ArgumentException("Original terminal B receipt mismatch.");
                }
            }
        }
        private DeliveryGrowthV2Snapshot State() { var s = ledger.Snapshot; ValidateBindings(bound.last, s); return s; }
        public DeliveryGrowthV2Snapshot Snapshot => State();
        public DeliveryGrowthV2Receipt Receipt(Guid run)
        { var s = State(); return Copy(s.receipts.Find(r => r.runId == run.ToString("D"))); }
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
        public RecoveryRecordApproval ReviewRecord(string runId)
        {
            if (!GuidId(runId)) throw new ArgumentException("Original B run ID required.");
            var state = State(); var binding = bound.last.bindings.Find(b => b.stamp.runId == runId);
            var run = state.runs.Find(r => r.id == runId);
            if (binding == null || run == null) throw new InvalidOperationException("Original B registration not found.");
            return new RecoveryRecordApproval(new ActivityToken { stamp = Copy(binding.stamp), createdRevision = binding.createdRevision }, state.revision, run.state);
        }
        public DeliveryGrowthV2Receipt ResolveRecord(RecoveryRecordApproval approval, bool abandonExploring)
        {
            if (approval == null) throw new ArgumentNullException(nameof(approval));
            if (abandonExploring && approval.State != DeliveryGrowthV2RunState.Exploring) throw new InvalidOperationException("Only a reviewed Exploring run may be abandoned.");
            var state = State(); var token = approval.Token;
            if (token?.stamp == null) throw new ArgumentException("Missing original B token.");
            var binding = bound.last.bindings.Find(b => b.stamp.runId == token.stamp.runId);
            var run = state.runs.Find(r => r.id == token.stamp.runId);
            Stamp(token.stamp, HistoricalTerminal(run));
            if (binding == null || run == null || binding.createdRevision != token.createdRevision || !Same(binding.stamp, token.stamp))
                throw new InvalidOperationException("B recovery profile/run/contract differs from its registration.");
            var prior = state.receipts.Find(r => r.runId == run.id);
            if (prior != null)
            {
                if (!SameReceipt(prior, binding)) throw new InvalidOperationException("Original B receipt mismatch.");
                return Copy(prior);
            }
            if (state.revision != approval.Revision || run.state != approval.State) throw new InvalidOperationException("B record changed; review this same run again.");
            gates.Read(profile, catalog.domain, Mode(binding.stamp.activityId).gateId);
            if (run.state == DeliveryGrowthV2RunState.Eligible && !abandonExploring) return ledger.Complete(V2(binding));
            if (run.state == DeliveryGrowthV2RunState.Exploring && abandonExploring) return ledger.EndRun(V2(binding), DeliveryGrowthV2RunState.Abandoned);
            throw new InvalidOperationException("Exploring cannot award rewards; explicitly confirm abandonment.");
        }
    }
}


