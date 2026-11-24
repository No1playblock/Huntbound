using System;
using System.Collections.Generic;
using Delivery.RecoveryExpedition.Product;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class HuntView
{
    [Serializable] private sealed class RecoveryRecordText
    {
        public string heading, number, exploring, eligible, pending, inspect, recover, askAbandon, confirmAbandon,
            cancel, warning, failure, stateExploring, stateEligible, statePending, stateConfirm;
    }
    private RecoveryRecordText recoveryRecordText;
    private VisualElement recoveryRecordPanel;
    private ChapterDispatchScreen recoveryRecordScreen;
    private Button recoveryRecordBack;
    private RecoveryRecordApproval recoveryRecordConfirmation;
    private bool recoveryRecordQueued, recoveryRecordActionFailed;

    private void QueueRecoveryRecordPanel()
    {
        if (chapterLaunch == null || recoveryRecordQueued) return;
        recoveryRecordQueued = true;
        chapterLaunch.schedule.Execute(() => { recoveryRecordQueued = false; RefreshRecoveryRecordPanel(); }).ExecuteLater(1);
    }
    private void RemoveRecoveryRecordPanel()
    {
        if (recoveryRecordScreen != null)
        {
            var root = recoveryRecordScreen.Root;
            root.RemoveFromClassList("record11d-active");
            root.RemoveFromClassList("record11d-split");
            root.UnregisterCallback<KeyDownEvent>(RecoveryRecordTab, TrickleDown.TrickleDown);
        }
        if (recoveryRecordBack?.parent != null)
        {
            recoveryRecordBack.RemoveFromClassList("b-record-return");
            recoveryRecordBack.Q("bRecordBackIcon")?.RemoveFromHierarchy();
            DeliveryUiKit.Apply(recoveryRecordBack, "int076-back");
        }
        recoveryRecordPanel?.RemoveFromHierarchy();
        recoveryRecordBack = null;
        recoveryRecordPanel = null;
        recoveryRecordScreen = null;
        recoveryRecordConfirmation = null;
        recoveryRecordActionFailed = false;
    }

    private void RecoveryRecordButton(VisualElement row, string label, string id, string icon, Action action)
    {
        var button = new Button(() =>
        {
            row.SetEnabled(false);
            recoveryRecordActionFailed = false;
            try { action(); }
            catch (Exception error)
            {
                Debug.LogException(error);
                recoveryRecordActionFailed = true;
            }
            chapterDispatch?.Refresh();
            QueueRecoveryRecordPanel();
        }) { name = id, text = label };
        button.AddToClassList("b-record-button");
        DecorateRecoveryRecordButton(button, icon);
        DeliveryUiKit.Bind(button);
        row.Add(button);
    }

    private static void DecorateRecoveryRecordButton(Button button, string icon, string iconName = null)
    {
        DeliveryUiKit.Apply(button, "int076-modal-pill");
        var image = DeliveryUiKit.Image("int076-modal-menu-" + icon, iconName);
        image.AddToClassList("record11d-icon");
        button.Add(image);
    }

    private void RecoveryRecordTab(KeyDownEvent evt)
    {
        if (evt.keyCode != KeyCode.Tab || recoveryRecordPanel == null) return;
        var buttons = new List<Button>();
        foreach (var element in recoveryRecordPanel.Q("bRecordActions").Children())
            if (element is Button button && button.enabledInHierarchy) buttons.Add(button);
        if (recoveryRecordBack != null) buttons.Add(recoveryRecordBack);
        if (buttons.Count == 0) return;
        int focused = buttons.FindIndex(button => ReferenceEquals(button, recoveryRecordScreen.Root.focusController.focusedElement));
        int next = focused < 0 ? 0 : (focused + (evt.shiftKey ? -1 : 1) + buttons.Count) % buttons.Count;
        buttons[next].Focus();
        evt.PreventDefault();
        evt.StopImmediatePropagation();
    }

    private void MountRecoveryRecordPanel(ChapterDispatchScreen screen, Button back)
    {
        RemoveRecoveryRecordPanel();
        var tree = Resources.Load<VisualTreeAsset>("Delivery/RecoveryExpedition/Product/RecoveryRecordPanel");
        var style = Resources.Load<StyleSheet>("Delivery/RecoveryExpedition/Product/RecoveryRecordStyles");
        var buttonStyle = Resources.Load<StyleSheet>("Delivery/CombatModal11");
        if (tree == null || style == null || buttonStyle == null) throw new ArgumentException("Missing B recovery panel.");
        if (!screen.Root.styleSheets.Contains(style)) screen.Root.styleSheets.Add(style);
        if (!screen.Root.styleSheets.Contains(buttonStyle)) screen.Root.styleSheets.Add(buttonStyle);
        recoveryRecordScreen = screen;
        recoveryRecordPanel = tree.CloneTree().Q("bRecordOverlay");
        DeliveryUiKit.Apply(recoveryRecordPanel, "int076-common-dimmer");
        DeliveryUiKit.Apply(recoveryRecordPanel.Q("bRecordPanel"), "int076-record11d-interrupted-folder");
        DeliveryUiKit.Apply(recoveryRecordPanel.Q("bRecordEntry"), "int076-record11d-entry");
        recoveryRecordPanel.Q<Image>("bRecordSpinner").image = DeliveryUiKit.Art("int076-common-wait-spinner");
        recoveryRecordPanel.Q<Image>("bRecordEmblem").image = DeliveryUiKit.Art("int076-hub-icon-emblem");
        var parent = back.parent;
        parent.Insert(parent.IndexOf(back), recoveryRecordPanel);
        screen.Root.AddToClassList("record11d-active");
        screen.Root.RegisterCallback<KeyDownEvent>(RecoveryRecordTab, TrickleDown.TrickleDown);
    }

    private void RefreshRecoveryRecordPanel()
    {
        var screen = chapterDispatch;
        if (screen == null || screen.Root.parent == null) { RemoveRecoveryRecordPanel(); return; }
        screen.RecoveryPresentationChanged = QueueRecoveryRecordPanel;
        var back = screen.Root.Q<Button>("chapterReturn");
        if (!screen.ShowsRecoveryDispatch || back == null) { RemoveRecoveryRecordPanel(); return; }
        var b = RecoveryProductSettlement.Current;
        if (b.Session != null) { RemoveRecoveryRecordPanel(); return; }
        var review = b.PendingRecovery;
        if (review == null && b.InterruptedRunId != null) review = b.ReviewRecord(b.InterruptedRunId);
        if (review == null) { RemoveRecoveryRecordPanel(); return; }
        if (recoveryRecordText == null)
        {
            var asset = Resources.Load<TextAsset>("Delivery/RecoveryExpedition/Product/RecoveryRecordText");
            if (asset == null) throw new ArgumentException("Missing B recovery text.");
            recoveryRecordText = JsonUtility.FromJson<RecoveryRecordText>(asset.text);
        }
        if (recoveryRecordPanel == null || !ReferenceEquals(recoveryRecordScreen, screen))
            MountRecoveryRecordPanel(screen, back);
        if (!ReferenceEquals(recoveryRecordBack, back))
        {
            recoveryRecordBack = back;
            back.AddToClassList("b-record-return");
            DecorateRecoveryRecordButton(back, "back", "bRecordBackIcon");
        }

        string runId = review.Token.stamp.runId;
        if (recoveryRecordConfirmation != null && (recoveryRecordConfirmation.Token.stamp.runId != runId ||
            recoveryRecordConfirmation.State != review.State || recoveryRecordConfirmation.Revision != review.Revision)) recoveryRecordConfirmation = null;
        recoveryRecordPanel.Q<Label>("bRecordHeading").text = recoveryRecordText.heading;
        recoveryRecordPanel.Q<Label>("bRecordNumber").text = string.Format(recoveryRecordText.number, runId);
        bool confirming = recoveryRecordConfirmation != null;
        bool eligible = review.State == DeliveryGrowthV2RunState.Eligible;
        recoveryRecordPanel.Q<Image>("ux29RecoveryRecordIcon").image = DeliveryUiKit.Art(confirming
            ? "int076-record11d-icon-warning-ink" : "int076-hub-medal-recovery");
        recoveryRecordPanel.Q<Image>("bRecordSpinner").style.display = b.Blocked ? DisplayStyle.Flex : DisplayStyle.None;
        var state = recoveryRecordPanel.Q<Label>("bRecordState");
        state.text = b.Blocked ? recoveryRecordText.statePending : confirming ? recoveryRecordText.stateConfirm :
            eligible ? recoveryRecordText.stateEligible : recoveryRecordText.stateExploring;
        state.EnableInClassList("b-record-state-pending", b.Blocked);
        DeliveryUiKit.Apply(state, b.Blocked ? "int076-receipt-seal-pending" : "int076-record11d-seal-record");
        recoveryRecordPanel.Q<Label>("bRecordStatus").text = b.Blocked ? recoveryRecordText.pending :
            recoveryRecordActionFailed ? recoveryRecordText.failure : confirming ? recoveryRecordText.warning :
            eligible ? recoveryRecordText.eligible : recoveryRecordText.exploring;
        screen.Root.EnableInClassList("record11d-split", !b.Blocked);
        var row = recoveryRecordPanel.Q("bRecordActions"); row.Clear();
        row.SetEnabled(true);
        if (b.Blocked) RecoveryRecordButton(row, b.Text.retry, "bRecordRetry", "restart", () => b.Retry());
        else if (confirming)
        {
            var approved = recoveryRecordConfirmation;
            RecoveryRecordButton(row, recoveryRecordText.confirmAbandon, "bRecordConfirmAbandon", "flag", () => b.AbandonRecord(approved, true));
            RecoveryRecordButton(row, recoveryRecordText.cancel, "bRecordCancelAbandon", "back", () => recoveryRecordConfirmation = null);
        }
        else
        {
            var approved = review;
            RecoveryRecordButton(row, recoveryRecordText.inspect, "bRecordInspect", "book", () => b.Requery(runId));
            if (eligible)
                RecoveryRecordButton(row, recoveryRecordText.recover, "bRecordRecover", "restart", () => b.RecoverRecord(approved));
            else RecoveryRecordButton(row, recoveryRecordText.askAbandon, "bRecordAskAbandon", "flag", () => recoveryRecordConfirmation = approved);
        }
    }
}

