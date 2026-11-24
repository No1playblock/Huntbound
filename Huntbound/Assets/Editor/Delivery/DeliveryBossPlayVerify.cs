using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

[InitializeOnLoad]
public static class DeliveryBossPlayVerify
{
    private const string Key = "INT043.BossPlay";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static DeliveryView view;
    private static VisualElement root;
    private static UIDocument owner;
    private static RenderTexture target;
    private static int frame, checks, entryHealth, bossAbsorbs, bossResends;
    private static Vector2 entryPosition;
    private static long inputId;
    private static string evidence;
    private static DeliveryEnemy boss;

    static DeliveryBossPlayVerify() { if (SessionState.GetBool(Key, false)) EditorApplication.update += Sample; }
    public static void Run()
    {
        DeliveryPlayTestProfile.Prepare(Key);
        EditorSceneManager.OpenScene("Assets/Scenes/Hunt.unity");
        SessionState.SetBool(Key, true); EditorApplication.EnterPlaymode();
    }
    private static void Sample()
    {
        if (!EditorApplication.isPlaying) return;
        try
        {
            switch (++frame)
            {
                case 20:
                    Time.timeScale = 0;
                    evidence = Environment.GetEnvironmentVariable("DELIVERY_PLAY_EVIDENCE") ?? throw new InvalidOperationException("Set DELIVERY_PLAY_EVIDENCE explicitly.");
                    string taskRoot = Directory.GetParent(Application.dataPath).Parent.FullName.Replace('\\', '/').TrimEnd('/') + "/";
                    Check((Path.GetFullPath(evidence).Replace('\\', '/').TrimEnd('/') + "/").StartsWith(taskRoot, StringComparison.OrdinalIgnoreCase), "boss captures are isolated under the current verification task.");
                    Directory.CreateDirectory(evidence);
                    owner = UnityEngine.Object.FindAnyObjectByType<HuntView>().GetComponent<UIDocument>();
                    Click(owner.rootVisualElement.Q<Button>("warehouseStart"));
                    view = UnityEngine.Object.FindAnyObjectByType<DeliveryView>(); view.enabled = false;
                    root = view.GetComponent<UIDocument>().rootVisualElement;
                    target = new RenderTexture(1280, 720, 24); target.Create();
                    owner.panelSettings.targetTexture = target; view.ViewCamera.targetTexture = target;
                    view.Render();
                    break;
                case 35:
                    PrepareBoss();
                    entryHealth = view.Run.Health; entryPosition = view.Run.PlayerPosition;
                    CheckBossSprite();
                    break;
                case 45:
                    Capture("ordinary-boss-entry");
                    ApproachBoss(1.5f); WaitPulseWarning(); CheckPulseVisual();
                    CheckWarningPose("supervisor-pulse", false);
                    CheckRestoredPoses();
                    break;
                case 55:
                    view.Render(); CheckPulseVisual();
                    break;
                case 58:
                    CheckWarningPose("supervisor-pulse", true);
                    break;
                case 60:
                    Capture("red-pulse-warning-20x9");
                    int before = view.Run.Health;
                    var pulse = boss.Attack;
                    Input(DeliveryAction.Special, (boss.Position - view.Run.PlayerPosition).normalized);
                    Check(!view.Run.Envelope && !pulse.Cancelled && pulse.Definition.kind == "pulse",
                        "actual red pulse cannot be absorbed or cancelled by the special command.");
                    while (Vector2.Distance(view.Run.PlayerPosition, boss.ChargeFrom) < pulse.Definition.radius + .3f)
                        Step(.01, (view.Run.PlayerPosition - boss.ChargeFrom).normalized);
                    while (boss.Phase == DeliveryEnemyPhase.Warning || boss.Attack.Id == pulse.Id && !boss.ChargeHit) Step(.01, Vector2.zero);
                    Check(view.Run.Health == before, "walking outside the displayed red radius avoids its actual pulse damage.");
                    WaitDashWarning();
                    break;
                case 50:
                    Capture("red-pulse-warning-16x9"); Resize(1600, 720);
                    break;
                case 62:
                    CheckWarningPose("supervisor-dash", true);
                    Capture("dash-windup-20x9"); Resize(1280, 720);
                    break;
                case 64:
                    view.Render();
                    break;
                case 65:
                    CheckWarningPose("supervisor-dash", true);
                    Capture("dash-windup-16x9");
                    WaitDashCandidate();
                    Check(BossRenderer().sprite == Resources.Load<Sprite>(view.Warehouse.Supervisor.sprite),
                        "dash execution restores the idle sprite after its Warning pose.");
                    break;
                case 67:
                    Capture("purple-supervisor-dash");
                    Vector2 danger = boss.ChargeTo - boss.ChargeFrom;
                    Input(DeliveryAction.Dodge, new Vector2(-danger.y, danger.x).normalized);
                    Step(.3, Vector2.zero);
                    while (boss.Phase == DeliveryEnemyPhase.Charge) Step(.01, Vector2.zero);
                    ApproachBoss(1.4f); WaitPulseWarning();
                    var avoidedPulse = boss.Attack;
                    int beforeDodge = view.Run.Health;
                    while (boss.NextEvent - view.Run.Time > .1) Step(.01, Vector2.zero);
                    Vector2 radial = (view.Run.PlayerPosition - boss.ChargeFrom).normalized;
                    Input(DeliveryAction.Dodge, new Vector2(-radial.y, radial.x));
                    Step(.11, Vector2.zero);
                    Check(avoidedPulse == boss.Attack && boss.ChargeHit && view.Run.Dodging && view.Run.Health == beforeDodge &&
                        Vector2.Distance(view.Run.PlayerPosition, boss.ChargeFrom) < avoidedPulse.Definition.radius,
                        "actual dodge blocks a red pulse while the player remains inside its fixed damage radius.");
                    break;
                case 70:
                    Capture("red-pulse-dodged");
                    Step(.2, Vector2.zero);
                    Fight(false);
                    Check(bossAbsorbs == 0 && bossResends == 0 && view.Warehouse.Region.CompletionEligible,
                        "ordinary supervisor strategy wins with no stored dash or resend.");
                    Click(root.Q<Button>("warehouseComplete"));
                    Check(view.Warehouse.Region.Status == DeliveryRegionStatus.Completed, "ordinary supervisor victory completes through the separate delivery button.");
                    break;
                case 75:
                    Capture("ordinary-delivery-complete");
                    Resize(1280, 720);
                    Click(root.Q<Button>("deliveryRestart")); PrepareBoss();
                    Check(view.Run.Health == entryHealth && view.Run.PlayerPosition == entryPosition && !view.Run.Envelope &&
                        boss.Health == 120 && boss.Guard == 48 && view.Run.Time == 0,
                        "resend strategy starts from the same HP, position, empty carry and fresh supervisor state.");
                    ApproachBoss(2.5f); WaitDashCandidate();
                    Input(DeliveryAction.Special, (boss.Position - view.Run.PlayerPosition).normalized);
                    Check(view.Run.Absorbing && view.Run.Envelope && boss.Attack.Cancelled && bossAbsorbs == 1,
                        "actual supervisor dash absorption cancels its source and stores one skill.");
                    Check(BossRenderer().sprite == Resources.Load<Sprite>(view.Warehouse.Supervisor.sprite),
                        "absorbed supervisor returns to the idle sprite without moving the logical pivot.");
                    break;
                case 85:
                    Capture("supervisor-dash-absorbed");
                    Step(.5, Vector2.zero);
                    Input(DeliveryAction.Special, (boss.Position - view.Run.PlayerPosition).normalized);
                    Check(view.Run.Resending && !view.Run.Envelope && bossResends == 1,
                        "fresh post-landing command resends the supervisor skill exactly once.");
                    Fight(true);
                    Check(bossAbsorbs > 0 && bossResends > 0 && view.Warehouse.Region.CompletionEligible,
                        "absorb-resend strategy defeats the same supervisor and grants completion eligibility.");
                    Click(root.Q<Button>("warehouseComplete"));
                    Check(view.Warehouse.Region.Status == DeliveryRegionStatus.Completed && !view.Warehouse.Complete(),
                        "resend strategy confirms the separate delivery action once.");
                    break;
                case 95:
                    Capture("resend-delivery-complete");
                    Click(root.Q<Button>("deliveryExit"));
                    break;
                case 105:
                    Check(UnityEngine.Object.FindAnyObjectByType<DeliveryView>() == null && owner.rootVisualElement.Q<Button>("warehouseStart") != null,
                        "supervisor verification exits to the preserved warehouse title route.");
                    Debug.Log($"DELIVERY BOSS PLAY {checks} PASS"); Finish(0);
                    break;
            }
        }
        catch (Exception error) { Debug.LogException(error); Finish(1); }
    }

