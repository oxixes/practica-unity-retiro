using UnityEngine;

namespace Retiro
{
    /// <summary>
    /// Double door that swings open when the visitor comes close and closes again when they leave.
    /// It is not the interaction verb of the project: doors simply get out of the way.
    /// </summary>
    public class AutoDoor : MonoBehaviour
    {
        public Transform leafLeft;
        public Transform leafRight;
        public float openAngle = 100f;
        public float triggerRadius = 3.5f;
        public float speed = 3f;

        Transform player;
        float t;

        void Update()
        {
            if (player == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p == null) return;
                player = p.transform;
            }
            Vector3 d = player.position - transform.position;
            d.y = 0;
            float target = d.sqrMagnitude < triggerRadius * triggerRadius ? 1f : 0f;
            // open away from the visitor
            float side = Vector3.Dot(d, transform.forward) >= 0 ? -1f : 1f;
            t = Mathf.MoveTowards(t, target, speed * Time.deltaTime);
            float a = Mathf.SmoothStep(0, openAngle, t) * side;
            if (leafLeft) leafLeft.localRotation = Quaternion.Euler(0, -a, 0);
            if (leafRight) leafRight.localRotation = Quaternion.Euler(0, a, 0);
        }
    }
}
