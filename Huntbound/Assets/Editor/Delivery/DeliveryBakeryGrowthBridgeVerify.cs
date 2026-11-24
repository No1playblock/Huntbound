using System;
using System.IO;
using UnityEngine;

// Simplified target HP/geometry fixtures exercise session + ledger transitions, not difficulty.
public static class DeliveryBakeryGrowthBridgeVerify
{
    private const string Profile = "3ea5377c-92ad-4dc6-9a8b-8c7cb8100071";
    private static int checks;
    private static string json;
    private static DeliveryBakeryTutorialContent content;
    private static string fileRoot;
    private static DeliveryGrowthSettings Settings() => DeliveryGrowthSettings.Parse(json);
    private sealed class Store : IDeliveryProgressStore
    {
        public string Raw; public int Reads, Writes;
        public bool Before, After, Readback;
        private bool pendingRead;
        public string Read() { Reads++; if (pendingRead) { pendingRead = false; throw new IOException("readback"); } return Raw; }
        public void CompareExchange(string expected, string next)
        {
            if (Before) { Before = false; throw new IOException("before"); }
            if (Raw != expected) throw new IOException("CAS"); Raw = next; Writes++;
            if (After) { After = false; throw new IOException("after"); }
            if (Readback) { Readback = false; pendingRead = true; }
        }
    }
    private static void Check(bool valid, string name)
    { if (!valid) throw new InvalidOperationException("BAKERY GROWTH FAILED: " + name); checks++; }
    private static void Reject(Action action, string name)
    {
        bool rejected = false;
        try { action(); } catch (InvalidOperationException) { rejected = true; }
        catch (ArgumentException) { rejected = true; } catch (IOException) { rejected = true; }
        Check(rejected, name);
    }
    private static DeliveryGrowthLedger Ledger(Store store) => new(store, Settings(), Profile);
    private static DeliveryBakeryGrowthBridge Bridge(DeliveryGrowthLedger ledger, DeliveryGrowthEntryKind kind = DeliveryGrowthEntryKind.Product)
        => new(ledger, Settings(), kind);
    private static DeliveryBakeryTutorialSession Session() => new(content);
    private static void Bind(DeliveryBakeryGrowthBridge bridge, DeliveryBakeryTutorialSession session)
        => bridge.Bind(session, content, Settings().encounterVersion);
    private static void WinRoom(DeliveryBakeryTutorialSession session)
    {
        foreach (var enemy in session.Run.Enemies)
        {
            enemy.Position = session.Run.PlayerPosition + Vector2.right * .25f;
            enemy.Health = 1; enemy.Guard = 0; enemy.Phase = DeliveryEnemyPhase.Rest;
            enemy.NextEvent = session.Run.Time + 1000;
        }
        session.Command(session.CurrentToken, DeliveryAction.Attack, 1000, session.Run.Time, Vector2.right);
        session.Step(session.CurrentToken, session.Run.Config.clips[0].ImpactTime + .001, Vector2.zero);
        if (!session.Run.NavigationOnly) throw new InvalidOperationException("Fixture failed to win via actual Run attack.");
    }
    private static void Advance(DeliveryBakeryTutorialSession session)
    {
        WinRoom(session); var definition = content.Definition;
        var side = DeliveryRegionDefinition.Direction(session.NextDoor.sideA);
        var target = new Vector2(side.x * definition.arena.x, side.y * definition.arena.y);
        for (int i = 0; i < 400 && !session.AtNextDoor(); i++)
            session.Step(session.CurrentToken, .02, (target - session.Run.PlayerPosition).normalized);
        if (!session.TryEnterDoor(session.CurrentToken, session.NextDoor.id, Guid.NewGuid())) throw new InvalidOperationException("Fixture door failed.");
    }
    private static void WinAll(DeliveryBakeryTutorialSession session) { Advance(session); Advance(session); WinRoom(session); }

