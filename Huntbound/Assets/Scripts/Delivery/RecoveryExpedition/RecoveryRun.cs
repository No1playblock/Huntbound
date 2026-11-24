using System;
using System.Collections.Generic;

namespace Delivery.RecoveryExpedition
{
    // Pure route/choice coordinator. Combat outcomes are trusted adapter inputs, never fabricated here.
    public sealed class RecoveryRun
    {
        private readonly RecoveryDefinition definition;
        private readonly RecoveryStart start;
        private readonly string hash, approach;
        private readonly List<string> offers, visited = new List<string>(), cleared = new List<string>();
        private readonly List<RecoveryCommand> journal = new List<RecoveryCommand>();
        private List<string> route;
        private string node, branch = "", selected = "", stored = "";
        private bool buffResolved;
        private long revision, entryId = 1;
        public RecoveryState State { get; private set; } = RecoveryState.Fighting;
        public int Health { get; private set; }
        public string ContractHash => hash;
        public string ApproachId => approach;
        public string BranchId => branch;
        public string SelectedBuffId => selected;
        public string StoredActionId => stored;
        public RecoveryNode CurrentNode => definition.FindNode(node).Copy();
        public RecoveryStart StartInfo => start.Copy();
        public RecoveryToken Token => new RecoveryToken(start.runId, node, revision, entryId);
        public IReadOnlyList<string> OfferedBuffs => offers.AsReadOnly();
        public IReadOnlyList<string> VisitedNodes => visited.AsReadOnly();
        public IReadOnlyList<string> ClearedNodes => cleared.AsReadOnly();
        public IReadOnlyList<string> PlannedRoute => route == null ? Array.AsReadOnly(Array.Empty<string>()) : route.AsReadOnly();
        public bool CompletionEligible => State == RecoveryState.Eligible;
        public bool Active => State != RecoveryState.Eligible && State != RecoveryState.Failed && State != RecoveryState.Abandoned && State != RecoveryState.Closed;
        public RecoveryStats EffectiveStats
        {
            get
            {
                var stats = start.loadout;
                var buff = selected == "" ? null : definition.FindBuff(selected);
                if (buff == null) return stats;
                switch (buff.effect)
                {
                    case RecoveryEffect.BasicHp: stats.basicHp = Scale(stats.basicHp, buff.basisPoints); break;
                    case RecoveryEffect.BasicGuard: stats.basicGuard = Scale(stats.basicGuard, buff.basisPoints); break;
                    case RecoveryEffect.ResendHp: stats.resendHp = Scale(stats.resendHp, buff.basisPoints); break;
                    case RecoveryEffect.MaximumHealth: stats.maximumHealth = Scale(stats.maximumHealth, buff.basisPoints); break;
                }
                return stats;
            }
        }
        private static int Scale(int n, int basisPoints) => checked((int)((long)n * (10000 + basisPoints) / 10000));

        public RecoveryRun(RecoveryDefinition source, RecoveryStart identity)
        {
            if (source == null || identity == null) throw new ArgumentNullException();
            definition = source.FrozenCopy(); start = identity.Copy(); start.Validate();
            hash = definition.ContractHash(); node = definition.startNode; Health = start.loadout.maximumHealth; visited.Add(node);
            approach = definition.approaches[new RecoveryRandom(start.seed, hash, "approach").Index(definition.approaches.Count)];
            offers = new List<string>(); foreach (var b in definition.buffs) offers.Add(b.id);
            var random = new RecoveryRandom(start.seed, hash, "buff-offers");
            for (int i = offers.Count - 1; i > 0; i--) { int j = random.Index(i + 1); var old = offers[i]; offers[i] = offers[j]; offers[j] = old; }
            offers.RemoveRange(definition.offerCount, offers.Count - definition.offerCount);
        }
        private bool Accept(RecoveryToken token) => token.RunId == start.runId && token.NodeId == node && token.Revision == revision && token.EntryId == entryId;
        private RecoveryCommand Command(RecoveryToken t, RecoveryCommandKind kind) => new RecoveryCommand { kind = kind, revision = t.Revision, entryId = t.EntryId, node = t.NodeId };
        private void Record(RecoveryCommand command) { journal.Add(command.Copy()); revision++; }
        private void ClearTemporary() { selected = ""; stored = ""; Health = Math.Min(Health, start.loadout.maximumHealth); }

