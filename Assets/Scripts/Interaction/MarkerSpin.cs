using UnityEngine;

namespace Retiro
{
    /// <summary>Floating marker over a point of interest: spins, bobs and grows while its place is targeted.</summary>
    public class MarkerSpin : MonoBehaviour
    {
        public PointOfInterest poi;
        public float spinSpeed = 60f;
        Vector3 basePos, baseScale;

        void Start()
        {
            basePos = transform.position;
            baseScale = transform.localScale;
        }

        void Update()
        {
            float t = Time.time;
            transform.position = basePos + Vector3.up * Mathf.Sin(t * 1.6f) * 0.35f;
            transform.Rotate(0, spinSpeed * Time.deltaTime, 0, Space.World);
            float k = poi && poi.Highlighted ? 1.35f + Mathf.Sin(t * 8f) * 0.1f : 1f;
            transform.localScale = Vector3.Lerp(transform.localScale, baseScale * k, 10f * Time.deltaTime);
        }
    }
}
