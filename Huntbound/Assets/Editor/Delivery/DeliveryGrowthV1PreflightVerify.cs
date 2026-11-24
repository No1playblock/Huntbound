using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

// Fixture generation may use v1 writes ONLY under this task. Inspection validates a captured
// payload through a write-denying source; no v2 selection or migration is ever performed.
public static class DeliveryGrowthV1PreflightVerify
{
    private static string root;
    private static DeliveryGrowthSettings settings;
    private static int checks, validations, deniedWrites;
    private sealed class ReadOnlyPayload : IDeliveryProgressStore
    {
        private readonly string raw;
        public ReadOnlyPayload(string raw) { this.raw = raw; }
        public string Read() => raw;
        public void CompareExchange(string expected, string replacement) { deniedWrites++; throw new InvalidOperationException("Preflight validation cannot write."); }
    }
    private sealed class Fixture
    {
        public string label, profile, path, instance;
        public DeliveryProgressStore store;
        public DeliveryGrowthLedger ledger;
        public DeliveryGrowthToken first;
        public Guid equip, maintenance;
    }
    private static void Check(bool result, string description)
    {
        if (!result) throw new InvalidOperationException("CODE088 FAILED: " + description);
        checks++;
    }
    private static string Fingerprint(string path)
    {
        byte[] bytes;
        try { bytes = File.ReadAllBytes(path); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
    }
    private static string Inventory(string directory)
    {
        if (!Directory.Exists(directory)) return "ABSENT";
        var files = new List<string>(Directory.GetFiles(directory)); files.Sort(StringComparer.Ordinal);
        var rows = new List<string>();
        foreach (string file in files) rows.Add(Path.GetFileName(file) + ":" + Fingerprint(file));
        return string.Join("\n", rows);
    }
    private static Fixture New(string label, bool save = true)
    {
        string profile = Guid.NewGuid().ToString("D"), directory = Path.Combine(root, "fixtures", label + "-" + profile);
        var fixture = new Fixture { label = label, profile = profile, path = Path.Combine(directory, "legacy.json") };
        fixture.store = new DeliveryProgressStore(fixture.path);
        if (save)
        {
            Directory.CreateDirectory(directory);
            fixture.ledger = new DeliveryGrowthLedger(fixture.store, settings, profile);
            // Save a valid zero-revision fixture so "unpaid" is distinct from missing storage.
            fixture.store.CompareExchange(null, JsonUtility.ToJson(fixture.ledger.Snapshot));
        }
        return fixture;
    }
    private static void Grant(Fixture fixture, bool equip = false, bool maintain = false)
    {
        fixture.first = fixture.ledger.BeginRun(Guid.NewGuid(), settings.activityId); fixture.ledger.MarkEligible(fixture.first);
        fixture.instance = fixture.ledger.ConfirmDelivery(fixture.first).instanceId;
        if (equip || maintain)
        {
            fixture.equip = Guid.NewGuid(); fixture.ledger.EquipHand(fixture.equip, fixture.instance, fixture.ledger.Snapshot.revision);
        }
        if (maintain)
        {
            fixture.maintenance = Guid.NewGuid();
            fixture.ledger.MaintainHand(fixture.maintenance, fixture.instance, settings.slotId, settings.recipeId, settings.recipeVersion,
                0, fixture.ledger.Snapshot.revision, fixture.ledger.MaintenanceRecipeHash);
        }
    }
    private static void Validate(string raw, string profile)
    {
        validations++;
        var legacy = new DeliveryGrowthLedger(new ReadOnlyPayload(raw), settings, profile);
        _ = legacy.Snapshot; // Full existing validator over the same immutable captured payload.
    }
    private static DeliveryGrowthV1PreflightReport Inspect(Fixture fixture, string expected = null,
        Func<string> read = null, Func<string> fingerprint = null, Action<string, string> validate = null)
    {
        string directory = Path.GetDirectoryName(fixture.path), before = Inventory(directory);
        int attempted = deniedWrites;
        var report = DeliveryGrowthV1Preflight.Inspect(expected ?? fixture.profile, read ?? fixture.store.Read,
            fingerprint ?? (() => Fingerprint(fixture.path)), validate ?? Validate);
        Check(Inventory(directory) == before, fixture.label + " all source file names/bytes unchanged (primary/backup/lock)");
        Check(deniedWrites == attempted, fixture.label + " no write attempted by legacy validator");
        Directory.CreateDirectory(Path.Combine(root, "reports"));
        File.WriteAllText(Path.Combine(root, "reports", fixture.label + ".json"), JsonUtility.ToJson(report));
        return report;
    }
    private static DeliveryGrowthV1Preservation Values(DeliveryGrowthV1PreflightReport report)
    {
        Check(report.status == DeliveryGrowthV1PreflightStatus.Valid && report.preservation.Count == 1 && report.sourceUnchanged,
            "valid report has stable verified values");
        return report.preservation[0];
    }
    private static void NoValues(DeliveryGrowthV1PreflightReport report, DeliveryGrowthV1PreflightStatus expected)
    {
        Check(report.status == expected && report.preservation.Count == 0 && report.requiredMappings.Count == 0, "invalid/missing/foreign/unstable report has no invented wallet or mapping");
    }
    public static string RunAll(string v1ContractJson, string evidenceRoot)
    {
        root = Path.GetFullPath(evidenceRoot);
        if (!root.Replace('\\', '/').Contains("/evidence/CODE-088/")) throw new ArgumentException("Use only this task's isolated fixture root.");
        Directory.CreateDirectory(root); settings = DeliveryGrowthSettings.Parse(v1ContractJson);
        checks = 0; validations = 0; deniedWrites = 0;
        SavedStates(); PendingAndTerminal(); InvalidSources();
        Check(deniedWrites == 0, "all validations used read-only payloads without write calls");
        return "CODE088 V1 PREFLIGHT " + checks + " PASS\nFull v1 read-only validations: " + validations +
            "; source primary/backup/lock byte inventories unchanged; no v2 store/selection/transition.";
    }
    private static void SavedStates()
    {
        var unpaid = New("saved-unpaid"); int count = validations;
        var empty = Values(Inspect(unpaid));
        Check(validations == count + 1 && !empty.firstClaimConsumed && empty.firstClaimKey == settings.completionId && empty.currentMaterialBalance == 0 &&
            empty.equipment.Count == 0 && empty.handMaintenanceLevel == 0 && empty.firstGrantReceiptRunId == "", "saved unpaid is verified unused, not file absence");

        var paid = New("paid-unarmed"); Grant(paid); var report = Inspect(paid); var values = Values(report);
        Check(values.firstClaimConsumed && values.firstClaimKey == settings.completionId && values.firstGrantRunId == paid.first.RunId &&
            values.firstGrantReceiptRunId == paid.first.RunId && values.firstGrantReceiptContractHash == paid.first.ContractHash, "first claim and legacy receipt identity preserved");
        Check(values.currentMaterialBalance == settings.firstMaterialQuantity && values.historicalFirstGrantMaterialAfter == settings.firstMaterialQuantity &&
            values.equippedHandInstanceId == "" && values.handMaintenanceLevel == 0, "paid balance and unarmed state read exactly");
        Check(values.equipment.Count == 1 && values.equipment[0].instanceId == paid.instance && values.equipment[0].definitionId == settings.equipmentId &&
            values.equipment[0].slotId == settings.slotId && values.equipment[0].recipeId == settings.recipeId && values.equipment[0].recipeVersion == settings.recipeVersion,
            "source equipment/slot/recipe IDs not renamed");
        Check(report.requiredMappings.Exists(issue => issue.code == "mapping.equipment-tier") && report.requiredMappings.Exists(issue => issue.code == "mapping.equipment-rarity") &&
            report.requiredMappings.Exists(issue => issue.code == "mapping.completion-stage"), "tier/rarity/new stage are required mappings, not defaults");
        Check(typeof(DeliveryGrowthV1PreservedItem).GetField("tier") == null && typeof(DeliveryGrowthV1PreservedItem).GetField("rarityId") == null,
            "report does not synthesize v2 item fields");

        var equipped = New("equipped"); Grant(equipped, true); var equipValues = Values(Inspect(equipped));
        Check(equipValues.equippedHandInstanceId == equipped.instance && equipValues.approvals.Count == 1 && equipValues.approvals[0].requestId == equipped.equip.ToString("D") &&
            equipValues.approvals[0].kind == "equipment", "equipment approval identity preserved");

        var maintained = New("maintained"); Grant(maintained, true, true); var maintainedValues = Values(Inspect(maintained));
        int remaining = settings.firstMaterialQuantity - settings.firstMaintenanceCost;
        Check(maintainedValues.currentMaterialBalance == remaining && maintainedValues.historicalFirstGrantMaterialAfter == settings.firstMaterialQuantity &&
            maintainedValues.handMaintenanceLevel == 1 && maintainedValues.firstClaimConsumed, "actual post-maintenance balance differs from historical grant; no regeneration");
        var maintenance = maintainedValues.approvals.Find(value => value.kind == "maintenance");
        Check(maintenance != null && maintenance.requestId == maintained.maintenance.ToString("D") && maintenance.recipeId == settings.recipeId &&
            maintenance.recipeHash == maintained.ledger.MaintenanceRecipeHash && maintenance.cost == settings.firstMaintenanceCost &&
            maintenance.materialAfter == remaining && maintenance.expectedLevel == 0 && maintenance.afterLevel == 1, "maintenance receipt reference and before/after preserved");

        var unequip = Guid.NewGuid(); maintained.ledger.UnequipHand(unequip, maintained.ledger.Snapshot.revision);
        maintained.label = "maintained-unequipped"; var afterUnequip = Values(Inspect(maintained));
        Check(afterUnequip.equippedHandInstanceId == "" && afterUnequip.handMaintenanceLevel == 1 && afterUnequip.currentMaterialBalance == remaining &&
            afterUnequip.approvals.Count == 3 && afterUnequip.approvals[2].requestId == unequip.ToString("D"), "unarmed does not erase hand stage; approvals sorted by commit");
    }
    private static void PendingAndTerminal()
    {
        var exploring = New("exploring"); var run = exploring.ledger.BeginRun(Guid.NewGuid(), settings.activityId);
        var exploringReport = Inspect(exploring); var values = Values(exploringReport);
        Check(values.unresolvedRuns.Count == 1 && values.unresolvedRuns[0].runId == run.RunId && values.unresolvedRuns[0].contractHash == run.ContractHash &&
            values.unresolvedRuns[0].state == DeliveryGrowthV1ObservedRunState.Exploring && exploringReport.blockers.Exists(issue => issue.code == "run.unresolved"), "exploring blocks planning, original context preserved");
        Check(exploring.ledger.Snapshot.runs[0].state == DeliveryGrowthRunState.Exploring && exploring.ledger.Receipt(run) == null, "inspection never abandons exploring");

        var eligible = New("eligible"); var pending = eligible.ledger.BeginRun(Guid.NewGuid(), settings.activityId); eligible.ledger.MarkEligible(pending);
        var pendingValues = Values(Inspect(eligible));
        Check(!pendingValues.firstClaimConsumed && pendingValues.currentMaterialBalance == 0 && pendingValues.unresolvedRuns.Count == 1 &&
            pendingValues.unresolvedRuns[0].state == DeliveryGrowthV1ObservedRunState.Eligible && eligible.ledger.Receipt(pending) == null,
            "eligible is not a payout; preflight never confirms it");

        var paidPending = New("maintained-pending-repeat"); Grant(paidPending, true, true);
        var next = paidPending.ledger.BeginRun(Guid.NewGuid(), settings.activityId); paidPending.ledger.MarkEligible(next);
        var paidValues = Values(Inspect(paidPending));
        Check(paidValues.firstGrantRunId == paidPending.first.RunId && paidValues.currentMaterialBalance == settings.firstMaterialQuantity - settings.firstMaintenanceCost &&
            paidValues.handMaintenanceLevel == 1 && paidValues.unresolvedRuns[0].runId == next.RunId && paidValues.runReceipts.Count == 1,
            "pending repeated run does not replace first claim or create a receipt");

        var failed = New("failed"); var failedRun = failed.ledger.BeginRun(Guid.NewGuid(), settings.activityId); failed.ledger.EndRun(failedRun, DeliveryGrowthRunState.Failed);
        var failedValues = Values(Inspect(failed));
        Check(!failedValues.firstClaimConsumed && failedValues.currentMaterialBalance == 0 && failedValues.unresolvedRuns.Count == 0 &&
            failedValues.runReceipts.Count == 1 && failedValues.runReceipts[0].outcome == DeliveryGrowthV1ObservedRunState.Failed, "failed terminal receipt preserved without completion mapping");

        var repeated = New("repeated"); Grant(repeated); var repeat = repeated.ledger.BeginRun(Guid.NewGuid(), settings.activityId);
        repeated.ledger.MarkEligible(repeat); repeated.ledger.ConfirmDelivery(repeat); var repeatedValues = Values(Inspect(repeated));
        Check(repeatedValues.firstGrantRunId == repeated.first.RunId && repeatedValues.runReceipts.Count == 2 && !repeatedValues.runReceipts[1].firstGrant &&
            repeatedValues.currentMaterialBalance == settings.firstMaterialQuantity && repeatedValues.equipment.Count == 1, "repeated receipt/history preserved; no first reward reissue");
    }
    private static void InvalidSources()
    {
        var missing = New("missing", false); NoValues(Inspect(missing), DeliveryGrowthV1PreflightStatus.Missing);
        var corrupt = New("corrupt-envelope"); File.WriteAllText(corrupt.path, "bad envelope");
        var corruptReport = Inspect(corrupt); NoValues(corruptReport, DeliveryGrowthV1PreflightStatus.InvalidOrUnreadable);
        Check(corruptReport.sourceUnchanged, "corrupt bytes fingerprinted, not repaired/reset");

        var badBalance = New("invalid-balance"); Grant(badBalance);
        var invalid = badBalance.ledger.Snapshot; invalid.materialBalance++;
        badBalance.store.CompareExchange(badBalance.store.Read(), JsonUtility.ToJson(invalid));
        NoValues(Inspect(badBalance), DeliveryGrowthV1PreflightStatus.InvalidOrUnreadable);

        var unsupported = New("unsupported-format"); unsupported.store.CompareExchange(unsupported.store.Read(), "{\"schemaVersion\":99,\"profileId\":\"" + unsupported.profile + "\"}");
        int validationCount = validations; NoValues(Inspect(unsupported), DeliveryGrowthV1PreflightStatus.UnsupportedFormat);
        Check(validations == validationCount, "unsupported format never passed as v1 defaults");

        var foreign = New("foreign-profile"); Grant(foreign); validationCount = validations;
        NoValues(Inspect(foreign, Guid.NewGuid().ToString("D")), DeliveryGrowthV1PreflightStatus.ForeignProfile);
        Check(validations == validationCount, "foreign source not relabelled as expected profile");

        var readFailure = New("read-io-error");
        NoValues(Inspect(readFailure, read: () => throw new IOException("Injected source read error")), DeliveryGrowthV1PreflightStatus.InvalidOrUnreadable);

        var backupOnly = New("backup-only"); Grant(backupOnly); File.Delete(backupOnly.path);
        NoValues(Inspect(backupOnly), DeliveryGrowthV1PreflightStatus.InvalidOrUnreadable);
        Check(!File.Exists(backupOnly.path), "backup not promoted into missing primary");

        var incompatible = New("incompatible-recipe"); Grant(incompatible, true, true);
        var wrong = DeliveryGrowthSettings.Parse(JsonUtility.ToJson(settings)); wrong.firstMaintenanceHpBonus++;
        NoValues(Inspect(incompatible, validate: (raw, profile) => { var ledger = new DeliveryGrowthLedger(new ReadOnlyPayload(raw), wrong, profile); _ = ledger.Snapshot; }),
            DeliveryGrowthV1PreflightStatus.InvalidOrUnreadable);

        var fingerprint = New("fingerprint-mismatch-injected"); Grant(fingerprint, true, true); int calls = 0;
        string actual = Fingerprint(fingerprint.path), changed = actual == new string('a', 64) ? new string('b', 64) : new string('a', 64);
        NoValues(Inspect(fingerprint, fingerprint: () => ++calls == 1 ? actual : changed), DeliveryGrowthV1PreflightStatus.SourceChanged);
        Check(Fingerprint(fingerprint.path) == actual, "fingerprint mismatch is injected, actual source unchanged");

        bool touched = false, rejected = false;
        try { DeliveryGrowthV1Preflight.Inspect("not-a-profile", () => { touched = true; return null; }, () => { touched = true; return null; }, Validate); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected && !touched, "invalid caller identity rejected before source access");
    }

#if UNITY_EDITOR
    public static void RunBatch()
    {
        if (!Application.dataPath.Replace('\\', '/').Contains("/evidence/CODE-088/Huntbound/Assets")) throw new InvalidOperationException("CODE088 requires isolated verification project.");
        string task = Directory.GetParent(Application.dataPath).Parent.FullName;
        string report = RunAll(File.ReadAllText(Path.Combine(Application.dataPath, "LegacyContract.json")), Path.Combine(task, "unity-inspection"));
        File.WriteAllText(Path.Combine(task, "unity-result.txt"), report); Debug.Log(report);
    }
#endif
}
