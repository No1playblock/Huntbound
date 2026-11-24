using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public sealed class DeliveryEnemyMotionClip
{
    public string state,attackId,facing;
    public string[] frames;
    public float[] starts;
    public float duration,scale;
    public Vector2 offset;
    public bool loop,hideAfter,placeholder;
    public int FrameAt(double elapsed)
    {
        const double epsilon=.0000001;
        double at=loop?elapsed%duration:Math.Min(elapsed,duration);
        if(loop&&duration-at<epsilon)at=0;
        int index=0;while(index+1<starts.Length&&at+epsilon>=starts[index+1])index++;
        return index;
    }
}
[Serializable] public sealed class DeliveryEnemyMotionProfile
{
    public string id,baseSprite;
    public string[] profileIds;
    public bool placeholder;
    public DeliveryEnemyMotionClip[] clips;
}
[Serializable] public sealed class DeliveryEnemyMotionCatalog
{
    public int schemaVersion;
    public float spawnSeconds,hurtSeconds,guardBreakSeconds,absorbedSeconds,turnSeconds,movementHoldSeconds,movementEpsilon;
    public Color movementCueColor;
    public float movementCueWidth;
    public DeliveryEnemyMuzzleAnchor[] anchors;
    public DeliveryEnemyLaunchBridge launchBridge;
    public DeliveryEnemyMotionProfile[] profiles;
    public void Validate()
    {
        if(schemaVersion!=1||profiles==null||!Positive(spawnSeconds)||!Positive(hurtSeconds)||!Positive(guardBreakSeconds)||
            !Positive(absorbedSeconds)||!Positive(turnSeconds)||!Positive(movementHoldSeconds)||!Positive(movementEpsilon)||!Positive(movementCueWidth)||movementCueColor.a<=0)
            throw new ArgumentException("Invalid Delivery/EnemyMotion/Catalog settings.");
        var ids=new HashSet<string>();var owners=new HashSet<string>();
        if(anchors!=null)
        {
            var resources=new HashSet<string>();
            foreach(var anchor in anchors)if(anchor==null||string.IsNullOrWhiteSpace(anchor.resource)||!resources.Add(anchor.resource)||!float.IsFinite(anchor.muzzle.x)||!float.IsFinite(anchor.muzzle.y))throw new ArgumentException("Invalid enemy muzzle anchor.");
        }
        if(launchBridge!=null)
        {
            var fx=launchBridge;
            if(fx.frames==null||fx.starts==null||fx.alphas==null||fx.frames.Length==0||fx.frames.Length!=fx.starts.Length||fx.frames.Length!=fx.alphas.Length||!Positive(fx.duration)||!Positive(fx.span)||fx.starts[0]!=0)throw new ArgumentException("Invalid enemy launch bridge.");
            for(int i=0;i<fx.frames.Length;i++)if(string.IsNullOrWhiteSpace(fx.frames[i])||!float.IsFinite(fx.starts[i])||fx.starts[i]<0||fx.starts[i]>=fx.duration||i>0&&fx.starts[i]<=fx.starts[i-1]||!float.IsFinite(fx.alphas[i])||fx.alphas[i]<0||fx.alphas[i]>1)throw new ArgumentException("Invalid enemy launch bridge frame.");
        }
        foreach(var profile in profiles)
        {
            if(profile==null||string.IsNullOrWhiteSpace(profile.id)||!ids.Add(profile.id)||profile.profileIds==null||profile.clips==null||string.IsNullOrWhiteSpace(profile.baseSprite))throw new ArgumentException("Invalid enemy motion profile.");
            foreach(string owner in profile.profileIds)if(string.IsNullOrWhiteSpace(owner)||!owners.Add(owner))throw new ArgumentException("Duplicate enemy motion owner: "+owner);
            var clips=new HashSet<string>();
            foreach(var clip in profile.clips)
            {
                if(clip==null||!StateNames.Contains(clip.state)||!clips.Add(clip.state+":"+clip.attackId)||clip.frames==null||clip.starts==null||
                    clip.frames.Length==0||clip.frames.Length!=clip.starts.Length||!Positive(clip.duration)||!Positive(clip.scale)||
                    !float.IsFinite(clip.offset.x)||!float.IsFinite(clip.offset.y)||clip.facing!="mirror"&&clip.facing!="fixed"||clip.starts[0]!=0||
                    clip.loop&&(clip.state=="warning"||clip.state=="active"||clip.state=="death"))throw new ArgumentException("Invalid enemy motion clip: "+profile.id);
                for(int i=0;i<clip.frames.Length;i++)if(string.IsNullOrWhiteSpace(clip.frames[i])||!float.IsFinite(clip.starts[i])||clip.starts[i]>=clip.duration||i>0&&clip.starts[i]<=clip.starts[i-1])throw new ArgumentException("Invalid enemy motion frame: "+profile.id);
            }
        }
    }
    static bool Positive(float value)=>float.IsFinite(value)&&value>0;
    static readonly HashSet<string> StateNames=new(){"spawn","idle","move","turn","warning","active","recovery","hurt","guard-break","absorbed","death"};
    public DeliveryEnemyMotionProfile Find(DeliveryEnemy enemy,DeliveryConfig config)
    {
        if(enemy.Profile!=null)foreach(var profile in profiles)if(Array.IndexOf(profile.profileIds,enemy.Profile.id)>=0)return profile;
        string sprite=enemy.Profile?.sprite??config.enemySprite;
        foreach(var profile in profiles)if(profile.profileIds.Length==0&&profile.baseSprite==sprite)return profile;
        foreach(var profile in profiles)if(!profile.placeholder&&profile.baseSprite==sprite)return profile;
        return null;
    }
}
[Serializable] public sealed class DeliveryEnemyMuzzleAnchor { public string resource;public Vector2 muzzle; }
[Serializable] public sealed class DeliveryEnemyLaunchBridge
{
    public string[] frames;
    public float[] starts,alphas;
    public float duration,span;
    public Color red,purple;
}
public readonly struct DeliveryEnemyMotionFrame
{
    public readonly string Profile,State,AttackId,Resource;
    public readonly int Frame;
    public readonly bool Visible,Placeholder,Mirror;
    public readonly float Scale;
    public readonly Vector2 Offset;
    public DeliveryEnemyMotionFrame(string profile,string state,string attackId,DeliveryEnemyMotionClip clip,int frame,bool visible,bool placeholder)
    {Profile=profile;State=state;AttackId=attackId;Resource=clip?.frames[frame];Frame=clip==null?-1:frame;Visible=visible;Placeholder=placeholder;Mirror=clip==null||clip.facing=="mirror";Scale=clip?.scale??1;Offset=clip?.offset??Vector2.zero;}
}

