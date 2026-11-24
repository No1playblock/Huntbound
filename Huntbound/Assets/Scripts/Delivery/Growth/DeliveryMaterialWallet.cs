using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Presentation aliases never become extra balances. Source ledgers remain the only payout owners.
[Serializable] public sealed class DeliveryMaterialDefinition
{
    public string id, name, icon, detail;
    public string[] aliases, offerIds;
}
[Serializable] public sealed class DeliveryMaterialCatalog
{
    public int schemaVersion;
    public DeliveryMaterialDefinition[] items;
    public void Validate()
    {
        if (schemaVersion != 1 || items == null || items.Length == 0) throw new ArgumentException("Invalid material catalog.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in items)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.id) || string.IsNullOrWhiteSpace(item.name) ||
                item.aliases == null || item.offerIds == null || !ids.Add(item.id)) throw new ArgumentException("Invalid material identity.");
            foreach (var alias in item.aliases)
                if (string.IsNullOrWhiteSpace(alias) || !ids.Add(alias)) throw new ArgumentException("Duplicate material alias.");
        }
    }
}
public sealed class DeliveryMaterialRow
{
    public string Id { get; }
    public long Quantity { get; }
    internal DeliveryMaterialRow(string id, long quantity) { Id = id; Quantity = quantity; }
}
public sealed class DeliveryMaterialWalletSnapshot
{
    public string ProfileId { get; }
    public string Fingerprint { get; }
    public long GrowthRevision { get; }
    public IReadOnlyList<DeliveryMaterialRow> Rows { get; }
    internal DeliveryMaterialWalletSnapshot(string profile, string fingerprint, long revision, DeliveryMaterialRow[] rows)
    { ProfileId = profile; Fingerprint = fingerprint; GrowthRevision = revision; Rows = Array.AsReadOnly(rows); }
    // IDs here are canonical; resolve a receipt/display alias through the wallet first.
    public long Balance(string id) => Rows.SingleOrDefault(r => r.Id == id)?.Quantity ?? 0;
}
[Serializable] public sealed class DeliveryMaterialMaintenanceApproval
{
    public string requestId;
    public Guid RequestId => Guid.Parse(requestId);
    public string InstanceId;
    public string SlotId;
    public string RecipeId;
    public string RecipeHash;
    public string WalletFingerprint;
    public int RecipeVersion;
    public int ExpectedLevel;
    public long ExpectedRevision;
    public long MaterialBefore;
    public int Cost;
    public long MaterialAfter => checked(MaterialBefore - Cost);
    internal DeliveryMaterialMaintenanceApproval(Guid requestId, DeliveryGrowthSnapshot growth,
        DeliveryGrowthSettings settings, DeliveryMaterialWalletSnapshot wallet, string recipeHash)
    {
        if (requestId == Guid.Empty) throw new ArgumentException("Missing approval ID.");
        this.requestId = requestId.ToString("D"); InstanceId = growth.equippedHandInstanceId; SlotId = settings.slotId;
        RecipeId = settings.recipeId; RecipeVersion = settings.recipeVersion; RecipeHash = recipeHash;
        ExpectedLevel = growth.handMaintenanceLevel; ExpectedRevision = growth.revision;
        WalletFingerprint = wallet.Fingerprint; MaterialBefore = wallet.Balance(settings.materialId); Cost = settings.firstMaintenanceCost;
    }
}

// No migration/import file: balance = already validated NET source balances. Never add earned receipts
// on top of those balances, and never write a projection back into any source ledger.
public sealed class DeliveryMaterialWallet
{
    public const string MaintenancePart = "REM_MAINTENANCE_PART";
    public const string ReinforcementFabric = "REM_REINFORCEMENT_FABRIC";
    private readonly DeliveryGrowthLedger growth;
    private readonly DeliveryGrowthSettings settings;
    private readonly DeliveryMaterialCatalog catalog;
    private readonly Func<DeliveryGrowthV2Snapshot>[] contributors;
    private readonly Func<Guid, bool> canMaintain;
    private readonly Func<Code100.ChapterSnapshot> mainRewards;
    internal Func<string,long> maintenanceDebits;
    internal Func<string> maintenanceFingerprint;
    internal Func<bool> existingHandMaintenanceAllowed;
    public bool CanMaintain(Guid requestId)=>canMaintain(requestId);

    // Providers must return validated product snapshots, one provider per physical ledger.
    public DeliveryMaterialWallet(DeliveryGrowthLedger growth, DeliveryGrowthSettings settings, DeliveryMaterialCatalog catalog,
        Func<Guid, bool> canMaintain, params Func<DeliveryGrowthV2Snapshot>[] contributors)
        : this(growth, settings, catalog, null, canMaintain, contributors) { }

