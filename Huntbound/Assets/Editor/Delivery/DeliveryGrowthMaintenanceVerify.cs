using System;
using System.IO;
using UnityEngine;

// Isolated model/file tests only. Never binds a live profile or runs the shared Editor.
public static class DeliveryGrowthMaintenanceVerify
{
    private const string Profile = "4360d447-772a-4fc9-a7ce-de89a8100064";
    private static int checks;
    private static string contract;
    private static string legacySnapshot;
    private static DeliveryGrowthSettings Settings() => DeliveryGrowthSettings.Parse(contract);
    private sealed class Store : IDeliveryProgressStore
    {
        public string Raw;
        public bool Before, After, Readback;
        private bool pending;
        public Action Race;
        public string Read() { if (pending) { pending = false; throw new IOException("readback"); } return Raw; }
        public void CompareExchange(string expected, string replacement)
        {
            var race = Race; Race = null; race?.Invoke();
            if (Before) { Before = false; throw new IOException("before"); }
            if (expected != Raw) throw new IOException("CAS conflict");
            Raw = replacement;
            if (After) { After = false; throw new IOException("after"); }
            if (Readback) { Readback = false; pending = true; }
        }
    }
    private static DeliveryGrowthLedger Ledger(IDeliveryProgressStore store, DeliveryGrowthSettings settings = null)
        => new(store, settings ?? Settings(), Profile);
    private static DeliveryGrowthReceipt Grant(DeliveryGrowthLedger ledger)
    {
        var token = ledger.BeginRun(Guid.NewGuid(), Settings().activityId);
        ledger.MarkEligible(token); return ledger.ConfirmDelivery(token);
    }
    private static DeliveryGrowthMaintenanceReceipt Maintain(DeliveryGrowthLedger ledger, Guid id, string item, long revision)
    {
        var s = Settings(); return ledger.MaintainHand(id, item, s.slotId, s.recipeId, s.recipeVersion, 0, revision, ledger.MaintenanceRecipeHash);
    }
    private static void Check(bool ok, string name)
    { if (!ok) throw new InvalidOperationException("MAINTENANCE FAILED: " + name); checks++; }
    private static void Reject(Action action, string name)
    {
        bool rejected = false;
        try { action(); } catch (ArgumentException) { rejected = true; }
        catch (InvalidOperationException) { rejected = true; } catch (IOException) { rejected = true; }
        Check(rejected, name);
    }
    public static string RunAll(string json, string code062Snapshot = null)
    {
        checks = 0; contract = json; legacySnapshot = code062Snapshot;
        VerifyTransaction(); VerifyErrors(); VerifyRace(); VerifyValidation(); VerifyCompatibilityAndFile();
        return $"DELIVERY GROWTH MAINTENANCE {checks} PASS";
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Delivery/Verify Growth Maintenance (isolated)")]
    public static void Run() => Debug.Log(RunAll(File.ReadAllText(Path.Combine(Application.dataPath, "Resources/Delivery/Growth/InitialContract.json"))));
#endif
    private static void VerifyTransaction()
    {
        var store = new Store(); var ledger = Ledger(store); var s = Settings();
        Reject(() => ledger.MaintenanceReceipt(Guid.Empty), "empty lookup");
        Reject(() => Maintain(ledger, Guid.NewGuid(), "", 0), "unowned empty");
        Check(store.Raw == null, "reject does not create file");
        var grant = Grant(ledger); long beforeEquip = ledger.Snapshot.revision;
        Reject(() => Maintain(ledger, Guid.NewGuid(), grant.instanceId, beforeEquip), "owned but unequipped");
        var equipId = Guid.NewGuid(); ledger.EquipHand(equipId, grant.instanceId, beforeEquip);
        long revision = ledger.Snapshot.revision; string untouched = store.Raw;
        Reject(() => Maintain(ledger, Guid.Empty, grant.instanceId, revision), "empty approval");
        Reject(() => Maintain(ledger, equipId, grant.instanceId, revision), "equipment approval cannot be maintenance");
        Reject(() => Maintain(ledger, Guid.NewGuid(), grant.instanceId, revision - 1), "stale revision");
        Reject(() => ledger.MaintainHand(Guid.NewGuid(), grant.instanceId, s.slotId, s.recipeId, s.recipeVersion + 1, 0, revision, ledger.MaintenanceRecipeHash), "wrong recipe version");
        Reject(() => ledger.MaintainHand(Guid.NewGuid(), grant.instanceId, "other", s.recipeId, s.recipeVersion, 0, revision, ledger.MaintenanceRecipeHash), "wrong slot");
        Reject(() => ledger.MaintainHand(Guid.NewGuid(), grant.instanceId, s.slotId, s.recipeId, s.recipeVersion, 0, revision, "stale-preview"), "changed recipe content needs reapproval");
        Reject(() => Maintain(ledger, Guid.NewGuid(), Guid.NewGuid().ToString("D"), revision), "foreign instance");
        Check(store.Raw == untouched, "invalid approvals preserve bytes");
        var id = Guid.NewGuid(); var receipt = Maintain(ledger, id, grant.instanceId, revision);
        Check(receipt.materialBefore == 4 && receipt.cost == 3 && receipt.materialAfter == 1 && receipt.hpBonus == 3 &&
            receipt.beforeLevel == 0 && receipt.afterLevel == 1, "4 to1 level0 to1 configured effect");
        Check(ledger.Snapshot.materialBalance == 1 && ledger.Snapshot.handMaintenanceLevel == 1 &&
            ledger.Snapshot.maintenanceTransactions.Count == 1 && ledger.Snapshot.equippedHandInstanceId == grant.instanceId, "atomic snapshot");
        string committed = store.Raw;
        Maintain(ledger, id, grant.instanceId, revision);
        Check(store.Raw == committed, "same request read only");
        Reject(() => Maintain(ledger, Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision), "different approval cannot spend again");
        Reject(() => Maintain(ledger, id, grant.instanceId, revision + 1), "request identity revision fixed");
        Reject(() => ledger.MaintainHand(id, grant.instanceId, s.slotId, "wrong", s.recipeVersion, 0, revision, ledger.MaintenanceRecipeHash), "request identity recipe fixed");
        Reject(() => ledger.UnequipHand(id, ledger.Snapshot.revision), "maintenance approval cannot become equipment");
        receipt.materialAfter = 99; ledger.MaintenanceReceipt(id).hpBonus = 99;
        Check(ledger.MaintenanceReceipt(id).materialAfter == 1 && ledger.MaintenanceReceipt(id).hpBonus == 3, "defensive receipt copies");
        ledger.UnequipHand(Guid.NewGuid(), ledger.Snapshot.revision);
        Maintain(ledger, id, grant.instanceId, revision);
        Check(ledger.Snapshot.equippedHandInstanceId == "" && ledger.Snapshot.handMaintenanceLevel == 1, "old maintenance never reequips");
        ledger.EquipHand(Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision);
        Check(ledger.Snapshot.materialBalance == 1 && ledger.Snapshot.handMaintenanceLevel == 1, "equip preserves slot level without cost");
        var repeat = Grant(ledger);
        Check(!repeat.firstGrant && repeat.materialBefore == 1 && repeat.materialAfter == 1 && ledger.Snapshot.materialBalance == 1, "repeat settlement reconciles spent material");
        var priorToken = new DeliveryGrowthToken(Profile, grant.runId, grant.contractHash);
        Check(ledger.ConfirmDelivery(priorToken).materialAfter == 4 && ledger.Snapshot.materialBalance == 1, "historical payout not latest balance");
    }
    private static void VerifyErrors()
    {
        foreach (int mode in new[] { 0, 1, 2 })
        {
            var store = new Store(); var ledger = Ledger(store); var grant = Grant(ledger);
            ledger.EquipHand(Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision);
            long revision = ledger.Snapshot.revision; var id = Guid.NewGuid();
            store.Before = mode == 0; store.After = mode == 1; store.Readback = mode == 2;
            Reject(() => Maintain(ledger, id, grant.instanceId, revision), "injected outcome error " + mode);
            var reloaded = Ledger(store);
            Check((reloaded.MaintenanceReceipt(id) == null) == (mode == 0), "read before retry " + mode);
            Maintain(reloaded, id, grant.instanceId, revision);
            Check(reloaded.Snapshot.materialBalance == 1 && reloaded.Snapshot.handMaintenanceLevel == 1 && reloaded.Snapshot.maintenanceTransactions.Count == 1,
                "same approval recovery once " + mode);
        }
    }
    private static void VerifyRace()
    {
        var store = new Store(); var ledger = Ledger(store); var grant = Grant(ledger);
        ledger.EquipHand(Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision);
        long revision = ledger.Snapshot.revision; var winner = Guid.NewGuid(); var loser = Guid.NewGuid();
        store.Race = () => Maintain(Ledger(store), winner, grant.instanceId, revision);
        Reject(() => Maintain(ledger, loser, grant.instanceId, revision), "two consumers CAS race");
        Check(ledger.MaintenanceReceipt(winner) != null && ledger.MaintenanceReceipt(loser) == null && ledger.Snapshot.materialBalance == 1, "only winner charged");
        Reject(() => Maintain(ledger, loser, grant.instanceId, revision), "loser not silently reapproved");
    }
    private static void VerifyValidation()
    {
        var store = new Store(); var ledger = Ledger(store); var grant = Grant(ledger);
        ledger.EquipHand(Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision);
        var id = Guid.NewGuid(); Maintain(ledger, id, grant.instanceId, ledger.Snapshot.revision); string valid = store.Raw;
        foreach (Action<DeliveryGrowthSnapshot> corrupt in new Action<DeliveryGrowthSnapshot>[] {
            x => x.materialBalance = 2, x => x.handMaintenanceLevel = 0, x => x.maintenanceTransactions.Clear(),
            x => x.maintenanceTransactions[0] = null, x => x.maintenanceTransactions.Add(x.maintenanceTransactions[0]),
            x => x.maintenanceTransactions[0].cost++, x => x.maintenanceTransactions[0].hpBonus++, x => x.maintenanceTransactions[0].recipeHash = "changed",
            x => x.maintenanceTransactions[0].recipeVersion++, x => x.maintenanceTransactions[0].materialBefore++,
            x => x.maintenanceTransactions[0].expectedLevel++, x => x.maintenanceTransactions[0].afterLevel++,
            x => x.maintenanceTransactions[0].instanceId = "other", x => x.maintenanceTransactions[0].profileId = "other",
            x => x.maintenanceTransactions[0].requestId = x.equipmentChanges[0].requestId,
            x => x.maintenanceTransactions[0].committedRevision = x.equipmentChanges[0].committedRevision,
            x => x.maintenanceTransactions[0].expectedRevision++, x => x.revision++ })
        {
            var copy = JsonUtility.FromJson<DeliveryGrowthSnapshot>(valid); corrupt(copy);
            var broken = new Store { Raw = JsonUtility.ToJson(copy) }; string before = broken.Raw;
            Reject(() => Ledger(broken), "corrupt maintenance history"); Check(broken.Raw == before, "no corruption reset");
        }
        var changed = Settings(); changed.firstMaintenanceHpBonus++;
        Reject(() => Ledger(new Store { Raw = valid }, changed), "committed recipe effect cannot drift");
        var adjustable = Settings(); adjustable.firstMaterialQuantity = 7; adjustable.firstMaintenanceCost = 5; adjustable.firstMaintenanceHpBonus = 8;
        var adjustableStore = new Store(); var adjustableLedger = Ledger(adjustableStore, adjustable); var configurableGrant = Grant(adjustableLedger);
        adjustableLedger.EquipHand(Guid.NewGuid(), configurableGrant.instanceId, adjustableLedger.Snapshot.revision);
        var configuredReceipt = Maintain(adjustableLedger, Guid.NewGuid(), configurableGrant.instanceId, adjustableLedger.Snapshot.revision);
        Check(configuredReceipt.materialBefore == 7 && configuredReceipt.cost == 5 && configuredReceipt.materialAfter == 2 && configuredReceipt.hpBonus == 8,
            "payout cost and effect actually follow catalog");
        // No legitimate pre-maintenance spending exists in this one-recipe ledger. A balance2
        // on the base recipe is corrupt history, not an invented valid inventory fixture.
        var insufficient = JsonUtility.FromJson<DeliveryGrowthSnapshot>(valid); insufficient.materialBalance = 2;
        Reject(() => Ledger(new Store { Raw = JsonUtility.ToJson(insufficient) }), "insufficient forged balance fails closed");
        var zero = Settings(); zero.firstMaintenanceHpBonus = 0;
        var zeroStore = new Store(); var zeroLedger = Ledger(zeroStore, zero); var zeroGrant = Grant(zeroLedger);
        zeroLedger.EquipHand(Guid.NewGuid(), zeroGrant.instanceId, zeroLedger.Snapshot.revision);
        Reject(() => Maintain(zeroLedger, Guid.NewGuid(), zeroGrant.instanceId, zeroLedger.Snapshot.revision), "missing effect recipe cannot spend");
    }
    private static void VerifyCompatibilityAndFile()
    {
        var s = Settings(); var store = new Store(); var ledger = Ledger(store); var grant = Grant(ledger);
        var legacy = Settings(); legacy.firstMaintenanceHpBonus = 0;
        Check(s.PayoutContractJson() == legacy.PayoutContractJson(), "maintenance effect excluded from old payout hash");
        string oldJsonShape = JsonUtility.ToJson(s).Replace(",\"firstMaintenanceHpBonus\":" + s.firstMaintenanceHpBonus, "");
        Check(s.PayoutContractJson() == oldJsonShape && ledger.Snapshot.contractHash == DeliveryProgressStore.Hash(oldJsonShape),
            "exact CODE062 catalog field shape and payout hash preserved");
        Check(Ledger(new Store { Raw = store.Raw }, legacy).Snapshot.equipment.Count == 1, "old zero-stage payload readable");
        if (legacySnapshot != null)
        {
            var actualOld = Ledger(new Store { Raw = legacySnapshot });
            Check(actualOld.Snapshot.materialBalance == 4 && actualOld.Snapshot.handMaintenanceLevel == 0 && actualOld.Snapshot.equipment.Count == 1,
                "actual CODE062 writer snapshot and hash readable");
            var oldState = actualOld.Snapshot;
            Maintain(actualOld, Guid.NewGuid(), oldState.equippedHandInstanceId, oldState.revision);
            Check(actualOld.Snapshot.materialBalance == 1 && actualOld.Snapshot.handMaintenanceLevel == 1, "actual CODE062 snapshot upgrades without reset");
        }
        ledger.EquipHand(Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision);
        string path = Path.Combine(Path.GetTempPath(), "CODE064-" + Guid.NewGuid().ToString("N"), "growth.json");
        var file = new DeliveryProgressStore(path); file.CompareExchange(null, store.Raw);
        var onDisk = Ledger(file); long revision = onDisk.Snapshot.revision; var id = Guid.NewGuid();
        Maintain(onDisk, id, grant.instanceId, revision);
        var reloaded = Ledger(new DeliveryProgressStore(path)); string committed = file.Read();
        Check(reloaded.Snapshot.handMaintenanceLevel == 1 && reloaded.Snapshot.materialBalance == 1, "real file reload persisted charge and level");
        Maintain(reloaded, id, grant.instanceId, revision);
        Check(file.Read() == committed && reloaded.MaintenanceReceipt(id).hpBonus == 3, "file replay unchanged");
        Reject(() => file.CompareExchange(null, committed), "file stale CAS");
        var different = Settings(); different.firstMaintenanceCost = 2;
        Reject(() => Ledger(file, different), "old cost contract cannot be changed");
        // Dedicated random temp directory is retained for inspection; never live player data.
        Check(path.Contains("CODE064-"), "dedicated file path");
    }
}
