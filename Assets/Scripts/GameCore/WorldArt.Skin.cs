// 2026-12-28 (Yan: "recreate the 'taken' dungeon in blender ... as an alternative version i can go to through the testing grounds"):
// a second, small atlas of Blender renders (ArtSource/blender/skin.py) holding the Hatch Tunnels' walls, props, door and floors under
// the SAME sprite names, canvas sizes and pivots, plus a normal map for the 2D lights. While it is on, Get() hands these out instead:
// layout, collision, loot and encounters are untouched. View only; the host's choice rides the snapshot (Net.cs).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        /// <summary>The choice: the Testing Ground's Blender entry (or, on a joined friend's machine, the host's snapshot).</summary>
        public static bool Blender;
        public const string SkinZone = "taken_tunnels";
        /// <summary>True while the map being drawn wears it (set by Begin).</summary>
        public static bool SkinOn { get; private set; }
        /// <summary>Harness only: every sprite and the ground come out as their normals (flat for today's art).</summary>
        public static bool NormalsPass;

        private static Dictionary<string, Spr> _skin;
        private static bool _skinTried;
        public static Texture2D SkinTexture { get; private set; }
        public static Texture2D SkinNormals { get; private set; }

        private static void LoadSkin()
        {
            if (_skinTried) return;
            _skinTried = true;
            var png = Resources.Load<TextAsset>("Sprites/skin_blender"); var npng = Resources.Load<TextAsset>("Sprites/skin_blender_n"); var meta = Resources.Load<TextAsset>("Sprites/skin_blender_meta");
            if (png == null || npng == null || meta == null) return;
            SkinTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false); SkinTexture.LoadImage(png.bytes); SkinTexture.filterMode = FilterMode.Point; SkinTexture.wrapMode = TextureWrapMode.Clamp;
            SkinNormals = new Texture2D(2, 2, TextureFormat.RGBA32, false, true); SkinNormals.LoadImage(npng.bytes); SkinNormals.filterMode = FilterMode.Point; SkinNormals.wrapMode = TextureWrapMode.Clamp;   // linear: they are directions, not colours
            var px = SkinTexture.GetPixels32(); var npx = SkinNormals.GetPixels32(); int w = SkinTexture.width, h = SkinTexture.height;
            _skin = new Dictionary<string, Spr>();
            foreach (var raw in meta.text.Split('\n'))
                if (Parse(raw) is Spr s) { s.Src = px; s.NSrc = npx; s.SrcW = w; s.SrcH = h; _skin[s.Name] = s; }
        }

        /// <summary>Called by Begin: on or off for this map. The sprites made so far are dropped when it changes (same names, other pictures).</summary>
        private static void ChooseSkin(string zoneId)
        {
            bool on = Blender && zoneId == SkinZone;
            if (on) { LoadSkin(); on = _skin != null; }
            if (on == SkinOn) return;
            SkinOn = on; _sprites.Clear(); _doorFrames.Clear(); _boxFrames.Clear();
        }

        /// <summary>The ground's normal map, same size and row order as ComposeGround: per pixel, the floor's tile normal (flat where there is none). Null when the skin is off.</summary>
        public static Color32[] ComposeGroundNormals()
        {
            if (!SkinOn) return null;
            lock (Gate)
            {
                var tiles = new Spr[GroundName.Length];
                for (int i = 0; i < tiles.Length; i++) _skin.TryGetValue("g_" + GroundName[i] + "_pl", out tiles[i]);
                int W = _w * Px, H = _h * Px; var px = new Color32[W * H]; var flat = new Color32(128, 128, 255, 255);
                System.Threading.Tasks.Parallel.For(0, H, gy =>
                {
                    for (int gx = 0; gx < W; gx++)
                    {
                        int cell = gy / Px * _w + gx / Px; var t = _buried[cell] || _core[cell] ? null : tiles[(int)(_uniform[cell] ? _ground[cell] : GroundPx(gx, gy))];
                        px[(H - 1 - gy) * W + gx] = t == null ? flat : NormalAt(t, gx % t.W, gy % t.H);
                    }
                });
                return px;
            }
        }
        private static Color32 NormalAt(Spr s, int x, int y) => s.NSrc[(s.SrcH - 1 - (s.Y + y)) * s.SrcW + s.X + x];
    }
}
