using System;
using System.Collections.Generic;
using UnityEngine;

// Presentation-only catalog. No attack IDs, timing, range, damage or input are added to the model.
[Serializable]
public sealed class DeliveryCombatVfx96Settings
{
    public int schema = 1;
    public bool framesFrozen;
    public int maxInstances = 48, maxTrackedEvents = 4096;
    public int sortingOffset = -2;
    // Won-only visual tail. Battle remains strictly Run.Time; cap each unpaused Unity frame.
    public float terminalMaxDelta = .05f;
    public DeliveryCombatVfx96Projectile[] projectiles = Array.Empty<DeliveryCombatVfx96Projectile>();
    public DeliveryCombatVfx96Clip[] clips = Array.Empty<DeliveryCombatVfx96Clip>();
    public DeliveryCombatVfx96Basic[] basic = Array.Empty<DeliveryCombatVfx96Basic>();
    public DeliveryCombatVfx96Enemy[] enemies = Array.Empty<DeliveryCombatVfx96Enemy>();

    // Missing catalog is an explicit opt-out: root can retain every existing fallback unchanged.
    public static DeliveryCombatVfx96Settings LoadOrNull(string resource = "Delivery/CombatVfx/INT096Catalog")
    {
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) return null;
        var value = JsonUtility.FromJson<DeliveryCombatVfx96Settings>(asset.text);
        if (value == null) throw new ArgumentException("Invalid combat VFX catalog: " + resource);
        value.Validate();
        return value;
    }

    public void Validate()
    {
        if (schema != 1 || maxInstances < 1 || maxInstances > 256 || maxTrackedEvents < maxInstances || maxTrackedEvents > 65536 ||
            sortingOffset > 0 || sortingOffset < -100 || !Positive(terminalMaxDelta) || terminalMaxDelta > .25f ||
            projectiles == null || clips == null || basic == null || enemies == null)
            Bad("catalog/limits");
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in projectiles)
        {
            if (p == null || string.IsNullOrWhiteSpace(p.id) || !Resource(p.resource) || !Positive(p.fullCanvasWorldWidth) ||
                p.pixelsPerUnit <= 0 || !Pivot(p.pivot) || !Sha(p.sha256) || !Sha(p.originalSourceSha256)) Bad("projectile");
            bool incoming = !string.IsNullOrWhiteSpace(p.incomingAttackId);
            bool outgoing = !string.IsNullOrWhiteSpace(p.outgoingResendId);
            if (incoming == outgoing || incoming && !string.IsNullOrEmpty(p.sourceSilhouetteId) ||
                outgoing && string.IsNullOrWhiteSpace(p.sourceSilhouetteId)) Bad("projectile map");
            string key = incoming ? "in:" + p.incomingAttackId : "out:" + p.outgoingResendId + "|" + p.sourceSilhouetteId;
            if (!keys.Add(key)) Bad("duplicate projectile map");
        }
        var clipIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var c in clips)
        {
            if (c == null || string.IsNullOrWhiteSpace(c.id) || !clipIds.Add(c.id) || c.sprites == null || c.starts == null ||
                c.sprites.Length == 0 || c.sprites.Length != c.starts.Length || c.sha256 == null || c.sha256.Length != c.sprites.Length ||
                !Positive(c.duration) || !Positive(c.fullCanvasWorldWidth) || !Positive(c.pixelsPerUnit) || !Pivot(c.pivot) ||
                c.plane != "billboard" && c.plane != "groundEllipse" || !Positive(c.authoredGroundCompression)) Bad("clip");
            for (int i = 0; i < c.sprites.Length; i++)
                if (!Resource(c.sprites[i]) || !Sha(c.sha256[i]) || !float.IsFinite(c.starts[i]) || c.starts[i] < 0 ||
                    c.starts[i] >= c.duration || (i == 0 ? c.starts[i] != 0 : c.starts[i] <= c.starts[i - 1])) Bad("clip frame/start");
            var directions = new HashSet<string>(StringComparer.Ordinal);
            foreach (var anchor in c.bodyAnchors ?? Array.Empty<DeliveryCombatVfx96BodyAnchor>())
                if (anchor == null || string.IsNullOrWhiteSpace(anchor.directionId) || !directions.Add(anchor.directionId) ||
                    !Resource(anchor.sprite) || !Sha(anchor.sha256) || !Positive(anchor.referenceCanvas.x) || !Positive(anchor.referenceCanvas.y) ||
                    !Pixel(anchor.gripPx, anchor.referenceCanvas) || !Pixel(anchor.hookPx, anchor.referenceCanvas)) Bad("body anchor");
        }
        keys.Clear();
        foreach (var b in basic)
        {
            if (b == null || b.attackNumber < 1 || b.attackNumber > 2 || !keys.Add(b.attackNumber.ToString())) Bad("basic map");
            Cues(b.cues, clipIds);
        }
        keys.Clear();
        foreach (var e in enemies)
        {
            if (e == null || string.IsNullOrWhiteSpace(e.attackDefinitionId) || !keys.Add(e.attackDefinitionId) ||
                !float.IsFinite(e.referenceRadius) || e.referenceRadius < 0) Bad("enemy map");
            Cues(e.active, clipIds); Cues(e.complete, clipIds);
        }
    }

    static void Cues(DeliveryCombatVfx96Cue[] cues, HashSet<string> ids)
    {
        if (cues == null) Bad("null cues");
        foreach (var cue in cues)
            if (cue == null || !ids.Contains(cue.clipId) || !Positive(cue.widthMultiplier) ||
                !float.IsFinite(cue.fullCanvasWorldWidthOverride) || cue.fullCanvasWorldWidthOverride < 0) Bad("cue");
    }
    static bool Resource(string value) => !string.IsNullOrWhiteSpace(value) && value.StartsWith("Delivery/", StringComparison.Ordinal) && !value.Contains("..");
    static bool Positive(float value) => float.IsFinite(value) && value > 0;
    static bool Pivot(Vector2 p) => float.IsFinite(p.x) && float.IsFinite(p.y) && p.x >= 0 && p.x <= 1 && p.y >= 0 && p.y <= 1;
    static bool Pixel(Vector2 p, Vector2 canvas) => float.IsFinite(p.x) && float.IsFinite(p.y) && p.x >= 0 && p.y >= 0 && p.x <= canvas.x && p.y <= canvas.y;
    static bool Sha(string value)
    {
        if (value == null || value.Length != 64) return false;
        foreach (char c in value) if (!(c >= '0' && c <= '9' || c >= 'a' && c <= 'f' || c >= 'A' && c <= 'F')) return false;
        return true;
    }
    static void Bad(string field) => throw new ArgumentException("Invalid combat VFX96 " + field);
}

