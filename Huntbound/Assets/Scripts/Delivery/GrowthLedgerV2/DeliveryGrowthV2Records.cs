using System;
using System.Collections.Generic;

// Injection boundary only. There is intentionally no product file-store factory or v1 adapter.
public interface IDeliveryGrowthV2Store
{
    string Read();
    void CompareExchange(string expected, string replacement);
}
public enum DeliveryGrowthV2RunState { Exploring, Eligible, Completed, Failed, Abandoned }
public enum DeliveryGrowthV2ReceiptKind { Settlement, Recipe }
public readonly struct DeliveryGrowthV2Token
{
    public readonly string ProfileId, RunId, ContractHash;
    public DeliveryGrowthV2Token(string profile, string run, string hash) { ProfileId = profile; RunId = run; ContractHash = hash; }
}
[Serializable] public sealed class DeliveryGrowthV2Balance { public string itemId; public int quantity; }
[Serializable] public sealed class DeliveryGrowthV2Slot { public string slotId; public int level; }
[Serializable] public sealed class DeliveryGrowthV2Item
{
    public string instanceId, definitionId, slotId, rarityId, receiptId;
    public int tier;
}
[Serializable] public sealed class DeliveryGrowthV2Change
{
    public string itemId;
    public int delta, before, after;
}
[Serializable] public sealed class DeliveryGrowthV2Run
{
    public string id, contractJson, contractHash, receiptId = "";
    public long createdRevision, eligibleRevision;
    public DeliveryGrowthV2RunState state;
}
[Serializable] public sealed class DeliveryGrowthV2Receipt
{
    public string id = "", profileId = "", runId = "", contractId = "", contractHash = "", completionId = "", claimKey = "";
    public int contractVersion, tier;
    public DeliveryGrowthV2ReceiptKind kind;
    public DeliveryGrowthV2RunState outcome;
    public bool rewardGranted;
    public string instanceId = "", recipeJson = "", recipeHash = "";
    public long expectedRevision, committedRevision;
    public int expectedLevel, beforeLevel, afterLevel;
    public List<DeliveryGrowthV2Change> materials = new();
    public List<DeliveryGrowthV2Item> equipment = new();
}
[Serializable] public sealed class DeliveryGrowthV2Snapshot
{
    public int schemaVersion;
    public string profileId, catalogId;
    public long revision;
    public List<DeliveryGrowthV2Run> runs = new();
    public List<DeliveryGrowthV2Receipt> receipts = new();
    public List<DeliveryGrowthV2Balance> balances = new();
    public List<DeliveryGrowthV2Item> equipment = new();
    public List<DeliveryGrowthV2Slot> slots = new();
}
