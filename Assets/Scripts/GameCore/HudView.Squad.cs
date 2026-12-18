// 2026-12-18 (Yan: the "squad control" wheel on a held Z): three boxes round the middle of the screen - ATTACK ON SIGHT up, DEFEND ONLY lower left, IGNORE COMBAT lower right - while SquadWheel.Open.
// The option the mouse has moved toward lights up (SquadWheel.Sector); letting go of Z gives it (Squad.Apply via Rt.Input.Order). The current order says "(on)". Never seen in Unity yet.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore
{
    public partial class HudView
    {
        RectTransform _wheel; Image[] _wheelEdge; TextMeshProUGUI[] _wheelText;
        static readonly Vector2[] WheelAt = { Vector2.zero, new Vector2(0f, 110f), new Vector2(-150f, -70f), new Vector2(150f, -70f) };

        void UpdateSquadWheel(Player p)
        {
            bool show = SquadWheel.Open && p != null;
            if (!show) { if (_wheel != null && _wheel.gameObject.activeSelf) _wheel.gameObject.SetActive(false); return; }
            if (_wheel == null)
            {
                _wheel = Rect(_root.transform, "SquadWheel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 360f));
                Img(_wheel, "Hub", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(16f, 16f), Edge);
                _wheelEdge = new Image[4]; _wheelText = new TextMeshProUGUI[4];
                for (int i = 1; i <= 3; i++)
                {
                    var box = Box(_wheel, "Order" + i, new Vector2(0.5f, 0.5f), WheelAt[i], new Vector2(220f, 56f));
                    _wheelEdge[i] = box.parent.GetComponent<Image>();
                    _wheelText[i] = Txt(box, "Label", new Vector2(0f, 0f), new Vector2(216f, 52f), Squad.Names[i].ToUpperInvariant(), true, 17f, Cream, TextAlignmentOptions.Center);
                }
                Txt(_wheel, "Title", new Vector2(160f, -196f), new Vector2(200f, 30f), "SQUAD", true, 14f, Dim, TextAlignmentOptions.Center);
            }
            if (!_wheel.gameObject.activeSelf) _wheel.gameObject.SetActive(true);
            byte cur = Squad.ModeOf(p), hov = SquadWheel.Hover;
            for (int i = 1; i <= 3; i++)
            {
                _wheelEdge[i].color = i == hov ? Yellow : Edge;
                _wheelText[i].color = i == hov ? Yellow : i == cur ? Cream : Dim;
                _wheelText[i].text = Loc.Text(Squad.Names[i].ToUpperInvariant()) + (i == cur ? "  (on)" : "");
            }
        }
    }
}
