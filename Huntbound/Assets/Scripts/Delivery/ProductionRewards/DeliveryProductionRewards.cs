using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Delivery.Redelivery;
using UnityEngine;

[Serializable] public sealed class DeliveryProductionRewardRarity
{
    public string id, name;
    public int weight;
}
[Serializable] public sealed class DeliveryProductionRewardPool
{
    public ActivityKind kind;
    public string[] definitionIds;
}
[Serializable] public sealed class DeliveryProductionRewardSettings
{
    public int schemaVersion;
    public string id, saveDirectory, weaponPreview, armorPreview, receiptFormat;
    public int[] tiers;
    public DeliveryProductionRewardRarity[] rarities;
    public DeliveryProductionRewardPool[] pools;
    public static DeliveryProductionRewardSettings Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/ProductionRewards/Rewards");
        if (asset == null) throw new ArgumentException("Missing Delivery/ProductionRewards/Rewards.");
        var value = JsonUtility.FromJson<DeliveryProductionRewardSettings>(asset.text);
        var production = DeliveryProductionEquipmentCatalog.Load();
        if (value != null) value.rarities = production.rarities.Select(r =>
            new DeliveryProductionRewardRarity { id = r.id, name = r.name, weight = r.dropWeight }).ToArray();
        value?.Validate();
        if (value == null) throw new ArgumentException("Invalid formal equipment rewards.");
        foreach (var pool in value.pools)
        {
            var expected = production.definitions.Where(d => pool.kind == ActivityKind.Redelivery ? d.slotId == "REM_HAND" : d.slotId == "REM_VEST" || d.slotId == "REM_GLOVES").Select(d => d.id);
            if (!new HashSet<string>(pool.definitionIds, StringComparer.Ordinal).SetEquals(expected))
                throw new ArgumentException("Formal reward pool must contain its registered equipment family exactly once.");
        }
        return value;
    }
    public void Validate()
    {
        if (schemaVersion != 1 || string.IsNullOrWhiteSpace(id) || tiers == null || tiers.Length == 0 ||
            tiers.Any(t => t < 1 || t > 3) || tiers.Distinct().Count() != tiers.Length ||
            rarities == null || rarities.Length == 0 || rarities.Any(r => r == null || string.IsNullOrWhiteSpace(r.id) || string.IsNullOrWhiteSpace(r.name) || r.weight <= 0) ||
            rarities.Select(r => r.id).Distinct().Count() != rarities.Length ||
            pools == null || pools.Length != 2 || pools.Any(p => p == null) || pools.Select(p => p.kind).Distinct().Count() != pools.Length ||
            pools.Any(p => p == null || p.kind != ActivityKind.Redelivery && p.kind != ActivityKind.B || p.definitionIds == null || p.definitionIds.Length == 0 ||
                p.definitionIds.Any(string.IsNullOrWhiteSpace) || p.definitionIds.Distinct().Count() != p.definitionIds.Length) ||
            string.IsNullOrWhiteSpace(saveDirectory) || Path.IsPathRooted(saveDirectory) || saveDirectory.Split('/', '\\').Any(p => p == "..") ||
            string.IsNullOrWhiteSpace(weaponPreview) || string.IsNullOrWhiteSpace(armorPreview) || string.IsNullOrWhiteSpace(receiptFormat))
            throw new ArgumentException("Invalid versioned formal equipment reward settings.");
        _ = rarities.Aggregate(0, (sum, r) => checked(sum + r.weight));
    }
}

[Serializable] public sealed class DeliveryProductionRewardReservation
{
    public string runId, catalogId, activityCatalogId, activityId, contractId, contractHash, requestId, definitionId, rarityId;
    public ActivityKind kind;
    public int contractVersion, tier, rarityRoll, definitionRoll;
}

