using System;
using System.Collections.Generic;
using UnityEngine;

// Root supplies existing scene transforms and actual callback snapshots. This class owns no model subscriptions.
public sealed class DeliveryCombatVfx96 : IDisposable
{
    private sealed class Instance
    {
        public SpriteRenderer renderer;
        public DeliveryCombatVfx96Clip clip;
        public double at;
    }

    private readonly Transform parent;
    private readonly Camera camera;
    private readonly DeliveryCombatVfx96Settings settings;
    private readonly Dictionary<string, Sprite> sprites = new(StringComparer.Ordinal);
    private readonly HashSet<string> missing = new(StringComparer.Ordinal);
    private readonly HashSet<string> seen = new(StringComparer.Ordinal);
    private readonly List<Instance> instances = new();
    private DeliveryRun source;
    private int generation = -1;
    private double lastClock;
    private bool wonClockActive;
    private double wonClock;
    private int wonFrame = -1;
    private bool disposed;

    public int ActiveCount => instances.Count;
    public int TrackedEventCount => seen.Count;
    public IEnumerable<string> MissingResources => missing;
    public DeliveryCombatVfx96Settings Catalog => settings;

    public DeliveryCombatVfx96(Transform worldParent, Camera viewCamera, DeliveryCombatVfx96Settings catalog)
    {
        parent = worldParent != null ? worldParent : throw new ArgumentNullException(nameof(worldParent));
        camera = viewCamera != null ? viewCamera : throw new ArgumentNullException(nameof(viewCamera));
        settings = catalog ?? new DeliveryCombatVfx96Settings();
        settings.Validate();
    }

    // Unknown mappings leave the entire renderer untouched, allowing root's established fallback.
    public bool TryApplyIncoming(SpriteRenderer renderer, string attackDefinitionId, Vector3 worldVelocity)
    {
        if (disposed || renderer == null || camera == null) return false;
        foreach (var map in settings.projectiles)
            if (!string.IsNullOrEmpty(map.incomingAttackId) && map.incomingAttackId == attackDefinitionId)
                return ApplyProjectile(renderer, map, worldVelocity);
        return false;
    }

    public bool TryApplyOutgoing(SpriteRenderer renderer, string resendId, string sourceSilhouetteId, Vector3 worldVelocity)
    {
        if (disposed || renderer == null || camera == null) return false;
        foreach (var map in settings.projectiles)
            if (!string.IsNullOrEmpty(map.outgoingResendId) && map.outgoingResendId == resendId && map.sourceSilhouetteId == sourceSilhouetteId)
                return ApplyProjectile(renderer, map, worldVelocity);
        return false;
    }

    private bool ApplyProjectile(SpriteRenderer renderer, DeliveryCombatVfx96Projectile map, Vector3 velocity)
    {
        var sprite = Load(map.resource);
        if (sprite == null) return false;
        // Native art contains its own red/purple identity. Never multiply it by the legacy mail tint.
        renderer.sprite = sprite; renderer.color = Color.white;
        renderer.flipX = renderer.flipY = false;
        renderer.transform.rotation = camera.transform.rotation * Quaternion.Euler(0, 0, ScreenAngle(renderer.transform.position, velocity));
        SetWorldScale(renderer.transform, map.fullCanvasWorldWidth / sprite.bounds.size.x, 1, false);
        // Position, enabled state, physical lifetime and existing depth order remain root-owned.
        return true;
    }

    // Use after root resolves actual horizontal/far/near presentation for the queued BasicImpact.
    // The matching authored contact-frame sprite supplies its real imported pivot/PPU, while
    // the live owner supplies transform and flip. No foot, bounds edge, or guessed weapon tip is used.
    public bool TryBasicAnchors(int attackNumber, string directionId, SpriteRenderer actualBody,
        out Vector3 gripWorld, out Vector3 hookWorld)
    {
        gripWorld = hookWorld = Vector3.zero;
        if (disposed || actualBody == null) return false;
        foreach (var basic in settings.basic)
        {
            if (basic.attackNumber != attackNumber) continue;
            foreach (var cue in basic.cues)
            {
                var clip = Find(cue.clipId);
                if (clip == null) continue;
                foreach (var anchor in clip.bodyAnchors ?? Array.Empty<DeliveryCombatVfx96BodyAnchor>())
                {
                    if (anchor.directionId != directionId) continue;
                    var reference = Load(anchor.sprite);
                    if (reference == null || Mathf.Abs(reference.rect.width - anchor.referenceCanvas.x) > .01f ||
                        Mathf.Abs(reference.rect.height - anchor.referenceCanvas.y) > .01f) return false;
                    gripWorld = BodyPixel(actualBody, reference, anchor.gripPx, anchor.referenceCanvas.y);
                    hookWorld = BodyPixel(actualBody, reference, anchor.hookPx, anchor.referenceCanvas.y);
                    return true;
                }
            }
        }
        return false;
    }

