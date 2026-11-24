using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum DeliveryGrowthV1PreflightStatus { Valid, Missing, ForeignProfile, UnsupportedFormat, InvalidOrUnreadable, SourceChanged }
public enum DeliveryGrowthV1ObservedRunState { Exploring = 0, Eligible = 1, Completed = 2, Failed = 3, Abandoned = 4 }
[Serializable] public sealed class DeliveryGrowthV1PreflightIssue
{
    public string code, sourceId, description;
}
[Serializable] public sealed class DeliveryGrowthV1PreservedItem
{
    public string instanceId, definitionId, slotId, grantRunId, recipeId;
    public int recipeVersion;
}
[Serializable] public sealed class DeliveryGrowthV1ApprovalReference
{
    public string kind, requestId, instanceId, beforeInstanceId, slotId, recipeId, recipeHash;
    public int recipeVersion, expectedLevel, beforeLevel, afterLevel, cost, materialBefore, materialAfter;
    public long expectedRevision, committedRevision;
}
[Serializable] public sealed class DeliveryGrowthV1RunReference
{
    public string runId, activityId, contractHash;
    public DeliveryGrowthV1ObservedRunState state;
    public long createdRevision, eligibleRevision;
}
[Serializable] public sealed class DeliveryGrowthV1ReceiptReference
{
    public string runId, activityId, completionId, contractHash;
    public long committedRevision;
    public bool firstGrant;
    public DeliveryGrowthV1ObservedRunState outcome;
    public int historicalMaterialAfter;
}
[Serializable] public sealed class DeliveryGrowthV1Preservation
{
    public string profileId, contractHash, firstClaimKey, firstGrantRunId, firstGrantReceiptRunId, firstGrantReceiptContractHash;
    public string materialId, equippedHandInstanceId, handSlotId;
    public long revision;
    public bool firstClaimConsumed;
    public int currentMaterialBalance, handMaintenanceLevel, historicalFirstGrantMaterialAfter;
    public List<DeliveryGrowthV1PreservedItem> equipment = new();
    public List<DeliveryGrowthV1ApprovalReference> approvals = new();
    public List<DeliveryGrowthV1RunReference> unresolvedRuns = new();
    public List<DeliveryGrowthV1ReceiptReference> runReceipts = new();
}
[Serializable] public sealed class DeliveryGrowthV1PreflightReport
{
    public int reportVersion = 1;
    public string expectedProfileId, observedProfileId, statusName;
    public DeliveryGrowthV1PreflightStatus status;
    public bool fingerprintBeforeSucceeded, fingerprintAfterSucceeded, sourcePresentBefore, sourcePresentAfter, sourceUnchanged;
    public string sourceHashBefore = "", sourceHashAfter = "";
    // Empty on any invalid/unstable input. No fabricated zero-wallet/default ownership report.
    public List<DeliveryGrowthV1Preservation> preservation = new();
    public List<DeliveryGrowthV1PreflightIssue> blockers = new(), requiredMappings = new();
}

