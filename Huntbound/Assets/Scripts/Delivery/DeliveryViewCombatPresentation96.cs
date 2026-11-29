using System;
using System.Collections.Generic;
using UnityEngine;

// Presentation callbacks consume committed model snapshots; they never schedule or resolve combat.
public sealed partial class DeliveryView
{
    private DeliveryCombatVfx96 combatVfx96;
    private DeliveryAttackAudio96 attackAudio96;
    private DeliveryRun combatPresentation96Run;
    private int combatPresentation96Generation;
    private bool combatPresentation96Warning;
    private readonly List<BasicCue96> basicCues96 = new();
    private readonly List<EnemyCue96> enemyCues96 = new();
    private struct BasicCue96 { public int id,step; public double at; public Vector2 position; public string direction; public bool flipped; }
    private struct EnemyCue96 { public DeliveryEnemyActive snapshot;public bool complete;public float radius; }
    public DeliveryCombatVfx96 CombatVfx96 => combatVfx96;
    public DeliveryAttackAudio96 AttackAudio96 => attackAudio96;

    private void InitializeCombatPresentation96()
    {
        try { attackAudio96 = new DeliveryAttackAudio96(transform); }
        catch (Exception error) { WarnCombatPresentation96(error); }
        try { combatVfx96 = new DeliveryCombatVfx96(world, ViewCamera, DeliveryCombatVfx96Settings.LoadOrNull()); }
        catch (Exception error) { WarnCombatPresentation96(error); }
        BindCombatPresentation96();
    }
    private void WarnCombatPresentation96(Exception error)
    {
        if (!combatPresentation96Warning) Debug.LogWarning("Combat effects unavailable; existing combat continues: " + error.Message, this);
        combatPresentation96Warning = true;
    }
    private void DetachCombatPresentation96()
    {
        if (combatPresentation96Run == null) return;
        combatPresentation96Run.BasicImpact -= OnCombatBasic96;
        combatPresentation96Run.AttackLaunched -= OnCombatLaunch96;
        combatPresentation96Run.EnemyAttackActivated -= OnCombatEnemyActive96;
        combatPresentation96Run.EnemyAttackRecovered -= OnCombatEnemyRecovered96;
        combatPresentation96Run.Finished -= OnCombatFinished96;
    }
    private void BindCombatPresentation96()
    {
        if (disposed || Run == null || attackAudio96 == null && combatVfx96 == null) return;
        attackAudio96?.SetPaused(approvedModalMode == "pause");
        if (ReferenceEquals(combatPresentation96Run, Run) && combatPresentation96Generation == Run.Generation) return;
        DetachCombatPresentation96();basicCues96.Clear();enemyCues96.Clear();combatVfx96?.Reset();
        combatPresentation96Run = Run;combatPresentation96Generation = Run.Generation;attackAudio96?.ResetForRun(Run);
        if (Run.State != DeliveryState.Battle) return;
        Run.BasicImpact += OnCombatBasic96;Run.AttackLaunched += OnCombatLaunch96;
        Run.EnemyAttackActivated += OnCombatEnemyActive96;Run.EnemyAttackRecovered += OnCombatEnemyRecovered96;
        Run.Finished += OnCombatFinished96;
    }
    private bool CurrentCombat96(DeliveryRun source) => !disposed && ReferenceEquals(source, Run) &&
        ReferenceEquals(source, combatPresentation96Run) && source.Generation == combatPresentation96Generation;
    private void OnCombatBasic96(DeliveryRun source)
    {
        if (!CurrentCombat96(source)) return;
        try
        {
            attackAudio96?.OnBasic(source, source.BasicAttackId);
            if (combatVfx96 == null) return;
            bool approvedHorizontal=approvedLemCaches!=null;
            string direction = approvedHorizontal ? (ApprovedLemLeft(source.AttackForward)?"horizontal-left":"horizontal-right") : "horizontal";
            foreach (var cache in lemDirectionCaches)
                if (!approvedHorizontal && cache.data.Matches(source.AttackForward)) { direction = cache.data.id; break; }
            if (basicCues96.Count >= combatVfx96.Catalog.maxTrackedEvents) basicCues96.RemoveAt(0);
            basicCues96.Add(new BasicCue96 { id=source.BasicAttackId,step=source.Step,at=source.Time,
                position=source.PlayerPosition,direction=direction,flipped=!approvedHorizontal && source.AttackForward.x<0 });
        }
        catch (Exception error) { WarnCombatPresentation96(error); }
    }
    private void OnCombatLaunch96(DeliveryAttackLaunch launch)
    {
        if (!CurrentCombat96(combatPresentation96Run)) return;
        try { attackAudio96?.OnProjectileLaunch(combatPresentation96Run, launch); }
        catch (Exception error) { WarnCombatPresentation96(error); }
    }
    private void OnCombatEnemyActive96(DeliveryEnemyActive snapshot) => QueueCombatEnemy96(snapshot, false);
    private void OnCombatEnemyRecovered96(DeliveryEnemyActive snapshot) => QueueCombatEnemy96(snapshot, true);
    private void QueueCombatEnemy96(DeliveryEnemyActive snapshot,bool complete)
    {
        if (!CurrentCombat96(snapshot.Run) || snapshot.Generation != combatPresentation96Generation) return;
        try
        {
            if (!complete) attackAudio96?.OnEnemyActive(snapshot);
            if (combatVfx96 == null) return;
            float radius=0;
            foreach (var enemy in snapshot.Run.Enemies)
                if (enemy.Id==snapshot.OwnerId && enemy.Attack?.Id==snapshot.AttackInstanceId)
                { radius=enemy.Attack.Definition.radius; break; }
            if (enemyCues96.Count >= combatVfx96.Catalog.maxTrackedEvents) enemyCues96.RemoveAt(0);
            enemyCues96.Add(new EnemyCue96 { snapshot=snapshot,complete=complete,radius=radius });
        }
        catch (Exception error) { WarnCombatPresentation96(error); }
    }
    private void OnCombatFinished96(DeliveryBattleResult result)
    {
        DetachCombatPresentation96();
        try { attackAudio96?.OnTerminal(result.State); }
        catch (Exception error) { WarnCombatPresentation96(error); }
        // A committed killing swing may finish its short visual/audio tail. Other terminal states clear below.
        if (result.State != DeliveryState.Won) { basicCues96.Clear();enemyCues96.Clear();combatVfx96?.Reset(); }
    }
    private void RenderCombatPresentation96()
    {
        BindCombatPresentation96();attackAudio96?.Tick();
        if (combatVfx96 == null || Run == null) return;
        try
        {
            combatVfx96.Render(Run, approvedModalMode == "pause");
            foreach (var cue in basicCues96)
                if (combatVfx96.TryBasicAnchors(cue.step,cue.direction,PlayerSprite,out var grip,out var hook))
                {
                    if (PlayerSprite.flipX != cue.flipped)
                    {
                        var local=PlayerSprite.transform.InverseTransformPoint(grip);local.x=-local.x;grip=PlayerSprite.transform.TransformPoint(local);
                        local=PlayerSprite.transform.InverseTransformPoint(hook);local.x=-local.x;hook=PlayerSprite.transform.TransformPoint(local);
                    }
                    Vector3 shift=Ground(cue.position)-Ground(Run.PlayerPosition);grip+=shift;hook+=shift;
                    float scale=PlayerSprite.transform.lossyScale.x/Run.Config.playerScale;
                    combatVfx96.SpawnBasic(Run,cue.id,cue.step,hook,hook-grip,ActorSortingOrder(cue.position.y),PlayerSprite.sortingLayerID,eventAt:cue.at,visualScale:scale);
                }
            basicCues96.Clear();
            foreach (var cue in enemyCues96)
            {
                var s=cue.snapshot;
                combatVfx96.SpawnEnemy(Run,s.AttackInstanceId,s.AttackDefinitionId,cue.complete?"complete":"active",
                    Ground(s.Position),new Vector3(s.Direction.x,0,s.Direction.y),ActorSortingOrder(s.Position.y),eventAt:s.At,sourceRadius:cue.radius);
            }
            enemyCues96.Clear();combatVfx96.Render(Run, approvedModalMode == "pause");
        }
        catch (Exception error) { basicCues96.Clear();enemyCues96.Clear();WarnCombatPresentation96(error); }
    }
    private void DisposeCombatPresentation96()
    {
        DetachCombatPresentation96();combatPresentation96Run=null;basicCues96.Clear();enemyCues96.Clear();
        combatVfx96?.Dispose();attackAudio96?.Dispose();combatVfx96=null;attackAudio96=null;
    }
}
