using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class ChapterDispatchScreen : IDisposable
{
    [Serializable] sealed class Icon { public string key,resource; }
    [Serializable] sealed class Skin
    {
        public string panel,heading,dispatch,back,details,receipt,current,granted,confirmed,pending,unknown,readError,retry,source,
            prerequisite,compare,noReward,noOffers,noReceipt,notLinked,locked,available,unknownTier,chapterTier,sending;
        public int panelWidth,panelHeight,sliceX,sliceY;
        public string mapCurrent,mapCompleted,mapHint,mapSelected;
        public string mapDone,mapLocked,mapFirstStageChapter;
        public string firstRewardTitle,repeatRewardTitle,receivedLabel,repeatCondition,noRepeatReward,repeatDispatch,storyProgress,recordOnlyRewardNote,recordOnlyRewardLabel,legacyCompletedLabel;
        public string dispatchTitle, missionObjective, activityRewardTitle, activityRewardNote, storyCompleteProgress, storyChoose,
            missionDocumentTitle, resultCheck, gameStart, startCheck;
        public string[] storyImages;
        public string[] storyCardTitles;
        public float mapCompactAspect;
        public float storyDragThreshold;
        public string[] modeNames;
        public Icon[] icons;
    }
    readonly IChapterDispatchSource source;
    readonly VisualElement returnFocus;
    readonly List<(VisualElement element,bool enabled)> siblings=new();
    readonly Dictionary<string,Texture2D> icons=new();
    readonly Skin skin;
    bool allowUnselectedMain;
    ChapterDispatchSnapshot snapshot;
    ChapterDispatchMode mode;
    string selectedId="", revision="";
    bool settlement,latched,disposed,readFailed;
    ChapterDispatchReceipt ActiveReceipt => snapshot.Receipt is {} receipt &&
        (receipt.State==ChapterReceiptState.Confirmed||string.IsNullOrEmpty(receipt.OfferId)||receipt.OfferId==selectedId)
        ? receipt : null;
    int layoutVersion;
    Vector2 dispatchScroll,receiptScroll;
    public VisualElement Root { get; }
    public string SelectedOfferId => selectedId;
    internal bool ShowsRecoveryDispatch => !settlement && mode == ChapterDispatchMode.Recovery;
    internal Action RecoveryPresentationChanged { get; set; }

    public ChapterDispatchScreen(VisualElement parent,IChapterDispatchSource source,VisualElement returnFocus=null,
        bool startUnselectedMain=false)
    {
        this.source=source??throw new ArgumentNullException(nameof(source));this.returnFocus=returnFocus;
        allowUnselectedMain=startUnselectedMain;
        if(parent==null)throw new ArgumentNullException(nameof(parent));
        skin=JsonUtility.FromJson<Skin>(Required<TextAsset>("Delivery/ChapterDispatchUI/Skin").text);
        if(skin?.modeNames?.Length!=3||skin.icons==null||skin.panelWidth<=0||skin.panelHeight<=0)throw new ArgumentException("Invalid chapter skin.");
        foreach(var icon in skin.icons)icons.Add(icon.key,Required<Texture2D>(icon.resource));
        Root=Required<VisualTreeAsset>("Delivery/UiBuilderLayouts/06-MainStory").CloneTree().Q("chapterDispatchOverlay");
        Root.style.width = Root.style.height = Length.Percent(100);
        Root.styleSheets.Add(Required<StyleSheet>("Delivery/ChapterDispatchUI/ChapterDispatch"));
        Root.styleSheets.Add(Required<StyleSheet>("Delivery/ChapterDispatchUI/StoryCards"));
        DeliveryUiKit.Style(Root);
        InitializeReceiptTheme();
        Root.styleSheets.Add(Required<StyleSheet>("Delivery/ChapterDispatchUI/MailJourney"));
        Root.styleSheets.Add(Required<StyleSheet>("Delivery/ChapterDispatchUI/Dispatch06"));
        Root.styleSheets.Add(Required<StyleSheet>("Delivery/ReceiptWaiting12"));
        var panel=Root.Q("chapterDispatchPanel");var texture=Required<Texture2D>(skin.panel);panel.style.backgroundImage=texture;
        panel.style.unitySliceLeft=Mathf.RoundToInt(skin.sliceX*(float)texture.width/skin.panelWidth);
        panel.style.unitySliceRight=panel.style.unitySliceLeft;
        panel.style.unitySliceTop=Mathf.RoundToInt(skin.sliceY*(float)texture.height/skin.panelHeight);
        panel.style.unitySliceBottom=panel.style.unitySliceTop;
        panel.style.unitySliceScale=1;
        DeliveryUiKit.Apply(Root,"ux29-story-story-backdrop");
        panel.style.backgroundImage=StyleKeyword.None;panel.style.backgroundColor=Color.clear;
        InitializeDispatchPresentation(panel);
        var closeMission = panel.Q<Button>("chapterCloseMission");
        closeMission.clicked += CloseMission;
        BindMissionClosePress(closeMission);
        Root.Q<Label>("chapterMapHint").text = skin.mapHint;
        // Read before disabling the caller; failed reads must not strand the existing UI.
        snapshot=source.Read()??throw new ArgumentException("Missing chapter snapshot.");revision=snapshot.Revision;
        InitializeNavigation();
        foreach(var child in parent.Children()){siblings.Add((child,child.enabledSelf));child.SetEnabled(false);}
        parent.Add(Root);DeliveryUiKit.Enter(Root);Root.RegisterCallback<KeyDownEvent>(Keyboard);Root.RegisterCallback<GeometryChangedEvent>(e=>{if(disposed||e.newRect.height<=0)return;bool compact=e.newRect.width/e.newRect.height>skin.mapCompactAspect;Root.EnableInClassList("chapter-wide",compact);if(compact==Root.ClassListContains("chapter-compact"))return;SaveScroll();Root.EnableInClassList("chapter-compact",compact);Draw((Root.focusController?.focusedElement as VisualElement)?.name);});Draw("chapterReturn");
    }
    static T Required<T>(string path) where T:UnityEngine.Object
        => Resources.Load<T>(path)??throw new ArgumentException("Missing chapter UI resource: "+path);
    static Label Text(string text,string name,string style="chapter-copy")
    {var label=new Label(text){name=name,pickingMode=PickingMode.Ignore};label.AddToClassList(style);return label;}
    static Button Button(string text,string name,Action action,string style="chapter-button")
    {var b=new Button(action){name=name,text=text};b.AddToClassList("chapter-button");if(style!="chapter-button")b.AddToClassList(style);DeliveryUiKit.Apply(b,"button-secondary");DeliveryUiKit.Bind(b);return b;}
    bool ReceiptUnresolved => (settlement||mode!=ChapterDispatchMode.Main)&&
        ActiveReceipt is {State:ChapterReceiptState.Pending or ChapterReceiptState.Unknown or ChapterReceiptState.ReadError};
    bool Blocked => snapshot.Busy||ReceiptUnresolved||latched||readFailed;
    ChapterDispatchOffer Selected => snapshot.Offers.FirstOrDefault(x=>x.Id==selectedId);
    public void Refresh()
    {
        if(disposed)return;
        string focus=Root.focusController?.focusedElement is VisualElement focused?focused.name:null;
        SaveScroll();
        try{var next=source.Read()??throw new ArgumentException("Missing snapshot.");if(next.Revision!=revision){revision=next.Revision;latched=false;}snapshot=next;readFailed=false;}
        catch
        {
            readFailed = true;
            ShowDispatchFeedback(skin.readError);
            var actions = Root.Q("chapterActions");
            actions.SetEnabled(true);
            actions.Clear();
            actions.Add(Button(skin.retry, "chapterReadRetry", Refresh));
            if (Root.Q<Button>("chapterReturn") == null)
                actions.Add(Button(skin.back, "chapterReturn", Close));
            return;
        }
        Draw(focus);
    }
    public void StartCheckFailed()
    {
        if(disposed)return;
        latched=false;Refresh();
        ShowDispatchFeedback(skin.startCheck);
    }
    public void RefreshAfterReceiptCheck()
    {
        latched=false;
        Refresh();
    }
    void ShowSettlement(){if(disposed)return;SaveScroll();settlement=true;Draw("chapterDetails");}
    public void ShowDispatch(){if(disposed)return;SaveScroll();settlement=false;Draw("chapterOffer-"+selectedId);}
    public void SelectOffer(string id) => SelectOffer(id, reveal: true);
    void SelectOffer(string id, bool reveal)
    {
        if(disposed)return;var offer=snapshot.Offers.FirstOrDefault(x=>x.Id==id);if(offer==null)return;
        SaveScroll();
        if (selectedId != offer.Id) dispatchScroll = Vector2.zero;
        selectedId=offer.Id;mode=offer.Mode;settlement=false;
        Draw("chapterOffer-"+selectedId, reveal);
    }

    void CloseMission()
    {
        if (disposed || settlement || mode != ChapterDispatchMode.Main || Selected == null) return;
        SaveScroll();
        string focus = "chapterOffer-" + selectedId;
        allowUnselectedMain = true;
        selectedId = "";
        dispatchScroll = Vector2.zero;
        Draw(focus);
    }

    void SaveScroll()
    {
        var body = Root.Q<ScrollView>("chapterBody");
        var offers = Root.Q<ScrollView>("chapterOffers");
        if (settlement) receiptScroll = body.scrollOffset;
        else
        {
            dispatchScroll = body.scrollOffset;
            modeOffsets[mode] = offers.scrollOffset;
        }
    }
    void Draw(string focus=null, bool revealOffer=false)
    {
        Root.EnableInClassList("ux29-dispatch", !settlement);
        Root.EnableInClassList("ux29-chapter-receipt", settlement);
        Root.Q<Label>("chapterHeading").text=settlement?skin.receipt:mode==ChapterDispatchMode.Main?skin.dispatchTitle:skin.modeNames[(int)mode];
        if (Selected == null || Selected.Mode != mode)
            selectedId = mode == ChapterDispatchMode.Main && !settlement && allowUnselectedMain
                ? "" : snapshot.Offers.FirstOrDefault(x => x.Mode == mode)?.Id ?? "";
        UpdateDispatchPresentation(Selected);
        DrawOffers();
        var body=Root.Q<ScrollView>("chapterBody");body.Clear();var actions=Root.Q("chapterActions");actions.SetEnabled(true);actions.Clear();
        if (settlement) DrawReceipt(body, actions);
        else DrawOffer(body, actions);
        Root.Q<Button>("chapterReturn")?.RemoveFromHierarchy();
        var back = settlement ? Button(skin.back, "chapterReturn", Close) : dispatchBack;
        back.AddToClassList("chapter-header-return");
        Root.Q("chapterDispatchPanel").Add(back);
        ShowDispatchFeedback(readFailed ? skin.readError : latched ? skin.sending :
            ReceiptUnresolved ? ReceiptStatus() : "");
        int version=++layoutVersion;Vector2 desiredScroll=settlement?receiptScroll:dispatchScroll;
        EventCallback<GeometryChangedEvent> restore=null;
        restore=e=>{body.contentContainer.UnregisterCallback(restore);if(!disposed&&version==layoutVersion)body.scrollOffset=desiredScroll;};
        body.contentContainer.RegisterCallback(restore);
        Root.schedule.Execute(()=>{if(disposed||version!=layoutVersion)return;var target=string.IsNullOrEmpty(focus)?null:Root.Q<VisualElement>(focus);if(target?.enabledInHierarchy==true)target.Focus();else Root.Q<Button>("chapterReturn")?.Focus();});
        RestoreOfferScroll(version, revealOffer);
        RecoveryPresentationChanged?.Invoke();
    }
    void ShowDispatchFeedback(string message)
    {
        var feedback = Root.Q<Label>("chapterFeedback");
        if (string.IsNullOrEmpty(message))
        {
            feedback?.RemoveFromHierarchy();
            return;
        }
        if (feedback == null)
            Root.Q("chapterDispatchPanel").Add(Text(message, "chapterFeedback", "chapter-status"));
        else
            feedback.text = message;
    }
    Button OfferButton(ChapterDispatchOffer offer,string style="chapter-offer")
    {
        var button=Button(offer.Title+"\n"+Tier(offer),"chapterOffer-"+offer.Id,()=>{if(SuppressDraggedClick)return;SelectOffer(offer.Id);},style);
        RegisterStoryGestureTarget(button);
        button.EnableInClassList("chapter-offer-selected",offer.Id==selectedId);DeliveryUiKit.SetSelected(button,offer.Id==selectedId);return button;
    }
    void DrawOffers()
    {
        var offers = Root.Q<ScrollView>("chapterOffers");
        offers.Clear();
        var available = snapshot.Offers.Where(offer => offer.Mode == mode).ToArray();
        var story = available.Where(offer => offer.StoryOrder.HasValue).OrderBy(offer => offer.StoryOrder.Value).ToArray();
        bool journey = mode == ChapterDispatchMode.Main && story.Length > 0;
        Root.EnableInClassList("chapter-story", journey);
        Root.EnableInClassList("chapter-cards", journey && !settlement);
        offers.mode = journey && !settlement ? ScrollViewMode.Horizontal : ScrollViewMode.Vertical;
        offers.contentContainer.style.width = StyleKeyword.Null;
        offers.verticalScrollerVisibility = ScrollerVisibility.Hidden;
        offers.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        var detail = Root.Q<ScrollView>("chapterBody");
        detail.verticalScrollerVisibility = ScrollerVisibility.Hidden;
        detail.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        detail.contentContainer.style.width = Length.Percent(100);

        if (journey)
        {
            if (settlement) DrawStoryCards(offers, story);
            else DrawDispatchStoryCards(offers, story);
            return;
        }

        foreach (var offer in available)
            offers.Add(settlement || offer.Mode == ChapterDispatchMode.Main ? OfferButton(offer) : ActivityBoard(offer));
    }
    string Tier(ChapterDispatchOffer offer)=>offer.StoryOrder==1&&offer.Chapter.HasValue?string.Format(skin.mapFirstStageChapter,offer.Chapter):offer.Chapter.HasValue&&offer.Tier.HasValue?string.Format(skin.chapterTier,offer.Chapter,offer.Tier):skin.unknownTier;
    string Reason(ChapterDispatchOffer offer)=>!offer.Linked?(string.IsNullOrWhiteSpace(offer.Reason)?skin.notLinked:offer.Reason):!offer.Allowed?(string.IsNullOrWhiteSpace(offer.Reason)?skin.locked:offer.Reason):skin.available;
    void DrawOffer(VisualElement body,VisualElement actions)
    {
        var selected = Selected;
        if (selected == null)
        {
            if (ReceiptUnresolved) DrawResultCheck(actions);
            return;
        }
        bool locked = !selected.Linked || (!selected.StoryCompleted && (selected.StoryLocked || !selected.Allowed));
        var featured = DispatchFeaturedImage(selected);
        if (featured != null)
        {
            featured.AddToClassList("ux29-offer-photo");
            if (selected.Mode == ChapterDispatchMode.Main) featured.scaleMode = ScaleMode.ScaleAndCrop;
            if (locked)
                featured.Add(Text(skin.mapLocked, "chapterLockReason", "dispatch06-image-lock-label"));
            body.Add(featured);
        }
        else if (locked)
            body.Add(Text(skin.mapLocked, "chapterLockReason", "chapter-copy"));
        if (locked && !string.IsNullOrWhiteSpace(selected.Reason) && selected.Reason != skin.mapLocked)
        {
            string prefix = skin.mapLocked + " · ";
            string condition = selected.Reason.StartsWith(prefix, StringComparison.Ordinal)
                ? selected.Reason.Substring(prefix.Length) : selected.Reason;
            if (!string.IsNullOrWhiteSpace(condition))
                body.Add(Text(condition, "chapterLockCondition", "chapter-copy"));
        }
        body.Add(Text(skin.missionObjective,"chapterObjectiveHeading","story-reward-heading"));
        body.Add(Text(selected.Objective,"chapterObjective"));
        if(selected.Rewards!=null)DrawStoryRewards(body,selected.Rewards);
        else
        {
            body.Add(Text(skin.activityRewardTitle,"chapterRewardsHeading","story-reward-heading"));
            body.Add(Text(selected.RewardPreview,"chapterRewardsPreview"));
            body.Add(Text(skin.activityRewardNote,"chapterRewardsNote","story-reward-copy"));
        }
        if (ReceiptUnresolved)
        {
            DrawResultCheck(actions);
            return;
        }
        bool repeat=selected.StoryCompleted&&selected.Rewards?.RepeatAllowed==true;
        bool replay=repeat||(selected.StoryCompleted&&selected.Allowed);
        var start = dispatchAction;
        start.text = selected.Mode==ChapterDispatchMode.Main?skin.gameStart:replay ? skin.repeatDispatch : selected.StoryCompleted ? skin.mapDone : skin.dispatch;
        start.SetEnabled(CanDispatch(selected) && !Blocked);
        actions.Add(start);
        DeliveryUiKit.Apply(start,"int076-dispatch");
        if (selected.Mode != ChapterDispatchMode.Main)
            start.style.unitySliceScale = .85f;
        foreach (var button in actions.Children().OfType<Button>().Where(button => button != start))
            DeliveryUiKit.Apply(button,"ux29-common-button");
    }
    static bool CanDispatch(ChapterDispatchOffer offer) => offer != null && offer.Linked &&
        (offer.Allowed || (offer.StoryCompleted && offer.Rewards?.RepeatAllowed == true));

    void DrawResultCheck(VisualElement actions)
    {
        dispatchAction.text = skin.resultCheck;
        dispatchAction.SetEnabled(!readFailed);
        DeliveryUiKit.Apply(dispatchAction, "int076-dispatch");
        actions.Add(dispatchAction);
    }

    string ReceiptStatus()=>ActiveReceipt==null?skin.noReceipt:ActiveReceipt.State switch
    {ChapterReceiptState.Confirmed=>skin.confirmed,ChapterReceiptState.Pending=>skin.pending,ChapterReceiptState.Unknown=>skin.unknown,_=>skin.readError};
    void DrawReceipt(VisualElement body,VisualElement actions)
    {
        var receipt=ActiveReceipt;
        if (receipt is { State: not ChapterReceiptState.Confirmed })
        {
            DrawWaitingReceipt(body, actions, receipt);
        }
        else
        {
            var paper = ReceiptPaper(body);
            paper.Add(Text(receipt?.Title ?? skin.receipt, "chapterReceiptTitle", "chapter-heading"));
            var seal = Text(receipt == null ? skin.noReceipt : skin.confirmed,
                "chapterReceiptState", "ux29-chapter-receipt-seal");
            if (receipt != null)
            {
                DeliveryUiKit.Apply(seal, receipt.Items.Count == 0
                    ? "ux29-growth-seal-record" : "ux29-growth-receipt-status-seal");
            }
            paper.Add(seal);
            if (receipt != null)
            {
                if (receipt.Items.Count == 0) paper.Add(Text(skin.noReward, "chapterNoReward"));
                else paper.Add(Text(skin.granted, "chapterGrantedHeading", "chapter-heading"));
                foreach (var item in receipt.Items) AddItem(paper, item, "granted", true);
            }
        }
        var details=Button(skin.details,"chapterDetails",ShowDispatch);
        DeliveryUiKit.Apply(details,"ux29-common-button");
        actions.Add(details);
    }
    void DrawWaitingReceipt(VisualElement body, VisualElement actions, ChapterDispatchReceipt receipt)
    {
        var envelope = new VisualElement { name = "chapterWaitEnvelope", pickingMode = PickingMode.Ignore };
        envelope.AddToClassList("chapter-wait-envelope");
        DeliveryUiKit.Apply(envelope, "int076-common-receipt-envelope");
        var seal = DeliveryUiKit.Image("int076-common-wax-seal");
        seal.AddToClassList("chapter-wait-seal");
        envelope.Add(seal);

        var message = new VisualElement { pickingMode = PickingMode.Ignore };
        message.AddToClassList("chapter-wait-message");
        DeliveryUiKit.Apply(message, "int076-common-wait-message-frame");
        var status = latched ? skin.sending : receipt.State switch
        {
            ChapterReceiptState.Pending => skin.pending,
            ChapterReceiptState.Unknown => skin.unknown,
            _ => skin.readError
        };
        if (receipt.State == ChapterReceiptState.Pending || latched || snapshot.Busy)
        {
            var spinner = DeliveryUiKit.Image("int076-common-wait-spinner", "chapterWaitSpinner");
            spinner.AddToClassList("chapter-wait-spinner");
            message.Add(spinner);
        }
        message.Add(Text(receipt.Title, "chapterReceiptTitle", "chapter-wait-title"));
        message.Add(Text(status, "chapterReceiptState", "chapter-wait-copy"));
        message.Add(Text(receipt.Id, "chapterWaitReceiptId", "chapter-wait-id"));
        envelope.Add(message);
        body.Add(envelope);

        var retry = Button(skin.retry, "chapterRetry", () => Send(ChapterDispatchAction.RetryReceipt));
        DeliveryUiKit.Apply(retry, "ux29-common-primary");
        retry.SetEnabled(CanRetryReceipt(receipt));
        actions.Add(retry);
    }
    bool CanRetryReceipt(ChapterDispatchReceipt receipt) =>
        receipt is { State: ChapterReceiptState.Unknown or ChapterReceiptState.ReadError } &&
        !snapshot.Busy && !latched && !readFailed;
    void AddItem(VisualElement parent,ChapterDispatchItem item,string prefix,bool received)
    {
        bool comparable=received&&!string.IsNullOrWhiteSpace(item.InstanceId)&&!string.IsNullOrWhiteSpace(item.SlotId);
        bool readable=received&&(comparable||string.IsNullOrWhiteSpace(item.InstanceId));
        var row=readable?(VisualElement)Button("",prefix+"-"+item.Id,()=>Send(comparable?ChapterDispatchAction.Compare:ChapterDispatchAction.MaterialDetail,item)) : new VisualElement{name=prefix+"-"+item.Id};row.AddToClassList("chapter-item");
        if(received)DeliveryUiKit.Apply(row,"ux29-growth-receipt-row");
        if(icons.TryGetValue(item.IconKey,out var icon)){var image=new Image{image=icon,scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};image.AddToClassList("chapter-icon");row.Add(image);}
        row.Add(Text(item.Name+"  "+(received?"+":"")+(item.Quantity?.ToString(CultureInfo.InvariantCulture)??"—")+"\n"+item.Detail,prefix+"Text-"+item.Id,"chapter-item-copy"));parent.Add(row);
        if(received&&!string.IsNullOrWhiteSpace(item.InstanceId)&&!string.IsNullOrWhiteSpace(item.SlotId))
        {
            var compare=Button(skin.compare,"chapterCompare-"+item.Id,()=>Send(ChapterDispatchAction.Compare,item));
            DeliveryUiKit.Apply(compare,"ux29-common-button");
            compare.AddToClassList("ux29-chapter-compare-button");
            parent.Add(compare);
        }
        else if(!received){var sourceButton=Button(skin.source,"chapterSource-"+item.Id,()=>Send(ChapterDispatchAction.MaterialSource,item));sourceButton.SetEnabled(item.SourceLinked);parent.Add(sourceButton);}
    }
    void Send(ChapterDispatchAction action,ChapterDispatchItem item=null)
    {
        if(disposed)return;
        if(action==ChapterDispatchAction.MaterialSource&&(item==null||!item.SourceLinked))return;
        if(action==ChapterDispatchAction.MaterialDetail&&(ActiveReceipt?.State!=ChapterReceiptState.Confirmed||item==null||!ActiveReceipt.Items.Contains(item)))return;
        if(action==ChapterDispatchAction.Dispatch&&(!CanDispatch(Selected)||Blocked))return;
        if(action==ChapterDispatchAction.RetryReceipt&&!CanRetryReceipt(ActiveReceipt))return;
        if(action==ChapterDispatchAction.Compare&&(ActiveReceipt?.State!=ChapterReceiptState.Confirmed||!ActiveReceipt.Items.Contains(item)||string.IsNullOrEmpty(item.InstanceId)))return;
        if(action is ChapterDispatchAction.Dispatch or ChapterDispatchAction.RetryReceipt){SaveScroll();latched=true;Draw();}
        string dispatchId=action==ChapterDispatchAction.Dispatch&&Selected?.StoryCompleted==true&&Selected.Rewards?.RepeatAllowed==true?Selected.Rewards.RepeatId:selectedId;
        try{source.Request(new ChapterDispatchRequest(action,dispatchId,ActiveReceipt?.Id??snapshot.Receipt?.Id,item));}
        catch{if(action==ChapterDispatchAction.Dispatch&&mode==ChapterDispatchMode.Main){StartCheckFailed();return;}SaveScroll();latched=true;Draw();ShowDispatchFeedback(skin.unknown);}
    }
    void Keyboard(KeyDownEvent e)
    {
        if(e.keyCode==KeyCode.Escape){Close();e.StopPropagation();}
        if(e.keyCode!=KeyCode.Tab)return;
        var buttons=Root.Query<Button>().ToList().Where(b=>b.enabledInHierarchy&&b.focusable&&b.worldBound.width>0&&b.worldBound.height>0).ToList();if(buttons.Count==0)return;
        int index=buttons.FindIndex(b=>ReferenceEquals(b,Root.focusController.focusedElement));
        buttons[(index+(e.shiftKey?-1:1)+buttons.Count)%buttons.Count].Focus();e.PreventDefault();e.StopPropagation();
    }
    public void Close(){if(disposed)return;try{source.Request(new ChapterDispatchRequest(ChapterDispatchAction.Return,selectedId,snapshot.Receipt?.Id));}finally{Dispose();}}
    public void Dispose(){if(disposed)return;disposed=true;Root.UnregisterCallback<KeyDownEvent>(Keyboard);foreach(var sibling in siblings)sibling.element.SetEnabled(sibling.enabled);returnFocus?.Focus();DeliveryUiKit.Exit(Root,()=>Root.RemoveFromHierarchy());}
}
