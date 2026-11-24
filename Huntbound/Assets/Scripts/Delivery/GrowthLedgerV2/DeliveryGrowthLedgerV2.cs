using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Isolated schema experiment. No v1 reader, profile route, first payout, UI or gameplay adapter.
public sealed class DeliveryGrowthLedgerV2
{
    private readonly IDeliveryGrowthV2Store store;
    private readonly DeliveryGrowthV2Catalog catalog;
    private readonly string profile;
    private sealed class Replay
    {
        public readonly Dictionary<string, int> balances = new(StringComparer.Ordinal), levels = new(StringComparer.Ordinal);
        public readonly Dictionary<string, DeliveryGrowthV2Item> equipment = new(StringComparer.Ordinal);
        public readonly Dictionary<string, DeliveryGrowthV2RunState> runs = new(StringComparer.Ordinal);
        public readonly HashSet<string> completed = new(StringComparer.Ordinal), claims = new(StringComparer.Ordinal);
    }
    [Serializable] private sealed class Projection
    {
        public List<DeliveryGrowthV2Balance> balances;
        public List<DeliveryGrowthV2Item> equipment;
        public List<DeliveryGrowthV2Slot> slots;
    }
    public DeliveryGrowthLedgerV2(IDeliveryGrowthV2Store store, DeliveryGrowthV2Catalog catalog, string profileId)
    {
        this.store = store ?? throw new ArgumentNullException(nameof(store));
        if (catalog == null) throw new ArgumentNullException(nameof(catalog));
        catalog.Validate(); this.catalog = DeliveryGrowthV2Catalog.Copy(catalog); this.catalog.Validate();
        if (!GuidId(profileId)) throw new ArgumentException("V2 profile requires a nonempty D-format GUID.");
        profile = profileId; Read(out _, out _);
    }
    private static bool GuidId(string value) => Guid.TryParseExact(value, "D", out var id) && id != Guid.Empty;
    private static string Id(Guid value) => value == Guid.Empty ? throw new ArgumentException("Missing V2 operation ID.") : value.ToString("D");
    private static T Copy<T>(T value) where T : class => DeliveryGrowthV2Catalog.Copy(value);
    private static string Json(object value) => JsonUtility.ToJson(value);
    private static string Hash(string value) => DeliveryGrowthV2Catalog.Hash(value);
    private DeliveryGrowthV2Contract FindContract(string id, int version)
        => Array.Find(catalog.contracts, value => value.id == id && value.version == version) ?? throw new ArgumentException("Unregistered V2 contract/version.");
    private DeliveryGrowthV2Recipe FindRecipe(string id, int version)
        => Array.Find(catalog.recipes, value => value.id == id && value.version == version) ?? throw new ArgumentException("Unregistered V2 recipe/version.");
    private DeliveryGrowthV2Contract Frozen(DeliveryGrowthV2Run run)
    {
        if (run == null || string.IsNullOrWhiteSpace(run.contractJson) || Hash(run.contractJson) != run.contractHash)
            throw new ArgumentException("Corrupt V2 frozen contract.");
        var value = JsonUtility.FromJson<DeliveryGrowthV2Contract>(run.contractJson);
        if (value == null || Json(FindContract(value.id, value.version)) != run.contractJson)
            throw new ArgumentException("V2 reader requires the unchanged archived contract version.");
        return value;
    }
    public DeliveryGrowthV2Snapshot Snapshot => Read(out _, out _);
    public int Balance(string itemId)
    {
        if (Array.IndexOf(catalog.materialIds, itemId) < 0) throw new ArgumentException("Unknown V2 material.");
        Read(out _, out var replay); return Get(replay.balances, itemId);
    }
    public bool HasCompletion(string id)
    {
        if (!Array.Exists(catalog.contracts, value => value.completionId == id && id != "")) throw new ArgumentException("Unknown V2 completion.");
        Read(out _, out var replay); return replay.completed.Contains(id);
    }
    public string RecipeHash(string recipeId, int version) => Hash(Json(FindRecipe(recipeId, version)));
    public bool CanEnter(string contractId, int version, int tier)
    {
        var contract = FindContract(contractId, version); Read(out _, out var replay);
        return contract.tier == tier && Array.TrueForAll(contract.requiresCompletions, replay.completed.Contains);
    }
    public DeliveryGrowthV2Receipt Receipt(Guid requestId)
    {
        string id = Id(requestId); return Copy(Read(out _, out _).receipts.Find(value => value.id == id));
    }
    public DeliveryGrowthV2Token BeginRun(Guid runId, string contractId, int version, int selectedTier)
    {
        string id = Id(runId); var contract = FindContract(contractId, version);
        var snapshot = Read(out string raw, out var replay);
        if (contract.tier != selectedTier) throw new ArgumentException("Selected tier differs from the registered V2 contract.");
        var existing = snapshot.runs.Find(value => value.id == id);
        if (existing != null)
        {
            if (existing.contractJson != Json(contract)) throw new InvalidOperationException("Run ID already binds another V2 contract.");
            return Token(existing);
        }
        if (snapshot.receipts.Exists(value => value.id == id)) throw new InvalidOperationException("Run ID already belongs to a V2 transaction.");
        if (!Array.TrueForAll(contract.requiresCompletions, replay.completed.Contains)) throw new InvalidOperationException("V2 test/catalog prerequisite is locked.");
        string json = Json(contract);
        var run = new DeliveryGrowthV2Run { id = id, contractJson = json, contractHash = Hash(json),
            createdRevision = checked(snapshot.revision + 1), state = DeliveryGrowthV2RunState.Exploring };
        snapshot.runs.Add(run); Save(raw, snapshot); return Token(run);
    }
    private DeliveryGrowthV2Token Token(DeliveryGrowthV2Run run) => new(profile, run.id, run.contractHash);
    private DeliveryGrowthV2Run Require(DeliveryGrowthV2Snapshot snapshot, DeliveryGrowthV2Token token)
    {
        var run = snapshot.runs.Find(value => value.id == token.RunId);
        if (token.ProfileId != profile || run == null || token.ContractHash != run.contractHash)
            throw new InvalidOperationException("Unknown, foreign or changed V2 token.");
        return run;
    }
    public void MarkEligible(DeliveryGrowthV2Token token)
    {
        var snapshot = Read(out string raw, out _); var run = Require(snapshot, token);
        if (run.state == DeliveryGrowthV2RunState.Eligible) return;
        if (run.state != DeliveryGrowthV2RunState.Exploring) throw new InvalidOperationException("V2 run is terminal.");
        run.state = DeliveryGrowthV2RunState.Eligible; run.eligibleRevision = checked(snapshot.revision + 1); Save(raw, snapshot);
    }
    public DeliveryGrowthV2Receipt Complete(DeliveryGrowthV2Token token) => Settle(token, DeliveryGrowthV2RunState.Completed);
    public DeliveryGrowthV2Receipt EndRun(DeliveryGrowthV2Token token, DeliveryGrowthV2RunState outcome)
    {
        if (outcome != DeliveryGrowthV2RunState.Failed && outcome != DeliveryGrowthV2RunState.Abandoned) throw new ArgumentException("Use Completed API for success.");
        return Settle(token, outcome);
    }
    internal DeliveryGrowthV2Receipt AbandonExploring(DeliveryGrowthV2Token token, long expectedRevision)
        => Settle(token, DeliveryGrowthV2RunState.Abandoned, expectedRevision);

