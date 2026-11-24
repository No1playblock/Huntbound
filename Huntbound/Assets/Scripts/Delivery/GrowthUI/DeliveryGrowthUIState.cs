using System;
using System.IO;
using UnityEngine;

public enum DeliveryGrowthUIPage { Settlement, Inventory, Maintenance, Confirm }
public enum DeliveryGrowthUIAction { Complete, Equip, Unequip, Maintain, EquipSlot }

[Serializable]
public sealed class DeliveryGrowthUIApproval
{
    public DeliveryGrowthUIAction action;
    public string requestId, instanceId, slotId, recipeId, recipeHash, runId;
    public long expectedRevision;
    public int expectedLevel, recipeVersion;
    public bool syncLegacyHand;
    public long expectedLegacyRevision;
    // JsonUtility normalizes null inline objects into empty objects. A zero/one list
    // keeps the absent approval kind absent across durable save + process reload.
    public System.Collections.Generic.List<DeliveryEquipmentMaintenanceApproval> equipmentMaintenanceApprovals = new();
    public System.Collections.Generic.List<DeliveryMaterialMaintenanceApproval> legacyWalletApprovals = new();
    public DeliveryEquipmentMaintenanceApproval equipmentMaintenanceApproval
    {
        get => equipmentMaintenanceApprovals.Count == 1 ? equipmentMaintenanceApprovals[0] : null;
        set { equipmentMaintenanceApprovals.Clear(); if (value != null) equipmentMaintenanceApprovals.Add(value); }
    }
    public DeliveryMaterialMaintenanceApproval legacyWalletApproval
    {
        get => legacyWalletApprovals.Count == 1 ? legacyWalletApprovals[0] : null;
        set { legacyWalletApprovals.Clear(); if (value != null) legacyWalletApprovals.Add(value); }
    }
}

[Serializable]
public sealed class DeliveryGrowthUIContext
{
    public string profileId, contractHash, rewardRunId, selectedInstanceId, maintenanceReceiptId;
    public string equipmentMaintenanceReceiptId;
    public DeliveryGrowthUIPage page;
    public bool materials;
    public int inventoryPage;
    public float scrollY, settlementScrollY, inventoryScrollY, maintenanceScrollY;
    // Lists preserve absence with native Unity JsonUtility.
    public System.Collections.Generic.List<DeliveryGrowthUIApproval> pending = new();
}

// UI transaction coordinator. No Current singleton, store factory, auto payout, or auto equip.
// Persist ContextChanged before allowing the operation so callers can restore unknown outcomes.
public sealed class DeliveryGrowthUIState
{
    private readonly DeliveryGrowthLedger ledger;
    public DeliveryGrowthSettings Settings { get; }
    public DeliveryGrowthUIContext Context { get; private set; }
    public DeliveryGrowthSnapshot Snapshot { get; private set; }
    private DeliveryGrowthSnapshot legacySnapshot;
    public DeliveryEquipmentContext Equipment { get; }
    public bool EquipmentActive { get; private set; }
    public DeliveryGrowthReceipt Reward { get; private set; }
    public DeliveryGrowthMaintenanceReceipt Maintenance { get; private set; }
    public DeliveryEquipmentMaintenanceReceipt EquipmentMaintenance { get; private set; }
    public Func<DeliveryMaterialWalletSnapshot> MaterialWalletQuery { get; set; }
    public Func<DeliveryMaterialWallet> MaterialWalletProvider { get; set; }
    public bool ReadFailed { get; private set; }
    public string Notice { get; private set; } = "";
    public bool Locked => Context.pending.Count != 0;
    public Action<DeliveryGrowthUIContext> ContextChanged;
    public Action Changed;

