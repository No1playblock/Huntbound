using System;
using System.Collections.Generic;
using UnityEngine;

// Presentation only: this sample never adds colliders or changes a region's travel bounds.
public sealed partial class DeliveryView
{
    private readonly List<DeliveryEnvironmentDefinition> environmentDefinitions = new();
    private readonly Dictionary<string, Sprite> environmentSprites = new();
    private readonly Dictionary<DeliveryEnvironmentDefinition, Transform> environmentRoots = new();
    private readonly Dictionary<string, DeliveryEnvironmentDefinition> walkEnvironmentLayouts = new();
    private string activeWalkEnvironment;
    private readonly List<SpriteRenderer> environmentLaneEdges = new();
    private SpriteRenderer environmentBaseFloor;

    private void PrepareEnvironment()
    {
        const string resource = "Delivery/Environment/EnvironmentLayouts";
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing environment layout: " + resource);
        var catalog = JsonUtility.FromJson<DeliveryEnvironmentCatalog>(asset.text);
        if (catalog == null || catalog.schema != 1 || catalog.layouts == null || catalog.layouts.Length == 0)
            throw new ArgumentException("Invalid environment catalog: " + resource);
        var resources = new HashSet<string>();
        var rooms = new HashSet<string>();
        var paths = Warehouse == null ? new[] { catalog.standaloneLayout } : catalog.layouts;
        foreach (string path in paths)
        {
            if (string.IsNullOrWhiteSpace(path) || !resources.Add(path)) throw new ArgumentException("Invalid environment layout reference: " + resource);
            var layoutAsset = Resources.Load<TextAsset>(path);
            if (layoutAsset == null) throw new ArgumentException("Missing environment layout: " + path);
            var definition = JsonUtility.FromJson<DeliveryEnvironmentDefinition>(layoutAsset.text);
            if (definition == null) throw new ArgumentException("Invalid environment layout: " + path);
            definition.Validate(path);
            if (definition.standalone != (Warehouse == null))
                throw new ArgumentException("Environment layout context mismatch: " + path);
            foreach (string room in definition.roomIds)
                if (!rooms.Add(room)) throw new ArgumentException("Duplicate environment room: " + room);
            environmentDefinitions.Add(definition);
            foreach (var placement in definition.placements)
                if (!environmentSprites.ContainsKey(placement.resource))
                    environmentSprites.Add(placement.resource, LoadSprite(placement.resource));
        }
    }

