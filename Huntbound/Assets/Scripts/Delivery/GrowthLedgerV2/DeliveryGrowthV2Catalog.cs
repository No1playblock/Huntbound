using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Serializable] public sealed class DeliveryGrowthV2Amount { public string itemId; public int amount; }
[Serializable] public sealed class DeliveryGrowthV2Grant
{
    public string definitionId, slotId, rarityId;
    public int tier;
}
[Serializable] public sealed class DeliveryGrowthV2Contract
{
    public string id, activityId, completionId, claimKey;
    public int version, tier;
    public string[] requiresCompletions;
    public DeliveryGrowthV2Amount[] materials;
    public DeliveryGrowthV2Grant[] equipment;
}
[Serializable] public sealed class DeliveryGrowthV2Recipe
{
    public string id, equipmentId, slotId;
    public int version, fromLevel, toLevel;
    public DeliveryGrowthV2Amount[] costs;
}

// Entirely caller-supplied. No production gates, probabilities, first rewards or paths.
[Serializable] public sealed class DeliveryGrowthV2Catalog
{
    public int schemaVersion;
    public string id;
    public int[] tiers;
    public string[] materialIds, equipmentIds, slotIds, rarityIds;
    public DeliveryGrowthV2Contract[] contracts;
    public DeliveryGrowthV2Recipe[] recipes;

    public static string Hash(string json)
    {
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(json))).Replace("-", "").ToLowerInvariant();
    }
    public static T Copy<T>(T value) where T : class => value == null ? null : JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
    public static string Key(string id, int version) => id + "#" + version;
    public static void Identity(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value != value.Trim()) throw new ArgumentException("Missing V2 catalog identity.");
        foreach (char c in value) if (char.IsControl(c)) throw new ArgumentException("Control character in V2 identity.");
    }
    private static HashSet<string> Identities(string[] values)
    {
        if (values == null || values.Length == 0) throw new ArgumentException("Missing V2 registered identities.");
        var result = new HashSet<string>(StringComparer.Ordinal);
        foreach (string value in values) { Identity(value); if (!result.Add(value)) throw new ArgumentException("Duplicate V2 identity."); }
        return result;
    }
    private static void Amounts(DeliveryGrowthV2Amount[] values, HashSet<string> known, bool nonempty)
    {
        if (values == null || nonempty && values.Length == 0) throw new ArgumentException("Missing V2 material rows.");
        var ids = new HashSet<string>();
        foreach (var value in values)
            if (value == null || !known.Contains(value.itemId ?? "") || !ids.Add(value.itemId) || value.amount <= 0)
                throw new ArgumentException("Unknown/duplicate material or nonpositive amount in V2 catalog.");
    }
    public void Validate()
    {
        if (schemaVersion != 2) throw new ArgumentException("Unsupported V2 catalog schema.");
        Identity(id);
        var materials = Identities(materialIds); var equipment = Identities(equipmentIds);
        var slots = Identities(slotIds); var rarities = Identities(rarityIds);
        if (tiers == null || tiers.Length == 0 || contracts == null || contracts.Length == 0 || recipes == null)
            throw new ArgumentException("Incomplete V2 catalog.");
        var tierSet = new HashSet<int>();
        foreach (int tier in tiers) if (tier <= 0 || !tierSet.Add(tier)) throw new ArgumentException("Invalid/duplicate V2 tier.");
        var keys = new HashSet<string>(); var completions = new HashSet<string>();
        foreach (var contract in contracts)
        {
            if (contract == null) throw new ArgumentException("Null V2 contract.");
            Identity(contract.id); Identity(contract.activityId);
            if (contract.version <= 0 || !tierSet.Contains(contract.tier) || !keys.Add(Key(contract.id, contract.version)) ||
                contract.completionId == null || contract.claimKey == null || contract.requiresCompletions == null || contract.equipment == null)
                throw new ArgumentException("Invalid/duplicate V2 contract.");
            if (contract.completionId != "") { Identity(contract.completionId); completions.Add(contract.completionId); }
            if (contract.claimKey != "") Identity(contract.claimKey);
            Amounts(contract.materials, materials, false);
            foreach (var grant in contract.equipment)
                if (grant == null || !equipment.Contains(grant.definitionId ?? "") || !slots.Contains(grant.slotId ?? "") ||
                    !rarities.Contains(grant.rarityId ?? "") || grant.tier != contract.tier)
                    throw new ArgumentException("V2 equipment grant must match the frozen contract tier and registered IDs.");
        }
        foreach (var contract in contracts)
        {
            var gates = new HashSet<string>();
            foreach (string gate in contract.requiresCompletions)
                if (gate == null || !completions.Contains(gate) || !gates.Add(gate) || gate == contract.completionId)
                    throw new ArgumentException("Unknown/duplicate/self V2 completion prerequisite.");
        }
        keys.Clear();
        foreach (var recipe in recipes)
        {
            if (recipe == null) throw new ArgumentException("Null V2 recipe.");
            Identity(recipe.id);
            if (recipe.version <= 0 || !keys.Add(Key(recipe.id, recipe.version)) || !equipment.Contains(recipe.equipmentId ?? "") ||
                !slots.Contains(recipe.slotId ?? "") || recipe.fromLevel < 0 || recipe.toLevel <= recipe.fromLevel)
                throw new ArgumentException("Invalid V2 recipe target/level.");
            Amounts(recipe.costs, materials, true);
        }
    }
}
