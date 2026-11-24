using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class DeliveryView
{
    private sealed class SceneryBreak
    {
        public SpriteRenderer renderer;
        public Sprite intact;
        public Vector2 anchor;
        public SceneryBreakClip clip;
        public double? brokenAt;
    }

    private sealed class SceneryBreakClip
    {
        public Sprite[] frames;
        public float[] endTimes;
    }

    [Serializable]
    private sealed class SceneryBreakCatalog
    {
        public int schema;
        public SceneryBreakEntry[] clips;
    }

    [Serializable]
    private sealed class SceneryBreakEntry
    {
        public string id, intactResource;
        public string[] frames;
        public float[] frameSeconds;
    }

    private readonly Dictionary<DeliveryEnvironmentDefinition, List<SceneryBreak>> breakableRooms = new();
    private readonly Dictionary<string, Dictionary<string, SceneryBreakEntry>> breakCatalogs = new(StringComparer.Ordinal);
    private List<SceneryBreak> activeBreakables;
    private DeliveryRun sceneryCombat;
    private Guid sceneryRunId;
    private double sceneryClock;
    private double sceneryClockAtLastRender;
    private Guid SceneryOwnerRunId => Bakery?.RunId ?? ChapterStage?.RunId ?? Guid.Empty;

    private void RenderBreakableScenery(DeliveryEnvironmentDefinition definition)
    {
        double elapsed = sceneryCombat == null ? 0 : Math.Max(0, sceneryCombat.Time - sceneryClockAtLastRender);
        Guid owner = SceneryOwnerRunId;
        if (owner == Guid.Empty || definition == null || string.IsNullOrEmpty(definition.breakCatalog))
        {
            if (sceneryCombat != null) sceneryCombat.BasicImpact -= BreakSceneryAtImpact;
            sceneryCombat = null;
            activeBreakables = null;
            return;
        }

        if (sceneryRunId != owner)
        {
            foreach (var room in breakableRooms.Values)
                foreach (var prop in room)
                {
                    prop.brokenAt = null;
                    prop.renderer.sprite = prop.intact;
                }
            sceneryRunId = owner;
            sceneryClock = 0;
            elapsed = 0;
        }

        sceneryClock += elapsed;
        if (sceneryCombat != Run)
        {
            if (sceneryCombat != null) sceneryCombat.BasicImpact -= BreakSceneryAtImpact;
            sceneryCombat = Run;
            sceneryCombat.BasicImpact += BreakSceneryAtImpact;
        }
        sceneryClockAtLastRender = sceneryCombat.Time;

        if (!breakableRooms.TryGetValue(definition, out activeBreakables))
        {
            activeBreakables = LoadBreakableScenery(definition, config.walkFootprint);
            breakableRooms.Add(definition, activeBreakables);
        }
        foreach (var prop in activeBreakables)
        {
            if (!prop.brokenAt.HasValue) continue;
            double age = sceneryClock - prop.brokenAt.Value;
            int frame = 0;
            while (frame < prop.clip.endTimes.Length && age >= prop.clip.endTimes[frame]) frame++;
            var sprite = prop.clip.frames[frame];
            if (prop.renderer.sprite != sprite) prop.renderer.sprite = sprite;
        }
    }

    private void BreakSceneryAtImpact(DeliveryRun source)
    {
        if (activeBreakables == null || sceneryRunId != SceneryOwnerRunId || !ReferenceEquals(source, Run)) return;
        double impactTime = sceneryClock + Math.Max(0, source.Time - sceneryClockAtLastRender);
        foreach (var prop in activeBreakables)
        {
            if (prop.brokenAt.HasValue || !prop.renderer.gameObject.activeInHierarchy ||
                !source.InAttackSector(prop.anchor)) continue;
            prop.brokenAt = impactTime;
            prop.renderer.sprite = prop.clip.frames[0];
        }
    }

    private List<SceneryBreak> LoadBreakableScenery(DeliveryEnvironmentDefinition definition, DeliveryWalkFootprint footprint)
    {
        var result = new List<SceneryBreak>();
        var root = environmentRoots[definition];
        var entries = LoadSceneryBreakEntries(definition.breakCatalog);
        var clips = new Dictionary<string, SceneryBreakClip>(StringComparer.Ordinal);
        for (int i = 0; i < definition.placements.Length; i++)
        {
            var placement = definition.placements[i];
            var anchor = new Vector2(placement.position.x, placement.position.z);
            if (string.IsNullOrEmpty(placement.breakKind) || placement.surface != "upright" ||
                footprint?.Contains(anchor) != true ||
                !entries.TryGetValue(placement.breakKind, out var entry) || entry.intactResource != placement.resource)
                continue;
            if (!clips.TryGetValue(entry.id, out var clip))
            {
                clip = LoadSceneryBreakClip(entry);
                clips.Add(entry.id, clip);
            }
            if (clip == null) continue;
            var renderer = root.GetChild(i).GetComponent<SpriteRenderer>();
            result.Add(new SceneryBreak { renderer = renderer, intact = renderer.sprite, anchor = anchor, clip = clip });
        }
        return result;
    }

    private Dictionary<string, SceneryBreakEntry> LoadSceneryBreakEntries(string resource)
    {
        if (breakCatalogs.TryGetValue(resource, out var entries)) return entries;
        entries = new Dictionary<string, SceneryBreakEntry>(StringComparer.Ordinal);
        breakCatalogs.Add(resource, entries);
        var asset = Resources.Load<TextAsset>(resource);
        SceneryBreakCatalog catalog = null;
        try { if (asset != null) catalog = JsonUtility.FromJson<SceneryBreakCatalog>(asset.text); }
        catch (ArgumentException ex) { Debug.LogWarning($"Cannot load scenery break catalog {resource}: {ex.Message}", this); }
        if (catalog?.schema != 1 || catalog.clips == null)
        {
            Debug.LogWarning($"Missing or invalid scenery break catalog {resource}. Intact props remain available.", this);
            return entries;
        }
        foreach (var entry in catalog.clips)
            if (entry != null && !string.IsNullOrEmpty(entry.id)) entries.TryAdd(entry.id, entry);
        return entries;
    }

    private SceneryBreakClip LoadSceneryBreakClip(SceneryBreakEntry entry)
    {
        if (entry.frames == null || entry.frames.Length < 2 || entry.frameSeconds == null ||
            entry.frameSeconds.Length != entry.frames.Length - 1)
            return null;
        var clip = new SceneryBreakClip { frames = new Sprite[entry.frames.Length], endTimes = new float[entry.frameSeconds.Length] };
        float time = 0;
        for (int i = 0; i < clip.frames.Length; i++)
        {
            string frame = entry.frames[i];
            if (string.IsNullOrEmpty(frame) || (clip.frames[i] = Resources.Load<Sprite>(frame)) == null)
            {
                Debug.LogWarning($"Missing scenery break sprite for {entry.id}: {frame}", this);
                return null;
            }
            if (i == clip.endTimes.Length) continue;
            float seconds = entry.frameSeconds[i];
            if (!float.IsFinite(seconds) || seconds <= 0) return null;
            clip.endTimes[i] = time += seconds;
        }
        return clip;
    }

    private void DisposeBreakableScenery()
    {
        if (sceneryCombat != null) sceneryCombat.BasicImpact -= BreakSceneryAtImpact;
        sceneryCombat = null;
        activeBreakables = null;
    }
}
