using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class DeliveryView
{
    const double LaunchBridgeTimeEpsilon = 0.0000001;
    sealed class LaunchBridgeVisual { public SpriteRenderer sprite;public DeliveryProjectile source;public double at;public Vector3 from,to;public bool purple; }
    readonly Dictionary<long,LaunchBridgeVisual> enemyLaunchBridges=new();
    DeliveryRun enemyBridgeSource;int enemyBridgeGeneration;
    public int RenderedEnemyLaunchBridgeCount=>enemyLaunchBridges.Count;
    public bool TryGetEnemyLaunchBridge(long id,out Vector3 from,out Vector3 to)
    {
        if(enemyLaunchBridges.TryGetValue(id,out var value)){from=value.from;to=value.to;return true;}
        from=to=Vector3.zero;return false;
    }
    void RenderEnemyLaunchBridges()
    {
        if(!ReferenceEquals(enemyBridgeSource,Run)||enemyBridgeGeneration!=Run.Generation)
        {
            foreach(var value in enemyLaunchBridges.Values)Destroy(value.sprite.gameObject);
            enemyLaunchBridges.Clear();enemyBridgeSource=Run;enemyBridgeGeneration=Run.Generation;
        }
        var settings=enemyMotionCatalog?.launchBridge;
        if(settings==null)return;
        if(settings.frames==null||settings.starts==null||settings.alphas==null||settings.frames.Length==0||settings.frames.Length!=settings.starts.Length||settings.frames.Length!=settings.alphas.Length||settings.duration<=0||settings.span<=0)throw new ArgumentException("Invalid enemy launch bridge settings.");
        foreach(var shot in Run.Projectiles)
        {
            double launched=shot.ExpiresAt-shot.Attack.Definition.lifetime;
            double age=Run.Time-launched;
            if(!shot.Active||shot.Generation!=Run.Generation||age < -LaunchBridgeTimeEpsilon||age>=settings.duration||enemyLaunchBridges.ContainsKey(shot.Id))continue;
            var owner=Run.Enemies.Find(e=>e.Id==shot.OwnerId);if(owner==null)continue;
            var motion=enemyMotionCatalog.Find(owner,Run.Config);if(motion==null)continue;
            var clip=Array.Find(motion.clips,c=>c.state=="active"&&c.attackId==shot.Attack.Definition.id)??Array.Find(motion.clips,c=>c.state=="active"&&string.IsNullOrEmpty(c.attackId));
            if(clip==null||clip.frames.Length==0||enemyMotionCatalog.anchors==null)continue;
            var anchor=Array.Find(enemyMotionCatalog.anchors,a=>a.resource==clip.frames[0]);if(anchor==null)continue;
            // Recovering the launch time from expiry can round just above the current time.
            Vector2 spawn=shot.Position-shot.Velocity*(float)Math.Max(0,age);var local=anchor.muzzle;
            if(clip.facing=="mirror"&&shot.Velocity.x<0)local.x=-local.x;
            float scale=(owner.Profile?.scale??Run.Config.enemyScale)*clip.scale;
            Vector3 from=Ground(spawn)+ViewCamera.transform.right*local.x*scale+ViewCamera.transform.up*local.y*scale;
            Vector3 to=Ground(spawn)+Vector3.up*Run.Config.projectileHeight;
            var visual=Sprite("Enemy muzzle pressure link "+shot.Id,LoadSprite(settings.frames[0]),ActorSortingOrder(spawn.y)+1,true);
            enemyLaunchBridges.Add(shot.Id,new LaunchBridgeVisual{sprite=visual,source=shot,at=launched,from=from,to=to,purple=shot.Attack.Definition.absorbable});
        }
        foreach(long id in new List<long>(enemyLaunchBridges.Keys))
        {
            var visual=enemyLaunchBridges[id];double age=Run.Time-visual.at;
            if(age < -LaunchBridgeTimeEpsilon||age+LaunchBridgeTimeEpsilon>=settings.duration||!visual.source.Active||Run.State!=DeliveryState.Battle){Destroy(visual.sprite.gameObject);enemyLaunchBridges.Remove(id);continue;}
            int index=0;while(index+1<settings.starts.Length&&age+LaunchBridgeTimeEpsilon>=settings.starts[index+1])index++;
            visual.sprite.sprite=LoadSprite(settings.frames[index]);
            Vector3 fromScreen=ViewCamera.WorldToScreenPoint(visual.from),toScreen=ViewCamera.WorldToScreenPoint(visual.to);
            Vector3 end=ViewCamera.ScreenToWorldPoint(new Vector3(toScreen.x,toScreen.y,fromScreen.z));
            Vector3 delta=end-visual.from;float x=Vector3.Dot(delta,ViewCamera.transform.right),y=Vector3.Dot(delta,ViewCamera.transform.up);
            visual.sprite.transform.SetPositionAndRotation(visual.from,ViewCamera.transform.rotation*Quaternion.Euler(0,0,Mathf.Atan2(y,x)*Mathf.Rad2Deg));
            visual.sprite.transform.localScale=Vector3.one*(delta.magnitude/settings.span);
            Color color=visual.purple?settings.purple:settings.red;color.a*=settings.alphas[index];visual.sprite.color=color;
        }
    }
}
