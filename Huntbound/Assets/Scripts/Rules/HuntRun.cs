using System;
using UnityEngine;

public enum HuntCombatCue
{
    PlayerAttack,
    PlayerDodge,
    PlayerHit,
    EnemyHit,
    EnemyWindup,
    EnemyAttack,
    GuardHit,
    GuardBroken,
    DownwardSlashReady,
    DownwardSlashImpact,
    DownwardSlashCancelled
}

internal enum HuntFeedback
{
    AttackCooldown,
    AttackDuringDodge,
    AttackOutOfRange,
    AttackHit,
    BreakCooldown,
    BreakNoGuard,
    BreakOutOfRange,
    BreakHit,
    BreakShattered,
    DodgeCooldown,
    PlayerHit,
    SlashUnavailable,
    SlashPreparing,
    SlashHit,
    SlashCancelled
}

public sealed class HuntRun
{
    public enum Screen { Hub, Battle, Victory, Defeat }
    public enum EnemyPhase { Approach, Warning, Recovery, Stagger }

    private readonly HuntConfig config;
    private HuntDifficulty difficulty;
    private float attackDelay, skillDelay, dodgeDelay, dodgeTime, phaseTime;
    private int strikesLeft;
    private float slashTime;
    private bool slashUsed;
    private Vector2 dodgeVelocity;

    public HuntProgress Progress { get; }
    public Screen State { get; private set; }
    public EnemyPhase Phase { get; private set; }
    public HuntEnemy Enemy { get; private set; }
    public Vector2 PlayerPosition { get; private set; }
    public Vector2 EnemyPosition { get; private set; }
    public int PlayerHealth { get; private set; }
    public int EnemyHealth { get; private set; }
    public int Guard { get; private set; }
    public int Reward { get; private set; }
    public bool BossActive { get; private set; }
    public bool FirstClear { get; private set; }
    public bool SlashUnlocked => Progress.hardUnlocked;
    public bool SlashPreparing => slashTime > 0;
    public int StrikeIndex => strikesLeft > 0 ? Enemy.strikes - strikesLeft + 1 : 0;
    public int AttackDamage => config.attackDamage + config.weaponBonus * Progress.weapon;
    public int BreakDamage => config.skillBreak + config.companionBonus * Progress.companion;
    public bool CanSlash => State == Screen.Battle && SlashUnlocked && BossActive &&
        Phase == EnemyPhase.Stagger && Guard == 0 && !slashUsed && !SlashPreparing &&
        dodgeTime <= 0 && phaseTime > config.downwardSlashWindup &&
        Vector2.Distance(PlayerPosition, EnemyPosition) <= config.attackRange;
    public bool CanAttack => State == Screen.Battle && attackDelay <= 0 && dodgeTime <= 0 && !SlashPreparing;
    public bool CanDodge => State == Screen.Battle && dodgeDelay <= 0;
    public bool CanUseSkill => State == Screen.Battle && skillDelay <= 0;

    internal event Action<HuntCombatCue> CombatCue;
    internal event Action<HuntFeedback, float> Feedback;

    public HuntRun(HuntConfig config, HuntProgress progress)
    {
        this.config = config;
        Progress = progress ?? new HuntProgress();
        State = Screen.Hub;
    }

    public bool Start(bool hard)
    {
        if (State != Screen.Hub || (hard && !Progress.hardUnlocked))
            return false;

        difficulty = hard ? config.hard : config.normal;
        PlayerPosition = config.spawn;
        PlayerHealth = config.health;
        Reward = 0;
        FirstClear = false;
        slashTime = 0;
        attackDelay = skillDelay = dodgeDelay = dodgeTime = 0;
        BossActive = false;
        Spawn(config.field);
        State = Screen.Battle;
        return true;
    }

    public void ReturnToHub()
    {
        if (State is Screen.Defeat or Screen.Victory)
            State = Screen.Hub;
    }

    public bool Upgrade(bool companion)
    {
        if (State != Screen.Hub || Progress.material < config.upgradeCost)
            return false;

        Progress.material -= config.upgradeCost;
        if (companion)
            Progress.companion++;
        else
            Progress.weapon++;
        return true;
    }

