using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public sealed class DeliveryEquipmentItem
{
    public string instanceId, definitionId, slotId, grantRequestId;
}
[Serializable] public sealed class DeliveryEquipmentSlot
{
    public string slotId, instanceId;
}
[Serializable] public sealed class DeliveryEquipmentOperation
{
    public string requestId, kind, slotId, instanceId;
    public long expectedRevision, committedRevision;
    public string[] itemIds;
}
[Serializable] public sealed class DeliveryEquipmentSnapshot
{
    public int schemaVersion;
    public string profileId, catalogId, catalogHash;
    public long revision;
    public List<DeliveryEquipmentItem> items=new();
    public List<DeliveryEquipmentSlot> equipped=new();
    public List<DeliveryEquipmentOperation> operations=new();
}

// Sidecar ownership and slot overrides. Never writes to the first-delivery ledger.
public sealed partial class DeliveryEquipmentContext
{
    [Serializable] sealed class Log
    {
        public int schemaVersion=1;
        public string profileId,catalogId,catalogHash;
        public List<Event> events=new();
    }
    [Serializable] sealed class Event
    {
        public string requestId,kind,slotId,instanceId,definitionId;
        public bool legacy;
        public long revision,expectedRevision;
        public List<DeliveryEquipmentItem> grants=new();
    }
    [Serializable] sealed class LegacyContract { public string equipmentId,slotId; }
    readonly IDeliveryProgressStore store;
    readonly DeliveryEquipmentCatalog catalog;
    readonly string catalogHash;
    public string ProfileId { get; }
    public DeliveryEquipmentCatalog Catalog=>Copy(catalog);
    public DeliveryEquipmentSnapshot Snapshot{get{using var transaction=DeliveryEquipmentWriteLock.Acquire(ProfileId);return Read(out _,out _);}}
    public bool Enabled=>Snapshot.items.Count>0;
    public bool Active=>Enabled;
    public DeliveryEquipmentContext(IDeliveryProgressStore store,DeliveryEquipmentCatalog catalog,string profile,
        IDeliveryProgressStore productionStore=null,DeliveryProductionEquipmentCatalog productionCatalog=null,Func<Guid,bool> canMaintain=null)
    {
        this.store=store??throw new ArgumentNullException(nameof(store));
        if(!GuidId(profile))throw new ArgumentException("Explicit nonempty equipment profile GUID required.");
        this.catalog=Copy(catalog??throw new ArgumentNullException(nameof(catalog)));this.catalog.Validate();ProfileId=profile;
        catalogHash=this.catalog.ContractHash();InitializeProduction(productionStore,productionCatalog,canMaintain);_=Read(out _,out _);
    }
    static T Copy<T>(T value) where T:class=>value==null?null:JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
    static bool GuidId(string id)=>Guid.TryParseExact(id,"D",out var value)&&value!=Guid.Empty;
    static string Request(Guid id)=>id==Guid.Empty?throw new ArgumentException("Nonempty equipment request GUID required."):id.ToString("D");
    void Slot(string slot){if(!catalog.slots.Any(s=>s.id==slot))throw new ArgumentException("Unknown equipment slot: "+slot);}
    bool LegacyDefinition(string id)=>id==catalog.legacyDefinition.id||Array.IndexOf(catalog.legacyDefinitionAliases,id)>=0;
    DeliveryEquipmentDefinition Definition(string id)=>catalog.definitions.SingleOrDefault(d=>d.id==id)??ProductionDefinition(id,1,"REM_COMMON");
    DeliveryEquipmentSnapshot Read(out string raw,out Log log)
    {
        raw=store.Read(); // Only null is absent. IO and corruption never become a fresh inventory.
        if(raw==null)log=new Log{profileId=ProfileId,catalogId=catalog.id,catalogHash=catalogHash};
        else
        {
            if(string.IsNullOrWhiteSpace(raw))throw new IOException("Empty equipment payload is not an absent store.");
            try{log=JsonUtility.FromJson<Log>(raw);}catch(Exception error){throw new IOException("Unreadable equipment payload.",error);}
        }
        return Replay(log);
    }
    DeliveryEquipmentSnapshot Replay(Log log)
    {
        if(log==null||log.schemaVersion!=1||log.profileId!=ProfileId||log.catalogId!=catalog.id||log.catalogHash!=catalogHash||log.events==null)
            throw new IOException("Foreign or incompatible equipment store.");
        var result=new DeliveryEquipmentSnapshot{schemaVersion=1,profileId=ProfileId,catalogId=catalog.id,catalogHash=catalogHash};
        foreach(var item in ProductionItems())result.items.Add(new DeliveryEquipmentItem{instanceId=item.instanceId,definitionId=item.definitionId,slotId=item.slotId,grantRequestId=item.requestId});
        var requests=new HashSet<string>(StringComparer.Ordinal);var instances=new HashSet<string>(result.items.Select(x=>x.instanceId),StringComparer.Ordinal);bool seeded=false;
        foreach(var entry in log.events)
        {
            if(entry==null||!GuidId(entry.requestId)||!requests.Add(entry.requestId)||entry.revision!=checked(result.revision+1)||entry.expectedRevision!=result.revision||entry.grants==null)
                throw new IOException("Invalid equipment operation order or request identity.");
            if(entry.kind=="seed")
            {
                if(seeded||entry.slotId!=""||entry.instanceId!=""||entry.definitionId!=""||entry.legacy||entry.grants.Count!=catalog.definitions.Length)
                    throw new IOException("Test grant must occur exactly once with the complete catalog.");
                var definitions=new HashSet<string>(StringComparer.Ordinal);
                foreach(var item in entry.grants)
                {
                    if(item==null||!GuidId(item.instanceId)||!instances.Add(item.instanceId)||item.grantRequestId!=entry.requestId||!definitions.Add(item.definitionId))throw new IOException("Invalid equipment grant instance.");
                    var definition=Definition(item.definitionId);if(item.slotId!=definition.slotId)throw new IOException("Equipment grant slot differs from its definition.");
                    result.items.Add(Copy(item));
                }
                if(!definitions.SetEquals(catalog.definitions.Select(d=>d.id)))throw new IOException("Equipment grant is incomplete.");
                seeded=true;
            }
            else if(entry.kind=="equip")
            {
                Slot(entry.slotId);
                if(entry.grants.Count!=0||entry.instanceId==null||entry.definitionId==null)throw new IOException("Invalid equipment change payload.");
                if(entry.instanceId.Length==0)
                {if(entry.definitionId.Length!=0||entry.legacy)throw new IOException("Unequip carries an item definition.");}
                else
                {
                    if(!GuidId(entry.instanceId))throw new IOException("Invalid equipped instance GUID.");
                    if(entry.legacy)
                    {if(entry.slotId!=catalog.legacyDefinition.slotId||!LegacyDefinition(entry.definitionId)||instances.Contains(entry.instanceId))throw new IOException("Invalid original equipment reference.");}
                    else
                    {
                        var item=result.items.SingleOrDefault(i=>i.instanceId==entry.instanceId);
                        if(item==null||item.slotId!=entry.slotId||item.definitionId!=entry.definitionId)throw new IOException("Equipped test item was not granted to this profile.");
                    }
                }
                var slot=result.equipped.SingleOrDefault(s=>s.slotId==entry.slotId);
                if(slot==null)result.equipped.Add(new DeliveryEquipmentSlot{slotId=entry.slotId,instanceId=entry.instanceId});else slot.instanceId=entry.instanceId;
            }
            else throw new IOException("Unknown equipment operation.");
            result.revision=entry.revision;
            result.operations.Add(new DeliveryEquipmentOperation{requestId=entry.requestId,kind=entry.kind,slotId=entry.slotId,instanceId=entry.instanceId,expectedRevision=entry.expectedRevision,committedRevision=entry.revision,itemIds=entry.grants.Select(i=>i.instanceId).ToArray()});
        }
        return result;
    }
    void Append(string raw,Log log,Event entry)
    {
        log.events.Add(entry);_=Replay(log);string next=JsonUtility.ToJson(log);
        store.CompareExchange(raw,next);
        if(store.Read()!=next)throw new IOException("Equipment commit is unconfirmed; query the same request.");
    }
    LegacyContract ValidateLegacy(DeliveryGrowthSnapshot legacy)
    {
        if(legacy==null||legacy.schemaVersion!=1||legacy.profileId!=ProfileId||legacy.equipment==null||string.IsNullOrWhiteSpace(legacy.contractJson)||string.IsNullOrWhiteSpace(legacy.contractHash))
            throw new InvalidOperationException("Same-profile validated first-delivery snapshot required.");
        if(DeliveryProgressStore.Hash(legacy.contractJson)!=legacy.contractHash)throw new InvalidOperationException("Original growth contract hash differs.");
        var identity=JsonUtility.FromJson<LegacyContract>(legacy.contractJson);
        if(identity==null||identity.slotId!=catalog.legacyDefinition.slotId||!LegacyDefinition(identity.equipmentId)||legacy.equipment.Any(i=>i==null||!GuidId(i.instanceId))||legacy.equipment.Select(i=>i.instanceId).Distinct(StringComparer.Ordinal).Count()!=legacy.equipment.Count)
            throw new InvalidOperationException("Unsupported or inconsistent original growth equipment.");
        return identity;
    }
    DeliveryEquipmentDefinition Resolve(DeliveryEquipmentSnapshot state,string id,DeliveryGrowthSnapshot legacy)
    {
        var owned=state.items.SingleOrDefault(i=>i.instanceId==id);
        if(owned!=null)
        {
            var projected=legacy.equipment.SingleOrDefault(i=>i.instanceId==id);
            if(projected!=null&&(projected.definitionId!=owned.definitionId||projected.slotId!=owned.slotId))
                throw new InvalidOperationException("Equipment instance collides with original ownership.");
            var production=ProductionItem(owned.instanceId);
            return production==null?Copy(Definition(owned.definitionId)):ProductionDefinition(production.definitionId,production.tier,production.rarityId);
        }
        var identity=ValidateLegacy(legacy);var original=legacy.equipment.SingleOrDefault(i=>i.instanceId==id);
        if(original==null||original.slotId!=identity.slotId||original.definitionId!=identity.equipmentId)throw new InvalidOperationException("Equipment instance is not owned in either approved inventory.");
        var value=Copy(catalog.legacyDefinition);value.id=original.definitionId;return value;
    }
    string Equipped(DeliveryEquipmentSnapshot state,string slotId,DeliveryGrowthSnapshot legacy)
    {
        Slot(slotId);var change=state.equipped.SingleOrDefault(e=>e.slotId==slotId);
        string id=change!=null?change.instanceId:slotId==catalog.legacyDefinition.slotId?legacy.equippedHandInstanceId:"";
        if(string.IsNullOrEmpty(id))return "";
        if(Resolve(state,id,legacy).slotId!=slotId)throw new InvalidOperationException("Equipped item belongs to another slot.");
        return id;
    }
    public DeliveryEquipmentOperation Receipt(Guid requestId)=>Copy(Snapshot.operations.SingleOrDefault(o=>o.requestId==Request(requestId))??production?.Operation(requestId));
    public DeliveryEquipmentOperation SeedTestSet(Guid request,DeliveryGrowthSnapshot legacy)
    {
        ValidateLegacy(legacy);string id=Request(request);var state=Read(out string raw,out var log);
        var prior=state.operations.SingleOrDefault(o=>o.requestId==id);
        if(prior!=null){if(prior.kind!="seed")throw new InvalidOperationException("Equipment request was used for another action.");return Copy(prior);}
        var seeded=state.operations.SingleOrDefault(o=>o.kind=="seed");if(seeded!=null)return Copy(seeded);
        if(!catalog.allowExplicitTestGrant)throw new InvalidOperationException("Explicit test equipment grant is disabled by data.");
        var entry=new Event{requestId=id,kind="seed",slotId="",instanceId="",definitionId="",expectedRevision=state.revision,revision=checked(state.revision+1)};
        var existing=new HashSet<string>(legacy.equipment.Select(i=>i.instanceId),StringComparer.Ordinal);
        foreach(var definition in catalog.definitions)
        {
            string instance;do{instance=Guid.NewGuid().ToString("D");}while(!existing.Add(instance));
            entry.grants.Add(new DeliveryEquipmentItem{instanceId=instance,definitionId=definition.id,slotId=definition.slotId,grantRequestId=id});
        }
        Append(raw,log,entry);return Receipt(request);
    }
    public DeliveryEquipmentOperation Equip(Guid request,string slotId,string instanceId,long expectedRevision,DeliveryGrowthSnapshot legacy)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(ProfileId);
        ValidateLegacy(legacy);Slot(slotId);string id=Request(request);instanceId=instanceId??"";
        var state=Read(out string raw,out var log);var prior=state.operations.SingleOrDefault(o=>o.requestId==id);
        if(prior!=null)
        {
            if(prior.kind!="equip"||prior.slotId!=slotId||prior.instanceId!=instanceId||prior.expectedRevision!=expectedRevision)throw new InvalidOperationException("Equipment request payload changed.");
            return Copy(prior);
        }
        if(expectedRevision!=state.revision)throw new InvalidOperationException("Equipment approval revision is stale.");
        var definition=instanceId.Length==0?null:Resolve(state,instanceId,legacy);
        if(definition!=null&&definition.slotId!=slotId)throw new InvalidOperationException("Equipment cannot be installed in this slot.");
        var entry=new Event{requestId=id,kind="equip",slotId=slotId,instanceId=instanceId,definitionId=definition?.id??"",legacy=definition!=null&&!state.items.Any(i=>i.instanceId==instanceId),expectedRevision=expectedRevision,revision=checked(state.revision+1)};
        Append(raw,log,entry);return Receipt(request);
    }
    public string Equipped(string slotId,DeliveryGrowthSnapshot legacy){ValidateLegacy(legacy);return Equipped(Snapshot,slotId,legacy);}
    public DeliveryEquipmentDefinition DefinitionFor(string instanceId,DeliveryGrowthSnapshot legacy)
    {ValidateLegacy(legacy);return string.IsNullOrEmpty(instanceId)?null:Resolve(Snapshot,instanceId,legacy);}
    public DeliveryGrowthSnapshot Merge(DeliveryGrowthSnapshot legacy)
    {
        ValidateLegacy(legacy);var state=Snapshot;var value=Copy(legacy);
        foreach(var item in state.items)
        {
            var present=value.equipment.SingleOrDefault(i=>i.instanceId==item.instanceId);
            if(present!=null){if(present.definitionId!=item.definitionId||present.slotId!=item.slotId)throw new InvalidOperationException("Equipment instance collision.");continue;}
            value.equipment.Add(new DeliveryGrowthEquipment{instanceId=item.instanceId,definitionId=item.definitionId,slotId=item.slotId,grantRunId=item.grantRequestId,recipeId="",recipeVersion=0});
        }
        value.equippedHandInstanceId=Equipped(state,catalog.legacyDefinition.slotId,legacy);return value;
    }
    public DeliveryEquipmentStats Stats(DeliveryGrowthSnapshot legacy,string previewInstanceId=null)
    {
        using var transaction=DeliveryEquipmentWriteLock.Acquire(ProfileId);
        ValidateLegacy(legacy);var state=Snapshot;DeliveryEquipmentDefinition preview=null;
        if(!string.IsNullOrEmpty(previewInstanceId))preview=Resolve(state,previewInstanceId,legacy);
        var result=new DeliveryEquipmentStats();
        foreach(var slot in catalog.slots)
        {
            string equipped=Equipped(state,slot.id,legacy);
            var definition=preview?.slotId==slot.id?preview:equipped.Length==0?null:Resolve(state,equipped,legacy);
            if(definition==null)continue;
            result.health=checked(result.health+definition.health);result.basicHp=checked(result.basicHp+definition.basicHp);
            result.guardHp=checked(result.guardHp+definition.guardHp);result.resendHp=checked(result.resendHp+definition.resendHp);
            AddMaintenanceStats(result,slot.id,legacy);
        }
        return result;
    }
}
