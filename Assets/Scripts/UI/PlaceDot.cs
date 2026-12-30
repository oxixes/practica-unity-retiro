using UnityEngine;
using UnityEngine.UI;

namespace Retiro
{
    /// <summary>
    /// Numbered dot of a place on the maps. Filled blue while it is still to be seen,
    /// dark with a green ring once seen, so the state does not depend on colour alone.
    /// </summary>
    public class PlaceDot
    {
        static readonly Color Ink = new(0.05f, 0.08f, 0.11f);

        public readonly Image Disc;
        readonly Image ring;
        readonly Text number;

        public PlaceDot(Transform parent, PointOfInterest poi, float size)
        {
            Disc = UIFactory.Image(parent, "POI " + poi.number, UIFactory.Circle, UIFactory.Accent);
            Disc.rectTransform.sizeDelta = new Vector2(size, size);
            Disc.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.7f);
            ring = UIFactory.Image(Disc.transform, "Aro visto", UIFactory.Ring, UIFactory.VisitedColor);
            UIFactory.Stretch(ring.rectTransform);
            number = UIFactory.Label(Disc.transform, "Numero", poi.number.ToString(), 20, Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Stretch(number.rectTransform);
            SetVisited(false);
        }

        public void SetVisited(bool visited)
        {
            Disc.color = visited ? Ink : UIFactory.Accent;
            ring.enabled = visited;
            number.color = visited ? UIFactory.VisitedColor : Ink;
        }
    }
}
