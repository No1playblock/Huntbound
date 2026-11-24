using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

[Serializable]
public sealed class DeliveryProgression
{
    public int schemaVersion, mainMapVersion, gridMapVersion, encounterVersion, rewardTableVersion;
    public string dataVersion, mainActivityId, gridActivityId, mainMapId, gridMapId, unlockId;
    public DeliveryBadgeReward[] rewards;
    public static DeliveryProgression Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/DeliveryProgression");
        if (asset == null) throw new ArgumentException("Missing Delivery/DeliveryProgression.");
        return Parse(asset.text);
    }
    // Original resource remains byte-for-byte available for historical frozen contracts.
    public static DeliveryProgression LoadActive()
    {
        var asset = Resources.Load<TextAsset>("Delivery/DeliveryProgressionActive");
        if (asset == null) throw new ArgumentException("Missing active progression contract.");
        var value = Parse(asset.text);
        if (value.rewards.Length != 0 || value.gridActivityId == Load().gridActivityId)
            throw new ArgumentException("Active grid requires its separate no-reward contract.");
        return value;
    }
    public static DeliveryProgression Parse(string json)
    {
        var value = JsonUtility.FromJson<DeliveryProgression>(json);
        if (value == null) throw new ArgumentException("Missing progression config.");
        value.Validate(); return value;
    }
    public void Validate()
    {
        if (schemaVersion != 1 || mainMapVersion <= 0 || gridMapVersion <= 0 || encounterVersion <= 0 || rewardTableVersion <= 0 ||
            string.IsNullOrWhiteSpace(dataVersion) || string.IsNullOrWhiteSpace(mainActivityId) || string.IsNullOrWhiteSpace(gridActivityId) ||
            mainActivityId == gridActivityId || string.IsNullOrWhiteSpace(mainMapId) || string.IsNullOrWhiteSpace(gridMapId) ||
            mainMapId == gridMapId || string.IsNullOrWhiteSpace(unlockId) || rewards == null)
            throw new ArgumentException("Invalid DeliveryProgression identity/version.");
        var ids = new HashSet<string>(); long total = 0;
        foreach (var reward in rewards)
        {
            if (reward == null || string.IsNullOrWhiteSpace(reward.itemId) || string.IsNullOrWhiteSpace(reward.label) ||
                !ids.Add(reward.itemId) || reward.weight <= 0) throw new ArgumentException("Invalid badge reward table.");
            total += reward.weight;
        }
        if (total > int.MaxValue) throw new ArgumentException("Badge reward weight overflow.");
    }
    public int TotalWeight { get { int sum = 0; foreach (var reward in rewards) sum = checked(sum + reward.weight); return sum; } }
    public string SelectItem(int roll)
    {
        Validate();
        if (roll < 0 || roll >= TotalWeight) throw new ArgumentOutOfRangeException(nameof(roll));
        foreach (var reward in rewards) { if (roll < reward.weight) return reward.itemId; roll -= reward.weight; }
        throw new InvalidOperationException("Unreachable badge roll.");
    }
}
[Serializable] public sealed class DeliveryBadgeReward { public string itemId, label; public int weight; }
public enum DeliveryProgressEntryKind { Product, Verification }
public enum DeliveryProgressRunState { Exploring, Eligible, Completed, Failed, Abandoned }

public readonly struct DeliveryProgressToken
{
    public readonly string ProfileId, RunId, ActivityId, DataVersion, ContractHash;
    public DeliveryProgressToken(string profileId, string runId, string activityId, string dataVersion, string contractHash)
    { ProfileId = profileId; RunId = runId; ActivityId = activityId; DataVersion = dataVersion; ContractHash = contractHash; }
}

