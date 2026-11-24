using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Built-in-only, camera-local INT-093 composition. The actual world renderers are never changed.
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class DeliveryHeightFogRenderer : MonoBehaviour
{
    public bool EffectEnabled = true;
    public float FrameTime;
    public DeliveryHeightFogSettings Settings { get; private set; }
    public RenderTexture WorldPositionTexture => worldPosition;
    public RenderTexture VolumeTexture => volume;
    public Texture2D FloorDistanceTexture => floorDistance;
    public int LastDepthDrawCount { get; private set; }
    public double LastRenderCpuMs { get; private set; }
    public long RenderCount { get; private set; }
    public string UnavailableReason { get; private set; }
    public long AllocatedRenderTextureBytes => TargetBytes(worldPosition) + TargetBytes(volume);
#if UNITY_EDITOR
    public static bool SimulateUnsupportedAtStartupForTests;
    private bool simulateUnsupported;
    // An explicit simulation hook; it does not claim that this GPU actually lacks the formats.
    public bool SimulateUnsupportedForTests
    {
        get => simulateUnsupported;
        set
        {
            if (simulateUnsupported == value) return;
            simulateUnsupported = value;
            if (value && Settings != null) MarkUnavailable("INT093 simulated unsupported height-fog capability (Editor test only).");
            else if (!value) { UnavailableReason = null; ClearFailedConfiguration(); }
        }
    }
#endif

    private Camera targetCamera;
    private Transform worldRoot;
    private DeliveryWalkFootprint footprint;
    private Material depthMaterial, volumeMaterial;
    private RenderTexture worldPosition, volume;
    private Texture2D floorDistance;
    private CommandBuffer commands;
    private DeliveryHeightFogSettings failedSettings;
    private string failedDepthShader, failedVolumeShader;
    private Transform failedRoot;
    private DeliveryWalkFootprint failedFootprint;
    private readonly HashSet<string> warnedFailures = new(StringComparer.Ordinal);
    private readonly List<DepthDraw> draws = new();
    private readonly List<Renderer> candidates = new();
    private struct DepthDraw
    {
        public Renderer renderer;
        public SpriteRenderer sprite;
        public int layer, outerOrder, innerOrder, hierarchyOrder;
        public float distance;
        public float surface;
    }

    internal Texture2D RetainFloorDistance()
    {
        if (!ownsFloorDistance) return null;
        ownsFloorDistance = false;
        return floorDistance;
    }

    private bool ownsFloorDistance;

    public void Configure(DeliveryHeightFogSettings settings, Transform root, DeliveryWalkFootprint shape, Texture2D preparedDistance = null)
    {
        if (settings == null)
        {
            ReleaseResources(); Settings = null; worldRoot = null; footprint = null;
            UnavailableReason = null; ClearFailedConfiguration();
            return;
        }
        if (root == null || shape == null) throw new ArgumentException("Height fog requires the active world and door-bound walk footprint.");
        settings.Validate();
#if UNITY_EDITOR
        if (simulateUnsupported || SimulateUnsupportedAtStartupForTests)
        {
            Settings = settings; worldRoot = root; footprint = shape;
            if (UnavailableReason == null || !SameFailedConfiguration(settings, root, shape))
                MarkUnavailable("INT093 simulated unsupported height-fog capability (Editor test only).");
            return;
        }
#endif
        if (UnavailableReason != null && SameFailedConfiguration(settings, root, shape)) return;
        if (ReferenceEquals(Settings, settings) && worldRoot == root && ReferenceEquals(footprint, shape) &&
            depthMaterial != null && volumeMaterial != null && floorDistance != null) return;

        if (preparedDistance != null && ReferenceEquals(Settings, settings) && worldRoot == root &&
            depthMaterial != null && volumeMaterial != null)
        {
            if (ownsFloorDistance && floorDistance != null) Destroy(floorDistance);
            floorDistance = preparedDistance;
            ownsFloorDistance = false;
            footprint = shape;
            return;
        }
        ReleaseResources(); Settings = settings; worldRoot = root; footprint = shape;
        UnavailableReason = null; ClearFailedConfiguration();
        try
        {
            targetCamera = GetComponent<Camera>();
            if (GraphicsSettings.currentRenderPipeline != null)
                throw new NotSupportedException("Height fog requires Built-in Render Pipeline; project pipeline was not changed.");
            if ((!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) &&
                 !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)) ||
                (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32) &&
                 !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) &&
                 !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)) ||
                (!SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf) && !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)))
                throw new NotSupportedException("No supported floating-point world-position/footprint format or volume color format.");
            var depth = Resources.Load<Shader>(settings.depthShader);
            var fog = Resources.Load<Shader>(settings.volumeShader);
            if (depth == null || !depth.isSupported || fog == null || !fog.isSupported)
                throw new NotSupportedException("Missing or unsupported height-fog shaders: " + settings.depthShader + " / " + settings.volumeShader);
            depthMaterial = new Material(depth) { name = "INT093 cutout world positions", hideFlags = HideFlags.HideAndDontSave };
            volumeMaterial = new Material(fog) { name = "INT093 world-height integration", hideFlags = HideFlags.HideAndDontSave };
            commands = new CommandBuffer { name = "INT093 alpha-cutout world-position recording" };
            floorDistance = preparedDistance ?? CreateFloorDistance(settings, shape);
            ownsFloorDistance = preparedDistance == null;
        }
        catch (Exception error)
        {
            MarkUnavailable("Height fog unavailable: " + error.GetType().Name + ": " + error.Message);
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        LastDepthDrawCount = 0; LastRenderCpuMs = 0;
        if (!EffectEnabled || Settings == null || worldRoot == null || footprint == null || depthMaterial == null || volumeMaterial == null)
        {
            Graphics.Blit(source, destination);
            return;
        }
        long started = System.Diagnostics.Stopwatch.GetTimestamp();
        try
        {
            EnsureTargets(source.width, source.height);
            RecordWorldPositions();
            BindVolume();
            Graphics.Blit(source, volume, volumeMaterial, 0);
            volumeMaterial.SetTexture("_VolumeTex", volume);
            Graphics.Blit(source, destination, volumeMaterial, 1);
            RenderCount++;
        }
        catch (Exception error)
        {
            // Presentation failure never blocks combat, navigation or expedition settlement.
            MarkUnavailable("Height fog rendering unavailable: " + error.GetType().Name + ": " + error.Message);
            Graphics.Blit(source, destination);
        }
        finally
        {
            LastRenderCpuMs = (System.Diagnostics.Stopwatch.GetTimestamp() - started) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        }
    }

    private void EnsureTargets(int width, int height)
    {
        int smallWidth = Mathf.Max(1, (width + Settings.downsample - 1) / Settings.downsample);
        int smallHeight = Mathf.Max(1, (height + Settings.downsample - 1) / Settings.downsample);
        if (worldPosition != null && worldPosition.width == width && worldPosition.height == height &&
            volume != null && volume.width == smallWidth && volume.height == smallHeight) return;
        ReleaseTarget(ref worldPosition); ReleaseTarget(ref volume);
        worldPosition = CreateTarget(width, height, "INT093 cutout world position and protection", FilterMode.Point,
            RenderTextureFormat.ARGBHalf, RenderTextureFormat.ARGBFloat);
        volume = CreateTarget(smallWidth, smallHeight, "INT093 integrated world-height fog", FilterMode.Bilinear,
            RenderTextureFormat.ARGB32, RenderTextureFormat.ARGBHalf, RenderTextureFormat.ARGBFloat);
    }

    private static RenderTexture CreateTarget(int width, int height, string name, FilterMode filter, params RenderTextureFormat[] formats)
    {
        Exception lastFailure = null;
        foreach (var format in formats)
        {
            if (!SystemInfo.SupportsRenderTextureFormat(format)) continue;
            RenderTexture candidate = null;
            try
            {
                candidate = new RenderTexture(width, height, 0, format, RenderTextureReadWrite.Linear)
                {
                    name = name, filterMode = filter, wrapMode = TextureWrapMode.Clamp,
                    antiAliasing = 1, hideFlags = HideFlags.HideAndDontSave
                };
                if (!candidate.Create()) throw new InvalidOperationException("Render target Create failed: " + format);
                return candidate;
            }
            catch (Exception error) { lastFailure = error; ReleaseTarget(ref candidate); }
        }
        throw new InvalidOperationException("No allocatable format for " + name + ".", lastFailure);
    }

    private void RecordWorldPositions()
    {
        draws.Clear(); candidates.Clear();
        worldRoot.GetComponentsInChildren(false, candidates);
        int hierarchyOrder = 0;
        foreach (var renderer in candidates)
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
            var sprite = renderer as SpriteRenderer;
            if (sprite != null)
            {
                if (sprite.sprite == null || sprite.color.a < Settings.alphaClip) continue;
            }
            else if (!(renderer is MeshRenderer) || !renderer.name.StartsWith("Walk floor ", StringComparison.Ordinal)) continue;

            var item = new DepthDraw { renderer = renderer, sprite = sprite, hierarchyOrder = hierarchyOrder++ };
            item.layer = SortingLayer.GetLayerValueFromID(renderer.sortingLayerID);
            item.outerOrder = renderer.sortingOrder;
            item.innerOrder = renderer.sortingOrder;
            Vector3 sortPoint = sprite != null && sprite.spriteSortPoint == SpriteSortPoint.Pivot ? renderer.transform.position : renderer.bounds.center;
            // Global painter order belongs to the outermost enabled SortingGroup. Child order stays local.
            for (var parent = renderer.transform; parent != null && parent != worldRoot.parent; parent = parent.parent)
            {
                var group = parent.GetComponent<SortingGroup>();
                if (group != null && group.enabled)
                {
                    item.layer = SortingLayer.GetLayerValueFromID(group.sortingLayerID);
                    item.outerOrder = group.sortingOrder;
                    sortPoint = group.transform.position;
                }
            }
            var mode = targetCamera.transparencySortMode;
            if (mode == TransparencySortMode.Default) mode = targetCamera.orthographic ? TransparencySortMode.Orthographic : TransparencySortMode.Perspective;
            item.distance = mode == TransparencySortMode.CustomAxis ? Vector3.Dot(sortPoint, targetCamera.transparencySortAxis) :
                mode == TransparencySortMode.Orthographic ? Vector3.Dot(sortPoint - targetCamera.transform.position, targetCamera.transform.forward) :
                (sortPoint - targetCamera.transform.position).sqrMagnitude;
            bool environment = sprite != null && renderer.name.StartsWith("Environment ", StringComparison.Ordinal);
            var position = renderer.transform.position;
            item.surface = environment && !footprint.Contains(new Vector2(position.x, position.z)) ? 1 : 2;
            draws.Add(item);
        }
        draws.Sort((a, b) =>
        {
            int compare = a.layer.CompareTo(b.layer);
            if (compare == 0) compare = a.outerOrder.CompareTo(b.outerOrder);
            if (compare == 0) compare = b.distance.CompareTo(a.distance);
            if (compare == 0) compare = a.innerOrder.CompareTo(b.innerOrder);
            return compare == 0 ? a.hierarchyOrder.CompareTo(b.hierarchyOrder) : compare;
        });

        commands.Clear(); commands.SetRenderTarget(worldPosition); commands.ClearRenderTarget(false, true, Color.clear);
        commands.SetViewProjectionMatrices(targetCamera.worldToCameraMatrix, GL.GetGPUProjectionMatrix(targetCamera.projectionMatrix, false));
        commands.SetGlobalFloat("_AlphaClip", Settings.alphaClip);
        foreach (var item in draws)
        {
            commands.SetGlobalFloat("_SurfaceKind", item.surface);
            if (item.sprite != null)
            {
                commands.SetGlobalTexture("_DepthMainTex", item.sprite.sprite.texture);
                commands.SetGlobalColor("_DepthTint", item.sprite.color);
                commands.SetGlobalVector("_DepthFlip", new Vector4(item.sprite.flipX ? -1 : 1, item.sprite.flipY ? -1 : 1, 0, 0));
                commands.DrawRenderer(item.renderer, depthMaterial, 0, 0);
            }
            else
            {
                var original = item.renderer.sharedMaterial;
                commands.SetGlobalVector("_DepthFadeAxis", original.GetVector("_FadeAxis"));
                commands.SetGlobalVector("_DepthFadeRange", original.GetVector("_FadeRange"));
                commands.DrawRenderer(item.renderer, depthMaterial, 0, 1);
            }
            LastDepthDrawCount++;
        }
        commands.SetViewProjectionMatrices(targetCamera.worldToCameraMatrix, GL.GetGPUProjectionMatrix(targetCamera.projectionMatrix, false));
        Graphics.ExecuteCommandBuffer(commands);
        GL.InvalidateState();
    }

    private void BindVolume()
    {
        volumeMaterial.SetTexture("_WorldPositionTex", worldPosition);
        volumeMaterial.SetTexture("_FloorDistanceTex", floorDistance);
        volumeMaterial.SetVector("_BoundsMin", Settings.boundsMin);
        volumeMaterial.SetVector("_BoundsMax", Settings.boundsMax);
        volumeMaterial.SetColor("_FogColor", Settings.color);
        volumeMaterial.SetVector("_FogParams", new Vector4(Settings.density, Settings.heightFalloff, Settings.noiseScale, Settings.noiseStrength));
        volumeMaterial.SetVector("_Flow", new Vector4(Settings.drift.x, Settings.drift.y, FrameTime, Settings.maxOpacity));
        volumeMaterial.SetVector("_Edge", new Vector4(Settings.edgeClearance, Settings.edgeSoftness, Settings.steps, 0));
        Vector3 origin = targetCamera.transform.position;
        volumeMaterial.SetVector("_RayOrigin", origin);
        float far = targetCamera.farClipPlane;
        volumeMaterial.SetVector("_Ray00", targetCamera.ViewportToWorldPoint(new Vector3(0, 0, far)) - origin);
        volumeMaterial.SetVector("_Ray10", targetCamera.ViewportToWorldPoint(new Vector3(1, 0, far)) - origin);
        volumeMaterial.SetVector("_Ray01", targetCamera.ViewportToWorldPoint(new Vector3(0, 1, far)) - origin);
        volumeMaterial.SetVector("_Ray11", targetCamera.ViewportToWorldPoint(new Vector3(1, 1, far)) - origin);
    }

    internal static Texture2D CreateFloorDistance(DeliveryHeightFogSettings settings, DeliveryWalkFootprint footprint) =>
        UploadFloorDistance(settings.maskResolution, CalculateFloorDistance(settings, footprint));

    // This computation touches only validated room data and value types. Upload stays on the Unity thread.
    internal static Color[] CalculateFloorDistance(DeliveryHeightFogSettings settings, DeliveryWalkFootprint footprint)
    {
        int size = settings.maskResolution;
        var polygons = new List<Vector2[]> { footprint.outline };
        foreach (var passage in footprint.passages ?? Array.Empty<DeliveryWalkPassage>()) polygons.Add(passage.outline);
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var point = new Vector2(Mathf.Lerp(settings.boundsMin.x, settings.boundsMax.x, (x + .5f) / size),
                    Mathf.Lerp(settings.boundsMin.z, settings.boundsMax.z, (y + .5f) / size));
                float nearest = float.PositiveInfinity;
                foreach (var polygon in polygons)
                    for (int i = 0; i < polygon.Length; i++)
                    {
                        var a = polygon[i]; var segment = polygon[(i + 1) % polygon.Length] - a;
                        float amount = Mathf.Clamp01(Vector2.Dot(point - a, segment) / segment.sqrMagnitude);
                        nearest = Mathf.Min(nearest, (point - a - segment * amount).sqrMagnitude);
                    }
                float distance = Mathf.Sqrt(nearest) * (footprint.Contains(point) ? -1 : 1);
                pixels[y * size + x] = new Color(distance, 0, 0, 1);
            }
        return pixels;
    }

    internal static Texture2D UploadFloorDistance(int size, Color[] pixels)
    {
        Exception lastFailure = null;
        foreach (var format in new[] { TextureFormat.RGBAHalf, TextureFormat.RGBAFloat })
        {
            if (!SystemInfo.SupportsTextureFormat(format)) continue;
            Texture2D distanceTexture = null;
            try
            {
                distanceTexture = new Texture2D(size, size, format, false, true)
                {
                    name = "INT093 door-bound footprint signed distances", filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave
                };
                distanceTexture.SetPixels(pixels); distanceTexture.Apply(false, false);
                return distanceTexture;
            }
            catch (Exception error)
            {
                lastFailure = error;
                if (distanceTexture != null) Destroy(distanceTexture);
            }
        }
        throw new InvalidOperationException("No allocatable floating-point footprint texture format.", lastFailure);
    }

    private bool SameFailedConfiguration(DeliveryHeightFogSettings settings, Transform root, DeliveryWalkFootprint shape) =>
        failedSettings != null && failedRoot == root && ReferenceEquals(failedFootprint, shape) &&
        string.Equals(failedDepthShader, settings.depthShader, StringComparison.Ordinal) &&
        string.Equals(failedVolumeShader, settings.volumeShader, StringComparison.Ordinal);

    private void ClearFailedConfiguration()
    {
        failedSettings = null; failedRoot = null; failedFootprint = null;
        failedDepthShader = null; failedVolumeShader = null;
    }

    private void MarkUnavailable(string reason)
    {
        failedSettings = Settings; failedRoot = worldRoot; failedFootprint = footprint;
        failedDepthShader = Settings?.depthShader; failedVolumeShader = Settings?.volumeShader;
        UnavailableReason = reason;
        ReleaseResources();
        if (warnedFailures.Add(reason)) Debug.LogWarning(reason + " Rendering the game without this presentation effect.", this);
    }

    private static long TargetBytes(RenderTexture target)
    {
        if (target == null) return 0;
        int bytes = target.format == RenderTextureFormat.ARGBFloat ? 16 : target.format == RenderTextureFormat.ARGBHalf ? 8 : 4;
        return (long)target.width * target.height * bytes;
    }

    private void OnDisable() => ReleaseResources();
    private void OnDestroy() => ReleaseResources();
    private void ReleaseResources()
    {
        ReleaseTarget(ref worldPosition); ReleaseTarget(ref volume);
        if (ownsFloorDistance && floorDistance != null) Destroy(floorDistance);
        floorDistance = null; ownsFloorDistance = false;
        if (depthMaterial != null) { Destroy(depthMaterial); depthMaterial = null; }
        if (volumeMaterial != null) { Destroy(volumeMaterial); volumeMaterial = null; }
        if (commands != null) { commands.Release(); commands = null; }
        draws.Clear(); candidates.Clear(); LastDepthDrawCount = 0;
    }
    private static void ReleaseTarget(ref RenderTexture target)
    {
        if (target == null) return;
        target.Release(); Destroy(target); target = null;
    }
}