// Read-only report core: no legacy model dependency, file factory, writer selection, copy,
// migration or execution API. The caller must supply the authoritative v1 validator over
// an immutable read-only payload; callbacks must not write or auto-recover the source.
public static class DeliveryGrowthV1Preflight
{
    [Serializable] private sealed class Header { public int schemaVersion = 0; public string profileId = ""; }
    [Serializable] private sealed class ContractFields
    { public string completionId = "", materialId = "", slotId = ""; }
    [Serializable] private sealed class ReceiptFields
    {
        public string runId = "", activityId = "", completionId = "", contractHash = "";
        public bool firstGrant = false;
        public int materialAfter = 0, outcome = 0;
        public long committedRevision = 0;
    }
    [Serializable] private sealed class RunFields
    {
        public string runId = "", activityId = "", contractHash = "";
        public int state = 0;
        public long createdRevision = 0, eligibleRevision = 0;
        public List<ReceiptFields> finalReceipts = new();
    }
    [Serializable] private sealed class SnapshotFields
    {
        public string profileId = "", contractJson = "", contractHash = "", firstGrantRunId = "", equippedHandInstanceId = "";
        public long revision = 0;
        public int materialBalance = 0, handMaintenanceLevel = 0;
        public List<RunFields> runs = new();
        public List<DeliveryGrowthV1PreservedItem> equipment = new();
        public List<DeliveryGrowthV1ApprovalReference> equipmentChanges = new(), maintenanceTransactions = new();
    }
    private static bool DataError(Exception error) => error is IOException || error is UnauthorizedAccessException ||
        error is ArgumentException || error is InvalidOperationException || error is OverflowException || error is NotSupportedException;
    private static DeliveryGrowthV1PreflightIssue Issue(string code, string source, string description)
        => new() { code = code, sourceId = source ?? "", description = description };
    private static string Fingerprint(Func<string> read)
    {
        string hash = read();
        if (hash == null) return null; // Genuinely absent primary only; I/O must throw.
        if (hash.Length != 64) throw new ArgumentException("Preflight fingerprint must be a raw-file SHA256 or null for absence.");
        foreach (char c in hash) if (!Uri.IsHexDigit(c)) throw new ArgumentException("Invalid preflight SHA256.");
        return hash.ToLowerInvariant();
    }
    public static DeliveryGrowthV1PreflightReport Inspect(string expectedProfileId, Func<string> readPayload,
        Func<string> fingerprintRawFile, Action<string, string> validateLegacyPayload)
    {
        if (!Guid.TryParseExact(expectedProfileId, "D", out var profile) || profile == Guid.Empty)
            throw new ArgumentException("Preflight requires an explicit existing profile identity.");
        if (readPayload == null || fingerprintRawFile == null || validateLegacyPayload == null) throw new ArgumentNullException("Preflight callbacks are required.");
        var report = new DeliveryGrowthV1PreflightReport { expectedProfileId = expectedProfileId, status = DeliveryGrowthV1PreflightStatus.InvalidOrUnreadable };
        string before = null, after = null;
        try
        {
            before = Fingerprint(fingerprintRawFile); report.fingerprintBeforeSucceeded = true;
            report.sourcePresentBefore = before != null; report.sourceHashBefore = before ?? "";
            string raw = readPayload(); // Decode with the source's existing envelope reader.
            if (raw == null)
            {
                report.status = before == null ? DeliveryGrowthV1PreflightStatus.Missing : DeliveryGrowthV1PreflightStatus.SourceChanged;
                report.blockers.Add(Issue("source.missing", expectedProfileId, "No saved payload: do not infer an unused claim or a zero balance."));
            }
            else if (before == null)
            {
                report.status = DeliveryGrowthV1PreflightStatus.SourceChanged;
                report.blockers.Add(Issue("source.inconsistent", expectedProfileId, "Payload exists without its initial file fingerprint."));
            }
            else
            {
                var header = JsonUtility.FromJson<Header>(raw);
                if (header == null) throw new ArgumentException("Missing v1 header.");
                report.observedProfileId = header.profileId;
                if (header.schemaVersion != 1)
                {
                    report.status = DeliveryGrowthV1PreflightStatus.UnsupportedFormat;
                    report.blockers.Add(Issue("source.format", header.schemaVersion.ToString(), "Only the explicitly supported v1 format may be inspected."));
                }
                else if (header.profileId != expectedProfileId)
                {
                    report.status = DeliveryGrowthV1PreflightStatus.ForeignProfile;
                    report.blockers.Add(Issue("source.profile", header.profileId, "Foreign profile; no preservation values are produced."));
                }
                else
                {
                    validateLegacyPayload(raw, expectedProfileId); // Mandatory full legacy validation; not a header-only check.
                    report.preservation.Add(Extract(raw, report));
                    report.status = DeliveryGrowthV1PreflightStatus.Valid;
                }
            }
        }
        catch (Exception error) when (DataError(error))
        {
            report.status = DeliveryGrowthV1PreflightStatus.InvalidOrUnreadable;
            report.blockers.Add(Issue("source.invalid", expectedProfileId, error.Message));
        }
        finally
        {
            try
            {
                after = Fingerprint(fingerprintRawFile); report.fingerprintAfterSucceeded = true;
                report.sourcePresentAfter = after != null; report.sourceHashAfter = after ?? "";
            }
            catch (Exception error) when (DataError(error))
            { report.blockers.Add(Issue("source.fingerprint-after", expectedProfileId, error.Message)); }
        }
        report.sourceUnchanged = report.fingerprintBeforeSucceeded && report.fingerprintAfterSucceeded && before != null && before == after;
        if (!report.fingerprintBeforeSucceeded || !report.fingerprintAfterSucceeded || before != after)
        {
            report.status = DeliveryGrowthV1PreflightStatus.SourceChanged;
            report.blockers.Add(Issue("source.unstable", expectedProfileId, "File fingerprint changed or could not be verified; reacquire the source."));
        }
        if (report.status != DeliveryGrowthV1PreflightStatus.Valid) { report.preservation.Clear(); report.requiredMappings.Clear(); }
        report.statusName = report.status.ToString(); return report;
    }
    private static DeliveryGrowthV1Preservation Extract(string raw, DeliveryGrowthV1PreflightReport report)
    {
        var snapshot = JsonUtility.FromJson<SnapshotFields>(raw);
        var contract = JsonUtility.FromJson<ContractFields>(snapshot.contractJson);
        if (contract == null || string.IsNullOrEmpty(contract.completionId) || string.IsNullOrEmpty(contract.materialId) || string.IsNullOrEmpty(contract.slotId) ||
            snapshot.runs == null || snapshot.equipment == null ||
            snapshot.equipmentChanges == null || snapshot.maintenanceTransactions == null || snapshot.firstGrantRunId == null)
            throw new ArgumentException("Validated v1 projection is incomplete.");
        var result = new DeliveryGrowthV1Preservation { profileId = snapshot.profileId, contractHash = snapshot.contractHash, revision = snapshot.revision,
            firstClaimKey = contract.completionId, firstGrantRunId = snapshot.firstGrantRunId, firstGrantReceiptRunId = "", firstGrantReceiptContractHash = "",
            firstClaimConsumed = snapshot.firstGrantRunId != "", materialId = contract.materialId, currentMaterialBalance = snapshot.materialBalance,
            equippedHandInstanceId = snapshot.equippedHandInstanceId, handSlotId = contract.slotId, handMaintenanceLevel = snapshot.handMaintenanceLevel };
        report.requiredMappings.Add(Issue("mapping.first-claim", contract.completionId, "Preserve consumed/unused first claim explicitly; do not reissue a reward."));
        report.requiredMappings.Add(Issue("mapping.material", contract.materialId, "Preserve the CURRENT balance under an approved item mapping, not historical grant quantity."));
        report.requiredMappings.Add(Issue("mapping.slot-stage", contract.slotId, "Preserve the source hand stage separately; no tier upgrade or stage duplication."));
        foreach (var item in snapshot.equipment)
        {
            if (item == null) throw new ArgumentException("Missing validated v1 item.");
            result.equipment.Add(DeliveryGrowthV2Catalog.Copy(item));
            report.requiredMappings.Add(Issue("mapping.equipment-tier", item.instanceId, "v1 has no equipment tier; do not assign tier 1 by default."));
            report.requiredMappings.Add(Issue("mapping.equipment-rarity", item.instanceId, "v1 has no rarity; do not assign common by default."));
            report.requiredMappings.Add(Issue("mapping.presentation", item.definitionId, "Preserve the definition ID; resolve any new tool/display mapping separately."));
            report.requiredMappings.Add(Issue("mapping.recipe", item.recipeId, "Preserve recipe ID/version; no automatic new-cost or stage conversion."));
        }
        foreach (var run in snapshot.runs)
        {
            if (run == null || !Enum.IsDefined(typeof(DeliveryGrowthV1ObservedRunState), run.state) || run.finalReceipts == null || run.finalReceipts.Count > 1)
                throw new ArgumentException("Invalid validated v1 run projection.");
            if (run.state == (int)DeliveryGrowthV1ObservedRunState.Exploring || run.state == (int)DeliveryGrowthV1ObservedRunState.Eligible)
            {
                result.unresolvedRuns.Add(new DeliveryGrowthV1RunReference { runId = run.runId, activityId = run.activityId, contractHash = run.contractHash,
                    state = (DeliveryGrowthV1ObservedRunState)run.state, createdRevision = run.createdRevision, eligibleRevision = run.eligibleRevision });
                report.blockers.Add(Issue("run.unresolved", run.runId, "Resolve in the original v1 flow; preflight never abandons or confirms it."));
            }
            if (run.state == (int)DeliveryGrowthV1ObservedRunState.Exploring || run.state == (int)DeliveryGrowthV1ObservedRunState.Eligible) continue;
            if (run.finalReceipts.Count != 1 || run.finalReceipts[0] == null) throw new ArgumentException("Missing validated v1 terminal receipt.");
            var receipt = run.finalReceipts[0];
            result.runReceipts.Add(new DeliveryGrowthV1ReceiptReference { runId = receipt.runId, activityId = receipt.activityId,
                completionId = receipt.completionId, contractHash = receipt.contractHash, committedRevision = receipt.committedRevision, firstGrant = receipt.firstGrant,
                outcome = (DeliveryGrowthV1ObservedRunState)receipt.outcome, historicalMaterialAfter = receipt.materialAfter });
            if (run.state != (int)DeliveryGrowthV1ObservedRunState.Completed) continue;
            report.requiredMappings.Add(Issue("mapping.completion-stage", run.runId, "No approved chapter/stage mapping; do not create a new completion or tier entitlement."));
            if (receipt.firstGrant && run.runId == snapshot.firstGrantRunId)
            {
                result.firstGrantReceiptRunId = receipt.runId; result.firstGrantReceiptContractHash = receipt.contractHash;
                result.historicalFirstGrantMaterialAfter = receipt.materialAfter;
            }
        }
        foreach (var approval in snapshot.equipmentChanges) { if (approval == null) throw new ArgumentException("Missing approval."); approval.kind = "equipment"; result.approvals.Add(approval); }
        foreach (var approval in snapshot.maintenanceTransactions) { if (approval == null) throw new ArgumentException("Missing approval."); approval.kind = "maintenance"; result.approvals.Add(approval); }
        result.approvals.Sort((a, b) => a.committedRevision.CompareTo(b.committedRevision));
        return result;
    }
}