[Serializable]
public sealed class DeliveryProgressReceipt
{
    public string profileId, runId, activityId, dataVersion, contractHash, itemId, unlockId;
    public int rewardTableVersion, quantity, ownedBefore, ownedAfter;
    public bool productEligible, unlockGranted;
    public DeliveryProgressEntryKind entryKind;
    public DeliveryProgressRunState outcome;
    public bool Duplicate => quantity > 0 && ownedBefore > 0;
}
[Serializable] public sealed class DeliveryBadgeOwnership { public string itemId; public int quantity; }
[Serializable]
public sealed class DeliveryProgressRunRecord
{
    public string runId, activityId, dataVersion, contractHash, configJson;
    public int roll;
    public bool productEligible;
    public DeliveryProgressEntryKind entryKind;
    public DeliveryProgressRunState state;
    // JsonUtility materializes a null nested serializable class as an empty instance.
    // A zero/one-element list preserves the absence of a pre-settlement receipt on reload.
    public List<DeliveryProgressReceipt> finalReceipts = new();
    public DeliveryProgressReceipt receipt
    {
        get => finalReceipts == null || finalReceipts.Count == 0 ? null : finalReceipts[0];
        set => finalReceipts = value == null ? new() : new() { value };
    }
}
[Serializable]
public sealed class DeliveryProgressSnapshot
{
    public int schemaVersion = 1;
    public string profileId, contractHash;
    public long revision;
    public bool gridUnlocked;
    public List<DeliveryBadgeOwnership> owned = new();
    public List<DeliveryProgressRunRecord> runs = new();
    public string equippedBadgeId;
    public List<DeliveryBadgeEquipmentReceipt> badgeEquipmentChanges = new();
}

// Independent durable rules. A trusted gameplay adapter must report the actual supervisor
// defeat and terminal ordering. Tokens bind context; they are not anti-cheat attestations.
public sealed class DeliveryProgress
{
    private readonly IDeliveryProgressStore store;
    private readonly DeliveryProgression config;
    private readonly string profileId, configJson, contractHash;
    private readonly string legacyContractHash;
    private readonly DeliveryBadgeReward[] historicalRewards;
    private readonly Func<int, int> draw;
    public DeliveryProgress(IDeliveryProgressStore store, DeliveryProgression config, string profileId, Func<int, int> draw = null)
    {
        this.store = store ?? throw new ArgumentNullException(nameof(store));
        this.config = DeliveryProgression.Parse(JsonUtility.ToJson(config ?? throw new ArgumentNullException(nameof(config))));
        if (!Guid.TryParseExact(profileId, "D", out var profileGuid) || profileGuid == Guid.Empty) throw new ArgumentException("Profile ID must be a nonempty GUID in D format.");
        this.profileId = profileId; this.draw = draw ?? RandomRoll;
        configJson = JsonUtility.ToJson(this.config); contractHash = DeliveryProgressStore.Hash(configJson);
        var historical = this.config.rewards.Length == 0 ? DeliveryProgression.Load() : this.config;
        legacyContractHash = DeliveryProgressStore.Hash(JsonUtility.ToJson(historical)); historicalRewards = historical.rewards;
        Read(out _); // Validate existing storage before exposing any state; no legacy fallback/reset.
    }
    public DeliveryProgressSnapshot Snapshot => Read(out _);
    public bool IsGridUnlocked => Snapshot.gridUnlocked;
    public int OwnedCount(string itemId) => Snapshot.owned.Find(value => value.itemId == itemId)?.quantity ?? 0;
    public string EquippedBadgeId => Snapshot.equippedBadgeId;

