// 2026-12-29 (Yan: "have a look onto having real shadows react to the 3d stuff too"): HEIGHT SHADOWS, a test behind a Testing Ground switch. Every standing picture says how high each of its
// pixels is (the Blender skin from its models: ArtSource/blender/heights.py; other art counts as an upright cut-out on its foot row). From that, two maps of the view: the floor seen from
// above (how high the thing standing there is) and the picture itself (how high each drawn pixel is). The shader (Resources/Shaders/AgoraHeightShadow; soft edges from six rays a light; people keep URP's flat casters) walks from each pixel to each light over
// the first map. Sees() below is the same walk, for the harness. View only: each machine builds it from its own map, so co-op has nothing to sync.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        public static bool HeightShadows;

        /// <summary>A light for the height shadows: where URP draws it (screen map px, y down), how high it is held, its reach and strength, and its cone (CosOuter -1 = all round).</summary>
        public struct ShadowLight { public float X, Y, H, Inner, Outer, Power, DirX, DirY, CosOuter, CosInner; }
        public static readonly List<ShadowLight> ShadowLights = new List<ShadowLight>();
        public static float ShadowAmbient = 1f;

        private static Dictionary<string, Spr> _high; private static bool _highTried;
        private static Spr HeightOf(Spr s)
        {
            if (!SkinOn) return null;
            if (!_highTried)
            {
                _highTried = true;
                var png = Resources.Load<TextAsset>("Sprites/skin_blender_h"); var meta = Resources.Load<TextAsset>("Sprites/skin_blender_h_meta");
                if (png != null && meta != null)
                {
                    var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(png.bytes);
                    var px = t.GetPixels32(); int w = t.width, h = t.height; Object.Destroy(t); _high = new Dictionary<string, Spr>();
                    _heights.Clear(); foreach (var raw in meta.text.Split('\n')) if (Parse(raw) is Spr p) { p.Src = px; p.SrcW = w; p.SrcH = h; _high[p.Name] = p; }
                }
            }
            return _high != null && _high.TryGetValue(s.Name, out var k) && k.W == s.W && k.H == s.H ? k : null;
        }

        // Each picture read once: its height per map px (Clear = nothing drawn there). Reading the pixels again on every rebuild cost 5-13 ms while walking.
        private const byte Clear = 255;
        private static readonly Dictionary<Spr, byte[]> _heights = new Dictionary<Spr, byte[]>();
        private static byte[] Heights(Spr s, out int deep)
        {
            var high = HeightOf(s); deep = high != null ? 2 : 4;   // a flat cut-out gets a few px of depth, or a light from the side would see a sheet of paper
            if (_heights.TryGetValue(s, out var zs)) return zs;
            zs = new byte[s.MW * s.MH];
            int cap = s.Name.StartsWith("w_", System.StringComparison.Ordinal) ? System.Math.Max(0, s.MH - Px) : 254, foot = s.PvY / s.S;   // a 3/4 wall's top rows are its roof seen from above, not more height
            for (int y = 0; y < s.MH; y++)
                for (int x = 0; x < s.MW; x++)
                    zs[y * s.MW + x] = AtM(s, x, y).a < 128 ? Clear : high != null ? (byte)System.Math.Min(254, (int)AtM(high, x, y).r) : (byte)System.Math.Min(cap, System.Math.Max(0, foot - y));
            return _heights[s] = zs;
        }

        /// <summary>Reads the height pictures of everything standing on the map at once (the atlas alone took 150 ms), while nobody is looking: a map load, or the Testing Ground's menu.</summary>
        public static void WarmHeights(IEnumerable<Standing> all)
        {
            foreach (var st in all) if (st.Spr != null && !st.Spr.Name.StartsWith("o:", System.StringComparison.Ordinal)) Heights(st.Spr, out _);
        }

        private static readonly List<Standing> _highSort = new List<Standing>();
        private static readonly System.Comparison<Standing> Painter = (a, b) => a.Sort != b.Sort ? a.Sort.CompareTo(b.Sort) : a.X.CompareTo(b.X);
        /// <summary>Fills the two maps (row 0 = north) for the window at (x0, y0), w x h map px. floor: height of what stands on that spot of ground. screen: height of the pixel drawn there.</summary>
        public static void ComposeHeights(IEnumerable<Standing> all, int x0, int y0, int w, int h, byte[] floor, byte[] screen)
        {
            System.Array.Clear(floor, 0, w * h); System.Array.Clear(screen, 0, w * h);
            _highSort.Clear();
            foreach (var st in all) if (st.Spr != null && st.Left < x0 + w && st.Left + st.Spr.MW > x0 && st.Top < y0 + h && st.Y + 16 > y0) _highSort.Add(st);
            _highSort.Sort(Painter);   // the nearer picture wins the screen map
            foreach (var st in _highSort)
            {
                var s = st.Spr; if (s.Name.StartsWith("o:", System.StringComparison.Ordinal)) continue;
                var zs = Heights(s, out int deep); int mw = s.MW, left = st.Left - x0, top = st.Top - y0;
                int sx0 = System.Math.Max(0, -left), sx1 = System.Math.Min(mw, w - left), sy1 = System.Math.Min(s.MH, h - top);
                for (int sy = 0; sy < sy1; sy++)
                {
                    int y = top + sy;
                    for (int sx = sx0; sx < sx1; sx++)
                    {
                        byte z = zs[sy * mw + sx]; if (z == Clear) continue;
                        int x = left + sx;
                        if (y >= 0) screen[y * w + x] = z;
                        if (z < 2) continue;
                        for (int k = 0; k < deep; k++) { int gy = y + z - k; if (gy >= 0 && gy < h && floor[gy * w + x] < z) floor[gy * w + x] = z; }
                    }
                }
            }
        }

        /// <summary>Does the point (px, py on the floor map, pz up) see the light? One of the shader's rays, kept the same by hand. The shader moves a raised pixel 2 px south first, clear of its own footprint.</summary>
        public static bool Sees(byte[] floor, int w, int h, float px, float py, float pz, float lx, float ly, float lz)
        {
            float dx = lx - px, dy = ly - py, d = Mathf.Sqrt(dx * dx + dy * dy), step = Mathf.Max(1.5f, d / 48f);
            for (float t = 2f; t < d - 10f; t += step)   // the last 10 px are the lamp's own post or bracket
            {
                float k = t / d; int x = Mathf.FloorToInt(px + dx * k), y = Mathf.FloorToInt(py + dy * k);
                if (x < 0 || y < 0 || x >= w || y >= h) continue;
                if (floor[y * w + x] > Mathf.Max(pz, pz + (lz - pz) * k) + 3f) return false;   // only what stands clearly higher than the pixel: rough rock and a thing's own top would speckle
            }
            return true;
        }
    }
}
