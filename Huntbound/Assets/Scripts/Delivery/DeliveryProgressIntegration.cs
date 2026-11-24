using System;
using System.IO;
using UnityEngine;

[Serializable]
public sealed class DeliveryProgressPresentation
{
    public string locked, ready, error, retry, pending, pendingConfirm, mainResult, badgeResult, gridResult, retiredPending, retiredConfirm, verificationResult, verificationNote, failedResult, abandonedResult, lastResult;
    public void Validate()
    {
        foreach (var text in new[] { locked, ready, error, retry, pending, pendingConfirm, mainResult, badgeResult, gridResult, retiredPending, retiredConfirm, verificationResult, verificationNote, failedResult, abandonedResult, lastResult })
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Missing DeliveryEntry progress presentation.");
        string.Format(badgeResult, "badge", 1, 0, 1); string.Format(lastResult, "result");
    }
}

// The gameplay integration owns the trusted route/map binding. No legacy profile is imported.
public sealed class DeliveryProgressIntegration
{
    private static DeliveryProgressIntegration current;
    public static DeliveryProgressIntegration Current => current ??= CreateDefault();
    public DeliveryProgress Progress { get; }
    public DeliveryProgression Definition { get; }
    public DeliveryProgressPresentation Ui { get; }
    public DeliveryProgressIntegration(string profileId, IDeliveryProgressStore store, Func<int, int> draw = null)
    {
        Definition = DeliveryProgression.LoadActive(); Ui = DeliveryEntryDefinition.Load().progressUi; Ui.Validate();
        Progress = new DeliveryProgress(store, Definition, profileId, draw);
    }
    private static DeliveryProgressIntegration CreateDefault()
    {
        string profile = DeliveryEntryDefinition.Load().profileId;
        return new DeliveryProgressIntegration(profile, DeliveryProgressStore.ForProfile(profile));
    }
    // Explicit Editor-only seam. Dedicated harnesses install this before HuntView.Start.
    public static void OverrideForTests(DeliveryProgressIntegration value)
    {
        if (!Application.isEditor || !Application.dataPath.Replace('\\', '/').Contains("/evidence/"))
            throw new InvalidOperationException("Test profiles require an isolated evidence Editor project.");
        current = value ?? throw new ArgumentNullException(nameof(value));
    }
    public bool CanEnter(string activity) => activity == Definition.mainActivityId || activity == Definition.gridActivityId && Progress.IsGridUnlocked;
    public void ValidateRoute(DeliveryEntryRoute route, DeliveryRegionDefinition map)
    {
        bool main = route.id == Definition.mainActivityId;
        if (!main && route.id != Definition.gridActivityId || map.id != (main ? Definition.mainMapId : Definition.gridMapId) ||
            map.version != (main ? Definition.mainMapVersion : Definition.gridMapVersion))
            throw new ArgumentException("Route/map does not match the saved progression contract.");
    }
    public string Result(DeliveryProgressReceipt receipt)
    {
        if (receipt == null) return "";
        if (receipt.outcome == DeliveryProgressRunState.Failed) return Ui.failedResult;
        if (receipt.outcome == DeliveryProgressRunState.Abandoned) return Ui.abandonedResult;
        if (!receipt.productEligible) return Ui.verificationResult;
        if (receipt.quantity == 0) return receipt.activityId == Definition.mainActivityId ? Ui.mainResult : Ui.gridResult;
        var reward = Array.Find(DeliveryProgression.Load().rewards, item => item.itemId == receipt.itemId) ?? throw new ArgumentException("Historical receipt reward missing from catalog.");
        return string.Format(Ui.badgeResult, reward.label, receipt.quantity, receipt.ownedBefore, receipt.ownedAfter);
    }
    public DeliveryProgressRunRecord PendingCompletion()
        => Progress.Snapshot.runs.Find(run => run.state == DeliveryProgressRunState.Eligible);
    public void RecoverInterruptedRuns()
    {
        // Eligible runs still need explicit completion confirmation on the title.
        // Interrupted expeditions without eligibility are abandoned, never silently rewarded.
        foreach (var run in Progress.Snapshot.runs)
            if (run.state == DeliveryProgressRunState.Exploring)
                Progress.EndRun(Resume(run), DeliveryProgressRunState.Abandoned);
    }
    public DeliveryProgressReceipt RetryPendingCompletion()
    {
        var run = PendingCompletion() ?? throw new InvalidOperationException("No pending completion.");
        return IsRetiredBadgeRun(run) ? Progress.EndRun(Resume(run), DeliveryProgressRunState.Abandoned) : Progress.ConfirmCompletion(Resume(run));
    }
    public bool IsRetiredBadgeRun(DeliveryProgressRunRecord run)
    {
        if (run == null) return false;
        var frozen = DeliveryProgression.Parse(run.configJson);
        return run.productEligible && run.activityId == frozen.gridActivityId && frozen.rewards.Length > 0;
    }
    public DeliveryProgressToken Resume(DeliveryProgressRunRecord run)
        => Progress.BeginRun(Guid.Parse(run.runId), run.activityId, run.entryKind);
    public DeliveryProgressReceipt LastCompletedReceipt(DeliveryProgressSnapshot snapshot = null)
    {
        var runs = (snapshot ?? Progress.Snapshot).runs;
        for (int i = runs.Count - 1; i >= 0; i--)
            if (runs[i].receipt is { outcome: DeliveryProgressRunState.Completed } receipt)
                return receipt;
        return null;
    }
    public bool IsAwardedBadge(DeliveryProgressReceipt receipt)
        => receipt is { outcome: DeliveryProgressRunState.Completed, entryKind: DeliveryProgressEntryKind.Product, productEligible: true }
            && receipt.activityId == Definition.gridActivityId && receipt.quantity > 0
            && Array.Exists(Definition.rewards, item => item.itemId == receipt.itemId);
    public string LastResult() => LastResult(LastCompletedReceipt());
    public string LastResult(DeliveryProgressReceipt receipt)
        => receipt == null ? "" : string.Format(Ui.lastResult, Result(receipt));
}

