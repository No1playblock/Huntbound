using System;
using System.IO;
using UnityEngine;

// Device-local presentation preference. Gameplay profile/ledger stores remain separate.
public sealed class DeliveryAudioPreferences
{
    [Serializable]
    public sealed class Snapshot
    {
        public int schema;
        public bool hasBackgroundVolume;
        public float backgroundVolume;
    }

    [Serializable] private sealed class Header { public int schema; }
    [Serializable] private sealed class LegacySnapshot
    {
        public int schema;
        public bool hasMusicVolume, hasRainVolume;
        public float musicVolume, rainVolume;
    }

    public float BackgroundVolume { get; private set; }
    public float MusicVolume => baseMusic * BackgroundVolume;
    public float RainVolume => baseRain * BackgroundVolume;
    public bool UsedLegacyDefaults { get; private set; }
    public string LastError { get; private set; }
    public bool LastSaveSucceeded { get; private set; }
    public bool HasPersistentValues { get; private set; }
    public event Action Changed;

    private static IDeliveryProgressStore testStore;
    private readonly IDeliveryProgressStore store;
    private readonly float defaultBackground, baseMusic, baseRain;

    public static DeliveryAudioPreferences Open(DeliveryCombatAudioSettings settings)
    {
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        settings.Validate();
        if (testStore != null) return new DeliveryAudioPreferences(settings, testStore);
        string root = Path.GetFullPath(Application.persistentDataPath);
        string relative = settings.preferencesRelativePath.Replace('\\', '/').Replace('/', Path.DirectorySeparatorChar);
        string path = Path.GetFullPath(Path.Combine(root, relative));
        string prefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Combat audio preference path must stay inside persistentDataPath.");
        return new DeliveryAudioPreferences(settings, new DeliveryProgressStore(path));
    }

    public static void OverrideForTests(IDeliveryProgressStore memoryStore)
    {
        RequireIsolatedEditor();
        testStore = memoryStore ?? throw new ArgumentNullException(nameof(memoryStore));
    }

    public static void ClearOverrideForTests()
    {
        RequireIsolatedEditor(); testStore = null;
    }

    private static void RequireIsolatedEditor()
    {
        if (!Application.isEditor || !Application.dataPath.Replace('\\', '/').Contains("/evidence/"))
            throw new InvalidOperationException("Audio preference test stores require an isolated evidence Editor project.");
    }

    public DeliveryAudioPreferences(DeliveryCombatAudioSettings settings, IDeliveryProgressStore isolatedStore)
    {
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        settings.Validate();
        store = isolatedStore ?? throw new ArgumentNullException(nameof(isolatedStore));
        BackgroundVolume = defaultBackground = settings.defaultBackgroundVolume;
        baseMusic = settings.baseMusicGain; baseRain = settings.baseRainGain;
        ReadInitial();
    }

    private void ReadInitial()
    {
        try
        {
            var saved = Parse(store.Read(), out bool legacy);
            UsedLegacyDefaults = legacy;
            if (saved == null)
            {
                if (legacy) BackgroundVolume = defaultBackground;
                return;
            }
            BackgroundVolume = saved.backgroundVolume;
            HasPersistentValues = true;
        }
        catch (Exception error)
        {
            // Read failure/unknown format is never absence and never triggers a reset write.
            LastError = "Audio preference read failed: " + error.Message;
        }
    }

    public bool SetBackgroundVolume(float value)
    {
        if (!float.IsFinite(value))
        {
            LastSaveSucceeded = false; LastError = "Audio volume must be finite."; return false;
        }
        BackgroundVolume = Mathf.Clamp01(value);
        bool saved = Persist();
        Changed?.Invoke();
        return saved;
    }

    private bool Persist()
    {
        LastSaveSucceeded = false;
        string replacement = null;
        try
        {
            string raw = store.Read();
            var saved = Parse(raw, out bool legacy);
            var next = new Snapshot { schema = 2, hasBackgroundVolume = true, backgroundVolume = BackgroundVolume };
            replacement = JsonUtility.ToJson(next);
            // A valid legacy record is converted only by an explicit user volume change.
            if (saved == null || legacy || saved.backgroundVolume != next.backgroundVolume)
                store.CompareExchange(raw, replacement);
            MarkSaved();
            return true;
        }
        catch (Exception error)
        {
            // A post-commit exception may be accepted only after exact durable readback.
            try
            {
                if (replacement != null && string.Equals(store.Read(), replacement, StringComparison.Ordinal))
                { MarkSaved(); return true; }
            }
            catch (Exception) { /* Retain the original error and selected in-session value. */ }
            LastError = "Audio preference save failed: " + error.Message;
            return false;
        }
    }

    private void MarkSaved()
    {
        HasPersistentValues = true; UsedLegacyDefaults = false;
        LastSaveSucceeded = true; LastError = null;
    }

    private static Snapshot Parse(string raw, out bool legacy)
    {
        legacy = false;
        if (raw == null) return null;
        var header = JsonUtility.FromJson<Header>(raw);
        if (header != null && header.schema == 2)
        {
            var saved = JsonUtility.FromJson<Snapshot>(raw);
            if (saved != null && saved.hasBackgroundVolume && HasTopLevelField(raw, "backgroundVolume") && Unit(saved.backgroundVolume))
                return saved;
        }
        else if (header != null && header.schema == 1)
        {
            var saved = JsonUtility.FromJson<LegacySnapshot>(raw);
            if (saved != null && saved.hasMusicVolume && saved.hasRainVolume &&
                HasTopLevelField(raw, "musicVolume") && HasTopLevelField(raw, "rainVolume") && Unit(saved.musicVolume) && Unit(saved.rainVolume))
            {
                // The two old independent levels do not map uniquely to the new fixed mix.
                // A valid schema1 record therefore uses the authored new default (currently 1),
                // with no automatic write and no inference from an old zero/mute.
                legacy = true; return null;
            }
        }
        throw new IOException("Invalid or unsupported audio preferences; existing data was preserved.");
    }

    private static bool HasTopLevelField(string json, string field)
    {
        // Presence is checked separately so omitted JSON floats cannot be mistaken for valid zero.
        int depth = 0;
        for (int i = 0; i < json.Length; i++)
        {
            char token = json[i];
            if (token == '"')
            {
                int start = ++i;
                for (; i < json.Length; i++)
                {
                    if (json[i] == '\\') { i++; continue; }
                    if (json[i] == '"') break;
                }
                int length = i - start, next = i + 1;
                while (next < json.Length && char.IsWhiteSpace(json[next])) next++;
                if (depth == 1 && next < json.Length && json[next] == ':' && length == field.Length &&
                    string.CompareOrdinal(json, start, field, 0, field.Length) == 0) return true;
            }
            else if (token == '{' || token == '[') depth++;
            else if (token == '}' || token == ']') depth--;
        }
        return false;
    }

    private static bool Unit(float value) => float.IsFinite(value) && value >= 0 && value <= 1;
}
