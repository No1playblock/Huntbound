using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public readonly struct DeliveryCentralProgressToken
{
    public readonly string ProfileId, RunId, ContractHash;
    public DeliveryCentralProgressToken(string profileId, string runId, string contractHash)
    { ProfileId = profileId; RunId = runId; ContractHash = contractHash; }
}
[Serializable]
public sealed class DeliveryCentralProgressPrerequisite
{
    public string profileId, runId, contractHash;
}
[Serializable]
public sealed class DeliveryCentralProgressReceipt
{
    public string profileId, runId, activityId, contractHash, completionId;
    public long committedRevision;
    public DeliveryProgressRunState outcome;
    public bool firstCompletion;
}
[Serializable]
public sealed class DeliveryCentralProgressRun
{
    public string runId, activityId, configJson, contractHash, prerequisiteRunId, prerequisiteContractHash;
    public long createdRevision, eligibleRevision;
    public DeliveryProgressRunState state;
    // Lists preserve absent nested records across Unity JsonUtility round trips.
    public List<DeliveryCentralProgressReceipt> finalReceipts = new();
    public DeliveryCentralProgressReceipt receipt
    {
        get => finalReceipts == null || finalReceipts.Count == 0 ? null : finalReceipts[0];
        set => finalReceipts = value == null ? new() : new() { value };
    }
}
[Serializable]
public sealed class DeliveryCentralProgressSnapshot
{
    public int schemaVersion = 1;
    public string profileId, contractHash, firstCompletedRunId = "";
    public long revision;
    public List<DeliveryCentralProgressRun> runs = new();
    public bool HasCompleted => !string.IsNullOrEmpty(firstCompletedRunId);
}

// Durable central-only rules. A trusted future gameplay adapter reports survival/defeat.
// This class never calls any legacy mutation or assumes gridUnlocked proves completion.
public sealed class DeliveryCentralProgress
{
    private readonly IDeliveryProgressStore store;
    private readonly DeliveryProgress legacy;
    private readonly DeliveryCentralProgressSettings settings;
    private readonly string profileId, configJson, contractHash;

