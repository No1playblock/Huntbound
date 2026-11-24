using System;
using System.Collections.Generic;
using UnityEngine;

public enum DeliveryAction { Attack, Dodge, Special }
public enum DeliveryState { Battle, Won, Delivered, Failed, Closed }
public enum DeliveryEnemyPhase { Rest, Warning, Charge }

public sealed class DeliveryBattleResult
{
    public DeliveryState State { get; }
    public int Health { get; }
    private readonly DeliveryStoredAttack stored;
    public DeliveryStoredAttack StoredAttack => CopyStored(stored);
    internal DeliveryBattleResult(DeliveryState state, int health, DeliveryStoredAttack envelope)
    { State = state; Health = health; stored = state == DeliveryState.Won ? CopyStored(envelope) : null; }

    internal static DeliveryStoredAttack CopyStored(DeliveryStoredAttack source)
    {
        if (source == null) return null;
        var value = source.Resend;
        if (source.SourceInstanceId <= 0 || value == null || string.IsNullOrWhiteSpace(value.id) || value.kind != "dash" && value.kind != "projectile" ||
            !float.IsFinite(value.duration) || value.duration <= 0 || !float.IsFinite(value.distance) || value.distance <= 0 ||
            !float.IsFinite(value.width) || value.width <= 0 || value.damage <= 0 || value.guardDamage < 0)
            throw new ArgumentException("Invalid delivery stored attack.");
        if (value.kind == "projectile" && (!float.IsFinite(value.speed) || value.speed <= 0 || !float.IsFinite(value.lifetime) || value.lifetime <= 0 || string.IsNullOrWhiteSpace(source.SourceSilhouetteId))) throw new ArgumentException("Invalid stored projectile.");
        return new DeliveryStoredAttack(new DeliveryAttackInstance(source.SourceInstanceId, source.SourceOwnerId, 0, new DeliveryAttackDefinition { kind=source.SourceKind, sourceSilhouetteId=source.SourceSilhouetteId }, value));
    }
}

public readonly struct DeliveryInput
{
    public readonly DeliveryAction action;
    public readonly long id;
    public readonly double at;
    public readonly Vector2 direction;
    public DeliveryInput(DeliveryAction action, long id, double at, Vector2 direction)
    { this.action = action; this.id = id; this.at = at; this.direction = direction; }
}

public sealed class DeliveryEnemy
{
    public readonly int Id;
    public readonly int MaxHealth;
    public Vector2 Position, ChargeFrom, ChargeTo, AttackDirection;
    public DeliveryEnemyProfile Profile { get; internal set; }
    public int Health, Guard, Pattern;
    public DeliveryEnemyPhase Phase;
    public double PhaseStarted, NextEvent;
    public bool ChargeHit;
    public DeliveryAttackInstance Attack { get; internal set; }
    public bool Marked => Attack?.Definition.absorbable == true;

    public DeliveryEnemy(int id) : this(id, 0) { }
    public DeliveryEnemy(int id, int maxHealth) { Id = id; MaxHealth = maxHealth; }
}

public sealed class DeliveryRun
{
    public bool NavigationOnly { get; }
    private const double Epsilon = 0.0000001;
    public readonly DeliveryConfig Config;
    public readonly List<DeliveryEnemy> Enemies = new();
    public readonly List<DeliveryProjectile> Projectiles = new();
    public readonly List<DeliveryResentProjectile> ResentProjectiles = new();
    public event Action<DeliveryAttackLaunch> AttackLaunched;
    public event Action<DeliveryRun> BasicImpact;
    public int BasicAttackId => attackId;
    public event Action<DeliveryEnemyActive> EnemyAttackActivated;
    public event Action<DeliveryEnemyActive> EnemyAttackRecovered;
    private readonly HashSet<long> enemyActiveNotified = new(), enemyRecoveryNotified = new();
    private bool enemyPresentationWarning;

