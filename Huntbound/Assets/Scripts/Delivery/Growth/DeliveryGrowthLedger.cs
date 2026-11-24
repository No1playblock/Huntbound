using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public enum DeliveryGrowthRunState { Exploring, Eligible, Completed, Failed, Abandoned }
public enum DeliveryGrowthEntryKind { Product, Verification }

public readonly struct DeliveryGrowthToken
{
    public readonly string ProfileId, RunId, ContractHash;
    public DeliveryGrowthToken(string profileId, string runId, string contractHash)
    { ProfileId = profileId; RunId = runId; ContractHash = contractHash; }
}

[Serializable]
public sealed class DeliveryGrowthReceipt
{
    public string profileId, runId, activityId, contractHash, completionId, instanceId, equipmentId, materialId;
    public DeliveryGrowthRunState outcome;
    public bool firstGrant;
    public int equipmentQuantity, materialDelta, materialBefore, materialAfter;
    public long committedRevision;
    // INT-098 extension; all legacy absent fields remain zero/empty.
    public int mainRewardVersion;
    public string mainRewardHash;
    public int repeatMaterialDelta, repeatMaterialBefore, repeatMaterialAfter;
}

[Serializable]
public sealed class DeliveryGrowthRunRecord
{
    public string runId, activityId, contractHash;
    // Frozen at registration, never upgraded when an old active run is completed.
    public int mainRewardVersion;
    public string mainRewardHash;
    public DeliveryGrowthRunState state;
    public long createdRevision, eligibleRevision;
    // A list preserves an absent receipt under Unity JsonUtility (null nested objects do not).
    public List<DeliveryGrowthReceipt> finalReceipts = new();
    public DeliveryGrowthReceipt Receipt => finalReceipts == null || finalReceipts.Count == 0 ? null : finalReceipts[0];
}

[Serializable]
public sealed class DeliveryGrowthEquipment
{
    public string instanceId, definitionId, slotId, grantRunId, recipeId;
    public int recipeVersion;
    // Maintenance level belongs ONLY to the hand slot in the snapshot, never to this instance.
}

[Serializable]
public sealed class DeliveryGrowthEquipmentReceipt
{
    public string requestId, profileId, beforeInstanceId, instanceId;
    public long expectedRevision, committedRevision;
}

// Durable atomic hand maintenance, distinct from payout and equipment approvals.
[Serializable]
public sealed class DeliveryGrowthMaintenanceReceipt
{
    public string requestId, profileId, instanceId, slotId, recipeId, materialId, recipeHash;
    public int recipeVersion, expectedLevel, beforeLevel, afterLevel, cost, materialBefore, materialAfter;
    public int hpBonus;
    public long expectedRevision, committedRevision;
}

[Serializable]
public sealed class DeliveryGrowthSnapshot
{
    public int schemaVersion;
    public string profileId, contractJson, contractHash, firstGrantRunId, equippedHandInstanceId;
    public long revision;
    public int materialBalance, handMaintenanceLevel;
    public int repeatMaterialBalance;
    public List<DeliveryGrowthRunRecord> runs = new();
    public List<DeliveryGrowthEquipment> equipment = new();
    public List<DeliveryGrowthEquipmentReceipt> equipmentChanges = new();
    public List<DeliveryGrowthMaintenanceReceipt> maintenanceTransactions = new();
}

// Independent of gameplay, UI, PlayerPrefs, badge and central ledgers. The trusted gameplay
// adapter must report actual final-boss survival; a token is context binding, not anti-cheat.
public sealed class DeliveryGrowthLedger
{
    private readonly IDeliveryProgressStore store;
    private readonly DeliveryGrowthSettings settings;
    private readonly DeliveryMainRewardPolicy rewards;
    public DeliveryMainRewardPolicy RewardPolicy => rewards?.Copy();
    private readonly string profileId, configJson, contractHash;

