// 2026-12-07 (Yan: "i'll get a better pixel art sprite and you make sure it works as a light source"): the tripod work light's art. Drop two PNGs with IDENTICAL framing into Assets/Resources/Sprites/Props/ :
//   worklight_off.png  (lamp dark)     worklight_on.png  (panel lit, NO glow or beam baked in: the light is the game's)
// 32 px = 1 tile (the game's double-density props), the lamp faces RIGHT (east); the game mirrors it for the lamps that face west; pivot = bottom centre (the feet).
// The light is anchored at the lamp head found by itself: the centre of the pixels that differ between the two PNGs (the lit panel). No PNGs = TacticalGridView draws the old code-drawn lamp.
// Editor/WorkLightImport.cs sets the import (point filter, readable, no compression, 32 px per unit).
using UnityEngine;

namespace GameCore
{
    public static class WorkLightArt
    {
        public const string Dir = "Sprites/Props/";
        static bool _tried; public static Sprite Off, On; public static Vector2 Head;   // Head: from the pivot, in tiles (x toward the facing side, y up)

        public static bool Have { get { Load(); return Off != null && On != null; } }

        static void Load()
        {
            if (_tried) return; _tried = true;
            var a = Resources.Load<Texture2D>(Dir + "worklight_off"); var b = Resources.Load<Texture2D>(Dir + "worklight_on");
            if (a == null || b == null || a.width != b.width || a.height != b.height) { if (a != null || b != null) Debug.LogWarning("[worklight] needs worklight_off.png and worklight_on.png with the same size in Resources/Sprites/Props"); return; }
            a.filterMode = b.filterMode = FilterMode.Point;
            var pivot = new Vector2(0.5f, 0f);
            Off = Sprite.Create(a, new Rect(0, 0, a.width, a.height), pivot, 32f); On = Sprite.Create(b, new Rect(0, 0, b.width, b.height), pivot, 32f);
            float sx = 0, sy = 0; int n = 0;
            try
            {
                var pa = a.GetPixels32(); var pb = b.GetPixels32();
                for (int i = 0; i < pa.Length; i++) { int d = System.Math.Abs(pa[i].r - pb[i].r) + System.Math.Abs(pa[i].g - pb[i].g) + System.Math.Abs(pa[i].b - pb[i].b); if (d > 60 && pb[i].a > 0) { sx += i % a.width; sy += i / a.width; n++; } }
            }
            catch (System.Exception) { }   // texture not readable: the fallback below
            Head = n > 20 ? new Vector2((sx / n + 0.5f - a.width * 0.5f) / 32f, (sy / n + 0.5f) / 32f) : new Vector2(0.15f, a.height * 0.8f / 32f);
        }
    }
}
