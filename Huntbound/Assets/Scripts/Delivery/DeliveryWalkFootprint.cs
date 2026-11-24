using System;
using System.Collections.Generic;
using UnityEngine;

// One point-footprint definition is shared by navigation, combat motion and floor rendering.
// It adds no actor radius: the legacy arena also constrains ground points, not sprite bounds.
[Serializable]
public sealed class DeliveryWalkFootprint
{
    public int schema;
    public string environment;
    public float passageInset, passageLength, passageExtraWidth;
    public Vector2[] outline;
    public DeliveryWalkPassage[] passages;
    [NonSerialized] private Vector2[][] polygons;
    [NonSerialized] private int edgeCount;
    private const double Tolerance = .00001;

    public static DeliveryWalkFootprint Load(string resource)
    {
        if (string.IsNullOrWhiteSpace(resource)) return null;
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing walk footprint: " + resource);
        var value = JsonUtility.FromJson<DeliveryWalkFootprint>(asset.text);
        if (value == null) throw new ArgumentException("Invalid walk footprint: " + resource);
        value.Validate(resource);
        return value;
    }

    // Corridor tuning lives in the shape data; positions/directions come only from actual doors.
    // Neither the source resource nor its outline is mutated by binding a room's current doors.
    public DeliveryWalkFootprint ForDoors(Vector2[] exits, float doorWidth)
    {
        if (exits == null) throw new ArgumentNullException(nameof(exits));
        if (exits.Length == 0) return this;
        if (!float.IsFinite(doorWidth) || doorWidth <= 0 || !float.IsFinite(passageInset) || passageInset <= 0 ||
            !float.IsFinite(passageLength) || passageLength <= 0 || !float.IsFinite(passageExtraWidth) || passageExtraWidth < 0)
            throw new ArgumentException("Invalid door-derived walk passage tuning.");
        int existing = passages?.Length ?? 0;
        var bound = new DeliveryWalkFootprint
        {
            schema = schema, environment = environment, outline = outline,
            passageInset = passageInset, passageLength = passageLength, passageExtraWidth = passageExtraWidth,
            passages = new DeliveryWalkPassage[existing + exits.Length]
        };
        if (existing > 0) Array.Copy(passages, bound.passages, existing);
        float halfWidth = (doorWidth + passageExtraWidth) * .5f;
        for (int i = 0; i < exits.Length; i++)
        {
            Vector2 exit = exits[i];
            if (!float.IsFinite(exit.x) || !float.IsFinite(exit.y) || exit.sqrMagnitude <= Tolerance * Tolerance)
                throw new ArgumentException("Invalid door-derived walk passage exit.");
            for (int j = 0; j < i; j++) if ((exit - exits[j]).sqrMagnitude <= Tolerance * Tolerance)
                throw new ArgumentException("Duplicate door-derived walk passage exit.");
            Vector2 outward = Math.Abs(exit.x) >= Math.Abs(exit.y) ? new Vector2(Math.Sign(exit.x), 0) : new Vector2(0, Math.Sign(exit.y));
            Vector2 across = new Vector2(-outward.y, outward.x) * halfWidth;
            Vector2 start = exit - outward * passageInset, end = exit + outward * passageLength;
            bound.passages[existing + i] = new DeliveryWalkPassage
            {
                id = "door-" + i,
                outline = new[] { start - across, end - across, end + across, start + across }
            };
        }
        bound.Validate("door-bound walk footprint");
        return bound;
    }

    public void Validate(string resource = "runtime footprint")
    {
        if (schema != 1) throw new ArgumentException("Invalid walk footprint schema: " + resource);
        ValidatePolygon(outline, resource);
        var parts = new List<Vector2[]> { outline };
        var ids = new HashSet<string>(StringComparer.Ordinal);
        edgeCount = outline.Length;
        if (passages != null)
            foreach (var passage in passages)
            {
                if (passage == null || string.IsNullOrWhiteSpace(passage.id) || !ids.Add(passage.id))
                    throw new ArgumentException("Invalid or duplicate walk passage: " + resource);
                ValidatePolygon(passage.outline, resource + ": " + passage.id);
                bool connected = false;
                foreach (var part in parts) if (PolygonsTouch(part, passage.outline)) { connected = true; break; }
                if (!connected) throw new ArgumentException("Detached walk passage: " + resource + ": " + passage.id);
                parts.Add(passage.outline); edgeCount += passage.outline.Length;
            }
        polygons = parts.ToArray();
    }

