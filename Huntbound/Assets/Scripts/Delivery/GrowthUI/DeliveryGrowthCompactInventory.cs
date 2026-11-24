
using System;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryGrowthScreen
{
    [Serializable] sealed class InventoryLayout
    {
        public string item, emptyWeapon, bagTitle, emptyHand;

        public int visibleCells, width, height;
        public float viewportInset;
    }

    InventoryLayout inventoryLayout;
    VisualElement inventoryTabsFrame, materialsTabsSpace;
    VisualElement inventoryMarkup;

    void UpdateInventoryCanvas(bool active, bool materials)
    {
        bool hadReferenceTabs = Root.ClassListContains("inventory-reference-tabs");
        Root.EnableInClassList("inventory-reference", active);
        Root.EnableInClassList("inventory-reference-tabs", active || materials);
        Root.EnableInClassList("growth-materials-03", materials);
        if (active || materials)
        {
            if (inventoryLayout == null)
            {
                var asset = Resources.Load<TextAsset>("Delivery/GrowthUI/InventoryLayout");
                inventoryLayout = asset == null ? null : JsonUtility.FromJson<InventoryLayout>(asset.text);
                if (inventoryLayout == null || inventoryLayout.visibleCells < 1 ||
                    inventoryLayout.width < 1 || inventoryLayout.height < 1)
                    throw new ArgumentException("Missing compact inventory layout.");
            }

            if (inventoryTabsFrame == null)
            {
                inventoryTabsFrame = new VisualElement { pickingMode = PickingMode.Ignore };
                inventoryTabsFrame.AddToClassList("inventory-tabs-frame");
                inventoryTabsFrame.style.width = inventoryLayout.width;
                inventoryTabsFrame.style.height = inventoryLayout.height;
                Root.Add(inventoryTabsFrame);
                materialsTabsSpace = new VisualElement { pickingMode = PickingMode.Ignore };
                materialsTabsSpace.AddToClassList("inventory-materials-tabs-space");
                panel.Insert(panel.IndexOf(body), materialsTabsSpace);
            }
            if (tabs.parent != inventoryTabsFrame)
            {
                inventoryTabsFrame.Add(title);
                inventoryTabsFrame.Add(tabs);
            }
            inventoryTabsFrame.style.display = DisplayStyle.Flex;
            materialsTabsSpace.style.display = materials ? DisplayStyle.Flex : DisplayStyle.None;
            Root.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
        }
        else if (inventoryTabsFrame != null)
        {
            if (tabs.parent != panel)
            {
                panel.Insert(panel.IndexOf(body), title);
                panel.Insert(panel.IndexOf(body), tabs);
            }
            inventoryTabsFrame.style.display = DisplayStyle.None;
            materialsTabsSpace.style.display = DisplayStyle.None;
            if (hadReferenceTabs) DeliveryUiKit.Apply(Root, "menu-background-neutral");
        }

        if (!active)
        {
            if (materials)
            {
                panel.style.width = inventoryLayout.width;
                panel.style.height = inventoryLayout.height;
                FitInventoryCanvas(Root.contentRect.size);
                return;
            }
            panel.style.scale = StyleKeyword.Null;
            panel.style.translate = StyleKeyword.Null;
            panel.style.width = StyleKeyword.Null;
            panel.style.height = StyleKeyword.Null;
            return;
        }

        panel.style.width = inventoryLayout.width;
        panel.style.height = inventoryLayout.height;
        FitInventoryCanvas(Root.contentRect.size);
    }

    void FitInventoryCanvas(Vector2 available)
    {
        if (!Root.ClassListContains("inventory-reference-tabs") || !(available.x > 0 && available.y > 0)) return;

        var safe = new Rect(Vector2.zero, available);
        if (Application.isMobilePlatform && Screen.width > 0 && Screen.height > 0)
        {
            var area = Screen.safeArea;
            safe = new Rect(area.xMin / Screen.width * available.x, (Screen.height - area.yMax) / Screen.height * available.y,
                area.width / Screen.width * available.x, area.height / Screen.height * available.y);
        }
        float inset = inventoryLayout.viewportInset;
        float scale = Mathf.Max(0.01f, Mathf.Min(
            (safe.width - 2 * inset) / inventoryLayout.width,
            (safe.height - 2 * inset) / inventoryLayout.height));
        var canvasScale = new Scale(new Vector3(scale, scale, 1));
        inventoryTabsFrame.style.left = safe.center.x - inventoryLayout.width * 0.5f;
        inventoryTabsFrame.style.top = safe.center.y - inventoryLayout.height * 0.5f;
        inventoryTabsFrame.style.scale = canvasScale;
        Vector2 offset = safe.center - available * 0.5f;
        panel.style.translate = new Translate(offset.x, offset.y);
        panel.style.scale = canvasScale;
    }

    static void InventoryArt(VisualElement element, string asset)
    {
        // Authored generic plates use the same family in Edit Mode and at runtime.
        string id=element.ClassListContains("mockup-button-primary")?"ux29-common-primary":
            element.ClassListContains("mockup-button-normal")?"ux29-common-button":
            element.ClassListContains("mockup-cell-normal")?"ux29-common-cell":"ux29-inventory-"+asset;
        DeliveryUiKit.Apply(element,id);
    }

    VisualElement InventoryPlate(VisualElement parent, string name, string asset, string css)
    {
        var plate = Box(parent, css);
        plate.name = name;
        plate.pickingMode = PickingMode.Ignore;
        InventoryArt(plate, asset);
        return plate;
    }

    Image InventoryIcon(VisualElement parent, string asset, string name, string css)
        => V3Picture(parent, "ux29-inventory-" + asset, name, css);

    Button InventoryButton(VisualElement parent, string name, string asset, Action action,
        string label = null, bool enabled = true, bool selected = false, string icon = null)
    {
        var button = new Button(action) { name = name, tooltip = label };
        button.AddToClassList("inventory-control");
        InventoryArt(button, asset);
        button.EnableInClassList("approved-export-selected", selected);
        button.SetEnabled(enabled && !State.Locked && !State.ReadFailed);
        if (icon != null) InventoryIcon(button, icon, name + "-icon", "inventory-control-icon");
        if (label != null) Copy(button, label, "inventory-control-label");
        TrackInventoryPress(button);
        parent.Add(button);
        return button;
    }

    static void TrackInventoryPress(Button button)
    {
        // Paint only the pointer held inside this button. Clickable owns activation and capture.
        int? pointer = null;
        void Clear()
        {
            pointer = null;
            button.RemoveFromClassList("inventory-pressed");
        }
        button.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (pointer != null || evt.button != 0 || !button.enabledInHierarchy) return;
            pointer = evt.pointerId;
            button.AddToClassList("inventory-pressed");
        }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerMoveEvent>(evt =>
        {
            if (pointer != evt.pointerId) return;
            button.EnableInClassList("inventory-pressed", button.ContainsPoint(button.WorldToLocal(evt.position)));
        }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerUpEvent>(evt => { if (pointer == evt.pointerId) Clear(); }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerCancelEvent>(evt => { if (pointer == evt.pointerId) Clear(); }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerCaptureOutEvent>(evt => { if (pointer == evt.pointerId) Clear(); });
        button.RegisterCallback<DetachFromPanelEvent>(_ => Clear());
    }

    static void FitSingleLineName(Label label, int minimum, int maximum)
    {
        float available = label.contentRect.width;
        float measured = label.MeasureTextSize(label.text, 0, VisualElement.MeasureMode.Undefined,
            0, VisualElement.MeasureMode.Undefined).x;
        if (available <= 2 || measured <= 0) return;
        int size = Mathf.Clamp(Mathf.FloorToInt(label.resolvedStyle.fontSize * (available - 2) / measured), minimum, maximum);
        label.style.fontSize = size;
    }

    void ShowInventoryStat(VisualElement row, string key, int current, int candidate, bool preview)
    {
        row.Q<Label>("statName").text = T(key);
        row.Q<Label>("statValue").text = current.ToString();
        var arrow = row.Q<Label>("statArrow");
        var target = row.Q<Label>("statTarget");
        arrow.text = T("statArrow");
        target.text = candidate.ToString();
        target.EnableInClassList("inventory-stat-increase", candidate > current);
        target.EnableInClassList("inventory-stat-decrease", candidate < current);
        arrow.style.display = target.style.display = preview ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void InventoryReferenceTabs()
    {
        var strip = InventoryPlate(tabs, "growthInventoryTabStrip", "panel-equipment-material-tabs", "inventory-tab-strip");
        InventoryButton(strip, "growthGearTab", "tab-equipment",
            () => State.Navigate(DeliveryGrowthUIPage.Inventory), T("equipment"), selected: !State.Context.materials);
        InventoryButton(strip, "growthMaterialTab", "tab-materials",
            OpenMaterials, T("materials"), selected: State.Context.materials);
    }
}