    public DeliveryCentralProgress(IDeliveryProgressStore centralStore, DeliveryCentralProgressSettings settings,
        string profileId, DeliveryProgress legacy)
    {
        store = centralStore ?? throw new ArgumentNullException(nameof(centralStore));
        this.legacy = legacy ?? throw new ArgumentNullException(nameof(legacy));
        this.settings = DeliveryCentralProgressSettings.Parse(JsonUtility.ToJson(settings ?? throw new ArgumentNullException(nameof(settings))));
        this.profileId = Profile(profileId); configJson = JsonUtility.ToJson(this.settings);
        contractHash = DeliveryProgressStore.Hash(configJson);
        Read(out _); // Absent is read-only; corrupt/foreign/unknown data is never reset.
    }
    public static DeliveryProgressStore ForProfile(DeliveryCentralProgressSettings settings, string profileId)
    {
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        settings.Validate();
        return new DeliveryProgressStore(Path.Combine(Application.persistentDataPath, settings.storageDirectory,
            settings.storageVersion, Profile(profileId) + ".json"));
    }
    private static string Profile(string value)
    {
        if (!Guid.TryParseExact(value, "D", out var id) || id == Guid.Empty)
            throw new ArgumentException("Central profile must be a nonempty GUID in D format.");
        // Legacy profiles retain their supplied D-format spelling, including casing.
        // Preserve it here too; changing it would reject an otherwise valid legacy file.
        return value;
    }
    public DeliveryCentralProgressSnapshot Snapshot => Read(out _);
    public DeliveryCentralProgressPrerequisite Prerequisite()
    {
        var source = LegacySnapshot();
        if (source.runs.Exists(run => run.state == DeliveryProgressRunState.Eligible))
            throw new InvalidOperationException("Resolve pending warehouse completion before a new central expedition.");
        var run = source.runs.Find(value => IsPrerequisite(value));
        return run == null ? null : new DeliveryCentralProgressPrerequisite
            { profileId = profileId, runId = run.runId, contractHash = run.contractHash };
    }
    private DeliveryProgressSnapshot LegacySnapshot()
    {
        var source = legacy.Snapshot; // Validated by the existing model; no recovery/binding/Current access.
        if (source.profileId != profileId) throw new InvalidOperationException("Central and warehouse profiles differ.");
        return source;
    }
    private bool IsPrerequisite(DeliveryProgressRunRecord run)
    {
        var frozen = DeliveryProgression.Parse(run.configJson);
        return run.activityId == settings.prerequisiteActivityId && run.activityId == frozen.mainActivityId &&
            run.entryKind == DeliveryProgressEntryKind.Product && run.productEligible &&
            run.state == DeliveryProgressRunState.Completed && run.receipt != null &&
            run.receipt.outcome == DeliveryProgressRunState.Completed && run.receipt.profileId == profileId;
    }
    public DeliveryCentralProgressToken BeginRun(Guid runId)
    {
        if (runId == Guid.Empty) throw new ArgumentException("Missing central run ID.");
        var snapshot = Read(out var raw); string id = runId.ToString("D");
        var existing = snapshot.runs.Find(run => run.runId == id);
        if (existing != null) return Token(existing); // Same immutable intent even after commit/response failure.
        var prerequisite = Prerequisite() ?? throw new InvalidOperationException("Saved Product warehouse completion required.");
        if (snapshot.runs.Exists(run => run.state == DeliveryProgressRunState.Exploring || run.state == DeliveryProgressRunState.Eligible))
            throw new InvalidOperationException("Resolve the current central expedition before registering another.");
        var record = new DeliveryCentralProgressRun { runId = id, activityId = settings.activityId,
            configJson = configJson, contractHash = contractHash, prerequisiteRunId = prerequisite.runId,
            prerequisiteContractHash = prerequisite.contractHash, createdRevision = checked(snapshot.revision + 1),
            state = DeliveryProgressRunState.Exploring };
        snapshot.runs.Add(record); Save(raw, snapshot); return Token(record);
    }
    public DeliveryCentralProgressToken Resume(Guid runId)
    {
        if (runId == Guid.Empty) throw new ArgumentException("Missing central run ID.");
        var run = Read(out _).runs.Find(value => value.runId == runId.ToString("D"));
        if (run == null) throw new InvalidOperationException("Unknown central expedition.");
        return Token(run);
    }
    public void MarkSupervisorDefeated(DeliveryCentralProgressToken token)
    {
        var snapshot = Read(out var raw); var run = Require(snapshot, token);
        if (run.state == DeliveryProgressRunState.Eligible) return;
        if (run.state != DeliveryProgressRunState.Exploring) throw new InvalidOperationException("Central expedition already terminal.");
        run.state = DeliveryProgressRunState.Eligible; run.eligibleRevision = checked(snapshot.revision + 1); Save(raw, snapshot);
    }
    public DeliveryCentralProgressReceipt ConfirmCompletion(DeliveryCentralProgressToken token)
        => Settle(token, DeliveryProgressRunState.Completed);
    public DeliveryCentralProgressReceipt EndRun(DeliveryCentralProgressToken token, DeliveryProgressRunState outcome)
    {
        if (outcome != DeliveryProgressRunState.Failed && outcome != DeliveryProgressRunState.Abandoned)
            throw new ArgumentException("Central EndRun accepts Failed or Abandoned only.");
        return Settle(token, outcome);
    }
    public DeliveryCentralProgressReceipt Receipt(DeliveryCentralProgressToken token)
        => Copy(Require(Read(out _), token).receipt);
    public void RecoverInterruptedRuns()
    {
        foreach (var run in Snapshot.runs)
            if (run.state == DeliveryProgressRunState.Exploring)
                EndRun(Token(run), DeliveryProgressRunState.Abandoned);
        // Eligible remains pending until explicit confirmation. No automatic completion.
    }
    private DeliveryCentralProgressReceipt Settle(DeliveryCentralProgressToken token, DeliveryProgressRunState outcome)
    {
        var snapshot = Read(out var raw); var run = Require(snapshot, token);
        if (run.receipt != null)
        {
            if (run.state != outcome) throw new InvalidOperationException("Central expedition has another terminal outcome.");
            return Copy(run.receipt);
        }
        if (run.state != (outcome == DeliveryProgressRunState.Completed ? DeliveryProgressRunState.Eligible : DeliveryProgressRunState.Exploring))
            throw new InvalidOperationException("Central completion requires eligibility; eligible records cannot be discarded.");
        bool first = outcome == DeliveryProgressRunState.Completed && !snapshot.HasCompleted;
        var receipt = new DeliveryCentralProgressReceipt { profileId = profileId, runId = run.runId,
            activityId = run.activityId, contractHash = run.contractHash, outcome = outcome,
            completionId = outcome == DeliveryProgressRunState.Completed ? settings.completionId : "",
            firstCompletion = first, committedRevision = checked(snapshot.revision + 1) };
        run.state = outcome; run.receipt = receipt;
        if (first) snapshot.firstCompletedRunId = run.runId;
        Save(raw, snapshot); return Copy(receipt);
    }
    private static DeliveryCentralProgressReceipt Copy(DeliveryCentralProgressReceipt receipt)
        => receipt == null ? null : JsonUtility.FromJson<DeliveryCentralProgressReceipt>(JsonUtility.ToJson(receipt));
    private DeliveryCentralProgressToken Token(DeliveryCentralProgressRun run) => new(profileId, run.runId, run.contractHash);
    private DeliveryCentralProgressRun Require(DeliveryCentralProgressSnapshot snapshot, DeliveryCentralProgressToken token)
    {
        var run = snapshot.runs.Find(value => value.runId == token.RunId);
        if (run == null || token.ProfileId != profileId || token.ContractHash != contractHash || token.ContractHash != run.contractHash)
            throw new InvalidOperationException("Stale or foreign central expedition context.");
        return run;
    }
    private DeliveryCentralProgressSnapshot Read(out string raw)
    {
        raw = store.Read();
        var snapshot = raw == null ? new DeliveryCentralProgressSnapshot { profileId = profileId, contractHash = contractHash }
            : JsonUtility.FromJson<DeliveryCentralProgressSnapshot>(raw);
        Validate(snapshot); return snapshot;
    }
    private void Save(string expected, DeliveryCentralProgressSnapshot snapshot)
    {
        snapshot.revision = checked(snapshot.revision + 1); Validate(snapshot);
        string next = JsonUtility.ToJson(snapshot); store.CompareExchange(expected, next);
        if (store.Read() != next) throw new IOException("Central save result unknown; requery and retry the SAME expedition/intent.");
    }
    private void Validate(DeliveryCentralProgressSnapshot snapshot)
    {
        if (snapshot == null || snapshot.schemaVersion != 1 || snapshot.profileId != profileId ||
            snapshot.contractHash != contractHash || snapshot.revision < 0 || snapshot.runs == null || snapshot.firstCompletedRunId == null)
            throw new ArgumentException("Invalid, foreign or unsupported central progress snapshot.");
        var source = LegacySnapshot(); var ids = new HashSet<string>(); var revisions = new HashSet<long>();
        int active = 0, firstCount = 0; DeliveryCentralProgressRun earliest = null;
        foreach (var run in snapshot.runs)
        {
            if (run == null || !Guid.TryParseExact(run.runId, "D", out var id) || id == Guid.Empty ||
                run.runId != id.ToString("D") || !ids.Add(run.runId) || run.activityId != settings.activityId ||
                run.configJson != configJson || run.contractHash != contractHash ||
                !Enum.IsDefined(typeof(DeliveryProgressRunState), run.state) || run.finalReceipts == null || run.finalReceipts.Count > 1)
                throw new ArgumentException("Invalid central expedition contract.");
            var prerequisite = source.runs.Find(value => value.runId == run.prerequisiteRunId);
            if (prerequisite == null || !IsPrerequisite(prerequisite) || prerequisite.contractHash != run.prerequisiteContractHash)
                throw new ArgumentException("Central expedition prerequisite does not match saved Product warehouse completion.");
            AddRevision(run.createdRevision, snapshot.revision, revisions);
            bool eligible = run.state == DeliveryProgressRunState.Eligible || run.state == DeliveryProgressRunState.Completed;
            if (eligible) { AddRevision(run.eligibleRevision, snapshot.revision, revisions);
                if (run.eligibleRevision <= run.createdRevision) throw new ArgumentException("Invalid central eligibility ordering."); }
            else if (run.eligibleRevision != 0) throw new ArgumentException("Unexpected central eligibility marker.");
            bool terminal = run.state == DeliveryProgressRunState.Completed || run.state == DeliveryProgressRunState.Failed || run.state == DeliveryProgressRunState.Abandoned;
            if (terminal != (run.receipt != null)) throw new ArgumentException("Central receipt/state mismatch.");
            if (!terminal) { active++; continue; }
            var receipt = run.receipt; bool completed = run.state == DeliveryProgressRunState.Completed;
            if (receipt.profileId != profileId || receipt.runId != run.runId || receipt.activityId != run.activityId ||
                receipt.contractHash != contractHash || receipt.outcome != run.state ||
                receipt.completionId != (completed ? settings.completionId : "") ||
                receipt.committedRevision <= (completed ? run.eligibleRevision : run.createdRevision) || !completed && receipt.firstCompletion)
                throw new ArgumentException("Invalid central terminal receipt.");
            AddRevision(receipt.committedRevision, snapshot.revision, revisions);
            if (receipt.firstCompletion) firstCount++;
            if (completed && (earliest == null || receipt.committedRevision < earliest.receipt.committedRevision)) earliest = run;
        }
        if (active > 1 || revisions.Count != snapshot.revision ||
            (earliest == null ? snapshot.HasCompleted || firstCount != 0 : snapshot.firstCompletedRunId != earliest.runId || firstCount != 1 || !earliest.receipt.firstCompletion))
            throw new ArgumentException("Invalid central revision/first completion ledger.");
    }
    private static void AddRevision(long value, long maximum, HashSet<long> values)
    {
        if (value <= 0 || value > maximum || !values.Add(value)) throw new ArgumentException("Invalid central revision sequence.");
    }
}
