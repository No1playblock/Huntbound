using System;
using System.Linq;
using Code100;
using Delivery.ChapterStages;

// Reads actual durable product authorization. Does not write completion, unlocks or rewards.
public static class DeliverySealProductEntry
{
    private static DeliverySealProductSession current;
    private static ChapterStageProductContext owner;
    private sealed class Authorization
    {
        public ChapterStageProductContext Chapter;
        public string Profile, Receipt, Catalog;
    }
    private static Authorization ReadAuthorization()
    {
        var chapter = ChapterStageProduct.Current;
        var growth = DeliveryBakeryGrowthProduct.Current;
        if (chapter.ProfileId != growth.ProfileId || chapter.Session != null || chapter.Blocked ||
            growth.Session != null || growth.Blocked || growth.Bridge.PendingCompletions().Count > 0 ||
            growth.ReadUIContext()?.pending.Count > 0)
            throw new InvalidOperationException("Resolve the current expedition, approval or persistence request before C.");
        var snapshot = chapter.Writer.Snapshot;
        var report = chapter.ReadAccess();
        if (report == null || report.status != "Ready" || report.profileId != chapter.ProfileId ||
            snapshot.domain != RecordDomain.Product || snapshot.profileId != chapter.ProfileId || string.IsNullOrWhiteSpace(snapshot.catalogId) ||
            snapshot.runs.Any(r => r.outcome == RunOutcome.Running || r.outcome == RunOutcome.ReadyForExplicitEnd) ||
            !report.access.Any(g => g.id == "C_T1" && g.unlocked))
            throw new InvalidOperationException("C_T1 requires Ready product access and a resolved chapter source.");
        var contract = chapter.Writer.Contract("MAIN_1_4");
        var hash = ChapterCompletionWriter.Hash(contract);
        var receipt = snapshot.receipts.OrderBy(r => r.committedRevision).FirstOrDefault(r => r.stageId == "MAIN_1_4");
        var stage = report.stages.SingleOrDefault(s => s.id == "MAIN_1_4");
        if (receipt == null || receipt.domain != RecordDomain.Product || receipt.profileId != chapter.ProfileId ||
            receipt.catalogId != snapshot.catalogId || receipt.contractId != contract.contractId || receipt.contractVersion != contract.version ||
            receipt.contractHash != hash || receipt.completionId != contract.completionId || string.IsNullOrWhiteSpace(receipt.id) ||
            receipt.id != receipt.runId || receipt.committedRevision <= receipt.createdRevision || receipt.committedRevision > snapshot.revision ||
            stage == null || !stage.completed || !stage.proof.Any(p => p.sourceId == "new-main" && p.receiptId == receipt.id &&
                p.runId == receipt.runId && p.contractHash == hash && p.contractId == contract.contractId && p.contractVersion == contract.version))
            throw new InvalidOperationException("C_T1 requires the current MAIN_1_4 committed product receipt.");
        return new Authorization { Chapter = chapter, Profile = chapter.ProfileId, Receipt = receipt.id, Catalog = snapshot.catalogId };
    }
    public static DeliverySealProductSession Start()
    {
        var auth = ReadAuthorization();
        if (current != null && current.State != DeliverySealChallengeState.Closed && current.State != DeliverySealChallengeState.Completed && current.State != DeliverySealChallengeState.Failed)
            throw new InvalidOperationException("A C product expedition is already active.");
        var next = new DeliverySealProductSession(CapturedDefinition(auth), auth.Profile, auth.Receipt, auth.Catalog);
        current?.Close(); current = next; owner = auth.Chapter;
        return next;
    }
    public static DeliverySealProductSession Restart(DeliverySealProductSession old)
    {
        var auth = ReadAuthorization();
        if (old == null || !ReferenceEquals(old, current) || !ReferenceEquals(owner, auth.Chapter) ||
            old.ProfileId != auth.Profile || old.PrerequisiteReceiptId != auth.Receipt || old.SourceCatalogId != auth.Catalog)
            throw new InvalidOperationException("C restart source/profile/session has changed.");
        var next = new DeliverySealProductSession(CapturedDefinition(auth), auth.Profile, auth.Receipt, auth.Catalog);
        old.Close(); current = next; owner = auth.Chapter;
        return next;
    }
    private static DeliverySealProductDefinition CapturedDefinition(Authorization auth)
    {
        var growth = DeliveryBakeryGrowthProduct.Current;
        if (growth.ProfileId != auth.Profile || !ReferenceEquals(ChapterStageProduct.Current, auth.Chapter))
            throw new InvalidOperationException("C loadout source/profile has changed.");
        int bonus = growth.Bridge.CaptureNextLoadout().BasicHpBonus;
        var equipment = DeliveryEquipmentCombatLoadout.Capture(growth.Ledger.Snapshot, growth.Settings, bonus);
        var definition = DeliverySealProductCatalog.LoadDefinition();
        foreach (var round in definition.rounds)
        {
            round.combat.attackDamage = checked(round.combat.attackDamage + bonus);
            equipment.Apply(round.combat);
        }
        return definition.Snapshot();
    }
    // Authorization failures reject confirmation without mutating the session or issuing eligibility.
    public static bool TryConfirm(DeliverySealProductSession session, DeliverySealChallengeToken token, out DeliverySealProductEligibility eligibility)
    {
        eligibility = null;
        Authorization auth;
        try { auth = ReadAuthorization(); }
        catch (InvalidOperationException) { return false; }
        catch (ArgumentException) { return false; }
        if (session == null || !ReferenceEquals(session, current) || !ReferenceEquals(owner, auth.Chapter) ||
            session.ProfileId != auth.Profile || session.PrerequisiteReceiptId != auth.Receipt || session.SourceCatalogId != auth.Catalog)
            return false;
        return session.TryConfirm(token, out eligibility);
    }
}
