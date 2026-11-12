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
    [SerializeField] private AudioSource effects;
    [SerializeField] private AudioClip attackSound, dodgeSound, hitSound;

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
                playerSwing = true;
                playerAttackTime = playerAttack.ImpactTime;
                attackFacesLeft = enemy.transform.position.x < player.transform.position.x;
                Play(attackSound);
                break;
            case HuntCombatCue.PlayerDodge:
                Play(dodgeSound);
                break;
            case HuntCombatCue.PlayerHit:
                Play(hitSound);
                break;
            case HuntCombatCue.EnemyWindup:
                bossAnticipating = true;
                break;
            case HuntCombatCue.EnemyAttack:
                bossAnticipating = false;
                bossSwing = true;
                bossAttackTime = bossAttack.ImpactTime;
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
            tracking = playerSwing = bossSwing = bossAnticipating = false;
            playerWalk = enemyWalk = 0;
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

        Sprite swing = playerSwing ? playerAttack.At(playerAttackTime, false) : null;
        playerSwing = swing != null;
        playerAttackTime += delta;
        if (playerSwing)
            player.flipX = attackFacesLeft;
        Sprite walk = playerMoving ? playerMove.At(playerWalk, true) : null;
        Apply(player, playerIdle, swing ?? walk ?? playerIdle,
            swing != null ? playerAttack.ScaleMultiplier : walk != null ? playerMove.ScaleMultiplier : 1);

        if (!hunt.IsBossActive)
        {
            bossSwing = bossAnticipating = false;
            return;
        }

        Sprite strike = bossSwing ? bossAttack.At(bossAttackTime, false) : null;
        bossSwing = strike != null;
        bossAttackTime += delta;
        Sprite warning = bossAnticipating ? bossAttack.At(0, false) : null;
        Sprite advance = enemyMoving ? bossMove.At(enemyWalk, true) : null;
        Apply(enemy, bossIdle, strike ?? warning ?? advance ?? bossIdle,
            strike != null || warning != null ? bossAttack.ScaleMultiplier : advance != null ? bossMove.ScaleMultiplier : 1);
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
