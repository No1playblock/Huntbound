using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryConfig
{
    // Loaded from an opted-in room definition after JSON copies; keep legacy config hashes unchanged.
    [NonSerialized] public DeliveryWalkFootprint walkFootprint;
    public string titleHeading, titleSubtitle, startLabel;
    public string entry, title, instructions, attack, dodge, intercept, resend, empty, held, victory, defeat, restart, exit, continueLabel;
    public string resendInProgress;
    internal string ResendProgressText => string.IsNullOrWhiteSpace(resendInProgress) ? resend : resendInProgress;
    public string received, failed, blocked, hit, miss, patrolName, normalWarning, markedWarning, recoveryText;
    public Vector2 arena, playerSpawn, enemySpawn, initialForward;
    public int health, attackDamage, reinforcedBonus, guardDamage, enemyHealth, enemyGuard;
    public int resendHpBonus;
    public float speed, attackMoveScale, range, arcDegrees, speedScale, followFrom, followUntil, linkAt;
    // Real seconds before first-swing completion. Zero preserves archived clip-clock timing.
    public float comboBufferSeconds;
    public bool UsesEndComboWindow => comboBufferSeconds > 0;
    public double EffectiveComboLinkAt => UsesEndComboWindow ? clips[0].duration : linkAt;
    public double ComboInputStartSeconds => UsesEndComboWindow ? Math.Max(0, clips[0].duration / (double)speedScale - comboBufferSeconds) : followFrom / (double)speedScale;
    public double ComboInputEndSeconds => UsesEndComboWindow ? clips[0].duration / (double)speedScale : followUntil / (double)speedScale;
    public float dodgeDuration, dodgeCooldown, dodgeSpeed;
    public float absorbLeadSeconds, absorbRetrySeconds, absorbFlipSeconds, absorbRetreatSeconds;
    public float absorbRetreatDistance, absorbOtherInvulnSeconds, absorbHeight;
    public float absorbMailSeconds, absorbMailHeight;
    public Vector2 absorbMailSize;
    public string absorbReady, absorbBusy, absorbEarly, absorbLate, absorbMiss, absorbOrdinary, absorbRetry;
    public string absorbedHeld, releaseSpecial;
    public string absorbLockedAction, releaseSpecialAction;
    public string markedSymbol, dangerSymbol, candidateSymbol, absorbReadyAction, enemyCountFormat;
    public string envelopeIcon, dangerIcon, absorbCueIcon;
    public float signalHeight, cueHeight, signalLift, cueLift;
    public float warningPixelsPerUnit, warningLineWidth, warningBackingWidth, warningStripeSpacing;
    public float warningPurpleLineWidth;
    public Vector2 enemyShadowSize;
    public Vector2 projectileSize;
    public float projectileHeight;
    public Color projectileColor;
    public Color warningBackingColor;
    public Color absorbMailColor;
    public float enemyRest, cameraPitch, cameraDistance, fieldOfView, playerScale, enemyScale;
    public DeliveryAttackDefinition[] attacks;
    public DeliveryResendDefinition[] resends;
    public string[] enemyPattern;
    public string enemySprite, font, statusFormat, resendPreview;
    public Color floorColor, backgroundColor, ordinaryColor, markedColor, previewColor, shadowColor;
    public DeliveryClip[] clips;
    public DeliveryAbsorbArt absorbArt;
    public DeliveryWarningPose[] warningPoses;
    public DeliveryContactFx contactFx;
    public DeliveryWalkClip walk;

    public static DeliveryConfig Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/FirstRoom");
        if (asset == null) throw new ArgumentException("Missing Delivery/FirstRoom configuration.");
        return Parse(asset.text);
    }

    public static DeliveryConfig Parse(string json)
    {
        var data = JsonUtility.FromJson<DeliveryConfig>(json);
        if (data == null || data.clips?.Length != 2 || data.health <= 0 || data.enemyHealth <= 0 ||
            data.attackDamage <= 0 || data.guardDamage <= 0 || data.speed <= 0 || data.range <= 0 ||
            data.arcDegrees <= 0 || data.arcDegrees > 360 || !float.IsFinite(data.speedScale) || data.speedScale <= 0 ||
            !float.IsFinite(data.comboBufferSeconds) || data.comboBufferSeconds < 0 ||
            data.arena.x <= 0 || data.arena.y <= 0 || data.initialForward.sqrMagnitude == 0 ||
            !data.UsesEndComboWindow && (data.followFrom < 0 || data.followFrom > data.followUntil || data.followUntil > data.linkAt) ||
            data.dodgeDuration <= 0 || data.dodgeCooldown < data.dodgeDuration || data.dodgeSpeed <= 0 ||
            data.enemyRest <= 0 || string.IsNullOrEmpty(data.entry))
            throw new ArgumentException("Invalid Delivery/FirstRoom combat data.");
        if (data.absorbLeadSeconds <= 0 || data.absorbRetrySeconds < 0 || data.absorbFlipSeconds <= 0 ||
            data.absorbRetreatSeconds <= 0 || data.absorbRetreatSeconds > data.absorbFlipSeconds ||
            data.absorbRetreatDistance < 0 || data.absorbOtherInvulnSeconds < 0 ||
            data.absorbOtherInvulnSeconds > data.absorbFlipSeconds || data.absorbHeight <= 0 ||
            data.absorbMailSeconds <= 0 || data.absorbMailHeight <= 0 || data.absorbMailSize.x <= 0 || data.absorbMailSize.y <= 0)
            throw new ArgumentException("Invalid Delivery/FirstRoom absorption data.");
        if (data.absorbArt is { } absorbArt)
        {
            if (absorbArt.IsEmpty) data.absorbArt = null;
            else absorbArt.Validate(data.absorbFlipSeconds);
        }
        foreach (var clip in data.clips)
        {
            if (clip == null || clip.sprites == null || clip.starts?.Length != clip.sprites.Length ||
                clip.starts.Length < 2 || clip.impactFrame < 1 || clip.impactFrame > clip.starts.Length ||
                clip.starts[0] != 0 || clip.duration <= clip.starts[^1])
                throw new ArgumentException("Invalid Delivery/FirstRoom animation.");
            for (int i = 0; i < clip.starts.Length; i++)
                if (string.IsNullOrEmpty(clip.sprites[i]) || (i > 0 && clip.starts[i] <= clip.starts[i - 1]))
                    throw new ArgumentException("Invalid Delivery/FirstRoom animation frame.");
        }
        if (!data.UsesEndComboWindow && (data.linkAt <= data.clips[0].ImpactTime || data.linkAt >= data.clips[0].duration))
            throw new ArgumentException("Delivery link time must follow impact and precede solo recovery.");
        data.ValidateAttackData();
        return data;
    }

    public DeliveryAttackDefinition FindAttack(string id) => Array.Find(attacks, value => value.id == id) ??
        throw new ArgumentException($"Delivery/FirstRoom missing attack: {id}");
    public DeliveryResendDefinition FindResend(string id) => Array.Find(resends, value => value.id == id) ??
        throw new ArgumentException($"Delivery/FirstRoom missing resend: {id}");

    public void ValidateAttackData()
    {
        if (contactFx == null) throw new ArgumentException("Missing Delivery/FirstRoom contactFx settings.");
        contactFx.Validate();
        if (walk == null) throw new ArgumentException("Missing Delivery/FirstRoom walk settings.");
        walk.Validate();
        if (attacks == null || attacks.Length == 0 || resends == null || resends.Length == 0 || enemyPattern == null || enemyPattern.Length == 0)
            throw new ArgumentException("Delivery/FirstRoom requires attacks, resends and enemyPattern.");
        var ids = new HashSet<string>();
        foreach (var value in resends)
            if (value == null || string.IsNullOrWhiteSpace(value.id) || !ids.Add(value.id) || value.kind != "dash" && value.kind != "projectile" ||
                !Positive(value.duration) || !Positive(value.distance) || !Positive(value.width) || value.damage <= 0 || value.guardDamage < 0 ||
                resendHpBonus < 0 || value.kind == "dash" && value.damage > int.MaxValue - resendHpBonus ||
                value.kind == "projectile" && (!Positive(value.speed) || !Positive(value.lifetime)))
                throw new ArgumentException("Delivery/FirstRoom has an invalid or duplicate dash resend definition.");
        ids.Clear();
        foreach (var value in attacks)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.id) || !ids.Add(value.id) || value.kind != "dash" && value.kind != "pulse" && value.kind != "projectile" && !value.IsMovement ||
                !Positive(value.warningSeconds) || !Positive(value.duration) || (value.IsMovement?value.damage!=0||value.absorbable:value.damage<=0) ||
                !float.IsFinite(value.recoverySeconds)||value.recoverySeconds<0||
                value.signalStyleId != (value.IsMovement?"movement":value.absorbable ? "absorbable" : "danger"))
                throw new ArgumentException("Delivery/FirstRoom has an invalid attack or mismatched signal style.");
            if (value.kind == "dash" && (!Positive(value.distance) || !Positive(value.width)) ||
                value.IsMovement && !Positive(value.distance) ||
                value.kind == "pulse" && (!Positive(value.radius) || value.absorbable))
                throw new ArgumentException($"Invalid {value.kind} geometry or absorption policy: {value.id}");
            if (value.kind == "projectile" && (!Positive(value.speed) || !Positive(value.lifetime) || !Positive(value.width) ||
                !Positive(value.recoverySeconds) || value.aimLockSeconds != 0 ||
                value.absorbable && string.IsNullOrWhiteSpace(value.sourceSilhouetteId) ||
                !Positive(projectileSize.x) || !Positive(projectileSize.y) || !float.IsFinite(projectileHeight) || projectileHeight < 0))
                throw new ArgumentException($"Invalid fixed-aim projectile: {value.id}");
            if (value.absorbable)
            {
                if (FindResend(value.resendId).kind != value.kind)
                    throw new ArgumentException($"Mismatched resend kind: {value.id}");
            }
            else if (!string.IsNullOrEmpty(value.resendId))
                throw new ArgumentException($"Non-absorbable attack {value.id} cannot store a resend.");
        }
        foreach (string id in enemyPattern) FindAttack(id);
    }
    private static bool Positive(float value) => float.IsFinite(value) && value > 0;
}

