using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Delivery.RecoveryExpedition
{
    public enum RecoveryNodeKind { Combat, Supply, Boss }
    public enum RecoveryEffect { BasicHp, BasicGuard, ResendHp, MaximumHealth }

    [Serializable] public sealed class RecoveryNode
    {
        public string id, encounter;
        public RecoveryNodeKind kind;
        public int healBasisPoints;
        public RecoveryNode Copy() => (RecoveryNode)MemberwiseClone();
    }
    [Serializable] public sealed class RecoveryBranch
    {
        public string id;
        public List<string> nodes = new List<string>();
        public RecoveryBranch Copy() => new RecoveryBranch { id = id, nodes = new List<string>(nodes) };
    }
    [Serializable] public sealed class RecoveryBuff
    {
        public string id;
        public RecoveryEffect effect;
        public int basisPoints;
        public RecoveryBuff Copy() => (RecoveryBuff)MemberwiseClone();
    }
    // Standalone route definition. No rewards, tier entitlement, Unity resources or product defaults.
    [Serializable] public sealed class RecoveryDefinition
    {
        public int schemaVersion, contentVersion, generatorVersion, offerCount;
        public string id, startNode, bossNode;
        public List<RecoveryNode> nodes = new List<RecoveryNode>();
        public List<RecoveryBranch> branches = new List<RecoveryBranch>();
        public List<string> approaches = new List<string>();
        public List<RecoveryBuff> buffs = new List<RecoveryBuff>();
        public List<string> storedActions = new List<string>();
        internal static void Require(bool condition, string message)
        { if (!condition) throw new ArgumentException("Recovery definition/state: " + message); }
        internal static bool Id(string value) => !string.IsNullOrWhiteSpace(value) && value == value.Trim();
        public void Validate()
        {
            Require(schemaVersion == 1 && contentVersion > 0 && generatorVersion == 1 && Id(id), "unknown schema/generator or identity");
            Require(nodes != null && nodes.Count == 9 && branches != null && branches.Count == 2 && approaches != null && approaches.Count == 3,
                "prototype requires nine nodes, two branches and three approaches");
            Require(buffs != null && buffs.Count >= 3 && offerCount >= 1 && offerCount <= buffs.Count && buffs.Count <= 32 &&
                storedActions != null && storedActions.Count > 0, "invalid offers/action catalog");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var n in nodes)
            {
                Require(n != null && Id(n.id) && ids.Add(n.id) && Enum.IsDefined(typeof(RecoveryNodeKind), n.kind), "duplicate/invalid node");
                Require(n.healBasisPoints >= 0 && n.healBasisPoints <= 10000, "invalid supply fraction");
                Require(n.kind == RecoveryNodeKind.Supply ? n.encounter == "" && n.healBasisPoints > 0 : Id(n.encounter) && n.healBasisPoints == 0,
                    "supply/combat payload mismatch");
            }
            Require(FindNode(startNode)?.kind == RecoveryNodeKind.Combat && FindNode(bossNode)?.kind == RecoveryNodeKind.Boss && startNode != bossNode,
                "invalid start/boss");
            var used = new HashSet<string>(StringComparer.Ordinal) { startNode, bossNode };
            var branchIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var b in branches)
            {
                Require(b != null && Id(b.id) && branchIds.Add(b.id) && b.nodes != null && b.nodes.Count == 2, "invalid branch");
                int combat = 0, supply = 0;
                foreach (var key in b.nodes)
                {
                    var n = FindNode(key);
                    Require(n != null && used.Add(key), "shared/unknown branch node");
                    if (n.kind == RecoveryNodeKind.Combat) combat++;
                    if (n.kind == RecoveryNodeKind.Supply) supply++;
                }
                Require(combat == 1 && supply == 1, "branch must contain one combat and one supply");
            }
            Require(FindNode(branches[0].nodes[0]).kind != FindNode(branches[1].nodes[0]).kind, "branches must differ in supply timing");
            foreach (var key in approaches)
                Require(FindNode(key)?.kind == RecoveryNodeKind.Combat && used.Add(key), "invalid approach");
            Require(used.Count == nodes.Count, "unused node in definition");
            var buffIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var b in buffs)
                Require(b != null && Id(b.id) && buffIds.Add(b.id) && Enum.IsDefined(typeof(RecoveryEffect), b.effect) && b.basisPoints > 0 && b.basisPoints <= 10000,
                    "duplicate/invalid buff or fraction");
            var actions = new HashSet<string>(StringComparer.Ordinal);
            foreach (var action in storedActions) Require(Id(action) && actions.Add(action), "invalid stored action");
        }
        internal RecoveryNode FindNode(string key) => nodes.Find(n => n != null && n.id == key);
        internal RecoveryBuff FindBuff(string key) => buffs.Find(b => b != null && b.id == key);
        internal RecoveryBranch FindBranch(string key) => branches.Find(b => b != null && b.id == key);
        internal RecoveryDefinition FrozenCopy()
        {
            Validate();
            var d = new RecoveryDefinition { schemaVersion = schemaVersion, contentVersion = contentVersion, generatorVersion = generatorVersion,
                offerCount = offerCount, id = id, startNode = startNode, bossNode = bossNode,
                approaches = new List<string>(approaches), storedActions = new List<string>(storedActions) };
            foreach (var n in nodes) d.nodes.Add(n.Copy());
            foreach (var b in branches) d.branches.Add(b.Copy());
            foreach (var b in buffs) d.buffs.Add(b.Copy());
            return d;
        }
        public string ContractHash()
        {
            Validate();
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream, Encoding.UTF8, true))
            {
                writer.Write(schemaVersion); writer.Write(contentVersion); writer.Write(generatorVersion); writer.Write(id);
                writer.Write(offerCount); writer.Write(startNode); writer.Write(bossNode); writer.Write(nodes.Count);
                foreach (var n in nodes) { writer.Write(n.id); writer.Write((int)n.kind); writer.Write(n.encounter); writer.Write(n.healBasisPoints); }
                writer.Write(branches.Count);
                foreach (var b in branches) { writer.Write(b.id); writer.Write(b.nodes.Count); foreach (var key in b.nodes) writer.Write(key); }
                writer.Write(approaches.Count); foreach (var key in approaches) writer.Write(key);
                writer.Write(buffs.Count); foreach (var b in buffs) { writer.Write(b.id); writer.Write((int)b.effect); writer.Write(b.basisPoints); }
                writer.Write(storedActions.Count); foreach (var key in storedActions) writer.Write(key);
                writer.Flush();
                using (var sha = SHA256.Create()) return Hex(sha.ComputeHash(stream.ToArray()));
            }
        }
        internal static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
    }

    internal sealed class RecoveryRandom
    {
        private uint state;
        internal RecoveryRandom(int seed, string hash, string channel)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(seed.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + hash + ":" + channel));
                state = (uint)bytes[0] | ((uint)bytes[1] << 8) | ((uint)bytes[2] << 16) | ((uint)bytes[3] << 24);
                if (state == 0) state = 0x9e3779b9;
            }
        }
        private uint Next() { state ^= state << 13; state ^= state >> 17; state ^= state << 5; return state; }
        internal int Index(int count)
        {
            uint limit = uint.MaxValue - uint.MaxValue % (uint)count, n;
            do { n = Next(); } while (n > limit);
            // xorshift visits 1..uint.MaxValue; map accepted values to 0..limit-1.
            return (int)((n - 1) % (uint)count);
        }
    }
}
