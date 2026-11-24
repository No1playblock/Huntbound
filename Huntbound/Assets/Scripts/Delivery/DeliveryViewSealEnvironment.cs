using System;
using UnityEngine;

[Serializable]
public sealed class DeliverySealEnvironmentSettings
{
    public int schemaVersion;
    public string sourceLayout;
    public DeliveryEnvironmentDefinition layout;
    internal void Validate(string resource)
    {
        if (schemaVersion != 1 || string.IsNullOrWhiteSpace(sourceLayout) || layout == null || !layout.standalone || layout.keepBaseFloor ||
            string.IsNullOrWhiteSpace(layout.rootName))
            throw new ArgumentException("Invalid C-specific environment/spawn configuration: " + resource);
        layout.Validate(resource);
    }
    internal void ValidateStart(DeliveryConfig config)
    {
        if (!Inside(config.playerSpawn) || !Inside(config.enemySpawn) || !float.IsFinite(config.initialForward.x) ||
            !float.IsFinite(config.initialForward.y) || config.initialForward.sqrMagnitude <= 0)
            throw new ArgumentException("C round spawn/facing must fit its environment.");
    }
    private bool Inside(Vector2 point) => layout != null && float.IsFinite(point.x) && float.IsFinite(point.y) &&
        Math.Abs(point.x) < layout.arena.x && Math.Abs(point.y) < layout.arena.y;
}

// Only C uses this registration; the shared renderer/catalog and original warehouse stay unchanged.
public sealed partial class DeliveryView
{
    private DeliverySealEnvironmentSettings sealEnvironment;
    public string SealEnvironmentName => sealEnvironment?.layout.rootName;
    public int SealEnvironmentActiveRoots
    {
        get { int count = 0; foreach (var root in environmentRoots.Values) if (root.gameObject.activeInHierarchy) count++; return count; }
    }
    public bool SealBaseFloorVisible => environmentBaseFloor != null && environmentBaseFloor.enabled;
    private DeliverySealChallengeDefinition ConfigureSealEnvironmentDefinition(DeliverySealChallengeDefinition source, string resource)
    {
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing C environment: " + resource);
        sealEnvironment = JsonUtility.FromJson<DeliverySealEnvironmentSettings>(asset.text);
        if (sealEnvironment == null) throw new ArgumentException("Invalid C environment: " + resource);
        sealEnvironment.Validate(resource);
        var definition = source.Snapshot();
        foreach (var round in definition.rounds)
        {
            round.combat.arena = sealEnvironment.layout.arena;
            sealEnvironment.ValidateStart(round.combat);
        }
        return definition;
    }
    private void RegisterSealEnvironment()
    {
        if (sealEnvironment == null || environmentRoots.Count != 0) throw new InvalidOperationException("Register C environment before the first world render.");
        environmentDefinitions.Clear(); environmentSprites.Clear();
        environmentDefinitions.Add(sealEnvironment.layout);
        foreach (var placement in sealEnvironment.layout.placements)
            if (!environmentSprites.ContainsKey(placement.resource)) environmentSprites.Add(placement.resource, LoadSprite(placement.resource));
    }
}
