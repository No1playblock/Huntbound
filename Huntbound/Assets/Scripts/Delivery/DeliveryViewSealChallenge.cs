using System;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public sealed class DeliverySealViewSettings
{
    public string title, notice, restart, exit, confirm, preparing, waitingHit, fighting, eligible, completed, failed, statusFormat, held, empty;
    public string[] roundNames;
    public string environmentResource;
    internal DeliverySealViewSettings Snapshot()
    {
        var copy = JsonUtility.FromJson<DeliverySealViewSettings>(JsonUtility.ToJson(this));
        if (string.IsNullOrWhiteSpace(copy.environmentResource) || copy.roundNames == null || copy.roundNames.Length != 2 ||
            string.IsNullOrWhiteSpace(copy.title) || string.IsNullOrWhiteSpace(copy.notice) || string.IsNullOrWhiteSpace(copy.restart) ||
            string.IsNullOrWhiteSpace(copy.exit) || string.IsNullOrWhiteSpace(copy.confirm) || string.IsNullOrWhiteSpace(copy.preparing) || string.IsNullOrWhiteSpace(copy.waitingHit) ||
            string.IsNullOrWhiteSpace(copy.fighting) || string.IsNullOrWhiteSpace(copy.eligible) || string.IsNullOrWhiteSpace(copy.completed) ||
            string.IsNullOrWhiteSpace(copy.failed) || string.IsNullOrWhiteSpace(copy.statusFormat) || string.IsNullOrWhiteSpace(copy.held) || string.IsNullOrWhiteSpace(copy.empty) ||
            Array.Exists(copy.roundNames, string.IsNullOrWhiteSpace)) throw new ArgumentException("Missing C verification view text.");
        return copy;
    }
}