    private void RenderEnvironment()
    {
        RegisterWalkEnvironment();
        var definition = environmentDefinitions.Find(layout => Warehouse == null
            ? layout.standalone : Array.IndexOf(layout.roomIds, Warehouse.Region.CurrentRoomId) >= 0);
        var arena = Warehouse == null ? config.arena : Warehouse.Definition.arena;
        if (definition != null && arena != definition.arena)
            throw new ArgumentException("Environment layout arena does not match the delivery room.");
        if (definition != null) EnsureEnvironmentRoot(definition, config.walkFootprint);
        foreach (var pair in environmentRoots)
            if (pair.Value.gameObject.activeSelf != (pair.Key == definition))
                pair.Value.gameObject.SetActive(pair.Key == definition);
        ViewCamera.backgroundColor = definition != null && definition.backdropColor.a > 0 ? definition.backdropColor : config.backgroundColor;
        string bakeryRoom = Bakery?.CurrentRoomId;
        if (definition != null && environmentRoots.TryGetValue(definition, out var activeRoot))
        {
            // This dedicated root's children are created in placement order above.
            // Re-evaluate on every render: Bakery rooms reuse the same cached root.
            bool tiltScenery = definition.uprightPitch != 0 &&
                (definition.uprightPitchBakeryRooms == null || definition.uprightPitchBakeryRooms.Length == 0 ||
                 Array.IndexOf(definition.uprightPitchBakeryRooms, bakeryRoom) >= 0);
            for (int i = 0; i < definition.placements.Length; i++)
            {
                var placement = definition.placements[i];
                var visual = activeRoot.GetChild(i);
                if (definition.uprightPitch != 0 && placement.surface == "upright")
                {
                    var rotation = placement.Rotation(tiltScenery ? definition.uprightPitch : 0);
                    if (visual.localRotation != rotation) visual.localRotation = rotation;
                }
                visual.gameObject.SetActive(placement.IsVisibleInBakeryRoom(bakeryRoom));
            }
        }
        RenderBreakableScenery(definition);
        bool showLaneEdges = definition == null || !definition.hideDefaultLaneEdges &&
            (Bakery == null || definition.hideLaneEdgesInBakeryRooms == null ||
                Array.IndexOf(definition.hideLaneEdgesInBakeryRooms, bakeryRoom) < 0);
        foreach (var edge in environmentLaneEdges) edge.enabled = showLaneEdges;
        if (environmentBaseFloor != null) environmentBaseFloor.enabled = definition == null || definition.keepBaseFloor;
        RenderHeightFog(definition);
    }
    private void EnsureEnvironmentRoot(DeliveryEnvironmentDefinition definition, DeliveryWalkFootprint footprint, FloorEdgePixels? preparedEdge = null)
    {
        if (environmentRoots.ContainsKey(definition)) return;
        definition.AppendSceneryLayers();
        var environmentRoot = new GameObject(string.IsNullOrWhiteSpace(definition.rootName) ? "Delivery environment" : definition.rootName).transform;
        environmentRoot.SetParent(world, false);
        environmentRoot.gameObject.SetActive(false);
        foreach (var placement in definition.placements)
        {
            if (!environmentSprites.TryGetValue(placement.resource, out var sprite))
                environmentSprites.Add(placement.resource, sprite = LoadSprite(placement.resource));
            if (placement.cropSource)
            {
                var crop = placement.sourceRectTopLeft;
                string key = placement.resource + ":" + crop.x + ":" + crop.y + ":" + crop.width + ":" + crop.height;
                if (!environmentSprites.TryGetValue(key, out var cropped))
                {
                    if (crop.x + crop.width > sprite.texture.width || crop.y + crop.height > sprite.texture.height)
                        throw new ArgumentException("Environment crop outside texture: " + placement.id);
                    cropped = UnityEngine.Sprite.Create(sprite.texture,
                        new Rect(crop.x, sprite.texture.height - crop.y - crop.height, crop.width, crop.height),
                        new Vector2(.5f, 0), sprite.pixelsPerUnit);
                    environmentSprites.Add(key, cropped); generatedWarningAssets.Add(cropped);
                }
                sprite = cropped;
            }
            var renderer = Sprite("Environment " + placement.id, sprite, placement.sortingOrder, false);
            renderer.color = placement.tint;
            if (!string.IsNullOrEmpty(placement.alphaFadeShader) || !string.IsNullOrEmpty(placement.rootFadeShader))
            {
                bool rootFade = !string.IsNullOrEmpty(placement.rootFadeShader);
                string fadeShader = rootFade ? placement.rootFadeShader : placement.alphaFadeShader;
                var shader = Resources.Load<Shader>(fadeShader);
                if (shader == null) throw new ArgumentException("Missing environment fade shader: " + fadeShader);
                var material = new Material(shader);
                material.SetColor("_Tint", placement.tint);
                Vector2 range = rootFade ? placement.rootFadeRange : placement.fadeWorldX;
                material.SetVector(rootFade ? "_RootFadeRange" : "_FadeWorldX", new Vector4(range.x, range.y, 0, 0));
                renderer.sharedMaterial = material; generatedWarningAssets.Add(material);
            }
            renderer.transform.SetParent(environmentRoot, false);
            renderer.transform.localPosition = placement.position;
            renderer.transform.localScale = placement.scale;
            // Floor decals lie on XZ. Scenery starts on XY and can lean by layout.
            renderer.transform.localRotation = placement.Rotation();
            if (placement.surface == "upright")
                renderer.sortingOrder -= Mathf.RoundToInt(placement.position.z * definition.depthSortUnits);
            if (placement.tiled)
            {
                renderer.drawMode = SpriteDrawMode.Tiled;
                renderer.size = placement.size;
            }
        }
        if (footprint != null) BuildWalkFloor(definition, environmentRoot, footprint, preparedEdge);
        environmentRoots.Add(definition, environmentRoot);
    }

}

