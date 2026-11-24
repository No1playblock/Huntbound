using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Delivery.ChapterStages;
namespace Delivery.RecoveryExpedition.Product
{
    // Product B adapter reuses the CODE085/095 result-proof protocol; TEST adapter remains unchanged.
    // Gated product factory; no bool/HP outcome setter, persistence or reward writer.
    public sealed class RecoveryProductSession
    {
        private readonly RecoveryRun route;
        private readonly RecoveryProductContent content;
        private readonly int capturedResendHp;
        private readonly ChapterStageProductContext chapter; private bool registered; private string settlementHash;
        private DeliveryStoredAttack stored;
        private RecoveryToken bound;
        private int generation;
        private bool applied;
        private bool explicitEnd;
        private bool closedAfterCommit;
        private RecoveryToken committedToken;
        private string committedHash, committedReceipt;
        private readonly List<DeliveryEnemy> roster = new List<DeliveryEnemy>();
        public DeliveryRun Battle { get; private set; }
        public RecoveryToken Token => route.Token;
        public RecoveryState State => route.State;
        public int Health => !applied && Battle != null ? Battle.Health : route.Health;
        public RecoveryStats EffectiveStats => route.EffectiveStats;
        public RecoveryNode CurrentNode => route.CurrentNode;
        public IReadOnlyList<string> OfferedBuffs => route.OfferedBuffs;
        public DeliveryStoredAttack StoredAttack => DeliveryBattleResult.CopyStored(!applied && Battle != null ? Battle.StoredAttack : stored);
        public bool CompletionEligible => route.CompletionEligible;
        public RecoverySnapshot Capture() => route.Capture();

