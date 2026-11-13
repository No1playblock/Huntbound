using System;
using UnityEngine;

[Serializable]
public sealed class HuntConfig
{
    public string saveKey, title, normalName, hardName, weaponName, companionName;
    public string attackName, dodgeName, skillName, backName, victoryName, defeatName, lockedName, moveName;
    public string hubInfo, stageInfo, costInfo, resultInfo, playerInfo, enemyInfo, clearWarning, staggerName;
    public string slashName, slashLearned, upgradePreview, slashPreview, unlockInfo;
    public int attackGuardDamage, downwardSlashBonus;
    public float downwardSlashWindup;
    public int health, attackDamage, skillBreak, weaponBonus, companionBonus, upgradeCost;
    public float speed, attackRange, attackCooldown, dodgeDistance, dodgeDuration, dodgeCooldown;
    public float skillRange, skillCooldown, staggerTime;
    public Vector2 arena, spawn;
    public HuntPresentation presentation;
    public HuntCombatFeedback feedback;
    public HuntEnemy field;
    public HuntDifficulty normal, hard;

    public static HuntConfig Parse(TextAsset source)
    {
        if (source == null)
            throw new ArgumentException("Assign the Hunt configuration asset.");
        var config = JsonUtility.FromJson<HuntConfig>(source.text);
        if (config == null || string.IsNullOrWhiteSpace(config.saveKey) ||
            config.arena.x <= 0 || config.arena.y <= 0 ||
            config.presentation == null || !config.presentation.IsValid ||
            config.feedback == null || !config.feedback.IsValid ||
            config.attackGuardDamage <= 0 || config.downwardSlashBonus <= 0 ||
            config.downwardSlashWindup <= 0 || config.downwardSlashWindup >= config.staggerTime ||
            string.IsNullOrWhiteSpace(config.slashName) || string.IsNullOrWhiteSpace(config.slashLearned) ||
            string.IsNullOrWhiteSpace(config.upgradePreview) || string.IsNullOrWhiteSpace(config.slashPreview) ||
            string.IsNullOrWhiteSpace(config.unlockInfo) ||
            config.health <= 0 || config.speed <= 0 || config.attackDamage <= 0 || config.attackRange <= 0 ||
            config.attackCooldown <= 0 || config.dodgeDistance <= 0 || config.dodgeDuration <= 0 ||
            config.dodgeCooldown < config.dodgeDuration || config.skillRange <= 0 || config.skillBreak <= 0 ||
            config.skillCooldown <= 0 || config.staggerTime <= 0 ||
            config.weaponBonus <= 0 || config.companionBonus <= 0 || config.upgradeCost <= 0 ||
            config.normal == null || config.hard == null ||
            config.normal.reward < config.upgradeCost || config.hard.reward <= config.normal.reward ||
            !config.ValidEnemy(config.field) || !config.ValidEnemy(config.normal.boss) ||
            !config.ValidEnemy(config.hard.boss) || !config.InArena(config.spawn) ||
            config.normal.boss.guard <= 0 || config.hard.boss.guard <= 0 ||
            config.hard.boss.strikes <= config.normal.boss.strikes)
            throw new ArgumentException($"Invalid hunt configuration in {source.name}.");
        return config;
    }

    private bool ValidEnemy(HuntEnemy enemy) =>
        enemy != null && enemy.health > 0 && enemy.guard >= 0 && enemy.damage > 0 &&
        enemy.radius > 0 && enemy.speed > 0 && enemy.windup > 0 && enemy.recovery > 0 &&
        enemy.strikes > 0 && enemy.displaySize > 0 && InArena(enemy.spawn);

    private bool InArena(Vector2 point) => Mathf.Abs(point.x) < arena.x && Mathf.Abs(point.y) < arena.y;
}

[Serializable]
public sealed class HuntCombatFeedback
{
    public float messageDuration, hitFlashDuration;
    public Color playerHitColor, enemyHitColor, guardHitColor;
    public string attackCooldown, attackDuringDodge, attackOutOfRange, attackHit;
    public string breakCooldown, breakNoGuard, breakOutOfRange, breakHit, breakShattered;
    public string dodgeCooldown, playerHit, slashUnavailable, slashPreparing, slashHit, slashCancelled;

    internal bool IsValid => messageDuration > 0 && hitFlashDuration > 0 &&
        playerHitColor.a > 0 && enemyHitColor.a > 0 && guardHitColor.a > 0 &&
        !string.IsNullOrWhiteSpace(attackCooldown) && !string.IsNullOrWhiteSpace(attackDuringDodge) &&
        !string.IsNullOrWhiteSpace(attackOutOfRange) &&
        !string.IsNullOrWhiteSpace(attackHit) && !string.IsNullOrWhiteSpace(breakCooldown) &&
        !string.IsNullOrWhiteSpace(breakNoGuard) && !string.IsNullOrWhiteSpace(breakOutOfRange) &&
        !string.IsNullOrWhiteSpace(breakHit) && !string.IsNullOrWhiteSpace(breakShattered) &&
        !string.IsNullOrWhiteSpace(slashUnavailable) && !string.IsNullOrWhiteSpace(slashPreparing) &&
        !string.IsNullOrWhiteSpace(slashHit) && !string.IsNullOrWhiteSpace(slashCancelled) &&
        !string.IsNullOrWhiteSpace(dodgeCooldown) && !string.IsNullOrWhiteSpace(playerHit);
}

[Serializable]
public sealed class HuntPresentation
{
    public float depthScale, sideMargin, rearWallHeight, frontMargin, playerHeight, enemyHeight;

    internal bool IsValid => depthScale > 0 && depthScale <= 1 &&
        sideMargin >= 0 && rearWallHeight >= 0 && frontMargin >= 0 &&
        playerHeight > 0 && enemyHeight > 0;
}

[Serializable]
public sealed class HuntEnemy
{
    public Vector2 spawn;
    public int health, guard, damage, strikes;
    public float radius, speed, windup, recovery, displaySize;
}

[Serializable]
public sealed class HuntDifficulty
{
    public int reward;
    public HuntEnemy boss;
}

[Serializable]
public sealed class HuntProgress
{
    public int material, weapon, companion;
    public bool hardUnlocked;
}
