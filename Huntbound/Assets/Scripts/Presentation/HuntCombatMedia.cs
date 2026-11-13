using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class HuntCombatMedia : MonoBehaviour
{
    [Serializable]
    private sealed class Sequence
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField, Min(1)] private float framesPerSecond;
        [SerializeField, Min(0)] private int impactFrame;
        [SerializeField, Min(0.01f)] private float scaleMultiplier = 1;

        internal float ImpactTime => framesPerSecond > 0 ? impactFrame / framesPerSecond : 0;
        internal float ScaleMultiplier => scaleMultiplier;

        internal Sprite At(float time, bool loop)
        {
            if (frames == null || frames.Length == 0 || framesPerSecond <= 0)
                return null;
            if (float.IsPositiveInfinity(time))
                return null;
            int frame = Mathf.FloorToInt(time * framesPerSecond);
            if (loop)
                frame %= frames.Length;
            return frame < frames.Length ? frames[frame] : null;
        }
    }

    [SerializeField] private HuntView hunt;
    [SerializeField] private SpriteRenderer player, enemy;
    [SerializeField] private Sprite playerIdle, bossIdle;
    [SerializeField] private Sequence playerMove, playerAttack, bossMove, bossAttack;
    [SerializeField] private Sequence playerDownwardSlash, bossSecondAttack, playerDodge;
    [SerializeField] private AudioSource effects;
    [SerializeField] private AudioClip attackSound, dodgeSound, hitSound;

    private bool downwardSwing;
    private float dodgeFrameTime = float.PositiveInfinity;
    private Sequence activeBossAttack;
    private Vector3 previousPlayer, previousEnemy;
    private float playerWalk, enemyWalk;
    private float playerAttackTime, bossAttackTime;
    private bool playerSwing, bossSwing, bossAnticipating, attackFacesLeft, tracking;

    private void OnEnable() => hunt.CombatCue += OnCombatCue;
    private void OnDisable() => hunt.CombatCue -= OnCombatCue;

    private void OnCombatCue(HuntCombatCue cue)
    {
        switch (cue)
        {
            case HuntCombatCue.PlayerAttack:
                downwardSwing = false;
                playerSwing = true;
                playerAttackTime = playerAttack.ImpactTime;
                attackFacesLeft = enemy.transform.position.x < player.transform.position.x;
                Play(attackSound);
                break;
            case HuntCombatCue.DownwardSlashReady:
                playerSwing = false;
                downwardSwing = true;
                attackFacesLeft = enemy.transform.position.x < player.transform.position.x;
                break;
            case HuntCombatCue.DownwardSlashImpact:
                downwardSwing = false;
                if (playerDownwardSlash != null)
                {
                    playerSwing = true;
                    playerAttackTime = playerDownwardSlash.ImpactTime;
                    downwardSwing = true;
                }
                Play(attackSound);
                break;
            case HuntCombatCue.DownwardSlashCancelled:
                downwardSwing = playerSwing = false;
                break;
            case HuntCombatCue.PlayerDodge:
                dodgeFrameTime = 0;
                Play(dodgeSound);
                break;
            case HuntCombatCue.PlayerHit:
                Play(hitSound);
                break;
            case HuntCombatCue.EnemyWindup:
                activeBossAttack = hunt.StrikeIndex > 1 && bossSecondAttack != null &&
                    bossSecondAttack.At(0, false) != null ? bossSecondAttack : bossAttack;
                bossSwing = false;
                bossAnticipating = true;
                break;
            case HuntCombatCue.EnemyAttack:
                bossAnticipating = false;
                bossSwing = true;
                bossAttackTime = (activeBossAttack ?? bossAttack).ImpactTime;
                break;
            case HuntCombatCue.GuardBroken:
                bossAnticipating = bossSwing = false;
                break;
        }
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
            effects.PlayOneShot(clip);
    }

    private void LateUpdate()
    {
        if (!player.enabled || !enemy.enabled)
        {
            tracking = downwardSwing = playerSwing = bossSwing = bossAnticipating = false;
            playerWalk = enemyWalk = 0;
            dodgeFrameTime = float.PositiveInfinity;
            return;
        }

        Vector3 playerPosition = player.transform.position;
        Vector3 enemyPosition = enemy.transform.position;
        bool playerMoving = tracking && playerPosition != previousPlayer;
        bool enemyMoving = tracking && enemyPosition != previousEnemy;
        previousPlayer = playerPosition;
        previousEnemy = enemyPosition;
        tracking = true;
        float delta = Time.deltaTime;
        playerWalk = playerMoving ? playerWalk + delta : 0;
        enemyWalk = enemyMoving ? enemyWalk + delta : 0;

        Sequence playerSequence = downwardSwing && playerDownwardSlash != null ? playerDownwardSlash : playerAttack;
        Sprite swing = hunt.IsSlashPreparing ? playerDownwardSlash?.At(0, false) :
            playerSwing ? playerSequence.At(playerAttackTime, false) : null;
        playerSwing = swing != null;
        playerAttackTime += delta;
        if (playerSwing)
            player.flipX = attackFacesLeft;
        Sprite walk = playerMoving ? playerMove.At(playerWalk, true) : null;
        Sprite dodge = playerDodge?.At(dodgeFrameTime, false);
        dodgeFrameTime += delta;
        Apply(player, playerIdle, dodge ?? swing ?? walk ?? playerIdle,
            dodge != null ? playerDodge.ScaleMultiplier :
            swing != null ? playerSequence.ScaleMultiplier : walk != null ? playerMove.ScaleMultiplier : 1);

        if (!hunt.IsBossActive)
        {
            bossSwing = bossAnticipating = false;
            return;
        }

        Sequence bossSequence = activeBossAttack ?? bossAttack;
        Sprite strike = bossSwing ? bossSequence.At(bossAttackTime, false) : null;
        bossSwing = strike != null;
        bossAttackTime += delta;
        Sprite warning = bossAnticipating ? bossSequence.At(0, false) : null;
        Sprite advance = enemyMoving ? bossMove.At(enemyWalk, true) : null;
        Apply(enemy, bossIdle, strike ?? warning ?? advance ?? bossIdle,
            strike != null || warning != null ? bossSequence.ScaleMultiplier : advance != null ? bossMove.ScaleMultiplier : 1);
    }

    private static void Apply(SpriteRenderer renderer, Sprite idle, Sprite sprite, float multiplier)
    {
        if (sprite == null)
            return;

        float scale = renderer.sprite.bounds.size.y / idle.bounds.size.y * multiplier;
        Vector3 current = renderer.transform.localScale;
        renderer.transform.localScale = new Vector3(current.x * scale, current.y * scale, current.z);
        renderer.sprite = sprite;
    }
}
