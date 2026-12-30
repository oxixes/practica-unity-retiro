using System;
using System.Collections.Generic;
using UnityEngine;

namespace Retiro
{
    /// <summary>
    /// A place that can be looked at with the verb "Ver". Holds the information card,
    /// the highlight shown while it is targeted and the visited state shown by its floating marker.
    /// </summary>
    public class PointOfInterest : MonoBehaviour
    {
        public static readonly List<PointOfInterest> All = new();
        public static event Action<PointOfInterest> AnyVisited;

        [Header("Ficha")]
        public string id;
        public int number;
        public string title;
        public string subtitle;
        [TextArea(3, 8)] public string description;

        [Header("Vista")]
        public Vector3 focusPoint;          // world point the camera frames when looking
        public float viewDistance = 14f;    // preferred camera distance while looking

        [Header("Marcador")]
        public Renderer markerRenderer;
        public Material markerMaterial;
        public Material visitedMaterial;
        public Mesh visitedMesh;            // another shape, so "seen" does not depend on colour alone

        public bool Visited { get; private set; }
        public bool Highlighted { get; private set; }

        Renderer[] renderers;
        MaterialPropertyBlock mpb;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color Glow = new(1.3f, 1.28f, 1.18f, 1f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { All.Clear(); AnyVisited = null; }

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() => All.Remove(this);

        void Awake()
        {
            var list = new List<Renderer>();
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                if (r != markerRenderer && r is MeshRenderer) list.Add(r);
            renderers = list.ToArray();
            mpb = new MaterialPropertyBlock();
        }

        /// <summary>Brightens the place while it is targeted (each material keeps its own colour).</summary>
        public void SetHighlight(bool on)
        {
            if (on == Highlighted) return;
            Highlighted = on;
            foreach (var r in renderers)
            {
                if (r == null) continue;
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (!on || mats[i] == null || !mats[i].HasProperty(BaseColor)) { r.SetPropertyBlock(null, i); continue; }
                    mpb.Clear();
                    Color c = mats[i].GetColor(BaseColor);
                    mpb.SetColor(BaseColor, new Color(c.r * Glow.r, c.g * Glow.g, c.b * Glow.b, c.a));
                    r.SetPropertyBlock(mpb, i);
                }
            }
        }

        public void MarkVisited()
        {
            if (Visited) return;
            Visited = true;
            if (markerRenderer && visitedMaterial) markerRenderer.sharedMaterial = visitedMaterial;
            if (markerRenderer && visitedMesh) markerRenderer.GetComponent<MeshFilter>().sharedMesh = visitedMesh;
            AnyVisited?.Invoke(this);
        }

        public static int VisitedCount
        {
            get { int n = 0; foreach (var p in All) if (p.Visited) n++; return n; }
        }
    }
}
