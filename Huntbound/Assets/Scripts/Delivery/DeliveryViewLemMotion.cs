using System;
using System.Collections.Generic;
using UnityEngine;

// Presentation only. Reads the current run's real damage events; never changes combat state.
public sealed partial class DeliveryView
{
    private DeliveryLemMotionSettings lemMotionSettings;
    private Sprite[] lemForegroundFrames;
    private SpriteRenderer lemForeground;
    private Bounds lemForegroundVisibleBounds;
    private readonly HashSet<int> lemHitTargets = new();
    private readonly List<SpriteRenderer> lemOcclusionSprites = new();
    private readonly List<DeliveryLemDirectionCache> lemDirectionCaches = new();
    private sealed class DeliveryLemDirectionCache
    {
        public DeliveryLemMotionDirection data;
        public Sprite[][] frames;
        public Sprite[] foregrounds;
    }
    public string RenderedLemMotionDirection { get; private set; } = "horizontal";
    public int RenderedLemForegroundCount => lemForeground != null && lemForeground.enabled && lemForeground.gameObject.activeInHierarchy ? 1 : 0;
    public int LemForegroundTargetId { get; private set; }
    public string LemForegroundSuppression { get; private set; }
    public Bounds LemForegroundVisibleBounds => lemForegroundVisibleBounds;

    private void InitializeLemMotion()
    {
        lemMotionSettings = DeliveryLemMotionSettings.Load();
        lemForegroundFrames = Array.ConvertAll(lemMotionSettings.sprites, LoadSprite);
        if (lemForegroundFrames.Length != config.clips.Length)
            throw new ArgumentException("Delivery/LemMotion must provide one foreground sprite per attack clip.");
        lemDirectionCaches.Clear();
        foreach (var direction in lemMotionSettings.directions ?? Array.Empty<DeliveryLemMotionDirection>())
        {
            var cache = new DeliveryLemDirectionCache { data = direction,
                frames = new Sprite[direction.clips.Length][], foregrounds = new Sprite[direction.clips.Length] };
            for (int i = 0; i < direction.clips.Length; i++)
            {
                var clip = direction.clips[i];
                foreach (int frame in clip.frameNumbers)
                    if (frame > config.clips[i].sprites.Length) throw new ArgumentException("Directional frame exceeds active attack clip.");
                cache.frames[i] = Array.ConvertAll(clip.sprites, LoadSprite);
                cache.foregrounds[i] = LoadSprite(clip.foreground);
            }
            lemDirectionCaches.Add(cache);
        }
        lemForeground = Sprite("Lem postmark foreground", lemForegroundFrames[0], 0, true);
        lemForeground.enabled = false;
        InitializeApprovedLem();
    }