    public DeliveryGrowthLedger(IDeliveryProgressStore store, DeliveryGrowthSettings settings, string profileId, DeliveryMainRewardPolicy rewards = null)
    {
        this.store = store ?? throw new ArgumentNullException(nameof(store));
        this.settings = DeliveryGrowthSettings.Parse(JsonUtility.ToJson(settings ?? throw new ArgumentNullException(nameof(settings))));
        this.profileId = Profile(profileId);
        this.rewards = rewards?.Copy();
        if (this.rewards != null)
        {
            foreach (var version in this.rewards.versions)
            {
                if (this.rewards.MaterialId(version.version) != this.settings.materialId)
                    throw new ArgumentException("Tutorial repeat reward must use its existing canonical maintenance material.");
                _ = this.rewards.Rule("MAIN_1_1", version.version);
            }
        }
        configJson = this.settings.PayoutContractJson(); contractHash = DeliveryProgressStore.Hash(configJson);
        Read(out _); // Read-only defaults, never silently reset corrupt/incompatible storage.
    }

    public static DeliveryProgressStore ForProfile(string profileId)
        => new(Path.Combine(Application.persistentDataPath, "DeliveryGrowth", "v1", Profile(profileId) + ".json"));

    private static string Profile(string id)
    {
        if (!Guid.TryParseExact(id, "D", out var value) || value == Guid.Empty)
            throw new ArgumentException("Growth profile must be a nonempty GUID in D format.");
        return id;
    }
    private static string Id(Guid id)
        => id != Guid.Empty ? id.ToString("D") : throw new ArgumentException("Missing request/run ID.");
    private static bool GuidId(string id) => Guid.TryParseExact(id, "D", out var parsed) && parsed != Guid.Empty;

    public DeliveryGrowthSnapshot Snapshot => Read(out _);
    public string MaintenanceRecipeHash => settings.MaintenanceContractHash();
    public DeliveryGrowthReceipt Receipt(DeliveryGrowthToken token) => Copy(Require(Read(out _), token).Receipt);
    public DeliveryGrowthEquipmentReceipt EquipmentReceipt(Guid requestId)
    {
        string id = Id(requestId);
        return Copy(Read(out _).equipmentChanges.Find(value => value.requestId == id));
    }

    public DeliveryGrowthMaintenanceReceipt MaintenanceReceipt(Guid requestId)
    {
        string id = Id(requestId);
        return Copy(Read(out _).maintenanceTransactions.Find(value => value.requestId == id));
    }

    // Only call after explicit approval in a trusted title/hub adapter, never from a battle.
    // Reuse every argument when resolving an unknown save outcome.
    public DeliveryGrowthMaintenanceReceipt MaintainHand(Guid requestId, string instanceId, string slotId,
        string recipeId, int recipeVersion, int expectedLevel, long expectedRevision, string recipeHash)
    {
        string id = Id(requestId);
        var snapshot = Read(out string raw);
        var prior = snapshot.maintenanceTransactions.Find(value => value.requestId == id);
        if (prior != null)
        {
            if (prior.instanceId != instanceId || prior.slotId != slotId || prior.recipeId != recipeId ||
                prior.recipeVersion != recipeVersion || prior.expectedLevel != expectedLevel || prior.expectedRevision != expectedRevision || prior.recipeHash != recipeHash)
                throw new InvalidOperationException("Maintenance request ID belongs to another approval.");
            return Copy(prior);
        }
        if (snapshot.equipmentChanges.Exists(value => value.requestId == id))
            throw new InvalidOperationException("Request ID belongs to equipment approval.");
        if (expectedRevision < 0 || expectedRevision != snapshot.revision || expectedLevel != snapshot.handMaintenanceLevel ||
            expectedLevel < 0 || expectedLevel >= settings.maximumHandLevel)
            throw new InvalidOperationException("Growth stage/revision changed or hand maintenance is already complete.");
        if (string.IsNullOrEmpty(instanceId) || instanceId != snapshot.equippedHandInstanceId ||
            !snapshot.equipment.Exists(value => value.instanceId == instanceId && value.slotId == slotId) ||
            slotId != settings.slotId || recipeId != settings.recipeId || recipeVersion != settings.recipeVersion ||
            recipeHash != MaintenanceRecipeHash || settings.firstMaintenanceHpBonus <= 0)
            throw new InvalidOperationException("Maintenance requires the owned equipped hand and the configured first recipe.");
        if (snapshot.materialBalance < settings.firstMaintenanceCost) throw new InvalidOperationException("Insufficient maintenance material.");
        var receipt = new DeliveryGrowthMaintenanceReceipt { requestId = id, profileId = profileId, instanceId = instanceId,
            slotId = slotId, recipeId = recipeId, recipeVersion = recipeVersion, materialId = settings.materialId, recipeHash = recipeHash,
            expectedLevel = expectedLevel, beforeLevel = expectedLevel, afterLevel = checked(expectedLevel + 1),
            cost = settings.firstMaintenanceCost, materialBefore = snapshot.materialBalance,
            materialAfter = checked(snapshot.materialBalance - settings.firstMaintenanceCost), hpBonus = settings.firstMaintenanceHpBonus,
            expectedRevision = expectedRevision, committedRevision = checked(snapshot.revision + 1) };
        snapshot.materialBalance = receipt.materialAfter; snapshot.handMaintenanceLevel = receipt.afterLevel;
        snapshot.maintenanceTransactions.Add(receipt); Save(raw, snapshot); return Copy(receipt);
    }