    private static Vector3 BodyPixel(SpriteRenderer owner, Sprite reference, Vector2 pixel, float canvasHeight)
    {
        Vector2 local = (new Vector2(pixel.x, canvasHeight - pixel.y) - reference.pivot) / reference.pixelsPerUnit;
        if (owner.flipX) local.x = -local.x;
        if (owner.flipY) local.y = -local.y;
        return owner.transform.TransformPoint(new Vector3(local.x, local.y, 0));
    }

    public void Render(DeliveryRun run, bool paused = false)
    {
        if (disposed) return;
        if (!Bind(run)) return;
        if (run.State != DeliveryState.Battle && run.State != DeliveryState.Won)
        { ClearInstances(); return; }
        double clock = VisualClock(run, paused);
        for (int i = instances.Count - 1; i >= 0; i--)
        {
            var effect = instances[i];
            double age = clock - effect.at;
            if (effect.renderer == null || age < 0 || age >= effect.clip.duration)
            { Destroy(effect); instances.RemoveAt(i); continue; }
            int index = 0;
            while (index + 1 < effect.clip.starts.Length && effect.clip.starts[index + 1] <= age) index++;
            var sprite = Load(effect.clip.sprites[index]);
            effect.renderer.sprite = sprite;
            effect.renderer.enabled = sprite != null;
            // Alpha is already authored into each frame; apply it once, without another fade multiplier.
            effect.renderer.color = Color.white;
        }
        lastClock = run.Time;
    }

    // Called exactly at actual BasicImpact; eventId must identify that individual swing, including misses.
    // hookWorld and gripToHookWorld must be sampled from the matching actual body frame/directional sprite.
    public int SpawnBasic(DeliveryRun run, long eventId, int attackNumber, Vector3 hookWorld,
        Vector3 gripToHookWorld, int actorSortingOrder, int sortingLayerId = 0, double? eventAt = null, float visualScale = 1)
    {
        if (!float.IsFinite(visualScale) || visualScale <= 0) return 0;
        if (!Bind(run) || !settings.framesFrozen || !CanSpawn(run, eventAt)) return 0;
        foreach (var map in settings.basic)
            if (map.attackNumber == attackNumber)
                return SpawnOnce("basic:" + eventId + ":" + attackNumber, map.cues, eventAt ?? run.Time, hookWorld, gripToHookWorld, actorSortingOrder, sortingLayerId, visualScale);
        return 0;
    }

    // phase is "active" or "complete". Root must call complete only after uninterrupted Active→Recovery.
    // No launch, muzzle, intake, release, contact, echo or damage effect is implicitly added here.
    public int SpawnEnemy(DeliveryRun run, long instanceId, string attackDefinitionId, string phase,
        Vector3 groundAnchor, Vector3 worldDirection, int actorSortingOrder, int sortingLayerId = 0, double? eventAt = null, float sourceRadius = 0)
    {
        if (!float.IsFinite(sourceRadius) || sourceRadius < 0) return 0;
        if (!Bind(run) || !settings.framesFrozen || !CanSpawn(run, eventAt) || phase != "active" && phase != "complete") return 0;
        foreach (var map in settings.enemies)
            if (map.attackDefinitionId == attackDefinitionId)
                return SpawnOnce("enemy:" + instanceId + ":" + phase, phase == "active" ? map.active : map.complete,
                    eventAt ?? run.Time, groundAnchor, worldDirection, actorSortingOrder, sortingLayerId,
                    sourceRadius > 0 && map.referenceRadius > 0 ? sourceRadius / map.referenceRadius : 1);
        return 0;
    }

    private int SpawnOnce(string key, DeliveryCombatVfx96Cue[] cues, double at, Vector3 anchor, Vector3 direction, int order, int layer, float visualScale = 1)
    {
        if (double.IsNaN(at) || double.IsInfinity(at) || at > source.Time) return 0;
        if (seen.Contains(key) || seen.Count >= settings.maxTrackedEvents) return 0;
        // Reserve even when the finite pool is full/missing art, preventing delayed duplicate spawns.
        seen.Add(key);
        int created = 0;
        foreach (var cue in cues)
        {
            if (instances.Count >= settings.maxInstances) break;
            var clip = Find(cue.clipId);
            if (clip == null) continue;
            double age = (source.State == DeliveryState.Won && wonClockActive ? wonClock : source.Time) - at;
            if (age >= clip.duration) continue;
            int phase = 0;
            while (phase + 1 < clip.starts.Length && clip.starts[phase + 1] <= age) phase++;
            var first = Load(clip.sprites[phase]);
            if (first == null) continue;
            float width = (cue.fullCanvasWorldWidthOverride > 0 ? cue.fullCanvasWorldWidthOverride : clip.fullCanvasWorldWidth) * cue.widthMultiplier * visualScale;
            var node = new GameObject("INT096 combat VFX " + clip.id);
            node.transform.SetParent(parent, false);
            node.transform.position = anchor;
            var renderer = node.AddComponent<SpriteRenderer>();
            renderer.sprite = first; renderer.color = Color.white;
            renderer.sortingLayerID = layer; renderer.sortingOrder = order + settings.sortingOffset;
            float angle = ScreenAngle(anchor, direction);
            bool mirror = clip.mirrorForLeft && Mathf.Cos(angle * Mathf.Deg2Rad) < 0;
            node.transform.rotation = camera.transform.rotation * Quaternion.Euler(0, 0, clip.plane == "groundEllipse" ? 0 : angle - (mirror ? 180 : 0));
            float compression = clip.plane == "groundEllipse" ? GroundProjection(anchor) / clip.authoredGroundCompression : 1;
            SetWorldScale(node.transform, width / first.bounds.size.x, compression, clip.plane != "groundEllipse" && mirror);
            instances.Add(new Instance { renderer = renderer, clip = clip, at = at });
            created++;
        }
        return created;
    }