    // Boundary points are legal. Read-only runtime calls allocate nothing after Validate/Load.
    public bool Contains(Vector2 point)
    {
        Prepare();
        for (int i = 0; i < polygons.Length; i++) if (InPolygon(polygons[i], point)) return true;
        return false;
    }

    public Vector2 Clamp(Vector2 point)
    {
        Prepare();
        if (Contains(point)) return point;
        Vector2 nearest = outline[0]; double best = double.PositiveInfinity;
        for (int p = 0; p < polygons.Length; p++)
        {
            var polygon = polygons[p];
            for (int i = 0; i < polygon.Length; i++)
            {
                var candidate = Nearest(polygon[i], polygon[(i + 1) % polygon.Length], point);
                double distance = (candidate - point).sqrMagnitude;
                if (distance < best) { best = distance; nearest = candidate; }
            }
        }
        return nearest;
    }

    // Clip at the FIRST exit, even if a long movement ends inside another arm of a concave room.
    public Vector2 Constrain(Vector2 from, Vector2 to)
    {
        if (!Contains(from)) from = Clamp(from);
        Vector2 delta = to - from;
        if (delta.sqrMagnitude <= 1e-20f) return from;
        double exit = RayExitTime(from, delta);
        return exit >= 1 ? Clamp(to) : from + delta * (float)Math.Max(0, exit);
    }

    // The caller's event clock splits motion at RayExitTime; the next segment slides along an edge.
    public Vector2 ConstrainVelocity(Vector2 position, Vector2 desired)
    {
        if (desired.sqrMagnitude <= 1e-20f) return Vector2.zero;
        double probe = 4 * Tolerance / desired.magnitude;
        if (RayExitTime(position, desired) > probe) return desired;
        Vector2 best = Vector2.zero; float bestDistance = desired.sqrMagnitude;
        for (int p = 0; p < polygons.Length; p++)
        {
            var polygon = polygons[p];
            for (int i = 0; i < polygon.Length; i++)
            {
                Vector2 a = polygon[i], b = polygon[(i + 1) % polygon.Length];
                if ((Nearest(a, b, position) - position).sqrMagnitude > 16 * Tolerance * Tolerance) continue;
                Vector2 tangent = (b - a).normalized;
                Vector2 candidate = tangent * Vector2.Dot(desired, tangent);
                if (candidate.sqrMagnitude <= 1e-20f || RayExitTime(position, candidate) <= 4 * Tolerance / candidate.magnitude) continue;
                float distance = (candidate - desired).sqrMagnitude;
                if (distance < bestDistance) { best = candidate; bestDistance = distance; }
            }
        }
        return best;
    }

    // A concave vertex can release a sliding constraint WITHOUT leaving the union.
    // Re-evaluate the original input there, so one large Tick and many small Ticks agree.
    public double MotionBoundary(Vector2 position, Vector2 desired)
    {
        Vector2 velocity = ConstrainVelocity(position, desired);
        double speed = velocity.magnitude;
        if (speed <= 1e-10) return double.PositiveInfinity;
        double epsilonTime = Tolerance / speed;
        double wall = RayExitTime(position, velocity), cursor = 0;
        for (int crossings = 0; crossings <= edgeCount; crossings++)
        {
            double at = NextIntersection(position, velocity, cursor + epsilonTime);
            if (double.IsPositiveInfinity(at) || at > wall + epsilonTime) return wall;
            Vector2 point = position + velocity * (float)at;
            if ((ConstrainVelocity(point, desired) - velocity).sqrMagnitude > Tolerance * Tolerance) return at;
            Vector2 after = point + velocity * (float)(4 * epsilonTime);
            if (Contains(after) && (ConstrainVelocity(after, desired) - velocity).sqrMagnitude > Tolerance * Tolerance) return at;
            cursor = at;
        }
        return wall;
    }

    // Time to leave the UNION along a ray, rather than the exit of one overlapping polygon.
    // Only edge intersections are visited; a corridor's internal joins never become walls.
    public double RayExitTime(Vector2 position, Vector2 velocity)
    {
        Prepare();
        double speed = velocity.magnitude;
        if (speed <= 1e-10) return double.PositiveInfinity;
        if (!Contains(position)) return 0;
        double epsilonTime = Tolerance / speed;
        double probeTime = 4 * epsilonTime;
        if (!Contains(position + velocity * (float)probeTime)) return 0;
        double cursor = 0;
        for (int crossings = 0; crossings <= edgeCount; crossings++)
        {
            double at = NextIntersection(position, velocity, cursor + epsilonTime);
            if (double.IsPositiveInfinity(at)) return at;
            double following = NextIntersection(position, velocity, at + epsilonTime);
            double probe = double.IsPositiveInfinity(following) ? at + probeTime : Math.Min(at + probeTime, (at + following) * .5);
            if (!Contains(position + velocity * (float)probe)) return Math.Max(0, at);
            cursor = at;
        }
        throw new InvalidOperationException("Walk footprint ray intersection did not converge.");
    }

