using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryAttackAudio96Settings
{
    public int schemaVersion, voiceBudget;
    public DeliveryAttackAudio96Cue[] cues;

    public void Validate()
    {
        if (schemaVersion != 1 || voiceBudget < 1 || voiceBudget > 16 || cues == null || cues.Length != 6)
            throw new ArgumentException("Invalid INT096 attack SFX schema/budget/cues.");
        var ids = new HashSet<string>();
        var mappings = new HashSet<string>();
        foreach (var cue in cues)
        {
            if (cue == null || string.IsNullOrWhiteSpace(cue.id) || !ids.Add(cue.id) ||
                string.IsNullOrWhiteSpace(cue.resource) || !float.IsFinite(cue.volume) || cue.volume < 0 || cue.volume > 1)
                throw new ArgumentException("Invalid INT096 SFX cue identity/resource/volume.");
            if (cue.trigger == "basic")
            {
                if (cue.comboStep < 1 || cue.comboStep > 2 || !mappings.Add("basic:" + cue.comboStep))
                    throw new ArgumentException("Invalid/duplicate INT096 basic swing mapping.");
            }
            else
            {
                if (cue.trigger != "projectile" && cue.trigger != "pulse" && cue.trigger != "motor" ||
                    cue.attackIds == null || cue.attackIds.Length == 0)
                    throw new ArgumentException("Invalid INT096 attack SFX trigger/mapping.");
                foreach (string id in cue.attackIds)
                    if (string.IsNullOrWhiteSpace(id) || !mappings.Add(cue.trigger + ":" + id))
                        throw new ArgumentException("Invalid/duplicate INT096 attack SFX mapping.");
            }
        }
    }
}

[Serializable]
public sealed class DeliveryAttackAudio96Cue
{
    public string id, trigger, resource;
    public int comboStep;
    public string[] attackIds;
    public float volume;
}

// Explicit presentation API: the owner supplies actual model notifications and lifecycle.
// Does not subscribe to Run or require new Run members; no Render/pose polling or history replay.
public sealed class DeliveryAttackAudio96 : IDisposable
{
    public const string SettingsResource = "Delivery/Audio/INT096/AttackCues";
    sealed class Cue
    {
        public string Id, Trigger;
        public int Step;
        public string[] AttackIds;
        public float Volume;
        public AudioClip Clip;
    }
    readonly List<Cue> cues = new();
    readonly HashSet<(int generation, string channel, long id)> consumed = new();
    readonly List<double> voiceEnds = new();
    readonly HashSet<string> warnings = new();
    GameObject sourceObject;
    AudioSource source;
    DeliveryRun run;
    int generation, voiceBudget;
    bool paused, disposed;
    double pauseDsp;

    public AudioSource Source => source;
    public DeliveryRun BoundRun => run;
    public int Generation => generation;
    public bool IsPaused => paused;
    public int VoiceBudget => voiceBudget;
    public int ActiveVoiceCount => voiceEnds.Count;
    public int Submissions { get; private set; }
    public int BudgetDrops { get; private set; }
    public int MissingCueDrops { get; private set; }
    public string LastError { get; private set; }
    // Submission telemetry only; not proof of device audibility.
    public event Action<string, int, long, double, double> Submitted;

    public DeliveryAttackAudio96(Transform host, DeliveryAttackAudio96Settings settings = null)
    {
        try
        {
            if (host == null) throw new ArgumentException("Missing INT096 SFX host.");
            if (settings == null)
            {
                var text = Resources.Load<TextAsset>(SettingsResource);
                if (text == null) throw new ArgumentException("Missing " + SettingsResource + ".");
                settings = JsonUtility.FromJson<DeliveryAttackAudio96Settings>(text.text);
            }
            if (settings == null) throw new ArgumentException("Empty INT096 SFX settings.");
            settings.Validate(); voiceBudget = settings.voiceBudget;
            foreach (var value in settings.cues)
            {
                // Copy the configuration so external edits cannot alter an in-flight service.
                var cue = new Cue { Id = value.id, Trigger = value.trigger, Step = value.comboStep,
                    AttackIds = value.attackIds == null ? Array.Empty<string>() : (string[])value.attackIds.Clone(),
                    Volume = value.volume };
                try { cue.Clip = Resources.Load<AudioClip>(value.resource); }
                catch (Exception e) { Warn("clip:" + cue.Id, "Cannot load " + value.resource + ": " + e.Message); }
                if (cue.Clip == null) Warn("clip:" + cue.Id, "Missing INT096 SFX clip: " + value.resource);
                cues.Add(cue);
            }
            sourceObject = new GameObject("Delivery INT096 Attack SFX");
            sourceObject.transform.SetParent(host, false);
            source = sourceObject.AddComponent<AudioSource>();
            source.playOnAwake = false; source.loop = false; source.spatialBlend = 0;
            source.dopplerLevel = 0; source.pitch = 1; source.volume = 1;
            source.mute = false; source.ignoreListenerPause = false;
        }
        catch (Exception e)
        {
            Warn("initialize", "INT096 SFX disabled: " + e.Message);
            if (sourceObject != null) UnityEngine.Object.Destroy(sourceObject);
            sourceObject = null; source = null; cues.Clear();
        }
    }

    public void ResetForRun(DeliveryRun value)
    {
        if (disposed) return;
        if (value != null && ReferenceEquals(run, value) && generation == value.Generation) return;
        Clear(); run = value; generation = value == null ? 0 : value.Generation;
        // A paused owner remains paused across a model replacement.
    }

