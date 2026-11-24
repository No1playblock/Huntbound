using System;
using System.Collections.Generic;
using System.Linq;
using Code100;
using Delivery.ChapterStages;
using UnityEngine;

namespace Delivery.Redelivery
{
    // Reuses the registered three-room runner, never the main completion writer.
    public sealed class RedeliverySession : IActivityExecution, IDisposable
    {
        private readonly ActivityStamp stamp;
        private readonly ChapterStageDefinition definition;
        private readonly List<Proof> proofs = new();
        private readonly List<(DeliveryRun run, Action<DeliveryDamageHit> hit, Action<DeliveryBattleResult> end)> subscriptions = new();
        private sealed class Proof { public string room; public DeliveryRun source; public DeliveryBattleResult result; public bool won; }
        public ChapterStageSession Stage { get; }
        public Guid RunId => Guid.Parse(stamp.runId);
        public ActivityStamp Stamp => DeliveryGrowthV2Catalog.Copy(stamp);
        internal RedeliverySession(ChapterStageDefinition definition, ActivityStamp stamp, int basicHpBonus, string condition)
            : this(definition, stamp, basicHpBonus, condition, DeliveryEquipmentCombatLoadout.Empty) { }
        internal RedeliverySession(ChapterStageDefinition definition, ActivityStamp stamp, int basicHpBonus, string condition, DeliveryEquipmentCombatLoadout equipment, ChapterStageDefinition terrain = null)
        {
            this.definition = DeliveryGrowthV2Catalog.Copy(definition); this.stamp = DeliveryGrowthV2Catalog.Copy(stamp);
            if (stamp.domain != RecordDomain.Product || stamp.kind != ActivityKind.Redelivery || stamp.tier != 1 ||
                stamp.executionHash != RedeliveryActivitySettlement.Hash(this.definition)) throw new ArgumentException("Product redelivery execution definition mismatch.");
            var binding = new RunStamp { profileId = stamp.profileId, catalogId = stamp.catalogId, domain = stamp.domain, runId = stamp.runId,
                generation = stamp.generation, stageId = definition.id, contractId = stamp.contractId, contractVersion = stamp.contractVersion, contractHash = stamp.contractHash };
            Stage = new ChapterStageSession(this.definition, binding, basicHpBonus, condition, equipment, terrain); ObserveCurrentBattle();
        }
        public void ObserveCurrentBattle()
        {
            var run = Stage.Run;
            if (run.NavigationOnly || proofs.Any(p => ReferenceEquals(p.source, run))) return;
            var roster = run.Enemies.ToArray(); int generation = run.Generation; var killed = new HashSet<int>();
            var proof = new Proof { source = run, room = Stage.RoomId }; proofs.Add(proof);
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
        private bool Objectives() => definition.rooms.Where(r => !r.IsSafe).All(r => proofs.Count(p => p.room == r.id && p.won && ReferenceEquals(p.source.Result, p.result)) == 1);
        internal void ConfirmRegistration(ActivityToken token)
        {
            if (token?.stamp == null || JsonUtility.ToJson(token.stamp) != JsonUtility.ToJson(stamp)) throw new InvalidOperationException("Foreign repeat registration.");
            Stage.ConfirmRegistration(new CompletionToken(stamp.profileId, stamp.catalogId, stamp.runId, definition.id, stamp.contractHash, stamp.generation, stamp.domain, token.createdRevision));
        }
        public ExecutionObservation Observe()
        {
            var observed = Stage.Observe();
            var outcome = observed.outcome == RunOutcome.Completed ? ExecutionOutcome.Completed : observed.outcome == RunOutcome.Failed ? ExecutionOutcome.Failed :
                observed.outcome == RunOutcome.Abandoned ? ExecutionOutcome.Abandoned : Stage.CanConfirm ? ExecutionOutcome.Eligible : ExecutionOutcome.Running;
            return new ExecutionObservation { stamp = Stamp, outcome = outcome, alive = observed.alive, objectivesSatisfied = observed.objectivesSatisfied && Objectives(),
                atEntry = !Stage.Registered && Stage.Run.Time == 0 && Stage.Run.Step == 0 && Stage.State == ChapterStageState.Fighting };
        }
        public void ConfirmEnd()
        {
            if (!Objectives()) throw new InvalidOperationException("All repeat rooms need actual lethal damage proof.");
            if (Stage.State == ChapterStageState.ExplicitEnd || Stage.State == ChapterStageState.Completed) return;
            Stage.ExplicitlyEnd();
        }
        public void AfterCommitted(Func<DeliveryGrowthV2Receipt> readSameReceipt)
        {
            var r = readSameReceipt();
            if (r.profileId != stamp.profileId || r.id != stamp.runId || r.runId != stamp.runId || r.contractId != stamp.contractId || r.contractVersion != stamp.contractVersion ||
                r.contractHash != stamp.contractHash || r.outcome != DeliveryGrowthV2RunState.Completed || r.tier != 1) throw new InvalidOperationException("Same durable redelivery receipt required.");
            if (Stage.State == ChapterStageState.Completed) return;
            Stage.MarkDurable(new CompletionReceipt { id = r.id, runId = r.runId, profileId = r.profileId, catalogId = stamp.catalogId, domain = stamp.domain,
                stageId = definition.id, contractId = r.contractId, contractVersion = r.contractVersion, contractHash = r.contractHash, generation = stamp.generation,
                completionId = r.completionId, committedRevision = r.committedRevision }); // Local runner state only; never written to the main log.
        }
        internal void Abandon() => Stage.Abandon();
        public void Dispose()
        {
            foreach (var s in subscriptions) { s.run.EnemyDamaged -= s.hit; s.run.Finished -= s.end; }
            subscriptions.Clear(); Stage.Dispose();
        }
    }
}
