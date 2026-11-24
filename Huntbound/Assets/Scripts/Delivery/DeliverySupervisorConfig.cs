using System;
using UnityEngine;

[Serializable]
public sealed class DeliverySupervisorConfig
{
    public string sprite, displayName, note;
    public string pulseWarning, dashWarning, recoveryText;
    public float scale, rest;
    public float signalLift;
    public Vector2 shadowSize;
    public string[] pattern;
    public DeliveryAttackDefinition[] attacks;
    public DeliveryWarningPose[] warningPoses;
    public static DeliverySupervisorConfig Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/WarehouseSupervisor");
        if (asset == null) throw new ArgumentException("Missing Delivery/WarehouseSupervisor.");
        var data = JsonUtility.FromJson<DeliverySupervisorConfig>(asset.text);
        data?.ApplyTo(DeliveryConfig.Load());
        return data ?? throw new ArgumentException("Invalid warehouse supervisor definition.");
    }
    public DeliveryConfig ApplyTo(DeliveryConfig source)
    {
        if (string.IsNullOrWhiteSpace(sprite) || string.IsNullOrWhiteSpace(displayName) || string.IsNullOrWhiteSpace(note) ||
            !float.IsFinite(scale) || scale <= 0 || !float.IsFinite(rest) || rest <= 0 ||
            !float.IsFinite(signalLift) || signalLift <= 0 || !float.IsFinite(shadowSize.x) || shadowSize.x <= 0 || !float.IsFinite(shadowSize.y) || shadowSize.y <= 0 ||
            string.IsNullOrWhiteSpace(pulseWarning) || string.IsNullOrWhiteSpace(dashWarning) || string.IsNullOrWhiteSpace(recoveryText) ||
            attacks == null || attacks.Length == 0 || pattern == null || pattern.Length == 0)
            throw new ArgumentException("Invalid warehouse supervisor presentation or pattern.");
        var config = DeliveryConfig.Parse(JsonUtility.ToJson(source));
        var merged = new DeliveryAttackDefinition[config.attacks.Length + attacks.Length];
        Array.Copy(config.attacks, merged, config.attacks.Length);
        for (int i = 0; i < attacks.Length; i++) merged[config.attacks.Length + i] = attacks[i]?.Snapshot();
        config.attacks = merged; config.enemyPattern = (string[])pattern.Clone();
        config.enemySprite = sprite; config.enemyScale = scale; config.patrolName = displayName; config.enemyRest = rest;
        config.enemyShadowSize = shadowSize; config.signalLift = signalLift;
        if (warningPoses != null)
        {
            var poseIds = new System.Collections.Generic.HashSet<string>();
            foreach (var pose in warningPoses)
                if (pose == null || string.IsNullOrWhiteSpace(pose.attackId) || string.IsNullOrWhiteSpace(pose.sprite) ||
                    !float.IsFinite(pose.signalLift) || pose.signalLift <= 0 || !poseIds.Add(pose.attackId) ||
                    !Array.Exists(attacks, attack => attack != null && attack.id == pose.attackId))
                    throw new ArgumentException("Invalid warehouse supervisor warning pose reference.");
            config.warningPoses = Array.ConvertAll(warningPoses, pose => new DeliveryWarningPose
            { attackId = pose.attackId, sprite = pose.sprite, signalLift = pose.signalLift });
        }
        config.normalWarning = pulseWarning; config.markedWarning = dashWarning; config.recoveryText = recoveryText;
        config.ValidateAttackData();
        return config;
    }
}
