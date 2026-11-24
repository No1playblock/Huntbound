using System;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

// Host adapter only. Ledger transactions and approval identities remain owned by CODE-068.
public sealed class DeliveryBakeryGrowthOverlay
{
    public DeliveryGrowthScreen Screen { get; }
    private readonly DeliveryBakeryGrowthProductContext product;
    private DeliveryGrowthUIContext pendingContext;
    private readonly Button retry;
    public bool Blocked => pendingContext != null || Screen.State.Locked || Screen.State.ReadFailed;

    public DeliveryBakeryGrowthOverlay(VisualElement host, DeliveryBakeryGrowthProductContext product, Guid? receiptRun, Action closed,
        DeliveryGrowthUIPage initialPage = DeliveryGrowthUIPage.Inventory)
    {
        this.product = product;
        var context = product.ReadUIContext();
        if (context == null)
        {
            var snapshot = product.Ledger.Snapshot;
            context = new DeliveryGrowthUIContext { profileId = snapshot.profileId, contractHash = snapshot.contractHash, page = DeliveryGrowthUIPage.Inventory,
                rewardRunId = "" };
        }
        if (context.pending.Count == 0)
        {
            context.page = receiptRun.HasValue ? DeliveryGrowthUIPage.Settlement : initialPage;
            // Receipt history is not the caller of a new hub visit.
            context.rewardRunId = receiptRun.HasValue ? receiptRun.Value.ToString("D") : "";
            context.materials = false;
        }
        var combat = DeliveryConfig.Load();
        Screen = DeliveryGrowthScreen.Attach(host, product.Ledger, product.Settings, context, SaveContext,
            () => { retry?.RemoveFromHierarchy(); closed?.Invoke(); },
            new DeliveryGrowthCombatPreview { baseHpDamage = combat.attackDamage, guardDamage = combat.guardDamage, resendHpDamage = combat.resends[0].damage, baseMaximumHealth = combat.health },
            DeliveryEquipmentProduct.CurrentOrNull);
        Screen.MaterialBalanceQuery = () => DeliveryMaterialWalletProduct.Current.Balance(product.Settings.materialId);
        Screen.State.MaterialWalletQuery = () => DeliveryMaterialWalletProduct.Current.Snapshot;
        Screen.State.MaterialWalletProvider = () => DeliveryMaterialWalletProduct.Current;
        Screen.State.Refresh();
        retry = new Button(RetryContext) { name = "bakeryGrowthContextRetry", text = "화면 승인 저장 확인 · 같은 요청 재시도" };
        retry.style.position = Position.Absolute; retry.style.left = 24; retry.style.top = 24;
        retry.style.height = 60; retry.style.fontSize = 20; retry.style.display = DisplayStyle.None;
        host.Add(retry);
    }
    private void SaveContext(DeliveryGrowthUIContext context)
    {
        try { product.SaveUIContext(context); }
        catch (Exception error) when (error is IOException || error is InvalidOperationException)
        {
            pendingContext = JsonUtility.FromJson<DeliveryGrowthUIContext>(JsonUtility.ToJson(context));
            Screen?.Root.SetEnabled(false);
            if (retry != null) retry.style.display = DisplayStyle.Flex;
            throw; // Submission must not proceed before its exact approval context is durable.
        }
    }
    private void RetryContext()
    {
        if (pendingContext == null) return;
        try
        {
            product.SaveUIContext(pendingContext); pendingContext = null;
            Screen.Root.SetEnabled(true); retry.style.display = DisplayStyle.None;
            Screen.State.Recover();
        }
        catch (Exception error) when (error is IOException || error is InvalidOperationException)
        { Screen.Root.SetEnabled(false); retry.style.display = DisplayStyle.Flex; }
    }
    public bool TryClose() => pendingContext == null && Screen.TryClose();
}
