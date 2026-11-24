using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// ART-071 presentation only: never changes projectile positions, damage or input timing.
public sealed partial class DeliveryView
{
    private DeliveryMailPresentationSettings mailSettings;
    private Material mailEchoMaterial;
    private MaterialPropertyBlock mailEchoProperties;
    private DeliveryRun mailSource;
    private int mailGeneration;
    private long mailLastLaunch, mailAbsorbInstance;
    private DeliveryAttackLaunch mailResendEvent;
    private int mailResendHealth;
    private bool mailResendBodyCancelled;
    private double mailAbsorbAt = double.NegativeInfinity;
    private Vector2 mailAbsorbFrom, mailAbsorbDirection;
    private readonly Dictionary<string, Sprite> mailSprites = new();
    private readonly Dictionary<long, SpriteRenderer> mailOutgoing = new();
    private readonly Dictionary<long, MailFlightOrigin> mailFlightOrigins = new();
    private readonly List<MailEchoInstance> mailEchoInstances = new();
    private SpriteRenderer mailLip, mailFx, mailEcho, mailIntakeObject;
    private Sprite capturedMailSprite;
    private SpriteMask mailIntakeTailMask;
    private SortingGroup mailActorGroup;
    private readonly List<SpriteRenderer> mailOcclusion = new();
    private sealed class MailFlightOrigin { public double at; public Vector3 offset; }
    private sealed class MailEchoInstance
    {
        public SpriteRenderer visual;
        public DeliveryMailEchoClip clip;
        public double at;
    }

    public int RenderedMailBodyFrame { get; private set; } = -1;
    public string RenderedMailAction { get; private set; }
    public string RenderedApprovedMailFacing { get; private set; }
    public int RenderedApprovedMailFrame { get; private set; } = -1;
    public Vector3 RenderedMailSlot { get; private set; }
    public float RenderedMailAimDegrees { get; private set; }
    public long RenderedMailLaunchId { get; private set; }
    public string RenderedMailEchoSource { get; private set; }
    public int RenderedMailOutgoingCount => mailOutgoing.Count;
    public int MailPresentationGeneration => mailGeneration;
    public bool MailIntakeVisible => mailIntakeObject != null && mailIntakeObject.enabled;
    public bool MailEffectVisible => mailFx != null && mailFx.enabled;
    public bool MailEchoVisible => mailEchoInstances.Exists(echo => echo.visual != null && echo.visual.enabled);
    public int MailEchoActiveCount => mailEchoInstances.Count;
    public bool MailLipVisible => mailLip != null && mailLip.enabled;

    public string MailLayerSuppression { get; private set; }
    public Vector3 MailIntakeWorld => mailIntakeObject == null ? Vector3.zero : mailIntakeObject.transform.position;
    public Vector3 MailEffectWorld => mailFx == null ? Vector3.zero : mailFx.transform.position;
    public bool MailActorGroupingActive => mailActorGroup != null && mailActorGroup.enabled;
    public int MailWorldSortingOrder(SpriteRenderer renderer)
        => renderer != null && MailActorGroupingActive && renderer.transform.IsChildOf(mailActorGroup.transform)
            ? mailActorGroup.sortingOrder : renderer == null ? 0 : renderer.sortingOrder;

