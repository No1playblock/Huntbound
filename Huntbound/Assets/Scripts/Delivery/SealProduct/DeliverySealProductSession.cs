using System;
using UnityEngine;

// An eligibility snapshot, not a reward receipt, writer or TEST completion.
public sealed class DeliverySealProductEligibility
{
    public Guid RunId { get; }
    public string DefinitionId { get; }
    public string ActivityId { get; }
    public string ProfileId { get; }
    public string SourceCatalogId { get; }
    public string DefinitionHash { get; }
    public string PrerequisiteStage { get; }
    public string PrerequisiteReceiptId { get; }
    public int ClearedRounds { get; }
    public int Health { get; }
    public int MaxHealth { get; }

    internal DeliverySealProductEligibility(DeliverySealProductSession source)
    {
        RunId = source.RunId; DefinitionId = source.DefinitionId; ActivityId = source.ActivityId;
        ProfileId = source.ProfileId; SourceCatalogId = source.SourceCatalogId; DefinitionHash = source.DefinitionHash;
        PrerequisiteStage = source.PrerequisiteStage; PrerequisiteReceiptId = source.PrerequisiteReceiptId;
        ClearedRounds = source.ClearedRounds; Health = source.Health; MaxHealth = source.MaxHealth;
    }
}

// Gate-only construction/restart. Reuses combat rules, never promotes a TEST challenge completion.
public sealed class DeliverySealProductSession
{
    private readonly DeliverySealProductDefinition definition;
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
    public string DefinitionId => definition.id;
    public string ActivityId => definition.activityId;
    public string PrerequisiteStage => definition.prerequisiteStage;
    public string DefinitionHash { get; }
    public string ProfileId { get; }
    public string SourceCatalogId { get; }
    public string PrerequisiteReceiptId { get; private set; }
    public DeliveryStoredAttack StoredAttack => DeliveryBattleResult.CopyStored(stored);
    public DeliverySealChallengeState State { get; private set; }
    public DeliveryRun Battle { get; private set; }
    public DeliverySealChallengeToken Token => new DeliverySealChallengeToken(RunId, RoundIndex);
    public DeliverySealProductEligibility Completion { get; private set; }

    internal DeliverySealProductSession(DeliverySealProductDefinition data, string profileId, string prerequisiteReceiptId, string sourceCatalogId)
    {
        if (string.IsNullOrWhiteSpace(profileId) || string.IsNullOrWhiteSpace(prerequisiteReceiptId) || string.IsNullOrWhiteSpace(sourceCatalogId))
            throw new ArgumentException("A C product entry requires a profile, durable prerequisite receipt and product catalog.");
        definition = (data ?? throw new ArgumentNullException(nameof(data))).Snapshot();
        DefinitionHash = definition.ComputeHash(); ProfileId = profileId;
        PrerequisiteReceiptId = prerequisiteReceiptId; SourceCatalogId = sourceCatalogId;
        ResetRun();
    }

    // The product gate must re-read and validate current entry authority before calling this method.
    internal void Restart(string profileId, string prerequisiteReceiptId, string sourceCatalogId)
    {
        if (profileId != ProfileId || sourceCatalogId != SourceCatalogId || string.IsNullOrWhiteSpace(prerequisiteReceiptId))
            throw new ArgumentException("C product restart authority belongs to another profile/catalog or has no prerequisite receipt.");
        PrerequisiteReceiptId = prerequisiteReceiptId;
        ResetRun();
    }

    private void ResetRun()
    {
        Battle?.Close();
        RunId = Guid.NewGuid(); RoundIndex = cleared = 0; Time = preparationLeft = dodgeReadyAt = 0;
        Health = MaxHealth; stored = null; Completion = null;
        StartRound();
    }

    private void StartRound()
    {
        Battle = new DeliveryRun(DeliveryConfig.Parse(JsonUtility.ToJson(definition.rounds[RoundIndex].combat)));
        if (!Battle.TryRestoreEntry(Health, stored)) throw new InvalidOperationException("Invalid C product round carry.");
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
        Capture(); TryResolve(token, battle, battle.Result);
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
        var battle = Battle; double before = battle.Time;
        battle.Tick(delta, movement);
        double consumed = battle.Time - before; Time += consumed;
        Capture();
        bool resolved = TryResolve(token, battle, battle.Result);
        // Old input and movement never cross the round boundary.
        if (resolved && State == DeliverySealChallengeState.Preparing && delta > consumed)
            Tick(Token, delta - consumed, Vector2.zero);
        return true;
    }

    private void Capture()
    {
        Health = Battle.Health;
        if (Battle.State == DeliveryState.Battle) stored = DeliveryBattleResult.CopyStored(Battle.StoredAttack);
    }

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

    internal bool TryConfirm(DeliverySealChallengeToken token, out DeliverySealProductEligibility eligibility)
    {
        eligibility = null;
        if (!Owns(token) || State != DeliverySealChallengeState.Eligible || Health <= 0 || cleared != TotalRounds) return false;
        Completion = eligibility = new DeliverySealProductEligibility(this);
        stored = null; State = DeliverySealChallengeState.Completed;
        return true;
    }

    public void Close()
    {
        Battle?.Close(); stored = null;
        if (State != DeliverySealChallengeState.Completed) State = DeliverySealChallengeState.Closed;
    }
}
