using System;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    private DeliveryCentralPresentation centralUi;
    private VisualElement centralCombatOverlay, centralCombatActions;
    private Label centralCombatState, centralCombatHeading;
    private string centralCombatKey;
    private bool centralSaving;
    private bool CentralCombatInputBlocked => centralCombatOverlay != null && centralCombatOverlay.style.display != DisplayStyle.None;

    private void BuildCentralCombat()
    {
        centralUi = DeliveryCentralPresentation.Load();
        var sheet = Resources.Load<StyleSheet>(centralUi.styleResource);
        if (sheet == null) throw new ArgumentException("Missing central combat stylesheet.");
        root.styleSheets.Add(sheet);
        warehouseComplete.name = "centralPrepareConfirm"; warehouseComplete.text = centralUi.prepare;
        centralCombatOverlay = new VisualElement { name = "centralCombatOverlay", pickingMode = PickingMode.Position };
        centralCombatOverlay.AddToClassList("central-overlay"); centralCombatOverlay.style.display = DisplayStyle.None;
        var panel = new VisualElement { name = "centralCombatPanel" }; panel.AddToClassList("central-panel");
        centralCombatHeading = new Label(centralUi.confirmTitle); centralCombatHeading.AddToClassList("central-heading"); panel.Add(centralCombatHeading);
        var note = new Label(centralUi.confirmNote); note.AddToClassList("central-text"); panel.Add(note);
        centralCombatState = new Label { name = "centralCombatState" }; centralCombatState.AddToClassList("central-state"); panel.Add(centralCombatState);
        centralCombatActions = new VisualElement(); centralCombatActions.AddToClassList("central-actions"); panel.Add(centralCombatActions);
        centralCombatOverlay.Add(panel); root.Add(centralCombatOverlay);
    }
    private void ShowCentralConfirmation()
    {
        var binding = Warehouse.Central.Binding;
        if (!Warehouse.Region.CompletionEligible || binding.Blocked || !binding.EligibilityReady) return;
        ClearWarehouseInput(); centralCombatOverlay.style.display = DisplayStyle.Flex; centralCombatKey = null; Render();
    }
    private void CentralCombatAction(string text, string name, Action action)
    {
        var button = Button(text, name, action); button.AddToClassList("central-button"); centralCombatActions.Add(button);
    }
    private void RenderCentralCombat()
    {
        var binding = Warehouse.Central.Binding; var region = Warehouse.Region;
        objective.text = centralUi.title + " · " + Warehouse.Definition.Room(region.CurrentRoomId).title;
        message.text = binding.Receipt != null ? centralUi.Result(binding.Receipt) : binding.Error != null ? centralUi.unknown :
            region.CompletionEligible ? centralUi.eligible : region.EncounterActive ? centralUi.fighting : centralUi.navigation;
        phaseLabel.text = centralUi.policy + " · " + centralUi.noReward;
        var restart = root.Q<Button>("deliveryRestart"); restart.style.display = DisplayStyle.None;
        var exit = root.Q<Button>("deliveryExit"); exit.text = centralUi.quit;
        exit.SetEnabled(!binding.Blocked && !region.CompletionEligible);
        warehouseComplete.style.display = region.CompletionEligible && !binding.Blocked && !CentralCombatInputBlocked ? DisplayStyle.Flex : DisplayStyle.None;
        if (binding.Error != null || binding.Receipt != null) centralCombatOverlay.style.display = DisplayStyle.Flex;
        if (!CentralCombatInputBlocked) return;
        centralCombatOverlay.style.left = safe.style.left;
        centralCombatOverlay.style.right = safe.style.right;
        centralCombatOverlay.style.top = safe.style.top;
        centralCombatOverlay.style.bottom = safe.style.bottom;
        centralCombatOverlay.BringToFront();
        controls.style.display = DisplayStyle.None; exit.SetEnabled(false); warehouseComplete.style.display = DisplayStyle.None;
        string key = centralSaving ? "saving" : binding.Error != null ? "error" : binding.Receipt != null ? "receipt" : "confirm";
        if (key == centralCombatKey) return;
        centralCombatKey = key; centralCombatActions.Clear();
        centralCombatHeading.text = key == "receipt" ? centralUi.title : key == "error" ? centralUi.readError : centralUi.confirmTitle;
        centralCombatState.text = centralSaving ? centralUi.saving : binding.Error != null ? centralUi.unknown :
            binding.Receipt != null ? centralUi.Result(binding.Receipt) + "\n" + centralUi.noReward : centralUi.eligible;
        if (centralSaving) return;
        if (binding.Error != null)
            CentralCombatAction(centralUi.retry, "centralProgressRetry", () =>
            { Warehouse.RetryProgress(); SyncWarehouseRun(); centralCombatKey = null; Render(); });
        else if (binding.Receipt != null)
            CentralCombatAction(centralUi.returnTitle, "centralReturnTitle", Close);
        else
        {
            CentralCombatAction(centralUi.confirm, "centralDeliveryConfirm", () =>
            {
                if (centralSaving || binding.Blocked) return;
                centralSaving = true; centralCombatKey = null; Render();
                try { Warehouse.Complete(); SyncWarehouseRun(); }
                finally { centralSaving = false; centralCombatKey = null; Render(); }
            });
            CentralCombatAction(centralUi.cancel, "centralConfirmCancel", () =>
            {
                if (binding.Blocked || binding.Pending.HasValue) return;
                centralCombatOverlay.style.display = DisplayStyle.None; centralCombatKey = null; Render(); warehouseComplete.Focus();
            });
        }
        centralCombatActions.Q<Button>()?.Focus();
    }
}
