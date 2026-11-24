using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryGrowthScreen
{
    public static event Action<DeliveryGrowthScreen> Attached;
    public event Action<string> NavigationRequested;
    public Func<IReadOnlyList<ChapterDispatchItem>> MaterialCatalog { get; set; }
    // Product hosts opt in to the same pooled balance used by the material bag.
    // Approval, affordability and the one-time V1 debit remain owned by State.
    public Func<long> MaterialBalanceQuery { get; set; }
    public DeliveryGrowthUIPage MaterialsReturnPage { get; set; }=DeliveryGrowthUIPage.Inventory;
    string selectedMaterialId="";
    readonly HashSet<string> celebrated=new();
    public string SelectedMaterialId { get=>selectedMaterialId; set { selectedMaterialId=value??"";if(!disposed&&State?.Context.materials==true)Render(); } }

    void NavigateOutside(string id)
    {
        if(disposed||State.Locked||State.ReadFailed)return;
        if(NavigationRequested!=null)NavigationRequested(id);else status.text=T("navigationUnavailable");
    }
    VisualElement V3Panel(VisualElement parent,string name,string asset,string css)
    {var panel=Box(parent,css);panel.name=name;DeliveryUiKit.Apply(panel,asset);return panel;}
    static string V3Icon(string key)=>key switch
    {"parts"=>"int076-materials-part","alloy"=>"material-postmark-alloy","fabric"=>"material-reinforcement-fabric","residue"=>"material-seal-residue","retrieval-pole"=>"equipment-retrieval-pole",_=>"icon-info"};
    Image V3Picture(VisualElement parent,string asset,string name,string css)
    {var picture=DeliveryUiKit.Image(asset,name);picture.AddToClassList(css);picture.pickingMode=PickingMode.Ignore;parent.Add(picture);return picture;}
    Button V3Action(VisualElement parent,string key,string name,Action action,bool enabled=true,bool primary=false)
        =>Button(parent,key,name,action,enabled,primary);
    void OpenMaterials()
    {
        if(State.Context.page is DeliveryGrowthUIPage.Maintenance or DeliveryGrowthUIPage.Confirm)MaterialsReturnPage=DeliveryGrowthUIPage.Maintenance;
        State.Navigate(DeliveryGrowthUIPage.Inventory,true);
    }
    void V3Inventory()
    {
        if (!State.Context.materials)
        {
            DrawInventoryMarkup();
            return;
        }
        InventoryReferenceTabs();
        V3Materials();
    }
    IReadOnlyList<ChapterDispatchItem> ReadMaterials()
    {
        if(MaterialCatalog!=null)return MaterialCatalog()??throw new IOException("Missing material catalog response.");
        return new[]{new ChapterDispatchItem(State.Settings.materialId,T("part"),"parts",State.Snapshot.materialBalance,T("source"))};
    }
    long ReadMaintenanceBalance() => MaterialBalanceQuery?.Invoke() ?? State.ReadMaintenanceBalance();
    void V3Materials() => DrawMaterials03();
    void V3Settlement()
    {
        var receipt=State.Reward;
        if (receipt != null)
        {
            DrawConfirmedReceipt(receipt);
            return;
        }
        var columns=Box(body,"ux29-receipt-columns");
        var card=V3Panel(columns,"growthSettlementCard","ux29-growth-receipt-paper","v3-receipt-card");
        V3Picture(card,"ux29-growth-receipt-clip",null,"ux29-receipt-clip-left");
        V3Picture(card,"ux29-growth-receipt-clip",null,"ux29-receipt-clip-right");
        var next=V3Panel(columns,"growthReceiptActions","ux29-growth-receipt-actions-panel","ux29-receipt-actions");
        Copy(next,T("receiptNext"),"ux29-receipt-action-heading");
        var run=State.Snapshot.runs.Find(r=>r.runId==State.Context.rewardRunId);
        Copy(card,T(run?.state==DeliveryGrowthRunState.Eligible?"eligible":"noReward"),"v3-section-heading");
        if(run?.state==DeliveryGrowthRunState.Eligible)V3Action(next,"complete","growthPrimary",State.Complete,true,true);
        V3Action(next,"storyMap","growthStoryMap",()=>NavigateOutside("story-map"));
    }
    void DrawConfirmedReceipt(DeliveryGrowthReceipt receipt)
    {
        bool equipmentOwned = HandItem(receipt.instanceId) != null;
        var view = new DeliveryReceipt04(false, T("settlement"), T("receiptFirstRoute"),
            T(receipt.firstGrant ? "receiptIssued" : "receiptRecorded"),
            T(receipt.equipmentQuantity > 0 || receipt.materialDelta > 0 || receipt.repeatMaterialDelta > 0 ? "receiptRewards" : "receiptNoNewItems"));
        if (receipt.equipmentQuantity > 0)
            view.Reward("growthReceiptGear", "equipment-retrieval-pole", T("postmark"), receipt.equipmentQuantity,
                equipmentOwned ? () => ShowReceiptEquipmentComparison(receipt.instanceId) : null);
        if (receipt.materialDelta > 0 || receipt.repeatMaterialDelta > 0)
            view.Reward("growthReceiptMaterial", "int076-materials-part", T("part"), checked(receipt.materialDelta+receipt.repeatMaterialDelta), () =>
            {
                selectedMaterialId = DeliveryMaterialWallet.MaintenancePart;
                MaterialsReturnPage = DeliveryGrowthUIPage.Settlement;
                State.Navigate(DeliveryGrowthUIPage.Inventory, true);
            });
        view.ActionButton("growthStoryMap", T("storyMap"), "ux29-inventory-button-upgrade",
            equipmentOwned ? "route-first" : "route-repeat", () => NavigateOutside("story-map"), "int076-receipt-icon-route-truck");
        if (equipmentOwned)
            view.ActionButton("growthReceiptUpgrade", T("preview"), "ux29-inventory-button-swap", "upgrade", () =>
            {
                State.Select(receipt.instanceId);
                State.Navigate(DeliveryGrowthUIPage.Maintenance);
            }, "int076-receipt-receipt-tools");
        view.ActionButton("growthClose", T("close"), "ux29-inventory-button-back", "close", () => TryClose());
        Root.Add(view);
        panel.style.display = DisplayStyle.None;
        Celebrate(view.Q("growthSettlementCard"), "receipt:" + receipt.runId);
    }
    void V3Maintenance() => DrawWorkbench();
    void V3Pending() => DrawGrowthWait();
    void V3ReadFailure()
    {
        if (Root.ClassListContains("growth-common-wait")) { DrawGrowthWait(); return; }
        var card=V3Panel(body,"growthReadFailure","ux29-combat-notice-panel","v3-pending-panel");
        V3Picture(card,"icon-warning",null,"v3-pending-icon");Copy(card,T("readError"),"v3-section-heading");
    }
    void Celebrate(VisualElement parent,string identity)
    {
        if(!celebrated.Add(identity))return;
        DeliveryUiKit.Pulse(parent);
    }
}
