using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Delivery.SealPreview
{
    [Serializable] public sealed class SealPreviewText
    {
        public string title, notice, start, pause, closeRun, attack, dodge, special, confirm, completed, failed, closed, preparing, fighting, eligible;
        public string statusFormat, empty, held, player, keys, attackKey, dodgeKey, specialKey, initialSprite;
        public string[] moveKeys, roundNames;
    }
    // CODE-086's UI patterns are copied read-only into this separately owned preview.
    public sealed class SealPreviewWindow : EditorWindow
    {
        public const string AssetRoot = "Assets/Editor/Delivery/SealChallengePreview/";
        private SealPreviewText text;
        private DeliverySealChallenge session;
        private VisualElement field, choices;
        private Label status, hint;
        private readonly HashSet<KeyCode> pressed = new HashSet<KeyCode>();
        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private Vector2 aim = Vector2.right;
        private long input;
        private double last;
        private string renderedState = "";
        public DeliverySealChallenge Session => session;
        public bool Ready => field != null && session != null;
        public bool Paused { get; private set; }
        public int PlayUpdates { get; private set; }
        public int UiActions { get; private set; }
        public static void Guard()
        {
            if (!Application.dataPath.Replace('\\', '/').EndsWith("/evidence/CODE-090/PlayProject/Assets", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Open CODE-090's isolated PlayProject; shared product Editor is not supported.");
        }
        [MenuItem("Tools/Delivery/Seal C isolated preview")]
        public static void Open()
        {
            Guard(); var window = GetWindow<SealPreviewWindow>(true, "C · Development Preview", true);
            window.minSize = new Vector2(880, 650); window.ShowUtility(); window.Focus();
            if (!EditorApplication.isPlaying) EditorApplication.isPlaying = true;
        }
        private void OnEnable()
        { last = EditorApplication.timeSinceStartup; EditorApplication.update += UpdatePreview; EditorApplication.playModeStateChanged += PlayState; }
        private void OnDisable()
        { ClearInput(); session?.Close(); EditorApplication.update -= UpdatePreview; EditorApplication.playModeStateChanged -= PlayState; }
        private void OnLostFocus() => ClearInput();
        private void PlayState(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && field != null) NewRun();
            if (state == PlayModeStateChange.ExitingPlayMode) { ClearInput(); session?.Close(); }
        }
        private static string Read(string file) => File.ReadAllText(Path.Combine(Application.dataPath, "Editor/Delivery/SealChallengePreview", file));
        private static KeyCode Key(string value) => (KeyCode)Enum.Parse(typeof(KeyCode), value, true);
        public void CreateGUI()
        {
            Guard(); text = JsonUtility.FromJson<SealPreviewText>(Read("SealPreviewText.json"));
            rootVisualElement.Clear(); rootVisualElement.focusable = true;
            AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(AssetRoot + "SealPreview.uxml").CloneTree(rootVisualElement);
            rootVisualElement.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>(AssetRoot + "SealPreview.uss"));
            field = rootVisualElement.Q("field"); choices = rootVisualElement.Q("choices");
            status = rootVisualElement.Q<Label>("status"); hint = rootVisualElement.Q<Label>("hint");
            rootVisualElement.Q<Label>("title").text = text.title; rootVisualElement.Q<Label>("notice").text = text.notice; rootVisualElement.Q<Label>("keys").text = text.keys;
            Bind("start", text.start, NewRun); Bind("pause", text.pause, () => { Paused = !Paused; ClearInput(); });
            Bind("closeRun", text.closeRun, () => { ClearInput(); session?.Close(); });
            Bind("attack", text.attack, () => Act(DeliveryAction.Attack)); Bind("dodge", text.dodge, () => Act(DeliveryAction.Dodge));
            var special = rootVisualElement.Q<Button>("special"); special.text = text.special;
            special.RegisterCallback<PointerDownEvent>(e => { if (e.button != 0) return; Act(DeliveryAction.Special); special.CapturePointer(e.pointerId); });
            special.RegisterCallback<PointerUpEvent>(e => { session?.ReleaseSpecial(session.Token); special.ReleasePointer(e.pointerId); });
            special.RegisterCallback<PointerCaptureOutEvent>(_ => session?.ReleaseSpecial(session.Token));
            foreach (var pair in new[] { ("up", 0), ("left", 1), ("down", 2), ("right", 3) })
            {
                var button = rootVisualElement.Q<Button>(pair.Item1); var key = Key(text.moveKeys[pair.Item2]);
                button.RegisterCallback<PointerDownEvent>(e => { pressed.Add(key); button.CapturePointer(e.pointerId); });
                button.RegisterCallback<PointerUpEvent>(e => { pressed.Remove(key); button.ReleasePointer(e.pointerId); });
                button.RegisterCallback<PointerCaptureOutEvent>(_ => pressed.Remove(key));
            }
            rootVisualElement.RegisterCallback<KeyDownEvent>(e =>
            {
                if (!pressed.Add(e.keyCode)) return;
                if (e.keyCode == Key(text.attackKey)) Act(DeliveryAction.Attack);
                if (e.keyCode == Key(text.dodgeKey)) Act(DeliveryAction.Dodge);
                if (e.keyCode == Key(text.specialKey)) Act(DeliveryAction.Special);
            });
            rootVisualElement.RegisterCallback<KeyUpEvent>(e => { pressed.Remove(e.keyCode); if (e.keyCode == Key(text.specialKey)) session?.ReleaseSpecial(session.Token); });
            field.RegisterCallback<PointerDownEvent>(e =>
            {
                if (!Ready) return; var c = session.Battle.Config; Vector2 local = e.localPosition;
                Vector2 world = new Vector2((local.x / field.resolvedStyle.width * 2 - 1) * c.arena.x, (1 - local.y / field.resolvedStyle.height * 2) * c.arena.y);
                aim = (world - session.Battle.PlayerPosition).normalized; field.Focus();
            });
            if (EditorApplication.isPlaying) NewRun(); else hint.text = text.start;
        }
        private void Bind(string name, string label, Action action)
        {
            var b = rootVisualElement.Q<Button>(name); b.text = label;
            b.RegisterCallback<ClickEvent>(_ => { if (!b.enabledInHierarchy) return; UiActions++; action(); Refresh(); field.Focus(); });
        }
        private void Act(DeliveryAction action)
        {
            if (!Ready || Paused || !EditorApplication.isPlaying || EditorApplication.isPaused) return;
            UiActions++; session.Command(session.Token, action, ++input, aim); Refresh();
        }
        private void ClearInput() { pressed.Clear(); if (session != null) session.ReleaseSpecial(session.Token); }
        private void NewRun()
        {
            if (!EditorApplication.isPlaying) return;
            ClearInput(); session?.Close();
            session = new DeliverySealChallenge(JsonUtility.FromJson<DeliverySealChallengeDefinition>(Read("challenge.json")));
            Paused = false; input = 0; aim = Vector2.right; renderedState = ""; Refresh(); field.Focus();
        }
        private Vector2 Movement()
        {
            float x = (pressed.Contains(Key(text.moveKeys[3])) ? 1 : 0) - (pressed.Contains(Key(text.moveKeys[1])) ? 1 : 0);
            float y = (pressed.Contains(Key(text.moveKeys[0])) ? 1 : 0) - (pressed.Contains(Key(text.moveKeys[2])) ? 1 : 0);
            return new Vector2(x, y).normalized;
        }
        private void UpdatePreview()
        {
            double now = EditorApplication.timeSinceStartup, delta = Math.Min(.04, Math.Max(0, now - last)); last = now;
            if (!Ready || !EditorApplication.isPlaying || EditorApplication.isPaused || Paused) return;
            PlayUpdates++; var movement = Movement(); if (movement.sqrMagnitude > 0) aim = movement;
            session.Tick(session.Token, delta, movement); Refresh(); Repaint(); EditorApplication.QueuePlayerLoopUpdate();
        }
        private void Refresh()
        {
            if (!Ready) return;
            bool fighting = session.State == DeliverySealChallengeState.Fighting;
            status.text = string.Format(text.statusFormat, session.RoundIndex + 1, session.TotalRounds, text.roundNames[session.RoundIndex],
                session.Health, session.MaxHealth, session.StoredAttack != null ? text.held : text.empty,
                fighting ? session.Battle.Enemies.FindAll(e => e.Health > 0).Count : 0);
            foreach (string name in new[] { "attack", "dodge", "special", "up", "left", "down", "right" }) rootVisualElement.Q<Button>(name).SetEnabled(fighting && !Paused);
            string state = session.RunId + ":" + session.RoundIndex + ":" + session.State;
            if (state != renderedState)
            {
                renderedState = state; ClearInput(); choices.Clear();
                if (session.State == DeliverySealChallengeState.Eligible)
                {
                    var b = new Button { name = "confirm", text = text.confirm };
                    b.RegisterCallback<ClickEvent>(evt => { UiActions++; session.TryConfirm(session.Token, out _); Refresh(); field.Focus(); }); choices.Add(b);
                }
            }
            switch (session.State)
            {
                case DeliverySealChallengeState.Fighting: hint.text = text.fighting; break;
                case DeliverySealChallengeState.Preparing: hint.text = string.Format(text.preparing, session.PreparationRemaining); break;
                case DeliverySealChallengeState.Eligible: hint.text = text.eligible; break;
                case DeliverySealChallengeState.Completed: hint.text = text.completed; break;
                case DeliverySealChallengeState.Failed: hint.text = text.failed; break;
                case DeliverySealChallengeState.Closed: hint.text = text.closed; break;
            }
            DrawField();
        }
        private Sprite Sprite(string resource)
        { if (string.IsNullOrEmpty(resource)) return null; if (!sprites.TryGetValue(resource, out var sprite)) sprites[resource] = sprite = Resources.Load<Sprite>(resource); return sprite; }
        private void Place(VisualElement element, Vector2 world, float width, float height)
        {
            var bounds = session.Battle.Config.arena;
            element.style.left = (world.x / bounds.x + 1) * .5f * field.resolvedStyle.width - width * .5f;
            element.style.top = (1 - world.y / bounds.y) * .5f * field.resolvedStyle.height - height;
            element.style.width = width; element.style.height = height; element.pickingMode = PickingMode.Ignore; field.Add(element);
        }
        private void Actor(Vector2 point, string resource, string label)
        {
            var image = new Image { sprite = Sprite(resource), scaleMode = ScaleMode.ScaleToFit }; image.AddToClassList("actor"); Place(image, point, 66, 84);
            var caption = new Label(label); caption.AddToClassList("actor-name"); Place(caption, point + new Vector2(0, -.5f), 160, 24);
        }
        private void DrawField()
        {
            field.Clear(); var b = session.Battle; if (b == null) return;
            foreach (var enemy in b.Enemies)
            {
                if (enemy.Health <= 0) continue;
                if (enemy.Phase == DeliveryEnemyPhase.Warning && enemy.Attack != null)
                {
                    var warning = new VisualElement(); warning.AddToClassList("warning");
                    warning.style.backgroundColor = enemy.Attack.Definition.absorbable ? new Color(.6f, .3f, .8f, .35f) : new Color(.9f, .2f, .2f, .35f);
                    float size = enemy.Attack.Definition.kind == "pulse" ? enemy.Attack.Definition.radius * 2 : enemy.Attack.Definition.width * 2;
                    float pixels = Math.Max(20, size / (b.Config.arena.x * 2) * field.resolvedStyle.width);
                    warning.style.borderTopLeftRadius = warning.style.borderTopRightRadius = pixels;
                    warning.style.borderBottomLeftRadius = warning.style.borderBottomRightRadius = pixels;
                    Place(warning, enemy.Position + new Vector2(0, size * .5f), pixels, pixels);
                }
                Actor(enemy.Position, enemy.Profile?.sprite ?? b.Config.enemySprite, text.roundNames[session.RoundIndex] + " " + enemy.Health + " / " + enemy.Guard);
            }
            string playerSprite = text.initialSprite;
            if (b.Step > 0) playerSprite = b.Config.clips[b.Step - 1].sprites[b.Frame];
            else if (b.Absorbing && b.Config.absorbArt != null)
            {
                var art = b.Config.absorbArt; int index = 0;
                while (index + 1 < art.poseStarts.Length && b.AbsorbProgress * b.Config.absorbFlipSeconds >= art.poseStarts[index + 1]) index++;
                playerSprite = art.poseSprites[index];
            }
            else if (Movement().sqrMagnitude > 0)
                playerSprite = b.Config.walk.sprites[(int)(b.Time / b.Config.walk.duration * b.Config.walk.sprites.Length) % b.Config.walk.sprites.Length];
            Actor(b.PlayerPosition, playerSprite, text.player + (session.StoredAttack != null ? " [" + text.held + "]" : ""));
            foreach (var shot in b.Projectiles) if (shot.Active)
            { var element = new VisualElement(); element.AddToClassList("projectile"); Place(element, shot.Position, 12, 12); }
        }
    }
}