        // The future battle adapter must bind token + encounter and attest all enemy targets are cleared.
        // A checkpoint contains only the last accepted room-boundary HP, not ongoing enemy/animation state.
        public bool FinishBattle(RecoveryToken t, string encounter, bool won, int remainingHealth, string storedAction)
        {
            if (!Accept(t) || State != RecoveryState.Fighting || encounter != definition.FindNode(node).encounter) return false;
            if (remainingHealth < 0 || remainingHealth > Health || storedAction == null ||
                storedAction != "" && !definition.storedActions.Contains(storedAction) || !won && remainingHealth != 0) return false;
            var command = Command(t, RecoveryCommandKind.BattleEnd);
            command.argument = encounter; command.flag = won; command.health = remainingHealth; command.storedAction = storedAction;
            Health = remainingHealth; stored = storedAction;
            if (Health == 0) { State = RecoveryState.Failed; ClearTemporary(); }
            else
            {
                cleared.Add(node);
                State = node == definition.bossNode ? RecoveryState.Eligible : node == definition.startNode ? RecoveryState.ChoosingBuff : RecoveryState.Moving;
            }
            Record(command); return true;
        }
        // Empty string is the explicit 'continue without a buff' decision. Never a silent default.
        public bool ChooseBuff(RecoveryToken t, string id)
        {
            if (!Accept(t) || State != RecoveryState.ChoosingBuff || buffResolved || id == null || id != "" && !offers.Contains(id)) return false;
            var command = Command(t, RecoveryCommandKind.Buff); command.argument = id;
            int oldMaximum = EffectiveStats.maximumHealth;
            selected = id; buffResolved = true;
            Health = Math.Min(EffectiveStats.maximumHealth, checked(Health + (EffectiveStats.maximumHealth - oldMaximum)));
            State = RecoveryState.ChoosingRoute; Record(command); return true;
        }
        public bool ChooseBranch(RecoveryToken t, string id)
        {
            if (!Accept(t) || State != RecoveryState.ChoosingRoute || branch != "" || id == null) return false;
            var path = definition.FindBranch(id); if (path == null) return false;
            var command = Command(t, RecoveryCommandKind.Branch); command.argument = id;
            branch = id; route = new List<string> { definition.startNode }; route.AddRange(path.nodes); route.Add(approach); route.Add(definition.bossNode);
            State = RecoveryState.Moving; Record(command); return true;
        }
        public bool Advance(RecoveryToken t)
        {
            if (!Accept(t) || State != RecoveryState.Moving || route == null) return false;
            int index = route.IndexOf(node); if (index < 0 || index >= route.Count - 1) return false;
            var command = Command(t, RecoveryCommandKind.Advance);
            node = route[index + 1]; entryId++; visited.Add(node);
            State = definition.FindNode(node).kind == RecoveryNodeKind.Supply ? RecoveryState.Supply : RecoveryState.Fighting;
            Record(command); return true;
        }
        public bool ResolveSupply(RecoveryToken t, bool use)
        {
            if (!Accept(t) || State != RecoveryState.Supply) return false;
            int amount = (int)((long)EffectiveStats.maximumHealth * definition.FindNode(node).healBasisPoints / 10000);
            if (use && (amount <= 0 || Health == EffectiveStats.maximumHealth)) return false;
            var command = Command(t, RecoveryCommandKind.Supply); command.flag = use;
            if (use) Health = (int)Math.Min(EffectiveStats.maximumHealth, (long)Health + amount);
            State = RecoveryState.Moving; Record(command); return true;
        }
        public bool Abandon(RecoveryToken t)
        {
            if (!Accept(t) || !Active) return false;
            var command = Command(t, RecoveryCommandKind.Abandon);
            State = RecoveryState.Abandoned; ClearTemporary(); Record(command); return true;
        }
        // Called by a future owner only AFTER its durable reward receipt. Does not write/award anything.
        public bool CloseAfterExternalCommit(RecoveryToken t)
        {
            if (!Accept(t) || State != RecoveryState.Eligible) return false;
            var command = Command(t, RecoveryCommandKind.ExternalCompletion);
            State = RecoveryState.Closed; ClearTemporary(); Record(command); return true;
        }
        public bool ResolveInterruptedExploration() => Active && Abandon(Token);

