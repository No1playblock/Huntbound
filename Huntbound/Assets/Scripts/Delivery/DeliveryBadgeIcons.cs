using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryBadgeIcons
{
    [Serializable]
    public sealed class Entry
    {
        public string itemId, sprite;
    }

    public Entry[] items;
    private Dictionary<string, Sprite> sprites;

    public static DeliveryBadgeIcons Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/DeliveryBadgeIcons");
        if (asset == null) throw new ArgumentException("Missing Delivery/DeliveryBadgeIcons presentation data.");
        var result = JsonUtility.FromJson<DeliveryBadgeIcons>(asset.text);
        if (result?.items == null || result.items.Length == 0)
            throw new ArgumentException("Empty Delivery/DeliveryBadgeIcons presentation data.");
        result.sprites = new Dictionary<string, Sprite>();
        foreach (var item in result.items)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.itemId) || string.IsNullOrWhiteSpace(item.sprite) || result.sprites.ContainsKey(item.itemId))
                throw new ArgumentException("Invalid or duplicate DeliveryBadgeIcons item.");
            var sprite = Resources.Load<Sprite>(item.sprite);
            if (sprite == null) throw new ArgumentException("Missing badge presentation sprite: " + item.sprite);
            result.sprites.Add(item.itemId, sprite);
        }
        return result;
    }

    public Sprite ForReceipt(DeliveryProgressReceipt receipt, string gridActivityId)
    {
        if (receipt == null || receipt.outcome != DeliveryProgressRunState.Completed || !receipt.productEligible ||
            receipt.entryKind != DeliveryProgressEntryKind.Product || receipt.activityId != gridActivityId ||
            receipt.quantity <= 0 || string.IsNullOrEmpty(receipt.itemId)) return null;
        return sprites.TryGetValue(receipt.itemId, out var sprite) ? sprite : null;
    }
}
