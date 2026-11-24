using System;
using System.Linq;
using UnityEngine;
using Delivery.Redelivery;
using Delivery.RecoveryExpedition.Product;
using Delivery.ChapterStages;

// Both bag and maintenance query this same projection. It never settles/restarts an expedition.
public static class DeliveryMaterialWalletProduct
{
    public static DeliveryMaterialWallet Current
    {
        get
        {
            var first = DeliveryBakeryGrowthProduct.Current;
            var wallet=new DeliveryMaterialWallet(first.Ledger, first.Settings, LoadCatalog(),
                () => ChapterStageProduct.Current.Writer.Snapshot,
                requestId => first.Session == null && !first.Blocked &&
                    (first.ReadUIContext()?.pending.All(p => p.action == DeliveryGrowthUIAction.Maintain && p.requestId == requestId.ToString("D")) ?? true) &&
                    !first.Ledger.Snapshot.runs.Exists(r => r.state == DeliveryGrowthRunState.Exploring || r.state == DeliveryGrowthRunState.Eligible) &&
                    ChapterStageProduct.Current.Session == null && !ChapterStageProduct.Current.Blocked &&
                    ChapterStageProduct.Current.InterruptedRunId == null &&
                    RedeliveryProduct.Current.Session == null && !RedeliveryProduct.Current.HasPending &&
                    RecoveryProductSettlement.Current.Session == null && !RecoveryProductSettlement.Current.HasPending &&
                    DeliverySealProductSettlement.Current.Session == null && !DeliverySealProductSettlement.Current.HasPending,
                () => RedeliveryProduct.Current.Snapshot,
                () => RecoveryProductSettlement.Current.Snapshot,
                () => DeliverySealProductSettlement.Current.Snapshot);
            wallet.maintenanceDebits=id=>DeliveryEquipmentProduct.CurrentOrNull?.MaintenanceDebit(id)??0;
            wallet.maintenanceFingerprint=()=>DeliveryEquipmentProduct.CurrentOrNull?.ProductionFingerprint??"";
            wallet.existingHandMaintenanceAllowed=()=>
            {
                var equipment=DeliveryEquipmentProduct.CurrentOrNull;var snapshot=first.Ledger.Snapshot;
                return equipment==null||(equipment.MaintenanceLevel(first.Settings.slotId,snapshot)==0&&equipment.Equipped(first.Settings.slotId,snapshot)==snapshot.equippedHandInstanceId);
            };
            return wallet;
        }
    }
    public static DeliveryMaterialCatalog LoadCatalog()
    {
        var asset = Resources.Load<TextAsset>("Delivery/Growth/Materials");
        if (asset == null) throw new ArgumentException("Missing Delivery/Growth/Materials.");
        var catalog = JsonUtility.FromJson<DeliveryMaterialCatalog>(asset.text);
        catalog.Validate(); return catalog;
    }
}


