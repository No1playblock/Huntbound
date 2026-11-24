using UnityEngine;

public enum DeliveryEnemyActiveKind { Dash, Pulse, Lateral }

// Immutable facts from a committed model transition; no renderer/animation polling.
public readonly struct DeliveryEnemyActive
{
    public readonly DeliveryRun Run;
    public readonly int Generation, OwnerId;
    public readonly long AttackInstanceId;
    public readonly string AttackDefinitionId;
    public readonly DeliveryEnemyActiveKind Kind;
    public readonly double At;
    public readonly Vector2 Position, Direction;

    public DeliveryEnemyActive(DeliveryRun run, int generation, int owner, long instance,
        string definition, DeliveryEnemyActiveKind kind, double at, Vector2 position, Vector2 direction)
    {
        Run = run; Generation = generation; OwnerId = owner; AttackInstanceId = instance;
        AttackDefinitionId = definition; Kind = kind; At = at; Position = position; Direction = direction;
    }
}
