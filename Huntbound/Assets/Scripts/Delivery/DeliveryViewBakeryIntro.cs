using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    [Serializable] private sealed class BakeryIntroPose { public float at; public string sprite, line; }
    [Serializable] private sealed class BakeryIntroSettings
    {
        public string room, sack, skip, speaker, objective, secondary, waiting;
        public float scale, patrolEnter, patrolStop, patrolOffset, duration;
        public BakeryIntroPose[] poses;
    }
    private BakeryIntroSettings bakeryIntro;
    private Sprite[] bakeryIntroFrames;
    private SpriteRenderer bakeryIntroGroup, bakeryIntroSack;
    private Button bakeryIntroSkip;
    private VisualElement bakeryIntroCanvas, bakeryIntroFrame, bakeryIntroDialogue;
    private Label bakeryIntroLine, bakeryIntroWait;
    private const float BakeryIntroWidth = 1920f, BakeryIntroHeight = 1080f;
    private readonly HashSet<int> bakeryIntroPointers = new();
    private bool bakeryIntroPlaying, bakeryIntroWaiting, bakeryIntroSuspended, bakeryIntroDisposed;
    private bool bakeryIntroPaused, bakeryIntroUnfocused;
    private bool bakeryIntroSeen, bakeryIntroEndpoint;
    private double bakeryIntroTime;
    private int bakeryIntroCompletions;
    private Vector3 bakeryIntroAnchor;
    private bool BakeryIntroBlocked => bakeryIntroPlaying || bakeryIntroWaiting || bakeryIntroSuspended;

    private void BuildBakeryIntro()
    {
        var data = Resources.Load<TextAsset>("Delivery/BakeryIntro/Sequence");
        if (data == null) return; // Missing optional introduction never blocks the existing expedition.
        try
        {
            bakeryIntro = JsonUtility.FromJson<BakeryIntroSettings>(data.text);
            if (bakeryIntro?.poses == null || bakeryIntro.poses.Length == 0 || bakeryIntro.scale <= 0 ||
                bakeryIntro.duration <= 0 || bakeryIntro.patrolStop <= bakeryIntro.patrolEnter) throw new ArgumentException("Invalid BakeryIntro/Sequence.");
            for (int i = 0; i < bakeryIntro.poses.Length; i++)
                if (!float.IsFinite(bakeryIntro.poses[i].at) || bakeryIntro.poses[i].at < 0 ||
                    (i > 0 && bakeryIntro.poses[i].at <= bakeryIntro.poses[i-1].at) || bakeryIntro.poses[i].at >= bakeryIntro.duration)
                    throw new ArgumentException("Invalid BakeryIntro pose timeline.");
            bakeryIntroFrames = Array.ConvertAll(bakeryIntro.poses, pose => Resources.Load<Sprite>(pose.sprite));
            bakeryIntroAnchor = Ground(Run.PlayerPosition);
            bakeryIntroGroup = Sprite("Bakery intro Lem and sack", null, 100, true);
            bakeryIntroSack = Sprite("Bakery recovered sack", Resources.Load<Sprite>(bakeryIntro.sack), 99, true);
            foreach (var visual in new[] { bakeryIntroGroup, bakeryIntroSack })
            {
                visual.transform.position = bakeryIntroAnchor;
                visual.transform.localScale = Vector3.one * bakeryIntro.scale;
                visual.enabled = false;
            }
            BuildBakeryIntroPresentation();
            root.RegisterCallback<PointerDownEvent>(TrackBakeryIntroDown, TrickleDown.TrickleDown);
            root.RegisterCallback<PointerUpEvent>(TrackBakeryIntroUp, TrickleDown.TrickleDown);
            root.RegisterCallback<PointerCancelEvent>(TrackBakeryIntroCancel, TrickleDown.TrickleDown);
            root.RegisterCallback<GeometryChangedEvent>(OnBakeryIntroGeometry);
            // Captured pointer-up events are dispatched directly to their captor by UI Toolkit.
            foreach (var captor in new VisualElement[] { bakeryIntroSkip, special, root.Q("deliveryStick") })
            {
                captor.RegisterCallback<PointerUpEvent>(TrackBakeryIntroUp, TrickleDown.TrickleDown);
                captor.RegisterCallback<PointerCancelEvent>(TrackBakeryIntroCancel, TrickleDown.TrickleDown);
                captor.RegisterCallback<PointerCaptureOutEvent>(TrackBakeryIntroCaptureOut);
            }
            bakeryIntroSeen = true;
            bakeryIntroPlaying = Bakery.CurrentRoomId == bakeryIntro.room;
            ClearWarehouseInput(); pendingBakeryToken = default;
            if (Array.Exists(bakeryIntroFrames, frame => frame == null)) FinishBakeryIntro();
        }
        catch (Exception error)
        {
            Debug.LogWarning("Bakery introduction skipped: " + error.Message);
            bakeryIntroPlaying = bakeryIntroWaiting = false;
            bakeryIntroEndpoint = true;
        }
    }
    private void BuildBakeryIntroPresentation()
    {
        var layout = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/09-IntroDialogue") ??
            throw new ArgumentException("Missing 09-IntroDialogue UXML.");
        layout.CloneTree(root);
        bakeryIntroCanvas = root.Q("bakeryIntroCanvas");
        bakeryIntroCanvas.style.backgroundColor = Color.clear;
        bakeryIntroCanvas.style.display = DisplayStyle.None;
        bakeryIntroCanvas.Q("previewWorld").style.display = DisplayStyle.None;
        bakeryIntroFrame = bakeryIntroCanvas.Q("bakeryIntroFrame");
        DeliveryUiKit.Apply(bakeryIntroFrame, "int076-intro-perimeter");

        bakeryIntroDialogue = bakeryIntroCanvas.Q("bakeryIntroDialogue");
        bakeryIntroCanvas.Q<Label>("bakeryIntroSpeaker").text = bakeryIntro.speaker;
        bakeryIntroLine = bakeryIntroCanvas.Q<Label>("bakeryIntroLine");
        bakeryIntroLine.text = string.Empty;

        bakeryIntroWait = bakeryIntroCanvas.Q<Label>("bakeryIntroWait");
        bakeryIntroWait.text = bakeryIntro.waiting;
        DeliveryUiKit.Apply(bakeryIntroWait, "int076-intro-wait-panel");

        bakeryIntroSkip = bakeryIntroCanvas.Q<Button>("bakeryIntroSkip");
        bakeryIntroSkip.text = bakeryIntro.skip;
        bakeryIntroSkip.clicked += () => { FinishBakeryIntro(); Render(); };
        DeliveryUiKit.Apply(bakeryIntroSkip, "int076-intro-skip");
        DeliveryUiKit.Bind(bakeryIntroSkip);
        LayoutBakeryIntro();
    }
    private void TrackBakeryIntroDown(PointerDownEvent evt) { if (!bakeryIntroDisposed) bakeryIntroPointers.Add(evt.pointerId); }
    private void TrackBakeryIntroUp(PointerUpEvent evt) { if (evt.button == 0 || evt.pressedButtons == 0) bakeryIntroPointers.Remove(evt.pointerId); }
    private void TrackBakeryIntroCancel(PointerCancelEvent evt) { bakeryIntroPointers.Remove(evt.pointerId); }
    private void TrackBakeryIntroCaptureOut(PointerCaptureOutEvent evt) { bakeryIntroPointers.Remove(evt.pointerId); }
    private static bool BakeryIntroHeld()
    {
        for (int i = 0; i < Input.touchCount; i++)
            if (Input.GetTouch(i).phase != TouchPhase.Ended && Input.GetTouch(i).phase != TouchPhase.Canceled) return true;
        if (Input.GetMouseButton(0)) return true;
#if UNITY_EDITOR || UNITY_STANDALONE
        return Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.K) || Input.GetKey(KeyCode.Space) ||
            Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);