[Serializable]
public sealed class DeliveryCombatVfx96Projectile
{
    public string id, incomingAttackId, outgoingResendId, sourceSilhouetteId, resource, sha256, originalSourceSha256;
    public float fullCanvasWorldWidth;
    public int pixelsPerUnit;
    public Vector2 pivot;
}

[Serializable]
public sealed class DeliveryCombatVfx96Clip
{
    public string id, plane = "billboard";
    public string[] sprites, sha256;
    public float[] starts;
    public float duration, fullCanvasWorldWidth, pixelsPerUnit, authoredGroundCompression = 1;
    public Vector2 pivot;
    public bool mirrorForLeft = true;
    public DeliveryCombatVfx96BodyAnchor[] bodyAnchors = Array.Empty<DeliveryCombatVfx96BodyAnchor>();
}

[Serializable]
public sealed class DeliveryCombatVfx96BodyAnchor
{
    public string directionId, sprite, sha256;
    // Authored top-left pixel coordinates on the corresponding full contact-frame canvas.
    public Vector2 gripPx, hookPx, referenceCanvas;
}

[Serializable]
public sealed class DeliveryCombatVfx96Cue
{
    public string clipId;
    public float widthMultiplier = 1, fullCanvasWorldWidthOverride;
}

[Serializable]
public sealed class DeliveryCombatVfx96Basic
{
    public int attackNumber;
    public DeliveryCombatVfx96Cue[] cues;
}

[Serializable]
public sealed class DeliveryCombatVfx96Enemy
{
    public string attackDefinitionId;
    public float referenceRadius;
    public DeliveryCombatVfx96Cue[] active, complete;
}