// A new execution explicitly reserves its new reward before combat starts. Historical
// completion receipts never create reservations, including on result reopen/restart.
public sealed class DeliveryProductionRewardContext
{
    [Serializable] private sealed class Record
    {
        public int schemaVersion = 1;
        public string profileId, settingsId, settingsHash;
        public List<DeliveryProductionRewardReservation> reservations = new();
    }
    private readonly IDeliveryProgressStore store;
    private readonly DeliveryProductionRewardSettings settings;
    private readonly Func<int, int> next;
    private readonly Func<DeliveryGrowthSnapshot> legacy;
    private readonly Func<DeliveryEquipmentContext> equipment;
    private readonly string settingsHash;
    public string ProfileId { get; }
    public DeliveryProductionRewardContext(IDeliveryProgressStore store, DeliveryProductionRewardSettings settings,
        string profile, Func<DeliveryGrowthSnapshot> legacy, Func<DeliveryEquipmentContext> equipment, Func<int, int> next = null)
    {
        if (!GuidId(profile)) throw new ArgumentException("Explicit reward profile GUID required.");
        this.store = store ?? throw new ArgumentNullException(nameof(store));
        this.settings = Copy(settings ?? throw new ArgumentNullException(nameof(settings))); this.settings.Validate();
        this.legacy = legacy ?? throw new ArgumentNullException(nameof(legacy));
        this.equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        ProfileId = profile; settingsHash = DeliveryProgressStore.Hash(JsonUtility.ToJson(this.settings));
        var random = new System.Random(Guid.NewGuid().GetHashCode());
        this.next = next ?? (maximum => random.Next(maximum));
        Read(out _);
    }
    private static T Copy<T>(T value) where T : class => value == null ? null : JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
    private static bool GuidId(string value) => Guid.TryParseExact(value, "D", out var parsed) && parsed != Guid.Empty;
    private DeliveryProductionRewardPool Pool(ActivityKind kind) => settings.pools.Single(p => p.kind == kind);
    private DeliveryProductionRewardRarity Rarity(int roll)
    {
        int edge = 0;
        foreach (var rarity in settings.rarities)
        {
            edge = checked(edge + rarity.weight);
            if (roll >= 0 && roll < edge) return rarity;
        }
        throw new IOException("Reserved rarity roll is outside its frozen reward settings.");
    }
    private Record Read(out string raw)
    {
        raw = store.Read();
        Record record;
        if (raw == null) record = new Record { profileId = ProfileId, settingsId = settings.id, settingsHash = settingsHash };
        else
        {
            if (string.IsNullOrWhiteSpace(raw)) throw new IOException("Empty reward reservation is not an absent store.");
            try { record = JsonUtility.FromJson<Record>(raw); }
            catch (Exception error) { throw new IOException("Unreadable equipment reward reservations.", error); }
        }
        if (record == null || record.schemaVersion != 1 || record.profileId != ProfileId || record.settingsId != settings.id ||
            record.settingsHash != settingsHash || record.reservations == null) throw new IOException("Foreign/incompatible reward reservations; never reset.");
        var ids = new HashSet<string>(); var requests = new HashSet<string>();
        foreach (var item in record.reservations)
        {
            if (item == null || !GuidId(item.runId) || !GuidId(item.requestId) || !ids.Add(item.runId) || !requests.Add(item.requestId) ||
                item.kind != ActivityKind.Redelivery && item.kind != ActivityKind.B || !settings.tiers.Contains(item.tier) ||
                string.IsNullOrWhiteSpace(item.catalogId) || string.IsNullOrWhiteSpace(item.activityCatalogId) || string.IsNullOrWhiteSpace(item.activityId) || string.IsNullOrWhiteSpace(item.contractId) || item.contractVersion <= 0 ||
                item.contractHash == null || item.contractHash.Length != 64) throw new IOException("Invalid equipment reward reservation identity.");
            var pool = Pool(item.kind);
            if (item.definitionRoll < 0 || item.definitionRoll >= pool.definitionIds.Length || pool.definitionIds[item.definitionRoll] != item.definitionId ||
                Rarity(item.rarityRoll).id != item.rarityId) throw new IOException("Equipment reward selection differs from its frozen rolls.");
        }
        return record;
    }
    public IReadOnlyList<DeliveryProductionRewardReservation> Reservations => Read(out _).reservations.Select(Copy).ToArray();
    public DeliveryProductionRewardReservation Reserve(ActivityStamp stamp, DeliveryGrowthV2Snapshot registered)
    {
        if (stamp == null || stamp.profileId != ProfileId || stamp.domain != Code100.RecordDomain.Product || !GuidId(stamp.runId) ||
            !settings.tiers.Contains(stamp.tier) || stamp.kind != ActivityKind.Redelivery && stamp.kind != ActivityKind.B ||
            string.IsNullOrWhiteSpace(stamp.catalogId) || string.IsNullOrWhiteSpace(stamp.activityId) || string.IsNullOrWhiteSpace(stamp.contractId) || stamp.contractVersion <= 0 ||
            stamp.contractHash == null || stamp.contractHash.Length != 64) throw new ArgumentException("Validated new activity registration required.");
        if (registered == null || registered.profileId != ProfileId || string.IsNullOrWhiteSpace(registered.catalogId) || registered.runs == null || registered.receipts == null)
            throw new ArgumentException("The registered activity's validated source snapshot is required.");
        var sourceRun = registered.runs.SingleOrDefault(r => r.id == stamp.runId);
        if (sourceRun == null || sourceRun.contractHash != stamp.contractHash || DeliveryProgressStore.Hash(sourceRun.contractJson) != stamp.contractHash)
            throw new InvalidOperationException("Equipment reward requires the exact durable activity registration.");
        var sourceContract = JsonUtility.FromJson<DeliveryGrowthV2Contract>(sourceRun.contractJson);
        if (sourceContract == null || sourceContract.id != stamp.contractId || sourceContract.version != stamp.contractVersion ||
            sourceContract.tier != stamp.tier || sourceContract.activityId != stamp.activityId)
            throw new InvalidOperationException("Equipment reward registration differs from its frozen activity contract.");
        var record = Read(out var raw);
        var prior = record.reservations.SingleOrDefault(r => r.runId == stamp.runId);
        if (prior != null)
        {
            if (prior.catalogId != registered.catalogId || prior.activityCatalogId != stamp.catalogId || prior.activityId != stamp.activityId || prior.kind != stamp.kind || prior.tier != stamp.tier || prior.contractId != stamp.contractId ||
                prior.contractVersion != stamp.contractVersion || prior.contractHash != stamp.contractHash) throw new InvalidOperationException("Reward execution is already reserved differently.");
            return Copy(prior);
        }
        if (sourceRun.state != DeliveryGrowthV2RunState.Exploring || registered.receipts.Any(r => r.runId == stamp.runId))
            throw new InvalidOperationException("Only a newly registered exploration can reserve formal equipment.");
        var pool = Pool(stamp.kind);
        int rarityRoll = next(settings.rarities.Sum(r => r.weight));
        int definitionRoll = next(pool.definitionIds.Length);
        if (definitionRoll < 0 || definitionRoll >= pool.definitionIds.Length) throw new InvalidOperationException("Reward selection source returned an invalid draw.");
        var entry = new DeliveryProductionRewardReservation { runId = stamp.runId, catalogId = registered.catalogId, activityCatalogId = stamp.catalogId, activityId = stamp.activityId, kind = stamp.kind,
            contractId = stamp.contractId, contractVersion = stamp.contractVersion, contractHash = stamp.contractHash, tier = stamp.tier,
            requestId = Guid.NewGuid().ToString("D"), rarityRoll = rarityRoll, rarityId = Rarity(rarityRoll).id,
            definitionRoll = definitionRoll, definitionId = pool.definitionIds[definitionRoll] };
        record.reservations.Add(entry);
        string replacement = JsonUtility.ToJson(record);
        store.CompareExchange(raw, replacement);
        if (store.Read() != replacement) throw new IOException("Equipment reward reservation is unconfirmed; retry the same execution.");
        return Copy(entry);
    }
    // The caller supplies the activity's validated source snapshot, never a synthetic
    // completion or this sidecar's guessed success flag. GrantProduction is idempotent.
    public void Recover(DeliveryGrowthV2Snapshot source, ActivityKind kind)
    {
        if (source == null || source.profileId != ProfileId || source.receipts == null || source.runs == null)
            throw new InvalidOperationException("Validated same-profile activity snapshot required.");
        foreach (var reservation in Read(out _).reservations.Where(r => r.kind == kind))
        {
            if (source.catalogId != reservation.catalogId) throw new InvalidOperationException("Equipment reward source catalog differs from its pinned activity.");
            var receipt = source.receipts.SingleOrDefault(r => r.runId == reservation.runId);
            if (receipt == null) continue;
            if (receipt.profileId != ProfileId || receipt.id != reservation.runId || receipt.kind != DeliveryGrowthV2ReceiptKind.Settlement ||
                receipt.contractId != reservation.contractId || receipt.contractVersion != reservation.contractVersion ||
                receipt.contractHash != reservation.contractHash || receipt.tier != reservation.tier)
                throw new InvalidOperationException("Equipment reward source no longer matches its pinned execution.");
            var run = source.runs.SingleOrDefault(r => r.id == reservation.runId);
            if (run == null || run.receiptId != receipt.id || run.state != receipt.outcome || run.contractHash != reservation.contractHash ||
                DeliveryProgressStore.Hash(run.contractJson) != reservation.contractHash) throw new InvalidOperationException("Activity receipt is not terminal in its source ledger.");
            var contract = JsonUtility.FromJson<DeliveryGrowthV2Contract>(run.contractJson);
            if (contract == null || contract.activityId != reservation.activityId || contract.id != reservation.contractId ||
                contract.version != reservation.contractVersion || contract.tier != reservation.tier)
                throw new InvalidOperationException("Equipment reward activity differs from its original source contract.");
            if (receipt.outcome != DeliveryGrowthV2RunState.Completed) continue;
            if (!receipt.rewardGranted) throw new InvalidOperationException("Formal gear requires a successfully granted activity completion.");
            equipment().GrantProduction(Guid.Parse(reservation.requestId), SourceId(reservation), reservation.tier,
                reservation.rarityId, reservation.definitionId, legacy());
        }
    }
    private static string SourceId(DeliveryProductionRewardReservation reservation) => "formal-equipment/" + reservation.activityId + "/" + reservation.runId;
    public bool HasReservation(string runId) => Read(out _).reservations.Any(r => r.runId == runId);
    public string Preview(ActivityKind kind)
    {
        int total = settings.rarities.Sum(r => r.weight);
        string odds = string.Join(" / ", settings.rarities.Select(r => r.name + " " +
            (100.0 * r.weight / total).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "%"));
        return string.Format(kind == ActivityKind.Redelivery ? settings.weaponPreview : settings.armorPreview,
            Pool(kind).definitionIds.Length, odds);
    }
    public string ReceiptSummary(string runId)
    {
        var reservation = Read(out _).reservations.SingleOrDefault(r => r.runId == runId);
        if (reservation == null) return null;
        var owner = equipment();
        var receipt = owner.Receipt(Guid.Parse(reservation.requestId));
        if (receipt == null || receipt.itemIds == null || receipt.itemIds.Length != 1) return null;
        var definition = owner.ProductionCatalog.definitions.Single(d => d.id == reservation.definitionId);
        return string.Format(settings.receiptFormat, definition.name, reservation.tier,
            settings.rarities.Single(r => r.id == reservation.rarityId).name);
    }
}

