// 2026-12-07 (Yan: "i'll get a better pixel art sprite and you make sure it works as a light source"): the tripod work light's art. Drop two PNGs with IDENTICAL framing into Assets/Resources/Sprites/Props/ :
//   worklight_off.png  (lamp dark)     worklight_on.png  (panel lit, NO glow or beam baked in: the light is the game's)
// Ppu pixels = 1 tile (Yan's Gemini sprite is 96 x 115 at 96: 1.2 tiles tall, a player is 1; change Ppu to scale it, the import follows), the lamp's LED faces LEFT (west) in the PNGs (its right side is the one you see); the game mirrors it for the lamps that face east; pivot = bottom centre (the feet).
// The light is anchored at the lamp head found by itself: the centre of the pixels that differ between the two PNGs (the lit panel). No PNGs = TacticalGridView draws the old code-drawn lamp.
// Editor/WorkLightImport.cs sets the import (point filter, readable, no compression, 32 px per unit).
using UnityEngine;

namespace GameCore
{
    public static class WorkLightArt
    {
        public const float Ppu = 96f; public const string Dir = "Sprites/Props/";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetCaches() { _loaded.Clear(); Off = On = null; }   // 2026-12-10 (review A10): a second Play run kept _tried with destroyed sprites
        public static Sprite Off, On; public static Vector2 Head; static int _variant;
        static readonly System.Collections.Generic.Dictionary<(bool skin, int v), (Sprite off, Sprite on, Vector2 head)> _loaded = new System.Collections.Generic.Dictionary<(bool, int), (Sprite, Sprite, Vector2)>();
          // Head: from the pivot, in tiles (x in the PNG's own direction, i.e. +x = right of the unflipped picture; y up)

        public static bool Have { get { Load(); return Off != null && On != null; } }
        /// <summary>Makes Off, On and Head those of one lamp's design (only the Blender map has more than one).</summary>
        public static void Pick(int variant) { _variant = variant; Load(); }

        static void Load()
        {
            bool skin = WorldArt.SkinOn; var key = (skin, skin ? _variant : 0);
            if (_loaded.TryGetValue(key, out var got)) { Off = got.off; On = got.on; Head = got.head; return; }
            Off = On = null; Head = default; Read(skin, key.Item2); _loaded[key] = (Off, On, Head);
        }

        static void Read(bool skin, int variant)
        {
            string set = variant == 1 ? "worklightb" : "worklight";   // the Blender version of the map has its own pictures, two designs
            float ppu = skin ? 32f : Ppu;
            var a = skin ? WorldArt.OwnTexture(set + "_off") : Resources.Load<Texture2D>(Dir + "worklight_off"); var b = skin ? WorldArt.OwnTexture(set + "_on") : Resources.Load<Texture2D>(Dir + "worklight_on");
            if (a == null || b == null || a.width != b.width || a.height != b.height) { if (a != null || b != null) Debug.LogWarning("[worklight] needs worklight_off.png and worklight_on.png with the same size in Resources/Sprites/Props"); return; }
            a.filterMode = b.filterMode = FilterMode.Point;
            var pivot = new Vector2(0.5f, 0f);
            Off = Sprite.Create(a, new Rect(0, 0, a.width, a.height), pivot, ppu); On = Sprite.Create(b, new Rect(0, 0, b.width, b.height), pivot, ppu);
            float sx = 0, sy = 0; int n = 0;
            try
            {
                var pa = a.GetPixels32(); var pb = b.GetPixels32();
                for (int i = 0; i < pa.Length; i++) { int d = (pb[i].r + pb[i].g + pb[i].b) - (pa[i].r + pa[i].g + pa[i].b); if (d > 120 && pb[i].a > 0) { sx += i % a.width; sy += i / a.width; n++; } }
            }
            catch (System.Exception) { }   // texture not readable: the fallback below
            Head = n > 20 ? new Vector2((sx / n + 0.5f - a.width * 0.5f) / ppu, (sy / n + 0.5f) / ppu) : new Vector2(0.15f, a.height * 0.8f / ppu);
        }
    }
}