// A local intent is pinned across failed calls; no close/restart can change an unknown completion to abandonment.
public sealed class DeliveryProgressBinding
{
    public DeliveryProgressIntegration Integration { get; }
    public DeliveryProgressEntryKind Kind { get; }
    public Guid RunId { get; }
    public string ActivityId { get; }
    public DeliveryProgressToken Token { get; private set; }
    public bool Registered { get; private set; }
    public bool EligibilityRequested { get; private set; }
    public bool EligibilityReady { get; private set; }
    public DeliveryProgressRunState? Pending { get; private set; }
    public DeliveryProgressReceipt Receipt { get; private set; }
    public Exception Error { get; private set; }
    public bool Blocked => !Registered || EligibilityRequested && !EligibilityReady || Pending.HasValue && Receipt == null;
    public DeliveryProgressBinding(DeliveryProgressIntegration integration, Guid runId, string activity, DeliveryProgressEntryKind kind)
    { Integration = integration; RunId = runId; ActivityId = activity; Kind = kind; Register(); }
    private bool Attempt(Action action)
    {
        try { action(); Error = null; return true; }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException || error is InvalidOperationException)
        { Error = error; return false; }
    }
    public bool Register() => Attempt(() =>
    {
        if (Registered) return;
        Token = Integration.Progress.BeginRun(RunId, ActivityId, Kind); Registered = true;
        Receipt = Integration.Progress.Receipt(Token);
    });
    public bool Settle(DeliveryProgressRunState outcome)
    {
        if (Pending.HasValue && Pending.Value != outcome) return false;
        Pending = outcome;
        return Retry();
    }
    public bool ReportEligibility()
    {
        EligibilityRequested = true;
        return Attempt(() =>
        {
            if (EligibilityReady) return;
            Integration.Progress.MarkSupervisorDefeated(Token); EligibilityReady = true;
        });
    }
    public bool Retry()
    {
        if (!Registered && !Register()) return false;
        if (EligibilityRequested && !EligibilityReady && !ReportEligibility()) return false;
        if (!Pending.HasValue) return true;
        return Attempt(() =>
        {
            var persisted = Integration.Progress.Receipt(Token);
            if (persisted != null)
            {
                if (persisted.outcome != Pending.Value) throw new InvalidOperationException("Expedition already has another terminal outcome.");
                Receipt = persisted; return;
            }
            if (Pending == DeliveryProgressRunState.Completed)
            {
                Integration.Progress.MarkSupervisorDefeated(Token);
                Receipt = Integration.Progress.ConfirmCompletion(Token);
            }
            else Receipt = Integration.Progress.EndRun(Token, Pending.Value);
        });
    }
}
