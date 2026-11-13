using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class HuntView : MonoBehaviour
{
    [SerializeField] private TextAsset configuration;
    [SerializeField] private StyleSheet styles;
    [SerializeField] private Camera arenaCamera;
    [SerializeField] private SpriteRenderer floor, player, enemy, warning;
    [SerializeField] private Sprite fieldSprite, bossSprite, dayArena, nightArena;
    private bool hardHunt;

    public event System.Action<HuntCombatCue> CombatCue;
    public int StrikeIndex => hunt?.StrikeIndex ?? 0;
    public bool IsSlashPreparing => hunt?.SlashPreparing == true;
    public bool IsBossActive => hunt?.BossActive == true;

    private HuntConfig config;
    private HuntRun hunt;
    private HuntRun.Screen renderedScreen;
    private VisualElement safe, hud, menu, stick, thumb;
    private Button attack, dodge, skill, slash;
    private Label playerHp, enemyHp, phase, feedback;
    private Vector2 movement;
    private int? stickPointer;
    private bool screenRendered, renderedBoss;
    private Rect currentSafeArea;
    private Color playerBaseColor, enemyBaseColor, enemyFlashColor;
    private float feedbackUntil, playerFlashUntil, enemyFlashUntil;

    private void Start()
    {
        config = HuntConfig.Parse(configuration);
        HuntProgress progress = null;
        if (PlayerPrefs.HasKey(config.saveKey))
        {
            try
            {
                progress = JsonUtility.FromJson<HuntProgress>(PlayerPrefs.GetString(config.saveKey));
            }
            catch (System.ArgumentException)
            {
                Debug.LogWarning("Ignoring invalid hunt progress.");
            }
        }
        hunt = new HuntRun(config, progress);
        hunt.CombatCue += HandleCombatCue;
        hunt.Feedback += ShowFeedback;
        playerBaseColor = player.color;
        enemyBaseColor = enemy.color;
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.styleSheets.Add(styles);
        root.style.unityFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        safe = Element("screen", false);
        root.Add(safe);
        menu = Element("menu", false);
        hud = Element("hud", false);
        safe.Add(menu);
        safe.Add(hud);
        BuildHud();
        Render();
    }

    private void Update()
    {
        hunt.Tick(Mathf.Min(Time.deltaTime, Time.maximumDeltaTime), movement);
        Render();
    }

    private void BuildHud()
    {
        var stats = Element("stats", false);
        playerHp = Caption();
        enemyHp = Caption();
        phase = Caption(null, "state");
        feedback = Caption(null, "combat-feedback");
        stats.Add(playerHp);
        stats.Add(enemyHp);
        stats.Add(phase);
        stats.Add(feedback);
        hud.Add(stats);

        var controls = Element("controls", false);
        attack = Action(config.attackName, hunt.Attack);
        dodge = Action(config.dodgeName, () => hunt.Dodge(movement));
        skill = Action(config.skillName, hunt.Skill);
        slash = Action(config.slashName, hunt.DownwardSlash);
        controls.Add(slash);
        controls.Add(dodge);
        controls.Add(skill);
        controls.Add(attack);
        hud.Add(controls);

        stick = Element("stick");
        thumb = Element("stick-thumb", false);
        stick.Add(thumb);
        stick.Add(Caption(config.moveName, "stick-text"));
        stick.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (stickPointer.HasValue)
                return;
            stickPointer = evt.pointerId;
            stick.CapturePointer(evt.pointerId);
            MoveStick(evt.localPosition);
        });
        stick.RegisterCallback<PointerMoveEvent>(evt =>
        {
            if (stickPointer == evt.pointerId)
                MoveStick(evt.localPosition);
        });
        stick.RegisterCallback<PointerUpEvent>(evt => ReleaseStick(evt.pointerId));
        stick.RegisterCallback<PointerCancelEvent>(evt => ReleaseStick(evt.pointerId));
        stick.RegisterCallback<PointerCaptureOutEvent>(evt => ReleaseStick(evt.pointerId));
        hud.Add(stick);
    }

    private void MoveStick(Vector2 point)
    {
        Vector2 size = stick.contentRect.size;
        if (size.x <= 0 || size.y <= 0)
            return;
        Vector2 offset = point - size * 0.5f;
        float travel = (size.x - thumb.resolvedStyle.width) * 0.5f;
        if (travel <= 0)
            return;
        Vector2 axis = Vector2.ClampMagnitude(offset / travel, 1);
        movement = new Vector2(axis.x, -axis.y);
        thumb.style.translate = new Translate(axis.x * travel, axis.y * travel);
    }

    private void ReleaseStick(int pointer)
    {
        if (stickPointer != pointer)
            return;
        stickPointer = null;
        movement = Vector2.zero;
        thumb.style.translate = new Translate(0, 0);
        if (stick.HasPointerCapture(pointer))
            stick.ReleasePointer(pointer);
    }

    private void Render()
    {
        if (currentSafeArea != Screen.safeArea)
        {
            currentSafeArea = Screen.safeArea;
            safe.style.marginLeft = Length.Percent(currentSafeArea.xMin / Screen.width * 100);
            safe.style.marginRight = Length.Percent((Screen.width - currentSafeArea.xMax) / Screen.width * 100);
            safe.style.marginTop = Length.Percent((Screen.height - currentSafeArea.yMax) / Screen.height * 100);
            safe.style.marginBottom = Length.Percent(currentSafeArea.yMin / Screen.height * 100);
        }
        bool battle = hunt.State == HuntRun.Screen.Battle;
        if (!screenRendered || renderedScreen != hunt.State)
        {
            if (stickPointer.HasValue)
                ReleaseStick(stickPointer.Value);
            screenRendered = true;
            renderedScreen = hunt.State;
            hud.style.display = battle ? DisplayStyle.Flex : DisplayStyle.None;
            menu.style.display = battle ? DisplayStyle.None : DisplayStyle.Flex;
            if (hunt.State == HuntRun.Screen.Victory)
                Save();
            if (!battle)
            {
                feedbackUntil = playerFlashUntil = enemyFlashUntil = 0;
                feedback.RemoveFromClassList("combat-feedback-visible");
                BuildMenu();
            }
        }

        floor.enabled = player.enabled = enemy.enabled = battle;
        warning.enabled = battle && hunt.Phase == HuntRun.EnemyPhase.Warning;
        if (!battle)
            return;

        RenderArena();
        playerHp.text = string.Format(config.playerInfo, hunt.PlayerHealth, config.health);
        enemyHp.text = string.Format(config.enemyInfo, hunt.EnemyHealth, hunt.Guard);
        phase.text = hunt.Phase switch
        {
            HuntRun.EnemyPhase.Warning => string.Format(config.clearWarning, hunt.StrikeIndex, hunt.Enemy.strikes),
            HuntRun.EnemyPhase.Stagger => config.staggerName,
            _ => string.Empty
        };
        slash.style.display = hunt.SlashUnlocked ? DisplayStyle.Flex : DisplayStyle.None;
        slash.EnableInClassList("action-unavailable", !hunt.CanSlash);
        attack.EnableInClassList("action-unavailable", !hunt.CanAttack);
        dodge.EnableInClassList("action-unavailable", !hunt.CanDodge);
        skill.EnableInClassList("action-unavailable", !hunt.CanUseSkill || hunt.Guard == 0);
        if (feedbackUntil > 0 && Time.unscaledTime >= feedbackUntil)
        {
            feedbackUntil = 0;
            feedback.RemoveFromClassList("combat-feedback-visible");
        }
    }

    private void HandleCombatCue(HuntCombatCue cue)
    {
        float end = Time.unscaledTime + config.feedback.hitFlashDuration;
        switch (cue)
        {
            case HuntCombatCue.PlayerHit:
                playerFlashUntil = end;
                break;
            case HuntCombatCue.EnemyHit:
                enemyFlashUntil = end;
                enemyFlashColor = config.feedback.enemyHitColor;
                break;
            case HuntCombatCue.GuardHit:
                enemyFlashUntil = end;
                enemyFlashColor = config.feedback.guardHitColor;
                break;
        }
        CombatCue?.Invoke(cue);
    }

    private void ShowFeedback(HuntFeedback outcome, float amount)
    {
        var messages = config.feedback;
        string template = outcome switch
        {
            HuntFeedback.AttackCooldown => messages.attackCooldown,
            HuntFeedback.AttackDuringDodge => messages.attackDuringDodge,
            HuntFeedback.AttackOutOfRange => messages.attackOutOfRange,
            HuntFeedback.AttackHit => messages.attackHit,
            HuntFeedback.BreakCooldown => messages.breakCooldown,
            HuntFeedback.BreakNoGuard => messages.breakNoGuard,
            HuntFeedback.BreakOutOfRange => messages.breakOutOfRange,
            HuntFeedback.BreakHit => messages.breakHit,
            HuntFeedback.BreakShattered => messages.breakShattered,
            HuntFeedback.DodgeCooldown => messages.dodgeCooldown,
            HuntFeedback.PlayerHit => messages.playerHit,
            HuntFeedback.SlashUnavailable => messages.slashUnavailable,
            HuntFeedback.SlashPreparing => messages.slashPreparing,
            HuntFeedback.SlashHit => messages.slashHit,
            HuntFeedback.SlashCancelled => messages.slashCancelled,
            _ => string.Empty
        };
        feedback.text = string.Format(template, amount);
        feedback.AddToClassList("combat-feedback-visible");
        feedbackUntil = Time.unscaledTime + messages.messageDuration;
    }

    private void RenderArena()
    {
        HuntPresentation view = config.presentation;
        var backdrop = hardHunt ? nightArena : dayArena;
        if (backdrop != null)
            floor.sprite = backdrop;
        float floorHalfHeight = config.arena.y * view.depthScale;
        float backdropWidth = (config.arena.x + view.sideMargin) * 2;
        float backdropHeight = floorHalfHeight * 2 + view.rearWallHeight + view.frontMargin;
        float centerY = (view.rearWallHeight - view.frontMargin) * 0.5f;
        Vector2 backdropSize = floor.sprite.bounds.size;
        floor.transform.localPosition = new Vector3(0, centerY, 0);
        floor.transform.localScale = new Vector3(backdropWidth / backdropSize.x, backdropHeight / backdropSize.y, 1);
        Vector3 cameraPosition = arenaCamera.transform.position;
        arenaCamera.transform.position = new Vector3(cameraPosition.x, centerY, cameraPosition.z);
        arenaCamera.orthographicSize = Mathf.Max(backdropHeight, backdropWidth / arenaCamera.aspect) * 0.5f;

        Vector2 playerFoot = Project(hunt.PlayerPosition);
        Vector2 enemyFoot = Project(hunt.EnemyPosition);
        player.transform.position = playerFoot;
        enemy.transform.position = enemyFoot;
        enemy.sprite = hunt.BossActive ? bossSprite : fieldSprite;
        if (renderedBoss != hunt.BossActive)
        {
            renderedBoss = hunt.BossActive;
            enemyFlashUntil = 0;
        }
        var feedbackStyle = config.feedback;
        float now = Time.unscaledTime;
        player.color = Color.Lerp(playerBaseColor, feedbackStyle.playerHitColor,
            (playerFlashUntil - now) / feedbackStyle.hitFlashDuration);
        enemy.color = Color.Lerp(enemyBaseColor, enemyFlashColor,
            (enemyFlashUntil - now) / feedbackStyle.hitFlashDuration);
        FitHeight(player, view.playerHeight);
        FitHeight(enemy, view.enemyHeight * hunt.Enemy.displaySize);
        if (movement.x != 0)
            player.flipX = movement.x < 0;
        enemy.flipX = playerFoot.x > enemyFoot.x;
        bool playerInFront = playerFoot.y <= enemyFoot.y;
        player.sortingOrder = playerInFront ? warning.sortingOrder + 2 : warning.sortingOrder + 1;
        enemy.sortingOrder = playerInFront ? warning.sortingOrder + 1 : warning.sortingOrder + 2;

        warning.transform.position = enemyFoot;
        float diameter = hunt.Enemy.radius * 2;
        warning.transform.localScale = new Vector3(diameter, diameter * view.depthScale, 1);
    }

    private Vector2 Project(Vector2 position) => new(position.x, position.y * config.presentation.depthScale);

    private static void FitHeight(SpriteRenderer actor, float height)
    {
        float scale = height / actor.sprite.bounds.size.y;
        actor.transform.localScale = new Vector3(scale, scale, 1);
    }

    private void BuildMenu()
    {
        menu.Clear();
        if (hunt.State != HuntRun.Screen.Hub)
        {
            bool won = hunt.State == HuntRun.Screen.Victory;
            menu.Add(Caption(won ? config.victoryName : config.defeatName, "title"));
            menu.Add(Caption(string.Format(config.resultInfo, hunt.Reward, hunt.Progress.material), "info"));
            if (hunt.FirstClear)
                menu.Add(Caption(config.unlockInfo, "info"));
            menu.Add(MenuButton(config.backName, hunt.ReturnToHub));
            return;
        }

        HuntProgress progress = hunt.Progress;
        menu.Add(Caption(config.title, "title"));
        menu.Add(Caption(string.Format(config.hubInfo, progress.material, progress.weapon, progress.companion), "info"));
        var stages = Element("row", false);
        stages.Add(MenuButton(string.Format(config.stageInfo, config.normalName, config.normal.reward), () => StartHunt(false)));
        stages.Add(MenuButton(progress.hardUnlocked ? string.Format(config.stageInfo, config.hardName, config.hard.reward)
            : config.lockedName, () => StartHunt(true), progress.hardUnlocked));
        menu.Add(stages);
        if (hunt.SlashUnlocked)
            menu.Add(Caption(config.slashLearned, "info"));
        menu.Add(Caption(string.Format(config.upgradePreview, config.weaponName,
            hunt.AttackDamage, hunt.AttackDamage + config.weaponBonus), "preview"));
        menu.Add(Caption(string.Format(config.slashPreview, hunt.AttackDamage + config.downwardSlashBonus,
            hunt.AttackDamage + config.downwardSlashBonus + config.weaponBonus), "preview"));
        menu.Add(Caption(string.Format(config.upgradePreview, config.companionName,
            hunt.BreakDamage, hunt.BreakDamage + config.companionBonus), "preview"));
        var upgrades = Element("row", false);
        bool canBuy = progress.material >= config.upgradeCost;
        upgrades.Add(MenuButton(string.Format(config.costInfo, config.weaponName, config.upgradeCost), () => Upgrade(false), canBuy));
        upgrades.Add(MenuButton(string.Format(config.costInfo, config.companionName, config.upgradeCost), () => Upgrade(true), canBuy));
        menu.Add(upgrades);
    }

    private void StartHunt(bool hard)
    {
        if (hunt.Start(hard))
            hardHunt = hard;
    }

    private void Upgrade(bool companion)
    {
        if (hunt.Upgrade(companion))
        {
            Save();
            BuildMenu();
        }
    }

    private void Save()
    {
        PlayerPrefs.SetString(config.saveKey, JsonUtility.ToJson(hunt.Progress));
        PlayerPrefs.Save();
    }

    private static VisualElement Element(string className, bool pick = true)
    {
        var element = new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
        element.AddToClassList(className);
        return element;
    }

    private static Label Caption(string value = null, string className = null)
    {
        var label = new Label(value) { pickingMode = PickingMode.Ignore };
        if (className != null)
            label.AddToClassList(className);
        return label;
    }

    private static Button Action(string name, System.Action action) => MakeButton(name, action, "action");

    private static Button MenuButton(string name, System.Action action, bool enabled = true) =>
        MakeButton(name, action, "menu-button", enabled);

    private static Button MakeButton(string name, System.Action action, string className, bool enabled = true)
    {
        var button = new Button(action) { text = name };
        button.AddToClassList(className);
        button.SetEnabled(enabled);
        return button;
    }
}
