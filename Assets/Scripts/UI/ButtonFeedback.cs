using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>
    /// States of a button that do not depend on colour alone: faint frame and hand cursor on hover,
    /// solid frame with keyboard focus, slight shrink while pressed.
    /// </summary>
    public class ButtonFeedback : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        Image frame;
        bool hover, focused, pressed;

        public static ButtonFeedback Attach(Selectable target, Sprite frameSprite, float outset = 5)
        {
            var fb = target.gameObject.AddComponent<ButtonFeedback>();
            fb.frame = UIFactory.Image(target.transform, "Foco", frameSprite, Color.white);
            UIFactory.Stretch(fb.frame.rectTransform, -outset);
            fb.frame.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            fb.Refresh();
            return fb;
        }

        public void OnPointerEnter(PointerEventData e) { hover = true; WebBridge.SetPointerCursor(true); Refresh(); }
        public void OnPointerExit(PointerEventData e) { hover = false; pressed = false; WebBridge.SetPointerCursor(false); Refresh(); }
        public void OnPointerDown(PointerEventData e) { pressed = true; Refresh(); }
        public void OnPointerUp(PointerEventData e) { pressed = false; Refresh(); }
        public void OnSelect(BaseEventData e) { focused = true; Refresh(); }
        public void OnDeselect(BaseEventData e) { focused = false; Refresh(); }

        void OnDisable()
        {
            if (hover) WebBridge.SetPointerCursor(false);
            hover = pressed = focused = false;
            Refresh();
        }

        void Refresh()
        {
            if (!frame) return;
            frame.enabled = hover || focused;
            frame.color = new Color(1, 1, 1, focused ? 1f : 0.45f);
            transform.localScale = Vector3.one * (pressed ? 0.97f : 1f);
        }
    }
}
