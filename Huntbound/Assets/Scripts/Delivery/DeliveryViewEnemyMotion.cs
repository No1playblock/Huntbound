using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class DeliveryView
{
    DeliveryEnemyMotionPlayer enemyMotionPlayer;
    DeliveryEnemyMotionCatalog enemyMotionCatalog;
    readonly Dictionary<string,Sprite> enemyMotionSprites=new();
    readonly Dictionary<int,DeliveryEnemyMotionFrame> renderedEnemyMotions=new();
    public bool TryGetEnemyMotion(int enemyId,out DeliveryEnemyMotionFrame frame)=>renderedEnemyMotions.TryGetValue(enemyId,out frame);
    DeliveryEnemyMotionFrame EnemyMotion(DeliveryEnemy enemy,bool flipped)
    {
        if(enemyMotionPlayer==null)
        {
            var asset=Resources.Load<TextAsset>("Delivery/EnemyMotion/Catalog");
            if(asset==null)throw new ArgumentException("Missing Delivery/EnemyMotion/Catalog.");
            enemyMotionCatalog=JsonUtility.FromJson<DeliveryEnemyMotionCatalog>(asset.text);
            enemyMotionPlayer=new DeliveryEnemyMotionPlayer(enemyMotionCatalog);
        }
        var frame=enemyMotionPlayer.Sample(Run,enemy,hitClock.Time,flipped);
        renderedEnemyMotions[enemy.Id]=frame;return frame;
    }
    Sprite EnemyMotionSprite(DeliveryEnemyMotionFrame frame,Sprite fallback)
    {
        if(string.IsNullOrEmpty(frame.Resource))return fallback;
        if(!enemyMotionSprites.TryGetValue(frame.Resource,out var sprite))enemyMotionSprites.Add(frame.Resource,sprite=LoadSprite(frame.Resource));
        return sprite;
    }
    void ForgetEnemyMotion(int enemyId){enemyMotionPlayer?.Remove(enemyId);renderedEnemyMotions.Remove(enemyId);}
}