    private void InitializeMailPresentation()
    {
        mailSettings = DeliveryMailPresentationSettings.Load();
        if (!string.IsNullOrEmpty(mailSettings.echoShader))
        {
            var shader = Resources.Load<Shader>(mailSettings.echoShader);
            if (shader == null) throw new ArgumentException("Missing echo shader: " + mailSettings.echoShader);
            mailEchoMaterial = new Material(shader);
            mailEchoProperties = new MaterialPropertyBlock();
            mailEchoMaterial.SetColor("_NeonColor", mailSettings.echoNeonColor);
            mailEchoMaterial.SetFloat("_NeonMix", mailSettings.echoNeonMix);
            mailEchoMaterial.SetFloat("_Minimum", mailSettings.echoNeonMinimum);
            mailEchoMaterial.SetFloat("_Rim", mailSettings.echoNeonRim);
            generatedWarningAssets.Add(mailEchoMaterial);
        }
        if (!string.IsNullOrEmpty(mailSettings.capturedMailSprite))
            capturedMailSprite = LoadSprite(mailSettings.capturedMailSprite);
        CacheMailSprites(mailSettings.absorb.sprites); CacheMailSprites(mailSettings.absorb.lips);
        if (!string.IsNullOrEmpty(mailSettings.absorb.intakeTailGate))
            CacheMailSprites(new[] { mailSettings.absorb.intakeTailGate });
        CacheMailSprites(mailSettings.resend.sprites); CacheMailSprites(mailSettings.resend.lips);
        foreach (var facing in mailSettings.approvedHorizontal ?? Array.Empty<DeliveryApprovedMailFacing>())
        { CacheMailSprites(facing.absorb.sprites); CacheMailSprites(facing.resend.sprites); }
        CacheMailSprites(mailSettings.intake.sprites); CacheMailSprites(mailSettings.release.sprites);
        foreach (var echo in mailSettings.echoes) CacheMailSprites(echo.sprites);
        BuildMailboxAudio();
    }

    private void CacheMailSprites(string[] paths)
    { foreach (string path in paths) if (!mailSprites.ContainsKey(path)) mailSprites.Add(path, LoadSprite(path)); }

    private void BindMailPresentation()
    {
        SyncMailboxAudio();
        if (ReferenceEquals(mailSource, Run) && (Run == null || mailGeneration == Run.Generation)) return;
        if (mailSource != null) mailSource.AttackLaunched -= OnMailAttackLaunch;
        ResetMailPresentation();
        mailSource = Run;
        mailGeneration = Run?.Generation ?? 0;
        if (mailSource != null) mailSource.AttackLaunched += OnMailAttackLaunch;
        // LastLaunch is deliberately not replayed when attaching to an existing run.
    }

    private void OnMailAttackLaunch(DeliveryAttackLaunch launch)
    {
        if (disposed || !ReferenceEquals(mailSource, Run) || launch.Generation != Run.Generation) return;
        if (mailGeneration != launch.Generation)
        { ResetMailPresentation(); mailGeneration = launch.Generation; }
        if (launch.Id <= mailLastLaunch) return;
        mailLastLaunch = launch.Id;
        if (!launch.IsResend || Run.State != DeliveryState.Battle) return;
        mailResendEvent = launch;
        mailResendHealth = Run.Health;
        mailResendBodyCancelled = false;
        RenderedMailLaunchId = launch.Id;
        SpawnMailEcho(launch);
        var launchClip = ApprovedMailClip(false, launch.Direction) ?? mailSettings.resend;
        Vector3 slot = MailSlotAt(launchClip, launchClip.immediateFrame,
            launch.Position, launchClip == mailSettings.resend && launch.Direction.x < 0);
        foreach (var shot in Run.ResentProjectiles)
            if (shot.Active && shot.SourceInstanceId == launch.SourceInstanceId && !mailFlightOrigins.ContainsKey(shot.Id))
                mailFlightOrigins.Add(shot.Id, new MailFlightOrigin { at = launch.At,
                    offset = slot - (Ground(shot.Position) + Vector3.up * mailSettings.projectileHeight) });
    }

    private bool MailPresentationBlocked => disposed || Run == null || Run.State != DeliveryState.Battle ||
        Run.NavigationOnly || BakeryIntroBlocked || CentralCombatInputBlocked || Bakery != null && BakeryGrowthBlocked ||
        ChapterStage != null && (chapterProduct.Blocked || ChapterStage.State != Delivery.ChapterStages.ChapterStageState.Fighting);

