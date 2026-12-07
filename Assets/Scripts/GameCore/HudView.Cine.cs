// 2026-12-07: a scene's props, drawn in code (no art): the Taken door's card reader as an inset close-up on the right of the screen. Everything is a function of the scene's elapsed time (Cine.Elapsed),
// so it is identical on the host and on every joined player's screen. The swipe times match Tier2Story.BuildDoorScene (clicks at 2.4 and 5.3, buzzes at 3.8 and 6.0).
using UnityEngine;
using UnityEngine.UI;

namespace GameCore
{
    public partial class HudView
    {
        Image _rdBody, _rdSlot, _rdLed, _rdCard, _rdStripe;

        /// <summary>Card position (x right, y up, in pixels from the inset's middle) at scene time t: waits above-right, slides over the slot, is drawn down through it; twice.</summary>
        public static Vector2 CardAt(float t)
        {
            var win = new[] { (2.4f, 3.3f), (5.2f, 6.0f) }; var rest = new Vector2(140f, 190f); var end = new Vector2(0f, -20f);
            if (t < win[0].Item1 - 0.5f) return rest;
            for (int i = 0; i < win.Length; i++)
            {
                var (s, e) = win[i];
                if (t < s) return Vector2.Lerp(rest, new Vector2(0f, 190f), Mathf.SmoothStep(0f, 1f, (t - (s - 0.5f)) / 0.5f));
                if (t < e) return Vector2.Lerp(new Vector2(0f, 190f), end, Mathf.SmoothStep(0f, 1f, (t - s) / (e - s)));
                if (i + 1 < win.Length) { if (t < e + 0.4f) return Vector2.Lerp(end, rest, Mathf.SmoothStep(0f, 1f, (t - e) / 0.4f)); if (t < win[i + 1].Item1 - 0.5f) return rest; }
            }
            return end;
        }
        /// <summary>The lamp: amber while it waits, blinking red for the buzz at 3.8 and 4.6, red for good from 6.0 (the alarm).</summary>
        public static Color LampAt(float t) => t >= 6.0f || (t >= 3.8f && t < 4.6f && Mathf.Sin(t * 40f) > 0f) ? new Color(1f, 0.15f, 0.1f) : new Color(0.85f, 0.55f, 0.1f);

        void UpdateCineProp()
        {
            bool on = Cine.Active && Cine.CurId == "taken_door" && Cine.Elapsed >= 1.4f;
            if (_rdBody == null)
            {
                if (!on) return;
                var c = new Vector2(0.5f, 0.5f); var at = new Vector2(380f, 0f);
                _rdBody = Img(_root.transform, "ReaderBody", c, at, new Vector2(216f, 316f), new Color(0.42f, 0.43f, 0.40f));
                Img(_rdBody.transform, "ReaderFace", c, Vector2.zero, new Vector2(204f, 304f), new Color(0.17f, 0.18f, 0.18f));
                _rdSlot = Img(_rdBody.transform, "ReaderSlot", c, new Vector2(0f, 80f), new Vector2(156f, 14f), Color.black);
                _rdLed = Img(_rdBody.transform, "ReaderLamp", c, new Vector2(0f, -100f), new Vector2(34f, 34f), Color.white);
                _rdCard = Img(_rdBody.transform, "Card", c, Vector2.zero, new Vector2(120f, 76f), new Color(0.86f, 0.83f, 0.72f));
                _rdStripe = Img(_rdCard.transform, "CardStripe", c, new Vector2(0f, 24f), new Vector2(120f, 14f), new Color(0.15f, 0.13f, 0.12f));
            }
            _rdBody.gameObject.SetActive(on); if (!on) return;
            float t = Cine.Elapsed; _rdLed.color = LampAt(t); _rdCard.rectTransform.anchoredPosition = CardAt(t);
        }
    }
}
