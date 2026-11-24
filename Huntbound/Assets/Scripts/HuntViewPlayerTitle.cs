using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class HuntView
{
    [Serializable] sealed class PlayerTitleText
    {
        public string heading, note, main, mainDetail, activities, inventory, inventoryDetail, recovery, upgrade;
        public string mainIcon,inventoryIcon,upgradeIcon;
        public string lockedDetails, recoveryRequired, stageNumber, stageRequirements;
        public PlayerTitleActivity[] entries;
    }
    [Serializable] sealed class PlayerTitleActivity { public string name, label, offerId, icon; }
    VisualElement playerTitleRecovery;
    PlayerTitleActivity[] approvedTitleActivities;
    PlayerTitleText playerTitleText;


    void BuildPlayerTitle(VisualElement root)
    {
        var asset = Resources.Load<TextAsset>("Delivery/PlayerTitle/Presentation");
        var tree = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/05-Hub");
        var style = Resources.Load<StyleSheet>("Delivery/PlayerTitle/PlayerTitle");
        var text = asset == null ? null : JsonUtility.FromJson<PlayerTitleText>(asset.text);
        if (text == null || string.IsNullOrWhiteSpace(text.heading) || text.entries == null ||
            text.entries.Any(e => e == null || string.IsNullOrWhiteSpace(e.name) || string.IsNullOrWhiteSpace(e.offerId)) ||
            tree == null || style == null)
            throw new ArgumentException("Missing or invalid Delivery/PlayerTitle presentation.");

        playerTitleText = text;
        root.styleSheets.Add(style);
        DeliveryUiKit.Style(root);
        InstallApprovedGrowthNavigation(root);

        titleContent.name = "playerTitle";
        titleContent.AddToClassList("player-title");
        titleContent.style.left = titleContent.style.top = titleContent.style.right = titleContent.style.bottom = 0;
        titleContent.style.width = titleContent.style.height = Length.Percent(100);
        titleContent.style.maxWidth = titleContent.style.maxHeight = StyleKeyword.None;
        titleContent.style.paddingLeft = titleContent.style.paddingRight = 0;
        titleContent.style.paddingTop = titleContent.style.paddingBottom = 0;
        titleContent.style.backgroundImage = StyleKeyword.None;
        titleContent.style.backgroundColor = Color.clear;
        var legacy = new VisualElement { name = "titleLegacyEntries" };
        legacy.style.display = DisplayStyle.None;
        foreach (var child in titleContent.Children().ToArray()) legacy.Add(child);
        titleContent.Add(legacy);

        var layout = tree.CloneTree();
        layout.pickingMode = PickingMode.Ignore;
        layout.style.position = Position.Absolute;
        layout.style.left = layout.style.top = layout.style.right = layout.style.bottom = 0;
        titleContent.Add(layout);
        var canvas = RequireHubElement<VisualElement>(layout, "playerHubCanvas");
        var backdrop = RequireHubElement<VisualElement>(canvas, "background");
        titleBackdrop.style.backgroundImage = backdrop.style.backgroundImage;
        titleBackdrop.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
        void FitCanvas()
        {
            var view = titleContent.contentRect.size;
            var size = canvas.layout.size;
            if (!(view.x > 0 && view.y > 0 && size.x > 0 && size.y > 0)) return;
            var scale = Mathf.Min(view.x / size.x, view.y / size.y);
            canvas.style.left = (view.x - size.x) * 0.5f;
            canvas.style.top = (view.y - size.y) * 0.5f;
            canvas.style.scale = new Scale(new Vector3(scale, scale, 1));
        }
        titleContent.RegisterCallback<GeometryChangedEvent>(_ => FitCanvas());
        canvas.RegisterCallback<GeometryChangedEvent>(_ => FitCanvas());

        RequireHubElement<Label>(canvas, "mainHeading").text = text.heading;
        chapterLaunch.RemoveFromHierarchy();
        chapterLaunch = BindHubButton(canvas, "chapterDispatchOpen", text.main, "int076-hub-activity-card", OpenPlayerStory);
        bool inventoryEnabled = growthHubOpen.enabledSelf;
        growthHubOpen.RemoveFromHierarchy();
        growthHubOpen = BindHubButton(canvas, "deliveryGrowthOpen", text.inventory, "int076-hub-secondary-button",
            () => OpenBakeryGrowthHub(null));
        growthHubOpen.SetEnabled(inventoryEnabled);
        BindHubButton(canvas, "playerUpgradeOpen", text.upgrade, "int076-hub-secondary-button", () =>
            OpenBakeryGrowthHub(null, DeliveryGrowthUIPage.Maintenance, canvas.Q<Button>("playerUpgradeOpen")));

        approvedTitleActivities = text.entries.Where(entry => canvas.Q<Button>(entry.name) != null).ToArray();
        foreach (var activity in approvedTitleActivities)
            BindHubButton(canvas, activity.name, activity.label, "int076-hub-activity-card", () => OpenPlayerActivity(activity.offerId));

        var recovery = RequireHubElement<VisualElement>(canvas, "playerHubRecovery");
        growthHubState.AddToClassList("player-title-save-state");
        recovery.Add(growthHubState);
        recovery.Add(growthHubRecovery);
        chapterError.AddToClassList("player-title-error");
        recovery.Add(chapterError);
        playerTitleRecovery = new VisualElement { name = "playerTitleRecovery" };
        centralSelect.text = text.recovery;
        centralSelect.RemoveFromClassList("central-launch");
        centralSelect.AddToClassList("hub-recovery-action");
        DeliveryUiKit.Apply(centralSelect, "ux29-common-primary");
        DeliveryUiKit.Bind(centralSelect);
        playerTitleRecovery.Add(centralSelect);
        recovery.Add(playerTitleRecovery);
        var pending = legacy.Q<Button>("deliveryProgressResume");
        if (pending != null) recovery.Add(pending);
        RefreshPlayerTitleRecovery();
        DeliveryUiKit.Enter(titleContent);
    }

    static T RequireHubElement<T>(VisualElement layout, string name) where T : VisualElement =>
        layout.Q<T>(name) ?? throw new ArgumentException("Missing element in 05-Hub.uxml: " + name);

    static Button BindHubButton(VisualElement canvas, string id, string label, string asset, Action click)
    {
        var button = RequireHubElement<Button>(canvas, id);
        RequireHubElement<Label>(button, id + "Label").text = label;
        button.tooltip = label;
        button.clicked += click;
        DeliveryUiKit.Apply(button, asset);
        DeliveryUiKit.Bind(button);
        return button;
    }

    void OpenPlayerStory() => OpenPlayerChapter(null);

    void OpenPlayerActivity(string offerId) => OpenPlayerChapter(offerId);

    void OpenPlayerChapter(string offerId)
    {
        if (ChapterDispatchOpen || CentralInputBlocked || GrowthHubOpen || UnityEngine.Object.FindAnyObjectByType<DeliveryView>() != null) return;
        var entry = approvedTitleActivities?.FirstOrDefault(activity => activity.offerId == offerId);
        var caller = (entry == null ? null : titleContent.Q<Button>(entry.name)) ?? chapterLaunch;
        try
        {
            chapterError.style.display = DisplayStyle.None;
            chapterDispatch = new ChapterDispatchScreen(GetComponent<UIDocument>().rootVisualElement,
                new ChapterProductSource(this), caller, startUnselectedMain: true);
            if (offerId != null) chapterDispatch.SelectOffer(offerId);
        }
        catch
        {
            chapterDispatch?.Dispose(); chapterDispatch = null;
            chapterError.text = chapterText.error; chapterError.style.display = DisplayStyle.Flex; caller.Focus();
        }
    }

    void RefreshPlayerTitleRecovery()
    {
        if (playerTitleRecovery == null) return;
        playerTitleRecovery.style.display = centralGate || centralBusy ? DisplayStyle.Flex : DisplayStyle.None;
        if(approvedTitleActivities==null)return;
        bool waiting = CentralInputBlocked;
        chapterLaunch.SetEnabled(!waiting);
        titleContent.Q<Button>("playerUpgradeOpen")?.SetEnabled(!waiting);
        try {
            var offers=ReadChapterProduct().Offers;
            var chapter = Delivery.ChapterStages.ChapterStageProduct.Current;
            var access = chapter.ReadAccess().access;
            foreach(var entry in approvedTitleActivities) {
                var button=titleContent.Q<Button>(entry.name);var condition=button?.Q<Label>(entry.name+"Condition");if(condition==null)continue;
                var offer=offers.FirstOrDefault(o=>o.Id==entry.offerId);
                button.SetEnabled(!waiting);
                condition.text=waiting?playerTitleText.recoveryRequired:offer==null?chapterText.error:offer.Allowed?"":offer.Reason;
                var missing=access.FirstOrDefault(gate=>gate.id==entry.offerId)?.missing;
                if (!waiting && offer?.StoryLocked == true && missing?.Count > 0)
                {
                    var shortStages = missing.Select(id=> Array.FindIndex(chapter.Text.stages, stage=>stage.id==id)+1)
                        .Where(order=>order>0)
                        .Select(order=>string.Format(playerTitleText.stageNumber,offer.Chapter,order));
                    var stages = string.Join(", ",shortStages);
                    if (!string.IsNullOrEmpty(stages)) condition.text=string.Format(playerTitleText.stageRequirements,stages);
                }
                bool locked = offer?.Allowed != true;
                button.EnableInClassList("hub-locked", locked);
                button.tooltip = locked && !waiting ? playerTitleText.lockedDetails : entry.label;
                button.Q(entry.name + "Lock").style.display = locked ? DisplayStyle.Flex : DisplayStyle.None;
                button.Q(entry.name + "Arrow").style.display = locked ? DisplayStyle.None : DisplayStyle.Flex;
            }
        } catch { foreach(var entry in approvedTitleActivities){var condition=titleContent.Q<Label>(entry.name+"Condition");if(condition!=null)condition.text=chapterText.error;} }
    }
}