    private void RenderMailPresentation()
    {
        BindMailPresentation();
        if (mailSettings == null || world == null || PlayerSprite == null) return;
        RenderMailHudCopy();
        HideMailLayers();
        RenderedApprovedMailFacing = null; RenderedApprovedMailFrame = -1;
        ReleaseMailActorGroup();
        if (MailPresentationBlocked) { ResetMailPresentation(); return; }
        EnsureMailLayers();
        if (Run.Absorbing && Run.StoredAttack != null && mailAbsorbInstance != Run.StoredAttack.SourceInstanceId)
        {
            OnMailboxAbsorbed(Run.StoredAttack);
            mailAbsorbInstance = Run.StoredAttack.SourceInstanceId;
            mailAbsorbAt = Run.Time - Run.AbsorbProgress * Run.Config.absorbFlipSeconds;
            mailAbsorbFrom = Run.AbsorbOrigin;
            mailAbsorbDirection = Run.Forward;
        }
        bool absorbing = Run.Absorbing && Run.Flipping && mailAbsorbInstance != 0;
        double absorbAge = Run.Time - mailAbsorbAt;
        double resendAge = mailResendEvent == null ? double.PositiveInfinity : Run.Time - mailResendEvent.At;
        if (mailResendEvent != null && (Run.Dodging || !Run.Resending || Run.Health < mailResendHealth)) mailResendBodyCancelled = true;
        bool resending = !mailResendBodyCancelled && Run.Resending && mailResendEvent != null && resendAge >= 0 &&
            resendAge < mailSettings.resend.duration - mailSettings.resend.immediateOffset;
        if (absorbing || resending)
        {
            double age = absorbing ? absorbAge : resendAge;
            Vector2 direction = absorbing ? mailAbsorbDirection : mailResendEvent.Direction;
            var approved = ApprovedMailClip(absorbing, direction);
            var clip = approved ?? (absorbing ? mailSettings.absorb : mailSettings.resend);
            int frame = MailFrame(clip.starts, (float)age + clip.immediateOffset);
            bool flipped = approved == null && direction.x < 0;
            // Undo the legacy absorption spin/lift; the new art is grounded at the real moving foot root.
            PlayerSprite.transform.SetPositionAndRotation(Ground(Run.PlayerPosition), ViewCamera.transform.rotation);
            PlayerSprite.sprite = mailSprites[clip.sprites[frame]];
            PlayerSprite.flipX = flipped;
            PlayerSprite.color = Color.white;
            GroupMailActorLayers();
            RenderedMailBodyFrame = frame;
            RenderedMailAction = absorbing ? "absorb" : "resend";
            RenderedMailSlot = MailSlotAt(clip, frame, Run.PlayerPosition, flipped);
            if (approved != null)
            { RenderedApprovedMailFacing = direction.x < 0 ? "left" : "right"; RenderedApprovedMailFrame = frame; }
            else
            {
            mailLip.sprite = mailSprites[clip.lips[frame]];
            mailLip.flipX = flipped;
            mailLip.transform.SetPositionAndRotation(PlayerSprite.transform.position + ViewCamera.transform.forward * mailSettings.layerDepthOffset * 2, PlayerSprite.transform.rotation);
            mailLip.transform.localScale = PlayerSprite.transform.localScale;
            mailLip.sortingOrder = PlayerSprite.sortingOrder + mailSettings.mailLipInternalOffset;
            mailLip.enabled = true;
            }
            var effect = absorbing ? mailSettings.intake : mailSettings.release;
            Vector3 aim = absorbing ? Ground(mailAbsorbFrom) + Vector3.up * mailSettings.projectileHeight - RenderedMailSlot : Ground(direction);
            RenderMailFx(effect, (float)age, aim);
            if (absorbing)
            {
                if (approved == null) ClipMailIntakeTail(clip, frame);
                RenderMailIntake((float)age);
            }
        }
        // Keep legacy absorption art hidden even after the shorter immediate clip has reached its guard pose.
        if (absorbMail != null) absorbMail.enabled = false;
        RenderMailEchoes();
        RenderMailProjectiles();
        RespectMailOcclusion();
    }

