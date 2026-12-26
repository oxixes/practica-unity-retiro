using UnityEngine;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>
    /// Scales the 1920×1080 layout to fit the window, but never below MinScale so text stays at 12 px or more.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class CanvasAspect : MonoBehaviour
    {
        public const float MinScale = 0.6f;
        static readonly Vector2 Reference = new(1920, 1080);

        CanvasScaler scaler;

        void Awake()
        {
            scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            Apply();
        }

        void Update() => Apply();

        void Apply()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            float fit = Mathf.Min(Screen.width / Reference.x, Screen.height / Reference.y);
            scaler.scaleFactor = Mathf.Max(MinScale, fit);
        }
    }
}