    private DeliveryCombatVfx96Clip Find(string id)
    {
        foreach (var clip in settings.clips) if (clip.id == id) return clip;
        return null;
    }

    private static bool CanSpawn(DeliveryRun run, double? eventAt)
    {
        // A Won callback is never manufactured. Only root's already-committed timestamped queue is accepted.
        return run.State == DeliveryState.Battle || run.State == DeliveryState.Won && eventAt.HasValue && eventAt.Value <= run.Time;
    }

    private double VisualClock(DeliveryRun run, bool paused)
    {
        if (run.State == DeliveryState.Battle)
        {
            wonClockActive = false; wonFrame = -1; wonClock = run.Time;
            return run.Time;
        }
        int frame = Time.frameCount;
        if (!wonClockActive)
        {
            // First Won render preserves the committed impact frame, including a queue consumed this frame.
            wonClockActive = true; wonClock = run.Time; wonFrame = frame;
        }
        else if (wonFrame != frame)
        {
            wonFrame = frame; // Repeated Render calls/paused frames cannot accumulate another delta.
            if (!paused)
            {
                float delta = Time.unscaledDeltaTime;
                if (!float.IsFinite(delta) || delta < 0) delta = 0;
                float longest = 0;
                foreach (var clip in settings.clips) longest = Mathf.Max(longest, clip.duration);
                wonClock = Math.Min(run.Time + longest + .000001, wonClock + Mathf.Min(delta, settings.terminalMaxDelta));
            }
        }
        return wonClock;
    }

    private Sprite Load(string resource)
    {
        if (sprites.TryGetValue(resource, out var sprite)) return sprite;
        if (missing.Contains(resource)) return null;
        sprite = Resources.Load<Sprite>(resource);
        if (sprite == null) { missing.Add(resource); return null; }
        sprites.Add(resource, sprite);
        return sprite;
    }

    private float ScreenAngle(Vector3 anchor, Vector3 direction)
    {
        Vector3 from = camera.WorldToScreenPoint(anchor), to = camera.WorldToScreenPoint(anchor + direction);
        Vector2 delta = new(to.x - from.x, to.y - from.y);
        return delta.sqrMagnitude > .00000001f ? Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg : 0;
    }

    private float GroundProjection(Vector3 anchor)
    {
        Vector3 center = camera.WorldToScreenPoint(anchor), right = camera.WorldToScreenPoint(anchor + Vector3.right), depth = camera.WorldToScreenPoint(anchor + Vector3.forward);
        float width = Vector2.Distance(new(center.x, center.y), new(right.x, right.y));
        float height = Vector2.Distance(new(center.x, center.y), new(depth.x, depth.y));
        return width > .0001f ? Mathf.Max(.05f, height / width) : 1;
    }

    private static void SetWorldScale(Transform transform, float scale, float yMultiplier, bool mirror)
    {
        var parentScale = transform.parent == null ? Vector3.one : transform.parent.lossyScale;
        transform.localScale = new Vector3((mirror ? -scale : scale) / Mathf.Max(.0001f, Mathf.Abs(parentScale.x)),
            scale * yMultiplier / Mathf.Max(.0001f, Mathf.Abs(parentScale.y)), scale / Mathf.Max(.0001f, Mathf.Abs(parentScale.z)));
    }

    private bool Bind(DeliveryRun run)
    {
        if (disposed) return false;
        if (parent == null || camera == null) { Reset(); return false; }
        if (run == null) { Reset(); return false; }
        if (!ReferenceEquals(source, run) || generation != run.Generation || run.Time < lastClock)
        {
            ClearInstances(); seen.Clear(); source = run; generation = run.Generation;
            wonClockActive = false; wonClock = 0; wonFrame = -1;
        }
        lastClock = run.Time;
        return true;
    }

    private static void Destroy(Instance instance)
    {
        if (instance.renderer == null) return;
        instance.renderer.enabled = false;
        UnityEngine.Object.Destroy(instance.renderer.gameObject);
    }
    private void ClearInstances()
    { foreach (var instance in instances) Destroy(instance); instances.Clear(); }
    public void Reset()
    { ClearInstances(); seen.Clear(); source = null; generation = -1; lastClock = 0; wonClockActive = false; wonClock = 0; wonFrame = -1; }
    public void Dispose()
    {
        if (disposed) return;
        Reset(); sprites.Clear(); missing.Clear(); disposed = true;
        // Resources sprites/default shared Sprite material are borrowed, not cloned or unloaded globally.
    }
}