    private void RenderMailHudCopy()
    {
        if (Run == null) return;
        if (Run.StoredAttack?.SourceKind == "projectile")
        {
            bool waitingRelease = !Run.CanSpecial || specialPressed;
            envelope.text = Run.Absorbing ? mailSettings.projectileAbsorbedHeld :
                waitingRelease ? config.releaseSpecial : mailSettings.projectileHeld;
        }
        if (Warehouse == null) return;
        var enemy = Run.Enemies.Find(value => value.Health > 0);
        if (Run.Envelope || Run.Absorbing || Run.Resending || Run.AbsorbAvailable || enemy?.Profile == null) return;
        var definition = enemy.Attack?.Definition;
        if (definition == null && enemy.Profile.pattern?.Length > 0)
            definition = Run.Config.FindAttack(enemy.Profile.pattern[enemy.Pattern % enemy.Profile.pattern.Length]);
        if (definition?.kind != "projectile") return;
        if (definition.absorbable) phaseLabel.text = mailSettings.projectileWarning;
        else if (!string.IsNullOrEmpty(enemy.Profile.warningText)) phaseLabel.text = enemy.Profile.warningText;
    }

    private void EnsureMailLayers()
    {
        if (mailLip != null) return;
        mailLip = Sprite("Mail slot lip", null, 0, true);
        mailFx = Sprite("Mail intake release", null, 0, true);
        mailIntakeObject = Sprite("Mail captured attack", capturedMailSprite ?? groundSquare, 0, true);
        HideMailLayers();
    }

    private Vector3 MailSlotAt(DeliveryMailBodyClip clip, int frame, Vector2 rootPosition, bool flipped)
    {
        Vector2 anchor = clip.slotLocal[frame];
        if (flipped) anchor.x = -anchor.x;
        return Ground(rootPosition) + ViewCamera.transform.rotation * new Vector3(anchor.x, anchor.y, 0) * config.playerScale;
    }

    private DeliveryMailBodyClip ApprovedMailClip(bool absorbing, Vector2 direction)
    {
        if (!IsApprovedLemHorizontal(direction)) return null;
        var facing = Array.Find(mailSettings.approvedHorizontal ?? Array.Empty<DeliveryApprovedMailFacing>(),
            value => value.id == (direction.x < 0 ? "left" : "right"));
        return facing == null ? null : absorbing ? facing.absorb : facing.resend;
    }

    private float MailScreenAngle(Vector3 direction)
    {
        Vector3 from = ViewCamera.WorldToScreenPoint(RenderedMailSlot);
        Vector3 to = ViewCamera.WorldToScreenPoint(RenderedMailSlot + direction);
        return Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg;
    }

    private void RenderMailFx(DeliveryMailFxClip clip, float age, Vector3 aim)
    {
        if (age < 0 || age >= clip.duration) return;
        mailFx.sprite = mailSprites[clip.sprites[MailFrame(clip.starts, age)]];
        RenderedMailAimDegrees = MailScreenAngle(aim);
        mailFx.transform.SetPositionAndRotation(RenderedMailSlot + ViewCamera.transform.forward * mailSettings.layerDepthOffset,
            ViewCamera.transform.rotation * Quaternion.Euler(0, 0, RenderedMailAimDegrees));
        mailFx.transform.localScale = Vector3.one * (clip.scale * config.playerScale);
        mailFx.sortingOrder = PlayerSprite.sortingOrder + mailSettings.mailFxInternalOffset;
        mailFx.color = Color.white;
        mailFx.enabled = true;
    }

    private void RenderMailIntake(float age)
    {
        if (age < 0 || age >= mailSettings.intakeTravelSeconds) return;
        float t = Mathf.Clamp01(age / mailSettings.intakeTravelSeconds);
        mailIntakeObject.transform.position = Vector3.Lerp(Ground(mailAbsorbFrom) + Vector3.up * mailSettings.projectileHeight, RenderedMailSlot, t);
        mailIntakeObject.transform.rotation = ViewCamera.transform.rotation;
        Vector3 spriteSize = mailIntakeObject.sprite.bounds.size;
        mailIntakeObject.transform.localScale = new Vector3(
            mailSettings.projectileSize.x / spriteSize.x, mailSettings.projectileSize.y / spriteSize.y, 1) * (1 - t);
        mailIntakeObject.color = capturedMailSprite == null ? mailSettings.incomingPurpleColor : Color.white;
        float intakeDepth = Mathf.Lerp(mailAbsorbFrom.y, Run.PlayerPosition.y, t);
        mailIntakeObject.sortingOrder = ActorSortingOrder(intakeDepth) + mailSettings.layerSortingOffset;
        mailIntakeObject.enabled = true;
    }

