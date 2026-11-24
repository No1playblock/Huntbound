using System;
using UnityEngine;

// Approved left/right source art is presentation only; the model remains the combat clock.
public sealed partial class DeliveryView
{
    private DeliveryApprovedLemSettings approvedLem;
    private ApprovedLemCache[] approvedLemCaches;
    private bool approvedLemAttack;
    private ApprovedLemCache approvedLemFacing;
    private DeliveryRun approvedLemLoopRun;
    private DeliveryApprovedLemLoop approvedLemLoop;
    private int approvedLemLoopGeneration;
    private double approvedLemLoopStart, approvedLemLoopTime;
    public string RenderedApprovedLemMotion { get; private set; }
    public int RenderedApprovedLemFrame { get; private set; } = -1;
    public double RenderedApprovedWalkPhase { get; private set; }
    private sealed class ApprovedLemCache
    {
        public DeliveryApprovedLemFacing data;
        public Sprite[] walk, idle, run, dodge;
        public Sprite[][] attacks;
        public Sprite[] foregrounds;
    }
    private void InitializeApprovedLem()
    {
        var asset = Resources.Load<TextAsset>("Delivery/LemApproved/Clips");
        if (asset == null) return;
        approvedLem = JsonUtility.FromJson<DeliveryApprovedLemSettings>(asset.text);
        approvedLem.Validate();
        approvedLemCaches = new ApprovedLemCache[2];
        for (int d=0;d<2;d++)
        {
            var data=approvedLem.facings[d];
            var cache=new ApprovedLemCache { data=data,walk=Array.ConvertAll(data.walkSprites,LoadSprite),
                idle=Array.ConvertAll(data.idle.sprites,LoadSprite), run=Array.ConvertAll(data.run.sprites,LoadSprite),
                dodge=data.dodge==null?null:Array.ConvertAll(data.dodge.sprites,LoadSprite),
                attacks=new Sprite[2][],foregrounds=new Sprite[2] };
            approvedLemCaches[d]=cache;
            for (int step=0;step<2;step++)
            {
                var clip=data.attacks[step];cache.attacks[step]=Array.ConvertAll(clip.sprites,LoadSprite);
                var source=cache.attacks[step][clip.contactFrame];
                // A geometry-only crop of the approved contact PNG, not the old hook pose or a new image.
                var patch=UnityEngine.Sprite.Create(source.texture,source.rect,new Vector2(source.pivot.x/source.rect.width,source.pivot.y/source.rect.height),
                    source.pixelsPerUnit,0,SpriteMeshType.FullRect);
                Vector2 Pixel(float x,float y)=>new((x-source.pivot.x)/source.pixelsPerUnit,
                    (source.rect.height-y-source.pivot.y)/source.pixelsPerUnit);
                var min=clip.foregroundMin;var max=clip.foregroundMax;
                Vector2[] vertices;
                if(clip.foregroundPolygon!=null && clip.foregroundPolygon.Length>=3)
                    vertices=Array.ConvertAll(clip.foregroundPolygon,p=>Pixel(p.x,p.y));
                else vertices=new[]{Pixel(min.x,max.y),Pixel(max.x,max.y),Pixel(max.x,min.y),Pixel(min.x,min.y)};
                var triangles=new ushort[(vertices.Length-2)*3];
                for(int i=0;i<vertices.Length-2;i++){triangles[i*3]=0;triangles[i*3+1]=(ushort)(i+1);triangles[i*3+2]=(ushort)(i+2);}
                patch.OverrideGeometry(vertices,triangles);
                patch.name="Approved Lem hook "+data.id+" "+(step+1);cache.foregrounds[step]=patch;
            }
        }
    }
    private bool IsApprovedLemHorizontal(Vector2 direction)
    {
        if (approvedLem == null) return false;
        foreach (var cache in lemDirectionCaches) if (cache.data.Matches(direction)) return false;
        return true;
    }
    private void ApplyApprovedLemPose()
    {
        approvedLemAttack=false;approvedLemFacing=null;RenderedApprovedLemMotion=null;RenderedApprovedLemFrame=-1;RenderedApprovedWalkPhase=0;
        if (approvedLemCaches==null || Run.State!=DeliveryState.Battle || Run.Absorbing || Run.Resending)
        {
            approvedLemLoop=null;
            return;
        }
        if (Run.Dodging)
        {
            approvedLemLoop=null;
            if (!IsApprovedLemHorizontal(Run.DodgeForward)) return;
            var facing=Array.Find(approvedLemCaches,c=>c.data.id==(Run.DodgeForward.x<0?"left":"right"));
            if (facing?.dodge==null) return;
            var clip=facing.data.dodge;
            double phase=Run.DodgeProgress*clip.duration;
            int frame=0;
            while(frame+1<clip.starts.Length && clip.starts[frame+1]<=phase+.0000001) frame++;
            PlayerSprite.sprite=facing.dodge[frame];PlayerSprite.flipX=false;
            RenderedApprovedLemMotion="dodge-"+facing.data.id;RenderedApprovedLemFrame=frame;
            return;
        }
        bool left=(Run.Step>0?Run.AttackForward:Run.Forward).x<0;
        var cache=Array.Find(approvedLemCaches,c=>c.data.id==(left?"left":"right"));
        if (Run.Step>0)
        {
            approvedLemLoop=null;
            if (!IsApprovedLemHorizontal(Run.AttackForward)) return;
            var clip=cache.data.attacks[Run.Step-1];
            int frame=clip.Frame(Run.AttackElapsed,Run.Config.clips[Run.Step-1],Run.Step==1?Run.Config.EffectiveComboLinkAt:Run.Config.clips[1].duration);
            PlayerSprite.sprite=cache.attacks[Run.Step-1][frame];PlayerSprite.flipX=false;
            approvedLemAttack=true;approvedLemFacing=cache;RenderedApprovedLemMotion="attack-"+cache.data.id;
            RenderedApprovedLemFrame=frame;
        }
        else if (IsApprovedLemHorizontal(Run.Forward) && (RenderedWalkFrame<0 || walkSpeedFraction>=approvedLem.runSpeedFraction))
        {
            bool moving=RenderedWalkFrame>=0;
            var loop=moving?cache.data.run:cache.data.idle;
            double time=Run.Time;
            if (approvedLemLoop!=loop || !ReferenceEquals(approvedLemLoopRun,Run) ||
                approvedLemLoopGeneration!=Run.Generation || time<approvedLemLoopTime)
            {
                approvedLemLoop=loop;
                approvedLemLoopRun=Run;
                approvedLemLoopGeneration=Run.Generation;
                approvedLemLoopStart=time;
            }
            approvedLemLoopTime=time;
            int frame=loop.Frame(time-approvedLemLoopStart);
            PlayerSprite.sprite=(moving?cache.run:cache.idle)[frame];
            PlayerSprite.flipX=false;
            RenderedApprovedLemMotion=(moving?"run-":"idle-")+cache.data.id;
            RenderedApprovedLemFrame=frame;
        }
        else if (RenderedWalkFrame>=0)
        {
            approvedLemLoop=null;
            RenderedApprovedWalkPhase=walkDistance/Run.Config.speed%approvedLem.walkDuration;
            int frame=0;while(frame+1<cache.walk.Length && cache.data.walkStarts[frame+1]<=RenderedApprovedWalkPhase)frame++;
            PlayerSprite.sprite=cache.walk[frame];PlayerSprite.flipX=false;
            RenderedApprovedLemMotion="walk-"+cache.data.id;RenderedApprovedLemFrame=frame;
        }
        else approvedLemLoop=null;
    }
    private void DisposeApprovedLem()
    {
        if(approvedLemCaches!=null)foreach(var cache in approvedLemCaches)
            if(cache!=null)foreach(var sprite in cache.foregrounds)if(sprite!=null)Destroy(sprite);
        approvedLemCaches=null;approvedLem=null;approvedLemAttack=false;approvedLemFacing=null;
        approvedLemLoop=null;approvedLemLoopRun=null;
    }
}

