using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Delivery.RecoveryExpedition;
using Delivery.Redelivery;

public sealed partial class DeliveryView
{
    [Serializable] sealed class ApprovedCombatText
    {
        public string pause,paused,pauseBody,resume,restart,abandon,abandonBody,confirmAbandon,cancel,failed,failedBody,returnTitle,
            checking,checkingBody,readResult,nextRound,nextRoundBody,health,heldTitle,emptyHeld,selected,confirmSelection,routeTitle,buffTitle;
        public ApprovedBuffVisual[] buffs;
        public ApprovedBuffVisual[] receiptArts;
        public string receiptTitle,receiptComplete,supplyResolved,supplyBeforeLabel,supplyAfterLabel,attackLabel,roundCount,releaseWait,returnDispatchDetails;
    }
    [Serializable] sealed class ApprovedBuffVisual { public string id,asset,ink,title; }
    ApprovedCombatText approvedText;
    VisualElement approvedVitals,approvedObjective,approvedModal,approvedModalPanel,approvedModalActions,approvedStick,approvedReceiptRows;
    VisualElement approvedWaitMessage;
    Label approvedHealth,approvedModalTitle,approvedModalCopy,approvedRoundBadge,approvedResumeWait;
    Label approvedWaitRunId;
    Image approvedModalIcon,approvedStickThumb,approvedSpecialIcon;
    Image approvedWaitSeal;
    Button approvedPause;
    string approvedModalMode,approvedChoice,approvedChoiceState,approvedReceiptShown;
    DeliverySealChallengeToken? approvedRoundAck;
    int approvedEscapeFrame=-1;
    bool approvedFailureShown,approvedResumeGuard;
    bool approvedReadInFlight;
    string approvedSpecialSkin,approvedStickSkin;
    string themedRecoveryMenuKey;
    string approvedSupplyNode;
    int approvedSupplyBefore,approvedSupplyAfter;
    readonly Dictionary<VisualElement,string> approvedScreenStates=new();
    readonly Dictionary<VisualElement,PickingMode> approvedScreenPicking=new();
    bool ApprovedRoundWaiting => SealProduct!=null&&SealProduct.State==DeliverySealChallengeState.Preparing&&
        !SealProductTerminalFeedbackPending&&(!approvedRoundAck.HasValue||!approvedRoundAck.Value.Equals(SealProduct.Token));
    bool ApprovedInputBlocked => !string.IsNullOrEmpty(approvedModalMode)||ApprovedRoundWaiting||approvedResumeGuard;
    bool ApprovedSaveBlocked => RecoveryProductBlocked||SealProductSettlementBlocked||ChapterStage!=null&&ChapterBlocked||
        Bakery!=null&&(BakeryGrowth.Blocked||bakeryGrowthError!=null);

    void BuildApprovedCombatUi()
    {
        var asset=Resources.Load<TextAsset>("Delivery/ApprovedCombatUi");
        approvedText=asset==null?null:JsonUtility.FromJson<ApprovedCombatText>(asset.text);
        if(approvedText==null)throw new ArgumentException("Missing approved combat UI text.");
        DeliveryUiKit.Style(root);
        root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/ApprovedCombatUi"));
        root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/ReceiptWaiting12") ??
            throw new ArgumentException("Missing receipt waiting style."));
        root.AddToClassList("approved-combat-ui");
        approvedVitals = combatHudCanvas.Q("approvedCombatVitals");
        approvedHealth = combatHudCanvas.Q<Label>("approvedCombatHealth");
        DeliveryUiKit.Apply(approvedVitals, CombatHudArt + "vitals-back");
        DeliveryUiKit.Apply(combatHudCanvas.Q("approvedCombatHealthTrack"), CombatHudArt + "hp-track");
        productHealthFill = combatHudCanvas.Q("deliveryProductHealthFill");

        approvedObjective = combatHudCanvas.Q("approvedCombatObjective");
        DeliveryUiKit.Apply(approvedObjective, CombatHudArt + "objective-back");

        approvedPause = combatHudCanvas.Q<Button>("deliveryPause");
        approvedPause.tooltip = approvedText.pause;
        approvedPause.clicked += () => ShowApprovedModal("pause");
        DeliveryUiKit.Apply(approvedPause, CombatHudArt + "pause-shell");
        DeliveryUiKit.Bind(approvedPause);