    public static int RunAll(string settingsJson, DeliveryBakeryTutorialContent loaded, string isolatedFileRoot = null)
    {
        checks = 0; json = settingsJson; content = loaded; fileRoot = isolatedFileRoot ?? Path.GetTempPath();
        VerifyNormal(); VerifyZeroReward(); VerifyPending(); VerifyRecovery(); VerifyLoadout(); VerifyBinding(); VerifyFile();
        return checks;
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Delivery/Verify Bakery Growth Bridge (isolated)")]
    public static void Run() => Debug.Log("Bakery growth bridge " + RunAll(File.ReadAllText(Path.Combine(Application.dataPath,
        "Resources/Delivery/Growth/InitialContract.json")), DeliveryBakeryTutorialLoader.Load()) + " PASS (rule fixtures, no Play)");
#endif
    private static void VerifyNormal()
    {
        var store = new Store(); var ledger = Ledger(store); var bridge = Bridge(ledger); var session = Session(); Bind(bridge, session);
        Check(ledger.Snapshot.runs.Count == 1 && ledger.Snapshot.materialBalance == 0 && bridge.BoundLoadout.BasicHpBonus == 0, "register without payout");
        Reject(() => bridge.ConfirmCompletion(session.CurrentToken), "no early award");
        Reject(() => bridge.Detach(), "live expedition must terminate before detach");
        var old = session.CurrentToken; Advance(session); bridge.Observe(session.CurrentToken);
        Check(ledger.Snapshot.runs[0].state == DeliveryGrowthRunState.Exploring, "intermediate clear not eligible");
        Reject(() => bridge.Observe(old), "old room token rejected");
        Advance(session); WinRoom(session); bridge.Observe(session.CurrentToken);
        Check(ledger.Snapshot.runs[0].state == DeliveryGrowthRunState.Eligible && ledger.Snapshot.materialBalance == 0 && session.CompletionEligible,
            "boss only saves eligibility");
        Reject(() => bridge.Abandon(session.CurrentToken), "eligible cannot abandon");
        var receipt = bridge.ConfirmCompletion(session.CurrentToken);
        Check(receipt.firstGrant && receipt.materialAfter == 4 && ledger.Snapshot.equipment.Count == 1 && session.Status == DeliveryBakeryTutorialStatus.Completed,
            "saved first reward precedes memory complete");
        string committed = store.Raw;
        Check(bridge.ConfirmCompletion(session.CurrentToken).instanceId == receipt.instanceId && store.Raw == committed, "same completion read only");
        Check(bridge.Receipt(session.RunId).materialAfter == 4, "receipt lookup"); bridge.Detach();
        var repeat = Session(); Bind(bridge, repeat); WinAll(repeat); var again = bridge.ConfirmCompletion(repeat.CurrentToken);
        Check(!again.firstGrant && again.materialDelta == 0 && ledger.Snapshot.equipment.Count == 1, "repeat completion no duplicate reward");
        bridge.Detach();
    }
    private static void VerifyZeroReward()
    {
        var store = new Store(); var ledger = Ledger(store); var bridge = Bridge(ledger); var session = Session(); Bind(bridge, session);
        session.Run.Hurt(int.MaxValue); session.Step(session.CurrentToken, 0, Vector2.zero); bridge.Observe(session.CurrentToken);
        Check(ledger.Snapshot.runs[0].state == DeliveryGrowthRunState.Failed && ledger.Snapshot.materialBalance == 0, "actual failure no reward");
        Reject(() => bridge.ConfirmCompletion(session.CurrentToken), "failure cannot confirm"); bridge.Detach();
        session = Session(); Bind(bridge, session); var abandoned = bridge.Abandon(session.CurrentToken);
        Check(abandoned.outcome == DeliveryGrowthRunState.Abandoned && session.Status == DeliveryBakeryTutorialStatus.Closed, "explicit abandon saved then closed");
        bridge.Detach();
        int reads = store.Reads, writes = store.Writes; string before = store.Raw;
        var verify = Bridge(ledger, DeliveryGrowthEntryKind.Verification); session = Session(); Bind(verify, session); WinAll(session);
        verify.Observe(session.CurrentToken);
        Check(verify.ConfirmCompletion(session.CurrentToken) == null && verify.BoundLoadout.BasicHpBonus == 0, "verification memory only");
        verify.Detach(); Check(verify.PendingCompletions().Count == 0 && verify.RecoverInterruptedRuns() == 0 &&
            store.Reads == reads && store.Writes == writes && store.Raw == before, "verification does not even read Product ledger");
    }
    private static void VerifyPending()
    {
        foreach (int mode in new[] { 0, 1, 2 })
        {
            var store = new Store(); var ledger = Ledger(store); var bridge = Bridge(ledger); var session = Session();
            store.Before = mode == 0; store.After = mode == 1; store.Readback = mode == 2;
            Reject(() => Bind(bridge, session), "registration outcome error " + mode);
            Check(bridge.Pending == DeliveryBakeryGrowthPending.Register, "same registration remains pinned");
            Reject(() => bridge.CaptureNextLoadout(), "pending prevents new loadout"); bridge.RetryPending();
            Check(ledger.Snapshot.runs.Count == 1, "registration retry same run");
            WinAll(session);
            store.Before = mode == 0; store.After = mode == 1; store.Readback = mode == 2;
            Reject(() => bridge.Observe(session.CurrentToken), "eligibility outcome error " + mode);
            Check(bridge.Pending == DeliveryBakeryGrowthPending.Eligibility && session.CompletionEligible, "no premature memory complete");
            bridge.RetryPending();
            Check(ledger.Snapshot.materialBalance == 0, "eligibility retry does not pay");
            store.Before = mode == 0; store.After = mode == 1; store.Readback = mode == 2;
            Reject(() => bridge.ConfirmCompletion(session.CurrentToken), "completion outcome error " + mode);
            Check(bridge.Pending == DeliveryBakeryGrowthPending.Complete && session.Status == DeliveryBakeryTutorialStatus.Exploring, "memory not complete before confirmed storage");
            Reject(() => bridge.Abandon(session.CurrentToken), "cannot change outcome while unknown");
            var receipt = bridge.RetryPending();
            Check(receipt.firstGrant && ledger.Snapshot.materialBalance == 4 && ledger.Snapshot.equipment.Count == 1 &&
                session.Status == DeliveryBakeryTutorialStatus.Completed, "same completion retry once");
            bridge.Detach();
        }
        var failStore = new Store(); var failLedger = Ledger(failStore); var failBridge = Bridge(failLedger); var failed = Session(); Bind(failBridge, failed);
        failed.Run.Hurt(int.MaxValue); failed.Step(failed.CurrentToken, 0, Vector2.zero); failStore.After = true;
        Reject(() => failBridge.Observe(failed.CurrentToken), "failed response unknown");
        Check(failBridge.RetryPending().outcome == DeliveryGrowthRunState.Failed && failLedger.Snapshot.materialBalance == 0, "failed retry stays zero");
        failBridge.Detach(); failed = Session(); Bind(failBridge, failed); failStore.After = true;
        Reject(() => failBridge.Abandon(failed.CurrentToken), "abandon response unknown");
        Check(failed.Status == DeliveryBakeryTutorialStatus.Exploring, "not closed before abandon response confirmed");
        Check(failBridge.RetryPending().outcome == DeliveryGrowthRunState.Abandoned && failed.Status == DeliveryBakeryTutorialStatus.Closed, "abandon retry finishes memory close");
    }
    private static void VerifyRecovery()
    {
        var store = new Store(); var ledger = Ledger(store); var bridge = Bridge(ledger); var session = Session(); Bind(bridge, session);
        var reboot = Bridge(Ledger(store));
        Reject(() => reboot.ConfirmRecovered(session.RunId), "Exploring cannot recover an award");
        Check(reboot.RecoverInterruptedRuns() == 1 && reboot.RecoverInterruptedRuns() == 0 && ledger.Snapshot.materialBalance == 0, "app exit Exploring becomes abandoned once");
        var resumed = Session(); Bind(reboot, resumed); WinAll(resumed); reboot.Observe(resumed.CurrentToken);
        var secondBoot = Bridge(Ledger(store));
        Check(secondBoot.RecoverInterruptedRuns() == 0 && secondBoot.PendingCompletions().Count == 1 && ledger.Snapshot.materialBalance == 0,
            "Eligible preserved without automatic award");
        Reject(() => Bind(secondBoot, Session()), "pending eligible prevents new Product expedition");
        secondBoot.PendingCompletions()[0].state = DeliveryGrowthRunState.Failed;
        Check(secondBoot.PendingCompletions().Count == 1, "recovery DTO defensive copy");
        var receipt = secondBoot.ConfirmRecovered(resumed.RunId);
        Check(receipt.firstGrant && secondBoot.PendingCompletions().Count == 0 && secondBoot.ConfirmRecovered(resumed.RunId).instanceId == receipt.instanceId,
            "explicit recovered complete then replay");
        Check(secondBoot.Receipt(resumed.RunId).materialAfter == 4 && ledger.Snapshot.materialBalance == 4, "receipt reconstructed without room or HP restore");
    }
    private static void VerifyLoadout()
    {
        var store = new Store(); var ledger = Ledger(store); var bridge = Bridge(ledger); var session = Session(); Bind(bridge, session);
        WinAll(session); var grant = bridge.ConfirmCompletion(session.CurrentToken);
        Check(bridge.CaptureNextLoadout().BasicHpBonus == 0, "unowned/unequipped stage zero loadout");
        ledger.EquipHand(Guid.NewGuid(), grant.instanceId, ledger.Snapshot.revision);
        var settings = Settings(); var state = ledger.Snapshot;
        ledger.MaintainHand(Guid.NewGuid(), grant.instanceId, settings.slotId, settings.recipeId, settings.recipeVersion,
            state.handMaintenanceLevel, state.revision, ledger.MaintenanceRecipeHash);
        var enhanced = bridge.CaptureNextLoadout();
        Check(enhanced.InstanceId == grant.instanceId && enhanced.BasicHpBonus == 3 && enhanced.HandLevel == 1 && enhanced.Revision == ledger.Snapshot.revision,
            "one verified snapshot provides equipped maintenance effect");
        Check(bridge.BoundLoadout.BasicHpBonus == 0, "old session loadout never changes retroactively"); bridge.Detach();
        var next = Session(); Bind(bridge, next);
        Check(bridge.BoundLoadout.BasicHpBonus == 3 && next.Run.Config.attackDamage == 12 && next.Run.Config.guardDamage == 12,
            "next snapshot available but bridge does not mutate combat configs");
        ledger.UnequipHand(Guid.NewGuid(), ledger.Snapshot.revision);
        Check(bridge.BoundLoadout.BasicHpBonus == 3 && enhanced.BasicHpBonus == 3 && bridge.CaptureNextLoadout().BasicHpBonus == 0 &&
            bridge.CaptureNextLoadout().HandLevel == 1, "unequip suppresses effect but preserves saved slot stage");
        var verify = Bridge(ledger, DeliveryGrowthEntryKind.Verification);
        Check(verify.CaptureNextLoadout().HandLevel == 0 && verify.CaptureNextLoadout().BasicHpBonus == 0, "verification ignores product equipment");
    }
    private static void VerifyBinding()
    {
        var store = new Store(); var ledger = Ledger(store); var settings = Settings(); settings.firstMaintenanceHpBonus++;
        Reject(() => new DeliveryBakeryGrowthBridge(ledger, settings, DeliveryGrowthEntryKind.Product), "mismatched recipe settings rejected");
        var bridge = Bridge(ledger); var session = Session();
        Reject(() => bridge.Bind(session, content, Settings().encounterVersion + 1), "encounter version rejected");
        Check(store.Raw == null, "invalid binding does not create storage"); Bind(bridge, session);
        Reject(() => Bind(bridge, Session()), "cannot overwrite active binding");
        session.RestartNewRun(); Reject(() => bridge.Observe(session.CurrentToken), "uncoordinated restart does not rebind award");
        Check(ledger.Snapshot.runs.Count == 1 && ledger.Snapshot.materialBalance == 0, "stale session cannot pay");
        var unknownStore = new Store(); var unknownLedger = Ledger(unknownStore); var unknown = Bridge(unknownLedger); var active = Session();
        Bind(unknown, active); WinAll(active); unknownStore.Before = true;
        Reject(() => unknown.Observe(active.CurrentToken), "eligibility not saved yet");
        active.Close(); Reject(() => unknown.RetryPending(), "changed live eligibility cannot be saved from stale approval");
        Check(unknownLedger.Snapshot.runs[0].state == DeliveryGrowthRunState.Exploring && unknownLedger.Snapshot.materialBalance == 0, "stale eligibility no durable award");
    }
    private static void VerifyFile()
    {
        string path = Path.Combine(fileRoot, "CODE071-" + Guid.NewGuid().ToString("N"), "growth.json");
        var file = new DeliveryProgressStore(path);
        var ledger = new DeliveryGrowthLedger(file, Settings(), Profile); var bridge = Bridge(ledger); var session = Session();
        Bind(bridge, session);
        var rebootLedger = new DeliveryGrowthLedger(new DeliveryProgressStore(path), Settings(), Profile);
        var reboot = Bridge(rebootLedger);
        Check(reboot.RecoverInterruptedRuns() == 1 && rebootLedger.Snapshot.materialBalance == 0, "file reopen exploring abandoned without reward");
        var next = Session(); Bind(reboot, next); WinAll(next); reboot.Observe(next.CurrentToken);
        var recover = Bridge(new DeliveryGrowthLedger(new DeliveryProgressStore(path), Settings(), Profile));
        Check(recover.PendingCompletions().Count == 1 && recover.RecoverInterruptedRuns() == 0, "file reopen eligible preserved");
        var receipt = recover.ConfirmRecovered(next.RunId); string committed = file.Read();
        var final = Bridge(new DeliveryGrowthLedger(new DeliveryProgressStore(path), Settings(), Profile));
        Check(final.ConfirmRecovered(next.RunId).instanceId == receipt.instanceId && file.Read() == committed, "file replay receipt no write");
        Check(final.CaptureNextLoadout().BasicHpBonus == 0, "file reward not autoequipped");
        Console.WriteLine("CODE071 isolated file fixture: " + path);
    }
}
