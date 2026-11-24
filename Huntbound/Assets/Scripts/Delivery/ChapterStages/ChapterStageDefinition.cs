using System;
using System.Collections.Generic;
using UnityEngine;

namespace Delivery.ChapterStages
{
    [Serializable] public sealed class StageEnemy { public string role; public Vector2 position; public int health,guard; public float delay; }
    [Serializable] public sealed class StageRoom
    {
        public string id,kind,title,objective,environment;public StageEnemy[] enemies;
        public string walkFootprint;
        public bool IsSafe=>kind=="safe";
    }
    [Serializable] public sealed class StageDoor
    {
        public string id,from,to; public Vector2 exit,arrival;
        public bool IsReverse { get; private set; }
        // Both traversal and presentation read this direction from the same endpoint.
        public Vector2 ExitDirection=>Outward(exit);
        public static Vector2 Outward(Vector2 point)=>Math.Abs(point.x)>=Math.Abs(point.y)
            ?new Vector2(Math.Sign(point.x),0):new Vector2(0,Math.Sign(point.y));
        public StageDoor Reversed()=>new StageDoor{id=id,from=to,to=from,exit=arrival,arrival=exit,IsReverse=!IsReverse};
    }
    [Serializable] public sealed class ChapterStageDefinition
    {
        public int schemaVersion;
        public string id,title,completedTitle,completedMessage;
        public Vector2 arena,start,facing;
        public float doorWidth,triggerDepth;
        public StageRoom[] rooms;
        public StageDoor[] doors;
        public bool bidirectional;
        public static ChapterStageDefinition Load(string resource)
        {
            var asset=Resources.Load<TextAsset>(resource);
            var value=asset==null?null:JsonUtility.FromJson<ChapterStageDefinition>(asset.text);
            if(value==null)throw new ArgumentException("Missing chapter stage: "+resource);
            value.Validate();return value;
        }
        public void Validate()
        {
            if(schemaVersion!=1||string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(title)||!Finite(arena)||arena.x<=0||arena.y<=0||!Inside(start)||!Finite(facing)||facing.sqrMagnitude<.001f||
                !float.IsFinite(doorWidth)||doorWidth<=0||doorWidth>=arena.y*2||!float.IsFinite(triggerDepth)||triggerDepth<=0||triggerDepth>=arena.x||rooms==null||rooms.Length==0||doors==null||doors.Length!=rooms.Length-1)
                throw new ArgumentException("Invalid chapter stage shape.");
            if(bidirectional&&!id.StartsWith("MAIN_",StringComparison.Ordinal))throw new ArgumentException("Bidirectional rooms are main-only opt-in content.");
            var ids=new HashSet<string>();var exits=new HashSet<string>();
            for(int i=0;i<rooms.Length;i++)
            {
                var room=rooms[i];
                if(room==null||string.IsNullOrWhiteSpace(room.id)||!ids.Add(room.id)||string.IsNullOrWhiteSpace(room.title)||string.IsNullOrWhiteSpace(room.objective)||string.IsNullOrWhiteSpace(room.environment)||room.enemies==null||
                    !string.IsNullOrEmpty(room.kind)&&room.kind!="safe"&&room.kind!="combat"&&room.kind!="boss"||
                    (room.IsSafe?i!=0||i==rooms.Length-1||room.enemies.Length!=0:room.enemies.Length==0))
                    throw new ArgumentException("Invalid chapter room.");
                if(bidirectional&&string.IsNullOrWhiteSpace(room.walkFootprint))throw new ArgumentException("Bidirectional main rooms require a walk footprint.");
                if(room.kind=="boss"&&(i!=rooms.Length-1||room.enemies.Length!=1||room.enemies[0]?.role!="supervisor"))throw new ArgumentException("Chapter boss must be a solo final supervisor.");
                foreach(var enemy in room.enemies)
                    if(enemy==null||!KnownRole(enemy.role)||enemy.role=="supervisor"&&room.kind!="boss"||!Inside(enemy.position)||enemy.health<=0||enemy.guard<0||!float.IsFinite(enemy.delay)||enemy.delay<=0)
                        throw new ArgumentException("Invalid chapter enemy.");
                if(i==rooms.Length-1)continue;
                var door=doors[i];
                if(door==null||string.IsNullOrWhiteSpace(door.id)||!exits.Add(door.id)||door.from!=room.id||door.to!=rooms[i+1]?.id||!Inside(door.exit)||!Inside(door.arrival))
                    throw new ArgumentException("Chapter stage must have one forward exit.");
                if(bidirectional&&(door.exit.sqrMagnitude<.001f||door.arrival.sqrMagnitude<.001f||Vector2.Dot(door.ExitDirection,StageDoor.Outward(door.arrival))>-.99f))
                    throw new ArgumentException("Main door endpoints must face opposite world edges.");
            }
        }
        // Redelivery execution hashes predate the opt-in fields above. Keep its exact
        // old typed JSON shape instead of hashing new empty/default fields into old saves.
        public string ExecutionHashJson()
        {
            if(bidirectional||Array.Exists(rooms,room=>!string.IsNullOrEmpty(room.walkFootprint)))return JsonUtility.ToJson(this);
            var legacy=new LegacyDefinition{schemaVersion=schemaVersion,id=id,title=title,completedTitle=completedTitle,completedMessage=completedMessage,
                arena=arena,start=start,facing=facing,doorWidth=doorWidth,triggerDepth=triggerDepth,doors=doors,rooms=new LegacyRoom[rooms.Length]};
            for(int i=0;i<rooms.Length;i++)
            {
                var room=rooms[i];legacy.rooms[i]=new LegacyRoom{id=room.id,kind=room.kind,title=room.title,objective=room.objective,environment=room.environment,enemies=room.enemies};
            }
            return JsonUtility.ToJson(legacy);
        }
        [Serializable] private sealed class LegacyRoom
        { public string id,kind,title,objective,environment;public StageEnemy[] enemies; }
        [Serializable] private sealed class LegacyDefinition
        {
            public int schemaVersion; public string id,title,completedTitle,completedMessage;
            public Vector2 arena,start,facing;public float doorWidth,triggerDepth;
            public LegacyRoom[] rooms;public StageDoor[] doors;
        }
        internal static bool LegacyRole(string role)=>role=="patrol"||role=="red"||role=="purple"||role=="supervisor";
        private static bool KnownRole(string role)=>LegacyRole(role)||DeliveryEnemyExpansionCatalog.TryFind(role,out _);
        public bool Inside(Vector2 p)=>Finite(p)&&Math.Abs(p.x)<arena.x&&Math.Abs(p.y)<arena.y;
        private static bool Finite(Vector2 p)=>float.IsFinite(p.x)&&float.IsFinite(p.y);
    }
    public readonly struct ChapterRoomToken
    {
        public readonly Guid Run,Generation;
        public readonly long Entry;
        public readonly string Room;
        internal ChapterRoomToken(Guid run,Guid generation,long entry,string room){Run=run;Generation=generation;Entry=entry;Room=room;}
    }
    public enum ChapterStageState { Fighting, RoomCleared, AwaitingConfirmation, ExplicitEnd, Completed, Failed, Abandoned, Closed }
}