    public DeliveryMaterialWallet(DeliveryGrowthLedger growth, DeliveryGrowthSettings settings, DeliveryMaterialCatalog catalog,
        Func<Code100.ChapterSnapshot> mainRewards, Func<Guid, bool> canMaintain, params Func<DeliveryGrowthV2Snapshot>[] contributors)
    {
        this.growth = growth ?? throw new ArgumentNullException(nameof(growth));
        this.settings = DeliveryGrowthSettings.Parse(JsonUtility.ToJson(settings));
        this.catalog = JsonUtility.FromJson<DeliveryMaterialCatalog>(JsonUtility.ToJson(catalog));
        this.catalog.Validate();
        if (this.settings.materialId != MaintenancePart) throw new ArgumentException("Unsupported maintenance currency.");
        this.canMaintain = canMaintain ?? throw new ArgumentNullException(nameof(canMaintain));
        this.mainRewards = mainRewards;
        this.contributors = (contributors ?? throw new ArgumentNullException(nameof(contributors))).ToArray();
        if (this.contributors.Any(p => p == null)) throw new ArgumentException("Missing material source.");
        Definition(MaintenancePart);
    }
    public string CanonicalId(string id) => catalog.items.SingleOrDefault(i => i.id == id || i.aliases.Contains(id))?.id ?? id;
    public DeliveryMaterialDefinition Definition(string id)
    {
        var item = catalog.items.SingleOrDefault(i => i.id == CanonicalId(id));
        return item == null ? throw new ArgumentException("Unknown material: " + id) :
            JsonUtility.FromJson<DeliveryMaterialDefinition>(JsonUtility.ToJson(item));
    }
    public bool IsMaterial(string id) => catalog.items.Any(i => i.id == CanonicalId(id));
    public DeliveryMaterialWalletSnapshot Snapshot
    {get{using var transaction=DeliveryEquipmentWriteLock.Acquire(growth.Snapshot.profileId);return Capture(growth.Snapshot);}}
    public long Balance(string id) => Snapshot.Balance(Definition(id).id);