    private void ClipMailIntakeTail(DeliveryMailBodyClip clip, int frame)
    {
        if (!mailFx.enabled || string.IsNullOrEmpty(clip.intakeTailGate) || frame < clip.intakeTailFrame) return;
        if (frame > clip.intakeTailFrame)
        {
            mailFx.enabled = false;
            return;
        }
        if (mailIntakeTailMask == null)
        {
            var maskObject = new GameObject("Mail intake slot mask");
            maskObject.transform.SetParent(mailActorGroup.transform, false);
            mailIntakeTailMask = maskObject.AddComponent<SpriteMask>();
            mailIntakeTailMask.sprite = mailSprites[clip.intakeTailGate];
        }
        mailIntakeTailMask.transform.SetPositionAndRotation(PlayerSprite.transform.position, PlayerSprite.transform.rotation);
        var scale = PlayerSprite.transform.localScale;
        if (PlayerSprite.flipX) scale.x = -scale.x;
        mailIntakeTailMask.transform.localScale = scale;
        mailIntakeTailMask.enabled = true;
        mailFx.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
    }

    private void SpawnMailEcho(DeliveryAttackLaunch launch)
    {
        if (mailSettings == null || world == null || ViewCamera == null) return;
        foreach (var echo in mailSettings.echoes)
        {
            if (echo.sourceSilhouetteId != launch.SourceSilhouetteId) continue;
            // Snapshot the launch pose once. Echoes never join the moving actor's SortingGroup.
            bool flipped = launch.Direction.x < 0;
            Vector2 offset = echo.offsetLocal;
            if (flipped) offset.x = -offset.x;
            mailEcho = Sprite("Mail source echo " + launch.Id, mailSprites[echo.sprites[0]], 0, true);
            if (mailEchoMaterial != null) mailEcho.sharedMaterial = mailEchoMaterial;
            SetMailEchoSprite(mailEcho, mailEcho.sprite);
            mailEcho.transform.SetPositionAndRotation(Ground(launch.Position) +
                ViewCamera.transform.rotation * new Vector3(offset.x, offset.y, 0) * config.playerScale +
                ViewCamera.transform.forward * mailSettings.echoDepthOffset, ViewCamera.transform.rotation);
            mailEcho.transform.localScale = Vector3.one * (echo.scale * config.playerScale);
            mailEcho.flipX = flipped;
            mailEcho.sortingOrder = ActorSortingOrder(launch.Position.y) + mailSettings.echoSortingOffset;
            Color color = mailEchoMaterial == null ? echo.tint : Color.white;
            mailEcho.color = new Color(color.r, color.g, color.b, echo.alphas[0]);
            mailEcho.enabled = true;
            mailEchoInstances.Add(new MailEchoInstance { visual = mailEcho, clip = echo, at = launch.At });
            RenderedMailEchoSource = echo.sourceSilhouetteId;
            return;
        }
    }

    private void RenderMailEchoes()
    {
        for (int i = mailEchoInstances.Count - 1; i >= 0; i--)
        {
            var echo = mailEchoInstances[i];
            double age = Run.Time - echo.at;
            if (echo.visual == null || age < 0 || age >= echo.clip.duration)
            {
                if (echo.visual != null) { echo.visual.enabled = false; Destroy(echo.visual.gameObject); }
                mailEchoInstances.RemoveAt(i);
                continue;
            }
            int phase = MailFrame(echo.clip.starts, (float)age);
            SetMailEchoSprite(echo.visual, mailSprites[echo.clip.sprites[echo.clip.sprites.Length == 1 ? 0 : phase]]);
            Color color = mailEchoMaterial == null ? echo.clip.tint : Color.white;
            echo.visual.color = new Color(color.r, color.g, color.b, echo.clip.alphas[phase]);
            echo.visual.enabled = true;
        }
        mailEcho = mailEchoInstances.Count == 0 ? null : mailEchoInstances[mailEchoInstances.Count - 1].visual;
        RenderedMailEchoSource = mailEchoInstances.Count == 0 ? null : mailEchoInstances[mailEchoInstances.Count - 1].clip.sourceSilhouetteId;
    }

