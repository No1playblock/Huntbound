using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public sealed class DeliveryProductionEquipmentDefinition
{
    public string id,name,slotId,iconResource;
    public int health,basicHp,guardHp,resendHp;
}
[Serializable] public sealed class DeliveryEquipmentRarity { public string id,name; public int percent,dropWeight; }
[Serializable] public sealed class DeliveryEquipmentMaintenanceRule
{
    public string slotId,specialId;
    public int healthPerLevel,basicPerLevel,guardPerLevel;
}
[Serializable] public sealed class DeliveryProductionEquipmentCatalog
{
    public int schemaVersion,maximumLevel,weaponTierBonus;
    public string id;
    public int[] commonCosts,specialCosts;
    public DeliveryProductionEquipmentDefinition[] definitions;
    public DeliveryEquipmentRarity[] rarities;
    public DeliveryEquipmentMaintenanceRule[] maintenance;
    public static DeliveryProductionEquipmentCatalog Load()
    {
        var asset=Resources.Load<TextAsset>("Delivery/Equipment/ProductionEquipmentCatalog");
        if(asset==null)throw new ArgumentException("Missing Delivery/Equipment/ProductionEquipmentCatalog.");
        var value=JsonUtility.FromJson<DeliveryProductionEquipmentCatalog>(asset.text);value?.Validate();
        return value??throw new ArgumentException("Invalid production equipment catalog.");
    }
    public void Validate()
    {
        if(schemaVersion!=1||string.IsNullOrWhiteSpace(id)||maximumLevel<1||weaponTierBonus<0||commonCosts?.Length!=maximumLevel+1||specialCosts?.Length!=maximumLevel+1||definitions==null||definitions.Length!=14||rarities?.Length!=3||maintenance?.Length!=3)
            throw new ArgumentException("Invalid production equipment catalog contract.");
        if(commonCosts[0]!=0||specialCosts[0]!=0||commonCosts.Skip(1).Any(x=>x<=0)||specialCosts.Skip(1).Any(x=>x<=0))throw new ArgumentException("Invalid maintenance costs.");
        var slots=new HashSet<string>(new[]{"REM_HAND","REM_VEST","REM_GLOVES"},StringComparer.Ordinal);
        if(maintenance.Any(x=>x==null||string.IsNullOrWhiteSpace(x.specialId)||x.healthPerLevel<0||x.basicPerLevel<0||x.guardPerLevel<0)||!slots.SetEquals(maintenance.Select(x=>x.slotId)))throw new ArgumentException("Invalid maintenance slots.");
        if(definitions.Any(x=>x==null||string.IsNullOrWhiteSpace(x.id)||string.IsNullOrWhiteSpace(x.name)||!slots.Contains(x.slotId)||string.IsNullOrWhiteSpace(x.iconResource)||x.health<0||x.basicHp<0||x.guardHp<0||x.resendHp<0)||definitions.Select(x=>x.id).Distinct(StringComparer.Ordinal).Count()!=definitions.Length)throw new ArgumentException("Invalid production definitions.");
        if(rarities.Any(x=>x==null||string.IsNullOrWhiteSpace(x.id)||string.IsNullOrWhiteSpace(x.name)||x.percent<100||x.dropWeight<=0)||rarities.Sum(x=>x.dropWeight)!=10000||rarities.Select(x=>x.id).Distinct(StringComparer.Ordinal).Count()!=rarities.Length)throw new ArgumentException("Invalid production rarities.");
    }
    public string Hash(){Validate();return DeliveryProgressStore.Hash(JsonUtility.ToJson(this));}
    public DeliveryEquipmentMaintenanceCost Cost(string slot,int target)
    {
        var rule=maintenance.SingleOrDefault(x=>x.slotId==slot)??throw new ArgumentException("This slot has no maintenance recipe.");
        if(target<1||target>maximumLevel)throw new ArgumentException("Maintenance level is outside the catalog.");
        return new DeliveryEquipmentMaintenanceCost{commonCost=commonCosts[target],specialCost=specialCosts[target],specialId=rule.specialId};
    }
}
[Serializable] public sealed class DeliveryEquipmentMaintenanceCost { public int commonCost,specialCost; public string specialId; }
[Serializable] public sealed class DeliveryEquipmentMaintenanceApproval
{
    public string profileId,requestId,slotId,instanceId,walletFingerprint,recipeHash,specialId;
    public int expectedLevel,targetLevel,commonCost,specialCost;
    public long expectedRevision,productionRevision,legacyRevision,commonBefore,specialBefore;
}
[Serializable] public sealed class DeliveryEquipmentMaintenanceReceipt
{
    public string requestId,slotId,instanceId,specialId;
    public int previousLevel,level,commonCost,specialCost;
    public long commonAfter,specialAfter,committedRevision;
}
[Serializable] public sealed class DeliveryProductionEquipmentItem
{
    public string instanceId,definitionId,slotId,requestId,sourceReceiptId,rarityId;
    public int tier;
}
[Serializable] public sealed class DeliveryProductionEquipmentEvent
{
    public string kind,requestId;
    public long expectedRevision,revision;
    // JsonUtility normalizes inline null classes to default objects. Explicit
    // zero/one arrays preserve the event union on native serialization/reload.
    public List<DeliveryProductionEquipmentItem> grants=new();
    public List<DeliveryEquipmentMaintenanceApproval> approvals=new();
    public DeliveryProductionEquipmentItem grant {get=>grants==null||grants.Count==0?null:grants[0];set{grants=new();if(value!=null)grants.Add(value);}}
    public DeliveryEquipmentMaintenanceApproval approval {get=>approvals==null||approvals.Count==0?null:approvals[0];set{approvals=new();if(value!=null)approvals.Add(value);}}
}
[Serializable] public sealed class DeliveryProductionEquipmentLog
{
    public int schemaVersion=1;
    public string profileId,catalogId,catalogHash;
    public List<DeliveryProductionEquipmentEvent> events=new();
}

