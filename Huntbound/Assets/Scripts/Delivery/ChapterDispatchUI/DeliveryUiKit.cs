using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public static partial class DeliveryUiKit
{
    [Serializable] sealed class Entry
    {
        public string id,resource;
        public string pressed,focus,selected,selectedPressed,selectedFocus,disabled;
        public int width,height,left,top,right,bottom,alphaMaximum;
        public bool fixedAspect;
        public bool HasVariants => !string.IsNullOrEmpty(pressed) || !string.IsNullOrEmpty(focus) ||
            !string.IsNullOrEmpty(selected) || !string.IsNullOrEmpty(selectedPressed) ||
            !string.IsNullOrEmpty(selectedFocus) || !string.IsNullOrEmpty(disabled);
    }
    [Serializable] sealed class Catalog { public Entry[] assets; public int pressMs,releaseMs,modalMs,screenMs,successMs; public float pressScale,pressOpacity,rimLow,rimHigh;public string selectedColor,focusColor; }
    static Catalog catalog;
    static Dictionary<string,Entry> entries;
    static readonly Dictionary<string,Texture2D> textures=new();
    static readonly ConditionalWeakTable<Button,PressState> bindings=new();
    sealed class PressState { public int? pointer; public VisualElement overlay; }
    sealed class FadeState
    {
        public int version;public bool exiting,enabled;
        public UnityEngine.UIElements.Experimental.ValueAnimation<float> animation;
        public readonly Dictionary<VisualElement,PickingMode> children=new();
    }
    static readonly ConditionalWeakTable<VisualElement,FadeState> fades=new();
    public static int ScreenMilliseconds=>Data.screenMs;
    public static int ModalMilliseconds=>Data.modalMs;
    public static int SuccessMilliseconds=>Data.successMs;
    static bool IsTransitioning(VisualElement element)=>fades.TryGetValue(element,out var state)&&state.animation?.isRunning==true;
    public static bool HasTransitions(VisualElement root)=>root!=null&&(IsTransitioning(root)||root.Query<VisualElement>().ToList().Any(IsTransitioning));
    static FadeState CancelFade(VisualElement element)
    {
        var state=fades.GetValue(element,_=>new FadeState());state.version++;
        var previous=state.animation;state.animation=null;previous?.Stop();
        element.style.transitionDuration=new List<TimeValue>{new TimeValue(0,TimeUnit.Millisecond)};
        return state;
    }
    // Visual transitions never postpone gameplay/storage decisions.
    public static void Enter(VisualElement element,bool modal=false)
    {
        if(element==null)return;
        var state=CancelFade(element);int version=state.version;
        if(state.exiting){element.SetEnabled(state.enabled);foreach(var p in state.children)p.Key.pickingMode=p.Value;state.children.Clear();state.exiting=false;}
        element.style.opacity=0;
        void Start()
        {
            if(version!=state.version||element.panel==null)return;
            state.animation=element.experimental.animation.Start(0f,1f,modal?Data.modalMs:Data.screenMs,(e,v)=>{if(version==state.version)e.style.opacity=v;});
            state.animation.onAnimationCompleted=()=>{if(version==state.version){element.style.opacity=1;state.animation=null;}};
        }
        if(element.panel!=null)Start();
        else {EventCallback<AttachToPanelEvent> attached=null;attached=e=>{element.UnregisterCallback(attached);Start();};element.RegisterCallback(attached);}
    }
    public static void Exit(VisualElement element,Action detach,bool modal=false)
    {
        if(element==null){detach?.Invoke();return;}
        if(fades.TryGetValue(element,out var existing)&&existing.exiting)return;
        float from=element.resolvedStyle.opacity;
        var state=CancelFade(element);int version=state.version;state.exiting=true;state.enabled=element.enabledSelf;
        var children=element.Query<VisualElement>().ToList();if(!children.Contains(element))children.Add(element);
        foreach(var child in children)
        {
            state.children[child]=child.pickingMode;child.pickingMode=PickingMode.Ignore;
            for(int pointer=0;pointer<32;pointer++)if(child.HasPointerCapture(pointer))child.ReleasePointer(pointer);
        }
        element.SetEnabled(false);
        void Complete(){if(version!=state.version)return;state.animation=null;element.style.opacity=0;detach?.Invoke();}
        if(element.panel==null){Complete();return;}
        state.animation=element.experimental.animation.Start(Mathf.Clamp01(from),0f,modal?Data.modalMs:Data.screenMs,(e,v)=>{if(version==state.version)e.style.opacity=v;});
        state.animation.onAnimationCompleted=Complete;
    }
    static Catalog Data => catalog??=JsonUtility.FromJson<Catalog>((Resources.Load<TextAsset>("Delivery/UiKitV3/Catalog")??throw new ArgumentException("Missing approved UI catalog.")).text);
    static Dictionary<string,Entry> Entries => entries ??= Data.assets.Concat(
        Resources.LoadAll<TextAsset>("Delivery/UiKitV3/UX029/Catalogs")
            .SelectMany(asset => JsonUtility.FromJson<Catalog>(asset.text).assets))
        .ToDictionary(entry => entry.id, StringComparer.Ordinal);

    static Entry AssetEntry(string id)
    {
        if(Entries.TryGetValue(id,out var entry))return entry;
        throw new ArgumentException("Unknown approved UI asset "+id);
    }

    public static Texture2D Art(string id)
    {
        if(textures.TryGetValue(id,out var value))return value;
        var entry=AssetEntry(id);
        var texture=Resources.Load<Texture2D>(entry.resource)??throw new ArgumentException("Missing approved UI texture "+id);
        if(texture.width!=entry.width||texture.height!=entry.height)throw new ArgumentException("Approved UI texture resized: "+id);
        textures[id]=texture;return texture;
    }
    public static void Apply(VisualElement element,string id)
    {
        if(element==null)throw new ArgumentNullException(nameof(element));
        var entry=AssetEntry(id);
        var texture=Art(entry.id);
        if(plates.TryGetValue(element,out var previous)&&previous.entry.HasVariants)
            element.RemoveFromClassList(previous.entry.id);
        element.EnableInClassList("approved-variant-art", entry.HasVariants);
        if(entry.HasVariants)
        {
            var variants=Resources.Load<StyleSheet>("Delivery/UiKitV3/UX029/Variants")??
                throw new ArgumentException("Missing UX-029 state stylesheet.");
            if(!element.styleSheets.Contains(variants))element.styleSheets.Add(variants);
            element.style.backgroundImage=StyleKeyword.Null;
            element.AddToClassList(entry.id);
        }
        else element.style.backgroundImage=texture;
        // Authoring documents own their image geometry. Runtime still selects real
        // state/data artwork, but must not silently replace the edited fit/slices.
        if(!element.ClassListContains("preview-art"))
        {
            SetSlices(element,entry.left,entry.top,entry.right,entry.bottom);
            if(entry.fixedAspect)element.style.backgroundSize=new BackgroundSize(BackgroundSizeType.Contain);
            else element.style.backgroundSize=new BackgroundSize(Length.Percent(100),Length.Percent(100));
        }
        element.AddToClassList("approved-art");
        element.style.backgroundColor=Color.clear;
        element.style.borderLeftWidth=element.style.borderRightWidth=element.style.borderTopWidth=element.style.borderBottomWidth=0;
        RecordPlate(element,entry);
    }
    internal static void SetSlices(VisualElement element, int left, int top, int right, int bottom)
    {
        element.style.unitySliceLeft = left;
        element.style.unitySliceTop = top;
        element.style.unitySliceRight = right;
        element.style.unitySliceBottom = bottom;
        element.style.unitySliceScale = 1;
    }
    public static Image Image(string id,string name=null)=>new Image{image=Art(id),name=name,scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
    public static void Style(VisualElement root)
    {
        var style=Resources.Load<StyleSheet>("Delivery/UiKitV3/ApprovedUi")??throw new ArgumentException("Missing approved UI style.");
        if(!root.styleSheets.Contains(style))root.styleSheets.Add(style);
    }
    public static void Bind(Button button,bool combat=false)
    {
        if(button==null||bindings.TryGetValue(button,out _))return;
        var state=new PressState();bindings.Add(button,state);
        var frame=Frame(button);var overlay=frame.shade;state.overlay=overlay;
        void Paint(bool pressed)
        {
            overlay.style.transitionDuration=new List<TimeValue>{new TimeValue(pressed?Data.pressMs:Data.releaseMs,TimeUnit.Millisecond)};
            overlay.style.opacity=pressed?Data.pressOpacity:0;
            frame.pressed.style.transitionDuration=new List<TimeValue>{new TimeValue(pressed?Data.pressMs:Data.releaseMs,TimeUnit.Millisecond)};
            frame.pressed.style.opacity=pressed?1:0;
            foreach(var art in button.Query<VisualElement>().ToList().Where(e=>e is Image||e.ClassListContains("story-card-image")))
            {
                art.style.transitionProperty=new List<StylePropertyName>{new StylePropertyName("scale")};
                art.style.transitionDuration=new List<TimeValue>{new TimeValue(pressed?Data.pressMs:Data.releaseMs,TimeUnit.Millisecond)};
                art.style.scale=new Scale(new Vector3(pressed?Data.pressScale:1,pressed?Data.pressScale:1,1));
            }
            button.EnableInClassList("approved-pressed",pressed);
        }
        void Clear(){state.pointer=null;Paint(false);}
        button.RegisterCallback<PointerDownEvent>(e=>{if(!button.enabledInHierarchy)return;state.pointer=e.pointerId;Paint(true);},TrickleDown.TrickleDown);
        button.RegisterCallback<PointerMoveEvent>(e=>{if(state.pointer==e.pointerId&&!button.worldBound.Contains(new Vector2(e.position.x,e.position.y)))Paint(false);},TrickleDown.TrickleDown);
        button.RegisterCallback<PointerUpEvent>(e=>{if(state.pointer==e.pointerId)Clear();},TrickleDown.TrickleDown);
        button.RegisterCallback<PointerCancelEvent>(_=>Clear());button.RegisterCallback<PointerCaptureOutEvent>(_=>Clear());button.RegisterCallback<DetachFromPanelEvent>(_=>Clear());
        button.AddToClassList("approved-interactive");
    }
}
