using UnityEngine;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>
    /// Keeps the 1920×1080 layout inside the window whatever its shape:
    /// narrower than 16:9 it fits the width, wider it fits the height.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class CanvasAspect : MonoBehaviour
    {
        CanvasScaler scaler;

        void Awake() => scaler = GetComponent<CanvasScaler>();

        void Update()
        {
            float aspect = Screen.height > 0 ? (float)Screen.width / Screen.height : 16f / 9f;
            scaler.matchWidthOrHeight = aspect < 16f / 9f ? 0f : 1f;
        }
    }
}
