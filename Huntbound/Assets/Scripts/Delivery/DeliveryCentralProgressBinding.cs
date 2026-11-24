using System;
using System.IO;

// An integration seam, not connected to title or the existing verification runtime.
// Keep this instance/run ID until unknown writes are resolved; never replace it on error.
public sealed class DeliveryCentralProgressBinding
{
    public DeliveryCentralProgress Progress { get; }
    public Guid RunId { get; }
    public DeliveryCentralProgressToken Token { get; private set; }
    public bool Registered { get; private set; }
    public bool EligibilityRequested { get; private set; }
    public bool EligibilityReady { get; private set; }
    public DeliveryProgressRunState? Pending { get; private set; }
    public DeliveryCentralProgressReceipt Receipt { get; private set; }
    public Exception Error { get; private set; }
    public bool Blocked => !Registered || Error != null || EligibilityRequested && !EligibilityReady || Pending.HasValue && Receipt == null;
    public bool NeedsConfirmation => EligibilityReady && Receipt == null;

    public DeliveryCentralProgressBinding(DeliveryCentralProgress progress, Guid runId)
    {
        Progress = progress ?? throw new ArgumentNullException(nameof(progress));
        if (runId == Guid.Empty) throw new ArgumentException("Missing central binding run ID.");
        RunId = runId; Register();
    }
    private bool Attempt(Action action)
    {
        try { action(); Error = null; return true; }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
            error is ArgumentException || error is InvalidOperationException || error is OverflowException)
        { Error = error; return false; }
    }
    public bool Register() => Attempt(() =>
    {
        if (Registered) return;
        Token = Progress.BeginRun(RunId);
        var state = Progress.Snapshot.runs.Find(run => run.runId == RunId.ToString("D")).state;
        Receipt = Progress.Receipt(Token);
        EligibilityReady = state == DeliveryProgressRunState.Eligible || state == DeliveryProgressRunState.Completed;
        EligibilityRequested |= EligibilityReady;
        Registered = true;
    });
    public bool ReportEligibility()
    {
        if (Pending.HasValue && Pending.Value != DeliveryProgressRunState.Completed) return false;
        EligibilityRequested = true;
        return Attempt(() =>
        {
            if (!Registered) throw new InvalidOperationException("Retry central registration before reporting eligibility.");
            QueryReceipt();
            if (Receipt != null) return;
            if (EligibilityReady) return;
            Progress.MarkSupervisorDefeated(Token); EligibilityReady = true;
        });
    }
    public bool Settle(DeliveryProgressRunState outcome)
    {
        if (outcome != DeliveryProgressRunState.Completed && outcome != DeliveryProgressRunState.Failed && outcome != DeliveryProgressRunState.Abandoned)
            throw new ArgumentException("Invalid central settlement intent.");
        if (Pending.HasValue && Pending.Value != outcome || outcome != DeliveryProgressRunState.Completed && (EligibilityRequested || EligibilityReady))
            return false;
        Pending = outcome; return Retry();
    }
    public bool Retry()
    {
        if (!Registered && !Register()) return false;
        // Another instance may have settled an eligibility write whose response was lost.
        // Requery terminal truth before replaying earlier steps of the local intent.
        if (!Attempt(QueryReceipt)) return false;
        if (Receipt != null) return true;
        if (EligibilityRequested && !EligibilityReady && !ReportEligibility()) return false;
        if (!Pending.HasValue) return true;
        return Attempt(() =>
        {
            var persisted = Progress.Receipt(Token);
            if (persisted != null)
            {
                if (persisted.outcome != Pending.Value) throw new InvalidOperationException("Central expedition already has another terminal outcome.");
                Receipt = persisted; return;
            }
            Receipt = Pending.Value == DeliveryProgressRunState.Completed ? Progress.ConfirmCompletion(Token) : Progress.EndRun(Token, Pending.Value);
        });
    }
    private void QueryReceipt()
    {
        var persisted = Progress.Receipt(Token);
        if (persisted == null) return;
        if (Pending.HasValue && persisted.outcome != Pending.Value ||
            EligibilityRequested && persisted.outcome != DeliveryProgressRunState.Completed)
            throw new InvalidOperationException("Central expedition was settled with a conflicting intent.");
        Receipt = persisted;
        EligibilityReady = persisted.outcome == DeliveryProgressRunState.Completed;
    }
}
