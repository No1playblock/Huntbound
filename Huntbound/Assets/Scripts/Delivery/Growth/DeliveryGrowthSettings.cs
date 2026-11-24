using System;
using UnityEngine;

// Supplied by the integration's editable catalog. Payout and maintenance cost are independent.
[Serializable]
public sealed class DeliveryGrowthSettings
{
    public int schemaVersion, mapVersion, encounterVersion, rewardVersion, recipeVersion;
    public string activityId, completionId, mapId, equipmentId, materialId, slotId, recipeId;
    public int firstMaterialQuantity, firstMaintenanceCost, maximumHandLevel;
    public int firstMaintenanceHpBonus;

    // CODE-062's frozen payout contract deliberately excludes the new maintenance effect.
    // Keep the exact field order/shape so existing zero-stage profiles remain readable.
    [Serializable]
    private sealed class PayoutContract
    {
        public int schemaVersion, mapVersion, encounterVersion, rewardVersion, recipeVersion;
        public string activityId, completionId, mapId, equipmentId, materialId, slotId, recipeId;
        public int firstMaterialQuantity, firstMaintenanceCost, maximumHandLevel;
    }
    public string PayoutContractJson() => JsonUtility.ToJson(new PayoutContract {
        schemaVersion = schemaVersion, mapVersion = mapVersion, encounterVersion = encounterVersion,
        rewardVersion = rewardVersion, recipeVersion = recipeVersion, activityId = activityId,
        completionId = completionId, mapId = mapId, equipmentId = equipmentId, materialId = materialId,
        slotId = slotId, recipeId = recipeId, firstMaterialQuantity = firstMaterialQuantity,
        firstMaintenanceCost = firstMaintenanceCost, maximumHandLevel = maximumHandLevel });

    [Serializable]
    private sealed class MaintenanceContract
    {
        public string recipeId, slotId, equipmentId, materialId;
        public int recipeVersion, cost, maximumLevel, hpBonus;
    }
    public string MaintenanceContractHash() => DeliveryProgressStore.Hash(JsonUtility.ToJson(new MaintenanceContract {
        recipeId = recipeId, slotId = slotId, equipmentId = equipmentId, materialId = materialId,
        recipeVersion = recipeVersion, cost = firstMaintenanceCost, maximumLevel = maximumHandLevel,
        hpBonus = firstMaintenanceHpBonus }));

    public void Validate()
    {
        if (schemaVersion != 1 || mapVersion <= 0 || encounterVersion <= 0 || rewardVersion <= 0 || recipeVersion <= 0 ||
            firstMaterialQuantity <= 0 || firstMaintenanceCost <= 0 || firstMaintenanceCost > firstMaterialQuantity || maximumHandLevel != 1 || firstMaintenanceHpBonus < 0)
            throw new ArgumentException("Invalid growth catalog versions, first payout/cost or single hand stage.");
        foreach (string id in new[] { activityId, completionId, mapId, equipmentId, materialId, slotId, recipeId })
            if (string.IsNullOrWhiteSpace(id) || id != id.Trim()) throw new ArgumentException("Missing growth catalog identity.");
        if (equipmentId == materialId || equipmentId == slotId || materialId == slotId)
            throw new ArgumentException("Growth equipment, material and slot identities must differ.");
    }

    public static DeliveryGrowthSettings Parse(string json)
    {
        var value = JsonUtility.FromJson<DeliveryGrowthSettings>(json);
        if (value == null) throw new ArgumentException("Missing growth settings.");
        value.Validate(); return value;
    }
}