[Serializable]
public sealed class DeliveryWarningPose
{
    public string attackId, sprite;
    public float signalLift;
}

[Serializable]
public sealed class DeliveryAbsorbArt
{
    public string[] poseSprites, intakeSprites;
    public float[] poseStarts, intakeStarts;
    public Vector2[] slotAnchors;
    public bool heightBaked;
    public float intakeScale, intakeDuration;

    public bool IsEmpty => (poseSprites?.Length ?? 0) == 0 && (poseStarts?.Length ?? 0) == 0 &&
        (intakeSprites?.Length ?? 0) == 0 && (intakeStarts?.Length ?? 0) == 0 &&
        (slotAnchors?.Length ?? 0) == 0 && !heightBaked && intakeScale == 0 && intakeDuration == 0;

    public void Validate(float poseDuration)
    {
        ValidateFrames(poseSprites, poseStarts, poseDuration, "pose");
        if (!float.IsFinite(intakeDuration) || intakeDuration <= 0 || intakeDuration > poseDuration)
            throw new ArgumentException("Delivery/FirstRoom absorbArt intake duration must fit within the backflip.");
        ValidateFrames(intakeSprites, intakeStarts, intakeDuration, "intake");
        if (slotAnchors?.Length != poseSprites.Length || !float.IsFinite(intakeScale) || intakeScale <= 0)
            throw new ArgumentException("Delivery/FirstRoom absorbArt requires a slot anchor for each pose and a positive intake scale.");
        foreach (Vector2 anchor in slotAnchors)
            if (!float.IsFinite(anchor.x) || !float.IsFinite(anchor.y) ||
                anchor.x < 0 || anchor.x > 1 || anchor.y < 0 || anchor.y > 1)
                throw new ArgumentException("Delivery/FirstRoom absorbArt slot anchors must use normalized bottom-left coordinates.");
    }

