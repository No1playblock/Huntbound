using System;
using System.Collections.Generic;
using UnityEngine;

public enum DeliveryBakeryGrowthPending { None, Register, Eligibility, Complete, Failed, Abandoned }

// A captured loadout is not a live stat binding. The next combat adapter must apply it once.
public sealed class DeliveryBakeryGrowthLoadout
{
    public string ProfileId { get; }
    public string InstanceId { get; }
    public string DefinitionId { get; }
    public string RecipeHash { get; }
    public long Revision { get; }
    public int HandLevel { get; }
    public int BasicHpBonus { get; }
    internal DeliveryBakeryGrowthLoadout(string profile, string instance, string definition, string hash, long revision, int level, int bonus)
    { ProfileId = profile; InstanceId = instance; DefinitionId = definition; RecipeHash = hash; Revision = revision; HandLevel = level; BasicHpBonus = bonus; }
}

// Trusted boundary only: no boss-win/test-award setters, no UI, no product store factory.
// The owner must freeze gameplay/navigation while a persistence operation is unresolved.
public sealed class DeliveryBakeryGrowthBridge
{
    private readonly DeliveryGrowthLedger ledger;
    private readonly DeliveryGrowthSettings settings;
    private readonly DeliveryGrowthEntryKind kind;
    private DeliveryBakeryTutorialSession session;
    private DeliveryGrowthToken token;
    private DeliveryBakeryTutorialToken completionToken;
    private Guid boundRun;
    private bool registered;
    public DeliveryBakeryGrowthPending Pending { get; private set; }
    public bool HasUnconfirmedOperation => Pending != DeliveryBakeryGrowthPending.None;
    public DeliveryBakeryGrowthLoadout BoundLoadout { get; private set; }

    public DeliveryBakeryGrowthBridge(DeliveryGrowthLedger ledger, DeliveryGrowthSettings settings, DeliveryGrowthEntryKind kind)
    {
        if (!Enum.IsDefined(typeof(DeliveryGrowthEntryKind), kind)) throw new ArgumentException("Unknown growth entry kind.");
        this.kind = kind;
        this.settings = DeliveryGrowthSettings.Parse(JsonUtility.ToJson(settings ?? throw new ArgumentNullException(nameof(settings))));
        this.ledger = ledger;
        if (kind == DeliveryGrowthEntryKind.Product)
        {
            if (ledger == null) throw new ArgumentNullException(nameof(ledger));
            CheckContract(ledger.Snapshot);
        }
    }

    // Bind a newly created session BEFORE dispatching any gameplay input. The trusted caller
    // must pass the same content used to construct that session and its encounter version.
    public void Bind(DeliveryBakeryTutorialSession value, DeliveryBakeryTutorialContent content, int encounterVersion)
    {
        Ready();
        if (session != null) throw new InvalidOperationException("Resolve and detach the previous expedition first.");
        if (value == null || content == null) throw new ArgumentNullException(nameof(value));
        var definition = content.Definition;
        definition.Validate();
        if (definition.activityId != settings.activityId || definition.id != settings.mapId || definition.version != settings.mapVersion ||
            encounterVersion != settings.encounterVersion || value.Status != DeliveryBakeryTutorialStatus.Exploring ||
            value.CurrentRoomId != definition.startRoomId || value.CurrentToken.EntryId != 1 || value.Run.Time != 0 || !value.EncounterActive)
            throw new InvalidOperationException("Growth binding requires the configured fresh tutorial session/version.");
        DeliveryBakeryGrowthLoadout loadout;
        if (kind == DeliveryGrowthEntryKind.Product)
        {
            var snapshot = ledger.Snapshot; CheckContract(snapshot);
            foreach (var run in snapshot.runs)
                if (run.runId == value.RunId.ToString("D") || run.state == DeliveryGrowthRunState.Exploring || run.state == DeliveryGrowthRunState.Eligible)
                    throw new InvalidOperationException("Recover the previous expedition before starting another Product run.");
            loadout = ResolveLoadout(snapshot);
        }
        else loadout = EmptyLoadout(); // Never queries or writes the injected Product ledger.
        session = value; boundRun = value.RunId; BoundLoadout = loadout;
        token = new DeliveryGrowthToken(kind == DeliveryGrowthEntryKind.Product ? loadout.ProfileId : "", boundRun.ToString("D"),
            kind == DeliveryGrowthEntryKind.Product ? DeliveryProgressStore.Hash(settings.PayoutContractJson()) : "");
        if (kind == DeliveryGrowthEntryKind.Verification) { registered = true; return; }
        Pending = DeliveryBakeryGrowthPending.Register;
        RetryPending();
    }

