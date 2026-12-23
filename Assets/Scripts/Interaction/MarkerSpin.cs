using UnityEngine;

namespace Retiro
{
    /// <summary>Floating marker over a point of interest. It stays still and grows while its place is targeted.</summary>
    public class MarkerSpin : MonoBehaviour
    {
        public PointOfInterest poi;
        Vector3 baseScale;

        void Start() => baseScale = transform.localScale;

        void Update()
        {
            float k = poi && poi.Highlighted ? 1.35f : 1f;
            float rate = UIState.ReducedMotion ? 1000f : 10f;
            transform.localScale = Vector3.Lerp(transform.localScale, baseScale * k, Mathf.Min(1, rate * Time.deltaTime));
        }
    }
}