    public DeliveryGrowthToken BeginRun(Guid runId, string activityId, DeliveryGrowthEntryKind kind = DeliveryGrowthEntryKind.Product)
    {
        string id = Id(runId);
        if (activityId != settings.activityId || kind != DeliveryGrowthEntryKind.Product)
            throw new ArgumentException("Only the configured Product tutorial may bind this ledger; Verification must remain unbound.");
        var snapshot = Read(out string raw);
        var existing = snapshot.runs.Find(value => value.runId == id);
        if (existing != null) return Token(existing);
        var run = new DeliveryGrowthRunRecord { runId = id, activityId = activityId, contractHash = contractHash,
            state = DeliveryGrowthRunState.Exploring, createdRevision = checked(snapshot.revision + 1),
            mainRewardVersion = rewards?.currentVersion ?? 0,
            mainRewardHash = rewards == null ? "" : rewards.Hash(rewards.currentVersion) };
        snapshot.runs.Add(run); Save(raw, snapshot); return Token(run);
    }

    public void MarkEligible(DeliveryGrowthToken token)
    {
        var snapshot = Read(out string raw); var run = Require(snapshot, token);
        if (run.state == DeliveryGrowthRunState.Eligible) return;
        if (run.state != DeliveryGrowthRunState.Exploring) throw new InvalidOperationException("Tutorial is already terminal.");
        run.state = DeliveryGrowthRunState.Eligible; run.eligibleRevision = checked(snapshot.revision + 1);
        Save(raw, snapshot);
    }

    public DeliveryGrowthReceipt ConfirmDelivery(DeliveryGrowthToken token)
        => Settle(token, DeliveryGrowthRunState.Completed);

    public DeliveryGrowthReceipt EndRun(DeliveryGrowthToken token, DeliveryGrowthRunState outcome)
    {
        if (outcome != DeliveryGrowthRunState.Failed && outcome != DeliveryGrowthRunState.Abandoned)
            throw new ArgumentException("EndRun only accepts Failed/Abandoned.");
        return Settle(token, outcome);
    }

