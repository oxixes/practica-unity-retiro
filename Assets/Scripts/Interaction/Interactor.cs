using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Retiro
{
    /// <summary>
    /// Verb "Ver" (to look at). A ray from the centre of the view finds the point of interest in front of the visitor;
    /// E or a click executes the verb: highlight, camera framing, chime, information card and "visited" state.
    /// E, click, Space or Esc close the card.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class Interactor : MonoBehaviour
    {
        public static Interactor Instance { get; private set; }

        public float range = 34f;
        public LayerMask mask = ~(1 << 2);

        public PointOfInterest Current { get; private set; }
        public float CurrentDistance { get; private set; }
        public PointOfInterest Viewing { get; private set; }

        public event Action<PointOfInterest> TargetChanged;
        /// <summary>The verb was executed. The bool is true the first time the place is seen.</summary>
        public event Action<PointOfInterest, bool> Viewed;
        public event Action ViewClosed;

        Camera cam;
        InspectView view;
        AudioSource audioSource;
        AudioClip chimeNew, chimeAgain;
        bool wasLocked;

        void Awake()
        {
            Instance = this;
            cam = GetComponent<Camera>();
            view = GetComponent<InspectView>();
            if (!view) view = gameObject.AddComponent<InspectView>();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0;
            chimeNew = Chime(new[] { 659.25f, 880f, 1318.5f });
            chimeAgain = Chime(new[] { 659.25f, 880f });
        }

        /// <summary>Short bell-like sound generated in code (no third-party audio).</summary>
        static AudioClip Chime(float[] notes)
        {
            const int rate = 44100;
            float noteLen = 0.12f, tail = 0.6f;
            int samples = (int)(rate * (noteLen * notes.Length + tail));
            var data = new float[samples];
            for (int n = 0; n < notes.Length; n++)
            {
                int start = (int)(rate * noteLen * n);
                for (int i = start; i < samples; i++)
                {
                    float t = (i - start) / (float)rate;
                    float env = Mathf.Exp(-t * 6f) * Mathf.Clamp01(t * 200f);
                    data[i] += 0.22f * env * (Mathf.Sin(2 * Mathf.PI * notes[n] * t) + 0.3f * Mathf.Sin(4 * Mathf.PI * notes[n] * t));
                }
            }
            var clip = AudioClip.Create("Campanilla", samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            bool ePressed = kb != null && kb.eKey.wasPressedThisFrame;
            bool click = mouse != null && mouse.leftButton.wasPressedThisFrame && wasLocked;

            if (Viewing != null)
            {
                bool close = ePressed || click || (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                             || (mouse != null && mouse.rightButton.wasPressedThisFrame);
                if (close) CloseView();
                return;
            }

            if (UIState.MenuOpen || UIState.Travelling)
            {
                SetTarget(null, 0);
                return;
            }

            PointOfInterest found = null;
            float dist = 0;
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.SphereCast(ray, 0.2f, out var hit, range, mask, QueryTriggerInteraction.Collide))
            {
                found = hit.collider.GetComponentInParent<PointOfInterest>();
                dist = hit.distance;
            }
            SetTarget(found, dist);

            if (Current != null && (ePressed || click)) View(Current);
        }

        void LateUpdate() => wasLocked = Cursor.lockState == CursorLockMode.Locked;

        void SetTarget(PointOfInterest poi, float dist)
        {
            CurrentDistance = dist;
            if (poi == Current) return;
            if (Current) Current.SetHighlight(false);
            Current = poi;
            if (Current) Current.SetHighlight(true);
            TargetChanged?.Invoke(Current);
        }

        public void View(PointOfInterest poi)
        {
            bool first = !poi.Visited;
            Viewing = poi;
            UIState.Inspecting = true;
            poi.MarkVisited();
            view.Begin(poi);
            audioSource.PlayOneShot(first ? chimeNew : chimeAgain, 0.8f);
            Viewed?.Invoke(poi, first);
        }

        public void CloseView()
        {
            if (Viewing == null) return;
            Viewing = null;
            view.End();
            UIState.Inspecting = false;
            ViewClosed?.Invoke();
        }
    }
}
