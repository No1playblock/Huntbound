using System;
using System.Linq;
using Delivery.ChapterStages;
using Delivery.Redelivery;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    public ChapterStageSession ChapterStage { get; private set; }
    private sealed class ChapterActivityOwner
    {
        public ChapterStageProductContext Main;
        public RedeliveryProductContext Redelivery;
        public bool Blocked => Redelivery != null ? Redelivery.Blocked : Main.Blocked;
    }
    private ChapterActivityOwner chapterProduct;
    private RedeliveryProductContext redeliveryProduct;
    public RedeliverySession Redelivery => redeliveryProduct?.Session;
    private bool ChapterBlocked => redeliveryProduct != null ? redeliveryProduct.Blocked : chapterProduct.Main.Blocked;
    private ChapterPresentation ChapterText => redeliveryProduct != null ? redeliveryProduct.Text.view : chapterProduct.Main.Text;
    private string ChapterError => redeliveryProduct != null ? redeliveryProduct.Error : chapterProduct.Main.Error;
    private bool LeaveChapterOwner() => redeliveryProduct != null ? redeliveryProduct.Leave() : chapterProduct.Main.Leave();
    private ChapterRoomToken pendingChapterToken;
    private Button chapterRetry,chapterReturn;
    private DeliveryReceipt04 repeatReceiptView;
    private bool chapterDisposed;
    public static DeliveryView OpenChapterStage(UIDocument owner,string stageId,Action closed)
        =>OpenMode(owner,closed,null,chapterStageId:stageId??throw new ArgumentNullException(nameof(stageId)));
    public static DeliveryView OpenRedelivery(UIDocument owner,Action closed)
        =>OpenMode(owner,closed,null,redelivery:true);
    private void InitializeRedelivery()
    {
        redeliveryProduct=RedeliveryProduct.Current;chapterProduct=new ChapterActivityOwner{Redelivery=redeliveryProduct};ChapterStage=redeliveryProduct.Start().Stage;config=ChapterStage.Run.Config;
    }
    private void InitializeChapterStage(string id)
    {
        if(RedeliveryProduct.Current.Session!=null||RedeliveryProduct.Current.HasPending)throw new InvalidOperationException("Resolve the existing redelivery first.");
        chapterProduct=new ChapterActivityOwner{Main=ChapterStageProduct.Current};ChapterStage=chapterProduct.Main.Start(id);config=ChapterStage.Run.Config;
    }
    private void BuildChapterStage()
    {
        chapterRetry=Button(ChapterText.retry,"chapterStageRetry",()=>{ClearChapterStageInput();if(redeliveryProduct!=null)redeliveryProduct.Retry();else chapterProduct.Main.Retry();Render();});chapterRetry.AddToClassList("delivery-continue");safe.Add(chapterRetry);
        chapterReturn=Button(ChapterText.exit,"chapterStageReturn",Close);chapterReturn.AddToClassList("delivery-continue");safe.Add(chapterReturn);
    }
    private bool AcceptChapterStageInput()
    {
        if(ChapterBlocked||!ChapterStage.CanUseRoomActions||!ReferenceEquals(Run,ChapterStage.Run))return false;
        if(pendingInputs.Count==0)pendingChapterToken=ChapterStage.Token;return true;
    }
    private void ClearChapterStageInput(){ClearWarehouseInput();pendingChapterToken=default;}
    private void FlushChapterStageInput()
    {
        if(ChapterBlocked){ClearChapterStageInput();return;}
        if(pendingInputs.Count>0)ChapterStage.Command(pendingChapterToken,pendingInputs,movement,specialPressed);
        pendingInputs.Clear();pendingChapterToken=default;if(!specialPressed)Run.ReleaseSpecial();SyncHitFeedback();
    }
    private void StepChapterStage(double delta)
    {
        if(ChapterBlocked)return;
        var battleStart = ChapterStage.Run.Time;
        ChapterStage.Tick(delta,movement);SyncHitFeedback();if(redeliveryProduct!=null)redeliveryProduct.Observe();else chapterProduct.Main.Observe();
        if(ChapterBlocked){ClearChapterStageInput();return;}
        if(ChapterStage.Run.State==DeliveryState.Won)
        {
            double remaining = Math.Max(0, delta - (ChapterStage.Run.Time - battleStart));
            ChapterStage.PrepareNavigation();SyncChapterStageRun(roomCleared: true);
            if (remaining > 0 && Run.NavigationOnly) ChapterStage.Tick(remaining, movement);
        }
        var entryDoor=ChapterStage.DoorAtPlayer;
        if(entryDoor!=null&&ChapterStage.EnterDoor(ChapterStage.Token,entryDoor.id,Guid.NewGuid()))SyncChapterStageRun();
    }
    private void SyncChapterStageRun(bool roomCleared = false)
    {
        redeliveryProduct?.Session?.ObserveCurrentBattle();
        if(ChapterStage==null||ReferenceEquals(Run,ChapterStage.Run))return;
        if (roomCleared) CarryRoomClearHitFeedback(ChapterStage.Run);
        Run=ChapterStage.Run;config=Run.Config;patrolSprite=LoadSprite(config.enemySprite);walkSource=null;
        if (roomCleared)
        {
            ClearRoomCombatInput(); pendingChapterToken = default;
            UpdateWalk();
        }
        else ClearChapterStageInput();
    }
    private void ConfirmChapterStage(){ClearChapterStageInput();if(redeliveryProduct!=null)redeliveryProduct.Confirm();else chapterProduct.Main.Confirm();}
    private void RenderConfirmedRepeatReceipt()
    {
        if(redeliveryProduct==null){RenderConfirmedMainReceipt();return;}
        if (redeliveryProduct == null || ChapterBlocked || ChapterStage.State != ChapterStageState.Completed ||
            repeatReceiptView != null || Redelivery == null) return;
        string completedRun = Redelivery.RunId.ToString("D");
        var receipt = redeliveryProduct.Snapshot.receipts.FirstOrDefault(candidate =>
            candidate.runId == completedRun && candidate.outcome == DeliveryGrowthV2RunState.Completed);
        if (receipt == null) return;

        var text = redeliveryProduct.Text;
        var stageTitle = redeliveryProduct.ReceiptStageTitle.Split(new[] { " · " }, 2, StringSplitOptions.None);
        var summary = new DeliveryReceipt04.StageSummary
        {
            Number = stageTitle.Length == 2 ? stageTitle[0] : "",
            Name = stageTitle[stageTitle.Length - 1],
            Mode = text.receiptStageMode,
            FinalRoomLabel = text.receiptFinalRoomLabel,
            FinalRoom = ChapterStage.CurrentRoom.title
        };
        repeatReceiptView = new DeliveryReceipt04(true, text.currentReceiptTitle, text.title, text.receiptPaid, text.receiptRewards, summary)
        {
            name = "deliveryRepeatReceipt",
            userData = receipt.runId
        };
        foreach (var change in receipt.materials)
        {
            var item = text.items.Single(entry => entry.id == change.itemId);
            string icon = item.icon switch
            {
                "parts" => "int076-materials-part",
                "alloy" => "int076-materials-alloy",
                _ => approvedText.receiptArts.FirstOrDefault(entry => entry.id == item.icon)?.asset ?? "icon-info"
            };
            repeatReceiptView.Reward("deliveryRepeatReward-" + item.displayId, icon, item.name, change.delta);
        }
        chapterReturn.name = "chapterStageReturnLegacy";
        repeatReceiptView.ActionButton("chapterStageReturn", text.receiptMap, "ux29-inventory-button-upgrade", "route-repeat",
            Close, "int076-receipt-icon-route-truck");
        foreach (var element in root.Children()) element.style.visibility = Visibility.Hidden;
        root.Add(repeatReceiptView);
        repeatReceiptView.Q<Button>("chapterStageReturn").Focus();
    }
    private void RenderConfirmedMainReceipt()
    {
        if(ChapterStage==null || chapterProduct?.Main==null || ChapterBlocked || ChapterStage.State!=ChapterStageState.Completed || repeatReceiptView!=null)return;
        var owner=chapterProduct.Main;
        var receipt=owner.Writer.Receipt(ChapterStage.RunId);
        if(receipt==null || receipt.mainRewardVersion==0)return; // Original record-only completion remains unchanged.
        var text=owner.Text;
        var listing=text.stages.Single(s=>s.id==receipt.stageId);
        repeatReceiptView=new DeliveryReceipt04(true,text.mainReceiptTitle,listing.title,
            receipt.repeatReward?text.mainReceiptRepeat:text.mainReceiptFirst,text.mainReceiptRewards)
        {name="deliveryMainReceipt",userData=receipt.runId};
        var material=DeliveryMaterialWalletProduct.Current.Definition(receipt.materialId);
        if(receipt.materialDelta>0)repeatReceiptView.Reward("deliveryMainRewardMaterial","int076-materials-part",material.name,receipt.materialDelta);
        chapterReturn.name="chapterStageReturnLegacy";
        repeatReceiptView.ActionButton("chapterStageReturn",text.mainReceiptMap,"ux29-inventory-button-upgrade","route-repeat",Close,"int076-receipt-icon-route-truck");
        foreach(var element in root.Children())element.style.visibility=Visibility.Hidden;
        root.Add(repeatReceiptView);
        repeatReceiptView.Q<Button>("chapterStageReturn").Focus();
    }
    private void RestartChapterStage()
    {
        if(ChapterBlocked||ChapterStage.State==ChapterStageState.Completed)return;
        ClearChapterStageInput();ChapterStage=redeliveryProduct!=null?redeliveryProduct.Restart().Stage:chapterProduct.Main.Restart();SyncChapterStageRun();Render();
    }
    private void RenderChapterStage()
    {
        var text=ChapterText;bool blocked=ChapterBlocked;var state=ChapterStage.State;
        bool playing=state==ChapterStageState.Fighting||state==ChapterStageState.RoomCleared||state==ChapterStageState.AwaitingConfirmation;
        objective.text=state==ChapterStageState.Completed?(redeliveryProduct!=null||string.IsNullOrWhiteSpace(ChapterStage.CompletionTitle)?text.completed:ChapterStage.CompletionTitle):ChapterStage.CurrentRoom.title;
        message.text=blocked?text.registering+"\n"+ChapterError:state==ChapterStageState.Completed?(string.IsNullOrWhiteSpace(ChapterStage.CompletionMessage)?text.completionStored:ChapterStage.CompletionMessage)+(redeliveryProduct==null?"":"\n"+redeliveryProduct.ReceiptSummary()):state==ChapterStageState.Failed?text.failed:ChapterStage.CanConfirm?text.completionReady:ChapterStage.CurrentRoom.objective;
        var enemy=Run.Enemies.FirstOrDefault(e=>e.Health>0);
        status.text=string.Format(text.status,Run.Health,ChapterStage.MaxHealth,Run.Enemies.Count(e=>e.Health>0),enemy?.Health??0,enemy?.MaxHealth??0,enemy?.Guard??0);
        controls.style.display=playing&&!blocked?DisplayStyle.Flex:DisplayStyle.None;
        bool roomActions=ChapterStage.CanUseRoomActions&&ReferenceEquals(Run,ChapterStage.Run)&&!blocked;
        root.Q<Button>("deliveryAttack").SetEnabled(roomActions);
        special.SetEnabled(state==ChapterStageState.Fighting&&!blocked);dodge.SetEnabled(roomActions&&Run.CanDodge);
        root.Q<Button>("deliveryRestart").text=text.restart;root.Q<Button>("deliveryRestart").SetEnabled(!blocked&&state!=ChapterStageState.Completed);
        root.Q<Button>("deliveryExit").text=text.exit;root.Q<Button>("deliveryExit").SetEnabled(!blocked);
        continueButton.text=text.confirm;continueButton.style.display=ChapterStage.CanConfirm&&!blocked?DisplayStyle.Flex:DisplayStyle.None;
        chapterRetry.style.display=blocked?DisplayStyle.Flex:DisplayStyle.None;chapterReturn.style.display=state==ChapterStageState.Completed?DisplayStyle.Flex:DisplayStyle.None;
        if(state!=ChapterStageState.Fighting||blocked){phaseLabel.style.display=DisplayStyle.None;candidateCue.style.display=DisplayStyle.None;resendPreview.enabled=false;}
    }
    private void DisposeChapterStage()
    {
        if(chapterDisposed)return;chapterDisposed=true;
        if(redeliveryProduct!=null&&!redeliveryProduct.Blocked)redeliveryProduct.Leave();
        else if(chapterProduct!=null&&!chapterProduct.Blocked)chapterProduct.Main.Leave();
    }
}

