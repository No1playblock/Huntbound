using System;
using System.Linq;
using Delivery.RecoveryExpedition;
using Delivery.RecoveryExpedition.Product;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    const float RecoveryCanvasWidth = 1920;
    const float RecoveryCanvasHeight = 1080;
    string recoverySelectionArt;
    string recoverySelectionStyledKey;

    bool RenderRecoverySelection10()
    {
        string backdrop = RecoveryProductBlocked ? null : RecoverySession.State switch
        {
            RecoveryState.ChoosingRoute => "route-warehouse",
            RecoveryState.ChoosingBuff => "boon-warehouse",
            RecoveryState.Supply => "supply-warehouse",
            RecoveryState.Moving when approvedSupplyNode == RecoverySession.CurrentNode.id => "supply-warehouse",
            _ => null
        };
        if (backdrop == null)
        {
            ResetRecoverySelection10();
            return false;
        }

        if (recoverySelectionArt != backdrop)
        {
            if (recoverySelectionArt == null)
            {
                var style = Resources.Load<StyleSheet>("Delivery/RecoveryExpedition/Product/RunChoice10");
                if (!recoveryPanel.styleSheets.Contains(style)) recoveryPanel.styleSheets.Add(style);
                var inventory = Resources.Load<StyleSheet>("Delivery/GrowthUI/CompactInventory");
                if (!recoveryPanel.styleSheets.Contains(inventory)) recoveryPanel.styleSheets.Add(inventory);
                recoveryMenu.AddToClassList("run-choice-canvas");
            }
            recoverySelectionArt = backdrop;
            if (backdrop == "route-warehouse")
                recoveryPanel.style.backgroundImage = recoveryMenu.Q("recoveryRouteLayout").Q("background").style.backgroundImage;
            else
                DeliveryUiKit.Apply(recoveryPanel, "int076-run-choice-" + backdrop);
            recoveryPanel.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            recoveryMenu.style.backgroundImage = StyleKeyword.None;
            recoveryMenu.style.backgroundColor = Color.clear;
        }
        FitRecoverySelection10();
        if (recoverySelectionStyledKey == recoveryMenuKey) return true;
        recoverySelectionStyledKey = recoveryMenuKey;

        if (backdrop == "route-warehouse") return true;

        recoveryMenu.Insert(0, RecoveryImage10("int076-run-perimeter", "run-choice-perimeter"));
        recoveryMenu.Insert(1, RecoveryImage10("int076-hub-icon-emblem", "run-choice-emblem"));
        var title = recoveryMenu.Q<Label>(className: "b-copy");
        title?.AddToClassList("run-choice-heading");
        var cards = recoveryMenu.Q(className: "ux29-recovery-cards");
        if (cards != null) cards.AddToClassList("run-choice-buffs");

        foreach (var button in recoveryMenu.Query<Button>().ToList())
        {
            string name = button.name;
            bool selected = name == "bProductBuffNone" ? approvedChoice == "" : name == "bProductBuff-" + approvedChoice;
            if (name.StartsWith("bProductBuff-", StringComparison.Ordinal))
                StyleRecoveryBuff10(button, name.Substring("bProductBuff-".Length));
            else
            {
                bool primary = name is "bProductBuffConfirm" or "bProductSupply" or "bProductNext";
                DeliveryUiKit.Apply(button, primary ? "ux29-inventory-button-swap" : "ux29-inventory-button-back");
                button.AddToClassList("run-choice-action");
            }
            DeliveryUiKit.Bind(button);
            DeliveryUiKit.SetSelected(button, selected);
        }
        return true;
    }

    void FitRecoverySelection10()
    {
        var safeArea = combatHudViewport;
        if (!(safeArea.width > 0 && safeArea.height > 0)) safeArea = root.contentRect;
        if (!(safeArea.width > 0 && safeArea.height > 0)) return;
        float scale = Mathf.Min(safeArea.width / RecoveryCanvasWidth, safeArea.height / RecoveryCanvasHeight);
        recoveryMenu.style.left = safeArea.center.x - RecoveryCanvasWidth * .5f;
        recoveryMenu.style.top = safeArea.center.y - RecoveryCanvasHeight * .5f;
        recoveryMenu.style.scale = new Scale(new Vector3(scale, scale, 1));
    }

    void ResetRecoverySelection10()
    {
        if (recoverySelectionArt == null) return;
        recoverySelectionArt = recoverySelectionStyledKey = null;
        recoveryMenu.RemoveFromClassList("run-choice-canvas");
        recoveryMenu.style.left = recoveryMenu.style.top = StyleKeyword.Null;
        recoveryMenu.style.scale = StyleKeyword.Null;
        // The shared presenter reapplies the activity and save-state visual.
        themedRecoveryMenuKey = null;
    }

    void BuildRecoveryRoute10(RecoveryProductSession session, RecoveryToken token)
    {
        var layout = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/10-RouteChoice") ??
            throw new ArgumentException("Missing 10-RouteChoice UXML.");
        layout.CloneTree(recoveryMenu);
        var route = recoveryMenu.Q("recoveryRouteLayout");
        route.Q<Label>("routeTitle").text = approvedText.routeTitle;
        BindRecoveryRouteCard(route, "bProductSafe", "safe", session.Content.safeLabel);
        BindRecoveryRouteCard(route, "bProductRisk", "risk", session.Content.riskLabel);
        var confirm = route.Q<Button>("bProductRouteConfirm");
        confirm.text = approvedText.confirmSelection;
        BindRecoveryButton(confirm, () =>
        {
            if (approvedChoice != null && session.ChooseBranch(token, approvedChoice))
                AdvanceRecoveryRoom(session, session.Token);
        });
        DeliveryUiKit.Bind(confirm);
        UpdateRecoveryRouteSelection(route);
    }

    void BindRecoveryRouteCard(VisualElement route, string buttonId, string choice, string caption)
    {
        var button = route.Q<Button>(buttonId);
        var parts = caption.Split(new[] { " · " }, 2, StringSplitOptions.None);
        button.tooltip = caption;
        button.Q<Label>(choice + "Title").text = parts[0];
        button.Q<Label>(choice + "Reward").text = parts.Length == 2 ? parts[1] : string.Empty;
        BindRecoveryButton(button, () =>
        {
            approvedChoice = choice;
            UpdateRecoveryRouteSelection(route);
        });
        DeliveryUiKit.Bind(button);
    }

    void UpdateRecoveryRouteSelection(VisualElement route)
    {
        route.Q<Button>("bProductSafe").EnableInClassList("approved-export-selected", approvedChoice == "safe");
        route.Q<Button>("bProductRisk").EnableInClassList("approved-export-selected", approvedChoice == "risk");
    }

    void StyleRecoveryBuff10(Button button, string id)
    {
        var effect = RecoverySession.Content.route.buffs.Single(buff => buff.id == id).effect;
        string art = effect switch
        {
            RecoveryEffect.BasicHp => "icon-attack-ink",
            RecoveryEffect.BasicGuard => "icon-buff-basic-guard-ink",
            RecoveryEffect.ResendHp => "icon-buff-resend-hp-ink",
            RecoveryEffect.MaximumHealth => "icon-buff-max-health-ink",
            _ => throw new ArgumentOutOfRangeException(nameof(effect))
        };
        button.AddToClassList("run-choice-buff");
        DeliveryUiKit.Apply(button, "int076-run-choice-run-effect-card");
        button.Add(RecoveryImage10("int076-run-choice-" + art, "run-choice-buff-icon"));
        var title = approvedText.buffs?.FirstOrDefault(visual => visual.id == id)?.title;
        if (string.IsNullOrEmpty(title)) return;
        button.tooltip = button.text;
        button.Add(RecoveryLabel10(title, "run-choice-buff-title"));
        button.Add(RecoveryLabel10(button.text, "run-choice-buff-effect"));
        button.text = string.Empty;
    }

    void BuildRecoverySupply10(int before, int after, bool resolved)
    {
        var ledger = new VisualElement { name = "recoverySupplyLedger", pickingMode = PickingMode.Ignore };
        ledger.AddToClassList("run-choice-supply-ledger");
        DeliveryUiKit.Apply(ledger, "int076-run-choice-supply-ledger");
        ledger.Add(RecoveryImage10(resolved ? "int076-run-choice-icon-check" : "int076-run-choice-icon-supply-ink", "run-choice-supply-symbol"));
        var beforeLabel = RecoveryLabel10(approvedText.supplyBeforeLabel, "run-choice-supply-caption");
        beforeLabel.AddToClassList("run-choice-supply-before");
        ledger.Add(beforeLabel);
        var current = RecoveryLabel10(before.ToString(), "run-choice-supply-value");
        current.name = "recoverySupplyBefore";
        current.AddToClassList("run-choice-supply-before");
        ledger.Add(current);
        ledger.Add(RecoveryImage10("int076-upgrade-transition-chevrons", "run-choice-supply-arrow"));
        var afterLabel = RecoveryLabel10(approvedText.supplyAfterLabel, "run-choice-supply-caption");
        afterLabel.AddToClassList("run-choice-supply-after");
        ledger.Add(afterLabel);
        var preview = RecoveryLabel10(after.ToString(), "run-choice-supply-value");
        preview.name = "recoverySupplyAfter";
        preview.AddToClassList("run-choice-supply-after");
        preview.EnableInClassList("run-choice-supply-improved", after > before);
        ledger.Add(preview);
        var summary = RecoveryLabel10(string.Format(recoveryText.supplyPreview, after - before), "run-choice-supply-copy");
        summary.name = "recoverySupplyDelta";
        ledger.Add(summary);
        recoveryMenu.Add(RecoveryImage10("int076-run-choice-supply-chest", "run-choice-supply-chest"));
        recoveryMenu.Add(ledger);
        RecoveryLabel(RecoverySession.Content.nodes.Single(node => node.id == RecoverySession.CurrentNode.id).title);
    }

    static Image RecoveryImage10(string art, string css)
    {
        var image = DeliveryUiKit.Image(art);
        image.AddToClassList(css);
        return image;
    }

    static Label RecoveryLabel10(string text, string css)
    {
        var label = new Label(text) { pickingMode = PickingMode.Ignore };
        label.AddToClassList(css);
        return label;
    }
}
