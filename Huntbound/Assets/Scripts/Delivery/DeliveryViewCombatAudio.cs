using System;
using UnityEngine;
using UnityEngine.UIElements;

// Presentation-only session audio; no attack, global listener or progression volume is changed.
public sealed partial class DeliveryView
{
    private DeliveryCombatAmbience combatAmbience;
    private DeliveryCombatAudioSettings combatAudioSettings;
    private IDisposable hubAudioSuspension;
    private Slider combatBackgroundSlider;
    private Label combatBackgroundValue, combatAudioStatus;
    private string combatAudioLoadError;

    public DeliveryCombatAmbience CombatAmbience => combatAmbience;

    private void InitializeCombatAudio(UIDocument owner)
    {
        var hub = owner.GetComponent<HuntHubMusic>();
        if (hub != null) hubAudioSuspension = hub.AcquireCombatSuspension(this);
        try
        {
            combatAudioSettings = DeliveryCombatAudioSettings.Load();
            var preferences = DeliveryAudioPreferences.Open(combatAudioSettings);
            var node = new GameObject("Combat ambience"); node.transform.SetParent(transform, false);
            combatAmbience = node.AddComponent<DeliveryCombatAmbience>();
            if (combatAmbience.Initialize(combatAudioSettings, preferences)) combatAmbience.StartPlayback();
        }
        catch (Exception error)
        {
            combatAudioLoadError = error.Message;
            Debug.LogWarning("Combat ambience unavailable; gameplay continues: " + error.Message, this);
        }
    }

    private void BindCombatAudioControls()
    {
        var style = Resources.Load<StyleSheet>("Delivery/Audio/CombatAudioControls");
        if (style != null) root.styleSheets.Add(style);
        combatBackgroundSlider = combatPauseCanvas.Q<Slider>("combatBackgroundVolume");
        combatBackgroundValue = combatPauseCanvas.Q<Label>("combatBackgroundVolumeValue");
        combatAudioStatus = combatPauseCanvas.Q<Label>("combatAudioStatus");
        if (combatBackgroundSlider == null) return;
        if (combatAudioSettings != null)
        {
            combatBackgroundSlider.label = combatBackgroundSlider.tooltip = combatAudioSettings.backgroundLabel;
        }
        combatBackgroundSlider.RegisterValueChangedCallback(change =>
        { combatAmbience?.SetBackgroundVolume(change.newValue / 100f); RefreshCombatAudioControls(); });
        RefreshCombatAudioControls();
    }

    private void RefreshCombatAudioControls()
    {
        var preferences = combatAmbience?.Preferences;
        bool ready = preferences != null && combatAudioSettings != null;
        combatBackgroundSlider?.SetEnabled(ready);
        if (!ready) return;
        combatBackgroundSlider.SetValueWithoutNotify(preferences.BackgroundVolume * 100f);
        combatBackgroundValue.text = FormatCombatVolume(preferences.BackgroundVolume);
        combatAudioStatus.text = !combatAmbience.Initialized || combatAudioLoadError != null ? combatAudioSettings.unavailableLabel :
            preferences.LastError != null ? combatAudioSettings.saveFailureLabel : "";
    }

    private string FormatCombatVolume(float value) => value == 0 ? combatAudioSettings.mutedLabel :
        string.Format(combatAudioSettings.volumeFormat, value * 100f);

    private void DisposeCombatAudio()
    {
        if (combatAmbience != null) combatAmbience.Dispose();
        hubAudioSuspension?.Dispose(); hubAudioSuspension = null;
    }
}
