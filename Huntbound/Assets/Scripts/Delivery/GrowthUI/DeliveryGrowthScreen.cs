using System;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public sealed class DeliveryGrowthCombatPreview
{
    public int baseHpDamage, guardDamage, resendHpDamage, baseMaximumHealth;
}

// An attachable full-screen view. The caller supplies an already approved ledger/catalog,
// disables its own gameplay input, and persists context before allowing unknown operations.
public sealed partial class DeliveryGrowthScreen : IDisposable
{
    [Serializable] private sealed class TextEntry { public string key, value; }
    [Serializable] private sealed class TextCatalog { public TextEntry[] entries; }
    private readonly TextCatalog text;
    private readonly DeliveryGrowthCombatPreview combat;
    private readonly Action<DeliveryGrowthUIContext> changed;
    private readonly Action closed;
    private readonly VisualElement panel, tabs, actions;
    private readonly ScrollView body;
    private readonly Label title, status;
    private bool disposed, rendering;
    private string presentedPage;
    public VisualElement Root { get; }
    public DeliveryGrowthUIState State { get; }
    public event Action Closing;

    public static DeliveryGrowthScreen Attach(UIDocument document, DeliveryGrowthLedger ledger, DeliveryGrowthSettings settings,
        DeliveryGrowthUIContext context = null, Action<DeliveryGrowthUIContext> contextChanged = null, Action closed = null,
        DeliveryGrowthCombatPreview combat = null, DeliveryEquipmentContext equipment = null)
        => Attach(document != null ? document.rootVisualElement : throw new ArgumentNullException(nameof(document)), ledger, settings,
            context, contextChanged, closed, combat, equipment);

    public static DeliveryGrowthScreen Attach(VisualElement host, DeliveryGrowthLedger ledger, DeliveryGrowthSettings settings,
        DeliveryGrowthUIContext context = null, Action<DeliveryGrowthUIContext> contextChanged = null, Action closed = null,
        DeliveryGrowthCombatPreview combat = null, DeliveryEquipmentContext equipment = null)
        => new(host, ledger, settings, context, contextChanged, closed, combat, equipment);

