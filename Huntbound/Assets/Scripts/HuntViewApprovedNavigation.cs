using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class HuntView
{
    DeliveryGrowthUIContext approvedGrowthReturn;
    string approvedMaterialReturn;
    DeliveryGrowthUIPage approvedMaterialPage;
    DeliveryGrowthScreen approvedBoundGrowth;
    Action<DeliveryGrowthScreen> approvedGrowthAttached;
    Action<DeliveryGrowthScreen> approvedGrowthTrail;

    void InstallApprovedGrowthNavigation(VisualElement root)
    {
        approvedGrowthAttached=screen=>
        {
            if(this==null||screen.Root.parent!=root||ReferenceEquals(approvedBoundGrowth,screen))return;
            approvedBoundGrowth=screen;
            screen.MaterialCatalog=()=>ReadChapterProduct().Materials;
            screen.NavigationRequested+=id=>NavigateApprovedGrowth(screen,id);
            screen.Root.schedule.Execute(()=>{if(screen.Root.parent!=null)screen.State.Refresh();});
        };
        DeliveryGrowthScreen.Attached+=approvedGrowthAttached;
        root.RegisterCallback<DetachFromPanelEvent>(e=>{if(ReferenceEquals(e.target,root))DeliveryGrowthScreen.Attached-=approvedGrowthAttached;});
    }
    void NavigateApprovedGrowth(DeliveryGrowthScreen screen,string destination)
    {
        if(growthHub?.Screen!=screen||screen.State.Locked||screen.State.ReadFailed)return;
        string offer=null;
        if(destination.StartsWith("material:",StringComparison.Ordinal))
        {
            string id=destination.Substring("material:".Length);var item=ReadChapterProduct().Materials.FirstOrDefault(m=>m.Id==id);
            if(item==null||!item.SourceLinked)return;
            if(ApprovedMaterialOffer(id) is {} materialOffer)offer=materialOffer;
            else if(id==DeliveryBakeryGrowthProduct.Current.Settings.materialId)offer=DeliveryBakeryGrowthProduct.Current.Settings.activityId;
            else if(Delivery.Redelivery.RedeliveryProduct.Current.Text.items.Any(i=>i.displayId==id))offer=Delivery.Redelivery.RedeliveryProduct.Current.Text.offerId;
            else if(DeliverySealProductSettlement.Current.Text.items.Any(i=>i.displayId==id))offer=DeliverySealProductSettlement.Current.Text.offerId;
            else if(Delivery.RecoveryExpedition.Product.RecoveryProductSettlement.Current.Text.items.Any(i=>i.displayId==id))offer=Delivery.RecoveryExpedition.Product.RecoveryProductSettlement.Current.Text.offerId;
            else return;
        }
        else if(destination!="story-map")offer=destination;
        var context=screen.State.CaptureContext();string material=screen.SelectedMaterialId;var page=screen.MaterialsReturnPage;
        var trail=screen.CaptureNavigationTrail();
        if(!growthHub.TryClose())return;
        approvedGrowthReturn=context;approvedMaterialReturn=material;approvedMaterialPage=page;approvedGrowthTrail=trail;
        if(offer==Delivery.Redelivery.RedeliveryProduct.Current.Text.offerId)offer=Delivery.ChapterStages.ChapterStageProduct.Current.Text.stages[1].id;
        OpenPlayerChapter(offer);
    }
    void RestoreApprovedGrowthNavigation()
    {
        if(approvedGrowthReturn==null)return;
        var context=approvedGrowthReturn;approvedGrowthReturn=null;
        OpenBakeryGrowthHub(Guid.TryParse(context.rewardRunId, out var receiptRun) ? receiptRun : null);
        if(growthHub==null||growthHub.Screen.State.Locked||growthHub.Screen.State.ReadFailed)return;
        growthHub.Screen.SelectedMaterialId=approvedMaterialReturn;growthHub.Screen.MaterialsReturnPage=approvedMaterialPage;
        if(!string.IsNullOrWhiteSpace(context.selectedInstanceId))growthHub.Screen.State.Select(context.selectedInstanceId);
        growthHub.Screen.State.Navigate(context.page,context.materials);
        approvedGrowthTrail?.Invoke(growthHub.Screen);approvedGrowthTrail=null;
    }
    void ForgetApprovedGrowthNavigation()
    {
        approvedGrowthReturn=null;approvedMaterialReturn=null;approvedGrowthTrail=null;
    }
}
