using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryGrowthScreen
{
    const string Art03 = "int076-materials-";
    float materialsScroll;

    static string MaterialIcon03(string key) => key switch
    {
        "parts" => Art03 + "part",
        "alloy" => Art03 + "alloy",
        "fabric" => Art03 + "fabric",
        "residue" => Art03 + "seal-residue",
        _ => V3Icon(key)
    };

    void DrawMaterials03()
    {
        var styles = Resources.Load<StyleSheet>("Delivery/GrowthUI/Materials03")
            ?? throw new ArgumentException("Missing material bag stylesheet.");
        if (!Root.styleSheets.Contains(styles)) Root.styleSheets.Add(styles);

        IReadOnlyList<ChapterDispatchItem> materials;
        try { materials = ReadMaterials(); }
        catch (Exception error) when (error is IOException or ArgumentException or InvalidOperationException)
        {
            DrawLegacyActions();
            V3ReadFailure();
            InventoryButton(actions, "growthMaterialReadRetry", "button-back", Render, T("refresh"));
            return;
        }

        var selected = materials.FirstOrDefault(item => item.Id == selectedMaterialId) ?? materials.FirstOrDefault();
        selectedMaterialId = selected?.Id ?? "";
        DrawMaterialsMarkup(materials, selected);

        void DrawLegacyActions()
        {
            InventoryButton(actions, "growthBack", "button-back", Back, T("back"), icon: "icon-nav-back");
        }
    }

    void DrawMaterialsMarkup(IReadOnlyList<ChapterDispatchItem> materials, ChapterDispatchItem selected)
    {
        var template = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/03-Materials")
            ?? throw new ArgumentException("Missing the 03-Materials layout.");
        var clone = template.Instantiate();
        clone.name = "growthMaterialsMarkup";
        clone.pickingMode = PickingMode.Ignore;
        clone.style.position = Position.Absolute;
        clone.style.left = clone.style.top = 0;
        panel.Add(clone);
        inventoryMarkup = clone;
        Root.AddToClassList("growth-inventory-markup");

        var drawer = clone.Q("materialDrawer");
        drawer.name = "growthMaterialBag";
        clone.Q<Label>("materialsTitle").text = T("materialsTitle");
        drawer.Q<Label>("ownedMaterials").text = T("materialsDrawerTitle");
        Bind("equipmentTab", "growthGearTab", "tab-equipment", T("equipment"),
            () => State.Navigate(DeliveryGrowthUIPage.Inventory));
        Bind("materialsTab", "growthMaterialTab", "tab-materials", T("materials"), OpenMaterials, true);
        Bind("back", "growthBack", "button-back", T("back"), Back, showLabel: false)
            .Q<Label>("inventoryBackLabel").text = T("back");
        var scroll = drawer.Q<ScrollView>("growthMaterialDrawerScroll");
        var grid = scroll.Q("growthMaterialGrid");
        var cells = grid.Children().OfType<Button>().ToList();
        var cellClasses = cells[0].GetClasses()
            .Where(className => className != "approved-export-selected").ToArray();
        while (cells.Count < materials.Count)
        {
            var cell = new Button { name = "slot-" + (cells.Count + 1) };
            foreach (var className in cellClasses) cell.AddToClassList(className);
            cells.Add(cell);
            grid.Add(cell);
        }
        float scrollPosition = materialsScroll;
        grid.RegisterCallback<GeometryChangedEvent>(RestoreScroll);
        for (int i = 0; i < cells.Count; i++)
        {
            var slot = cells[i];
            if (i >= materials.Count)
            {
                var empty = slot;
                empty.name = "growthMaterialEmpty-" + i;
                empty.pickingMode = PickingMode.Ignore;
                empty.focusable = false;
                empty.RemoveFromClassList("approved-export-selected");
                foreach(var authored in empty.Children())authored.style.display=DisplayStyle.None;
                continue;
            }
            var item = materials[i];
            var cell = Bind(slot.name, "growthMaterial-" + item.Id, "cell-inventory", item.Name,
                () => SelectedMaterialId = item.Id, selected?.Id == item.Id, false);
            cell.EnableInClassList("materials03-unowned", item.Quantity == 0);
            var icon=cell.Q<Image>("materialCellIcon")??V3Picture(cell,MaterialIcon03(item.IconKey),null,"materials03-cell-icon");
            icon.name="growthMaterialIcon-"+item.Id;icon.image=DeliveryUiKit.Art(MaterialIcon03(item.IconKey));icon.scaleMode=ScaleMode.ScaleToFit;
            var amountLabel=cell.Q<Label>("materialCellAmount");
            if(amountLabel!=null)amountLabel.text=item.Quantity?.ToString()??"—";else Copy(cell,item.Quantity?.ToString()??"—","materials03-cell-amount");
        }

        void RestoreScroll(GeometryChangedEvent evt)
        {
            grid.UnregisterCallback<GeometryChangedEvent>(RestoreScroll);
            scroll.schedule.Execute(() =>
            {
                scroll.scrollOffset = new Vector2(0, scrollPosition);
                scroll.verticalScroller.valueChanged += value => materialsScroll = value;
            });
        }

        var detail = clone.Q("materialDetail");
        detail.name = "growthMaterialDetail";
        var materialName = detail.Q<Label>("materialName");
        materialName.name = "growthSelectedMaterialName";
        var info = detail.Q<Label>("materialInfo");
        info.name = "growthMaterialUse";
        var usageHeading = detail.Q<Label>("materialUsageHeading");
        usageHeading.text = T("materialUsageHeading");
        var detailIcon = detail.Q("detailIcon");
        detailIcon.name = "growthSelectedMaterialIcon";
        if (selected == null)
        {
            materialName.text = T("empty");
            info.text = "";
            detail.Q("detailIconPlate").style.display = DisplayStyle.None;
            usageHeading.style.display = DisplayStyle.None;
            return;
        }
        materialName.text = selected.Name;
        materialName.tooltip = selected.Name;
        materialName.RegisterCallback<GeometryChangedEvent>(_ => FitSingleLineName(materialName, 20, 36));
        info.text = MaterialUsage(selected);
        DeliveryUiKit.Apply(detailIcon, MaterialIcon03(selected.IconKey));
        detailIcon.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);

        Button Bind(string templateName, string id, string art, string label, Action click,
            bool active = false, bool showLabel = true)
        {
            var button = clone.Q<Button>(templateName) ?? throw new ArgumentException("Missing material button " + templateName);
            button.name = id;
            button.text = showLabel ? label : "";
            button.tooltip = label;
            button.clicked += click;
            InventoryArt(button, art);
            button.EnableInClassList("approved-export-selected", active);
            TrackInventoryPress(button);
            return button;
        }
    }

    string MaterialUsage(ChapterDispatchItem item) =>
        T(item.Id == State.Settings.materialId ? "materialUsageMaintenance" :
            item.Id == "REM_POSTMARK_ALLOY" ? "materialUsageWeaponUpgrade" :
            item.Id == DeliveryMaterialWallet.ReinforcementFabric ? "materialUsageArmorUpgrade" : "materialUsageUnassigned");
}