    public DeliveryGrowthUIState(DeliveryGrowthLedger ledger, DeliveryGrowthSettings settings, DeliveryGrowthUIContext context = null,
        DeliveryEquipmentContext equipment = null)
    {
        this.ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
        Equipment = equipment;
        Settings = DeliveryGrowthSettings.Parse(JsonUtility.ToJson(settings));
        var snapshot = ledger.Snapshot;
        if (snapshot.contractJson != Settings.PayoutContractJson() || ledger.MaintenanceRecipeHash != Settings.MaintenanceContractHash())
            throw new ArgumentException("UI catalog must match the supplied ledger and recipe.");
        Context = context == null ? new DeliveryGrowthUIContext { profileId = snapshot.profileId, contractHash = snapshot.contractHash,
            page = DeliveryGrowthUIPage.Inventory } : Clone(context);
        if (Context.profileId != snapshot.profileId || Context.contractHash != snapshot.contractHash || Context.pending == null || Context.pending.Count > 1 ||
            !Enum.IsDefined(typeof(DeliveryGrowthUIPage), Context.page)) throw new ArgumentException("Foreign or invalid growth UI context.");
        if (Locked) { ValidateApproval(Context.pending[0]); Notice = "unknown"; }
        Refresh();
    }

    public DeliveryGrowthUIContext CaptureContext() => Clone(Context);
    private static T Clone<T>(T value) => JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
    private DeliveryGrowthToken Token(string run) => new(Context.profileId, run, Context.contractHash);
    private void Publish() { ContextChanged?.Invoke(CaptureContext()); Changed?.Invoke(); }
    public void Refresh()
    {
        try
        {
            legacySnapshot = ledger.Snapshot;
            // A profile with only its original weapon still needs the production slot
            // maintenance reader (+2..+5); ownership count does not select that reader.
            EquipmentActive = Equipment != null;
            Snapshot = EquipmentActive ? Equipment.Merge(legacySnapshot) : legacySnapshot;
            Reward = string.IsNullOrEmpty(Context.rewardRunId) ? null : ledger.Receipt(Token(Context.rewardRunId));
            Maintenance = string.IsNullOrEmpty(Context.maintenanceReceiptId) ? null : ledger.MaintenanceReceipt(Guid.Parse(Context.maintenanceReceiptId));
            EquipmentMaintenance = string.IsNullOrEmpty(Context.equipmentMaintenanceReceiptId) ? null :
                Equipment?.MaintenanceReceipt(Guid.Parse(Context.equipmentMaintenanceReceiptId));
            if (!Snapshot.equipment.Exists(item => item.instanceId == Context.selectedInstanceId))
                Context.selectedInstanceId = Snapshot.equippedHandInstanceId != "" ? Snapshot.equippedHandInstanceId : Snapshot.equipment.Count > 0 ? Snapshot.equipment[0].instanceId : "";
            ReadFailed = false;
        }
        catch (Exception error) when (DataError(error)) { Snapshot = null; Reward = null; Maintenance = null; EquipmentMaintenance = null; ReadFailed = true; }
        Publish();
    }
    private static bool DataError(Exception error) => error is IOException || error is ArgumentException || error is InvalidOperationException || error is OverflowException;
    public bool Navigate(DeliveryGrowthUIPage page, bool materials = false)
    {
        if (Locked || ReadFailed || !Enum.IsDefined(typeof(DeliveryGrowthUIPage), page)) return false;
        Context.page = page; Context.materials = materials;
        Context.scrollY = page == DeliveryGrowthUIPage.Settlement ? Context.settlementScrollY : page == DeliveryGrowthUIPage.Inventory ? Context.inventoryScrollY : Context.maintenanceScrollY;
        MaintenanceJustSaved = false;
        Notice = ""; Publish(); return true;
    }
    public bool Select(string instance)
    {
        if (Locked || ReadFailed || !Snapshot.equipment.Exists(item => item.instanceId == instance)) return false;
        if (Context.selectedInstanceId != instance) MaintenanceJustSaved = false;
        Context.selectedInstanceId = instance; Publish(); return true;
    }
    public void RememberScroll(float y)
    {
        Context.scrollY = y;
        if (Context.page == DeliveryGrowthUIPage.Settlement) Context.settlementScrollY = y;
        else if (Context.page == DeliveryGrowthUIPage.Inventory) Context.inventoryScrollY = y;
        else Context.maintenanceScrollY = y;
    }
    public bool MaintenanceJustSaved { get; private set; }
    public bool HasMaintenanceRecipe(string instanceId)
    {
        if (ReadFailed) return false;
        var item = Snapshot.equipment.Find(value => value.instanceId == instanceId);
        return item != null && (Equipment?.ProductionCatalog != null
            ? item.slotId == Settings.slotId || item.slotId == "REM_VEST" || item.slotId == "REM_GLOVES"
            : legacySnapshot.equipment.Exists(value => value.instanceId == instanceId));
    }
    public int MaintenanceLevelFor(string instanceId)
    {
        var item = Snapshot?.equipment.Find(value => value.instanceId == instanceId);
        return item == null ? 0 : Equipment != null ? Equipment.MaintenanceLevel(item.slotId, legacySnapshot) :
            item.slotId == Settings.slotId ? Snapshot.handMaintenanceLevel : 0;
    }
    public int MaximumMaintenanceLevel => Equipment?.MaximumMaintenanceLevel ?? Settings.maximumHandLevel;
    public bool UsesLegacyFirstMaintenance(string instanceId) => legacySnapshot.handMaintenanceLevel == 0 &&
        legacySnapshot.equipment.Exists(item => item.instanceId == instanceId) && MaintenanceLevelFor(instanceId) == 0;
    public DeliveryEquipmentMaintenanceCost MaintenanceCostFor(string instanceId)
    {
        if (!HasMaintenanceRecipe(instanceId) || MaintenanceLevelFor(instanceId) >= MaximumMaintenanceLevel)
            return new DeliveryEquipmentMaintenanceCost { commonCost = 0, specialCost = 0, specialId = "" };
        if (UsesLegacyFirstMaintenance(instanceId)) return new DeliveryEquipmentMaintenanceCost
            { commonCost = Settings.firstMaintenanceCost, specialCost = 0, specialId = "" };
        return Equipment.CostFor(Snapshot.equipment.Find(item => item.instanceId == instanceId).slotId,
            MaintenanceLevelFor(instanceId) + 1);
    }
    public long ReadMaintenanceBalance() => MaterialWalletQuery?.Invoke().Balance(Settings.materialId) ?? ledger.Snapshot.materialBalance;