        var stick = approvedStick = combatHudCanvas.Q("deliveryStick");
        DeliveryUiKit.Apply(stick, CombatHudArt + "stick-base-normal");
        approvedStickThumb = combatHudCanvas.Q<Image>("approvedJoystickThumb");
        approvedStickThumb.image = DeliveryUiKit.Art(CombatHudArt + "stick-thumb-normal");
        stick.RegisterCallback<PointerCancelEvent>(e =>
        {
            if (pointer != e.pointerId) return;
            if (stick.HasPointerCapture(e.pointerId)) stick.ReleasePointer(e.pointerId);
            pointer = null;
            movement = Vector2.zero;
            ResetApprovedStick();
        });
        stick.RegisterCallback<PointerUpEvent>(_ => ResetApprovedStick());
        stick.RegisterCallback<PointerCaptureOutEvent>(_ => ResetApprovedStick());

        var attack = combatHudCanvas.Q<Button>("deliveryAttack");
        attack.text = approvedText.attackLabel;
        DeliveryUiKit.Apply(attack, CombatHudArt + "attack-round");
        DeliveryUiKit.Apply(dodge, CombatHudArt + "secondary-round");
        DeliveryUiKit.Apply(special, CombatHudArt + "secondary-round");
        DeliveryUiKit.Bind(attack, true);
        DeliveryUiKit.Bind(dodge, true);
        DeliveryUiKit.Bind(special, true);
        approvedSpecialIcon = combatHudCanvas.Q<Image>("deliverySpecialIcon");
        approvedSpecialIcon.style.backgroundImage = StyleKeyword.None;
        special.style.unityBackgroundImageTintColor = Color.white;