    private double NextIntersection(Vector2 origin, Vector2 direction, double after)
    {
        double next = double.PositiveInfinity;
        for (int p = 0; p < polygons.Length; p++)
        {
            var polygon = polygons[p];
            for (int i = 0; i < polygon.Length; i++)
            {
                Vector2 a = polygon[i], edge = polygon[(i + 1) % polygon.Length] - a;
                double denominator = Cross(direction, edge);
                if (Math.Abs(denominator) <= 1e-12) continue;
                double at = Cross(a - origin, edge) / denominator;
                double along = Cross(a - origin, direction) / denominator;
                if (at >= after && along >= -Tolerance && along <= 1 + Tolerance && at < next) next = at;
            }
        }
        return next;
    }

    private void Prepare() { if (polygons == null) Validate(); }
    private static bool InPolygon(Vector2[] polygon, Vector2 point)
    {
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            Vector2 a = polygon[j], b = polygon[i];
            if ((Nearest(a, b, point) - point).sqrMagnitude <= Tolerance * Tolerance) return true;
            if ((a.y > point.y) != (b.y > point.y) && point.x < (double)(b.x - a.x) * (point.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
        }
        return inside;
    }
    private static Vector2 Nearest(Vector2 a, Vector2 b, Vector2 point)
    { Vector2 edge = b - a; return a + edge * Mathf.Clamp01(Vector2.Dot(point - a, edge) / edge.sqrMagnitude); }
    private static double Cross(Vector2 a, Vector2 b) => (double)a.x * b.y - (double)a.y * b.x;
    private static bool SegmentsTouch(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        double abC = Cross(b - a, c - a), abD = Cross(b - a, d - a);
        double cdA = Cross(d - c, a - c), cdB = Cross(d - c, b - c);
        if ((abC > Tolerance && abD < -Tolerance || abC < -Tolerance && abD > Tolerance) &&
            (cdA > Tolerance && cdB < -Tolerance || cdA < -Tolerance && cdB > Tolerance)) return true;
        return (Nearest(a, b, c) - c).sqrMagnitude <= Tolerance * Tolerance ||
            (Nearest(a, b, d) - d).sqrMagnitude <= Tolerance * Tolerance ||
            (Nearest(c, d, a) - a).sqrMagnitude <= Tolerance * Tolerance ||
            (Nearest(c, d, b) - b).sqrMagnitude <= Tolerance * Tolerance;
    }
    private static bool PolygonsTouch(Vector2[] a, Vector2[] b)
    {
        if (InPolygon(a, b[0]) || InPolygon(b, a[0])) return true;
        for (int i = 0; i < a.Length; i++) for (int j = 0; j < b.Length; j++)
            if (SegmentsTouch(a[i], a[(i + 1) % a.Length], b[j], b[(j + 1) % b.Length])) return true;
        return false;
    }
    private static void ValidatePolygon(Vector2[] points, string resource)
    {
        if (points == null || points.Length < 3 || points.Length > 512) throw new ArgumentException("Invalid walk polygon: " + resource);
        double area = 0;
        for (int i = 0; i < points.Length; i++)
        {
            var a = points[i]; var b = points[(i + 1) % points.Length];
            if (!float.IsFinite(a.x) || !float.IsFinite(a.y) || (a - b).sqrMagnitude <= 1e-10f)
                throw new ArgumentException("Invalid walk polygon vertex: " + resource);
            area += Cross(a, b);
            for (int j = i + 2; j < points.Length; j++)
            {
                if (i == 0 && j == points.Length - 1) continue;
                if (SegmentsTouch(a, b, points[j], points[(j + 1) % points.Length]))
                    throw new ArgumentException("Self-intersecting walk polygon: " + resource);
            }
        }
        if (Math.Abs(area) <= 1e-5) throw new ArgumentException("Zero-area walk polygon: " + resource);
    }
}

[Serializable]
public sealed class DeliveryWalkPassage
{
    public string id;
    public Vector2[] outline;
}
