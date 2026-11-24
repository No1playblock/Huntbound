using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

// INT-098 versioned payout data used by same-CAS completion ledgers.
// Released versions are append-only data. Store Hash(version) with a run at registration;
// compare it on every read/retry. Validation alone cannot detect edits to an old JSON file.
[Serializable]
public sealed class DeliveryMainRewardRule
{
    public string stageId;
    // Total first quantity; zero may mean that the original tutorial ledger owns that grant.
    public int firstQuantity, repeatQuantity;
}

[Serializable]
public sealed class DeliveryMainRewardVersion
{
    public int version;
    public string materialId;
    public DeliveryMainRewardRule[] rules;
}

[Serializable]
public sealed class DeliveryMainRewardPolicy
{
    public int currentVersion;
    public DeliveryMainRewardVersion[] versions;

    public static DeliveryMainRewardPolicy Load()
    {
        const string resource = "Delivery/ChapterStages/MainRewards";
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing main reward policy: " + resource);
        var value = JsonUtility.FromJson<DeliveryMainRewardPolicy>(asset.text);
        if (value == null) throw new ArgumentException("Invalid main reward policy: " + resource);
        value.Validate();
        return value;
    }

    public void Validate()
    {
        if (currentVersion <= 0 || versions == null || versions.Length == 0 ||
            versions.Any(v => v == null || v.version <= 0) ||
            versions.Select(v => v.version).Distinct().Count() != versions.Length ||
            !versions.Any(v => v.version == currentVersion) || versions.Any(v => v.version > currentVersion))
            throw new ArgumentException("Main reward policy requires unique positive released versions and a current version.");
        foreach (var value in versions)
        {
            if (string.IsNullOrWhiteSpace(value.materialId) || value.materialId != value.materialId.Trim() ||
                value.rules == null || value.rules.Length == 0 ||
                value.rules.Any(r => r == null || string.IsNullOrWhiteSpace(r.stageId) || r.stageId != r.stageId.Trim() ||
                    r.firstQuantity < 0 || r.repeatQuantity < 0 || r.firstQuantity == 0 && r.repeatQuantity == 0) ||
                value.rules.Select(r => r.stageId).Distinct(StringComparer.Ordinal).Count() != value.rules.Length)
                throw new ArgumentException("Each main reward version requires one material and unique nonnegative nonempty stage rewards.");
        }
    }

    public DeliveryMainRewardPolicy Copy()
    {
        Validate();
        var result = JsonUtility.FromJson<DeliveryMainRewardPolicy>(JsonUtility.ToJson(this));
        result.Validate();
        return result;
    }

    // Returns an independent DTO so callers cannot mutate the registered policy by changing a preview.
    // Unknown stages/versions are rejected; there is no fallback to currentVersion or another activity.
    public DeliveryMainRewardRule Rule(string stageId, int version)
    {
        var source = Version(version).rules.SingleOrDefault(r => string.Equals(r.stageId, stageId, StringComparison.Ordinal));
        if (source == null) throw new ArgumentException("Stage has no main reward rule: " + stageId + " @ " + version);
        return new DeliveryMainRewardRule { stageId = source.stageId, firstQuantity = source.firstQuantity, repeatQuantity = source.repeatQuantity };
    }

    public string MaterialId(int version) => Version(version).materialId;

    // Digest includes exactly this released version, material and sorted rules. Appending a new
    // version or reordering JSON rules never changes an existing version's digest. Quantity,
    // material, stage or version edits do change it. The hash is computed, never hardcoded.
    public string Hash(int version)
    {
        var source = Version(version);
        var canonical = new DeliveryMainRewardVersion
        {
            version = source.version, materialId = source.materialId,
            rules = source.rules.OrderBy(r => r.stageId, StringComparer.Ordinal).Select(r =>
                new DeliveryMainRewardRule { stageId = r.stageId, firstQuantity = r.firstQuantity, repeatQuantity = r.repeatQuantity }).ToArray()
        };
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(JsonUtility.ToJson(canonical))))
            .Replace("-", string.Empty).ToLowerInvariant();
    }

    private DeliveryMainRewardVersion Version(int version)
    {
        Validate();
        return versions.SingleOrDefault(v => v.version == version) ??
            throw new ArgumentException("Unknown released main reward policy version: " + version);
    }
}
