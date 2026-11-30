using System;
using System.IO;
using System.Linq;
using Code100;
using Des067;
using Delivery.ChapterStages;
using UnityEngine;

namespace Delivery.Redelivery
{
    [Serializable] public sealed class RedeliveryItemText { public string id, displayId, name, icon, detail; }
    [Serializable] public sealed class RedeliverySettings
    {
        public int schemaVersion;
        public string offerId, activityId, stageResource, catalogResource, saveDirectory, title, objective, rewardPreview, receiptTitle, failedReceiptTitle,
            walletLabel, pending, unknown, available, persistenceProblem, rewardLine,
            currentReceiptTitle, receiptPaid, receiptRewards, receiptMap, receiptSourceStageId, receiptStageMode, receiptFinalRoomLabel;
        public ChapterPresentation view;
        public RedeliveryItemText[] items;
    }
    public static class RedeliveryProduct
    {
        private static RedeliveryProductContext current, test;
        public static RedeliveryProductContext Current
        {
            get
            {
                if (test != null) return test;
                if (Application.isEditor && Application.dataPath.Replace('\\', '/').Contains("/evidence/")) throw new InvalidOperationException("Redelivery tests require explicit dedicated stores.");
                var growth = DeliveryBakeryGrowthProduct.Current;
                if (current == null || current.ProfileId != growth.ProfileId)
                {
                    var settings = Load<RedeliverySettings>("Delivery/Redelivery/Presentation");
                    if (Path.IsPathRooted(settings.saveDirectory) || settings.saveDirectory.Split('/', '\\').Any(p => p == "..")) throw new ArgumentException("Invalid redelivery store root.");
                    current = new RedeliveryProductContext(growth, ChapterStageProduct.Current, new DeliveryProgressStore(Path.Combine(Application.persistentDataPath, settings.saveDirectory, growth.ProfileId + ".json")));
                }
                return current;
            }
        }
        internal static T Load<T>(string resource)
        { var a = Resources.Load<TextAsset>(resource); return a == null ? throw new ArgumentException("Missing redelivery resource: " + resource) : JsonUtility.FromJson<T>(a.text); }
        public static void OverrideForTests(IDeliveryProgressStore store)
        {
            if (!Application.isEditor || !Application.dataPath.Replace('\\', '/').Contains("/evidence/")) throw new InvalidOperationException("Dedicated evidence project only.");
            test = new RedeliveryProductContext(DeliveryBakeryGrowthProduct.Current, ChapterStageProduct.Current, store);
        }
    }
    public sealed class RedeliveryProductContext
    {
        private enum Operation { None, Register, Complete, End }
        private Operation pending;
        private ActivityToken token;
        private bool terminalRecorded;
        private readonly DeliveryBakeryGrowthProductContext growth;
        private readonly ChapterStageProductContext chapter;
        private readonly ChapterStageDefinition definition;
        private readonly RedeliverySettings settings;
        private readonly ActivityToken startupExploration;
        private sealed class Store : IDeliveryGrowthV2Store
        { private readonly IDeliveryProgressStore inner; public Store(IDeliveryProgressStore inner) { this.inner = inner ?? throw new ArgumentNullException(); } public string Read() => inner.Read(); public void CompareExchange(string a, string b) => inner.CompareExchange(a, b); }
        public string ProfileId => growth.ProfileId;
        public RedeliveryActivitySettlement Settlement { get; }
        public RedeliverySession Session { get; private set; }
        public DeliveryGrowthV2Receipt LastReceipt { get; private set; }
        public bool Blocked => pending != Operation.None;
        public string Error { get; private set; }
        public string DiagnosticError { get; private set; }
        public RedeliverySettings Text => DeliveryGrowthV2Catalog.Copy(settings);
        public string ReceiptStageTitle => chapter.Text.stages.Single(stage => stage.id == settings.receiptSourceStageId).title;
        public DeliveryGrowthV2Snapshot Snapshot => Settlement.Snapshot;
        public string InterruptedRunId => Session == null ? Snapshot.runs.FirstOrDefault(r => r.state == DeliveryGrowthV2RunState.Exploring || r.state == DeliveryGrowthV2RunState.Eligible)?.id : null;
        public bool HasPending => Blocked || Session != null && Session.Stage.State != ChapterStageState.Completed && !terminalRecorded || InterruptedRunId != null;
        internal bool BlocksOtherDispatch => Blocked || Session != null;
        internal RedeliveryProductContext(DeliveryBakeryGrowthProductContext growth, ChapterStageProductContext chapter, IDeliveryProgressStore store)
        {
            this.growth = growth; this.chapter = chapter; settings = RedeliveryProduct.Load<RedeliverySettings>("Delivery/Redelivery/Presentation");
            if (settings?.schemaVersion != 1 || settings.offerId != "REDELIVERY_T1" || settings.items?.Length != 2 || settings.view == null ||
                settings.items.Select(i => i.id).Distinct().Count() != 2 || settings.items.Select(i => i.displayId).Distinct().Count() != 2) throw new ArgumentException("Invalid redelivery presentation.");
            definition = ChapterStageDefinition.Load(settings.stageResource);
            if (definition.id != settings.offerId || definition.rooms.Length != 3 || definition.rooms.Any(r => r.IsSafe)) throw new ArgumentException("Redelivery requires the independent three-room route.");
            var catalog = RedeliveryProduct.Load<ActivityCatalog>(settings.catalogResource);
            if (catalog.activities?.Length != 1 || catalog.activities[0].id != settings.activityId) throw new ArgumentException("Only configured redelivery may bind this product.");
            catalog.activities[0].executionHash = RedeliveryActivitySettlement.Hash(definition);
            var first = new FirstDeliveryReader(() => JsonUtility.ToJson(growth.Ledger.Snapshot), growth.Settings,growth.Ledger.RewardPolicy);
            var access = RedeliveryProduct.Load<AccessConfig>("Delivery/ChapterStages/Access");
            Settlement = new RedeliveryActivitySettlement(new Store(store), catalog, ProfileId, RecordDomain.Product, new ChapterActivityGateSource(chapter.Writer, first, access));
            LastReceipt = Snapshot.receipts.LastOrDefault();
            startupExploration = Settlement.ReadInterruptedExploration();
            DeliveryProductionRewardProduct.CurrentOrNull?.Recover(Snapshot, ActivityKind.Redelivery);
        }
        public bool CanCloseInterruptedExploration => Session == null && !Blocked &&
            startupExploration != null && Settlement.CanAbandonInterruptedExploration(startupExploration);

