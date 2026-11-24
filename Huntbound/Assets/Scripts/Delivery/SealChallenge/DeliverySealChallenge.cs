using System;
using UnityEngine;

// TEST-only rule adapter. No UI, resources loader, product ledger or reward writer.
public enum DeliverySealChallengeState { Fighting, Preparing, Eligible, Completed, Failed, Closed }

[Serializable]
public sealed class DeliverySealChallengeRound
{
    public string id;
    public DeliveryConfig combat;
}

[Serializable]
public sealed class DeliverySealChallengeDefinition
{
    public string id;
    public bool testOnly;
    public double preparationSeconds;
    public string rewardContract;
    public int rewardQuantity;
    public DeliverySealChallengeRound[] rounds;

    public DeliverySealChallengeDefinition Snapshot()
    {
        var copy = JsonUtility.FromJson<DeliverySealChallengeDefinition>(JsonUtility.ToJson(this));
        if (!copy.testOnly || string.IsNullOrWhiteSpace(copy.id) || !copy.id.StartsWith("TEST-", StringComparison.Ordinal) ||
            copy.rewardContract != "TEST-NO-PRODUCT-REWARD" || copy.rewardQuantity != 0 ||
            double.IsNaN(copy.preparationSeconds) || double.IsInfinity(copy.preparationSeconds) || copy.preparationSeconds < 0 ||
            copy.rounds == null || copy.rounds.Length != 2)
            throw new ArgumentException("Seal challenge requires TEST-only two-round data and no product reward.");
        for (int i = 0; i < copy.rounds.Length; i++)
        {
            var round = copy.rounds[i];
            if (round == null || string.IsNullOrWhiteSpace(round.id) || i > 0 && round.id == copy.rounds[0].id)
                throw new ArgumentException("Seal challenge round IDs must be distinct.");
            round.combat = DeliveryConfig.Parse(JsonUtility.ToJson(round.combat));
            if (i > 0 && round.combat.health != copy.rounds[0].combat.health)
                throw new ArgumentException("Both rounds must use the same maximum HP.");
            if (i > 0 && round.combat.arena != copy.rounds[0].combat.arena)
                throw new ArgumentException("Both rounds must use the same battlefield bounds.");
        }
        return copy;
    }
}

public readonly struct DeliverySealChallengeToken : IEquatable<DeliverySealChallengeToken>
{
    public readonly Guid RunId;
    public readonly int Round;
    public DeliverySealChallengeToken(Guid runId, int round) { RunId = runId; Round = round; }
    public bool Equals(DeliverySealChallengeToken other) => RunId == other.RunId && Round == other.Round;
    public override bool Equals(object obj) => obj is DeliverySealChallengeToken token && Equals(token);
    public override int GetHashCode() => RunId.GetHashCode() ^ Round;
}

public sealed class DeliverySealChallengeCompletion
{
    public Guid RunId { get; }
    public int ClearedRounds { get; }
    public bool TestOnly => true;
    internal DeliverySealChallengeCompletion(Guid id, int rounds) { RunId = id; ClearedRounds = rounds; }
}

public sealed class DeliverySealChallenge
{
    private readonly DeliverySealChallengeDefinition definition;
    private DeliveryStoredAttack stored;
    private double preparationLeft, dodgeReadyAt;
    private int cleared;
    public Guid RunId { get; private set; }
    public int RoundIndex { get; private set; }
    public int ClearedRounds => cleared;
    public int TotalRounds => definition.rounds.Length;
    public double Time { get; private set; }
    public double PreparationRemaining => preparationLeft;
    public int Health { get; private set; }
    public int MaxHealth => definition.rounds[0].combat.health;
    public DeliveryStoredAttack StoredAttack => DeliveryBattleResult.CopyStored(stored);
    public DeliverySealChallengeState State { get; private set; }
    public DeliveryRun Battle { get; private set; }
    public DeliverySealChallengeToken Token => new DeliverySealChallengeToken(RunId, RoundIndex);
    public DeliverySealChallengeCompletion Completion { get; private set; }

    public DeliverySealChallenge(DeliverySealChallengeDefinition data)
    {
        definition = (data ?? throw new ArgumentNullException(nameof(data))).Snapshot();
        Restart();
    }

    public void Restart()
    {
        Battle?.Close();
        RunId = Guid.NewGuid(); RoundIndex = cleared = 0; Time = preparationLeft = dodgeReadyAt = 0;
        Health = MaxHealth; stored = null; Completion = null;
        StartRound();
    }