    // Committed presentation notifications never advance clocks, resolve hits or modify an attack.
    private void NotifyEnemyPresentation(DeliveryEnemy enemy, bool recovery)
    {
        var attack = enemy.Attack;
        if (NavigationOnly || State != DeliveryState.Battle || enemy.Health <= 0 || attack == null ||
            attack.Cancelled || attack.Completed || attack.Generation != generation) return;
        DeliveryEnemyActiveKind kind;
        if (attack.Definition.kind == "dash") kind = DeliveryEnemyActiveKind.Dash;
        else if (attack.Definition.IsMovement) kind = DeliveryEnemyActiveKind.Lateral;
        else if (!recovery && attack.Definition.kind == "pulse") kind = DeliveryEnemyActiveKind.Pulse;
        else return;
        if (!(recovery ? enemyRecoveryNotified : enemyActiveNotified).Add(attack.Id)) return;
        var snapshot = new DeliveryEnemyActive(this, generation, enemy.Id, attack.Id, attack.Definition.id,
            kind, Time, recovery ? enemy.Position : enemy.ChargeFrom, enemy.AttackDirection);
        var listeners = recovery ? EnemyAttackRecovered : EnemyAttackActivated;
        if (listeners == null) return;
        foreach (Action<DeliveryEnemyActive> observer in listeners.GetInvocationList())
            try { observer(snapshot); }
            catch (Exception error)
            {
                if (!enemyPresentationWarning) Debug.LogWarning("Enemy presentation observer failed: " + error.GetType().Name);
                enemyPresentationWarning = true;
            }
    }
    public DeliveryAttackLaunch LastLaunch { get; private set; }
    private long nextLaunchId;
    private readonly List<DeliveryContactHit> contactHits = new();
    public IReadOnlyList<DeliveryContactHit> ContactHits { get; }
    private long nextContactId;
    private readonly List<DeliveryDamageHit> damageHits = new();
    public IReadOnlyList<DeliveryDamageHit> DamageHits { get; }
    private long nextDamageId;
    public event Action<DeliveryDamageHit> EnemyDamaged;
    public event Action<string> Trace;
    public event Action<DeliveryBattleResult> Finished;
    public DeliveryBattleResult Result { get; private set; }
    private bool entryRestoreAvailable;
    private readonly HashSet<long> inputIds = new();
    private readonly HashSet<int> attackHits = new();
    private readonly HashSet<int> resendHits = new();
    private int step = -1, nextEnemyId, attackId;
    private long nextAttackInstance;
    private int generation;
    public int Generation => generation;
    private DeliveryResendDefinition activeResend;
    public DeliveryResendDefinition ActiveResend => activeResend;
    private bool queued, impacted, resent;
    private double attackStarted, dodgeUntil, dodgeReady, resendUntil;
    private Vector2 movement, dodgeDirection, resendFrom, resendTo;
    private double absorbStarted = double.NegativeInfinity, absorbUntil, absorbReadyAt;
    private bool specialHeld, flipInterrupted;
    private Vector2 retreatVelocity;
    public double Time { get; private set; }
    public Vector2 PlayerPosition { get; private set; }
    public Vector2 Forward { get; private set; }
    public Vector2 AttackForward { get; private set; }
    public int Health { get; private set; }
    public DeliveryStoredAttack StoredAttack { get; private set; }
    public bool Envelope => StoredAttack != null;
    public Vector2 AbsorbOrigin { get; private set; }
    public bool Reinforced { get; set; }
    public DeliveryState State { get; private set; }
    public string Message { get; private set; }
    public int Step => step + 1;
    public bool Queued => queued;
    public bool Dodging => Time < dodgeUntil - Epsilon;
    // Read-only presentation clock/direction; movement and invulnerability remain model-owned.
    public float DodgeProgress => Mathf.Clamp01((float)((Time - dodgeUntil + Config.dodgeDuration) / Config.dodgeDuration));
    public Vector2 DodgeForward => dodgeDirection;
    public bool Resending => Time < resendUntil - Epsilon;
    public bool Absorbing => Time < absorbUntil - Epsilon;
    public bool Flipping => Absorbing && !flipInterrupted;
    public float AbsorbProgress => Mathf.Clamp01((float)((Time - absorbStarted) / Config.absorbFlipSeconds));
    public bool CanSpecial => !NavigationOnly && State == DeliveryState.Battle && !Dodging && !Resending && !Absorbing &&
        !specialHeld && (Envelope || Time >= absorbReadyAt - Epsilon);
    public bool CanDodge => State == DeliveryState.Battle && !Absorbing && Time >= dodgeReady - Epsilon;
    public DeliveryAttackInstance AbsorbCandidate => CanSpecial && !Envelope ? FindAbsorbTarget()?.Attack : null;
    public bool AbsorbAvailable => AbsorbCandidate != null;
    public double AttackElapsed => step < 0 ? 0 : (Time - attackStarted) * Config.speedScale;
    public int Frame
    {
        get
        {
            if (step < 0) return 0;
            var starts = Config.clips[step].starts;
            int index = 0;
            while (index + 1 < starts.Length && AttackElapsed + Epsilon >= starts[index + 1]) index++;
            return index;
        }
    }

    public DeliveryRun(DeliveryConfig config, bool navigationOnly = false)
    {
        config.ValidateAttackData(); Config = config; NavigationOnly = navigationOnly;
        if (config.walkFootprint != null && !config.walkFootprint.Contains(config.playerSpawn))
            throw new ArgumentException("Delivery player spawn is outside the room walk footprint.");
        ContactHits = contactHits.AsReadOnly(); DamageHits = damageHits.AsReadOnly(); Restart();
    }

    public void Restart()
    {
        Time = 0;
        State = DeliveryState.Battle;
        Health = Config.health;
        StoredAttack = null;
        Result = null;
        LastLaunch = null;
        entryRestoreAvailable = true;
        generation++;
        activeResend = null;
        PlayerPosition = Config.playerSpawn;
        Forward = Config.initialForward.normalized;
        AttackForward = Forward;
        dodgeUntil = dodgeReady = resendUntil = 0;
        absorbUntil = absorbReadyAt = 0;
        absorbStarted = double.NegativeInfinity;
        specialHeld = flipInterrupted = false;
        inputIds.Clear();
        movement = dodgeDirection = Vector2.zero;
        resent = false;
        resendHits.Clear();
        Enemies.Clear();
        ClearProjectiles(); enemyActiveNotified.Clear(); enemyRecoveryNotified.Clear();
        contactHits.Clear();
        damageHits.Clear();
        ClearCombo();
        if (!NavigationOnly) AddEnemy(Config.enemySpawn);
        Message = Config.instructions;
        Log("restart");
    }

    public bool TryRestoreEntry(int health, DeliveryStoredAttack stored)
    {
        if (!entryRestoreAvailable || State != DeliveryState.Battle || Time != 0 || health <= 0 || health > Config.health) return false;
        DeliveryStoredAttack copy;
        try { copy = DeliveryBattleResult.CopyStored(stored); }
        catch (ArgumentException) { return false; }
        if (copy != null && copy.Resend.kind == "dash" && copy.Resend.damage > int.MaxValue - Config.resendHpBonus) return false;
        Health = health; StoredAttack = copy;
        entryRestoreAvailable = false;
        Message = Envelope ? Config.held : Config.instructions;
        return true;
    }

    public DeliveryEnemy AddEnemy(Vector2 position)=>AddEnemy(position,Config.enemyHealth,Config.enemyGuard);
    public DeliveryEnemy AddEnemy(Vector2 position,int health,int guard)
    {
        if(health<=0||guard<0)throw new ArgumentException("Invalid enemy vitality.");
        if (Config.walkFootprint != null && !Config.walkFootprint.Contains(position))
            throw new ArgumentException("Delivery enemy spawn is outside the room walk footprint.");
        var enemy = new DeliveryEnemy(++nextEnemyId, health) { Position = position, Health = health,
            Guard = guard, Phase = DeliveryEnemyPhase.Rest, PhaseStarted = Time, NextEvent = Time + Config.enemyRest };
        Enemies.Add(enemy);
        return enemy;
    }

