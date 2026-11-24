using System;
using System.Linq;
using System.Collections.Generic;
using Delivery.RecoveryExpedition.Product;
using UnityEngine;

public sealed partial class HuntView
{
    private ChapterDispatchSnapshot DecorateRecoveryProductTitle(ChapterDispatchSnapshot source, bool interruptedChapter)
    {
        var b = RecoveryProductSettlement.Current; var text = b.Text; var snapshot = b.Snapshot;
        var gate = Delivery.ChapterStages.ChapterStageProduct.Current.ReadAccess().access.Single(a => a.id == text.offerId);
        bool ownPending = b.HasPending || b.Session != null;
        bool canEnter = !source.Busy && !CentralInputBlocked && !GrowthHubOpen && UnityEngine.Object.FindAnyObjectByType<DeliveryView>() == null && b.CanPrepareStart(interruptedChapter);
        var offers = source.Offers.Select(o => o.Id == text.offerId ?
            new ChapterDispatchOffer(o.Id, o.Mode, 1, 1, text.title, text.objective, b.Preview(), canEnter, true,
                ownPending ? text.pending : !gate.unlocked ? o.Reason : !canEnter ? text.busy : text.available,
                storyLocked: !gate.unlocked) :
            b.BlocksOtherDispatch ? new ChapterDispatchOffer(o.Id, o.Mode, o.Chapter, o.Tier, o.Title, o.Objective, o.RewardPreview, false, o.Linked, text.pending,o.StoryOrder,o.IsCurrentStory,o.StoryCompleted,o.StoryLocked,o.Rewards) : o).ToArray();
        var inventory = source.Materials.Where(i => i.Id != "REM_REINFORCEMENT_FABRIC").Concat(text.items.Select(i => new ChapterDispatchItem(i.displayId, i.name, i.icon,
            snapshot.balances.Any(v => v.itemId == i.id) ? b.Balance(i.id) : text.items[2].id == i.id ? snapshot.equipment.Count(e => e.definitionId == i.id) : 0, i.detail))).ToArray();
        ChapterDispatchReceipt receipt = source.Receipt;
        if (chapterDispatch?.SelectedOfferId == text.offerId && !ownPending && b.LastReceipt != null)
        {
            var saved = b.LastReceipt;
            var items = saved.materials.Select(a => { var item = text.items.Single(i => i.id == a.itemId); return new ChapterDispatchItem(item.displayId, item.name, item.icon, a.delta, item.detail); })
                .Concat(saved.equipment.Select(a => { var item = text.items.Single(i => i.id == a.definitionId); return new ChapterDispatchItem(item.displayId, item.name, item.icon, 1, item.detail); }));
            receipt = new ChapterDispatchReceipt(saved.id, saved.outcome == DeliveryGrowthV2RunState.Completed ? text.receiptTitle : text.failedReceiptTitle, ChapterReceiptState.Confirmed, items);
        }
        QueueRecoveryRecordPanel();
        return new ChapterDispatchSnapshot(source.Revision + ":B:" + snapshot.revision + ":" + b.Blocked + ":" + (chapterDispatch?.SelectedOfferId ?? ""), offers, inventory, receipt, source.Busy || b.Blocked);
    }
    private bool TryHandleRecoveryProductRequest(ChapterDispatchRequest request)
    {
        var b = RecoveryProductSettlement.Current; var text = b.Text;
        if (request.Action == ChapterDispatchAction.MaterialSource && text.items.Any(i => i.displayId == request.ItemId))
        { ShowChapterOffer(text.offerId); chapterDispatch?.Refresh(); return true; }
        if (request.Action == ChapterDispatchAction.RetryReceipt && (request.ReceiptId == b.Session?.StartInfo.runId || request.ReceiptId == b.InterruptedRunId || b.Snapshot.receipts.Any(r => r.id == request.ReceiptId)))
        { b.Requery(request.ReceiptId); chapterDispatch?.Refresh(); return true; }
        if (request.Action != ChapterDispatchAction.Dispatch || request.OfferId != text.offerId) return false;
        var offer = ReadChapterProduct().Offers.Single(o => o.Id == text.offerId);
        if (!offer.Allowed || !offer.Linked) return true;
        try
        {
            chapterError.style.display = UnityEngine.UIElements.DisplayStyle.None;
            DeliveryView.OpenRecoveryProduct(GetComponent<UnityEngine.UIElements.UIDocument>(), () => { ShowChapterOffer(text.offerId); chapterDispatch?.Refresh(); chapterLaunch.Focus(); });
        }
        catch (Exception error) { Debug.LogException(error); chapterError.text = text.persistenceProblem; chapterError.style.display = UnityEngine.UIElements.DisplayStyle.Flex; }
        return true;
    }
}