    private static void ValidateFrames(string[] sprites, float[] starts, float duration, string track)
    {
        if (sprites == null || starts == null || sprites.Length < 2 ||
            sprites.Length != starts.Length || starts[0] != 0)
            throw new ArgumentException($"Delivery/FirstRoom absorbArt {track} frame timings are missing or invalid.");
        for (int i = 0; i < starts.Length; i++)
            if (string.IsNullOrWhiteSpace(sprites[i]) || !float.IsFinite(starts[i]) ||
                starts[i] >= duration || (i > 0 && starts[i] <= starts[i - 1]))
                throw new ArgumentException($"Delivery/FirstRoom absorbArt {track} frame {i} is missing or outside the animation.");
    }
}

[Serializable]
public sealed class DeliveryClip
{
    public string[] sprites;
    public float[] starts;
    public float duration;
    public int impactFrame;
    public float ImpactTime => starts[impactFrame - 1];
}

[Serializable]
public sealed class DeliveryContactFx
{
    public string sprite;
    public float worldSize, lifetime, heightFraction, surfaceInsetRatio, surfaceAlphaThreshold, depthOffset;
    public int sortingOffset;
    public float[] alphaTimes, alphas;
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(sprite) || !float.IsFinite(worldSize) || worldSize <= 0 || !float.IsFinite(lifetime) || lifetime <= 0 ||
            !float.IsFinite(heightFraction) || heightFraction <= 0 || heightFraction >= 1 ||
            !float.IsFinite(surfaceInsetRatio) || surfaceInsetRatio < 0 || surfaceInsetRatio >= .5f ||
            !float.IsFinite(surfaceAlphaThreshold) || surfaceAlphaThreshold <= 0 || surfaceAlphaThreshold > 1 ||
            !float.IsFinite(depthOffset) || depthOffset < 0 || sortingOffset <= 0 ||
            alphaTimes == null || alphas == null || alphaTimes.Length < 2 || alphaTimes.Length != alphas.Length ||
            alphaTimes[0] != 0 || Math.Abs(alphaTimes[^1] - lifetime) > .000001f || alphas[^1] != 0)
            throw new ArgumentException("Invalid Delivery/FirstRoom contactFx presentation settings.");
        for (int i = 0; i < alphaTimes.Length; i++)
            if (!float.IsFinite(alphaTimes[i]) || !float.IsFinite(alphas[i]) || alphas[i] < 0 || alphas[i] > 1 ||
                i > 0 && (alphaTimes[i] <= alphaTimes[i - 1] || alphas[i] > alphas[i - 1]))
                throw new ArgumentException("Invalid Delivery/FirstRoom contactFx alpha curve.");
    }
    public float Alpha(double age)
    {
        if (age < 0 || age >= lifetime) return 0;
        for (int i = 1; i < alphaTimes.Length; i++)
            if (age <= alphaTimes[i]) return Mathf.Lerp(alphas[i - 1], alphas[i], (float)((age - alphaTimes[i - 1]) / (alphaTimes[i] - alphaTimes[i - 1])));
        return 0;
    }
}

[Serializable]
public sealed class DeliveryWalkClip
{
    public string[] sprites;
    public float[] starts;
    public float duration, minimumDistance;
    public void Validate()
    {
        if (sprites == null || starts == null || sprites.Length < 2 || sprites.Length != starts.Length || starts[0] != 0 ||
            !float.IsFinite(duration) || duration <= 0 || !float.IsFinite(minimumDistance) || minimumDistance <= 0)
            throw new ArgumentException("Invalid Delivery/FirstRoom walk clip.");
        for (int i = 0; i < starts.Length; i++)
            if (string.IsNullOrWhiteSpace(sprites[i]) || !float.IsFinite(starts[i]) || starts[i] >= duration || i > 0 && starts[i] <= starts[i - 1])
                throw new ArgumentException($"Invalid Delivery/FirstRoom walk frame {i}.");
    }
    public int Frame(double phase)
    {
        phase %= duration;
        if (phase + .000001 >= duration) return 0;
        int index = 0;
        while (index + 1 < starts.Length && phase + .000001 >= starts[index + 1]) index++;
        return index;
    }
}