    public void ConfigureEnemy(DeliveryEnemy enemy, DeliveryEnemyProfile profile)
    {
        if (!Enemies.Contains(enemy) || enemy.Attack != null || profile == null || string.IsNullOrWhiteSpace(profile.id) ||
            string.IsNullOrWhiteSpace(profile.sprite) || string.IsNullOrWhiteSpace(profile.displayName) ||
            profile.pattern == null || profile.pattern.Length == 0 || !float.IsFinite(profile.scale) || profile.scale <= 0 ||
            !float.IsFinite(profile.signalLift) || profile.signalLift <= 0 ||
            !float.IsFinite(profile.shadowSize.x) || profile.shadowSize.x <= 0 || !float.IsFinite(profile.shadowSize.y) || profile.shadowSize.y <= 0)
            throw new ArgumentException("Invalid delivery enemy profile or active owner.");
        foreach (string id in profile.pattern) Config.FindAttack(id);
        enemy.Profile = profile.Snapshot();
    }

    public DeliveryAttackInstance BeginEnemyAttack(DeliveryEnemy enemy, string definitionId, bool warning = true)
    {
        entryRestoreAvailable = false;
        if (State != DeliveryState.Battle || !Enemies.Contains(enemy) || enemy.Health <= 0)
            throw new ArgumentException("Cannot start an attack for an inactive delivery enemy.");
        var definition = Config.FindAttack(definitionId);
        var resend = definition.absorbable ? Config.FindResend(definition.resendId) : null;
        if (enemy.Attack != null) enemy.Attack.Completed = true;
        var snapshot = definition.Snapshot();
        if (string.IsNullOrEmpty(snapshot.sourceSilhouetteId)) snapshot.sourceSilhouetteId = enemy.Profile?.sprite ?? Config.enemySprite;
        enemy.Attack = new DeliveryAttackInstance(++nextAttackInstance, enemy.Id, generation, snapshot, resend);
        enemy.ChargeFrom = enemy.Position;
        Vector2 direction = PlayerPosition - enemy.Position;
        if(definition.IsMovement)direction=definition.kind=="lateral-right"?new Vector2(direction.y,-direction.x):new Vector2(-direction.y,direction.x);
        enemy.AttackDirection = direction.sqrMagnitude > Epsilon ? direction.normalized : Vector2.left;
        enemy.ChargeTo = definition.kind == "pulse" ? enemy.Position :
            Constrain(enemy.Position, enemy.Position + enemy.AttackDirection * (definition.kind == "projectile" ? definition.speed * definition.lifetime : definition.distance));
        enemy.Phase = warning ? DeliveryEnemyPhase.Warning : DeliveryEnemyPhase.Charge;
        enemy.PhaseStarted = Time;
        enemy.NextEvent = Time + (warning ? definition.warningSeconds : definition.kind == "dash" ? definition.duration : 0);
        enemy.ChargeHit = false;
        if (!warning && (definition.kind == "dash" || definition.IsMovement)) NotifyEnemyPresentation(enemy, false);
        Log($"attack-instance id={enemy.Attack.Id} owner={enemy.Id} definition={definitionId}");
        return enemy.Attack;
    }

    public void SetMovement(Vector2 direction)
    {
        entryRestoreAvailable = false;
        movement = Vector2.ClampMagnitude(direction, 1);
        if (!Absorbing && movement.sqrMagnitude > Epsilon) Forward = movement.normalized;
    }

    public void ReleaseSpecial() { specialHeld = false; }

    // The caller collects all commands at the same simulation time before committing them.
    public void CommandBatch(IReadOnlyList<DeliveryInput> inputs)
    {
        var ordered = new List<DeliveryInput>(inputs);
        ordered.Sort((left, right) =>
        {
            int time = left.at.CompareTo(right.at);
            if (time != 0) return time;
            int rank = InputRank(left.action).CompareTo(InputRank(right.action));
            return rank != 0 ? rank : left.id.CompareTo(right.id);
        });
        double acceptedAt = double.NaN;
        bool exclusive = false;
        foreach (var input in ordered)
        {
            if (input.at != acceptedAt) { acceptedAt = input.at; exclusive = false; }
            if (exclusive) continue;
            bool accepted = Command(input.action, input.id, input.at, input.direction);
            exclusive = accepted && input.action != DeliveryAction.Attack;
        }
    }

    private static int InputRank(DeliveryAction action) =>
        action == DeliveryAction.Dodge ? 0 : action == DeliveryAction.Special ? 1 : 2;

    // Commands at a boundary run before pending hits at that boundary.
    public bool Command(DeliveryAction action, long inputId, double at, Vector2 direction)
    {
        if (NavigationOnly && action == DeliveryAction.Special) return false;
        if (double.IsNaN(at) || double.IsInfinity(at) || at < Time - Epsilon || !inputIds.Add(inputId)) return false;
        entryRestoreAvailable = false;
        Advance(at, true);
        if (State != DeliveryState.Battle) return false;
        foreach (var enemy in Enemies)
            if (enemy.Health > 0 && enemy.Phase == DeliveryEnemyPhase.Warning && enemy.NextEvent <= Time + Epsilon)
            {
                ActivateEnemyAttack(enemy, true);
            }
        if (!Absorbing && direction.sqrMagnitude > Epsilon) Forward = direction.normalized;
        bool accepted = action switch
        {
            DeliveryAction.Attack => Attack(),
            DeliveryAction.Dodge => Dodge(),
            DeliveryAction.Special => Special(),
            _ => false
        };
        Log($"input={inputId} action={action} accepted={accepted}");
        return accepted;
    }

    public void Tick(double delta, Vector2 direction)
    {
        if (delta < 0 || double.IsNaN(delta) || double.IsInfinity(delta)) throw new ArgumentOutOfRangeException(nameof(delta));
        SetMovement(direction);
        Advance(Time + delta, false);
    }

    private bool Attack()
    {
        if (Dodging || Resending || Absorbing) return false;
        if (step == 0 && Config.UsesEndComboWindow)
        {
            double elapsed = Time - attackStarted;
            // Command(..., at) defers pending end events: an exact-end fresh press connects.
            // Tick consuming that end first clears the swing; a later press starts a new first swing.
            if (elapsed <= Config.ComboInputEndSeconds + Epsilon)
            {
                if (queued || elapsed < Config.ComboInputStartSeconds - Epsilon) return false;
                queued = true;
                if (elapsed >= Config.ComboInputEndSeconds - Epsilon) BeginAttack(1);
                return true;
            }
        }
        if (step >= 0 && AttackElapsed + Epsilon >= Config.clips[step].duration) ClearCombo();
        if (step < 0) { BeginAttack(0); return true; }
        if (step != 0 || queued || AttackElapsed + Epsilon < Config.followFrom || AttackElapsed > Config.followUntil + Epsilon) return false;
        queued = true;
        return true;
    }

