using UnityEngine;

namespace Retiro
{
    /// <summary>
    /// Answers "where am I": finds the named place of the plan under the visitor
    /// (plaza, monument, building, pier, path) and the garden area that contains it.
    /// Zone names come from RetiroLayout.json, so they match the PDF scheme.
    /// </summary>
    public class ZoneTracker
    {
        public const string ParkName = "Parque del Buen Retiro";
        readonly RetiroLayout L;

        public ZoneTracker(RetiroLayout layout) => L = layout;

        public string Area(Vector2 p)
        {
            foreach (var r in L.regions)
                if (p.x >= r.x0 && p.x <= r.x1 && p.y >= r.z0 && p.y <= r.z1) return r.name;
            return ParkName;
        }

        public string Zone(Vector2 p)
        {
            var pd = L.pond;
            if (p.x > pd.x0 && p.x < pd.x1 && p.y > pd.z0 && p.y < pd.z1)
                return p.y > pd.z1 - 22 ? "Pantalanes del Embarcadero" : pd.name;
            foreach (var pl in L.plazas)
                if (RetiroLayout.PlazaEdge(p, pl) < 0.5f) return pl.name;
            foreach (var r in L.rects)
                if (RetiroLayout.RectEdge(p, r.x0, r.z0, r.x1, r.z1) < 0.5f) return r.name;
            foreach (var g in L.gates)
                if (Vector2.Distance(p, new Vector2(g.x, g.z)) < 9f) return g.name;

            string best = null;
            float bestD = float.MaxValue;
            foreach (var path in L.paths)
            {
                float d = RetiroLayout.DistToPolyline(p, path.pts) - path.w / 2;
                if (d < 1.5f && d < bestD) { bestD = d; best = path.name; }
            }
            if (best != null) return best;
            foreach (var s in L.streams)
                if (RetiroLayout.DistToPolyline(p, s.pts) < s.w / 2 + 4) return s.name;
            return "Pradera arbolada";
        }

        /// <summary>Metres to the nearest edge of the visitable area (negative outside).</summary>
        public float DistanceToEdge(Vector2 p)
        {
            var b = L.bounds;
            return Mathf.Min(Mathf.Min(p.x - b.x0, b.x1 - p.x), Mathf.Min(p.y - b.z0, b.z1 - p.y));
        }

        /// <summary>Compass heading (0 = north) of a world yaw, using the plan's north offset.</summary>
        public float Heading(float yaw) => Mathf.Repeat(yaw - L.northOffset, 360f);

        public static string Cardinal(float heading)
        {
            string[] names = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };
            return names[Mathf.RoundToInt(heading / 45f) % 8];
        }
    }
}
