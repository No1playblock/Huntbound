using System;
using System.Collections.Generic;

namespace Delivery.RecoveryExpedition
{
    public enum RecoveryState { Fighting, ChoosingBuff, ChoosingRoute, Moving, Supply, Eligible, Failed, Abandoned, Closed }
    public enum RecoveryCommandKind { BattleEnd, Buff, Branch, Advance, Supply, Abandon, ExternalCompletion }

    [Serializable] public struct RecoveryStats
    {
        public int maximumHealth, basicHp, basicGuard, resendHp, resendGuard;
        internal void Validate()
        {
            RecoveryDefinition.Require(maximumHealth > 0 && basicHp >= 0 && basicGuard >= 0 && resendHp >= 0 && resendGuard >= 0 &&
                maximumHealth <= int.MaxValue / 2 && basicHp <= int.MaxValue / 2 && basicGuard <= int.MaxValue / 2 &&
                resendHp <= int.MaxValue / 2 && resendGuard <= int.MaxValue / 2, "invalid/overflowing loadout");
        }
        internal bool Same(RecoveryStats s) => maximumHealth == s.maximumHealth && basicHp == s.basicHp && basicGuard == s.basicGuard && resendHp == s.resendHp && resendGuard == s.resendGuard;
    }
    [Serializable] public sealed class RecoveryStart
    {
        public string profileId, runId;
        public int seed;
        public RecoveryStats loadout;
        public RecoveryStart Copy() => (RecoveryStart)MemberwiseClone();
        internal void Validate()
        {
            RecoveryDefinition.Require(Guid.TryParseExact(profileId, "D", out var p) && p != Guid.Empty &&
                Guid.TryParseExact(runId, "D", out var r) && r != Guid.Empty, "invalid profile/run ID");
            loadout.Validate();
        }
    }
    public readonly struct RecoveryToken
    {
        public readonly string RunId, NodeId;
        public readonly long Revision, EntryId;
        public RecoveryToken(string runId, string nodeId, long revision, long entryId)
        { RunId = runId; NodeId = nodeId; Revision = revision; EntryId = entryId; }
    }
    [Serializable] public sealed class RecoveryCommand
    {
        public RecoveryCommandKind kind;
        public long revision, entryId;
        public string node, argument = "", storedAction = "";
        public int health;
        public bool flag;
        public RecoveryCommand Copy() => (RecoveryCommand)MemberwiseClone();
    }
    // A checkpoint is not a live battle save. The caller supplies trusted identity/loadout on restore.
    [Serializable] public sealed class RecoverySnapshot
    {
        public int schemaVersion = 1;
        public string contractHash;
        public RecoveryStart start;
        public List<RecoveryCommand> commands = new List<RecoveryCommand>();
        public RecoveryState state;
        public long revision, entryId;
        public string node, branch, selectedBuff, approach, storedAction;
        public int health;
        public List<string> offeredBuffs = new List<string>();
    }
}
