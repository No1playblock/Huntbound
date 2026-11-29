using System;
using UnityEngine;
using UnityEngine.UIElements;

internal sealed class DeliveryReceipt04 : VisualElement
{
    const int Width = 1920;
    const int Height = 1080;
    readonly VisualTreeAsset layout;
    readonly VisualElement canvas, rewards;
    readonly Button routeAction, upgradeAction, closeAction;
    readonly Button[] authoredRewards;
    readonly bool stageSettlement;
    int rewardIndex;

    internal sealed class StageSummary
    {
        public string Number, Name, Mode, FinalRoomLabel, FinalRoom;
    }

    public DeliveryReceipt04(bool repeat, string title, string chapter, string status, string rewardTitle,
        StageSummary stage = null)
    {
        stageSettlement = stage != null;
        AddToClassList("receipt04");
        DeliveryUiKit.Apply(this, repeat ? "int076-receipt-depot" : "int076-receipt-street");
        style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
        string layoutName = stageSettlement ? "04-StageSettlement" : "04-DeliveryReceipt";
        layout = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/" + layoutName)
            ?? throw new ArgumentException("Missing receipt layout " + layoutName);
        canvas = layout.Instantiate();
        canvas.AddToClassList("receipt04-canvas");
        if (!stageSettlement)
            canvas.Q("receiptBakeryInk").style.display = repeat ? DisplayStyle.None : DisplayStyle.Flex;
        canvas.pickingMode = PickingMode.Ignore;
        Add(canvas);
        var backdrop = canvas.Q("background");
        DeliveryUiKit.Apply(backdrop, repeat ? "int076-receipt-depot" : "int076-receipt-street");
        backdrop.pickingMode = PickingMode.Ignore;
        canvas.Q<Label>("receiptTitle").text = title;
        canvas.Q<Label>("receiptSubtitle").text = stage?.Name ?? chapter;
        if (stageSettlement)
        {
            canvas.Q<Label>("receiptStageNumber").text = stage.Number;
            canvas.Q<Label>("receiptStageMode").text = stage.Mode;
            canvas.Q<Label>("receiptFinalRoomLabel").text = stage.FinalRoomLabel;
            canvas.Q<Label>("receiptFinalRoom").text = stage.FinalRoom;
        }
        canvas.Q<Label>("growthPaidStatus").text = status;
        canvas.Q<Label>("receiptHeading").text = rewardTitle;
        canvas.Q("receiptPaper").name = "growthSettlementCard";
        rewards = canvas.Q("growthReceiptItems");
        authoredRewards = new[] { rewards.Q<Button>("weaponReward"), rewards.Q<Button>("partReward") };
        routeAction = canvas.Q<Button>("showDispatch");
        upgradeAction = canvas.Q<Button>("showUpgrade");
        closeAction = canvas.Q<Button>("receiptClose");
        styleSheets.Add(Resources.Load<StyleSheet>("Delivery/GrowthUI/Receipt04"));
        styleSheets.Add(Resources.Load<StyleSheet>("Delivery/GrowthUI/CompactInventory"));
        foreach (var element in new[] { routeAction, upgradeAction, closeAction,
                     authoredRewards[0], authoredRewards[1] })
            if (element != null) element.style.display = DisplayStyle.None;
        RegisterCallback<GeometryChangedEvent>(Fit);
    }

    void Fit(GeometryChangedEvent evt)
    {
        var size = evt.newRect.size;
        if (size.x <= 0 || size.y <= 0) return;
        var safe = new Rect(Vector2.zero, size);
        if (Application.isMobilePlatform && Screen.width > 0 && Screen.height > 0)
        {
            var area = Screen.safeArea;
            safe = new Rect(area.xMin / Screen.width * size.x, (Screen.height - area.yMax) / Screen.height * size.y,
                area.width / Screen.width * size.x, area.height / Screen.height * size.y);
        }
        float scale = Mathf.Min(safe.width / Width, safe.height / Height);
        canvas.style.left = safe.center.x - Width * .5f;
        canvas.style.top = safe.center.y - Height * .5f;
        canvas.style.scale = new Scale(new Vector3(scale, scale, 1));
    }

    public void Reward(string id, string icon, string label, long quantity, Action open = null)
    {
        var slot = rewardIndex < authoredRewards.Length
            ? authoredRewards[rewardIndex] : layout.Instantiate().Q<Button>("partReward");
        rewardIndex++;
        string prefix = slot.name == "weaponReward" ? "weaponReward" : "partReward";
        if (slot.parent != rewards) rewards.Add(slot);
        slot.name = id;
        slot.style.display = DisplayStyle.Flex;
        slot.text = "";
        if (!stageSettlement) DeliveryUiKit.Apply(slot, "int076-receipt-reward-card");
        var picture = slot.Q(prefix + "Icon");
        DeliveryUiKit.Apply(picture, icon);
        picture.name = id + "Icon";
        picture.pickingMode = PickingMode.Ignore;
        var itemName = slot.Q<Label>(prefix + "Name");
        itemName.text = label;
        itemName.pickingMode = PickingMode.Ignore;
        var amount = slot.Q<Label>(prefix + "Amount");
        amount.text = "×" + quantity;
        amount.pickingMode = PickingMode.Ignore;
        if (open == null)
        {
            slot.pickingMode = PickingMode.Ignore;
            slot.focusable = false;
        }
        else
        {
            slot.clicked += open;
            DeliveryUiKit.Bind(slot);
        }
    }

    public void ActionButton(string id, string caption, string art, string placement, Action action, string icon = null)
    {
        var button = placement switch
        {
            "route-first" or "route-repeat" => routeAction,
            "upgrade" => upgradeAction,
            "close" => closeAction,
            _ => throw new ArgumentOutOfRangeException(nameof(placement))
        };
        button.name = id;
        button.text = caption;
        button.style.display = DisplayStyle.Flex;
        button.clicked += action;
        if (!stageSettlement) DeliveryUiKit.Apply(button, art);
        var image = button.Q<Image>("actionIcon");
        button.EnableInClassList("receipt04-no-action-icon", icon == null);
        if (icon != null)
        {
            if (image == null) throw new ArgumentException("Missing authored receipt action icon.");
            image.image = DeliveryUiKit.Art(icon);
        }
        DeliveryUiKit.Bind(button);
    }
}
