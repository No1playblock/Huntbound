using System;
using System.IO;
using System.Linq;
using Code100;
using Des067;
using Delivery.ChapterStages;
using Delivery.Redelivery;
using UnityEngine;

namespace Delivery.RecoveryExpedition.Product
{
    [Serializable] public sealed class RecoveryProductPresentation
    {
        public int schemaVersion;
        public string offerId, activityId, catalogResource, saveDirectory, title, objective, rewardPreview, receiptTitle, failedReceiptTitle,
            pending, unknown, available, persistenceProblem, rewardLine, retry, confirm, restart, exit, completed, failed,
            noBuff, buffPrefix, supplyPreview, noStored, stored, temporary, entry, busy, paid;
        public RedeliveryItemText[] items;
        public string[] states;
    }
    public static class RecoveryProductSettlement
    {
        private static RecoveryProductContext current, test;
        public static bool HasActiveRun
        {
            get
            {
                var owner = test ?? current;
                if (owner != null && owner.BlocksOtherDispatch) return true;
                if (test != null || Application.isEditor && Application.dataPath.Replace('\\', '/').Contains("/evidence/")) return false;
                owner = Current;
                return owner.BlocksOtherDispatch;
            }
        }
        public static RecoveryProductContext Current
        {
            get
            {
                if (test != null) return test;
                if (Application.isEditor && Application.dataPath.Replace('\\', '/').Contains("/evidence/")) throw new InvalidOperationException("B requires explicit evidence stores in test projects.");
                var growth = DeliveryBakeryGrowthProduct.Current;
                if (current == null || current.ProfileId != growth.ProfileId)
                {
                    var text = Load<RecoveryProductPresentation>("Delivery/RecoveryExpedition/Product/SettlementPresentation");
                    if (string.IsNullOrWhiteSpace(text.saveDirectory) || Path.IsPathRooted(text.saveDirectory) || text.saveDirectory.Split('/', '\\').Any(p => p == "..")) throw new ArgumentException("Invalid B store path.");
                    current = new RecoveryProductContext(growth, ChapterStageProduct.Current, new DeliveryProgressStore(Path.Combine(Application.persistentDataPath, text.saveDirectory, growth.ProfileId + ".json")));
                }
                return current;
            }
        }
        internal static T Load<T>(string resource)
        { var a = Resources.Load<TextAsset>(resource); return a == null ? throw new ArgumentException("Missing B resource: " + resource) : JsonUtility.FromJson<T>(a.text); }
        public static void OverrideForTests(IDeliveryProgressStore store, Func<int> seedSource = null)
        {
            if (!Application.isEditor || !Application.dataPath.Replace('\\', '/').Contains("/evidence/")) throw new InvalidOperationException("Dedicated B evidence project only.");
            test = new RecoveryProductContext(DeliveryBakeryGrowthProduct.Current, ChapterStageProduct.Current, store, seedSource);
        }
    }
    public sealed class RecoveryProductContext
    {
        private enum Operation { None, Register, Complete, End, Recover, AbandonRecord }
        private Operation pending;
        private RecoveryRecordApproval recoveryApproval;
        public RecoveryRecordApproval PendingRecovery => recoveryApproval;
        private ActivityToken token;
        private RecoveryProductExecution execution;
        private bool terminalRecorded;
        private readonly DeliveryBakeryGrowthProductContext growth;
        private readonly ChapterStageProductContext chapter;
        private readonly RecoveryProductPresentation settings;
        private string contentHash; private RecoveryProductContent boundContent;
        private readonly IDeliveryProgressStore sourceStore; private readonly Func<int> seedSource;
        private sealed class Store : IDeliveryGrowthV2Store
        { private readonly IDeliveryProgressStore inner; public Store(IDeliveryProgressStore value) { inner = value ?? throw new ArgumentNullException(); } public string Read() => inner.Read(); public void CompareExchange(string a, string b) => inner.CompareExchange(a, b); }
        public string ProfileId => growth.ProfileId;
        public RecoveryProductSession Session { get; private set; }
        public RecoveryActivitySettlement Settlement { get; private set; }
        public RecoveryProductPresentation Text => DeliveryGrowthV2Catalog.Copy(settings);
        public DeliveryGrowthV2Snapshot Snapshot => Settlement.Snapshot;
        public DeliveryGrowthV2Receipt LastReceipt { get; private set; }
        public bool Blocked => pending != Operation.None;
        public bool Durable => execution?.Durable == true;
        public string Error { get; private set; }
        public string DiagnosticError { get; private set; }
        public string InterruptedRunId => Session == null ? Snapshot.runs.FirstOrDefault(r => r.state == DeliveryGrowthV2RunState.Exploring || r.state == DeliveryGrowthV2RunState.Eligible)?.id : null;
        public bool HasPending => Blocked || Session != null && !terminalRecorded && !Durable || InterruptedRunId != null;
        internal bool BlocksOtherDispatch => Blocked || Session != null;
        internal RecoveryProductContext(DeliveryBakeryGrowthProductContext growth, ChapterStageProductContext chapter, IDeliveryProgressStore store, Func<int> seedSource = null)
        {
            this.growth = growth; this.chapter = chapter; this.seedSource = seedSource; sourceStore=store??throw new ArgumentNullException(nameof(store));
            settings = RecoveryProductSettlement.Load<RecoveryProductPresentation>("Delivery/RecoveryExpedition/Product/SettlementPresentation");
            if (settings?.schemaVersion != 1 || settings.offerId != "B_T1" || settings.activityId != "REM_B_T1" || settings.items?.Length != 3 ||
                settings.items.Select(i => i.id).Distinct().Count() != 3 || settings.items.Select(i => i.displayId).Distinct().Count() != 3 || settings.states?.Length != 9)
                throw new ArgumentException("Invalid B settlement presentation.");
            var latest=RecoveryProductContent.Load();
            try { Bind(latest); }
            catch(Exception latestError)
            {
                var errors=new System.Collections.Generic.List<Exception>{latestError};
                bool matched=false;
                foreach(var archived in new[]{RecoveryProductContent.LoadLegacy()}.Concat(RecoveryProductContent.LoadHistorical()).GroupBy(c=>c.ExecutionHash).Select(g=>g.First()))
                {
                    if(archived.ExecutionHash==latest.ExecutionHash)continue;
                    try
                    {
                        var candidate=CreateSettlement(archived);
                        var snapshot=candidate.Snapshot;
                        if(!snapshot.runs.Any(r=>r.state==DeliveryGrowthV2RunState.Exploring||r.state==DeliveryGrowthV2RunState.Eligible))throw new InvalidOperationException("Historical binding requires an unresolved B record.");
                        Settlement=candidate;boundContent=archived;contentHash=archived.ExecutionHash;matched=true;break;
                    }
                    catch(Exception archivedError){errors.Add(archivedError);}
                }
                if(!matched)throw new AggregateException("B record failed latest and archived strict validation; original store preserved.",errors);
            }
            LastReceipt = Snapshot.receipts.LastOrDefault();
            DeliveryProductionRewardProduct.CurrentOrNull?.Recover(Snapshot, ActivityKind.B);
        }
        private RecoveryActivitySettlement CreateSettlement(RecoveryProductContent content)
        {
            var catalog=RecoveryProductSettlement.Load<ActivityCatalog>(settings.catalogResource);
            if(catalog.activities?.Length!=1||catalog.activities[0].id!=settings.activityId||catalog.activities[0].executionId!=content.Settings.executionId)throw new ArgumentException("B activity registry mismatch.");
            catalog.activities[0].executionHash=content.ExecutionHash;
            var first=new FirstDeliveryReader(()=>JsonUtility.ToJson(growth.Ledger.Snapshot),growth.Settings,growth.Ledger.RewardPolicy);
            var access=RecoveryProductSettlement.Load<AccessConfig>("Delivery/ChapterStages/Access");
            return new RecoveryActivitySettlement(new Store(sourceStore),catalog,ProfileId,RecordDomain.Product,new ChapterActivityGateSource(chapter.Writer,first,access));
        }
        private void Bind(RecoveryProductContent content)
        {
            var candidate=CreateSettlement(content);
            _=candidate.Snapshot;
            Settlement=candidate;boundContent=content;contentHash=content.ExecutionHash;
        }
        public void RequireCurrentSource()
        {
            if (!ReferenceEquals(growth, DeliveryBakeryGrowthProduct.Current) || !ReferenceEquals(chapter, ChapterStageProduct.Current) || chapter.ProfileId != ProfileId)
                throw new InvalidOperationException("B source/profile changed; return to the original profile.");
        }
        public bool CanStart() => CanPrepareStart(false);
        internal bool CanPrepareStart(bool interruptedChapter)
        {
            RequireCurrentSource();
            return Session == null && !HasPending && growth.Session == null && !growth.Blocked && growth.Bridge.PendingCompletions().Count == 0 &&
                growth.ReadUIContext()?.pending.Count is not > 0 && chapter.Session == null && !chapter.Blocked &&
                (chapter.InterruptedRunId == null || interruptedChapter) && !RedeliveryProduct.Current.BlocksOtherDispatch &&
                !DeliverySealProductSettlement.Current.BlocksOtherDispatch && RecoveryProductSession.CanEnter(chapter) && Settlement.CanEnter(settings.activityId);
        }
        public RecoveryProductSession Start(int? seed = null)
        {
            if (!CanStart()) throw new InvalidOperationException("Resolve the current delivery and confirm main1-3 before B.");
            // Rebind only after explicit pending resolution and before constructing a new execution.
            Bind(RecoveryProductContent.Load());
            Session = RecoveryProductSession.Create(chapter, growth, seed ?? (seedSource?.Invoke() ?? (Guid.NewGuid().GetHashCode() & int.MaxValue)), boundContent);
            if (Session.ExecutionHash != contentHash) { Session = null; throw new InvalidOperationException("B content changed; reload the original product context."); }
            var a = Settlement.Definition(settings.activityId); var c = Settlement.Contract(settings.activityId);
            var stamp = new ActivityStamp { profileId = ProfileId, catalogId = Settlement.CatalogId, domain = RecordDomain.Product, activityId = a.id, kind = ActivityKind.B,
                contractId = c.id, contractVersion = c.version, tier = c.tier, contractHash = RecoveryActivitySettlement.Hash(c), runId = Session.StartInfo.runId,
                generation = Guid.NewGuid().ToString("D"), executionId = Session.ExecutionId, executionHash = contentHash, runtimeExecutionHash = RecoveryProductExecution.RuntimeHash(Session) };
            execution = new RecoveryProductExecution(Session, stamp); token = null; terminalRecorded = false; LastReceipt = null; pending = Operation.Register; Retry(); return Session;
        }
        public bool Retry()
        {
            RequireCurrentSource(); if (!Blocked) return true;
            try
            {
                if (pending == Operation.Recover || pending == Operation.AbandonRecord)
                {
                    LastReceipt = Settlement.ResolveRecord(recoveryApproval, pending == Operation.AbandonRecord);
                    DeliveryProductionRewardProduct.CurrentOrNull?.Recover(Snapshot, ActivityKind.B);
                    recoveryApproval = null; pending = Operation.None; Error = DiagnosticError = null; return true;
                }
                if (execution == null || Session == null) throw new InvalidOperationException("Pinned B execution missing.");
                if (pending == Operation.Register)
                {
                    token = Settlement.Register(settings.activityId, execution, Snapshot.revision);
                    DeliveryProductionRewardProduct.CurrentOrNull?.Reserve(token.stamp, Snapshot);
                    if (!Session.AcceptRegistration(() => new RecoveryProductRegistration(token.stamp.profileId, token.stamp.runId, token.stamp.activityId, token.stamp.executionId, token.stamp.executionHash, token.stamp.contractHash)) ||
                        !Session.TryStart(Session.Token)) throw new InvalidOperationException("B durable registration cannot start combat.");
                }
                else if (pending == Operation.Complete) LastReceipt = Settlement.Confirm(token, execution, Snapshot.revision);
                else { LastReceipt = Settlement.EndWithoutReward(token, execution); terminalRecorded = true; }
                DeliveryProductionRewardProduct.CurrentOrNull?.Recover(Snapshot, ActivityKind.B);
                pending = Operation.None; Error = DiagnosticError = null; return true;
            }
            catch (Exception error) { DiagnosticError = error.Message; Error = settings.persistenceProblem; return false; }
        }
        public void Observe()
        {
            RequireCurrentSource();
            if (Session == null || Blocked || terminalRecorded || Session.State != RecoveryState.Failed) return;
            pending = Operation.End; Retry();
        }
        public bool Confirm()
        {
            RequireCurrentSource(); if (Blocked) return false; if (Durable) return true;
            if (Session == null || !Session.CompletionEligible) return false;
            pending = Operation.Complete; return Retry();
        }
        public bool Leave()
        {
            RequireCurrentSource(); if (Session == null) return true; if (Blocked) return false;
            if (!Durable && !terminalRecorded)
            { if (!Session.Abandon(Session.Token)) return false; pending = Operation.End; if (!Retry()) return false; }
            Session.Battle?.Close(); Session = null; token = null; execution = null; return true;
        }
        public RecoveryProductSession Restart(int? seed = null) { if (!Leave()) return Session; return Start(seed); }
        public DeliveryGrowthV2Receipt Requery(string runId)
        {
            RequireCurrentSource(); if (!Guid.TryParseExact(runId, "D", out var run)) throw new ArgumentException("Original B run ID required.");
            if (Blocked && (Session?.StartInfo.runId == runId || recoveryApproval?.Token.stamp.runId == runId)) Retry();
            var receipt = Settlement.Receipt(run);
            DeliveryProductionRewardProduct.CurrentOrNull?.Recover(Snapshot, ActivityKind.B);
            if (receipt != null) LastReceipt = receipt; return receipt;
        }
        public RecoveryRecordApproval ReviewRecord(string runId)
        {
            RequireCurrentSource();
            if (Session != null) throw new InvalidOperationException("Live B session owns this record.");
            return Settlement.ReviewRecord(runId);
        }
        public bool RecoverRecord(RecoveryRecordApproval approval)
        {
            RequireCurrentSource();
            if (approval == null || Session != null || Blocked || approval.State == DeliveryGrowthV2RunState.Exploring) return false;
            ValidateRecoveryApproval(approval);
            recoveryApproval = approval; pending = Operation.Recover; return Retry();
        }
        public bool AbandonRecord(RecoveryRecordApproval approval, bool confirmed)
        {
            RequireCurrentSource();
            if (!confirmed || approval == null || Session != null || Blocked || approval.State != DeliveryGrowthV2RunState.Exploring) return false;
            ValidateRecoveryApproval(approval);
            recoveryApproval = approval; pending = Operation.AbandonRecord; return Retry();
        }
        private void ValidateRecoveryApproval(RecoveryRecordApproval approval)
        {
            var actual = Settlement.ReviewRecord(approval.Token.stamp.runId);
            if (JsonUtility.ToJson(actual.Token) != JsonUtility.ToJson(approval.Token)) throw new InvalidOperationException("Foreign B recovery approval.");
            if ((actual.State == DeliveryGrowthV2RunState.Exploring || actual.State == DeliveryGrowthV2RunState.Eligible) &&
                (actual.State != approval.State || actual.Revision != approval.Revision)) throw new InvalidOperationException("B record changed; review before confirming again.");
        }
        public long Balance(string id) => Snapshot.balances.FirstOrDefault(b => b.itemId == id)?.quantity ?? 0;
        public string Preview()
        {
            var formal = DeliveryProductionRewardProduct.CurrentOrNull;
            var gear = formal == null ? Settlement.Contract(settings.activityId).equipment.Select(e => settings.items.Single(i => i.id == e.definitionId).name + " 1") :
                new[] { formal.Preview(ActivityKind.B) };
            return string.Format(settings.rewardPreview, string.Join(" · ", Settlement.Contract(settings.activityId).materials.Select(a => settings.items.Single(i => i.id == a.itemId).name + " " + a.amount).Concat(gear)));
        }
        public string ReceiptSummary()
        {
            if (LastReceipt == null) return "";
            var formal = DeliveryProductionRewardProduct.CurrentOrNull?.ReceiptSummary(LastReceipt.runId);
            // The frozen old BODY row remains in the source receipt for compatibility.
            // A newly reserved run presents its one real, equippable formal reward instead.
            var gear = formal == null ? LastReceipt.equipment.Select(e => string.Format(settings.rewardLine, settings.items.Single(i => i.id == e.definitionId).name, 1, Snapshot.equipment.Count(i => i.definitionId == e.definitionId))) : new[] { formal };
            return string.Join("\n", LastReceipt.materials.Select(a => string.Format(settings.rewardLine, settings.items.Single(i => i.id == a.itemId).name, a.delta, a.after)).Concat(gear));
        }
    }
}

