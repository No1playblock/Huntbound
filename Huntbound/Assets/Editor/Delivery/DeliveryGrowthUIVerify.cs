using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

// All profile writes, scenes and captures are confined to the isolated CODE-068 project.
[InitializeOnLoad]
public static class DeliveryGrowthUIVerify
{
    private const string Key = "CODE068.GrowthUI";
    private static int frame, checks;
    private static string output;
    private static DeliveryGrowthSettings settings;
    private static DeliveryGrowthLedger ledger;
    private static FaultStore store;
    private static DeliveryGrowthScreen screen;
    private static UIDocument document;
    private static PanelSettings panel;
    private static Camera camera;
    private static RenderTexture target;
    private static string approval;
    private static int lastRuntimeFrame = -1;
    private static double began;

    private sealed class FaultStore : IDeliveryProgressStore
    {
        public IDeliveryProgressStore Source;
        public bool After, Before, BadRead;
        public int Writes;
        public string Read() => BadRead ? throw new IOException("CODE068 injected read error") : Source.Read();
        public void CompareExchange(string expected, string replacement)
        {
            if (Before) { Before = false; throw new IOException("CODE068 injected pre-write error"); }
            Source.CompareExchange(expected, replacement); Writes++;
            if (After) { After = false; throw new IOException("CODE068 injected post-commit response error"); }
        }
    }