        public RecoveryStart StartInfo => route.StartInfo;
        public string ExecutionHash => content.ExecutionHash;
        public string ExecutionId => content.Settings.executionId;
        public string ActivityId => content.Settings.activityId;
        public bool Registered => registered;
        public bool ExplicitEndObserved => explicitEnd;
        public IReadOnlyList<string> VisitedNodes => route.VisitedNodes;
        public IReadOnlyList<string> ClearedNodes => route.ClearedNodes;
        public IReadOnlyList<string> PlannedRoute => route.PlannedRoute;
        public string ApproachId => route.ApproachId;
        public string SelectedBuffId => route.SelectedBuffId;
        public RecoveryProductSettings Content => content.Settings;
        public static bool CanEnter(ChapterStageProductContext chapter)
        {
            if(chapter==null)return false;var access=chapter.ReadAccess();
            return access.profileId==chapter.ProfileId&&access.status=="Ready"&&access.access.Any(a=>a.id=="B_T1"&&a.unlocked)&&new[]{"MAIN_1_1","MAIN_1_2","MAIN_1_3"}.All(id=>access.stages.Any(s=>s.id==id&&s.completed));
        }
        public static RecoveryProductSession Create(ChapterStageProductContext chapter,DeliveryBakeryGrowthProductContext growth,int seed)
            =>Create(chapter,growth,seed,RecoveryProductContent.Load());
        internal static RecoveryProductSession Create(ChapterStageProductContext chapter,DeliveryBakeryGrowthProductContext growth,int seed,RecoveryProductContent content)
        {
            if(growth==null||chapter==null||growth.ProfileId!=chapter.ProfileId||!CanEnter(chapter))throw new InvalidOperationException("Confirmed same-profile main1-3 completion required for B");
            var config=DeliveryConfig.Load();var loadout=growth.Bridge.CaptureNextLoadout();
            var equipment=DeliveryEquipmentCombatLoadout.Capture(growth.Ledger.Snapshot,growth.Settings,loadout.BasicHpBonus);
            config.attackDamage=checked(config.attackDamage+loadout.BasicHpBonus);equipment.Apply(config);
            return new RecoveryProductSession(content,chapter,new RecoveryStart{profileId=chapter.ProfileId,runId=Guid.NewGuid().ToString("D"),seed=seed,loadout=new RecoveryStats{maximumHealth=config.health,basicHp=config.attackDamage,basicGuard=config.guardDamage,resendHp=config.resends[0].damage,resendGuard=config.resends[0].guardDamage}});
        }
        private RecoveryProductSession(RecoveryProductContent source,ChapterStageProductContext sourceChapter,RecoveryStart identity)
        {
            content=source;chapter=sourceChapter;route=new RecoveryRun(content.Settings.route,identity);
            // Rebuild from the pinned start and content, never from current gear. The
            // anchor is the original first resend; each source kind keeps its own damage.
            var original=content.Encounter(route.CurrentNode.encounter,identity.loadout).combat;
            capturedResendHp=checked(identity.loadout.resendHp-original.resends[0].damage);
            if(capturedResendHp<0)throw new ArgumentException("Pinned B resend loadout precedes its source template.");
        }
        // The composition owner must read its durable registration; no local reward/store authority.
        public bool AcceptRegistration(Func<RecoveryProductRegistration> readRegistered)
        {
            if(readRegistered==null||!CanEnter(chapter)||route.State!=RecoveryState.Fighting||route.Token.Revision!=0||Battle!=null)return false;
            var token=route.Token;var value=readRegistered();var start=route.StartInfo;
            if(value==null||value.ProfileId!=start.profileId||value.RunId!=start.runId||value.ActivityId!=ActivityId||value.ExecutionId!=ExecutionId||value.ExecutionHash!=ExecutionHash||!Hash(value.ContractHash)||!Same(token,route.Token))return false;
            if(registered)return settlementHash==value.ContractHash;
            registered=true;settlementHash=value.ContractHash;return true;
        }
        static bool Hash(string text)=>text!=null&&text.Length==64&&text.All(Uri.IsHexDigit);
        public bool TryStart(RecoveryToken token)
        {
            if (!registered || !Current(token) || route.State != RecoveryState.Fighting || Battle != null && !applied) return false;
            var node = route.CurrentNode;
            var encounter = content.Encounter(node.encounter, route.EffectiveStats);
            var config = DeliveryConfig.Parse(JsonUtility.ToJson(encounter.combat));
            var stats = route.EffectiveStats;
            config.health = stats.maximumHealth; config.attackDamage = stats.basicHp; config.guardDamage = stats.basicGuard;
            foreach(var resend in config.resends)resend.damage=checked(resend.damage+capturedResendHp);
            config.resendHpBonus = stats.resendHp - route.StartInfo.loadout.resendHp;
            config.enemySpawn = encounter.spawns[0].position;
            if(content.TryExpansion(encounter.spawns[0].profile.id,out var firstPrototype))
            {config.enemyHealth=firstPrototype.health;config.enemyGuard=firstPrototype.guard;}
            var next = new DeliveryRun(config);
            if (!next.TryRestoreEntry(route.Health, stored)) { next.Close(); return false; }
            roster.Clear();
            for (int i = 0; i < encounter.spawns.Length; i++)
            {
                var spawn=encounter.spawns[i];
                var enemy = i == 0 ? next.Enemies[0] : content.TryExpansion(spawn.profile.id,out var prototype)
                    ? next.AddEnemy(spawn.position,prototype.health,prototype.guard) : next.AddEnemy(spawn.position,encounter.combat.enemyHealth,encounter.combat.enemyGuard);
                next.ConfigureEnemy(enemy, encounter.spawns[i].profile); roster.Add(enemy);
            }
            content.Delay(next,node.encounter); Battle?.Close(); Battle = next; bound = token; generation = next.Generation; applied = false;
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
            applied = true; // Retain the real Won result/last-hit feedback until the next battle binds.
            return true;
        }
        public bool ChooseBuff(RecoveryToken token, string id) => route.ChooseBuff(token, id);
        public bool ChooseBranch(RecoveryToken token, string id) => route.ChooseBranch(token, id);
        public bool ResolveSupply(RecoveryToken token, bool use) => route.ResolveSupply(token, use);
        public bool Advance(RecoveryToken token) => route.Advance(token);
        public bool ConfirmEnd(RecoveryToken token)
        { if(!registered||!Current(token)||State!=RecoveryState.Eligible||Health<=0||!applied)return false;explicitEnd=true;return true; }
        // Reader must re-query a durable ledger; absence/uncertainty never means committed.
        // The composition owner supplies its already-frozen settlement hash, not a UI value.
        public bool CloseAfterExternalCommit(RecoveryToken token, string expectedContractHash, Func<RecoveryCommittedReceipt> readCommitted)
        {
            if (!registered || !explicitEnd || expectedContractHash != settlementHash || readCommitted == null || expectedContractHash == null || expectedContractHash.Length != 64) return false;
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
    public sealed class RecoveryProductRegistration
    {
        public string ProfileId {get;} public string RunId {get;} public string ActivityId {get;} public string ExecutionId {get;} public string ExecutionHash {get;} public string ContractHash {get;}
        public RecoveryProductRegistration(string profile,string run,string activity,string execution,string executionHash,string contractHash)
        {ProfileId=profile;RunId=run;ActivityId=activity;ExecutionId=execution;ExecutionHash=executionHash;ContractHash=contractHash;}
    }
}