    public void Attack()
    {
        if (State != Screen.Battle)
            return;
        if (SlashPreparing)
        {
            Feedback?.Invoke(HuntFeedback.SlashPreparing, slashTime);
            return;
        }
        if (dodgeTime > 0)
        {
            Feedback?.Invoke(HuntFeedback.AttackDuringDodge, 0);
            return;
        }
        if (attackDelay > 0)
        {
            Feedback?.Invoke(HuntFeedback.AttackCooldown, attackDelay);
            return;
        }

        attackDelay = config.attackCooldown;
        CombatCue?.Invoke(HuntCombatCue.PlayerAttack);
        if (Vector2.Distance(PlayerPosition, EnemyPosition) > config.attackRange)
        {
            Feedback?.Invoke(HuntFeedback.AttackOutOfRange, 0);
            return;
        }
        if (Guard > 0)
        {
            DamageGuard(config.attackGuardDamage);
            return;
        }

        DamageHealth(AttackDamage, HuntFeedback.AttackHit);
    }

    private void DamageHealth(int damage, HuntFeedback feedback)
    {
        int previousHealth = EnemyHealth;
        EnemyHealth = Mathf.Max(0, EnemyHealth - damage);
        CombatCue?.Invoke(HuntCombatCue.EnemyHit);
        Feedback?.Invoke(feedback, previousHealth - EnemyHealth);
        if (EnemyHealth > 0 || State != Screen.Battle)
            return;
        slashTime = 0;
        strikesLeft = 0;
        if (BossActive)
        {
            State = Screen.Victory;
            Reward = difficulty.reward;
            Progress.material += Reward;
            FirstClear = !Progress.hardUnlocked && difficulty == config.normal;
            if (FirstClear)
                Progress.hardUnlocked = true;
        }
        else
        {
            BossActive = true;
            Spawn(difficulty.boss);
        }
    }

    public void DownwardSlash()
    {
        if (State != Screen.Battle)
            return;
        if (!CanSlash)
        {
            Feedback?.Invoke(HuntFeedback.SlashUnavailable, 0);
            return;
        }
        slashUsed = true;
        slashTime = config.downwardSlashWindup;
        CombatCue?.Invoke(HuntCombatCue.DownwardSlashReady);
        Feedback?.Invoke(HuntFeedback.SlashPreparing, slashTime);
    }

    private void CancelSlash()
    {
        if (!SlashPreparing)
            return;
        slashTime = 0;
        CombatCue?.Invoke(HuntCombatCue.DownwardSlashCancelled);
        Feedback?.Invoke(HuntFeedback.SlashCancelled, 0);
    }

    public void Skill()
    {
        if (State != Screen.Battle)
            return;
        if (Guard <= 0)
        {
            Feedback?.Invoke(HuntFeedback.BreakNoGuard, 0);
            return;
        }
        if (skillDelay > 0)
        {
            Feedback?.Invoke(HuntFeedback.BreakCooldown, skillDelay);
            return;
        }
        if (Vector2.Distance(PlayerPosition, EnemyPosition) > config.skillRange)
        {
            Feedback?.Invoke(HuntFeedback.BreakOutOfRange, 0);
            return;
        }

        skillDelay = config.skillCooldown;
        DamageGuard(BreakDamage);
    }

    private void DamageGuard(int damage)
    {
        int previousGuard = Guard;
        Guard = Mathf.Max(0, Guard - damage);
        if (Guard == 0)
        {
            strikesLeft = 0;
            slashUsed = false;
            Phase = EnemyPhase.Stagger;
            phaseTime = config.staggerTime;
        }
        CombatCue?.Invoke(HuntCombatCue.GuardHit);
        if (Guard == 0)
            CombatCue?.Invoke(HuntCombatCue.GuardBroken);
        Feedback?.Invoke(Guard == 0 ? HuntFeedback.BreakShattered : HuntFeedback.BreakHit, previousGuard - Guard);
    }

    public void Dodge(Vector2 direction)
    {
        if (State != Screen.Battle)
            return;
        if (dodgeDelay > 0)
        {
            Feedback?.Invoke(HuntFeedback.DodgeCooldown, dodgeDelay);
            return;
        }

        CancelSlash();
        if (direction == Vector2.zero)
            direction = PlayerPosition - EnemyPosition;
        dodgeVelocity = direction.normalized * (config.dodgeDistance / config.dodgeDuration);
        dodgeTime = config.dodgeDuration;
        dodgeDelay = config.dodgeCooldown;
        CombatCue?.Invoke(HuntCombatCue.PlayerDodge);
    }

