using System;
using UnityEngine;
using UnityEngine.UIElements;

// Product C presentation. The shared host hooks are integrated separately from this file.
public sealed partial class DeliveryView
{
    public DeliverySealProductSession SealProduct { get; private set; }
    private DeliverySealViewSettings sealProductView;
    private DeliverySealProductSettlementContext sealProductSettlement;
    private SealProductErrorText sealProductText;
    private DeliveryRun sealProductObserved;
    private DeliverySealChallengeToken pendingSealProductToken;
    private string sealProductInputState, sealProductEntryError, sealProductEntryUnavailable;

    private Button sealProductRetry;
    private Label sealProductReceipt;

    [Serializable] private sealed class SealProductErrorText
    { public string entryUnavailable, retry, settlementPending, settled, receiptHeading, returnLabel, noReward, abandoned; }

    public bool SealProductSettlementBlocked => sealProductSettlement?.Blocked == true;
    public DeliveryGrowthV2Receipt SealProductReceipt => sealProductSettlement?.LastReceipt;

    public bool SealProductTerminalFeedbackPending => SealProduct != null && (RenderedDamageNumbers > 0 || RenderedHitFlashes > 0);
    private bool SealProductRetainsTerminalFeedback => SealProduct != null && Run != null && Run.State == DeliveryState.Closed &&
        (SealProduct.State == DeliverySealChallengeState.Preparing || SealProduct.State == DeliverySealChallengeState.Eligible);

