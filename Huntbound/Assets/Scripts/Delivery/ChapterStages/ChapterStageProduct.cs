using System;
using System.IO;
using System.Linq;
using Code100;
using Des067;
using UnityEngine;

namespace Delivery.ChapterStages
{
    [Serializable] public sealed class StageListing { public string id,title,objective,resource; }
    [Serializable] public sealed class GateListing { public string id,title;public int mode; }
    [Serializable] public sealed class ChapterPresentation
    {
        public int schemaVersion;
        public string firstStageId,completionStored,recordOnlyPreview,completionReady,confirm,retry,failed,exit,restart,door,locked,unlinked,unlockedUnlinked,completed,registering,status,interrupted;
        public string forwardDoor,returnDoor;
        public string mainRewardPreview,mainFirstNote,mainReceiptTitle,mainReceiptFirst,mainReceiptRepeat,mainReceiptRewards,mainReceiptMap,mainLegacyNote;
        public StageListing[] stages;
        public GateListing[] gates;
    }
    public static class ChapterStageProduct
    {
        private static ChapterStageProductContext current,test;
        public static ChapterStageProductContext Current
        {
            get
            {
                if(test!=null)return test;
                if(Application.isEditor&&Application.dataPath.Replace('\\','/').Contains("/evidence/"))throw new InvalidOperationException("Chapter tests require explicit dedicated stores.");
                var growth=DeliveryBakeryGrowthProduct.Current;
                if(current==null||current.ProfileId!=growth.ProfileId)current=new ChapterStageProductContext(growth,new DeliveryProgressStore(Path.Combine(Application.persistentDataPath,"DeliveryChapterCompletion","v1",growth.ProfileId+".json")));
                return current;
            }
        }
        public static void OverrideForTests(IDeliveryProgressStore chapterStore)
        {
            if(!Application.isEditor||!Application.dataPath.Replace('\\','/').Contains("/evidence/"))throw new InvalidOperationException("Chapter tests require an isolated evidence project.");
            test=new ChapterStageProductContext(DeliveryBakeryGrowthProduct.Current,chapterStore);
        }
    }
    public sealed class ChapterStageProductContext
    {
        private enum Operation { None,Register,Complete,End }
        private Operation pending;
        private CompletionToken? token;
        private readonly DeliveryBakeryGrowthProductContext growth;
        private readonly StageAccessModel access;
        private readonly string catalogId;
        private readonly ChapterPresentation presentation;
        private readonly ChapterRun startupInterrupted;
        public string ProfileId=>growth.ProfileId;
        public ChapterCompletionWriter Writer { get; }
        public ChapterStageSession Session { get; private set; }
        public CompletionReceipt LastReceipt { get; private set; }
        public bool Blocked=>pending!=Operation.None;
        public string Error { get; private set; }
        public ChapterPresentation Text=>JsonUtility.FromJson<ChapterPresentation>(JsonUtility.ToJson(presentation));
        private sealed class Store:IChapterCompletionStore
        {
            private readonly IDeliveryProgressStore store;
            public Store(IDeliveryProgressStore value){store=value??throw new ArgumentNullException(nameof(value));}
            public string Read()=>store.Read();
            public void CompareExchange(string expected,string next)=>store.CompareExchange(expected,next);
        }
        private static T Load<T>(string name) where T:class
        {var a=Resources.Load<TextAsset>("Delivery/ChapterStages/"+name);return a==null?throw new ArgumentException("Missing chapter resource: "+name):JsonUtility.FromJson<T>(a.text);}
        internal ChapterStageProductContext(DeliveryBakeryGrowthProductContext growth,IDeliveryProgressStore store)
        {
            this.growth=growth??throw new ArgumentNullException(nameof(growth));
            var catalog=Load<ChapterCatalog>("Contracts");catalogId=catalog.id;
            var first=new FirstDeliveryReader(()=>JsonUtility.ToJson(growth.Ledger.Snapshot),growth.Settings,growth.Ledger.RewardPolicy);
            Writer=new ChapterCompletionWriter(new Store(store),catalog,ProfileId,RecordDomain.Product,first,DeliveryMainRewardPolicy.Load());
            access=new StageAccessModel(Load<AccessConfig>("Access"),new ChapterCompletionSource("new-main",Writer),new FirstDeliverySource("old-growth",first));
            presentation=Load<ChapterPresentation>("Presentation");
            if(presentation?.schemaVersion!=1||presentation.stages?.Length!=6||presentation.stages.Select(s=>s.id).Distinct().Count()!=6||presentation.gates?.Length!=3||presentation.gates.Any(g=>g.mode<0||g.mode>2))throw new ArgumentException("Invalid chapter stage listings.");
            // Only a registration already orphaned when this owner was created is
            // eligible for automatic cleanup. Never adopt a later writer's run.
            var interrupted=Writer.Snapshot.runs.SingleOrDefault(r=>r.outcome==RunOutcome.Running);
            startupInterrupted=interrupted==null?null:JsonUtility.FromJson<ChapterRun>(JsonUtility.ToJson(interrupted));
        }
        public AccessReport ReadAccess()
        {
            var report=access.Evaluate(ProfileId);
            if(report.status=="Ready") foreach(var stage in report.stages)
                if(stage.completed && Writer.SupportsRewards(stage.id)) stage.canEnter=stage.missing.Count==0;
            return report;
        }
        public string InterruptedRunId=>Session==null?Writer.Snapshot.runs.FirstOrDefault(r=>r.outcome==RunOutcome.Running)?.stamp.runId:null;
        public bool PrepareNextStart()
        {
            // Never infer that an execution is orphaned while this context still
            // owns its session or a pinned, possibly committed storage operation.
            if(Session!=null||Blocked)return false;
            try
            {
                var snapshot=Writer.Snapshot;
                var interrupted=snapshot.runs.SingleOrDefault(r=>r.outcome==RunOutcome.Running);
                if(interrupted!=null)
                {
                    if(startupInterrupted==null||interrupted.createdRevision!=startupInterrupted.createdRevision||
                        JsonUtility.ToJson(interrupted.stamp)!=JsonUtility.ToJson(startupInterrupted.stamp))
                    {Error="A newer chapter execution is owned elsewhere.";return false;}
                    Writer.EndInterrupted(startupInterrupted.stamp,startupInterrupted.createdRevision,snapshot.revision);
                }
                if(Writer.Snapshot.runs.Any(r=>r.outcome==RunOutcome.Running))return false;
                Error=null;return true;
            }
            catch(Exception error)
            {
                // Retain the original log and stop launch on unknown IO, a stale
                // revision or malformed data. A later call reads that SAME record.
                Error=error.Message;return false;
            }
        }
        public ChapterStageSession Start(string stageId)
        {
            if(Session!=null||Blocked||growth.Session!=null||growth.Blocked||growth.Bridge.PendingCompletions().Count>0||growth.ReadUIContext()?.pending.Count>0)
                throw new InvalidOperationException("Resolve the current expedition/approval first.");
            var listing=presentation.stages.SingleOrDefault(s=>s.id==stageId);
            if(listing==null||string.IsNullOrWhiteSpace(listing.resource))throw new InvalidOperationException("Stage is not linked.");
            if(!PrepareNextStart())throw new InvalidOperationException("Previous chapter storage is still being confirmed.");
            var report=ReadAccess();var status=report.stages.Find(s=>s.id==stageId);
            if(listing==null||string.IsNullOrWhiteSpace(listing.resource)||report.status!="Ready"||status==null||!status.canEnter||!Writer.CanEnter(stageId)||Writer.Snapshot.runs.Any(r=>r.outcome==RunOutcome.Running))
                throw new InvalidOperationException("Stage is locked, complete or not linked.");
            var definition=ChapterStageDefinition.Load(listing.resource);if(definition.id!=stageId)throw new ArgumentException("Stage resource identity mismatch.");
            var contract=Writer.Contract(stageId);
            var stamp=new RunStamp{profileId=ProfileId,catalogId=catalogId,domain=RecordDomain.Product,runId=Guid.NewGuid().ToString("D"),generation=Guid.NewGuid().ToString("D"),stageId=stageId,contractId=contract.contractId,contractVersion=contract.version,contractHash=ChapterCompletionWriter.Hash(contract)};
            Writer.BindReward(stamp);
            var loadout=growth.Bridge.CaptureNextLoadout();
            var equipment=DeliveryEquipmentCombatLoadout.Capture(growth.Ledger.Snapshot,growth.Settings,loadout.BasicHpBonus);
            Session=new ChapterStageSession(definition,stamp,loadout.BasicHpBonus,contract.terminalConditionId,equipment);
            LastReceipt=null;token=null;pending=Operation.Register;Retry();return Session;
        }
        public bool Retry()
        {
            if(!Blocked)return true;
            try
            {
                if(Session==null)throw new InvalidOperationException("Missing pinned chapter session.");
                if(pending==Operation.Register){token=Writer.Register(Session,Writer.Snapshot.revision);Session.ConfirmRegistration(token.Value);}
                else if(pending==Operation.Complete)
                {
                    var prior=Writer.Receipt(Session.RunId);
                    LastReceipt=prior??Writer.Confirm(token.Value,Session,Writer.Snapshot.revision);
                    var saved=Writer.Receipt(Session.RunId);
                    if(saved==null||saved.id!=LastReceipt.id||saved.contractHash!=LastReceipt.contractHash)throw new IOException("Same chapter run receipt is not confirmed.");
                    Session.MarkDurable(saved);LastReceipt=saved;
                }
                else Writer.EndWithoutCompletion(token.Value,Session,Writer.Snapshot.revision);
                pending=Operation.None;Error=null;return true;
            }
            catch(Exception error){Error=error.Message;return false;}
        }
        public void Observe()
        {
            if(Session==null||Blocked||Session.State!=ChapterStageState.Failed)return;
            pending=Operation.End;Retry();
        }
        public bool Confirm()
        {
            if(Blocked)return false;
            if(Session?.State==ChapterStageState.Completed)return true;
            if(Session==null||!Session.CanConfirm)return false;
            Session.ExplicitlyEnd();pending=Operation.Complete;return Retry();
        }
        public bool Leave()
        {
            if(Session==null)return true;
            if(Blocked)return false;
            if(Session.State!=ChapterStageState.Completed)
            {Session.Abandon();pending=Operation.End;if(!Retry())return false;}
            Session.Dispose();Session=null;token=null;return true;
        }
        public ChapterStageSession Restart()
        {
            string id=Session?.StageId??throw new InvalidOperationException("No current chapter stage.");
            if(!Leave())return Session;
            return Start(id);
        }
    }
}
