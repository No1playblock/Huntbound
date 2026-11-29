using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView : MonoBehaviour
{
    // CODE-109 product C host.
    static partial void OpenSealProductHost(UIDocument owner, Action closed, ref DeliveryView result)
        => result = OpenMode(owner, closed, null, DeliveryProgressEntryKind.Product, sealProduct: true);

    public DeliveryRun Run { get; private set; }
    public Camera ViewCamera { get; private set; }
    public SpriteRenderer PlayerSprite { get; private set; }
    private UIDocument document;
    private VisualElement original, root, safe, controls;
    private VisualElement hudHeader, navigationIdentity, navigationVitals, navigationHealthFill;
    private VisualElement productHealthFill;
    private bool navigationHudActive;
    private Label status, objective, message, envelope, phaseLabel;
    private Image candidateCue;
    private readonly Dictionary<(float, float, bool), Sprite> warningSprites = new();
    private readonly Dictionary<float, Sprite> pulseSprites = new();
    private readonly Dictionary<long, SpriteRenderer> projectileViews = new();
    public int RenderedProjectileCount => projectileViews.Count;
    private readonly Dictionary<long, SpriteRenderer> contactViews = new();
    public int RenderedContactCount => contactViews.Count;
    private Sprite contactSprite;
    private DeliveryRun contactSource;
    private double contactTerminalStarted = -1;
    private readonly Dictionary<(Sprite, float, float), (Vector2 left, Vector2 right)> contactSurfaces = new();
    private readonly List<UnityEngine.Object> generatedWarningAssets = new();
    private Button special, dodge, continueButton;
    private Camera previousCamera;
    private SpriteRenderer resendPreview, playerShadow;
    private Sprite patrolSprite, groundSquare, shadowSprite;
    private readonly Dictionary<int, EnemyPresentation> enemies = new();
    public int RenderedEnemyCount => enemies.Count;
    public long RenderedCandidateId { get; private set; }
    private sealed class EnemyPresentation
    {
        public SpriteRenderer body, shadow, warning;
        public Image signal;
    }
    private SpriteRenderer absorbMail;
    private Sprite[][] frames;
    private Sprite[] absorbPoses, intakeFrames;
    private Sprite[] walkFrames;
    private DeliveryRun walkSource;
    private Vector2 walkPosition;
    private double walkTime, walkDistance;
    private double walkSpeedFraction;
    private bool walkEligible;
    public int RenderedWalkFrame { get; private set; } = -1;
    public double RenderedWalkPhase { get; private set; }
    private Transform world;
    private Action onClose;
    private Vector2 movement;
    private int? pointer;
    private long inputSequence;
    private DeliveryConfig config;
    private Quaternion cameraTilt;
    private float cameraFollowDistance, cameraFieldOfView, playerBaseVisualScale;
    private StyleEnum<DisplayStyle> originalDisplay;
    private bool previousCameraEnabled, disposed;
    private bool unboundVerification;
    private readonly List<DeliveryInput> pendingInputs = new();
    private bool specialPressed;
    private int? specialPointer;

    public static DeliveryView Open(UIDocument owner, Action closed)
        => OpenMode(owner, closed, null);

    public static DeliveryView OpenBakeryTutorial(UIDocument owner, Action closed)
        => OpenMode(owner, closed, null, bakery: true);

    public static DeliveryView OpenWarehouse(UIDocument owner, Action closed)
        => OpenMode(owner, closed, DeliveryEntryDefinition.Load().DefaultRoute);

    // Legacy direct harness entry remains verification-only; product title uses OpenProductRegion.
    public static DeliveryView OpenRegion(UIDocument owner, DeliveryEntryRoute route, Action closed)
        => OpenVerificationRegion(owner, route, closed);

    public static DeliveryView OpenVerificationRegion(UIDocument owner, DeliveryEntryRoute route, Action closed)
        => OpenMode(owner, closed, route ?? throw new ArgumentNullException(nameof(route)));

    public static DeliveryView OpenProductRegion(UIDocument owner, DeliveryEntryRoute route, Action closed)
        => OpenMode(owner, closed, route ?? throw new ArgumentNullException(nameof(route)), DeliveryProgressEntryKind.Product);

#if UNITY_EDITOR
    public static DeliveryView OpenUnboundVerificationRegion(UIDocument owner, DeliveryEntryRoute route)
        => OpenMode(owner, null, route ?? throw new ArgumentNullException(nameof(route)), DeliveryProgressEntryKind.Verification, false);
#endif

    public static DeliveryView OpenCentralRegion(UIDocument owner, DeliveryEntryRoute route, DeliveryCentralSession central, Action closed = null)
        => OpenMode(owner, closed, route ?? throw new ArgumentNullException(nameof(route)), DeliveryProgressEntryKind.Product,
            false, central ?? throw new ArgumentNullException(nameof(central)));

    private static DeliveryView OpenMode(UIDocument owner, Action closed, DeliveryEntryRoute route,
        DeliveryProgressEntryKind kind = DeliveryProgressEntryKind.Verification, bool bindProgress = true, DeliveryCentralSession central = null, bool bakery = false,
        DeliverySealChallengeDefinition seal = null, DeliverySealViewSettings sealSettings = null, string chapterStageId = null, bool redelivery = false, bool sealProduct = false, bool recoveryProduct = false)
    {
        if (!bindProgress && central == null && seal == null && (route == null || kind != DeliveryProgressEntryKind.Verification))
            throw new ArgumentException("Unbound entry requires a verification region.");
        if (!recoveryProduct && RecoveryProductOwnsEntry) throw new InvalidOperationException("Resolve the active B run before another delivery.");
        var existing = FindAnyObjectByType<DeliveryView>();
        if(existing!=null&&(recoveryProduct||existing.RecoverySession!=null))throw new InvalidOperationException("Close the active B view first.");
        if (existing != null)
        {
            if (sealProduct || existing.SealProduct != null || seal != null || existing.SealChallenge != null || chapterStageId != null || redelivery || existing.ChapterStage != null) throw new InvalidOperationException("Close the active delivery view before opening a challenge or stage.");
            if ((existing.Bakery != null) == bakery && ReferenceEquals(existing.Warehouse?.Central, central) && existing.unboundVerification == (!bindProgress && central == null) && existing.Warehouse?.ModeId == route?.id &&
                (route == null || existing.Warehouse.EntryKind == kind)) return existing;
            throw new InvalidOperationException("Close the active delivery mode before opening another entry.");
        }
        var view = new GameObject("First delivery").AddComponent<DeliveryView>();
        try { view.Initialize(owner, closed, route, kind, bindProgress, central, bakery, seal, sealSettings, chapterStageId, redelivery, sealProduct, recoveryProduct); }
        catch { view.Dispose(false); throw; }
        return view;
    }

    private void Initialize(UIDocument owner, Action closed, DeliveryEntryRoute route, DeliveryProgressEntryKind kind, bool bindProgress, DeliveryCentralSession central, bool bakery,
        DeliverySealChallengeDefinition seal, DeliverySealViewSettings sealSettings, string chapterStageId, bool redelivery, bool sealProduct, bool recoveryProduct)
    {
        unboundVerification = !bindProgress && central == null;
        config = DeliveryConfig.Load();
        // Keep the viewing scale independent of the combat and geometry loaded for each room.
        cameraTilt = Quaternion.Euler(config.cameraPitch, 0, 0);
        cameraFollowDistance = config.cameraDistance;
        cameraFieldOfView = config.fieldOfView;
        playerBaseVisualScale = config.playerScale;
        config.resendHpBonus = 0; // Standalone first delivery always uses the base profile.
        if(recoveryProduct)InitializeRecoveryProduct();
        if (sealProduct) InitializeSealProduct();
        if (seal != null) InitializeSealChallenge(seal, sealSettings);
        if (chapterStageId != null) InitializeChapterStage(chapterStageId);
        if (redelivery) InitializeRedelivery();
        if (bakery)
        {
            BakeryGrowth = DeliveryBakeryGrowthProduct.Current;
            Bakery = BakeryGrowth.Start();
            config = Bakery.Run.Config;
        }
        if (route != null)
        {
            var progress = bindProgress ? DeliveryProgressIntegration.Current : null;
            if (kind == DeliveryProgressEntryKind.Product && central == null && !progress.CanEnter(route.id)) throw new InvalidOperationException(progress.Ui.locked);
            Warehouse = new DeliveryWarehouseSession(config, route, progress, kind, central);
            config.arena = Warehouse.Definition.arena;
            config.health = Warehouse.Region.MaxHealth;
            config.resendHpBonus = Warehouse.BadgeLoadout.ResendHpBonus;
        }
        frames = Array.ConvertAll(config.clips, clip => Array.ConvertAll(clip.sprites, LoadSprite));
        walkFrames = Array.ConvertAll(config.walk.sprites, LoadSprite);
        if (config.absorbArt is { } art)
        {
            absorbPoses = Array.ConvertAll(art.poseSprites, LoadSprite);
            intakeFrames = Array.ConvertAll(art.intakeSprites, LoadSprite);
        }
        var patrol = LoadSprite(config.enemySprite);
        contactSprite = LoadSprite(config.contactFx.sprite);
        var cueIcon = LoadSprite(config.absorbCueIcon);
        PrepareEnvironment();
        if (config.signalHeight <= 0 || config.cueHeight <= 0 || config.warningPixelsPerUnit <= 0 ||
            config.warningLineWidth <= 0 || config.warningPurpleLineWidth <= config.warningLineWidth || config.warningBackingWidth <= 0 ||
            config.warningStripeSpacing <= config.warningLineWidth + config.warningBackingWidth * 2 ||
            config.enemyShadowSize.x <= 0 || config.enemyShadowSize.y <= 0)
            throw new ArgumentException("Invalid Delivery/FirstRoom marker presentation settings.");
        var style = Resources.Load<StyleSheet>("Delivery/FirstRoom");
        if (style == null) throw new ArgumentException("Missing delivery stylesheet: Delivery/FirstRoom");
        Run = RecoverySession?.Battle ?? SealProduct?.Battle ?? ChapterStage?.Run ?? SealChallenge?.Battle ?? Bakery?.Run ?? Warehouse?.Run ?? new DeliveryRun(config);
        InitializeMailPresentation();
        BindMailPresentation();
        onClose = closed;
        original = owner.rootVisualElement;
        originalDisplay = original.style.display;
        original.style.display = DisplayStyle.None;
        InitializeCombatAudio(owner);
        document = gameObject.AddComponent<UIDocument>();
        document.panelSettings = owner.panelSettings;
        document.sortingOrder = owner.sortingOrder + 1;
        root = document.rootVisualElement;
        root.styleSheets.Add(style);
        var font = Resources.Load<Font>(config.font);
        root.style.unityFont = font ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        root.pickingMode = PickingMode.Ignore;
        safe = new VisualElement { name = "deliverySafe" };
        safe.AddToClassList("delivery-safe");
        root.Add(safe);
        bool productHud = Bakery != null || ChapterStage != null || RecoverySession != null || SealProduct != null;
        safe.EnableInClassList("delivery-product-layout", productHud);
        BuildCombatHud08();
        var header = hudHeader = new VisualElement { name = "deliveryHeader" };
        header.AddToClassList("delivery-header");
        navigationIdentity = new VisualElement { name = "deliveryNavigationIdentity", pickingMode = PickingMode.Ignore };
        navigationIdentity.AddToClassList("delivery-navigation-identity");
        navigationVitals = new VisualElement { name = "deliveryNavigationVitals", pickingMode = PickingMode.Ignore };
        navigationVitals.AddToClassList("delivery-navigation-vitals");
        var healthTrack = new VisualElement { name = "deliveryHealthTrack", pickingMode = PickingMode.Ignore };
        healthTrack.AddToClassList("delivery-health-track");
        navigationHealthFill = new VisualElement { name = "deliveryHealthFill", pickingMode = PickingMode.Ignore };
        navigationHealthFill.AddToClassList("delivery-health-fill");
        healthTrack.Add(navigationHealthFill); navigationVitals.Add(healthTrack);
        navigationIdentity.Add(navigationVitals); header.Add(navigationIdentity);
        objective = combatHudCanvas.Q<Label>("deliveryObjective");
        objective.text = config.title;
        status = new Label { name = "deliveryStatus" }; header.Add(status);
        envelope = combatHudCanvas.Q<Label>("deliveryEnvelope");
        message = combatHudCanvas.Q<Label>("deliveryMessage");
        message.text = config.instructions;
        phaseLabel = combatHudCanvas.Q<Label>("deliveryPhase");
        phaseLabel.text = string.Empty;
        candidateCue = new Image { sprite = cueIcon, name = "deliveryAbsorbCue", pickingMode = PickingMode.Ignore };
        candidateCue.AddToClassList("delivery-absorb-cue");
        candidateCue.style.width = config.cueHeight * cueIcon.rect.width / cueIcon.rect.height;
        candidateCue.style.height = config.cueHeight;
        root.Add(candidateCue);
        safe.Add(header);
        var top = new VisualElement(); top.AddToClassList("delivery-top");
        top.Add(Button(config.restart, "deliveryRestart", Restart));
        top.Add(Button(config.exit, "deliveryExit", Close));
        safe.Add(top);
        controls = combatHudCanvas.Q("deliveryControls");
        var stick = controls.Q("deliveryStick");
        stick.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (pointer.HasValue) return;
            pointer = evt.pointerId; stick.CapturePointer(evt.pointerId); MoveStick(stick.WorldToLocal(evt.position), stick);
        });
        stick.RegisterCallback<PointerMoveEvent>(evt => { if (pointer == evt.pointerId) MoveStick(stick.WorldToLocal(evt.position), stick); });
        stick.RegisterCallback<PointerUpEvent>(evt => { if (pointer != evt.pointerId) return; stick.ReleasePointer(evt.pointerId); pointer = null; movement = Vector2.zero; });
        stick.RegisterCallback<PointerCaptureOutEvent>(_ => { pointer = null; movement = Vector2.zero; });
        var attack = controls.Q<Button>("deliveryAttack");
        attack.text = config.attack;
        BindAttackPress(attack);
        dodge = controls.Q<Button>("deliveryDodge");
        dodge.text = config.dodge;
        dodge.clicked += () => Command(DeliveryAction.Dodge);
        special = controls.Q<Button>("deliverySpecial");
        special.text = config.intercept;
        special.clickable = null;
        special.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (evt.button != 0 || specialPointer.HasValue) return;
            specialPointer = evt.pointerId;
            special.CapturePointer(evt.pointerId);
            PressSpecial();
            evt.StopPropagation();
        });
        special.RegisterCallback<PointerUpEvent>(evt =>
        {
            if (evt.button != 0 || specialPointer != evt.pointerId) return;
            ReleaseSpecialPointer(evt.pointerId);
            evt.StopPropagation();
        });
        special.RegisterCallback<PointerCancelEvent>(evt => ReleaseSpecialPointer(evt.pointerId));
        special.RegisterCallback<PointerCaptureOutEvent>(evt => ReleaseSpecialPointer(evt.pointerId));
        continueButton = Button(config.continueLabel, "deliveryContinue", () => { if (SealProduct != null) ConfirmSealProduct(); else if (ChapterStage != null) ConfirmChapterStage(); else if (SealChallenge != null) ConfirmSealChallenge(); else if (Bakery != null) CompleteBakery(); else Run.Deliver(); Render(); });
        continueButton.AddToClassList("delivery-continue"); safe.Add(continueButton);
        BuildWorld(patrol);
        InitializeLemMotion();
        BuildHitFeedback();
        if (SealProduct != null) BuildSealProduct();
        if (SealChallenge != null) BuildSealChallenge();
        if (Warehouse != null) BuildWarehouse();
        if (Bakery != null) BuildBakeryTutorial();
        if(RecoverySession!=null)BuildRecoveryProduct();
        if (ChapterStage != null) BuildChapterStage();
        BuildApprovedCombatUi();
        InitializeCombatPresentation96();
        Render();
    }

    private Button Button(string text, string name, Action action) => new(action) { text = text, name = name };
    private void MoveStick(Vector2 point, VisualElement stick)
    {
        Vector2 center = new(stick.resolvedStyle.width * .5f, stick.resolvedStyle.height * .5f);
        Vector2 offset = Vector2.ClampMagnitude((point - center) / Mathf.Max(1, center.x), 1);
        movement = new Vector2(offset.x, -offset.y);
        if(approvedStickThumb!=null)approvedStickThumb.style.translate=new Translate(offset.x*center.x*.45f,offset.y*center.y*.45f);
    }

    private void Command(DeliveryAction action)
    {
        if(ApprovedInputBlocked)return;
        if (Run.NavigationOnly && action == DeliveryAction.Special) return;
        if (SealProduct != null && !AcceptSealProductInput()) return;
        if(RecoverySession!=null&&!AcceptRecoveryProductInput())return;
        if (ChapterStage != null && !AcceptChapterStageInput()) return;
        if (BakeryIntroBlocked) return;
        if (SealChallenge != null && !AcceptSealInput()) return;
        if (Bakery != null && BakeryGrowthBlocked) return;
        if (Bakery != null)
        {
            if (!Bakery.CanUseRoomActions || !ReferenceEquals(Run, Bakery.Run)) return;
            if (pendingInputs.Count == 0) pendingBakeryToken = Bakery.CurrentToken;
        }
        if (Warehouse != null)
        {
            if (!Warehouse.Region.EncounterActive) return;
            if (pendingInputs.Count == 0) pendingRegionToken = Warehouse.Region.CurrentToken;
        }
        pendingInputs.Add(new DeliveryInput(action, ++inputSequence, Run.Time, movement));
    }

    public void PressSpecial()
    {
        if(ApprovedInputBlocked)return;
        if (Run?.NavigationOnly == true) return;
        if (SealProduct != null && !AcceptSealProductInput()) return;
        if(RecoverySession!=null&&!AcceptRecoveryProductInput())return;
        if (ChapterStage != null && !AcceptChapterStageInput()) return;
        if (BakeryIntroBlocked) return;
        if (specialPressed) return;
        specialPressed = true;
        Command(DeliveryAction.Special);
    }

    private void ReleaseSpecialPointer(int pointerId)
    {
        if (specialPointer != pointerId) return;
        specialPointer = null;
        if (special.HasPointerCapture(pointerId)) special.ReleasePointer(pointerId);
        ReleaseSpecial();
    }

    public void ReleaseSpecial()
    {
        specialPressed = false;
        if (pendingInputs.Count == 0)
        {
            if (SealProduct != null) SealProduct.ReleaseSpecial(SealProduct.Token);
            else Run?.ReleaseSpecial();
        }
        if (Run != null && world != null) Render();
    }

    public void FlushInput()
    {
        BindCombatPresentation96();
        if(ApprovedInputBlocked){ClearAttackPress();ClearApprovedInput();return;}
        if(RecoverySession!=null){FlushRecoveryProductInput();return;}
        BindMailPresentation();
        if (!SealRetainsTerminalFeedback && !SealProductRetainsTerminalFeedback) SyncHitFeedback();
        if (SealProduct != null) { FlushSealProductInput(); return; }
        if (ChapterStage != null) { FlushChapterStageInput(); return; }
        if (SealChallenge != null) { FlushSealInput(); return; }
        if (Bakery != null && BakeryGrowthBlocked) { ClearWarehouseInput(); return; }
        if (Bakery != null) { FlushBakeryInput(); return; }
        if (CentralCombatInputBlocked) { ClearWarehouseInput(); return; }
        if (Warehouse != null)
        {
            Warehouse.Flush(pendingRegionToken, pendingInputs, movement, specialPressed);
            pendingInputs.Clear();
            SyncWarehouseRun();
            return;
        }
        Run.SetMovement(movement);
        Run.CommandBatch(pendingInputs);
        pendingInputs.Clear();
        if (!specialPressed) Run.ReleaseSpecial();
        Run.Tick(0, movement);
    }

    private void Update()
    {
        if (Run == null || repeatReceiptView != null) return;
#if UNITY_EDITOR || UNITY_STANDALONE
        if(Input.GetKeyDown(KeyCode.Escape))ApprovedEscape();
#endif
        if(approvedResumeGuard){ClearAttackPress();ClearApprovedInput();if(!BakeryIntroHeld())approvedResumeGuard=false;Render();return;}
        if(ApprovedInputBlocked){ClearAttackPress();ClearApprovedInput();Render();return;}
        if(RecoverySession!=null&&RecoveryProductBlocked){ClearWarehouseInput();Render();return;}
        if (ChapterStage != null && ChapterBlocked) { ClearChapterStageInput(); Render(); return; }
        if (Bakery != null && TickBakeryIntro(UnityEngine.Time.unscaledDeltaTime)) { Render(); return; }
        if (Bakery != null && BakeryGrowthBlocked) { ClearWarehouseInput(); Render(); return; }
        if (CentralCombatInputBlocked) { ClearWarehouseInput(); Render(); return; }
#if UNITY_EDITOR || UNITY_STANDALONE
        if (!pointer.HasValue) movement = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1);
        if (Input.GetKeyDown(KeyCode.J)) Command(DeliveryAction.Attack);
        if (Input.GetKeyDown(KeyCode.Space)) Command(DeliveryAction.Dodge);
        if (Input.GetKeyDown(KeyCode.K)) PressSpecial();
        if (Input.GetKeyUp(KeyCode.K)) ReleaseSpecial();
