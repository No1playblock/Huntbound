using System;
using UnityEngine;

[Serializable]
public sealed class DeliveryAttackDefinition
{
    public string id, kind, resendId, signalStyleId, sourceSilhouetteId;
    public bool absorbable;
    public float warningSeconds, duration, distance, width, radius;
    public float speed, lifetime, recoverySeconds, aimLockSeconds;
    public int damage;
    public bool IsMovement => kind=="lateral"||kind=="lateral-right";
    public DeliveryAttackDefinition Snapshot() => (DeliveryAttackDefinition)MemberwiseClone();
}

[Serializable]
public sealed class DeliveryEnemyProfile
{
    public string id, sprite, displayName, warningText;
    public float scale, signalLift;
    public Vector2 shadowSize;
    public string[] pattern;
    public DeliveryEnemyProfile Snapshot()
    {
        var copy = (DeliveryEnemyProfile)MemberwiseClone();
        copy.pattern = pattern == null ? null : (string[])pattern.Clone();
        return copy;
    }
}

public sealed class DeliveryProjectile
{
    public DeliveryAttackInstance Attack { get; }
    public long Id => Attack.Id;
    public int OwnerId => Attack.OwnerId;
    public int Generation => Attack.Generation;
    public Vector2 Position { get; internal set; }
    public Vector2 Velocity { get; }
    public double ExpiresAt { get; }
    public bool Completed { get; internal set; }
    public bool Cancelled { get; internal set; }
    public bool Active => !Completed && !Cancelled && !Attack.Cancelled;
    internal DeliveryProjectile(DeliveryAttackInstance attack, Vector2 position, Vector2 velocity, double expiresAt)
    { Attack = attack; Position = position; Velocity = velocity; ExpiresAt = expiresAt; }
}

[Serializable]
public sealed class DeliveryResendDefinition
{
    public string id, kind;
    public float duration, distance, width, speed, lifetime;
    public int damage, guardDamage;
    internal double ProjectileFlightSeconds => System.Math.Min(lifetime, distance / speed);
    public DeliveryResendDefinition Snapshot() => (DeliveryResendDefinition)MemberwiseClone();
}

public sealed class DeliveryAttackInstance
{
    public long Id { get; }
    public int OwnerId { get; }
    public int Generation { get; }
    public DeliveryAttackDefinition Definition { get; }
    public DeliveryResendDefinition Resend { get; }
    public string SourceKind { get; }
    public string SourceSilhouetteId { get; }
    public bool Cancelled { get; internal set; }
    public bool Completed { get; internal set; }
    internal DeliveryAttackInstance(long id, int owner, int generation, DeliveryAttackDefinition definition, DeliveryResendDefinition resend)
    {
        Id = id; OwnerId = owner; Generation = generation;
        Definition = definition.Snapshot(); Resend = resend?.Snapshot();
        SourceKind = string.IsNullOrEmpty(definition.kind) ? resend?.kind : definition.kind;
        SourceSilhouetteId = definition.sourceSilhouetteId;
    }
}

public sealed class DeliveryStoredAttack
{
    public long SourceInstanceId { get; }
    public int SourceOwnerId { get; }
    public string SourceKind { get; }
    public string SourceSilhouetteId { get; }
    public DeliveryResendDefinition Resend { get; }
    internal DeliveryStoredAttack(DeliveryAttackInstance source)
    { SourceInstanceId = source.Id; SourceOwnerId = source.OwnerId; SourceKind = source.SourceKind; SourceSilhouetteId = source.SourceSilhouetteId; Resend = source.Resend.Snapshot(); }
}

public sealed class DeliveryResentProjectile
{
    public long Id { get; }
    public long SourceInstanceId { get; }
    public string SourceSilhouetteId { get; }
    public int Generation { get; }
    public Vector2 Position { get; internal set; }
    public Vector2 Velocity { get; }
    public double ExpiresAt { get; }
    private readonly DeliveryResendDefinition definition;
    public DeliveryResendDefinition Definition => definition.Snapshot();
    public bool Active { get; internal set; } = true;
    internal DeliveryResentProjectile(long id, DeliveryStoredAttack source, int generation, Vector2 position, Vector2 direction, double at, DeliveryResendDefinition value)
    { Id=id; SourceInstanceId=source.SourceInstanceId; SourceSilhouetteId=source.SourceSilhouetteId; Generation=generation; Position=position; definition=value.Snapshot(); Velocity=direction*value.speed; ExpiresAt=at+value.ProjectileFlightSeconds; }
}
public sealed class DeliveryAttackLaunch
{
    public readonly long Id, SourceInstanceId;
    public readonly int Generation, SourceOwnerId;
    public readonly double At;
    public readonly bool IsResend;
    public readonly string SourceKind, ResendKind, SourceSilhouetteId;
    public readonly Vector2 Position, Direction;
    internal DeliveryAttackLaunch(long id,int generation,double at,bool resend,string sourceKind,string resendKind,int owner,long instance,string silhouette,Vector2 position,Vector2 direction)
    { Id=id; Generation=generation; At=at; IsResend=resend; SourceKind=sourceKind; ResendKind=resendKind; SourceOwnerId=owner; SourceInstanceId=instance; SourceSilhouetteId=silhouette; Position=position; Direction=direction; }
}
