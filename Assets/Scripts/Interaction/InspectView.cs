using System.Collections;
using UnityEngine;

namespace Retiro
{
    /// <summary>
    /// Camera move of the verb "Ver": the view turns smoothly towards the place and, if it is far,
    /// moves part of the way closer (never through walls). Closing returns the camera to the visitor's eyes.
    /// </summary>
    public class InspectView : MonoBehaviour
    {
        public float duration = 0.8f;
        public float maxApproach = 12f;
        public bool Active { get; private set; }

        Vector3 restLocalPos;
        Quaternion restLocalRot;
        Coroutine running;

        public void Begin(PointOfInterest poi)
        {
            if (Active) return;
            Active = true;
            restLocalPos = transform.localPosition;
            restLocalRot = transform.localRotation;

            Vector3 from = transform.position;
            Vector3 toFocus = poi.focusPoint - from;
            float dist = toFocus.magnitude;
            float approach = Mathf.Clamp(dist - poi.viewDistance, 0, maxApproach);
            if (approach > 0 && Physics.SphereCast(from, 0.4f, toFocus.normalized, out var hit, approach, ~(1 << 2), QueryTriggerInteraction.Ignore))
                approach = Mathf.Max(0, hit.distance - 1f);
            Vector3 target = from + toFocus.normalized * approach;
            target.y = Mathf.Max(target.y, from.y);
            Quaternion look = Quaternion.LookRotation(poi.focusPoint - target);
            Run(Move(target, look, true));
        }

        public void End()
        {
            if (!Active) return;
            Run(Move(Vector3.zero, Quaternion.identity, false));
        }

        void Run(IEnumerator r)
        {
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(r);
        }

        IEnumerator Move(Vector3 targetWorld, Quaternion targetRotWorld, bool entering)
        {
            Vector3 p0 = transform.position;
            Quaternion r0 = transform.rotation;
            float length = UIState.ReducedMotion ? 0 : duration;
            for (float t = 0; t < length; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0, 1, t / length);
                Vector3 p1 = entering ? targetWorld : transform.parent.TransformPoint(restLocalPos);
                Quaternion r1 = entering ? targetRotWorld : transform.parent.rotation * restLocalRot;
                transform.SetPositionAndRotation(Vector3.Lerp(p0, p1, k), Quaternion.Slerp(r0, r1, k));
                yield return null;
            }
            if (entering) transform.SetPositionAndRotation(targetWorld, targetRotWorld);
            else
            {
                transform.localPosition = restLocalPos;
                transform.localRotation = restLocalRot;
                Active = false;
            }
            running = null;
        }
    }
}