    public bool IsMaintenanceItemEquipped(string instanceId)
    {
        var item = Snapshot?.equipment.Find(value => value.instanceId == instanceId);
        return item != null && EquippedForSlot(item.slotId) == instanceId &&
            (!UsesLegacyFirstMaintenance(instanceId) || instanceId == legacySnapshot.equippedHandInstanceId);
    }

    public bool CanMaintain
    {
        get
        {
            if (Locked || !HasMaintenanceRecipe(Context.selectedInstanceId) ||
                !IsMaintenanceItemEquipped(Context.selectedInstanceId) ||
                MaintenanceLevelFor(Context.selectedInstanceId) >= MaximumMaintenanceLevel) return false;
            var cost = MaintenanceCostFor(Context.selectedInstanceId);
            var wallet = MaterialWalletQuery?.Invoke();
            if (!UsesLegacyFirstMaintenance(Context.selectedInstanceId) && wallet == null) return false;
            return (wallet?.Balance(Settings.materialId) ?? Snapshot.materialBalance) >= cost.commonCost &&
                (cost.specialCost == 0 || wallet != null && wallet.Balance(cost.specialId) >= cost.specialCost);
        }
    }

    public void Complete()
    {
        if (Locked || ReadFailed || string.IsNullOrEmpty(Context.rewardRunId)) return;
        Start(new DeliveryGrowthUIApproval { action = DeliveryGrowthUIAction.Complete, runId = Context.rewardRunId });
    }
    public void Equip(bool remove = false)
    {
        if (Locked || ReadFailed || Context.selectedInstanceId == "") return;
        if (EquipmentActive)
        {
            var item = Snapshot.equipment.Find(value => value.instanceId == Context.selectedInstanceId);
            if (item == null) return;
            Start(new DeliveryGrowthUIApproval { action = DeliveryGrowthUIAction.EquipSlot,
                requestId = Guid.NewGuid().ToString("D"), slotId = item.slotId,
                instanceId = remove ? "" : item.instanceId, expectedRevision = Equipment.Snapshot.revision,
                syncLegacyHand = legacySnapshot.equipment.Exists(value => value.instanceId == item.instanceId),
                expectedLegacyRevision = legacySnapshot.revision });
            return;
        }
        Start(new DeliveryGrowthUIApproval { action = remove ? DeliveryGrowthUIAction.Unequip : DeliveryGrowthUIAction.Equip,
            requestId = Guid.NewGuid().ToString("D"), instanceId = remove ? "" : Context.selectedInstanceId, expectedRevision = Snapshot.revision });
    }
    public void Maintain()
    {
        DeliveryGrowthUIApproval approval;
        try { approval = PrepareMaintenanceApproval(); }
        catch (IOException)
        {
            // Preparation has not persisted an approval or submitted any transaction.
            // Keep the target and show the read problem without fabricating a pending request.
            Notice = "readError"; Context.page = DeliveryGrowthUIPage.Maintenance; Changed?.Invoke(); return;
        }
        catch (Exception error) when (error is InvalidOperationException || error is ArgumentException || error is OverflowException)
        {
            Notice = "conflict"; Context.page = DeliveryGrowthUIPage.Maintenance; Refresh(); return;
        }
        if (approval != null) Start(approval);
    }
    private DeliveryGrowthUIApproval PrepareMaintenanceApproval()
    {
        if (!CanMaintain || Context.page != DeliveryGrowthUIPage.Confirm) return null;
        if (!UsesLegacyFirstMaintenance(Context.selectedInstanceId))
        {
            var item = Snapshot.equipment.Find(value => value.instanceId == Context.selectedInstanceId);
            var request = Guid.NewGuid();
            var approval = Equipment.PrepareMaintenance(request, item.slotId, legacySnapshot, MaterialWalletQuery());
            return new DeliveryGrowthUIApproval { action = DeliveryGrowthUIAction.Maintain, requestId = approval.requestId,
                instanceId = approval.instanceId, slotId = approval.slotId, expectedLevel = approval.expectedLevel,
                expectedRevision = approval.expectedRevision, equipmentMaintenanceApproval = approval };
        }
        var legacyRequest = Guid.NewGuid();
        var walletApproval = MaterialWalletProvider?.Invoke().PrepareHandMaintenance(legacyRequest);
        return new DeliveryGrowthUIApproval { action = DeliveryGrowthUIAction.Maintain, requestId = legacyRequest.ToString("D"),
            instanceId = Context.selectedInstanceId, slotId = Settings.slotId, recipeId = Settings.recipeId, recipeVersion = Settings.recipeVersion,
            recipeHash = ledger.MaintenanceRecipeHash, expectedLevel = Snapshot.handMaintenanceLevel, expectedRevision = Snapshot.revision,
            legacyWalletApproval = walletApproval };
    }
    private void Start(DeliveryGrowthUIApproval approval)
    {
        ValidateApproval(approval); Context.pending.Add(approval);
        MaintenanceJustSaved = false;
        // Persist the exact approval before submitting. Synchronous equip changes only
        // redraw on the result, including an unresolved request if the write fails.
        if (approval.action is DeliveryGrowthUIAction.Equip or DeliveryGrowthUIAction.Unequip or DeliveryGrowthUIAction.EquipSlot)
            ContextChanged?.Invoke(CaptureContext());
        else Publish();
        ExecutePending();
    }
    private void ValidateApproval(DeliveryGrowthUIApproval approval)
    {
        if (approval == null || !Enum.IsDefined(typeof(DeliveryGrowthUIAction), approval.action)) throw new ArgumentException("Invalid pending action.");
        if (approval.equipmentMaintenanceApprovals == null || approval.legacyWalletApprovals == null ||
            approval.equipmentMaintenanceApprovals.Count > 1 || approval.legacyWalletApprovals.Count > 1 ||
            approval.equipmentMaintenanceApprovals.Count + approval.legacyWalletApprovals.Count > 1 ||
            approval.equipmentMaintenanceApprovals.Exists(item => item == null) || approval.legacyWalletApprovals.Exists(item => item == null))
            throw new ArgumentException("Ambiguous or invalid pending maintenance approval kinds.");
        if (approval.legacyWalletApproval != null && (approval.action != DeliveryGrowthUIAction.Maintain ||
            approval.equipmentMaintenanceApproval != null || approval.legacyWalletApproval.requestId != approval.requestId ||
            approval.legacyWalletApproval.InstanceId != approval.instanceId || approval.legacyWalletApproval.SlotId != approval.slotId ||
            approval.legacyWalletApproval.RecipeId != approval.recipeId || approval.legacyWalletApproval.RecipeHash != approval.recipeHash ||
            approval.legacyWalletApproval.ExpectedLevel != approval.expectedLevel ||
            approval.legacyWalletApproval.ExpectedRevision != approval.expectedRevision))
            throw new ArgumentException("Changed first maintenance wallet approval.");
        if (approval.equipmentMaintenanceApproval != null)
        {
            var maintenance = approval.equipmentMaintenanceApproval;
            if (approval.action != DeliveryGrowthUIAction.Maintain || Equipment == null ||
                !Guid.TryParseExact(approval.requestId, "D", out var maintenanceId) || maintenanceId == Guid.Empty ||
                maintenance.requestId != approval.requestId || maintenance.slotId != approval.slotId ||
                maintenance.instanceId != approval.instanceId || maintenance.expectedLevel != approval.expectedLevel ||
                maintenance.expectedRevision != approval.expectedRevision)
                throw new ArgumentException("Invalid equipment maintenance approval identity.");
            return;
        }
        if (approval.action == DeliveryGrowthUIAction.EquipSlot)
        {
            if (Equipment == null || !Guid.TryParseExact(approval.requestId, "D", out var slotRequest) || slotRequest == Guid.Empty ||
                approval.expectedRevision < 0 || string.IsNullOrEmpty(approval.slotId) || approval.instanceId == null ||
                approval.syncLegacyHand && (approval.slotId != Settings.slotId || approval.expectedLegacyRevision < 0 ||
                    approval.instanceId != "" && !ledger.Snapshot.equipment.Exists(item => item.instanceId == approval.instanceId)))
                throw new ArgumentException("Invalid equipment slot approval.");
            return;
        }
        if (approval.action == DeliveryGrowthUIAction.Complete)
        {
            if (!Guid.TryParse(approval.runId, out var run) || run == Guid.Empty || approval.runId != Context.rewardRunId)
                throw new ArgumentException("Pending completion must use the original reward run.");
        }
        else if (!Guid.TryParse(approval.requestId, out var request) || request == Guid.Empty || approval.expectedRevision < 0 ||
            approval.action == DeliveryGrowthUIAction.Equip && string.IsNullOrEmpty(approval.instanceId) ||
            approval.action == DeliveryGrowthUIAction.Unequip && approval.instanceId != "" ||
            approval.action == DeliveryGrowthUIAction.Maintain && (approval.instanceId == null || approval.slotId != Settings.slotId ||
                approval.recipeId != Settings.recipeId || approval.recipeVersion != Settings.recipeVersion || approval.recipeHash != ledger.MaintenanceRecipeHash))
            throw new ArgumentException("Invalid or changed pending growth approval.");
    }
    public void Recover() { if (Locked) ExecutePending(); else Refresh(); }
    private void ExecutePending()
    {
        var approval = Context.pending[0];
        // If even reading is broken, retain the original request and block other actions.
        try { _ = ledger.Snapshot; }
        catch (Exception error) when (DataError(error)) { ReadFailed = true; Notice = "readError"; Publish(); return; }
        try
        {
            switch (approval.action)
            {
                case DeliveryGrowthUIAction.EquipSlot:
                    // Retain first-weapon maintenance's original equip authority. Both exact
                    // approvals are pinned in the durable UI context before either store runs.
                    if (approval.syncLegacyHand && (ledger.EquipmentReceipt(Guid.Parse(approval.requestId)) != null ||
                        ledger.Snapshot.equippedHandInstanceId != approval.instanceId))
                    {
                        if (approval.instanceId == "") ledger.UnequipHand(Guid.Parse(approval.requestId), approval.expectedLegacyRevision);
                        else ledger.EquipHand(Guid.Parse(approval.requestId), approval.instanceId, approval.expectedLegacyRevision);
                    }
                    Equipment.Equip(Guid.Parse(approval.requestId), approval.slotId, approval.instanceId,
                        approval.expectedRevision, ledger.Snapshot); break;
                case DeliveryGrowthUIAction.Complete: ledger.ConfirmDelivery(Token(approval.runId)); break;
                case DeliveryGrowthUIAction.Equip: ledger.EquipHand(Guid.Parse(approval.requestId), approval.instanceId, approval.expectedRevision); break;
                case DeliveryGrowthUIAction.Unequip: ledger.UnequipHand(Guid.Parse(approval.requestId), approval.expectedRevision); break;
                case DeliveryGrowthUIAction.Maintain:
                    if (approval.equipmentMaintenanceApproval != null)
                    {
                        if (MaterialWalletQuery == null) throw new IOException("The original material wallet is unavailable.");
                        var equipmentReceipt = Equipment.Maintain(approval.equipmentMaintenanceApproval,
                            ledger.Snapshot, MaterialWalletQuery());
                        Context.equipmentMaintenanceReceiptId = equipmentReceipt.requestId;
                        Context.maintenanceReceiptId = "";
                        Context.page = DeliveryGrowthUIPage.Maintenance;
                        break;
                    }
                    var receipt = approval.legacyWalletApproval != null
                        ? (MaterialWalletProvider?.Invoke() ?? throw new IOException("The original first maintenance wallet is unavailable."))
                            .MaintainHand(approval.legacyWalletApproval)
                        : MaterialWalletProvider != null
                            ? MaterialWalletProvider().MaintainHandLegacy(Guid.Parse(approval.requestId), approval.instanceId, approval.slotId,
                                approval.recipeId, approval.recipeVersion, approval.expectedLevel, approval.expectedRevision, approval.recipeHash)
                            : Equipment?.ProductionCatalog != null
                                ? throw new IOException("The original first maintenance wallet is unavailable.")
                                : ledger.MaintainHand(Guid.Parse(approval.requestId), approval.instanceId, approval.slotId, approval.recipeId,
                                    approval.recipeVersion, approval.expectedLevel, approval.expectedRevision, approval.recipeHash);
                    Context.maintenanceReceiptId = receipt.requestId; Context.equipmentMaintenanceReceiptId = "";
                    Context.page = DeliveryGrowthUIPage.Maintenance; break;
            }
            Context.pending.Clear();
            MaintenanceJustSaved = approval.action == DeliveryGrowthUIAction.Maintain;
            Notice = "saved";
            Refresh();
        }
        catch (IOException) { Notice = "unknown"; Publish(); }
        catch (Exception error) when (error is InvalidOperationException || error is ArgumentException || error is OverflowException)
        {
            // The ledger's validated semantic rejection precedes mutation. Do not auto-approve
            // a fresh request/revision. Show latest state and require another explicit approval.
            Context.pending.Clear(); Context.page = Context.page == DeliveryGrowthUIPage.Confirm ? DeliveryGrowthUIPage.Maintenance : Context.page;
            Notice = "conflict"; Refresh();
        }
    }

    public string EquippedForSlot(string slot) => EquipmentActive ? Equipment.Equipped(slot, legacySnapshot) :
        slot == Settings.slotId ? Snapshot.equippedHandInstanceId : "";
    public DeliveryEquipmentDefinition EquipmentDefinition(string instance) => Equipment?.DefinitionFor(instance, legacySnapshot);
    public DeliveryEquipmentStats EquipmentStats(string preview = null) => Equipment.Stats(legacySnapshot, preview);
}
