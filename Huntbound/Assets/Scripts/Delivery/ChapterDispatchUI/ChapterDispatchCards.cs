using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class ChapterDispatchScreen
{
    void DrawStoryCards(ScrollView offers, ChapterDispatchOffer[] story)
    {
        int completed = story.Count(offer => offer.StoryCompleted);
        Root.Q<Label>("chapterStoryProgress").text = completed == story.Length
            ? string.Format(skin.storyCompleteProgress, skin.mapCompleted, story.Length)
            : string.Format(skin.storyProgress, completed, story.Length);

        var route = new VisualElement { name = "chapterStoryRoute" };
        route.AddToClassList("story-strip");
        route.AddToClassList("ux29-route-strip");
        offers.Add(route);
        var line = new VisualElement { pickingMode = PickingMode.Ignore };
        line.AddToClassList("ux29-route-line");
        DeliveryUiKit.Apply(line,"ux29-story-route-horizontal");
        route.Add(line);

        var row = new VisualElement { name = "chapterStoryMap" };
        row.AddToClassList("story-strip");
        offers.Add(row);

        foreach (var offer in story)
        {
            DrawRouteNode(route, offer);
            row.Add(StoryCard(offer));
        }

        // The logical width of the row supplies the native ScrollView range.
        void Fit()
        {
            if(disposed || offers.mode != ScrollViewMode.Horizontal || row.parent == null) return;
            float extent = Mathf.Max(row.layout.width,offers.contentViewport.layout.width);
            if(!float.IsNaN(extent) && extent > 0) offers.contentContainer.style.width = extent;
        }
        row.RegisterCallback<GeometryChangedEvent>(_ => Fit());
        EventCallback<GeometryChangedEvent> viewportFit = _ => Fit();
        offers.contentViewport.RegisterCallback(viewportFit);
        row.RegisterCallback<DetachFromPanelEvent>(_ => offers.contentViewport.UnregisterCallback(viewportFit));
    }

    void DrawRouteNode(VisualElement route, ChapterDispatchOffer offer)
    {
        var cell = new VisualElement();
        cell.AddToClassList("ux29-route-cell");
        route.Add(cell);

        var node = new Button(() =>
        {
            if (!SuppressDraggedClick) SelectOffer(offer.Id);
        })
        { name = "chapterMapNode-"+offer.Id, tooltip = offer.Title };
        node.AddToClassList("ux29-route-node");
        node.EnableInClassList("ux29-route-node-selected", offer.Id == selectedId);
        DeliveryUiKit.Apply(node,"ux29-story-route-node");
        DeliveryUiKit.Bind(node);
        RegisterStoryGestureTarget(node);
        cell.Add(node);

        if (!offer.IsCurrentStory || offer.StoryCompleted) return;
        var bubble = new VisualElement { name = "chapterCurrentLocation", pickingMode = PickingMode.Ignore };
        bubble.AddToClassList("ux29-route-bubble");
        DeliveryUiKit.Apply(bubble,"ux29-story-current-bubble");
        bubble.Add(Text(skin.mapCurrent,"chapterCurrentCaption","ux29-bubble-caption"));
        cell.Add(bubble);
    }

    Button StoryCard(ChapterDispatchOffer offer)
    {
        int index = offer.StoryOrder.Value - 1;
        var card = OfferButton(offer,"story-card");
        card.text = "";
        DeliveryUiKit.Apply(card,"ux29-story-stage-card");
        bool selected = offer.Id == selectedId;
        DeliveryUiKit.SetSelected(card,selected);

        var title = skin.storyCardTitles != null && index < skin.storyCardTitles.Length ? skin.storyCardTitles[index] : offer.Title;
        card.Add(Text(title, "chapterCardTitle-"+offer.Id, "story-card-title"));

        var picture = OfferPicture(offer);
        if (picture != null)
        {
            picture.AddToClassList("story-card-image");
            card.Add(picture);
        }
        var state = offer.StoryCompleted ? skin.mapDone : offer.StoryLocked ? skin.mapLocked : offer.IsCurrentStory ? skin.mapCurrent : skin.available;
        card.Add(Text(state, "chapterCardState-"+offer.Id, "story-card-state"));

        var marker = DeliveryUiKit.Image(offer.StoryLocked ? "icon-lock" : offer.StoryCompleted ? "icon-check" : "icon-arrow-right");
        marker.AddToClassList("story-state-mark");
        card.Add(marker);

        if (offer.Rewards?.Repeat.Count > 0)
        {
            card.AddToClassList("ux29-card-with-rewards");
            var rewards = new VisualElement { name = "chapterCardRepeat-"+offer.Id, pickingMode = PickingMode.Ignore };
            rewards.AddToClassList("story-card-rewards");
            foreach (var item in offer.Rewards.Repeat)
            {
                if (icons.TryGetValue(item.IconKey,out var icon))
                {
                    var image = new Image { image = icon, pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.ScaleToFit };
                    image.AddToClassList("story-card-reward-icon");
                    rewards.Add(image);
                }
                rewards.Add(Text("×"+item.Quantity,"chapterCardQuantity-"+item.Id,"story-card-repeat"));
            }
            card.Add(rewards);
        }
        return card;
    }

    Button ActivityBoard(ChapterDispatchOffer offer)
    {
        var board = new Button(() => SelectOffer(offer.Id, reveal: false)) { name = "chapterOffer-" + offer.Id };
        board.AddToClassList("dispatch06-activity-board");
        board.style.backgroundImage = StyleKeyword.None;
        var photo = DispatchFeaturedImage(offer);
        photo.name = "chapterActivityHero";
        photo.scaleMode = ScaleMode.ScaleAndCrop;
        photo.AddToClassList("dispatch06-hero-image");
        board.Add(photo);
        var frame = new VisualElement { pickingMode = PickingMode.Ignore };
        frame.AddToClassList("dispatch06-hero-frame");
        DeliveryUiKit.Apply(frame, offer.Mode == ChapterDispatchMode.Challenge
            ? "int078-branch-seal-hero-frame" : "int076-branch-hero-frame");
        board.Add(frame);
        board.Add(Text(offer.Title,"chapterActivity-"+offer.Id,"dispatch06-hero-title"));
        board.Add(Text(offer.Objective,"chapterActivityObjective-"+offer.Id,"dispatch06-hero-copy"));
        return board;
    }

    Image OfferPicture(ChapterDispatchOffer offer, string name = null)
    {
        if (offer.Mode == ChapterDispatchMode.Recovery) return DeliveryUiKit.Image("branch-b", name);
        if (offer.Mode == ChapterDispatchMode.Challenge) return DeliveryUiKit.Image("branch-c", name);
        int index = offer.StoryOrder.GetValueOrDefault() - 1;
        if (skin.storyImages == null || index < 0 || index >= skin.storyImages.Length) return null;
        var texture = Resources.Load<Texture2D>(skin.storyImages[index]);
        return texture == null ? null : new Image { name = name, image = texture, pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.ScaleToFit };
    }

    static string RewardName(ChapterDispatchItem item) => item.Name+(item.Quantity.HasValue?" ×"+item.Quantity.Value:"");

    void DrawStoryRewards(VisualElement body,ChapterDispatchRewards reward)
    {
        bool main = !settlement && mode == ChapterDispatchMode.Main;
        var first = new VisualElement { name = "chapterFirstRewards" };
        first.AddToClassList("story-reward-row");
        if(reward.LegacyCompleted)first.AddToClassList("story-legacy-first-panel");
        if (main) first.AddToClassList("story-first-clear-panel");
        else if (!settlement) DeliveryUiKit.Apply(first, "int076-reward-line");
        body.Add(first);
        if (main)
        {
            var header = RewardHeader(first, skin.firstRewardTitle, "chapterFirstRewardState");
            if (reward.LegacyCompleted)
                header.Add(Text(skin.legacyCompletedLabel,"chapterFirstRewardBadge","story-reward-badge"));
            else if (reward.Received)
                header.Add(Text(reward.First.Count == 0 ? skin.recordOnlyRewardLabel : skin.receivedLabel,
                    "chapterFirstRewardBadge", "story-reward-badge"));
        }
        else first.Add(Text(skin.firstRewardTitle+(reward.Received?" · "+skin.receivedLabel:""), "chapterFirstRewardState", "story-reward-heading"));
        var firstItems = new VisualElement();
        firstItems.AddToClassList("story-reward-items");
        first.Add(firstItems);
        if (reward.First.Count == 0)
            firstItems.Add(Text(skin.recordOnlyRewardNote,"chapterFirstRewardNote","story-reward-copy"));
        else foreach (var item in reward.First)
            RewardTile(firstItems,item,"first", main);
        if(reward.LegacyCompleted)
        {
            var note=Text(reward.FirstNote,"chapterLegacyRewardNote","story-reward-copy");
            note.AddToClassList("story-legacy-first-note");first.Add(note);
        }
        if (reward.Repeat.Count == 0)
        {
            if (reward.Received && reward.First.Count > 0)
                first.Add(Text(skin.noRepeatReward,"chapterNoRepeatReward","story-reward-copy"));
            return;
        }
        var repeat = new VisualElement { name = "chapterRepeatRewards" };
        repeat.AddToClassList("story-reward-row");
        if (main) repeat.AddToClassList("story-repeat-clear-panel");
        else if (!settlement) DeliveryUiKit.Apply(repeat, "int076-reward-line");
        body.Add(repeat);
        if (main)
        {
            var header = RewardHeader(repeat, skin.repeatRewardTitle, "chapterRepeatRewardHeading");
            header.Add(Text(skin.repeatCondition, "chapterRepeatCondition", "story-reward-condition"));
            var rule = new VisualElement { pickingMode = PickingMode.Ignore };
            rule.AddToClassList("story-reward-rule");
            repeat.Add(rule);
        }
        else repeat.Add(Text(skin.repeatRewardTitle,"chapterRepeatRewardHeading","story-reward-heading"));
        var repeatItems = new VisualElement();
        repeatItems.AddToClassList("story-reward-items");
        repeat.Add(repeatItems);
        foreach(var item in reward.Repeat) RewardTile(repeatItems,item,"repeat", main);
        if (!main) repeat.Add(Text(skin.repeatCondition,"chapterRepeatCondition","story-reward-copy"));
    }

    static VisualElement RewardHeader(VisualElement panel, string caption, string name)
    {
        var header = new VisualElement();
        header.AddToClassList("story-reward-header");
        panel.Add(header);
        header.Add(Text(caption, name, "story-reward-heading"));
        return header;
    }

    void RewardTile(VisualElement parent,ChapterDispatchItem item,string prefix,bool main)
    {
        var tile = new VisualElement();
        tile.AddToClassList("story-reward-tile");
        tile.EnableInClassList("story-reward-tile-divider", main && parent.childCount % 2 == 1);
        var dispatchIcon = !settlement ? item.IconKey switch
        {
            "parts" => "int076-materials-part",
            "alloy" => "int076-material-postmark-alloy",
            "fabric" => "int076-material-reinforcement-fabric",
            "residue" => "int076-material-seal-residue",
            _ => null
        } : null;
        if (dispatchIcon != null || icons.TryGetValue(item.IconKey, out _))
        {
            var image = dispatchIcon != null ? DeliveryUiKit.Image(dispatchIcon) :
                new Image { image = icons[item.IconKey], pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.ScaleToFit };
            image.AddToClassList("story-reward-icon");
            tile.Add(image);
        }
        string name = prefix+"Reward-"+item.Id;
        tile.Add(Text(main ? item.Name : RewardName(item), name, "story-reward-copy"));
        if (main && item.Quantity.HasValue)
            tile.Add(Text("×"+item.Quantity.Value, name+"-quantity", "story-reward-quantity"));
        parent.Add(tile);
    }
}