    private static void Step(double delta, Vector2 direction)
    { view.Warehouse.Step(delta, direction); view.Render(); }
    private static void Input(DeliveryAction action, Vector2 direction)
    {
        var session = view.Warehouse;
        bool storing = action == DeliveryAction.Special && !view.Run.Envelope && view.Run.AbsorbAvailable;
        bool sending = action == DeliveryAction.Special && view.Run.Envelope && view.Run.CanSpecial;
        session.Flush(session.Region.CurrentToken, new[] { new DeliveryInput(action, ++inputId, view.Run.Time, direction) }, direction, false);
        if (session.Region.CurrentRoomId == "WH_BOSS") { if (storing) bossAbsorbs++; if (sending) bossResends++; }
        view.Render();
    }
    private static void Click(Button button)
    {
        if (button == null || !button.enabledInHierarchy) throw new InvalidOperationException("Expected enabled boss verification button.");
        ((Action)typeof(Clickable).GetField("clicked", Private).GetValue(button.clickable))();
        if (view != null && view.gameObject.activeInHierarchy) view.Render();
    }
    private static void WalkTo(Vector2 destination)
    {
        for (int i = 0; i < 4000; i++)
        {
            Vector2 offset = destination - view.Run.PlayerPosition;
            if (offset.magnitude < .05f) return;
            Step(.01, offset.normalized);
        }
        throw new InvalidOperationException("Could not walk to " + destination);
    }
    private static void Door(string id)
    {
        var session = view.Warehouse; var door = session.Definition.Door(id); string source = session.Region.CurrentRoomId;
        WalkTo(Vector2.zero); Vector2 destination = session.Definition.DoorCenter(door.Side(source));
        for (int i = 0; i < 4000 && session.Region.CurrentRoomId == source; i++) Step(.01, (destination - view.Run.PlayerPosition).normalized);
        Check(session.Region.CurrentRoomId == door.Other(source), "actual walking crosses boss approach door " + id);
    }
    private static void PrepareBoss()
    {
        Door("WH_D01"); Door("WH_D06"); Fight(true); Door("WH_D07"); Fight(true);
        Door("WH_D08"); Fight(true); Door("WH_D09");
        boss = view.Run.Enemies[0];
        Check(view.Warehouse.Region.CurrentRoomId == "WH_BOSS" && view.Run.Enemies.Count == 1 && boss.Health == 120 && boss.Guard == 48 && !view.Run.Envelope,
            "actual lower route reaches one fresh supervisor at HP120 guard48 with an empty carry slot.");
    }