    private void BeginAttack(int index)
    {
        step = index;
        attackStarted = Time;
        AttackForward = Forward;
        impacted = queued = false;
        attackHits.Clear();
        attackId++;
        Log("attack-start");
    }

    private bool Dodge()
    {
        if (!CanDodge) return false;
        ClearCombo();
        resendUntil = Time;
        resent = false;
        dodgeDirection = Forward;
        dodgeUntil = Time + Config.dodgeDuration;
        dodgeReady = Time + Config.dodgeCooldown;
        return true;
    }

    private bool Special()
    {
        bool allowed = CanSpecial;
        specialHeld = true;
        if (!allowed)
        {
            Message = Absorbing ? Config.absorbBusy : !Envelope && Time < absorbReadyAt - Epsilon ? Config.absorbRetry : Config.blocked;
            return false;
        }
        if (Envelope)
        {
            ClearCombo();
            // Freeze one effective attack without changing the absorbed/carry definition.
            activeResend = JsonUtility.FromJson<DeliveryResendDefinition>(JsonUtility.ToJson(StoredAttack.Resend));
            if (activeResend.kind == "dash") activeResend.damage = checked(activeResend.damage + Config.resendHpBonus);
            var source = StoredAttack;
            StoredAttack = null;
            resent = true;
            resendFrom = PlayerPosition;
            resendTo = ResendDistanceEndpoint(activeResend);
            resendUntil = Time + activeResend.duration;
            resendHits.Clear();
            attackId++;
            if (activeResend.kind == "projectile") ResentProjectiles.Add(new DeliveryResentProjectile(attackId, source, generation, PlayerPosition, Forward, Time, activeResend));
            EmitLaunch(true,source.SourceKind,activeResend.kind,source.SourceOwnerId,source.SourceInstanceId,source.SourceSilhouetteId,PlayerPosition,Forward);
            Message = Config.resend;
            Log("resend-start");
            return true;
        }
        var target = FindAbsorbTarget();
        if (target == null)
        {
            absorbReadyAt = Time + Config.absorbRetrySeconds;
            Message = Enemies.Exists(enemy => enemy.Marked && enemy.Phase == DeliveryEnemyPhase.Warning ||
                enemy.Marked && !double.IsPositiveInfinity(ContactLead(enemy))) ? Config.absorbEarly :
                Enemies.Exists(enemy => enemy.Phase == DeliveryEnemyPhase.Charge && enemy.Marked && enemy.ChargeHit) ? Config.absorbLate :
                Enemies.Exists(enemy => enemy.Phase != DeliveryEnemyPhase.Rest && !enemy.Marked) ? Config.absorbOrdinary : Config.absorbMiss;
            return false;
        }
        ClearCombo();
        StoredAttack = new DeliveryStoredAttack(target.Attack);
        target.Attack.Cancelled = true;
        AbsorbOrigin = target.Position;
        Vector2 incoming = target.Incoming;
        Forward = -incoming;
        retreatVelocity = incoming * (Config.absorbRetreatDistance / Config.absorbRetreatSeconds);
        double wall = WallBoundary(PlayerPosition, retreatVelocity);
        retreatVelocity *= (float)Math.Min(1, wall / Config.absorbRetreatSeconds);
        absorbStarted = Time;
        absorbUntil = Time + Config.absorbFlipSeconds;
        flipInterrupted = false;
        if (target.Projectile != null) target.Projectile.Cancelled = true;
        else
        {
            target.Enemy.ChargeHit = true;
            target.Enemy.Phase = DeliveryEnemyPhase.Rest;
            target.Enemy.PhaseStarted = Time;
            target.Enemy.NextEvent = Time + Config.enemyRest;
        }
        Message = Config.received;
        Log($"absorb-start instance={target.Attack.Id} until={absorbUntil:F6}");
        return true;
    }

    private sealed class AbsorbTarget
    {
        public DeliveryEnemy Enemy;
        public DeliveryProjectile Projectile;
        public DeliveryAttackInstance Attack;
        public Vector2 Position, Incoming;
        public double Lead;
    }
    private AbsorbTarget FindAbsorbTarget()
    {
        AbsorbTarget selected = null;
        void Consider(AbsorbTarget value)
        {
            if (value.Lead > Config.absorbLeadSeconds + Epsilon) return;
            if (selected == null || value.Lead < selected.Lead-Epsilon || Math.Abs(value.Lead-selected.Lead)<=Epsilon &&
                (value.Attack.OwnerId < selected.Attack.OwnerId || value.Attack.OwnerId == selected.Attack.OwnerId && value.Attack.Id < selected.Attack.Id)) selected=value;
        }
        foreach(var enemy in Enemies)
            if(enemy.Marked) Consider(new AbsorbTarget { Enemy=enemy, Attack=enemy.Attack, Position=enemy.Position, Incoming=(enemy.ChargeTo-enemy.ChargeFrom).normalized, Lead=ContactLead(enemy) });
        foreach(var shot in Projectiles)
            if(shot.Active && shot.Attack.Definition.absorbable && shot.Generation==generation)
                Consider(new AbsorbTarget { Projectile=shot, Attack=shot.Attack, Position=shot.Position, Incoming=shot.Velocity.normalized, Lead=ProjectileContactLead(shot) });
        return selected;
    }

