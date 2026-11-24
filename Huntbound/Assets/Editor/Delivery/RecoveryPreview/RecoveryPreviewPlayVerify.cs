using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Delivery.RecoveryPreview
{
    [Serializable] public sealed class RecoveryPreviewPlayReport
    {
        public int frameStart, frameEnd, updates, uiActions, basicDamage, resendDamage, clearedRuns, choices, branches, supplyUses;
        public bool moved, dodged, absorbed, naturalDamage, pausedClock, spritesLoaded;
        public string level = "Isolated EditorWindow during real Play Mode; synthetic UI keyboard/click events; no human/manual/mobile/product reward test";
    }
    [InitializeOnLoad] public static class RecoveryPreviewPlayVerify
    {
        private const string Auto = "CODE086.AutoPlay";
        private static RecoveryPreviewPlayReport report;
        private static RecoveryPreviewWindow window;
        private static DeliveryRun observed;
        private static double started, actionAt, phaseAt;
        private static int phase, pauseFrames;
        private static double pausedTime;
        private static Vector2 beforeMove;
        private static bool specialDown;
        static RecoveryPreviewPlayVerify() { EditorApplication.update += Drive; }
        public static void Run()
        {
            RecoveryPreviewWindow.Guard();
            SessionState.SetBool(Auto, true);
            RecoveryPreviewWindow.Open();
        }
        private static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
        private static void Require(bool condition, string label) { if (!condition) throw new Exception("CODE086 FAIL: " + label); }
        private static void Log(string value) => File.AppendAllText(Path.Combine(Root, "events.txt"), value + "\n");
        private static void Click(string name)
        {
            var button = window.rootVisualElement.Q<Button>(name);
            Require(button != null && button.enabledInHierarchy, "Enabled UI button " + name);
            using (var e = ClickEvent.GetPooled()) { e.target = button; button.SendEvent(e); }
            Log("UI click " + name + " -> " + window.Session.State + " / " + window.Session.CurrentNode.id);
        }
        private static void Key(KeyCode key, bool down)
        {
            var native = new Event { type = down ? EventType.KeyDown : EventType.KeyUp, keyCode = key };
            if (down) { using (var e = KeyDownEvent.GetPooled(native)) window.rootVisualElement.SendEvent(e); }
            else { using (var e = KeyUpEvent.GetPooled(native)) window.rootVisualElement.SendEvent(e); }
        }
        private static void Move(Vector2 direction)
        {
            foreach (var pair in new[] { (KeyCode.W, direction.y > .3f), (KeyCode.S, direction.y < -.3f), (KeyCode.D, direction.x > .3f), (KeyCode.A, direction.x < -.3f) })
                Key(pair.Item1, pair.Item2);
        }
        private static void Drive()
        {
            if (!SessionState.GetBool(Auto, false) || !EditorApplication.isPlaying) return;
            try
            {
                EditorApplication.QueuePlayerLoopUpdate();
                window = EditorWindow.GetWindow<RecoveryPreviewWindow>();
                if (!window.Ready) return;
                if (report == null)
                {
                    report = new RecoveryPreviewPlayReport { frameStart = Time.frameCount };
                    started = EditorApplication.timeSinceStartup; phaseAt = started;
                    File.WriteAllText(Path.Combine(Root, "events.txt"), "Entered actual Unity Play Mode; synthetic UI events only.\n");
                    beforeMove = window.Session.Battle.PlayerPosition;
                    report.spritesLoaded = Resources.Load<Sprite>("Delivery/Art/lem-attack-01-01") != null && Resources.Load<Sprite>(window.Session.Battle.Enemies[0].Profile.sprite) != null;
                }
                double now = EditorApplication.timeSinceStartup;
                Require(now - started < 180, "Play verification timeout");
                var session = window.Session; var battle = session.Battle;
                if (!ReferenceEquals(observed, battle))
                {
                    observed = battle;
                    battle.EnemyDamaged += hit =>
                    {
                        if (hit.Kind == DeliveryDamageKind.Basic) report.basicDamage += hit.ActualHpDamage;
                        if (hit.Kind == DeliveryDamageKind.Resend) report.resendDamage += hit.ActualHpDamage;
                    };
                    Log("Battle " + session.CurrentNode.id + " actual roster " + battle.Enemies.Count + " hp " + battle.Health);
                }
                if (phase == 0 && Time.frameCount > report.frameStart + 5)
                {
                    pausedTime = battle.Time; Click("pause"); phase = 1; pauseFrames = 0; return;
                }
                if (phase == 1)
                {
                    if (++pauseFrames < 8) return;
                    Require(battle.Time == pausedTime && window.Paused, "UI pause stops model clock while Unity frames advance");
                    report.pausedClock = true; Click("pause"); Move(Vector2.left); phase = 2; phaseAt = now; return;
                }
                if (phase == 2)
                {
                    if (now - phaseAt < .1) return;
                    report.moved = battle.PlayerPosition != beforeMove;
                    Key(KeyCode.K, true); report.dodged = battle.Dodging; phase = 3; phaseAt = now; return;
                }
                if (phase == 3)
                {
                    if (now - phaseAt < .25) return;
                    Move(Vector2.right); phase = 4; phaseAt = now; return;
                }
                if (phase == 4)
                {
                    if (now - phaseAt < .05) return;
                    Move(Vector2.zero); Key(KeyCode.K, false); phase = 5; return;
                }
                if (phase < 5) return;
                Require(session.State != Delivery.RecoveryExpedition.RecoveryState.Failed, "UI play survives actual attacks");
                if (session.State == Delivery.RecoveryExpedition.RecoveryState.Fighting)
                {
                    if (battle.Health < battle.Config.health) report.naturalDamage = true;
                    if (!report.absorbed)
                    {
                        if (battle.Envelope)
                        {
                            report.absorbed = true; Key(KeyCode.L, false); specialDown = false; Log("Actual natural dash absorbed");
                        }
                        else if (report.naturalDamage && battle.AbsorbCandidate != null && !specialDown)
                        { Key(KeyCode.L, true); specialDown = true; }
                        return;
                    }
                    var target = battle.Enemies.Find(e => e.Health > 0);
                    if (target == null) return;
                    Vector2 offset = target.Position - battle.PlayerPosition;
                    Move(offset.magnitude > battle.Config.range * .7f ? offset.normalized : Vector2.zero);
                    if (battle.Envelope && !battle.Absorbing)
                    { Key(KeyCode.L, true); Key(KeyCode.L, false); }
                    if (now >= actionAt)
                    { Key(KeyCode.J, true); Key(KeyCode.J, false); actionAt = now + .15; }
                    return;
                }
                Move(Vector2.zero); Key(KeyCode.L, false);
                switch (session.State)
                {
                    case Delivery.RecoveryExpedition.RecoveryState.ChoosingBuff:
                        Capture("buff-choice-" + report.clearedRuns + ".png");
                        Click("buff-" + session.OfferedBuffs[0]); report.choices++; break;
                    case Delivery.RecoveryExpedition.RecoveryState.ChoosingRoute:
                        Click(report.clearedRuns == 0 ? "safe" : "risk"); report.branches++; break;
                    case Delivery.RecoveryExpedition.RecoveryState.Moving: Click("advance"); break;
                    case Delivery.RecoveryExpedition.RecoveryState.Supply:
                        var supply = window.rootVisualElement.Q<Button>("supply");
                        if (supply.enabledInHierarchy) { Click("supply"); report.supplyUses++; }
                        else Click("skip"); break;
                    case Delivery.RecoveryExpedition.RecoveryState.Eligible:
                        Log("Actual final boss eligibility " + session.Capture().branch + " HP " + session.Health);
                        Capture("final-" + report.clearedRuns + ".png"); report.clearedRuns++;
                        if (report.clearedRuns == 1)
                        { window.rootVisualElement.Q<IntegerField>("seed").value = 1; Click("start"); }
                        else Finish(); break;
                }
            }
            catch (Exception error)
            {
                SessionState.SetBool(Auto, false); Debug.LogException(error);
                File.WriteAllText(Path.Combine(Root, "failure.txt"), error.ToString()); EditorApplication.Exit(1);
            }
        }
        private static void Capture(string file)
        {
            Log("No desktop capture: visual preview is checked separately through window-targeted computer use.");
        }
        private static void Finish()
        {
            report.frameEnd = Time.frameCount; report.updates = window.PlayUpdates; report.uiActions = window.UiActions;
            Require(report.frameEnd > report.frameStart + 10 && report.updates > 10, "Real Play frames and model updates advance");
            Require(report.moved && report.dodged && report.absorbed && report.naturalDamage && report.pausedClock && report.spritesLoaded, "Move/dodge/natural damage/absorb/pause/assets");
            Require(report.basicDamage > 0 && report.resendDamage > 0 && report.choices == 2 && report.branches == 2 && report.supplyUses >= 1, "Real damage, choices, both routes and usable supply");
            File.WriteAllText(Path.Combine(Root, "play-result.json"), JsonUtility.ToJson(report, true));
            Log("CODE086 PLAY PASS; real model combat; synthetic UI input; no user save or rewards");
            SessionState.SetBool(Auto, false); EditorApplication.Exit(0);
        }
    }
}
