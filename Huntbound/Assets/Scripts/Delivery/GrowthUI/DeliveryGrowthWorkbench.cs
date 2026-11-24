using System;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryGrowthScreen
{
    VisualElement workbenchConfirm;
    bool workbenchConfirmOpen;
    string workbenchApprovalItem;
    int workbenchApprovalLevel;
    float workbenchTargetScrollY;
    bool ShowMaintenanceResult => (State.Maintenance != null || State.EquipmentMaintenance != null) && State.MaintenanceJustSaved;
    int ResultBeforeLevel => State.EquipmentMaintenance?.previousLevel ?? State.Maintenance.beforeLevel;
    int ResultAfterLevel => State.EquipmentMaintenance?.level ?? State.Maintenance.afterLevel;
    string ResultSlot => State.EquipmentMaintenance?.slotId ?? State.Maintenance.slotId;
    string MaterialName(string id) => T(id == DeliveryMaterialWallet.ReinforcementFabric ? "fabric" :
        id == "REM_POSTMARK_ALLOY" ? "alloy" : "part");
    long SpecialBalance(string id) => string.IsNullOrEmpty(id) ? 0 :
        State.MaterialWalletQuery?.Invoke().Balance(id) ?? 0;
    string WorkbenchResultSummary(long commonBalance)
    {
        var result = State.EquipmentMaintenance;
        return result == null ? T("walletSuccess", ResultBeforeLevel, ResultAfterLevel, commonBalance) :
            T("equipmentWalletSuccess", ResultBeforeLevel, ResultAfterLevel, commonBalance,
                MaterialName(result.specialId), SpecialBalance(result.specialId));
    }

    void UpdateWorkbenchCanvas(bool workbench, bool waiting)
    {
        workbenchConfirm?.RemoveFromHierarchy();
        workbenchConfirm = null;
        bool hadPresentation = Root.ClassListContains("growth-workbench") || Root.ClassListContains("growth-common-wait");
        bool openModal = workbench && workbenchConfirmOpen;
        body.SetEnabled(!openModal);
        tabs.SetEnabled(!openModal);
        actions.SetEnabled(!openModal);
        Root.EnableInClassList("growth-workbench", workbench);
        Root.EnableInClassList("growth-common-wait", waiting);
        if (!workbench) workbenchConfirmOpen = false;
        if (workbench || waiting)
        {
            string art = workbench ? "int076-upgrade-workshop" : "int076-common-wait-scene";
            DeliveryUiKit.Apply(Root, art);
            Root.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            FitWorkbenchCanvas(Root.contentRect.size);
        }
        else if (hadPresentation)
        {
            DeliveryUiKit.Apply(Root, "menu-background-neutral");
            if (Root.ClassListContains("inventory-reference-tabs"))
                Root.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
        }
    }

    void FitWorkbenchCanvas(Vector2 available)
    {
        if (!(Root.ClassListContains("growth-workbench") || Root.ClassListContains("growth-common-wait")) ||
            available.x <= 0 || available.y <= 0) return;
        var safe = new Rect(Vector2.zero, available);
        if (Application.isMobilePlatform && Screen.width > 0 && Screen.height > 0)
        {
            var area = Screen.safeArea;
            safe = new Rect(area.xMin / Screen.width * available.x, (Screen.height - area.yMax) / Screen.height * available.y,
                area.width / Screen.width * available.x, area.height / Screen.height * available.y);
        }
        float scale = Mathf.Min(safe.width / 1920, safe.height / 1080);
        Vector2 offset = safe.center - available * 0.5f;
        panel.style.translate = new Translate(offset.x, offset.y);
        panel.style.scale = new Scale(new Vector3(scale, scale, 1));
    }

    bool TryReadWorkbenchBalance(out long balance)
    {
        try { balance = ReadMaintenanceBalance(); return true; }
        catch (Exception e) when (e is IOException || e is ArgumentException || e is InvalidOperationException)
        { balance = 0; return false; }
    }

    void DrawWorkbench()
    {
        DrawWorkbenchMarkup();
    }

    void DrawWorkbenchMarkup()
    {
        var template = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/02-Upgrade")
            ?? throw new ArgumentException("Missing the 02-Upgrade layout.");
        var clone = template.Instantiate();
        clone.name = "growthUpgradeColumns";
        clone.pickingMode = PickingMode.Ignore;
        clone.style.position = Position.Absolute;
        clone.style.left = clone.style.top = 0;
        panel.Add(clone);
        inventoryMarkup = clone;
        Root.AddToClassList("growth-inventory-markup");
        clone.Q<Label>("workbenchName").text = T("upgradeWorkbench");
        bool hasBalance = TryReadWorkbenchBalance(out long balance);
        var selected = SelectedGear;
        int level = State.MaintenanceLevelFor(selected?.instanceId);
        bool compatible = selected != null && State.HasMaintenanceRecipe(selected.instanceId);
        bool maximum = compatible && level >= State.MaximumMaintenanceLevel;
        bool needsEquip = compatible && !maximum && !State.IsMaintenanceItemEquipped(selected.instanceId);
        int next = maximum ? level : level + 1;
        DeliveryEquipmentMaintenanceCost cost = null;
        long specialBalance = 0;
        bool stateReady = false;
        try
        {
            cost = State.MaintenanceCostFor(selected?.instanceId);
            var wallet = State.MaterialWalletQuery?.Invoke();
            if (wallet != null) balance = wallet.Balance(State.Settings.materialId);
            specialBalance = string.IsNullOrEmpty(cost.specialId) ? 0 : wallet?.Balance(cost.specialId) ?? 0;
            stateReady = State.CanMaintain;
        }
        catch (Exception error) when (error is IOException or ArgumentException or InvalidOperationException)
        { hasBalance = false; }
        bool ready = hasBalance && stateReady && balance >= cost.commonCost && specialBalance >= cost.specialCost;
        bool showResult = ShowMaintenanceResult && hasBalance;
        clone.Q("canvas1920x1080").EnableInClassList("preview-workbench-result", showResult);
        Bind("back", "growthBack", "button-back", T("back"), Back);
        Action primaryAction = showResult ? ReturnFromWorkbench : !hasBalance ? Render :
            needsEquip ? () => State.Equip() : OpenWorkbenchConfirm;
        Bind("upgradeWeapon", showResult ? "growthUpgradeReturnInventory" : !hasBalance ? "growthUpgradeBalanceRetry" :
                needsEquip ? "growthUpgradeEquip" : "growthPrimary", "button-unequip",
            ready && !showResult ? T("upgradeAction", State.EquipmentActive ? GearDefinition(selected.instanceId).slotName : T("hand"), next) :
                T(showResult ? "toInventory" : !hasBalance ? "refresh" : needsEquip ? "equip" : "confirmAction"),
            primaryAction, showResult || !hasBalance || needsEquip || ready, true);
        var tray = clone.Q("targetTray");
        tray.name = "growthUpgradeTargets";
        var targetScroll = tray.Q<ScrollView>("workbenchTargetScroll");
        var grid = targetScroll.Q("workbenchTargetGrid");
        var slots = grid.Query<Button>().ToList();
        var equipment = State.Snapshot.equipment;
        const int columns = 4;
        int slotCount = Mathf.CeilToInt(equipment.Count / (float)columns) * columns;
        while (slots.Count < slotCount)
        {
            var slot = new Button { name = "slot-" + (slots.Count + 1) };
            slot.AddToClassList("preview-button");
            slot.AddToClassList("preview-art");
            slot.AddToClassList("preview-frame");
            slot.AddToClassList("workbench-authored-target");
            var icon = new Image { name = "targetItem", pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.ScaleToFit };
            icon.AddToClassList("workbench-target-preview");
            slot.Add(icon);
            var caption = Copy(slot, "", "workbench-target-caption", "targetCaption");
            caption.AddToClassList("preview-text");
            grid.Add(slot);
            slots.Add(slot);
        }
        float requestedScrollY = workbenchTargetScrollY;
        grid.RegisterCallback<GeometryChangedEvent>(RestoreTargetScroll);
        int i = 0;
        foreach (var slot in slots)
        {
            slot.RemoveFromClassList("workbench-sample-target");
            if (i >= equipment.Count)
            {
                slot.pickingMode = PickingMode.Ignore;
                slot.focusable = false;
                slot.AddToClassList("workbench-target-empty");
                continue;
            }
            var item = equipment[i++];
            var button = Bind(slot.name, "growthUpgradeTarget-" + item.instanceId, "cell-inventory", "",
                () =>
                {
                    workbenchTargetScrollY = targetScroll.scrollOffset.y;
                    State.Select(item.instanceId);
                }, selected: selected?.instanceId == item.instanceId);
            button.AddToClassList("workbench-has-item");
            button.Q<Image>("targetItem").image = State.EquipmentActive ? GearTexture(item.instanceId) :
                DeliveryUiKit.Art("ux29-inventory-icon-equipment-weapon");
            button.tooltip = EquipmentName(item.instanceId);
            button.Q<Label>("targetCaption").text = EquipmentName(item.instanceId);
            button.EnableInClassList("workbench-no-recipe", !State.HasMaintenanceRecipe(item.instanceId));
        }
        var bench = clone.Q("workbench");
        bench.name = "growthUpgradeCompare";
        var targetName = bench.Q<Label>("workbenchTargetName");
        targetName.text = selected == null ? T("noUpgradeTarget") : EquipmentName(selected.instanceId);
        if (!compatible || !hasBalance)
        {
            foreach (string name in new[] { "oldWeaponSlot", "newWeaponSlot", "oldWeapon", "newWeapon", "upgradeArrow", "beforeLevel",
                         "afterLevel", "requiredMaterials", "statPanel" })
                bench.Q(name).style.display = DisplayStyle.None;
        }
        else
        {
            bench.Q<Label>("beforeLevel").text = "+" + level;
            bench.Q<Label>("afterLevel").text = "+" + next;
            var costPanel = bench.Q("requiredMaterials");
            costPanel.name = "growthCost";
            PopulateCostPanel(costPanel, cost, balance, specialBalance, maximum);
            SetWorkbenchIcons(bench, selected.instanceId, "oldWeapon", "newWeapon");
            var stats = bench.Q("statPanel");
            stats.name = showResult ? "growthUpgradePreviewEffects" : "growthUpgradeEffects";
            if (combat == null) stats.style.display = DisplayStyle.None;
            else
            {
                var beforeStats = WorkbenchStats(level);
                var afterStats = WorkbenchStats(next);
                bool vest = selected.slotId == "REM_VEST";
                SetStat("baseDamage", vest ? "maximumHealth" : "hpDamage",
                    vest ? beforeStats.health : beforeStats.basic, vest ? afterStats.health : afterStats.basic);
                SetStat("guardDamage", "guardDamage", beforeStats.guard, afterStats.guard);
                SetStat("resendDamage", "resendDamage", beforeStats.resend, afterStats.resend);
                if (vest) bench.Q("baseDamageIcon").style.display = DisplayStyle.None;
            }
        }
        var reason = clone.Q<Label>("workbenchReason");
        reason.name = selected == null ? "growthNoTarget" : "growthMaintenanceReason";
        reason.text = State.Notice == "conflict" ? T("conflict") :
            T(showResult ? "nextRun" : !hasBalance ? "readError" : selected == null ? "noUpgradeTarget" :
                !compatible ? "upgradeNoRecipe" : maximum ? "max" : needsEquip ? "needEquip" :
                !ready && balance >= cost.commonCost && specialBalance >= cost.specialCost ? "upgradeEquipmentChanged" : "readyUpgrade");
        if (compatible && hasBalance && !maximum && (balance < cost.commonCost || specialBalance < cost.specialCost) && State.Notice != "conflict")
            reason.text = T("upgradeMaterialShort", Math.Max(0, cost.commonCost - balance),
                MaterialName(cost.specialId), Math.Max(0, cost.specialCost - specialBalance));
        if ((!ready && !showResult) || State.Notice == "conflict") reason.style.display = DisplayStyle.Flex;
        if (showResult) PopulateWorkbenchResultMarkup(bench, balance);
        clone.SetEnabled(!workbenchConfirmOpen);
        if (workbenchConfirmOpen) DrawWorkbenchConfirm(hasBalance ? balance : null);

        void RestoreTargetScroll(GeometryChangedEvent evt)
        {
            grid.UnregisterCallback<GeometryChangedEvent>(RestoreTargetScroll);
            targetScroll.schedule.Execute(() =>
            {
                targetScroll.scrollOffset = new Vector2(0, requestedScrollY);
                targetScroll.verticalScroller.valueChanged += value => workbenchTargetScrollY = value;
            });
        }

        Button Bind(string name, string id, string art, string text, Action action, bool enabled = true, bool selected = false)
        {
            var button = clone.Q<Button>(name);
            button.name = id;
            button.text = text;
            button.clicked += action;
            InventoryArt(button, art);
            button.SetEnabled(enabled);
            button.EnableInClassList("approved-export-selected", selected);
            TrackInventoryPress(button);
            return button;
        }

        void SetStat(string name, string key, int current, int target)
        {
            bench.Q<Label>(name).text = T(key);
            bench.Q<Label>(name + "-value").text = $"{current} {T("statArrow")} {target}";
        }
    }

    string EquipmentName(string instanceId) => State.EquipmentActive ? GearName(instanceId) : T("postmark");

    (int health, int basic, int guard, int resend) WorkbenchStats(int targetLevel)
    {
        var item = SelectedGear;
        if (State.Equipment?.ProductionCatalog != null)
        {
            var totals = GearTotals(item.instanceId);
            var current = State.Equipment.MaintenanceBonus(item.slotId, State.MaintenanceLevelFor(item.instanceId));
            var target = State.Equipment.MaintenanceBonus(item.slotId, targetLevel);
            return (totals.health + target.health - current.health, totals.basic + target.basicHp - current.basicHp,
                totals.guard + target.guardHp - current.guardHp, totals.resend + target.resendHp - current.resendHp);
        }
        return (combat.baseMaximumHealth, combat.baseHpDamage + (targetLevel > 0 ? State.Settings.firstMaintenanceHpBonus : 0),
            combat.guardDamage, combat.resendHpDamage);
    }

    void SetWorkbenchIcons(VisualElement parent, string instanceId, params string[] names)
    {
        var image = State.EquipmentActive ? GearTexture(instanceId) : DeliveryUiKit.Art("ux29-inventory-icon-equipment-weapon");
        foreach (string name in names)
            if (parent.Q(name) is Image picture) picture.image = image;
            else if (parent.Q(name) is VisualElement icon) icon.style.backgroundImage = new StyleBackground(image);
    }

    void OpenUpgradeMaterial(string materialId)
    {
        selectedMaterialId = materialId;
        MaterialsReturnPage = DeliveryGrowthUIPage.Maintenance;
        State.Navigate(DeliveryGrowthUIPage.Inventory, true);
    }

    void PopulateCostPanel(VisualElement parent, DeliveryEquipmentMaintenanceCost cost, long common, long special, bool maximum)
    {
        parent.Clear();
        var heading = Copy(parent, T("upgradeCosts"), "workbench-material-title");
        heading.style.fontSize = 26; heading.style.height = 36;
        var probability = Copy(parent, T(maximum ? "upgradeNoMoreLevels" : "upgradeSuccessCertain"));
        probability.style.fontSize = 18; probability.style.height = 24; probability.style.marginBottom = 0;
        AddCost(State.Settings.materialId, common, cost.commonCost, "growthCommonCost");
        if (cost.specialCost > 0) AddCost(cost.specialId, special, cost.specialCost, "growthSpecialCost");

        void AddCost(string id, long owned, long required, string name)
        {
            var group = new VisualElement { name = name };
            group.style.width = Length.Percent(100); group.style.marginTop = 6; group.style.flexShrink = 0;
            parent.Add(group);
            var title = Copy(group, MaterialName(id));
            title.style.fontSize = 21; title.style.height = 27; title.style.marginBottom = 0;
            var values = Copy(group, T("upgradeMaterialNumbers", owned, required, Math.Max(0, required - owned), Math.Max(0, owned - required)));
            values.style.fontSize = 17; values.style.height = 25; values.style.whiteSpace = WhiteSpace.Normal; values.style.marginBottom = 0;
            values.EnableInClassList("workbench-material-short", owned < required);
            var source = new Button(() => OpenUpgradeMaterial(id)) { name = name + "Source", text = T("materialSource") };
            source.style.height = 28; source.style.fontSize = 17; source.style.flexShrink = 0;
            source.style.backgroundColor = new Color(0.12f, 0.23f, 0.25f, 1);
            source.style.color = new Color(1f, 0.94f, 0.82f, 1);
            group.Add(source);
        }
    }

    void PopulateWorkbenchResultMarkup(VisualElement bench, long balance)
    {
        var result = bench.Q("workbenchResult");
        result.name = "growthUpgradeResult";
        result.Q<Label>("resultTitle").text = T("workbenchResultTitle");
        var summary = result.Q<Label>("resultReceipt");
        summary.name = "growthSuccess";
        summary.text = WorkbenchResultSummary(balance);
        result.Q<Label>("resultBeforeLevel").text = "+" + ResultBeforeLevel;
        result.Q<Label>("resultAfterLevel").text = "+" + ResultAfterLevel;
        SetWorkbenchIcons(result, SelectedGear.instanceId, "resultBeforeItem", "resultAfterItem");
        result.Q("resultBeforeSlot").name = "growthUpgradeBefore";
        result.Q("resultAfterSlot").name = "growthUpgradeAfter";
        result.Q<Label>("resultNext").text = T("nextRun");
        var stats = result.Q("resultStats");
        stats.name = "growthUpgradeEffects";
        stats.EnableInClassList("workbench-result-no-combat", combat == null);
        if (combat == null) return;
        var beforeStats = WorkbenchStats(ResultBeforeLevel);
        var afterStats = WorkbenchStats(ResultAfterLevel);
        bool vest = ResultSlot == "REM_VEST";
        Stat("resultBasic", vest ? "maximumHealth" : "hpDamage", vest ? beforeStats.health : beforeStats.basic,
            vest ? afterStats.health : afterStats.basic);
        Stat("resultGuard", "guardDamage", beforeStats.guard, afterStats.guard);
        Stat("resultResend", "resendDamage", beforeStats.resend, afterStats.resend);
        void Stat(string name, string key, int before, int after)
        {
            result.Q<Label>(name).text = T(key);
            result.Q<Label>(name + "Value").text = $"{before} {T("statArrow")} {after}";
        }
    }

    void ReturnFromWorkbench()
    {
        if (navigation.Count > 0 &&
            navigation[navigation.Count - 1].context is { page: DeliveryGrowthUIPage.Inventory, materials: false })
            navigation.RemoveAt(navigation.Count - 1);
        navigationRestoring = true;
        try { State.Navigate(DeliveryGrowthUIPage.Inventory); }
        finally { navigationRestoring = false; }
    }

    void OpenWorkbenchConfirm()
    {
        if (!TryReadWorkbenchBalance(out _) || !State.CanMaintain)
        {
            Render();
            return;
        }
        workbenchApprovalItem = State.Context.selectedInstanceId;
        workbenchApprovalLevel = State.MaintenanceLevelFor(workbenchApprovalItem);
        workbenchConfirmOpen = true;
        Render();
    }

    bool CanApplyWorkbenchConfirmation(long balance)
        => workbenchConfirmOpen && State.CanMaintain &&
            State.Context.selectedInstanceId == workbenchApprovalItem && State.MaintenanceLevelFor(workbenchApprovalItem) == workbenchApprovalLevel;

    void CancelWorkbenchConfirm()
    {
        if (!workbenchConfirmOpen || State.Locked || State.ReadFailed) return;
        workbenchConfirmOpen = false;
        Render();
    }

    void ApplyWorkbenchConfirm()
    {
        if (!TryReadWorkbenchBalance(out long balance) || !CanApplyWorkbenchConfirmation(balance))
        {
            Render();
            return;
        }
        workbenchConfirmOpen = false;
        if (State.Navigate(DeliveryGrowthUIPage.Confirm)) State.Maintain();
    }

    void DrawWorkbenchConfirm(long? balance)
    {
        var template = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/12-UpgradeConfirmation")
            ?? throw new ArgumentException("Missing the 12-UpgradeConfirmation layout.");
        workbenchConfirm = template.Instantiate();
        workbenchConfirm.name = "growthWorkbenchConfirm";
        workbenchConfirm.AddToClassList("workbench-confirm-layer");
        panel.Add(workbenchConfirm);
        var envelope = workbenchConfirm.Q("confirmEnvelope");
        envelope.name = "growthConfirmEnvelope";
        int before = workbenchApprovalLevel;
        envelope.Q<Label>("beforeLevel").text = "+" + before;
        envelope.Q<Label>("afterLevel").text = "+" + (before + 1);
        var cost = State.MaintenanceCostFor(workbenchApprovalItem);
        envelope.Q<Label>("upgradeRequirement").text = balance.HasValue
            ? T("upgradeOwned") + "/" + T("upgradeRequired") + " · " + T("upgradeConfirmMaterial", T("part"), balance.Value, cost.commonCost) +
                (cost.specialCost > 0 ? " · " + T("upgradeConfirmMaterial", MaterialName(cost.specialId), SpecialBalance(cost.specialId), cost.specialCost) : "") +
                " · " + T("upgradeSuccessCertain") : T("readError");
        envelope.Q<Label>("upgradeRequirement").style.fontSize = 17;
        SetWorkbenchIcons(envelope, workbenchApprovalItem, "beforeWeapon", "afterWeapon");
        var stats = envelope.Q("comparePaper");
        stats.name = "growthUpgradeEffects";
        if (combat == null)
        {
            stats.style.display = DisplayStyle.None;
        }
        else
        {
            var beforeStats = WorkbenchStats(before);
            var afterStats = WorkbenchStats(before + 1);
            bool vest = SelectedGear.slotId == "REM_VEST";
            int valueBefore = vest ? beforeStats.health : beforeStats.basic;
            int valueAfter = vest ? afterStats.health : afterStats.basic;
            SetStat("baseDamage", vest ? "maximumHealth" : "hpDamage", valueBefore, valueAfter);
            SetStat("guardDamage", "guardDamage", beforeStats.guard, afterStats.guard);
            SetStat("resendDamage", "resendDamage", beforeStats.resend, afterStats.resend);
            bool gloves = SelectedGear.slotId == "REM_GLOVES";
            var delta = stats.Q<Label>("upgradeDamageDelta");
            delta.text = "+" + (gloves ? afterStats.guard - beforeStats.guard : valueAfter - valueBefore);
            delta.style.top = gloves ? 125 : 22;
        }
        Bind("cancel", "growthConfirmCancel", "button-upgrade", T("cancel"), CancelWorkbenchConfirm, true);
        Bind("confirm", "growthConfirmApply", "button-unequip", T("confirmAction"), ApplyWorkbenchConfirm,
            balance.HasValue && CanApplyWorkbenchConfirmation(balance.Value), true);

        void SetStat(string templateName, string key, int current, int next)
        {
            stats.Q<Label>(templateName).text = T(key);
            stats.Q<Label>(templateName + "-value").text = $"{current} {T("statArrow")} {next}";
        }

        void Bind(string templateName, string id, string art, string label, Action click, bool enabled, bool selected = false)
        {
            var button = envelope.Q<Button>(templateName);
            button.name = id;
            button.text = label;
            button.clicked += click;
            InventoryArt(button, art);
            button.EnableInClassList("approved-export-selected", selected);
            button.SetEnabled(enabled);
            TrackInventoryPress(button);
        }
    }

    void DrawGrowthWait()
    {
        var wait = V3Panel(body, "growthPendingPanel", "int076-common-receipt-envelope", "growth-wait-envelope");
        V3Picture(wait, "int076-common-wax-seal", null, "growth-wait-seal");
        var message = V3Panel(wait, "growthWaitMessage", "int076-common-wait-message-frame", "growth-wait-message");
        bool awaiting = State.Locked && State.Notice != "unknown" && !State.ReadFailed;
        Copy(message, T(State.ReadFailed ? "readErrorHeading" : awaiting ? "waitHeading" : "unknownHeading"),
            "growth-wait-title", "growthWaitTitle");
        Copy(message, T(State.ReadFailed ? "readError" : State.Notice == "unknown" ? "unknown" : "waiting"),
            "growth-wait-message-copy");
        if (awaiting)
            V3Picture(message, "int076-common-wait-spinner", "growthPendingSpinner", "growth-wait-spinner");
        var approval = State.Locked ? State.Context.pending[0] : null;
        if (approval != null)
        {
            string identity = approval.action == DeliveryGrowthUIAction.Complete ? approval.runId : approval.requestId;
            Copy(message, identity, "growth-wait-identity", "growthPendingId");
        }
        InventoryButton(actions, "growthRecover", "button-upgrade", State.Recover,
            T(State.ReadFailed && !State.Locked ? "refresh" : "recover"), enabled: !awaiting)
            .AddToClassList("growth-wait-retry");
        var retry = actions.Q<Button>("growthRecover");
        retry.SetEnabled(!awaiting);
    }
}