        approvedModal=new VisualElement{name="approvedCombatModal"};approvedModal.AddToClassList("approved-combat-modal");DeliveryUiKit.Apply(approvedModal,"ux29-combat-modal-dimmer");approvedModal.style.display=DisplayStyle.None;
        approvedModalPanel=new VisualElement{name="approvedCombatModalPanel"};approvedModalPanel.AddToClassList("approved-combat-modal-panel");DeliveryUiKit.Apply(approvedModalPanel,"modal-panel");approvedModal.Add(approvedModalPanel);
        approvedModalIcon=DeliveryUiKit.Image("icon-pause","approvedCombatModalIcon");approvedModalIcon.AddToClassList("approved-modal-state-icon");approvedModalPanel.Add(approvedModalIcon);
        approvedRoundBadge=new Label { name="ux29RoundBadge", pickingMode=PickingMode.Ignore };
        approvedRoundBadge.AddToClassList("ux29-round-badge");DeliveryUiKit.Apply(approvedRoundBadge,"ux29-combat-round-plaque");approvedModalPanel.Add(approvedRoundBadge);
        approvedModalTitle=new Label{name="approvedCombatModalTitle",pickingMode=PickingMode.Ignore};approvedModalTitle.AddToClassList("approved-modal-title");approvedModalPanel.Add(approvedModalTitle);
        approvedModalCopy=new Label{name="approvedCombatModalCopy",pickingMode=PickingMode.Ignore};approvedModalCopy.AddToClassList("approved-modal-copy");approvedModalPanel.Add(approvedModalCopy);
        approvedWaitSeal = DeliveryUiKit.Image("int076-common-wax-seal", "approvedWaitSeal");
        approvedWaitSeal.AddToClassList("approved-wait-seal");
        approvedWaitSeal.style.display = DisplayStyle.None;
        approvedModalPanel.Add(approvedWaitSeal);
        approvedWaitMessage = new VisualElement { name = "approvedWaitMessage", pickingMode = PickingMode.Ignore };
        approvedWaitMessage.AddToClassList("approved-wait-message");
        DeliveryUiKit.Apply(approvedWaitMessage, "int076-common-wait-message-frame");
        approvedWaitMessage.style.display = DisplayStyle.None;
        approvedWaitRunId = new Label { name = "approvedWaitRunId", pickingMode = PickingMode.Ignore };
        approvedWaitRunId.AddToClassList("approved-wait-run");
        approvedWaitMessage.Add(approvedWaitRunId);
        approvedModalPanel.Add(approvedWaitMessage);
        approvedReceiptRows=new VisualElement{name="approvedCombatReceiptRows"};approvedModalPanel.Add(approvedReceiptRows);
        approvedModalActions=new VisualElement{name="approvedCombatModalActions"};approvedModalActions.AddToClassList("approved-modal-actions");approvedModalPanel.Add(approvedModalActions);root.Add(approvedModal);
        BuildCombatModal11();
        approvedResumeWait=new Label(approvedText.releaseWait){name="ux29ResumeWait",pickingMode=PickingMode.Ignore};
        approvedResumeWait.AddToClassList("ux29-resume-wait");
        DeliveryUiKit.Apply(approvedResumeWait,"ux29-combat-wait-panel");safe.Add(approvedResumeWait);
        approvedResumeWait.style.display=DisplayStyle.None;
        root.RegisterCallback<KeyDownEvent>(ApprovedCombatKey,TrickleDown.TrickleDown);
    }
    void ApprovedCombatKey(KeyDownEvent e){if(e.keyCode!=KeyCode.Escape)return;ApprovedEscape();e.StopImmediatePropagation();e.PreventDefault();}
    void ApprovedEscape()
    {
        if(approvedEscapeFrame==Time.frameCount||approvedText==null||BakeryIntroBlocked)return;approvedEscapeFrame=Time.frameCount;
        if(approvedModalMode=="abandon")ShowApprovedModal("pause");
        else if(approvedModalMode=="pause")CloseApprovedModal();
        else if(string.IsNullOrEmpty(approvedModalMode))ShowApprovedModal("pause");
    }
    void ResetApprovedStick(){if(approvedStickThumb!=null)approvedStickThumb.style.translate=new Translate(0,0);}
    void ClearApprovedInput()
    {
        ClearAttackPress();
        ClearWarehouseInput();ResetApprovedStick();
        if(SealProduct!=null)SealProduct.ReleaseSpecial(SealProduct.Token);
        else if(RecoverySession!=null)RecoverySession.ReleaseSpecial(RecoverySession.Token);
        else Run?.ReleaseSpecial();
    }
    void CloseApprovedModal()
    {
        approvedModalMode=null;approvedResumeGuard=true;ClearApprovedInput();controls.SetEnabled(!BakeryIntroBlocked);approvedPause?.Focus();
        DeliveryUiKit.Exit(approvedModal,()=>approvedModal.style.display=DisplayStyle.None,true);
    }
    void SetApprovedScreenVisibility(VisualElement element,bool visible,string stateKey=null)
    {
        if(element==null)return;
        string next=visible?stateKey??"visible":"hidden";
        bool known=approvedScreenStates.TryGetValue(element,out var previous);
        if(known&&previous==next)return;
        approvedScreenStates[element]=next;
        if(!approvedScreenPicking.ContainsKey(element))approvedScreenPicking[element]=element.pickingMode;
        if(visible)
        {
            element.style.display=DisplayStyle.Flex;DeliveryUiKit.Enter(element);
            element.pickingMode=approvedScreenPicking[element];
        }
        else
        {
            if(!known)element.style.opacity=0;
            DeliveryUiKit.Exit(element,()=>element.style.display=DisplayStyle.None);
        }
    }
    void ApprovedAction(string label,string name,Action action,bool primary=false)
    {
        var button=Button(label,name,action);button.AddToClassList("approved-modal-button");ApplyCombatModalButton11(button,primary);DeliveryUiKit.Bind(button);approvedModalActions.Add(button);
    }
    void ShowApprovedModal(string mode)
    {
        if(approvedModal==null||disposed||repeatReceiptView!=null)return;
        ClearApprovedInput();approvedModalMode=mode;approvedModal.style.display=DisplayStyle.Flex;approvedModal.BringToFront();controls.SetEnabled(false);approvedModalActions.Clear();
        SetCombatPauseLayout(mode == "pause");
        approvedReceiptRows.Clear();
        approvedModalPanel.EnableInClassList("ux29-pause-modal",mode=="pause");
        approvedModalPanel.EnableInClassList("ux29-abandon-modal",mode=="abandon");
        approvedModalPanel.EnableInClassList("ux29-defeat-modal",mode=="defeat");
        approvedModalPanel.EnableInClassList("ux29-round-modal",mode=="round");
        approvedModalPanel.EnableInClassList("ux29-save-modal",mode=="save");
        SetApprovedWaitingLayout(mode == "save");
        ApplyCombatModal11(mode);
        bool pending=ApprovedSaveBlocked;
        if(mode=="abandon")
        {
            approvedModalTitle.text=approvedText.abandon;approvedModalCopy.text=approvedText.abandonBody;
            ApprovedAction(approvedText.cancel,"approvedAbandonCancel",()=>ShowApprovedModal("pause"));
            ApprovedAction(approvedText.confirmAbandon,"approvedAbandonConfirm",()=>{approvedModalActions.SetEnabled(false);Close();if(!disposed){approvedModalActions.SetEnabled(true);ShowApprovedModal("save");}},true);
        }
        else if(mode=="defeat")
        {
            approvedModalTitle.text=approvedText.failed;approvedModalCopy.text=approvedText.failedBody;
            ApprovedAction(approvedText.restart,"approvedDefeatRestart",()=>{CloseApprovedModal();Restart();},true);
            ApprovedAction(BakeryDefeatReturn == null ? approvedText.returnTitle : approvedText.returnDispatchDetails,
                "approvedDefeatReturn",ReturnFromDefeat11);
        }
        else if(mode=="round")
        {
            approvedRoundBadge.text=string.Format(approvedText.roundCount,SealProduct.RoundIndex+1,SealProduct.TotalRounds);
            approvedModalTitle.text=approvedText.nextRound;approvedModalCopy.text=string.Format(approvedText.nextRoundBody,SealProduct.RoundIndex+1,SealProduct.TotalRounds);
            var token = SealProduct.Token;
            ApprovedAction(approvedText.nextRound,"approvedNextRound",() =>
            {
                if (!ApprovedRoundWaiting || !SealProduct.Token.Equals(token)) return;
                approvedRoundAck = token;
                CloseApprovedModal();
            },true);
        }
        else if(mode=="receipt")
        {
            approvedModalTitle.text=approvedText.receiptTitle;approvedModalCopy.text=approvedText.receiptComplete;
            var receipt=SealProductReceipt;
            var items=sealProductSettlement.Text.items;
            foreach(var change in receipt.materials)ApprovedReceiptRow(items.First(i=>i.id==change.itemId),change.delta);
            foreach(var equipment in receipt.equipment)ApprovedReceiptRow(items.First(i=>i.id==equipment.definitionId),1);
            ApprovedAction(approvedText.returnTitle,"approvedReceiptReturn",Close,true);
        }
        else if (mode != "pause")
        {
            approvedModalTitle.text=approvedText.checking;approvedModalCopy.text=approvedText.checkingBody;
            ApprovedAction(approvedText.readResult,"approvedReadResult",ReadApprovedPending,true);
            approvedModalActions.Q<Button>("approvedReadResult").SetEnabled(!approvedReadInFlight);
        }
        var activeActions = mode == "pause" ? combatPauseActions : approvedModalActions;
        if (mode != "save")
            foreach (var button in activeActions.Query<Button>().ToList())
                button.SetEnabled(!pending || button.name == "approvedResume" || button.name == "approvedAbandonCancel");
        DeliveryUiKit.Enter(approvedModal,true);
        activeActions.Q<Button>()?.Focus();
    }
    void SetApprovedWaitingLayout(bool waiting)
    {
        DeliveryUiKit.Apply(approvedModal, waiting ? "int076-common-wait-scene" : "ux29-combat-modal-dimmer");
        if (waiting)
        {
            approvedModal.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            approvedWaitMessage.Insert(0, approvedModalIcon);
            approvedWaitMessage.Insert(1, approvedModalTitle);
            approvedWaitMessage.Insert(2, approvedModalCopy);
            approvedWaitRunId.text = ApprovedWaitingRunId();
        }
        else if (approvedModalIcon.parent == approvedWaitMessage)
        {
            approvedModalPanel.Insert(0, approvedModalIcon);
            approvedModalPanel.Insert(2, approvedModalTitle);
            approvedModalPanel.Insert(3, approvedModalCopy);
        }
        approvedWaitSeal.style.display = approvedWaitMessage.style.display =
            waiting ? DisplayStyle.Flex : DisplayStyle.None;
    }
    string ApprovedWaitingRunId()
    {
        if (RecoveryProductBlocked) return RecoverySession?.StartInfo.runId;
        if (SealProductSettlementBlocked) return SealProduct?.RunId.ToString("D");
        if (ChapterStage != null && ChapterBlocked)
            return redeliveryProduct != null ? Redelivery?.RunId.ToString("D") : ChapterStage.RunId.ToString("D");
        return Bakery?.RunId.ToString("D");
    }
    void ApprovedReceiptRow(RedeliveryItemText item,long quantity)
    {
        var row=new VisualElement{name="approvedReceipt-"+item.id};row.AddToClassList("approved-receipt-row");
        var art=approvedText.receiptArts?.FirstOrDefault(a=>a.id==item.icon)?.asset??"icon-info";
        var icon=DeliveryUiKit.Image(art);icon.AddToClassList("approved-receipt-icon");row.Add(icon);
        var label=new Label(item.name+" ×"+quantity+"\n"+item.detail){pickingMode=PickingMode.Ignore};label.AddToClassList("approved-receipt-copy");row.Add(label);approvedReceiptRows.Add(row);
    }
    void ReadApprovedPending()
    {
        if (approvedModalMode != "save" || approvedReadInFlight) return;
        approvedReadInFlight = true;
        approvedModalActions.Q<Button>("approvedReadResult")?.SetEnabled(false);
        try
        {
            if(RecoveryProductBlocked)recoveryOwner.Retry();
            else if(SealProductSettlementBlocked)RetrySealProductSettlement();
            else if(ChapterStage!=null&&ChapterBlocked){if(redeliveryProduct!=null)redeliveryProduct.Retry();else chapterProduct.Main.Retry();}
            else if(Bakery!=null&&(BakeryGrowth.Blocked||bakeryGrowthError!=null))RetryBakeryGrowth();
        }
        finally
        {
            approvedReadInFlight = false;
            if (approvedModalMode == "save" && ApprovedSaveBlocked)
                approvedModalActions.Q<Button>("approvedReadResult")?.SetEnabled(true);
        }
        if(!ApprovedSaveBlocked)CloseApprovedModal();Render();
    }
    void RenderApprovedCombatUi()
    {
        if(approvedText==null)return;
        var legacyTop=root.Q<Button>("deliveryRestart")?.parent;if(legacyTop!=null)legacyTop.style.display=DisplayStyle.None;
        hudHeader.style.display=DisplayStyle.None;
        if(message.parent!=approvedObjective)approvedObjective.Add(message);
        if(objective.parent!=approvedObjective)approvedObjective.Insert(approvedObjective.IndexOf(message),objective);
        bool intro=BakeryIntroBlocked;
        approvedResumeWait.style.display=approvedResumeGuard&&BakeryIntroHeld()?DisplayStyle.Flex:DisplayStyle.None;
        int health=RecoverySession!=null?RecoverySession.Health:SealProduct!=null?SealProduct.Health:Run.Health;
        int maximum=RecoverySession!=null?RecoverySession.EffectiveStats.maximumHealth:SealProduct!=null?SealProduct.MaxHealth:Run.Config.health;
        approvedHealth.text=string.Format(approvedText.health,health,maximum);
        productHealthFill.style.width=Length.Percent(100f*Mathf.Clamp01((float)health/Math.Max(1,maximum)));
        bool failed=Run.State==DeliveryState.Failed||RecoverySession?.State==RecoveryState.Failed||SealProduct?.State==DeliverySealChallengeState.Failed||ChapterStage?.State==Delivery.ChapterStages.ChapterStageState.Failed;
        if(!failed)approvedFailureShown=false;
        if(string.IsNullOrEmpty(approvedModalMode))
        {
            if(ApprovedSaveBlocked)ShowApprovedModal("save");
            else if(ApprovedRoundWaiting)ShowApprovedModal("round");
            else if(failed&&!approvedFailureShown){approvedFailureShown=true;ShowApprovedModal("defeat");}
            else if(SealProduct!=null&&HasCurrentSealProductReceipt()&&approvedReceiptShown!="C:"+SealProduct.Token.RunId){approvedReceiptShown="C:"+SealProduct.Token.RunId;ShowApprovedModal("receipt");}
        }
        if(!string.IsNullOrEmpty(approvedModalMode)){controls.SetEnabled(false);approvedModal.BringToFront();FitCombatModal11(approvedModalMode);}
        RenderCombatHud08(intro);
        if(recoveryPanel!=null)
        {
            RenderApprovedRecovery();
            if (string.IsNullOrEmpty(approvedModalMode)) RenderRecoveryReceipt();
        }
    }
    void RenderApprovedRecovery()
    {
        bool fighting=RecoverySession.State==RecoveryState.Fighting&&!RecoveryProductBlocked;
        recoveryPanel.EnableInClassList("approved-recovery-menu",!fighting);
        recoveryMap.style.display=recoveryState.style.display=fighting?DisplayStyle.Flex:DisplayStyle.None;
        if(fighting)
        {
            // Keep the chosen temporary effect, without repeating combat/held-mail status above the map.
            recoveryState.text=string.Format(recoveryText.temporary,string.IsNullOrEmpty(RecoverySession.SelectedBuffId)
                ?recoveryText.noBuff:RecoverySession.Content.buffs.Single(b=>b.id==RecoverySession.SelectedBuffId).title);
            ResetRecoverySelection10();recoveryPanel.style.backgroundImage=StyleKeyword.None;themedRecoveryMenuKey=null;return;
        }
        if (RenderRecoverySelection10()) return;
        if(themedRecoveryMenuKey==recoveryMenuKey)return;
        themedRecoveryMenuKey=recoveryMenuKey;
        DeliveryUiKit.Apply(recoveryPanel,"menu-background-neutral");
        bool cards=RecoverySession.State is RecoveryState.ChoosingBuff or RecoveryState.ChoosingRoute or RecoveryState.Supply;
        if(cards||recoveryMenu.Q(className:"ux29-supply-row")!=null)
        {
            recoveryMenu.style.backgroundImage=StyleKeyword.None;
            recoveryMenu.style.backgroundColor=Color.clear;
        }
        else DeliveryUiKit.Apply(recoveryMenu,"ux29-combat-notice-panel");
        foreach(var button in recoveryMenu.Query<Button>().ToList())
        {
            bool route=button.name is "bProductSafe" or "bProductRisk";
            var buff=approvedText.buffs?.FirstOrDefault(b=>button.name=="bProductBuff-"+b.id);
            string style=route?"ux29-combat-route-ticket":buff!=null?"ux29-combat-run-effect-card":
                button.name.EndsWith("Confirm",StringComparison.Ordinal)?"ux29-common-primary":"ux29-common-button";
            DeliveryUiKit.Apply(button,style);DeliveryUiKit.Bind(button);
            bool selected=button.name=="bProductSafe"&&approvedChoice=="safe"||button.name=="bProductRisk"&&approvedChoice=="risk"||button.name=="bProductBuff-"+approvedChoice||button.name=="bProductBuffNone"&&approvedChoice=="";
            DeliveryUiKit.SetSelected(button,selected);
            if(route||buff!=null)
            {
                button.AddToClassList(route?"ux29-route-card":"ux29-buff-card");
                string art=route?(button.name=="bProductSafe"?"ux29-combat-icon-supply-ink":"ux29-combat-icon-warning-ink"):buff.ink;
                if(button.Q("approvedBuffIcon")==null)
                {
                    var icon=DeliveryUiKit.Image(art,"approvedBuffIcon");
                    icon.AddToClassList("approved-buff-icon");button.Insert(0,icon);
                }
            }
        }
    }
    void ResolveApprovedSupply(bool use)
    {
        int before=RecoverySession.Health;
        if(!RecoverySession.ResolveSupply(RecoverySession.Token,use))return;
        approvedSupplyNode=RecoverySession.CurrentNode.id;approvedSupplyBefore=before;approvedSupplyAfter=RecoverySession.Health;
    }
}