        public RecoverySnapshot Capture()
        {
            var snapshot = new RecoverySnapshot { contractHash = hash, start = start.Copy(), state = State, revision = revision, entryId = entryId,
                node = node, branch = branch, selectedBuff = selected, approach = approach, storedAction = stored, health = Health,
                offeredBuffs = new List<string>(offers) };
            foreach (var c in journal) snapshot.commands.Add(c.Copy());
            return snapshot;
        }
        public static RecoveryRun Restore(RecoveryDefinition definition, RecoverySnapshot snapshot, RecoveryStart expectedIdentity)
        {
            if (snapshot == null || expectedIdentity == null) throw new ArgumentNullException();
            expectedIdentity.Validate();
            RecoveryDefinition.Require(snapshot.schemaVersion == 1 && snapshot.start != null && snapshot.commands != null && snapshot.commands.Count <= 32,
                "invalid snapshot format/journal");
            snapshot.start.Validate();
            RecoveryDefinition.Require(snapshot.start.profileId == expectedIdentity.profileId && snapshot.start.runId == expectedIdentity.runId &&
                snapshot.start.seed == expectedIdentity.seed && snapshot.start.loadout.Same(expectedIdentity.loadout), "foreign identity/seed/loadout");
            var run = new RecoveryRun(definition, expectedIdentity);
            RecoveryDefinition.Require(run.hash == snapshot.contractHash, "incompatible definition");
            foreach (var c in snapshot.commands)
            {
                RecoveryDefinition.Require(c != null && Enum.IsDefined(typeof(RecoveryCommandKind), c.kind), "unknown/null command");
                var t = new RecoveryToken(expectedIdentity.runId, c.node, c.revision, c.entryId);
                bool accepted;
                switch (c.kind)
                {
                    case RecoveryCommandKind.BattleEnd: accepted = run.FinishBattle(t, c.argument, c.flag, c.health, c.storedAction); break;
                    case RecoveryCommandKind.Buff: accepted = run.ChooseBuff(t, c.argument); break;
                    case RecoveryCommandKind.Branch: accepted = run.ChooseBranch(t, c.argument); break;
                    case RecoveryCommandKind.Advance: accepted = run.Advance(t); break;
                    case RecoveryCommandKind.Supply: accepted = run.ResolveSupply(t, c.flag); break;
                    case RecoveryCommandKind.Abandon: accepted = run.Abandon(t); break;
                    default: accepted = run.CloseAfterExternalCommit(t); break;
                }
                RecoveryDefinition.Require(accepted && SameCommand(c, run.journal[run.journal.Count - 1]), "illegal/replayed/noncanonical command");
            }
            RecoveryDefinition.Require(snapshot.state == run.State && snapshot.revision == run.revision && snapshot.entryId == run.entryId &&
                snapshot.node == run.node && snapshot.branch == run.branch && snapshot.selectedBuff == run.selected && snapshot.approach == run.approach &&
                snapshot.storedAction == run.stored && snapshot.health == run.Health && snapshot.offeredBuffs != null && snapshot.offeredBuffs.Count == run.offers.Count,
                "snapshot summary mismatch");
            for (int i = 0; i < run.offers.Count; i++) RecoveryDefinition.Require(snapshot.offeredBuffs[i] == run.offers[i], "rerolled offers");
            return run;
        }
        private static bool SameCommand(RecoveryCommand a, RecoveryCommand b) => a.kind == b.kind && a.revision == b.revision && a.entryId == b.entryId &&
            a.node == b.node && a.argument == b.argument && a.storedAction == b.storedAction && a.health == b.health && a.flag == b.flag;
    }
}
