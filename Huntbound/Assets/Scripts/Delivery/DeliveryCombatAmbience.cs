using System;
using UnityEngine;

// Owned by one active DeliveryView. StartPlayback is explicit so the hub can stop first.
[DisallowMultipleComponent]
public sealed class DeliveryCombatAmbience : MonoBehaviour, IDisposable
{
    public AudioSource MusicSource => music;
    public AudioSource RainSource => rain;
    // Pair scheduling submissions, not proof of actual output-device audibility.
    public int StartCount { get; private set; }
    public double StartedDspTime { get; private set; }
    public DeliveryCombatAudioSettings Settings { get; private set; }
    public DeliveryAudioPreferences Preferences { get; private set; }
    public string LastError => audioError ?? Preferences?.LastError;
    public bool PlaybackRequested => requested;
    public bool PlaybackScheduled => scheduled;
    public bool Initialized => initialized;

    private AudioSource music, rain;
    private AudioClip musicClip, rainClip;
    private GameObject musicObject, rainObject;
    private bool initialized, disposed, requested, scheduled;
    private string audioError, lastWarning;

    public bool Initialize(DeliveryCombatAudioSettings settings, DeliveryAudioPreferences preferences)
    {
        if (disposed) return false;
        try
        {
            if (settings == null || preferences == null) throw new ArgumentException("Combat audio needs settings and preferences.");
            settings.Validate();
            bool sameClips = initialized && music != null && rain != null && musicClip != null && rainClip != null && Settings != null &&
                Settings.musicResource == settings.musicResource && Settings.rainResource == settings.rainResource;
            if (!sameClips) StopPlayback();
            if (Preferences != null) Preferences.Changed -= ApplyVolumes;
            Settings = settings; Preferences = preferences; Preferences.Changed += ApplyVolumes;
            if (!sameClips)
            {
                musicClip = Resources.Load<AudioClip>(settings.musicResource);
                rainClip = Resources.Load<AudioClip>(settings.rainResource);
                if (musicClip == null || rainClip == null) throw new InvalidOperationException("Configured combat music/rain AudioClip is missing.");
                RequestData(musicClip); RequestData(rainClip);
                music = OwnSource(ref musicObject, "Combat music loop");
                rain = OwnSource(ref rainObject, "Combat rain loop");
                music.clip = musicClip; rain.clip = rainClip;
            }
            initialized = true; audioError = null; ApplyVolumes();
            return true;
        }
        catch (Exception error)
        {
            FailAudio(error); return false;
        }
    }

    private AudioSource OwnSource(ref GameObject child, string sourceName)
    {
        if (child == null)
        {
            child = new GameObject(sourceName); child.transform.SetParent(transform, false);
        }
        var source = child.GetComponent<AudioSource>();
        if (source == null) source = child.AddComponent<AudioSource>();
        source.playOnAwake = false; source.loop = true; source.spatialBlend = 0;
        source.dopplerLevel = 0; source.pitch = 1;
        return source;
    }

    private static void RequestData(AudioClip clip)
    {
        if (clip.loadState == AudioDataLoadState.Failed)
            throw new InvalidOperationException("Combat audio data failed to load: " + clip.name);
        if (clip.loadState == AudioDataLoadState.Unloaded && !clip.LoadAudioData())
            throw new InvalidOperationException("Combat audio data load request failed: " + clip.name);
    }

    public bool StartPlayback()
    {
        if (disposed || !initialized) return false;
        requested = true;
        return TrySchedule();
    }

    private void Update()
    {
        if (requested && !scheduled && !disposed) TrySchedule();
    }

    private bool TrySchedule()
    {
        if (scheduled) return true;
        try
        {
            if (music == null || rain == null || musicClip == null || rainClip == null)
                throw new InvalidOperationException("Combat audio sources or clips are unavailable.");
            if (musicClip.loadState == AudioDataLoadState.Failed || rainClip.loadState == AudioDataLoadState.Failed)
                throw new InvalidOperationException("Combat audio data failed while waiting to start.");
            if (musicClip.loadState != AudioDataLoadState.Loaded || rainClip.loadState != AudioDataLoadState.Loaded) return true;
            ApplyVolumes();
            double start = AudioSettings.dspTime + Settings.scheduleLead;
            music.PlayScheduled(start); rain.PlayScheduled(start);
            StartedDspTime = start; StartCount++; scheduled = true; audioError = null;
            return true;
        }
        catch (Exception error)
        {
            FailAudio(error); return false;
        }
    }

    public bool SetBackgroundVolume(float volume) => Preferences != null && Preferences.SetBackgroundVolume(volume);

    private void ApplyVolumes()
    {
        if (Preferences == null || disposed) return;
        if (music != null) music.volume = Preferences.MusicVolume;
        if (rain != null) rain.volume = Preferences.RainVolume;
    }

    public void StopPlayback()
    {
        requested = false; scheduled = false;
        if (music != null) music.Stop();
        if (rain != null) rain.Stop();
    }

    public void Stop() => StopPlayback();

    private void FailAudio(Exception error)
    {
        StopPlayback(); initialized = false;
        audioError = "Combat ambience unavailable: " + error.GetType().Name + ": " + error.Message;
        if (lastWarning != audioError)
        {
            lastWarning = audioError;
            Debug.LogWarning(audioError + " Gameplay continues without these loops.", this);
        }
    }

    public void Dispose()
    {
        if (disposed) return;
        StopPlayback(); disposed = true; initialized = false;
        if (Preferences != null) Preferences.Changed -= ApplyVolumes;
        if (musicObject != null) { musicObject.SetActive(false); Destroy(musicObject); }
        if (rainObject != null) { rainObject.SetActive(false); Destroy(rainObject); }
        musicObject = rainObject = null; music = rain = null;
        // Imported AudioClips are shared assets. Do not Destroy/Unload them here.
        musicClip = rainClip = null;
    }

    private void OnDisable() => Dispose();
    private void OnDestroy() => Dispose();
}
