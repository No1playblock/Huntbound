using System;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class HuntView
{
    private static Func<DeliveryCentralProgressSettings, string, DeliveryProgress, DeliveryCentralProgress> centralTestFactory;
    private static int centralFactoryVersion;
    private DeliveryCentralProgress centralProgress;
    private DeliveryCentralProgressSettings centralSettings;
    private DeliveryCentralPresentation centralText;
    private DeliveryCentralProgressBinding centralBinding;
    private DeliveryCentralProgressRun centralPendingRun;
    private string centralProfile, centralReadError;
    private int centralVersion = -1;
    private bool centralBusy, centralPendingStart, centralGate, centralLegacyPending, centralAppliedGate;
    private VisualElement centralTitleOverlay, centralTitleActions;
    private Label centralTitleState;
    private Button centralSelect;
    private bool CentralScreenOpen => centralTitleOverlay != null && centralTitleOverlay.style.display != DisplayStyle.None;
    private bool CentralInputBlocked => centralGate || CentralScreenOpen || centralBusy;

    public static void OverrideCentralForTests(Func<DeliveryCentralProgressSettings, string, DeliveryProgress, DeliveryCentralProgress> factory)
    {
        if (!Application.isEditor || !Application.dataPath.Replace('\\', '/').Contains("/evidence/"))
            throw new InvalidOperationException("Central test stores require an isolated evidence Editor project.");
        centralTestFactory = factory ?? throw new ArgumentNullException(nameof(factory)); centralFactoryVersion++;
    }
    private DeliveryCentralProgress CentralProgress()
    {
        var legacy = DeliveryProgressIntegration.Current.Progress;
        string profile = legacy.Snapshot.profileId;
        if (centralProgress == null || centralProfile != profile || centralVersion != centralFactoryVersion)
        {
            centralSettings = DeliveryCentralProgressSettings.Load();
            if (Application.isEditor && Application.dataPath.Replace('\\', '/').Contains("/evidence/") && centralTestFactory == null)
                throw new InvalidOperationException("Isolated central tests must install a dedicated store factory.");
            centralProgress = centralTestFactory != null ? centralTestFactory(centralSettings, profile, legacy) :
                new DeliveryCentralProgress(DeliveryCentralProgress.ForProfile(centralSettings, profile), centralSettings, profile, legacy);
            centralProfile = profile; centralVersion = centralFactoryVersion;
        }
        return centralProgress;
    }
    private void BuildCentralTitle(VisualElement root)
    {
        centralText = DeliveryCentralPresentation.Load();
        var style = Resources.Load<StyleSheet>(centralText.styleResource);
        if (style == null) throw new ArgumentException("Missing central stylesheet.");
        root.styleSheets.Add(style);
        centralSelect = new Button(OpenCentralDetails) { name = "centralEntrySelect", text = centralText.select };
        centralSelect.AddToClassList("central-launch"); safe.Add(centralSelect);
        centralTitleOverlay = new VisualElement { name = "centralTitleOverlay", pickingMode = PickingMode.Position };
        centralTitleOverlay.AddToClassList("central-overlay"); centralTitleOverlay.style.display = DisplayStyle.None;
        var panel = new VisualElement { name = "centralTitlePanel" }; panel.AddToClassList("central-panel");
        panel.Add(CentralLabel(centralText.title, "central-heading"));
        panel.Add(CentralLabel(centralText.route, "central-text"));
        panel.Add(CentralLabel(centralText.policy + "\n" + centralText.noReward, "central-text"));
        centralTitleState = CentralLabel("", "central-state"); centralTitleState.name = "centralProgressState"; centralTitleState.focusable = true; panel.Add(centralTitleState);
        centralTitleActions = new VisualElement(); centralTitleActions.AddToClassList("central-actions"); panel.Add(centralTitleActions);
        centralTitleOverlay.Add(panel); safe.Add(centralTitleOverlay);
        RefreshCentralTitle(true);
    }
    private static Label CentralLabel(string text, string style)
    { var label = new Label(text); label.AddToClassList(style); return label; }
    private Button CentralAction(string text, string name, Action action, bool enabled = true)
    {
        var button = new Button(action) { text = text, name = name }; button.AddToClassList("central-button");
        button.SetEnabled(enabled); centralTitleActions.Add(button); return button;
    }
    private void RefreshCentralTitle(bool recover)
    {
        if (centralSelect == null || centralBusy) return;
        centralPendingRun = null; centralReadError = null; centralLegacyPending = false;
        try
        {
            var progress = CentralProgress();
            if (recover) progress.RecoverInterruptedRuns();
            var snapshot = progress.Snapshot;
            centralPendingRun = snapshot.runs.Find(run => run.state == DeliveryProgressRunState.Eligible || run.state == DeliveryProgressRunState.Exploring);
            centralLegacyPending = DeliveryProgressIntegration.Current.PendingCompletion() != null;
            bool ready = !centralLegacyPending && progress.Prerequisite() != null;
            centralTitleState.text = centralPendingRun != null
                ? centralPendingRun.state == DeliveryProgressRunState.Eligible ? centralText.previous : centralText.interrupted
                : ready ? centralText.ready : centralText.locked;
            if (centralPendingRun == null && snapshot.runs.Count > 0 && snapshot.runs[^1].receipt != null)
                centralTitleState.text += "\n" + centralText.Result(snapshot.runs[^1].receipt);
            centralGate = centralPendingRun != null || centralBinding?.Blocked == true;
            DrawCentralActions(ready);
        }
        catch (Exception)
        {
            centralReadError = centralText.readError; centralGate = true; centralTitleState.text = centralReadError;
            centralTitleActions.Clear(); CentralAction(centralText.retry, "centralProgressRetry", () => RefreshCentralTitle(false));
            if (centralBinding?.Blocked != true) CentralAction(centralText.close, "centralDetailClose", CloseCentralDetails);
        }
        ApplyCentralTitleGate();
    }
    private void DrawCentralActions(bool ready)
    {
        centralTitleActions.Clear();
        if (centralBinding?.Error != null)
        {
            centralTitleState.text = centralText.unknown;
            CentralAction(centralText.retry, "centralProgressRetry", RetryCentralRequest); return;
        }
        if (centralBinding?.Receipt != null)
        {
            centralTitleState.text = centralText.Result(centralBinding.Receipt) + "\n" + centralText.noReward;
            CentralAction(centralText.returnTitle, "centralReturnTitle", ReturnFromCentralResult); return;
        }
        if (centralBinding != null && centralPendingStart)
        {
            centralTitleState.text = centralText.registering;
            CentralAction(centralText.retry, "centralProgressRetry", RetryCentralRequest); return;
        }
        if (centralPendingRun?.state == DeliveryProgressRunState.Eligible)
        {
            CentralAction(centralText.confirm, "centralDeliveryConfirm", ConfirmRecoveredCentral); return;
        }
        if (centralPendingRun != null)
        {
            CentralAction(centralText.recover, "centralProgressRetry", () =>
            { try { CentralProgress().RecoverInterruptedRuns(); } catch (Exception) { } RefreshCentralTitle(false); }); return;
        }
        CentralAction(centralText.start, "centralEntryStart", StartCentralRequest, ready);
        CentralAction(centralText.close, "centralDetailClose", CloseCentralDetails);
    }
    private void ApplyCentralTitleGate()
    {
        if (!centralGate && centralAppliedGate)
        {
            centralAppliedGate = false;
            // Restore each legacy route from its current read-only state after an error/pending gate clears.
            RenderDeliveryTitle(false);
        }
        titleContent.SetEnabled(!CentralScreenOpen && !centralBusy);
        RefreshCentralLauncher();
        titleContent.Q<Button>("titleStart")?.SetEnabled(!centralGate && !centralBusy);
        if (centralGate)
        {
            centralAppliedGate = true;
            titleContent.Query<Button>().ForEach(button =>
            {
                if (button != centralSelect && !(button.name == "deliveryProgressResume" && centralLegacyPending && centralBinding?.Blocked != true)) button.SetEnabled(false);
            });
        }
    }
    private void RefreshCentralLauncher()
    {
        if (centralSelect == null) return;
        centralSelect.style.display = DisplayStyle.Flex;
        centralSelect.focusable = true;
        centralSelect.SetEnabled(!CentralScreenOpen && !centralBusy);
    }
    private void OpenCentralDetails()
    {
        if (centralBusy) return;
        centralTitleOverlay.style.display = DisplayStyle.Flex; RefreshCentralTitle(false);
        centralTitleState.Focus();
    }
    private void CloseCentralDetails()
    {
        if (centralBusy || centralBinding?.Blocked == true) return;
        centralTitleOverlay.style.display = DisplayStyle.None;
        RenderDeliveryTitle(false); centralSelect.Focus();
    }
    private void StartCentralRequest()
    {
        if (centralBusy || centralBinding != null || centralPendingRun != null || centralReadError != null) return;
        centralPendingStart = true; centralBusy = true; centralGate = true;
        centralTitleState.text = centralText.registering; centralTitleActions.SetEnabled(false); ApplyCentralTitleGate();
        centralTitleOverlay.schedule.Execute(() =>
        {
            try
            {
                centralBinding = new DeliveryCentralProgressBinding(CentralProgress(), Guid.NewGuid());
                if (centralBinding.Registered && !centralBinding.Blocked) OpenCentralCombat();
            }
            catch (Exception) { centralReadError = centralText.readError; }
            finally { centralBusy = false; centralTitleActions.SetEnabled(true); RefreshCentralTitle(false); }
        });
    }
    private void OpenCentralCombat()
    {
        var route = new DeliveryEntryRoute { id = centralSettings.activityId, buttonName = "centralEntryStart", label = centralText.title,
            regionResource = centralSettings.mapResource, settingsResource = centralSettings.encounterResource, showMinimap = false };
        DeliveryView.OpenCentralRegion(GetComponent<UIDocument>(), route, new DeliveryCentralSession(centralBinding, centralSettings), () =>
        {
            centralBinding = null; centralPendingStart = false; centralBusy = false;
            centralTitleOverlay.style.display = DisplayStyle.None; RenderDeliveryTitle(false); centralSelect.Focus();
        });
        centralTitleOverlay.style.display = DisplayStyle.None;
    }
    private void RetryCentralRequest()
    {
        if (centralBusy || centralBinding == null) return;
        centralBusy = true; centralTitleActions.SetEnabled(false);
        try { if (centralBinding.Retry() && centralPendingStart && centralBinding.Receipt == null) OpenCentralCombat(); }
        catch (Exception) { centralReadError = centralText.readError; }
        finally { centralBusy = false; centralTitleActions.SetEnabled(true); RefreshCentralTitle(false); }
    }
    private void ConfirmRecoveredCentral()
    {
        if (centralBusy || centralPendingRun?.state != DeliveryProgressRunState.Eligible) return;
        centralBusy = true; centralTitleState.text = centralText.saving; centralTitleActions.SetEnabled(false);
        try
        {
            centralPendingStart = false;
            centralBinding ??= new DeliveryCentralProgressBinding(CentralProgress(), Guid.Parse(centralPendingRun.runId));
            centralBinding.Settle(DeliveryProgressRunState.Completed);
        }
        catch (Exception) { centralReadError = centralText.readError; }
        finally { centralBusy = false; centralTitleActions.SetEnabled(true); RefreshCentralTitle(false); }
    }
    private void ReturnFromCentralResult()
    {
        if (centralBusy || centralBinding?.Receipt == null || centralBinding.Blocked) return;
        centralBinding = null; centralPendingStart = false; CloseCentralDetails();
    }
}
