using System;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    const string Modal11Art = "int076-modal-";
    VisualElement roundPerimeter;
    Image roundEmblem;
    VisualElement combatPauseCanvas, combatPauseActions;
    internal Action BakeryDefeatReturn { get; set; }

    void BuildCombatModal11()
    {
        root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/CombatModal11"));
        root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/GrowthUI/CompactInventory"));
        roundPerimeter = new VisualElement { name = "deliveryRoundPerimeter", pickingMode = PickingMode.Ignore };
        roundPerimeter.AddToClassList("round10-perimeter");
        roundEmblem = DeliveryUiKit.Image("int076-hub-icon-emblem", "deliveryRoundEmblem");
        roundEmblem.AddToClassList("round10-emblem");
        roundPerimeter.style.display = roundEmblem.style.display = DisplayStyle.None;
        approvedModal.Insert(0, roundPerimeter);
        approvedModal.Insert(1, roundEmblem);
        var pauseLayout = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/11-Pause") ??
            throw new ArgumentException("Missing 11-Pause UXML.");
        pauseLayout.CloneTree(approvedModal);
        combatPauseCanvas = approvedModal.Q("combatPauseCanvas");
        VisualElement pausePanel = combatPauseCanvas.Q("approvedCombatModalPanel");
        combatPauseActions = pausePanel.Q("pauseActions");
        combatPauseCanvas.Q("previewWorld").style.display = DisplayStyle.None;
        combatPauseCanvas.style.backgroundColor = Color.clear;
        combatPauseCanvas.RemoveFromHierarchy();
        pausePanel.Q<Label>("pauseTitle").text = approvedText.paused;
        pausePanel.Q<Label>("pauseMessage").text = approvedText.pauseBody;
        BindPauseButton("approvedResume", approvedText.resume, CloseApprovedModal, primary: true);
        BindPauseButton("approvedRestart", approvedText.restart, () => { CloseApprovedModal(); Restart(); });
        BindPauseButton("approvedAbandon", approvedText.abandon, () => ShowApprovedModal("abandon"));
        BindCombatAudioControls();
        root.RegisterCallback<GeometryChangedEvent>(_ => FitCombatModal11(approvedModalMode));
    }

    void BindPauseButton(string name, string label, Action action, bool primary = false)
    {
        var button = combatPauseActions.Q<Button>(name);
        button.text = label;
        button.clicked += action;
        DeliveryUiKit.Apply(button, Modal11Art + "pill");
        DeliveryUiKit.SetSelected(button, primary);
        DeliveryUiKit.Bind(button);
    }

    void SetCombatPauseLayout(bool visible)
    {
        if (visible && combatPauseCanvas.parent == null)
        {
            approvedModalPanel.RemoveFromHierarchy();
            approvedModal.Add(combatPauseCanvas);
        }
        else if (!visible && combatPauseCanvas.parent != null)
        {
            combatPauseCanvas.RemoveFromHierarchy();
            approvedModal.Add(approvedModalPanel);
        }
    }

    void FitCombatModal11(string mode)
    {
        if (mode == "pause")
        {
            if (combatHudViewport.width <= 0 || combatHudViewport.height <= 0) return;
            combatPauseCanvas.style.left = combatHudViewport.center.x - 960f * combatHudScale;
            combatPauseCanvas.style.top = combatHudViewport.center.y - 540f * combatHudScale;
            combatPauseCanvas.style.scale = new Scale(new Vector3(combatHudScale, combatHudScale, 1));
            return;
        }
        float verticalOffset = mode switch
        {
            "abandon" => 3,
            "defeat" => 70,
            "round" => -45,
            _ => float.NaN
        };
        if (float.IsNaN(verticalOffset))
        {
            approvedModalPanel.style.scale = StyleKeyword.Null;
            approvedModalPanel.style.translate = StyleKeyword.Null;
            return;
        }
        if (combatHudViewport.width <= 0 || combatHudViewport.height <= 0) return;
        var center = combatHudViewport.center - root.layout.size * .5f;
        approvedModalPanel.style.scale = new Scale(new Vector3(combatHudScale, combatHudScale, 1));
        approvedModalPanel.style.translate = new Translate(center.x, center.y + verticalOffset * combatHudScale);
        roundEmblem.style.left = combatHudViewport.xMin + 45 * combatHudScale;
        roundEmblem.style.top = combatHudViewport.yMin + 30 * combatHudScale;
        roundEmblem.style.width = 102 * combatHudScale;
        roundEmblem.style.height = 60 * combatHudScale;
    }

    void ApplyCombatModal11(string mode)
    {
        bool round = mode == "round";
        roundPerimeter.style.display = roundEmblem.style.display = round ? DisplayStyle.Flex : DisplayStyle.None;
        if (round)
        {
            DeliveryUiKit.Apply(approvedModal, "int076-round-harbor");
            approvedModal.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            DeliveryUiKit.Apply(roundPerimeter, "int076-run-perimeter");
            DeliveryUiKit.Apply(approvedRoundBadge, "int076-round-badge");
        }
        DeliveryUiKit.Apply(approvedModalPanel, mode switch
        {
            "pause" => Modal11Art + "pause-panel",
            "abandon" => "int078-modal-abandon-envelope",
            "receipt" => "receipt-panel",
            "save" => "int076-common-receipt-envelope",
            _ => "ux29-combat-notice-panel"
        });
        if (mode is "round" or "defeat") approvedModalPanel.style.backgroundImage = StyleKeyword.None;
        if (mode == "defeat") DeliveryUiKit.Apply(approvedModalTitle, Modal11Art + "failure-ribbon");
        else if (round) DeliveryUiKit.Apply(approvedModalTitle, "ux29-inventory-panel-owned-equipment-nameplate");
        else approvedModalTitle.style.backgroundImage = StyleKeyword.None;
        approvedModalIcon.style.display = round ? DisplayStyle.None : DisplayStyle.Flex;
        approvedModalIcon.image = DeliveryUiKit.Art(mode switch
        {
            "pause" or "abandon" => "int076-common-wax-seal",
            "defeat" => "int076-hub-icon-emblem",
            "save" => "int076-common-wait-spinner",
            _ => "icon-check"
        });
        approvedRoundBadge.style.display = round ? DisplayStyle.Flex : DisplayStyle.None;
        FitCombatModal11(mode);
    }

    void ApplyCombatModalButton11(Button button, bool primary)
    {
        if (approvedModalMode == "round")
        {
            DeliveryUiKit.Apply(button, "ux29-inventory-button-swap");
            DeliveryUiKit.SetSelected(button, primary);
            return;
        }
        string icon = button.name switch
        {
            "approvedResume" => "menu-play",
            "approvedRestart" or "approvedDefeatRestart" => "menu-restart",
            "approvedAbandon" or "approvedAbandonConfirm" => "menu-flag",
            "approvedAbandonCancel" => "menu-back",
            "approvedDefeatReturn" => BakeryDefeatReturn == null ? "menu-back" : "menu-book",
            _ => null
        };
        if (icon == null)
        {
            DeliveryUiKit.Apply(button, primary ? "ux29-common-primary" : "ux29-common-button");
            return;
        }
        DeliveryUiKit.Apply(button, Modal11Art + "pill");
        DeliveryUiKit.SetSelected(button, primary);
        var image = DeliveryUiKit.Image(Modal11Art + icon, button.name + "Icon");
        image.AddToClassList("modal11-button-icon");
        button.Add(image);
    }

    void ReturnFromDefeat11()
    {
        if (BakeryDefeatReturn != null) onClose = BakeryDefeatReturn;
        Close();
        if (!disposed && ApprovedSaveBlocked)
        {
            approvedFailureShown = false;
            ShowApprovedModal("save");
        }
    }
}