[Serializable] public sealed class DeliveryApprovedLemSettings
{
    public int schema;
    public float walkDuration;
    public float runSpeedFraction;
    public DeliveryApprovedLemFacing[] facings;
    public void Validate()
    {
        if(schema!=1 || !float.IsFinite(walkDuration) || walkDuration<=0 || facings?.Length!=2 ||
            !float.IsFinite(runSpeedFraction) || runSpeedFraction<=0 || runSpeedFraction>1)
            throw new ArgumentException("Invalid approved Lem clips.");
        foreach(string id in new[]{"left","right"})
        {
            var data=Array.Find(facings,d=>d?.id==id);
            if(data==null || data.walkSprites?.Length!=11 || data.walkStarts?.Length!=11 || data.attacks?.Length!=2)
                throw new ArgumentException("Invalid approved Lem facing.");
            if(data.idle==null || data.run==null)
                throw new ArgumentException("Missing approved Lem idle or run loop.");
            data.idle.Validate(4);
            data.run.Validate(10);
            for(int i=0;i<11;i++)if(string.IsNullOrWhiteSpace(data.walkSprites[i]) || !float.IsFinite(data.walkStarts[i]) ||
                data.walkStarts[i]<0 || data.walkStarts[i]>=walkDuration || (i==0?data.walkStarts[i]!=0:data.walkStarts[i]<=data.walkStarts[i-1]))
                throw new ArgumentException("Invalid approved walk frames.");
            foreach(var c in data.attacks)
                if(c?.sprites?.Length!=4 || c.starts?.Length!=4 || c.contactFrame<1 || c.contactFrame>2 ||
                    c.starts[0]!=0 || !float.IsFinite(c.duration) || c.duration<=0 ||
                    c.foregroundMax.x<=c.foregroundMin.x || c.foregroundMax.y<=c.foregroundMin.y)
                    throw new ArgumentException("Invalid approved attack frames.");
            data.dodge?.Validate(6);
        }
    }
}
[Serializable] public sealed class DeliveryApprovedLemFacing
{
    public string id;
    public string[] walkSprites;
    public float[] walkStarts;
    public DeliveryApprovedLemLoop idle, run;
    // Non-looping: sampled explicitly against the model's DodgeProgress.
    public DeliveryApprovedLemLoop dodge;
    public DeliveryApprovedLemAttack[] attacks;
}
[Serializable] public sealed class DeliveryApprovedLemLoop
{
    public string[] sprites;
    public float[] starts;
    public float duration;
    public void Validate(int count)
    {
        if(sprites?.Length!=count || starts?.Length!=count || starts[0]!=0 ||
            !float.IsFinite(duration) || duration<=0)
            throw new ArgumentException("Invalid approved Lem loop.");
        for(int i=0;i<count;i++)
            if(string.IsNullOrWhiteSpace(sprites[i]) || !float.IsFinite(starts[i]) ||
                starts[i]>=duration || (i>0 && starts[i]<=starts[i-1]))
                throw new ArgumentException("Invalid approved Lem loop frame.");
    }
    public int Frame(double elapsed)
    {
        double phase=(elapsed+.000001)%duration;
        int index=0;
        while(index+1<starts.Length && starts[index+1]<=phase)index++;
        return index;
    }
}
[Serializable] public sealed class DeliveryApprovedLemAttack
{
    public string[] sprites;
    public float[] starts;
    public float duration;
    public int contactFrame;
    public Vector2 foregroundMin,foregroundMax;
    public Vector2[] foregroundPolygon;
    public int Frame(double modelElapsed,DeliveryClip model,double visualEnd)
    {
        // Warp anticipation and recovery independently around the existing committed impact.
        double contact=starts[contactFrame];
        double visual=modelElapsed<=model.ImpactTime?contact*Math.Clamp(modelElapsed/model.ImpactTime,0,1):
            contact+(duration-contact)*Math.Clamp((modelElapsed-model.ImpactTime)/(Math.Min(model.duration,visualEnd)-model.ImpactTime),0,1);
        int i=0;while(i+1<sprites.Length && starts[i+1]<=visual+.0000001)i++;
        return i;
    }
}