[Serializable]
public sealed class DeliveryEnvironmentDefinition
{
    public int schema;
    public string heightFogResource;
    public string breakCatalog;
    public string rootName;
    public bool standalone, keepBaseFloor, hideDefaultLaneEdges;
    public string[] sceneryLayers;
    public string[] roomIds;
    public string[] hideLaneEdgesInBakeryRooms;
    public string[] uprightPitchBakeryRooms;
    public float uprightPitch;
    // Optional presentation values; omitted fields preserve existing rooms.
    public float playerVisualScale = 1;
    public Color backdropColor;
    public string floorResource, floorShader;
    // Optional world-anchored four-texture presentation; no variants preserves the single tile.
    public string[] floorVariants;
    public int floorSeed;
    public float floorBlendScale = 1;
    public float floorMixSharpness = 1;
    public Vector2 floorTileWorld;
    public Color floorTint = Color.white;
    public float passageFadeLength;
    public string doorLampResource;
    public float doorLampScale, doorLampOffset;
    public Vector2 arena;
    public float depthSortUnits;
    public DeliveryEnvironmentPlacement[] placements;

    public void AppendSceneryLayers()
    {
        if (sceneryLayers == null || sceneryLayers.Length == 0) return;
        var composed = new List<DeliveryEnvironmentPlacement>(placements);
        foreach (var resource in sceneryLayers)
        {
            var asset = Resources.Load<TextAsset>(resource);
            var layer = asset == null ? null : JsonUtility.FromJson<DeliveryEnvironmentSceneryLayer>(asset.text);
            if (layer == null || layer.schema != schema || layer.placements == null || layer.placements.Length == 0)
                throw new ArgumentException("Invalid environment scenery layer: " + resource);
            composed.AddRange(layer.placements);
        }
        placements = composed.ToArray();
        Validate(rootName);
    }

    public void Validate(string resource)
    {
        if (schema != 1 || roomIds == null || (standalone ? roomIds.Length != 0 : roomIds.Length == 0) ||
            !float.IsFinite(arena.x) || !float.IsFinite(arena.y) || arena.x <= 0 || arena.y <= 0 ||
            !float.IsFinite(depthSortUnits) || depthSortUnits <= 0 || placements == null || placements.Length == 0 ||
            !float.IsFinite(uprightPitch) || Mathf.Abs(uprightPitch) >= 90 ||
            !float.IsFinite(playerVisualScale) || playerVisualScale <= 0)
            throw new ArgumentException("Invalid environment layout: " + resource);
        var rooms = new HashSet<string>();
        foreach (string room in roomIds)
            if (string.IsNullOrWhiteSpace(room) || !rooms.Add(room)) throw new ArgumentException("Invalid environment room: " + resource);
        ValidateRoomFilter(hideLaneEdgesInBakeryRooms, resource);
        ValidateRoomFilter(uprightPitchBakeryRooms, resource);
        ValidateRoomFilter(sceneryLayers, resource);
        if (floorVariants != null && floorVariants.Length != 0)
        {
            if (floorVariants.Length != 4 || !float.IsFinite(floorBlendScale) || floorBlendScale <= 0 || floorBlendScale > 32 ||
                !float.IsFinite(floorMixSharpness) || floorMixSharpness < 1 || floorMixSharpness > 8 ||
                floorSeed < -32768 || floorSeed > 32767)
                throw new ArgumentException("Invalid floor mixing settings: " + resource);
            var variants = new HashSet<string>(StringComparer.Ordinal);
            foreach (string variant in floorVariants)
                if (string.IsNullOrWhiteSpace(variant) || !variants.Add(variant))
                    throw new ArgumentException("Invalid floor variant reference: " + resource);
        }
        var ids = new HashSet<string>();
        foreach (var placement in placements)
        {
            if (placement == null || string.IsNullOrWhiteSpace(placement.id) || !ids.Add(placement.id) ||
                string.IsNullOrWhiteSpace(placement.resource) ||
                placement.surface != "ground" && placement.surface != "upright" && placement.surface != "front" ||
                !Finite(placement.position) || !Finite(placement.scale) || !float.IsFinite(placement.yaw) || placement.scale.x <= 0 || placement.scale.y <= 0 || placement.scale.z <= 0 ||
                placement.tiled && (placement.surface != "ground" || !float.IsFinite(placement.size.x) || !float.IsFinite(placement.size.y) || placement.size.x <= 0 || placement.size.y <= 0))
                throw new ArgumentException("Invalid environment placement in " + resource + ": " + placement?.id);
            ValidateRoomFilter(placement.bakeryRoomIds, resource + ": " + placement.id);
            ValidateRoomFilter(placement.hiddenInBakeryRooms, resource + ": " + placement.id);
            var crop = placement.sourceRectTopLeft;
            if (placement.cropSource && (crop == null || !float.IsFinite(crop.x) || !float.IsFinite(crop.y) || !float.IsFinite(crop.width) || !float.IsFinite(crop.height) || crop.x < 0 || crop.y < 0 || crop.width <= 0 || crop.height <= 0 || placement.tiled))
                throw new ArgumentException("Invalid environment sprite crop: " + placement.id);
            var tint = placement.tint;
            if (!string.IsNullOrEmpty(placement.alphaFadeShader) && (placement.surface != "ground" || !float.IsFinite(placement.fadeWorldX.x) || !float.IsFinite(placement.fadeWorldX.y) || placement.fadeWorldX.y <= placement.fadeWorldX.x))
                throw new ArgumentException("Invalid environment world fade: " + placement.id);
            if (!string.IsNullOrEmpty(placement.rootFadeShader) && (placement.surface != "upright" || placement.cropSource ||
                !string.IsNullOrEmpty(placement.alphaFadeShader) || !float.IsFinite(placement.rootFadeRange.x) ||
                !float.IsFinite(placement.rootFadeRange.y) || placement.rootFadeRange.x < 0 || placement.rootFadeRange.y > 1 ||
                placement.rootFadeRange.y <= placement.rootFadeRange.x))
                throw new ArgumentException("Invalid full-rect upright root fade: " + placement.id);
            if (!float.IsFinite(tint.r) || !float.IsFinite(tint.g) || !float.IsFinite(tint.b) || !float.IsFinite(tint.a) || tint.a < 0 || tint.a > 1)
                throw new ArgumentException("Invalid environment tint: " + placement.id);
        }
    }
    private static void ValidateRoomFilter(string[] filter, string resource)
    {
        if (filter == null) return;
        var rooms = new HashSet<string>(StringComparer.Ordinal);
        foreach (string room in filter)
            if (string.IsNullOrWhiteSpace(room) || !rooms.Add(room))
                throw new ArgumentException("Invalid Bakery room filter in " + resource);
    }
    private static bool Finite(Vector3 value) => float.IsFinite(value.x) && float.IsFinite(value.y) && float.IsFinite(value.z);
}

