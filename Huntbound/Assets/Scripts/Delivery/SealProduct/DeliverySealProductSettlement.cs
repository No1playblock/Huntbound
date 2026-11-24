using System;
using System.IO;
using System.Linq;
using Code100;
using Des067;
using Delivery.ChapterStages;
using Delivery.Redelivery;
using UnityEngine;

[Serializable] public sealed class DeliverySealProductSettlementSettings
{
    public int schemaVersion;
    public string offerId, activityId, title, objective, rewardPreview, walletLabel, receiptTitle, failedReceiptTitle,
        pending, unknown, available, persistenceProblem, rewardLine;
    public RedeliveryItemText[] items;
    public ChapterPresentation view;
    public ActivityCatalog catalog;
}
public static class DeliverySealProductSettlement
{
    private static DeliverySealProductSettlementContext current, test;
    public static DeliverySealProductSettlementContext Current
    {
        get
        {
            if (test != null) return test;
            if (Application.isEditor && Application.dataPath.Replace('\\', '/').Contains("/evidence/")) throw new InvalidOperationException("C tests require explicit dedicated stores.");
            var growth = DeliveryBakeryGrowthProduct.Current;
            if (current == null || current.ProfileId != growth.ProfileId)
                current = new DeliverySealProductSettlementContext(growth, ChapterStageProduct.Current,
                    new DeliveryProgressStore(Path.Combine(Application.persistentDataPath, "DeliverySealProduct", "v1", growth.ProfileId + ".json")));
            return current;
        }
    }
    public static void OverrideForTests(IDeliveryProgressStore store)
    {
        if (!Application.isEditor || !Application.dataPath.Replace('\\', '/').Contains("/evidence/")) throw new InvalidOperationException("Dedicated evidence project only.");
        test = new DeliverySealProductSettlementContext(DeliveryBakeryGrowthProduct.Current, ChapterStageProduct.Current, store);
    }
    internal static T Load<T>(string resource)
    {
        var asset = Resources.Load<TextAsset>(resource);
        return asset == null ? throw new ArgumentException("Missing C settlement resource: " + resource) : JsonUtility.FromJson<T>(asset.text);
    }
}
public sealed class DeliverySealProductSettlementContext
{
    private enum Operation { None, Register, Complete, End }
    private Operation pending;
    private ActivityToken token;
    private DeliverySealProductExecution execution;
    private bool terminalRecorded;
    private readonly DeliveryBakeryGrowthProductContext growth;
    private readonly ChapterStageProductContext chapter;
    private readonly DeliverySealProductSettlementSettings settings;
    private readonly ActivityToken startupExploration, startupEligible;
    private sealed class Store : IDeliveryGrowthV2Store
    {
        private readonly IDeliveryProgressStore inner;
        public Store(IDeliveryProgressStore value) { inner = value ?? throw new ArgumentNullException(nameof(value)); }
        public string Read() => inner.Read();
        public void CompareExchange(string expected, string next) => inner.CompareExchange(expected, next);
    }
    public string ProfileId => growth.ProfileId;
    public DeliverySealProductSession Session { get; private set; }
    public RedeliveryActivitySettlement Settlement { get; }
    public DeliveryGrowthV2Receipt LastReceipt { get; private set; }
    public bool Blocked => pending != Operation.None;
    public string Error { get; private set; }
    public string DiagnosticError { get; private set; }
    public DeliverySealProductSettlementSettings Text => DeliveryGrowthV2Catalog.Copy(settings);
    public DeliveryGrowthV2Snapshot Snapshot => Settlement.Snapshot;
    public string InterruptedRunId => Session == null ? Snapshot.runs.FirstOrDefault(r => r.state == DeliveryGrowthV2RunState.Exploring || r.state == DeliveryGrowthV2RunState.Eligible)?.id : null;
    public bool HasPending => Blocked || Session != null && !terminalRecorded && !execution.Durable || InterruptedRunId != null;
    internal bool BlocksOtherDispatch => Blocked || Session != null;
    internal DeliverySealProductSettlementContext(DeliveryBakeryGrowthProductContext growth, ChapterStageProductContext chapter, IDeliveryProgressStore store)
    {
        this.growth = growth; this.chapter = chapter;
        settings = DeliverySealProductSettlement.Load<DeliverySealProductSettlementSettings>("Delivery/SealProduct/Settlement");
        if (settings?.schemaVersion != 1 || settings.offerId != "C_T1" || settings.activityId != "REM_SEAL_T1" || settings.items?.Length != 3 ||
            settings.items.Select(i => i.id).Distinct().Count() != 3 || settings.items.Select(i => i.displayId).Distinct().Count() != 3 ||
            settings.catalog?.activities?.Length != 1 || settings.catalog.activities[0].id != settings.activityId || settings.view == null)
            throw new ArgumentException("Invalid Delivery/SealProduct/Settlement.");
        var catalog = DeliveryGrowthV2Catalog.Copy(settings.catalog);
        // The registry hashes the base encounter; equipment-specific combat is independently pinned in each stamp.
        catalog.activities[0].executionHash = DeliverySealProductCatalog.LoadDefinition().ComputeHash();
        var first = new FirstDeliveryReader(() => JsonUtility.ToJson(growth.Ledger.Snapshot), growth.Settings,growth.Ledger.RewardPolicy);
        var access = DeliverySealProductSettlement.Load<AccessConfig>("Delivery/ChapterStages/Access");
        Settlement = new RedeliveryActivitySettlement(new Store(store), catalog, ProfileId, RecordDomain.Product,
            new ChapterActivityGateSource(chapter.Writer, first, access), ActivityKind.C);
        LastReceipt = Snapshot.receipts.LastOrDefault();
        startupExploration = Settlement.ReadInterruptedExploration();
        startupEligible = Settlement.ReadInterrupted(DeliveryGrowthV2RunState.Eligible);
    }
    private void RequireCurrentSource()
    {
        if (!ReferenceEquals(growth, DeliveryBakeryGrowthProduct.Current) || !ReferenceEquals(chapter, ChapterStageProduct.Current) || chapter.ProfileId != ProfileId)
            throw new InvalidOperationException("C source/profile changed; return to the original profile.");
    }
    public bool CanStart() => CanStart(false, false);
    internal bool CanPrepareStart(bool interruptedChapter) => CanStart(interruptedChapter, true);
    private bool CanStart(bool interruptedChapter, bool interruptedExploration)
    {
        RequireCurrentSource();
        return !Blocked && Session == null && growth.Session == null && !growth.Blocked && growth.Bridge.PendingCompletions().Count == 0 &&
            growth.ReadUIContext()?.pending.Count is not > 0 && chapter.Session == null && !chapter.Blocked &&
            (chapter.InterruptedRunId == null || interruptedChapter) && !RedeliveryProduct.Current.BlocksOtherDispatch &&
            (Settlement.CanEnter(settings.activityId) || (interruptedExploration && CanCloseInterruptedExploration));
    }
    internal bool CanCloseInterruptedExploration => !BlocksOtherDispatch && startupExploration != null &&
        Settlement.CanAbandonInterruptedExploration(startupExploration);

