using System;

// Immutable additions captured by product entry only. Session/model constructors
// never query equipment storage, and a room/restart reuses this same value.
public sealed class DeliveryEquipmentCombatLoadout
{
    public static readonly DeliveryEquipmentCombatLoadout Empty = new(0, 0, 0, 0);
    public int Health { get; }
    public int BasicHp { get; }
    public int GuardHp { get; }
    public int ResendHp { get; }

    private DeliveryEquipmentCombatLoadout(int health, int basicHp, int guardHp, int resendHp)
    {
        if (health < 0 || guardHp < 0 || resendHp < 0)
            throw new ArgumentException("Equipment additions must not reduce health, guard or resend damage.");
        Health = health; BasicHp = basicHp; GuardHp = guardHp; ResendHp = resendHp;
    }

    public static DeliveryEquipmentCombatLoadout Capture(DeliveryGrowthSnapshot legacy,
        DeliveryGrowthSettings settings, int capturedLegacyBasicHpBonus)
    {
        var equipment = DeliveryEquipmentProduct.CurrentOrNull;
        if (equipment == null) return Empty; // Old isolated tests need no new store/override.
        if (legacy == null || settings == null || capturedLegacyBasicHpBonus < 0)
            throw new ArgumentException("A matching legacy loadout is required for equipment capture.");
        using var transaction=DeliveryEquipmentWriteLock.Acquire(equipment.ProfileId);
        long revision = equipment.Snapshot.revision;
        long productionRevision=equipment.ProductionRevision;
        var stats = equipment.Stats(legacy);
        if (equipment.Snapshot.revision != revision||equipment.ProductionRevision!=productionRevision)
            throw new InvalidOperationException("Equipment changed while the next expedition loadout was captured.");
        int basic = checked(stats.basicHp - capturedLegacyBasicHpBonus);
        return new DeliveryEquipmentCombatLoadout(stats.health, basic, stats.guardHp, stats.resendHp);
    }

    public void Apply(DeliveryConfig config)
    {
        if (config == null) throw new ArgumentNullException(nameof(config));
        config.health = checked(config.health + Health);
        config.attackDamage = checked(config.attackDamage + BasicHp);
        config.guardDamage = checked(config.guardDamage + GuardHp);
        ApplyResends(config);
        if (config.health <= 0 || config.attackDamage < 0 || config.guardDamage < 0)
            throw new ArgumentException("Captured equipment produced invalid combat stats.");
    }

    // B already copies health/basic/guard into its registered RecoveryStart. Only
    // the frozen, all-resend addition is applied again to each new room template.
    public void ApplyResends(DeliveryConfig config)
    {
        if (config?.resends == null) throw new ArgumentException("Resend definitions are required.");
        foreach (var resend in config.resends) resend.damage = checked(resend.damage + ResendHp);
    }
}
