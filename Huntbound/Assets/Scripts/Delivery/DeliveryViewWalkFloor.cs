using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class DeliveryView
{
    private void RegisterWalkEnvironment()
    {
        string resource = config.walkFootprint?.environment ?? ChapterStage?.RoomForPresentation(ChapterStage.RoomId).environment;
        if (string.IsNullOrEmpty(resource) || activeWalkEnvironment == resource) return;
        var definition = GetRoomEnvironment(resource, config.walkFootprint != null);
        environmentDefinitions.Clear(); environmentDefinitions.Add(definition);
        PlayerSprite.transform.localScale = Vector3.one * (config.playerScale * definition.playerVisualScale);
        activeWalkEnvironment = resource;
    }

    private DeliveryEnvironmentDefinition GetRoomEnvironment(string resource, bool requireFloor)
    {
        if (!walkEnvironmentLayouts.TryGetValue(resource, out var definition))
        {
            var asset = Resources.Load<TextAsset>(resource);
            definition = asset == null ? null : JsonUtility.FromJson<DeliveryEnvironmentDefinition>(asset.text);
            if (definition == null) throw new ArgumentException("Missing walk environment: " + resource);
            definition.Validate(resource);
            if (!definition.standalone || definition.arena != config.arena || requireFloor && (string.IsNullOrEmpty(definition.floorResource) || string.IsNullOrEmpty(definition.floorShader) ||
                !float.IsFinite(definition.floorTileWorld.x) || !float.IsFinite(definition.floorTileWorld.y) || definition.floorTileWorld.x <= 0 || definition.floorTileWorld.y <= 0 ||
                !float.IsFinite(definition.passageFadeLength) || definition.passageFadeLength <= 0))
                throw new ArgumentException("Invalid walk-floor environment: " + resource);
            walkEnvironmentLayouts.Add(resource, definition);
        }
        return definition;
    }

    // The exact collision polygons form the visible triangles; there is no hidden rectangular floor.
    private void BuildWalkFloor(DeliveryEnvironmentDefinition layout, Transform parent, DeliveryWalkFootprint footprint, FloorEdgePixels? preparedEdge)
    {
        var texture = Resources.Load<Texture2D>(layout.floorResource);
        var shader = Resources.Load<Shader>(layout.floorShader);
        if (texture == null || shader == null) throw new ArgumentException("Missing walk-floor texture/shader: " + layout.rootName);
        Texture2D[] variants = null;
        if (layout.floorVariants != null && layout.floorVariants.Length != 0)
        {
            variants = new Texture2D[layout.floorVariants.Length];
            for (int i = 0; i < variants.Length; i++)
            {
                variants[i] = Resources.Load<Texture2D>(layout.floorVariants[i]);
                if (variants[i] == null) throw new ArgumentException("Missing floor variant: " + layout.floorVariants[i]);
                if (i > 0 && (variants[i].width != variants[0].width || variants[i].height != variants[0].height))
                    throw new ArgumentException("Floor variants must share dimensions: " + layout.rootName);
            }
        }
        var edgeMask = BuildFloorEdge94(shader, footprint, preparedEdge);
        AddPolygon("body", footprint.outline, false);
        foreach (var passage in footprint.passages ?? Array.Empty<DeliveryWalkPassage>())
        {
            AddPolygon(passage.id, passage.outline, true);
            AddDoorLights(passage);
        }

        void AddDoorLights(DeliveryWalkPassage passage)
        {
            if (string.IsNullOrEmpty(layout.doorLampResource)) return;
            var polygon=passage.outline; Vector2 center=Vector2.zero;
            foreach(var point in polygon)center+=point;center/=polygon.Length;
            Vector2 normal=Mathf.Abs(center.x)>=Mathf.Abs(center.y)?new Vector2(Mathf.Sign(center.x),0):new Vector2(0,Mathf.Sign(center.y));
            Vector2 tangent=new(-normal.y,normal.x);float end=float.NegativeInfinity,half=0;
            foreach(var point in polygon){end=Mathf.Max(end,Vector2.Dot(point,normal));half=Mathf.Max(half,Mathf.Abs(Vector2.Dot(point-center,tangent)));}
            Vector2 exit=normal*(end-footprint.passageLength)+tangent*Vector2.Dot(center,tangent);
            for(int side=-1;side<=1;side+=2)
            {
                var point=exit+tangent*(side*(half+layout.doorLampOffset));
                var lamp=Sprite("Walk door lamp "+passage.id+" "+side,LoadSprite(layout.doorLampResource),100-Mathf.RoundToInt(point.y*layout.depthSortUnits),false);
                lamp.transform.SetParent(parent,false);lamp.transform.localPosition=new Vector3(point.x,0,point.y);lamp.transform.localRotation=Quaternion.Euler(layout.uprightPitch,0,0);lamp.transform.localScale=Vector3.one*layout.doorLampScale;
            }
        }

        void AddPolygon(string id, Vector2[] polygon, bool fade)
        {
            var node = new GameObject("Walk floor " + id); node.transform.SetParent(parent, false);
            var vertices = new Vector3[polygon.Length]; var uv = new Vector2[polygon.Length];
            Vector2 center = Vector2.zero;
            for (int i = 0; i < polygon.Length; i++)
            {
                var point = polygon[i]; center += point;
                vertices[i] = new Vector3(point.x, .004f, point.y);
                uv[i] = new Vector2(point.x / layout.floorTileWorld.x, point.y / layout.floorTileWorld.y);
            }
            center /= polygon.Length;
            var mesh = new Mesh { name = "Walk floor " + id };
            mesh.vertices = vertices; mesh.uv = uv; mesh.triangles = WalkFloorTriangles(polygon); mesh.RecalculateBounds();
            generatedWarningAssets.Add(mesh); node.AddComponent<MeshFilter>().sharedMesh = mesh;
            var material = new Material(shader); material.SetTexture("_MainTex", texture); material.SetColor("_Tint", layout.floorTint);
            if (variants != null)
            {
                for (int i = 0; i < variants.Length; i++)
                {
                    string property = "_Ground" + i;
                    if (!material.HasProperty(property)) throw new ArgumentException("Floor shader does not support variants: " + layout.floorShader);
                    material.SetTexture(property, variants[i]);
                }
                material.SetFloat("_VariantSeed", layout.floorSeed);
                material.SetFloat("_BlendScale", layout.floorBlendScale);
                material.SetFloat("_MixSharpness", layout.floorMixSharpness);
            }
            Vector2 direction = Mathf.Abs(center.x) >= Mathf.Abs(center.y) ? new Vector2(Mathf.Sign(center.x), 0) : new Vector2(0, Mathf.Sign(center.y));
            float end = float.NegativeInfinity;
            foreach (var point in polygon) end = Mathf.Max(end, Vector2.Dot(point, direction));
            material.SetVector("_FadeAxis", new Vector4(direction.x, direction.y, 0, 0));
            material.SetVector("_FadeRange", new Vector4(end - layout.passageFadeLength, end, fade ? 1 : 0, 0));
            ApplyFloorEdge94(material, edgeMask);
            generatedWarningAssets.Add(material);
            var renderer = node.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material; renderer.sortingOrder = -99;
        }
    }

    private static int[] WalkFloorTriangles(Vector2[] polygon)
    {
        var indices = new List<int>(); double area = 0;
        for (int i = 0; i < polygon.Length; i++) area += (double)polygon[i].x * polygon[(i + 1) % polygon.Length].y - (double)polygon[(i + 1) % polygon.Length].x * polygon[i].y;
        for (int i = 0; i < polygon.Length; i++) indices.Add(area > 0 ? i : polygon.Length - 1 - i);
        var triangles = new List<int>(); int guard = polygon.Length * polygon.Length;
        while (indices.Count > 2 && guard-- > 0)
        {
            bool clipped = false;
            for (int i = 0; i < indices.Count; i++)
            {
                int a = indices[(i + indices.Count - 1) % indices.Count], b = indices[i], c = indices[(i + 1) % indices.Count];
                if (Cross(polygon[b] - polygon[a], polygon[c] - polygon[b]) <= .000001f) continue;
                bool occupied = false;
                foreach (int p in indices)
                    if (p != a && p != b && p != c && InTriangle(polygon[p], polygon[a], polygon[b], polygon[c])) { occupied = true; break; }
                if (occupied) continue;
                triangles.Add(a); triangles.Add(b); triangles.Add(c); indices.RemoveAt(i); clipped = true; break;
            }
            if (!clipped) throw new ArgumentException("Cannot triangulate walk-floor outline.");
        }
        if (indices.Count != 2) throw new ArgumentException("Invalid walk-floor triangulation.");
        return triangles.ToArray();
    }
    private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
    private static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        => Cross(b - a, p - a) >= -.000001f && Cross(c - b, p - b) >= -.000001f && Cross(a - c, p - c) >= -.000001f;
}
