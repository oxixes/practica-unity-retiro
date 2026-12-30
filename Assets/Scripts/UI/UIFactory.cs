using UnityEngine;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>Small helpers to build the uGUI interface in code, with sprites generated at runtime.</summary>
    public static class UIFactory
    {
        public static readonly Color PanelColor = new(0.05f, 0.08f, 0.11f, 0.78f);
        public static readonly Color Accent = new(0.36f, 0.82f, 1f);
        public static readonly Color VisitedColor = new(0.5f, 0.92f, 0.45f);
        public static readonly Color Warning = new(1f, 0.74f, 0.3f);
        public static readonly Color Muted = new(0.78f, 0.82f, 0.86f);

        static Sprite rounded, roundedFrame, circle, ring, arrow;

        /// <summary>Set by RetiroHUD before any label is built.</summary>
        public static Font Font { get; set; }
        public static Sprite Rounded => rounded ? rounded : rounded = MakeRounded(64, 14, 0);
        public static Sprite RoundedFrame => roundedFrame ? roundedFrame : roundedFrame = MakeRounded(64, 14, 3);
        public static Sprite Circle => circle ? circle : circle = MakeCircle(64, 0);
        public static Sprite Ring => ring ? ring : ring = MakeCircle(64, 7);
        public static Sprite Arrow => arrow ? arrow : arrow = MakeArrow(64);

        static Texture2D NewTex(int size) =>
            new(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };

        /// <summary>Rounded rectangle, filled or, with thickness &gt; 0, only its border (focus frame).</summary>
        static Sprite MakeRounded(int size, int radius, float thickness)
        {
            var tex = NewTex(size);
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, radius, size - radius), cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                float a = Mathf.Clamp01(radius - d + 0.5f);
                if (thickness > 0)
                {
                    float edge = Mathf.Min(Mathf.Min(x + 0.5f, size - x - 0.5f), Mathf.Min(y + 0.5f, size - y - 0.5f));
                    float inner = d > 0 ? radius - d : edge;
                    a *= Mathf.Clamp01(thickness - inner + 0.5f);
                }
                px[y * size + x] = new Color32(255, 255, 255, (byte)(255 * a));
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
        }

        static Sprite MakeCircle(int size, float thickness)
        {
            var tex = NewTex(size);
            var px = new Color32[size * size];
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                float a = Mathf.Clamp01(r - 0.5f - d + 0.5f);
                if (thickness > 0) a *= Mathf.Clamp01(d - (r - 0.5f - thickness) + 0.5f);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(255 * a));
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
        }

        /// <summary>Arrow pointing up (+Y), used for the visitor on the maps.</summary>
        static Sprite MakeArrow(int size)
        {
            var tex = NewTex(size);
            var px = new Color32[size * size];
            Vector2 tip = new(size * 0.5f, size * 0.96f), left = new(size * 0.1f, size * 0.06f), right = new(size * 0.9f, size * 0.06f), notch = new(size * 0.5f, size * 0.3f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                bool inside = InTri(p, tip, left, notch) || InTri(p, tip, notch, right);
                px[y * size + x] = inside ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
        }

        static bool InTri(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float s1 = Cross(b - a, p - a), s2 = Cross(c - b, p - b), s3 = Cross(a - c, p - c);
            return (s1 >= 0 && s2 >= 0 && s3 >= 0) || (s1 <= 0 && s2 <= 0 && s3 <= 0);
        }

        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        public static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static void Stretch(RectTransform rt, float margin = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(margin, margin);
            rt.offsetMax = new Vector2(-margin, -margin);
        }

        public static Image Image(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            if (sprite != null && sprite.border != Vector4.zero) img.type = UnityEngine.UI.Image.Type.Sliced;
            return img;
        }

        public static Image Panel(Transform parent, string name) => Image(parent, name, Rounded, PanelColor);

        public static Text Label(Transform parent, string name, string text, int size, Color color,
            TextAnchor align = TextAnchor.UpperLeft, FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.raycastTarget = false;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        /// <summary>Only for text drawn straight over the map image: panels already give enough contrast.</summary>
        public static void AddShadow(Text t)
        {
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.7f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);
        }

        /// <summary>Vertical stack that grows with its content.</summary>
        public static VerticalLayoutGroup Stack(GameObject go, int padding, float spacing)
        {
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(padding, padding, padding - 4, padding);
            v.spacing = spacing;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            var fit = go.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return v;
        }

        public static Canvas Canvas(Transform parent, string name, int order)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            var s = go.GetComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.matchWidthOrHeight = 0.5f;
            go.AddComponent<CanvasAspect>();
            return c;
        }
    }
}
