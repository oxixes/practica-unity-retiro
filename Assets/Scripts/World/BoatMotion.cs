using UnityEngine;

namespace Retiro
{
    /// <summary>Rowing boats: gentle bobbing and, optionally, a slow loop around the pond.</summary>
    public class BoatMotion : MonoBehaviour
    {
        public bool drift;
        public Vector3 loopCentre;
        public Vector2 loopRadii = new(30, 60);
        public float loopSpeed = 0.012f;   // revolutions per second (slow)
        public float bobAmplitude = 0.05f;

        Vector3 basePos;
        float phase, clock;

        void Start()
        {
            basePos = transform.position;
            phase = Random.value * Mathf.PI * 2;
            if (drift && loopCentre == Vector3.zero) loopCentre = basePos;
        }

        void Update()
        {
            if (UIState.ReducedMotion) return;
            clock += Time.deltaTime;
            float t = clock;
            Vector3 p = basePos;
            if (drift)
            {
                float a = phase + t * loopSpeed * Mathf.PI * 2;
                p = loopCentre + new Vector3(Mathf.Cos(a) * loopRadii.x, 0, Mathf.Sin(a) * loopRadii.y);
                Vector3 tangent = new(-Mathf.Sin(a) * loopRadii.x, 0, Mathf.Cos(a) * loopRadii.y);
                // the boat model points to +X: align +X with the direction of travel
                transform.rotation = Quaternion.LookRotation(tangent) * Quaternion.Euler(0, -90, 0);
            }
            p.y = basePos.y + Mathf.Sin(t * 1.3f + phase) * bobAmplitude;
            transform.position = p;
            if (!drift)
                transform.rotation = Quaternion.Euler(Mathf.Sin(t * 0.9f + phase) * 1.5f, transform.eulerAngles.y, Mathf.Sin(t * 1.1f + phase) * 2f);
        }
    }
}
