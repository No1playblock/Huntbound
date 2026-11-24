using System;
using System.Collections.Generic;
using System.Linq;
using Code100;
using Delivery.Redelivery;
using UnityEngine;

// Pins one actual two-round session and its damage evidence to one durable execution.
public sealed class DeliverySealProductExecution : IActivityExecution, IDisposable
{
    private readonly ActivityStamp stamp;
    private readonly List<Proof> proofs = new();
    private readonly List<(DeliveryRun run, Action<DeliveryDamageHit> hit, Action<DeliveryBattleResult> end)> subscriptions = new();
    private bool registered, abandoned;
    private DeliverySealProductEligibility eligibility;
    private sealed class Proof { public int round; public DeliveryRun source; public DeliveryBattleResult result; public bool won; }
    public DeliverySealProductSession Session { get; }
    public ActivityStamp Stamp => DeliveryGrowthV2Catalog.Copy(stamp);
    public bool Durable { get; private set; }
    internal DeliverySealProductExecution(DeliverySealProductSession session, ActivityStamp binding)
    {
        Session = session ?? throw new ArgumentNullException(nameof(session));
        stamp = DeliveryGrowthV2Catalog.Copy(binding);
        if (stamp == null || stamp.domain != RecordDomain.Product || stamp.kind != ActivityKind.C || stamp.tier != 1 ||
            stamp.profileId != session.ProfileId || stamp.runId != session.RunId.ToString("D") ||
            stamp.runtimeExecutionHash != session.DefinitionHash || session.ActivityId != "C_T1")
            throw new ArgumentException("C execution/session identity mismatch.");
        ObserveCurrentBattle();
    }
    public void ObserveCurrentBattle()
    {
        var run = Session.Battle;
        if (run == null || proofs.Any(p => ReferenceEquals(p.source, run))) return;
        var roster = run.Enemies.ToArray(); int generation = run.Generation;
        var killed = new HashSet<int>();
        var proof = new Proof { source = run, round = Session.RoundIndex }; proofs.Add(proof);
        Action<DeliveryDamageHit> hit = value => { if (value.Generation == generation && value.HpBefore > 0 && value.HpAfter == 0) killed.Add(value.EnemyId); };
        Action<DeliveryBattleResult> end = result =>
        {
            proof.result = result;
            proof.won = run.Generation == generation && ReferenceEquals(result, run.Result) && result.State == DeliveryState.Won && result.Health > 0 &&
                roster.Length > 0 && run.Enemies.Count == roster.Length && roster.All(e => e.Health == 0 && killed.Contains(e.Id)) &&
                roster.Where((enemy, i) => !ReferenceEquals(enemy, run.Enemies[i])).Count() == 0;
        };
        run.EnemyDamaged += hit; run.Finished += end; subscriptions.Add((run, hit, end));
    }
    private bool Objectives() => Session.TotalRounds == 2 && Session.ClearedRounds == 2 &&
        Enumerable.Range(0, 2).All(i => proofs.Count(p => p.round == i && p.won && ReferenceEquals(p.source.Result, p.result)) == 1);
    internal void ConfirmRegistration(ActivityToken token)
    {
        if (token?.stamp == null || JsonUtility.ToJson(token.stamp) != JsonUtility.ToJson(stamp)) throw new InvalidOperationException("Foreign C registration.");
        registered = true;
    }
    public ExecutionObservation Observe()
    {
        ObserveCurrentBattle();
        var state = Session.State;
        var outcome = abandoned ? ExecutionOutcome.Abandoned : state == DeliverySealChallengeState.Failed ? ExecutionOutcome.Failed :
            state == DeliverySealChallengeState.Completed ? ExecutionOutcome.Completed : state == DeliverySealChallengeState.Eligible ? ExecutionOutcome.Eligible : ExecutionOutcome.Running;
        return new ExecutionObservation { stamp = Stamp, outcome = outcome, alive = Session.Health > 0,
            objectivesSatisfied = Objectives() && !abandoned,
            atEntry = !registered && !abandoned && state == DeliverySealChallengeState.Fighting && Session.RoundIndex == 0 && Session.Time == 0 &&
                Session.Battle.Time == 0 && Session.Battle.Step == 0 };
    }
    public void ConfirmEnd()
    {
        if (!registered || !Objectives()) throw new InvalidOperationException("Both C rounds require actual lethal damage/Won evidence.");
        if (eligibility != null && Session.State == DeliverySealChallengeState.Completed) return;
        if (!DeliverySealProductEntry.TryConfirm(Session, Session.Token, out eligibility)) throw new InvalidOperationException("Current C product authority/explicit completion is unavailable.");
    }
    public void AfterCommitted(Func<DeliveryGrowthV2Receipt> readSameReceipt)
    {
        var r = readSameReceipt?.Invoke();
        if (eligibility == null || eligibility.RunId != Session.RunId || eligibility.DefinitionHash != stamp.runtimeExecutionHash ||
            r == null || r.profileId != stamp.profileId || r.id != stamp.runId || r.runId != stamp.runId ||
            r.contractId != stamp.contractId || r.contractVersion != stamp.contractVersion || r.contractHash != stamp.contractHash ||
            r.kind != DeliveryGrowthV2ReceiptKind.Settlement || r.outcome != DeliveryGrowthV2RunState.Completed || r.tier != 1 || !r.rewardGranted)
            throw new InvalidOperationException("Same durable C reward receipt required.");
        Durable = true;
    }
    internal void Abandon() { abandoned = true; Session.Close(); }
    public void Dispose()
    {
        foreach (var s in subscriptions) { s.run.EnemyDamaged -= s.hit; s.run.Finished -= s.end; }
        subscriptions.Clear(); Session.Close();
    }
}
