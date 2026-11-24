using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    public DeliveryBakeryTutorialSession Bakery { get; private set; }
    public DeliveryBakeryGrowthProductContext BakeryGrowth { get; private set; }
    public DeliveryGrowthReceipt BakeryReceipt { get; private set; }
    public DeliveryGrowthScreen BakeryGrowthScreen => bakeryGrowthOverlay?.Screen;
    public Guid? CompletedBakeryRunId { get; private set; }
    // Published only after the product bridge confirms the durable completion receipt.
    public event Action<Guid> BakeryCompleted;
    private DeliveryBakeryTutorialToken pendingBakeryToken;
    private DeliveryBakeryGrowthOverlay bakeryGrowthOverlay;
    private Button bakeryGrowthRetry, bakeryInventory;
    private string bakeryGrowthError;
    private bool bakeryRestartPending, bakeryClosePending;
    private bool BakeryGrowthBlocked => BakeryGrowth.Blocked || bakeryGrowthOverlay != null || bakeryGrowthError != null;

    private void BuildBakeryTutorial()
    {
        root.Q<Button>("deliveryRestart").text = "첫 골목부터 다시 출정";
        bakeryGrowthRetry = Button("같은 저장 요청 결과 확인", "bakeryGrowthRetry", RetryBakeryGrowth);
        bakeryGrowthRetry.AddToClassList("delivery-continue"); safe.Add(bakeryGrowthRetry);
        bakeryInventory = Button("받은 장비 · 인벤토리", "bakeryInventory", () => ShowBakeryReceipt(BakeryReceipt));
        bakeryInventory.AddToClassList("delivery-continue"); safe.Add(bakeryInventory);
        BuildBakeryIntro();
    }
    private bool CurrentBakeryInput => pendingBakeryToken.RunId == Bakery.RunId &&
        pendingBakeryToken.EntryId == Bakery.CurrentToken.EntryId && pendingBakeryToken.RoomId == Bakery.CurrentRoomId;
    private void FlushBakeryInput()
    {
        if (BakeryIntroBlocked) { ClearWarehouseInput(); pendingBakeryToken = default; return; }
        // View may retain the real winning Run for feedback while the session already owns the clear/navigation state.
        if (Bakery.CanUseRoomActions && ReferenceEquals(Run, Bakery.Run) && CurrentBakeryInput)
        {
            Run.SetMovement(movement);
            Run.CommandBatch(pendingInputs);
        }
        pendingInputs.Clear(); pendingBakeryToken = default;
        if (!specialPressed) Run.ReleaseSpecial();
        SyncHitFeedback();
    }
    private void StepBakeryTutorial(double delta)
    {
        if (TickBakeryIntro(delta)) return;
        if (BakeryGrowthBlocked) return;
        if (Bakery.Status != DeliveryBakeryTutorialStatus.Exploring) return;
        if (Run.State == DeliveryState.Won)
        {
            Bakery.Step(Bakery.CurrentToken, 0, Vector2.zero);
            ObserveBakeryGrowth();
            if (BakeryGrowthBlocked) return;
            // CODE-066 owns the feedback module. Use its existing lifetime/count API without replacing its hit source.
            if (RenderedDamageNumbers > 0 || RenderedHitFlashes > 0) return;
            SyncBakeryRun();
            return;
        }
        Run.Tick(delta, movement);
        SyncHitFeedback();
        Bakery.Step(Bakery.CurrentToken, 0, movement);
        SyncBakeryRun();
        ObserveBakeryGrowth();
        if (BakeryGrowthBlocked) return;
        if (Run.NavigationOnly && Bakery.Status == DeliveryBakeryTutorialStatus.Exploring && Bakery.AtNextDoor())
        {
            string doorId = Bakery.TraversalEnabled ? Bakery.DoorAtPlayer()?.id : Bakery.NextDoor?.id;
            if (doorId != null && Bakery.TryEnterDoor(Bakery.CurrentToken, doorId, Guid.NewGuid())) SyncBakeryRun();
        }
    }
    private void SyncBakeryRun()
    {
        if (Bakery == null || ReferenceEquals(Run, Bakery.Run)) return;
        if (Run != null && Run.State == DeliveryState.Won && (RenderedDamageNumbers > 0 || RenderedHitFlashes > 0)) return;
        Run = Bakery.Run;
        config = Run.Config;
        patrolSprite = LoadSprite(config.enemySprite);
        walkSource = null;
        ClearWarehouseInput(); pendingBakeryToken = default;
        if (Bakery.Status == DeliveryBakeryTutorialStatus.Exploring) CompletedBakeryRunId = null;
    }
    private void CompleteBakery()
    {
        if (BakeryGrowthBlocked) return;
        try { PublishBakeryReceipt(BakeryGrowth.Complete()); }
        catch (Exception error) { SetBakeryGrowthError(error); }
    }
    private void ObserveBakeryGrowth()
    {
        try { BakeryGrowth.Observe(); }
        catch (Exception error) { SetBakeryGrowthError(error); }
    }
    private void SetBakeryGrowthError(Exception error) { bakeryGrowthError = error.Message; ClearWarehouseInput(); }
    private void PublishBakeryReceipt(DeliveryGrowthReceipt receipt)
    {
        if (receipt == null || receipt.outcome != DeliveryGrowthRunState.Completed) return;
        BakeryReceipt = receipt; bakeryGrowthError = null; ClearWarehouseInput();
        if (CompletedBakeryRunId != Bakery.RunId) { CompletedBakeryRunId = Bakery.RunId; BakeryCompleted?.Invoke(Bakery.RunId); }
        ShowBakeryReceipt(receipt);
    }
    private void ShowBakeryReceipt(DeliveryGrowthReceipt receipt)
    {
        if (bakeryGrowthOverlay != null || receipt == null) return;
        ClearWarehouseInput(); safe.SetEnabled(false);
        try { bakeryGrowthOverlay = new DeliveryBakeryGrowthOverlay(root, BakeryGrowth, Guid.Parse(receipt.runId), () => { bakeryGrowthOverlay = null; safe.SetEnabled(true); Render(); }); }
        catch { safe.SetEnabled(true); throw; }
    }
    private void RetryBakeryGrowth()
    {
        try
        {
            DeliveryGrowthReceipt receipt = null;
            if (BakeryGrowth.Blocked) receipt = BakeryGrowth.Retry();
            else if (Bakery.Status == DeliveryBakeryTutorialStatus.Completed) receipt = BakeryGrowth.Bridge.Receipt(Bakery.RunId);
            else BakeryGrowth.Observe();
            bakeryGrowthError = null;
            if (bakeryRestartPending) { bakeryRestartPending = false; RestartBakeryProduct(); }
            else if (bakeryClosePending) { bakeryClosePending = false; Close(); }
            else PublishBakeryReceipt(receipt);
        }
        catch (Exception error) { SetBakeryGrowthError(error); }
        Render();
    }
    private void RestartBakeryProduct()
    {
        if (BakeryGrowthBlocked) return;
        bakeryRestartPending = true;
        try
        {
            ClearWarehouseInput(); Bakery = BakeryGrowth.Restart(); bakeryRestartPending = false;
            BakeryReceipt = null; CompletedBakeryRunId = null; SyncBakeryRun();
            ResetBakeryIntro();
        }
        catch (Exception error) { SetBakeryGrowthError(error); }
        Render();
    }
    private bool LeaveBakeryProduct()
    {
        if (bakeryGrowthOverlay != null && !bakeryGrowthOverlay.TryClose()) return false;
        if (BakeryGrowth.Blocked || bakeryGrowthError != null) return false;
        bakeryClosePending = true;
        try { BakeryGrowth.Leave(); bakeryClosePending = false; return true; }
        catch (Exception error) { SetBakeryGrowthError(error); return false; }
    }
    private void RenderBakeryTutorial()
    {
        var room = Bakery.CurrentRoom;
        bool exploring = Bakery.Status == DeliveryBakeryTutorialStatus.Exploring;
        bool fighting = exploring && !Run.NavigationOnly && Run.State == DeliveryState.Battle;
        bool wonPresentation = exploring && Run.State == DeliveryState.Won;
        objective.text = Bakery.Status == DeliveryBakeryTutorialStatus.Failed ? "출정 실패 · 첫 골목부터 다시 시작하세요" :
            Bakery.Status == DeliveryBakeryTutorialStatus.Completed ? "첫 배달 완료" : room.title;
        message.text = Bakery.Status == DeliveryBakeryTutorialStatus.Completed ? "배달 완료 저장 · 정산에서 받은 장비와 재료를 확인하세요" :
            Run.NavigationOnly || wonPresentation ? room.clearedObjective : room.objective;
        if (wonPresentation) message.text = "제압 완료 · 타격 표시 후 다음 행동을 안내합니다";
        if (Bakery.Status == DeliveryBakeryTutorialStatus.Failed) message.text = "다시 출정하면 첫 골목에서 HP와 보관함을 초기화합니다";
        if (BakeryGrowth.Blocked || bakeryGrowthError != null) message.text = "저장 결과를 확인하지 못했습니다 · 같은 요청으로 재시도하세요\n" + bakeryGrowthError;
        if (Run.NavigationOnly || Bakery.Status == DeliveryBakeryTutorialStatus.Completed) status.text = $"HP {Run.Health}/{Bakery.MaxHealth}";
        controls.style.display = exploring && !wonPresentation && !BakeryGrowthBlocked ? DisplayStyle.Flex : DisplayStyle.None;
        bakeryGrowthRetry.style.display = BakeryGrowth.Blocked || bakeryGrowthError != null ? DisplayStyle.Flex : DisplayStyle.None;
        bakeryInventory.style.display = Bakery.Status == DeliveryBakeryTutorialStatus.Completed && BakeryReceipt != null ? DisplayStyle.Flex : DisplayStyle.None;
        root.Q<Button>("deliveryRestart").SetEnabled(!BakeryGrowthBlocked && !Bakery.CompletionEligible);
        root.Q<Button>("deliveryExit").SetEnabled(!BakeryGrowthBlocked && !Bakery.CompletionEligible);
        bool roomActions = Bakery.CanUseRoomActions && ReferenceEquals(Run, Bakery.Run) && !BakeryGrowthBlocked;
        root.Q<Button>("deliveryAttack").SetEnabled(roomActions);
        special.SetEnabled(fighting); dodge.SetEnabled(roomActions && Run.CanDodge);
        if (!fighting) { phaseLabel.style.display = DisplayStyle.None; candidateCue.style.display = DisplayStyle.None; }
        continueButton.text = "미루 구조 · 배달 확인";
        continueButton.style.display = Bakery.CompletionEligible && Run.NavigationOnly && !BakeryGrowthBlocked ? DisplayStyle.Flex : DisplayStyle.None;
    }

}