    // Call after the session's command/step transitions. A clear only stores eligibility.
    public void Observe(DeliveryBakeryTutorialToken current)
    {
        Ready(); CheckSession(current);
        if (kind == DeliveryGrowthEntryKind.Verification) return;
        if (session.Status == DeliveryBakeryTutorialStatus.Completed || session.Status == DeliveryBakeryTutorialStatus.Closed)
            throw new InvalidOperationException("Session was completed/closed outside the growth boundary.");
        if (session.Status == DeliveryBakeryTutorialStatus.Failed)
            Pending = DeliveryBakeryGrowthPending.Failed;
        else if (session.CompletionEligible)
            Pending = DeliveryBakeryGrowthPending.Eligibility;
        else return;
        RetryPending();
    }

    // Must be invoked only by the user's explicit completion confirmation.
    public DeliveryGrowthReceipt ConfirmCompletion(DeliveryBakeryTutorialToken current)
    {
        Ready(); CheckSession(current);
        if (kind == DeliveryGrowthEntryKind.Verification)
        {
            if (!session.TryComplete(current)) throw new InvalidOperationException("Verification session is not eligible.");
            return null;
        }
        var receipt = ledger.Receipt(token);
        if (receipt != null)
        {
            if (receipt.outcome != DeliveryGrowthRunState.Completed) throw new InvalidOperationException("Expedition already failed/abandoned.");
            return receipt;
        }
        if (!session.CompletionEligible) throw new InvalidOperationException("The live tutorial has not earned completion eligibility.");
        Observe(current); // May fail saving eligibility; never silently continue to payout.
        completionToken = current; Pending = DeliveryBakeryGrowthPending.Complete;
        return RetryPending();
    }

    public DeliveryGrowthReceipt Abandon(DeliveryBakeryTutorialToken current)
    {
        Ready(); CheckSession(current);
        if (session.CompletionEligible || session.Status != DeliveryBakeryTutorialStatus.Exploring)
            throw new InvalidOperationException("Resolve completion or failure before leaving.");
        if (kind == DeliveryGrowthEntryKind.Verification) { session.Close(); return null; }
        Pending = DeliveryBakeryGrowthPending.Abandoned;
        return RetryPending();
    }

    // Storage may have committed before throwing. Same token and operation remain pinned.
    public DeliveryGrowthReceipt RetryPending()
    {
        if (!HasUnconfirmedOperation) throw new InvalidOperationException("No persistence operation to retry.");
        if (session != null && session.RunId != boundRun) throw new InvalidOperationException("Session restarted while storage was unresolved; recover with a new bridge.");
        DeliveryGrowthReceipt receipt = null;
        switch (Pending)
        {
            case DeliveryBakeryGrowthPending.Register:
                token = ledger.BeginRun(boundRun, settings.activityId); registered = true; break;
            case DeliveryBakeryGrowthPending.Eligibility:
                if (session == null || !session.CompletionEligible) throw new InvalidOperationException("Live eligibility changed while storage was unresolved.");
                ledger.MarkEligible(token); break;
            case DeliveryBakeryGrowthPending.Complete:
                if (session != null && session.Status != DeliveryBakeryTutorialStatus.Completed && !session.CompletionEligible)
                    throw new InvalidOperationException("Live completion changed; recover the stored expedition before another action.");
                receipt = ledger.ConfirmDelivery(token);
                if (session != null && session.Status != DeliveryBakeryTutorialStatus.Completed && !session.TryComplete(completionToken))
                    throw new InvalidOperationException("Completion saved but memory session changed; recover the stored receipt.");
                break;
            case DeliveryBakeryGrowthPending.Failed:
                receipt = ledger.EndRun(token, DeliveryGrowthRunState.Failed); break;
            case DeliveryBakeryGrowthPending.Abandoned:
                receipt = ledger.EndRun(token, DeliveryGrowthRunState.Abandoned); session?.Close(); break;
            default: throw new InvalidOperationException("Unknown pending operation.");
        }
        Pending = DeliveryBakeryGrowthPending.None;
        return receipt;
    }

    public void Detach()
    {
        Ready();
        if (session == null) return;
        if (kind == DeliveryGrowthEntryKind.Product && (!registered || ledger.Receipt(token) == null))
            throw new InvalidOperationException("Persist a terminal outcome before detaching.");
        session.Close(); session = null; registered = false; BoundLoadout = null;
    }