    internal DeliveryGrowthV2Receipt CompleteEligible(DeliveryGrowthV2Token token, long expectedRevision)
        => Settle(token, DeliveryGrowthV2RunState.Completed, expectedRevision);

    private DeliveryGrowthV2Receipt Settle(DeliveryGrowthV2Token token, DeliveryGrowthV2RunState outcome, long? expectedRevision = null)
    {
        var snapshot = Read(out string raw, out var replay); var run = Require(snapshot, token);
        var expectedState = outcome == DeliveryGrowthV2RunState.Completed ? DeliveryGrowthV2RunState.Eligible : DeliveryGrowthV2RunState.Exploring;
        if (expectedRevision.HasValue && (snapshot.revision != expectedRevision.Value || run.state != expectedState))
            throw new InvalidOperationException("Interrupted execution changed before settlement.");
        if (run.receiptId != "")
        {
            var prior = snapshot.receipts.Find(value => value.id == run.receiptId);
            if (prior.outcome != outcome) throw new InvalidOperationException("V2 terminal outcome cannot change.");
            return Copy(prior);
        }
        var receipt = Settlement(replay, run, Frozen(run), outcome, checked(snapshot.revision + 1));
        run.state = outcome; run.receiptId = receipt.id; snapshot.receipts.Add(receipt); Project(snapshot, replay);
        Save(raw, snapshot); return Copy(receipt);
    }
    public DeliveryGrowthV2Receipt ApplyRecipe(Guid requestId, string instanceId, string recipeId, int version,
        int expectedLevel, long expectedRevision, string approvedRecipeHash)
    {
        string id = Id(requestId); var snapshot = Read(out string raw, out var replay);
        var prior = snapshot.receipts.Find(value => value.id == id);
        var recipe = FindRecipe(recipeId, version); string json = Json(recipe);
        if (approvedRecipeHash != Hash(json)) throw new InvalidOperationException("V2 approval recipe contents changed.");
        if (prior != null)
        {
            if (prior.kind != DeliveryGrowthV2ReceiptKind.Recipe || prior.instanceId != instanceId || prior.recipeJson != json ||
                prior.recipeHash != approvedRecipeHash || prior.expectedLevel != expectedLevel || prior.expectedRevision != expectedRevision)
                throw new InvalidOperationException("V2 request ID belongs to different approved contents.");
            return Copy(prior);
        }
        if (snapshot.runs.Exists(value => value.id == id)) throw new InvalidOperationException("V2 request ID already belongs to a run.");
        if (expectedRevision != snapshot.revision || expectedRevision < 0) throw new InvalidOperationException("Refresh V2 state and explicitly approve again.");
        var receipt = Recipe(replay, id, instanceId, recipe, expectedLevel, expectedRevision, checked(snapshot.revision + 1));
        snapshot.receipts.Add(receipt); Project(snapshot, replay); Save(raw, snapshot); return Copy(receipt);
    }
    private static int Get(Dictionary<string, int> values, string id) => values.TryGetValue(id, out int value) ? value : 0;
    private static DeliveryGrowthV2Change Change(Replay replay, string itemId, int delta)
    {
        int before = Get(replay.balances, itemId), after = checked(before + delta);
        if (after < 0) throw new InvalidOperationException("Insufficient V2 material balance.");
        replay.balances[itemId] = after;
        return new DeliveryGrowthV2Change { itemId = itemId, delta = delta, before = before, after = after };
    }
    private DeliveryGrowthV2Receipt Settlement(Replay replay, DeliveryGrowthV2Run run, DeliveryGrowthV2Contract contract,
        DeliveryGrowthV2RunState outcome, long revision)
    {
        if (outcome == DeliveryGrowthV2RunState.Completed ? replay.runs[run.id] != DeliveryGrowthV2RunState.Eligible :
            (outcome != DeliveryGrowthV2RunState.Failed && outcome != DeliveryGrowthV2RunState.Abandoned) || replay.runs[run.id] != DeliveryGrowthV2RunState.Exploring)
            throw new InvalidOperationException("V2 settlement requires actual eligibility; pending completion cannot be bypassed.");
        bool completed = outcome == DeliveryGrowthV2RunState.Completed;
        bool grant = completed && (contract.claimKey == "" || !replay.claims.Contains(contract.claimKey));
        var receipt = new DeliveryGrowthV2Receipt { id = run.id, runId = run.id, profileId = profile, kind = DeliveryGrowthV2ReceiptKind.Settlement,
            contractId = contract.id, contractVersion = contract.version, contractHash = run.contractHash, tier = contract.tier, outcome = outcome,
            completionId = completed ? contract.completionId : "", claimKey = completed ? contract.claimKey : "", rewardGranted = grant, committedRevision = revision };
        if (grant)
        {
            foreach (var amount in contract.materials) receipt.materials.Add(Change(replay, amount.itemId, amount.amount));
            for (int index = 0; index < contract.equipment.Length; index++)
            {
                var source = contract.equipment[index];
                string instance = new Guid(Hash(profile + ":" + run.id + ":" + run.contractHash + ":" + index).Substring(0, 32)).ToString("D");
                var item = new DeliveryGrowthV2Item { instanceId = instance, definitionId = source.definitionId, slotId = source.slotId,
                    tier = source.tier, rarityId = source.rarityId, receiptId = receipt.id };
                if (replay.equipment.ContainsKey(instance)) throw new ArgumentException("Duplicate V2 instance.");
                replay.equipment.Add(instance, item); receipt.equipment.Add(item);
            }
        }
        if (completed)
        {
            if (contract.claimKey != "") replay.claims.Add(contract.claimKey);
            if (contract.completionId != "") replay.completed.Add(contract.completionId);
        }
        replay.runs[run.id] = outcome; return receipt;
    }
    private DeliveryGrowthV2Receipt Recipe(Replay replay, string id, string instance, DeliveryGrowthV2Recipe recipe,
        int expectedLevel, long expectedRevision, long revision)
    {
        if (!replay.equipment.TryGetValue(instance ?? "", out var item) || item.definitionId != recipe.equipmentId || item.slotId != recipe.slotId ||
            Get(replay.levels, recipe.slotId) != recipe.fromLevel || expectedLevel != recipe.fromLevel || expectedRevision != revision - 1)
            throw new InvalidOperationException("V2 recipe ownership/slot/stage/approval mismatch.");
        string json = Json(recipe);
        var receipt = new DeliveryGrowthV2Receipt { id = id, profileId = profile, kind = DeliveryGrowthV2ReceiptKind.Recipe, instanceId = instance,
            recipeJson = json, recipeHash = Hash(json), expectedLevel = expectedLevel, beforeLevel = recipe.fromLevel, afterLevel = recipe.toLevel,
            expectedRevision = expectedRevision, committedRevision = revision };
        foreach (var cost in recipe.costs) receipt.materials.Add(Change(replay, cost.itemId, -cost.amount));
        replay.levels[recipe.slotId] = recipe.toLevel; return receipt;
    }
    private DeliveryGrowthV2Snapshot Read(out string raw, out Replay replay)
    {
        raw = store.Read();
        var snapshot = raw == null ? new DeliveryGrowthV2Snapshot { schemaVersion = 2, profileId = profile, catalogId = catalog.id } :
            JsonUtility.FromJson<DeliveryGrowthV2Snapshot>(raw);
        replay = Validate(snapshot); return snapshot;
    }
    private void Save(string expected, DeliveryGrowthV2Snapshot snapshot)
    {
        snapshot.revision = checked(snapshot.revision + 1); Validate(snapshot);
        string next = Json(snapshot); store.CompareExchange(expected, next);
        if (store.Read() != next) throw new IOException("V2 commit unconfirmed; query/retry the SAME operation ID.");
    }
    // Ordered replay validates history, prerequisites at entry time, every material row,
    // inventory and slot stage. A current balance cannot legitimise a forged old receipt.
    private Replay Validate(DeliveryGrowthV2Snapshot snapshot)
    {
        if (snapshot == null || snapshot.schemaVersion != 2 || snapshot.profileId != profile || snapshot.catalogId != catalog.id || snapshot.revision < 0 ||
            snapshot.runs == null || snapshot.receipts == null || snapshot.balances == null || snapshot.equipment == null || snapshot.slots == null)
            throw new ArgumentException("Unknown, foreign or incomplete V2 snapshot.");
        var replay = new Replay(); var events = new SortedDictionary<long, Action>();
        var runs = new Dictionary<string, DeliveryGrowthV2Run>(); var receiptIds = new HashSet<string>();
        Action<long, Action> add = (revision, action) =>
        {
            if (revision <= 0 || revision > snapshot.revision || events.ContainsKey(revision)) throw new ArgumentException("Invalid/duplicate V2 revision.");
            events.Add(revision, action);
        };
        foreach (var run in snapshot.runs)
        {
            if (run == null || !GuidId(run.id) || runs.ContainsKey(run.id) || !Enum.IsDefined(typeof(DeliveryGrowthV2RunState), run.state) || run.receiptId == null)
                throw new ArgumentException("Invalid/duplicate V2 run.");
            runs.Add(run.id, run); var frozen = Frozen(run);
            add(run.createdRevision, () =>
            {
                if (!Array.TrueForAll(frozen.requiresCompletions, replay.completed.Contains)) throw new ArgumentException("V2 run entered before its prerequisite.");
                replay.runs.Add(run.id, DeliveryGrowthV2RunState.Exploring);
            });
            bool eligible = run.state == DeliveryGrowthV2RunState.Eligible || run.state == DeliveryGrowthV2RunState.Completed;
            if (eligible)
            {
                if (run.eligibleRevision <= run.createdRevision) throw new ArgumentException("Invalid V2 eligibility ordering.");
                add(run.eligibleRevision, () => replay.runs[run.id] = DeliveryGrowthV2RunState.Eligible);
            }
            else if (run.eligibleRevision != 0) throw new ArgumentException("Unexpected V2 eligibility.");
            bool terminal = run.state == DeliveryGrowthV2RunState.Completed || run.state == DeliveryGrowthV2RunState.Failed || run.state == DeliveryGrowthV2RunState.Abandoned;
            if (terminal ? run.receiptId != run.id : run.receiptId != "") throw new ArgumentException("V2 terminal/receipt reference mismatch.");
        }
        long previous = 0;
        foreach (var receipt in snapshot.receipts)
        {
            if (receipt == null || !GuidId(receipt.id) || !receiptIds.Add(receipt.id) || receipt.profileId != profile ||
                !Enum.IsDefined(typeof(DeliveryGrowthV2ReceiptKind), receipt.kind) || receipt.materials == null || receipt.equipment == null || receipt.committedRevision <= previous)
                throw new ArgumentException("Invalid/duplicate/out-of-order V2 receipt.");
            previous = receipt.committedRevision;
            if (receipt.kind == DeliveryGrowthV2ReceiptKind.Settlement)
            {
                if (!runs.TryGetValue(receipt.runId ?? "", out var run) || receipt.id != run.receiptId || receipt.outcome != run.state ||
                    receipt.committedRevision <= Math.Max(run.createdRevision, run.eligibleRevision)) throw new ArgumentException("Invalid V2 settlement link/order.");
                var frozen = Frozen(run);
                add(receipt.committedRevision, () => SameReceipt(receipt, Settlement(replay, run, frozen, receipt.outcome, receipt.committedRevision)));
            }
            else
            {
                if (runs.ContainsKey(receipt.id) || string.IsNullOrWhiteSpace(receipt.recipeJson) || Hash(receipt.recipeJson) != receipt.recipeHash)
                    throw new ArgumentException("Invalid V2 recipe receipt identity/hash.");
                var recipe = JsonUtility.FromJson<DeliveryGrowthV2Recipe>(receipt.recipeJson);
                if (recipe == null || Json(FindRecipe(recipe.id, recipe.version)) != receipt.recipeJson) throw new ArgumentException("Missing/changed archived V2 recipe.");
                add(receipt.committedRevision, () => SameReceipt(receipt, Recipe(replay, receipt.id, receipt.instanceId, recipe,
                    receipt.expectedLevel, receipt.expectedRevision, receipt.committedRevision)));
            }
        }
        if (events.Count != snapshot.revision) throw new ArgumentException("V2 revision/history gap.");
        foreach (var action in events.Values) action();
        foreach (var run in snapshot.runs)
            if (replay.runs[run.id] != run.state || run.receiptId != "" && !receiptIds.Contains(run.receiptId)) throw new ArgumentException("V2 run terminal mismatch.");
        var projection = new DeliveryGrowthV2Snapshot(); Project(projection, replay);
        if (ProjectionJson(snapshot) != ProjectionJson(projection))
            throw new ArgumentException("V2 single balances/inventory/slot levels do not reconcile with receipts.");
        return replay;
    }
    private static void SameReceipt(DeliveryGrowthV2Receipt actual, DeliveryGrowthV2Receipt expected)
    {
        if (Json(actual) != Json(expected)) throw new ArgumentException("V2 receipt material/equipment/contract contents mismatch.");
    }
    private static string ProjectionJson(DeliveryGrowthV2Snapshot value)
        => Json(new Projection { balances = value.balances, equipment = value.equipment, slots = value.slots });
    private static void Project(DeliveryGrowthV2Snapshot snapshot, Replay replay)
    {
        snapshot.balances = new(); snapshot.equipment = new(); snapshot.slots = new();
        foreach (string id in Sorted(replay.balances.Keys)) snapshot.balances.Add(new DeliveryGrowthV2Balance { itemId = id, quantity = replay.balances[id] });
        foreach (string id in Sorted(replay.equipment.Keys)) snapshot.equipment.Add(Copy(replay.equipment[id]));
        foreach (string id in Sorted(replay.levels.Keys)) snapshot.slots.Add(new DeliveryGrowthV2Slot { slotId = id, level = replay.levels[id] });
    }
    private static List<string> Sorted(IEnumerable<string> keys) { var result = new List<string>(keys); result.Sort(StringComparer.Ordinal); return result; }
}