    private DeliveryGrowthReceipt Settle(DeliveryGrowthToken token, DeliveryGrowthRunState outcome)
    {
        var snapshot = Read(out string raw); var run = Require(snapshot, token);
        if (run.Receipt != null)
        {
            if (run.state != outcome) throw new InvalidOperationException("A run can have only one terminal outcome.");
            return Copy(run.Receipt);
        }
        if (outcome == DeliveryGrowthRunState.Completed ? run.state != DeliveryGrowthRunState.Eligible : run.state != DeliveryGrowthRunState.Exploring)
            throw new InvalidOperationException("Completion requires eligibility; eligible completion must be resolved before abandoning.");
        bool first = outcome == DeliveryGrowthRunState.Completed && snapshot.firstGrantRunId == "";
        // Read validated the frozen policy; same-run retry returns the original receipt above.
        int repeatDelta = !first && outcome == DeliveryGrowthRunState.Completed && run.mainRewardVersion > 0
            ? rewards.Rule("MAIN_1_1", run.mainRewardVersion).repeatQuantity : 0;
        var receipt = new DeliveryGrowthReceipt { profileId = profileId, runId = run.runId, activityId = settings.activityId,
            contractHash = contractHash, outcome = outcome, firstGrant = first,
            completionId = outcome == DeliveryGrowthRunState.Completed ? settings.completionId : "",
            instanceId = first ? run.runId : "", equipmentId = first ? settings.equipmentId : "", equipmentQuantity = first ? 1 : 0,
            materialId = first ? settings.materialId : "", materialDelta = first ? settings.firstMaterialQuantity : 0,
            materialBefore = snapshot.materialBalance, materialAfter = checked(snapshot.materialBalance + (first ? settings.firstMaterialQuantity : 0)),
            committedRevision = checked(snapshot.revision + 1),
            mainRewardVersion = run.mainRewardVersion, mainRewardHash = run.mainRewardHash ?? "",
            repeatMaterialDelta = repeatDelta,
            repeatMaterialBefore = run.mainRewardVersion == 0 ? 0 : snapshot.repeatMaterialBalance,
            repeatMaterialAfter = run.mainRewardVersion == 0 ? 0 : checked(snapshot.repeatMaterialBalance + repeatDelta) };
        if (first)
        {
            snapshot.firstGrantRunId = run.runId;
            snapshot.equipment.Add(new DeliveryGrowthEquipment { instanceId = run.runId, definitionId = settings.equipmentId,
                slotId = settings.slotId, grantRunId = run.runId, recipeId = settings.recipeId, recipeVersion = settings.recipeVersion });
        }
        snapshot.materialBalance = receipt.materialAfter;
        snapshot.repeatMaterialBalance = checked(snapshot.repeatMaterialBalance + receipt.repeatMaterialDelta);
        run.state = outcome; run.finalReceipts.Add(receipt);
        Save(raw, snapshot); return Copy(receipt);
    }

    public DeliveryGrowthEquipmentReceipt EquipHand(Guid requestId, string instanceId, long expectedRevision)
    {
        if (string.IsNullOrEmpty(instanceId)) throw new ArgumentException("Equip needs an owned instance; use UnequipHand to clear the slot.");
        return ChangeHand(requestId, instanceId, expectedRevision);
    }
    public DeliveryGrowthEquipmentReceipt UnequipHand(Guid requestId, long expectedRevision)
        => ChangeHand(requestId, "", expectedRevision);

    private DeliveryGrowthEquipmentReceipt ChangeHand(Guid requestId, string instanceId, long expectedRevision)
    {
        string id = Id(requestId);
        if (expectedRevision < 0) throw new ArgumentException("Invalid approval revision.");
        var snapshot = Read(out string raw);
        var prior = snapshot.equipmentChanges.Find(value => value.requestId == id);
        if (prior != null)
        {
            if (prior.instanceId != instanceId || prior.expectedRevision != expectedRevision)
                throw new InvalidOperationException("Request ID already belongs to another approval.");
            return Copy(prior); // Never replay an old equip over a newer unequip.
        }
        if (snapshot.maintenanceTransactions.Exists(value => value.requestId == id))
            throw new InvalidOperationException("Request ID belongs to maintenance approval.");
        if (expectedRevision != snapshot.revision) throw new InvalidOperationException("Growth changed; refresh and explicitly approve again.");
        if (instanceId != "" && !snapshot.equipment.Exists(value => value.instanceId == instanceId))
            throw new InvalidOperationException("Only a currently owned hand instance may be equipped.");
        if (snapshot.equippedHandInstanceId == instanceId) throw new InvalidOperationException("Hand slot already has that state.");
        var receipt = new DeliveryGrowthEquipmentReceipt { requestId = id, profileId = profileId, beforeInstanceId = snapshot.equippedHandInstanceId,
            instanceId = instanceId, expectedRevision = expectedRevision, committedRevision = checked(snapshot.revision + 1) };
        snapshot.equippedHandInstanceId = instanceId; snapshot.equipmentChanges.Add(receipt);
        Save(raw, snapshot); return Copy(receipt);
    }