    private void StartRound()
    {
        Battle = new DeliveryRun(DeliveryConfig.Parse(JsonUtility.ToJson(definition.rounds[RoundIndex].combat)));
        if (!Battle.TryRestoreEntry(Health, stored)) throw new InvalidOperationException("Invalid challenge carry.");
        State = DeliverySealChallengeState.Fighting;
    }

    private bool Owns(DeliverySealChallengeToken token) => token.Equals(Token);

    public bool Command(DeliverySealChallengeToken token, DeliveryAction action, long inputId, Vector2 direction)
    {
        if (!Owns(token) || State != DeliverySealChallengeState.Fighting ||
            action == DeliveryAction.Dodge && Time + .0000001 < dodgeReadyAt) return false;
        var battle = Battle;
        bool accepted = battle.Command(action, inputId, battle.Time, direction);
        if (accepted && action == DeliveryAction.Dodge) dodgeReadyAt = Time + battle.Config.dodgeCooldown;
        Capture();
        TryResolve(token, battle, battle.Result);
        return accepted;
    }

    public bool ReleaseSpecial(DeliverySealChallengeToken token)
    {
        if (!Owns(token) || State != DeliverySealChallengeState.Fighting) return false;
        Battle.ReleaseSpecial(); return true;
    }

    public bool Tick(DeliverySealChallengeToken token, double delta, Vector2 movement)
    {
        if (!Owns(token) || double.IsNaN(delta) || double.IsInfinity(delta) || delta < 0 ||
            State != DeliverySealChallengeState.Fighting && State != DeliverySealChallengeState.Preparing) return false;
        if (State == DeliverySealChallengeState.Preparing)
        {
            double used = Math.Min(delta, preparationLeft);
            Time += used; preparationLeft -= used;
            if (preparationLeft <= .0000001)
            {
                RoundIndex++; StartRound();
                double rest = delta - used;
                if (rest > 0) return Tick(Token, rest, Vector2.zero);
            }
            return true;
        }
        var battle = Battle;
        double before = battle.Time;
        battle.Tick(delta, movement);
        double consumed = battle.Time - before;
        Time += consumed;
        Capture();
        bool resolved = TryResolve(token, battle, battle.Result);
        // The old round's movement/input never crosses into the newly spawned battle.
        if (resolved && State == DeliverySealChallengeState.Preparing && delta > consumed)
            Tick(Token, delta - consumed, Vector2.zero);
        return true;
    }

    private void Capture()
    {
        Health = Battle.Health;
        if (Battle.State == DeliveryState.Battle) stored = DeliveryBattleResult.CopyStored(Battle.StoredAttack);
    }

    // Trusted adapter boundary: reject fabricated, stale and duplicate results.
    public bool TryResolve(DeliverySealChallengeToken token, DeliveryRun source, DeliveryBattleResult result)
    {
        if (!Owns(token) || State != DeliverySealChallengeState.Fighting || !ReferenceEquals(source, Battle) ||
            result == null || !ReferenceEquals(result, source.Result) ||
            result.State != DeliveryState.Won && result.State != DeliveryState.Failed) return false;
        if (source.Health <= 0 || result.State == DeliveryState.Failed)
        {
            Health = 0; stored = null; State = DeliverySealChallengeState.Failed; source.Close(); return true;
        }
        if (result.State != DeliveryState.Won || source.State != DeliveryState.Won || result.Health <= 0 ||
            source.Enemies.Count == 0 || source.Enemies.Exists(enemy => enemy.Health > 0)) return false;
        Health = result.Health; stored = result.StoredAttack; cleared++;
        source.Close();
        if (cleared == TotalRounds) State = DeliverySealChallengeState.Eligible;
        else { preparationLeft = definition.preparationSeconds; State = DeliverySealChallengeState.Preparing; }
        return true;
    }

    public bool TryConfirm(DeliverySealChallengeToken token, out DeliverySealChallengeCompletion completion)
    {
        completion = null;
        if (!Owns(token) || State != DeliverySealChallengeState.Eligible || Health <= 0 || cleared != TotalRounds) return false;
        Completion = completion = new DeliverySealChallengeCompletion(RunId, cleared);
        stored = null; State = DeliverySealChallengeState.Completed;
        return true;
    }

    public void Close()
    {
        Battle?.Close(); stored = null;
        if (State != DeliverySealChallengeState.Completed) State = DeliverySealChallengeState.Closed;
    }
}