    private static void CheckBossSprite()
    {
        Sprite expected = Resources.Load<Sprite>(view.Warehouse.Supervisor.sprite);
        int found = 0;
        foreach (var renderer in view.GetComponentsInChildren<SpriteRenderer>())
            if (renderer.name == "Warehouse supervisor" && renderer.enabled && renderer.sprite == expected) found++;
        Check(expected != null && found == 1 && view.Run.Config.enemySprite == view.Warehouse.Supervisor.sprite,
            "supervisor source sprite appears once in the real boss view and uses its encounter-only profile.");
        Check(expected.rect.size == new Vector2(1024, 1024) && expected.pixelsPerUnit == 100 &&
            Vector2.Distance(expected.pivot / expected.rect.size, new Vector2(.5f, .1015625f)) < .00001f,
            "supervisor importer preserves its authored canvas, ground pivot and PPU.");
    }

    private static void ApproachBoss(float distance)
    {
        for (int i = 0; i < 4000 && Vector2.Distance(view.Run.PlayerPosition, boss.Position) > distance; i++)
            Step(.01, (boss.Position - view.Run.PlayerPosition).normalized);
    }

    private static void WaitPulseWarning()
    {
        for (int i = 0; i < 4000; i++)
        {
            if (boss.Attack?.Definition.kind == "pulse" && boss.Phase == DeliveryEnemyPhase.Warning) return;
            Step(.01, Vector2.zero);
        }
        throw new InvalidOperationException("Supervisor pulse warning was not reached.");
    }