    private DeliveryGrowthToken Token(DeliveryGrowthRunRecord run) => new(profileId, run.runId, run.contractHash);
    private DeliveryGrowthRunRecord Require(DeliveryGrowthSnapshot snapshot, DeliveryGrowthToken token)
    {
        var run = snapshot.runs.Find(value => value.runId == token.RunId);
        if (token.ProfileId != profileId || token.ContractHash != contractHash || run == null || run.contractHash != token.ContractHash)
            throw new InvalidOperationException("Foreign, stale or unknown growth token.");
        return run;
    }
    private static T Copy<T>(T value) where T : class
        => value == null ? null : JsonUtility.FromJson<T>(JsonUtility.ToJson(value));

    private DeliveryGrowthSnapshot Read(out string raw)
    {
        raw = store.Read();
        var snapshot = raw == null ? new DeliveryGrowthSnapshot { schemaVersion = 1, profileId = profileId,
            contractJson = configJson, contractHash = contractHash, firstGrantRunId = "", equippedHandInstanceId = "" } :
            JsonUtility.FromJson<DeliveryGrowthSnapshot>(raw);
        Validate(snapshot); return snapshot;
    }
    private void Save(string expected, DeliveryGrowthSnapshot snapshot)
    {
        snapshot.revision = checked(snapshot.revision + 1); Validate(snapshot);
        string next = JsonUtility.ToJson(snapshot);
        store.CompareExchange(expected, next);
        if (store.Read() != next) throw new IOException("Growth save outcome unconfirmed; reload/retry the SAME run or approval.");
    }

