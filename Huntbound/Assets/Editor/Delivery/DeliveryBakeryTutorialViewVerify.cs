using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

// Runs only in the task's dedicated project. Original-stat combat uses synthetic UI/model-time inputs, not HP/position fixtures.
[InitializeOnLoad]
public static class DeliveryBakeryTutorialViewVerify
{
    private const string Key = "CODE067.ViewPlay";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static DeliveryView view;
    private static UIDocument owner;
    private static VisualElement root;
    private static RenderTexture target;
    private static string output;
    private static int frame, checks, completions, hits, absorbed, resent;
    private static bool AbsorbMode => Environment.GetEnvironmentVariable("DELIVERY067_ABSORB") == "1";
    private static string progressBefore;
    private static DeliveryBakeryTutorialToken beforeFailure;
    private static readonly MethodInfo StepMethod = typeof(DeliveryView).GetMethod("StepBakeryTutorial", Private);
    private static readonly FieldInfo Movement = typeof(DeliveryView).GetField("movement", Private);
    static DeliveryBakeryTutorialViewVerify() { if (SessionState.GetBool(Key, false)) EditorApplication.update += Sample; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InstallCentralTestStore()
    {
        if (!SessionState.GetBool(Key, false)) return;
        string task = Guard();
        string directory = Path.GetFullPath(Environment.GetEnvironmentVariable("DELIVERY_PLAY_EVIDENCE") ?? "");
        if (!directory.StartsWith(task + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Central test output outside task.");
        HuntView.OverrideCentralForTests((settings, profile, legacy) => new DeliveryCentralProgress(
            new DeliveryProgressStore(Path.Combine(directory, "central-profiles", profile, "progress.json")), settings, profile, legacy));
    }
    private static string Guard()
    {
        var project = Directory.GetParent(Application.dataPath);
        var task = project?.Parent;
        if (!Application.isEditor || project?.Name != "Huntbound" || task?.Name != "CODE-067" || task.Parent?.Name != "evidence")
            throw new InvalidOperationException("CODE-067 requires evidence/CODE-067/Huntbound.");
        return task.FullName;
    }
    public static void Run()
    {
        string task = Guard();
        output = Path.GetFullPath(Environment.GetEnvironmentVariable("DELIVERY_PLAY_EVIDENCE") ?? "");
        if (!output.StartsWith(task + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || output.Contains("Huntbound"))
            throw new InvalidOperationException("Dedicated output folder outside clone required.");
        Directory.CreateDirectory(output);
        DeliveryPlayTestProfile.Prepare(Key);
        EditorSceneManager.OpenScene("Assets/Scenes/Hunt.unity");
        SessionState.SetBool(Key, true); SessionState.SetFloat(Key + ".Start", (float)EditorApplication.timeSinceStartup);
        EditorApplication.update -= Sample; EditorApplication.update += Sample;
        EditorApplication.EnterPlaymode();
    }
    private static void Sample()
    {
        try
        {
            Guard();
            if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Key + ".Start", 0) > 600) throw new TimeoutException("CODE067 watchdog");
            if (!EditorApplication.isPlaying) return;
            Application.runInBackground = true;
            EditorApplication.QueuePlayerLoopUpdate();
            if (frame == 19)
            {
                var ready = UnityEngine.Object.FindAnyObjectByType<HuntView>();
                if (ready == null || ready.GetComponent<UIDocument>().rootVisualElement.Q<Button>("titleStart") == null) return;
            }
            output = Environment.GetEnvironmentVariable("DELIVERY_PLAY_EVIDENCE");
            switch (++frame)
            {
                case 20:
                    Time.timeScale = 0;
                    owner = UnityEngine.Object.FindAnyObjectByType<HuntView>().GetComponent<UIDocument>(); root = owner.rootVisualElement;
                    progressBefore = JsonUtility.ToJson(DeliveryProgressIntegration.Current.Progress.Snapshot);
                    Click("titleStart"); Bind(); Resize(1280, 720);
                    view.BakeryCompleted += _ => completions++;
                    view.EnemyHitPresented += _ => hits++;
                    Check(view.Bakery != null && view.Warehouse == null && view.Run.Enemies.Count == 1, "normal title starts the first tutorial battle");
                    Check(view.Run.Enemies[0].MaxHealth == 48 && view.Run.Enemies[0].Guard == 12, "first tutorial stats");
                    break;
                case 30:
                    Capture("room1-initial-16x9"); Fight(AbsorbMode); Check(view.Bakery.Run.NavigationOnly, "first fight really cleared"); Resize(1600, 720); break;
                case 40:
                    Capture("room1-cleared-20x9"); WalkDoor();
                    Check(view.Bakery.CurrentRoomId == "BAK_T02" && view.Run.Enemies.Count == 2 && view.Run.Enemies.All(e => e.MaxHealth == 48), "first physical exit enters two-enemy room");
                    Check(view.RenderedDamageNumbers == 0 && view.RenderedHitFlashes == 0 && view.Run.DamageHits.Count == 0, "new room clears prior feedback"); break;
                case 50:
                    Capture("room2-initial-20x9"); Fight(AbsorbMode); WalkDoor();
                    Check(view.Bakery.CurrentRoomId == "BAK_T03" && view.Run.Enemies.Single().MaxHealth == 96 && view.Run.Enemies[0].Guard == 24, "second physical exit enters boss"); Resize(1280, 720); break;
                case 60:
                    Capture("boss-initial-16x9"); Fight(AbsorbMode);
                    Check(view.Bakery.CompletionEligible && view.CompletedBakeryRunId == null && completions == 0, "boss death alone does not confirm completion"); break;
                case 70:
                    Capture("boss-cleared-16x9"); Click("deliveryContinue");
                    if (AbsorbMode) Check(absorbed > 0 && resent > 0, "real absorption and resend occurred through view input");
                    Check(view.Bakery.Status == DeliveryBakeryTutorialStatus.Completed && view.CompletedBakeryRunId.HasValue && completions == 1, "explicit UI delivery confirms once");
                    Click("deliveryContinue"); Check(completions == 1, "duplicate callback cannot complete twice");
                    Check(root.Q<Label>("deliveryMessage").text.Contains("지급 없음"), "completion does not claim rewards"); Resize(1600, 720); break;
                case 80:
                    Capture("completed-20x9");
                    Check(progressBefore == JsonUtility.ToJson(DeliveryProgressIntegration.Current.Progress.Snapshot), "tutorial does not change warehouse/badge progress");
                    CloseView(); Click("titleStart"); Bind(); beforeFailure = view.Bakery.CurrentToken;
                    view.Run.Hurt(int.MaxValue); // Separate failure fixture; not the original-stat clear above.
                    Step(0, Vector2.zero);
                    Check(view.Bakery.Status == DeliveryBakeryTutorialStatus.Failed, "failure fixture reaches failure UI"); break;
                case 90:
                    Capture("failure-20x9"); Click("deliveryRestart");
                    Check(view.Bakery.CurrentRoomId == "BAK_T01" && view.Run.Enemies.Count == 1 && view.Run.Health == 100 && !view.Run.Envelope &&
                        view.Bakery.RunId != beforeFailure.RunId && !view.Run.Queued && (Vector2)Movement.GetValue(view) == Vector2.zero, "actual restart resets first room/HP/carry/token/input"); break;
                case 100:
                    Capture("restarted-20x9"); CloseView();
                    view = DeliveryView.Open(owner, null); root = view.GetComponent<UIDocument>().rootVisualElement;
                    Check(view.Bakery == null && view.Warehouse == null && view.Run.Enemies.Single().MaxHealth == 72, "legacy first-room verification API preserved"); CloseView();
                    var entry = DeliveryEntryDefinition.Load();
                    view = DeliveryView.OpenProductRegion(owner, entry.DefaultRoute, null); root = view.GetComponent<UIDocument>().rootVisualElement;
                    Check(view.Bakery == null && view.Warehouse != null, "existing product warehouse route preserved"); CloseView();
                    view = DeliveryView.OpenUnboundVerificationRegion(owner, new DeliveryEntryRoute { id = "central-return-main", label = "중앙 반송국 검수", buttonName = "centralVerification", regionResource = "Delivery/CentralReturnRegion", settingsResource = "Delivery/CentralReturnEncounters", showMinimap = false });
                    root = view.GetComponent<UIDocument>().rootVisualElement;
                    Check(view.Bakery == null && view.Warehouse != null && view.Warehouse.Central == null, "central unbound preview preserved"); CloseView();
                    Debug.Log("CODE067 VIEW PASS " + checks + " HITS " + hits + " ABSORB " + absorbed + " RESEND " + resent); Finish(0); break;
            }
        }
        catch (Exception error) { Debug.LogException(error); Finish(1); }
    }
    private static void Bind()
    {
        view = UnityEngine.Object.FindAnyObjectByType<DeliveryView>(); root = view.GetComponent<UIDocument>().rootVisualElement; view.enabled = true;
        if (target != null) view.ViewCamera.targetTexture = target;
        view.Render();
    }
    private static DeliveryHitFeedbackClock Clock() => (DeliveryHitFeedbackClock)typeof(DeliveryView).GetField("hitClock", Private).GetValue(view);
    private static void Step(double realDelta, Vector2 move)
    {
        Movement.SetValue(view, move);
        double modelDelta = Clock().Advance((float)realDelta, (float)realDelta, false);
        StepMethod.Invoke(view, new object[] { modelDelta }); view.Render();
    }
    private static void Input(DeliveryAction action, Vector2 direction)
    {
        bool hadEnvelope = view.Run.Envelope;
        Movement.SetValue(view, direction);
        if (action == DeliveryAction.Special) { view.PressSpecial(); view.ReleaseSpecial(); }
        else Click(action == DeliveryAction.Attack ? "deliveryAttack" : "deliveryDodge");
        view.FlushInput(); view.Render();
        if (action == DeliveryAction.Special) { if (!hadEnvelope && view.Run.Absorbing) absorbed++; if (hadEnvelope && view.Run.Resending) resent++; }
    }
    private static void Fight(bool absorb)
    {
        string room = view.Bakery.CurrentRoomId; var combat = view.Run; int actions = 0;
        for (int i = 0; i < 30000 && view.Bakery.CurrentRoomId == room && !view.Run.NavigationOnly && view.Bakery.Status == DeliveryBakeryTutorialStatus.Exploring; i++)
        {
            var run = view.Run; var nearest = run.Enemies.Where(e => e.Health > 0).OrderBy(e => Vector2.Distance(e.Position, run.PlayerPosition)).FirstOrDefault();
            if (nearest == null) { Step(.01, Vector2.zero); continue; }
            float distance = Vector2.Distance(nearest.Position, run.PlayerPosition);
            Vector2 toward = (nearest.Position - run.PlayerPosition).normalized, move = distance > .75f ? toward : Vector2.zero;
            bool pulse = false;
            foreach (var enemy in run.Enemies)
                if (enemy.Health > 0 && enemy.Attack?.Definition.kind == "pulse" && enemy.Phase == DeliveryEnemyPhase.Warning && Vector2.Distance(run.PlayerPosition, enemy.ChargeFrom) < enemy.Attack.Definition.radius + .35f)
                { move = (run.PlayerPosition - enemy.ChargeFrom).normalized; if (move == Vector2.zero) move = Vector2.left; pulse = true; }
            Vector2 danger = Vector2.zero;
            foreach (var enemy in run.Enemies) if (run.ContactLead(enemy) < .16) { danger = enemy.ChargeTo - enemy.ChargeFrom; break; }
            if (absorb && run.AbsorbAvailable) { Input(DeliveryAction.Special, toward); actions++; }
            else if (absorb && run.Envelope && run.CanSpecial && distance < run.StoredAttack.Resend.distance) { Input(DeliveryAction.Special, toward); actions++; }
            else if (danger != Vector2.zero && run.CanDodge) { Input(DeliveryAction.Dodge, new Vector2(-danger.y, danger.x).normalized); actions++; }
            else if (!pulse && distance <= run.Config.range * .98f && !run.Absorbing && !run.Resending && !run.Dodging &&
                (run.Step == 0 || run.Step == 1 && !run.Queued && run.AttackElapsed >= run.Config.followFrom && run.AttackElapsed <= run.Config.followUntil))
            { Input(DeliveryAction.Attack, toward); actions++; }
            Step(.01, run.Absorbing || run.Resending ? Vector2.zero : move);
        }
        Check(view.Bakery.Status == DeliveryBakeryTutorialStatus.Exploring && view.Bakery.IsCleared(room) && view.Run.NavigationOnly && combat.Enemies.All(e => e.Health == 0) && actions > 0,
            "original-stat UI/model input clear " + room + " HP=" + view.Run.Health + " seconds=" + combat.Time);
    }
    private static void WalkDoor()
    {
        string room = view.Bakery.CurrentRoomId;
        Vector2 center = new(view.Run.Config.arena.x, 0);
        for (int i = 0; i < 3000 && view.Bakery.CurrentRoomId == room; i++) Step(.01, (center - view.Run.PlayerPosition).normalized);
        Check(view.Bakery.CurrentRoomId != room, "walk crosses a real forward door " + room);
    }
    private static void Click(string id)
    {
        var button = root.Q<Button>(id); Check(button != null && button.enabledInHierarchy, "UI callback " + id);
        ((Action)typeof(Clickable).GetField("clicked", Private).GetValue(button.clickable))();
        if (view != null && view.gameObject.activeInHierarchy) { view.FlushInput(); view.Render(); }
    }
    private static void CloseView() { var old = view; Click("deliveryExit"); Check(!old.gameObject.activeInHierarchy, "view closed"); view = null; root = owner.rootVisualElement; }
    private static void Resize(int width, int height)
    {
        if (AbsorbMode) width = width == 1280 ? 1600 : 1280;
        if (target != null) { target.Release(); UnityEngine.Object.Destroy(target); }
        target = new RenderTexture(width, height, 24); target.Create();
        owner.panelSettings.targetTexture = target; view.ViewCamera.targetTexture = target; view.Render();
    }
    private static void Capture(string name)
    {
        var prior = RenderTexture.active; RenderTexture.active = target;
        var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); image.Apply(); RenderTexture.active = prior;
        string aspect = target.width == 1280 ? "16x9" : "20x9";
        name = name.Replace("-16x9", "").Replace("-20x9", "") + "-" + aspect;
        File.WriteAllBytes(Path.Combine(output, name + ".png"), image.EncodeToPNG()); UnityEngine.Object.Destroy(image);
    }
    private static void Check(bool pass, string label) { if (!pass) throw new InvalidOperationException("CODE067 FAIL " + label); checks++; Debug.Log("CODE067 PASS " + label); }
    private static void Finish(int code)
    {
        Guard(); SessionState.EraseBool(Key); EditorApplication.update -= Sample;
        DeliveryPlayTestProfile.Release(Key); Time.timeScale = 1; EditorApplication.Exit(code);
    }
}
