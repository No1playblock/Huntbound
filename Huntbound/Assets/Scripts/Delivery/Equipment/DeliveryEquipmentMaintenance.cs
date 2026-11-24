using System;
using System.Linq;
using UnityEngine;

public sealed partial class DeliveryEquipmentContext
{
    DeliveryProductionEquipmentLedger production;
    DeliveryProductionEquipmentCatalog productionCatalog;
    Func<Guid,bool> maintenanceGate;
    internal Func<DeliveryMaterialWalletSnapshot> currentMaintenanceWallet;
    void InitializeProduction(IDeliveryProgressStore store,DeliveryProductionEquipmentCatalog data,Func<Guid,bool> gate)
    {
        if(store==null&&data==null)return;
        if(store==null||data==null)throw new ArgumentException("Production equipment requires both store and catalog.");
        productionCatalog=Copy(data);productionCatalog.Validate();production=new DeliveryProductionEquipmentLedger(store,productionCatalog,ProfileId);
        maintenanceGate=gate??(_=>true);
    }
    public DeliveryProductionEquipmentCatalog ProductionCatalog=>productionCatalog==null?null:Copy(productionCatalog);
    public int MaximumMaintenanceLevel=>productionCatalog?.maximumLevel??1;
    public long ProductionRevision=>production?.Revision??0;
    public string ProductionFingerprint=>production?.Fingerprint??"";
    public long MaintenanceDebit(string id)=>production?.Debit(id)??0;
    DeliveryProductionEquipmentItem[] ProductionItems()=>production?.Items??Array.Empty<DeliveryProductionEquipmentItem>();
    DeliveryProductionEquipmentItem ProductionItem(string id)=>ProductionItems().SingleOrDefault(x=>x.instanceId==id);
    DeliveryEquipmentDefinition ProductionDefinition(string id,int tier,string rarityId)
    {
        if(productionCatalog==null)throw new ArgumentException("Unknown equipment definition.");
        var d=productionCatalog.definitions.SingleOrDefault(x=>x.id==id)??throw new ArgumentException("Unknown production definition.");
        var r=productionCatalog.rarities.SingleOrDefault(x=>x.id==rarityId)??throw new ArgumentException("Unknown production rarity.");
        if(tier<1||tier>3)throw new ArgumentException("Equipment tier is outside supported chapters.");
        int Scale(int value)=>checked((int)(checked((long)value*tier*r.percent)/100));
        return new DeliveryEquipmentDefinition{id=d.id,name=d.name+" · "+tier+"등급 · "+r.name,slotId=d.slotId,slotName=catalog.slots.Single(x=>x.id==d.slotId).name,iconResource=d.iconResource,testMarker="",health=Scale(d.health),basicHp=checked(Scale(d.basicHp)+(d.slotId=="REM_HAND"?checked(productionCatalog.weaponTierBonus*(tier-1)):0)),guardHp=Scale(d.guardHp),resendHp=Scale(d.resendHp)};
    }
    public int MaintenanceLevel(string slotId,DeliveryGrowthSnapshot legacy)
    {ValidateLegacy(legacy);Slot(slotId);return Math.Max(slotId==catalog.legacyDefinition.slotId?legacy.handMaintenanceLevel:0,production?.Level(slotId)??0);}
    public DeliveryEquipmentStats MaintenanceBonus(string slotId,int level)
    {
        if(level<0||level>MaximumMaintenanceLevel)throw new ArgumentException("Invalid preview maintenance level.");
        var rule=productionCatalog?.maintenance.SingleOrDefault(x=>x.slotId==slotId)??throw new ArgumentException("Slot has no maintenance rule.");
        return new DeliveryEquipmentStats{health=checked(rule.healthPerLevel*level),basicHp=checked(rule.basicPerLevel*level),guardHp=checked(rule.guardPerLevel*level)};
    }
    void AddMaintenanceStats(DeliveryEquipmentStats stats,string slot,DeliveryGrowthSnapshot legacy)
    {
        int level=MaintenanceLevel(slot,legacy);
        var rule=productionCatalog?.maintenance.SingleOrDefault(x=>x.slotId==slot);
        if(rule!=null)
        {stats.health=checked(stats.health+rule.healthPerLevel*level);stats.basicHp=checked(stats.basicHp+rule.basicPerLevel*level);stats.guardHp=checked(stats.guardHp+rule.guardPerLevel*level);}
    }
    public DeliveryEquipmentMaintenanceCost CostFor(string slotId,int targetLevel)=>productionCatalog?.Cost(slotId,targetLevel)??throw new InvalidOperationException("Production maintenance is unavailable.");
    public DeliveryEquipmentMaintenanceReceipt MaintenanceReceipt(Guid requestId)=>production?.Receipt(requestId);
    public DeliveryEquipmentMaintenanceApproval PrepareMaintenance(Guid request,string slotId,DeliveryGrowthSnapshot legacy,DeliveryMaterialWalletSnapshot wallet)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(ProfileId);
        wallet=currentMaintenanceWallet?.Invoke()??wallet;
        if(request==Guid.Empty||production==null||wallet==null||wallet.ProfileId!=ProfileId)throw new ArgumentException("Explicit same-profile maintenance inputs required.");
        ValidateLegacy(legacy);if(!maintenanceGate(Guid.Empty))throw new InvalidOperationException("Resolve expeditions or pending saves before maintenance.");
        var state=Snapshot;string instance=Equipped(state,slotId,legacy);if(string.IsNullOrEmpty(instance))throw new InvalidOperationException("Equip this slot before maintenance.");
        int current=MaintenanceLevel(slotId,legacy);
        if(slotId==catalog.legacyDefinition.slotId&&current==0&&ProductionItem(instance)==null&&legacy.equipment.Any(x=>x.instanceId==instance&&x.definitionId==catalog.legacyDefinition.id))throw new InvalidOperationException("Use the preserved first-delivery maintenance recipe.");
        var cost=CostFor(slotId,checked(current+1));
        var approval=new DeliveryEquipmentMaintenanceApproval{profileId=ProfileId,requestId=request.ToString("D"),slotId=slotId,instanceId=instance,expectedLevel=current,targetLevel=current+1,expectedRevision=state.revision,productionRevision=production.Revision,legacyRevision=legacy.revision,walletFingerprint=wallet.Fingerprint,recipeHash=productionCatalog.Hash(),commonBefore=wallet.Balance(DeliveryMaterialWallet.MaintenancePart),specialBefore=wallet.Balance(cost.specialId),commonCost=cost.commonCost,specialCost=cost.specialCost,specialId=cost.specialId};
        if(approval.commonBefore<approval.commonCost||approval.specialBefore<approval.specialCost)throw new InvalidOperationException("Insufficient maintenance materials.");
        return approval;
    }
    public DeliveryEquipmentMaintenanceReceipt Maintain(DeliveryEquipmentMaintenanceApproval approval,DeliveryGrowthSnapshot legacy,DeliveryMaterialWalletSnapshot wallet)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(ProfileId);
        if(approval==null||approval.profileId!=ProfileId||!Guid.TryParseExact(approval.requestId,"D",out var request)||request==Guid.Empty||production==null)throw new ArgumentException("Invalid maintenance approval.");
        var prior=production.Receipt(request);if(prior!=null)return production.Maintain(approval);
        wallet=currentMaintenanceWallet?.Invoke()??wallet;
        ValidateLegacy(legacy);
        if(approval.slotId==catalog.legacyDefinition.slotId&&approval.expectedLevel==0&&ProductionItem(approval.instanceId)==null&&legacy.equipment.Any(x=>x.instanceId==approval.instanceId&&x.definitionId==catalog.legacyDefinition.id))throw new InvalidOperationException("The original first hand must use its preserved recipe.");
        if(wallet==null||wallet.ProfileId!=ProfileId||!maintenanceGate(request)||wallet.Fingerprint!=approval.walletFingerprint||wallet.Balance(DeliveryMaterialWallet.MaintenancePart)!=approval.commonBefore||wallet.Balance(approval.specialId)!=approval.specialBefore||legacy.revision!=approval.legacyRevision||Snapshot.revision!=approval.expectedRevision||production.Revision!=approval.productionRevision||Equipped(approval.slotId,legacy)!=approval.instanceId||MaintenanceLevel(approval.slotId,legacy)!=approval.expectedLevel)
            throw new InvalidOperationException("Maintenance inputs changed; review again without spending.");
        return production.Maintain(approval);
    }
    public DeliveryEquipmentOperation GrantProduction(Guid request,string sourceReceiptId,int tier,string rarityId,string definitionId,DeliveryGrowthSnapshot legacy)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(ProfileId);
        ValidateLegacy(legacy);if(production==null)throw new InvalidOperationException("Production equipment is unavailable.");
        var receipt=production.Grant(request,sourceReceiptId,tier,rarityId,definitionId);
        if(legacy.equipment.Any(x=>x.instanceId==receipt.instanceId))throw new InvalidOperationException("New equipment collides with legacy ownership.");
        return receipt;
    }
}
