using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    private static readonly ProfilerMarker PrepareRoomArt = new("Delivery.PrepareRoomArt");
    private static readonly ProfilerMarker PrepareRoomFog = new("Delivery.PrepareRoomFog");
    private readonly HashSet<string> requestedRooms = new(StringComparer.Ordinal);
    private readonly Queue<string> pendingRooms = new();
    private readonly Stack<EnemyPresentation> inactiveEnemyPresentations = new();
    private readonly Dictionary<DeliveryEnvironmentDefinition, Texture2D> preparedRoomFog = new();
    private Coroutine roomPreparation;
    private string preparedFromRoom;
    private bool SupportsRoomPreparation => ChapterStage != null || Bakery?.TraversalEnabled == true;

    private void QueueConnectedRoomPreparation()
    {
        if (!SupportsRoomPreparation || disposed) return;
        string current = ChapterStage?.RoomId ?? Bakery.CurrentRoomId;
        if (preparedFromRoom == current) return;
        preparedFromRoom = current;
        requestedRooms.Add(current);
        if (ChapterStage != null)
        {
            foreach (var door in ChapterStage.RoomDoors) QueueRoom(door.to);
        }
        else
        {
            foreach (var door in Bakery.RoomDoors) QueueRoom(door.to);
        }
        if (pendingRooms.Count != 0 && roomPreparation == null)
            roomPreparation = StartCoroutine(PrepareConnectedRooms());
    }

    private void QueueRoom(string roomId)
    {
        if (requestedRooms.Add(roomId)) pendingRooms.Enqueue(roomId);
    }

    private IEnumerator PrepareConnectedRooms()
    {
        while (pendingRooms.Count != 0)
        {
            yield return null;
            string roomId = pendingRooms.Dequeue();
            var chapterRoom = ChapterStage?.RoomForPresentation(roomId);
            var footprint = ChapterStage != null ? ChapterStage.RoomFootprint(roomId) : Bakery.RoomFootprint(roomId);
            string resource = footprint?.environment ?? chapterRoom?.environment;
            if (string.IsNullOrEmpty(resource)) continue;
            var layout = GetRoomEnvironment(resource, footprint != null);
            int enemyCount = chapterRoom != null ? chapterRoom.enemies.Length : Bakery.EnemyCountForRoom(roomId);
            while (inactiveEnemyPresentations.Count < enemyCount)
                inactiveEnemyPresentations.Push(CreateEnemyPresentation());

            var floorShader = footprint != null ? Resources.Load<Shader>(layout.floorShader) : null;
            bool needsFloorEdge = !environmentRoots.ContainsKey(layout) && floorShader != null &&
                floorShader.FindPropertyIndex("_FloorEdgeDistance") >= 0;
            var fogSettings = footprint == null || preparedRoomFog.ContainsKey(layout) ||
                string.IsNullOrEmpty(layout.heightFogResource) ? null : GetHeightFogSettings(layout.heightFogResource);

            // Prepare the footprint's lookup on the Unity thread before sharing the read-only shape.
            footprint?.Contains(Vector2.zero);
            Task<FloorEdgePixels> floor = needsFloorEdge ? Task.Run(() => CalculateFloorEdge(footprint)) : null;
            Task<Color[]> fog = fogSettings != null ?
                Task.Run(() => DeliveryHeightFogRenderer.CalculateFloorDistance(fogSettings, footprint)) : null;
            while (floor != null && !floor.IsCompleted) yield return null;
            using (PrepareRoomArt.Auto())
            {
                FloorEdgePixels? edge = floor != null ? floor.GetAwaiter().GetResult() : null;
                EnsureEnvironmentRoot(layout, footprint, edge);
                if (!string.IsNullOrEmpty(layout.breakCatalog) && !breakableRooms.ContainsKey(layout))
                    breakableRooms.Add(layout, LoadBreakableScenery(layout, footprint));
            }

            if (fog == null) continue;
            yield return null;
            while (!fog.IsCompleted) yield return null;
            using (PrepareRoomFog.Auto())
            {
                try
                {
                    var pixels = fog.GetAwaiter().GetResult();
                    if (preparedRoomFog.ContainsKey(layout)) continue;
                    var distance = DeliveryHeightFogRenderer.UploadFloorDistance(fogSettings.maskResolution, pixels);
                    preparedRoomFog.Add(layout, distance);
                    generatedWarningAssets.Add(distance);
                }
                catch (Exception error)
                {
                    Debug.LogWarning("Room fog could not be prepared: " + error.Message, this);
                }
            }
        }
        roomPreparation = null;
    }

    private EnemyPresentation CreateEnemyPresentation()
    {
        var visual = new EnemyPresentation
        {
            body = Sprite("Recovery patrol", patrolSprite, 100, true),
            shadow = Shadow("Patrol shadow", shadowSprite),
            warning = Sprite("Charge warning", groundSquare, -50, false),
            signal = new Image { pickingMode = PickingMode.Ignore }
        };
        visual.signal.AddToClassList("delivery-enemy-signal");
        SetEnemyPresentationActive(visual, false);
        return visual;
    }

    private EnemyPresentation RentEnemyPresentation(int enemyId)
    {
        var visual = inactiveEnemyPresentations.Count == 0 ? CreateEnemyPresentation() : inactiveEnemyPresentations.Pop();
        visual.signal.name = "deliveryEnemySignal-" + enemyId;
        visual.signal.userData = null;
        visual.signal.image = null;
        visual.signal.RemoveFromClassList("delivery-signal-selected");
        visual.signal.style.display = DisplayStyle.None;
        visual.signal.style.width = config.signalHeight;
        visual.signal.style.height = config.signalHeight;
        root.Add(visual.signal);
        SetEnemyPresentationActive(visual, true);
        return visual;
    }

    private void ReturnEnemyPresentation(EnemyPresentation visual)
    {
        visual.signal.RemoveFromHierarchy();
        if (SupportsRoomPreparation)
        {
            SetEnemyPresentationActive(visual, false);
            inactiveEnemyPresentations.Push(visual);
        }
        else
        {
            Destroy(visual.body.gameObject);
            Destroy(visual.shadow.gameObject);
            Destroy(visual.warning.gameObject);
        }
    }

    private static void SetEnemyPresentationActive(EnemyPresentation visual, bool active)
    {
        visual.body.gameObject.SetActive(active);
        visual.shadow.gameObject.SetActive(active);
        visual.warning.gameObject.SetActive(active);
    }
}
