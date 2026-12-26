using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>
    /// Heads-up display. It answers the two questions of the visit:
    ///  - Where am I?  zone and garden area, plan coordinates, compass heading, minimap with the visitor and the places.
    ///  - What can I do? reticle that reacts to places, action prompt "[E] Ver", information card, progress and messages.
    /// Everything is built in code when the scene starts.
    /// </summary>
    public class RetiroHUD : MonoBehaviour
    {
        public static RetiroHUD Instance { get; private set; }

        [Header("Datos")]
        public TextAsset layoutJson;
        public Texture2D mapTexture;
        [Tooltip("World rectangle covered by the map texture: x0, z0, width, depth (metres).")]
        public Rect mapWorld;

        [Header("Minimapa")]
        public float minimapSize = 300f;
        public float minimapScale = 1.4f;    // UI pixels per metre

        public RetiroLayout Layout { get; private set; }
        public ZoneTracker Zones { get; private set; }
        public Canvas Canvas { get; private set; }

        Transform player;
        Text zoneText, areaText, coordText, headingText, progressText, hintText, promptName, promptDist;
        Image zonePanel;
        RectTransform crosshairDot, crosshairRing, prompt, card, toast, minimapMap, minimapArrow;
        Text cardNumber, cardTitle, cardSubtitle, cardBody, cardFooter, toastText;
        CanvasGroup promptGroup, cardGroup, toastGroup;
        readonly Dictionary<PointOfInterest, Image> minimapIcons = new();
        readonly Queue<string> toasts = new();
        bool toastRunning;
        Coroutine cardFade;
        string lastZone;
        PointOfInterest lastTarget;
        float ringPulse;

        void Awake()
        {
            Instance = this;
            Layout = RetiroLayout.Parse(layoutJson.text);
            Zones = new ZoneTracker(Layout);
            Canvas = UIFactory.Canvas(transform, "HUD", 10);
            BuildZonePanel();
            BuildProgressPanel();
            BuildCrosshair();
            BuildPrompt();
            BuildCard();
            BuildToast();
            BuildMinimap();
        }

        void Start()
        {
            player = PlayerLocomotion.Instance.transform;
            var it = Interactor.Instance;
            it.Viewed += OnViewed;
            it.ViewClosed += () => FadeCard(0, 0.2f);
            if (FastTravel.Instance) FastTravel.Instance.Arrived += d => ShowToast($"Has llegado a <b>{d.name}</b>");
            foreach (var poi in PointOfInterest.All) AddMinimapIcon(poi);
        }

        // ------------------------------------------------------------------ build

        void BuildZonePanel()
        {
            zonePanel = UIFactory.Panel(Canvas.transform, "Zona");
            var rt = zonePanel.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(32, -32);
            rt.sizeDelta = new Vector2(500, 0);
            UIFactory.Stack(zonePanel.gameObject, 20, 2);
            UIFactory.Label(rt, "Titulo", "ESTÁS EN", 20, UIFactory.Accent, style: FontStyle.Bold);
            zoneText = UIFactory.Label(rt, "Lugar", "", 32, Color.white, style: FontStyle.Bold);
            areaText = UIFactory.Label(rt, "Area", "", 21, UIFactory.Muted);
            var sep = UIFactory.Image(rt, "Separador", null, new Color(1, 1, 1, 0.15f));
            sep.gameObject.AddComponent<LayoutElement>().minHeight = 2;
            coordText = UIFactory.Label(rt, "Coordenadas", "", 20, UIFactory.Muted);
            headingText = UIFactory.Label(rt, "Rumbo", "", 20, UIFactory.Muted);
        }

        void BuildProgressPanel()
        {
            var panel = UIFactory.Panel(Canvas.transform, "Progreso");
            var rt = panel.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1, 1);
            rt.anchoredPosition = new Vector2(-32, -32);
            rt.sizeDelta = new Vector2(440, 0);
            UIFactory.Stack(panel.gameObject, 20, 2);
            UIFactory.Label(rt, "Titulo", "LUGARES VISTOS", 20, UIFactory.Accent, TextAnchor.UpperRight, FontStyle.Bold);
            progressText = UIFactory.Label(rt, "Cuenta", "", 34, Color.white, TextAnchor.UpperRight, FontStyle.Bold);
            hintText = UIFactory.Label(rt, "Atajos", "[M] mapa,  [H] ayuda,  [1]-[0] viajar", 20, UIFactory.Muted, TextAnchor.UpperRight);
        }

        void BuildCrosshair()
        {
            crosshairRing = UIFactory.Image(Canvas.transform, "Reticula aro", UIFactory.Ring, UIFactory.Accent).rectTransform;
            crosshairRing.sizeDelta = new Vector2(34, 34);
            crosshairDot = UIFactory.Image(Canvas.transform, "Reticula", UIFactory.Circle, Color.white).rectTransform;
            crosshairDot.sizeDelta = new Vector2(8, 8);
            var outline = crosshairDot.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.6f);
        }

        void BuildPrompt()
        {
            var panel = UIFactory.Panel(Canvas.transform, "Accion");
            prompt = panel.rectTransform;
            prompt.anchorMin = prompt.anchorMax = new Vector2(0.5f, 0.5f);
            prompt.pivot = new Vector2(0.5f, 1);
            prompt.anchoredPosition = new Vector2(0, -42);
            var h = panel.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(14, 20, 10, 10);
            h.spacing = 14;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;
            var fit = panel.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var key = UIFactory.Image(prompt, "Tecla", UIFactory.Rounded, UIFactory.Accent);
            var kl = key.gameObject.AddComponent<LayoutElement>();
            kl.minWidth = kl.preferredWidth = 40; kl.minHeight = kl.preferredHeight = 40;
            var keyText = UIFactory.Label(key.transform, "E", "E", 24, new Color(0.05f, 0.08f, 0.11f), TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Stretch(keyText.rectTransform);
            UIFactory.Label(prompt, "Verbo", "Ver", 26, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold).horizontalOverflow = HorizontalWrapMode.Overflow;
            promptName = UIFactory.Label(prompt, "Lugar", "", 24, Color.white, TextAnchor.MiddleLeft);
            promptName.horizontalOverflow = HorizontalWrapMode.Overflow;
            promptDist = UIFactory.Label(prompt, "Distancia", "", 20, UIFactory.Muted, TextAnchor.MiddleLeft);
            promptDist.horizontalOverflow = HorizontalWrapMode.Overflow;
            promptGroup = panel.gameObject.AddComponent<CanvasGroup>();
            promptGroup.alpha = 0;
        }

        void BuildCard()
        {
            var panel = UIFactory.Panel(Canvas.transform, "Ficha");
            panel.color = new Color(0.05f, 0.08f, 0.11f, 0.88f);
            card = panel.rectTransform;
            card.anchorMin = card.anchorMax = new Vector2(1, 0.5f);
            card.pivot = new Vector2(1, 0.5f);
            card.anchoredPosition = new Vector2(-40, 0);
            card.sizeDelta = new Vector2(560, 0);
            UIFactory.Stack(panel.gameObject, 30, 8);
            cardNumber = UIFactory.Label(card, "Numero", "", 20, UIFactory.Accent, style: FontStyle.Bold);
            cardTitle = UIFactory.Label(card, "Titulo", "", 36, Color.white, style: FontStyle.Bold);
            cardSubtitle = UIFactory.Label(card, "Subtitulo", "", 21, UIFactory.Muted, style: FontStyle.Italic);
            var sep = UIFactory.Image(card, "Separador", null, new Color(1, 1, 1, 0.15f));
            sep.gameObject.AddComponent<LayoutElement>().minHeight = 2;
            cardBody = UIFactory.Label(card, "Texto", "", 22, new Color(0.93f, 0.94f, 0.95f));
            cardBody.lineSpacing = 1.12f;
            cardFooter = UIFactory.Label(card, "Pie", "", 20, UIFactory.Muted);
            cardGroup = panel.gameObject.AddComponent<CanvasGroup>();
            cardGroup.alpha = 0;
        }

        void BuildToast()
        {
            var panel = UIFactory.Panel(Canvas.transform, "Aviso");
            toast = panel.rectTransform;
            toast.anchorMin = toast.anchorMax = new Vector2(0.5f, 1);
            toast.pivot = new Vector2(0.5f, 1);
            toast.anchoredPosition = new Vector2(0, -36);
            var h = panel.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(26, 26, 12, 12);
            h.childControlWidth = h.childControlHeight = true;
            var fit = panel.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            toastText = UIFactory.Label(toast, "Texto", "", 24, Color.white, TextAnchor.MiddleCenter);
            toastText.horizontalOverflow = HorizontalWrapMode.Overflow;
            toastGroup = panel.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0;
        }

        void BuildMinimap()
        {
            var frame = UIFactory.Panel(Canvas.transform, "Minimapa");
            var rt = frame.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1, 0);
            rt.anchoredPosition = new Vector2(-32, 32);
            rt.sizeDelta = new Vector2(minimapSize + 16, minimapSize + 56);

            var view = UIFactory.Rect(rt, "Vista", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(minimapSize, minimapSize));
            view.gameObject.AddComponent<RectMask2D>();
            var bg = UIFactory.Image(view, "Fondo", null, new Color(0.3f, 0.36f, 0.27f));
            UIFactory.Stretch(bg.rectTransform);

            var map = new GameObject("Plano", typeof(RectTransform), typeof(RawImage));
            minimapMap = (RectTransform)map.transform;
            minimapMap.SetParent(view, false);
            minimapMap.anchorMin = minimapMap.anchorMax = new Vector2(0.5f, 0.5f);
            minimapMap.pivot = Vector2.zero;
            minimapMap.sizeDelta = new Vector2(mapWorld.width, mapWorld.height) * minimapScale;
            var raw = map.GetComponent<RawImage>();
            raw.texture = mapTexture;
            raw.raycastTarget = false;

            minimapArrow = UIFactory.Image(view, "Visitante", UIFactory.Arrow, new Color(1f, 0.35f, 0.25f)).rectTransform;
            minimapArrow.sizeDelta = new Vector2(24, 24);
            minimapArrow.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.7f);

            // north of the real park: the plan is turned so the pond is axis-aligned
            float n = Layout.northOffset * Mathf.Deg2Rad;
            var north = UIFactory.Label(view, "Norte", "N", 22, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            north.rectTransform.sizeDelta = new Vector2(30, 30);
            north.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(n), Mathf.Cos(n)) * (minimapSize * 0.5f - 18);

            // scale bar
            float barPx = 50 * minimapScale;
            var bar = UIFactory.Image(rt, "Escala", null, Color.white).rectTransform;
            bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(0, 0);
            bar.anchoredPosition = new Vector2(16, 18);
            bar.sizeDelta = new Vector2(barPx, 4);
            var barText = UIFactory.Label(rt, "Escala texto", "50 m", 20, UIFactory.Muted);
            barText.rectTransform.anchorMin = barText.rectTransform.anchorMax = barText.rectTransform.pivot = new Vector2(0, 0);
            barText.rectTransform.anchoredPosition = new Vector2(24 + barPx, 8);
            barText.rectTransform.sizeDelta = new Vector2(120, 28);
            var mLabel = UIFactory.Label(rt, "Rotulo", "Plano 1 u = 1 m", 20, UIFactory.Muted, TextAnchor.LowerRight);
            mLabel.rectTransform.anchorMin = mLabel.rectTransform.anchorMax = mLabel.rectTransform.pivot = new Vector2(1, 0);
            mLabel.rectTransform.anchoredPosition = new Vector2(-14, 8);
            mLabel.rectTransform.sizeDelta = new Vector2(220, 28);
        }

        void AddMinimapIcon(PointOfInterest poi)
        {
            var dot = UIFactory.Image(minimapMap, "POI " + poi.number, UIFactory.Circle, UIFactory.Accent);
            var rt = dot.rectTransform;
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.sizeDelta = new Vector2(30, 30);
            rt.anchoredPosition = MapToUI(poi.focusPoint, minimapScale);
            dot.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
            var label = UIFactory.Label(rt, "Numero", poi.number.ToString(), 20, new Color(0.05f, 0.08f, 0.11f), TextAnchor.MiddleCenter, FontStyle.Bold);
            Object.Destroy(label.GetComponent<Shadow>());
            UIFactory.Stretch(label.rectTransform);
            minimapIcons[poi] = dot;
        }

        /// <summary>Position of a world point on a map image of the given scale (UI pixels per metre).</summary>
        public Vector2 MapToUI(Vector3 world, float scale) =>
            new((world.x - mapWorld.x) * scale, (world.z - mapWorld.y) * scale);

        // ------------------------------------------------------------------ update

        void Update()
        {
            if (!player) return;
            Vector3 pos = player.position;
            var p = new Vector2(pos.x, pos.z);

            string zone = Zones.Zone(p);
            if (zone != lastZone)
            {
                lastZone = zone;
                zoneText.text = zone;
                areaText.text = Zones.Area(p);
            }
            float edge = Zones.DistanceToEdge(p);
            bool nearEdge = edge < 4;
            zonePanel.color = nearEdge ? new Color(0.35f, 0.2f, 0.05f, 0.85f) : UIFactory.PanelColor;
            coordText.text = nearEdge
                ? "<color=#FFBD4D>Límite de la zona visitable</color>"
                : $"Coordenadas del plano  X {pos.x:0},  Z {pos.z:0} m";
            float heading = Zones.Heading(PlayerLocomotion.Instance.Yaw);
            headingText.text = $"Rumbo  {ZoneTracker.Cardinal(heading)}  {heading:0}°" + (PlayerLocomotion.Instance.IsRunning ? ",  corriendo" : "");

            int seen = PointOfInterest.VisitedCount, total = PointOfInterest.All.Count;
            progressText.text = $"{seen} / {total}";

            UpdateReticle();
            UpdateMinimap(pos);
        }

        void UpdateReticle()
        {
            var it = Interactor.Instance;
            bool viewing = it.Viewing != null;
            bool hidden = viewing || UIState.MenuOpen;
            var target = hidden ? null : it.Current;
            crosshairDot.gameObject.SetActive(!hidden);
            crosshairRing.gameObject.SetActive(target != null);
            if (target != lastTarget)
            {
                lastTarget = target;
                ringPulse = UIState.ReducedMotion ? 0 : 1;
            }
            if (target != null)
            {
                // one pulse when a place is acquired, then the ring stays still
                ringPulse = Mathf.MoveTowards(ringPulse, 0, Time.unscaledDeltaTime * 4);
                crosshairRing.localScale = Vector3.one * (1 + 0.3f * ringPulse * ringPulse);
                crosshairRing.GetComponent<Image>().color = target.Visited ? UIFactory.VisitedColor : UIFactory.Accent;
                promptName.text = target.title;
                promptDist.text = target.Visited ? $"a {it.CurrentDistance:0} m, ya visto" : $"a {it.CurrentDistance:0} m";
            }
            promptGroup.alpha = Mathf.MoveTowards(promptGroup.alpha, target != null ? 1 : 0, Time.unscaledDeltaTime * 8);
        }

        void UpdateMinimap(Vector3 pos)
        {
            minimapMap.anchoredPosition = -MapToUI(pos, minimapScale);
            minimapArrow.localEulerAngles = new Vector3(0, 0, -PlayerLocomotion.Instance.Yaw);
            foreach (var kv in minimapIcons)
                if (kv.Key) kv.Value.color = kv.Key.Visited ? UIFactory.VisitedColor : UIFactory.Accent;
        }

        // ------------------------------------------------------------------ events

        void OnViewed(PointOfInterest poi, bool first)
        {
            cardNumber.text = $"LUGAR {poi.number} DE {PointOfInterest.All.Count}" + (first ? "  (NUEVO)" : "");
            cardTitle.text = poi.title;
            cardSubtitle.text = poi.subtitle;
            cardBody.text = poi.description;
            cardFooter.text = "[E], clic o [Esc] para volver al paseo";
            FadeCard(1, 0.3f);
            if (first) ShowToast($"Lugar visto: <b>{poi.title}</b>  ({PointOfInterest.VisitedCount}/{PointOfInterest.All.Count})");
        }

        void FadeCard(float to, float duration)
        {
            if (cardFade != null) StopCoroutine(cardFade);
            cardFade = StartCoroutine(Fade(cardGroup, to, duration));
        }

        public void ShowToast(string message)
        {
            toasts.Enqueue(message);
            if (!toastRunning) StartCoroutine(RunToasts());
        }

        IEnumerator RunToasts()
        {
            toastRunning = true;
            while (toasts.Count > 0)
            {
                toastText.text = toasts.Dequeue();
                yield return Fade(toastGroup, 1, 0.25f);
                yield return new WaitForSecondsRealtime(2.6f);
                yield return Fade(toastGroup, 0, 0.4f);
            }
            toastRunning = false;
        }

        static IEnumerator Fade(CanvasGroup g, float to, float duration)
        {
            float from = g.alpha;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                g.alpha = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            g.alpha = to;
        }
    }
}