public static class DeliveryProductionRewardProduct
{
    private static DeliveryProductionRewardContext current, test;
    private static DeliveryBakeryGrowthProductContext owner, testOwner;
    private static IDeliveryProgressStore testStore;
    private static Func<int, int> testRoll;
    private static bool Isolated => Application.isEditor && Application.dataPath.Replace('\\', '/').Contains("/evidence/");
    public static DeliveryProductionRewardContext CurrentOrNull
    {
        get
        {
            if (Isolated && test == null) return null;
            var growth = DeliveryBakeryGrowthProduct.Current;
            if (test != null)
            {
                if (growth.ProfileId != test.ProfileId) throw new InvalidOperationException("Formal reward test profile changed.");
                if (!ReferenceEquals(growth, testOwner))
                {
                    test = Create(growth, testStore, testRoll); testOwner = growth;
                }
                return test;
            }
            if (current == null || current.ProfileId != growth.ProfileId || !ReferenceEquals(owner, growth))
            {
                var settings = DeliveryProductionRewardSettings.Load();
                current = Create(growth, new DeliveryProgressStore(Path.Combine(Application.persistentDataPath,
                    settings.saveDirectory, growth.ProfileId + ".json")), null); owner = growth;
            }
            return current;
        }
    }
    private static DeliveryProductionRewardContext Create(DeliveryBakeryGrowthProductContext growth, IDeliveryProgressStore store, Func<int, int> roll) =>
        new(store, DeliveryProductionRewardSettings.Load(), growth.ProfileId, () => growth.Ledger.Snapshot,
            () => DeliveryEquipmentProduct.Current, roll);
    public static void OverrideForTests(IDeliveryProgressStore store, Func<int, int> next = null)
    {
        if (!Isolated) throw new InvalidOperationException("Formal reward test overrides require a dedicated evidence project.");
        var growth = DeliveryBakeryGrowthProduct.Current;
        test = Create(growth, store, next); testStore = store; testOwner = growth; testRoll = next;
    }
}
