using System;
using System.Collections.Generic;
using System.Linq;

public enum ChapterDispatchMode { Main, Recovery, Challenge }
public enum ChapterReceiptState { Pending, Confirmed, Unknown, ReadError }
public enum ChapterDispatchAction { Dispatch, Prerequisite, Compare, MaterialSource, RetryReceipt, Return, MaterialDetail }

public sealed class ChapterDispatchRewards
{
    public IReadOnlyList<ChapterDispatchItem> First { get; }
    public IReadOnlyList<ChapterDispatchItem> Repeat { get; }
    public bool Received { get; }
    public bool LegacyCompleted { get; }
    public string FirstNote { get; }
    public string RepeatId { get; }
    public bool RepeatAllowed { get; }
    public ChapterDispatchRewards(IEnumerable<ChapterDispatchItem> first, IEnumerable<ChapterDispatchItem> repeat,
        bool received, string firstNote, string repeatId="", bool repeatAllowed=false, bool legacyCompleted=false)
    {
        First=Array.AsReadOnly((first??Array.Empty<ChapterDispatchItem>()).ToArray());
        Repeat=Array.AsReadOnly((repeat??Array.Empty<ChapterDispatchItem>()).ToArray());
        Received=received;LegacyCompleted=legacyCompleted;FirstNote=firstNote??"";RepeatId=repeatId??"";RepeatAllowed=repeatAllowed;
    }
}

public sealed class ChapterDispatchOffer
{
    public string Id { get; }
    public ChapterDispatchMode Mode { get; }
    public int? Chapter { get; }
    public int? Tier { get; }
    public string Title { get; }
    public string Objective { get; }
    public string RewardPreview { get; }
    public string Reason { get; }
    public bool Allowed { get; }
    public bool Linked { get; }
    public int? StoryOrder { get; }
    public bool IsCurrentStory { get; }
    public bool StoryCompleted { get; }
    public bool StoryLocked { get; }
    public ChapterDispatchRewards Rewards { get; }
    public ChapterDispatchOffer(string id, ChapterDispatchMode mode, int? chapter, int? tier, string title,
        string objective, string rewardPreview, bool allowed, bool linked, string reason,
        int? storyOrder=null, bool isCurrentStory=false, bool storyCompleted=false, bool storyLocked=false, ChapterDispatchRewards rewards=null)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(title) || !Enum.IsDefined(typeof(ChapterDispatchMode), mode) ||
            chapter is <= 0 || tier is <= 0 || storyOrder is <= 0 || (storyOrder.HasValue && mode!=ChapterDispatchMode.Main) || chapter.HasValue && tier.HasValue && chapter != tier)
            throw new ArgumentException("Invalid chapter dispatch offer.");
        Id=id;Mode=mode;Chapter=chapter;Tier=tier;Title=title;Objective=objective??"";RewardPreview=rewardPreview??"";
        Allowed=allowed;Linked=linked;Reason=reason??"";
        StoryOrder=storyOrder;IsCurrentStory=isCurrentStory;StoryCompleted=storyCompleted;StoryLocked=storyLocked;
        Rewards=rewards;
    }
}
public sealed class ChapterDispatchItem
{
    public string Id { get; }
    public string Name { get; }
    public string IconKey { get; }
    public long? Quantity { get; }
    public string Detail { get; }
    public string InstanceId { get; }
    public string SlotId { get; }
    public bool SourceLinked { get; }
    public ChapterDispatchItem(string id,string name,string iconKey,long? quantity,string detail="",string instanceId="",string slotId="",bool sourceLinked=true)
    {
        if(string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(name)||quantity is <0)throw new ArgumentException("Invalid display item.");
        Id=id;Name=name;IconKey=iconKey??"";Quantity=quantity;Detail=detail??"";InstanceId=instanceId??"";SlotId=slotId??"";SourceLinked=sourceLinked;
    }
}
public sealed class ChapterDispatchReceipt
{
    public string Id { get; }
    public string Title { get; }
    public string ListTitle { get; }
    public string OfferId { get; }
    public ChapterReceiptState State { get; }
    public IReadOnlyList<ChapterDispatchItem> Items { get; }
    public ChapterDispatchReceipt(string id,string title,ChapterReceiptState state,IEnumerable<ChapterDispatchItem> items,string listTitle=null,string offerId=null)
    {
        var copy=(items??Array.Empty<ChapterDispatchItem>()).ToArray();
        if(string.IsNullOrWhiteSpace(id)||!Enum.IsDefined(typeof(ChapterReceiptState),state)||copy.Any(x=>x==null)||
            state==ChapterReceiptState.Confirmed&&copy.Any(x=>!x.Quantity.HasValue))throw new ArgumentException("Confirmed receipt requires actual quantities and an ID.");
        Id=id;Title=title??"";ListTitle=listTitle??Title;OfferId=offerId??"";State=state;Items=Array.AsReadOnly(copy);
    }
}
public sealed class ChapterDispatchSnapshot
{
    public string Revision { get; }
    public bool Busy { get; }
    public IReadOnlyList<ChapterDispatchOffer> Offers { get; }
    public IReadOnlyList<ChapterDispatchItem> Materials { get; }
    public ChapterDispatchReceipt Receipt { get; }
    public IReadOnlyList<ChapterDispatchReceipt> Receipts { get; }
    public ChapterDispatchSnapshot(string revision,IEnumerable<ChapterDispatchOffer> offers,IEnumerable<ChapterDispatchItem> materials,
        ChapterDispatchReceipt receipt=null,bool busy=false,IEnumerable<ChapterDispatchReceipt> receipts=null)
    {
        var copy=(offers??Array.Empty<ChapterDispatchOffer>()).ToArray();var inventory=(materials??Array.Empty<ChapterDispatchItem>()).ToArray();
        if(string.IsNullOrWhiteSpace(revision)||copy.Any(x=>x==null)||inventory.Any(x=>x==null)||copy.Select(x=>x.Id).Distinct().Count()!=copy.Length)
            throw new ArgumentException("Invalid dispatch snapshot.");
        Revision=revision;Offers=Array.AsReadOnly(copy);Materials=Array.AsReadOnly(inventory);Receipt=receipt;Busy=busy;
        Receipts=Array.AsReadOnly((receipts??(receipt==null?Array.Empty<ChapterDispatchReceipt>():new[]{receipt})).Where(r=>r!=null&&r.State==ChapterReceiptState.Confirmed).GroupBy(r=>r.Id).Select(g=>g.First()).ToArray());
    }
}
public readonly struct ChapterDispatchRequest
{
    public readonly ChapterDispatchAction Action;
    public readonly string OfferId,ReceiptId,ItemId,InstanceId,SlotId;
    public ChapterDispatchRequest(ChapterDispatchAction action,string offerId,string receiptId="",ChapterDispatchItem item=null)
    {Action=action;OfferId=offerId??"";ReceiptId=receiptId??"";ItemId=item?.Id??"";InstanceId=item?.InstanceId??"";SlotId=item?.SlotId??"";}
}
public interface IChapterDispatchSource
{
    ChapterDispatchSnapshot Read();
    void Request(ChapterDispatchRequest request);
}
