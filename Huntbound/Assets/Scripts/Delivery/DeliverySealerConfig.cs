using System;
using UnityEngine;

[Serializable]
public sealed class DeliverySealerConfig
{
    public DeliveryEnemyProfile profile;
    public DeliveryAttackDefinition[] attacks;
    public Vector2 projectileSize;
    public float projectileHeight;
    public Color projectileColor;
    public static DeliverySealerConfig Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/WarehouseSealer");
        if (asset == null) throw new ArgumentException("Missing Delivery/WarehouseSealer.");
        var value = JsonUtility.FromJson<DeliverySealerConfig>(asset.text);
        value?.ApplyTo(DeliveryConfig.Load());
        return value ?? throw new ArgumentException("Invalid warehouse sealer data.");
    }
    public DeliveryConfig RegisterInto(DeliveryConfig source)
    {
        if (profile == null || attacks == null || attacks.Length == 0) throw new ArgumentException("Missing sealer profile or attacks.");
        var config = DeliveryConfig.Parse(JsonUtility.ToJson(source));
        var merged = new DeliveryAttackDefinition[config.attacks.Length + attacks.Length];
        Array.Copy(config.attacks, merged, config.attacks.Length);
        for (int i = 0; i < attacks.Length; i++) merged[config.attacks.Length + i] = attacks[i]?.Snapshot();
        config.attacks = merged; config.projectileSize = projectileSize; config.projectileHeight = projectileHeight; config.projectileColor = projectileColor;
        config.ValidateAttackData();
        return config;
    }
    public DeliveryConfig ApplyTo(DeliveryConfig source)
    {
        var config = RegisterInto(source);
        config.enemyPattern = profile.pattern == null ? null : (string[])profile.pattern.Clone();
        config.enemySprite = profile.sprite; config.enemyScale = profile.scale; config.patrolName = profile.displayName;
        config.enemyShadowSize = profile.shadowSize; config.signalLift = profile.signalLift;
        config.normalWarning = profile.warningText;
        config.ValidateAttackData();
        var validation = new DeliveryRun(config); validation.ConfigureEnemy(validation.Enemies[0], profile);
        return config;
    }
}
