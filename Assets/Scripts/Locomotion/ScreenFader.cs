using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>Full-screen black fade used to hide teleports (avoids the motion sickness of a visible jump).</summary>
    public class ScreenFader : MonoBehaviour
    {
        public static ScreenFader Instance { get; private set; }
        Image image;

        void Awake()
        {
            Instance = this;
            var canvasGo = new GameObject("Fundido", typeof(Canvas));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            var imgGo = new GameObject("Negro", typeof(RectTransform), typeof(Image));
            imgGo.transform.SetParent(canvasGo.transform, false);
            var rt = (RectTransform)imgGo.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            image = imgGo.GetComponent<Image>();
            image.color = new Color(0, 0, 0, 0);
            image.raycastTarget = false;
        }

        public IEnumerator Fade(float to, float duration)
        {
            float from = image.color.a;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                image.color = new Color(0, 0, 0, Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t / duration)));
                yield return null;
            }
            image.color = new Color(0, 0, 0, to);
        }
    }
}