    // The future UI adapter must permit approval only at title/hub. This model does not
    // apply combat effects, consume ownership, or infer approval from selection/payout.
    public DeliveryBadgeEquipmentReceipt EquipBadge(Guid requestId, string itemId, long expectedRevision)
    {
        if (string.IsNullOrWhiteSpace(itemId)) throw new ArgumentException("Equip requires a registered badge ID; use UnequipBadge to clear the slot.");
        return ChangeBadge(requestId, itemId, expectedRevision);
    }
    public DeliveryBadgeEquipmentReceipt UnequipBadge(Guid requestId, long expectedRevision)
        => ChangeBadge(requestId, "", expectedRevision);
    public DeliveryBadgeEquipmentReceipt BadgeEquipmentReceipt(Guid requestId)
    {
        if (requestId == Guid.Empty) throw new ArgumentException("Missing equipment request ID.");
        return CopyEquipment(Read(out _).badgeEquipmentChanges.Find(value => value.requestId == requestId.ToString("D")));
    }
    private DeliveryBadgeEquipmentReceipt ChangeBadge(Guid requestId, string itemId, long expectedRevision)
    {
        if (requestId == Guid.Empty || expectedRevision < 0) throw new ArgumentException("Invalid equipment approval context.");
        var snapshot = Read(out var raw); string id = requestId.ToString("D");
        var receipt = snapshot.badgeEquipmentChanges.Find(value => value.requestId == id);
        if (receipt != null)
        {
            if (receipt.itemId != itemId || receipt.expectedRevision != expectedRevision)
                throw new InvalidOperationException("Equipment request ID already belongs to another approval.");
            return CopyEquipment(receipt); // Never reapply an old selection over a later one.
        }
        if (config.rewards.Length == 0) throw new InvalidOperationException("Badge equipment is retired; historical approvals are read-only.");
        if (snapshot.revision != expectedRevision) throw new InvalidOperationException("Progress changed; refresh and explicitly approve a new equipment request.");
        if (!string.IsNullOrEmpty(itemId) && (Array.Find(config.rewards, value => value.itemId == itemId) == null ||
            !snapshot.owned.Exists(value => value.itemId == itemId && value.quantity > 0)))
            throw new InvalidOperationException("Only an owned registered badge can be equipped.");
        receipt = new DeliveryBadgeEquipmentReceipt { requestId = id, profileId = profileId, beforeItemId = snapshot.equippedBadgeId,
            itemId = itemId, expectedRevision = expectedRevision, committedRevision = checked(expectedRevision + 1) };
        snapshot.equippedBadgeId = itemId; snapshot.badgeEquipmentChanges.Add(receipt);
        Save(raw, snapshot); return CopyEquipment(receipt);
    }
    private static DeliveryBadgeEquipmentReceipt CopyEquipment(DeliveryBadgeEquipmentReceipt receipt)
        => receipt == null ? null : JsonUtility.FromJson<DeliveryBadgeEquipmentReceipt>(JsonUtility.ToJson(receipt));

    public DeliveryProgressToken BeginRun(Guid runId, string activityId, DeliveryProgressEntryKind kind)
    {
        if (runId == Guid.Empty ||
            !Enum.IsDefined(typeof(DeliveryProgressEntryKind), kind)) throw new ArgumentException("Invalid expedition context.");
        var snapshot = Read(out var raw); string id = runId.ToString("D");
        var record = snapshot.runs.Find(value => value.runId == id);
        if (record != null)
        {
            if (record.activityId != activityId || record.entryKind != kind || !CompatibleContract(record.contractHash))
                throw new InvalidOperationException("Run ID already belongs to another immutable context.");
            return Token(record);
        }
        if (activityId != config.mainActivityId && activityId != config.gridActivityId)
            throw new ArgumentException("Retired or unknown expedition activity cannot start a new run.");
        if (kind == DeliveryProgressEntryKind.Product && activityId == config.gridActivityId && !snapshot.gridUnlocked)
            throw new InvalidOperationException("Product grid expedition requires a saved main completion.");
        int roll = config.TotalWeight > 0 && activityId == config.gridActivityId && kind == DeliveryProgressEntryKind.Product ? draw(config.TotalWeight) : 0;
        if (!ValidRoll(config, roll)) throw new ArgumentOutOfRangeException(nameof(draw));
        record = new DeliveryProgressRunRecord { runId = id, activityId = activityId, entryKind = kind,
            dataVersion = config.dataVersion, contractHash = contractHash, configJson = configJson, roll = roll,
            productEligible = kind == DeliveryProgressEntryKind.Product, state = DeliveryProgressRunState.Exploring };
        snapshot.runs.Add(record); Save(raw, snapshot); return Token(record);
    }
    public void MarkSupervisorDefeated(DeliveryProgressToken token)
    {
        var snapshot = Read(out var raw); var record = Require(snapshot, token);
        if (record.state == DeliveryProgressRunState.Eligible) return;
        if (record.state != DeliveryProgressRunState.Exploring) throw new InvalidOperationException("Expedition is already terminal.");
        record.state = DeliveryProgressRunState.Eligible; Save(raw, snapshot);
    }
    public DeliveryProgressReceipt ConfirmCompletion(DeliveryProgressToken token)
        => Settle(token, DeliveryProgressRunState.Completed);
    public DeliveryProgressReceipt EndRun(DeliveryProgressToken token, DeliveryProgressRunState outcome)
    {
        if (outcome != DeliveryProgressRunState.Failed && outcome != DeliveryProgressRunState.Abandoned)
            throw new ArgumentException("EndRun accepts only Failed or Abandoned.");
        return Settle(token, outcome);
    }
    public DeliveryProgressReceipt Receipt(DeliveryProgressToken token)
        => Copy(Require(Read(out _), token).receipt);