    internal bool PrepareNextStart()
    {
        RequireCurrentSource();
        if (BlocksOtherDispatch) return false;
        try
        {
            if (InterruptedRunId == null) return true;
            if (!CanCloseInterruptedExploration) return false;
            LastReceipt = Settlement.AbandonInterruptedExploration(startupExploration);
            Error = DiagnosticError = null;
            return InterruptedRunId == null;
        }
        catch (Exception error) { DiagnosticError = error.Message; Error = settings.persistenceProblem; return false; }
    }

    internal bool RecoverInterruptedReward(string runId)
    {
        RequireCurrentSource();
        if (BlocksOtherDispatch || startupEligible == null || startupEligible.stamp.runId != runId) return false;
        try
        {
            LastReceipt = Settlement.CompleteInterruptedSeal(startupEligible);
            Error = DiagnosticError = null;
            return true;
        }
        catch (Exception error) { DiagnosticError = error.Message; Error = settings.persistenceProblem; return false; }
    }
    public DeliverySealProductSession Start()
    {
        if (!CanStart()) throw new InvalidOperationException("Resolve existing expeditions/approvals and confirm main1-4 before C.");
        var session = DeliverySealProductEntry.Start();
        var a = Settlement.Definition(settings.activityId); var c = Settlement.Contract(settings.activityId);
        var stamp = new ActivityStamp { profileId = ProfileId, catalogId = Settlement.CatalogId, domain = RecordDomain.Product, activityId = a.id, kind = ActivityKind.C,
            contractId = c.id, contractVersion = c.version, tier = 1, contractHash = RedeliveryActivitySettlement.Hash(c), runId = session.RunId.ToString("D"),
            generation = Guid.NewGuid().ToString("D"), executionId = a.executionId, executionHash = a.executionHash, runtimeExecutionHash = session.DefinitionHash };
        try { execution = new DeliverySealProductExecution(session, stamp); }
        catch { session.Close(); throw; }
        Session = session; token = null; terminalRecorded = false; LastReceipt = null; pending = Operation.Register; Retry();
        return Session;
    }
    public bool Retry()
    {
        if (!Blocked) return true;
        try
        {
            RequireCurrentSource();
            if (Session == null || execution == null) throw new InvalidOperationException("Pinned C execution missing.");
            if (pending == Operation.Register) { token = Settlement.Register(settings.activityId, execution, Snapshot.revision); execution.ConfirmRegistration(token); }
            else if (pending == Operation.Complete) LastReceipt = Settlement.Confirm(token, execution, Snapshot.revision);
            else { LastReceipt = Settlement.EndWithoutReward(token, execution); terminalRecorded = true; }
            pending = Operation.None; Error = DiagnosticError = null; return true;
        }
        catch (Exception error) { DiagnosticError = error.Message; Error = settings.persistenceProblem; return false; }
    }
    public void Observe()
    {
        if (Session == null || Blocked) return;
        execution.ObserveCurrentBattle();
        if (terminalRecorded || Session.State != DeliverySealChallengeState.Failed) return;
        pending = Operation.End; Retry();
    }
    public bool Confirm()
    {
        if (Blocked) return false;
        if (execution?.Durable == true) return true;
        if (Session == null || Session.State != DeliverySealChallengeState.Eligible) return false;
        pending = Operation.Complete; return Retry();
    }
    public bool Leave()
    {
        if (Session == null) return true;
        if (Blocked) return false;
        if (!execution.Durable && !terminalRecorded) { execution.Abandon(); pending = Operation.End; if (!Retry()) return false; }
        execution.Dispose(); execution = null; Session = null; token = null; return true;
    }
    public DeliverySealProductSession Restart() { if (!Leave()) return Session; return Start(); }
    public DeliveryGrowthV2Receipt Requery(string runId)
    {
        RequireCurrentSource();
        if (!Guid.TryParseExact(runId, "D", out var run)) throw new ArgumentException("Explicit original C run required.");
        if (Session?.RunId == run && Blocked) Retry();
        var saved = Settlement.Receipt(run); if (saved != null) LastReceipt = saved; return saved;
    }
    public long Balance(string itemId) => Snapshot.balances.FirstOrDefault(b => b.itemId == itemId)?.quantity ?? 0;
    public string Preview() => string.Format(settings.rewardPreview, string.Join(" · ", Settlement.Contract(settings.activityId).materials.Select(a => settings.items.Single(i => i.id == a.itemId).name + " " + a.amount)
        .Concat(Settlement.Contract(settings.activityId).equipment.Select(g => settings.items.Single(i => i.id == g.definitionId).name + " 1"))));
    public string ReceiptSummary() => LastReceipt == null ? "" : string.Join(" · ", LastReceipt.materials.Select(a => string.Format(settings.rewardLine, settings.items.Single(i => i.id == a.itemId).name, a.delta, a.after))
        .Concat(LastReceipt.equipment.Select(e => string.Format(settings.rewardLine, settings.items.Single(i => i.id == e.definitionId).name, 1,
            Snapshot.equipment.Count(item => item.definitionId == e.definitionId)))));
}