    // Startup recovery never reconstructs room HP/envelopes or upgrades Verification to Product.
    public int RecoverInterruptedRuns()
    {
        RecoveryReady(); if (kind == DeliveryGrowthEntryKind.Verification) return 0;
        int recovered = 0;
        foreach (var run in ledger.Snapshot.runs)
        {
            if (run.state != DeliveryGrowthRunState.Exploring) continue;
            token = RestoreToken(run.runId); Pending = DeliveryBakeryGrowthPending.Abandoned;
            RetryPending(); recovered++;
        }
        return recovered;
    }
    public IReadOnlyList<DeliveryGrowthRunRecord> PendingCompletions()
    {
        Ready();
        if (kind == DeliveryGrowthEntryKind.Verification) return new List<DeliveryGrowthRunRecord>().AsReadOnly();
        return ledger.Snapshot.runs.FindAll(run => run.state == DeliveryGrowthRunState.Eligible).AsReadOnly();
    }
    public DeliveryGrowthReceipt ConfirmRecovered(Guid runId)
    {
        RecoveryReady();
        if (kind == DeliveryGrowthEntryKind.Verification) throw new InvalidOperationException("Verification cannot settle Product recovery.");
        token = RestoreToken(runId.ToString("D"));
        // Ledger requires an already durable Eligible or Completed record, never Exploring.
        var record = ledger.Snapshot.runs.Find(run => run.runId == token.RunId);
        if (record == null || record.state != DeliveryGrowthRunState.Eligible && record.state != DeliveryGrowthRunState.Completed)
            throw new InvalidOperationException("No eligible completion to explicitly recover.");
        Pending = DeliveryBakeryGrowthPending.Complete; return RetryPending();
    }
    public DeliveryGrowthReceipt Receipt(Guid runId)
    {
        Ready();
        return kind == DeliveryGrowthEntryKind.Verification ? null : ledger.Receipt(RestoreToken(runId.ToString("D")));
    }
    public DeliveryBakeryGrowthLoadout CaptureNextLoadout()
    {
        Ready(); return kind == DeliveryGrowthEntryKind.Verification ? EmptyLoadout() : ResolveLoadout(ledger.Snapshot);
    }
    private DeliveryBakeryGrowthLoadout ResolveLoadout(DeliveryGrowthSnapshot snapshot)
    {
        CheckContract(snapshot);
        var item = snapshot.equipment.Find(value => value.instanceId == snapshot.equippedHandInstanceId);
        int bonus = item != null && snapshot.handMaintenanceLevel > 0 ? snapshot.maintenanceTransactions[0].hpBonus : 0;
        return new DeliveryBakeryGrowthLoadout(snapshot.profileId, item?.instanceId ?? "", item?.definitionId ?? "",
            ledger.MaintenanceRecipeHash, snapshot.revision, snapshot.handMaintenanceLevel, bonus);
    }
    private static DeliveryBakeryGrowthLoadout EmptyLoadout() => new("", "", "", "", 0, 0, 0);
    private void CheckContract(DeliveryGrowthSnapshot snapshot)
    {
        if (snapshot.contractJson != settings.PayoutContractJson() || ledger.MaintenanceRecipeHash != settings.MaintenanceContractHash())
            throw new InvalidOperationException("Injected settings and ledger contracts differ.");
    }
    private DeliveryGrowthToken RestoreToken(string runId)
    {
        if (!Guid.TryParseExact(runId, "D", out var id) || id == Guid.Empty) throw new ArgumentException("Invalid recovery run ID.");
        var snapshot = ledger.Snapshot; CheckContract(snapshot);
        return new DeliveryGrowthToken(snapshot.profileId, runId, snapshot.contractHash);
    }
    private void CheckSession(DeliveryBakeryTutorialToken current)
    {
        if (session == null || !registered || session.RunId != boundRun || current.RunId != boundRun ||
            current.EntryId != session.CurrentToken.EntryId || current.RoomId != session.CurrentRoomId)
            throw new InvalidOperationException("Foreign or stale live tutorial binding/token.");
    }
    private void Ready() { if (HasUnconfirmedOperation) throw new InvalidOperationException("Resolve the SAME pending storage operation first."); }
    private void RecoveryReady() { Ready(); if (session != null) throw new InvalidOperationException("Startup recovery cannot run over a bound live session."); }
}
