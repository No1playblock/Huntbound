using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryBadgeEffects
{
    public DeliveryBadgeEffect[] effects;
    public static DeliveryBadgeEffects Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/DeliveryBadgeEffects");
        if (asset == null) throw new ArgumentException("Missing Delivery/DeliveryBadgeEffects.");
        var data = JsonUtility.FromJson<DeliveryBadgeEffects>(asset.text);
        if (data == null) throw new ArgumentException("Invalid badge effects data.");
        data.Validate(DeliveryProgression.Load()); return data;
    }
    public void Validate(DeliveryProgression progression)
    {
        progression.Validate();
        if (effects == null || effects.Length != progression.rewards.Length) throw new ArgumentException("Badge effect catalog must match the registered badge catalog.");
        var ids = new HashSet<string>();
        foreach (var effect in effects)
            if (effect == null || string.IsNullOrWhiteSpace(effect.itemId) || !ids.Add(effect.itemId) || effect.maxHealthBonus < 0 || effect.resendHpBonus < 0 ||
                Array.Find(progression.rewards, item => item.itemId == effect.itemId) == null)
                throw new ArgumentException("Invalid or duplicate registered badge effect.");
    }
    public DeliveryBadgeLoadout Resolve(DeliveryProgressSnapshot snapshot)
    {
        if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));
        if (string.IsNullOrEmpty(snapshot.equippedBadgeId)) return new DeliveryBadgeLoadout("", snapshot.revision, 0, 0);
        var effect = Array.Find(effects, value => value.itemId == snapshot.equippedBadgeId);
        if (effect == null || !snapshot.owned.Exists(value => value.itemId == snapshot.equippedBadgeId && value.quantity > 0))
            throw new ArgumentException("Equipped badge is missing its registered effect or ownership.");
        return new DeliveryBadgeLoadout(effect.itemId, snapshot.revision, effect.maxHealthBonus, effect.resendHpBonus);
    }
}
[Serializable]
public sealed class DeliveryBadgeEffect
{
    public string itemId;
    public int maxHealthBonus, resendHpBonus;
}
public readonly struct DeliveryBadgeLoadout
{
    public readonly string ItemId;
    public readonly long EquipmentRevision;
    public readonly int MaxHealthBonus, ResendHpBonus;
    public DeliveryBadgeLoadout(string itemId, long equipmentRevision, int maxHealthBonus, int resendHpBonus)
    { ItemId = itemId; EquipmentRevision = equipmentRevision; MaxHealthBonus = maxHealthBonus; ResendHpBonus = resendHpBonus; }
}
