using System;
using System.IO;
using UnityEngine;

// Product-only owner of the growth profile. Verification entries never call this factory.
public static class DeliveryBakeryGrowthProduct
{
    private static DeliveryBakeryGrowthProductContext current, test;
    public static DeliveryBakeryGrowthProductContext Current
    {
        get
        {
            if (test != null) return test;
            if (Application.isEditor && Application.dataPath.Replace('\\', '/').Contains("/evidence/"))
                throw new InvalidOperationException("Isolated growth tests must install dedicated stores.");
            string profile = DeliveryEntryDefinition.Load().profileId;
            if (current == null || current.ProfileId != profile)
                current = new DeliveryBakeryGrowthProductContext(LoadSettings(), profile, DeliveryGrowthLedger.ForProfile(profile),
                    new DeliveryProgressStore(Path.Combine(Application.persistentDataPath, "DeliveryGrowthUI", "v1", profile + ".json")));
            return current;
        }
    }
    public static DeliveryGrowthSettings LoadSettings()
    {
        var asset = Resources.Load<TextAsset>("Delivery/Growth/InitialContract");
        if (asset == null) throw new ArgumentException("Missing Delivery/Growth/InitialContract.");
        return DeliveryGrowthSettings.Parse(asset.text);
    }
    public static void OverrideForTests(string profile, IDeliveryProgressStore ledgerStore, IDeliveryProgressStore uiStore)
    {
        if (!Application.isEditor || !Application.dataPath.Replace('\\', '/').Contains("/evidence/"))
            throw new InvalidOperationException("Growth tests require an isolated evidence project.");
        test = new DeliveryBakeryGrowthProductContext(LoadSettings(), profile, ledgerStore, uiStore);
    }
}

public sealed class DeliveryBakeryGrowthProductContext
{
    private readonly string settingsJson;
    private readonly IDeliveryProgressStore uiStore;
    private bool recovered, terminalObserved;
    public string ProfileId { get; }
    public DeliveryGrowthSettings Settings => DeliveryGrowthSettings.Parse(settingsJson);
    public DeliveryGrowthLedger Ledger { get; }
    public DeliveryBakeryGrowthBridge Bridge { get; }
    public DeliveryBakeryTutorialSession Session { get; private set; }
    public bool Blocked => Bridge.HasUnconfirmedOperation;

    public DeliveryBakeryGrowthProductContext(DeliveryGrowthSettings settings, string profile, IDeliveryProgressStore ledgerStore, IDeliveryProgressStore contextStore)
    {
        settingsJson = JsonUtility.ToJson(settings);
        ProfileId = profile; uiStore = contextStore ?? throw new ArgumentNullException(nameof(contextStore));
        Ledger = new DeliveryGrowthLedger(ledgerStore, Settings, profile, DeliveryMainRewardPolicy.Load());
        Bridge = new DeliveryBakeryGrowthBridge(Ledger, Settings, DeliveryGrowthEntryKind.Product);
    }
    public void RecoverStartup()
    {
        if (Session != null || recovered) return;
        Bridge.RecoverInterruptedRuns(); recovered = true;
    }
    public DeliveryBakeryTutorialSession Start()
    {
        if (Session != null) throw new InvalidOperationException("Resolve the active delivery first.");
        RecoverStartup();
        if (ReadUIContext()?.pending.Count > 0) throw new InvalidOperationException("인벤토리에서 이전 요청의 결과를 먼저 확인하세요.");
        if (Bridge.PendingCompletions().Count > 0) throw new InvalidOperationException("이전 배달 완료를 먼저 확인하세요.");
        var content = DeliveryBakeryTutorialLoader.Load();
        var loadout = Bridge.CaptureNextLoadout();
        var equipment = DeliveryEquipmentCombatLoadout.Capture(Ledger.Snapshot, Settings, loadout.BasicHpBonus);
        Session = new DeliveryBakeryTutorialSession(content, loadout.BasicHpBonus, equipment,
            DeliveryBakeryTraversalDefinition.Load(DeliveryEnemyExpansionMaps.BakeryTraversalResource));
        terminalObserved = false;
        try
        {
            Bridge.Bind(Session, content, Settings.encounterVersion);
            if (Bridge.BoundLoadout.Revision != loadout.Revision || Bridge.BoundLoadout.BasicHpBonus != loadout.BasicHpBonus)
            {
                Bridge.Abandon(Session.CurrentToken); Bridge.Detach(); Session = null;
                throw new InvalidOperationException("장착 상태가 바뀌었습니다. 다시 출정하세요.");
            }
        }
        catch
        {
            if (Blocked) return Session; // Registration stays pinned; view must freeze and offer Retry.
            Session?.Close(); Session = null; throw;
        }
        return Session;
    }
    public void Observe()
    {
        if (Session == null || Blocked || terminalObserved) return;
        if (Session.CompletionEligible || Session.Status == DeliveryBakeryTutorialStatus.Failed)
        { Bridge.Observe(Session.CurrentToken); terminalObserved = true; }
    }
    public DeliveryGrowthReceipt Complete()
    {
        if (Session == null) throw new InvalidOperationException("No active growth delivery.");
        return Bridge.ConfirmCompletion(Session.CurrentToken);
    }
    public DeliveryGrowthReceipt Retry()
    {
        var pending = Bridge.Pending;
        var receipt = Bridge.RetryPending();
        if (pending == DeliveryBakeryGrowthPending.Eligibility || pending == DeliveryBakeryGrowthPending.Failed) terminalObserved = true;
        return receipt;
    }
    public void Leave()
    {
        if (Session == null) return;
        if (Blocked) throw new InvalidOperationException("같은 저장 요청의 결과를 먼저 확인하세요.");
        Observe();
        if (Session.Status == DeliveryBakeryTutorialStatus.Exploring)
        {
            if (Session.CompletionEligible) throw new InvalidOperationException("배달 완료를 먼저 확인하세요.");
            Bridge.Abandon(Session.CurrentToken);
        }
        Bridge.Detach(); Session = null;
    }
    public DeliveryBakeryTutorialSession Restart()
    { Leave(); return Start(); }
    public DeliveryGrowthUIContext ReadUIContext()
    {
        string raw = uiStore.Read();
        if (raw == null) return null;
        var context = JsonUtility.FromJson<DeliveryGrowthUIContext>(raw);
        var snapshot = Ledger.Snapshot;
        if (context == null || context.profileId != ProfileId || context.contractHash != snapshot.contractHash || context.pending == null || context.pending.Count > 1)
            throw new InvalidOperationException("Invalid or foreign growth UI context.");
        var state = new DeliveryGrowthUIState(Ledger, Settings, context, DeliveryEquipmentProduct.CurrentOrNull);
        if (state.ReadFailed) throw new IOException("Cannot confirm saved growth UI context.");
        return state.CaptureContext();
    }
    public void SaveUIContext(DeliveryGrowthUIContext context)
    {
        if (context == null || context.profileId != ProfileId || context.contractHash != Ledger.Snapshot.contractHash)
            throw new InvalidOperationException("Growth UI context does not match profile/contract.");
        string prior = uiStore.Read(), next = JsonUtility.ToJson(context);
        if (prior != next) uiStore.CompareExchange(prior, next);
    }
}
