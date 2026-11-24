using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class ChapterDispatchScreen
{
    VisualElement dispatchPanel, dispatchHeader, verticalTrack, dispatchStoryMap;
    Button dispatchAction, dispatchBack;
    Button[] dispatchStageSlots;
    VisualElement[] dispatchStageArrows;
    Label dispatchOfferTitle;
    StyleBackground authoredMainPaper;
    string currentBackdrop, currentPaper;
    void InitializeDispatchPresentation(VisualElement panel)
    {
        dispatchPanel = panel;
        authoredMainPaper = panel.Q("chapterMissionPaper").style.backgroundImage;
        dispatchHeader = panel.Q("dispatch06MissionHeader");
        dispatchHeader.Q<Label>("dispatch06MissionHeading").text = skin.missionDocumentTitle;
        dispatchOfferTitle = dispatchHeader.Q<Label>("chapterOfferTitle");
        panel.Q<Image>("chapterDispatchEmblem").image = DeliveryUiKit.Art("int076-icon-envelope");
        dispatchAction = panel.Q<Button>("chapterDispatch");
        dispatchAction.clicked += () =>
        {
            if (ReceiptUnresolved && !readFailed)
            {
                ShowSettlement();
                return;
            }
            if (Blocked || !CanDispatch(Selected)) return;
            Send(ChapterDispatchAction.Dispatch);
        };
        DeliveryUiKit.Bind(dispatchAction);
        dispatchBack = panel.Q<Button>("chapterReturn");
        dispatchBack.Q<Label>("chapterReturnLabel").text = skin.back;
        dispatchBack.clicked += Close;
        dispatchBack.Q<Image>("chapterReturnIcon").image = DeliveryUiKit.Art("int076-icon-back");
        DeliveryUiKit.Apply(dispatchBack, "int076-back");
        DeliveryUiKit.Bind(dispatchBack);

        var body = Root.Q<ScrollView>("chapterBody");
        var offers = Root.Q<ScrollView>("chapterOffers");
        dispatchStoryMap = offers.Q("chapterStoryMap");
        dispatchStageSlots = dispatchStoryMap.Children().OfType<Button>().ToArray();
        dispatchStageArrows = dispatchStoryMap.Children().Where(child => child.ClassListContains("dispatch06-stage-arrow")).ToArray();
        foreach (var slot in dispatchStageSlots)
        {
            slot.clicked += () =>
            {
                if (!SuppressDraggedClick && slot.userData is string offerId) SelectOffer(offerId, reveal: false);
            };
            DeliveryUiKit.Apply(slot, "int076-stage-card");
            DeliveryUiKit.Bind(slot);
            RegisterStoryGestureTarget(slot);
        }
        verticalTrack = panel.Q("chapterPaperScrollTrack");
        BindPaperTrack(verticalTrack, body.verticalScroller);
        Root.RegisterCallback<GeometryChangedEvent>(evt => FitDispatchPresentation(evt.newRect.size));
    }

    static void BindPaperTrack(VisualElement track, Scroller scroller)
    {
        var thumb = track.Q("chapterPaperScrollThumb");
        DeliveryUiKit.Apply(track, "int076-scroll-vertical-track");
        DeliveryUiKit.Apply(thumb, "int076-scroll-vertical-thumb");
        void PositionThumb(float value)
        {
            var range = track.layout.height - thumb.layout.height;
            if (!(range >= 0)) return;
            thumb.style.top = Mathf.InverseLerp(scroller.lowValue, scroller.highValue, value) * range;
        }

        scroller.valueChanged += PositionThumb;
        track.RegisterCallback<GeometryChangedEvent>(_ => PositionThumb(scroller.value));
        thumb.RegisterCallback<GeometryChangedEvent>(_ => PositionThumb(scroller.value));
    }

    static void BindMissionClosePress(Button button)
    {
        const string pressed = "dispatch06-mission-close-pressed";
        int? pointerId = null;

        void Clear()
        {
            pointerId = null;
            button.RemoveFromClassList(pressed);
        }

        button.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (pointerId != null || evt.button != 0 || !button.enabledInHierarchy) return;
            pointerId = evt.pointerId;
            button.AddToClassList(pressed);
        }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerMoveEvent>(evt =>
        {
            if (pointerId == evt.pointerId)
                button.EnableInClassList(pressed, button.ContainsPoint(button.WorldToLocal(evt.position)));
        }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerUpEvent>(evt => { if (pointerId == evt.pointerId) Clear(); }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerCancelEvent>(evt => { if (pointerId == evt.pointerId) Clear(); }, TrickleDown.TrickleDown);
        button.RegisterCallback<PointerCaptureOutEvent>(evt => { if (pointerId == evt.pointerId) Clear(); });
        button.RegisterCallback<DetachFromPanelEvent>(_ => Clear());
    }

    void UpdateDispatchPresentation(ChapterDispatchOffer offer)
    {
        Root.EnableInClassList("dispatch06", !settlement);
        Root.EnableInClassList("dispatch06-main", !settlement && mode == ChapterDispatchMode.Main);
        Root.EnableInClassList("dispatch06-recovery", !settlement && mode == ChapterDispatchMode.Recovery);
        Root.EnableInClassList("dispatch06-seal", !settlement && mode == ChapterDispatchMode.Challenge);
        Root.EnableInClassList("dispatch06-unselected", !settlement && offer == null);
        Root.Q("chapterBody").parent.pickingMode = !settlement && offer == null ? PickingMode.Ignore : PickingMode.Position;
        dispatchOfferTitle.text = settlement || offer == null ? "" : MissionTitle(offer);
        dispatchOfferTitle.name = settlement ? "dispatch06InactiveTitle" : "chapterOfferTitle";
        dispatchHeader.style.display = !settlement && offer != null ? DisplayStyle.Flex : DisplayStyle.None;
        verticalTrack.style.display = !settlement && mode == ChapterDispatchMode.Main && offer != null
            ? DisplayStyle.Flex : DisplayStyle.None;

        string backdrop = settlement ? "ux29-story-story-backdrop" :
            mode == ChapterDispatchMode.Main ? "int076-story-wall" : "int076-branch-wall";
        if (backdrop != currentBackdrop)
        {
            DeliveryUiKit.Apply(Root, backdrop);
            currentBackdrop = backdrop;
        }
        if (!settlement)
        {
            Root.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            bool main = mode == ChapterDispatchMode.Main;
            string paper = main ? "int076-story-mission-paper" : "int076-branch-mission-paper";
            if (paper != currentPaper)
            {
                var paperElement = Root.Q("chapterMissionPaper");
                if (main)
                    paperElement.style.backgroundImage = authoredMainPaper;
                else
                    DeliveryUiKit.Apply(paperElement, paper);
                currentPaper = paper;
            }
            dispatchPanel.style.width = 1920;
            dispatchPanel.style.height = 1080;
            FitDispatchPresentation(Root.contentRect.size);
        }
        else
        {
            dispatchPanel.style.width = StyleKeyword.Null;
            dispatchPanel.style.height = StyleKeyword.Null;
            dispatchPanel.style.scale = StyleKeyword.Null;
            dispatchPanel.style.translate = StyleKeyword.Null;
        }
    }

    static string MissionTitle(ChapterDispatchOffer offer)
    {
        string title = offer.Title;
        if (offer.Mode != ChapterDispatchMode.Main || !offer.Chapter.HasValue || !offer.StoryOrder.HasValue)
            return title;

        string stage = $"{offer.Chapter.Value}-{offer.StoryOrder.Value}";
        if (!title.StartsWith(stage, StringComparison.Ordinal) || title.Length == stage.Length ||
            (!char.IsWhiteSpace(title[stage.Length]) && title[stage.Length] != '·')) return title;

        string mission = title.Substring(stage.Length).TrimStart(' ', '·', '\t');
        return mission.Length > 0 ? mission : title;
    }

    void FitDispatchPresentation(Vector2 available)
    {
        if (settlement || available.x <= 0 || available.y <= 0) return;
        var safe = new Rect(Vector2.zero, available);
        if (Application.isMobilePlatform && Screen.width > 0 && Screen.height > 0)
        {
            var area = Screen.safeArea;
            safe = new Rect(area.xMin / Screen.width * available.x, (Screen.height - area.yMax) / Screen.height * available.y,
                area.width / Screen.width * available.x, area.height / Screen.height * available.y);
        }
        float scale = Mathf.Min(safe.width / 1920, safe.height / 1080);
        Vector2 offset = safe.center - available * 0.5f;
        dispatchPanel.style.translate = new Translate(offset.x, offset.y);
        dispatchPanel.style.scale = new Scale(new Vector3(scale, scale, 1));
    }

    void DrawDispatchStoryCards(ScrollView offers, IReadOnlyList<ChapterDispatchOffer> story)
    {
        if (story.Count <= dispatchStageSlots.Length)
        {
            offers.Add(dispatchStoryMap);
            for (int i = 0; i < dispatchStageSlots.Length; i++)
            {
                var slot = dispatchStageSlots[i];
                slot.style.display = i < story.Count ? DisplayStyle.Flex : DisplayStyle.None;
                if (i < story.Count) PopulateAuthoredStage(slot, story[i]);
            }
            for (int i = 0; i < dispatchStageArrows.Length; i++)
                dispatchStageArrows[i].style.display = i < story.Count - 1 ? DisplayStyle.Flex : DisplayStyle.None;

            SetStoryStripWidth(offers, dispatchStoryMap, story.Count);
            return;
        }

        var row = new VisualElement { name = "chapterStoryMap" };
        row.AddToClassList("dispatch06-stage-row");
        offers.Add(row);
        for (int i = 0; i < story.Count; i++)
        {
            var offer = story[i];
            if (i != 0)
            {
                var arrow = new VisualElement { pickingMode = PickingMode.Ignore };
                arrow.AddToClassList("dispatch06-stage-arrow");
                row.Add(arrow);
            }

            var card = Button("", "chapterOffer-" + offer.Id, () =>
            {
                if (!SuppressDraggedClick) SelectOffer(offer.Id, reveal: false);
            }, "dispatch06-stage");
            DeliveryUiKit.Apply(card, "int076-stage-card");
            DeliveryUiKit.SetSelected(card, offer.Id == selectedId);
            RegisterStoryGestureTarget(card);
            row.Add(card);
            card.tooltip = offer.Title;
            card.Add(Text(StageTitle(offer), "chapterCardTitle-" + offer.Id, "dispatch06-stage-title"));
            card.Add(Text(StageState(offer), "chapterCardState-" + offer.Id, "dispatch06-stage-state"));
            if (offer.StoryCompleted || offer.StoryLocked)
            {
                var icon = DeliveryUiKit.Image(offer.StoryCompleted ? "int076-icon-check" : "int076-icon-lock");
                icon.AddToClassList("dispatch06-stage-status-icon");
                card.Add(icon);
            }
            var picture = DispatchStagePicture(offer);
            if (picture != null) card.Add(picture);
        }

        SetStoryStripWidth(offers, row, story.Count);
    }

    void PopulateAuthoredStage(Button slot, ChapterDispatchOffer offer)
    {
        slot.name = "chapterOffer-" + offer.Id;
        slot.tooltip = offer.Title;
        slot.userData = offer.Id;
        var title = slot.Q<Label>(className: "dispatch06-stage-title");
        title.name = "chapterCardTitle-" + offer.Id;
        title.text = StageTitle(offer);
        var state = slot.Q<Label>(className: "dispatch06-stage-state");
        state.name = "chapterCardState-" + offer.Id;
        state.text = StageState(offer);
        var status = slot.Q<Image>("stageStatusIcon");
        status.style.display = offer.StoryCompleted || offer.StoryLocked ? DisplayStyle.Flex : DisplayStyle.None;
        if (offer.StoryCompleted || offer.StoryLocked)
            status.image = DeliveryUiKit.Art(offer.StoryCompleted ? "int076-icon-check" : "int076-icon-lock");
        slot.Q<Image>("stagePicture").image = DispatchStagePicture(offer)?.image;
        DeliveryUiKit.SetSelected(slot, offer.Id == selectedId);
    }

    string StageTitle(ChapterDispatchOffer offer)
    {
        int order = offer.StoryOrder.GetValueOrDefault();
        return skin.storyCardTitles != null && order > 0 && order <= skin.storyCardTitles.Length
            ? skin.storyCardTitles[order - 1] : offer.Title;
    }

    string StageState(ChapterDispatchOffer offer) => offer.StoryCompleted ? skin.mapDone : offer.StoryLocked ? skin.mapLocked
        : offer.IsCurrentStory ? skin.mapCurrent : skin.available;

    static void SetStoryStripWidth(ScrollView offers, VisualElement row, int count)
    {
        float contentWidth = 4 + count * 280 + Mathf.Max(0, count - 1) * 66;
        row.style.width = contentWidth;
        offers.contentContainer.style.width = contentWidth;
        row.schedule.Execute(() =>
        {
            if (!ReferenceEquals(row.parent, offers.contentContainer)) return;
            float measured = row.resolvedStyle.paddingLeft + row.resolvedStyle.paddingRight;
            foreach (var child in row.Children())
                if (child.resolvedStyle.display != DisplayStyle.None)
                    measured += child.layout.width + child.resolvedStyle.marginLeft + child.resolvedStyle.marginRight;
            if (!(measured > 0)) return;
            row.style.width = measured;
            offers.contentContainer.style.width = measured;
        });
    }

    Image DispatchStagePicture(ChapterDispatchOffer offer)
    {
        int order = offer.StoryOrder.GetValueOrDefault();
        var picture = order >= 1 && order <= 6 ? DeliveryUiKit.Image("int076-stage-art-1-" + order) : OfferPicture(offer);
        picture?.AddToClassList("dispatch06-stage-image");
        return picture;
    }

    Image DispatchFeaturedImage(ChapterDispatchOffer offer)
    {
        switch (offer.Mode)
        {
            case ChapterDispatchMode.Recovery: return DeliveryUiKit.Image("int076-branch-art-recovery", "chapterFeaturedImage");
            case ChapterDispatchMode.Challenge: return DeliveryUiKit.Image("int076-branch-art-seal", "chapterFeaturedImage");
        }
        if (offer.StoryOrder == 2) return DeliveryUiKit.Image("int076-mission-art-1-2", "chapterFeaturedImage");
        int order = offer.StoryOrder.GetValueOrDefault();
        return order >= 1 && order <= 6 ? DeliveryUiKit.Image("int076-stage-art-1-" + order, "chapterFeaturedImage")
            : OfferPicture(offer, "chapterFeaturedImage");
    }
}
