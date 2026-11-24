using System;

// Durable explicit selection receipt; ownership and payout receipts are separate ledgers.
[Serializable]
public sealed class DeliveryBadgeEquipmentReceipt
{
    public string requestId, profileId, beforeItemId, itemId;
    public long expectedRevision, committedRevision;
    public bool Changed => beforeItemId != itemId;
}
