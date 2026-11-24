using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Des067
{
    public enum SourceKind { StageLedger, LegacyGrowth, LegacyWarehouse }
    [Serializable] public sealed class StageRule { public string id, sourceId, completionId, contractId; public int contractVersion; public string[] requires; }
    [Serializable] public sealed class AccessRule { public string id; public string[] requires; }
    [Serializable] public sealed class LegacyMap { public string sourceId, sourceCompletionId, targetStageId, approvalId; }
    [Serializable] public sealed class AccessConfig
    {
        public int schemaVersion, version;
        public string id;
        public StageRule[] stages;
        public AccessRule[] access;
        public LegacyMap[] legacyMappings;
    }
    [Serializable] public sealed class CompletionFact
    { public string sourceId, completionId, receiptId, runId, contractHash, contractId; public int contractVersion; public long sourceRevision; }
    [Serializable] public sealed class SourceSnapshot
    {
        public string id, profileId, payloadHash;
        public SourceKind kind;
        public bool missing;
        public long revision;
        public List<CompletionFact> completed = new();
        public List<string> pendingRuns = new();
    }
    public interface ICompletionSource { string Id { get; } SourceKind Kind { get; } SourceSnapshot Read(string expectedProfile); }
    [Serializable] public sealed class StageStatus
    { public string id; public bool completed, canEnter; public List<string> missing = new(); public List<CompletionFact> proof = new(); }
    [Serializable] public sealed class AccessStatus
    { public string id; public bool unlocked; public List<string> missing = new(); }
    [Serializable] public sealed class AccessReport
    {
        public string profileId, configId, configHash, status;
        public int configVersion;
        public List<SourceSnapshot> sources = new();
        public List<StageStatus> stages = new();
        public List<AccessStatus> access = new();
        public List<CompletionFact> unmapped = new();
        public List<string> issues = new();
    }
    // Read-only, caller-supplied sources/config. No writer, reward, migration or profile factory.
    public sealed class StageAccessModel
    {
        private readonly AccessConfig config;
        private readonly Dictionary<string, ICompletionSource> sources = new(StringComparer.Ordinal);
        private readonly string hash;
        public StageAccessModel(AccessConfig config, params ICompletionSource[] inputs)
        {
            if (config == null || inputs == null) throw new ArgumentNullException();
            this.config = JsonUtility.FromJson<AccessConfig>(JsonUtility.ToJson(config));
            foreach (var source in inputs)
                if (source == null || string.IsNullOrWhiteSpace(source.Id) || sources.ContainsKey(source.Id)) throw new ArgumentException("Duplicate/missing source binding.");
                else sources.Add(source.Id, source);
            Validate(); hash = DeliveryGrowthV2Catalog.Hash(JsonUtility.ToJson(this.config));
        }
        private void Validate()
        {
            if (config.schemaVersion != 1 || config.version <= 0 || string.IsNullOrWhiteSpace(config.id) ||
                config.stages == null || config.stages.Length == 0 || config.access == null || config.legacyMappings == null) throw new ArgumentException("Invalid access config.");
            var stages = new HashSet<string>(); var keys = new HashSet<string>();
            foreach (var stage in config.stages)
            {
                if (stage == null || string.IsNullOrWhiteSpace(stage.id) || stages.Contains(stage.id) || !sources.TryGetValue(stage.sourceId ?? "", out var source) ||
                    source.Kind != SourceKind.StageLedger || string.IsNullOrWhiteSpace(stage.completionId) || string.IsNullOrWhiteSpace(stage.contractId) || stage.contractVersion <= 0 ||
                    !keys.Add(stage.sourceId + "|" + stage.completionId))
                    throw new ArgumentException("Invalid/duplicate stage source or completion.");
                Requirements(stage.requires, stages); // Topological ordering: no cycles/unknown stage or B/C prerequisites.
                stages.Add(stage.id);
            }
            var ids = new HashSet<string>(stages);
            foreach (var gate in config.access)
            {
                if (gate == null || string.IsNullOrWhiteSpace(gate.id) || !ids.Add(gate.id)) throw new ArgumentException("Invalid/duplicate access target.");
                Requirements(gate.requires, stages);
            }
            keys.Clear();
            foreach (var map in config.legacyMappings)
                if (map == null || !sources.TryGetValue(map.sourceId ?? "", out var source) || source.Kind == SourceKind.StageLedger ||
                    !stages.Contains(map.targetStageId ?? "") || string.IsNullOrWhiteSpace(map.sourceCompletionId) || string.IsNullOrWhiteSpace(map.approvalId) ||
                    !keys.Add(map.sourceId + "|" + map.sourceCompletionId)) throw new ArgumentException("Explicit unambiguous approved legacy equivalence required.");
        }
        private static void Requirements(string[] values, HashSet<string> stages)
        {
            if (values == null) throw new ArgumentException("Missing prerequisites.");
            var unique = new HashSet<string>();
            foreach (var id in values) if (id == null || !stages.Contains(id) || !unique.Add(id)) throw new ArgumentException("Unknown/duplicate/cyclic prerequisite.");
        }
        public AccessReport Evaluate(string expectedProfile)
        {
            if (!Guid.TryParseExact(expectedProfile, "D", out var id) || id == Guid.Empty) throw new ArgumentException("Explicit profile required.");
            var report = new AccessReport { profileId = expectedProfile, configId = config.id, configVersion = config.version, configHash = hash, status = "Ready" };
            var evidence = new Dictionary<string, List<CompletionFact>>();
            foreach (var rule in config.stages) evidence.Add(rule.id, new List<CompletionFact>());
            try
            {
                foreach (var source in sources.Values)
                {
                    var snapshot = source.Read(expectedProfile);
                    if (snapshot == null || snapshot.id != source.Id || snapshot.kind != source.Kind || snapshot.profileId != expectedProfile)
                        throw new InvalidOperationException("Foreign or mismatched source snapshot.");
                    report.sources.Add(snapshot);
                    var receipts = new Dictionary<string, string>();
                    foreach (var fact in snapshot.completed)
                    {
                        if (fact.sourceId != source.Id || string.IsNullOrWhiteSpace(fact.receiptId) || string.IsNullOrWhiteSpace(fact.contractHash))
                            throw new InvalidOperationException("Invalid authoritative completion reference.");
                        if (receipts.TryGetValue(fact.receiptId, out string completion))
                        { if (completion != fact.completionId) throw new InvalidOperationException("Conflicting receipt identity."); else continue; }
                        receipts.Add(fact.receiptId, fact.completionId);
                        string target = null;
                        if (source.Kind == SourceKind.StageLedger)
                            target = Array.Find(config.stages, s => s.sourceId == source.Id && s.completionId == fact.completionId && s.contractId == fact.contractId && s.contractVersion == fact.contractVersion)?.id;
                        else target = Array.Find(config.legacyMappings, m => m.sourceId == source.Id && m.sourceCompletionId == fact.completionId)?.targetStageId;
                        if (target == null) report.unmapped.Add(fact); else evidence[target].Add(fact);
                    }
                }
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException || error is InvalidOperationException || error is OverflowException)
            { report.status = "Unavailable"; report.issues.Add(error.Message); report.sources.Clear(); report.unmapped.Clear(); }
            var completed = new HashSet<string>();
            if (report.status == "Ready") foreach (var rule in config.stages) if (evidence[rule.id].Count > 0) completed.Add(rule.id);
            foreach (var rule in config.stages)
            {
                var state = new StageStatus { id = rule.id, completed = completed.Contains(rule.id) };
                foreach (string needed in rule.requires) if (!completed.Contains(needed)) state.missing.Add(needed);
                state.canEnter = report.status == "Ready" && state.missing.Count == 0;
                if (report.status == "Ready") state.proof.AddRange(evidence[rule.id]);
                report.stages.Add(state);
            }
            foreach (var rule in config.access)
            {
                var gate = new AccessStatus { id = rule.id };
                foreach (string needed in rule.requires) if (!completed.Contains(needed)) gate.missing.Add(needed);
                gate.unlocked = report.status == "Ready" && gate.missing.Count == 0; report.access.Add(gate);
            }
            return report;
        }
    }
}