// Read-only presentation observer. Never invokes attacks, damage, absorption or persistence.
public sealed class DeliveryEnemyMotionPlayer
{
    sealed class Track
    {
        public Vector2 position;
        public bool flipped,dead;
        public double born,deathAt,movedUntil,turnedUntil,hitAt=double.NegativeInfinity;
        public long hitId;
        public bool guardBroken;
    }
    readonly DeliveryEnemyMotionCatalog catalog;
    readonly Dictionary<int,Track> tracks=new();
    DeliveryRun source;int generation;double previousTime,previousClock;
    public DeliveryEnemyMotionPlayer(DeliveryEnemyMotionCatalog catalog){this.catalog=catalog??throw new ArgumentNullException(nameof(catalog));catalog.Validate();}
    public void Reset(){source=null;tracks.Clear();}
    public void Remove(int enemyId)=>tracks.Remove(enemyId);
    public DeliveryEnemyMotionFrame Sample(DeliveryRun run,DeliveryEnemy enemy,double clock,bool flipped)
    {
        if(run==null||enemy==null||!double.IsFinite(clock))throw new ArgumentException("Invalid enemy motion sample.");
        if(!ReferenceEquals(source,run)||generation!=run.Generation||run.Time<previousTime||clock<previousClock)
        {tracks.Clear();source=run;generation=run.Generation;}
        previousTime=run.Time;previousClock=clock;
        var profile=catalog.Find(enemy,run.Config);
        bool existing=tracks.TryGetValue(enemy.Id,out var track);
        if(!existing)
        {
            track=new Track{position=enemy.Position,flipped=flipped,born=clock,dead=enemy.Health<=0,deathAt=double.NegativeInfinity};
            tracks.Add(enemy.Id,track);
            foreach(var hit in run.DamageHits)if(hit.EnemyId==enemy.Id&&hit.Generation==run.Generation)track.hitId=Math.Max(track.hitId,hit.Id);
        }
        if((enemy.Position-track.position).sqrMagnitude>catalog.movementEpsilon*catalog.movementEpsilon)track.movedUntil=clock+catalog.movementHoldSeconds;
        if(flipped!=track.flipped)track.turnedUntil=clock+catalog.turnSeconds;
        track.position=enemy.Position;track.flipped=flipped;
        foreach(var hit in run.DamageHits)
        {
            if(hit.EnemyId!=enemy.Id||hit.Generation!=run.Generation||hit.Id<=track.hitId)continue;
            track.hitId=hit.Id;track.hitAt=clock;track.guardBroken=hit.GuardBefore>0&&hit.GuardAfter==0;
        }
        if(enemy.Health<=0&&!track.dead){track.dead=true;track.deathAt=clock;}
        var attack=enemy.Attack;string attackId=attack?.Definition.id;
        bool ownerPhaseActive=attack!=null&&!attack.Completed&&(!attack.Cancelled||attack.Definition.kind=="projectile");
        string state;double elapsed;bool phase=false;
        if(enemy.Health<=0){state="death";elapsed=clock-track.deathAt;}
        else if(enemy.Phase==DeliveryEnemyPhase.Warning&&ownerPhaseActive){state="warning";elapsed=run.Time-enemy.PhaseStarted;phase=true;}
        else if(enemy.Phase==DeliveryEnemyPhase.Charge&&ownerPhaseActive){state="active";elapsed=run.Time-enemy.PhaseStarted;phase=true;}
        else if(clock-track.hitAt<(track.guardBroken?catalog.guardBreakSeconds:catalog.hurtSeconds)){state=track.guardBroken?"guard-break":"hurt";elapsed=clock-track.hitAt;}
        else if(enemy.Phase==DeliveryEnemyPhase.Rest&&attack?.Cancelled==true&&attack.Definition.kind=="dash"&&attack.Generation==run.Generation&&run.StoredAttack?.SourceInstanceId==attack.Id&&run.Time-enemy.PhaseStarted<catalog.absorbedSeconds){state="absorbed";elapsed=run.Time-enemy.PhaseStarted;}
        else if(enemy.Phase==DeliveryEnemyPhase.Rest&&attack?.Completed==true){state="recovery";elapsed=run.Time-enemy.PhaseStarted;phase=true;}
        else if(clock-track.born<catalog.spawnSeconds){state="spawn";elapsed=clock-track.born;}
        else if(clock<track.turnedUntil){state="turn";elapsed=catalog.turnSeconds-(track.turnedUntil-clock);}
        else if(clock<track.movedUntil){state="move";elapsed=clock-track.born;}
        else {state="idle";elapsed=clock-track.born;}
        DeliveryEnemyMotionClip clip=null;
        if(profile!=null)
        {
            clip=Array.Find(profile.clips,c=>c.state==state&&c.attackId==attackId);
            clip??=Array.Find(profile.clips,c=>c.state==state&&string.IsNullOrEmpty(c.attackId));
        }
        bool placeholder=clip==null||profile.placeholder||clip.placeholder;
        if(clip!=null&&phase)
        {
            double duration=enemy.NextEvent-enemy.PhaseStarted;
            elapsed=duration>0?Math.Clamp(elapsed/duration,0,1)*clip.duration:clip.duration;
        }
        bool visible=enemy.Health>0||clip!=null&&!placeholder&&double.IsFinite(elapsed)&&(!clip.hideAfter||elapsed<clip.duration);
        int frame=clip==null?0:clip.FrameAt(Math.Max(0,elapsed));
        return new DeliveryEnemyMotionFrame(profile?.id,state,attackId,clip,frame,visible,placeholder);
    }
}
