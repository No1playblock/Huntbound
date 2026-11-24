using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Delivery.RecoveryExpedition.Product
{
    [Serializable] public sealed class RecoveryProductEnemy { public string role; public Vector2 position; }
    [Serializable] public sealed class RecoveryProductEncounter
    { public string id,environment; public int health,guard; public float firstDelay,delaySpacing; public RecoveryProductEnemy[] enemies; }
    [Serializable] public sealed class RecoveryProductNode { public string id,title,environment; public int x,y; }
    [Serializable] public sealed class RecoveryProductBuffLabel { public string id,title; }
    [Serializable] public sealed class RecoveryProductSettings
    {
        public int schemaVersion,version;
        public string id,activityId,executionId,gateId,title;
        public Vector2 arena,playerSpawn;
        public RecoveryDefinition route;
        public RecoveryProductEncounter[] encounters;
        public RecoveryProductNode[] nodes;
        public RecoveryProductBuffLabel[] buffs;
        public string safeLabel,riskLabel,supplyUse,supplySkip,next,eligible,failed,unregistered;
    }
    // Product content is independent of the TEST-only RecoveryBattleDefinition validator.
    // Uses current combat resources and the unchanged deterministic RecoveryRun coordinator.
    public sealed class RecoveryProductContent
    {
        [Serializable] private sealed class HistoricalCatalog { public int schemaVersion;public HistoricalContent[] entries; }
        [Serializable] private sealed class HistoricalContent { public string id,settingsResource,expectedExecutionHash;public HistoricalSource[] sources; }
        [Serializable] private sealed class HistoricalSource { public string source,resource; }
        readonly string settingsJson,baseJson,redJson,purpleJson,bossJson,expansionJson;
        public string ExecutionHash { get; }
        public RecoveryProductSettings Settings => JsonUtility.FromJson<RecoveryProductSettings>(settingsJson);
        RecoveryProductContent(RecoveryProductSettings settings,string baseResource="Delivery/FirstRoom",HistoricalContent historical=null)
        {
            string Read(string resource)=>HistoricalText(historical,resource);
            if(settings==null||settings.schemaVersion!=1||(settings.version!=1&&settings.version!=2)||settings.id!="REM_B_T1_CONTENT"||settings.activityId!="REM_B_T1"||settings.executionId!="REM_B_T1_EXECUTION"||settings.gateId!="B_T1"||settings.arena!=new Vector2(6,4)||settings.encounters==null||settings.nodes?.Length!=9||settings.buffs==null)throw new ArgumentException("Invalid product B content identity");
            expansionJson=settings.version==2?Read("Delivery/EnemyMotion/Expansion"):null;
            settings.route.Validate();
            if(settings.route.id!="REM_B_T1_ROUTE"||settings.route.nodes.Any(n=>n.id.Contains("TEST")||n.encounter.Contains("TEST")))throw new ArgumentException("TEST route cannot become product B");
            if(settings.nodes.Select(n=>n.id).Distinct().Count()!=9||settings.nodes.Select(n=>new Vector2Int(n.x,n.y)).Distinct().Count()!=9||settings.encounters.Select(e=>e.id).Distinct().Count()!=settings.encounters.Length||settings.buffs.Select(b=>b.id).Distinct().Count()!=settings.route.buffs.Count)throw new ArgumentException("Duplicate B map/encounter/buff");
            foreach(var buff in settings.route.buffs)if(string.IsNullOrWhiteSpace(settings.buffs.Single(b=>b.id==buff.id).title))throw new ArgumentException("Missing B choice label");
            foreach(var node in settings.route.nodes)
            {
                var map=settings.nodes.Single(n=>n.id==node.id);var layout=JsonUtility.FromJson<DeliveryEnvironmentDefinition>(Read(map.environment));layout.Validate(map.environment);
                if(!layout.standalone||layout.arena!=settings.arena)throw new ArgumentException("Product B environment mismatch");
                if(node.kind!=RecoveryNodeKind.Supply){var encounter=settings.encounters.Single(e=>e.id==node.encounter);if(encounter.enemies==null||encounter.enemies.Length<1||encounter.enemies.Length>3||encounter.health<=0||encounter.guard<0||encounter.firstDelay<=0||encounter.delaySpacing<0)throw new ArgumentException("Invalid B roster");foreach(var enemy in encounter.enemies)if(enemy==null||!Inside(enemy.position,settings.arena)||(!new[]{"patrol","red","purple","supervisor"}.Contains(enemy.role)&&!TryExpansion(enemy.role,out _)))throw new ArgumentException("Invalid B spawn/profile");}
            }
            if(!Inside(settings.playerSpawn,settings.arena)||settings.encounters.Any(e=>!settings.route.nodes.Any(n=>n.encounter==e.id)))throw new ArgumentException("Unused encounter/player position");
            settingsJson=JsonUtility.ToJson(settings);baseJson=Read(baseResource);redJson=Read("Delivery/WarehouseSealer");purpleJson=Read("Delivery/PurpleSealer");bossJson=Read("Delivery/WarehouseSupervisor");
            using(var sha=SHA256.Create())ExecutionHash=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(settingsJson+"\n"+baseJson+"\n"+redJson+"\n"+purpleJson+"\n"+bossJson+"\n"+string.Join("\n",settings.nodes.Select(n=>Read(n.environment)))+(settings.version==2?"\n"+expansionJson:"")))).Replace("-","").ToLowerInvariant();
            if(historical!=null&&ExecutionHash!=historical.expectedExecutionHash)throw new ArgumentException("Archived B source hash mismatch: "+historical.id+" computed "+ExecutionHash);
        }
        static string LoadText(string resource){var asset=Resources.Load<TextAsset>(resource);return asset==null?throw new ArgumentException("Missing B resource "+resource):asset.text;}
        static string HistoricalText(HistoricalContent historical,string resource)
        {
            if(historical==null)return LoadText(resource);
            var mapping=historical.sources.SingleOrDefault(source=>source.source==resource);
            if(mapping==null)throw new ArgumentException("Archived B source is not frozen: "+historical.id+" / "+resource);
            return LoadText(mapping.resource);
        }
        static bool Inside(Vector2 p,Vector2 a)=>float.IsFinite(p.x)&&float.IsFinite(p.y)&&Math.Abs(p.x)<a.x&&Math.Abs(p.y)<a.y;
        public static RecoveryProductContent Load()
        {
            var resource=DeliveryEnemyExpansionMaps.RecoveryResource;
            if(Resources.Load<TextAsset>(resource)==null||resource!="Delivery/RecoveryExpedition/Product/Content"&&Resources.Load<TextAsset>("Delivery/EnemyMotion/Expansion")==null)return LoadLegacy();
            return new RecoveryProductContent(JsonUtility.FromJson<RecoveryProductSettings>(LoadText(resource)));
        }
        public static RecoveryProductContent LoadLegacy()=>new RecoveryProductContent(JsonUtility.FromJson<RecoveryProductSettings>(LoadText("Delivery/RecoveryExpedition/Product/Content")));
        // Only exact archived source bytes participate in historical hashes; current runs never select these.
        internal static RecoveryProductContent[] LoadHistorical()
        {
            var results=new List<RecoveryProductContent>();
            const string archivedBase="Delivery/RecoveryExpedition/Product/ContentBase-arc120";
            if(Resources.Load<TextAsset>(archivedBase)!=null)
            {
                results.Add(new RecoveryProductContent(JsonUtility.FromJson<RecoveryProductSettings>(LoadText("Delivery/RecoveryExpedition/Product/Content")),archivedBase));
                if(Resources.Load<TextAsset>("Delivery/EnemyMotion/B-INT077")!=null&&Resources.Load<TextAsset>("Delivery/EnemyMotion/Expansion")!=null)
                    results.Add(new RecoveryProductContent(JsonUtility.FromJson<RecoveryProductSettings>(LoadText("Delivery/EnemyMotion/B-INT077")),archivedBase));
            }
            const string catalogResource="Delivery/RecoveryExpedition/Product/History/Catalog";
            var asset=Resources.Load<TextAsset>(catalogResource);
            if(asset!=null)
            {
                var catalog=JsonUtility.FromJson<HistoricalCatalog>(asset.text);
                if(catalog?.schemaVersion!=1||catalog.entries==null||catalog.entries.Any(entry=>entry==null||string.IsNullOrWhiteSpace(entry.id)||string.IsNullOrWhiteSpace(entry.settingsResource)||entry.expectedExecutionHash?.Length!=64||entry.sources==null||entry.sources.Length==0)||catalog.entries.Select(entry=>entry.id).Distinct().Count()!=catalog.entries.Length)
                    throw new ArgumentException("Invalid B historical source catalog.");
                foreach(var entry in catalog.entries)
                {
                    if(entry.sources.Any(source=>source==null||string.IsNullOrWhiteSpace(source.source)||string.IsNullOrWhiteSpace(source.resource)||!source.resource.StartsWith("Delivery/RecoveryExpedition/Product/History/",StringComparison.Ordinal))||entry.sources.Select(source=>source.source).Distinct().Count()!=entry.sources.Length)
                        throw new ArgumentException("Invalid or unfrozen B historical source mapping: "+entry.id);
                    results.Add(new RecoveryProductContent(JsonUtility.FromJson<RecoveryProductSettings>(HistoricalText(entry,entry.settingsResource)),historical:entry));
                }
            }
            return results.ToArray();
        }
        internal bool TryExpansion(string role,out DeliveryEnemyExpansionDefinition definition)
        {
            definition=expansionJson==null?null:Array.Find(JsonUtility.FromJson<DeliveryEnemyExpansionCatalog>(expansionJson).enemies,e=>e.id==role);
            return definition!=null;
        }
        internal RecoveryBattleEncounter Encounter(string id,RecoveryStats stats)
        {
            var settings=Settings;var spec=settings.encounters.Single(e=>e.id==id);var config=DeliveryConfig.Parse(baseJson);
            var red=JsonUtility.FromJson<DeliverySealerConfig>(redJson);var purple=JsonUtility.FromJson<DeliveryPurpleSealerConfig>(purpleJson);var boss=JsonUtility.FromJson<DeliverySupervisorConfig>(bossJson);
            config=purple.RegisterInto(red.RegisterInto(config));if(spec.enemies.Any(e=>e.role=="supervisor"))config=boss.ApplyTo(config);
            var expanded=spec.enemies.Select(e=>e.role).Where(role=>TryExpansion(role,out _)).Distinct().ToArray();
            if(expanded.Length>0)config=JsonUtility.FromJson<DeliveryEnemyExpansionCatalog>(expansionJson).RegisterInto(config,expanded);
            config.arena=settings.arena;config.playerSpawn=settings.playerSpawn;config.initialForward=Vector2.right;config.health=stats.maximumHealth;config.attackDamage=stats.basicHp;config.guardDamage=stats.basicGuard;
            config.resendHpBonus=stats.resendHp-config.resends[0].damage;config.enemyHealth=spec.health;config.enemyGuard=spec.guard;
            if(config.resends.Any(r=>!settings.route.storedActions.Contains(r.id)))throw new ArgumentException("B route cannot carry this resend definition");
            // Existing core bonus is dash-only; the corresponding temporary choice says so.
            var spawns=spec.enemies.Select(e=>new RecoveryBattleSpawn{position=e.position,profile=TryExpansion(e.role,out var prototype)?prototype.profile:e.role=="red"?red.profile:e.role=="purple"?purple.profile:e.role=="supervisor"?new DeliveryEnemyProfile{id="supervisor",sprite=boss.sprite,displayName=boss.displayName,warningText=boss.note,scale=boss.scale,signalLift=boss.signalLift,shadowSize=boss.shadowSize,pattern=boss.pattern}:new DeliveryEnemyProfile{id="patrol",sprite=config.enemySprite,displayName=config.patrolName,warningText=config.normalWarning,scale=config.enemyScale,signalLift=config.signalLift,shadowSize=config.enemyShadowSize,pattern=JsonUtility.FromJson<DeliveryConfig>(baseJson).enemyPattern}}).ToArray();
            config.enemySpawn=spawns[0].position;config.ValidateAttackData();
            return new RecoveryBattleEncounter{id=id,combat=config,spawns=spawns};
        }
        internal void Delay(DeliveryRun battle,string encounter)
        {
            var spec=Settings.encounters.Single(e=>e.id==encounter);
            for(int i=0;i<battle.Enemies.Count;i++)battle.Enemies[i].NextEvent=battle.Time+spec.firstDelay+i*spec.delaySpacing;
        }
    }
}

