using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Delivery.ChapterStages;
using Delivery.Redelivery;

public sealed partial class HuntView
{
    [Serializable] sealed class ChapterProductText
    {
        public int chapter;
        public string open,error,main,firstStoryObjective,inventory,unclaimed,claimed,blocked,recoveryId,recovery,
            challengeId,challenge,unlinked,unknownBalance,legacyMaterial,receipt,receiptPending,compatibility,alloy,fabric,residue;
    }
    [Serializable] sealed class ChapterName { public string key,value; }
    [Serializable] sealed class ChapterNames { public ChapterName[] entries; }
    sealed class ChapterProductSource:IChapterDispatchSource
    {
        readonly HuntView owner;
        public ChapterProductSource(HuntView owner){this.owner=owner;}
        public ChapterDispatchSnapshot Read()=>owner.ReadChapterProduct();
        public void Request(ChapterDispatchRequest request)=>owner.RequestChapterProduct(request);
    }
    ChapterDispatchScreen chapterDispatch;
    ChapterProductText chapterText;
    Button chapterLaunch;
    Label chapterError;
    bool ChapterDispatchOpen=>chapterDispatch!=null;
    string chapterReceiptActivity;
    private void BuildChapterDispatchTitle(VisualElement root)
    {
        var configAsset=Resources.Load<TextAsset>("Delivery/ChapterDispatchUI/Product");
        chapterText=JsonUtility.FromJson<ChapterProductText>(configAsset!=null?configAsset.text:throw new ArgumentException("Missing chapter product presentation."));
        if(chapterText==null||chapterText.chapter<=0)throw new ArgumentException("Invalid chapter product presentation.");
        root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/ChapterDispatchUI/ProductEntry")??throw new ArgumentException("Missing chapter title style."));
        chapterLaunch=new Button(OpenChapterDispatch){name="chapterDispatchOpen",text=chapterText.open};chapterLaunch.AddToClassList("central-launch");chapterLaunch.AddToClassList("chapter-product-launch");safe.Insert(safe.IndexOf(centralTitleOverlay),chapterLaunch);
        chapterError=new Label(){name="chapterDispatchError",pickingMode=PickingMode.Ignore};chapterError.AddToClassList("chapter-product-error");chapterError.style.display=DisplayStyle.None;safe.Insert(safe.IndexOf(centralTitleOverlay),chapterError);
        // Keep the original launcher while adding the same modal gate as the legacy title routes.
        centralSelect.clicked-=OpenCentralDetails;centralSelect.clicked+=()=>{if(!ChapterDispatchOpen)OpenCentralDetails();};
    }
    private void OpenChapterDispatch()
    {
        if(ChapterDispatchOpen||CentralInputBlocked||GrowthHubOpen||UnityEngine.Object.FindAnyObjectByType<DeliveryView>()!=null)return;
        try
        {
            chapterError.style.display=DisplayStyle.None;chapterDispatch=new ChapterDispatchScreen(GetComponent<UIDocument>().rootVisualElement,new ChapterProductSource(this),chapterLaunch);
            var chapter=ChapterStageProduct.Current;var next=chapter.ReadAccess().stages.FirstOrDefault(s=>s.canEnter&&!s.completed);
            if(next!=null)ShowChapterOffer(next.id==chapter.Text.firstStageId?DeliveryBakeryGrowthProduct.Current.Settings.activityId:next.id);
        }
        catch{chapterError.text=chapterText.error;chapterError.style.display=DisplayStyle.Flex;chapterLaunch.Focus();}
    }
    void CloseChapterDispatch(bool restoreGrowth=false){var screen=chapterDispatch;chapterDispatch=null;screen?.Dispose();if(restoreGrowth)RestoreApprovedGrowthNavigation();}
    void ShowChapterOffer(string id)
    {
        var screen=chapterDispatch;if(screen==null)return;
        if(id==RedeliveryProduct.Current.Text.offerId)id=ChapterStageProduct.Current.Text.stages[1].id;
        screen.SelectOffer(id);
        screen.Root.schedule.Execute(()=>
        {
            if(!ReferenceEquals(screen,chapterDispatch))return;
            var list=screen.Root.Q<ScrollView>("chapterOffers");var row=screen.Root.Q("chapterOffer-"+id);
            if(list!=null&&row!=null&&list.contentContainer.Contains(row))list.ScrollTo(row);
        }).ExecuteLater(1);
    }
    static string ChapterNameFor(string key)
    {
        var catalog=JsonUtility.FromJson<ChapterNames>(Resources.Load<TextAsset>("Delivery/GrowthUI/GrowthText").text);
        return Array.Find(catalog.entries,x=>x.key==key)?.value??throw new ArgumentException("Missing growth presentation name.");
    }
    ChapterDispatchSnapshot ReadChapterProduct()
    {
        var product=DeliveryBakeryGrowthProduct.Current;var snapshot=product.Ledger.Snapshot;var settings=product.Settings;
        var ui=product.ReadUIContext();var eligible=product.Bridge.PendingCompletions();
        var chapter=ChapterStageProduct.Current;var chapterAccess=chapter.ReadAccess();var chapterSnapshot=chapter.Writer.Snapshot;var chapterUi=chapter.Text;
        string currentStoryId=chapterAccess.stages.FirstOrDefault(s=>!s.completed)?.id??chapterUi.stages.Last().id;
        var redelivery=RedeliveryProduct.Current;var repeatText=redelivery.Text;var repeatSnapshot=redelivery.Snapshot;
        var seal=DeliverySealProductSettlement.Current;var sealText=seal.Text;var sealSnapshot=seal.Snapshot;
        bool preferFirst=chapterReceiptActivity==settings.activityId;
        bool preferMain=preferFirst||chapterUi.stages.Any(s=>s.id==chapterReceiptActivity);
        bool chapterPending=chapter.Blocked||chapterSnapshot.runs.Any(r=>r.outcome==Code100.RunOutcome.Running);
        bool otherPending=product.Blocked||eligible.Count>0||ui?.pending.Count>0||seal.BlocksOtherDispatch||chapterAccess.status!="Ready";
        bool unresolved=otherPending||chapterPending||redelivery.HasPending||seal.HasPending;
        bool idle=!CentralInputBlocked&&!GrowthHubOpen&&product.Session==null&&UnityEngine.Object.FindAnyObjectByType<DeliveryView>()==null;
        bool allowed=!unresolved&&idle;
        // Only explicit main starts may close an interrupted exploration.
        bool orphanMain=chapter.InterruptedRunId!=null&&!chapter.Blocked&&chapter.Session==null;
        bool orphanRepeat=redelivery.HasPending&&redelivery.CanCloseInterruptedExploration;
        bool mainStart=idle&&!otherPending&&(!chapterPending||orphanMain)&&(!redelivery.HasPending||orphanRepeat);
        bool sideStart=idle&&!otherPending&&(!chapterPending||orphanMain)&&!redelivery.BlocksOtherDispatch;
        string gear=ChapterNameFor("postmark");string parts=ChapterNameFor("part");
        var offers=new List<ChapterDispatchOffer>{
            new ChapterDispatchOffer(settings.activityId,ChapterDispatchMode.Main,chapterText.chapter,null,chapterUi.stages[0].title,
                chapterText.firstStoryObjective,
                string.Format(chapterText.inventory,gear,snapshot.equipment.Count,snapshot.handMaintenanceLevel)+"\n"+(string.IsNullOrEmpty(snapshot.firstGrantRunId)?chapterText.unclaimed:chapterText.claimed),mainStart,true,mainStart?"":chapterText.blocked,storyOrder:1,
                isCurrentStory:chapterAccess.status=="Ready"&&currentStoryId==chapterUi.stages[0].id,
                storyCompleted:chapterAccess.stages.First(s=>s.id==chapterUi.stages[0].id).completed),
        };
        foreach(var listing in chapterUi.stages.Skip(1))
        {
            var stage=chapterAccess.stages.Find(s=>s.id==listing.id);bool linked=!string.IsNullOrWhiteSpace(listing.resource);
            string reason=chapterAccess.status!="Ready"?chapterText.error:chapterPending&&!mainStart?chapterUi.interrupted:stage.completed?chapterUi.completed:
                !stage.canEnter?string.Format(chapterUi.locked,string.Join(", ",stage.missing.Select(id=>chapterUi.stages.First(s=>s.id==id).title))):!linked?chapterUi.unlockedUnlinked:"";
            offers.Add(new ChapterDispatchOffer(listing.id,ChapterDispatchMode.Main,chapterText.chapter,chapterText.chapter,listing.title,listing.objective,stage.completed?chapterUi.completionStored:linked?chapterUi.recordOnlyPreview:chapterUi.unlinked,
                mainStart&&stage.canEnter&&linked,linked,reason,
                storyOrder:Array.IndexOf(chapterUi.stages,listing)+1,isCurrentStory:chapterAccess.status=="Ready"&&currentStoryId==listing.id,storyCompleted:stage.completed,storyLocked:chapterAccess.status=="Ready"&&!stage.canEnter));
        }
        foreach(var gate in chapterAccess.access)
        {
            var display=chapterUi.gates.Single(g=>g.id==gate.id);var mode=(ChapterDispatchMode)display.mode;
            if(gate.id==repeatText.offerId)
            {
                string repeatReason=chapterAccess.status!="Ready"?chapterText.error:redelivery.HasPending?repeatText.pending:!gate.unlocked?
                    string.Format(chapterUi.locked,string.Join(", ",gate.missing.Select(id=>chapterUi.stages.First(s=>s.id==id).title))):!allowed?chapterText.blocked:repeatText.available;
                offers.Add(new ChapterDispatchOffer(gate.id,mode,chapterText.chapter,1,repeatText.title,repeatText.objective,redelivery.Preview(),
                    mainStart&&gate.unlocked&&(redelivery.CanStart()||((orphanMain||orphanRepeat)&&redelivery.Session==null)),true,repeatReason,storyLocked:chapterAccess.status=="Ready"&&!gate.unlocked));continue;
            }
            if(gate.id==sealText.offerId)
            {
                string sealReason=chapterAccess.status!="Ready"?chapterText.error:seal.HasPending?sealText.pending:!gate.unlocked?
                    string.Format(chapterUi.locked,string.Join(", ",gate.missing.Select(id=>chapterUi.stages.First(s=>s.id==id).title))):!allowed?chapterText.blocked:sealText.available;
                offers.Add(new ChapterDispatchOffer(gate.id,mode,chapterText.chapter,1,sealText.title,sealText.objective,seal.Preview(),
                    sideStart&&gate.unlocked&&seal.CanPrepareStart(orphanMain),true,sealReason,storyLocked:chapterAccess.status=="Ready"&&!gate.unlocked));continue;
            }
            string reason=chapterAccess.status!="Ready"?chapterText.error:gate.unlocked?chapterUi.unlockedUnlinked:string.Format(chapterUi.locked,string.Join(", ",gate.missing.Select(id=>chapterUi.stages.First(s=>s.id==id).title)));
            offers.Add(new ChapterDispatchOffer(gate.id,mode,chapterText.chapter,chapterText.chapter,display.title,"",chapterUi.unlinked,false,false,reason));
        }
        var materials=new List<ChapterDispatchItem>{new ChapterDispatchItem(settings.materialId,parts,"parts",snapshot.materialBalance,chapterText.legacyMaterial)};
        materials.InsertRange(1,repeatText.items.Select(i=>new ChapterDispatchItem(i.displayId,i.name,i.icon,redelivery.Balance(i.id),i.detail)));
        materials.AddRange(sealText.items.Where(i=>seal.Settlement.Contract(sealText.activityId).materials.Any(m=>m.itemId==i.id))
            .Select(i=>new ChapterDispatchItem(i.displayId,i.name,i.icon,seal.Balance(i.id),i.detail)));
        ChapterDispatchReceipt receipt=null;
        if(seal.HasPending&&!seal.CanCloseInterruptedExploration)receipt=new ChapterDispatchReceipt(seal.Session?.RunId.ToString("D")??seal.InterruptedRunId,sealText.pending,ChapterReceiptState.Unknown,null,offerId:sealText.offerId);
        else if(redelivery.HasPending)receipt=new ChapterDispatchReceipt(redelivery.Session?.RunId.ToString("D")??redelivery.InterruptedRunId,repeatText.pending,ChapterReceiptState.Unknown,null,offerId:repeatText.offerId);
        else if(chapterPending)receipt=new ChapterDispatchReceipt(chapter.Session?.RunId.ToString("D")??chapterSnapshot.runs.Last(r=>r.outcome==Code100.RunOutcome.Running).stamp.runId,chapterUi.interrupted,ChapterReceiptState.Unknown,null,offerId:settings.activityId);
        else if(ui?.pending.Count>0)receipt=new ChapterDispatchReceipt(ui.pending[0].action==DeliveryGrowthUIAction.Complete?ui.pending[0].runId:ui.pending[0].requestId,chapterText.receiptPending,ChapterReceiptState.Unknown,null);
        else if(eligible.Count>0)receipt=new ChapterDispatchReceipt(eligible[0].runId,chapterText.receiptPending,ChapterReceiptState.Pending,null);
        else
        {
            var completed=snapshot.runs.LastOrDefault(r=>r.Receipt?.outcome==DeliveryGrowthRunState.Completed)?.Receipt;
            if(completed!=null)
            {
                var items=new List<ChapterDispatchItem>();
                if(completed.equipmentQuantity>0)items.Add(new ChapterDispatchItem(completed.equipmentId,gear,"retrieval-pole",completed.equipmentQuantity,chapterText.compatibility,completed.instanceId,settings.slotId));
                int actualParts=checked(completed.materialDelta+completed.repeatMaterialDelta);
                if(actualParts>0)items.Add(new ChapterDispatchItem(settings.materialId,parts,"parts",actualParts));
                receipt=new ChapterDispatchReceipt(completed.runId,chapterText.receipt,ChapterReceiptState.Confirmed,items);
            }
        }
        if(!unresolved&&!preferFirst&&chapterSnapshot.receipts.Count>0)
        {var latest=chapterSnapshot.receipts.Last();receipt=new ChapterDispatchReceipt(latest.runId,latest.mainRewardVersion>0?chapterUi.mainReceiptTitle:chapterUi.completionStored,ChapterReceiptState.Confirmed,
            latest.materialDelta>0?new[]{new ChapterDispatchItem(latest.materialId,parts,"parts",latest.materialDelta)}:Array.Empty<ChapterDispatchItem>());}
        if(!unresolved&&!preferMain&&repeatSnapshot.receipts.Count>0)
        {
            var latest=repeatSnapshot.receipts.Last();
            receipt=new ChapterDispatchReceipt(latest.runId,latest.outcome==DeliveryGrowthV2RunState.Completed?repeatText.receiptTitle:repeatText.failedReceiptTitle,ChapterReceiptState.Confirmed,
                latest.materials.Select(m=>{var i=repeatText.items.Single(t=>t.id==m.itemId);return new ChapterDispatchItem(i.displayId,i.name,i.icon,m.delta,i.detail);}));
        }
        bool sealSelected=chapterDispatch?.SelectedOfferId==sealText.offerId;
        if((!unresolved||sealSelected&&!seal.HasPending)&&(!preferMain||sealSelected)&&sealSnapshot.receipts.Count>0&&
            (sealSelected||chapterReceiptActivity!=repeatText.offerId||repeatSnapshot.receipts.Count==0))
        {
            var latest=sealSnapshot.receipts.Last();var items=new List<ChapterDispatchItem>();
            foreach(var amount in latest.materials)
            {var item=sealText.items.Single(t=>t.id==amount.itemId);items.Add(new ChapterDispatchItem(item.displayId,item.name,item.icon,amount.delta,item.detail));}
            foreach(var gearItem in latest.equipment)
            {var item=sealText.items.Single(t=>t.id==gearItem.definitionId);items.Add(new ChapterDispatchItem(item.displayId,item.name,item.icon,1,item.detail,gearItem.instanceId));}
            receipt=new ChapterDispatchReceipt(latest.runId,latest.outcome==DeliveryGrowthV2RunState.Completed?sealText.receiptTitle:sealText.failedReceiptTitle,ChapterReceiptState.Confirmed,items);
        }
        string revision=snapshot.profileId+":"+snapshot.revision+":"+allowed+":"+product.Blocked+":"+DeliveryProgressStore.Hash(ui==null?"":JsonUtility.ToJson(ui))+":"+chapterSnapshot.payloadHash+":"+chapterAccess.status+":"+repeatSnapshot.revision+":"+redelivery.Blocked+":"+sealSnapshot.revision+":"+seal.Blocked+":"+chapterReceiptActivity;
        return WithApprovedMaterialWallet(DecorateRecoveryProductTitle(DecorateStoryRewards(new ChapterDispatchSnapshot(revision,offers,materials,receipt,product.Blocked||chapter.Blocked||redelivery.Blocked||seal.Blocked)),orphanMain));
    }
    ChapterDispatchSnapshot DecorateStoryRewards(ChapterDispatchSnapshot source)
    {
        var growth=DeliveryBakeryGrowthProduct.Current;var settings=growth.Settings;var saved=growth.Ledger.Snapshot;
        var repeat=RedeliveryProduct.Current;var repeatOffer=source.Offers.First(o=>o.Id==repeat.Text.offerId);
        var repeatItems=repeat.Settlement.Contract(repeat.Text.activityId).materials.Select(a=>{var item=repeat.Text.items.Single(i=>i.id==a.itemId);return new ChapterDispatchItem(item.displayId,item.name,item.icon,a.amount);}).ToArray();
        var firstReceipt=saved.runs.Select(r=>r.Receipt).FirstOrDefault(r=>r!=null&&r.firstGrant);
        var policy=DeliveryMainRewardPolicy.Load();var chapter=ChapterStageProduct.Current;var chapterRewards=chapter.Writer.Snapshot;
        var offers=source.Offers.Select(o=> {
            if(!o.StoryOrder.HasValue)return o;
            var first=new List<ChapterDispatchItem>();
            var repeatRewards=new List<ChapterDispatchItem>();
            if(o.StoryOrder==1) {
                // Existing first-grant contract creates exactly one instance (DeliveryGrowthLedger.CommitCompletion).
                first.Add(new ChapterDispatchItem(settings.equipmentId,ChapterNameFor("postmark"),"retrieval-pole",firstReceipt?.equipmentQuantity??1));
                first.Add(new ChapterDispatchItem(settings.materialId,ChapterNameFor("part"),"parts",settings.firstMaterialQuantity));
            }
            string stageId=chapter.Text.stages[o.StoryOrder.Value-1].id;
            var firstAward=chapterRewards.receipts.FirstOrDefault(r=>r.stageId==stageId&&r.mainRewardVersion>0&&!r.repeatReward&&r.materialDelta>0);
            if(o.StoryOrder!=2)
            {
                var rule=policy.Rule(stageId,policy.currentVersion);
                if(o.StoryOrder!=1)first.Add(new ChapterDispatchItem(firstAward?.materialId??policy.MaterialId(policy.currentVersion),ChapterNameFor("part"),"parts",firstAward?.materialDelta??rule.firstQuantity));
                repeatRewards.Add(new ChapterDispatchItem(policy.MaterialId(policy.currentVersion),ChapterNameFor("part"),"parts",rule.repeatQuantity));
            }
            bool received=o.StoryOrder==1?!string.IsNullOrEmpty(saved.firstGrantRunId):o.StoryOrder==2?o.StoryCompleted:
                firstAward!=null;
            bool legacyCompleted=o.StoryOrder>2&&o.StoryCompleted&&!received;
            var info=new ChapterDispatchRewards(first,o.StoryOrder==2?repeatItems:repeatRewards,received,
                o.StoryOrder==2?chapter.Text.recordOnlyPreview:legacyCompleted?chapter.Text.mainLegacyNote:chapter.Text.mainFirstNote,
                o.StoryOrder==2?repeatOffer.Id:o.Id,o.StoryCompleted&&(o.StoryOrder==2?repeatOffer.Allowed&&repeatOffer.Linked:o.Allowed&&o.Linked),legacyCompleted);
            string preview=o.StoryOrder==2?o.RewardPreview:string.Format(chapter.Text.mainRewardPreview,o.StoryCompleted?repeatRewards[0].Quantity:first.Last().Quantity);
            return new ChapterDispatchOffer(o.Id,o.Mode,o.Chapter,o.Tier,o.Title,o.Objective,preview,o.Allowed,o.Linked,o.Reason,
                o.StoryOrder,o.IsCurrentStory,o.StoryCompleted,o.StoryLocked,info);
        });
        return new ChapterDispatchSnapshot(source.Revision,offers,source.Materials,source.Receipt,source.Busy);
    }
    void RequestChapterProduct(ChapterDispatchRequest request)
    {
        if(!ChapterDispatchOpen)return;
        if(request.Action!=ChapterDispatchAction.Dispatch&&TryHandleRecoveryProductRequest(request))return;
        var product=DeliveryBakeryGrowthProduct.Current;var settings=product.Settings;
        if(request.Action==ChapterDispatchAction.Return){CloseChapterDispatch(true);return;}
        if(request.Action==ChapterDispatchAction.Prerequisite)
        {
            var access=ChapterStageProduct.Current.ReadAccess();var needed=access.stages.Find(s=>s.id==request.OfferId)?.missing.FirstOrDefault()??access.access.Find(a=>a.id==request.OfferId)?.missing.FirstOrDefault();
            ShowChapterOffer(needed==null||needed==ChapterStageProduct.Current.Text.firstStageId?settings.activityId:needed);return;
        }
        if(request.Action==ChapterDispatchAction.Dispatch)
        {
            var offer=ReadChapterProduct().Offers.FirstOrDefault(o=>o.Id==request.OfferId);
            if(offer==null||!offer.Allowed||!offer.Linked)
            {chapterDispatch.StartCheckFailed();return;}
            if(!ChapterStageProduct.Current.PrepareNextStart()||
                (offer.Mode==ChapterDispatchMode.Main&&!RedeliveryProduct.Current.PrepareNextMainStart())||
                (offer.Mode==ChapterDispatchMode.Challenge&&!DeliverySealProductSettlement.Current.PrepareNextStart()))
            {chapterDispatch.StartCheckFailed();return;}
            if(!ReadChapterProduct().Offers.Any(o=>o.Id==request.OfferId&&o.Allowed&&o.Linked))
            {chapterDispatch.StartCheckFailed();return;}
            if(TryHandleRecoveryProductRequest(request))return;
            ForgetApprovedGrowthNavigation();
            CloseChapterDispatch();
            if(request.OfferId==settings.activityId){chapterReceiptActivity=request.OfferId;BeginHunt(chapterLaunch,request.OfferId);return;}
            if(request.OfferId==RedeliveryProduct.Current.Text.offerId)
            {
                chapterReceiptActivity=RedeliveryProduct.Current.Text.offerId;
                try{DeliveryView.OpenRedelivery(GetComponent<UIDocument>(),()=>{RefreshBakeryGrowthHub();OpenChapterDispatch();ShowChapterOffer(RedeliveryProduct.Current.Text.offerId);});}
                catch(Exception error){Debug.LogException(error);chapterError.text=chapterText.error;chapterError.style.display=DisplayStyle.Flex;chapterLaunch.Focus();}
                return;
            }
            if(request.OfferId==DeliverySealProductSettlement.Current.Text.offerId)
            {
                chapterReceiptActivity=request.OfferId;
                try{DeliveryView.OpenSealProduct(GetComponent<UIDocument>(),()=>{RefreshBakeryGrowthHub();OpenChapterDispatch();ShowChapterOffer(DeliverySealProductSettlement.Current.Text.offerId);});}
                catch(Exception error){Debug.LogException(error);chapterError.text=chapterText.error;chapterError.style.display=DisplayStyle.Flex;chapterLaunch.Focus();}
                return;
            }
            chapterReceiptActivity=request.OfferId;
            bool replayMain=offer.StoryCompleted;
            try{DeliveryView.OpenChapterStage(GetComponent<UIDocument>(),request.OfferId,()=>
            {
                RefreshBakeryGrowthHub();OpenChapterDispatch();
                if(replayMain){ShowChapterOffer(request.OfferId);return;}
                var next=ChapterStageProduct.Current.ReadAccess().stages.FirstOrDefault(s=>s.canEnter&&!s.completed);
                if(next!=null)ShowChapterOffer(next.id==ChapterStageProduct.Current.Text.firstStageId?settings.activityId:next.id);
            });}
            catch{chapterError.text=chapterText.error;chapterError.style.display=DisplayStyle.Flex;chapterLaunch.Focus();}
            return;
        }
        if(request.Action==ChapterDispatchAction.RetryReceipt)
        {
            var seal=DeliverySealProductSettlement.Current;
            if(seal.Session?.RunId.ToString("D")==request.ReceiptId||seal.InterruptedRunId==request.ReceiptId||seal.Snapshot.receipts.Any(r=>r.runId==request.ReceiptId))
            {
                if(!seal.RecoverInterruptedReward(request.ReceiptId))seal.Requery(request.ReceiptId);
                chapterReceiptActivity=seal.Text.offerId;chapterDispatch.RefreshAfterReceiptCheck();return;
            }
            var repeat=RedeliveryProduct.Current;
            if(repeat.Session?.RunId.ToString("D")==request.ReceiptId||repeat.InterruptedRunId==request.ReceiptId||repeat.Snapshot.receipts.Any(r=>r.runId==request.ReceiptId))
            {repeat.Requery(request.ReceiptId);chapterDispatch.Refresh();return;}
            var chapter=ChapterStageProduct.Current;
            if(chapter.Session?.RunId.ToString("D")==request.ReceiptId){chapter.Retry();chapterDispatch.Refresh();return;}
            if(chapter.InterruptedRunId==request.ReceiptId){chapter.Writer.Receipt(Guid.Parse(request.ReceiptId));chapterDispatch.Refresh();return;}
            var approval=product.ReadUIContext()?.pending.FirstOrDefault();
            if(!product.Blocked&&approval!=null&&(approval.action==DeliveryGrowthUIAction.Complete?approval.runId:approval.requestId)==request.ReceiptId)
            {CloseChapterDispatch();OpenBakeryGrowthHub(null);}return;
        }
        if(product.Blocked||product.Bridge.PendingCompletions().Count>0){chapterDispatch.SelectOffer(settings.activityId);return;}
        if(request.Action==ChapterDispatchAction.MaterialDetail)
        {
            var item=ReadChapterProduct().Materials.FirstOrDefault(m=>m.Id==request.ItemId);if(item==null)return;
            CloseChapterDispatch();OpenBakeryGrowthHub(null);
            if(growthHub!=null){growthHub.Screen.SelectedMaterialId=item.Id;growthHub.Screen.State.Navigate(DeliveryGrowthUIPage.Inventory,true);}return;
        }
        if(request.Action==ChapterDispatchAction.MaterialSource&&ApprovedMaterialOffer(request.ItemId) is {} materialOffer)
        {ShowChapterOffer(materialOffer);return;}
        if(request.Action==ChapterDispatchAction.Compare)
        {
            var r=product.Ledger.Snapshot.runs.Find(x=>x.runId==request.ReceiptId)?.Receipt;
            if(r?.outcome!=DeliveryGrowthRunState.Completed||r.equipmentQuantity<=0||r.instanceId!=request.InstanceId||request.SlotId!=settings.slotId)return;
            CloseChapterDispatch();OpenBakeryGrowthHub(null);growthHub?.Screen.ShowReceiptEquipmentComparison(r.instanceId);return;
        }
        if(request.Action==ChapterDispatchAction.MaterialSource&&DeliverySealProductSettlement.Current.Text.items.Any(i=>i.displayId==request.ItemId))
        {chapterReceiptActivity=DeliverySealProductSettlement.Current.Text.offerId;ShowChapterOffer(chapterReceiptActivity);return;}
        if(request.Action==ChapterDispatchAction.MaterialSource&&RedeliveryProduct.Current.Text.items.Any(i=>i.displayId==request.ItemId))
        {ShowChapterOffer(RedeliveryProduct.Current.Text.offerId);return;}
        if(request.Action==ChapterDispatchAction.MaterialSource&&request.ItemId==settings.materialId)
        {CloseChapterDispatch();OpenBakeryGrowthHub(null);growthHub?.Screen.State.Navigate(DeliveryGrowthUIPage.Inventory,true);return;}
    }
}

