using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Code100
{
    public enum RecordDomain { Test, Product }
    public enum RunOutcome { Running, ReadyForExplicitEnd, Completed, Failed, Abandoned }
    [Serializable] public sealed class ChapterContract
    { public string stageId, contractId, completionId, terminalConditionId; public int version; public string[] requires; }
    [Serializable] public sealed class ChapterCatalog
    { public int schemaVersion; public string id, firstActivityId, firstCompletionId; public RecordDomain domain; public ChapterContract[] contracts; }
    [Serializable] public sealed class FirstDeliveryReference
    { public string profileId, runId, contractHash, completionId, activityId; public long sourceRevision; }
    public interface IFirstDeliveryReader { FirstDeliveryReference Read(string profile); }
    public interface IChapterCompletionStore { string Read(); void CompareExchange(string expected, string next); }
    [Serializable] public sealed class RunStamp
    {
        public string profileId, catalogId, runId, stageId, contractId, contractHash, generation;
        public int contractVersion; public RecordDomain domain;
        // Zero is an original record-only execution. New grants are frozen at entry.
        public int mainRewardVersion; public string mainRewardHash; public bool repeatReward;
    }
    [Serializable] public sealed class ChapterObservation
    { public RunStamp stamp; public RunOutcome outcome; public bool alive, objectivesSatisfied, explicitEnd; public string terminalConditionId; }
    public interface IChapterRunEvidence { RunStamp Stamp { get; } ChapterObservation Observe(); }
    public readonly struct CompletionToken
    {
        public readonly string ProfileId, CatalogId, RunId, StageId, ContractHash, Generation;
        public readonly RecordDomain Domain;
        public readonly long CreatedRevision;
        public CompletionToken(string profile, string catalog, string run, string stage, string hash, string generation, RecordDomain domain, long revision)
        { ProfileId = profile; CatalogId = catalog; RunId = run; StageId = stage; ContractHash = hash; Generation = generation; Domain = domain; CreatedRevision = revision; }
    }
    [Serializable] public sealed class CompletionReceipt
    {
        public string id, profileId, catalogId, runId, stageId, contractId, contractHash, completionId, generation;
        public RecordDomain domain;
        public int contractVersion;
        public long createdRevision, committedRevision;
        public int mainRewardVersion, materialDelta, materialBefore, materialAfter;
        public string mainRewardHash, materialId;
        public bool repeatReward;
    }
    [Serializable] public sealed class ChapterRun
    { public RunStamp stamp; public long createdRevision; public RunOutcome outcome; public FirstDeliveryReference firstDelivery; }
    [Serializable] public sealed class ChapterSnapshot
    {
        public string profileId, catalogId, payloadHash;
        public RecordDomain domain;
        public long revision;
        public string materialId;
        public int materialBalance;
        public List<ChapterRun> runs = new();
        public List<CompletionReceipt> receipts = new();
    }
    public sealed class ChapterCompletionWriter
    {
        [Serializable] private sealed class Event
        { public long revision, expectedRevision, registrationRevision; public RunStamp stamp; public FirstDeliveryReference first; public RunOutcome outcome; public string completionId; public int materialDelta; }
        [Serializable] private sealed class Log
        { public int schemaVersion = 1; public string profileId, catalogId; public RecordDomain domain; public List<Event> events = new(); }
        private readonly IChapterCompletionStore store;
        private readonly IFirstDeliveryReader firstReader;
        private readonly ChapterCatalog catalog;
        private readonly DeliveryMainRewardPolicy rewards;
        private readonly string profile;
        private static T Copy<T>(T value) where T : class => value == null ? null : JsonUtility.FromJson<T>(JsonUtility.ToJson(value));
        public static string Hash(object value) => DeliveryGrowthV2Catalog.Hash(JsonUtility.ToJson(value));
        private static bool GuidId(string value) => Guid.TryParseExact(value, "D", out var id) && id != Guid.Empty;
        private static bool HashId(string value)
        { if (value == null || value.Length != 64) return false; foreach (char c in value) if (!Uri.IsHexDigit(c)) return false; return true; }
        public ChapterCompletionWriter(IChapterCompletionStore store, ChapterCatalog catalog, string profileId, RecordDomain domain, IFirstDeliveryReader firstDeliveryReader, DeliveryMainRewardPolicy rewards = null)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store)); this.firstReader = firstDeliveryReader ?? throw new ArgumentNullException(nameof(firstDeliveryReader));
            if (!GuidId(profileId) || catalog == null || catalog.domain != domain || !Enum.IsDefined(typeof(RecordDomain), domain)) throw new ArgumentException("Explicit same-domain catalog/profile required.");
            profile = profileId; this.catalog = Copy(catalog); this.rewards = rewards?.Copy(); ValidateCatalog(); Read(out _, out _);
        }
        private void ValidateCatalog()
        {
            if (catalog.schemaVersion != 1 || string.IsNullOrWhiteSpace(catalog.id) || string.IsNullOrWhiteSpace(catalog.firstActivityId) ||
                string.IsNullOrWhiteSpace(catalog.firstCompletionId) || catalog.contracts == null || catalog.contracts.Length != 5) throw new ArgumentException("Chapter1 requires five writable contracts; first delivery is read-only.");
            var stages = new HashSet<string> { "MAIN_1_1" }; var ids = new HashSet<string>(); var completions = new HashSet<string>();
            foreach (var c in catalog.contracts)
            {
                if (c == null || string.IsNullOrWhiteSpace(c.stageId) || stages.Contains(c.stageId) || string.IsNullOrWhiteSpace(c.contractId) ||
                    !ids.Add(c.contractId + "#" + c.version) || c.version <= 0 || string.IsNullOrWhiteSpace(c.completionId) || !completions.Add(c.completionId) ||
                    string.IsNullOrWhiteSpace(c.terminalConditionId) || c.requires == null || c.requires.Length != stages.Count)
                    throw new ArgumentException("Invalid/duplicate chapter contract or missing main prerequisites.");
                var needed = new HashSet<string>(c.requires);
                if (!needed.SetEquals(stages)) throw new ArgumentException("Each main stage must require the earlier main stages only.");
                stages.Add(c.stageId);
            }
        }
        public ChapterContract Contract(string stageId) => Copy(Find(stageId));
        public bool SupportsRewards(string stageId) => rewards != null && rewards.versions.Single(v => v.version == rewards.currentVersion).rules.Any(r => r.stageId == stageId);
        public void BindReward(RunStamp stamp)
        {
            if (!SupportsRewards(stamp.stageId)) return;
            var snapshot = Snapshot;
            stamp.mainRewardVersion = rewards.currentVersion;
            stamp.mainRewardHash = rewards.Hash(stamp.mainRewardVersion);
            stamp.repeatReward = snapshot.receipts.Exists(r => r.stageId == stamp.stageId);
        }
        private bool Repeated(ChapterSnapshot snapshot, RunStamp stamp) => snapshot.receipts.Exists(r => r.stageId == stamp.stageId);
        private bool RewardRegistration(ChapterSnapshot snapshot, RunStamp stamp) => stamp.mainRewardVersion == 0 ? !Repeated(snapshot, stamp) : stamp.repeatReward == Repeated(snapshot, stamp);
        private int RewardQuantity(RunStamp stamp)
        {
            if (stamp.mainRewardVersion == 0) return 0;
            var rule = rewards.Rule(stamp.stageId, stamp.mainRewardVersion);
            return stamp.repeatReward ? rule.repeatQuantity : rule.firstQuantity;
        }
        private ChapterContract Find(string stageId) => Array.Find(catalog.contracts, c => c.stageId == stageId) ?? throw new ArgumentException("Unknown/read-only stage.");
        private bool SameFirst(FirstDeliveryReference a, FirstDeliveryReference b) => a != null && b != null && a.profileId == b.profileId && a.runId == b.runId && a.contractHash == b.contractHash && a.completionId == b.completionId && a.activityId == b.activityId;
        private FirstDeliveryReference First()
        {
            var first = firstReader.Read(profile);
            if (first != null && (first.profileId != profile || !GuidId(first.runId) || !HashId(first.contractHash) || first.completionId != catalog.firstCompletionId || first.activityId != catalog.firstActivityId))
                throw new ArgumentException("Foreign/unmapped first-delivery receipt.");
            return first;
        }
        private void Stamp(RunStamp stamp)
        {
            if (stamp == null || stamp.profileId != profile || stamp.catalogId != catalog.id || stamp.domain != catalog.domain || !GuidId(stamp.runId) || !GuidId(stamp.generation))
                throw new ArgumentException("Foreign profile/catalog/domain/run/generation evidence.");
            var c = Find(stamp.stageId);
            if (stamp.contractId != c.contractId || stamp.contractVersion != c.version || stamp.contractHash != Hash(c)) throw new ArgumentException("Changed/unregistered stage contract.");
            if (stamp.mainRewardVersion == 0)
            {
                if (!string.IsNullOrEmpty(stamp.mainRewardHash) || stamp.repeatReward) throw new ArgumentException("Legacy execution cannot acquire a new reward policy.");
            }
            else if (stamp.mainRewardVersion < 0 || rewards == null || rewards.Hash(stamp.mainRewardVersion) != stamp.mainRewardHash ||
                rewards.MaterialId(stamp.mainRewardVersion) != rewards.MaterialId(rewards.currentVersion))
                throw new ArgumentException("Unknown or changed main reward policy.");
            if (stamp.mainRewardVersion > 0) _ = rewards.Rule(stamp.stageId, stamp.mainRewardVersion);
        }
        private static bool SameStamp(RunStamp a, RunStamp b) => JsonUtility.ToJson(a) == JsonUtility.ToJson(b);
        private static bool Prerequisites(ChapterContract contract, FirstDeliveryReference first, List<CompletionReceipt> completed)
        {
            foreach (string needed in contract.requires)
                if (needed == "MAIN_1_1" ? first == null : !completed.Exists(r => r.stageId == needed)) return false;
            return true;
        }
        private ChapterSnapshot Read(out string raw, out Log log)
        {
            raw = store.Read();
            log = raw == null ? new Log { profileId = profile, catalogId = catalog.id, domain = catalog.domain } : JsonUtility.FromJson<Log>(raw);
            if (log == null || log.schemaVersion != 1 || log.profileId != profile || log.catalogId != catalog.id || log.domain != catalog.domain || log.events == null)
                throw new ArgumentException("Unknown/foreign completion log; never reset.");
            var state = new ChapterSnapshot { profileId = profile, catalogId = catalog.id, domain = catalog.domain, payloadHash = raw == null ? "" : DeliveryGrowthV2Catalog.Hash(raw), materialId = rewards?.MaterialId(rewards.currentVersion) };
            var first = First();
            foreach (var e in log.events)
            {
                if (e == null || e.revision != state.revision + 1 || e.expectedRevision != state.revision || !Enum.IsDefined(typeof(RunOutcome), e.outcome)) throw new ArgumentException("Invalid chapter event order.");
                Stamp(e.stamp); var c = Find(e.stamp.stageId);
                var run = state.runs.Find(r => r.stamp.runId == e.stamp.runId);
                if (e.outcome == RunOutcome.Running)
                {
                    if (run != null || e.registrationRevision != e.revision || !SameFirst(e.first, first) || !Prerequisites(c, first, state.receipts) ||
                        state.runs.Exists(r => r.outcome == RunOutcome.Running) || !RewardRegistration(state, e.stamp) || e.materialDelta != 0 || e.completionId != "") throw new ArgumentException("Invalid/locked/repeated chapter registration.");
                    state.runs.Add(new ChapterRun { stamp = Copy(e.stamp), createdRevision = e.revision, outcome = RunOutcome.Running, firstDelivery = Copy(e.first) });
                }
                else
                {
                    if (run == null || run.outcome != RunOutcome.Running || !SameStamp(run.stamp, e.stamp) || e.registrationRevision != run.createdRevision || !SameFirst(run.firstDelivery, e.first))
                        throw new ArgumentException("Conflicting terminal chapter event.");
                    if (e.outcome == RunOutcome.Completed)
                    {
                        if (e.completionId != c.completionId || !Prerequisites(c, first, state.receipts) || !RewardRegistration(state, run.stamp) || e.materialDelta != RewardQuantity(run.stamp)) throw new ArgumentException("Invalid stage completion prerequisites/ID/reward.");
                        state.receipts.Add(new CompletionReceipt { id = run.stamp.runId, profileId = profile, catalogId = catalog.id, runId = run.stamp.runId,
                            stageId = c.stageId, contractId = c.contractId, contractVersion = c.version, contractHash = Hash(c), completionId = c.completionId,
                            generation = run.stamp.generation, domain = catalog.domain, createdRevision = run.createdRevision, committedRevision = e.revision,
                            mainRewardVersion = run.stamp.mainRewardVersion, mainRewardHash = run.stamp.mainRewardHash, repeatReward = run.stamp.repeatReward,
                            materialId = run.stamp.mainRewardVersion == 0 ? "" : state.materialId,
                            materialDelta = e.materialDelta, materialBefore = state.materialBalance, materialAfter = checked(state.materialBalance + e.materialDelta) });
                        state.materialBalance = checked(state.materialBalance + e.materialDelta);
                    }
                    else if ((e.outcome != RunOutcome.Failed && e.outcome != RunOutcome.Abandoned) || e.completionId != "" || e.materialDelta != 0) throw new ArgumentException("Unsupported/noncompletion outcome.");
                    run.outcome = e.outcome;
                }
                state.revision = e.revision;
            }
            return state;
        }
        public ChapterSnapshot Snapshot => Read(out _, out _);
        public CompletionReceipt Receipt(Guid runId) => Copy(Snapshot.receipts.Find(r => r.runId == runId.ToString("D")));
        public bool CanEnter(string stageId)
        {
            var s = Snapshot; var c = Find(stageId);
            return !s.runs.Exists(r => r.outcome == RunOutcome.Running) && (!s.receipts.Exists(r => r.stageId == stageId) || SupportsRewards(stageId)) && Prerequisites(c, First(), s.receipts);
        }
        private CompletionToken Token(ChapterRun run) => new(profile, catalog.id, run.stamp.runId, run.stamp.stageId, run.stamp.contractHash, run.stamp.generation, catalog.domain, run.createdRevision);
        private ChapterRun Require(ChapterSnapshot state, CompletionToken token, IChapterRunEvidence evidence)
        {
            var run = state.runs.Find(r => r.stamp.runId == token.RunId);
            if (run == null || token.ProfileId != profile || token.CatalogId != catalog.id || token.Domain != catalog.domain || token.StageId != run.stamp.stageId ||
                token.ContractHash != run.stamp.contractHash || token.Generation != run.stamp.generation || token.CreatedRevision != run.createdRevision || evidence == null || !SameStamp(run.stamp, evidence.Stamp))
                throw new InvalidOperationException("Foreign, stale or restarted completion context.");
            return run;
        }
        private void Append(string raw, Log log, Event e)
        {
            log.events.Add(e); string next = JsonUtility.ToJson(log);
            // Validate the proposed log through the same replay before committing.
            var probe = new ChapterCompletionWriter(new CapturedStore(next), catalog, profile, catalog.domain, firstReader, rewards); _ = probe.Snapshot;
            store.CompareExchange(raw, next);
            if (store.Read() != next) throw new IOException("Completion commit unconfirmed: query the SAME run.");
        }
        private sealed class CapturedStore : IChapterCompletionStore
        { private readonly string raw; public CapturedStore(string value) { raw = value; } public string Read() => raw; public void CompareExchange(string a, string b) => throw new InvalidOperationException("Replay probe cannot write."); }
        public CompletionToken Register(IChapterRunEvidence evidence, long expectedRevision)
        {
            if (evidence == null) throw new ArgumentNullException(nameof(evidence));
            var s = Read(out var raw, out var log); var stamp = Copy(evidence.Stamp); Stamp(stamp);
            var existing = s.runs.Find(r => r.stamp.runId == stamp.runId);
            if (existing != null)
            { if (!SameStamp(existing.stamp, stamp)) throw new InvalidOperationException("Run already bound differently."); return Token(existing); }
            if (expectedRevision != s.revision) throw new InvalidOperationException("Stale registration approval.");
            var observed = evidence.Observe();
            if (observed == null || !SameStamp(observed.stamp, stamp) || observed.outcome != RunOutcome.Running || !observed.alive) throw new InvalidOperationException("Bind the real running session at entry.");
            var first = First(); var c = Find(stamp.stageId);
            if (!Prerequisites(c, first, s.receipts) || s.runs.Exists(r => r.outcome == RunOutcome.Running) || !RewardRegistration(s, stamp)) throw new InvalidOperationException("Locked/complete/pending stage.");
            long revision = checked(s.revision + 1);
            Append(raw, log, new Event { revision = revision, expectedRevision = expectedRevision, registrationRevision = revision, stamp = stamp, first = first, outcome = RunOutcome.Running, completionId = "" });
            return new CompletionToken(profile, catalog.id, stamp.runId, stamp.stageId, stamp.contractHash, stamp.generation, catalog.domain, revision);
        }
        public CompletionReceipt Confirm(CompletionToken token, IChapterRunEvidence evidence, long expectedRevision)
        {
            var s = Read(out var raw, out var log); var run = Require(s, token, evidence);
            var prior = s.receipts.Find(r => r.runId == token.RunId); if (prior != null) return Copy(prior);
            if (s.revision != expectedRevision || run.outcome != RunOutcome.Running) throw new InvalidOperationException("Stale/terminal completion request.");
            var o = evidence.Observe(); var c = Find(run.stamp.stageId);
            if (o == null || !SameStamp(o.stamp, run.stamp) || o.outcome != RunOutcome.Completed || !o.alive || !o.objectivesSatisfied || !o.explicitEnd ||
                o.terminalConditionId != c.terminalConditionId || !SameFirst(run.firstDelivery, First()) || !Prerequisites(c, First(), s.receipts)) throw new InvalidOperationException("Actual explicit surviving stage completion required.");
            long revision = checked(s.revision + 1);
            Append(raw, log, new Event { revision = revision, expectedRevision = expectedRevision, registrationRevision = run.createdRevision, stamp = run.stamp, first = run.firstDelivery, outcome = RunOutcome.Completed, completionId = c.completionId, materialDelta = RewardQuantity(run.stamp) });
            return Receipt(Guid.Parse(token.RunId));
        }
        public void EndWithoutCompletion(CompletionToken token, IChapterRunEvidence evidence, long expectedRevision)
        {
            var s = Read(out var raw, out var log); var run = Require(s, token, evidence); var o = evidence.Observe();
            if (o == null || !SameStamp(o.stamp, run.stamp) || (o.outcome != RunOutcome.Failed && o.outcome != RunOutcome.Abandoned)) throw new InvalidOperationException("Only observed failure/abandon.");
            if (run.outcome == o.outcome) return;
            if (expectedRevision != s.revision || run.outcome != RunOutcome.Running) throw new InvalidOperationException("Cannot replace terminal context.");
            Append(raw, log, new Event { revision = checked(s.revision + 1), expectedRevision = expectedRevision, registrationRevision = run.createdRevision, stamp = run.stamp, first = run.firstDelivery, outcome = o.outcome, completionId = "" });
        }
        // The owning product context must first exclude a live/pinned session. This is
        // recovery of an orphan registration, never evidence that its combat was won.
        public RunOutcome EndInterrupted(RunStamp originalStamp, long createdRevision, long expectedRevision)
        {
            originalStamp = Copy(originalStamp);
            Stamp(originalStamp);
            var s = Read(out var raw, out var log);
            var run = s.runs.Find(r => r.stamp.runId == originalStamp.runId);
            if (run == null || run.createdRevision != createdRevision || !SameStamp(run.stamp, originalStamp))
                throw new InvalidOperationException("Interrupted chapter registration changed or belongs to another execution.");
            // A lost response is reconciled by the same immutable registration. In
            // particular, a completion committed elsewhere must never be overwritten.
            if (run.outcome != RunOutcome.Running) return run.outcome;
            if (s.revision != expectedRevision)
                throw new InvalidOperationException("Interrupted chapter snapshot changed; read this execution again.");
            Append(raw, log, new Event { revision = checked(s.revision + 1), expectedRevision = expectedRevision,
                registrationRevision = run.createdRevision, stamp = Copy(run.stamp), first = Copy(run.firstDelivery),
                outcome = RunOutcome.Abandoned, completionId = "" });
            return RunOutcome.Abandoned;
        }
    }
}