    public void Tick(float delta, Vector2 movement)
    {
        if (State != Screen.Battle)
            return;

        attackDelay -= delta;
        skillDelay -= delta;
        dodgeDelay -= delta;
        bool invulnerable = dodgeTime > 0;
        float dodgeStep = Mathf.Clamp(dodgeTime, 0, delta);
        dodgeTime -= dodgeStep;
        var walk = Vector2.ClampMagnitude(movement, 1) * (config.speed * (delta - dodgeStep));
        PlayerPosition = Clamp(PlayerPosition + dodgeVelocity * dodgeStep + walk);
        // Resolve a pending slash before advancing the enemy, but check the
        // stagger remaining at the impact instant even on a long frame.
        if (SlashPreparing)
        {
            float impactAfter = slashTime;
            slashTime -= delta;
            if (slashTime <= 0)
            {
                if (Phase == EnemyPhase.Stagger && phaseTime > impactAfter && Guard == 0 &&
                    Vector2.Distance(PlayerPosition, EnemyPosition) <= config.attackRange)
                {
                    CombatCue?.Invoke(HuntCombatCue.DownwardSlashImpact);
                    DamageHealth(AttackDamage + config.downwardSlashBonus, HuntFeedback.SlashHit);
                }
                else
                {
                    CombatCue?.Invoke(HuntCombatCue.DownwardSlashCancelled);
                    Feedback?.Invoke(HuntFeedback.SlashCancelled, 0);
                }
            }
        }
        if (State == Screen.Battle)
            AdvanceEnemy(delta, invulnerable);
    }

    private void Spawn(HuntEnemy enemy)
    {
        strikesLeft = 0;
        slashTime = 0;
        slashUsed = false;
        Enemy = enemy;
        EnemyPosition = enemy.spawn;
        EnemyHealth = enemy.health;
        Guard = enemy.guard;
        Phase = EnemyPhase.Approach;
        phaseTime = 0;
    }

    private Vector2 Clamp(Vector2 point) =>
        new(Mathf.Clamp(point.x, -config.arena.x, config.arena.x),
            Mathf.Clamp(point.y, -config.arena.y, config.arena.y));

    private void AdvanceEnemy(float delta, bool invulnerable)
    {
        if (Phase == EnemyPhase.Approach)
        {
            EnemyPosition = Vector2.MoveTowards(EnemyPosition, PlayerPosition, Enemy.speed * delta);
            if (Vector2.Distance(PlayerPosition, EnemyPosition) <= Enemy.radius)
            {
                strikesLeft = Enemy.strikes;
                BeginWarning();
            }
            return;
        }

        phaseTime -= delta;
        if (phaseTime > 0)
            return;

        if (Phase == EnemyPhase.Warning)
        {
            CombatCue?.Invoke(HuntCombatCue.EnemyAttack);
            if (!invulnerable && Vector2.Distance(PlayerPosition, EnemyPosition) <= Enemy.radius)
            {
                int previousHealth = PlayerHealth;
                PlayerHealth = Mathf.Max(0, PlayerHealth - Enemy.damage);
                CombatCue?.Invoke(HuntCombatCue.PlayerHit);
                Feedback?.Invoke(HuntFeedback.PlayerHit, previousHealth - PlayerHealth);
                if (PlayerHealth == 0)
                {
                    CancelSlash();
                    strikesLeft = 0;
                    State = Screen.Defeat;
                    return;
                }
            }
            if (--strikesLeft > 0)
                BeginWarning();
            else
            {
                Phase = EnemyPhase.Recovery;
                phaseTime = Enemy.recovery;
            }
        }
        else
        {
            if (Phase == EnemyPhase.Stagger)
                Guard = Enemy.guard;
            Phase = EnemyPhase.Approach;
        }
    }

    private void BeginWarning()
    {
        Phase = EnemyPhase.Warning;
        phaseTime = Enemy.windup;
        CombatCue?.Invoke(HuntCombatCue.EnemyWindup);
    }
}