#else
        return false;
#endif
    }
    private void FinishBakeryIntro()
    {
        if (bakeryIntroDisposed || !bakeryIntroPlaying) return;
        bakeryIntroPlaying = false; bakeryIntroEndpoint = true;
        bakeryIntroCompletions++;
        ClearWarehouseInput(); pendingBakeryToken = default;
        bakeryIntroWaiting = bakeryIntroPointers.Count > 0 || BakeryIntroHeld();
    }
    // Returns true for the release frame too: the completing event can never fall through to combat.
    private bool TickBakeryIntro(double delta)
    {
        if (!BakeryIntroBlocked || bakeryIntroDisposed) return false;
        ClearWarehouseInput(); pendingBakeryToken = default;
        if (bakeryIntroSuspended) return true;
        if (bakeryIntroPlaying)
        {
            if (double.IsFinite(delta) && delta > 0) bakeryIntroTime += delta;
            if (bakeryIntroTime >= bakeryIntro.duration) FinishBakeryIntro();
        }
        else if (bakeryIntroWaiting && bakeryIntroPointers.Count == 0 && !BakeryIntroHeld()) bakeryIntroWaiting = false;
        return true;
    }
    private void ResetBakeryIntro()
    {
        if (!bakeryIntroSeen) return;
        bakeryIntroPlaying = false; bakeryIntroEndpoint = true;
        bakeryIntroWaiting = bakeryIntroPointers.Count > 0 || BakeryIntroHeld();
    }
    private void OnApplicationPause(bool paused) { bakeryIntroPaused = paused; SuspendBakeryIntro(paused || bakeryIntroUnfocused); if(paused&&approvedText!=null&&!BakeryIntroBlocked&&string.IsNullOrEmpty(approvedModalMode))ShowApprovedModal("pause"); }
    private void OnApplicationFocus(bool focused) { bakeryIntroUnfocused = !focused; SuspendBakeryIntro(!focused || bakeryIntroPaused); if(!focused&&approvedText!=null&&!BakeryIntroBlocked&&string.IsNullOrEmpty(approvedModalMode))ShowApprovedModal("pause"); }
    private void SuspendBakeryIntro(bool suspended)
    {
        if (bakeryIntroDisposed || bakeryIntro == null || (!BakeryIntroBlocked && !bakeryIntroSuspended)) return;
        bakeryIntroSuspended = suspended;
        foreach (int id in new List<int>(bakeryIntroPointers))
            if (bakeryIntroSkip.HasPointerCapture(id)) bakeryIntroSkip.ReleasePointer(id);
        bakeryIntroPointers.Clear(); ClearWarehouseInput(); pendingBakeryToken = default;
        if (!suspended) { FinishBakeryIntro(); bakeryIntroWaiting = BakeryIntroHeld(); }
    }
    private void RenderBakeryIntro()
    {
        if (bakeryIntro == null || bakeryIntroDisposed || bakeryIntroSkip == null) return;
        bool firstRoom = Bakery.CurrentRoomId == bakeryIntro.room;
        bool playing = firstRoom && bakeryIntroPlaying;
        bakeryIntroGroup.enabled = playing;
        bakeryIntroSack.enabled = firstRoom && bakeryIntroEndpoint && bakeryIntroSack.sprite != null;
        bool waiting = firstRoom && (bakeryIntroWaiting || bakeryIntroSuspended);
        bool showPresentation = playing && !waiting;
        bakeryIntroCanvas.style.display = firstRoom && BakeryIntroBlocked ? DisplayStyle.Flex : DisplayStyle.None;
        bakeryIntroFrame.style.display = bakeryIntroSkip.style.display = showPresentation ? DisplayStyle.Flex : DisplayStyle.None;
        bakeryIntroWait.style.display = waiting ? DisplayStyle.Flex : DisplayStyle.None;
        string line = null;
        if (playing)
        {
            int index = 0;
            for (int i = 1; i < bakeryIntro.poses.Length && bakeryIntro.poses[i].at <= bakeryIntroTime; i++) index = i;
            bakeryIntroGroup.sprite = bakeryIntroFrames[index]; line = bakeryIntro.poses[index].line;
            PlayerSprite.enabled = false;
            foreach (var enemy in enemies.Values)
            {
                bool entering = bakeryIntroTime >= bakeryIntro.patrolEnter;
                enemy.body.enabled = enemy.shadow.enabled = entering; enemy.warning.enabled = false;
                enemy.signal.style.display = DisplayStyle.None;
                if (entering)
                {
                    float offset = bakeryIntro.patrolOffset * (1 - Mathf.Clamp01((float)(bakeryIntroTime - bakeryIntro.patrolEnter) / (bakeryIntro.patrolStop - bakeryIntro.patrolEnter)));
                    enemy.body.transform.position += Vector3.right * offset;
                    enemy.shadow.transform.position += Vector3.right * offset;
                }
            }
        }
        else PlayerSprite.enabled = true;
        bakeryIntroDialogue.style.display = showPresentation && !string.IsNullOrEmpty(line) ? DisplayStyle.Flex : DisplayStyle.None;
        if(line!=null)bakeryIntroLine.text=line;
        if (firstRoom && !Run.NavigationOnly && Run.State == DeliveryState.Battle && !BakeryGrowthBlocked)
        { objective.text = bakeryIntro.objective; message.text = bakeryIntro.secondary; }
        if (BakeryIntroBlocked)
        {
            controls.style.display = DisplayStyle.None; controls.SetEnabled(false);
            phaseLabel.style.display = DisplayStyle.None;
            candidateCue.style.display = DisplayStyle.None; continueButton.style.display = DisplayStyle.None;
            resendPreview.enabled = false; absorbMail.enabled = false;
        }
        else controls.SetEnabled(true);
        hudHeader.style.display = playing ? DisplayStyle.None : DisplayStyle.Flex;
        if (hitLayer != null) hitLayer.style.display = playing ? DisplayStyle.None : DisplayStyle.Flex;
        root.Q<Button>("deliveryRestart").parent.style.display = BakeryIntroBlocked ? DisplayStyle.None : DisplayStyle.Flex;
        if (firstRoom && BakeryIntroBlocked) LayoutBakeryIntro();
    }
    private void OnBakeryIntroGeometry(GeometryChangedEvent evt) { if (!bakeryIntroDisposed) LayoutBakeryIntro(); }
    private void LayoutBakeryIntro()
    {
        if (bakeryIntroCanvas == null) return;
        var area = root.contentRect;
        if (!(area.width > 0 && area.height > 0)) return;
        if (Application.isMobilePlatform && Screen.width > 0 && Screen.height > 0)
        {
            var safe = Screen.safeArea;
            area = new Rect(area.x + safe.xMin * area.width / Screen.width,
                area.y + (Screen.height - safe.yMax) * area.height / Screen.height,
                safe.width * area.width / Screen.width, safe.height * area.height / Screen.height);
        }
        float scale = Mathf.Min(area.width / BakeryIntroWidth, area.height / BakeryIntroHeight);
        bakeryIntroCanvas.style.left = area.center.x - BakeryIntroWidth * .5f;
        bakeryIntroCanvas.style.top = area.center.y - BakeryIntroHeight * .5f;
        bakeryIntroCanvas.style.scale = new Scale(new Vector3(scale, scale, 1));
    }
    private void DisposeBakeryIntro()
    {
        bakeryIntroDisposed = true; bakeryIntroPlaying = bakeryIntroWaiting = bakeryIntroSuspended = false;
        bakeryIntroPointers.Clear();
        if (root != null)
        {
            root.UnregisterCallback<PointerDownEvent>(TrackBakeryIntroDown, TrickleDown.TrickleDown);
            root.UnregisterCallback<PointerUpEvent>(TrackBakeryIntroUp, TrickleDown.TrickleDown);
            root.UnregisterCallback<PointerCancelEvent>(TrackBakeryIntroCancel, TrickleDown.TrickleDown);
            root.UnregisterCallback<GeometryChangedEvent>(OnBakeryIntroGeometry);
            foreach (var captor in new VisualElement[] { bakeryIntroSkip, special, root.Q("deliveryStick") })
            {
                if (captor == null) continue;
                captor.UnregisterCallback<PointerUpEvent>(TrackBakeryIntroUp, TrickleDown.TrickleDown);
                captor.UnregisterCallback<PointerCancelEvent>(TrackBakeryIntroCancel, TrickleDown.TrickleDown);
                captor.UnregisterCallback<PointerCaptureOutEvent>(TrackBakeryIntroCaptureOut);
            }
        }
    }
}
