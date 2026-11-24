using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

[InitializeOnLoad]
public static class DeliverySealingPlayVerify
{
    private const string Key = "CODE032.SealingPlay";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static DeliveryView view;
    private static UIDocument owner;
    private static VisualElement root;
    private static RenderTexture target;
    private static string evidence;
    private static int cameraSamples;
    private static Vector3? playerViewport;
    private static int frame, checks;
    private static long inputId;
    private static DeliveryEnemy sealer;
    private static DeliveryRegionToken upperToken;
    static DeliverySealingPlayVerify() { if (SessionState.GetBool(Key, false)) EditorApplication.update += Sample; }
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
                    Check((Path.GetFullPath(evidence).Replace('\\', '/').TrimEnd('/') + "/").StartsWith(taskRoot, StringComparison.OrdinalIgnoreCase), "sealer evidence is isolated under the current verification task.");
                    Directory.CreateDirectory(evidence);
                    owner = UnityEngine.Object.FindAnyObjectByType<HuntView>().GetComponent<UIDocument>();
                    Click(owner.rootVisualElement.Q<Button>("warehouseStart"));
                    view = UnityEngine.Object.FindAnyObjectByType<DeliveryView>(); view.enabled = false;
                    root = view.GetComponent<UIDocument>().rootVisualElement;
                    target = new RenderTexture(1280, 720, 24); target.Create();
                    owner.panelSettings.targetTexture = target; view.ViewCamera.targetTexture = target; view.Render();
                    break;
                case 35:
                    Door("WH_D01"); Door("WH_D02"); upperToken = view.Warehouse.Region.CurrentToken;
                    CheckProfiles(1, 1); WaitWarning();
                    break;
                case 45:
                    Capture("upper-sealer-warning");
                    var warning = sealer.Attack;
                    var signal = root.Q<Image>("deliveryEnemySignal-" + sealer.Id);
                    Check(signal != null && signal.sprite == Resources.Load<Sprite>(view.Run.Config.dangerIcon) &&
                        (long)signal.userData == warning.Id && !signal.ClassListContains("delivery-signal-selected") && double.IsPositiveInfinity(view.Run.ContactLead(sealer)),
                        "actual sealer warning shows its red instance icon without an absorption candidate.");
                    Input(DeliveryAction.Special, (sealer.Position - view.Run.PlayerPosition).normalized);
                    Check(!view.Run.Envelope && !warning.Cancelled && warning.Definition.kind == "projectile",
                        "red sealer warning cannot be absorbed or cancelled by the special input.");
                    WaitShots(1);
                    break;
                case 55:
                    Capture("upper-projectile-launched");
                    CheckProjectileVisuals();
                    var incoming = FirstShot(); int hp = view.Run.Health;
                    for (int i = 0; i < 1000 && incoming.Active && view.Run.ProjectileContactLead(incoming) > .09; i++) Step(.01, Vector2.zero);
                    Check(incoming.Active && view.Run.ProjectileContactLead(incoming) <= .1, "actual launched projectile approaches its predicted contact.");
                    Input(DeliveryAction.Dodge, new Vector2(-incoming.Velocity.y, incoming.Velocity.x).normalized);
                    Step(.15, Vector2.zero);
                    Check(view.Run.Health == hp, "actual dodge avoids the sealer's incoming projectile without editing HP.");
                    break;
                case 65:
                    Capture("upper-projectile-dodged"); Fight(); Door("WH_D03"); CheckProfiles(2, 0); WaitShots(2);
                    break;
                case 75:
                    CheckSealerVisibility();
                    Capture("shelf-two-independent-projectiles");
                    CheckProjectileVisuals();
                    target.Release(); UnityEngine.Object.Destroy(target);
                    target = new RenderTexture(1600, 720, 24); target.Create();
                    owner.panelSettings.targetTexture = target; view.ViewCamera.targetTexture = target; view.Render();
                    break;
                case 80:
                    CheckSealerVisibility();
                    Capture("shelf-player-camera-20x9");
                    int before = view.Run.Health;
                    for (int i = 0; i < 1000 && view.Run.Health == before; i++) Step(.01, Vector2.zero);
                    Check(view.Run.Health == before - 18, "one actual shelf projectile deals exactly damage18.");
                    int after = view.Run.Health; Step(.05, Vector2.zero);
                    Check(view.Run.Health == after, "the same consumed projectile does not repeat its damage.");
                    Fight(); Door("WH_D04"); Walk(view.Warehouse.Settings.supplyPosition);
                    Click(root.Q<Button>("warehouseSupply"));
                    break;
                case 85:
                    Capture("shelf-cleared-supply");
                    Door("WH_D04"); Door("WH_D05"); CheckProfiles(1, 2);
                    break;
                case 95:
                    Capture("inspection-mixed-sealer-and-patrols"); Fight();
                    Check(view.Warehouse.Region.RoomState("WH_INSPECT").Cleared && view.Warehouse.Region.IsDoorOpen("WH_D09") && ActiveShots() == 0,
                        "actual upper-route inspection clear opens the boss passage and removes all old projectiles.");
                    view.Warehouse.Flush(upperToken, new[] { new DeliveryInput(DeliveryAction.Attack, ++inputId, view.Run.Time, Vector2.right) }, Vector2.right, false);
                    Check(view.Run.Step == 0 && ActiveShots() == 0, "previous upper-room token cannot inject attacks or projectile work into cleared inspection.");
                    break;
                case 105:
                    Capture("inspection-cleared-projectiles-discarded");
                    Door("WH_D05");
                    Check(!view.Warehouse.Region.EncounterActive && view.Run.Enemies.Count == 0 && ActiveShots() == 0,
                        "walking back through a cleared upper room does not revive enemies or projectiles.");
                    Click(root.Q<Button>("deliveryExit"));
                    break;
                case 115:
                    Check(UnityEngine.Object.FindAnyObjectByType<DeliveryView>() == null && owner.rootVisualElement.Q<Button>("warehouseStart") != null,
                        "sealer verification returns to the preserved Lem warehouse title.");
                    Check(cameraSamples > 0, "actual upper-route frames sample the player camera through combat, doors and return.");
                    Debug.Log($"DELIVERY SEALING PLAY {checks} PASS cameraSamples={cameraSamples}"); Finish(0);
                    break;
            }
        }
        catch (Exception error) { Debug.LogException(error); Finish(1); }
    }
    private static void Step(double delta, Vector2 direction)
    { view.Warehouse.Step(delta, direction); view.Render(); SamplePlayerCamera(); }

    private static void SamplePlayerCamera()
    {
        var rotation = Quaternion.Euler(view.Run.Config.cameraPitch, 0, 0);
        Vector3 ground = new(view.Run.PlayerPosition.x, 0, view.Run.PlayerPosition.y);
        Vector3 expected = ground + Vector3.up - rotation * Vector3.forward * view.Run.Config.cameraDistance;
        var viewport = view.ViewCamera.WorldToViewportPoint(ground);
        if (Vector3.Distance(expected, view.ViewCamera.transform.position) > .0001f || Quaternion.Angle(rotation, view.ViewCamera.transform.rotation) > .001f ||
            Quaternion.Angle(rotation, view.PlayerSprite.transform.rotation) > .001f ||
            Mathf.Abs(viewport.x - .5f) > .0001f || playerViewport.HasValue && Mathf.Abs(viewport.y - playerViewport.Value.y) > .0001f)
            throw new InvalidOperationException("Player camera drifted during actual warehouse route.");
        playerViewport = viewport; cameraSamples++;
    }

    private static void CheckSealerVisibility()
    {
        SamplePlayerCamera();
        Check(Mathf.Abs(view.ViewCamera.aspect - (target.width / (float)target.height)) < .001f,
            "player camera uses the current 16:9 or20:9 viewport.");
        int casters = 0;
        foreach (var actor in view.GetComponentsInChildren<SpriteRenderer>())
            if (actor.name == "Sealing machine" && actor.enabled) casters++;
        Check(casters == 2, "both shelf casters remain registered while camera follows only Lem.");
    }
    private static void Input(DeliveryAction action, Vector2 direction)
    {
        var session = view.Warehouse;
        session.Flush(session.Region.CurrentToken, new[] { new DeliveryInput(action, ++inputId, view.Run.Time, direction) }, direction, false);
        view.Render();
    }
    private static void Walk(Vector2 destination)
    {
        for (int i = 0; i < 4000; i++)
        {
            Vector2 offset = destination - view.Run.PlayerPosition;
            if (offset.magnitude < .05f) return;
            Step(.01, offset.normalized);
        }
        throw new InvalidOperationException("Sealer route walking failed: " + destination);
    }
    private static void Door(string id)
    {
        var session = view.Warehouse; string room = session.Region.CurrentRoomId; var door = session.Definition.Door(id);
        Check(session.Region.IsDoorOpen(id), "sealer route door is open: " + id);
        Walk(Vector2.zero); Vector2 destination = session.Definition.DoorCenter(door.Side(room));
        for (int i = 0; i < 4000 && session.Region.CurrentRoomId == room; i++) Step(.01, (destination - view.Run.PlayerPosition).normalized);
        Check(session.Region.CurrentRoomId == door.Other(room), "walking enters actual upper-route room through " + id);
    }
    private static int ActiveShots()
    { int result = 0; foreach (var shot in view.Run.Projectiles) if (shot.Active) result++; return result; }
    private static DeliveryProjectile FirstShot()
    { foreach (var shot in view.Run.Projectiles) if (shot.Active) return shot; throw new InvalidOperationException("No active sealer projectile."); }
    private static void CheckProfiles(int expectedSealers, int expectedPatrols)
    {
        int sealers = 0, patrols = 0;
        foreach (var enemy in view.Run.Enemies)
        {
            string[] pattern = enemy.Profile?.pattern ?? view.Run.Config.enemyPattern;
            if (Array.Exists(pattern, id => id == "sealer-shot")) { sealers++; sealer = enemy; }
            else patrols++;
            Sprite expected = Resources.Load<Sprite>(enemy.Profile?.sprite ?? view.Run.Config.enemySprite);
            bool rendered = false;
            foreach (var renderer in view.GetComponentsInChildren<SpriteRenderer>())
                if (renderer.enabled && renderer.sprite == expected) rendered = true;
            Check(expected != null && rendered && enemy.Health == 72 && enemy.Guard == 24,
                "mixed actor uses its actual profile sprite and fresh HP72 guard24: " + enemy.Id);
        }
        Check(sealers == expectedSealers && patrols == expectedPatrols && view.RenderedEnemyCount == expectedSealers + expectedPatrols,
            $"actual room profile composition is sealers={expectedSealers}, patrols={expectedPatrols}.");
    }
    private static void WaitWarning()
    {
        for (int i = 0; i < 2000; i++)
        {
            if (sealer.Attack?.Definition.kind == "projectile" && sealer.Phase == DeliveryEnemyPhase.Warning) return;
            Step(.01, Vector2.zero);
        }
        throw new InvalidOperationException("Sealer warning not reached.");
    }
    private static void WaitShots(int amount)
    {
        for (int i = 0; i < 3000 && ActiveShots() < amount; i++) Step(.01, Vector2.zero);
        Check(ActiveShots() >= amount, "actual independent projectiles are simultaneously active: " + amount);
    }
    private static void CheckProjectileVisuals()
    {
        foreach (var shot in view.Run.Projectiles)
        {
            if (!shot.Active) continue;
            bool found = false;
            foreach (var renderer in view.GetComponentsInChildren<SpriteRenderer>())
            {
                if (renderer.name != "Sealer projectile" || !renderer.enabled) continue;
                Vector3 expected = new Vector3(shot.Position.x, view.Run.Config.projectileHeight, shot.Position.y);
                if (Vector3.Distance(renderer.transform.position, expected) < .002f) found = true;
            }
            Check(found, "visible projectile follows the actual attack instance's live ground position: " + shot.Id);
        }
    }
    private static void Fight()
    {
        var session = view.Warehouse; var combat = session.Run; string room = session.Region.CurrentRoomId;
        int basic = 0, dodge = 0, absorb = 0, resend = 0;
        for (int i = 0; i < 30000 && session.Region.EncounterActive && session.Region.Status == DeliveryRegionStatus.Exploring; i++)
        {
            var run = session.Run; DeliveryEnemy nearest = null; float distance = float.PositiveInfinity;
            foreach (var enemy in run.Enemies)
            {
                float candidate = Vector2.Distance(enemy.Position, run.PlayerPosition);
                if (enemy.Health > 0 && candidate < distance) { nearest = enemy; distance = candidate; }
            }
            if (nearest == null) { Step(.01, Vector2.zero); continue; }
            Vector2 toward = (nearest.Position - run.PlayerPosition).normalized;
            if (run.AbsorbAvailable) { Input(DeliveryAction.Special, toward); absorb++; }
            else if (run.Envelope && run.CanSpecial && distance < run.StoredAttack.Resend.distance) { Input(DeliveryAction.Special, toward); resend++; }
            else
            {
                Vector2 danger = Vector2.zero;
                foreach (var shot in run.Projectiles) if (run.ProjectileContactLead(shot) < .16) { danger = shot.Velocity; break; }
                if (danger == Vector2.zero)
                    foreach (var enemy in run.Enemies) if (run.ContactLead(enemy) < .16) { danger = enemy.ChargeTo - enemy.ChargeFrom; break; }
                if (danger != Vector2.zero && run.CanDodge) { Input(DeliveryAction.Dodge, new Vector2(-danger.y, danger.x).normalized); dodge++; }
                else if (distance <= run.Config.range * .98f && !run.Absorbing && !run.Resending && !run.Dodging &&
                    (run.Step == 0 || run.Step == 1 && !run.Queued && run.AttackElapsed >= run.Config.followFrom && run.AttackElapsed <= run.Config.followUntil))
                { Input(DeliveryAction.Attack, toward); basic++; }
            }
            Step(.01, distance > .75f && !run.Absorbing && !run.Resending ? toward : Vector2.zero);
        }
        if (!session.Region.RoomState(room).Cleared)
            foreach (var enemy in combat.Enemies) Debug.Log($"SEALING REMAIN room={room} enemy={enemy.Id} HP={enemy.Health} guard={enemy.Guard} p={enemy.Position} player={combat.PlayerPosition} time={combat.Time}");
        Check(session.Region.Status == DeliveryRegionStatus.Exploring && session.Region.RoomState(room).Cleared &&
            combat.State == DeliveryState.Won && combat.Enemies.TrueForAll(enemy => enemy.Health == 0),
            $"actual {room} clear basic={basic},dodge={dodge},absorb={absorb},resend={resend},HP={session.Region.Health},seconds={combat.Time:F3}.");
    }
    private static void Click(Button button)
    {
        if (button == null || !button.enabledInHierarchy) throw new InvalidOperationException("Expected enabled sealer test button.");
        ((Action)typeof(Clickable).GetField("clicked", Private).GetValue(button.clickable))();
        if (view != null && view.gameObject.activeInHierarchy) view.Render();
    }
    private static void Capture(string name)
    {
        var previous = RenderTexture.active; RenderTexture.active = target;
        var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); image.Apply(); RenderTexture.active = previous;
        File.WriteAllBytes(Path.Combine(evidence, name + ".png"), image.EncodeToPNG()); UnityEngine.Object.Destroy(image);
    }
    private static void Check(bool result, string message)
    { if (!result) throw new InvalidOperationException("SEALING PLAY FAIL " + message); checks++; Debug.Log("SEALING PLAY PASS " + message); }
    private static void Finish(int exit)
    { EditorApplication.update -= Sample; SessionState.EraseBool(Key); DeliveryPlayTestProfile.Release(Key); EditorApplication.Exit(exit); }
}

