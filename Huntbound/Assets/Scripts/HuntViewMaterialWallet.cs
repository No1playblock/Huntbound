using System.Linq;

public sealed partial class HuntView
{
    ChapterDispatchSnapshot WithApprovedMaterialWallet(ChapterDispatchSnapshot source)
    {
        var wallet=DeliveryMaterialWalletProduct.Current;var snapshot=wallet.Snapshot;
        ChapterDispatchItem Item(ChapterDispatchItem item)
        {
            if(!wallet.IsMaterial(item.Id))return item;
            var definition=wallet.Definition(item.Id);
            return new ChapterDispatchItem(definition.id,definition.name,definition.icon,item.Quantity,definition.detail,
                item.InstanceId,item.SlotId,definition.offerIds.Length>0);
        }
        ChapterDispatchReceipt Receipt(ChapterDispatchReceipt receipt)=>receipt==null?null:
            new ChapterDispatchReceipt(receipt.Id,receipt.Title,receipt.State,receipt.Items.Select(Item),receipt.ListTitle,receipt.OfferId);
        var materials=snapshot.Rows.Select(row=>
        {
            var definition=wallet.Definition(row.Id);
            return new ChapterDispatchItem(row.Id,definition.name,definition.icon,row.Quantity,definition.detail,sourceLinked:definition.offerIds.Length>0);
        }).Concat(source.Materials.Where(item=>!wallet.IsMaterial(item.Id)));
        var access=Delivery.ChapterStages.ChapterStageProduct.Current.ReadAccess();
        var offers=source.Offers.Select(o=>new ChapterDispatchOffer(o.Id,o.Mode,o.Chapter,o.Tier,o.Title,o.Objective,o.RewardPreview,o.Allowed,o.Linked,o.Reason,
            o.StoryOrder,o.IsCurrentStory,o.StoryCompleted,o.StoryLocked||(access.status=="Ready"&&access.access.Any(g=>g.id==o.Id&&!g.unlocked)),
            o.Rewards==null?null:new ChapterDispatchRewards(o.Rewards.First.Select(Item),o.Rewards.Repeat.Select(Item),o.Rewards.Received,o.Rewards.FirstNote,o.Rewards.RepeatId,o.Rewards.RepeatAllowed,o.Rewards.LegacyCompleted)));
        return new ChapterDispatchSnapshot(source.Revision+":"+snapshot.Fingerprint,offers,materials,Receipt(source.Receipt),source.Busy);
    }
    string ApprovedMaterialOffer(string id)
    {
        var wallet=DeliveryMaterialWalletProduct.Current;
        var product=DeliveryBakeryGrowthProduct.Current;
        if(wallet.CanonicalId(id)==product.Settings.materialId)
        {
            if(string.IsNullOrEmpty(product.Ledger.Snapshot.firstGrantRunId))return product.Settings.activityId;
            var chapter=Delivery.ChapterStages.ChapterStageProduct.Current;
            var gate=chapter.ReadAccess().access.FirstOrDefault(a=>a.id==Delivery.Redelivery.RedeliveryProduct.Current.Text.offerId);
            if(gate!=null&&!gate.unlocked)
            {
                string prerequisite=gate.missing.FirstOrDefault();
                return prerequisite==null||prerequisite==chapter.Text.firstStageId?product.Settings.activityId:prerequisite;
            }
        }
        return wallet.IsMaterial(id)?wallet.Definition(id).offerIds.FirstOrDefault():null;
    }
}