    private DeliveryProgressReceipt Settle(DeliveryProgressToken token, DeliveryProgressRunState outcome)
    {
        var snapshot = Read(out var raw); var record = Require(snapshot, token);
        if (record.receipt != null)
        {
            if (record.state != outcome) throw new InvalidOperationException("One run can have only one terminal outcome.");
            return Copy(record.receipt);
        }
        if (outcome == DeliveryProgressRunState.Completed && record.state != DeliveryProgressRunState.Eligible)
            throw new InvalidOperationException("Completion requires supervisor defeat in this expedition.");
        var frozen = DeliveryProgression.Parse(record.configJson);
        if (outcome == DeliveryProgressRunState.Completed && record.productEligible && record.activityId == frozen.gridActivityId &&
            frozen.rewards.Length > 0 && record.contractHash != contractHash)
            throw new InvalidOperationException("Retired badge expedition must close without a new award; historical receipts remain readable.");
        var receipt = new DeliveryProgressReceipt { profileId = profileId, runId = record.runId, activityId = record.activityId,
            dataVersion = record.dataVersion, contractHash = record.contractHash, rewardTableVersion = frozen.rewardTableVersion,
            entryKind = record.entryKind, productEligible = record.productEligible, outcome = outcome };
        if (outcome == DeliveryProgressRunState.Completed && record.productEligible)
        {
            if (record.activityId == frozen.mainActivityId)
            {
                receipt.unlockId = frozen.unlockId; receipt.unlockGranted = !snapshot.gridUnlocked; snapshot.gridUnlocked = true;
            }
            else if (frozen.rewards.Length > 0)
            {
                receipt.itemId = frozen.SelectItem(record.roll); receipt.quantity = 1;
                var owned = snapshot.owned.Find(value => value.itemId == receipt.itemId);
                if (owned == null) { owned = new DeliveryBadgeOwnership { itemId = receipt.itemId }; snapshot.owned.Add(owned); }
                receipt.ownedBefore = owned.quantity; owned.quantity = checked(owned.quantity + 1); receipt.ownedAfter = owned.quantity;
            }
        }
        record.state = outcome; record.receipt = receipt;
        Save(raw, snapshot); // Ownership + final receipt + unlock are committed together, before returning success.
        return Copy(receipt);
    }
    private DeliveryProgressToken Token(DeliveryProgressRunRecord run)
        => new(profileId, run.runId, run.activityId, run.dataVersion, run.contractHash);
    private DeliveryProgressRunRecord Require(DeliveryProgressSnapshot snapshot, DeliveryProgressToken token)
    {
        var run = snapshot.runs.Find(value => value.runId == token.RunId);
        if (token.ProfileId != profileId || run == null || token.ActivityId != run.activityId || token.DataVersion != run.dataVersion ||
            token.ContractHash != run.contractHash || !CompatibleContract(run.contractHash))
            throw new InvalidOperationException("Stale, foreign or changed expedition context.");
        return run;
    }
    private DeliveryProgressSnapshot Read(out string raw)
    {
        raw = store.Read();
        var snapshot = raw == null ? new DeliveryProgressSnapshot { profileId = profileId, contractHash = contractHash } : JsonUtility.FromJson<DeliveryProgressSnapshot>(raw);
        // Additive CODE-041 compatibility: reading older snapshots has no write side effect.
        if (snapshot != null)
        {
            snapshot.equippedBadgeId ??= "";
            snapshot.badgeEquipmentChanges ??= new List<DeliveryBadgeEquipmentReceipt>();
        }
        Validate(snapshot); return snapshot;
    }
    private void Save(string expected, DeliveryProgressSnapshot snapshot)
    {
        snapshot.revision = checked(snapshot.revision + 1); Validate(snapshot);
        string next = JsonUtility.ToJson(snapshot); store.CompareExchange(expected, next);
        // A backend may have committed then thrown. Caller must reload/retry the SAME token;
        // the durable roll and final receipt make retries idempotent, including after process restart.
        if (store.Read() != next) throw new System.IO.IOException("Progress save could not be confirmed; reload and retry the same expedition.");
    }
    private void Validate(DeliveryProgressSnapshot snapshot)
    {
        if (snapshot == null || snapshot.schemaVersion != 1 || snapshot.profileId != profileId || !CompatibleContract(snapshot.contractHash) || snapshot.revision < 0 ||
            snapshot.owned == null || snapshot.runs == null) throw new ArgumentException("Invalid or foreign delivery progress snapshot.");
        var ids = new HashSet<string>(); var sums = new Dictionary<string, int>();
        var ownershipSteps = new HashSet<string>(); bool unlocked = false, productGrid = false; int unlockGrants = 0;
        foreach (var run in snapshot.runs)
        {
            if (run == null || run.finalReceipts == null || run.finalReceipts.Count > 1 ||
                !Guid.TryParseExact(run.runId, "D", out var id) || id == Guid.Empty || !ids.Add(run.runId) ||
                !Enum.IsDefined(typeof(DeliveryProgressRunState), run.state) || !Enum.IsDefined(typeof(DeliveryProgressEntryKind), run.entryKind))
                throw new ArgumentException("Invalid expedition ledger.");
            var frozen = DeliveryProgression.Parse(run.configJson);
            if (DeliveryProgressStore.Hash(run.configJson) != run.contractHash || !CompatibleContract(run.contractHash) || frozen.dataVersion != run.dataVersion ||
                run.activityId != frozen.mainActivityId && run.activityId != frozen.gridActivityId ||
                run.productEligible != (run.entryKind == DeliveryProgressEntryKind.Product) || !ValidRoll(frozen, run.roll))
                throw new ArgumentException("Invalid frozen expedition contract.");
            productGrid |= run.productEligible && run.activityId == frozen.gridActivityId;
            bool terminal = run.state == DeliveryProgressRunState.Completed || run.state == DeliveryProgressRunState.Failed || run.state == DeliveryProgressRunState.Abandoned;
            if (terminal != (run.receipt != null)) throw new ArgumentException("Receipt/terminal mismatch.");
            if (!terminal) continue;
            var receipt = run.receipt;
            bool completedProduct = run.state == DeliveryProgressRunState.Completed && run.productEligible;
            bool badge = completedProduct && run.activityId == frozen.gridActivityId && frozen.rewards.Length > 0;
            bool main = completedProduct && run.activityId == frozen.mainActivityId;
            if (receipt.profileId != profileId || receipt.runId != run.runId || receipt.activityId != run.activityId || receipt.dataVersion != run.dataVersion ||
                receipt.contractHash != run.contractHash || receipt.entryKind != run.entryKind || receipt.productEligible != run.productEligible ||
                receipt.outcome != run.state || receipt.rewardTableVersion != frozen.rewardTableVersion ||
                receipt.quantity != (badge ? 1 : 0) || (badge ? receipt.itemId != frozen.SelectItem(run.roll) || receipt.ownedBefore < 0 ||
                (long)receipt.ownedAfter != (long)receipt.ownedBefore + 1 : !string.IsNullOrEmpty(receipt.itemId) || receipt.ownedBefore != 0 || receipt.ownedAfter != 0) ||
                (main ? receipt.unlockId != frozen.unlockId : !string.IsNullOrEmpty(receipt.unlockId) || receipt.unlockGranted))
                throw new ArgumentException("Invalid final progress receipt.");
            unlocked |= main;
            if (receipt.unlockGranted) unlockGrants++;
            if (badge)
            {
                if (!ownershipSteps.Add(receipt.itemId + ":" + receipt.ownedBefore)) throw new ArgumentException("Duplicate ownership step.");
                sums[receipt.itemId] = checked((sums.TryGetValue(receipt.itemId, out int count) ? count : 0) + 1);
            }
        }
        ids.Clear();
        foreach (var item in snapshot.owned)
            if (item == null || string.IsNullOrWhiteSpace(item.itemId) || !ids.Add(item.itemId) || item.quantity <= 0 ||
                !sums.TryGetValue(item.itemId, out int count) || count != item.quantity) throw new ArgumentException("Ownership/receipt mismatch.");
        foreach (var run in snapshot.runs)
            if (run.receipt is { quantity: 1 } receipt && receipt.ownedAfter > sums[receipt.itemId]) throw new ArgumentException("Ownership steps have a gap.");
        if (sums.Count != snapshot.owned.Count || unlocked != snapshot.gridUnlocked || productGrid && !unlocked || unlockGrants != (unlocked ? 1 : 0))
            throw new ArgumentException("Unlock or ownership ledger mismatch.");
        ValidateEquipment(snapshot);
    }
    private void ValidateEquipment(DeliveryProgressSnapshot snapshot)
    {
        if (snapshot.badgeEquipmentChanges == null || snapshot.equippedBadgeId == null) throw new ArgumentException("Invalid badge slot ledger.");
        var ids = new HashSet<string>(); string previous = ""; long revision = 0;
        foreach (var receipt in snapshot.badgeEquipmentChanges)
        {
            if (receipt == null || !Guid.TryParseExact(receipt.requestId, "D", out var id) || id == Guid.Empty || !ids.Add(receipt.requestId) ||
                receipt.profileId != profileId || receipt.beforeItemId != previous || receipt.itemId == null ||
                receipt.expectedRevision < 0 || receipt.expectedRevision == long.MaxValue || receipt.committedRevision != receipt.expectedRevision + 1 ||
                receipt.committedRevision <= revision || receipt.committedRevision > snapshot.revision ||
                !string.IsNullOrEmpty(receipt.itemId) && (Array.Find(historicalRewards, value => value.itemId == receipt.itemId) == null ||
                !snapshot.owned.Exists(value => value.itemId == receipt.itemId && value.quantity > 0)))
                throw new ArgumentException("Invalid badge equipment approval receipt.");
            previous = receipt.itemId; revision = receipt.committedRevision;
        }
        if (snapshot.equippedBadgeId != previous) throw new ArgumentException("Badge slot does not match its final approval receipt.");
    }
    private static DeliveryProgressReceipt Copy(DeliveryProgressReceipt receipt)
        => receipt == null ? null : JsonUtility.FromJson<DeliveryProgressReceipt>(JsonUtility.ToJson(receipt));
    private bool CompatibleContract(string hash) => hash == contractHash || hash == legacyContractHash;
    private static bool ValidRoll(DeliveryProgression value, int roll)
        => roll >= 0 && (value.TotalWeight == 0 ? roll == 0 : roll < value.TotalWeight);
    private static int RandomRoll(int maximum)
    {
        using var random = RandomNumberGenerator.Create(); var bytes = new byte[4];
        uint limit = uint.MaxValue - uint.MaxValue % (uint)maximum, value;
        do { random.GetBytes(bytes); value = BitConverter.ToUInt32(bytes, 0); } while (value >= limit);
        return (int)(value % (uint)maximum);
    }
}
