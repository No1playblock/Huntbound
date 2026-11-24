using System;
using System.IO;
using UnityEngine;

[Serializable]
public sealed class DeliveryCombatAudioSettings
{
    public int schema;
    public string musicResource, rainResource, preferencesRelativePath;
    public float baseMusicGain, baseRainGain, defaultBackgroundVolume, scheduleLead;
    public string backgroundLabel, volumeFormat, mutedLabel, saveFailureLabel, unavailableLabel;

    public static DeliveryCombatAudioSettings Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/Audio/CombatLoops");
        if (asset == null) throw new ArgumentException("Missing Delivery/Audio/CombatLoops.");
        var settings = JsonUtility.FromJson<DeliveryCombatAudioSettings>(asset.text);
        if (settings == null) throw new ArgumentException("Invalid Delivery/Audio/CombatLoops.");
        settings.Validate(); return settings;
    }

    public void Validate()
    {
        if (schema != 2 || string.IsNullOrWhiteSpace(musicResource) || string.IsNullOrWhiteSpace(rainResource) ||
            musicResource == rainResource || !Unit(baseMusicGain) || !Unit(baseRainGain) || !Unit(defaultBackgroundVolume) ||
            !float.IsFinite(scheduleLead) || scheduleLead < 0 || scheduleLead > 2 ||
            string.IsNullOrWhiteSpace(preferencesRelativePath) || Path.IsPathRooted(preferencesRelativePath) ||
            preferencesRelativePath.IndexOf(':') >= 0 ||
            string.IsNullOrWhiteSpace(backgroundLabel) ||
            string.IsNullOrWhiteSpace(volumeFormat) || string.IsNullOrWhiteSpace(mutedLabel) ||
            string.IsNullOrWhiteSpace(saveFailureLabel) || string.IsNullOrWhiteSpace(unavailableLabel))
            throw new ArgumentException("Invalid combat audio settings.");
        foreach (var part in preferencesRelativePath.Replace('\\', '/').Split('/'))
            if (string.IsNullOrWhiteSpace(part) || part == "." || part == "..")
                throw new ArgumentException("Combat audio preferences require a contained relative path.");
        try { string.Format(volumeFormat, 0f); }
        catch (FormatException error) { throw new ArgumentException("Invalid combat audio volume display format.", error); }
    }

    private static bool Unit(float value) => float.IsFinite(value) && value >= 0 && value <= 1;
}
