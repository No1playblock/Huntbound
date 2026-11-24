using System;
using System.IO;
using System.Collections.Generic;
using Delivery.RecoveryExpedition;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Delivery.RecoveryPreview
{
    [Serializable] public sealed class RecoveryPreviewText
    {
        public string title, notice, start, pause, abandon, attack, dodge, special, safe, risk, advance, supply, skip;
        public string eligible, failed, abandoned, chooseBuff, chooseRoute, fighting, keys, statusFormat, empty, held, player;
        public string[] moveKeys, buffIds, buffNames;
        public string attackKey, dodgeKey, specialKey, initialSprite;
        public int defaultSeed;
    }
    public sealed class RecoveryPreviewWindow : EditorWindow
    {
        public const string AssetRoot = "Assets/Editor/Delivery/RecoveryPreview/";
        private RecoveryPreviewText text;
        private readonly HashSet<KeyCode> pressed = new HashSet<KeyCode>();
        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private RecoveryBattleAdapter session;
        private VisualElement field, choices;
        private Label status, hint;
        private Vector2 aim = Vector2.right;
        private long input;
        private double last;
        private string renderedToken = "";
        public RecoveryBattleAdapter Session => session;
        public int PlayUpdates { get; private set; }
        public int UiActions { get; private set; }
        public bool Ready => field != null && session != null;
        public bool Paused { get; private set; }
        public static void Guard()
        {
            if (!Application.dataPath.Replace('\\', '/').EndsWith("/evidence/CODE-086/PlayProject/Assets", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Open the CODE-086 isolated PlayProject. Shared product Editor is not supported.");
        }
        [MenuItem("Tools/Delivery/Recovery B isolated preview")]
        public static void Open()
        {
            Guard(); var window = GetWindow<RecoveryPreviewWindow>(true, "B · Development Preview", true);
            window.titleContent = new GUIContent("B · Development Preview");
            window.minSize = new Vector2(880, 650); window.ShowUtility(); window.Focus();
            if (!EditorApplication.isPlaying) EditorApplication.isPlaying = true;
        }
        private void OnEnable()
        {
            EditorApplication.update += UpdatePreview;
            EditorApplication.playModeStateChanged += PlayState;
            last = EditorApplication.timeSinceStartup;
        }
        private void OnDisable()
        {
            ClearInput(); session?.Abandon(session.Token);
            EditorApplication.update -= UpdatePreview;
            EditorApplication.playModeStateChanged -= PlayState;
        }
        private void PlayState(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && field != null) NewRun();
            if (state == PlayModeStateChange.ExitingPlayMode) { ClearInput(); session?.Abandon(session.Token); }
        }
        private void OnLostFocus() => ClearInput();
        public void CreateGUI()
        {
            Guard();
            text = JsonUtility.FromJson<RecoveryPreviewText>(Read("RecoveryPreviewText.json"));
            rootVisualElement.Clear();
            AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(AssetRoot + "RecoveryPreview.uxml").CloneTree(rootVisualElement);
            rootVisualElement.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>(AssetRoot + "RecoveryPreview.uss"));
            rootVisualElement.focusable = true;
            field = rootVisualElement.Q("field"); choices = rootVisualElement.Q("choices");
            status = rootVisualElement.Q<Label>("status"); hint = rootVisualElement.Q<Label>("hint");
            rootVisualElement.Q<Label>("title").text = text.title;
            rootVisualElement.Q<Label>("notice").text = text.notice;
            rootVisualElement.Q<Label>("keys").text = text.keys;
            rootVisualElement.Q<IntegerField>("seed").value = text.defaultSeed;
            Bind("start", text.start, NewRun);
            Bind("pause", text.pause, () => { Paused = !Paused; ClearInput(); });
            Bind("abandon", text.abandon, () => { session?.Abandon(session.Token); ClearInput(); Refresh(); });
            Bind("attack", text.attack, () => Act(DeliveryAction.Attack));
            Bind("dodge", text.dodge, () => Act(DeliveryAction.Dodge));
            var special = rootVisualElement.Q<Button>("special"); special.text = text.special;
            special.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { Act(DeliveryAction.Special); special.CapturePointer(e.pointerId); } });
            special.RegisterCallback<PointerUpEvent>(e => { session?.ReleaseSpecial(session.Token); special.ReleasePointer(e.pointerId); });
            special.RegisterCallback<PointerCaptureOutEvent>(_ => session?.ReleaseSpecial(session.Token));
            foreach (var pair in new[] { ("up", 0), ("left", 1), ("down", 2), ("right", 3) })
            {
                var button = rootVisualElement.Q<Button>(pair.Item1); var key = Key(text.moveKeys[pair.Item2]);
                button.RegisterCallback<PointerDownEvent>(e => { pressed.Add(key); button.CapturePointer(e.pointerId); });
                button.RegisterCallback<PointerUpEvent>(e => { pressed.Remove(key); button.ReleasePointer(e.pointerId); });
                button.RegisterCallback<PointerCaptureOutEvent>(_ => pressed.Remove(key));
            }
            rootVisualElement.RegisterCallback<KeyDownEvent>(KeyDown);
            rootVisualElement.RegisterCallback<KeyUpEvent>(e => { pressed.Remove(e.keyCode); if (e.keyCode == Key(text.specialKey)) session?.ReleaseSpecial(session.Token); });
            field.RegisterCallback<PointerDownEvent>(e =>
            {
                if (session?.Battle == null) return;
                Vector2 local = e.localPosition;
                Vector2 world = new Vector2((local.x / field.resolvedStyle.width * 2 - 1) * session.Battle.Config.arena.x,
                    (1 - local.y / field.resolvedStyle.height * 2) * session.Battle.Config.arena.y);
                aim = (world - session.Battle.PlayerPosition).normalized; field.Focus();
            });
            if (EditorApplication.isPlaying) NewRun();
            else hint.text = text.start;
        }
        private static string Read(string name) => File.ReadAllText(Path.Combine(Application.dataPath, "Editor/Delivery/RecoveryPreview", name));
        private static KeyCode Key(string key) => (KeyCode)Enum.Parse(typeof(KeyCode), key, true);
        private void Bind(string name, string label, Action action)
        { var button = rootVisualElement.Q<Button>(name); button.text = label; button.RegisterCallback<ClickEvent>(_ => { if (!button.enabledInHierarchy) return; UiActions++; action(); Refresh(); field.Focus(); }); }
        private void KeyDown(KeyDownEvent e)
        {
            if (!pressed.Add(e.keyCode)) return;
            if (e.keyCode == Key(text.attackKey)) Act(DeliveryAction.Attack);
            if (e.keyCode == Key(text.dodgeKey)) Act(DeliveryAction.Dodge);
            if (e.keyCode == Key(text.specialKey)) Act(DeliveryAction.Special);
        }
        private void Act(DeliveryAction action)
        { if (session == null || Paused || !EditorApplication.isPlaying || EditorApplication.isPaused) return; UiActions++; session.TryCommand(session.Token, action, ++input, aim); Refresh(); }
        private void ClearInput() { pressed.Clear(); if (session != null) session.ReleaseSpecial(session.Token); }
        private void NewRun()
        {
            if (!EditorApplication.isPlaying) return;
            session?.Abandon(session.Token); ClearInput();
            var route = JsonUtility.FromJson<RecoveryDefinition>(Read("route.json"));
            var combat = JsonUtility.FromJson<RecoveryBattleDefinition>(Read("battles.json"));
            var first = combat.encounters[0].combat;
            var identity = new RecoveryStart { profileId = "fe057d55-778a-4262-92fb-c2d0820c0001", runId = Guid.NewGuid().ToString("D"),
                seed = rootVisualElement.Q<IntegerField>("seed").value,
                loadout = new RecoveryStats { maximumHealth = first.health, basicHp = first.attackDamage, basicGuard = first.guardDamage,
                    resendHp = first.resends[0].damage, resendGuard = first.resends[0].guardDamage } };
            session = new RecoveryBattleAdapter(route, identity, combat); session.TryStart(session.Token);
            Paused = false; aim = Vector2.right; renderedToken = ""; input = 0; Refresh();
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
            PlayUpdates++;
            var move = Movement(); if (move.sqrMagnitude > 0) aim = move;
            session.TryTick(session.Token, delta, move); Refresh(); Repaint();
            EditorApplication.QueuePlayerLoopUpdate();
        }
        private string BuffName(string id)
        { int i = Array.IndexOf(text.buffIds, id); return i < 0 ? text.empty : text.buffNames[i]; }
        private void Refresh()
        {
            if (!Ready) return;
            var battle = session.Battle;
            bool fighting = session.State == RecoveryState.Fighting;
            status.text = string.Format(text.statusFormat, session.CurrentNode.id, fighting ? battle.Health : session.Health,
                session.EffectiveStats.maximumHealth, (fighting ? battle.Envelope : session.StoredAttack != null) ? text.held : text.empty,
                fighting ? battle.Enemies.FindAll(e => e.Health > 0).Count : 0, BuffName(session.Capture().selectedBuff));
            foreach (string name in new[] { "attack", "dodge", "special", "up", "left", "down", "right" }) rootVisualElement.Q<Button>(name).SetEnabled(fighting && !Paused);
            if (fighting) hint.text = text.fighting;
            string token = session.Token.Revision + ":" + session.State;
            if (token != renderedToken)
            {
                renderedToken = token; ClearInput(); choices.Clear();
                switch (session.State)
                {
                    case RecoveryState.ChoosingBuff:
                        hint.text = text.chooseBuff;
                        foreach (string id in session.OfferedBuffs) Choice("buff-" + id, BuffName(id), () => session.ChooseBuff(session.Token, id));
                        Choice("skip", text.skip, () => session.ChooseBuff(session.Token, "")); break;
                    case RecoveryState.ChoosingRoute:
                        hint.text = text.chooseRoute;
                        Choice("safe", text.safe, () => session.ChooseBranch(session.Token, "safe"));
                        Choice("risk", text.risk, () => session.ChooseBranch(session.Token, "risk")); break;
                    case RecoveryState.Moving:
                        hint.text = text.advance;
                        Choice("advance", text.advance, () => { session.Advance(session.Token); if (session.State == RecoveryState.Fighting) session.TryStart(session.Token); }); break;
                    case RecoveryState.Supply:
                        hint.text = text.supply;
                        Choice("supply", text.supply, () => session.ResolveSupply(session.Token, true)).SetEnabled(session.Health < session.EffectiveStats.maximumHealth);
                        Choice("skip", text.skip, () => session.ResolveSupply(session.Token, false)); break;
                    case RecoveryState.Eligible: hint.text = text.eligible; break;
                    case RecoveryState.Failed: hint.text = text.failed; break;
                    case RecoveryState.Abandoned: hint.text = text.abandoned; break;
                }
            }
            DrawField();
        }
        private Button Choice(string name, string label, Action action)
        { var b = new Button { name = name, text = label }; b.RegisterCallback<ClickEvent>(_ => { if (!b.enabledInHierarchy) return; UiActions++; action(); Refresh(); field.Focus(); }); choices.Add(b); return b; }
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
                    bool marked = enemy.Attack.Definition.absorbable;
                    warning.style.backgroundColor = marked ? new Color(.6f, .3f, .8f, .35f) : new Color(.9f, .2f, .2f, .35f);
                    float size = enemy.Attack.Definition.kind == "pulse" ? enemy.Attack.Definition.radius * 2 : enemy.Attack.Definition.width * 2;
                    float pixels = Math.Max(20, size / (b.Config.arena.x * 2) * field.resolvedStyle.width);
                    warning.style.borderTopLeftRadius = pixels; warning.style.borderTopRightRadius = pixels;
                    warning.style.borderBottomLeftRadius = pixels; warning.style.borderBottomRightRadius = pixels;
                    Place(warning, enemy.Position + new Vector2(0, size * .5f), pixels, pixels);
                }
                Actor(enemy.Position, enemy.Profile.sprite, enemy.Profile.displayName + " " + enemy.Health + " / " + enemy.Guard);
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
            Actor(b.PlayerPosition, playerSprite, text.player + (b.Envelope ? " [" + text.held + "]" : ""));
            foreach (var shot in b.Projectiles) if (shot.Active)
            { var element = new VisualElement(); element.AddToClassList("projectile"); Place(element, shot.Position, 12, 12); }
        }
    }
}