    private DeliveryGrowthScreen(VisualElement host, DeliveryGrowthLedger ledger, DeliveryGrowthSettings settings,
        DeliveryGrowthUIContext context, Action<DeliveryGrowthUIContext> contextChanged, Action closed, DeliveryGrowthCombatPreview combat,
        DeliveryEquipmentContext equipment)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var tree = Resources.Load<VisualTreeAsset>("Delivery/GrowthUI/GrowthScreen") ?? throw new ArgumentException("Missing GrowthScreen UXML.");
        text = JsonUtility.FromJson<TextCatalog>((Resources.Load<TextAsset>("Delivery/GrowthUI/GrowthText") ?? throw new ArgumentException("Missing GrowthText.")).text);
        State = new DeliveryGrowthUIState(ledger, settings, context, equipment);
        this.changed = contextChanged; this.closed = closed;
        this.combat = combat == null ? null : JsonUtility.FromJson<DeliveryGrowthCombatPreview>(JsonUtility.ToJson(combat));
        var clone = tree.CloneTree(); Root = clone.Q("growthOverlay"); Root.RemoveFromHierarchy();
        // The UXML stylesheet belongs to TemplateContainer; retain it when detaching the overlay.
        Root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/GrowthUI/GrowthStyles") ?? throw new ArgumentException("Missing GrowthStyles USS."));
        Root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/GrowthUI/GrowthV3") ?? throw new ArgumentException("Missing v3 growth style."));
        Root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/GrowthUI/CompactInventory") ?? throw new ArgumentException("Missing compact inventory style."));
        Root.styleSheets.Add(Resources.Load<StyleSheet>("Delivery/GrowthUI/Upgrade02Common12") ?? throw new ArgumentException("Missing workbench and confirm style."));
        Root.AddToClassList("growth-v3"); DeliveryUiKit.Style(Root);
        DeliveryUiKit.Apply(Root,"menu-background-neutral");
        host.Add(Root);
        panel = Root.Q("growthPanel"); body = Root.Q<ScrollView>("growthBody"); tabs = Root.Q("growthTabs"); actions = Root.Q("growthActions");
        title = Root.Q<Label>("growthTitle"); status = Root.Q<Label>("growthStatus");
        State.Changed = Render; State.ContextChanged = value => changed?.Invoke(value);
        Root.RegisterCallback<KeyDownEvent>(Key);
        Root.RegisterCallback<GeometryChangedEvent>(GrowthGeometry);
        body.verticalScroller.valueChanged += value =>
        {
            if (!rendering && !Root.ClassListContains("inventory-reference")) State.RememberScroll(value);
        };
        body.verticalScrollerVisibility=ScrollerVisibility.Hidden; body.horizontalScrollerVisibility=ScrollerVisibility.Hidden;
        body.contentContainer.style.width=Length.Percent(100);
        Render();
        Attached?.Invoke(this);
    }
    private void GrowthGeometry(GeometryChangedEvent evt)
    {
        if (disposed) return;
        Root.EnableInClassList("growth-wide", evt.newRect.height > 0 && evt.newRect.width / evt.newRect.height > 2.05f);
        FitInventoryCanvas(evt.newRect.size);
        FitWorkbenchCanvas(evt.newRect.size);
    }
    private string T(string key, params object[] values)
    {
        var entry = Array.Find(text.entries, item => item.key == key) ?? throw new ArgumentException("Missing growth UI text: " + key);
        return values.Length == 0 ? entry.value : string.Format(entry.value, values);
    }
    private Label Copy(VisualElement parent, string value, string css = "growth-copy", string name = null)
    {
        var label = new Label(value) { name = name, pickingMode = PickingMode.Ignore }; label.AddToClassList(css); parent.Add(label); return label;
    }
    private VisualElement Box(VisualElement parent, string css)
    {
        var element = new VisualElement(); element.AddToClassList(css); parent.Add(element); return element;
    }
    private void Item(VisualElement parent, bool material, string value)
    {
        var row = Box(parent, "growth-item"); var icon = Box(row, "growth-icon"); icon.AddToClassList(material ? "growth-part" : "growth-postmark");
        icon.pickingMode = PickingMode.Ignore; Copy(row, value, "growth-heading");
    }
    private Button Button(VisualElement parent, string key, string name, Action action, bool enabled = true, bool primary = false)
    {
        var button = new Button(action) { name = name, text = T(key), focusable = true }; button.AddToClassList("growth-button");
        if (primary) button.AddToClassList("growth-primary");
        DeliveryUiKit.Apply(button, primary ? "ux29-common-primary" : "ux29-common-button");
        DeliveryUiKit.Bind(button);
        button.SetEnabled(enabled && !State.Locked && !State.ReadFailed); parent.Add(button); return button;
    }
    private void Render()
    {
        if (disposed) return;
        RememberNavigation();
        if (!State.Locked && !State.ReadFailed && State.Context.page == DeliveryGrowthUIPage.Inventory &&
            !State.Context.materials && refreshEquipmentMarkup?.Invoke() == true)
        {
            status.text = string.IsNullOrEmpty(State.Notice) ? "" : T(State.Notice);
            UpdateEquipmentConflict(State.Notice);
            return;
        }
        rendering = true;
        string previousFocus = (Root.focusController?.focusedElement as VisualElement)?.name;
        float scroll = State.Context.scrollY;
        inventoryMarkup?.RemoveFromHierarchy();
        inventoryMarkup = null;
        refreshEquipmentMarkup = null;
        body.Clear(); actions.Clear(); tabs.Clear();
        Root.Q<DeliveryReceipt04>()?.RemoveFromHierarchy();
        panel.style.display = StyleKeyword.Null;
        bool inventory = State.Context.page == DeliveryGrowthUIPage.Inventory && !State.Locked && !State.ReadFailed;
        bool inventoryCanvas = inventory && !State.Context.materials;
        Root.EnableInClassList("growth-inventory-markup", inventoryCanvas);
        UpdateInventoryCanvas(inventoryCanvas, inventory && State.Context.materials);
        bool waiting = State.Locked || State.ReadFailed;
        bool workbench = !waiting && (State.Context.page is DeliveryGrowthUIPage.Maintenance or DeliveryGrowthUIPage.Confirm);
        UpdateWorkbenchCanvas(workbench, waiting);
        if (inventory)
        {
            DeliveryUiKit.Apply(Root, "ux29-inventory-background");
            Root.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
        }
        Root.EnableInClassList("growth-material-page",State.Context.page==DeliveryGrowthUIPage.Inventory&&State.Context.materials);
        Root.EnableInClassList("growth-upgrade-page",State.Context.page is DeliveryGrowthUIPage.Maintenance or DeliveryGrowthUIPage.Confirm);
        Root.EnableInClassList("growth-settlement-page",State.Context.page==DeliveryGrowthUIPage.Settlement);
        string page = State.Context.page == DeliveryGrowthUIPage.Settlement ? "settlement" : State.Context.page == DeliveryGrowthUIPage.Inventory ? "inventory" :
            State.Context.page == DeliveryGrowthUIPage.Confirm ? "confirm" : "maintenance";
        title.text = T(State.Context.page == DeliveryGrowthUIPage.Inventory && State.Context.materials ? "materials" :
            page);
        if (State.ReadFailed) V3ReadFailure();
        else if (State.Locked) Pending();
        else if (State.Context.page == DeliveryGrowthUIPage.Settlement) Settlement();
        else if (State.Context.page == DeliveryGrowthUIPage.Inventory) Inventory();
        else Maintenance();
        Root.EnableInClassList("ux29-shows-upgrade-result",body.Q<Label>("growthSuccess")!=null);
        string notice = State.ReadFailed ? "readError" : State.Locked ?
            (State.Notice == "unknown" ? "unknown" : "waiting") : State.Notice;
        status.text = string.IsNullOrEmpty(notice) ? "" : T(notice);
        UpdateEquipmentConflict(notice);
        if (workbench && ShowMaintenanceResult)
        {
            try{status.text = WorkbenchResultSummary(ReadMaintenanceBalance());}
            catch(Exception error) when(error is System.IO.IOException||error is ArgumentException||error is InvalidOperationException){status.text=T("readError");}
        }
        if (!waiting && !inventory && !workbench && Root.Q<DeliveryReceipt04>() == null)
            Button(actions, "close", "growthClose", () => TryClose());
        // Selection/refresh keeps the current presentation; only real page/state entry fades.
        bool modalPresentation = State.Locked || State.ReadFailed;
        string nextPresentation = State.ReadFailed ? "read-error" : State.Locked ?
            (State.Notice == "unknown" ? "pending-unknown" : "pending-processing") :
            State.Context.page == DeliveryGrowthUIPage.Inventory ? (State.Context.materials ? "materials" : "equipment") :
            State.Context.page == DeliveryGrowthUIPage.Settlement ? "settlement" :
            workbenchConfirmOpen ? "maintenance-confirm" : "maintenance";
        if (presentedPage != nextPresentation)
        {
            DeliveryUiKit.Enter(presentedPage == null ? Root : panel, modalPresentation);
            presentedPage = nextPresentation;
        }
        Root.schedule.Execute(() =>
        {
            if (disposed) return;
            body.scrollOffset = new Vector2(0, scroll);
            rendering = false;
            var focus = !string.IsNullOrEmpty(previousFocus) ? Root.Q<Button>(previousFocus) : null;
            if (focus == null || !focus.enabledInHierarchy) focus = Root.Q<Button>("growthConfirmCancel") ??
                Root.Q<Button>("growthRecover") ?? Root.Q<Button>("growthPrimary") ?? Root.Q<Button>("growthStoryMap") ?? actions.Q<Button>();
            focus?.Focus();
        });
    }

    void UpdateEquipmentConflict(string notice)
    {
        var detail = inventoryMarkup?.Q("growthEquipmentDetail");
        if (detail == null) return;
        var alert = detail.Q<Label>("equipmentConflict");
        if (notice != "conflict")
        {
            alert?.RemoveFromHierarchy();
            return;
        }
        if (alert != null) alert.text = status.text;
        else Copy(detail, status.text, "inventory-conflict", "equipmentConflict").AddToClassList("preview-ink");
    }
    private void Settlement()
    {
        V3Settlement();
    }
    private void Pending()
    {
        V3Pending();
    }
    private void Inventory()
    {
        V3Inventory();
    }
    private void Maintenance()
    {
        V3Maintenance();
    }
    private void Stat(VisualElement parent, string key, int before, int after, bool showDifference=false)
    {
        var row=Box(parent,"growth-stat");
        var identity=Box(row,"ux29-stat-identity");
        var icon=key switch
        {
            "hpDamage"=>"ux29-growth-stat-basic-ink",
            "guardDamage"=>"ux29-growth-stat-guard-ink",
            "resendDamage"=>"ux29-growth-stat-resend-ink",
            _=>null
        };
        if(icon!=null)V3Picture(identity,icon,null,"ux29-stat-icon");
        Copy(identity,T(key)).AddToClassList("ux29-stat-name");
        Copy(row,before.ToString(),"ux29-stat-number");
        Copy(row,T("statArrow"),"ux29-stat-arrow");
        Copy(row,after.ToString(),"ux29-stat-number").EnableInClassList("ux29-stat-increase", after > before);
        if(!showDifference)return;
        int delta=after-before;
        var change=Copy(row,delta==0?T("sameStat"):delta.ToString("+0;-0"),"ux29-stat-chip");
        DeliveryUiKit.Apply(change,delta>0?"ux29-growth-chip-increase":"ux29-growth-chip-equal");
    }
    private void Key(KeyDownEvent evt)
    {
        if (evt.keyCode == KeyCode.Escape) { if (!State.Locked) Back(); evt.StopPropagation(); evt.PreventDefault(); }
        else if (evt.keyCode == KeyCode.Tab)
        {
            var buttons = Root.ClassListContains("inventory-reference-tabs")
                ? tabs.Query<Button>().ToList()
                : Root.Query<Button>().ToList();
            if (Root.ClassListContains("inventory-reference-tabs")) buttons.AddRange(panel.Query<Button>().ToList());
            buttons.RemoveAll(button => !button.enabledInHierarchy || button.resolvedStyle.display == DisplayStyle.None);
            if (buttons.Count > 0)
            {
                int index = buttons.FindIndex(button => button == Root.focusController?.focusedElement);
                buttons[(index + (evt.shiftKey ? buttons.Count - 1 : 1) + buttons.Count) % buttons.Count].Focus();
            }
            evt.StopPropagation(); evt.PreventDefault();
        }
        else evt.StopPropagation();
    }
    public void Back()
    {
        if (disposed || State.Locked || State.ReadFailed) return;
        if (workbenchConfirmOpen) { CancelWorkbenchConfirm(); return; }
        if (!RestoreNavigation()) TryClose();
    }
    public bool TryClose()
    {
        if (disposed || State.Locked || State.ReadFailed) return false;
        Dispose(); closed?.Invoke(); return true;
    }
    // Forced host teardown does not cancel an unresolved transaction. Caller must retain context.
    public void Dispose()
    {
        if (disposed) return;
        changed?.Invoke(State.CaptureContext()); disposed = true;
        rendering = true;
        State.Changed = null; State.ContextChanged = null; Root.UnregisterCallback<KeyDownEvent>(Key);
        Root.UnregisterCallback<GeometryChangedEvent>(GrowthGeometry);
        Closing?.Invoke();
        // Transaction retention/input teardown is immediate; the callback only removes faded visuals.
        DeliveryUiKit.Exit(Root, () => Root.RemoveFromHierarchy(), State.Locked || State.ReadFailed);
    }
}