    private void RenderLemMotion()
    {
        HideLemForeground(null);
        RenderedLemMotionDirection = "horizontal";
        if (lemForeground == null || !lemMotionSettings.enabled || disposed || Run == null ||
            Run.State != DeliveryState.Battle || Run.Step < 1 || Run.Dodging || Run.Absorbing || Run.Resending ||
            CentralCombatInputBlocked || Bakery != null && !ReferenceEquals(Run, Bakery.Run) ||
            Warehouse != null && !ReferenceEquals(Run, Warehouse.Run)) return;
        if (approvedLemAttack && RenderedApprovedLemFrame!=approvedLemFacing.data.attacks[Run.Step-1].contactFrame) return;
        DeliveryLemMotionDirection selectedDirection = null;
        Sprite selectedForeground = null;
        if (approvedLemAttack) selectedForeground=approvedLemFacing.foregrounds[Run.Step-1];
        // Use the attack's locked XZ direction, never the moving target or current stick.
        foreach (var cache in lemDirectionCaches)
        {
            if (approvedLemAttack) break;
            if (!cache.data.Matches(Run.AttackForward)) continue;
            var directionalClip = cache.data.clips[Run.Step - 1];
            int index = Array.IndexOf(directionalClip.frameNumbers, Run.Frame + 1);
            if (index >= 0)
            {
                PlayerSprite.sprite = cache.frames[Run.Step - 1][index];
                selectedDirection = cache.data;
                selectedForeground = cache.foregrounds[Run.Step - 1];
                RenderedLemMotionDirection = cache.data.id;
            }
            break;
        }
        var clip = Run.Config.clips[Run.Step - 1];
        if (Run.Frame + 1 != clip.impactFrame) return;
        double expectedAt = Run.Time - (Run.AttackElapsed - clip.ImpactTime) / Run.Config.speedScale;
        lemHitTargets.Clear();
        long latestHit = 0; int activeAttack = 0;
        foreach (var hit in Run.DamageHits)
            if (hit.Generation == Run.Generation && hit.Kind == DeliveryDamageKind.Basic && hit.Step == Run.Step &&
                Math.Abs(hit.At - expectedAt) <= lemMotionSettings.eventTimeTolerance &&
                (hit.ActualHpDamage > 0 || hit.ActualGuardDamage > 0) && hit.Id > latestHit)
            { latestHit = hit.Id; activeAttack = hit.AttackId; }
        if (activeAttack == 0) return;
        foreach (var hit in Run.DamageHits)
            if (hit.Generation == Run.Generation && hit.Kind == DeliveryDamageKind.Basic && hit.Step == Run.Step &&
                hit.AttackId == activeAttack && Math.Abs(hit.At - expectedAt) <= lemMotionSettings.eventTimeTolerance &&
                (hit.ActualHpDamage > 0 || hit.ActualGuardDamage > 0)) lemHitTargets.Add(hit.EnemyId);
        if (lemHitTargets.Count == 0) return;
        EnemyPresentation target = null; int targetId = 0; float closest = float.PositiveInfinity;
        foreach (var enemy in Run.Enemies)
            if (lemHitTargets.Contains(enemy.Id) && enemies.TryGetValue(enemy.Id, out var visual) && visual.body != null && visual.body.enabled)
            {
                float distance = (enemy.Position - Run.PlayerPosition).sqrMagnitude;
                if (distance < closest) { closest = distance; target = visual; targetId = enemy.Id; }
            }
        if (target == null) return;
        int targetOrder = target.body.sortingOrder;
        if (hitFlashes.TryGetValue(targetId, out var flash) && flash.sprite != null && flash.sprite.enabled)
            targetOrder = Math.Max(targetOrder, flash.sprite.sortingOrder);
        if (targetOrder < PlayerSprite.sortingOrder)
        { LemForegroundSuppression = "already-front"; return; }
        int order = Math.Max(PlayerSprite.sortingOrder, targetOrder) + lemMotionSettings.sortingOffset;
        if (order - PlayerSprite.sortingOrder > lemMotionSettings.maximumSortingLift)
        { LemForegroundSuppression = "depth-limit"; return; }
        lemForeground.sprite = selectedForeground ?? lemForegroundFrames[Run.Step - 1];
        lemForeground.transform.SetPositionAndRotation(PlayerSprite.transform.position, PlayerSprite.transform.rotation);
        lemForeground.transform.localScale = PlayerSprite.transform.localScale;
        lemForeground.flipX = PlayerSprite.flipX;
        lemForeground.sortingLayerID = PlayerSprite.sortingLayerID;
        lemForeground.sortingOrder = order;
        var region = approvedLemAttack ? new DeliveryLemMotionRegion { min=approvedLemFacing.data.attacks[Run.Step-1].foregroundMin, max=approvedLemFacing.data.attacks[Run.Step-1].foregroundMax } :
            selectedDirection?.clips[Run.Step - 1].region ?? lemMotionSettings.regions[Run.Step - 1];
        lemForegroundVisibleBounds = new Bounds(LemLayerPoint(region.min), Vector3.zero);
        lemForegroundVisibleBounds.Encapsulate(LemLayerPoint(region.max));
        lemForegroundVisibleBounds.Encapsulate(LemLayerPoint(new Vector2(region.min.x, region.max.y)));
        lemForegroundVisibleBounds.Encapsulate(LemLayerPoint(new Vector2(region.max.x, region.min.y)));
        // Conservative bounds check: never promote this small patch over an unrelated foreground actor/prop.
        foreach (var pair in enemies)
            if (!lemHitTargets.Contains(pair.Key) && BlocksLemForeground(pair.Value.body, order))
            { LemForegroundSuppression = "other-enemy"; return; }
        foreach (var environment in environmentRoots.Values)
        {
            if (!environment.gameObject.activeInHierarchy) continue;
            lemOcclusionSprites.Clear(); environment.GetComponentsInChildren(false, lemOcclusionSprites);
            foreach (var renderer in lemOcclusionSprites)
                if (BlocksLemForeground(renderer, order))
                { LemForegroundSuppression = "environment"; return; }
        }
        LemForegroundTargetId = targetId; lemForeground.enabled = true;
    }

    private bool BlocksLemForeground(SpriteRenderer renderer, int proposedOrder)
        => renderer != null && renderer.enabled && renderer.gameObject.activeInHierarchy &&
           renderer.sortingLayerID == PlayerSprite.sortingLayerID && renderer.sortingOrder >= PlayerSprite.sortingOrder &&
           renderer.sortingOrder <= proposedOrder && renderer.bounds.Intersects(lemForegroundVisibleBounds);

    private Vector3 LemLayerPoint(Vector2 imagePixel)
        => lemForeground.transform.TransformPoint(new Vector3(
            (imagePixel.x - lemForeground.sprite.pivot.x) * (lemForeground.flipX ? -1 : 1) / lemForeground.sprite.pixelsPerUnit,
            (lemForeground.sprite.rect.height - imagePixel.y - lemForeground.sprite.pivot.y) / lemForeground.sprite.pixelsPerUnit, 0));

