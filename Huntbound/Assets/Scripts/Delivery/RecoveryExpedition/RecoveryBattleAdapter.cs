#if UNITY_5_3_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Delivery.RecoveryExpedition
{
    // Projection supplied by a trusted, read-only durable receipt reader. No ledger dependency.
    public enum RecoveryCommitOutcome { Unknown, Completed, Failed, Abandoned }
    public sealed class RecoveryCommittedReceipt
    {
        public string ProfileId { get; }
        public string RunId { get; }
        public string ContractHash { get; }
        public string ReceiptId { get; }
        public RecoveryCommitOutcome Outcome { get; }
        public RecoveryCommittedReceipt(string profile, string run, string contractHash, string receipt, RecoveryCommitOutcome outcome)
        { ProfileId = profile; RunId = run; ContractHash = contractHash; ReceiptId = receipt; Outcome = outcome; }
    }
    // TEST-only bridge. Battle is exposed for trusted rendering/inspection, not untrusted mutation.
    // No bool/HP outcome setter, product entry, persistence or reward API.
    public sealed class RecoveryBattleAdapter
    {
        private readonly RecoveryRun route;
        private readonly RecoveryBattleDefinition definition;
        private DeliveryStoredAttack stored;
        private RecoveryToken bound;
        private int generation;
        private bool applied;
        private bool closedAfterCommit;
        private RecoveryToken committedToken;
        private string committedHash, committedReceipt;
        private readonly List<DeliveryEnemy> roster = new List<DeliveryEnemy>();
        public DeliveryRun Battle { get; private set; }
        public RecoveryToken Token => route.Token;
        public RecoveryState State => route.State;
        public int Health => route.Health;
        public RecoveryStats EffectiveStats => route.EffectiveStats;
        public RecoveryNode CurrentNode => route.CurrentNode;
        public IReadOnlyList<string> OfferedBuffs => route.OfferedBuffs;
        public DeliveryStoredAttack StoredAttack => DeliveryBattleResult.CopyStored(stored);
        public bool CompletionEligible => route.CompletionEligible;
        public RecoverySnapshot Capture() => route.Capture();

        public RecoveryBattleAdapter(RecoveryDefinition routeDefinition, RecoveryStart identity, RecoveryBattleDefinition battleDefinition)
        {
            route = new RecoveryRun(routeDefinition, identity);
            definition = (battleDefinition ?? throw new ArgumentNullException(nameof(battleDefinition))).Freeze(routeDefinition.FrozenCopy(), route.StartInfo.loadout);
        }
        public bool TryStart(RecoveryToken token)
        {
            if (!Current(token) || route.State != RecoveryState.Fighting || Battle != null && !applied) return false;
            var node = route.CurrentNode;
            var encounter = Array.Find(definition.encounters, e => e.id == node.encounter);
            var config = DeliveryConfig.Parse(JsonUtility.ToJson(encounter.combat));
            var stats = route.EffectiveStats;
            config.health = stats.maximumHealth; config.attackDamage = stats.basicHp; config.guardDamage = stats.basicGuard;
            config.resendHpBonus = stats.resendHp - route.StartInfo.loadout.resendHp;
            config.enemySpawn = encounter.spawns[0].position;
            var next = new DeliveryRun(config);
            if (!next.TryRestoreEntry(route.Health, stored)) { next.Close(); return false; }
            roster.Clear();
            for (int i = 0; i < encounter.spawns.Length; i++)
            {
                var enemy = i == 0 ? next.Enemies[0] : next.AddEnemy(encounter.spawns[i].position);
                next.ConfigureEnemy(enemy, encounter.spawns[i].profile); roster.Add(enemy);
            }
            Battle?.Close(); Battle = next; bound = token; generation = next.Generation; applied = false;
            return true;
        }
        public bool TryCommand(RecoveryToken token, DeliveryAction action, long id, Vector2 direction)
        {
            if (!Fighting(token) || !Enum.IsDefined(typeof(DeliveryAction), action) || !float.IsFinite(direction.x) || !float.IsFinite(direction.y)) return false;
            bool accepted = Battle.Command(action, id, Battle.Time, direction);
            if (Battle.Result != null) TryResolve(token, Battle, Battle.Result);
            return accepted;
        }
        public bool TryTick(RecoveryToken token, double delta, Vector2 direction)
        {
            if (!Fighting(token) || double.IsNaN(delta) || double.IsInfinity(delta) || delta < 0 ||
                !float.IsFinite(direction.x) || !float.IsFinite(direction.y)) return false;
            Battle.Tick(delta, direction);
            if (Battle.Result != null) TryResolve(token, Battle, Battle.Result);
            return true;
        }
        public bool ReleaseSpecial(RecoveryToken token)
        { if (!Fighting(token)) return false; Battle.ReleaseSpecial(); return true; }
        public bool TryResolve(RecoveryToken token, DeliveryRun source, DeliveryBattleResult result)
        {
            if (!Owns(token) || applied || !ReferenceEquals(source, Battle) || result == null || !ReferenceEquals(result, source.Result) ||
                result.State != source.State || result.Health != source.Health || source.Enemies.Count != roster.Count) return false;
            for (int i = 0; i < roster.Count; i++) if (!ReferenceEquals(roster[i], source.Enemies[i])) return false;
            bool won = result.State == DeliveryState.Won;
            if (!won && result.State != DeliveryState.Failed || won && result.Health <= 0 || !won && result.Health != 0) return false;
            if (won)
                foreach (var enemy in roster)
                {
                    if (enemy.Health > 0) return false;
                    bool killedByModel = false;
                    foreach (var hit in source.DamageHits)
                        if (hit.Generation == generation && hit.EnemyId == enemy.Id && hit.HpBefore > 0 && hit.HpAfter == 0) killedByModel = true;
                    if (!killedByModel) return false;
                }
            var carry = won ? result.StoredAttack : null;
            string storedId = carry == null ? "" : carry.Resend.id;
            if (!route.FinishBattle(bound, route.CurrentNode.encounter, won, result.Health, storedId)) return false;
            stored = won ? carry : null;
            applied = true; Battle.Close();
            return true;
        }
        public bool ChooseBuff(RecoveryToken token, string id) => route.ChooseBuff(token, id);
        public bool ChooseBranch(RecoveryToken token, string id) => route.ChooseBranch(token, id);
        public bool ResolveSupply(RecoveryToken token, bool use) => route.ResolveSupply(token, use);
        public bool Advance(RecoveryToken token) => route.Advance(token);
        // Reader must re-query a durable ledger; absence/uncertainty never means committed.
        // The composition owner supplies its already-frozen settlement hash, not a UI value.
        public bool CloseAfterExternalCommit(RecoveryToken token, string expectedContractHash, Func<RecoveryCommittedReceipt> readCommitted)
        {
            if (readCommitted == null || expectedContractHash == null || expectedContractHash.Length != 64) return false;
            foreach (char c in expectedContractHash) if (!Uri.IsHexDigit(c)) return false;
            if (closedAfterCommit)
            {
                if (route.State != RecoveryState.Closed || !Same(token, committedToken) || expectedContractHash != committedHash) return false;
            }
            else if (!Current(token) || route.State != RecoveryState.Eligible || route.Health <= 0 || !applied) return false;
            var receipt = readCommitted(); // I/O propagates; route/temporary state is unchanged.
            var start = route.StartInfo;
            if (receipt == null || receipt.Outcome != RecoveryCommitOutcome.Completed || receipt.ProfileId != start.profileId ||
                receipt.RunId != start.runId || receipt.ReceiptId != start.runId || receipt.ContractHash != expectedContractHash) return false;
            if (closedAfterCommit) return receipt.ReceiptId == committedReceipt;
            // Recheck after the callback: it must not advance/replace the observed session.
            if (!Current(token) || route.State != RecoveryState.Eligible || !route.CloseAfterExternalCommit(token)) return false;
            committedToken = token; committedHash = expectedContractHash; committedReceipt = receipt.ReceiptId; closedAfterCommit = true;
            Battle?.Close(); stored = null; applied = true;
            return true;
        }
        public bool Abandon(RecoveryToken token)
        {
            if (!route.Abandon(token)) return false;
            Battle?.Close(); stored = null; applied = true; return true;
        }
        private bool Current(RecoveryToken t) => Same(t, route.Token);
        private static bool Same(RecoveryToken a, RecoveryToken b) => a.RunId == b.RunId && a.NodeId == b.NodeId && a.Revision == b.Revision && a.EntryId == b.EntryId;
        private bool Owns(RecoveryToken t) => Battle != null && Same(t, bound) && Current(t) && route.State == RecoveryState.Fighting && Battle.Generation == generation;
        private bool Fighting(RecoveryToken t) => Owns(t) && !applied && Battle.State == DeliveryState.Battle;
    }
}
#endif
