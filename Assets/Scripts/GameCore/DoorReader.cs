// 2026-12-07 (Yan: "the character goes up to the door, back turned to the player, and swipes his hand at the reader a few times"): the Taken door's reader, its lamp and the hand with the card, as pure functions of the
// scene's time (Cine.Elapsed), so every machine draws the same thing. Positions are in tiles from the reader's middle (x right, y DOWN, as the map). Drawn by TacticalGridView.CineProps (code-drawn, no art).
using UnityEngine;

namespace GameCore
{
    public static class DoorReader
    {
        public static readonly float[] Swipes = { 3.2f, 4.4f, 5.6f };                  // the card goes down the slot at these times (0.35 s each); the buzz follows each by 0.5 s
        public const float Down = 0.35f, Back = 0.3f, BuzzAfter = 0.5f, Red = 6.1f;
        public const float W = 0.3f, H = 0.46f, SlotLen = 0.26f;                           // the reader: about a hand's size (the glove is 5 x 4 px, a tile is 16), not a man's
        static readonly Vector2 Top = new Vector2(0f, -0.26f), Bottom = new Vector2(0f, 0.1f);

        /// <summary>The hand at scene time t: where it is relative to the reader while it swipes (pos), and how far it has left its owner (reach 0 = at his side, 1 = at the reader): the view draws it between the player's own
        /// hand and the reader by that share, so it goes with him while he walks and only comes up to the reader for each swipe.</summary>
        public static (Vector2 pos, float reach) HandReach(float t)
        {
            foreach (float s in Swipes)
            {
                if (t < s - 0.3f) return (Top, 0f);
                if (t < s) return (Top, Mathf.SmoothStep(0f, 1f, (t - (s - 0.3f)) / 0.3f));
                if (t < s + Down) return (Vector2.Lerp(Top, Bottom, (t - s) / Down), 1f);                                  // straight down: a swipe, not a glide
                if (t < s + Down + Back) return (Bottom, 1f - Mathf.SmoothStep(0f, 1f, (t - s - Down) / Back));
            }
            return (Top, 0f);
        }
        public static Vector2 Hand(float t) => HandReach(t).pos;
        /// <summary>The lamp: amber while it waits, blinking red for the buzz after each swipe, red for good from Red (the alarm).</summary>
        public static Color Lamp(float t)
        {
            bool buzz = t >= Red; foreach (var s in Swipes) if (t >= s + BuzzAfter && t < s + BuzzAfter + 0.6f && Mathf.Sin(t * 40f) > 0f) buzz = true;
            return buzz ? new Color(1f, 0.15f, 0.1f) : new Color(0.85f, 0.55f, 0.1f);
        }
    }
}
