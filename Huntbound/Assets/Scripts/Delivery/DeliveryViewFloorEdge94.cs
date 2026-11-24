using UnityEngine;

public sealed partial class DeliveryView
{
    private readonly struct FloorEdge94
    {
        public readonly Texture2D Distance;
        public readonly Vector4 WorldToUv;

        public FloorEdge94(Texture2D distance, Vector4 worldToUv)
        {
            Distance = distance;
            WorldToUv = worldToUv;
        }
    }

    private readonly struct FloorEdgePixels
    {
        public readonly int Width, Height;
        public readonly Color32[] Colors;
        public readonly Vector4 WorldToUv;
        public FloorEdgePixels(int width, int height, Color32[] colors, Vector4 worldToUv)
        {
            Width = width; Height = height; Colors = colors; WorldToUv = worldToUv;
        }
    }

    private FloorEdge94 BuildFloorEdge94(Shader shader, DeliveryWalkFootprint footprint, FloorEdgePixels? preparedPixels)
    {
        if (shader.FindPropertyIndex("_FloorEdgeDistance") < 0) return default;
        var raster = preparedPixels ?? CalculateFloorEdge(footprint);
        var texture = new Texture2D(raster.Width, raster.Height, TextureFormat.RGBA32, false, true)
        {
            name = "INT094 Walk floor edge distance",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(raster.Colors);
        texture.Apply(false, true);
        generatedWarningAssets.Add(texture);
        return new FloorEdge94(texture, raster.WorldToUv);
    }

    private static FloorEdgePixels CalculateFloorEdge(DeliveryWalkFootprint footprint)
    {

        const float distanceRange = .6f;
        const float samplesPerUnit = 44;
        Vector2 min = footprint.outline[0], max = min;
        Include(footprint.outline);
        if (footprint.passages != null)
            foreach (var passage in footprint.passages) Include(passage.outline);

        min -= Vector2.one * distanceRange;
        max += Vector2.one * distanceRange;
        Vector2 extent = max - min;
        int width = Mathf.Clamp(Mathf.CeilToInt(extent.x * samplesPerUnit), 32, 768);
        int height = Mathf.Clamp(Mathf.CeilToInt(extent.y * samplesPerUnit), 32, 768);
        float dx = extent.x / width, dy = extent.y / height;
        float diagonal = Mathf.Sqrt(dx * dx + dy * dy);
        var distance = new float[width * height];

        // Measure the boundary of the union so a passage opening has no painted seam.
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var point = min + new Vector2((x + .5f) * dx, (y + .5f) * dy);
                distance[y * width + x] = footprint.Contains(point) ? distanceRange : 0;
            }

        for (int y = 1; y < height; y++)
            for (int x = 1; x < width - 1; x++)
            {
                int index = y * width + x;
                float above = Mathf.Min(distance[index - width - 1], distance[index - width + 1]) + diagonal;
                distance[index] = Mathf.Min(distance[index], Mathf.Min(distance[index - 1] + dx,
                    Mathf.Min(distance[index - width] + dy, above)));
            }

        var pixels = new Color32[distance.Length];
        for (int y = height - 2; y >= 0; y--)
            for (int x = width - 2; x > 0; x--)
            {
                int index = y * width + x;
                float below = Mathf.Min(distance[index + width - 1], distance[index + width + 1]) + diagonal;
                float nearest = Mathf.Min(distance[index], Mathf.Min(distance[index + 1] + dx,
                    Mathf.Min(distance[index + width] + dy, below)));
                distance[index] = nearest;
                byte encoded = (byte)Mathf.RoundToInt(255 * Mathf.Clamp01((nearest - .5f * dx) / distanceRange));
                pixels[index] = new Color32(encoded, 0, 0, 255);
            }

        return new FloorEdgePixels(width, height, pixels,
            new Vector4(1 / extent.x, 1 / extent.y, -min.x / extent.x, -min.y / extent.y));

        void Include(Vector2[] polygon)
        {
            foreach (var point in polygon)
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
        }
    }

    private static void ApplyFloorEdge94(Material material, FloorEdge94 edge)
    {
        if (edge.Distance == null) return;
        material.SetTexture("_FloorEdgeDistance", edge.Distance);
        material.SetVector("_FloorEdgeUv", edge.WorldToUv);
    }
}