[Serializable]
public sealed class DeliveryEnvironmentSceneryLayer
{
    public int schema;
    public DeliveryEnvironmentPlacement[] placements;
}

[Serializable]
public sealed class DeliveryEnvironmentCatalog
{
    public int schema;
    public string standaloneLayout;
    public string[] layouts;
}

[Serializable]
public sealed class DeliveryEnvironmentPlacement
{
    public string id, resource, surface, breakKind;
    public string alphaFadeShader;
    public Vector2 fadeWorldX;
    public string rootFadeShader;
    public Vector2 rootFadeRange;
    public bool cropSource;
    public Color tint = Color.white;
    public DeliveryEnvironmentSpriteCrop sourceRectTopLeft;
    // Missing/empty means legacy visibility. Scoped scenery is hidden without a Bakery session.
    public string[] bakeryRoomIds;
    public string[] hiddenInBakeryRooms;
    public Vector3 position, scale;
    public float yaw;
    public bool tiled;
    public Vector2 size;
    public int sortingOrder;
    public Quaternion Rotation(float uprightPitch = 0) => Quaternion.Euler(0, yaw, 0) *
        Quaternion.Euler(surface == "ground" ? 90 : surface == "upright" ? uprightPitch : 0, 0, 0);
    public bool IsVisibleInBakeryRoom(string roomId) =>
        (bakeryRoomIds == null || bakeryRoomIds.Length == 0 || Array.IndexOf(bakeryRoomIds, roomId) >= 0) &&
        (hiddenInBakeryRooms == null || Array.IndexOf(hiddenInBakeryRooms, roomId) < 0);
}

[Serializable]
public sealed class DeliveryEnvironmentSpriteCrop
{
    public float x, y, width, height;
}