#endif
        FlushInput();
        float simulationDelta = SealProduct != null ? SealProductSimulationDelta() : SealChallenge != null ? SealSimulationDelta() : HitSimulationDelta();
        if (SealProduct != null) StepSealProduct(simulationDelta);
        else if(RecoverySession!=null)StepRecoveryProduct(simulationDelta);
        else if (ChapterStage != null) StepChapterStage(simulationDelta);
        else if (SealChallenge != null) StepSealChallenge(simulationDelta);
        else if (Bakery != null) StepBakeryTutorial(simulationDelta);
        else if (Warehouse != null) { Warehouse.Step(simulationDelta, movement); SyncWarehouseRun(); }
        else Run.Tick(simulationDelta, movement);
        Render();
    }

    public void Restart()
    {
        ClearAttackPress();
        walkSource = null;
        if (SealProduct != null) { RestartSealProduct(); return; }
        if(RecoverySession!=null){RestartRecoveryProduct();return;}
        if (ChapterStage != null) { RestartChapterStage(); return; }
        if (SealChallenge != null) { RestartSealChallenge(); return; }
        if (Bakery != null) { RestartBakeryProduct(); return; }
        if (Warehouse != null)
        {
            ClearWarehouseInput(); Warehouse.Restart(); Run = Warehouse.Run; Render(); return;
        }
        pendingInputs.Clear();
        specialPressed = false;
        if (specialPointer.HasValue) special.ReleasePointer(specialPointer.Value);
        specialPointer = null;
        var stick = root.Q("deliveryStick");
        if (pointer.HasValue && stick != null && stick.HasPointerCapture(pointer.Value)) stick.ReleasePointer(pointer.Value);
        pointer = null;
        movement = Vector2.zero;
        Run.Restart();
        Render();
    }

    public void Render()
    {
        SyncRecoveryProduct();
        SyncWarehouseRun();
        SyncBakeryRun();
        SyncChapterStageRun();
        BindMailPresentation();
        if (Run == null || world == null) return;
        BindCombatPresentation96();
        if (!SealRetainsTerminalFeedback && !SealProductRetainsTerminalFeedback) SyncHitFeedback();
        FitCombatHud08();
        var enemy = Run.Enemies.Find(value => value.Health > 0);
        status.text = string.Format(config.statusFormat, Run.Health, config.health, config.patrolName, enemy?.Health ?? 0, config.enemyHealth, enemy?.Guard ?? 0);
        if (Run.Enemies.Count > 1) status.text += " · " + string.Format(config.enemyCountFormat, Run.Enemies.FindAll(value => value.Health > 0).Count);
        var candidate = Run.AbsorbCandidate;
        RenderedCandidateId = candidate?.Id ?? 0;
        candidateCue.style.display = candidate == null ? DisplayStyle.None : DisplayStyle.Flex;
        candidateCue.userData = RenderedCandidateId;
        bool waitingRelease = Run.Envelope && !Run.Absorbing && (!Run.CanSpecial || specialPressed);
        envelope.text = Run.Absorbing ? config.absorbedHeld : waitingRelease ? config.releaseSpecial :
            Run.Envelope ? config.held : Run.Resending ? config.ResendProgressText : config.empty;
        message.text = Run.Message;
        objective.text = Run.State == DeliveryState.Failed ? config.defeat : Run.State == DeliveryState.Delivered ? config.victory : config.title;
        special.text = Run.Absorbing ? config.absorbLockedAction : waitingRelease ? config.releaseSpecialAction :
            Run.Envelope ? config.resend : Run.Resending ? config.ResendProgressText :
            candidate != null ? config.absorbReadyAction : config.intercept;
        special.SetEnabled(Run.State == DeliveryState.Battle);
        dodge.SetEnabled(Run.CanDodge);
        controls.style.display = Run.State == DeliveryState.Battle ? DisplayStyle.Flex : DisplayStyle.None;
        continueButton.style.display = Run.State == DeliveryState.Won ? DisplayStyle.Flex : DisplayStyle.None;
        UpdateWalk();
        PlayerSprite.sprite = RenderedWalkFrame >= 0 ? walkFrames[RenderedWalkFrame] : frames[Run.Step > 0 ? Run.Step - 1 : 0][Run.Step > 0 ? Run.Frame : 0];
        PlayerSprite.flipX = (Run.Step > 0 ? Run.AttackForward : Run.Forward).x < 0;
        PlayerSprite.transform.position = Ground(Run.PlayerPosition);
        PlayerSprite.transform.rotation = cameraTilt;
        PlayerSprite.transform.localScale = Vector3.one * PlayerVisualScale;
        ApplyApprovedLemPose();
        RenderAbsorption();
        PlayerSprite.color = Color.white;
        playerShadow.transform.position = Ground(Run.PlayerPosition) + Vector3.up * .008f;
        RenderEnemies(candidate);
        phaseLabel.text = Run.Absorbing ? config.absorbBusy : waitingRelease ? config.releaseSpecial :
            Run.AbsorbAvailable ? config.absorbReady :
            enemy?.Attack != null && enemy.Phase != DeliveryEnemyPhase.Rest ? enemy.Marked ? Run.Config.markedWarning : enemy.Profile?.warningText ?? Run.Config.normalWarning :
            Run.Envelope ? config.resendPreview : Run.Config.recoveryText;
        Vector2 resendLine = Run.Envelope && Run.CanSpecial && !specialPressed ? Run.ResendAimDisplacement() : Vector2.zero;
        resendPreview.enabled = resendLine != Vector2.zero;
        if (resendPreview.enabled)
        {
            var resend = Run.StoredAttack.Resend;
            resendPreview.transform.position = Ground(Run.PlayerPosition + resendLine * .5f) + Vector3.up * .02f;
            resendPreview.transform.rotation = Quaternion.Euler(90, 0, Mathf.Atan2(resendLine.y, resendLine.x) * Mathf.Rad2Deg);
            resendPreview.transform.localScale = new Vector3(resendLine.magnitude, resend.width * 2, 1);
        }
        PlayerSprite.sortingOrder = ActorSortingOrder(Run.PlayerPosition.y);
        ViewCamera.transform.SetPositionAndRotation(Ground(Run.PlayerPosition) + Vector3.up - cameraTilt * Vector3.forward * cameraFollowDistance, cameraTilt);
        PositionSignals();
        RenderProjectiles();
        RenderContactHits();
        if (Warehouse != null) RenderWarehouse();
        RenderNavigationHud();
        RenderFirstDeliveryGuide(candidate, waitingRelease);
        RenderEnvironment();
        QueueConnectedRoomPreparation();
        RenderHitFeedback();
        if (Bakery != null) RenderBakeryTutorial();
        RenderLemMotion();
        if (SealProduct != null) RenderSealProduct();
        if (SealChallenge != null) RenderSealChallenge();
        if (Bakery != null) RenderBakeryIntro();
        if (ChapterStage != null) RenderChapterStage();
        RenderMailPresentation();
        RenderEnemyLaunchBridges();
        RenderCombatPresentation96();
        RenderRecoveryProduct();
        if (productHealthFill != null)
            productHealthFill.style.width = Length.Percent(100f * Mathf.Clamp01((float)Run.Health / Run.Config.health));
        RenderApprovedCombatUi();
        RenderConfirmedRepeatReceipt();
    }

    private void RenderFirstDeliveryGuide(DeliveryAttackInstance candidate, bool waitingRelease)
    {
        if (Warehouse != null) return;
        bool active = Run.State == DeliveryState.Battle;
        bool locked = Run.Absorbing || waitingRelease || Run.Resending;
        bool held = Run.Envelope && !locked;
        bool ready = candidate != null && !locked && !held;
        special.EnableInClassList("delivery-first-ready", active && ready);
        special.EnableInClassList("delivery-first-held", active && held);
        special.EnableInClassList("delivery-first-locked", active && locked);

        DeliveryEnemy warningEnemy = Run.Enemies.Find(enemy => HasActiveWarning(enemy) && !enemy.Marked) ??
            Run.Enemies.Find(HasActiveWarning);
        bool warning = warningEnemy != null;
        var movementEnemy=Run.Enemies.Find(e=>e.Health>0&&e.Phase!=DeliveryEnemyPhase.Rest&&e.Attack?.Definition.IsMovement==true&&!e.Attack.Cancelled&&!e.Attack.Completed);
        bool danger = warning && !warningEnemy.Marked && !Run.Absorbing && !waitingRelease;
        bool purple = !locked && !held && !danger && (ready || warning && warningEnemy.Marked);
        phaseLabel.EnableInClassList("delivery-guide-purple", purple);
        phaseLabel.EnableInClassList("delivery-guide-danger", danger);
        phaseLabel.EnableInClassList("delivery-guide-held", !danger && (held || Run.Resending));
        phaseLabel.style.display = active && (locked || held || ready || warning || movementEnemy!=null) ? DisplayStyle.Flex : DisplayStyle.None;
        if (!active) return;
        if (Run.Absorbing) phaseLabel.text = config.absorbBusy;
        else if (waitingRelease) phaseLabel.text = config.releaseSpecial;
        else if (danger) phaseLabel.text = config.dangerSymbol + " " + (warningEnemy.Profile?.warningText ?? config.normalWarning);
        else if (Run.Resending) phaseLabel.text = config.ResendProgressText;
        else if (held) phaseLabel.text = config.resendPreview;
        else if (ready) phaseLabel.text = config.absorbReady;
        else if(movementEnemy!=null&&!purple)phaseLabel.text=movementEnemy.Profile.warningText;
        else if (purple)
        {
            string warningText = warningEnemy.Attack.Definition.kind == "projectile" ? mailSettings.projectileWarning : config.markedWarning;
            phaseLabel.text = config.markedSymbol + " " + warningText;
        }
    }

    private static bool HasActiveWarning(DeliveryEnemy enemy) =>
        enemy.Health > 0 && enemy.Attack != null && !enemy.Attack.Cancelled &&
        !enemy.Attack.Completed && !enemy.Attack.Definition.IsMovement && enemy.Phase != DeliveryEnemyPhase.Rest;

    private void RenderNavigationHud()
    {
        bool compact = Warehouse != null && Warehouse.Central == null && !unboundVerification && Warehouse.Region.Status == DeliveryRegionStatus.Exploring &&
            Warehouse.Region.CurrentRoomId == Warehouse.Definition.startRoomId && !Warehouse.Region.EncounterActive &&
            !Warehouse.ProgressBlocked;
        if (compact != navigationHudActive)
        {
            navigationHudActive = compact;
            hudHeader.EnableInClassList("delivery-navigation-header", compact);
            if (compact)
            {
                navigationVitals.Insert(0, status);
                navigationIdentity.Add(objective);
            }
            else
            {
                approvedObjective.Insert(approvedObjective.IndexOf(message), objective);
                hudHeader.Add(status);
            }
        }
        envelope.style.display = compact && !Run.Envelope && !Run.Absorbing && !Run.Resending
            ? DisplayStyle.None : DisplayStyle.Flex;
        if (!compact) return;

        var room = Warehouse.Definition.Room(Warehouse.Region.CurrentRoomId);
        status.text = string.Format(Warehouse.Settings.supplyCurrentFormat, Run.Health, Run.Config.health);
        navigationHealthFill.style.width = new Length(Mathf.Clamp01((float)Run.Health / Run.Config.health) * 100, LengthUnit.Percent);
        objective.text = Warehouse.EntryRoute.label + " · " + room.title;
        if (Warehouse.EntryKind == DeliveryProgressEntryKind.Verification && Warehouse.ProgressBinding is { } binding)
            phaseLabel.text += " · " + binding.Integration.Ui.verificationNote;
        if (Run.Envelope && !Run.Absorbing) envelope.text = config.held;
    }

    private void UpdateWalk()
    {
        bool eligible = Run.State == DeliveryState.Battle && Run.Step == 0 && !Run.Dodging && !Run.Absorbing && !Run.Resending;
        if (!ReferenceEquals(walkSource, Run) || Run.Time < walkTime)
        {
            approvedLemMoving = false;
            walkSource = Run; walkPosition = Run.PlayerPosition; walkTime = Run.Time; walkEligible = eligible;
            walkSpeedFraction = walkDistance = RenderedWalkPhase = 0; RenderedWalkFrame = -1; return;
        }
        if (!eligible)
        { approvedLemMoving = false; walkSpeedFraction = walkDistance = RenderedWalkPhase = 0; RenderedWalkFrame = -1; }
        else if (Run.Time > walkTime)
        {
            float distance = Vector2.Distance(walkPosition, Run.PlayerPosition);
            approvedLemMoving = distance > 0;
            if (walkEligible && distance > config.walk.minimumDistance)
            {
                walkSpeedFraction = distance / ((Run.Time - walkTime) * Run.Config.speed);
                walkDistance += distance;
                RenderedWalkPhase = walkDistance / Run.Config.speed % config.walk.duration;
                if (RenderedWalkPhase + .000001 >= config.walk.duration) RenderedWalkPhase = 0;
                RenderedWalkFrame = config.walk.Frame(RenderedWalkPhase);
            }
            else { walkSpeedFraction = walkDistance = RenderedWalkPhase = 0; RenderedWalkFrame = -1; }
        }
        walkPosition = Run.PlayerPosition; walkTime = Run.Time; walkEligible = eligible;
    }

    private void RenderContactHits()
    {
        var source = Run;
        if (Warehouse != null && Warehouse.Region.Status == DeliveryRegionStatus.Exploring &&
            Warehouse.Adapter.Battle?.State == DeliveryState.Won && Warehouse.Adapter.Token.Equals(Warehouse.Region.CurrentToken))
            source = Warehouse.Adapter.Battle;
        if (!ReferenceEquals(contactSource, source))
        {
            foreach (var visual in contactViews.Values) { visual.enabled = false; Destroy(visual.gameObject); }
            contactViews.Clear(); contactSource = source; contactTerminalStarted = -1;
        }
        double clock = source.Time;
        if (source.State == DeliveryState.Battle) contactTerminalStarted = -1;
        else
        {
            if (contactTerminalStarted < 0) contactTerminalStarted = Time.unscaledTimeAsDouble;
            clock += Time.unscaledTimeAsDouble - contactTerminalStarted;
        }
        var stale = new HashSet<long>(contactViews.Keys);
        var fx = source.Config.contactFx;
        foreach (var hit in source.ContactHits)
        {
            float alpha = fx.Alpha(clock - hit.At);
            if (alpha <= 0) continue;
            stale.Remove(hit.Id);
            if (!contactViews.TryGetValue(hit.Id, out var visual))
            {
                var enemy = source.Enemies.Find(value => value.Id == hit.TargetId);
                if (enemy == null) continue;
                Sprite sprite = LoadSprite(enemy.Profile?.sprite ?? source.Config.enemySprite);
                float scale = enemy.Profile?.scale ?? source.Config.enemyScale;
                bool flipped = enemy.Position.x > hit.Source.x;
                int order = 100 - Mathf.RoundToInt(hit.Target.y * 10);
                if (ReferenceEquals(source, Run) && enemies.TryGetValue(hit.TargetId, out var target))
                { sprite = target.body.sprite; scale = target.body.transform.localScale.x; flipped = target.body.flipX; order = target.body.sortingOrder; }
                visual = Sprite("Postmark contact " + hit.Id, contactSprite, order + fx.sortingOffset, true);
                visual.transform.position = ContactSurface(sprite, scale, flipped, hit, fx);
                visual.transform.localScale = Vector3.one * (fx.worldSize / contactSprite.bounds.size.x);
                visual.flipX = hit.Forward.x < 0;
                contactViews.Add(hit.Id, visual);
            }
            visual.color = new Color(1, 1, 1, alpha);
        }
        foreach (long id in stale) { contactViews[id].enabled = false; Destroy(contactViews[id].gameObject); contactViews.Remove(id); }
    }

    private Vector3 ContactSurface(Sprite sprite, float scale, bool flipped, DeliveryContactHit hit, DeliveryContactFx fx)
    {
        var surface = ContactRow(sprite, fx);
        float minX = flipped ? -surface.right.x : surface.left.x;
        float maxX = flipped ? -surface.left.x : surface.right.x;
        float inset = (maxX - minX) * fx.surfaceInsetRatio;
        float surfaceX = hit.Source.x <= hit.Target.x ? minX + inset : maxX - inset;
        return Ground(hit.Target) + cameraTilt * new Vector3(surfaceX * scale, surface.left.y * scale, 0)
            - ViewCamera.transform.forward * fx.depthOffset;
    }

    private (Vector2 left, Vector2 right) ContactRow(Sprite sprite, DeliveryContactFx fx)
    {
        var key = (sprite, fx.heightFraction, fx.surfaceAlphaThreshold);
        if (contactSurfaces.TryGetValue(key, out var cached)) return cached;
        var texture = sprite.texture;
        var temporary = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active;
        Texture2D readable = null;
        try
        {
            Graphics.Blit(texture, temporary); RenderTexture.active = temporary;
            readable = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
            readable.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0); readable.Apply();
            var pixels = readable.GetPixels32(); var rect = sprite.textureRect;
            int x0 = (int)rect.x, y0 = (int)rect.y, width = (int)rect.width, height = (int)rect.height;
            int minY = height, maxY = -1, threshold = Mathf.CeilToInt(fx.surfaceAlphaThreshold * byte.MaxValue);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    if (pixels[(y0 + y) * texture.width + x0 + x].a >= threshold) { minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y); break; }
            if (maxY < 0) throw new ArgumentException("Contact target has no visible alpha surface: " + sprite.name);
            int row = Mathf.RoundToInt(Mathf.Lerp(minY, maxY, fx.heightFraction)), minX = width, maxX = -1;
            for (int offset = 0; offset < height && maxX < 0; offset++)
                foreach (int y in new[] { row - offset, row + offset })
                {
                    if (y < minY || y > maxY) continue;
                    for (int x = 0; x < width; x++)
                        if (pixels[(y0 + y) * texture.width + x0 + x].a >= threshold) { minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); }
                    if (maxX >= 0) { row = y; break; }
                }
            Vector2 offsetPivot = sprite.textureRectOffset - sprite.pivot;
            var left = (new Vector2(minX + .5f, row + .5f) + offsetPivot) / sprite.pixelsPerUnit;
            var right = (new Vector2(maxX + .5f, row + .5f) + offsetPivot) / sprite.pixelsPerUnit;
            cached = (left, right); contactSurfaces.Add(key, cached); return cached;
        }
        finally
        {
            RenderTexture.active = previous;
            if (readable != null) Destroy(readable);
            RenderTexture.ReleaseTemporary(temporary);
        }
    }

    private void RenderEnemies(DeliveryAttackInstance candidate)
    {
        var stale = new List<int>(enemies.Keys);
        foreach (var enemy in Run.Enemies)
        {
            stale.Remove(enemy.Id);
            if (!enemies.TryGetValue(enemy.Id, out var visual))
            {
                visual = RentEnemyPresentation(enemy.Id);
                enemies.Add(enemy.Id, visual);
            }
            string spriteKey = WarningPose(enemy)?.sprite ?? enemy.Profile?.sprite ?? Run.Config.enemySprite;
            var actorSprite = spriteKey == config.enemySprite ? patrolSprite : LoadSprite(spriteKey);
            bool lockedFacing=enemy.Attack!=null&&!enemy.Attack.Cancelled&&!enemy.Attack.Completed&&enemy.Phase!=DeliveryEnemyPhase.Rest;
            bool flipped = lockedFacing ? enemy.AttackDirection.x < 0 : enemy.Position.x > Run.PlayerPosition.x;
            var motion = EnemyMotion(enemy,flipped);
            visual.body.enabled = motion.Visible;visual.shadow.enabled = enemy.Health > 0;
            visual.body.sprite = EnemyMotionSprite(motion,actorSprite);
            visual.body.name = enemy.Profile?.id == "sealer" ? "Sealing machine" : spriteKey == config.enemySprite ? "Recovery patrol" : "Warehouse supervisor";
            visual.body.transform.localScale = Vector3.one * ((enemy.Profile?.scale ?? Run.Config.enemyScale)*motion.Scale);
            Vector2 shadowSize = enemy.Profile?.shadowSize ?? Run.Config.enemyShadowSize;
            visual.shadow.transform.localScale = new Vector3(shadowSize.x, shadowSize.y, 1);
            visual.body.transform.position = Ground(enemy.Position)+ViewCamera.transform.right*motion.Offset.x+ViewCamera.transform.up*motion.Offset.y;
            visual.body.flipX = motion.Mirror&&flipped;
            visual.body.color = enemy.Guard > 0 ? Color.white : new Color(1, .8f, .65f);
            visual.body.sortingOrder = ActorSortingOrder(enemy.Position.y);
            visual.shadow.transform.position = Ground(enemy.Position) + Vector3.up * .008f;
            var instance = enemy.Attack;
            bool moving = enemy.Health>0&&instance?.Definition.IsMovement==true&&!instance.Cancelled&&!instance.Completed&&enemy.Phase!=DeliveryEnemyPhase.Rest;
            bool active = !BakeryIntroBlocked && Run.State == DeliveryState.Battle && (HasActiveWarning(enemy)||moving);
            visual.warning.enabled = active;
            visual.signal.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
            if (!active) continue;
            var definition = instance.Definition;
            Vector2 line = enemy.ChargeTo - enemy.ChargeFrom;
            bool pulse = definition.kind == "pulse";
            visual.warning.name = pulse ? "Supervisor pulse warning" : "Charge warning";
            visual.warning.transform.position = Ground(pulse ? enemy.ChargeFrom : (enemy.ChargeFrom + enemy.ChargeTo) * .5f) + Vector3.up * .015f;
            visual.warning.transform.rotation = Quaternion.Euler(90, 0, pulse ? 0 : Mathf.Atan2(line.y, line.x) * Mathf.Rad2Deg);
            visual.warning.sprite = moving?groundSquare:pulse ? PulseSprite(definition.radius) : WarningSprite(line.magnitude, definition.width * 2, definition.absorbable);
            Vector2 size = visual.warning.sprite.bounds.size;
            visual.warning.transform.localScale = pulse ? new Vector3(definition.radius * 2 / size.x, definition.radius * 2 / size.y, 1) :
                new Vector3(line.magnitude / size.x, (moving?enemyMotionCatalog.movementCueWidth:definition.width*2) / size.y, 1);
            visual.warning.sortingOrder = definition.absorbable ? -50 : -49;
            visual.warning.color = moving?enemyMotionCatalog.movementCueColor:Color.white;
            visual.signal.userData = instance.Id;
            visual.signal.image = DeliveryUiKit.Art(moving?"icon-arrow-right":definition.absorbable ? "int076-materials-icon-envelope" : CombatHudArt + "icon-warning");
            visual.signal.EnableInClassList("delivery-signal-selected", candidate == instance);
        }
        foreach (int id in stale)
        {
            var visual = enemies[id];
            Destroy(visual.body.gameObject); Destroy(visual.shadow.gameObject); Destroy(visual.warning.gameObject);
            visual.signal.RemoveFromHierarchy(); enemies.Remove(id);
            ForgetEnemyMotion(id);
        }
    }

    private void PositionSignals()
    {
        Vector2 cue = ProjectSignal(Ground(Run.PlayerPosition) + Vector3.up * config.cueLift);
        Vector2 cueSize = new(config.cueHeight * candidateCue.sprite.rect.width / candidateCue.sprite.rect.height, config.cueHeight);
        candidateCue.style.left = cue.x - cueSize.x * .5f;
        candidateCue.style.top = cue.y - cueSize.y * .75f;
        foreach (var enemy in Run.Enemies)
        {
            var visual = enemies[enemy.Id];
            // Enemy images face the camera, so their overhead markers use the same image-plane up axis.
            float lift = WarningPose(enemy)?.signalLift ?? enemy.Profile?.signalLift ?? Run.Config.signalLift;
            Vector2 point = ProjectSignal(Ground(enemy.Position) + ViewCamera.transform.up * (lift + hitSettings.healthLift));
            if (!combatHudViewport.Contains(point))
            {
                visual.signal.style.display = DisplayStyle.None;
                continue;
            }
            float size = 66 * combatHudScale;
            visual.signal.style.width = size;
            visual.signal.style.height = size;
            visual.signal.style.left = point.x;
            visual.signal.style.top = point.y - (hitSettings.healthHeight + 29) * combatHudScale;
        }
    }

    private DeliveryWarningPose WarningPose(DeliveryEnemy enemy)
    {
        if (enemy.Health <= 0 || enemy.Phase != DeliveryEnemyPhase.Warning || enemy.Attack == null ||
            enemy.Attack.Cancelled || enemy.Attack.Completed || Run.Config.warningPoses == null) return null;
        return Array.Find(Run.Config.warningPoses, pose => pose.attackId == enemy.Attack.Definition.id);
    }

    private void RenderProjectiles()
    {
        var stale = new List<long>(projectileViews.Keys);
        foreach (var shot in Run.Projectiles)
        {
            if (!shot.Active || Run.State != DeliveryState.Battle) continue;
            stale.Remove(shot.Id);
            if (!projectileViews.TryGetValue(shot.Id, out var visual))
            {
                visual = Sprite("Sealer projectile", groundSquare, 150, true);
                projectileViews.Add(shot.Id, visual);
            }
            visual.transform.position = Ground(shot.Position) + Vector3.up * Run.Config.projectileHeight;
            visual.transform.localScale = new Vector3(Run.Config.projectileSize.x, Run.Config.projectileSize.y, 1);
            visual.color = Run.Config.projectileColor;
        }
        foreach (long id in stale) { Destroy(projectileViews[id].gameObject); projectileViews.Remove(id); }
    }

    private Sprite PulseSprite(float radius)
    {
        if (pulseSprites.TryGetValue(radius, out var cached)) return cached;
        int side = Mathf.Max(4, Mathf.CeilToInt(radius * 2 * config.warningPixelsPerUnit));
        var texture = new Texture2D(side, side, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color[side * side];
        float stroke = config.warningLineWidth, backing = config.warningBackingWidth;
        for (int y = 0; y < side; y++)
        for (int x = 0; x < side; x++)
        {
            float px = (x + .5f) / side * radius * 2 - radius;
            float py = (y + .5f) / side * radius * 2 - radius;
            float edge = radius - Mathf.Sqrt(px * px + py * py);
            if (edge < 0) { pixels[y * side + x] = Color.clear; continue; }
            float phase = Mathf.Repeat(px - py, config.warningStripeSpacing);
            float stripe = Mathf.Min(phase, config.warningStripeSpacing - phase);
            float distance = Mathf.Min(Mathf.Abs(edge - backing - stroke * .5f), stripe);
            pixels[y * side + x] = distance <= stroke * .5f ? config.ordinaryColor :
                distance <= stroke * .5f + backing ? config.warningBackingColor : Color.clear;
        }
        texture.SetPixels(pixels); texture.Apply(false, true);
        var sprite = UnityEngine.Sprite.Create(texture, new Rect(0, 0, side, side), new Vector2(.5f, .5f), config.warningPixelsPerUnit);
        pulseSprites.Add(radius, sprite); generatedWarningAssets.Add(sprite); generatedWarningAssets.Add(texture);
        return sprite;
    }

    private Sprite WarningSprite(float length, float width, bool absorbable)
    {
        var key = (length, width, absorbable);
        if (warningSprites.TryGetValue(key, out var existing)) return existing;
        int columns = Mathf.Clamp(Mathf.CeilToInt(length * config.warningPixelsPerUnit), 8, 2048);
        int rows = Mathf.Clamp(Mathf.CeilToInt(width * config.warningPixelsPerUnit), 8, 1024);
        var texture = new Texture2D(columns, rows, TextureFormat.RGBA32, false)
        { name = absorbable ? "Purple solid boundary" : "Red hatched danger", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color[columns * rows];
        float stroke = absorbable ? config.warningPurpleLineWidth : config.warningLineWidth;
        float backing = config.warningBackingWidth;
        Color color = absorbable ? config.markedColor : config.ordinaryColor;
        for (int y = 0; y < rows; y++)
        for (int x = 0; x < columns; x++)
        {
            float px = (x + .5f) / columns * length;
            float py = (y + .5f) / rows * width;
            float edge = Mathf.Min(px, length - px, py, width - py);
            float distance = Mathf.Abs(edge - backing - stroke * .5f);
            if (!absorbable)
            {
                float phase = Mathf.Repeat(px - py, config.warningStripeSpacing);
                float stripe = Mathf.Min(phase, config.warningStripeSpacing - phase);
                distance = Mathf.Min(distance, stripe);
            }
            pixels[y * columns + x] = distance <= stroke * .5f ? color :
                distance <= stroke * .5f + backing ? config.warningBackingColor : Color.clear;
        }
        texture.SetPixels(pixels); texture.Apply(false, true);
        var sprite = UnityEngine.Sprite.Create(texture, new Rect(0, 0, columns, rows), new Vector2(.5f, .5f), config.warningPixelsPerUnit);
        warningSprites.Add(key, sprite);
        generatedWarningAssets.Add(sprite); generatedWarningAssets.Add(texture);
        return sprite;
    }

    private void OnDestroy()
    {
        DisposeCombatPresentation96();
        DisposeBreakableScenery();
        DisposeCombatAudio();
        DisposeMailPresentation();
        DisposeSealProduct();
        DisposeBakeryIntro();
        DisposeLemMotion();
        foreach (var asset in generatedWarningAssets) if (asset != null) Destroy(asset);
    }

    private Sprite CreateShadowSprite()
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        { name = "Soft ground footprint", wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            Vector2 point = new((x + .5f) / size * 2 - 1, (y + .5f) / size * 2 - 1);
            pixels[y * size + x] = new Color(1, 1, 1, Mathf.Clamp01((1 - point.sqrMagnitude) * 4));
        }
        texture.SetPixels(pixels); texture.Apply(false, true);
        var sprite = UnityEngine.Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        generatedWarningAssets.Add(sprite); generatedWarningAssets.Add(texture);
        return sprite;
    }

    private Vector2 ProjectSignal(Vector3 position)
    {
        // Viewport and panel coordinates also agree when the camera renders to a test texture.
        Vector3 point = ViewCamera.WorldToViewportPoint(position);
        Rect panel = root.panel.visualTree.worldBound;
        return root.WorldToLocal(new Vector2(panel.xMin + point.x * panel.width, panel.yMin + (1 - point.y) * panel.height));
    }

    private void RenderAbsorption()
    {
        if (!Run.Flipping)
        {
            absorbMail.enabled = false;
            return;
        }

        float progress = Run.AbsorbProgress;
        float elapsed = progress * config.absorbFlipSeconds;
        Vector3 lift = Vector3.up * (Mathf.Sin(progress * Mathf.PI) * config.absorbHeight);
        if (config.absorbArt is { } art)
        {
            int pose = FrameAt(art.poseStarts, elapsed);
            PlayerSprite.sprite = absorbPoses[pose];
            if (!art.heightBaked) PlayerSprite.transform.position += lift;

            absorbMail.enabled = elapsed < art.intakeDuration;
            if (!absorbMail.enabled) return;

            Sprite sprite = PlayerSprite.sprite;
            Vector2 pixels = Vector2.Scale(art.slotAnchors[pose], sprite.rect.size) - sprite.pivot;
            if (PlayerSprite.flipX) pixels.x = -pixels.x;
            absorbMail.transform.position = PlayerSprite.transform.TransformPoint(pixels / sprite.pixelsPerUnit);
            absorbMail.flipX = PlayerSprite.flipX;
            absorbMail.sprite = intakeFrames[FrameAt(art.intakeStarts, elapsed)];
            return;
        }

        var transform = PlayerSprite.transform;
        Vector3 center = frames[0][0].bounds.center * PlayerVisualScale;
        Vector3 liftedCenter = transform.position + transform.rotation * center + lift;
        float spin = (Run.Forward.x < 0 ? 1 : -1) * 360 * progress;
        transform.rotation *= Quaternion.Euler(0, 0, spin);
        transform.position = liftedCenter - transform.rotation * center;

        absorbMail.enabled = elapsed < config.absorbMailSeconds;
        if (!absorbMail.enabled) return;

        Vector3 from = Ground(Run.AbsorbOrigin) + Vector3.up * (config.absorbMailHeight * .5f);
        Vector3 slot = transform.position + Vector3.up * config.absorbMailHeight;
        absorbMail.transform.position = Vector3.Lerp(from, slot, elapsed / config.absorbMailSeconds);
    }

    private static int FrameAt(float[] starts, float elapsed)
    {
        int index = Array.BinarySearch(starts, elapsed);
        return index >= 0 ? index : ~index - 1;
    }

    private static Sprite LoadSprite(string resource)
    {
        var sprite = Resources.Load<Sprite>(resource);
        if (sprite == null) throw new ArgumentException($"Missing delivery sprite: {resource}");
        return sprite;
    }

    private void BuildWorld(Sprite patrol)
    {
        patrolSprite = patrol;
        world = new GameObject("Delivery world").transform; world.SetParent(transform, false);
        previousCamera = Camera.main;
        previousCameraEnabled = previousCamera != null && previousCamera.enabled;
        if (previousCamera != null) previousCamera.enabled = false;
        ViewCamera = new GameObject("Delivery camera").AddComponent<Camera>();
        ViewCamera.transform.SetParent(world, false);
        ViewCamera.clearFlags = CameraClearFlags.SolidColor;
        ViewCamera.backgroundColor = config.backgroundColor;
        ViewCamera.fieldOfView = cameraFieldOfView;
        ViewCamera.nearClipPlane = .05f;
        ViewCamera.farClipPlane = 100;
        var square = UnityEngine.Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 2, 2), new Vector2(.5f, .5f), 2);
        shadowSprite = CreateShadowSprite();
        var floor = Sprite("Delivery floor", square, -100, false);
        environmentBaseFloor = floor;
        floor.transform.rotation = Quaternion.Euler(90, 0, 0);
        floor.transform.localScale = new Vector3(config.arena.x * 2, config.arena.y * 2, 1);
        floor.color = config.floorColor;
        PlayerSprite = Sprite("Lem", frames[0][0], 100, true);
        PlayerSprite.transform.localScale = Vector3.one * PlayerVisualScale;
        groundSquare = square;
        resendPreview = Sprite("Resend direction", square, -40, false);
        resendPreview.color = config.previewColor;
        absorbMail = Sprite("Absorbed instruction", square, 300, true);
        absorbMail.transform.localScale = config.absorbArt == null
            ? new Vector3(config.absorbMailSize.x, config.absorbMailSize.y, 1)
            : Vector3.one * config.absorbArt.intakeScale;
        absorbMail.color = config.absorbArt == null ? config.absorbMailColor : Color.white;
        playerShadow = Shadow("Lem shadow", shadowSprite);
        for (int side = -1; side <= 1; side += 2)
        {
            var edge = Sprite("Lane edge", square, -90, false);
            environmentLaneEdges.Add(edge);
            edge.transform.rotation = Quaternion.Euler(90, 0, 0);
            edge.transform.position = new Vector3(side * config.arena.x, .01f, 0);
            edge.transform.localScale = new Vector3(.08f, config.arena.y * 2, 1);
            edge.color = new Color(.75f, .67f, .4f);
        }
    }

    private SpriteRenderer Shadow(string name, Sprite sprite)
    {
        var renderer = Sprite(name, sprite, -60, false);
        renderer.transform.rotation = Quaternion.Euler(90, 0, 0);
        renderer.transform.localScale = new Vector3(.6f, .25f, 1);
        renderer.color = config.shadowColor;
        return renderer;
    }

    private SpriteRenderer Sprite(string name, Sprite sprite, int order, bool billboard)
    {
        var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
        renderer.transform.SetParent(world, false); renderer.sprite = sprite; renderer.sortingOrder = order;
        if (billboard) renderer.transform.rotation = cameraTilt;
        return renderer;
    }

    private static int ActorSortingOrder(float groundDepth) => 100 - Mathf.RoundToInt(groundDepth * 10);

    private static Vector3 Ground(Vector2 position) => new(position.x, 0, position.y);
    public void Close()
    {
        if(RecoverySession!=null&&!TryLeaveRecoveryProduct()){Render();return;}
        if (SealProduct != null && !LeaveSealProduct()) { Render(); return; }
        if (ChapterStage != null && !LeaveChapterOwner()) { Render(); return; }
        if (Bakery != null && !LeaveBakeryProduct()) { Render(); return; }
        if (Warehouse != null && !Warehouse.Close()) { Render(); return; }
        Dispose(true);
    }

    private void Dispose(bool notify)
    {
        if (disposed) return;
        disposed = true;
        DisposeBreakableScenery();
        DisposeCombatAudio();
        DisposeRecoveryProduct();
        DisposeMailPresentation();
        DisposeChapterStage();
        DisposeBakeryIntro();
        DisposeSealProduct();
        DisposeSealChallenge();
        DisposeLemMotion();
        DisposeHitFeedback();
        enabled = false;
        Run?.Close();
        Bakery?.Close();
        Warehouse?.Close();
        if (previousCamera != null) previousCamera.enabled = previousCameraEnabled;
        if (original != null) original.style.display = originalDisplay;
        gameObject.SetActive(false);
        var callback = onClose;
        onClose = null;
        try { if (notify) callback?.Invoke(); }
        finally { Destroy(gameObject); }
    }
}

