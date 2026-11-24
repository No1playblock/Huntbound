using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Native Resources/JsonUtility integration rules, separate from original-stat Play verification.
public static class DeliveryBakeryGrowthProductVerify
{
    private sealed class Store : IDeliveryProgressStore
    {
        public string Raw;
        public bool Before, After;
        public int Writes;
        public string Read() => Raw;
        public void CompareExchange(string expected, string replacement)
        {
            if (Before) { Before = false; throw new IOException("injected before write"); }
            if (Raw != expected) throw new IOException("CAS conflict");
            Raw = replacement; Writes++;
            if (After) { After = false; throw new IOException("injected after commit"); }
        }
    }
    [MenuItem("Tools/Delivery/Verify Bakery Product Integration")]
    public static void Run() => Debug.Log("CODE073 PRODUCT RULES " + Verify() + " PASS (native data/rule fixtures; no Play)");
    public static int Verify()
    {
        int checks = 0;
        void Check(bool pass, string name) { if (!pass) throw new InvalidOperationException("CODE073 product: " + name); checks++; }
        var normalized = JsonUtility.FromJson<DeliveryGrowthSnapshot>(JsonUtility.ToJson(new DeliveryGrowthSnapshot { equipmentChanges = null }));
        Check(normalized.equipmentChanges != null && normalized.equipmentChanges.Count == 0, "CODE075 native null empty-history normalization");
        var store = new Store(); var ui = new Store();
        var product = new DeliveryBakeryGrowthProductContext(DeliveryBakeryGrowthProduct.LoadSettings(), Guid.NewGuid().ToString("D"), store, ui);
        product.RecoverStartup(); store.Before = true;
        var session = product.Start(); var run = session.RunId;
        Check(product.Blocked && product.Session == session && session.Run.Time == 0, "registration freezes same fresh run");
        product.Retry();
        Check(!product.Blocked && session.RunId == run && product.Ledger.Snapshot.runs.Count == 1, "registration retry uses same ID");
        Check(session.BasicHpBonus == 0 && session.Run.Config.attackDamage == 12, "initial actual base damage");
        WinFixture(session); product.Observe();
        Check(product.Ledger.Snapshot.materialBalance == 0, "middle clear no payout");
        WalkDoor(session); WinFixture(session); product.Observe(); WalkDoor(session);
        Check(!session.CompletionEligible && product.Ledger.Snapshot.materialBalance == 0, "boss arrival no eligibility/payout");
        WinFixture(session); store.After = true;
        try { product.Observe(); } catch (IOException) { }
        Check(product.Blocked && session.CompletionEligible && product.Ledger.Snapshot.runs[0].state == DeliveryGrowthRunState.Eligible, "eligibility response failure stays pending");
        Check(product.Retry() == null && product.Ledger.Snapshot.materialBalance == 0, "eligibility retry does not pay");
        store.After = true;
        try { product.Complete(); } catch (IOException) { }
        Check(product.Blocked && session.Status == DeliveryBakeryTutorialStatus.Exploring && product.Ledger.Snapshot.materialBalance == 4,
            "commit before response does not prematurely complete memory");
        var receipt = product.Retry();
        Check(receipt.firstGrant && receipt.equipmentQuantity == 1 && receipt.materialDelta == 4 && session.Status == DeliveryBakeryTutorialStatus.Completed, "same completion retry confirms receipt/memory");
        int writes = store.Writes;
        Check(product.Complete().runId == receipt.runId && store.Writes == writes && product.Ledger.Snapshot.equipment.Count == 1, "repeat confirmation has no writes or second grant");
        var snapshot = product.Ledger.Snapshot;
        product.Ledger.EquipHand(Guid.NewGuid(), receipt.instanceId, snapshot.revision);
        snapshot = product.Ledger.Snapshot;
        var settings = product.Settings;
        var maintenance = product.Ledger.MaintainHand(Guid.NewGuid(), receipt.instanceId, settings.slotId, settings.recipeId,
            settings.recipeVersion, 0, snapshot.revision, product.Ledger.MaintenanceRecipeHash);
        Check(maintenance.materialBefore == 4 && maintenance.materialAfter == 1 && product.Ledger.Snapshot.handMaintenanceLevel == 1, "atomic first maintenance");
        Check(session.BasicHpBonus == 0 && session.Run.Config.attackDamage == 12, "old expedition not retroactively upgraded");
        product.Leave(); session = product.Start();
        Check(session.BasicHpBonus == 3 && session.Run.Config.attackDamage == 15 && session.Run.Config.guardDamage == 12 && session.Run.Config.resends[0].damage == 24, "new expedition HP-only snapshot");
        WinFixture(session); product.Observe(); WalkDoor(session);
        Check(session.Run.Config.attackDamage == 15, "second room no stacked bonus");
        WinFixture(session); product.Observe(); WalkDoor(session);
        Check(session.Run.Config.attackDamage == 15 && session.Run.Config.guardDamage == 12, "boss no stacked bonus");
        WinFixture(session); product.Observe(); var repeated = product.Complete();
        Check(!repeated.firstGrant && repeated.equipmentQuantity == 0 && repeated.materialDelta == 0 && product.Ledger.Snapshot.materialBalance == 1, "repeat expedition zero payout");
        product.Leave(); session = product.Start();
        session.Run.Hurt(int.MaxValue); session.Step(session.CurrentToken, 0, Vector2.zero); product.Observe();
        Check(product.Ledger.Snapshot.runs.Find(r => r.runId == session.RunId.ToString("D")).state == DeliveryGrowthRunState.Failed, "actual failed state persists zero payout");
        session = product.Restart(); Check(session.Run.Config.attackDamage == 15 && session.Health == 100 && !session.Run.Envelope, "new run after failure uses one current snapshot");
        product.Leave(); Check(product.Session == null && product.Ledger.Snapshot.materialBalance == 1, "explicit abandon persisted before detach");
        snapshot = product.Ledger.Snapshot;
        var context = new DeliveryGrowthUIContext { profileId = product.ProfileId, contractHash = snapshot.contractHash, page = DeliveryGrowthUIPage.Inventory };
        product.SaveUIContext(context);
        Check(product.ReadUIContext().profileId == product.ProfileId, "UI context same profile");
        context.profileId = Guid.NewGuid().ToString("D"); bool rejected = false;
        try { product.SaveUIContext(context); } catch (InvalidOperationException) { rejected = true; }
        Check(rejected, "foreign UI context refused");
        return checks;
    }
    private static void WinFixture(DeliveryBakeryTutorialSession session)
    {
        foreach (var enemy in session.Run.Enemies)
        { enemy.Position = session.Run.PlayerPosition + Vector2.right * .25f; enemy.Health = 1; enemy.Guard = 0; enemy.NextEvent = session.Run.Time + 1000; }
        var token = session.CurrentToken;
        session.Command(token, DeliveryAction.Attack, 1, session.Run.Time, Vector2.right);
        session.Step(token, session.Run.Config.clips[0].ImpactTime + .001, Vector2.zero);
        if (!session.Run.NavigationOnly) throw new InvalidOperationException("Fixture did not win.");
    }
    private static void WalkDoor(DeliveryBakeryTutorialSession session)
    {
        var token = session.CurrentToken; var door = session.NextDoor;
        var direction = DeliveryRegionDefinition.Direction(door.sideA);
        Vector2 target = new(direction.x * session.Run.Config.arena.x, direction.y * session.Run.Config.arena.y);
        for (int i = 0; i < 500 && !session.AtNextDoor(); i++) session.Step(token, .02, (target - session.Run.PlayerPosition).normalized);
        if (!session.TryEnterDoor(token, door.id, Guid.NewGuid())) throw new InvalidOperationException("Fixture door failed.");
    }
}
