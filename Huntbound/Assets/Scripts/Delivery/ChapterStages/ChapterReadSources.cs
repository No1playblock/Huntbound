using System;
using System.Linq;
using Des067;
using UnityEngine;

namespace Code100
{
    public sealed class FirstDeliveryReader : IFirstDeliveryReader
    {
        private readonly Func<string> read;
        private readonly DeliveryGrowthSettings settings;
        private readonly DeliveryMainRewardPolicy rewards;
        public static int DeniedWrites { get; private set; }
        private sealed class ReadOnly : IDeliveryProgressStore
        { private readonly string raw; public ReadOnly(string value) { raw = value; } public string Read() => raw; public void CompareExchange(string a, string b) { DeniedWrites++; throw new InvalidOperationException("First-delivery binding is read only."); } }
        public FirstDeliveryReader(Func<string> read, DeliveryGrowthSettings settings, DeliveryMainRewardPolicy rewards = null)
        { this.read = read ?? throw new ArgumentNullException(); this.settings = DeliveryGrowthSettings.Parse(JsonUtility.ToJson(settings)); this.rewards=rewards?.Copy(); }
        public FirstDeliveryReference Read(string profile)
        {
            string raw = read(); if (raw == null) return null;
            var s = new DeliveryGrowthLedger(new ReadOnly(raw), settings, profile, rewards).Snapshot;
            var run = s.runs.Find(r => r.runId == s.firstGrantRunId);
            var r = run?.finalReceipts.Find(x => x.outcome == DeliveryGrowthRunState.Completed && x.firstGrant && x.activityId == settings.activityId && x.completionId == settings.completionId);
            return r == null ? null : new FirstDeliveryReference { profileId = profile, runId = r.runId, contractHash = r.contractHash, completionId = r.completionId, activityId = r.activityId, sourceRevision = s.revision };
        }
    }
    public sealed class ChapterCompletionSource : ICompletionSource
    {
        public string Id { get; }
        public SourceKind Kind => SourceKind.StageLedger;
        private readonly ChapterCompletionWriter writer;
        public ChapterCompletionSource(string id, ChapterCompletionWriter writer) { Id = id; this.writer = writer; }
        public SourceSnapshot Read(string expectedProfile)
        {
            var s = writer.Snapshot;
            if (s.profileId != expectedProfile) throw new InvalidOperationException("Foreign chapter source.");
            var result = new SourceSnapshot { id = Id, profileId = expectedProfile, kind = Kind, payloadHash = s.payloadHash, revision = s.revision, missing = s.payloadHash == "" };
            // Gate facts represent stage completion once; the full per-run reward history stays in Writer.
            foreach (var r in s.receipts.GroupBy(r=>r.stageId).Select(g=>g.OrderBy(r=>r.committedRevision).First())) result.completed.Add(new CompletionFact { sourceId = Id, completionId = r.completionId, contractId = r.contractId,
                contractVersion = r.contractVersion, runId = r.runId, receiptId = r.id, contractHash = r.contractHash, sourceRevision = s.revision });
            foreach (var r in s.runs) if (r.outcome == RunOutcome.Running) result.pendingRuns.Add(r.stamp.runId);
            return result;
        }
    }
    public sealed class FirstDeliverySource : ICompletionSource
    {
        public string Id { get; }
        public SourceKind Kind => SourceKind.LegacyGrowth;
        private readonly IFirstDeliveryReader reader;
        public FirstDeliverySource(string id, IFirstDeliveryReader reader) { Id = id; this.reader = reader; }
        public SourceSnapshot Read(string expectedProfile)
        {
            var first = reader.Read(expectedProfile); var r = new SourceSnapshot { id = Id, profileId = expectedProfile, kind = Kind, missing = first == null, payloadHash = "" };
            if (first != null) { r.revision = first.sourceRevision; r.completed.Add(new CompletionFact { sourceId = Id, completionId = first.completionId, receiptId = first.runId, runId = first.runId, contractHash = first.contractHash, sourceRevision = first.sourceRevision }); }
            return r;
        }
    }
}