    private void Advance(double target, bool deferEnd)
    {
        while (State == DeliveryState.Battle)
        {
            double next = double.PositiveInfinity;
            if (step >= 0)
            {
                var clip = Config.clips[step];
                next = attackStarted + (!impacted ? clip.ImpactTime : step == 0 && queued ? Config.EffectiveComboLinkAt : clip.duration) / Config.speedScale;
            }
            foreach (var enemy in Enemies) if (enemy.Health > 0) next = Math.Min(next, enemy.NextEvent);
            foreach (var enemy in Enemies)
            {
                double contact = ContactLead(enemy);
                if (!double.IsPositiveInfinity(contact)) next = Math.Min(next, Time + contact);
            }
            foreach (var shot in Projectiles)
            {
                if (!shot.Active) continue;
                next = Math.Min(next, Math.Min(shot.ExpiresAt, Time + WallBoundary(shot.Position, shot.Velocity)));
                double contact = ProjectileContactLead(shot);
                if (!double.IsPositiveInfinity(contact)) next = Math.Min(next, Time + contact);
            }
            foreach(var shot in ResentProjectiles)
            {
                if(!shot.Active) continue;
                next=Math.Min(next,Math.Min(shot.ExpiresAt,Time+WallBoundary(shot.Position,shot.Velocity)));
                foreach(var enemy in Enemies) if(enemy.Health>0) next=Math.Min(next,Time+ResentContactLead(shot,enemy));
            }
            if (Dodging) next = Math.Min(next, dodgeUntil);
            if (Resending) next = Math.Min(next, resendUntil);
            if (Absorbing) next = Math.Min(next, absorbUntil);
            double boundary = MotionBoundary(Time, PlayerPosition);
            if (!double.IsPositiveInfinity(boundary)) next = Math.Min(next, Time + boundary);
            bool due = next <= target + Epsilon && !(deferEnd && next >= target - Epsilon);
            double end = due ? Math.Max(Time, next) : target;
            MoveTo(end);
            if (State != DeliveryState.Battle) break;
            if (!due) break;
            ResolveEvents();
            if (Time >= target - Epsilon) break;
        }
    }

    private Vector2 RawPlayerVelocity(double at)
    {
        Vector2 velocity;
        if (at < dodgeUntil - Epsilon) velocity = dodgeDirection * Config.dodgeSpeed;
        else if (at < absorbUntil - Epsilon)
            velocity = !flipInterrupted && at < absorbStarted + Config.absorbRetreatSeconds - Epsilon ? retreatVelocity : Vector2.zero;
        else if (at < resendUntil - Epsilon)
            velocity = activeResend.kind == "projectile" ? Vector2.zero : (resendTo - resendFrom) / activeResend.duration;
        else
        {
            bool attacking = step >= 0 && at < AttackEnd - Epsilon;
            velocity = movement * Config.speed * (attacking ? Config.attackMoveScale : 1);
        }
        return velocity;
    }

    private Vector2 PlayerVelocity(double at, Vector2 position)
    {
        Vector2 velocity = RawPlayerVelocity(at);
        if (Config.walkFootprint != null) return Config.walkFootprint.ConstrainVelocity(position, velocity);
        if (position.x >= Config.arena.x - Epsilon && velocity.x > 0 || position.x <= -Config.arena.x + Epsilon && velocity.x < 0)
            velocity.x = 0;
        if (position.y >= Config.arena.y - Epsilon && velocity.y > 0 || position.y <= -Config.arena.y + Epsilon && velocity.y < 0)
            velocity.y = 0;
        return velocity;
    }

    private double MotionBoundary(double at, Vector2 position)
    {
        Vector2 velocity = PlayerVelocity(at, position);
        double next = Config.walkFootprint == null ? WallBoundary(position, velocity) :
            Config.walkFootprint.MotionBoundary(position, RawPlayerVelocity(at));
        foreach (double end in new[] { dodgeUntil, resendUntil, absorbUntil, absorbStarted + Config.absorbRetreatSeconds, AttackEnd })
            if (end > at + Epsilon) next = Math.Min(next, end - at);
        return next > Epsilon ? next : double.PositiveInfinity;
    }

    private double AttackEnd => step < 0 ? 0 : attackStarted +
        (step == 0 && queued ? Config.EffectiveComboLinkAt + Config.clips[1].duration : Config.clips[step].duration) / Config.speedScale;

    private double WallBoundary(Vector2 position, Vector2 velocity)
    {
        if (Config.walkFootprint != null) return Config.walkFootprint.RayExitTime(position, velocity);
        double next = double.PositiveInfinity;
        if (Math.Abs(velocity.x) > Epsilon)
            next = Math.Min(next, ((velocity.x > 0 ? Config.arena.x : -Config.arena.x) - position.x) / velocity.x);
        if (Math.Abs(velocity.y) > Epsilon)
            next = Math.Min(next, ((velocity.y > 0 ? Config.arena.y : -Config.arena.y) - position.y) / velocity.y);
        return Math.Max(0, next);
    }

    internal Vector2 ResendAimDisplacement()
    {
        var definition = StoredAttack?.Resend;
        if (definition == null) return Vector2.zero;
        if (definition.kind != "projectile") return ResendDistanceEndpoint(definition) - PlayerPosition;

        Vector2 velocity = Forward * definition.speed;
        double travelSeconds = Math.Min(definition.ProjectileFlightSeconds, WallBoundary(PlayerPosition, velocity));
        return velocity * (float)travelSeconds;
    }

    private Vector2 ResendDistanceEndpoint(DeliveryResendDefinition definition) =>
        Constrain(PlayerPosition, PlayerPosition + Forward * definition.distance);

    public double ContactLead(DeliveryEnemy enemy)
    {
        if (enemy.Health <= 0 || enemy.ChargeHit || enemy.Phase != DeliveryEnemyPhase.Charge ||
            enemy.Attack == null || enemy.Attack.Cancelled || enemy.Attack.Completed || enemy.Attack.Generation != generation || enemy.Attack.Definition.kind != "dash")
            return double.PositiveInfinity;
        double remaining = Math.Max(0, enemy.NextEvent - Time);
        Vector2 enemyVelocity = (enemy.ChargeTo - enemy.ChargeFrom) / enemy.Attack.Definition.duration;
        Vector2 player = PlayerPosition, opponent = enemy.Position;
        double elapsed = 0;
        for (int segment = 0; segment < 12; segment++)
        {
            Vector2 playerVelocity = PlayerVelocity(Time + elapsed, player);
            double duration = Math.Min(remaining, MotionBoundary(Time + elapsed, player));
            double lead = FirstContact(opponent - player, enemyVelocity - playerVelocity, enemy.Attack.Definition.width);
            if (lead <= duration + Epsilon) return elapsed + Math.Max(0, lead);
            if (remaining <= duration + Epsilon) break;
            player = Constrain(player, player + playerVelocity * (float)duration);
            opponent += enemyVelocity * (float)duration;
            elapsed += duration;
            remaining -= duration;
        }
        return double.PositiveInfinity;
    }

