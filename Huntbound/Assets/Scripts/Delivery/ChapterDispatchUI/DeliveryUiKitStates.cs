using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public static partial class DeliveryUiKit
{
    sealed class Plate { public Entry entry; }
    sealed class Masks { public Texture2D rim,shade;public int alphaOutside,fillOutside; }
    sealed class StateFrame { public VisualElement selected,focus,pressed,shade;public bool focused; }
    static readonly ConditionalWeakTable<VisualElement,Plate> plates=new();
    static readonly ConditionalWeakTable<VisualElement,StateFrame> stateFrames=new();
    static readonly Dictionary<Texture2D,Masks> maskCache=new();
    static Color StateColor(bool focus=false){if(!ColorUtility.TryParseHtmlString(focus?Data.focusColor:Data.selectedColor,out var value))throw new ArgumentException("Missing UI state color in UiKitV3/Catalog");return value;}
    static void RecordPlate(VisualElement element,Entry entry)
    {
        plates.GetValue(element,_=>new Plate()).entry=entry;
        if(stateFrames.TryGetValue(element,out var frame))RefreshFrame(element,frame);
    }
    static Masks Mask(Texture2D source)
    {
        if(maskCache.TryGetValue(source,out var cached))return cached;
        // Read a GPU copy once; source PNG/importer/readability/GUID remain unchanged.
        var previous=RenderTexture.active;var temporary=RenderTexture.GetTemporary(source.width,source.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
        var copy=new Texture2D(source.width,source.height,TextureFormat.RGBA32,false);
        Color32[] pixels;
        try{Graphics.Blit(source,temporary);RenderTexture.active=temporary;copy.ReadPixels(new Rect(0,0,source.width,source.height),0,0);copy.Apply();pixels=copy.GetPixels32();}
        finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(temporary);UnityEngine.Object.Destroy(copy);}
        if(Data.rimHigh<=Data.rimLow)throw new ArgumentException("Invalid blank-plate rim thresholds");
        var rim=new Color32[pixels.Length];var shade=new Color32[pixels.Length];var result=new Masks();
        for(int i=0;i<pixels.Length;i++)
        {
            var p=pixels[i];float light=Mathf.Min(p.r,Mathf.Min(p.g,p.b))/255f;
            byte alpha=(byte)Mathf.RoundToInt(p.a*Mathf.SmoothStep(0,1,Mathf.InverseLerp(Data.rimLow,Data.rimHigh,light)));
            rim[i]=new Color32(255,255,255,alpha);shade[i]=new Color32(0,0,0,p.a);
            if(alpha>p.a||shade[i].a>p.a)result.alphaOutside++;
            if(light<=Data.rimLow&&alpha!=0)result.fillOutside++;
        }
        Texture2D Create(string suffix,Color32[] values){var t=new Texture2D(source.width,source.height,TextureFormat.RGBA32,false){name=source.name+suffix,filterMode=source.filterMode,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};t.SetPixels32(values);t.Apply(false,false);return t;}
        result.rim=Create("-state-rim",rim);result.shade=Create("-state-shade",shade);maskCache.Add(source,result);return result;
    }
    static VisualElement Layer(VisualElement parent,string name)
    {
        var layer=new VisualElement{name=name,pickingMode=PickingMode.Ignore};layer.AddToClassList("approved-state-art");
        layer.style.position=Position.Absolute;layer.style.left=layer.style.right=layer.style.top=layer.style.bottom=0;layer.style.opacity=0;
        parent.Add(layer);return layer;
    }
    static StateFrame Frame(VisualElement element)
    {
        return stateFrames.GetValue(element,e=>
        {
            var f=new StateFrame{shade=Layer(e,"approvedPressedArt"),focus=Layer(e,"approvedFocusArt"),selected=Layer(e,"approvedSelectionArt"),pressed=Layer(e,"approvedPressedRim")};
            f.focus.style.unityBackgroundImageTintColor=StateColor(true);f.selected.style.unityBackgroundImageTintColor=f.pressed.style.unityBackgroundImageTintColor=StateColor();
            e.RegisterCallback<FocusInEvent>(evt=>{if(ReferenceEquals(evt.target,e)){f.focused=true;f.focus.style.opacity=.85f;}});
            e.RegisterCallback<FocusOutEvent>(evt=>{if(ReferenceEquals(evt.target,e)){f.focused=false;f.focus.style.opacity=0;}});
            e.RegisterCallback<GeometryChangedEvent>(_=>RefreshFrame(e,f));
            RefreshFrame(e,f);return f;
        });
    }
    static void Match(VisualElement layer,Entry entry,Texture2D texture)
    {
        layer.style.backgroundImage=texture;
        SetSlices(layer,entry.left,entry.top,entry.right,entry.bottom);
        layer.style.backgroundSize=entry.fixedAspect?new BackgroundSize(BackgroundSizeType.Contain):new BackgroundSize(Length.Percent(100),Length.Percent(100));
        if(layer.parent.ClassListContains("preview-art"))
        {
            var authored=layer.parent.resolvedStyle;
            SetSlices(layer,authored.unitySliceLeft,authored.unitySliceTop,authored.unitySliceRight,authored.unitySliceBottom);
            layer.style.unitySliceScale=authored.unitySliceScale;
            layer.style.backgroundSize=authored.backgroundSize;
        }
        layer.style.backgroundPositionX=layer.parent.resolvedStyle.backgroundPositionX;layer.style.backgroundPositionY=layer.parent.resolvedStyle.backgroundPositionY;
        layer.style.display=DisplayStyle.Flex;
    }
    static void RefreshFrame(VisualElement element,StateFrame frame)
    {
        if(!plates.TryGetValue(element,out var plate)){foreach(var layer in new[]{frame.shade,frame.focus,frame.selected,frame.pressed})layer.style.display=DisplayStyle.None;return;}
        var entry=plate.entry;
        SetFrameLayer(frame.shade,entry,entry.pressed,true);
        SetFrameLayer(frame.pressed,entry,entry.pressed);
        SetFrameLayer(frame.focus,entry,entry.focus);
        SetFrameLayer(frame.selected,entry,entry.selected);
    }
    static void SetFrameLayer(VisualElement layer,Entry entry,string variant,bool shade=false)
    {
        if(!string.IsNullOrEmpty(variant)){layer.style.display=DisplayStyle.None;return;}
        var masks=Mask(Art(entry.id));
        Match(layer,entry,shade?masks.shade:masks.rim);
    }
    public static void SetSelected(VisualElement element,bool selected)
    {
        element.EnableInClassList("approved-export-selected",selected);
        Frame(element).selected.style.opacity=selected?1:0;
    }
    public static void Pulse(VisualElement element)
    {
        if(!plates.TryGetValue(element,out var plate))return;
        var pulse=Layer(element,"approvedSuccessArt");Match(pulse,plate.entry,Mask(Art(plate.entry.id)).rim);pulse.style.unityBackgroundImageTintColor=StateColor();pulse.style.opacity=.9f;
        pulse.schedule.Execute(()=>pulse.RemoveFromHierarchy()).ExecuteLater(SuccessMilliseconds);
    }
    [Serializable] public sealed class StateMaskAudit { public string source;public int width,height,outsideAlphaPixels,interiorFillPixels; }
    public static StateMaskAudit[] InspectStateMasks()
    {var list=new List<StateMaskAudit>();foreach(var p in maskCache)list.Add(new StateMaskAudit{source=p.Key.name,width=p.Key.width,height=p.Key.height,outsideAlphaPixels=p.Value.alphaOutside,interiorFillPixels=p.Value.fillOutside});return list.ToArray();}
}
