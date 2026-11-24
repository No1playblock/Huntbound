using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public sealed class DeliveryEnemyExpansionDefinition
{
    public string id;
    public int health,guard;
    public bool placeholder;
    public DeliveryEnemyProfile profile;
    public DeliveryAttackDefinition[] attacks;
}
[Serializable] public sealed class DeliveryEnemyExpansionCatalog
{
    public int schemaVersion;
    public DeliveryEnemyExpansionDefinition[] enemies;
    public static DeliveryEnemyExpansionCatalog Load()
    {
        var asset=Resources.Load<TextAsset>("Delivery/EnemyMotion/Expansion");
        if(asset==null)throw new ArgumentException("Missing Delivery/EnemyMotion/Expansion.");
        var value=JsonUtility.FromJson<DeliveryEnemyExpansionCatalog>(asset.text);
        if(value?.schemaVersion!=1||value.enemies==null)throw new ArgumentException("Invalid enemy expansion catalog.");
        var ids=new HashSet<string>();
        foreach(var enemy in value.enemies)if(enemy==null||string.IsNullOrWhiteSpace(enemy.id)||!ids.Add(enemy.id)||enemy.health<=0||enemy.guard<0||enemy.profile?.id!=enemy.id||enemy.attacks==null||enemy.attacks.Length==0)throw new ArgumentException("Invalid enemy expansion definition.");
        return value;
    }
    public DeliveryEnemyExpansionDefinition Find(string id)=>Array.Find(enemies,enemy=>enemy.id==id)??throw new ArgumentException("Unknown enemy expansion: "+id);
    public static bool TryFind(string id,out DeliveryEnemyExpansionDefinition definition)
    {
        definition=null;if(string.IsNullOrEmpty(id)||Resources.Load<TextAsset>("Delivery/EnemyMotion/Expansion")==null)return false;
        definition=Array.Find(Load().enemies,enemy=>enemy.id==id);return definition!=null;
    }
    public DeliveryConfig RegisterInto(DeliveryConfig source,params string[] ids)
    {
        var config=DeliveryConfig.Parse(JsonUtility.ToJson(source));
        if(ids==null||ids.Length==0)return config;
        if(Array.Find(config.attacks,a=>a.id=="sealer-shot")==null)config=DeliverySealerConfig.Load().RegisterInto(config);
        if(Array.Find(config.attacks,a=>a.id=="sealer-purple-shot")==null)config=DeliveryPurpleSealerConfig.Load().RegisterInto(config);
        var attacks=new List<DeliveryAttackDefinition>(config.attacks);var seen=new HashSet<string>();foreach(var attack in attacks)seen.Add(attack.id);
        foreach(string id in ids)foreach(var attack in Find(id).attacks)
            if(seen.Add(attack.id))attacks.Add(attack.Snapshot());
        config.attacks=attacks.ToArray();config.ValidateAttackData();return config;
    }
    public DeliveryEnemy Spawn(DeliveryRun run,string id,Vector2 position,double firstWarningAt)
    {
        var definition=Find(id);var enemy=run.AddEnemy(position,definition.health,definition.guard);
        run.ConfigureEnemy(enemy,definition.profile);enemy.NextEvent=firstWarningAt;return enemy;
    }
}
[Serializable] public sealed class DeliveryEnemyExpansionMapEntry { public string stageId,resource; }
[Serializable] public sealed class DeliveryEnemyExpansionMapSettings
{
    public int schemaVersion;
    public bool enabled;
    public string recoveryResource;
    public string bakeryTraversalResource;
    public DeliveryEnemyExpansionMapEntry[] mainStages;
}
public static class DeliveryEnemyExpansionMaps
{
    public static string BakeryTraversalResource
    {
        get
        {
            var settings = Read();
            return settings?.enabled == true && !string.IsNullOrWhiteSpace(settings.bakeryTraversalResource)
                ? settings.bakeryTraversalResource : "Delivery/ChapterStages/INT091/BakeryTraversal";
        }
    }
    static DeliveryEnemyExpansionMapSettings Read()
    {
        var asset=Resources.Load<TextAsset>("Delivery/EnemyMotion/Maps");
        if(asset==null)return null;
        var settings=JsonUtility.FromJson<DeliveryEnemyExpansionMapSettings>(asset.text);
        if(settings?.schemaVersion!=1||settings.mainStages==null)throw new ArgumentException("Invalid enemy expansion map settings.");
        return settings;
    }
    public static string MainResource(string stageId,string fallbackResource)
    {
        var settings=Read();if(settings?.enabled!=true)return fallbackResource;
        return Array.Find(settings.mainStages,entry=>entry.stageId==stageId)?.resource??fallbackResource;
    }
    public static string RecoveryResource
    {
        get{var settings=Read();return settings?.enabled==true&&!string.IsNullOrWhiteSpace(settings.recoveryResource)?settings.recoveryResource:"Delivery/RecoveryExpedition/Product/Content";}
    }
}