// Only the new sidecar is written: all specialty/common debits and stage changes
// are a single CAS. Existing payout ledgers and original equipment remain untouched.
public sealed class DeliveryProductionEquipmentLedger
{
    readonly IDeliveryProgressStore store;
    readonly DeliveryProductionEquipmentCatalog catalog;
    readonly string profile,hash;
    public DeliveryProductionEquipmentLedger(IDeliveryProgressStore store,DeliveryProductionEquipmentCatalog catalog,string profile)
    {
        this.store=store??throw new ArgumentNullException(nameof(store));this.catalog=Copy(catalog);this.catalog.Validate();
        if(!Id(profile))throw new ArgumentException("Production equipment requires an explicit profile.");
        this.profile=profile;hash=this.catalog.Hash();Read(out _);
    }
    static bool Id(string id)=>Guid.TryParseExact(id,"D",out var value)&&value!=Guid.Empty;
    static T Copy<T>(T x)=>JsonUtility.FromJson<T>(JsonUtility.ToJson(x));
    static string Req(Guid id)=>id==Guid.Empty?throw new ArgumentException("Nonempty request required."):id.ToString("D");
    DeliveryProductionEquipmentLog Read(out string raw)
    {
        raw=store.Read();DeliveryProductionEquipmentLog value;
        if(raw==null)value=new DeliveryProductionEquipmentLog{profileId=profile,catalogId=catalog.id,catalogHash=hash};
        else
        {
            if(string.IsNullOrWhiteSpace(raw))throw new IOException("Empty production equipment store.");
            try{value=JsonUtility.FromJson<DeliveryProductionEquipmentLog>(raw);}catch(Exception e){throw new IOException("Unreadable production equipment store.",e);}
        }
        if(value==null||value.schemaVersion!=1||value.profileId!=profile||value.catalogId!=catalog.id||value.catalogHash!=hash||value.events==null)throw new IOException("Foreign or incompatible production equipment store.");
        var requests=new HashSet<string>(StringComparer.Ordinal);var sources=new HashSet<string>(StringComparer.Ordinal);var instances=new HashSet<string>(StringComparer.Ordinal);var stages=new Dictionary<string,int>(StringComparer.Ordinal);
        long revision=0;
        foreach(var e in value.events)
        {
            if(e==null||e.grants==null||e.approvals==null||e.grants.Count>1||e.approvals.Count>1||!Id(e.requestId)||!requests.Add(e.requestId)||e.expectedRevision!=revision||e.revision!=checked(revision+1))throw new IOException("Invalid production equipment revision/request.");
            if(e.kind=="grant")
            {
                var g=e.grant;
                if(e.approval!=null||g==null||g.requestId!=e.requestId||!Id(g.instanceId)||!instances.Add(g.instanceId)||string.IsNullOrWhiteSpace(g.sourceReceiptId)||!sources.Add(g.sourceReceiptId)||g.tier<1||g.tier>3||!catalog.rarities.Any(x=>x.id==g.rarityId)||!catalog.definitions.Any(x=>x.id==g.definitionId&&x.slotId==g.slotId))throw new IOException("Invalid production equipment grant.");
            }
            else if(e.kind=="maintain")
            {
                var a=e.approval;
                if(e.grant!=null||a==null||a.profileId!=profile||a.requestId!=e.requestId||a.productionRevision!=e.expectedRevision||!Id(a.instanceId)||string.IsNullOrWhiteSpace(a.walletFingerprint)||a.recipeHash!=hash||a.targetLevel!=a.expectedLevel+1||a.expectedLevel<0||a.expectedRevision<0||a.legacyRevision<0)throw new IOException("Invalid maintenance receipt.");
                var cost=catalog.Cost(a.slotId,a.targetLevel);
                int previous=stages.TryGetValue(a.slotId,out var level)?level:0;
                // The pre-existing first-delivery hand +1 is a read-only base.
                if(a.expectedLevel!=previous&&!(a.slotId=="REM_HAND"&&previous==0&&a.expectedLevel==1))throw new IOException("Maintenance stage history is discontinuous.");
                if(a.commonCost!=cost.commonCost||a.specialCost!=cost.specialCost||a.specialId!=cost.specialId||a.commonBefore<a.commonCost||a.specialBefore<a.specialCost)throw new IOException("Invalid maintenance debit.");
                stages[a.slotId]=a.targetLevel;
            }
            else throw new IOException("Unknown production equipment event.");
            revision=e.revision;
        }
        return value;
    }
    public long Revision=>Read(out _).events.Count;
    public string Fingerprint=>DeliveryProgressStore.Hash(JsonUtility.ToJson(Read(out _)));
    public DeliveryProductionEquipmentItem[] Items=>Read(out _).events.Where(x=>x.kind=="grant").Select(x=>Copy(x.grant)).ToArray();
    public long Debit(string id)=>Read(out _).events.Where(x=>x.kind=="maintain").Sum(x=>id==DeliveryMaterialWallet.MaintenancePart?(long)x.approval.commonCost:id==x.approval.specialId?x.approval.specialCost:0);
    public int Level(string slot)=>Read(out _).events.Where(x=>x.kind=="maintain"&&x.approval.slotId==slot).Select(x=>x.approval.targetLevel).DefaultIfEmpty(0).Max();
    public DeliveryEquipmentMaintenanceReceipt Receipt(Guid id)
    {
        var e=Read(out _).events.SingleOrDefault(x=>x.requestId==Req(id));
        if(e==null)return null;
        if(e.kind!="maintain")throw new InvalidOperationException("Request ID belongs to another action.");
        return Receipt(e);
    }
    public DeliveryEquipmentOperation Operation(Guid id)
    {var e=Read(out _).events.SingleOrDefault(x=>x.requestId==Req(id));return e?.kind=="grant"?GrantReceipt(e):null;}
    DeliveryEquipmentMaintenanceReceipt Receipt(DeliveryProductionEquipmentEvent e)=>new(){requestId=e.requestId,slotId=e.approval.slotId,instanceId=e.approval.instanceId,previousLevel=e.approval.expectedLevel,level=e.approval.targetLevel,commonCost=e.approval.commonCost,specialCost=e.approval.specialCost,specialId=e.approval.specialId,commonAfter=e.approval.commonBefore-e.approval.commonCost,specialAfter=e.approval.specialBefore-e.approval.specialCost,committedRevision=e.revision};
    void Append(string raw,DeliveryProductionEquipmentLog log,DeliveryProductionEquipmentEvent e)
    {
        log.events.Add(e);string next=JsonUtility.ToJson(log);
        // Replay before committing; a malformed writer cannot create a partial debit.
        var check=new MemoryCheckStore(next);_=new DeliveryProductionEquipmentLedger(check,catalog,profile);
        store.CompareExchange(raw,next);if(store.Read()!=next)throw new IOException("Production equipment save unconfirmed; query the same request.");
    }
    sealed class MemoryCheckStore:IDeliveryProgressStore
    {
        readonly string value;public MemoryCheckStore(string value){this.value=value;}public string Read()=>value;
        public void CompareExchange(string expected,string next)=>throw new NotSupportedException();
    }
    public DeliveryEquipmentMaintenanceReceipt Maintain(DeliveryEquipmentMaintenanceApproval approval)
    {
        if(approval==null||!Id(approval.requestId))throw new ArgumentException("Invalid maintenance approval.");
        var log=Read(out string raw);var prior=log.events.SingleOrDefault(x=>x.requestId==approval.requestId);
        if(prior!=null)
        {if(prior.kind!="maintain"||JsonUtility.ToJson(prior.approval)!=JsonUtility.ToJson(approval))throw new InvalidOperationException("Maintenance request changed.");return Receipt(prior);}
        if(approval.productionRevision!=log.events.Count)throw new InvalidOperationException("Maintenance approval is stale.");
        var entry=new DeliveryProductionEquipmentEvent{kind="maintain",requestId=approval.requestId,expectedRevision=log.events.Count,revision=checked(log.events.Count+1L),approval=Copy(approval)};
        Append(raw,log,entry);return Receipt(entry);
    }
    public DeliveryEquipmentOperation Grant(Guid request,string source,int tier,string rarity,string definition)
    {
        string id=Req(request);var log=Read(out string raw);var prior=log.events.SingleOrDefault(x=>x.requestId==id||x.kind=="grant"&&x.grant.sourceReceiptId==source);
        if(prior!=null)
        {if(prior.kind!="grant"||prior.grant.sourceReceiptId!=source||prior.grant.tier!=tier||prior.grant.rarityId!=rarity||prior.grant.definitionId!=definition)throw new InvalidOperationException("Grant source or request changed.");return GrantReceipt(prior);}
        var d=catalog.definitions.SingleOrDefault(x=>x.id==definition)??throw new ArgumentException("Unknown production equipment.");
        var e=new DeliveryProductionEquipmentEvent{kind="grant",requestId=id,expectedRevision=log.events.Count,revision=checked(log.events.Count+1L),grant=new DeliveryProductionEquipmentItem{requestId=id,sourceReceiptId=source,instanceId=Guid.NewGuid().ToString("D"),definitionId=d.id,slotId=d.slotId,tier=tier,rarityId=rarity}};
        Append(raw,log,e);return GrantReceipt(e);
    }
    static DeliveryEquipmentOperation GrantReceipt(DeliveryProductionEquipmentEvent e)=>new(){requestId=e.requestId,kind="production-grant",slotId=e.grant.slotId,instanceId=e.grant.instanceId,expectedRevision=e.expectedRevision,committedRevision=e.revision,itemIds=new[]{e.grant.instanceId}};
}
