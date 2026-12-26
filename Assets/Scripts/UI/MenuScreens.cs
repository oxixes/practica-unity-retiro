using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>
    /// Full-screen panels: start screen, map of the visit (M) with travel to every place, and help (H).
    /// While one is open the visitor stops and the cursor is free to click.
    /// A hint is shown when the mouse is not captured (e.g. after Esc in the browser).
    /// </summary>
    [RequireComponent(typeof(RetiroHUD))]
    public class MenuScreens : MonoBehaviour
    {
        enum Screen { None, Start, Map, Help }

        RetiroHUD hud;
        Canvas canvas;
        GameObject startScreen, mapScreen, helpScreen;
        CanvasGroup captureHint;
        Screen open = Screen.None;
        RectTransform mapImage, mapArrow, mapContent;
        Vector2 mapContentSize;
        Button startButton;
        readonly List<Button> placeButtons = new();
        float mapScale;
        Text mapProgress;
        readonly List<(PointOfInterest poi, Image dot, Text status)> entries = new();

        void Start()
        {
            hud = GetComponent<RetiroHUD>();
            canvas = UIFactory.Canvas(transform, "Pantallas", 20);
            BuildCaptureHint();
            BuildHelp();
            BuildMap();
            BuildStart();
            // keyboard navigation is read here: the UI module misses quick key taps on WebGL
            if (EventSystem.current) EventSystem.current.sendNavigationEvents = false;
            UIState.ReducedMotionChanged += OnReducedMotion;
            UIState.SetReducedMotion(WebBridge.PrefersReducedMotion());
            Open(Screen.Start);
        }

        void OnDestroy() => UIState.ReducedMotionChanged -= OnReducedMotion;

        static void OnReducedMotion(bool on)
        {
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>())
                if (on) ps.Pause(); else ps.Play();
        }

        // ------------------------------------------------------------------ helpers

        static Button Button(Transform parent, string name, string text, int size, System.Action onClick, Color? color = null)
        {
            var img = UIFactory.Image(parent, name, UIFactory.Rounded, color ?? new Color(1, 1, 1, 0.08f));
            img.raycastTarget = true;
            var b = img.gameObject.AddComponent<Button>();
            var cb = b.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.6f, 1.6f, 1.6f);
            cb.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            cb.selectedColor = cb.highlightedColor;
            cb.colorMultiplier = 1.5f;
            b.colors = cb;
            ButtonFeedback.Attach(b, UIFactory.RoundedFrame);
            b.onClick.AddListener(() => onClick());
            if (!string.IsNullOrEmpty(text))
            {
                var t = UIFactory.Label(img.transform, "Texto", text, size, Color.white, TextAnchor.MiddleLeft);
                UIFactory.Stretch(t.rectTransform);
                t.rectTransform.offsetMin = new Vector2(16, 0);
            }
            return b;
        }

        GameObject FullScreen(string name, float dim)
        {
            var bg = UIFactory.Image(canvas.transform, name, null, new Color(0.02f, 0.04f, 0.05f, dim));
            bg.raycastTarget = true;
            UIFactory.Stretch(bg.rectTransform);
            bg.gameObject.SetActive(false);
            return bg.gameObject;
        }

        // ------------------------------------------------------------------ screens

        void BuildCaptureHint()
        {
            var panel = UIFactory.Panel(canvas.transform, "Aviso raton");
            var rt = panel.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(0, 40);
            rt.sizeDelta = new Vector2(620, 54);
            var t = UIFactory.Label(rt, "Texto", "Haz clic en la escena para mirar con el ratón.   [H] ayuda", 22, Color.white, TextAnchor.MiddleCenter);
            UIFactory.Stretch(t.rectTransform);
            captureHint = panel.gameObject.AddComponent<CanvasGroup>();
            captureHint.alpha = 0;
            captureHint.blocksRaycasts = false;
        }

        void BuildStart()
        {
            startScreen = FullScreen("Inicio", 0.72f);
            var panel = UIFactory.Panel(startScreen.transform, "Panel");
            panel.color = new Color(0.05f, 0.08f, 0.11f, 0.92f);
            var rt = panel.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(980, 0);
            UIFactory.Stack(panel.gameObject, 44, 12);
            UIFactory.Label(rt, "Antetitulo", "MADRID, PASEO VIRTUAL", 20, UIFactory.Accent, TextAnchor.UpperCenter, FontStyle.Bold);
            UIFactory.Label(rt, "Titulo", "Parque del Buen Retiro", 60, Color.white, TextAnchor.UpperCenter, FontStyle.Bold);
            UIFactory.Label(rt, "Subtitulo", "El Estanque Grande y los jardines del norte, de la calle de Alcalá a la Fuente de la Alcachofa", 24, UIFactory.Muted, TextAnchor.UpperCenter, FontStyle.Italic);
            UIFactory.Label(rt, "Texto",
                "Pasea por el parque y descubre sus <b>12 lugares</b> señalados con un rombo azul. " +
                "Cuando la retícula se ilumine sobre uno de ellos, pulsa <b>E</b> o haz clic para <b>verlo</b>: " +
                "la cámara lo encuadra y aparece su ficha. El rombo pasa a verde cuando ya lo has visto.",
                24, Color.white, TextAnchor.UpperCenter).lineSpacing = 1.15f;
            UIFactory.Label(rt, "Controles",
                "<b>WASD</b> o flechas para caminar, el <b>ratón</b> o las flechas laterales para mirar y <b>Mayús</b> para correr.\n" +
                "<b>E</b> o <b>clic</b> para ver, <b>M</b> para el mapa, <b>1-0</b> para ir a un lugar, <b>H</b> para la ayuda y <b>P</b> para pausar el entorno.",
                21, UIFactory.Muted, TextAnchor.UpperCenter).lineSpacing = 1.3f;
            var go = Button(rt, "Empezar", "", 0, Begin, UIFactory.Accent);
            startButton = go;
            go.gameObject.AddComponent<LayoutElement>().minHeight = 70;
            var label = UIFactory.Label(go.transform, "Texto", "Haz clic o pulsa Intro para empezar", 30, new Color(0.05f, 0.08f, 0.11f), TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Stretch(label.rectTransform);
            label.GetComponent<Shadow>().enabled = false;
            // a click anywhere starts too
            var anywhere = startScreen.AddComponent<Button>();
            anywhere.navigation = new Navigation { mode = Navigation.Mode.None };
            anywhere.onClick.AddListener(Begin);
        }

        void BuildHelp()
        {
            helpScreen = FullScreen("Ayuda", 0.6f);
            var panel = UIFactory.Panel(helpScreen.transform, "Panel");
            panel.color = new Color(0.05f, 0.08f, 0.11f, 0.94f);
            var rt = panel.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(1040, 0);
            UIFactory.Stack(panel.gameObject, 40, 10);
            UIFactory.Label(rt, "Titulo", "Ayuda", 44, Color.white, style: FontStyle.Bold);
            Section(rt, "MOVERSE",
                "<b>W A S D</b> o <b>flechas arriba/abajo</b>: caminar        <b>Mayús</b>: correr\n" +
                "<b>Ratón</b> (clic para capturarlo) o <b>flechas izquierda/derecha</b>: girar la vista\n" +
                "<b>M</b>: mapa con todos los lugares, donde un clic en uno te lleva hasta él\n" +
                "<b>1 2 3 ... 0</b>: viaje directo a los diez primeros lugares del recorrido\n" +
                "<b>P</b>: pausar o reanudar las animaciones del entorno (barcas, agua, fuentes)");
            Section(rt, "VER",
                "Mira hacia un lugar señalado con un rombo. Cuando la retícula muestre un aro y aparezca\n" +
                "<b>[E] Ver</b>, pulsa <b>E</b> o haz <b>clic</b>. <b>E</b>, clic o <b>Esc</b> cierran la ficha.");
            Section(rt, "LA INTERFAZ",
                "<b>Arriba a la izquierda</b>: dónde estás (lugar, jardín, coordenadas del plano en metros y rumbo).\n" +
                "<b>Arriba a la derecha</b>: lugares vistos.   <b>Abajo a la derecha</b>: minimapa con norte y escala.\n" +
                "<b>Centro</b>: retícula y acción disponible.   El rombo <color=#5CD1FF>azul</color> marca lo que falta por ver y el <color=#80EB73>verde</color>, lo ya visto.");
            UIFactory.Label(rt, "Cerrar", "[H] o [Esc] para volver al paseo", 20, UIFactory.Muted, TextAnchor.UpperRight);
        }

        static void Section(Transform parent, string title, string body)
        {
            UIFactory.Label(parent, title, title, 20, UIFactory.Accent, style: FontStyle.Bold);
            UIFactory.Label(parent, title + " texto", body, 23, Color.white).lineSpacing = 1.25f;
        }

        void BuildMap()
        {
            mapScreen = FullScreen("Mapa", 0.82f);
            mapContent = UIFactory.Rect(mapScreen.transform, "Contenido", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var root = mapContent;
            var world = hud.mapWorld;
            float h = 960f;
            mapScale = h / world.height;
            float w = world.width * mapScale;

            var frame = UIFactory.Panel(root, "Marco");
            var frt = frame.rectTransform;
            frt.anchorMin = frt.anchorMax = frt.pivot = new Vector2(0.5f, 0.5f);
            const float listWidth = 620, gap = 30;
            float total = w + 16 + gap + listWidth;
            mapContentSize = new Vector2(total, h + 52);
            mapContent.sizeDelta = mapContentSize;
            frt.anchoredPosition = new Vector2(-total / 2 + (w + 16) / 2, 0);
            frt.sizeDelta = new Vector2(w + 16, h + 52);

            var map = new GameObject("Plano", typeof(RectTransform), typeof(RawImage));
            mapImage = (RectTransform)map.transform;
            mapImage.SetParent(frt, false);
            mapImage.anchorMin = mapImage.anchorMax = mapImage.pivot = new Vector2(0.5f, 1);
            mapImage.anchoredPosition = new Vector2(0, -8);
            mapImage.sizeDelta = new Vector2(w, h);
            map.GetComponent<RawImage>().texture = hud.mapTexture;
            map.GetComponent<RawImage>().raycastTarget = false;

            foreach (var r in hud.Layout.regions)
            {
                var c = new Vector3((r.x0 + r.x1) / 2, 0, (r.z0 + r.z1) / 2);
                if (r.name.StartsWith("Orillas")) continue;
                MapTag(r.name, TwoLines(r.name.ToUpper()), c);
            }
            var pond = hud.Layout.pond;
            MapTag("Estanque", pond.name.ToUpper(), new Vector3((pond.x0 + pond.x1) / 2, 0, (pond.z0 + pond.z1) / 2 + 30));

            mapArrow = UIFactory.Image(mapImage, "Visitante", UIFactory.Arrow, new Color(1f, 0.35f, 0.25f)).rectTransform;
            mapArrow.anchorMin = mapArrow.anchorMax = Vector2.zero;
            mapArrow.sizeDelta = new Vector2(30, 30);
            mapArrow.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);

            float n = hud.Layout.northOffset * Mathf.Deg2Rad;
            var north = UIFactory.Label(frt, "Norte", "N", 30, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            north.rectTransform.sizeDelta = new Vector2(40, 40);
            north.rectTransform.anchorMin = north.rectTransform.anchorMax = new Vector2(1, 1);
            north.rectTransform.anchoredPosition = new Vector2(-40, -40);
            var nArrow = UIFactory.Image(frt, "Flecha norte", UIFactory.Arrow, Color.white).rectTransform;
            nArrow.anchorMin = nArrow.anchorMax = new Vector2(1, 1);
            nArrow.sizeDelta = new Vector2(22, 22);
            nArrow.anchoredPosition = new Vector2(-40, -74);
            nArrow.localEulerAngles = new Vector3(0, 0, -hud.Layout.northOffset);

            var bar = UIFactory.Image(frt, "Escala", null, Color.white).rectTransform;
            bar.anchorMin = bar.anchorMax = bar.pivot = Vector2.zero;
            bar.anchoredPosition = new Vector2(16, 20);
            bar.sizeDelta = new Vector2(100 * mapScale, 5);
            var bl = UIFactory.Label(frt, "Escala texto", "100 m   (1 u = 1 m)", 22, Color.white);
            bl.rectTransform.anchorMin = bl.rectTransform.anchorMax = bl.rectTransform.pivot = Vector2.zero;
            bl.rectTransform.anchoredPosition = new Vector2(28 + 100 * mapScale, 8);
            bl.rectTransform.sizeDelta = new Vector2(300, 30);

            // list of places
            var list = UIFactory.Panel(root, "Lugares");
            var lrt = list.rectTransform;
            lrt.anchorMin = lrt.anchorMax = lrt.pivot = new Vector2(0.5f, 0.5f);
            lrt.anchoredPosition = new Vector2(total / 2 - listWidth / 2, 0);
            lrt.sizeDelta = new Vector2(listWidth, 0);
            UIFactory.Stack(list.gameObject, 26, 6);
            UIFactory.Label(lrt, "Titulo", "Plano del paseo", 38, Color.white, style: FontStyle.Bold);
            mapProgress = UIFactory.Label(lrt, "Progreso", "", 22, UIFactory.Accent, style: FontStyle.Bold);
            UIFactory.Label(lrt, "Indicacion", "Haz clic en un lugar, o elígelo con las flechas e Intro, para viajar hasta él.", 22, UIFactory.Muted);

            var places = new List<PointOfInterest>(PointOfInterest.All);
            places.Sort((a, b) => a.number.CompareTo(b.number));
            foreach (var poi in places)
            {
                var target = poi;
                var b = Button(lrt, "Lugar " + poi.number, "", 0, () => TravelTo(target));
                b.gameObject.AddComponent<LayoutElement>().minHeight = 52;
                placeButtons.Add(b);
                var name = UIFactory.Label(b.transform, "Nombre", $"<b>{poi.number}.</b>  {poi.title}", 22, Color.white, TextAnchor.MiddleLeft);
                UIFactory.Stretch(name.rectTransform);
                name.rectTransform.offsetMin = new Vector2(16, 0);
                name.rectTransform.offsetMax = new Vector2(-110, 0);
                var status = UIFactory.Label(b.transform, "Estado", "", 22, UIFactory.Muted, TextAnchor.MiddleRight);
                UIFactory.Stretch(status.rectTransform);
                status.rectTransform.offsetMax = new Vector2(-16, 0);

                var dotBtn = Button(mapImage, "POI " + poi.number, "", 0, () => TravelTo(target), UIFactory.Accent);
                dotBtn.navigation = new Navigation { mode = Navigation.Mode.None };
                var dot = dotBtn.GetComponent<Image>();
                dot.sprite = UIFactory.Circle;
                dot.type = UnityEngine.UI.Image.Type.Simple;
                var frameImg = dotBtn.transform.Find("Foco").GetComponent<Image>();
                frameImg.sprite = UIFactory.Ring;
                frameImg.type = UnityEngine.UI.Image.Type.Simple;
                SetOnMap(dot.rectTransform, poi.focusPoint, new Vector2(34, 34));
                dot.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.7f);
                var num = UIFactory.Label(dot.transform, "Numero", poi.number.ToString(), 20, new Color(0.05f, 0.08f, 0.11f), TextAnchor.MiddleCenter, FontStyle.Bold);
                num.GetComponent<Shadow>().enabled = false;
                frameImg.transform.SetAsLastSibling();
                UIFactory.Stretch(num.rectTransform);
                entries.Add((poi, dot, status));
            }
            UIFactory.Label(lrt, "Cerrar", "[M] o [Esc] para volver al paseo", 22, UIFactory.Muted, TextAnchor.UpperRight);
        }

        /// <summary>Name on the map over a dark plate: the plan behind is too varied for bare text.</summary>
        void MapTag(string name, string text, Vector3 world)
        {
            var plate = UIFactory.Panel(mapImage, name);
            plate.color = new Color(0.05f, 0.08f, 0.11f, 0.82f);
            var h = plate.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(10, 10, 4, 5);
            h.childControlWidth = h.childControlHeight = true;
            var fit = plate.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var t = UIFactory.Label(plate.transform, "Texto", text, 22, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            Object.Destroy(t.GetComponent<Shadow>());
            SetOnMap(plate.rectTransform, world, Vector2.zero);
        }

        static string TwoLines(string text)
        {
            if (text.Length <= 18) return text;
            int mid = text.Length / 2, best = -1;
            for (int i = 0; i < text.Length; i++)
                if (text[i] == ' ' && (best < 0 || Mathf.Abs(i - mid) < Mathf.Abs(best - mid))) best = i;
            return best < 0 ? text : text.Substring(0, best) + "\n" + text.Substring(best + 1);
        }

        void SetOnMap(RectTransform rt, Vector3 world, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = hud.MapToUI(world, mapScale);
        }

        // ------------------------------------------------------------------ logic

        void Update()
        {
            var kb = Keyboard.current;
            bool busy = UIState.Inspecting || UIState.Travelling;
            if (kb != null && !busy)
            {
                if (open == Screen.Start && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)) Begin();
                else if (open == Screen.Map && NavigateList(kb)) { }
                else if (kb.pKey.wasPressedThisFrame) ToggleMotion();
                else if (kb.mKey.wasPressedThisFrame) Toggle(Screen.Map);
                else if (kb.hKey.wasPressedThisFrame) Toggle(Screen.Help);
                else if (kb.escapeKey.wasPressedThisFrame && (open == Screen.Map || open == Screen.Help)) Close();
            }

            bool showHint = open == Screen.None && !busy && Cursor.lockState != CursorLockMode.Locked;
            captureHint.alpha = Mathf.MoveTowards(captureHint.alpha, showHint ? 1 : 0, Time.unscaledDeltaTime * 4);

            if (open == Screen.Map)
            {
                FitMap();
                RefreshMap();
            }
        }

        bool NavigateList(Keyboard kb)
        {
            int step = kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame ? 1
                     : kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame ? -1 : 0;
            bool submit = kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame;
            if (step == 0 && !submit) return false;
            var es = EventSystem.current;
            int i = es ? placeButtons.FindIndex(b => b.gameObject == es.currentSelectedGameObject) : -1;
            if (submit)
            {
                if (i >= 0) placeButtons[i].onClick.Invoke();
                return true;
            }
            i = i < 0 ? 0 : (i + step + placeButtons.Count) % placeButtons.Count;
            es.SetSelectedGameObject(placeButtons[i].gameObject);
            return true;
        }

        void ToggleMotion()
        {
            UIState.SetReducedMotion(!UIState.ReducedMotion);
            hud.ShowToast(UIState.ReducedMotion ? "Animaciones del entorno en pausa. [P] para reanudar" : "Animaciones del entorno reanudadas");
        }

        /// <summary>Shrinks the map screen only when the window is smaller than the layout (text stays at 12 px or more).</summary>
        void FitMap()
        {
            Vector2 room = ((RectTransform)canvas.transform).rect.size - new Vector2(60, 60);
            float k = Mathf.Min(1, room.x / mapContentSize.x, room.y / mapContentSize.y);
            mapContent.localScale = new Vector3(k, k, 1);
        }

        void Toggle(Screen s)
        {
            if (open == Screen.Start) return;
            if (open == s) Close(); else Open(s);
        }

        void Open(Screen s)
        {
            open = s;
            startScreen.SetActive(s == Screen.Start);
            mapScreen.SetActive(s == Screen.Map);
            helpScreen.SetActive(s == Screen.Help);
            UIState.MenuOpen = s != Screen.None;
            hud.Canvas.enabled = s != Screen.Map && s != Screen.Help;
            var es = EventSystem.current;
            if (es)
            {
                GameObject first = s == Screen.Start ? startButton.gameObject : s == Screen.Map ? placeButtons[0].gameObject : null;
                es.SetSelectedGameObject(first);
            }
            if (s == Screen.None) WebBridge.SetPointerCursor(false);
        }

        void Close() => Open(Screen.None);

        void Begin()
        {
            if (open != Screen.Start) return;
            Close();
            Capture();
            hud.ShowToast("Bienvenido al <b>Parque del Buen Retiro</b>. Busca los rombos azules");
        }

        static void Capture()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void TravelTo(PointOfInterest poi)
        {
            var d = FastTravel.Instance ? FastTravel.Instance.Find(poi.id) : null;
            Close();
            Capture();
            if (d != null) FastTravel.Instance.TravelTo(d);
        }

        void RefreshMap()
        {
            var player = PlayerLocomotion.Instance;
            mapArrow.anchoredPosition = hud.MapToUI(player.transform.position, mapScale);
            mapArrow.localEulerAngles = new Vector3(0, 0, -player.Yaw);
            mapArrow.SetAsLastSibling();
            int seen = PointOfInterest.VisitedCount;
            mapProgress.text = $"LUGARES VISTOS  {seen} / {PointOfInterest.All.Count}";
            foreach (var (poi, dot, status) in entries)
            {
                dot.color = poi.Visited ? UIFactory.VisitedColor : UIFactory.Accent;
                status.text = poi.Visited ? "<color=#80EB73>visto</color>" : "por ver";
            }
        }
    }
}
