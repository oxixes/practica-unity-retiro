using System;
using UnityEngine;

namespace Retiro
{
    /// <summary>
    /// Plan of the visitable area, read from Assets/Layout/RetiroLayout.json.
    /// The HUD uses it to name the zone the visitor is in.
    /// Coordinates are metres on the XZ plane (1 Unity unit = 1 m).
    /// </summary>
    [Serializable]
    public class RetiroLayout
    {
        public string title;
        public float northOffset;
        public Rect2 bounds;
        public Rect2 terrain;
        public Spawn spawn;
        public Pond pond;
        public PathDef[] paths;
        public PlazaDef[] plazas;
        public RectDef[] rects;
        public PathDef[] streams;
        public RectDef[] regions;
        public PointDef[] gates;
        public PoiDef[] pois;
        public PropDef[] props;
        public float[] route;

        [Serializable] public class Rect2 { public float x0, z0, x1, z1; public bool Contains(float x, float z) => x >= x0 && x <= x1 && z >= z0 && z <= z1; }
        [Serializable] public class Spawn { public float x, z, yaw; }
        [Serializable] public class Pond { public string name; public float x0, z0, x1, z1, water, floor; }
        [Serializable] public class PathDef { public string name, kind; public float w; public float[] pts; }
        [Serializable] public class PlazaDef { public string name, mat; public float x, z, rx, rz; }
        [Serializable] public class RectDef { public string name, mat; public float x0, z0, x1, z1; }
        [Serializable] public class PointDef { public string name; public float x, z; }
        [Serializable] public class PoiDef { public string id, name, subtitle, landmark, text; public float x, z, rot, markerH, sx, sz, syaw; }
        [Serializable] public class PropDef { public string prefab; public float x, z, rot; }

        public static RetiroLayout Parse(string json) => JsonUtility.FromJson<RetiroLayout>(json);

        // Distances on the plan, used by ZoneTracker.

        public static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
            return Vector2.Distance(p, a + ab * t);
        }

        /// <summary>Distance from p to the centre line of a polyline stored as [x0,z0,x1,z1,...].</summary>
        public static float DistToPolyline(Vector2 p, float[] pts)
        {
            float best = float.MaxValue;
            for (int i = 0; i + 3 < pts.Length; i += 2)
                best = Mathf.Min(best, DistToSegment(p, new Vector2(pts[i], pts[i + 1]), new Vector2(pts[i + 2], pts[i + 3])));
            return best;
        }

        /// <summary>Signed distance to the edge of an elliptical plaza (negative inside), approximate.</summary>
        public static float PlazaEdge(Vector2 p, PlazaDef pl)
        {
            float dx = (p.x - pl.x) / pl.rx, dz = (p.y - pl.z) / pl.rz;
            return (Mathf.Sqrt(dx * dx + dz * dz) - 1f) * Mathf.Min(pl.rx, pl.rz);
        }

        /// <summary>Signed distance to the edge of an axis-aligned rectangle (negative inside).</summary>
        public static float RectEdge(Vector2 p, float x0, float z0, float x1, float z1)
        {
            float dx = Mathf.Max(x0 - p.x, p.x - x1), dz = Mathf.Max(z0 - p.y, p.y - z1);
            if (dx <= 0 && dz <= 0) return Mathf.Max(dx, dz);
            return new Vector2(Mathf.Max(dx, 0), Mathf.Max(dz, 0)).magnitude;
        }
    }
}
