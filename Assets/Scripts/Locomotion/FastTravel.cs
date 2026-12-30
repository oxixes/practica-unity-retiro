using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Retiro
{
    /// <summary>
    /// Jump to the viewpoint of a place behind a fade to black, which avoids the motion sickness of a visible fast move.
    /// Keys 1-9 and 0 reach the first ten destinations, and the map (M) reaches all of them.
    /// </summary>
    public class FastTravel : MonoBehaviour
    {
        [Serializable]
        public class Destination
        {
            public string id;
            public string name;
            public Vector3 position;
            public float yaw;
        }

        public static FastTravel Instance { get; private set; }
        public Destination[] destinations = Array.Empty<Destination>();
        public float fadeOut = 0.35f, hold = 0.15f, fadeIn = 0.45f;

        /// <summary>Raised after arriving (name of the destination).</summary>
        public event Action<Destination> Arrived;

        void Awake() => Instance = this;

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || UIState.BlocksMovement) return;
            for (int i = 0; i < Mathf.Min(10, destinations.Length); i++)
            {
                var key = i == 9 ? kb.digit0Key : kb[(Key)((int)Key.Digit1 + i)];
                if (key.wasPressedThisFrame) { TravelTo(destinations[i]); break; }
            }
        }

        public Destination Find(string id) => Array.Find(destinations, d => d.id == id);

        public void TravelTo(Destination d)
        {
            if (d == null || UIState.Travelling) return;
            StartCoroutine(Travel(d));
        }

        IEnumerator Travel(Destination d)
        {
            UIState.Travelling = true;
            var fader = ScreenFader.Instance;
            if (fader) yield return fader.Fade(1, fadeOut);
            PlayerLocomotion.Instance.Teleport(d.position, d.yaw);
            yield return new WaitForSecondsRealtime(hold);
            UIState.Travelling = false;
            Arrived?.Invoke(d);
            if (fader) yield return fader.Fade(0, fadeIn);
        }
    }
}
