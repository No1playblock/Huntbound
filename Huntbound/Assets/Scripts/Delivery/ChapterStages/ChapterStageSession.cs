using System;
using System.Collections.Generic;
using System.Linq;
using Code100;
using UnityEngine;

namespace Delivery.ChapterStages
{
    // The writer observes this owner of actual DeliveryRun callbacks, never UI flags or preflight results.
    public sealed class ChapterStageSession : IChapterRunEvidence,IDisposable
    {
        private readonly ChapterStageDefinition definition;
        private readonly System.Collections.Generic.Dictionary<string, DeliveryWalkFootprint> footprints = new();
        private readonly string templateJson;
        private readonly DeliveryEnemyProfile red,purple;
        private readonly Dictionary<string,DeliveryEnemyProfile> expansionProfiles=new(StringComparer.Ordinal);
        private readonly RunStamp stamp;
        private readonly string terminalCondition;
        private readonly List<Proof> proofs=new();
        private readonly HashSet<string> safeEntries=new(StringComparer.Ordinal);
        private readonly HashSet<Guid> doorRequests=new();
        private string arrivalDoorLatch;
        private Vector2 arrivalLatchPoint;
        private int roomIndex;
        private long entry=1;
        private Action<DeliveryBattleResult> finished;
        private DeliveryRun subscribed;
        private sealed class Proof { public DeliveryRun source;public DeliveryBattleResult result;public int enemies;public string room; }
        public DeliveryRun Run { get; private set; }
        public ChapterStageState State { get; private set; }
        public int MaxHealth { get; }
        public int BasicHpBonus { get; }
        public bool Registered { get; private set; }
        public int CombatProvenRooms=>proofs.Count;
        public int SafeRoomsEntered=>safeEntries.Count;
        public string CompletionTitle=>definition.completedTitle;
        public string CompletionMessage=>definition.completedMessage;
        public string StageId=>definition.id;
        public string RoomId=>definition.rooms[roomIndex].id;
        public Guid RunId=>Guid.Parse(stamp.runId);
        public ChapterRoomToken Token=>new(RunId,Guid.Parse(stamp.generation),entry,RoomId);
        public RunStamp Stamp=>Copy(stamp);
        public StageRoom CurrentRoom=>Copy(definition.rooms[roomIndex]);
        public StageDoor NextDoor=>Registered&&roomIndex<definition.doors.Length&&State==ChapterStageState.RoomCleared?Copy(definition.doors[roomIndex]):null;
        public bool Bidirectional=>definition.bidirectional;
        public float DoorWidth=>definition.doorWidth;
        public float TriggerDepth=>definition.triggerDepth;
        public StageDoor[] RoomDoors => DoorsFor(RoomId);
        private StageDoor[] DoorsFor(string roomId)
        {
            var result = new List<StageDoor>();
            foreach (var door in definition.doors)
            {
                if (door.from == roomId) result.Add(Copy(door));
                else if (definition.bidirectional && door.to == roomId) result.Add(door.Reversed());
            }
            return result.ToArray();
        }
        public StageDoor[] AvailableDoors
        {
            get
            {
                if(!Registered||!Run.NavigationOnly||State!=ChapterStageState.RoomCleared&&State!=ChapterStageState.AwaitingConfirmation)return Array.Empty<StageDoor>();
                if(!definition.bidirectional)return NextDoor is StageDoor next?new[]{next}:Array.Empty<StageDoor>();
                return RoomDoors;
            }
        }
        public StageDoor DoorAtPlayer=>AvailableDoors.FirstOrDefault(door=>door.id!=arrivalDoorLatch&&InsideDoor(Run.PlayerPosition,door.exit,door.ExitDirection));
        public string[] ClearedRoomIds=>definition.rooms.Where(room=>RoomCleared(room.id)).Select(room=>room.id).ToArray();
        public int ProvenRooms=>proofs.Count+safeEntries.Count;
        public bool CanConfirm=>Registered&&State==ChapterStageState.AwaitingConfirmation&&Run.NavigationOnly&&Run.Health>0&&Objectives();
        public bool CanUseRoomActions=>Registered&&Run.State==DeliveryState.Battle&&
            (State==ChapterStageState.Fighting||Run.NavigationOnly&&(State==ChapterStageState.RoomCleared||State==ChapterStageState.AwaitingConfirmation));
        internal ChapterStageSession(ChapterStageDefinition source,RunStamp binding,int basicHpBonus,string terminalCondition)
            :this(source,binding,basicHpBonus,terminalCondition,DeliveryEquipmentCombatLoadout.Empty) { }
        internal ChapterStageSession(ChapterStageDefinition source,RunStamp binding,int basicHpBonus,string terminalCondition,DeliveryEquipmentCombatLoadout equipment,ChapterStageDefinition terrain=null)
        {
            definition=Copy(source);definition.Validate();stamp=Copy(binding);
            if(terrain != null)
            {
                if(terrain.arena != definition.arena || terrain.doorWidth != definition.doorWidth ||
                    !definition.doors.All(door => terrain.doors.Any(other => door.id == other.id &&
                        door.from == other.from && door.to == other.to && door.exit == other.exit && door.arrival == other.arrival)))
                    throw new ArgumentException("Repeat terrain must match its registered route.");
                foreach(var room in definition.rooms)
                {
                    var layout = terrain.rooms.Single(other => other.id == room.id);
                    room.environment = layout.environment;
                    room.walkFootprint = layout.walkFootprint;
                }
            }
            this.terminalCondition=terminalCondition;
            if(stamp.stageId!=definition.id||basicHpBonus<0)throw new ArgumentException("Stage binding/loadout mismatch.");
            BasicHpBonus=basicHpBonus;
            var redConfig=DeliverySealerConfig.Load();var purpleConfig=DeliveryPurpleSealerConfig.Load();
            var config=purpleConfig.RegisterInto(redConfig.RegisterInto(DeliveryConfig.Load()));
            red=redConfig.profile.Snapshot();purple=purpleConfig.profile.Snapshot();
            var expansionRoles=definition.rooms.SelectMany(room=>room.enemies).Select(enemy=>enemy.role).Where(role=>!ChapterStageDefinition.LegacyRole(role)).Distinct().ToArray();
            if(expansionRoles.Length>0)
            {
                var catalog=DeliveryEnemyExpansionCatalog.Load();config=catalog.RegisterInto(config,expansionRoles);
                foreach(var role in expansionRoles)expansionProfiles.Add(role,catalog.Find(role).profile.Snapshot());
            }
            config.arena=definition.arena;config.attackDamage=checked(config.attackDamage+basicHpBonus);config.resendHpBonus=0;
            (equipment??DeliveryEquipmentCombatLoadout.Empty).Apply(config);
            templateJson=JsonUtility.ToJson(config);MaxHealth=config.health;
            Run=CreateBattle(definition.start,definition.facing,MaxHealth,null);State=definition.rooms[0].IsSafe?ChapterStageState.RoomCleared:ChapterStageState.Fighting;
        }
        private static T Copy<T>(T value) where T:class=>value==null?null:JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
        private bool Accept(ChapterRoomToken token)=>State!=ChapterStageState.Closed&&token.Run==RunId&&token.Generation==Guid.Parse(stamp.generation)&&token.Entry==entry&&token.Room==RoomId;
        internal StageRoom RoomForPresentation(string roomId) => definition.rooms.Single(room => room.id == roomId);
        internal DeliveryWalkFootprint RoomFootprint(string roomId)
        {
            if (!footprints.TryGetValue(roomId, out var footprint))
            {
                // A one-way room still needs walkable floor under its arrival point.
                var exits = definition.doors.Where(door => door.from == roomId).Select(door => door.exit);
                var arrivals = definition.doors.Where(door => door.to == roomId).Select(door => door.arrival);
                footprint = DeliveryWalkFootprint.Load(RoomForPresentation(roomId).walkFootprint)
                    ?.ForDoors(exits.Concat(arrivals).Distinct().ToArray(), definition.doorWidth);
                footprints.Add(roomId, footprint);
            }
            return footprint;
        }
        private DeliveryRun CreateBattle(Vector2 position,Vector2 facing,int health,DeliveryStoredAttack stored)
        {
            var room=definition.rooms[roomIndex];var config=DeliveryConfig.Parse(templateJson);
            if(room.IsSafe||definition.bidirectional&&RoomCleared(room.id))
            {
                config.walkFootprint=RoomFootprint(RoomId);
                config.playerSpawn=position;config.initialForward=facing;var safe=new DeliveryRun(config,true);
                if(!safe.TryRestoreEntry(health,stored))throw new InvalidOperationException("Cannot restore chapter safe entry.");return safe;
            }
            if(room.kind=="boss")config=DeliverySupervisorConfig.Load().ApplyTo(config);
            config.walkFootprint=RoomFootprint(RoomId);
            config.playerSpawn=position;config.initialForward=facing;config.enemySpawn=room.enemies[0].position;config.enemyHealth=room.enemies[0].health;config.enemyGuard=room.enemies[0].guard;
            var run=new DeliveryRun(config);
            if(!run.TryRestoreEntry(health,stored))throw new InvalidOperationException("Cannot restore chapter battle carry.");
            for(int i=1;i<room.enemies.Length;i++)
            {
                // AddEnemy freezes MaxHealth at creation. Change only this private run's spawn template per actor.
                int original=config.enemyHealth;config.enemyHealth=room.enemies[i].health;
                try{run.AddEnemy(room.enemies[i].position);}finally{config.enemyHealth=original;}
            }
            for(int i=0;i<room.enemies.Length;i++)
            {
                var actor=room.enemies[i];var enemy=run.Enemies[i];enemy.Guard=actor.guard;enemy.NextEvent=actor.delay;
                if(actor.role=="red")run.ConfigureEnemy(enemy,red);
                else if(actor.role=="purple")run.ConfigureEnemy(enemy,purple);
                else if(expansionProfiles.TryGetValue(actor.role,out var profile))run.ConfigureEnemy(enemy,profile);
            }
            var token=Token;finished=result=>ObserveTerminal(run,token,result);subscribed=run;run.Finished+=finished;
            return run;
        }
        private void ObserveTerminal(DeliveryRun source,ChapterRoomToken token,DeliveryBattleResult result)
        {
            if(!Registered||!ReferenceEquals(source,Run)||!Accept(token)||State!=ChapterStageState.Fighting||!ReferenceEquals(result,source.Result))return;
            if(result.State==DeliveryState.Failed||source.Health<=0){State=ChapterStageState.Failed;return;}
            if(result.State!=DeliveryState.Won||result.Health<=0||source.Enemies.Count!=definition.rooms[roomIndex].enemies.Length||source.Enemies.Any(e=>e.Health>0))return;
            if(proofs.Any(proof=>proof.room==RoomId))throw new InvalidOperationException("A chapter room cannot complete twice in one expedition.");
            proofs.Add(new Proof{source=source,result=result,enemies=source.Enemies.Count,room=RoomId});
            State=roomIndex==definition.rooms.Length-1?ChapterStageState.AwaitingConfirmation:ChapterStageState.RoomCleared;
        }
        private void Detach(){if(subscribed!=null&&finished!=null)subscribed.Finished-=finished;subscribed=null;finished=null;}
        public void Tick(double delta,Vector2 movement)
        {
            if(!Registered)return;
            if(State==ChapterStageState.Fighting||Run.NavigationOnly&&(State==ChapterStageState.RoomCleared||State==ChapterStageState.AwaitingConfirmation))Run.Tick(delta,movement);
            if(arrivalDoorLatch!=null&&!InsideDoor(Run.PlayerPosition,arrivalLatchPoint,StageDoor.Outward(arrivalLatchPoint)))arrivalDoorLatch=null;
        }
        public bool Command(ChapterRoomToken token,IReadOnlyList<DeliveryInput> inputs,Vector2 movement,bool specialHeld)
        {
            if(!CanUseRoomActions||!Accept(token))return false;
            Run.SetMovement(movement);Run.CommandBatch(inputs);if(!specialHeld)Run.ReleaseSpecial();return true;
        }
        public void PrepareNavigation()
        {
            if(Run.NavigationOnly||State!=ChapterStageState.RoomCleared&&State!=ChapterStageState.AwaitingConfirmation)return;
            var result=Run.Result;
            if(result?.State!=DeliveryState.Won||result.Health<=0)throw new InvalidOperationException("Missing actual winning result.");
            var config=DeliveryConfig.Parse(templateJson);config.playerSpawn=Run.PlayerPosition;config.initialForward=Run.Forward;
            config.walkFootprint=RoomFootprint(RoomId);
            var navigation=new DeliveryRun(config,true);
            if(!navigation.TryRestoreEntry(result.Health,result.StoredAttack))throw new InvalidOperationException("Cannot restore chapter navigation carry.");
            Detach();Run.Close();Run=navigation;
        }
        public bool AtDoor()
        {
            return DoorAtPlayer!=null;
        }
        private bool InsideDoor(Vector2 position,Vector2 anchor,Vector2 direction)
        {
            var p=position-anchor;bool horizontal=Math.Abs(direction.x)>.5f;
            return Math.Abs(p.x)<=(horizontal?definition.triggerDepth:definition.doorWidth)*.5f+1e-6f&&
                Math.Abs(p.y)<=(horizontal?definition.doorWidth:definition.triggerDepth)*.5f+1e-6f;
        }
        private bool RoomCleared(string room)=>safeEntries.Contains(room)||proofs.Any(proof=>proof.room==room);
        private ChapterStageState EntryState()=>definition.rooms[roomIndex].IsSafe||definition.bidirectional&&RoomCleared(RoomId)
            ?roomIndex==definition.rooms.Length-1?ChapterStageState.AwaitingConfirmation:ChapterStageState.RoomCleared:ChapterStageState.Fighting;
        public bool EnterDoor(ChapterRoomToken token,string doorId,Guid request)
        {
            var door=DoorAtPlayer;
            if(!Accept(token)||request==Guid.Empty||doorRequests.Contains(request)||door?.id!=doorId)return false;
            int previous=roomIndex;long previousEntry=entry;var old=Run;
            roomIndex=Array.FindIndex(definition.rooms,room=>room.id==door.to);entry++;
            DeliveryRun next;
            try{next=CreateBattle(door.arrival,definition.bidirectional?-StageDoor.Outward(door.arrival):definition.facing,old.Health,old.StoredAttack);}
            catch{roomIndex=previous;entry=previousEntry;throw;}
            old.Close();Run=next;doorRequests.Add(request);State=EntryState();
            if(definition.bidirectional){arrivalDoorLatch=door.id;arrivalLatchPoint=door.arrival;}
            if(definition.rooms[roomIndex].IsSafe)safeEntries.Add(RoomId);return true;
        }
        internal void ConfirmRegistration(CompletionToken token)
        {
            if(token.RunId!=stamp.runId||token.Generation!=stamp.generation||token.StageId!=stamp.stageId||token.ContractHash!=stamp.contractHash||token.ProfileId!=stamp.profileId||token.CatalogId!=stamp.catalogId||token.Domain!=stamp.domain)
                throw new InvalidOperationException("Foreign chapter registration token.");
            Registered=true;if(definition.rooms[roomIndex].IsSafe)safeEntries.Add(RoomId);
        }
        internal void ExplicitlyEnd()
        {
            if(!CanConfirm)throw new InvalidOperationException("Surviving actual stage completion and explicit confirmation required.");
            State=ChapterStageState.ExplicitEnd;
        }
        internal void MarkDurable(CompletionReceipt receipt)
        {
            if(State!=ChapterStageState.ExplicitEnd||receipt==null||receipt.runId!=stamp.runId||receipt.stageId!=stamp.stageId||receipt.contractHash!=stamp.contractHash||receipt.generation!=stamp.generation)
                throw new InvalidOperationException("Foreign/unconfirmed chapter receipt.");
            State=ChapterStageState.Completed;Run.Close();
        }
        internal void Abandon()
        {
            if(State==ChapterStageState.Completed||State==ChapterStageState.Failed||State==ChapterStageState.Abandoned)return;
            if(State==ChapterStageState.ExplicitEnd)throw new InvalidOperationException("Resolve the same completion before leaving.");
            State=ChapterStageState.Abandoned;Detach();Run.Close();
        }
        private bool Objectives()=>Registered&&definition.rooms.All(room=>room.IsSafe?safeEntries.Contains(room.id):proofs.Count(p=>p.room==room.id)==1)&&
            proofs.All(p=>ReferenceEquals(p.source.Result,p.result)&&p.result.State==DeliveryState.Won&&p.result.Health>0&&p.source.Enemies.Count==p.enemies&&p.source.Enemies.All(e=>e.Health<=0));
        public ChapterObservation Observe()
        {
            var outcome=State==ChapterStageState.Completed||State==ChapterStageState.ExplicitEnd?RunOutcome.Completed:
                State==ChapterStageState.Failed?RunOutcome.Failed:State==ChapterStageState.Abandoned||State==ChapterStageState.Closed?RunOutcome.Abandoned:
                State==ChapterStageState.AwaitingConfirmation?RunOutcome.ReadyForExplicitEnd:RunOutcome.Running;
            return new ChapterObservation{stamp=Stamp,outcome=outcome,alive=Run.Health>0&&State!=ChapterStageState.Failed,objectivesSatisfied=Objectives(),explicitEnd=State==ChapterStageState.ExplicitEnd||State==ChapterStageState.Completed,terminalConditionId=Objectives()?terminalCondition:""};
        }
        public void Dispose(){Detach();Run?.Close();arrivalDoorLatch=null;State=ChapterStageState.Closed;}
    }
}
