using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    private sealed class EnemyHealthVisual { public VisualElement track, fill, reservoir; public Label nameplate; }
    private sealed class DamageNumberVisual { public DeliveryDamageHit hit; public Label label; public double started; public float spread, lift, stack; }
    private sealed class HitFlashVisual { public SpriteRenderer sprite; public double until; }
    private DeliveryHitFeedbackSettings hitSettings;
    private readonly DeliveryHitFeedbackClock hitClock = new();
    private readonly Dictionary<int, EnemyHealthVisual> enemyHealthBars = new();
    private readonly List<EnemyHealthVisual> enemyHealthLayout = new();
    private readonly List<Rect> enemyHealthOccupied = new();
    private readonly List<DamageNumberVisual> damageNumbers = new();
    private readonly Dictionary<int, HitFlashVisual> hitFlashes = new();
    private readonly HashSet<(DeliveryDamageKind kind, int attack)> hitSoundGroups = new();
    private VisualElement hitLayer;
    private DeliveryRun hitSource;
    private int hitGeneration;
    private long lastPresentedHit;
    private bool skipHitHistory;
    private Material hitFlashMaterial;
    private AudioSource enemyHitAudio;
    private AudioClip enemyHitClip;
    private Texture2D damagePlateArt;
    public int RenderedEnemyHealthBars => enemyHealthBars.Count;
    public int RenderedDamageNumbers => damageNumbers.Count;
    public int RenderedHitFlashes => hitFlashes.Count;
    public float HitFeedbackScale => hitClock.Scale;
    public int HitSoundRequests { get; private set; }
    public int HitSoundPlays { get; private set; }
    public event Action<DeliveryDamageHit> EnemyHitPresented;

    private void BuildHitFeedback()
    {
        hitSettings = DeliveryHitFeedbackSettings.Load();
        var style = Resources.Load<StyleSheet>(hitSettings.styleResource);
        var shader = Resources.Load<Shader>(hitSettings.flashShaderResource);
        if (style == null || shader == null || !shader.isSupported) throw new ArgumentException("Missing/unsupported hit feedback style or shader.");
        root.styleSheets.Add(style);
        damagePlateArt = Resources.Load<Texture2D>(hitSettings.damagePlateResource);
        if (damagePlateArt == null) throw new ArgumentException("Missing configured damage feedback UI art.");
        hitLayer = new VisualElement { name = "deliveryEnemyFeedback", pickingMode = PickingMode.Ignore };
        hitLayer.AddToClassList("enemy-feedback-layer"); root.Insert(0, hitLayer);
        hitFlashMaterial = new Material(shader);
        enemyHitAudio = gameObject.AddComponent<AudioSource>(); enemyHitAudio.playOnAwake = false; enemyHitAudio.spatialBlend = 0;
        if (!string.IsNullOrEmpty(hitSettings.hitClipResource))
        {
            enemyHitClip = Resources.Load<AudioClip>(hitSettings.hitClipResource);
            if (enemyHitClip == null) throw new ArgumentException("Missing configured enemy hit AudioClip: " + hitSettings.hitClipResource);
        }
    }
    private DeliveryRun HitContext()
    {
        if (Warehouse != null && Warehouse.Region.Status == DeliveryRegionStatus.Exploring &&
            Warehouse.Adapter.Battle?.State == DeliveryState.Won && Warehouse.Adapter.Token.Equals(Warehouse.Region.CurrentToken))
            return Warehouse.Adapter.Battle;
        return Run;
    }
    private void SyncHitFeedback()
    {
        if (hitSettings == null) return;
        var source = HitContext();
        if (!ReferenceEquals(source, hitSource) || source.Generation != hitGeneration)
        {
            bool skip = skipHitHistory;
            ClearHitFeedback(); hitSource = source; hitGeneration = source.Generation;
            if (skip && source.DamageHits.Count > 0)
            {
                lastPresentedHit = source.DamageHits[^1].Id;
                foreach (var prior in source.DamageHits)
                    if (prior.ActualHpDamage > 0) hitSoundGroups.Add((prior.Kind, prior.AttackId));
            }
            skipHitHistory = false;
        }
        if (source.State == DeliveryState.Closed || source.State == DeliveryState.Delivered || source.State == DeliveryState.Failed)
        { ClearHitFeedback(); hitSource = source; hitGeneration = source.Generation; return; }
        int sounds = 0;
        foreach (var hit in source.DamageHits)
        {
            if (hit.Generation != hitGeneration || hit.Id <= lastPresentedHit) continue;
            lastPresentedHit = hit.Id;
            hitClock.Trigger(hitSettings.slowSeconds, hitSettings.slowScale);
            if (hit.ActualHpDamage > 0) AddDamageNumber(hit);
            FlashEnemy(hit);
            if (hit.ActualHpDamage > 0 && hitSoundGroups.Add((hit.Kind, hit.AttackId)))
            {
                HitSoundRequests++;
                if (enemyHitClip != null && hitSettings.hitVolume > 0 && sounds < hitSettings.maximumSoundsPerRender)
                { enemyHitAudio.PlayOneShot(enemyHitClip, hitSettings.hitVolume); sounds++; HitSoundPlays++; }
            }
            EnemyHitPresented?.Invoke(hit);
        }
    }

    private void CarryRoomClearHitFeedback(DeliveryRun navigation)
    {
        if (!ReferenceEquals(hitSource, Run)) return;
        // The view is still in the same room. Keep the last-hit visuals and their real-time clock.
        hitSource = navigation;
        hitGeneration = navigation.Generation;
        lastPresentedHit = 0;
        hitSoundGroups.Clear();
    }
    private void AddDamageNumber(DeliveryDamageHit hit)
    {
        if (damageNumbers.Count >= hitSettings.maximumNumbers)
        { damageNumbers[0].label.RemoveFromHierarchy(); damageNumbers.RemoveAt(0); }
        string value = string.Format(CultureInfo.InvariantCulture, hitSettings.damageFormat, hit.ActualHpDamage);
        var label = new Label(value) { name = "deliveryDamage-" + hit.Id, pickingMode = PickingMode.Ignore, userData = hit };
        label.AddToClassList("enemy-damage-number"); label.style.fontSize = hitSettings.damageFontSize;
        label.style.backgroundImage = new StyleBackground(damagePlateArt);
        hitLayer.Add(label);
        label.style.width = Mathf.Max(hitSettings.damageMinimumWidth,
            hitSettings.damageFontSize * value.Length + hitSettings.damagePadding * 2);
        label.style.height = hitSettings.damageHeight;
        float spread = ((hit.Id - 1) % hitSettings.spreadSlots - (hitSettings.spreadSlots - 1) * .5f) * hitSettings.damageSpread;
        var target = hitSource.Enemies.Find(enemy => enemy.Id == hit.EnemyId);
        float head = target == null ? hitSource.Config.signalLift :
            WarningPose(target)?.signalLift ?? target.Profile?.signalLift ?? hitSource.Config.signalLift;
        int stack = damageNumbers.FindAll(number => number.hit.EnemyId == hit.EnemyId).Count % hitSettings.spreadSlots;
        damageNumbers.Add(new DamageNumberVisual { hit = hit, label = label, started = hitClock.Time, spread = spread,
            lift = head + hitSettings.damageLift, stack = stack * hitSettings.damageStackSpacing });
    }
    private void FlashEnemy(DeliveryDamageHit hit)
    {
        var target = hitSource.Enemies.Find(enemy => enemy.Id == hit.EnemyId);
        if (target == null) return;
        if (!hitFlashes.TryGetValue(hit.EnemyId, out var flash))
        {
            var sprite = Sprite("Enemy hit flash " + hit.EnemyId, LoadSprite(target.Profile?.sprite ?? hitSource.Config.enemySprite),
                100 - Mathf.RoundToInt(hit.Position.y * 10) + hitSettings.flashSortingOffset, true);
            sprite.sharedMaterial = hitFlashMaterial;
            hitFlashes.Add(hit.EnemyId, flash = new HitFlashVisual { sprite = sprite });
        }
        flash.sprite.transform.position = Ground(hit.Position);
        flash.sprite.transform.localScale = Vector3.one * (target.Profile?.scale ?? hitSource.Config.enemyScale);
        flash.sprite.flipX = target.Position.x > Run.PlayerPosition.x;
        flash.until = hitClock.Time + hitSettings.flashSeconds;
    }
    private float HitSimulationDelta()
    {
        if (hitSettings == null) return Time.deltaTime;
        SyncHitFeedback();
        float combatDelta = hitClock.Advance(Time.deltaTime, Time.unscaledDeltaTime, Time.timeScale <= 0 || CentralCombatInputBlocked);
        return Run.NavigationOnly ? Time.deltaTime : combatDelta;
    }
    private void RenderHitFeedback()
    {
        if (hitSettings == null) return;
        var stale = new List<int>(enemyHealthBars.Keys);
        if (!Run.NavigationOnly && Run.State == DeliveryState.Battle)
            foreach (var enemy in Run.Enemies)
            {
                if (enemy.Health <= 0 || !enemies.TryGetValue(enemy.Id, out var body)) continue;
                stale.Remove(enemy.Id);
                if (!enemyHealthBars.TryGetValue(enemy.Id, out var bar))
                {
                    var track = new VisualElement { name = "deliveryEnemyHealth-" + enemy.Id, pickingMode = PickingMode.Ignore };
                    track.AddToClassList("enemy-health-track");
                    DeliveryUiKit.Apply(track,CombatHudArt+"enemy-hp-underlay");
                    var nameplate = new Label(enemy.Profile?.displayName ?? Run.Config.patrolName)
                    {
                        name="deliveryEnemyHealthName-"+enemy.Id,
                        pickingMode=PickingMode.Ignore
                    };
                    nameplate.AddToClassList("ux29-enemy-name");
                    DeliveryUiKit.Apply(nameplate,CombatHudArt+"enemy-nameplate");
                    track.Add(nameplate);
                    var reservoir = new VisualElement { pickingMode = PickingMode.Ignore };
                    reservoir.AddToClassList("enemy-health-reservoir");
                    var fill = new VisualElement { name = "deliveryEnemyHealthFill-" + enemy.Id, pickingMode = PickingMode.Ignore };
                    fill.AddToClassList("enemy-health-fill");
                    DeliveryUiKit.Apply(fill,CombatHudArt+"enemy-hp-fill");
                    reservoir.Add(fill); track.Add(reservoir);
                    var frame = new VisualElement { pickingMode = PickingMode.Ignore };
                    frame.AddToClassList("enemy-health-frame");
                    DeliveryUiKit.Apply(frame,CombatHudArt+"enemy-hp-frame");
                    track.Insert(0,frame); hitLayer.Add(track);
                    enemyHealthBars.Add(enemy.Id, bar = new EnemyHealthVisual { track = track, fill = fill, reservoir = reservoir, nameplate = nameplate });
                }
                float width = hitSettings.healthWidth * combatHudScale;
                float height = Mathf.Max(hitSettings.healthHeight * combatHudScale, hitSettings.healthMinimumHeight);
                float nameHeight = Mathf.Max(27 * combatHudScale, hitSettings.nameMinimumHeight);
                bar.track.style.width = width;
                bar.track.style.height = height;
                bar.nameplate.style.height = nameHeight;
                bar.nameplate.style.fontSize = Mathf.Max(15 * combatHudScale, hitSettings.nameMinimumFontSize);
                bar.reservoir.style.left = bar.reservoir.style.right = hitSettings.healthInsetX * combatHudScale;
                bar.reservoir.style.top = bar.reservoir.style.bottom = hitSettings.healthInsetY * combatHudScale;
                bar.track.userData = new Vector2(enemy.Health, enemy.MaxHealth);
                bar.fill.style.width = Length.Percent(Mathf.Clamp01((float)enemy.Health / enemy.MaxHealth) * 100);
                float head = WarningPose(enemy)?.signalLift ?? enemy.Profile?.signalLift ?? Run.Config.signalLift;
                Vector2 point = ProjectSignal(Ground(enemy.Position) + ViewCamera.transform.up * (head + hitSettings.healthLift));
                bar.track.style.display = combatHudViewport.Contains(point) ? DisplayStyle.Flex : DisplayStyle.None;
                bar.track.style.left = Mathf.Clamp(point.x - width * .5f, combatHudViewport.xMin,
                    Mathf.Max(combatHudViewport.xMin, combatHudViewport.xMax - width));
                bar.track.style.top = Mathf.Clamp(point.y - height, combatHudViewport.yMin + nameHeight,
                    Mathf.Max(combatHudViewport.yMin + nameHeight, combatHudViewport.yMax - height));
            }
        foreach (int id in stale) { enemyHealthBars[id].track.RemoveFromHierarchy(); enemyHealthBars.Remove(id); }
        LayoutEnemyHealthBars();
        for (int i = damageNumbers.Count - 1; i >= 0; i--)
        {
            var number = damageNumbers[i]; double age = hitClock.Time - number.started;
            if (age >= hitSettings.damageLifetime) { number.label.RemoveFromHierarchy(); damageNumbers.RemoveAt(i); continue; }
            Vector2 point = ProjectSignal(Ground(number.hit.Position) + ViewCamera.transform.up * number.lift);
            number.label.style.left = point.x + number.spread - number.label.style.width.value.value * .5f;
            number.label.style.top = point.y - hitSettings.damageHeight - (float)age * hitSettings.damageRise - number.stack;
            number.label.style.opacity = 1 - (float)(age / hitSettings.damageLifetime);
        }
        foreach (int id in new List<int>(hitFlashes.Keys))
        {
            var flash = hitFlashes[id];
            if (hitClock.Time >= flash.until) { flash.sprite.enabled = false; Destroy(flash.sprite.gameObject); hitFlashes.Remove(id); continue; }
            if (ReferenceEquals(hitSource, Run) && enemies.TryGetValue(id, out var body))
            {
                flash.sprite.sprite = body.body.sprite; flash.sprite.flipX = body.body.flipX;
                flash.sprite.transform.SetPositionAndRotation(body.body.transform.position, body.body.transform.rotation);
                flash.sprite.transform.localScale = body.body.transform.localScale;
                flash.sprite.sortingOrder = body.body.sortingOrder + hitSettings.flashSortingOffset;
            }
        }
    }
    private void LayoutEnemyHealthBars()
    {
        enemyHealthLayout.Clear(); enemyHealthOccupied.Clear();
        foreach (var bar in enemyHealthBars.Values)
            if (bar.track.style.display.value != DisplayStyle.None) enemyHealthLayout.Add(bar);
        // Preserve head anchors where possible; separate complete name+HP rectangles, not just fills.
        enemyHealthLayout.Sort((a, b) => b.track.style.top.value.value.CompareTo(a.track.style.top.value.value));
        foreach (var bar in enemyHealthLayout)
        {
            float nameHeight = bar.nameplate.style.height.value.value;
            var rect = new Rect(bar.track.style.left.value.value, bar.track.style.top.value.value - nameHeight,
                bar.track.style.width.value.value, bar.track.style.height.value.value + nameHeight);
            float bestY = rect.y, bestDistance = float.PositiveInfinity;
            Consider(rect.y);
            if (float.IsPositiveInfinity(bestDistance))
                foreach (var occupied in enemyHealthOccupied)
                {
                    Consider(occupied.yMin - hitSettings.healthLayoutGap - rect.height);
                    Consider(occupied.yMax + hitSettings.healthLayoutGap);
                }
            rect.y = bestY;
            bar.track.style.top = rect.y + nameHeight;
            enemyHealthOccupied.Add(rect);

            void Consider(float y)
            {
                if (y < combatHudViewport.yMin || y + rect.height > combatHudViewport.yMax) return;
                var candidate = new Rect(rect.x, y, rect.width, rect.height);
                foreach (var placed in enemyHealthOccupied) if (candidate.Overlaps(placed)) return;
                float distance = Mathf.Abs(y - rect.y);
                if (distance < bestDistance) { bestDistance = distance; bestY = y; }
            }
        }
    }

    private void ClearHitFeedback()
    {
        foreach (var bar in enemyHealthBars.Values) bar.track.RemoveFromHierarchy(); enemyHealthBars.Clear();
        enemyHealthLayout.Clear(); enemyHealthOccupied.Clear();
        foreach (var number in damageNumbers) number.label.RemoveFromHierarchy(); damageNumbers.Clear();
        foreach (var flash in hitFlashes.Values) { flash.sprite.enabled = false; Destroy(flash.sprite.gameObject); } hitFlashes.Clear();
        enemyHitAudio?.Stop(); hitClock.Reset(); hitSource = null; hitGeneration = 0; lastPresentedHit = 0;
        hitSoundGroups.Clear();
    }
    private void DisposeHitFeedback()
    {
        ClearHitFeedback();
        if (hitFlashMaterial != null) { Destroy(hitFlashMaterial); hitFlashMaterial = null; }
    }
    private void OnDisable()
    {
        DisposeMailboxAudio();
        if (hitSettings == null) return;
        ClearHitFeedback(); skipHitHistory = true;
    }
}