        public bool PrepareNextMainStart()
        {
            if (Session != null || Blocked) return false;
            try
            {
                if (!HasPending) return true;
                if (!CanCloseInterruptedExploration) return false;
                LastReceipt = Settlement.AbandonInterruptedExploration(startupExploration);
                Error = DiagnosticError = null;
                return !HasPending;
            }
            catch (Exception error)
            {
                DiagnosticError = error.Message;
                Error = settings.persistenceProblem;
                return false;
            }
        }
        public bool CanStart() => !Blocked && Session == null && growth.Session == null && !growth.Blocked && growth.Bridge.PendingCompletions().Count == 0 &&
            growth.ReadUIContext()?.pending.Count is not > 0 && chapter.Session == null && !chapter.Blocked && chapter.InterruptedRunId == null && Settlement.CanEnter(settings.activityId);
        public RedeliverySession Start()
        {
            if (!CanStart()) throw new InvalidOperationException("Resolve the current run/approval and confirm main1-2 before redelivery.");
            var a = Settlement.Definition(settings.activityId); var c = Settlement.Contract(settings.activityId);
            var stamp = new ActivityStamp { profileId = ProfileId, catalogId = Settlement.CatalogId, domain = RecordDomain.Product, activityId = a.id, kind = ActivityKind.Redelivery,
                contractId = c.id, contractVersion = c.version, tier = 1, contractHash = RedeliveryActivitySettlement.Hash(c), runId = Guid.NewGuid().ToString("D"),
                generation = Guid.NewGuid().ToString("D"), executionId = a.executionId, executionHash = a.executionHash };
            var loadout = growth.Bridge.CaptureNextLoadout();
            var equipment = DeliveryEquipmentCombatLoadout.Capture(growth.Ledger.Snapshot, growth.Settings, loadout.BasicHpBonus);
            Session = new RedeliverySession(definition, stamp, loadout.BasicHpBonus, c.completionId, equipment,
                ChapterStageDefinition.Load(chapter.Text.stages.Single(stage => stage.id == "MAIN_1_2").resource));
            token = null; terminalRecorded = false; LastReceipt = null; pending = Operation.Register; Retry(); return Session;
        }
        public bool Retry()
        {
            if (!Blocked) return true;
            try
            {
                if (Session == null) throw new InvalidOperationException("Pinned redelivery session missing.");
                if (pending == Operation.Register)
                {
                    token = Settlement.Register(settings.activityId, Session, Snapshot.revision);
                    DeliveryProductionRewardProduct.CurrentOrNull?.Reserve(token.stamp, Snapshot);
                    Session.ConfirmRegistration(token);
                }
                else if (pending == Operation.Complete) LastReceipt = Settlement.Confirm(token, Session, Snapshot.revision);
                else { LastReceipt = Settlement.EndWithoutReward(token, Session); terminalRecorded = true; }
                DeliveryProductionRewardProduct.CurrentOrNull?.Recover(Snapshot, ActivityKind.Redelivery);
                pending = Operation.None; Error = DiagnosticError = null; return true;
            }
            catch (Exception error) { DiagnosticError = error.Message; Error = settings.persistenceProblem; return false; }
        }
        public void Observe()
        {
            if (Session == null || Blocked || terminalRecorded || Session.Stage.State != ChapterStageState.Failed) return;
            pending = Operation.End; Retry();
        }
        public bool Confirm()
        {
            if (Blocked) return false;
            if (Session?.Stage.State == ChapterStageState.Completed) return true;
            if (Session == null || !Session.Stage.CanConfirm) return false;
            pending = Operation.Complete; return Retry();
        }
        public bool Leave()
        {
            if (Session == null) return true;
            if (Blocked) return false;
            if (Session.Stage.State != ChapterStageState.Completed && !terminalRecorded)
            { Session.Abandon(); pending = Operation.End; if (!Retry()) return false; }
            Session.Dispose(); Session = null; token = null; return true;
        }
        public RedeliverySession Restart() { if (!Leave()) return Session; return Start(); }
        public DeliveryGrowthV2Receipt Requery(string runId)
        {
            if (!Guid.TryParseExact(runId, "D", out var run)) throw new ArgumentException("Explicit original run required.");
            if (Session?.RunId == run && Blocked) Retry();
            var saved = Settlement.Receipt(run);
            DeliveryProductionRewardProduct.CurrentOrNull?.Recover(Snapshot, ActivityKind.Redelivery);
            if (saved != null) LastReceipt = saved; return saved;
        }
        public long Balance(string itemId) => Snapshot.balances.FirstOrDefault(b => b.itemId == itemId)?.quantity ?? 0;
        public string Preview()
        {
            var material = string.Format(settings.rewardPreview, string.Join(" · ", Settlement.Contract(settings.activityId).materials.Select(a => settings.items.Single(t => t.id == a.itemId).name + " " + a.amount)));
            var formal = DeliveryProductionRewardProduct.CurrentOrNull;
            return formal == null ? material : material + " · " + formal.Preview(ActivityKind.Redelivery);
        }
        public string ReceiptSummary()
        {
            if (LastReceipt == null) return "";
            var material = string.Join(" · ", LastReceipt.materials.Select(a => string.Format(settings.rewardLine, settings.items.Single(t => t.id == a.itemId).name, a.delta, a.after)));
            var formal = DeliveryProductionRewardProduct.CurrentOrNull?.ReceiptSummary(LastReceipt.runId);
            return formal == null ? material : material + " · " + formal;
        }
    }
}
