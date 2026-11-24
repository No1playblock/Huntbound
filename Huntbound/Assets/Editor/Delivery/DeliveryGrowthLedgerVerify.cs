using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Independent model + real file-store verification. Never accesses the user's live profile.
public static class DeliveryGrowthLedgerVerify
{
    private static int checks;
    private static readonly List<string> sections = new();
    private const string Profile = "b7ef416c-f6ac-4689-a32a-17b7ef060062";
    private const string OtherProfile = "2126a146-d5a3-4e03-8771-2318fa830062";

    private static string fixtureContract;
    private static DeliveryGrowthSettings Settings() => DeliveryGrowthSettings.Parse(fixtureContract);

    private sealed class MemoryStore : IDeliveryProgressStore
    {
        public string Raw;
        public int Writes;
        public bool FailBefore, FailAfter, FailReadback;
        public Action OnExchange;
        private bool readbackPending;
        public string Read()
        {
            if (readbackPending) { readbackPending = false; throw new IOException("Injected readback failure."); }
            return Raw;
        }
        public void CompareExchange(string expected, string replacement)
        {
            var action = OnExchange; OnExchange = null; action?.Invoke();
            if (FailBefore) { FailBefore = false; throw new IOException("Injected before-write failure."); }
            if (Raw != expected) throw new IOException("Injected stale CAS.");
            Raw = replacement; Writes++;
            if (FailAfter) { FailAfter = false; throw new IOException("Injected after-write failure."); }
            if (FailReadback) { FailReadback = false; readbackPending = true; }
        }
    }