    private void SetMailEchoSprite(SpriteRenderer renderer, Sprite sprite)
    {
        if (mailEchoMaterial == null) { renderer.sprite = sprite; return; }
        renderer.GetPropertyBlock(mailEchoProperties);
        Vector4 existing = mailEchoProperties.GetVector("_SpriteUVRect");
        if (renderer.sprite == sprite && existing.z > existing.x && existing.w > existing.y)
        { mailEchoProperties.Clear(); return; }
        renderer.sprite = sprite;
        Vector2 min = Vector2.one, max = Vector2.zero;
        foreach (var uv in sprite.uv) { min = Vector2.Min(min, uv); max = Vector2.Max(max, uv); }
        // Clamp neighbour taps to this sprite, including packed atlas subrects.
        mailEchoProperties.SetVector("_SpriteUVRect", new Vector4(min.x, min.y, max.x, max.y));
        renderer.SetPropertyBlock(mailEchoProperties);
        mailEchoProperties.Clear();
    }

    private void RenderMailProjectiles()
    {
        foreach (var shot in Run.Projectiles)
            if (shot.Active && projectileViews.TryGetValue(shot.Id, out var visual))
            {
                visual.color = shot.Attack.Definition.absorbable ? mailSettings.incomingPurpleColor : mailSettings.incomingRedColor;
                visual.transform.rotation = ViewCamera.transform.rotation;
                visual.sortingOrder = 100 - Mathf.RoundToInt(shot.Position.y * 10);
                combatVfx96?.TryApplyIncoming(visual,shot.Attack.Definition.id,new Vector3(shot.Velocity.x,0,shot.Velocity.y));
            }
        var stale = new HashSet<long>(mailOutgoing.Keys);
        foreach (var shot in Run.ResentProjectiles)
        {
            if (!shot.Active) continue;
            stale.Remove(shot.Id);
            if (!mailOutgoing.TryGetValue(shot.Id, out var visual))
            { visual = Sprite("Resent seal projectile", groundSquare, 0, true); mailOutgoing.Add(shot.Id, visual); }
            Vector3 point = Ground(shot.Position) + Vector3.up * mailSettings.projectileHeight;
            if (mailFlightOrigins.TryGetValue(shot.Id, out var origin))
                point += origin.offset * (1 - Mathf.Clamp01((float)(Run.Time - origin.at) / mailSettings.transitionSeconds));
            visual.transform.SetPositionAndRotation(point, ViewCamera.transform.rotation);
            visual.transform.localScale = new Vector3(mailSettings.projectileSize.x, mailSettings.projectileSize.y, 1);
            visual.color = mailSettings.outgoingColor;
            visual.sortingOrder = ActorSortingOrder(shot.Position.y);
            combatVfx96?.TryApplyOutgoing(visual,shot.Definition.id,shot.SourceSilhouetteId,new Vector3(shot.Velocity.x,0,shot.Velocity.y));
        }
        foreach (long id in stale)
        { mailOutgoing[id].enabled = false; Destroy(mailOutgoing[id].gameObject); mailOutgoing.Remove(id); mailFlightOrigins.Remove(id); }
    }

    private void RespectMailOcclusion()
    {
        // The group as a whole retains the actor's world order. Child offsets cannot cross other actors/walls.
        if (MailActorGroupingActive) return;
        if (mailSettings.layerSortingOffset <= 0) return;
        mailOcclusion.Clear(); world.GetComponentsInChildren(false, mailOcclusion);
        foreach (var blocker in mailOcclusion)
        {
            if (blocker == null || !blocker.enabled || blocker == PlayerSprite || blocker == playerShadow ||
                blocker == resendPreview || blocker == absorbMail || blocker == mailLip || blocker == mailFx ||
                mailEchoInstances.Exists(echo => echo.visual == blocker) || blocker == mailIntakeObject || projectileViews.ContainsValue(blocker) || mailOutgoing.ContainsValue(blocker) ||
                blocker.sortingLayerID != PlayerSprite.sortingLayerID || blocker.sortingOrder < PlayerSprite.sortingOrder ||
                blocker.sortingOrder > PlayerSprite.sortingOrder + mailSettings.layerSortingOffset) continue;
            if (mailFx.enabled && blocker.bounds.Intersects(mailFx.bounds) || mailLip.enabled && blocker.bounds.Intersects(mailLip.bounds))
            {
                mailFx.enabled = mailLip.enabled = false;
                MailLayerSuppression = blocker.name;
                break;
            }
        }
    }