    private static void CheckPulseVisual()
    {
        SpriteRenderer warning = null;
        foreach (var renderer in view.GetComponentsInChildren<SpriteRenderer>())
            if (renderer.name == "Supervisor pulse warning" && renderer.enabled) warning = renderer;
        Check(warning != null && boss.Attack.Definition.radius == 2 && double.IsPositiveInfinity(view.Run.ContactLead(boss)) &&
            !view.Run.AbsorbAvailable, "visible fixed-radius supervisor pulse matches the red non-absorbable rules instance.");
        float diameter = boss.Attack.Definition.radius * 2;
        Check(Mathf.Abs(warning.bounds.size.x - diameter) < .01f && Mathf.Abs(warning.bounds.size.z - diameter) < .01f &&
            Vector2.Distance(new Vector2(warning.bounds.center.x, warning.bounds.center.z), boss.ChargeFrom) < .001f,
            "actual warning diameter and fixed ground center match the damage geometry.");
        var signal = root.Q<Image>("deliveryEnemySignal-" + boss.Id);
        Check(signal != null && signal.sprite == Resources.Load<Sprite>(view.Run.Config.dangerIcon) &&
            (long)signal.userData == boss.Attack.Id && !signal.ClassListContains("delivery-signal-selected"),
            "pulse signal uses the real instance's red danger icon without selected absorption brackets.");
        Rect panel = root.panel.visualTree.worldBound;
        var pose = Array.Find(view.Run.Config.warningPoses, value => value.attackId == boss.Attack.Definition.id);
        var viewport = view.ViewCamera.WorldToViewportPoint(new Vector3(boss.Position.x, 0, boss.Position.y) + view.ViewCamera.transform.up * pose.signalLift);
        Vector2 expected = root.WorldToLocal(new Vector2(panel.xMin + viewport.x * panel.width, panel.yMin + (1 - viewport.y) * panel.height));
        Check(Vector2.Distance(new Vector2(signal.style.left.value.value, signal.style.top.value.value), expected) < .01f,
            "supervisor signal projection refreshes against the settled camera and current panel after resize.");
    }

    private static SpriteRenderer BossRenderer()
    {
        foreach (var renderer in view.GetComponentsInChildren<SpriteRenderer>())
            if (renderer.name == "Warehouse supervisor") return renderer;
        throw new InvalidOperationException("Missing supervisor renderer.");
    }

    private static void WaitDashWarning()
    {
        for (int i = 0; i < 4000; i++)
        {
            if (boss.Attack?.Definition.id == "supervisor-dash" && boss.Phase == DeliveryEnemyPhase.Warning) return;
            Step(.01, Vector2.zero);
        }
        throw new InvalidOperationException("Supervisor dash Warning was not reached.");
    }