    public double ProjectileContactLead(DeliveryProjectile shot)
    {
        if (shot == null || !shot.Active || shot.Generation != generation) return double.PositiveInfinity;
        double remaining = Math.Min(shot.ExpiresAt - Time, WallBoundary(shot.Position, shot.Velocity));
        if (remaining < -Epsilon) return double.PositiveInfinity;
        Vector2 player = PlayerPosition, projectile = shot.Position;
        double elapsed = 0;
        for (int segment = 0; segment < 12; segment++)
        {
            Vector2 velocity = PlayerVelocity(Time + elapsed, player);
            double duration = Math.Min(Math.Max(0, remaining), MotionBoundary(Time + elapsed, player));
            double lead = FirstContact(projectile - player, shot.Velocity - velocity, shot.Attack.Definition.width);
            if (lead <= duration + Epsilon) return elapsed + Math.Max(0, lead);
            if (remaining <= duration + Epsilon) break;
            player = Constrain(player, player + velocity * (float)duration); projectile += shot.Velocity * (float)duration;
            elapsed += duration; remaining -= duration;
        }
        return double.PositiveInfinity;
    }

    private static double FirstContact(Vector2 offset, Vector2 velocity, float radius)
    {
        double c = (double)offset.x * offset.x + (double)offset.y * offset.y - (double)radius * radius;
        if (c <= Epsilon) return 0;
        double a = (double)velocity.x * velocity.x + (double)velocity.y * velocity.y;
        double b = 2 * ((double)offset.x * velocity.x + (double)offset.y * velocity.y);
        if (a <= Epsilon || b >= 0) return double.PositiveInfinity;
        double discriminant = b * b - 4 * a * c;
        if (discriminant < -Epsilon) return double.PositiveInfinity;
        return (-b - Math.Sqrt(Math.Max(0, discriminant))) / (2 * a);
    }

    private void MoveTo(double end)
    {
        float delta = (float)Math.Max(0, end - Time);
        Vector2 previous = PlayerPosition;
        bool sending = Resending;
        Vector2 velocity = PlayerVelocity(Time, PlayerPosition);
        Time = end;
        contactHits.RemoveAll(hit => Time - hit.At >= Config.contactFx.lifetime - Epsilon);
        PlayerPosition = Constrain(PlayerPosition, PlayerPosition + velocity * delta);
        foreach (var shot in Projectiles) if (shot.Active) shot.Position = Constrain(shot.Position, shot.Position + shot.Velocity * delta);
        foreach(var shot in ResentProjectiles) if(shot.Active) shot.Position=Constrain(shot.Position,shot.Position+shot.Velocity*delta);
        if (sending && activeResend.kind == "dash")
        {
            foreach (var enemy in Enemies)
                if (enemy.Health > 0 && !resendHits.Contains(enemy.Id) && SegmentDistance(enemy.Position, previous, PlayerPosition) <= activeResend.width)
                { resendHits.Add(enemy.Id); Damage(enemy, activeResend.damage, activeResend.guardDamage, DeliveryDamageKind.Resend, attackId, 0); }
        }
        foreach (var enemy in Enemies)
        {
            if (enemy.Health <= 0 || enemy.Phase != DeliveryEnemyPhase.Charge || enemy.Attack==null || enemy.Attack.Definition.kind != "dash"&&!enemy.Attack.Definition.IsMovement) continue;
            float progress = Mathf.Clamp01((float)((end - enemy.PhaseStarted) / enemy.Attack.Definition.duration));
            enemy.Position = Vector2.Lerp(enemy.ChargeFrom, enemy.ChargeTo, progress);
        }
        if (Health <= 0) End(DeliveryState.Failed);
        else if (!NavigationOnly && Enemies.TrueForAll(enemy => enemy.Health <= 0)) End(DeliveryState.Won);
    }

    private void ResolveEvents()
    {
        if (step >= 0)
        {
            var clip = Config.clips[step];
            if (!impacted && AttackElapsed + Epsilon >= clip.ImpactTime)
            {
                impacted = true;
                BasicImpact?.Invoke(this);
                if (!NavigationOnly) ResolveBasicImpact();
            }
            if (step == 0 && queued && AttackElapsed + Epsilon >= Config.EffectiveComboLinkAt) BeginAttack(1);
            else if (AttackElapsed + Epsilon >= clip.duration) ClearCombo();
        }
        if (NavigationOnly) return;
        if (Enemies.TrueForAll(enemy => enemy.Health <= 0)) { End(DeliveryState.Won); return; }
        foreach (var enemy in Enemies)
        {
            if (enemy.Health <= 0 || enemy.ChargeHit || enemy.Phase != DeliveryEnemyPhase.Charge ||
                enemy.Attack == null || enemy.Attack.Cancelled || enemy.Attack.Completed || enemy.Attack.Generation != generation) continue;
            if (enemy.Attack.Definition.kind == "pulse") { ResolvePulse(enemy); continue; }
            if (enemy.Attack.Definition.kind == "projectile") { LaunchProjectile(enemy); continue; }
            if (enemy.Attack.Definition.IsMovement) continue;
            if ((enemy.Position - PlayerPosition).sqrMagnitude > enemy.Attack.Definition.width * enemy.Attack.Definition.width + 0.000001f) continue;
            enemy.ChargeHit = true;
            if (!Dodging) Hurt(enemy.Attack.Definition.damage);
        }
        ResolveProjectiles();
        if (State != DeliveryState.Battle) return;
        ResolveResentProjectiles();
        if (resent && Time >= resendUntil - Epsilon) { resent = false; Log("resend-end"); }
        foreach (var enemy in Enemies)
        {
            if (enemy.Health <= 0 || Time < enemy.NextEvent - Epsilon) continue;
            enemy.PhaseStarted = Time;
            if (enemy.Phase == DeliveryEnemyPhase.Rest)
            {
                var pattern = enemy.Profile?.pattern ?? Config.enemyPattern;
                BeginEnemyAttack(enemy, pattern[enemy.Pattern++ % pattern.Length]);
            }
            else if (enemy.Phase == DeliveryEnemyPhase.Warning)
            { ActivateEnemyAttack(enemy, false); }
            else { NotifyEnemyPresentation(enemy, true); if (enemy.Attack != null) enemy.Attack.Completed = true; enemy.Phase = DeliveryEnemyPhase.Rest;
                enemy.NextEvent = Time + (enemy.Attack?.Definition.recoverySeconds>0 ? enemy.Attack.Definition.recoverySeconds : Config.enemyRest); }
            Log($"enemy-phase id={enemy.Id} phase={enemy.Phase} marked={enemy.Marked}");
            if (State != DeliveryState.Battle) return;
        }
        if (Enemies.TrueForAll(enemy => enemy.Health <= 0)) End(DeliveryState.Won);
    }

