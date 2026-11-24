#if UNITY_5_3_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Delivery.RecoveryExpedition
{
    [Serializable] public sealed class RecoveryBattleSpawn
    {
        public Vector2 position;
        public DeliveryEnemyProfile profile;
    }
    [Serializable] public sealed class RecoveryBattleEncounter
    {
        public string id;
        public DeliveryConfig combat;
        public RecoveryBattleSpawn[] spawns;
    }
    [Serializable] public sealed class RecoveryBattleDefinition
    {
        public bool testOnly;
        public string id;
        public RecoveryBattleEncounter[] encounters;

        internal RecoveryBattleDefinition Freeze(RecoveryDefinition route, RecoveryStats baseline)
        {
            var copy = JsonUtility.FromJson<RecoveryBattleDefinition>(JsonUtility.ToJson(this));
            if (!copy.testOnly || string.IsNullOrWhiteSpace(copy.id) || !copy.id.StartsWith("TEST-", StringComparison.Ordinal) || copy.encounters == null)
                throw new ArgumentException("Recovery battle requires TEST-only encounter data.");
            var ids = new HashSet<string>();
            foreach (var encounter in copy.encounters)
            {
                if (encounter == null || string.IsNullOrWhiteSpace(encounter.id) || !ids.Add(encounter.id) || encounter.spawns == null || encounter.spawns.Length == 0)
                    throw new ArgumentException("Missing/duplicate recovery encounter or roster.");
                encounter.combat = DeliveryConfig.Parse(JsonUtility.ToJson(encounter.combat));
                var c = encounter.combat;
                if (c.health != baseline.maximumHealth || c.attackDamage != baseline.basicHp || c.guardDamage != baseline.basicGuard || c.resendHpBonus != 0)
                    throw new ArgumentException("Combat baseline differs from route loadout.");
                foreach (var resend in c.resends)
                    if (resend.damage != baseline.resendHp || resend.guardDamage != baseline.resendGuard || !route.storedActions.Contains(resend.id))
                        throw new ArgumentException("Recovery prototype requires a common, registered base resend stat.");
                foreach (var spawn in encounter.spawns)
                {
                    if (spawn == null || !Inside(spawn.position, c.arena) || spawn.profile == null)
                        throw new ArgumentException("Invalid recovery enemy spawn/profile.");
                    // Existing public validation owns pattern/profile correctness.
                    var probe = new DeliveryRun(c);
                    probe.ConfigureEnemy(probe.Enemies[0], spawn.profile);
                    probe.Close();
                }
                if (!Inside(c.playerSpawn, c.arena)) throw new ArgumentException("Invalid player spawn.");
            }
            var used = new HashSet<string>();
            foreach (var node in route.nodes)
                if (node.kind != RecoveryNodeKind.Supply)
                {
                    if (!ids.Contains(node.encounter)) throw new ArgumentException("Missing route encounter mapping.");
                    used.Add(node.encounter);
                }
            if (used.Count != ids.Count) throw new ArgumentException("Unused recovery encounter mapping.");
            return copy;
        }
        private static bool Inside(Vector2 point, Vector2 bounds) => float.IsFinite(point.x) && float.IsFinite(point.y) &&
            Math.Abs(point.x) < bounds.x && Math.Abs(point.y) < bounds.y;
    }
}
#endif