    private static DeliveryGrowthLedger Ledger(MemoryStore store, DeliveryGrowthSettings settings = null, string profile = Profile)
        => new(store, settings ?? Settings(), profile);
    private static DeliveryGrowthToken Begin(DeliveryGrowthLedger ledger)
        => ledger.BeginRun(Guid.NewGuid(), Settings().activityId);
    private static DeliveryGrowthReceipt Grant(DeliveryGrowthLedger ledger)
    {
        var token = Begin(ledger); ledger.MarkEligible(token); return ledger.ConfirmDelivery(token);
    }
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException("GROWTH VERIFY FAILED: " + description);
        checks++;
    }
    private static void Reject(Action action, string description)
    {
        bool rejected = false;
        try { action(); }
        catch (ArgumentException) { rejected = true; }
        catch (InvalidOperationException) { rejected = true; }
        catch (IOException) { rejected = true; }
        Check(rejected, description);
    }

    public static string RunAll(string initialContractJson)
    {
        checks = 0; sections.Clear(); fixtureContract = initialContractJson;
        var initial = Settings();
        Check(initial.activityId == "bakery-first-delivery" && initial.completionId == "REM_TUTORIAL_FIRST_DELIVERY" &&
            initial.equipmentId == "REM_POSTMARK_STANDARD" && initial.materialId == "REM_MAINTENANCE_PART" && initial.slotId == "REM_HAND" &&
            initial.recipeId == "REM_HAND_FIRST_MAINTENANCE" && initial.firstMaterialQuantity == 4 && initial.firstMaintenanceCost == 3,
            "initial integration asset identities and payout4/cost3");
        VerifyPayout(); VerifyEligibility(); VerifyRecoveryAndRaces(); VerifyEquipment(); VerifyValidation(); VerifyFiles();
        return $"DELIVERY GROWTH LEDGER {checks} PASS\n" + string.Join("\n", sections);
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Delivery/Verify Growth Ledger (isolated)")]
    public static void Run() => Debug.Log(RunAll(File.ReadAllText(Path.Combine(Application.dataPath, "Resources/Delivery/Growth/InitialContract.json"))));
#endif

    private static void VerifyPayout()
    {
        var store = new MemoryStore(); var ledger = Ledger(store);
        var empty = ledger.Snapshot;
        Check(empty.materialBalance == 0 && empty.handMaintenanceLevel == 0 && empty.equipment.Count == 0 &&
            empty.firstGrantRunId == "" && empty.equippedHandInstanceId == "" && empty.maintenanceTransactions.Count == 0, "empty defaults");
        Check(store.Raw == null && store.Writes == 0, "read-only absent profile");
        Reject(() => ledger.EquipmentReceipt(Guid.Empty), "empty approval lookup");
        var token = Begin(ledger); string begun = store.Raw;
        var again = ledger.BeginRun(Guid.Parse(token.RunId), Settings().activityId);
        Check(again.RunId == token.RunId && store.Raw == begun && ledger.Receipt(token) == null, "idempotent registration");
        ledger.MarkEligible(token); string eligible = store.Raw;
        ledger.MarkEligible(token); Check(store.Raw == eligible && ledger.Receipt(token) == null, "eligibility not payout, idempotent");
        var receipt = ledger.ConfirmDelivery(token); var snapshot = ledger.Snapshot;
        Check(receipt.firstGrant && receipt.materialBefore == 0 && receipt.materialDelta == 4 && receipt.materialAfter == 4 && receipt.equipmentQuantity == 1,
            "initial 4-part payout");
        Check(receipt.completionId == Settings().completionId && snapshot.firstGrantRunId == token.RunId && snapshot.equipment.Count == 1,
            "completion plus single ownership committed");
        Check(snapshot.equipment[0].instanceId == receipt.instanceId && snapshot.equipment[0].recipeId == Settings().recipeId &&
            snapshot.equipment[0].recipeVersion == 1 && snapshot.equippedHandInstanceId == "" && snapshot.handMaintenanceLevel == 0,
            "recipe binding, no autoequip/upgrade");
        string committed = store.Raw;
        Check(ledger.ConfirmDelivery(token).committedRevision == receipt.committedRevision && store.Raw == committed, "same-run settlement read-only");
        receipt.materialAfter = 999; snapshot.equipment.Clear();
        Check(ledger.Receipt(token).materialAfter == 4 && ledger.Snapshot.equipment.Count == 1, "returned objects cannot mutate storage");
        var repeat = Grant(ledger);
        Check(!repeat.firstGrant && repeat.equipmentQuantity == 0 && repeat.materialDelta == 0 && repeat.materialBefore == 4 && repeat.materialAfter == 4,
            "new-run repeated completion zero payout");
        Check(ledger.Snapshot.equipment.Count == 1 && ledger.Snapshot.materialBalance == 4, "repeat preserves inventory");
        var changed = Settings(); changed.firstMaterialQuantity = 7;
        var configured = Ledger(new MemoryStore(), changed); var configuredGrant = Grant(configured);
        Check(configuredGrant.materialDelta == 7 && configured.Snapshot.materialBalance == 7, "payout comes from injected catalog, not cost3 or hardcoded4");
        sections.Add("Payout/defaults: first and repeated completion, frozen recipe, independent configurable quantity.");
    }

    private static void VerifyEligibility()
    {
        var store = new MemoryStore(); var ledger = Ledger(store);
        Reject(() => ledger.BeginRun(Guid.Empty, Settings().activityId), "empty run");
        Reject(() => ledger.BeginRun(Guid.NewGuid(), "warehouse-main"), "foreign activity");
        Reject(() => ledger.BeginRun(Guid.NewGuid(), Settings().activityId, DeliveryGrowthEntryKind.Verification), "verification unbound");
        Reject(() => ledger.BeginRun(Guid.NewGuid(), Settings().activityId, (DeliveryGrowthEntryKind)99), "unknown entry kind");
        Check(store.Writes == 0, "invalid contexts no writes");
        var exploring = Begin(ledger);
        Reject(() => ledger.ConfirmDelivery(exploring), "no reward before actual final eligibility");
        Reject(() => ledger.MarkEligible(new DeliveryGrowthToken(OtherProfile, exploring.RunId, exploring.ContractHash)), "foreign token");
        Reject(() => ledger.Receipt(new DeliveryGrowthToken(Profile, exploring.RunId, "wrong")), "changed contract token");
        Reject(() => ledger.Receipt(new DeliveryGrowthToken(Profile, Guid.NewGuid().ToString("D"), exploring.ContractHash)), "unknown token");
        var failed = ledger.EndRun(exploring, DeliveryGrowthRunState.Failed);
        Check(failed.materialDelta == 0 && ledger.Snapshot.materialBalance == 0 && ledger.Snapshot.equipment.Count == 0, "failure zero payout");
        Check(ledger.EndRun(exploring, DeliveryGrowthRunState.Failed).committedRevision == failed.committedRevision, "same failure idempotent");
        Reject(() => ledger.MarkEligible(exploring), "cannot resurrect failed run");
        Reject(() => ledger.ConfirmDelivery(exploring), "cannot complete failed run");
        Reject(() => ledger.EndRun(exploring, DeliveryGrowthRunState.Abandoned), "terminal outcome immutable");
        var abandoned = Begin(ledger); ledger.EndRun(abandoned, DeliveryGrowthRunState.Abandoned);
        Check(ledger.Snapshot.firstGrantRunId == "" && ledger.Snapshot.materialBalance == 0, "abandon no first entitlement consumption");
        var eligible = Begin(ledger); ledger.MarkEligible(eligible);
        Reject(() => ledger.EndRun(eligible, DeliveryGrowthRunState.Abandoned), "eligible confirmation cannot be bypassed");
        Reject(() => ledger.EndRun(eligible, DeliveryGrowthRunState.Completed), "explicit completion API required");
        Check(ledger.ConfirmDelivery(eligible).firstGrant, "failure/abandon leave first grant available");
        sections.Add("Eligibility: foreign/invalid/Verification rejection, Failed/Abandoned zero, immutable terminal outcomes.");
    }

    private static void VerifyRecoveryAndRaces()
    {
        foreach (int mode in new[] { 0, 1, 2 })
        {
            var store = new MemoryStore(); var ledger = Ledger(store); var token = Begin(ledger); ledger.MarkEligible(token);
            int before = store.Writes;
            store.FailBefore = mode == 0; store.FailAfter = mode == 1; store.FailReadback = mode == 2;
            Reject(() => ledger.ConfirmDelivery(token), "injected settlement outcome " + mode);
            var reopened = Ledger(store);
            Check(reopened.Snapshot.runs[0].state == (mode == 0 ? DeliveryGrowthRunState.Eligible : DeliveryGrowthRunState.Completed), "reload actual outcome " + mode);
            var settled = reopened.ConfirmDelivery(token);
            Check(settled.firstGrant && reopened.Snapshot.materialBalance == 4 && reopened.Snapshot.equipment.Count == 1 && store.Writes == before + 1,
                "same token recovery pays once " + mode);
        }
        var registerStore = new MemoryStore { FailAfter = true }; var registerLedger = Ledger(registerStore); var runId = Guid.NewGuid();
        Reject(() => registerLedger.BeginRun(runId, Settings().activityId), "registration response failure");
        var resumed = Ledger(registerStore).BeginRun(runId, Settings().activityId);
        Check(registerStore.Writes == 1 && resumed.RunId == runId.ToString("D"), "registration resume not new run");
        registerStore.FailAfter = true;
        Reject(() => registerLedger.MarkEligible(resumed), "eligibility response failure");
        Ledger(registerStore).MarkEligible(resumed);
        Check(registerStore.Writes == 2 && registerLedger.Snapshot.materialBalance == 0, "eligible response recovery no payout");

        var raceStore = new MemoryStore(); var first = Ledger(raceStore); var second = Ledger(raceStore);
        var a = Begin(first); var b = Begin(second); first.MarkEligible(a); second.MarkEligible(b);
        raceStore.OnExchange = () => second.ConfirmDelivery(b);
        Reject(() => first.ConfirmDelivery(a), "interleaved competing run CAS conflict");
        var repeat = first.ConfirmDelivery(a); var snapshot = first.Snapshot;
        Check(!repeat.firstGrant && snapshot.firstGrantRunId == b.RunId && snapshot.equipment.Count == 1 && snapshot.materialBalance == 4,
            "different-run race one first award");
        Check(snapshot.runs.Find(run => run.runId == b.RunId).Receipt.firstGrant, "winning run retains first receipt");
        sections.Add("Recovery/race: before-write, after-commit, readback errors, registration/eligibility recovery, interleaved CAS writers.");
    }

    private static void VerifyEquipment()
    {
        var store = new MemoryStore(); var ledger = Ledger(store);
        Reject(() => ledger.EquipHand(Guid.NewGuid(), Guid.NewGuid().ToString("D"), 0), "unowned equip");
        var grant = Grant(ledger); long revision = ledger.Snapshot.revision;
        Reject(() => ledger.EquipHand(Guid.Empty, grant.instanceId, revision), "empty equip request");
        Reject(() => ledger.EquipHand(Guid.NewGuid(), "", revision), "empty equip instance");
        Reject(() => ledger.EquipHand(Guid.NewGuid(), grant.instanceId, revision - 1), "stale equip approval");
        Reject(() => ledger.EquipHand(Guid.NewGuid(), grant.instanceId, -1), "negative revision");
        var id = Guid.NewGuid(); var equipped = ledger.EquipHand(id, grant.instanceId, revision);
        Check(ledger.Snapshot.equippedHandInstanceId == grant.instanceId && ledger.Snapshot.materialBalance == 4 && ledger.Snapshot.handMaintenanceLevel == 0,
            "explicit equip without consumption/maintenance");
        string raw = store.Raw;
        Check(ledger.EquipHand(id, grant.instanceId, revision).committedRevision == equipped.committedRevision && store.Raw == raw, "same approval idempotent");
        Reject(() => ledger.UnequipHand(id, revision), "approval identity cannot change action");
        Reject(() => ledger.EquipHand(id, grant.instanceId, revision + 1), "approval identity cannot change expected revision");
        Reject(() => ledger.EquipHand(Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision), "already equipped no extra receipt");
        var unequipId = Guid.NewGuid(); long equipRevision = ledger.Snapshot.revision;
        ledger.UnequipHand(unequipId, equipRevision);
        Check(ledger.Snapshot.equippedHandInstanceId == "" && ledger.Snapshot.materialBalance == 4, "explicit unequip preserves inventory");
        ledger.EquipHand(id, grant.instanceId, revision);
        Check(ledger.Snapshot.equippedHandInstanceId == "", "old equip receipt never reapplies over later unequip");
        Check(ledger.EquipmentReceipt(id).instanceId == grant.instanceId && ledger.EquipmentReceipt(Guid.NewGuid()) == null, "read-only receipt lookup");
        Reject(() => ledger.UnequipHand(Guid.NewGuid(), ledger.Snapshot.revision), "already empty no extra receipt");
        store.FailAfter = true; var retryId = Guid.NewGuid(); long expected = ledger.Snapshot.revision;
        Reject(() => ledger.EquipHand(retryId, grant.instanceId, expected), "equip response failure");
        var reloaded = Ledger(store); reloaded.EquipHand(retryId, grant.instanceId, expected);
        Check(reloaded.Snapshot.equipmentChanges.Count == 3 && reloaded.Snapshot.equippedHandInstanceId == grant.instanceId, "equip error recovers same receipt");
        sections.Add("Equipment: owned-instance explicit approval, revision/identity checks, no autoequip, old receipts do not replay.");
    }

    private static void VerifyValidation()
    {
        var invalid = Settings(); invalid.firstMaintenanceCost = 5;
        Reject(() => Ledger(new MemoryStore(), invalid), "cost exceeds first grant");
        invalid = Settings(); invalid.firstMaterialQuantity = 0;
        Reject(() => Ledger(new MemoryStore(), invalid), "missing payout");
        invalid = Settings(); invalid.maximumHandLevel = 2;
        Reject(() => Ledger(new MemoryStore(), invalid), "single hand stage only");
        Reject(() => Ledger(new MemoryStore(), profile: "../escape"), "unsafe profile path");
        var source = new MemoryStore(); Grant(Ledger(source)); string valid = source.Raw;
        Reject(() => Ledger(new MemoryStore { Raw = valid }, profile: OtherProfile), "foreign profile payload");
        var changed = Settings(); changed.rewardVersion++;
        Reject(() => Ledger(new MemoryStore { Raw = valid }, changed), "changed contract fails closed");
        foreach (Action<DeliveryGrowthSnapshot> corrupt in new Action<DeliveryGrowthSnapshot>[]
        {
            s => s.schemaVersion = 99,
            s => s.materialBalance++,
            s => s.firstGrantRunId = "",
            s => s.equipment.Clear(),
            s => s.equipment.Add(s.equipment[0]),
            s => s.equipment[0].recipeVersion++,
            s => s.equippedHandInstanceId = s.equipment[0].instanceId,
            s => s.handMaintenanceLevel = 1,
            s => s.maintenanceTransactions.Add(new DeliveryGrowthMaintenanceReceipt()),
            s => s.runs[0].finalReceipts[0].materialDelta++,
            s => s.runs[0].finalReceipts[0].firstGrant = false,
            s => s.runs[0].finalReceipts.Add(s.runs[0].Receipt),
            s => s.runs[0].eligibleRevision = s.runs[0].createdRevision,
            s => s.revision++,
            s => s.equipmentChanges.Add(new DeliveryGrowthEquipmentReceipt())
        })
        {
            var snapshot = JsonUtility.FromJson<DeliveryGrowthSnapshot>(valid); corrupt(snapshot);
            var store = new MemoryStore { Raw = JsonUtility.ToJson(snapshot) }; string before = store.Raw;
            Reject(() => Ledger(store), "corrupt ledger rejected");
            Check(store.Raw == before && store.Writes == 0, "corrupt ledger never overwritten");
        }
        sections.Add("Validation: frozen contract, foreign/schema/corrupt history, inventory and revision reconciliation, future maintenance writer guard.");
    }

    private static void VerifyFiles()
    {
        string directory = Path.Combine(Path.GetTempPath(), "CODE-062-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string path = Path.Combine(directory, "growth.json"); var store = new DeliveryProgressStore(path);
            var ledger = new DeliveryGrowthLedger(store, Settings(), Profile);
            Check(!File.Exists(path), "real file read defaults no creation");
            var token = Begin(ledger); ledger.MarkEligible(token); var receipt = ledger.ConfirmDelivery(token);
            ledger.EquipHand(Guid.NewGuid(), receipt.instanceId, ledger.Snapshot.revision);
            byte[] committed = File.ReadAllBytes(path);
            var reloaded = new DeliveryGrowthLedger(new DeliveryProgressStore(path), Settings(), Profile);
            Check(reloaded.Snapshot.equippedHandInstanceId == receipt.instanceId && reloaded.Snapshot.materialBalance == 4, "real envelope/atomic file reload");
            reloaded.ConfirmDelivery(token);
            Check(Convert.ToBase64String(File.ReadAllBytes(path)) == Convert.ToBase64String(committed), "receipt read leaves file bytes unchanged");
            string raw = store.Read();
            Reject(() => store.CompareExchange(null, raw), "real stale CAS");
            Check(store.Read() == raw, "stale CAS preserves committed payload");
            string other = Path.Combine(directory, "other.json");
            var otherLedger = new DeliveryGrowthLedger(new DeliveryProgressStore(other), Settings(), OtherProfile);
            Check(otherLedger.Snapshot.equipment.Count == 0 && !File.Exists(other), "profile isolation/default no file");
            File.WriteAllText(Path.Combine(directory, "legacy.json"), "unchanged legacy fixture");
            var repeat = Begin(reloaded); reloaded.MarkEligible(repeat); reloaded.ConfirmDelivery(repeat);
            Check(File.ReadAllText(Path.Combine(directory, "legacy.json")) == "unchanged legacy fixture", "other file untouched");
            File.WriteAllText(path, "corrupt envelope");
            Reject(() => new DeliveryGrowthLedger(store, Settings(), Profile), "real corrupt file fails closed");
            Check(File.ReadAllText(path) == "corrupt envelope", "real corrupt file not reset");
            File.Delete(path); // Existing .bak must prevent treating lost primary as a new profile.
            Reject(() => new DeliveryGrowthLedger(store, Settings(), Profile), "backup-only file requires explicit recovery");
            Check(!File.Exists(path), "backup not silently restored");
        }
        finally
        {
            // Only flat fixtures in this fresh GUID directory, never any live profile directory.
            string full = Path.GetFullPath(directory);
            string prefix = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "CODE-062-"));
            if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) throw new IOException("Unsafe fixture cleanup path.");
            foreach (string file in Directory.GetFiles(full)) File.Delete(file);
            Directory.Delete(full, false);
        }
        sections.Add("Files: real atomic store, envelope/hash, reopen, stale CAS, isolated paths, corrupt/backup-only protection.");
    }
}