    private void ResolveBasicImpact()
    {
        foreach (var enemy in Enemies)
            if (enemy.Health > 0 && !attackHits.Contains(enemy.Id) && InAttackSector(enemy.Position))
            {
                int hp = enemy.Health, guard = enemy.Guard;
                attackHits.Add(enemy.Id); Damage(enemy, Config.attackDamage + (Reinforced ? Config.reinforcedBonus : 0), Config.guardDamage,
                    DeliveryDamageKind.Basic, attackId, Step);
                if (step == 1 && (enemy.Health != hp || enemy.Guard != guard))
                {
                    contactHits.Add(new DeliveryContactHit(++nextContactId, attackId, enemy.Id, generation, Time, PlayerPosition, enemy.Position, AttackForward, guard > 0));
                    Log($"contact-hit id={nextContactId} target={enemy.Id} guarded={guard > 0}");
                }
            }
        Message = attackHits.Count > 0 ? Config.hit : Config.miss;
        Log("impact");
    }

    private void ActivateEnemyAttack(DeliveryEnemy enemy, bool deferPulse)
    {
        enemy.Phase = DeliveryEnemyPhase.Charge;
        enemy.PhaseStarted = Time;
        enemy.ChargeHit = false;
        bool pulse = enemy.Attack.Definition.kind == "pulse";
        bool projectile = enemy.Attack.Definition.kind == "projectile";
        enemy.NextEvent = Time + ((pulse || projectile) && deferPulse ? 0 : enemy.Attack.Definition.duration);
        if (enemy.Attack.Definition.kind == "dash" || enemy.Attack.Definition.IsMovement) NotifyEnemyPresentation(enemy, false);
        if (pulse && !deferPulse) ResolvePulse(enemy);
        if (projectile && !deferPulse) { LaunchProjectile(enemy); ResolveProjectiles(); }
    }

    private void ResolvePulse(DeliveryEnemy enemy)
    {
        if (enemy.ChargeHit) return;
        var attack = enemy.Attack;
        enemy.ChargeHit = true;
        enemy.NextEvent = Time + attack.Definition.duration;
        NotifyEnemyPresentation(enemy, false);
        bool inside = (PlayerPosition - enemy.ChargeFrom).sqrMagnitude <= attack.Definition.radius * attack.Definition.radius + 0.000001f;
        Log($"pulse instance={attack.Id} center={enemy.ChargeFrom} radius={attack.Definition.radius:F3} inside={inside} dodge={Dodging}");
        if (inside && !Dodging) Hurt(attack.Definition.damage);
    }

    private void LaunchProjectile(DeliveryEnemy enemy)
    {
        if (enemy.ChargeHit) return;
        enemy.ChargeHit = true;
        enemy.NextEvent = Time + enemy.Attack.Definition.duration;
        var shot = new DeliveryProjectile(enemy.Attack, enemy.ChargeFrom,
            enemy.AttackDirection * enemy.Attack.Definition.speed, Time + enemy.Attack.Definition.lifetime);
        Projectiles.Add(shot);
        EmitLaunch(false,shot.Attack.SourceKind,shot.Attack.Resend?.kind,shot.OwnerId,shot.Id,shot.Attack.SourceSilhouetteId,shot.Position,shot.Velocity.normalized);
        Log($"projectile-launch instance={shot.Id} owner={shot.OwnerId} p={shot.Position} velocity={shot.Velocity} expires={shot.ExpiresAt:F6}");
    }

    private void ResolveProjectiles()
    {
        foreach (var shot in Projectiles)
        {
            if (!shot.Active || shot.Generation != generation) continue;
            float radius = shot.Attack.Definition.width;
            if ((shot.Position - PlayerPosition).sqrMagnitude <= radius * radius + .000001f)
            {
                shot.Completed = true;
                Log($"projectile-contact instance={shot.Id} dodge={Dodging}");
                if (!Dodging) Hurt(shot.Attack.Definition.damage);
            }
            else if (Time >= shot.ExpiresAt - Epsilon || WallBoundary(shot.Position, shot.Velocity) <= Epsilon)
            { shot.Completed = true; Log($"projectile-end instance={shot.Id}"); }
            if (State != DeliveryState.Battle) break;
        }
    }

    private void ClearProjectiles()
    {
        foreach (var shot in Projectiles) shot.Cancelled = true;
        Projectiles.Clear();
        foreach(var shot in ResentProjectiles) shot.Active=false;
        ResentProjectiles.Clear();
    }

    private double ResentContactLead(DeliveryResentProjectile shot, DeliveryEnemy enemy)
    {
        Vector2 velocity = enemy.Phase==DeliveryEnemyPhase.Charge && enemy.Attack!=null && (enemy.Attack.Definition.kind=="dash"||enemy.Attack.Definition.IsMovement) && !enemy.Attack.Cancelled && !enemy.Attack.Completed ? (enemy.ChargeTo-enemy.ChargeFrom)/enemy.Attack.Definition.duration : Vector2.zero;
        double lead=FirstContact(shot.Position-enemy.Position,shot.Velocity-velocity,shot.Definition.width);
        return lead <= Math.Min(shot.ExpiresAt-Time,WallBoundary(shot.Position,shot.Velocity))+Epsilon ? lead : double.PositiveInfinity;
    }
    private void ResolveResentProjectiles()
    {
        foreach(var shot in ResentProjectiles)
        {
            if(!shot.Active || shot.Generation!=generation) continue;
            DeliveryEnemy target=null;
            foreach(var enemy in Enemies) if(enemy.Health>0 && (enemy.Position-shot.Position).sqrMagnitude <= shot.Definition.width*shot.Definition.width+.000001f && (target==null || enemy.Id<target.Id)) target=enemy;
            if(target!=null)
            {
                shot.Active=false;
                var value=shot.Definition;
                Damage(target,value.damage,value.guardDamage,DeliveryDamageKind.Resend,(int)shot.Id,0);
            }
            else if(Time>=shot.ExpiresAt-Epsilon || WallBoundary(shot.Position,shot.Velocity)<=Epsilon) shot.Active=false;
        }
    }
    private void EmitLaunch(bool resend,string sourceKind,string resendKind,int owner,long instance,string silhouette,Vector2 position,Vector2 direction)
    {
        var value=new DeliveryAttackLaunch(++nextLaunchId,generation,Time,resend,sourceKind,resendKind,owner,instance,silhouette,position,direction);
        LastLaunch=value;
        AttackLaunched?.Invoke(value);
    }

