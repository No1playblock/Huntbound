using System;
using UnityEngine;

// INT-093 presentation only. No movement, attack, reward or camera configuration lives here.
[Serializable]
public sealed class DeliveryHeightFogSettings
{
    public int schema;
    public string depthShader, volumeShader;
    public Vector3 boundsMin, boundsMax;
    public Color color;
    public float density, heightFalloff, noiseScale, noiseStrength;
    public Vector2 drift;
    public int steps, downsample, maskResolution;
    public float maxOpacity, edgeClearance, edgeSoftness, alphaClip;

    public static DeliveryHeightFogSettings Load(string resource)
    {
        if (string.IsNullOrWhiteSpace(resource)) return null;
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing height fog settings: " + resource);
        var settings = JsonUtility.FromJson<DeliveryHeightFogSettings>(asset.text);
        if (settings == null) throw new ArgumentException("Invalid height fog settings: " + resource);
        settings.Validate(resource);
        return settings;
    }

    public void Validate(string resource = "height fog")
    {
        if (schema != 1 || string.IsNullOrWhiteSpace(depthShader) || string.IsNullOrWhiteSpace(volumeShader) ||
            !Finite(boundsMin) || !Finite(boundsMax) || boundsMax.x <= boundsMin.x || boundsMax.y <= boundsMin.y || boundsMax.z <= boundsMin.z ||
            !Unit(color.r) || !Unit(color.g) || !Unit(color.b) || !Unit(color.a) ||
            !Positive(density) || !Positive(heightFalloff) || !Positive(noiseScale) || !Unit(noiseStrength) ||
            !float.IsFinite(drift.x) || !float.IsFinite(drift.y) || steps < 8 || steps > 48 ||
            downsample < 1 || downsample > 4 || maskResolution < 64 || maskResolution > 512 ||
            !Unit(maxOpacity) || !float.IsFinite(edgeClearance) || edgeClearance < 0 || !Positive(edgeSoftness) || !Positive(alphaClip) || alphaClip > 1)
            throw new ArgumentException("Invalid height fog settings: " + resource);
    }

    private static bool Finite(Vector3 value) => float.IsFinite(value.x) && float.IsFinite(value.y) && float.IsFinite(value.z);
    private static bool Unit(float value) => float.IsFinite(value) && value >= 0 && value <= 1;
    private static bool Positive(float value) => float.IsFinite(value) && value > 0;
}
