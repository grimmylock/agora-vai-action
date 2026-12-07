// 2026-12-07 (Yan: "i'll get a better pixel art sprite and you make sure it works as a light source"): the tripod work light's art. Drop two PNGs with IDENTICAL framing into Assets/Resources/Sprites/Props/ :
//   worklight_off.png  (lamp dark)     worklight_on.png  (panel lit, NO glow or beam baked in: the light is the game's)
// Ppu pixels = 1 tile (Yan's Gemini sprite is 96 x 115 at 64: 1.8 tiles tall, pixels half the size of the double-density props; change Ppu, and Editor/WorkLightImport.cs, to scale it), the lamp faces right (east) / the viewer; the game mirrors it for the lamps that face west; pivot = bottom centre (the feet).
// The light is anchored at the lamp head found by itself: the centre of the pixels that differ between the two PNGs (the lit panel). No PNGs = TacticalGridView draws the old code-drawn lamp.
// Editor/WorkLightImport.cs sets the import (point filter, readable, no compression, 32 px per unit).
using UnityEngine;

namespace GameCore
{
    public static class WorkLightArt
    {
        public const float Ppu = 64f; public const string Dir = "Sprites/Props/";
        static bool _tried; public static Sprite Off, On; public static Vector2 Head;   // Head: from the pivot, in tiles (x toward the facing side, y up)

        public static bool Have { get { Load(); return Off != null && On != null; } }

        static void Load()
        {
            if (_tried) return; _tried = true;
            var a = Resources.Load<Texture2D>(Dir + "worklight_off"); var b = Resources.Load<Texture2D>(Dir + "worklight_on");
            if (a == null || b == null || a.width != b.width || a.height != b.height) { if (a != null || b != null) Debug.LogWarning("[worklight] needs worklight_off.png and worklight_on.png with the same size in Resources/Sprites/Props"); return; }
            a.filterMode = b.filterMode = FilterMode.Point;
            var pivot = new Vector2(0.5f, 0f);
            Off = Sprite.Create(a, new Rect(0, 0, a.width, a.height), pivot, Ppu); On = Sprite.Create(b, new Rect(0, 0, b.width, b.height), pivot, Ppu);
            float sx = 0, sy = 0; int n = 0;
            try
            {
                var pa = a.GetPixels32(); var pb = b.GetPixels32();
                for (int i = 0; i < pa.Length; i++) { int d = (pb[i].r + pb[i].g + pb[i].b) - (pa[i].r + pa[i].g + pa[i].b); if (d > 120 && pb[i].a > 0)   // pixels that got BRIGHTER: the lit panel { sx += i % a.width; sy += i / a.width; n++; } }
            }
            catch (System.Exception) { }   // texture not readable: the fallback below
            Head = n > 20 ? new Vector2((sx / n + 0.5f - a.width * 0.5f) / Ppu, (sy / n + 0.5f) / Ppu)   // GetPixels32 rows run from the BOTTOM, like the pivot : new Vector2(0.15f, a.height * 0.8f / Ppu);
        }
    }
}