    public bool InAttackSector(Vector2 position)
    {
        Vector2 offset = position - PlayerPosition;
        return offset.sqrMagnitude <= Config.range * Config.range + Epsilon &&
            (offset.sqrMagnitude <= Epsilon || Vector2.Dot(offset.normalized, AttackForward) + Epsilon >= Mathf.Cos(Config.arcDegrees * Mathf.Deg2Rad * 0.5f));
    }

    private void Damage(DeliveryEnemy enemy, int damage, int guardDamage, DeliveryDamageKind kind, int sourceAttackId, int sourceStep)
    {
        int hp = enemy.Health, guard = enemy.Guard;
        if (enemy.Guard > 0) enemy.Guard = Math.Max(0, enemy.Guard - guardDamage);
        else enemy.Health = Math.Max(0, enemy.Health - damage);
        if (enemy.Health != hp || enemy.Guard != guard)
        {
            var hit = new DeliveryDamageHit(++nextDamageId, generation, enemy.Id, enemy.Position, Time,
                kind, sourceAttackId, sourceStep, hp, enemy.Health, guard, enemy.Guard);
            damageHits.Add(hit);
            EnemyDamaged?.Invoke(hit);
        }
        Log($"hit enemy={enemy.Id} enemyXZ={enemy.Position} hp={hp}->{enemy.Health} guard={guard}->{enemy.Guard}");
    }

    public void Hurt(int damage)
    {
        if (State != DeliveryState.Battle) return;
        entryRestoreAvailable = false;
        if (Time < absorbStarted + Config.absorbOtherInvulnSeconds - Epsilon) return;
        Health = Math.Max(0, Health - damage);
        if (Absorbing) flipInterrupted = true;
        ClearCombo();
        Log($"hurt damage={damage} playerHP={Health}");
        if (Health <= 0) End(DeliveryState.Failed);
    }
    public void ChangeRoom()
    {
        LastLaunch = null;
        contactHits.Clear();
        damageHits.Clear();
        ClearProjectiles(); enemyActiveNotified.Clear(); enemyRecoveryNotified.Clear();
        generation++;
        foreach (var enemy in Enemies)
        {
            if (enemy.Attack != null) enemy.Attack.Cancelled = true;
            enemy.Phase = DeliveryEnemyPhase.Rest;
            enemy.NextEvent = Time + Config.enemyRest;
        }
        specialHeld = false;
        ClearCombo();
        resendUntil = Time;
        resent = false;
        resendHits.Clear();
        absorbUntil = Time;
        flipInterrupted = true;
        Log("room-change");
    }
    public void Deliver() { if (State == DeliveryState.Won) { State = DeliveryState.Delivered; LastLaunch = null; StoredAttack = null; contactHits.Clear(); damageHits.Clear(); ClearCombo(); } }
    public void Close() { End(DeliveryState.Closed); }
    private void End(DeliveryState state)
    {
        bool first = State == DeliveryState.Battle;
        if (first) Result = new DeliveryBattleResult(state, Health, StoredAttack);
        State = state; LastLaunch=null; StoredAttack = null; ClearCombo(); movement = Vector2.zero;
        if (state != DeliveryState.Won) contactHits.Clear();
        if (state != DeliveryState.Won) damageHits.Clear();
        ClearProjectiles(); enemyActiveNotified.Clear(); enemyRecoveryNotified.Clear();
        absorbUntil = resendUntil = dodgeUntil = Time;
        flipInterrupted = true;
        Log("end");
        if (first) Finished?.Invoke(Result);
    }
    private void ClearCombo() { step = -1; queued = impacted = false; attackHits.Clear(); }
    private Vector2 Clamp(Vector2 position) => new(Mathf.Clamp(position.x, -Config.arena.x, Config.arena.x), Mathf.Clamp(position.y, -Config.arena.y, Config.arena.y));
    private Vector2 Constrain(Vector2 from, Vector2 to) => Config.walkFootprint == null ? Clamp(to) : Config.walkFootprint.Constrain(from, to);
    private static float SegmentDistance(Vector2 point, Vector2 from, Vector2 to)
    { Vector2 line = to - from; return Vector2.Distance(point, from + line * (line.sqrMagnitude == 0 ? 0 : Mathf.Clamp01(Vector2.Dot(point - from, line) / line.sqrMagnitude))); }
    private void Log(string action) => Trace?.Invoke($"t={Time:F6} {action} attack={attackId} step={Step} frame={(Step == 0 ? 0 : Frame + 1)} trackFrame={(Step == 2 ? 8 + Frame : Step == 1 ? Frame + 1 : 0)} p={PlayerPosition} f={AttackForward} envelope={Envelope} state={State}");
}

public readonly struct DeliveryContactHit
{
    public readonly long Id;
    public readonly int AttackId, TargetId, Generation;
    public readonly double At;
    public readonly Vector2 Source, Target, Forward;
    public readonly bool Guarded;
    internal DeliveryContactHit(long id, int attackId, int targetId, int generation, double at, Vector2 source, Vector2 target, Vector2 forward, bool guarded)
    { Id = id; AttackId = attackId; TargetId = targetId; Generation = generation; At = at; Source = source; Target = target; Forward = forward; Guarded = guarded; }
}
