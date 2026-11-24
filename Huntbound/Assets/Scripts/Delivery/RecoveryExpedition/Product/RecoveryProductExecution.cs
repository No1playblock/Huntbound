using System;
using Code100;
using Delivery.Redelivery;
using UnityEngine;

namespace Delivery.RecoveryExpedition.Product
{
    public sealed class RecoveryProductExecution : IActivityExecution
    {
        private readonly ActivityStamp stamp;
        private readonly string startJson;
        private RecoveryToken? closingToken;
        public RecoveryProductSession Session { get; }
        public bool Durable { get; private set; }
        public ActivityStamp Stamp => DeliveryGrowthV2Catalog.Copy(stamp);
        public RecoveryProductExecution(RecoveryProductSession session, ActivityStamp identity)
        {
            Session = session ?? throw new ArgumentNullException(nameof(session));
            stamp = DeliveryGrowthV2Catalog.Copy(identity);
            startJson = JsonUtility.ToJson(session.StartInfo);
            if (stamp.kind != ActivityKind.B || stamp.domain != RecordDomain.Product || stamp.runId != session.StartInfo.runId ||
                stamp.profileId != session.StartInfo.profileId || stamp.activityId != session.ActivityId || stamp.executionId != session.ExecutionId ||
                stamp.executionHash != session.ExecutionHash || stamp.runtimeExecutionHash != RuntimeHash(session))
                throw new ArgumentException("B execution identity does not match the captured session.");
        }
        public static string RuntimeHash(RecoveryProductSession session) => DeliveryGrowthV2Catalog.Hash(session.ExecutionHash + "\n" + JsonUtility.ToJson(session.StartInfo));
        private void RequireIdentity()
        {
            if (startJson != JsonUtility.ToJson(Session.StartInfo) || stamp.runtimeExecutionHash != RuntimeHash(Session))
                throw new InvalidOperationException("B seed or captured loadout changed.");
        }
        public ExecutionObservation Observe()
        {
            RequireIdentity();
            return new ExecutionObservation { stamp = Stamp, alive = Session.Health > 0,
                atEntry = !Session.Registered && Session.Battle == null && Session.Token.Revision == 0,
                objectivesSatisfied = Session.CompletionEligible && Session.Health > 0,
                outcome = Session.State == RecoveryState.Failed ? ExecutionOutcome.Failed : Session.State == RecoveryState.Abandoned ? ExecutionOutcome.Abandoned :
                    Durable || Session.ExplicitEndObserved ? ExecutionOutcome.Completed : Session.CompletionEligible ? ExecutionOutcome.Eligible : ExecutionOutcome.Running };
        }
        public void ConfirmEnd()
        {
            RequireIdentity();
            if (Durable) return;
            if (!Session.ConfirmEnd(Session.Token)) throw new InvalidOperationException("Actual B final combat and explicit completion required.");
        }
        public void AfterCommitted(Func<DeliveryGrowthV2Receipt> readSameReceipt)
        {
            RequireIdentity();
            closingToken ??= Session.Token;
            if (!Session.CloseAfterExternalCommit(closingToken.Value, stamp.contractHash, () =>
            {
                var r = readSameReceipt();
                if (r == null || r.profileId != stamp.profileId || r.runId != stamp.runId || r.id != stamp.runId || r.contractId != stamp.contractId ||
                    r.contractVersion != stamp.contractVersion || r.contractHash != stamp.contractHash || r.tier != stamp.tier || r.outcome != DeliveryGrowthV2RunState.Completed)
                    throw new InvalidOperationException("Same durable B reward receipt required.");
                return new RecoveryCommittedReceipt(r.profileId, r.runId, r.contractHash, r.id, RecoveryCommitOutcome.Completed);
            })) throw new InvalidOperationException("B cannot close before its original receipt is confirmed.");
            Durable = true;
        }
    }
}