    private DeliveryMaterialWalletSnapshot Capture(DeliveryGrowthSnapshot first)
    {
        var amounts = catalog.items.ToDictionary(i => i.id, _ => 0L, StringComparer.Ordinal);
        amounts[settings.materialId] = checked((long)first.materialBalance + first.repeatMaterialBalance);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var proof = new System.Text.StringBuilder(JsonUtility.ToJson(first));
        foreach (var provider in contributors)
        {
            // A corrupt, foreign, unavailable or duplicated source must fail visibly, not become zero.
            var source = provider() ?? throw new InvalidOperationException("Material source unavailable.");
            if (source.profileId != first.profileId || string.IsNullOrEmpty(source.catalogId) ||
                !seen.Add(source.catalogId) || source.balances == null) throw new InvalidOperationException("Foreign or duplicate material source.");
            var itemIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var balance in source.balances)
            {
                if (balance == null || balance.quantity < 0 || !itemIds.Add(balance.itemId) || !amounts.ContainsKey(balance.itemId))
                    throw new InvalidOperationException("Invalid or unregistered source material.");
                // Stored IDs are canonical. Aliases may be used only by the presentation adapter.
                amounts[balance.itemId] = checked(amounts[balance.itemId] + balance.quantity);
            }
            proof.Append('\n').Append(JsonUtility.ToJson(source));
        }
        if (mainRewards != null)
        {
            var source = mainRewards() ?? throw new InvalidOperationException("Main reward source unavailable.");
            if (source.profileId != first.profileId || string.IsNullOrEmpty(source.catalogId) || !seen.Add(source.catalogId) ||
                source.materialBalance < 0 || source.materialId != settings.materialId)
                throw new InvalidOperationException("Foreign, duplicate or invalid main reward source.");
            amounts[source.materialId] = checked(amounts[source.materialId] + source.materialBalance);
            proof.Append('\n').Append(JsonUtility.ToJson(source));
        }
        if(maintenanceDebits!=null)
        {
            foreach(var id in amounts.Keys.ToArray())
            {
                long debit=maintenanceDebits(id);
                if(debit<0||debit>amounts[id])throw new InvalidOperationException("Maintenance debit exceeds validated material sources.");
                amounts[id]=checked(amounts[id]-debit);
            }
            proof.Append('\n').Append(maintenanceFingerprint?.Invoke()??throw new InvalidOperationException("Maintenance debit proof is unavailable."));
        }
        return new DeliveryMaterialWalletSnapshot(first.profileId, DeliveryProgressStore.Hash(proof.ToString()), first.revision,
            catalog.items.Select(i => new DeliveryMaterialRow(i.id, amounts[i.id])).ToArray());
    }
    public DeliveryMaterialMaintenanceApproval PrepareHandMaintenance(Guid requestId)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(growth.Snapshot.profileId);
        var first = growth.Snapshot;
        if(existingHandMaintenanceAllowed!=null&&!existingHandMaintenanceAllowed())throw new InvalidOperationException("The hand slot already has production maintenance.");
        RequireCurrentRecipe(first);
        // Empty ID means a NEW review. Never replace a durable pending approval with a fresh review.
        if (!canMaintain(Guid.Empty)) throw new InvalidOperationException("Resolve active expeditions or pending saves before maintenance.");
        var wallet=Capture(first);
        if(wallet.Balance(settings.materialId)<settings.firstMaintenanceCost)throw new InvalidOperationException("Insufficient common maintenance parts.");
        return new DeliveryMaterialMaintenanceApproval(requestId, first, settings, wallet, growth.MaintenanceRecipeHash);
    }
    public DeliveryGrowthMaintenanceReceipt MaintainHand(DeliveryMaterialMaintenanceApproval approval)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(growth.Snapshot.profileId);
        if (approval == null) throw new ArgumentNullException(nameof(approval));
        // Resolve an unknown save result by the SAME durable ID even if another activity has since paid.
        var prior = growth.MaintenanceReceipt(approval.RequestId);
        if (prior == null)
        {
            var first = growth.Snapshot;
            if(existingHandMaintenanceAllowed!=null&&!existingHandMaintenanceAllowed())throw new InvalidOperationException("The hand slot already has production maintenance.");
            RequireCurrentRecipe(first);
            var wallet = Capture(first);
            if (!canMaintain(approval.RequestId) || wallet.Fingerprint != approval.WalletFingerprint ||
                approval.Cost != settings.firstMaintenanceCost || approval.MaterialBefore != wallet.Balance(settings.materialId)||wallet.Balance(settings.materialId)<settings.firstMaintenanceCost)
                throw new InvalidOperationException("Material balance or activity state changed; review and approve again.");
        }
        // Existing CAS commits debit and hand stage together; there is no second wallet write.
        // The returned original receipt describes the V1 source debit, NOT pooled historical balances.
        // Use approval.MaterialBefore/After for the preview and reload Snapshot for the actual result.
        return growth.MaintainHand(approval.RequestId, approval.InstanceId, approval.SlotId, approval.RecipeId,
            approval.RecipeVersion, approval.ExpectedLevel, approval.ExpectedRevision, approval.RecipeHash);
    }
    // Old durable UI approvals have no pooled-wallet fields. Preserve their original
    // request/recipe/revision, but validate the live net budget under the same lock.
    public DeliveryGrowthMaintenanceReceipt MaintainHandLegacy(Guid requestId,string instanceId,string slotId,
        string recipeId,int recipeVersion,int expectedLevel,long expectedRevision,string recipeHash)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(growth.Snapshot.profileId);
        if(growth.MaintenanceReceipt(requestId)==null)
        {
            var first=growth.Snapshot;RequireCurrentRecipe(first);
            if(!canMaintain(requestId)||(existingHandMaintenanceAllowed!=null&&!existingHandMaintenanceAllowed())||Capture(first).Balance(settings.materialId)<settings.firstMaintenanceCost)
                throw new InvalidOperationException("Resolve maintenance state or insufficient common parts.");
        }
        return growth.MaintainHand(requestId,instanceId,slotId,recipeId,recipeVersion,expectedLevel,expectedRevision,recipeHash);
    }
    private void RequireCurrentRecipe(DeliveryGrowthSnapshot first)
    {
        // This adapter supports the CURRENT one-time recipe only. Every valid unmaintained owned hand
        // comes from the first-delivery grant (4 >= cost3). An activity drop cannot provide this hand.
        // Future recipes/costs need a new atomic spending contract, never a multi-store fallback debit.
        if (settings.maximumHandLevel != 1 || settings.firstMaintenanceCost > settings.firstMaterialQuantity ||
            first.handMaintenanceLevel != 0 || first.maintenanceTransactions.Count != 0 ||
            string.IsNullOrEmpty(first.firstGrantRunId) || first.materialBalance != settings.firstMaterialQuantity ||
            first.equipment.Count != 1 || first.equipment[0].grantRunId != first.firstGrantRunId ||
            first.equipment[0].definitionId != settings.equipmentId ||
            first.equippedHandInstanceId != first.equipment[0].instanceId)
            throw new InvalidOperationException("Maintenance needs the equipped first-delivery hand at stage zero.");
    }
}


