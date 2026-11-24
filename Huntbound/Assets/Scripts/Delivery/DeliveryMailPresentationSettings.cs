using System;
using UnityEngine;

// ART-071 presentation only. Times are seconds; positions are unscaled sprite-local units.
[Serializable]
public sealed class DeliveryMailPresentationSettings
{
    public DeliveryMailBodyClip absorb, resend;
    public DeliveryApprovedMailFacing[] approvedHorizontal;
    public DeliveryMailFxClip intake, release;
    public DeliveryMailEchoClip[] echoes;
    public string echoShader;
    public Color echoNeonColor = Color.white;
    public float echoNeonMix, echoNeonMinimum, echoNeonRim;
    public Vector2 projectileSize;
    public Color incomingPurpleColor, incomingRedColor, outgoingColor;
    public float projectileHeight, transitionSeconds, intakeTravelSeconds;
    public float layerDepthOffset, echoDepthOffset;
    public int layerSortingOffset, echoSortingOffset;
    public int mailFxInternalOffset, mailLipInternalOffset;
    public string projectileAbsorbedHeld, projectileHeld, projectileWarning;
    public string capturedMailSprite;

    public static DeliveryMailPresentationSettings Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/MailPresentation");
        if (asset == null) throw new ArgumentException("Missing Delivery/MailPresentation.");
        var value = JsonUtility.FromJson<DeliveryMailPresentationSettings>(asset.text);
        if (value == null) throw new ArgumentException("Invalid Delivery/MailPresentation.");
        value.Validate();
        return value;
    }

    public void Validate()
    {
        Body(absorb, "absorb"); Body(resend, "resend");
        if (approvedHorizontal != null)
        {
            if (approvedHorizontal.Length != 2) Bad("approvedHorizontal");
            foreach (string id in new[] { "left", "right" })
            {
                var facing = Array.Find(approvedHorizontal, f => f != null && f.id == id);
                if (facing == null) Bad("approvedHorizontal.facing");
                foreach (var clip in new[] { facing.absorb, facing.resend })
                {
                    if (clip == null) Bad("approvedHorizontal.clip");
                    Paths(clip.sprites, "approvedHorizontal.sprites");
                    Times(clip.starts, clip.duration, false, "approvedHorizontal.starts");
                    if (clip.sprites.Length != 5 || clip.starts.Length != 5 || clip.slotLocal?.Length != 5 ||
                        clip.immediateFrame < 0 || clip.immediateFrame >= 5 || !Finite(clip.immediateOffset) ||
                        Mathf.Abs(clip.immediateOffset - clip.starts[clip.immediateFrame]) > .00001f)
                        Bad("approvedHorizontal.arrays/immediate");
                    foreach (var point in clip.slotLocal)
                        if (!Finite(point.x) || !Finite(point.y)) Bad("approvedHorizontal.anchor");
                }
            }
        }
        Fx(intake, "intake"); Fx(release, "release");
        if (capturedMailSprite != null) Paths(new[] { capturedMailSprite }, "capturedMailSprite");
        if (!string.IsNullOrEmpty(absorb.intakeTailGate))
        {
            Paths(new[] { absorb.intakeTailGate }, "absorb.intakeTailGate");
            if (absorb.intakeTailFrame < 0 || absorb.intakeTailFrame >= absorb.starts.Length ||
                Mathf.Abs(absorb.starts[absorb.intakeTailFrame] - absorb.immediateOffset - intakeTravelSeconds) > .00001f)
                Bad("absorb.intakeTailFrame");
        }
        if (echoes == null || echoes.Length == 0) Bad("echoes");
        var ids = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
        foreach (var echo in echoes)
        {
            if (echo == null || string.IsNullOrEmpty(echo.sourceSilhouetteId) || !ids.Add(echo.sourceSilhouetteId)) Bad("echo.sourceSilhouetteId");
            Paths(echo.sprites, "echo.sprites", true);
            Times(echo.starts, echo.duration, true, "echo.starts");
            if (echo.alphas == null || echo.alphas.Length != echo.starts.Length || (echo.sprites.Length != 1 && echo.sprites.Length != echo.starts.Length)) Bad("echo.arrays");
            foreach (var alpha in echo.alphas) if (!Finite(alpha) || alpha < 0 || alpha > 1) Bad("echo.alphas");
            Tint(echo.tint);
            if (echo.tint.a != 1) Bad("echo.tint.a must be 1; use phase alphas");
            if (echo.alphas[echo.alphas.Length - 1] != 0 || !Positive(echo.scale) || !Finite(echo.offsetLocal.x) || !Finite(echo.offsetLocal.y)) Bad("echo.scale/offset/finalAlpha");
        }
        if (!Positive(projectileSize.x) || !Positive(projectileSize.y) || !Positive(projectileHeight) || !Positive(transitionSeconds) || !Positive(intakeTravelSeconds)) Bad("projectile/transition");
        if (!Finite(layerDepthOffset) || !Finite(echoDepthOffset)) Bad("depth");
        if (mailFxInternalOffset <= 0 || mailLipInternalOffset <= mailFxInternalOffset) Bad("mailFxInternalOffset/mailLipInternalOffset");
        if (string.IsNullOrWhiteSpace(projectileAbsorbedHeld) || string.IsNullOrWhiteSpace(projectileHeld) || string.IsNullOrWhiteSpace(projectileWarning)) Bad("projectile HUD/warning text");
        Tint(incomingPurpleColor); Tint(incomingRedColor); Tint(outgoingColor);
        if (!string.IsNullOrEmpty(echoShader))
        {
            Tint(echoNeonColor);
            if (echoNeonColor.a != 1 || !Finite(echoNeonMix) || echoNeonMix < 0 || echoNeonMix > 1 ||
                !Finite(echoNeonMinimum) || echoNeonMinimum < 0 || echoNeonMinimum > 1 ||
                !Finite(echoNeonRim) || echoNeonRim < 0 || echoNeonRim > 1) Bad("echo.neon");
        }
    }
    static void Body(DeliveryMailBodyClip clip, string path)
    {
        if (clip == null) Bad(path);
        Paths(clip.sprites, path + ".sprites"); Paths(clip.lips, path + ".lips");
        Times(clip.starts, clip.duration, false, path + ".starts");
        if (clip.sprites.Length != 10 || clip.lips.Length != 10 || clip.starts.Length != 10 || clip.slotLocal == null || clip.slotLocal.Length != 10) Bad(path + ".arrays");
        foreach (var point in clip.slotLocal) if (!Finite(point.x) || !Finite(point.y)) Bad(path + ".slotLocal");
        if (clip.immediateFrame < 0 || clip.immediateFrame >= 10 || !Finite(clip.immediateOffset) || Mathf.Abs(clip.immediateOffset - clip.starts[clip.immediateFrame]) > .00001f) Bad(path + ".immediate");
    }
    static void Fx(DeliveryMailFxClip clip, string path)
    {
        if (clip == null) Bad(path);
        Paths(clip.sprites, path + ".sprites"); Times(clip.starts, clip.duration, false, path + ".starts");
        if (clip.sprites.Length != clip.starts.Length || !Positive(clip.scale)) Bad(path + ".arrays/scale");
    }
    static void Paths(string[] paths, string field, bool enemyMotion = false)
    {
        if (paths == null || paths.Length == 0) Bad(field);
        foreach (var path in paths) if (string.IsNullOrEmpty(path) || (!path.StartsWith("Delivery/Art/", StringComparison.Ordinal) && !(enemyMotion && path.StartsWith("Delivery/EnemyMotion/", StringComparison.Ordinal)))) Bad(field);
    }
    static void Times(float[] starts, float duration, bool endAtDuration, string field)
    {
        if (starts == null || starts.Length == 0 || !Positive(duration) || starts[0] != 0) Bad(field);
        for (int i = 0; i < starts.Length; i++) if (!Finite(starts[i]) || starts[i] < 0 || starts[i] > duration || (!endAtDuration && starts[i] == duration) || (i > 0 && starts[i] <= starts[i - 1])) Bad(field);
    }
    static void Tint(Color c)
    {
        if (!Finite(c.r) || !Finite(c.g) || !Finite(c.b) || !Finite(c.a) || c.r < 0 || c.r > 1 || c.g < 0 || c.g > 1 || c.b < 0 || c.b > 1 || c.a < 0 || c.a > 1) Bad("color");
    }
    static bool Finite(float x) { return !float.IsNaN(x) && !float.IsInfinity(x); }
    static bool Positive(float x) { return Finite(x) && x > 0; }
    static void Bad(string field) { throw new ArgumentException("Delivery/MailPresentation: invalid " + field); }
}

[Serializable]
public sealed class DeliveryMailBodyClip
{
    public string[] sprites, lips;
    public float[] starts;
    public Vector2[] slotLocal;
    public string intakeTailGate;
    public int intakeTailFrame;
    public int immediateFrame;
    public float immediateOffset, duration;
}

[Serializable]
public sealed class DeliveryApprovedMailFacing
{
    public string id;
    public DeliveryMailBodyClip absorb, resend;
}

[Serializable]
public sealed class DeliveryMailFxClip
{
    public string[] sprites;
    public float[] starts;
    public float duration, scale;
}

[Serializable]
public sealed class DeliveryMailEchoClip
{
    public string sourceSilhouetteId;
    // RGB belongs to the echo only; phase alphas are the sole opacity control.
    public Color tint = Color.white;
    // Master sprite repeated per phase; apply alphas once. Baked-alpha exports are import-only.
    public string[] sprites;
    public float[] starts, alphas;
    public float duration, scale;
    public Vector2 offsetLocal;
}
