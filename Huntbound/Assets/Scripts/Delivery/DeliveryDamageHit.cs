using System;
using UnityEngine;

public enum DeliveryDamageKind { Basic, Resend }

// A value snapshot taken after the rule has applied damage, before terminal callbacks.
// Basic Step is 1/2; a resend has Step 0. Amounts are actual deltas, including overkill clamping.
public readonly struct DeliveryDamageHit
{
    public readonly long Id;
    public readonly int Generation, EnemyId, AttackId, Step;
    public readonly DeliveryDamageKind Kind;
    public readonly Vector2 Position;
    public readonly double At;
    public readonly int HpBefore, HpAfter, GuardBefore, GuardAfter;
    public int ActualHpDamage => Math.Max(0, HpBefore - HpAfter);
    public int ActualGuardDamage => Math.Max(0, GuardBefore - GuardAfter);

    internal DeliveryDamageHit(long id, int generation, int enemyId, Vector2 position, double at,
        DeliveryDamageKind kind, int attackId, int step, int hpBefore, int hpAfter, int guardBefore, int guardAfter)
    {
        Id = id; Generation = generation; EnemyId = enemyId; Position = position; At = at;
        Kind = kind; AttackId = attackId; Step = step;
        HpBefore = hpBefore; HpAfter = hpAfter; GuardBefore = guardBefore; GuardAfter = guardAfter;
    }
}