    private void HideLemForeground(string reason)
    {
        if (lemForeground != null) lemForeground.enabled = false;
        LemForegroundTargetId = 0; LemForegroundSuppression = reason;
    }

    private void DisposeLemMotion()
    {
        DisposeApprovedLem();
        HideLemForeground(null); lemHitTargets.Clear(); lemOcclusionSprites.Clear();
        lemDirectionCaches.Clear(); RenderedLemMotionDirection = "horizontal";
        if (lemForeground != null) { Destroy(lemForeground.gameObject); lemForeground = null; }
    }
}

[Serializable]
public sealed class DeliveryLemMotionSettings
{
    public int schema, sortingOffset, maximumSortingLift;
    public bool enabled;
    public float eventTimeTolerance;
    public string[] sprites;
    public DeliveryLemMotionRegion[] regions;
    public DeliveryLemMotionDirection[] directions;
    public static DeliveryLemMotionSettings Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/LemMotion");
        if (asset == null) throw new ArgumentException("Missing Delivery/LemMotion presentation settings.");
        var data = JsonUtility.FromJson<DeliveryLemMotionSettings>(asset.text);
        if (data == null || data.schema != 1 || data.sprites == null || data.sprites.Length == 0 ||
            Array.Exists(data.sprites, string.IsNullOrWhiteSpace) || data.sortingOffset < 1 ||
            data.maximumSortingLift < data.sortingOffset || !float.IsFinite(data.eventTimeTolerance) || data.eventTimeTolerance <= 0 ||
            data.regions == null || data.regions.Length != data.sprites.Length || Array.Exists(data.regions, region => region == null || !region.Valid))
            throw new ArgumentException("Invalid Delivery/LemMotion presentation settings.");
        var ids = new HashSet<string>();
        foreach (var direction in data.directions ?? Array.Empty<DeliveryLemMotionDirection>())
        {
            if (direction == null || string.IsNullOrWhiteSpace(direction.id) || !ids.Add(direction.id) ||
                Math.Abs(direction.verticalSign) != 1 || !float.IsFinite(direction.minAngleDegrees) ||
                !float.IsFinite(direction.maxAngleDegrees) || direction.minAngleDegrees <= 0 ||
                direction.maxAngleDegrees > 90 || direction.maxAngleDegrees < direction.minAngleDegrees ||
                direction.clips == null || direction.clips.Length != data.sprites.Length)
                throw new ArgumentException("Invalid Delivery/LemMotion directional range.");
            foreach (var clip in direction.clips)
                if (clip == null || !clip.Valid) throw new ArgumentException("Invalid Delivery/LemMotion directional clip.");
            foreach (var previous in data.directions)
                if (previous != null && !ReferenceEquals(previous, direction) && previous.verticalSign == direction.verticalSign &&
                    Math.Max(previous.minAngleDegrees, direction.minAngleDegrees) <= Math.Min(previous.maxAngleDegrees, direction.maxAngleDegrees))
                    throw new ArgumentException("Overlapping Delivery/LemMotion directional ranges.");
        }
        return data;
    }
}

[Serializable]
public sealed class DeliveryLemMotionDirection
{
    public string id;
    public int verticalSign;
    public float minAngleDegrees, maxAngleDegrees;
    public DeliveryLemDirectionalClip[] clips;
    public bool Matches(Vector2 forward)
    {
        float angle = Mathf.Atan2(forward.y, Mathf.Abs(forward.x)) * Mathf.Rad2Deg;
        return angle * verticalSign >= minAngleDegrees && angle * verticalSign <= maxAngleDegrees;
    }
}

[Serializable]
public sealed class DeliveryLemDirectionalClip
{
    public int[] frameNumbers;
    public string[] sprites;
    public string foreground;
    public DeliveryLemMotionRegion region;
    public bool Valid
    {
        get
        {
            if (frameNumbers == null || sprites == null || frameNumbers.Length != sprites.Length || sprites.Length == 0 ||
                string.IsNullOrWhiteSpace(foreground) || region == null || !region.Valid) return false;
            for (int i = 0; i < frameNumbers.Length; i++)
                if (frameNumbers[i] <= 0 || i > 0 && frameNumbers[i] <= frameNumbers[i - 1] || string.IsNullOrWhiteSpace(sprites[i])) return false;
            return true;
        }
    }
}

[Serializable]
public sealed class DeliveryLemMotionRegion
{
    public Vector2 min, max;
    public bool Valid => float.IsFinite(min.x) && float.IsFinite(min.y) && float.IsFinite(max.x) && float.IsFinite(max.y) &&
        min.x >= 0 && min.y >= 0 && max.x > min.x && max.y > min.y;
}
