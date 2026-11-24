using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class ChapterDispatchScreen
{
    readonly Dictionary<ChapterDispatchMode,Vector2> modeOffsets=new();
    int dragPointer=-1,suppressThroughFrame=-1;
    Vector2 dragStart,dragOffset;
    bool dragging;
    bool SuppressDraggedClick=>Time.frameCount<=suppressThroughFrame;

    void InitializeNavigation()
    {
        if(skin.storyDragThreshold<=0)throw new ArgumentException("Missing chapter story drag threshold.");
        var offers=Root.Q<ScrollView>("chapterOffers");
        var viewport=offers.contentViewport;
        Root.RegisterCallback<PointerDownEvent>(e=>
        {
            if(offers.mode!=ScrollViewMode.Horizontal||
                (e.pointerType!=UnityEngine.UIElements.PointerType.mouse&&e.pointerType!=UnityEngine.UIElements.PointerType.touch)||
                e.button!=0||!viewport.worldBound.Contains(new Vector2(e.position.x,e.position.y)))return;
            dragPointer=e.pointerId;dragStart=new Vector2(e.position.x,e.position.y);dragOffset=offers.scrollOffset;dragging=false;
        },TrickleDown.TrickleDown);
        Root.RegisterCallback<PointerMoveEvent>(StoryDragMove,TrickleDown.TrickleDown);
        Root.RegisterCallback<PointerUpEvent>(StoryDragUp,TrickleDown.TrickleDown);
        Root.RegisterCallback<PointerCancelEvent>(StoryDragCancel,TrickleDown.TrickleDown);
        RegisterStoryGestureTarget(viewport);
        viewport.RegisterCallback<WheelEvent>(e=>
        {
            if(offers.mode!=ScrollViewMode.Horizontal||offers.horizontalScroller.highValue<=0)return;
            float delta=Mathf.Abs(e.delta.x)>.01f?e.delta.x:e.delta.y;
            offers.scrollOffset=new Vector2(Mathf.Clamp(offers.scrollOffset.x+delta*offers.mouseWheelScrollSize,offers.horizontalScroller.lowValue,offers.horizontalScroller.highValue),0);
            e.StopPropagation();
        },TrickleDown.TrickleDown);
    }
    void RegisterStoryGestureTarget(VisualElement element)
    {
        // Captured pointer events can dispatch directly to the capture target.
        element.RegisterCallback<PointerMoveEvent>(StoryDragMove);
        element.RegisterCallback<PointerUpEvent>(StoryDragUp);
        element.RegisterCallback<PointerCancelEvent>(StoryDragCancel);
    }
    void StoryDragMove(PointerMoveEvent e)
    {
        if(e.pointerId!=dragPointer||(e.pointerType==UnityEngine.UIElements.PointerType.mouse&&(e.pressedButtons&1)==0))return;
        var offers=Root.Q<ScrollView>("chapterOffers");var delta=new Vector2(e.position.x,e.position.y)-dragStart;
        if(!dragging)
        {
            if(Mathf.Abs(delta.x)<skin.storyDragThreshold||Mathf.Abs(delta.x)<=Mathf.Abs(delta.y))return;
            dragging=true;offers.contentViewport.CapturePointer(e.pointerId);
        }
        offers.scrollOffset=new Vector2(Mathf.Clamp(dragOffset.x-delta.x,offers.horizontalScroller.lowValue,offers.horizontalScroller.highValue),0);
        suppressThroughFrame=Time.frameCount+1;e.StopPropagation();
    }
    void StoryDragUp(PointerUpEvent e)
    {
        if(e.pointerId!=dragPointer)return;
        bool wasDragging=dragging;dragPointer=-1;dragging=false;
        if(!wasDragging)return;
        suppressThroughFrame=Time.frameCount+1;
        var viewport=Root.Q<ScrollView>("chapterOffers").contentViewport;
        if(viewport.HasPointerCapture(e.pointerId))viewport.ReleasePointer(e.pointerId);
        e.StopPropagation();
    }
    void StoryDragCancel(PointerCancelEvent e)
    {
        if(e.pointerId!=dragPointer)return;
        dragPointer=-1;dragging=false;
        var viewport=Root.Q<ScrollView>("chapterOffers").contentViewport;
        if(viewport.HasPointerCapture(e.pointerId))viewport.ReleasePointer(e.pointerId);
    }
    void RestoreOfferScroll(int version, bool reveal)
    {
        if(settlement)return;
        var offers=Root.Q<ScrollView>("chapterOffers");
        Vector2 desired=modeOffsets.TryGetValue(mode,out var offset)?offset:Vector2.zero;
        offers.schedule.Execute(()=>
        {
            if(disposed||version!=layoutVersion||settlement)return;
            offers.scrollOffset=desired;
            var selected=offers.Q("chapterOffer-"+selectedId);
            if(reveal && selected!=null)offers.ScrollTo(selected);
        }).ExecuteLater(1);
    }
}
