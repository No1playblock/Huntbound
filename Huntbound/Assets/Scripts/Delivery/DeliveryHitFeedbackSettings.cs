using System;
using UnityEngine;

[Serializable]
public sealed class DeliveryHitFeedbackSettings
{
    public string styleResource, flashShaderResource, hitClipResource, damageFormat, healthFrameResource, damagePlateResource;
    public float healthWidth, healthHeight, healthLift, damageFontSize, damageLift, damageLifetime,
        damageRise, damageSpread, damageStackSpacing, flashSeconds, slowSeconds, slowScale, hitVolume,
        healthInsetX, healthInsetY, damageMinimumWidth, damageHeight, damagePadding;
    public float healthMinimumHeight, nameMinimumFontSize, nameMinimumHeight, healthLayoutGap;
    public int maximumNumbers, spreadSlots, maximumSoundsPerRender, flashSortingOffset;
    public static DeliveryHitFeedbackSettings Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/HitFeedback");
        if (asset == null) throw new ArgumentException("Missing Delivery/HitFeedback.");
        return Parse(asset.text);
    }
    public static DeliveryHitFeedbackSettings Parse(string json)
    {
        var value = JsonUtility.FromJson<DeliveryHitFeedbackSettings>(json);
        if (value == null) throw new ArgumentException("Invalid hit feedback settings.");
        value.Validate(); return value;
    }
    public void Validate()
    {
        foreach (float value in new[] { healthWidth, healthHeight, healthLift, damageFontSize, damageLift,
            damageLifetime, damageRise, flashSeconds, slowSeconds, healthInsetX, healthInsetY,
            damageMinimumWidth, damageHeight, damagePadding })
            if (!float.IsFinite(value) || value <= 0) throw new ArgumentException("Hit feedback sizes/times must be finite and positive.");
        foreach (float value in new[] { healthMinimumHeight, nameMinimumFontSize, nameMinimumHeight, healthLayoutGap })
            if (!float.IsFinite(value) || value < 0) throw new ArgumentException("Hit feedback screen minimums must be finite and nonnegative.");
        if (!float.IsFinite(damageSpread) || damageSpread < 0 || !float.IsFinite(damageStackSpacing) || damageStackSpacing < 0 ||
            !float.IsFinite(slowScale) || slowScale <= 0 || slowScale > 1 ||
            !float.IsFinite(hitVolume) || hitVolume < 0 || hitVolume > 1 || maximumNumbers <= 0 || spreadSlots <= 0 ||
            maximumSoundsPerRender <= 0 || flashSortingOffset < 0 || string.IsNullOrWhiteSpace(styleResource) ||
            string.IsNullOrWhiteSpace(flashShaderResource) || string.IsNullOrWhiteSpace(damageFormat) ||
            string.IsNullOrWhiteSpace(healthFrameResource) || string.IsNullOrWhiteSpace(damagePlateResource) ||
            healthInsetX * 2 >= healthWidth || healthInsetY * 2 >= healthHeight ||
            damagePadding * 2 >= damageMinimumWidth || damageHeight < damageFontSize)
            throw new ArgumentException("Invalid hit feedback presentation/audio settings.");
        string.Format(System.Globalization.CultureInfo.InvariantCulture, damageFormat, 1);
    }
}

// Presentation advances in real seconds while simulation receives an integrated local scale.
// It never owns or changes Unity's global time scale or fixed timestep.
public sealed class DeliveryHitFeedbackClock
{
    public double Time { get; private set; }
    public double SlowUntil { get; private set; }
    private float slowScale = 1;
    public float Scale => Time < SlowUntil ? slowScale : 1;
    public void Reset() { Time = SlowUntil = 0; slowScale = 1; }
    public void Trigger(float seconds, float scale)
    {
        if (!float.IsFinite(seconds) || seconds < 0 || !float.IsFinite(scale) || scale <= 0 || scale > 1)
            throw new ArgumentException("Invalid local hit slowdown.");
        SlowUntil = Math.Max(SlowUntil, Time + seconds); slowScale = scale;
    }
    public float Advance(float simulationDelta, float realDelta, bool paused)
    {
        if (!float.IsFinite(simulationDelta) || simulationDelta < 0 || !float.IsFinite(realDelta) || realDelta < 0)
            throw new ArgumentException("Invalid feedback delta.");
        if (paused) return 0;
        double overlap = Math.Min(realDelta, Math.Max(0, SlowUntil - Time));
        float factor = realDelta > 0 ? (float)(1 - overlap / realDelta * (1 - slowScale)) : Scale;
        Time += realDelta; return simulationDelta * factor;
    }
}