    private static void CheckWarningPose(string attackId, bool settled)
    {
        var pose = Array.Find(view.Run.Config.warningPoses, value => value.attackId == attackId);
        var expected = Resources.Load<Sprite>(pose.sprite);
        var body = BossRenderer();
        Check(boss.Phase == DeliveryEnemyPhase.Warning && boss.Attack.Definition.id == attackId && body.sprite == expected,
            "actual Warning attack ID selects ART-052 pose " + attackId);
        var idle = Resources.Load<Sprite>(view.Warehouse.Supervisor.sprite);
        Check(expected.rect.size == idle.rect.size && expected.pivot == idle.pivot && expected.pixelsPerUnit == idle.pixelsPerUnit &&
            body.transform.position == new Vector3(boss.Position.x, 0, boss.Position.y) &&
            body.transform.localScale == Vector3.one * view.Run.Config.enemyScale,
            "warning pose preserves the idle canvas, PPU, foot pivot and unchanged combat scale.");
        if (!settled) return;
        var texture = new Texture2D(2, 2);
        texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(expected)));
        var pixels = texture.GetPixels32(); int top = 0;
        for (int i = 0; i < pixels.Length; i++) if (pixels[i].a > 128) top = Math.Max(top, i / texture.width + 1);
        UnityEngine.Object.Destroy(texture);
        Vector3 opaqueTop = body.transform.TransformPoint(new Vector3(0, (top - expected.pivot.y) / expected.pixelsPerUnit, 0));
        Vector3 viewport = view.ViewCamera.WorldToViewportPoint(opaqueTop);
        Rect panel = root.panel.visualTree.worldBound;
        float topY = panel.yMin + (1 - viewport.y) * panel.height;
        var signal = root.Q<Image>("deliveryEnemySignal-" + boss.Id);
        Check(signal.worldBound.yMax < topY && !signal.worldBound.Overlaps(root.Q("warehouseMinimap").worldBound),
            $"warning icon clears the authored opaque pose top and minimap at {target.width}x{target.height}, iconBottom={signal.worldBound.yMax:F2}, bodyTop={topY:F2}");
        Check((long)signal.userData == boss.Attack.Id && signal.sprite == Resources.Load<Sprite>(
            boss.Attack.Definition.absorbable ? view.Run.Config.envelopeIcon : view.Run.Config.dangerIcon),
            "pose change retains the same attack instance and correct envelope or danger icon.");
    }

    private static void CheckRestoredPoses()
    {
        var attack = boss.Attack; var phase = boss.Phase; int health = boss.Health;
        var idle = Resources.Load<Sprite>(view.Warehouse.Supervisor.sprite);
        var cancelled = typeof(DeliveryAttackInstance).GetProperty("Cancelled");
        var completed = typeof(DeliveryAttackInstance).GetProperty("Completed");
        try
        {
            cancelled.SetValue(attack, true); view.Render();
            Check(BossRenderer().sprite == idle && root.Q<Image>("deliveryEnemySignal-" + boss.Id).style.display == DisplayStyle.None,
                "cancelled Warning restores idle and removes its attack icon in the rendering-only fixture.");
            cancelled.SetValue(attack, false);
            completed.SetValue(attack, true); view.Render();
            Check(BossRenderer().sprite == idle, "completed Warning never retains a preparation pose.");
            completed.SetValue(attack, false); boss.Phase = DeliveryEnemyPhase.Rest; view.Render();
            Check(BossRenderer().sprite == idle, "rest phase restores the idle pose.");
            boss.Phase = phase; boss.Health = 0; view.Render();
            Check(!BossRenderer().enabled && BossRenderer().sprite == idle, "dead supervisor hides and clears its Warning pose.");
        }
        finally
        {
            cancelled.SetValue(attack, false); completed.SetValue(attack, false);
            boss.Phase = phase; boss.Health = health; view.Render();
        }
    }

    private static void WaitDashCandidate()
    {
        for (int i = 0; i < 4000; i++)
        {
            if (boss.Attack?.Definition.id == "supervisor-dash" && view.Run.AbsorbAvailable) return;
            Step(.01, Vector2.zero);
        }
        throw new InvalidOperationException("Supervisor dash contact candidate was not reached.");
    }
    private static void Fight(bool useSpecial)
    {
        var session = view.Warehouse; var combat = session.Run;
        string room = session.Region.CurrentRoomId;
        int basic = 0, dodges = 0;
        for (int i = 0; i < 30000 && session.Region.EncounterActive && session.Region.Status == DeliveryRegionStatus.Exploring; i++)
        {
            var run = session.Run;
            DeliveryEnemy targetEnemy = null; float distance = float.PositiveInfinity;
            foreach (var enemy in run.Enemies)
            {
                float candidate = Vector2.Distance(enemy.Position, run.PlayerPosition);
                if (enemy.Health > 0 && candidate < distance) { distance = candidate; targetEnemy = enemy; }
            }
            if (targetEnemy == null) { Step(.01, Vector2.zero); continue; }
            Vector2 toward = (targetEnemy.Position - run.PlayerPosition).normalized;
            Vector2 move = distance > .75f ? toward : Vector2.zero;
            bool pulseDanger = false;
            foreach (var enemy in run.Enemies)
            {
                if (enemy.Health <= 0 || enemy.Attack == null || enemy.Attack.Definition.kind != "pulse" || enemy.Phase != DeliveryEnemyPhase.Warning) continue;
                Vector2 away = run.PlayerPosition - enemy.ChargeFrom;
                if (away.magnitude < enemy.Attack.Definition.radius + .35f)
                { move = away.sqrMagnitude > .0001f ? away.normalized : Vector2.left; pulseDanger = true; }
            }
            if (useSpecial && run.AbsorbAvailable) Input(DeliveryAction.Special, toward);
            else if (useSpecial && run.Envelope && run.CanSpecial && distance < run.StoredAttack.Resend.distance) Input(DeliveryAction.Special, toward);
            else
            {
                DeliveryEnemy urgent = null;
                foreach (var enemy in run.Enemies) if (run.ContactLead(enemy) < .16) { urgent = enemy; break; }
                if (urgent != null && run.CanDodge)
                {
                    Vector2 danger = urgent.ChargeTo - urgent.ChargeFrom;
                    Input(DeliveryAction.Dodge, new Vector2(-danger.y, danger.x).normalized); dodges++;
                }
                else if (!pulseDanger && distance <= run.Config.range * .98f && !run.Absorbing && !run.Resending && !run.Dodging &&
                    (run.Step == 0 || run.Step == 1 && !run.Queued && run.AttackElapsed >= run.Config.followFrom && run.AttackElapsed <= run.Config.followUntil))
                { Input(DeliveryAction.Attack, toward); basic++; }
            }
            Step(.01, run.Absorbing || run.Resending ? Vector2.zero : move);
        }
        Check(session.Region.Status == DeliveryRegionStatus.Exploring && session.Region.RoomState(room).Cleared &&
            combat.State == DeliveryState.Won && combat.Enemies.TrueForAll(enemy => enemy.Health == 0),
            $"actual {room} clear special={useSpecial}, basic={basic}, dodge={dodges}, absorb={bossAbsorbs}, resend={bossResends}, HP={session.Region.Health}, seconds={combat.Time:F3}.");
    }
    private static void Capture(string name)
    {
        var previous = RenderTexture.active; RenderTexture.active = target;
        var texture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); texture.Apply(); RenderTexture.active = previous;
        File.WriteAllBytes(Path.Combine(evidence, name + ".png"), texture.EncodeToPNG()); UnityEngine.Object.Destroy(texture);
    }
    private static void Resize(int width, int height)
    {
        target.Release(); UnityEngine.Object.Destroy(target);
        target = new RenderTexture(width, height, 24); target.Create();
        owner.panelSettings.targetTexture = target; view.ViewCamera.targetTexture = target; view.Render();
    }
    private static void Check(bool result, string message)
    { if (!result) throw new InvalidOperationException("BOSS PLAY FAIL " + message); checks++; Debug.Log("BOSS PLAY PASS " + message); }
    private static void Finish(int exit)
    { EditorApplication.update -= Sample; SessionState.EraseBool(Key); DeliveryPlayTestProfile.Release(Key); EditorApplication.Exit(exit); }
}