    static DeliveryGrowthUIVerify()
    {
        if (SessionState.GetBool(Key, false)) EditorApplication.update += Step;
    }
    public static void Run()
    {
        if (!Application.dataPath.Replace('\\', '/').Contains("/evidence/CODE-068/Huntbound/Assets"))
            throw new InvalidOperationException("Run CODE-068 ONLY in its isolated verification project.");
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Delivery/GrowthUI/Art" }))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            importer.textureType = TextureImporterType.Default; importer.textureShape = TextureImporterShape.Texture2D;
            importer.mipmapEnabled = false; importer.sRGBTexture = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed; importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear; importer.alphaIsTransparency = true; importer.isReadable = false; importer.SaveAndReimport();
        }
        AssetDatabase.ImportAsset("Assets/Resources/Delivery/GrowthUI/GrowthStyles.uss", ImportAssetOptions.ForceUpdate);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Code068.unity");
        var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        var gameView = EditorWindow.GetWindow(gameViewType); gameView.Show(); gameView.Focus();
        SessionState.SetBool(Key, true); EditorApplication.EnterPlaymode();
    }
    private static void Check(bool result, string message)
    {
        if (!result) throw new InvalidOperationException("CODE068 FAILED: " + message);
        checks++; Debug.Log("CODE068 PASS " + message);
    }
    private static DeliveryGrowthToken Fixture(bool grant = true, bool equip = false)
    {
        screen?.Dispose();
        string profile = Guid.NewGuid().ToString("D");
        store = new FaultStore { Source = new DeliveryProgressStore(Path.Combine(output, "profiles", profile + ".json")) };
        ledger = new DeliveryGrowthLedger(store, settings, profile);
        var token = ledger.BeginRun(Guid.NewGuid(), settings.activityId); ledger.MarkEligible(token);
        if (grant)
        {
            var receipt = ledger.ConfirmDelivery(token);
            if (equip) ledger.EquipHand(Guid.NewGuid(), receipt.instanceId, ledger.Snapshot.revision);
        }
        return token;
    }
    private static void Attach(DeliveryGrowthUIContext context)
    {
        screen?.Dispose();
        screen = DeliveryGrowthScreen.Attach(document, ledger, settings, context,
            value => File.WriteAllText(Path.Combine(output, "last-ui-context.json"), JsonUtility.ToJson(value, true)),
            combat: new DeliveryGrowthCombatPreview { baseHpDamage = 12, guardDamage = 12, resendHpDamage = 24 });
    }
    private static DeliveryGrowthUIContext Context(DeliveryGrowthToken token, DeliveryGrowthUIPage page)
        => new() { profileId = token.ProfileId, contractHash = token.ContractHash, rewardRunId = token.RunId, page = page };
    private static void Click(string name)
    {
        var button = screen.Root.Q<Button>(name);
        Check(button != null && button.enabledInHierarchy, "enabled action " + name);
        ((Action)typeof(Clickable).GetField("clicked", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(button.clickable))();
    }
    private static void Resize(int width, int height)
    {
        if (target != null) { target.Release(); UnityEngine.Object.Destroy(target); }
        target = new RenderTexture(width, height, 24); target.Create(); panel.targetTexture = target;
        if (camera != null) camera.targetTexture = target;
    }
    private static void Capture(string name)
    {
        Debug.Log("CODE068 classes=" + string.Join(",", screen.Root.GetClasses()) + " styles=" + screen.Root.styleSheets.count);
        File.WriteAllText(Path.Combine(output, "stylesheet-diagnostic.json"), JsonUtility.ToJson(Resources.Load<StyleSheet>("Delivery/GrowthUI/GrowthStyles"), true));
        SaveFrame(name);
        var bounds = screen.Root.Q("growthPanel").worldBound;
        Check(bounds.width > 0 && bounds.xMin >= 0 && bounds.yMin >= 0 && bounds.xMax <= screen.Root.worldBound.width + 1 &&
            bounds.yMax <= screen.Root.worldBound.height + 1, "panel bounds " + name);
        foreach (var button in screen.Root.Q("growthActions").Query<Button>().ToList())
            Check(button.worldBound.height >= 63 && bounds.Contains(button.worldBound.center), "footer touch bounds " + button.name +
                " button=" + button.worldBound + " panel=" + bounds + " root=" + screen.Root.worldBound + " min=" + button.resolvedStyle.minHeight);
    }
    private static void SaveFrame(string name)
    {
        var previous = RenderTexture.active; RenderTexture.active = target;
        var texture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); texture.Apply(); RenderTexture.active = previous;
        File.WriteAllBytes(Path.Combine(output, name + ".png"), texture.EncodeToPNG()); UnityEngine.Object.Destroy(texture);
    }
    private static void Step()
    {
        if (!EditorApplication.isPlaying) return;
        EditorApplication.QueuePlayerLoopUpdate();
        if (began == 0) began = EditorApplication.timeSinceStartup;
        if (EditorApplication.timeSinceStartup - began > 120) { Debug.LogError("CODE068 runtime verification timeout"); Finish(1); return; }
        if (Time.frameCount == lastRuntimeFrame) return;
        lastRuntimeFrame = Time.frameCount;
        try
        {
            switch (++frame)
            {
                case 15:
                    output = Environment.GetEnvironmentVariable("CODE068_EVIDENCE") ?? throw new InvalidOperationException("Missing isolated evidence path.");
                    string task = Directory.GetParent(Application.dataPath).Parent.FullName;
                    if (!Path.GetFullPath(output).StartsWith(Path.GetFullPath(task) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Evidence must remain inside this isolated task.");
                    Directory.CreateDirectory(output); Application.runInBackground = true;
                    settings = DeliveryGrowthSettings.Parse(File.ReadAllText(Path.Combine(Application.dataPath, "Resources/Delivery/Growth/InitialContract.json")));
                    panel = ScriptableObject.CreateInstance<PanelSettings>(); panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                    panel.referenceResolution = new Vector2Int(1280, 720); panel.match = .5f;
                    panel.screenMatchMode = PanelScreenMatchMode.Expand;
                    panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Delivery/GrowthUI/GrowthTheme");
                    camera = new GameObject("CODE068 capture camera").AddComponent<Camera>();
                    camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
                    Resize(1280, 720);
                    document = new GameObject("CODE068 isolated Growth UI").AddComponent<UIDocument>(); document.panelSettings = panel;
                    document.rootVisualElement.AddToClassList("growth-host");
                    var eligible = Fixture(false); Attach(Context(eligible, DeliveryGrowthUIPage.Settlement));
                    Check(ledger.Snapshot.materialBalance == 0 && ledger.Snapshot.equipment.Count == 0, "eligible no payout"); break;
                case 30: Capture("eligible-16x9"); Click("growthPrimary"); break;
                case 45:
                    Capture("settlement-16x9"); Check(screen.State.Reward.materialDelta == 4 && ledger.Snapshot.equippedHandInstanceId == "", "actual first receipt4 and no autoequip");
                    Click("growthPrimary"); break;
                case 60:
                    Capture("inventory-unowned-slot-16x9"); int writes = store.Writes;
                    Click("growthPrimary"); Check(!screen.State.CanMaintain && store.Writes == writes, "unequipped preview no writes"); break;
                case 75: Capture("maintenance-unequipped-16x9"); Click("growthBack"); Click("growthEquip"); break;
                case 90:
                    Capture("inventory-equipped-16x9"); Check(ledger.Snapshot.equippedHandInstanceId != "" && ledger.Snapshot.materialBalance == 4, "real explicit equip preserves parts");
                    Click("growthPrimary"); break;
                case 105: Capture("maintenance-ready-16x9"); Click("growthPrimary"); break;
                case 120:
                    Capture("maintenance-confirm-16x9"); store.After = true; Click("growthPrimary");
                    Check(screen.State.Locked && !screen.TryClose() && ledger.Snapshot.materialBalance == 1, "postcommit error blocks close, actual debit once");
                    approval = screen.State.Context.pending[0].requestId;
                    var pending = screen.State.CaptureContext(); Attach(pending);
                    Check(screen.State.Locked && screen.State.Context.pending[0].requestId == approval, "restore exact unknown approval"); break;
                case 135:
                    Capture("maintenance-unknown-16x9");
                    Check(screen.Root.Q<Label>("growthCost") == null && screen.Root.Q<Label>("growthSuccess") == null,
                        "unknown approval hides new balance and success until identity reconciled");
                    Click("growthRecover"); break;
                case 150:
                    Capture("maintenance-success-16x9"); Check(!screen.State.Locked && ledger.Snapshot.maintenanceTransactions.Count == 1 && ledger.Snapshot.handMaintenanceLevel == 1 &&
                        ledger.Snapshot.materialBalance == 1, "same request recovery gives single actual maintenance");
                    Check(screen.State.Maintenance.requestId == approval, "success uses actual maintenance receipt");
                    Resize(1600, 720); break;
                case 170: Capture("maintenance-success-20x9"); Click("growthBack"); Click("growthMaterialTab"); break;
                case 185:
                    Capture("inventory-materials-20x9");
                    Check(screen.Root.Q<Button>("growthMaterial-" + settings.materialId)?.Q<Label>("materialCellAmount")?.text == "1" &&
                        screen.Root.Q("materialAmountPlate") == null, "current balance appears only on the material slot");
                    Click("growthBack"); break;
                case 200:
                    Capture("settlement-return-20x9"); Check(screen.State.Reward.materialAfter == 4 && screen.State.Snapshot.materialBalance == 1, "historical receipt/current balance separated");
                    int before = store.Writes; screen.State.Complete(); Check(store.Writes == before, "duplicate completion UI no extra payout");
                    var repeat = ledger.BeginRun(Guid.NewGuid(), settings.activityId); ledger.MarkEligible(repeat); ledger.ConfirmDelivery(repeat);
                    Attach(Context(repeat, DeliveryGrowthUIPage.Settlement)); break;
                case 215:
                    Capture("repeat-20x9"); Check(screen.State.Reward.materialDelta == 0 && !screen.State.Reward.firstGrant, "actual repeated receipt zero");
                    var token = Fixture(true, true); Attach(Context(token, DeliveryGrowthUIPage.Maintenance)); Click("growthPrimary");
                    ledger.UnequipHand(Guid.NewGuid(), ledger.Snapshot.revision); Click("growthPrimary");
                    Check(!screen.State.Locked && screen.State.Notice == "conflict" && ledger.Snapshot.materialBalance == 4, "stale confirmation does not consume"); break;
                case 230:
                    Capture("maintenance-conflict-20x9");
                    var fresh = Fixture(true, true); Attach(Context(fresh, DeliveryGrowthUIPage.Maintenance)); Click("growthPrimary");
                    store.Before = true; Click("growthPrimary");
                    Check(screen.State.Locked && ledger.Snapshot.materialBalance == 4 && ledger.Snapshot.handMaintenanceLevel == 0, "prewrite failure stays unknown, no debit");
                    Click("growthRecover"); Check(ledger.Snapshot.materialBalance == 1 && !screen.State.Locked, "same prewrite request retries once"); break;
                case 245:
                    screen.State.Navigate(DeliveryGrowthUIPage.Inventory, true); store.BadRead = true; screen.State.Refresh(); break;
                case 260:
                    Capture("read-error-20x9"); Check(screen.State.ReadFailed && !screen.TryClose() && screen.Root.Q("growthMaterialBag") == null, "read failure not fake zero inventory");
                    store.BadRead = false; Click("growthRecover"); Check(!screen.State.ReadFailed && screen.State.Snapshot.materialBalance == 1, "read recovery no repeat mutation");
                    // A true +0/balance2 is not reachable in this ledger; test its integrity guard.
                    var raw = JsonUtility.FromJson<DeliveryGrowthSnapshot>(store.Source.Read()); raw.materialBalance = 2;
                    bool rejected = false;
                    try { new DeliveryGrowthLedger(new ReadOnlyStore(JsonUtility.ToJson(raw)), settings, raw.profileId); }
                    catch (ArgumentException) { rejected = true; }
                    Check(rejected, "synthetic insufficient balance is corrupt, not a claimed normal transaction");
                    Resize(1280, 720); screen.Dispose();
                    string emptyProfile = Guid.NewGuid().ToString("D");
                    ledger = new DeliveryGrowthLedger(new DeliveryProgressStore(Path.Combine(output, "profiles", emptyProfile + ".json")), settings, emptyProfile);
                    Attach(null); break;
                case 280: Capture("empty-inventory-16x9"); Check(screen.State.Snapshot.equipment.Count == 0 && screen.Root.Q<Button>("growthEquip") == null, "empty inventory no ghost equip"); break;
                case 290:
                    var equipToken = Fixture(true, false); Attach(Context(equipToken, DeliveryGrowthUIPage.Inventory));
                    store.After = true; Click("growthEquip"); approval = screen.State.Context.pending[0].requestId;
                    Check(screen.State.Locked && !screen.State.Navigate(DeliveryGrowthUIPage.Maintenance), "unknown equip blocks navigation");
                    Attach(screen.State.CaptureContext()); Click("growthRecover");
                    Check(!screen.State.Locked && ledger.Snapshot.equipmentChanges.Count == 1 && ledger.EquipmentReceipt(Guid.Parse(approval)) != null,
                        "restored equip approval uses same receipt once"); break;
                case 305:
                    Capture("inventory-equip-recovered-16x9");
                    Check(screen.TryClose(), "resolved close callback allowed");
                    File.WriteAllText(Path.Combine(output, "result.json"), "{\"checks\":" + checks + ",\"pass\":true,\"input\":\"synthetic button callbacks\"}");
                    Debug.Log("CODE068 GROWTH UI " + checks + " PASS"); Finish(0); break;
            }
        }
        catch (Exception error) { Debug.LogException(error); Finish(1); }
    }
    private sealed class ReadOnlyStore : IDeliveryProgressStore
    {
        private readonly string raw;
        public ReadOnlyStore(string raw) { this.raw = raw; }
        public string Read() => raw;
        public void CompareExchange(string expected, string replacement) => throw new InvalidOperationException("Read only fixture.");
    }
    private static void Finish(int exit)
    {
        SessionState.SetBool(Key, false); EditorApplication.update -= Step; EditorApplication.Exit(exit);
    }
}
