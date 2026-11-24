using System;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    const string CombatHudArt = "int076-hud-";
    VisualElement combatHudCanvas;
    Rect combatHudViewport;
    float combatHudScale = 1;
    [Serializable] sealed class CombatHudPortraitMap { public CombatHudPortrait[] portraits; }
    [Serializable] sealed class CombatHudPortraitRect
    {
        public float x, y, width, height;
        public float xMax => x + width;
        public float yMax => y + height;
    }
    [Serializable] sealed class CombatHudPortrait
    {
        public string sourceSilhouetteId, sourceKind, resource, label;
        public CombatHudPortraitRect rectTopLeft;
        [NonSerialized] public Texture2D texture;
    }
    CombatHudPortraitMap combatHudPortraits;

    void BuildCombatHud08()
    {
        var layout = Resources.Load<VisualTreeAsset>("Delivery/UiBuilderLayouts/08-CombatHUD") ??
            throw new ArgumentException("Missing 08-CombatHUD UXML.");
        layout.CloneTree(safe);
        combatHudCanvas = safe.Q("deliveryCombatHud");
        combatHudCanvas.style.backgroundColor = Color.clear;
        combatHudCanvas.Q("previewWorld").style.display = DisplayStyle.None;
        var portraits = Resources.Load<TextAsset>("Delivery/CombatHudPortraits") ??
            throw new ArgumentException("Missing combat HUD portrait mappings.");
        combatHudPortraits = JsonUtility.FromJson<CombatHudPortraitMap>(portraits.text);
        if (combatHudPortraits?.portraits == null) throw new ArgumentException("Invalid combat HUD portrait mappings.");
        var keys = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
        foreach (var portrait in combatHudPortraits.portraits)
        {
            if (portrait == null || string.IsNullOrWhiteSpace(portrait.sourceSilhouetteId) ||
                (portrait.sourceKind != "dash" && portrait.sourceKind != "projectile") ||
                string.IsNullOrWhiteSpace(portrait.resource) || string.IsNullOrWhiteSpace(portrait.label) ||
                !keys.Add(portrait.sourceSilhouetteId + ":" + portrait.sourceKind))
                throw new ArgumentException("Invalid or duplicate combat HUD portrait.");
            portrait.texture = Resources.Load<Texture2D>(portrait.resource);
            var crop = portrait.rectTopLeft;
            if (portrait.texture == null || crop == null || !float.IsFinite(crop.x) || !float.IsFinite(crop.y) ||
                !float.IsFinite(crop.width) || !float.IsFinite(crop.height) || crop.x < 0 || crop.y < 0 ||
                crop.width <= 0 || crop.height <= 0 || crop.xMax > portrait.texture.width || crop.yMax > portrait.texture.height)
                throw new ArgumentException("Invalid combat HUD portrait crop.");
        }
        root.RegisterCallback<GeometryChangedEvent>(_ => FitCombatHud08());
    }

    void FitCombatHud08()
    {
        var size = root.layout.size;
        if (!(size.x > 0 && size.y > 0 && Screen.width > 0 && Screen.height > 0)) return;
        var area = Screen.safeArea;
        float x = size.x / Screen.width;
        float y = size.y / Screen.height;
        var viewport = new Rect(area.xMin * x, (Screen.height - area.yMax) * y, area.width * x, area.height * y);
        if (viewport == combatHudViewport || viewport.width <= 0 || viewport.height <= 0) return;
        combatHudViewport = viewport;
        safe.style.left = viewport.xMin;
        safe.style.right = size.x - viewport.xMax;
        safe.style.top = viewport.yMin;
        safe.style.bottom = size.y - viewport.yMax;
        if (combatHudCanvas == null) return;
        combatHudScale = Mathf.Min(viewport.width / 1920f, viewport.height / 1080f);
        combatHudCanvas.style.left = (viewport.width - 1920f * combatHudScale) * .5f;
        combatHudCanvas.style.top = (viewport.height - 1080f * combatHudScale) * .5f;
        combatHudCanvas.style.scale = new Scale(new Vector3(combatHudScale, combatHudScale, 1));
    }

    void RenderCombatHud08(bool intro)
    {
        combatHudCanvas.style.display = intro ? DisplayStyle.None : DisplayStyle.Flex;
        bool battle = Run.State == DeliveryState.Battle && !Run.NavigationOnly;
        var candidate = battle ? Run.AbsorbCandidate : null;
        var stored = Run.StoredAttack;
        bool resending = battle && Run.Resending;
        bool ready = battle && stored != null && Run.CanSpecial && !specialPressed && !Run.Absorbing && !resending;
        envelope.style.display = DisplayStyle.None;

        string skin = ready ? "special-ready" :
            Run.Absorbing || stored != null ? "special-wait" :
            candidate != null ? "special-candidate" : "secondary-round";
        if (approvedSpecialSkin != skin)
        {
            approvedSpecialSkin = skin;
            DeliveryUiKit.Apply(special, CombatHudArt + skin);
        }
        var portrait = stored == null ? null : Array.Find(combatHudPortraits.portraits,
            value => value.sourceSilhouetteId == stored.SourceSilhouetteId && value.sourceKind == stored.SourceKind);
        approvedSpecialIcon.image = portrait?.texture ?? DeliveryUiKit.Art(CombatHudArt + "icon-absorb");
        approvedSpecialIcon.uv = portrait == null ? new Rect(0, 0, 1, 1) : new Rect(
            portrait.rectTopLeft.x / portrait.texture.width,
            1 - portrait.rectTopLeft.yMax / portrait.texture.height,
            portrait.rectTopLeft.width / portrait.texture.width,
            portrait.rectTopLeft.height / portrait.texture.height);
        special.tooltip = portrait == null ? special.text : portrait.label + " · " + special.text;

        string stickState = ApprovedInputBlocked || !controls.enabledInHierarchy ? "disabled" :
            pointer.HasValue ? "pressed" : "normal";
        if (stickState != approvedStickSkin)
        {
            approvedStickSkin = stickState;
            DeliveryUiKit.Apply(approvedStick, CombatHudArt + "stick-base-" + stickState);
            approvedStickThumb.image = DeliveryUiKit.Art(CombatHudArt + "stick-thumb-" + stickState);
        }
        bool fighting = battle && !BakeryIntroBlocked && !CentralCombatInputBlocked &&
            (Bakery == null || !BakeryGrowthBlocked) && (Warehouse == null || !Warehouse.ProgressBlocked) &&
            (ChapterStage == null || ChapterStage.State == Delivery.ChapterStages.ChapterStageState.Fighting && !ChapterBlocked) &&
            (RecoverySession == null || RecoverySession.State == Delivery.RecoveryExpedition.RecoveryState.Fighting && !RecoveryProductBlocked) &&
            (SealProduct == null || SealProduct.State == DeliverySealChallengeState.Fighting && !sealProductSettlement.Blocked && string.IsNullOrEmpty(sealProductEntryError)) &&
            (SealChallenge == null || SealChallenge.State == DeliverySealChallengeState.Fighting);
        if (fighting) phaseLabel.style.display = DisplayStyle.None;
        // Mission prose is authored by these content adapters; raw Run.Message is transient combat feedback.
        bool missionCopy = ChapterStage != null || Bakery != null || Warehouse != null;
        message.style.display = fighting && !missionCopy ? DisplayStyle.None : DisplayStyle.Flex;
        phaseLabel.EnableInClassList("ux29-has-warning-icon", false);
        if (hitLayer != null) hitLayer.style.display = intro ? DisplayStyle.None : DisplayStyle.Flex;
    }
}
