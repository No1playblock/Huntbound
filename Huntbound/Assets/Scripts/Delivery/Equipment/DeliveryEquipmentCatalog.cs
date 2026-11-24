using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable] public sealed class DeliveryEquipmentSlotDefinition { public string id, name; }
[Serializable] public sealed class DeliveryEquipmentDefinition
{
    public string id, name, slotId, slotName, iconResource, testMarker;
    public int health, basicHp, guardHp, resendHp;
}
[Serializable] public sealed class DeliveryEquipmentStats
{
    public int health, basicHp, guardHp, resendHp;
    public DeliveryEquipmentStats Copy() => new() { health=health, basicHp=basicHp, guardHp=guardHp, resendHp=resendHp };
}
[Serializable] public sealed class DeliveryEquipmentCatalog
{
    public int schemaVersion;
    public string id, seedId;
    public bool allowExplicitTestGrant;
    public DeliveryEquipmentSlotDefinition[] slots;
    public DeliveryEquipmentDefinition[] definitions;
    public DeliveryEquipmentDefinition legacyDefinition;
    public string[] legacyDefinitionAliases;
    public static DeliveryEquipmentCatalog Load()
    {
        var asset=Resources.Load<TextAsset>("Delivery/Equipment/EquipmentTestCatalog");
        if(asset==null)throw new ArgumentException("Missing Delivery/Equipment/EquipmentTestCatalog.");
        var value=JsonUtility.FromJson<DeliveryEquipmentCatalog>(asset.text);value?.Validate();
        return value??throw new ArgumentException("Invalid equipment catalog.");
    }
    public void Validate()
    {
        if(schemaVersion!=1||string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(seedId)||slots?.Length!=4||definitions?.Length!=8||legacyDefinition==null||legacyDefinitionAliases==null)
            throw new ArgumentException("Invalid four-slot test equipment catalog.");
        var required=new HashSet<string>(new[]{"REM_HAND","REM_VEST","REM_GLOVES","REM_ACCESSORY"},StringComparer.Ordinal);
        if(slots.Any(s=>s==null||string.IsNullOrWhiteSpace(s.name))||!required.SetEquals(slots.Select(s=>s.id))||slots.Select(s=>s.id).Distinct(StringComparer.Ordinal).Count()!=4)
            throw new ArgumentException("Equipment slot identity mismatch.");
        var ids=new HashSet<string>(StringComparer.Ordinal);
        foreach(var definition in definitions)
        {
            ValidateDefinition(definition,required);
            if(!ids.Add(definition.id)||string.IsNullOrWhiteSpace(definition.testMarker))throw new ArgumentException("Duplicate/unmarked test definition.");
        }
        if(slots.Any(s=>definitions.Count(d=>d.slotId==s.id)!=2))throw new ArgumentException("Each slot requires exactly two test definitions.");
        ValidateDefinition(legacyDefinition,required);
        if(ids.Contains(legacyDefinition.id)||legacyDefinition.slotId!="REM_HAND"||legacyDefinition.health!=0||legacyDefinition.basicHp!=0||legacyDefinition.guardHp!=0||legacyDefinition.resendHp!=0||legacyDefinitionAliases.Any(string.IsNullOrWhiteSpace)||legacyDefinitionAliases.Any(ids.Contains)||legacyDefinitionAliases.Distinct(StringComparer.Ordinal).Count()!=legacyDefinitionAliases.Length)
            throw new ArgumentException("Legacy equipment must retain zero additional bonuses.");
    }
    public string ContractHash()
    {
        Validate();var value=JsonUtility.FromJson<DeliveryEquipmentCatalog>(JsonUtility.ToJson(this));
        // Display-only edits and disabling future grants do not invalidate owned items.
        // Definition identities, slots, stat values and seed identity remain contractual.
        value.allowExplicitTestGrant=false;
        value.slots=value.slots.OrderBy(s=>s.id,StringComparer.Ordinal).ToArray();
        foreach(var slot in value.slots)slot.name="";
        value.definitions=value.definitions.OrderBy(d=>d.id,StringComparer.Ordinal).ToArray();
        foreach(var definition in value.definitions.Concat(new[]{value.legacyDefinition}))
            definition.name=definition.slotName=definition.iconResource=definition.testMarker="";
        value.legacyDefinitionAliases=value.legacyDefinitionAliases.OrderBy(id=>id,StringComparer.Ordinal).ToArray();
        return DeliveryProgressStore.Hash(JsonUtility.ToJson(value));
    }
    void ValidateDefinition(DeliveryEquipmentDefinition value,HashSet<string> slots)
    {
        if(value==null||string.IsNullOrWhiteSpace(value.id)||string.IsNullOrWhiteSpace(value.name)||!slots.Contains(value.slotId)||value.slotName!=this.slots.Single(s=>s.id==value.slotId).name||
            string.IsNullOrWhiteSpace(value.iconResource)||!value.iconResource.StartsWith("Delivery/",StringComparison.Ordinal)||value.health<0||value.basicHp<0||value.guardHp<0||value.resendHp<0)
            throw new ArgumentException("Invalid equipment definition.");
        _=checked(value.health+value.basicHp+value.guardHp+value.resendHp);
    }
}
