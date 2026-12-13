using UnityEngine;

namespace Retiro
{
    /// <summary>Moves the normal map of the water so the pond surface ripples slowly.</summary>
    [RequireComponent(typeof(Renderer))]
    public class WaterScroll : MonoBehaviour
    {
        public Vector2 speed = new(0.006f, 0.004f);
        static readonly int BumpST = Shader.PropertyToID("_BumpMap_ST");
        Material mat;
        Vector4 st;

        void Start()
        {
            mat = GetComponent<Renderer>().sharedMaterial;
            st = mat.GetVector(BumpST);
        }

        void Update()
        {
            if (mat == null) return;
            Vector2 o = speed * Time.time;
            mat.SetVector(BumpST, new Vector4(st.x, st.y, o.x % 1f, o.y % 1f));
        }

        void OnDisable()
        {
            if (mat != null) mat.SetVector(BumpST, st);
        }
    }
}