    private void Validate(DeliveryGrowthSnapshot snapshot)
    {
        if (snapshot == null || snapshot.schemaVersion != 1 || snapshot.profileId != profileId || snapshot.contractHash != contractHash ||
            snapshot.contractJson != configJson || snapshot.revision < 0 || snapshot.firstGrantRunId == null || snapshot.equippedHandInstanceId == null ||
            snapshot.runs == null || snapshot.equipment == null || snapshot.equipmentChanges == null || snapshot.maintenanceTransactions == null)
            throw new ArgumentException("Invalid, foreign or incompatible growth snapshot.");
        if (snapshot.handMaintenanceLevel < 0 || snapshot.handMaintenanceLevel > settings.maximumHandLevel ||
            snapshot.maintenanceTransactions.Count != snapshot.handMaintenanceLevel ||
            snapshot.maintenanceTransactions.Count == 1 && snapshot.maintenanceTransactions[0] == null)
            throw new ArgumentException("Invalid hand stage/maintenance count.");
        var ids = new HashSet<string>(); var revisions = new HashSet<long>();
        DeliveryGrowthReceipt first = null;
        foreach (var run in snapshot.runs)
        {
            if (run == null || !GuidId(run.runId) || !ids.Add(run.runId) || run.activityId != settings.activityId || run.contractHash != contractHash ||
                !Enum.IsDefined(typeof(DeliveryGrowthRunState), run.state) || run.finalReceipts == null || run.finalReceipts.Count > 1)
                throw new ArgumentException("Invalid tutorial run ledger.");
            ValidateMainRewardRun(run);
            Revision(revisions, run.createdRevision, snapshot.revision);
            bool eligible = run.state == DeliveryGrowthRunState.Eligible || run.state == DeliveryGrowthRunState.Completed;
            if (eligible)
            {
                if (run.eligibleRevision <= run.createdRevision) throw new ArgumentException("Invalid eligibility order.");
                Revision(revisions, run.eligibleRevision, snapshot.revision);
            }
            else if (run.eligibleRevision != 0) throw new ArgumentException("Unexpected eligibility record.");
            bool terminal = run.state == DeliveryGrowthRunState.Completed || run.state == DeliveryGrowthRunState.Failed || run.state == DeliveryGrowthRunState.Abandoned;
            if (terminal != (run.Receipt != null)) throw new ArgumentException("Growth receipt/state mismatch.");
            if (!terminal) continue;
            var receipt = run.Receipt;
            Revision(revisions, receipt.committedRevision, snapshot.revision);
            if (receipt.committedRevision <= (eligible ? run.eligibleRevision : run.createdRevision) || receipt.profileId != profileId ||
                receipt.runId != run.runId || receipt.activityId != settings.activityId || receipt.contractHash != contractHash || receipt.outcome != run.state ||
                receipt.completionId != (run.state == DeliveryGrowthRunState.Completed ? settings.completionId : ""))
                throw new ArgumentException("Invalid growth completion receipt.");
            if (receipt.firstGrant)
            {
                if (first != null || run.state != DeliveryGrowthRunState.Completed || receipt.instanceId != run.runId || receipt.equipmentId != settings.equipmentId ||
                    receipt.equipmentQuantity != 1 || receipt.materialId != settings.materialId || receipt.materialDelta != settings.firstMaterialQuantity ||
                    receipt.materialBefore != 0 || receipt.materialAfter != settings.firstMaterialQuantity)
                    throw new ArgumentException("Invalid or duplicate first grant.");
                first = receipt;
            }
            else if (receipt.instanceId != "" || receipt.equipmentId != "" || receipt.equipmentQuantity != 0 || receipt.materialId != "" || receipt.materialDelta != 0 ||
                receipt.materialBefore != receipt.materialAfter || receipt.materialBefore < 0)
                throw new ArgumentException("Non-first tutorial receipt granted inventory.");
        }
        var maintenance = snapshot.maintenanceTransactions.Count == 0 ? null : snapshot.maintenanceTransactions[0];
        if (snapshot.firstGrantRunId != (first?.runId ?? "") || snapshot.materialBalance !=
            (first == null ? 0 : settings.firstMaterialQuantity - (maintenance == null ? 0 : settings.firstMaintenanceCost)) ||
            snapshot.equipment.Count != (first == null ? 0 : 1)) throw new ArgumentException("Growth inventory/first grant mismatch.");
        foreach (var run in snapshot.runs)
        {
            var receipt = run.Receipt;
            if (receipt == null || receipt.firstGrant) continue;
            int expected = first != null && first.committedRevision < receipt.committedRevision ? settings.firstMaterialQuantity : 0;
            if (maintenance != null && maintenance.committedRevision < receipt.committedRevision) expected -= settings.firstMaintenanceCost;
            if (receipt.materialBefore != expected || run.state == DeliveryGrowthRunState.Completed && (first == null || receipt.committedRevision < first.committedRevision))
                throw new ArgumentException("Invalid material history or skipped first grant.");
        }
        if (first != null)
        {
            var item = snapshot.equipment[0];
            if (item == null || item.instanceId != first.instanceId || item.definitionId != settings.equipmentId || item.slotId != settings.slotId ||
                item.grantRunId != first.runId || item.recipeId != settings.recipeId || item.recipeVersion != settings.recipeVersion)
                throw new ArgumentException("Invalid owned tutorial instance.");
        }
        ids.Clear(); string equipped = ""; long previous = 0;
        foreach (var change in snapshot.equipmentChanges)
        {
            if (change == null || !GuidId(change.requestId) || !ids.Add(change.requestId) || change.profileId != profileId || change.beforeInstanceId != equipped ||
                change.instanceId == null || change.instanceId == equipped || change.expectedRevision < 0 || change.expectedRevision == long.MaxValue ||
                change.committedRevision != change.expectedRevision + 1 || change.committedRevision <= previous || first == null ||
                change.committedRevision <= first.committedRevision || change.instanceId != "" && change.instanceId != first.instanceId)
                throw new ArgumentException("Invalid explicit hand approval ledger.");
            Revision(revisions, change.committedRevision, snapshot.revision);
            equipped = change.instanceId; previous = change.committedRevision;
        }
        if (maintenance != null)
        {
            string atApproval = "";
            foreach (var change in snapshot.equipmentChanges)
                if (change.committedRevision < maintenance.committedRevision) atApproval = change.instanceId;
            if (!GuidId(maintenance.requestId) || !ids.Add(maintenance.requestId) || maintenance.profileId != profileId || first == null ||
                maintenance.instanceId != first.instanceId || atApproval != maintenance.instanceId ||
                maintenance.slotId != settings.slotId || maintenance.recipeId != settings.recipeId || maintenance.recipeVersion != settings.recipeVersion ||
                maintenance.materialId != settings.materialId || maintenance.expectedLevel != 0 || maintenance.beforeLevel != 0 ||
                maintenance.afterLevel != settings.maximumHandLevel || maintenance.cost != settings.firstMaintenanceCost ||
                maintenance.materialBefore != settings.firstMaterialQuantity || maintenance.materialAfter != settings.firstMaterialQuantity - settings.firstMaintenanceCost ||
                maintenance.hpBonus <= 0 || maintenance.hpBonus != settings.firstMaintenanceHpBonus || maintenance.recipeHash != MaintenanceRecipeHash || maintenance.expectedRevision < 0 ||
                maintenance.expectedRevision == long.MaxValue || maintenance.committedRevision != maintenance.expectedRevision + 1 ||
                maintenance.committedRevision <= first.committedRevision)
                throw new ArgumentException("Invalid maintenance receipt or equipped-hand history.");
            Revision(revisions, maintenance.committedRevision, snapshot.revision);
        }
        ValidateRepeatMaterialHistory(snapshot);
        if (snapshot.equippedHandInstanceId != equipped || revisions.Count != snapshot.revision)
            throw new ArgumentException("Hand state/revision ledger mismatch.");
    }
    private void ValidateMainRewardRun(DeliveryGrowthRunRecord run)
    {
        // Null is the JsonUtility default for strings that did not exist in old snapshots.
        if (run.mainRewardVersion < 0 || run.mainRewardVersion == 0 && !string.IsNullOrEmpty(run.mainRewardHash))
            throw new ArgumentException("Invalid tutorial repeat policy stamp.");
        if (run.mainRewardVersion == 0) return;
        if (rewards == null || run.mainRewardHash != rewards.Hash(run.mainRewardVersion) ||
            rewards.MaterialId(run.mainRewardVersion) != settings.materialId)
            throw new ArgumentException("Unknown or changed tutorial repeat policy; never reset or restamp the run.");
        _ = rewards.Rule("MAIN_1_1", run.mainRewardVersion);
    }

