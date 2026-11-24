using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Delivery.SealGamePreview
{
    [Serializable] public sealed class WarehouseViewReport
    {
        public int checks, frameStart, frameEnd, peakNumbers, peakFlashes, peakBars, presented, basicDamage, resendDamage, completed, failed;
        public int carryHealth, round2Health;
        public long carrySource;
        public bool terminalFeedbackHeld, retryReset, bakeryEntry, warehouseEntry, standaloneEntry, artworkMatched;
        public bool redPulse, purpleDash, dodgedPulse, unchangedLayout;
        public int cornerSamples;
        public float testedRange;
        public string level = "Product renderer/camera/input/HUD in isolated actual Play; synthetic UITK pointer/submit input; TEST enemy numbers; no real user stores/rewards";
    }
    [InitializeOnLoad] public static class DeliverySealWarehouseVerify
    {
        private const string Key = "CODE097.ViewPlay";
        private static UIDocument owner;
        private static DeliveryView view;
        private static VisualElement root;
        private static RenderTexture target;
        private static WarehouseViewReport report;
        private static DeliveryRun observed;
        private static double started, actionAt, preparationLeft;
        private static int phase, waitFrames, shots, confirmFrames;
        private static bool naturalDamage, absorbed, resendPressed, firstFeedbackShot, terminalShot, preparationShot;
        private static Guid failedRun;
        private static SpyStore growth, context, legacy;
        private static int cStoreWrites;
        private static int supervisorProbe, cornerIndex, restartFrames;
        private static bool redHpRecorded, r1PurpleShot, r1RedShot;
        private static int redHp;
        private static string layoutFingerprint;
        private static string cLayoutName;
        private static readonly Vector2[] Corners = { new Vector2(-5.4f,-3.4f), new Vector2(5.4f,-3.4f), new Vector2(5.4f,3.4f), new Vector2(-5.4f,3.4f), new Vector2(2.9f,3.6f), new Vector2(-1.6f,3.6f) };
        private static string Output { get { string value = Environment.GetEnvironmentVariable("CODE097_EVIDENCE"); if (string.IsNullOrEmpty(value) || !Path.GetFullPath(value).Replace(Path.DirectorySeparatorChar, '/').EndsWith("/evidence/CODE-097", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("CODE097 evidence root required"); return value; } }
        static DeliverySealWarehouseVerify() { if (SessionState.GetBool(Key, false)) EditorApplication.update += Sample; }
        public static void Run()
        {
            DeliverySealGamePreviewEntry.Guard();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SessionState.SetBool(Key, true); EditorApplication.update -= Sample; EditorApplication.update += Sample; EditorApplication.EnterPlaymode();
        }
        private static void Check(bool ok, string label)
        { if (!ok) throw new Exception("CODE097 FAIL: " + label); report.checks++; Log("PASS " + label); }
        private static void Log(string value) => File.AppendAllText(Path.Combine(Output, "events.txt"), value + "\n");
        private static void Submit(string name)
        {
            var b = root.Q<Button>(name); Check(b != null && b.enabledInHierarchy && b.resolvedStyle.display != DisplayStyle.None, "UI available " + name);
            using (var e = NavigationSubmitEvent.GetPooled()) { e.target = b; b.SendEvent(e); }
        }
        private static void Pointer(VisualElement element, EventType kind, Vector2 position)
        {
            var native = new Event { type = kind, button = 0, mousePosition = position };
            if (kind == EventType.MouseDown) { using (var e = PointerDownEvent.GetPooled(native)) { e.target = element; element.SendEvent(e); } }
            else if (kind == EventType.MouseUp) { using (var e = PointerUpEvent.GetPooled(native)) { e.target = element; element.SendEvent(e); } }
            else { using (var e = PointerMoveEvent.GetPooled(native)) { e.target = element; element.SendEvent(e); } }
        }
        private static void Move(Vector2 direction)
        {
            var stick = root.Q("deliveryStick");
            if (direction.sqrMagnitude == 0)
            { if (stick.HasPointerCapture(0)) Pointer(stick, EventType.MouseUp, stick.worldBound.center); return; }
            Vector2 point = stick.worldBound.center + new Vector2(direction.x, -direction.y) * (Math.Min(stick.resolvedStyle.width, stick.resolvedStyle.height) * .45f);
            Pointer(stick, stick.HasPointerCapture(0) ? EventType.MouseMove : EventType.MouseDown, point);
        }
        private static void Special(bool down)
        { Move(Vector2.zero); var b = root.Q("deliverySpecial"); Pointer(b, down ? EventType.MouseDown : EventType.MouseUp, b.worldBound.center); }
        private static void Basic(double now)
        {
            var b = view.Run; var enemy = b.Enemies.Find(e => e.Health > 0); if (enemy == null) return;
            Vector2 offset = enemy.Position - b.PlayerPosition;
            Move(offset.magnitude > b.Config.range * .65f ? offset.normalized : Vector2.zero);
            if (now > actionAt) { Submit("deliveryAttack"); actionAt = now + .18; }
        }
        private static void BindView(DeliveryView value)
        {
            view = value; root = view.GetComponent<UIDocument>().rootVisualElement;
            view.ViewCamera.targetTexture = target;
            view.EnemyHitPresented += hit => { report.presented++; if (hit.Kind == DeliveryDamageKind.Basic) report.basicDamage += hit.ActualHpDamage; else report.resendDamage += hit.ActualHpDamage; };
            view.Render(); observed = null;
        }
        private static void Initialize()
        {
            report = new WarehouseViewReport { frameStart = Time.frameCount }; started = EditorApplication.timeSinceStartup;
            File.WriteAllText(Path.Combine(Output, "events.txt"), "Actual product-render C view Play. Synthetic UI input only; no HP/result injection.\n");
            growth = new SpyStore(); context = new SpyStore(); legacy = new SpyStore();
            string profile = Guid.NewGuid().ToString("D");
            DeliveryBakeryGrowthProduct.OverrideForTests(profile, growth, context);
            DeliveryProgressIntegration.OverrideForTests(new DeliveryProgressIntegration(profile, legacy));
            cStoreWrites = growth.Writes + context.Writes + legacy.Writes;
            owner = DeliverySealGamePreviewEntry.CreateOwner();
            owner.panelSettings.scaleMode = PanelScaleMode.ConstantPixelSize; owner.panelSettings.scale = 1;
            target = new RenderTexture(1280, 720, 24); target.Create(); owner.panelSettings.targetTexture = target;
            BindView(DeliveryView.OpenSealChallengeVerification(owner, DeliverySealGamePreviewEntry.LoadDefinition(), DeliverySealGamePreviewEntry.LoadCatalog().view));
            Check(view.SealChallenge != null && view.Warehouse == null && view.Bakery == null, "C entry has no product activity/ledger binding");
            Check(Math.Abs(view.Run.Config.cameraPitch - 60) < .01f, "Current 60-degree camera configuration");
            report.testedRange = view.Run.Config.range;
            Check(view.Run.Config.arena == new Vector2(6,4) && view.Run.Config.playerSpawn == new Vector2(-3,0) && view.Run.Config.enemySpawn == new Vector2(.8f,0), "DES065 C arena and spawns");
            Check(view.SealEnvironmentActiveRoots == 1 && !view.SealBaseFloorVisible, "Only C warehouse environment root, no base floor");
            Check(!view.GetComponentsInChildren<Transform>().Any(t => t.name == "Bakery alley environment"), "No instantiated bakery environment in C");
            layoutFingerprint = Fingerprint();
            cLayoutName = view.SealEnvironmentName;
        }
        private static void Capture(string name)
        {
            var old = RenderTexture.active; RenderTexture.active = target;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); image.Apply(); RenderTexture.active = old;
            File.WriteAllBytes(Path.Combine(Output, name + ".png"), image.EncodeToPNG()); UnityEngine.Object.Destroy(image); shots++;
        }
        private static void Sample()
        {
            try
            {
                DeliverySealGamePreviewEntry.Guard(); if (!EditorApplication.isPlaying) return;
                Application.runInBackground = true; EditorApplication.QueuePlayerLoopUpdate();
                if (report == null) { Initialize(); return; }
                double now = EditorApplication.timeSinceStartup; if (now - started > 300) throw new TimeoutException("CODE097 Play watchdog");
                if (view == null) { Regressions(); return; }
                var b = view.Run;
                if (!ReferenceEquals(observed, b))
                { observed = b; Log("Run swap: " + (view.SealChallenge == null ? "regression" : view.SealChallenge.RoundIndex.ToString()) + " HP " + b.Health + " state " + b.State); }
                report.peakNumbers = Math.Max(report.peakNumbers, view.RenderedDamageNumbers);
                report.peakFlashes = Math.Max(report.peakFlashes, view.RenderedHitFlashes);
                report.peakBars = Math.Max(report.peakBars, view.RenderedEnemyHealthBars);
                if (b.Step > 0 && !b.Absorbing && view.PlayerSprite.sprite == Resources.Load<Sprite>(b.Config.clips[b.Step - 1].sprites[b.Frame])) report.artworkMatched = true;
                if (phase >= 10) { Regressions(); return; }
                var s = view.SealChallenge;
                if (++waitFrames == 10) Capture("c-entry");
                if (!firstFeedbackShot && view.RenderedDamageNumbers > 0) { Capture("actual-hit-hud"); firstFeedbackShot = true; }
                if (phase == 0)
                {
                    var enemy = b.Enemies[0];
                    if (enemy.Phase == DeliveryEnemyPhase.Warning && enemy.Attack != null)
                    {
                        string image = enemy.Marked ? "r1-purple-warning" : "r1-red-warning";
                        if (enemy.Marked && !r1PurpleShot) { Capture(image); r1PurpleShot = true; }
                        if (!enemy.Marked && !r1RedShot) { Capture(image); r1RedShot = true; }
                    }
                    if (b.Health < b.Config.health) naturalDamage = true;
                    if (b.Envelope) { absorbed = true; Special(false); phase = 1; Log("Actual natural attack absorbed"); }
                    else if (naturalDamage && b.AbsorbCandidate != null) Special(true);
                    if (s.State == DeliverySealChallengeState.Failed) throw new Exception("Failed before absorption");
                    return;
                }
                if (phase == 1)
                {
                    if (s.State == DeliverySealChallengeState.Fighting) { Basic(now); return; }
                    Check(s.State == DeliverySealChallengeState.Preparing && s.StoredAttack != null && naturalDamage && absorbed, "Actual elite win retains HP/envelope");
                    report.carryHealth = s.Health; report.carrySource = s.StoredAttack.SourceInstanceId; preparationLeft = s.PreparationRemaining;
                    Move(Vector2.zero); phase = 2; return;
                }
                if (phase == 2)
                {
                    if (view.SealTerminalFeedbackPending)
                    {
                        report.terminalFeedbackHeld = true;
                        if (!terminalShot) { Check(root.Q<Label>("deliveryPhase").resolvedStyle.display == DisplayStyle.Flex, "Terminal wait guidance is actually visible"); Capture("terminal-hit-before-preparation"); terminalShot = true; }
                        if (Math.Abs(s.PreparationRemaining - preparationLeft) > .001) throw new Exception("Preparation advanced while terminal feedback was visible");
                        return;
                    }
                    if (s.State == DeliverySealChallengeState.Preparing)
                    {
                        if (!preparationShot) { Check(root.Q<Label>("deliveryPhase").resolvedStyle.display == DisplayStyle.Flex, "Preparation countdown guidance is actually visible"); Capture("c-preparation-countdown"); preparationShot = true; }
                        return;
                    }
                    Check(s.State == DeliverySealChallengeState.Fighting && s.RoundIndex == 1 && s.Health == report.carryHealth && b.Envelope && b.StoredAttack.SourceInstanceId == report.carrySource,
                        "R2 actual view uses same remaining HP and unused envelope");
                    report.round2Health = s.Health;
                    Check(Fingerprint() == layoutFingerprint && view.SealEnvironmentActiveRoots == 1 && !view.SealBaseFloorVisible, "R2 keeps identical C layout without duplicate environment");
                    Check(Math.Abs(view.ViewCamera.transform.eulerAngles.x - 60) < .01f && view.RenderedEnemyHealthBars == 1, "R2 camera and existing enemy health HUD");
                    Capture("supervisor-entry-held"); phase = 3; return;
                }
                if (phase == 3)
                {
                    if (!SupervisorProbe(now)) return;
                    if (s.State == DeliverySealChallengeState.Fighting) { Basic(now); return; }
                    Check(s.State == DeliverySealChallengeState.Eligible && report.resendDamage > 0, "Actual supervisor victory and carried resend damage");
                    phase = 4; return;
                }
                if (phase == 4)
                {
                    if (view.SealTerminalFeedbackPending) return;
                    Submit("deliveryContinue"); Check(s.State == DeliverySealChallengeState.Completed && s.Completion.TestOnly, "Explicit TEST completion only"); report.completed++;
                    confirmFrames = 0; phase = 7; return;
                }
                if (phase == 7)
                {
                    if (++confirmFrames < 4) return;
                    Check(root.Q<Label>("deliveryPhase").text == DeliverySealGamePreviewEntry.LoadCatalog().view.completed && root.Q<Button>("deliveryContinue").resolvedStyle.display == DisplayStyle.None,
                        "Completed guidance is rendered and confirmation button is removed");
                    Capture("c-completed"); Submit("deliveryRestart"); failedRun = view.SealChallenge.RunId; phase = 5; return;
                }
                if (phase == 5)
                {
                    if (s.State != DeliverySealChallengeState.Failed) return;
                    Check(s.Health == 0 && s.Completion == null && s.StoredAttack == null, "Natural attacks cause failure without payout"); report.failed++;
                    Capture("c-failed"); Submit("deliveryRestart"); s = view.SealChallenge;
                    report.retryReset = s.RunId != failedRun && s.RoundIndex == 0 && s.Health == s.MaxHealth && s.StoredAttack == null;
                    Check(report.retryReset, "View restart resets R1/HP/carry/identity");
                    Check(growth.Writes + context.Writes + legacy.Writes == cStoreWrites, "C caused zero writes to all dedicated store spies");
                    Check(report.peakNumbers > 0 && report.peakFlashes > 0 && report.peakBars > 0 && report.artworkMatched && report.terminalFeedbackHeld,
                        "Actual HUD numbers/flashes/health bars/current attack artwork and terminal hold");
                    phase = 8; cornerIndex = 0; return;
                }
                if (phase == 8)
                {
                    if (s.State != DeliverySealChallengeState.Fighting) throw new Exception("Corner readability trial must remain alive");
                    if (cornerIndex < Corners.Length)
                    {
                        Vector2 offset = Corners[cornerIndex] - b.PlayerPosition;
                        if (offset.magnitude > .2f) { Move(offset.normalized); return; }
                        Move(Vector2.zero); Capture("corner-" + cornerIndex); report.cornerSamples++; cornerIndex++; return;
                    }
                    Check(Fingerprint() == layoutFingerprint && view.SealEnvironmentActiveRoots == 1, "Edge traversal preserves layout");
                    Submit("deliveryRestart"); phase = 9; restartFrames = 0; return;
                }
                if (phase == 9)
                {
                    if (++restartFrames < 5) return;
                    report.unchangedLayout = Fingerprint() == layoutFingerprint && view.SealEnvironmentActiveRoots == 1 && !view.SealBaseFloorVisible;
                    Check(report.unchangedLayout, "Restart keeps same warehouse placement and one environment"); Capture("restart-warehouse");
                    view.Close(); phase = 10; waitFrames = 0; return;
                }
            }
            catch (Exception error)
            { Debug.LogException(error); File.WriteAllText(Path.Combine(Output, "failure.txt"), error.ToString()); Finish(1); }
        }
        private static string Fingerprint()
        {
            var sceneRoot = view.GetComponentsInChildren<Transform>().Single(t => t.name == view.SealEnvironmentName);
            return string.Join("|", sceneRoot.GetComponentsInChildren<SpriteRenderer>().OrderBy(r => r.name).Select(r => r.name + ":" + r.sprite.name + ":" + r.transform.localPosition.ToString("F3") + ":" + r.transform.localScale.ToString("F3") + ":" + r.sortingOrder));
        }
        private static void CheckOriginalBackground()
        {
            var catalog = JsonUtility.FromJson<DeliveryEnvironmentCatalog>(Resources.Load<TextAsset>("Delivery/Environment/EnvironmentLayouts").text);
            var expected = view.Warehouse == null
                ? JsonUtility.FromJson<DeliveryEnvironmentDefinition>(Resources.Load<TextAsset>(catalog.standaloneLayout).text)
                : catalog.layouts.Select(path => JsonUtility.FromJson<DeliveryEnvironmentDefinition>(Resources.Load<TextAsset>(path).text)).First(d => d.roomIds.Contains(view.Warehouse.Region.CurrentRoomId));
            var transforms = view.GetComponentsInChildren<Transform>();
            string expectedName = string.IsNullOrWhiteSpace(expected.rootName) ? "Delivery environment" : expected.rootName;
            Check(transforms.Any(t => t.name == expectedName && t.gameObject.activeInHierarchy) && !transforms.Any(t => t.name == cLayoutName), "Original entry keeps its catalog background without C props");
        }
        private static bool SupervisorProbe(double now)
        {
            var b = view.Run; var s = view.SealChallenge;
            if (s.State != DeliverySealChallengeState.Fighting) return true;
            var enemy = b.Enemies[0]; Vector2 offset = enemy.Position - b.PlayerPosition;
            if (supervisorProbe == 0)
            {
                if (offset.magnitude > 1.5f) { Move(offset.normalized); return false; }
                Move(Vector2.zero); supervisorProbe = 1;
            }
            if (supervisorProbe == 1)
            {
                if (enemy.Phase != DeliveryEnemyPhase.Warning || enemy.Attack?.Definition.kind != "pulse") return false;
                report.redPulse = true; Capture("boss-red-pulse"); redHp = b.Health; redHpRecorded = true;
                Move(Vector2.left); Submit("deliveryDodge"); supervisorProbe = 2; return false;
            }
            if (supervisorProbe == 2)
            {
                if (b.Dodging) report.dodgedPulse = true;
                if (Vector2.Distance(enemy.Position, b.PlayerPosition) > enemy.Attack.Definition.radius + .8f) Move(Vector2.zero);
                if (enemy.Phase != DeliveryEnemyPhase.Rest) return false;
                Check(redHpRecorded && b.Health == redHp && report.dodgedPulse, "Real dodge/movement exits pulse without damage"); Capture("boss-pulse-evaded");
                supervisorProbe = 3;
            }
            if (supervisorProbe == 3)
            {
                if (offset.magnitude > 3) { Move(offset.normalized); return false; }
                // Re-establish direction through the same stick before using the carried attack.
                Move(Vector2.right); supervisorProbe = 4; return false;
            }
            if (supervisorProbe == 4)
            { Special(true); supervisorProbe = 5; return false; }
            if (supervisorProbe == 5)
            {
                Special(false);
                if (enemy.Phase != DeliveryEnemyPhase.Warning || enemy.Attack?.Definition.kind != "dash" || !enemy.Marked) return false;
                report.purpleDash = true; Capture("boss-purple-dash"); supervisorProbe = 6;
            }
            return true;
        }
        private static void Regressions()
        {
            if (++waitFrames < 5) return;
            if (phase == 10)
            { BindView(DeliveryView.Open(owner, null)); phase = 11; waitFrames = 0; return; }
            if (phase == 11)
            {
                Check(view.SealChallenge == null && view.Run.State == DeliveryState.Battle && view.RenderedEnemyHealthBars > 0, "Standalone first room still opens with existing HUD");
                CheckOriginalBackground();
                report.standaloneEntry = true; Capture("regression-first-room"); view.Close(); phase = 12; waitFrames = 0; return;
            }
            if (phase == 12)
            { BindView(DeliveryView.OpenBakeryTutorial(owner, null)); phase = 13; waitFrames = 0; return; }
            if (phase == 13)
            {
                Check(view.SealChallenge == null && view.Bakery != null && view.BakeryGrowth != null && view.Run.State == DeliveryState.Battle && view.Run.Config.range == DeliveryConfig.Load().range,
                    "Actual bakery entry still uses current weapon config and dedicated growth stores");
                CheckOriginalBackground();
                report.bakeryEntry = true; Capture("regression-bakery"); view.Close(); phase = 14; waitFrames = 0; return;
            }
            if (phase == 14)
            { BindView(DeliveryView.OpenWarehouse(owner, null)); phase = 15; waitFrames = 0; return; }
            if (phase == 15)
            {
                Check(view.SealChallenge == null && view.Warehouse != null && view.Run != null && view.ViewCamera != null, "Existing warehouse entry/camera still opens on dedicated legacy store");
                CheckOriginalBackground();
                Check(report.redPulse && report.purpleDash && report.dodgedPulse && report.cornerSamples == 6 && report.unchangedLayout, "Warnings/dodge/edge samples/stable C layout verified");
                report.warehouseEntry = true; Capture("regression-warehouse"); view.Close();
                report.frameEnd = Time.frameCount; Check(report.frameEnd > report.frameStart + 10, "Actual Play frames advanced");
                File.WriteAllText(Path.Combine(Output, "result.json"), JsonUtility.ToJson(report, true)); Log("CODE097 VIEW PLAY PASS; captures " + shots); Finish(0);
            }
        }
        private static void Finish(int exit)
        { SessionState.SetBool(Key, false); EditorApplication.update -= Sample; EditorApplication.Exit(exit); }
        private sealed class SpyStore : IDeliveryProgressStore
        {
            private string raw;
            public int Writes;
            public string Read() => raw;
            public void CompareExchange(string expected, string next) { if (raw != expected) throw new InvalidOperationException("Stale dedicated spy store"); raw = next; Writes++; }
        }
    }
}


