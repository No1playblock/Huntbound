using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

// Product data is independent of the TEST-only DeliverySealChallengeDefinition boundary.
[Serializable]
public sealed class DeliverySealProductDefinition
{
    public int schemaVersion;
    public string id, activityId, prerequisiteStage;
    public double preparationSeconds;
    public DeliverySealChallengeRound[] rounds;

    public DeliverySealProductDefinition Snapshot()
    {
        var copy = JsonUtility.FromJson<DeliverySealProductDefinition>(JsonUtility.ToJson(this));
        if (copy == null || copy.schemaVersion != 1 || copy.id != "REM_SEAL_PRODUCT_T1_V1" ||
            copy.activityId != "C_T1" || copy.prerequisiteStage != "MAIN_1_4" ||
            double.IsNaN(copy.preparationSeconds) || double.IsInfinity(copy.preparationSeconds) || copy.preparationSeconds < 0 ||
            copy.rounds == null || copy.rounds.Length != 2)
            throw new ArgumentException("Invalid C_T1 product definition identity, preparation or round count.");
        for (int i = 0; i < copy.rounds.Length; i++)
        {
            var round = copy.rounds[i];
            if (round == null || string.IsNullOrWhiteSpace(round.id) || round.combat == null ||
                i > 0 && round.id == copy.rounds[0].id)
                throw new ArgumentException("C product rounds require distinct IDs and combat data.");
            round.combat = DeliveryConfig.Parse(JsonUtility.ToJson(round.combat));
            if (i > 0 && (round.combat.health != copy.rounds[0].combat.health || round.combat.arena != copy.rounds[0].combat.arena))
                throw new ArgumentException("C product rounds must share maximum HP and arena bounds.");
        }
        return copy;
    }

    public string ComputeHash()
    {
        var snapshot = Snapshot();
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(JsonUtility.ToJson(snapshot))))
            .Replace("-", string.Empty).ToLowerInvariant();
    }
}