    private void ValidateRepeatMaterialHistory(DeliveryGrowthSnapshot snapshot)
    {
        if (snapshot.repeatMaterialBalance < 0) throw new ArgumentException("Negative tutorial repeat material balance.");
        int balance = 0;
        // A receipt's pre/post numbers describe commit order, not registration/list order.
        foreach (var run in snapshot.runs.Where(value => value.Receipt != null).OrderBy(value => value.Receipt.committedRevision))
        {
            var receipt = run.Receipt;
            if (receipt.mainRewardVersion != run.mainRewardVersion ||
                !string.Equals(receipt.mainRewardHash ?? "", run.mainRewardHash ?? "", StringComparison.Ordinal))
                throw new ArgumentException("Tutorial repeat receipt policy differs from its immutable run.");
            if (run.mainRewardVersion == 0)
            {
                if (receipt.repeatMaterialDelta != 0 || receipt.repeatMaterialBefore != 0 || receipt.repeatMaterialAfter != 0)
                    throw new ArgumentException("Legacy tutorial receipt cannot grant or describe new repeat currency.");
                continue;
            }
            int expected = run.state == DeliveryGrowthRunState.Completed && !receipt.firstGrant
                ? rewards.Rule("MAIN_1_1", run.mainRewardVersion).repeatQuantity : 0;
            int after = checked(balance + expected);
            if (receipt.repeatMaterialDelta != expected || receipt.repeatMaterialDelta < 0 ||
                receipt.firstGrant && receipt.repeatMaterialDelta != 0 ||
                receipt.repeatMaterialBefore != balance || receipt.repeatMaterialAfter != after)
                throw new ArgumentException("Invalid tutorial repeat receipt amount/order; original first reward stays separate.");
            balance = after;
        }
        if (snapshot.repeatMaterialBalance != balance)
            throw new ArgumentException("Tutorial repeat balance does not match committed repeat receipts.");
    }

    private static void Revision(HashSet<long> revisions, long revision, long maximum)
    {
        if (revision <= 0 || revision > maximum || !revisions.Add(revision)) throw new ArgumentException("Invalid/duplicate growth transaction revision.");
    }
}
