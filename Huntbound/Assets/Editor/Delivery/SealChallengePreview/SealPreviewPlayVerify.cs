using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Delivery.SealPreview
{
    [Serializable] public sealed class SealPreviewPlayReport
    {
        public int frameStart, frameEnd, updates, uiActions, basicDamage, resendDamage, completedRuns, failedRuns, carryHealth, round2Health;
        public long carriedSource;
        public bool naturalDamage, absorbed, carryPreserved, preparationPaused, preparationInputBlocked, retryReset, retryCompleted, spritesLoaded;
        public string level = "Actual isolated Editor Play; synthetic UI events; no terminal/HP injection, human play, product reward or user save";
    }
    [InitializeOnLoad] public static class SealPreviewPlayVerify
    {
        private const string Auto = "CODE090.AutoPlay";
        private static SealPreviewWindow window;
        private static SealPreviewPlayReport report;
        private static DeliveryRun observed;
        private static double started, actionAt, preparationClock, preparationLeft;
        private static int phase, pauseFrames;
        private static Guid failedRun;
        static SealPreviewPlayVerify() { EditorApplication.update += Drive; }
        public static void Run()
        { SealPreviewWindow.Guard(); SessionState.SetBool(Auto, true); SealPreviewWindow.Open(); }
        private static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
        private static void Require(bool value, string message) { if (!value) throw new Exception("CODE090 FAIL: " + message); }
        private static void Log(string message) => File.AppendAllText(Path.Combine(Root, "events.txt"), message + "\n");
        private static void Click(string name)
        {
            var b = window.rootVisualElement.Q<Button>(name); Require(b != null && b.enabledInHierarchy, "Enabled UI button " + name);
            using (var e = ClickEvent.GetPooled()) { e.target = b; b.SendEvent(e); }
            Log("UI " + name + " -> " + window.Session.State + " round " + (window.Session.RoundIndex + 1) + " HP " + window.Session.Health);
        }
        private static void Key(KeyCode key, bool down)
        {
            var native = new Event { type = down ? EventType.KeyDown : EventType.KeyUp, keyCode = key };
            if (down) { using (var e = KeyDownEvent.GetPooled(native)) { e.target = window.rootVisualElement; window.rootVisualElement.SendEvent(e); } }
            else { using (var e = KeyUpEvent.GetPooled(native)) { e.target = window.rootVisualElement; window.rootVisualElement.SendEvent(e); } }
        }
        private static void Move(Vector2 direction)
        {
            foreach (var pair in new[] { (KeyCode.W, direction.y > .3f), (KeyCode.S, direction.y < -.3f), (KeyCode.D, direction.x > .3f), (KeyCode.A, direction.x < -.3f) }) Key(pair.Item1, pair.Item2);
        }
        private static void Basic(double now)
        {
            var b = window.Session.Battle; var target = b.Enemies.Find(e => e.Health > 0); if (target == null) return;
            Vector2 offset = target.Position - b.PlayerPosition;
            Move(offset.magnitude > b.Config.range * .7f ? offset.normalized : Vector2.zero);
            if (now >= actionAt) { Key(KeyCode.J, true); Key(KeyCode.J, false); actionAt = now + .15; }
        }
        private static void Drive()
        {
            if (!SessionState.GetBool(Auto, false) || !EditorApplication.isPlaying) return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate(); window = EditorWindow.GetWindow<SealPreviewWindow>();
                if (!window.Ready) return;
                var s = window.Session; var b = s.Battle; double now = EditorApplication.timeSinceStartup;
                if (report == null)
                {
                    report = new SealPreviewPlayReport { frameStart = Time.frameCount }; started = now;
                    report.spritesLoaded = Resources.Load<Sprite>("Delivery/Art/lem-attack-01-01") != null && Resources.Load<Sprite>(b.Config.enemySprite) != null;
                    File.WriteAllText(Path.Combine(Root, "events.txt"), "Actual C Play; synthetic UI keyboard/click events. No HP/terminal injection.\n");
                    Click("start"); return;
                }
                Require(now - started < 240, "Play timeout");
                if (!ReferenceEquals(observed, b))
                {
                    observed = b;
                    Require(Resources.Load<Sprite>(b.Config.enemySprite) != null, "Round sprite exists");
                    b.Trace += line => { if (line.Contains("hurt damage=") || line.Contains("absorb-start") || line.Contains("resend-start") || line.Contains("end")) Log("Model " + line); };
                    b.EnemyDamaged += hit => { if (hit.Kind == DeliveryDamageKind.Basic) report.basicDamage += hit.ActualHpDamage; else report.resendDamage += hit.ActualHpDamage; };
                    Log("Actual new battle round " + (s.RoundIndex + 1) + " HP " + b.Health + " carry " + b.Envelope + " sprite " + b.Config.enemySprite);
                }
                if (phase == 0)
                {
                    if (b.Health < b.Config.health) report.naturalDamage = true;
                    if (b.Envelope)
                    { report.absorbed = true; Key(KeyCode.L, false); phase = 1; Log("Natural dash absorbed; keep envelope until R2"); }
                    else if (report.naturalDamage && b.AbsorbCandidate != null)
                    { int before = window.UiActions; Key(KeyCode.L, true); Key(KeyCode.L, false); Log("UI absorb attempt actions " + before + "->" + window.UiActions + " envelope " + b.Envelope + " state " + s.State); }
                    Require(s.State == DeliverySealChallengeState.Fighting, "First round remains alive until absorption");
                    return;
                }
                if (phase == 1)
                {
                    if (s.State == DeliverySealChallengeState.Fighting) { Basic(now); return; }
                    Require(s.State == DeliverySealChallengeState.Preparing && s.StoredAttack != null, "Actual R1 win enters preparation with held envelope");
                    report.carryHealth = s.Health; report.carriedSource = s.StoredAttack.SourceInstanceId;
                    Require(s.Health == b.Result.Health && s.Health > 0 && s.Health < s.MaxHealth && s.ClearedRounds == 1 && s.Completion == null, "R1 boundary HP without healing/completion");
                    Move(Vector2.zero); Key(KeyCode.J, true); Key(KeyCode.J, false);
                    report.preparationInputBlocked = b.State == DeliveryState.Closed && b.Step == 0 && s.State == DeliverySealChallengeState.Preparing;
                    preparationClock = s.Time; preparationLeft = s.PreparationRemaining;
                    Click("pause"); pauseFrames = 0; phase = 2; return;
                }
                if (phase == 2)
                {
                    if (++pauseFrames < 10) return;
                    Require(s.Time == preparationClock && s.PreparationRemaining == preparationLeft && window.Paused, "Pause preserves preparation countdown");
                    report.preparationPaused = true; Click("pause"); phase = 3; return;
                }
                if (phase == 3)
                {
                    if (s.State == DeliverySealChallengeState.Preparing) return;
                    Require(s.State == DeliverySealChallengeState.Fighting && s.RoundIndex == 1 && s.Health == report.carryHealth && b.Health == report.carryHealth,
                        "R2 starts with R1 remaining HP");
                    Require(s.StoredAttack?.SourceInstanceId == report.carriedSource && b.StoredAttack?.SourceInstanceId == report.carriedSource && !b.Resending && !b.Queued,
                        "R2 carries unused source; old input cannot auto-resend");
                    report.round2Health = s.Health; report.carryPreserved = true;
                    Log("Carry R1->R2 HP " + s.Health + " source " + report.carriedSource);
                    Key(KeyCode.L, true); Key(KeyCode.L, false); phase = 4; return;
                }
                if (phase == 4)
                {
                    if (s.State == DeliverySealChallengeState.Fighting) { Basic(now); return; }
                    Require(s.State == DeliverySealChallengeState.Eligible && s.ClearedRounds == 2 && s.Completion == null && report.resendDamage > 0,
                        "Actual carried resend damage and two wins give eligibility, not automatic completion");
                    Click("confirm"); Require(s.State == DeliverySealChallengeState.Completed && s.Completion.TestOnly, "Explicit TEST completion");
                    report.completedRuns++; Click("start"); failedRun = window.Session.RunId; phase = 5; return;
                }
                if (phase == 5)
                {
                    // Intentionally idle until natural attacks kill the character; do not call Hurt/set HP.
                    Require(s.State == DeliverySealChallengeState.Fighting || s.State == DeliverySealChallengeState.Failed, "Failure trial has no injected victory");
                    if (s.State != DeliverySealChallengeState.Failed) return;
                    Require(s.Health == 0 && s.StoredAttack == null && s.Completion == null && s.ClearedRounds == 0, "Actual natural death has no carry/completion");
                    report.failedRuns++; Log("Natural enemy attacks caused actual Failed HP0"); Click("start");
                    s = window.Session;
                    report.retryReset = s.RunId != failedRun && s.RoundIndex == 0 && s.Health == s.MaxHealth && s.StoredAttack == null && s.ClearedRounds == 0 && s.Completion == null;
                    Require(report.retryReset, "Retry resets whole challenge to R1/max HP/empty envelope/new identity");
                    phase = 6; return;
                }
                if (phase == 6)
                {
                    if (s.State == DeliverySealChallengeState.Fighting) { Basic(now); return; }
                    if (s.State == DeliverySealChallengeState.Preparing) { Move(Vector2.zero); return; }
                    Require(s.State == DeliverySealChallengeState.Eligible && s.ClearedRounds == 2, "Retry actually clears both rounds");
                    Click("confirm"); report.completedRuns++; report.retryCompleted = s.State == DeliverySealChallengeState.Completed;
                    Finish();
                }
            }
            catch (Exception error)
            { SessionState.SetBool(Auto, false); Debug.LogException(error); File.WriteAllText(Path.Combine(Root, "failure.txt"), error.ToString()); EditorApplication.Exit(1); }
        }
        private static void Finish()
        {
            report.frameEnd = Time.frameCount; report.updates = window.PlayUpdates; report.uiActions = window.UiActions;
            Require(report.frameEnd > report.frameStart + 10 && report.updates > 10, "Real Play frames/model updates advance");
            Require(report.spritesLoaded && report.absorbed && report.naturalDamage && report.carryPreserved && report.preparationPaused && report.preparationInputBlocked,
                "Sprites/actual damage/absorption/carry/preparation verified");
            Require(report.completedRuns == 2 && report.failedRuns == 1 && report.retryReset && report.retryCompleted && report.basicDamage > 0 && report.resendDamage > 0,
                "Two complete runs around a natural failure; no fake terminal state");
            File.WriteAllText(Path.Combine(Root, "play-result.json"), JsonUtility.ToJson(report, true));
            Log("CODE090 PLAY PASS; no HP/result injection, product reward or user save");
            SessionState.SetBool(Auto, false); EditorApplication.Exit(0);
        }
    }
}
