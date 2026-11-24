using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed partial class HuntView : MonoBehaviour
{
    [SerializeField] private StyleSheet styles;
    private VisualElement safe, titleBackdrop, titleContent;
    private Rect currentSafeArea;
    private Vector2Int currentScreenSize;

    private void Start()
    {
        var delivery = DeliveryConfig.Load();
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.styleSheets.Add(styles);
        var configuredFont = delivery.font;
        var font = string.IsNullOrEmpty(configuredFont) ? null : Resources.Load<Font>(configuredFont);
        root.style.unityFont = font ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        safe = Element("screen", false);
        root.Add(safe);
        root.RegisterCallback<GeometryChangedEvent>(_ => ApplySafeArea());

        BuildTitle(root);
    }

    private void BuildTitle(VisualElement root)
    {
        var title = DeliveryConfig.Load();
        titleBackdrop = Element("title-backdrop", false);
        root.Insert(0, titleBackdrop);

        titleContent = Element("title-content", false);
        titleContent.style.top = Length.Percent(8);
        titleContent.style.width = Length.Percent(70);
        var heading = Caption(title.titleHeading, "title-heading");
        heading.style.fontSize = 48;
        heading.style.paddingTop = 8; heading.style.paddingBottom = 10;
        titleContent.Add(heading);
        titleContent.Add(Caption(title.titleSubtitle, "title-subtitle"));
        var start = MakeButton(title.startLabel, BeginHunt, "title-start");
        start.name = "titleStart";
        start.style.height = 64; start.style.marginTop = 18; start.style.fontSize = 30;
        titleContent.Add(start);
        var entries = DeliveryEntryDefinition.Load();
        if (!string.IsNullOrWhiteSpace(entries.entryNote))
        {
            var note = Caption(entries.entryNote, "preview");
            note.style.fontSize = 16; note.style.marginTop = 12; note.style.whiteSpace = WhiteSpace.Normal;
            titleContent.Add(note);
        }
        foreach (var entry in entries.entries)
        {
            var route = entry;
            var button = MakeButton(route.label, () =>
            {
                if (CentralInputBlocked || GrowthHubOpen || ChapterDispatchOpen) return;
                var document = GetComponent<UIDocument>();
                try
                {
                    DeliveryView.OpenProductRegion(document, route, () =>
                    { RefreshDeliveryTitle(); document.rootVisualElement.Q<Button>(route.buttonName)?.Focus(); });
                }
                catch (Exception)
                {
                    RefreshDeliveryTitle();
                    titleContent.Q<Label>("deliveryProgressState").text = entries.progressUi.error;
                }
            }, "title-start");
            button.name = route.buttonName;
            button.style.height = 56; button.style.marginTop = 8; button.style.fontSize = 24;
            titleContent.Add(button);
        }
        var progressState = Caption("", "preview"); progressState.name = "deliveryProgressState";
        progressState.style.fontSize = 16; progressState.style.whiteSpace = WhiteSpace.Normal;
        progressState.style.marginTop = 8; titleContent.Add(progressState);
        safe.Add(titleContent);
        RefreshDeliveryTitle();
        BuildCentralTitle(root);
        BuildBakeryGrowthHub(root);
        BuildChapterDispatchTitle(root);
        BuildPlayerTitle(root);
    }

    private void RefreshDeliveryTitle()
    { if (!ChapterDispatchOpen) RenderDeliveryTitle(true); }

    private void RenderDeliveryTitle(bool recoverInterruptedRuns)
    {
        var entries = DeliveryEntryDefinition.Load();
        var state = titleContent.Q<Label>("deliveryProgressState");
        titleContent.Q<Button>("deliveryProgressResume")?.RemoveFromHierarchy();
        titleContent.Q<Button>("deliveryReceivedBadgeCompare")?.RemoveFromHierarchy();
        try
        {
            var progress = DeliveryProgressIntegration.Current;
            if (recoverInterruptedRuns) progress.RecoverInterruptedRuns();
            var pending = progress.PendingCompletion();
            bool unlocked = progress.Progress.IsGridUnlocked;
            state.text = pending != null ? (progress.IsRetiredBadgeRun(pending) ? progress.Ui.retiredPending : progress.Ui.pending) : (unlocked ? progress.Ui.ready : progress.Ui.locked);
            var receipt = progress.LastCompletedReceipt();
            string result = progress.LastResult(receipt);
            if (!string.IsNullOrEmpty(result)) state.text += "\n" + result;
            foreach (var route in entries.entries)
            {
                var button = titleContent.Q<Button>(route.buttonName);
                button.SetEnabled(pending == null && progress.CanEnter(route.id));
                button.tooltip = button.enabledSelf ? "" : pending != null ? progress.Ui.pending : progress.Ui.locked;
            }
            if (pending != null)
            {
                var retry = MakeButton(progress.IsRetiredBadgeRun(pending) ? progress.Ui.retiredConfirm : progress.Ui.pendingConfirm, () =>
                {
                    if (ChapterDispatchOpen) return;
                    try { progress.RetryPendingCompletion(); }
                    catch (Exception) { state.text = progress.Ui.error; }
                    RefreshDeliveryTitle();
                }, "title-start");
                retry.name = "deliveryProgressResume";
                retry.style.height = 64; retry.style.marginTop = 8; retry.style.fontSize = 22;
                retry.style.paddingTop = 4; retry.style.paddingBottom = 4; retry.style.whiteSpace = WhiteSpace.NoWrap;
                titleContent.Add(retry);
            }
        }
        catch (Exception)
        {
            titleContent.Q<Button>("deliveryReceivedBadgeCompare")?.RemoveFromHierarchy();
            state.text = entries.progressUi.error;
            foreach (var route in entries.entries) titleContent.Q<Button>(route.buttonName).SetEnabled(false);
            var retry = MakeButton(entries.progressUi.retry, RefreshDeliveryTitle, "title-start");
            retry.name = "deliveryProgressResume";
            retry.style.height = 64; retry.style.marginTop = 8; retry.style.fontSize = 22;
            retry.style.paddingTop = 4; retry.style.paddingBottom = 4; retry.style.whiteSpace = WhiteSpace.NoWrap;
            titleContent.Add(retry);
        }
        RefreshCentralTitle(false);
        RefreshPlayerTitleRecovery();
    }

    private DeliveryBakeryGrowthOverlay growthHub;
    private Label growthHubState;
    private Button growthHubOpen, growthHubRecovery;
    private bool GrowthHubOpen => growthHub != null;
    private void SetBakeryGrowthNotice(string message)
    {
        growthHubState.text = message;
        growthHubState.style.display = string.IsNullOrEmpty(message) ? DisplayStyle.None : DisplayStyle.Flex;
    }
    private void BuildBakeryGrowthHub(VisualElement root)
    {
        growthHubOpen = new Button(() => OpenBakeryGrowthHub(null)) { name = "deliveryGrowthOpen", text = "첫 장비 · 인벤토리와 정비" };
        growthHubOpen.style.height = 56; growthHubOpen.style.fontSize = 22; titleContent.Add(growthHubOpen);
        growthHubState = new Label { name = "deliveryGrowthState" }; growthHubState.style.whiteSpace = WhiteSpace.Normal; titleContent.Add(growthHubState);
        growthHubRecovery = new Button(RecoverBakeryGrowth) { name = "deliveryGrowthRecovery", text = "이전 배달 · 같은 요청 결과 확인" };
        growthHubRecovery.style.height = 56; titleContent.Add(growthHubRecovery);
        RefreshBakeryGrowthHub();
    }
    private void RefreshBakeryGrowthHub()
    {
        if (growthHubState == null) return;
        try
        {
            var product = DeliveryBakeryGrowthProduct.Current;
            product.RecoverStartup();
            int pending = product.Blocked ? 0 : product.Bridge.PendingCompletions().Count;
            bool uiPending = product.ReadUIContext()?.pending.Count > 0;
            SetBakeryGrowthNotice(product.Blocked ? "이전 저장 요청의 결과를 확인하세요" : pending > 0 ? "완료하지 않은 배달이 있습니다 · 명시 확인 후 정산합니다" :
                uiPending ? "장착·정비의 이전 승인 결과를 인벤토리에서 확인하세요" : string.Empty);
            growthHubRecovery.style.display = product.Blocked || pending > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            titleContent.Q<Button>("titleStart")?.SetEnabled(!CentralInputBlocked && !product.Blocked && pending == 0 && !uiPending && !GrowthHubOpen);
            growthHubOpen.SetEnabled(!product.Blocked && pending == 0 && !GrowthHubOpen);
        }
        catch (Exception error)
        {
            SetBakeryGrowthNotice("첫 배달 저장을 확인하지 못했습니다 · 같은 요청으로 재시도하세요\n" + error.Message);
            growthHubRecovery.style.display = DisplayStyle.Flex;
            titleContent.Q<Button>("titleStart")?.SetEnabled(false);
        }
        RefreshPlayerTitleRecovery();
    }
    private void RecoverBakeryGrowth()
    {
        if (ChapterDispatchOpen) return;
        try
        {
            var product = DeliveryBakeryGrowthProduct.Current;
            DeliveryGrowthReceipt receipt = null;
            if (product.Blocked) receipt = product.Retry();
            product.RecoverStartup();
            var pending = product.Bridge.PendingCompletions();
            if (receipt == null && pending.Count > 0) receipt = product.Bridge.ConfirmRecovered(Guid.Parse(pending[0].runId));
            RefreshBakeryGrowthHub();
            if (receipt?.outcome == DeliveryGrowthRunState.Completed) OpenBakeryGrowthHub(Guid.Parse(receipt.runId));
        }
        catch (Exception error) { SetBakeryGrowthNotice("같은 저장 요청을 다시 확인하세요\n" + error.Message); }
    }
    private void OpenBakeryGrowthHub(Guid? receipt, DeliveryGrowthUIPage initialPage = DeliveryGrowthUIPage.Inventory,
        VisualElement returnFocus = null)
    {
        if (GrowthHubOpen || CentralInputBlocked || ChapterDispatchOpen) return;
        try
        {
            titleContent.SetEnabled(false); centralSelect?.SetEnabled(false);
            growthHub = new DeliveryBakeryGrowthOverlay(GetComponent<UIDocument>().rootVisualElement, DeliveryBakeryGrowthProduct.Current, receipt,
                () => { growthHub = null; titleContent.SetEnabled(true); RenderDeliveryTitle(false); RefreshBakeryGrowthHub(); (returnFocus ?? growthHubOpen).Focus(); }, initialPage);
        }
        catch (Exception error)
        { titleContent.SetEnabled(true); SetBakeryGrowthNotice(error.Message); RenderDeliveryTitle(false); }
    }
    private void BeginHunt() => BeginHunt(titleContent.Q<Button>("titleStart"));
    private void BeginHunt(VisualElement returnFocus, string dispatchOffer = null)
    {
        if (CentralInputBlocked || GrowthHubOpen || ChapterDispatchOpen) return;
        var document = GetComponent<UIDocument>();
        try
        {
            var view = DeliveryView.OpenBakeryTutorial(document, () => { RefreshBakeryGrowthHub(); returnFocus?.Focus(); });
            if (dispatchOffer != null)
                view.BakeryDefeatReturn = () => { RefreshBakeryGrowthHub(); OpenPlayerChapter(dispatchOffer); };
        }
        catch (Exception error) { SetBakeryGrowthNotice(error.Message); RefreshBakeryGrowthHub(); }
    }

    private void Update() => UpdateSafeArea();

    private void ApplySafeArea()
    {
        currentSafeArea = Screen.safeArea;
        currentScreenSize = new Vector2Int(Screen.width, Screen.height);
        var topLeft = RuntimePanelUtils.ScreenToPanel(safe.panel,
            new Vector2(currentSafeArea.xMin, currentScreenSize.y - currentSafeArea.yMax));
        var bottomRight = RuntimePanelUtils.ScreenToPanel(safe.panel,
            new Vector2(currentScreenSize.x - currentSafeArea.xMax, currentSafeArea.yMin));
        safe.style.left = topLeft.x;
        safe.style.top = topLeft.y;
        safe.style.right = bottomRight.x;
        safe.style.bottom = bottomRight.y;
    }

    private void UpdateSafeArea()
    {
        if (currentSafeArea != Screen.safeArea || currentScreenSize.x != Screen.width || currentScreenSize.y != Screen.height)
            ApplySafeArea();
    }

    private static VisualElement Element(string className, bool pick = true)
    {
        var element = new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
        element.AddToClassList(className);
        return element;
    }

    private static Label Caption(string value = null, string className = null)
    {
        var label = new Label(value) { pickingMode = PickingMode.Ignore };
        if (className != null)
            label.AddToClassList(className);
        return label;
    }

    private static Button Action(string name, System.Action action) => MakeButton(name, action, "action");

    private static Button MenuButton(string name, System.Action action, bool enabled = true) =>
        MakeButton(name, action, "menu-button", enabled);

    private static Button MakeButton(string name, System.Action action, string className, bool enabled = true)
    {
        var button = new Button(action) { text = name };
        button.AddToClassList(className);
        button.SetEnabled(enabled);
        return button;
    }
}