    public static DeliveryView OpenSealProduct(UIDocument owner, Action closed = null)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        DeliveryView result = null;
        OpenSealProductHost(owner, closed, ref result);
        // Do not silently open the ordinary first room if the product host has not been integrated.
        return result ?? throw new InvalidOperationException("Product C View host hooks are not integrated.");
    }

    // The optional host is deliberately absent until the shared View integration is approved.
    // This keeps the new source compilable with the unchanged host and fails closed outside that host.
    static partial void OpenSealProductHost(UIDocument owner, Action closed, ref DeliveryView result);

    private void InitializeSealProduct()
    {
        const string resource = "Delivery/SealProduct/Presentation";
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing product C presentation: " + resource);
        var settings = JsonUtility.FromJson<DeliverySealViewSettings>(asset.text);
        var errors = JsonUtility.FromJson<SealProductErrorText>(asset.text);
        if (settings == null || errors == null || string.IsNullOrWhiteSpace(errors.entryUnavailable) ||
            string.IsNullOrWhiteSpace(errors.retry) || string.IsNullOrWhiteSpace(errors.settlementPending) ||
            string.IsNullOrWhiteSpace(errors.settled) || string.IsNullOrWhiteSpace(errors.receiptHeading) ||
            string.IsNullOrWhiteSpace(errors.returnLabel) || string.IsNullOrWhiteSpace(errors.noReward) || string.IsNullOrWhiteSpace(errors.abandoned))
            throw new ArgumentException("Invalid product C presentation: " + resource);
        settings.environmentResource = DeliverySealProductCatalog.EnvironmentResource;
        sealProductView = settings.Snapshot();
        sealProductText = errors;
        sealProductEntryUnavailable = errors.entryUnavailable;

        // Pin this profile's settlement owner. Its Start registers the gated product execution
        // before allowing inputs; a missing save response remains blocked on the same execution.
        sealProductSettlement = DeliverySealProductSettlement.Current;
        SealProduct = sealProductSettlement.Start() ?? throw new InvalidOperationException("Product C entry returned no session.");
        config = SealProduct.Battle.Config;
        LoadSealProductEnvironment();
    }

    private void LoadSealProductEnvironment()
    {
        string resource = DeliverySealProductCatalog.EnvironmentResource;
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing product C environment: " + resource);
        sealEnvironment = JsonUtility.FromJson<DeliverySealEnvironmentSettings>(asset.text);
        if (sealEnvironment == null) throw new ArgumentException("Invalid product C environment: " + resource);
        sealEnvironment.Validate(resource);
        ValidateSealProductRoundEnvironment();
    }

    private void ValidateSealProductRoundEnvironment()
    {
        if (SealProduct?.Battle == null || sealEnvironment == null || SealProduct.Battle.Config.arena != sealEnvironment.layout.arena)
            throw new ArgumentException("Product C battle and environment arena differ.");
        // Presentation validates the approved data; it never moves actors or changes combat bounds.
        sealEnvironment.ValidateStart(SealProduct.Battle.Config);
    }

    private void BuildSealProduct()
    {
        RegisterSealEnvironment();
        root.Q<Button>("deliveryRestart").text = sealProductView.restart;
        root.Q<Button>("deliveryExit").text = sealProductView.exit;
        continueButton.text = sealProductView.confirm;
        sealProductRetry = Button(sealProductText.retry, "sealProductRetry", RetrySealProductSettlement);
        sealProductRetry.AddToClassList("delivery-continue"); safe.Add(sealProductRetry);
        sealProductReceipt = new Label { name = "sealProductReceipt", pickingMode = PickingMode.Ignore };
        hudHeader.Add(sealProductReceipt);
        ObserveSealProductBattle();
    }

    private void ObserveSealProductBattle()
    {
        if (ReferenceEquals(sealProductObserved, Run)) return;
        if (sealProductObserved != null) sealProductObserved.EnemyDamaged -= ObserveSealProductDamage;
        sealProductObserved = Run;
        if (sealProductObserved != null) sealProductObserved.EnemyDamaged += ObserveSealProductDamage;
    }
    private void ObserveSealProductDamage(DeliveryDamageHit hit) { if (!disposed) SyncHitFeedback(); }

    private bool AcceptSealProductInput()
    {
        if (SealProduct == null || sealProductSettlement == null) return false;
        sealProductSettlement.Observe();
        if (sealProductSettlement.Blocked ||
            SealProduct.State != DeliverySealChallengeState.Fighting || Run.State != DeliveryState.Battle) return false;
        if (pendingInputs.Count == 0) pendingSealProductToken = SealProduct.Token;
        return true;
    }

    private void FlushSealProductInput()
    {
        sealProductSettlement.Observe();
        if (sealProductSettlement.Blocked) { ClearWarehouseInput(); pendingSealProductToken = default; return; }
        if (SealProduct.State == DeliverySealChallengeState.Fighting && Run.State == DeliveryState.Battle)
            Run.SetMovement(movement);
        if (SealProduct.State == DeliverySealChallengeState.Fighting && Run.State == DeliveryState.Battle && pendingSealProductToken.Equals(SealProduct.Token))
            foreach (var input in pendingInputs)
                SealProduct.Command(pendingSealProductToken, input.action, input.id, input.direction);
        pendingInputs.Clear(); pendingSealProductToken = default;
        if (!specialPressed) SealProduct.ReleaseSpecial(SealProduct.Token);
        sealProductSettlement.Observe();
    }

    private float SealProductSimulationDelta()
    {
        if (!SealProductRetainsTerminalFeedback) SyncHitFeedback();
        return hitClock.Advance(Time.deltaTime, Time.unscaledDeltaTime, Time.timeScale <= 0 || sealProductSettlement.Blocked);
    }
    private void StepSealProduct(float delta)
    {
        if (sealProductSettlement.Blocked) { ClearWarehouseInput(); pendingSealProductToken = default; return; }
        sealProductSettlement.Observe();
        if (sealProductSettlement.Blocked) return;
        if (SealProduct.State == DeliverySealChallengeState.Preparing && SealProductTerminalFeedbackPending) return;
        SealProduct.Tick(SealProduct.Token, delta, movement);
        SyncSealProductBattle();
        sealProductSettlement.Observe();
        if (sealProductSettlement.Blocked) { ClearWarehouseInput(); pendingSealProductToken = default; }
    }
    private void SyncSealProductBattle()
    {
        if (ReferenceEquals(Run, SealProduct.Battle)) return;
        ValidateSealProductRoundEnvironment();
        Run = SealProduct.Battle; config = Run.Config; patrolSprite = LoadSprite(config.enemySprite); walkSource = null;
        ClearWarehouseInput(); pendingSealProductToken = default; ObserveSealProductBattle();
        sealProductSettlement.Observe();
    }

    private void RenderSealProduct()
    {
        sealProductSettlement.Observe();
        bool blocked = sealProductSettlement.Blocked;
        bool settled = HasCurrentSealProductReceipt();
        string state = SealProduct.Token.RunId + ":" + SealProduct.RoundIndex + ":" + SealProduct.State + ":" + blocked;
        if (sealProductInputState != state)
        { sealProductInputState = state; ClearWarehouseInput(); pendingSealProductToken = default; }
        bool active = !blocked && SealProduct.State == DeliverySealChallengeState.Fighting && Run.State == DeliveryState.Battle;
        int round = Mathf.Clamp(SealProduct.RoundIndex, 0, sealProductView.roundNames.Length - 1);
        objective.text = sealProductView.title + " · " + sealProductView.roundNames[round];
        status.text = string.Format(sealProductView.statusFormat, SealProduct.RoundIndex + 1, SealProduct.TotalRounds, SealProduct.Health, SealProduct.MaxHealth);
        envelope.text = SealProduct.StoredAttack == null ? sealProductView.empty : sealProductView.held;
        message.text = blocked ? sealProductText.settlementPending + (string.IsNullOrWhiteSpace(sealProductSettlement.Error) ? "" : "\n" + sealProductSettlement.Error) :
            settled ? sealProductText.settled : SealProduct.State == DeliverySealChallengeState.Failed || SealProduct.State == DeliverySealChallengeState.Closed ? sealProductText.noReward :
            sealProductView.notice + "\n" + sealProductSettlement.Preview();
        sealProductReceipt.style.display = settled ? DisplayStyle.Flex : DisplayStyle.None;
        sealProductReceipt.text = settled ? sealProductText.receiptHeading + "\n" + sealProductSettlement.ReceiptSummary() : "";
        sealProductReceipt.userData = settled ? sealProductSettlement.LastReceipt : null;
        phaseLabel.style.display = DisplayStyle.Flex;
        controls.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
        special.SetEnabled(active); dodge.SetEnabled(active && Run.CanDodge);
        root.Q<Button>("deliveryAttack").SetEnabled(active);
        root.Q<Button>("deliveryRestart").SetEnabled(!blocked);
        root.Q<Button>("deliveryExit").SetEnabled(!blocked);
        root.Q<Button>("deliveryExit").text = settled ? sealProductText.returnLabel : sealProductView.exit;
        continueButton.style.display = !blocked && SealProduct.State == DeliverySealChallengeState.Eligible && !SealProductTerminalFeedbackPending ? DisplayStyle.Flex : DisplayStyle.None;
        continueButton.text = sealProductView.confirm;
        sealProductRetry.style.display = blocked ? DisplayStyle.Flex : DisplayStyle.None;
        switch (SealProduct.State)
        {
            case DeliverySealChallengeState.Preparing: phaseLabel.text = SealProductTerminalFeedbackPending ? sealProductView.waitingHit : string.Format(sealProductView.preparing, SealProduct.PreparationRemaining); break;
            case DeliverySealChallengeState.Eligible: phaseLabel.text = SealProductTerminalFeedbackPending ? sealProductView.waitingHit : sealProductView.eligible; break;
            case DeliverySealChallengeState.Completed: phaseLabel.text = settled ? sealProductView.completed : sealProductText.settlementPending; break;
            case DeliverySealChallengeState.Failed: phaseLabel.text = sealProductView.failed; break;
            case DeliverySealChallengeState.Closed: phaseLabel.text = sealProductText.abandoned; break;
            default: if (!Run.Absorbing && !Run.Resending && Run.AbsorbCandidate == null && !Run.Envelope) phaseLabel.text = sealProductView.fighting; break;
        }
        if (blocked) phaseLabel.text = sealProductText.settlementPending;
        else if (!string.IsNullOrEmpty(sealProductEntryError)) phaseLabel.text = sealProductEntryError;
    }

    private bool HasCurrentSealProductReceipt()
    {
        var receipt = sealProductSettlement?.LastReceipt;
        return sealProductSettlement != null && !sealProductSettlement.Blocked && SealProduct != null &&
            SealProduct.State == DeliverySealChallengeState.Completed && receipt != null &&
            receipt.profileId == sealProductSettlement.ProfileId && receipt.runId == SealProduct.Token.RunId.ToString("D") &&
            receipt.kind == DeliveryGrowthV2ReceiptKind.Settlement && receipt.outcome == DeliveryGrowthV2RunState.Completed;
    }

    private void ConfirmSealProduct()
    {
        if (sealProductSettlement.Blocked || SealProductTerminalFeedbackPending) return;
        ClearWarehouseInput(); pendingSealProductToken = default;
        try
        {
            bool confirmed = sealProductSettlement.Confirm();
            sealProductEntryError = confirmed || sealProductSettlement.Blocked ? null : sealProductEntryUnavailable;
        }
        catch (Exception) { sealProductEntryError = sealProductEntryUnavailable; }
    }
    private void RestartSealProduct()
    {
        if (sealProductSettlement.Blocked) { Render(); return; }
        ClearWarehouseInput(); pendingSealProductToken = default;
        try
        {
            var replacement = sealProductSettlement.Restart();
            if (replacement == null) throw new InvalidOperationException("Product C restart returned no session.");
            SealProduct = replacement; ClearHitFeedback(); SyncSealProductBattle();
            sealProductInputState = null; sealProductEntryError = null;
        }
        catch (Exception) { sealProductEntryError = sealProductEntryUnavailable; }
        Render();
    }
    private void RetrySealProductSettlement()
    {
        ClearWarehouseInput(); pendingSealProductToken = default;
        try
        {
            bool resolved = sealProductSettlement.Retry();
            if (sealProductSettlement.Session != null && !ReferenceEquals(SealProduct, sealProductSettlement.Session))
            { SealProduct = sealProductSettlement.Session; SyncSealProductBattle(); }
            sealProductEntryError = resolved || sealProductSettlement.Blocked ? null : sealProductEntryUnavailable;
        }
        catch (Exception) { sealProductEntryError = sealProductEntryUnavailable; }
        Render();
    }
    private bool LeaveSealProduct()
    {
        ClearWarehouseInput(); pendingSealProductToken = default;
        if (sealProductSettlement == null) return true;
        if (sealProductSettlement.Blocked) return false;
        try
        {
            bool left = sealProductSettlement.Leave();
            sealProductEntryError = left || sealProductSettlement.Blocked ? null : sealProductEntryUnavailable;
            return left;
        }
        catch (Exception) { sealProductEntryError = sealProductEntryUnavailable; return false; }
    }
    private void DisposeSealProduct()
    {
        if (sealProductObserved != null) sealProductObserved.EnemyDamaged -= ObserveSealProductDamage;
        // The context owns the execution. Normal Close has already passed LeaveSealProduct;
        // unexpected destruction must not erase a pinned unknown-commit execution or its retry evidence.
        sealProductObserved = null;
    }
}
