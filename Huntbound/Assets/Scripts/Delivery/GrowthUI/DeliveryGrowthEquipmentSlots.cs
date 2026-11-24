using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryGrowthScreen
{
    DeliveryGrowthEquipment SelectedGear => State.Snapshot.equipment.Find(i => i.instanceId == State.Context.selectedInstanceId);
    DeliveryEquipmentDefinition GearDefinition(string id) => string.IsNullOrEmpty(id) ? null : State.EquipmentDefinition(id);
    string GearName(string id) => GearDefinition(id)?.name ?? T("empty");
    Texture2D GearTexture(string id, string fallback = "icon-equipment-weapon-empty") =>
        string.IsNullOrEmpty(id) ? DeliveryUiKit.Art("ux29-inventory-" + fallback) :
        Resources.Load<Texture2D>(GearDefinition(id).iconResource) ?? throw new ArgumentException("Missing equipment icon " + id);
    int GearLevel(string id) => State.MaintenanceLevelFor(id);
    (int health, int basic, int guard, int resend) GearTotals(string preview = null)
    {
        var extra = State.EquipmentStats(preview);
        int compatibilityBonus = 0;
        if (State.Equipment.ProductionCatalog == null)
        {
            string hand = State.EquippedForSlot(State.Settings.slotId);
            if (!string.IsNullOrEmpty(preview) && State.Snapshot.equipment.Find(item => item.instanceId == preview)?.slotId == State.Settings.slotId)
                hand = preview;
            compatibilityBonus = !string.IsNullOrEmpty(hand) && State.Snapshot.handMaintenanceLevel > 0 ? State.Settings.firstMaintenanceHpBonus : 0;
        }
        return (combat.baseMaximumHealth + extra.health, combat.baseHpDamage + extra.basicHp + compatibilityBonus,
            combat.guardDamage + extra.guardHp, combat.resendHpDamage + extra.resendHp);
    }
    VisualElement EquipmentDocument(string name, string rootName)
    {
        var tree = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/" + name) ?? throw new ArgumentException("Missing equipment layout " + name);
        var clone = tree.Instantiate(); clone.name = rootName; clone.pickingMode = PickingMode.Ignore;
        clone.style.position = Position.Absolute; clone.style.left = clone.style.top = 0; panel.Add(clone); inventoryMarkup = clone;
        return clone;
    }
    Button GearButton(VisualElement root, string source, string id, string art, string caption, Action action, bool enabled = true, bool selected = false)
    {
        var button = root.Q<Button>(source) ?? throw new ArgumentException("Missing equipment button " + source);
        button.name = id; button.text = caption ?? ""; button.tooltip = caption; button.clicked += action;
        InventoryArt(button, art); button.SetEnabled(enabled && !State.Locked && !State.ReadFailed);
        button.EnableInClassList("approved-export-selected", selected); TrackInventoryPress(button); return button;
    }
    Func<bool> refreshEquipmentMarkup;

    void DrawInventoryMarkup()
    {
        var clone = EquipmentDocument("01-Inventory", "growthInventoryMarkup");
        clone.Q<Label>("inventoryTitle").text = T("inventory");
        clone.Q("characterPanel").name = "growthWornPanel";
        GearButton(clone, "equipmentTab", "growthGearTab", "tab-equipment", T("equipment"),
            () => State.Navigate(DeliveryGrowthUIPage.Inventory), selected: true);
        GearButton(clone, "materialsTab", "growthMaterialTab", "tab-materials", T("materials"), OpenMaterials);
        GearButton(clone, "back", "growthBack", "button-back", "", Back).Q<Label>("inventoryBackLabel").text = T("back");

        var equipment = State.Snapshot.equipment;
        var catalogIdentity = equipment.Select(item => (item.instanceId, item.definitionId, item.slotId)).ToArray();
        bool equipmentActive = State.EquipmentActive;
        string handSlot = State.Settings.slotId;
        var hand = GearButton(clone, "equippedWeapon", "growthHandSocket", "slot-character", "",
            () => SelectSlot(handSlot), equipment.Any(item => item.slotId == handSlot));
        var sockets = new[]
        {
            BindSocket(hand, handSlot, "handIcon", DeliveryUiKit.Art("ux29-inventory-" + inventoryLayout.emptyWeapon)),
            BindArmorSocket("vestSlot", "REM_VEST", "vestSlotIcon"),
            BindArmorSocket("glovesSlot", "REM_GLOVES", "glovesSlotIcon"),
            BindArmorSocket("accessorySlot", "REM_ACCESSORY", "accessorySlotIcon")
        };
        var bag = clone.Q("ownedPanel");
        bag.name = "growthBagPanel";
        bag.Q<Label>("ownedHeading").text = inventoryLayout.bagTitle;
        int pageCount = Math.Max(1, (equipment.Count + inventoryLayout.visibleCells - 1) / inventoryLayout.visibleCells);
        State.Context.inventoryPage = Math.Max(0, Math.Min(State.Context.inventoryPage, pageCount - 1));
        int shownPage = State.Context.inventoryPage;
        int firstItem = shownPage * inventoryLayout.visibleCells;
        if (pageCount > 1)
        {
            var paging = new VisualElement { name = "growthBagPaging" };
            paging.style.position = Position.Absolute; paging.style.left = 42; paging.style.right = 42;
            paging.style.bottom = 20; paging.style.height = 52; paging.style.flexDirection = FlexDirection.Row;
            paging.style.justifyContent = Justify.SpaceBetween; paging.style.alignItems = Align.Center;
            bag.Add(paging);
            AddPageButton("growthBagPrevious", "previousPage", -1, shownPage > 0);
            var pageLabel = Copy(paging, T("inventoryPage", shownPage + 1, pageCount));
            pageLabel.style.fontSize = 24;
            AddPageButton("growthBagNext", "nextPage", 1, shownPage + 1 < pageCount);
            void AddPageButton(string name, string key, int direction, bool enabled)
            {
                var button = new Button(() =>
                {
                    State.Context.inventoryPage = shownPage + direction;
                    refreshEquipmentMarkup = null;
                    State.Refresh();
                }) { name = name, text = T(key) };
                button.style.width = 150; button.style.height = 48; button.style.fontSize = 23;
                InventoryArt(button, "button-upgrade"); button.SetEnabled(enabled);
                TrackInventoryPress(button); paging.Add(button);
            }
        }
        var cells = new List<(Button button, string id, Label level)>();
        for (int i = 0; i < inventoryLayout.visibleCells; i++)
        {
            string source = "slot-" + (i + 1);
            int itemIndex = firstItem + i;
            if (itemIndex >= equipment.Count)
            {
                var empty = bag.Q<Button>(source);
                empty.name = "growthEmptySlot-" + i;
                empty.focusable = false;
                empty.pickingMode = PickingMode.Ignore;
                empty.RemoveFromClassList("approved-export-selected");
                foreach (var child in empty.Children()) child.style.display = DisplayStyle.None;
                continue;
            }
            string id = equipment[itemIndex].instanceId;
            var cell = GearButton(bag, source, "growthGear-" + id, "cell-inventory", "", () => State.Select(id));
            cell.tooltip = equipmentActive ? GearName(id) : T("postmark");
            var image = cell.Q<Image>("cellItem") ?? InventoryIcon(cell, inventoryLayout.item, "cellItem", "inventory-markup-item");
            image.image = InventoryTexture(id);
            image.scaleMode = ScaleMode.ScaleToFit;
            var level = cell.Q<Label>("cellLevel") ?? Copy(cell, "", "inventory-grid-level", "cellLevel");
            cells.Add((cell, id, level));
        }

        var detail = clone.Q("equipmentDetail");
        detail.name = "growthEquipmentDetail";
        var title = detail.Q<Label>("weaponName");
        title.RegisterCallback<GeometryChangedEvent>(_ => FitSingleLineName(title, 20, 38));
        var slotLabel = detail.Q<Label>("detailWeaponSlot");
        var weaponArt = detail.Q("weaponArt");
        var badge = detail.Q("detailEquippedBadge");
        badge.Q<Label>("detailEquippedLabel").text = T("displaySlotEquipped");
        var equip = GearButton(clone, "unequip", "growthEquip", "button-unequip", "", () =>
        {
            var item = SelectedGear;
            if (item != null) State.Equip(State.EquippedForSlot(item.slotId) == item.instanceId);
        });
        var upgrade = GearButton(clone, "upgrade", "growthPrimary", "button-upgrade", T("preview"),
            () => State.Navigate(DeliveryGrowthUIPage.Maintenance));

        RefreshSelection();
        refreshEquipmentMarkup = () =>
        {
            if (inventoryMarkup != clone || equipmentActive != State.EquipmentActive ||
                shownPage != State.Context.inventoryPage ||
                !catalogIdentity.SequenceEqual(State.Snapshot.equipment.Select(item => (item.instanceId, item.definitionId, item.slotId))))
                return false;
            RefreshSelection();
            return true;
        };

        void RefreshSelection()
        {
            var selected = SelectedGear;
            string selectedId = selected?.instanceId;
            bool hasCandidate = selected != null;
            bool worn = hasCandidate && State.EquippedForSlot(selected.slotId) == selectedId;
            string equippedHand = State.EquippedForSlot(handSlot);
            foreach (var update in sockets) update(selectedId);
            if (clone.Q("handConnector") is VisualElement connector)
                connector.style.display = !string.IsNullOrEmpty(equippedHand) && equippedHand == selectedId ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var cell in cells)
            {
                cell.button.EnableInClassList("approved-export-selected", cell.id == selectedId);
                cell.level.text = "+" + GearLevel(cell.id);
            }

            var definition = equipmentActive && hasCandidate ? GearDefinition(selectedId) : null;
            string caption = hasCandidate ? (definition?.name ?? T("postmark")) + " +" + GearLevel(selectedId) : T("empty");
            if (title.text != caption)
            {
                title.text = title.tooltip = caption;
                FitSingleLineName(title, 20, 38);
            }
            var itemDisplay = hasCandidate ? DisplayStyle.Flex : DisplayStyle.None;
            detail.Q("detailWeaponFrame").style.display = itemDisplay;
            weaponArt.style.display = slotLabel.style.display = itemDisplay;
            slotLabel.text = definition?.slotName ?? T("hand");
            if (hasCandidate) weaponArt.style.backgroundImage = new StyleBackground(InventoryTexture(selectedId));
            badge.style.display = worn ? DisplayStyle.Flex : DisplayStyle.None;
            equip.name = worn ? "growthUnequip" : "growthEquip";
            equip.text = equip.tooltip = T(worn ? (equipmentActive ? "slotUnequip" : "unequip") : "equip");
            equip.SetEnabled(hasCandidate);
            if (upgrade.enabledSelf != hasCandidate) upgrade.SetEnabled(hasCandidate);
            if (!equipmentActive) equip.style.display = upgrade.style.display = itemDisplay;

            var statsDisplay = hasCandidate && combat != null ? DisplayStyle.Flex : DisplayStyle.None;
            detail.Q("inventoryStatsPlate").style.display = statsDisplay;
            detail.Q("baseDamage").style.display = detail.Q("guardDamage").style.display =
                detail.Q("resendDamage").style.display = statsDisplay;
            var health = detail.Q("equipmentHealth");
            health.style.display = equipmentActive ? statsDisplay : DisplayStyle.None;
            if (statsDisplay == DisplayStyle.None) return;

            var current = equipmentActive ? GearTotals() :
                (health: 0, basic: HandHpDamage(!string.IsNullOrEmpty(equippedHand)), guard: combat.guardDamage, resend: combat.resendHpDamage);
            var next = equipmentActive ? GearTotals(selectedId) :
                (health: 0, basic: HandHpDamage(true), guard: combat.guardDamage, resend: combat.resendHpDamage);
            ShowInventoryStat(detail.Q("baseDamage"), "inventoryBasicAttack", current.basic, next.basic, !worn);
            ShowInventoryStat(detail.Q("guardDamage"), "inventoryGuardDepletion", current.guard, next.guard, !worn);
            ShowInventoryStat(detail.Q("resendDamage"), "inventoryResendAttack", current.resend, next.resend, !worn);
            if (equipmentActive) ShowInventoryStat(health, "maximumHealth", current.health, next.health, !worn);
        }

        Action<string> BindArmorSocket(string source, string slot, string imageName)
        {
            if (!equipmentActive)
            {
                clone.Q<Button>(source).SetEnabled(false);
                return _ => { };
            }
            var button = GearButton(clone, source, "growthSocket-" + slot, "slot-character", "", () => SelectSlot(slot));
            return BindSocket(button, slot, imageName, button.Q<Image>(imageName).image);
        }

        Action<string> BindSocket(Button button, string slot, string imageName, Texture emptyIcon)
        {
            var image = button.Q<Image>(imageName);
            var check = button.Q<Image>("equipmentSlotCheck");
            var handCheck = button.Q<Image>("handEquippedCheck");
            return selectedId =>
            {
                string equipped = State.EquippedForSlot(slot);
                bool occupied = !string.IsNullOrEmpty(equipped);
                image.image = occupied ? InventoryTexture(equipped) : emptyIcon;
                check.style.display = occupied ? DisplayStyle.Flex : DisplayStyle.None;
                if (handCheck != null) handCheck.style.display = check.style.display;
                button.EnableInClassList("approved-export-selected", occupied && equipped == selectedId);
                button.tooltip = occupied ? (equipmentActive ? GearName(equipped) : T("hand")) : inventoryLayout.emptyHand;
            };
        }

        Texture2D InventoryTexture(string id) => equipmentActive ? GearTexture(id) :
            DeliveryUiKit.Art("ux29-inventory-" + inventoryLayout.item);
    }

    void SelectSlot(string slot)
    {
        string id=State.EquippedForSlot(slot);
        if(id=="")id=State.Snapshot.equipment.FirstOrDefault(i=>i.slotId==slot)?.instanceId;
        if(!string.IsNullOrEmpty(id))
        {
            State.Context.inventoryPage = State.Snapshot.equipment.FindIndex(item => item.instanceId == id) / inventoryLayout.visibleCells;
            State.Select(id);
        }
    }
}