    private static int MailFrame(float[] starts, float elapsed)
    { int index = 0; while (index + 1 < starts.Length && starts[index + 1] <= elapsed) index++; return index; }

    private void HideMailLayers()
    {
        if (mailLip != null) mailLip.enabled = false;
        if (mailFx != null)
        {
            mailFx.enabled = false;
            mailFx.maskInteraction = SpriteMaskInteraction.None;
        }
        if (mailIntakeTailMask != null) mailIntakeTailMask.enabled = false;
        if (mailIntakeObject != null) mailIntakeObject.enabled = false;
        RenderedMailBodyFrame = -1; RenderedMailAction = null; MailLayerSuppression = null;
    }

    private void ResetMailPresentation()
    {
        HideMailLayers();
        ReleaseMailActorGroup();
        foreach (var echo in mailEchoInstances)
            if (echo.visual != null) { echo.visual.enabled = false; Destroy(echo.visual.gameObject); }
        mailEchoInstances.Clear(); mailEcho = null; RenderedMailEchoSource = null;
        foreach (var visual in mailOutgoing.Values)
            if (visual != null) { visual.enabled = false; Destroy(visual.gameObject); }
        mailOutgoing.Clear(); mailFlightOrigins.Clear();
        mailLastLaunch = mailAbsorbInstance = 0;
        mailResendEvent = null; mailResendBodyCancelled = false; mailResendHealth = 0; mailAbsorbAt = double.NegativeInfinity;
        RenderedMailLaunchId = 0;
    }

    private void DisposeMailPresentation()
    {
        DisposeMailboxAudio();
        if (mailSource != null) mailSource.AttackLaunched -= OnMailAttackLaunch;
        ResetMailPresentation(); mailSource = null;
        foreach (var visual in new[] { mailLip, mailFx, mailIntakeObject }) if (visual != null) Destroy(visual.gameObject);
        mailLip = mailFx = mailEcho = mailIntakeObject = null;
        if (mailActorGroup != null) Destroy(mailActorGroup.gameObject);
        mailActorGroup = null;
        mailIntakeTailMask = null;
        mailSprites.Clear();
    }

    private void GroupMailActorLayers()
    {
        if (mailActorGroup == null)
        {
            var groupObject = new GameObject("Mail actor layers");
            groupObject.transform.SetParent(world, false);
            mailActorGroup = groupObject.AddComponent<SortingGroup>();
        }
        // Preserve the body's original Center sort point for equal-order external sprites.
        // Move only the empty root before adopting the body, never move an already-parented body with it.
        ReleaseMailActorGroup();
        mailActorGroup.transform.position = PlayerSprite.bounds.center;
        mailActorGroup.sortingLayerID = PlayerSprite.sortingLayerID;
        mailActorGroup.sortingOrder = PlayerSprite.sortingOrder;
        mailActorGroup.enabled = true;
        PlayerSprite.transform.SetParent(mailActorGroup.transform, true);
        mailFx.transform.SetParent(mailActorGroup.transform, true);
        mailLip.transform.SetParent(mailActorGroup.transform, true);
    }

    private void ReleaseMailActorGroup()
    {
        if (mailActorGroup == null) return;
        foreach (var renderer in new[] { PlayerSprite, mailFx, mailLip })
            if (renderer != null && renderer.transform.parent == mailActorGroup.transform)
                renderer.transform.SetParent(world, true);
        mailActorGroup.enabled = false;
    }
}