    public void OnBasic(DeliveryRun sender, int basicAttackId)
    {
        if (!Ready(sender, true) || basicAttackId <= 0 || sender.Step < 1 || sender.Step > 2) return;
        Submit("basic", null, sender.Step, basicAttackId, sender.Time);
    }

    public void OnProjectileLaunch(DeliveryRun sender, DeliveryAttackLaunch launch)
    {
        if (!Ready(sender) || launch == null || launch.IsResend || launch.SourceKind != "projectile" ||
            launch.Generation != generation || launch.Id <= 0 || launch.SourceInstanceId <= 0) return;
        // Called synchronously after Projectiles.Add; never guess from a later owner pose/attack.
        foreach (var shot in sender.Projectiles)
            if (shot.Id == launch.SourceInstanceId && shot.Generation == generation && shot.OwnerId == launch.SourceOwnerId)
            { Submit("projectile", shot.Attack.Definition.id, 0, launch.Id, launch.At); return; }
    }

    public void OnEnemyActive(DeliveryEnemyActive active)
    {
        if (!Ready(active.Run) || active.Generation != generation || active.AttackInstanceId <= 0 ||
            active.OwnerId <= 0 || string.IsNullOrWhiteSpace(active.AttackDefinitionId)) return;
        string trigger;
        if (active.Kind == DeliveryEnemyActiveKind.Pulse) trigger = "pulse";
        else if (active.Kind == DeliveryEnemyActiveKind.Dash || active.Kind == DeliveryEnemyActiveKind.Lateral) trigger = "motor";
        else return;
        Submit(trigger, active.AttackDefinitionId, 0, active.AttackInstanceId, active.At);
    }

    public void SetPaused(bool value)
    {
        if (disposed || paused == value) return;
        paused = value;
        if (value) { pauseDsp = AudioSettings.dspTime; if (source != null) source.Pause(); }
        else
        {
            double elapsed = Math.Max(0, AudioSettings.dspTime - pauseDsp);
            for (int i = 0; i < voiceEnds.Count; i++) voiceEnds[i] += elapsed;
            if (source != null) source.UnPause();
        }
    }

    // Owner calls immediately on terminal notification. No further events accepted.
    public void OnTerminal(DeliveryState state)
    {
        if (disposed) return;
        run = null;
        // BasicImpact -> killing damage -> Finished are synchronous. Do not cut the
        // winning whoosh before the audio thread can consume its <=310ms tail.
        if (state != DeliveryState.Won) Clear();
    }

    // Maintenance only; never detects/plays cues from model poses or histories.
    public void Tick()
    {
        if (disposed) return;
        EnsureGeneration();
        if (!paused) ExpireVoices();
    }

    bool Ready(DeliveryRun sender, bool navigationBasic = false)
    {
        if (disposed || source == null || sender == null || !ReferenceEquals(sender, run)) return false;
        EnsureGeneration();
        return !paused && sender.State == DeliveryState.Battle && (navigationBasic || !sender.NavigationOnly);
    }
    void EnsureGeneration()
    { if (run != null && run.Generation != generation) { Clear(); generation = run.Generation; } }
    void ExpireVoices() => voiceEnds.RemoveAll(end => end <= AudioSettings.dspTime);

    void Submit(string trigger, string definition, int step, long id, double modelAt)
    {
        if (double.IsNaN(modelAt) || double.IsInfinity(modelAt) || !consumed.Add((generation, trigger, id))) return;
        Cue selected = null;
        foreach (var cue in cues)
            if (cue.Trigger == trigger && (trigger == "basic" ? cue.Step == step : Array.IndexOf(cue.AttackIds, definition) >= 0))
            { selected = cue; break; }
        if (selected == null || selected.Volume <= 0) return;
        var clip = selected.Clip;
        if (clip == null || clip.loadState != AudioDataLoadState.Loaded || clip.frequency <= 0 || clip.samples <= 0)
        { MissingCueDrops++; Warn("unavailable:" + selected.Id, "INT096 SFX unavailable: " + selected.Id); return; }
        ExpireVoices();
        if (voiceEnds.Count >= voiceBudget) { BudgetDrops++; return; }
        double now = AudioSettings.dspTime;
        try { source.PlayOneShot(clip, selected.Volume); }
        catch (Exception e) { Warn("submit:" + selected.Id, "INT096 SFX failed: " + selected.Id + ": " + e.Message); return; }
        voiceEnds.Add(now + (double)clip.samples / clip.frequency); Submissions++;
        // Missing/over-budget cues are consumed, never deferred to a later Render.
        try { Submitted?.Invoke(selected.Id, generation, id, modelAt, now); }
        catch (Exception e) { Warn("observer", "INT096 SFX observer failed: " + e.Message); }
    }
    void Warn(string key, string message)
    { LastError = message; if (warnings.Add(key)) Debug.LogWarning(message); }
    void Clear()
    { if (source != null) source.Stop(); voiceEnds.Clear(); consumed.Clear(); }
    public void Dispose()
    {
        if (disposed) return;
        Clear(); run = null; disposed = true;
        if (sourceObject != null) UnityEngine.Object.Destroy(sourceObject);
        sourceObject = null; source = null; cues.Clear();
        // Resources.Load clips are imported assets and must not be destroyed here.
    }
}
