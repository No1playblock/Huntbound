using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class CentralReturnPreviewWindow : EditorWindow
{
    private const string RegionResource = "Delivery/CentralReturnRegion";
    private const string SettingsResource = "Delivery/CentralReturnEncounters";
    private DeliveryView preview;
    private Label status;
    private Button start, stop;
    private bool wasRunning;

    [MenuItem("Tools/Delivery/Central Return Preview")]
    public static void ShowWindow()
        => GetWindow<CentralReturnPreviewWindow>("Central Return Preview");

    public static DeliveryEntryRoute CreateRoute()
    {
        var region = DeliveryRegionDefinition.Load(RegionResource);
        var settings = DeliveryWarehouseSettings.Load(region, SettingsResource);
        return new DeliveryEntryRoute
        {
            id = region.id + "-main", buttonName = "centralReturnPreviewStart", label = settings.entryLabel,
            regionResource = RegionResource, settingsResource = SettingsResource, showMinimap = false
        };
    }

    public static DeliveryView OpenPreview(UIDocument owner)
    {
        if (!EditorApplication.isPlaying) throw new InvalidOperationException("Start Editor Play mode before opening the preview.");
        return DeliveryView.OpenUnboundVerificationRegion(owner, CreateRoute());
    }

    public void CreateGUI()
    {
        minSize = new Vector2(380, 160);
        rootVisualElement.Add(new HelpBox("Editor Play 모드 전용 검수입니다. 제품 출정·진행 복구·저장을 연결하지 않습니다.", HelpBoxMessageType.Info));
        status = new Label { name = "centralReturnPreviewStatus" }; rootVisualElement.Add(status);
        start = new Button(StartPreview) { name = "centralReturnPreviewStart", text = CreateRoute().label }; rootVisualElement.Add(start);
        stop = new Button(() => preview?.Close()) { name = "centralReturnPreviewStop", text = "검수 종료" }; rootVisualElement.Add(stop);
        rootVisualElement.schedule.Execute(RefreshControls).Every(100);
        RefreshControls();
    }

    private void StartPreview()
    {
        try
        {
            var owner = FindAnyObjectByType<HuntView>()?.GetComponent<UIDocument>();
            if (owner == null) throw new InvalidOperationException("Open the existing Hunt scene in Editor Play mode first.");
            preview = OpenPreview(owner);
            wasRunning = true;
            RefreshControls();
        }
        catch (Exception error) { status.text = error.Message; }
    }

    private void RefreshControls()
    {
        if (start == null) return;
        bool active = preview != null && preview.gameObject.activeInHierarchy;
        start.SetEnabled(EditorApplication.isPlaying && FindAnyObjectByType<DeliveryView>() == null);
        stop.SetEnabled(active);
        if (active) status.text = preview.Warehouse.Settings.title + " · " + preview.Warehouse.Definition.Room(preview.Warehouse.Region.CurrentRoomId).title;
        else if (wasRunning) { wasRunning = false; status.text = CreateRoute().label; Focus(); }
    }

    private void OnDisable()
    {
        if (preview != null) preview.Close();
    }
}