// Development-only entry; lifecycle hooks are inert for all existing activities.
public sealed partial class DeliveryView
{
    public DeliverySealChallenge SealChallenge { get; private set; }
    private DeliverySealViewSettings sealView;
    private DeliveryRun sealObserved;
    private DeliverySealChallengeToken pendingSealToken;
    private string sealInputState;
    public bool SealTerminalFeedbackPending => SealChallenge != null && (RenderedDamageNumbers > 0 || RenderedHitFlashes > 0);
    private bool SealRetainsTerminalFeedback => SealChallenge != null && Run != null && Run.State == DeliveryState.Closed &&
        (SealChallenge.State == DeliverySealChallengeState.Preparing || SealChallenge.State == DeliverySealChallengeState.Eligible);

#if UNITY_EDITOR
    public static DeliveryView OpenSealChallengeVerification(UIDocument owner, DeliverySealChallengeDefinition definition,
        DeliverySealViewSettings settings, Action closed = null)
    {
        if (!Application.dataPath.Replace('\\', '/').EndsWith("/evidence/CODE-093/Huntbound/Assets", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("C game-view verification requires CODE-093's isolated project.");
        if (definition == null || settings == null) throw new ArgumentNullException();
        return OpenMode(owner, closed, null, DeliveryProgressEntryKind.Verification, false, seal: definition, sealSettings: settings);
    }
#endif
    private void InitializeSealChallenge(DeliverySealChallengeDefinition definition, DeliverySealViewSettings settings)
    {
        sealView = (settings ?? throw new ArgumentNullException(nameof(settings))).Snapshot();
        SealChallenge = new DeliverySealChallenge(ConfigureSealEnvironmentDefinition(definition, sealView.environmentResource));
        config = SealChallenge.Battle.Config;
    }
    private void BuildSealChallenge()
    {
        RegisterSealEnvironment();
        root.Q<Button>("deliveryRestart").text = sealView.restart;
        root.Q<Button>("deliveryExit").text = sealView.exit;
        continueButton.text = sealView.confirm;
        ObserveSealBattle();
    }
    private void ObserveSealBattle()
    {
        if (ReferenceEquals(sealObserved, Run)) return;
        if (sealObserved != null) sealObserved.EnemyDamaged -= ObserveSealDamage;
        sealObserved = Run;
        sealObserved.EnemyDamaged += ObserveSealDamage;
    }
    // Existing feedback consumes the actual event before the C coordinator closes its winning Run.
    private void ObserveSealDamage(DeliveryDamageHit hit) { if (!disposed) SyncHitFeedback(); }
    private bool AcceptSealInput()
    {
        if (SealChallenge.State != DeliverySealChallengeState.Fighting || Run.State != DeliveryState.Battle) return false;
        if (pendingInputs.Count == 0) pendingSealToken = SealChallenge.Token;
        return true;
    }
    private void FlushSealInput()
    {
        if (SealChallenge.State == DeliverySealChallengeState.Fighting && Run.State == DeliveryState.Battle) Run.SetMovement(movement);
        if (SealChallenge.State == DeliverySealChallengeState.Fighting && Run.State == DeliveryState.Battle && pendingSealToken.Equals(SealChallenge.Token))
            foreach (var input in pendingInputs) SealChallenge.Command(pendingSealToken, input.action, input.id, input.direction);
        pendingInputs.Clear(); pendingSealToken = default;
        if (!specialPressed) SealChallenge.ReleaseSpecial(SealChallenge.Token);
    }
    private float SealSimulationDelta()
    {
        if (!SealRetainsTerminalFeedback) SyncHitFeedback();
        return hitClock.Advance(Time.deltaTime, Time.unscaledDeltaTime, Time.timeScale <= 0);
    }
    private void StepSealChallenge(float delta)
    {
        if (SealChallenge.State == DeliverySealChallengeState.Preparing && SealTerminalFeedbackPending) return;
        SealChallenge.Tick(SealChallenge.Token, delta, movement);
        SyncSealBattle();
    }
    private void SyncSealBattle()
    {
        if (ReferenceEquals(Run, SealChallenge.Battle)) return;
        Run = SealChallenge.Battle; config = Run.Config; patrolSprite = LoadSprite(config.enemySprite); walkSource = null;
        ClearWarehouseInput(); pendingSealToken = default; ObserveSealBattle();
    }
    private void RenderSealChallenge()
    {
        string state = SealChallenge.RunId + ":" + SealChallenge.RoundIndex + ":" + SealChallenge.State;
        if (sealInputState != state)
        { sealInputState = state; ClearWarehouseInput(); pendingSealToken = default; }
        bool active = SealChallenge.State == DeliverySealChallengeState.Fighting && Run.State == DeliveryState.Battle;
        objective.text = sealView.title + " · " + sealView.roundNames[SealChallenge.RoundIndex];
        status.text = string.Format(sealView.statusFormat, SealChallenge.RoundIndex + 1, SealChallenge.TotalRounds, SealChallenge.Health, SealChallenge.MaxHealth);
        envelope.text = SealChallenge.StoredAttack == null ? sealView.empty : sealView.held;
        message.text = sealView.notice;
        phaseLabel.style.display = DisplayStyle.Flex;
        controls.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
        special.SetEnabled(active); dodge.SetEnabled(active && Run.CanDodge);
        continueButton.style.display = SealChallenge.State == DeliverySealChallengeState.Eligible && !SealTerminalFeedbackPending ? DisplayStyle.Flex : DisplayStyle.None;
        continueButton.text = sealView.confirm;
        switch (SealChallenge.State)
        {
            case DeliverySealChallengeState.Preparing: phaseLabel.text = SealTerminalFeedbackPending ? sealView.waitingHit : string.Format(sealView.preparing, SealChallenge.PreparationRemaining); break;
            case DeliverySealChallengeState.Eligible: phaseLabel.text = SealTerminalFeedbackPending ? sealView.waitingHit : sealView.eligible; break;
            case DeliverySealChallengeState.Completed: phaseLabel.text = sealView.completed; break;
            case DeliverySealChallengeState.Failed: phaseLabel.text = sealView.failed; break;
            default: if (!Run.Absorbing && !Run.Resending && Run.AbsorbCandidate == null && !Run.Envelope) phaseLabel.text = sealView.fighting; break;
        }
    }
    private void ConfirmSealChallenge()
    { if (!SealTerminalFeedbackPending) SealChallenge.TryConfirm(SealChallenge.Token, out _); }
    private void RestartSealChallenge()
    {
        ClearWarehouseInput(); pendingSealToken = default; ClearHitFeedback();
        SealChallenge.Restart(); SyncSealBattle(); sealInputState = null; Render();
    }
    private void DisposeSealChallenge()
    {
        if (sealObserved != null) sealObserved.EnemyDamaged -= ObserveSealDamage;
        sealObserved = null; SealChallenge?.Close();
    }
}
