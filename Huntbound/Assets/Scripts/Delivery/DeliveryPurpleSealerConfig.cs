using System;
using UnityEngine;

// Registers a separate absorbable projectile without replacing the existing red sealer.
[Serializable]
public sealed class DeliveryPurpleSealerConfig
{
    public DeliveryEnemyProfile profile;
    public DeliveryAttackDefinition[] attacks;
    public DeliveryResendDefinition[] resends;
    public Vector2 projectileSize;
    public float projectileHeight;
    public Color projectileColor;

    public static DeliveryPurpleSealerConfig Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/PurpleSealer");
        if (asset == null) throw new ArgumentException("Missing Delivery/PurpleSealer.");
        var value = JsonUtility.FromJson<DeliveryPurpleSealerConfig>(asset.text);
        if (value == null) throw new ArgumentException("Invalid Delivery/PurpleSealer.");
        return value;
    }

    public DeliveryConfig RegisterInto(DeliveryConfig source)
    {
        if (source == null || profile == null || attacks == null || attacks.Length == 0 || resends == null || resends.Length == 0)
            throw new ArgumentException("Purple sealer requires source, profile, attacks and resends.");
        // Preserve the source registry and existing red projectile presentation.
        var config = DeliveryConfig.Parse(JsonUtility.ToJson(source));
        var mergedAttacks = new DeliveryAttackDefinition[config.attacks.Length + attacks.Length];
        Array.Copy(config.attacks, mergedAttacks, config.attacks.Length);
        for (int i = 0; i < attacks.Length; i++) mergedAttacks[config.attacks.Length + i] = attacks[i]?.Snapshot();
        var mergedResends = new DeliveryResendDefinition[config.resends.Length + resends.Length];
        Array.Copy(config.resends, mergedResends, config.resends.Length);
        for (int i = 0; i < resends.Length; i++) mergedResends[config.resends.Length + i] = resends[i]?.Snapshot();
        config.attacks = mergedAttacks;
        config.resends = mergedResends;
        if (config.projectileSize == Vector2.zero)
        {
            config.projectileSize = projectileSize;
            config.projectileHeight = projectileHeight;
        }
        // projectileColor is an art reference only; per-attack color is owned by the subsequent View integration.
        config.ValidateAttackData();
        return config;
    }
}
