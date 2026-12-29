// GPU sun shadows (2026-12-08, Yan: real sun by day). Replaces the CPU shear in CastShadows: every standing sprite is sheared onto the ground as ONE dynamic mesh (SunShadowView draws it
// with a stencil shader, so overlapping shadows darken once). Same maths as CastShadows: a point `up` px above the foot lands up*Kx right and up*Ky down; a 3/4 wall's cap rows are depth, not height.
// Unlike the baked ground this moves smoothly with the clock (no re-bake, no 10-minute steps).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        /// <summary>true = the sun's shadows come from SunShadowView (the GPU), not from the baked ground. Set by SunShadowView when it runs.</summary>
        public static bool GpuSun;
        /// <summary>The ground re-bake key: with GpuSun the sun moves without re-baking.</summary>
        public static int BakeKey() => GpuSun ? -2 : SunKey();

        /// <summary>The sun right now from the continuous hour: shear (Kx, Ky) and strength; false = no sun (night, fog, rain, storm, indoors).</summary>
        public static bool SunNow(out float kx, out float ky, out float alpha)
        {
            kx = ky = alpha = 0f;
            var w = Atmosphere.Current;
            if (_interior || w != Weather.Clear && w != Weather.Overcast) return false;
            float d = MacroState.Current.Hour - 12f; if (Mathf.Abs(d) >= 7f) return false;
            float t = Mathf.Clamp(d / 6f, -1f, 1f);
            kx = 1.7f * t; ky = 0.22f + 0.12f * Mathf.Abs(t);
            alpha = (w == Weather.Overcast ? OvercastStrength : SunStrength) * Mathf.Clamp01(7f - Mathf.Abs(d));
            return true;
        }

        /// <summary>Shadow quads (world units, y up) for the standing sprites in a map-pixel window. uv from the atlas; fall = 1 at the foot, lower higher up (the CPU path's 35 % fade over 64 px), the view multiplies it by the sun's strength.</summary>
        /// <summary>Keeps the sun out of buildings: an unseen quad over every run of cells under a roof, FIRST in the mesh. The shader's stencil lets each pixel be drawn once, so no shadow (an outer wall's, a tree's)
        /// lands on it afterwards. (u, v) = a solid pixel of the atlas (the shader drops see-through ones); fall 0 = drawn at no strength.</summary>
        internal static void RoofMask(int px0, int py0, int px1, int py1, float u, float v, List<Vector3> pos, List<Vector2> uv, List<float> fall, List<int> tri)
        {
            int x0 = Mathf.Max(0, px0 / Px), x1 = Mathf.Min(TerrainMap.Width - 1, px1 / Px), y0 = Mathf.Max(0, py0 / Px), y1 = Mathf.Min(TerrainMap.Height - 1, py1 / Px);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    if (!RoofView.Roofed(x, y)) continue;
                    int e = x; while (e < x1 && RoofView.Roofed(e + 1, y)) e++;
                    int a = pos.Count;
                    pos.Add(new Vector3(x, -y - 1, 0f)); pos.Add(new Vector3(e + 1, -y - 1, 0f)); pos.Add(new Vector3(x, -y, 0f)); pos.Add(new Vector3(e + 1, -y, 0f));
                    for (int k = 0; k < 4; k++) { uv.Add(new Vector2(u, v)); fall.Add(0f); }
                    tri.Add(a); tri.Add(a + 2); tri.Add(a + 1); tri.Add(a + 1); tri.Add(a + 2); tri.Add(a + 3);
                    x = e;
                }
        }

        static readonly float[] _ys = new float[3];   // no allocation per sprite
        public static void BuildSunMesh(IEnumerable<Standing> all, float kx, float ky, int px0, int py0, int px1, int py1, List<Vector3> pos, List<Vector2> uv, List<float> fall, List<int> tri)
        {
            pos.Clear(); uv.Clear(); fall.Clear(); tri.Clear();
            float aw = _aw > 0 ? _aw : 1f, ah = _ah > 0 ? _ah : 1f;   // 0 only in the offline harness (no atlas)
            if (_spr.TryGetValue("g_kitchentile", out var solid)) RoofMask(px0, py0, px1, py1, (solid.X + solid.W / 2 + 0.5f) / aw, (ah - solid.Y - solid.H / 2 - 0.5f) / ah, pos, uv, fall, tri);   // a floor tile: solid all over
            const int Margin = 80;   // a shadow is at most ~70 px sideways and ~22 down; casters north of the window throw into it
            foreach (var st in all)
            {
                if (st.X < px0 - Margin || st.X > px1 + Margin || st.Y < py0 - 24 || st.Y > py1 + 70) continue;
                if (RoofView.Roofed(st.CellX, st.CellY)) continue;                 // no sun under a roof
                var s = st.Spr; if (s != null && s.Src != null) s = s.Like;   // a Blender picture is in another texture: the atlas sprite it stands in for throws the shadow
                if (s == null || s.ShW < 0) continue;
                int S = s.S; float W = s.W, H = s.H;
                float left = -(s.PvX + 0.5f) / S, right = left + W / S;   // sprite-local, map px, y up from the foot
                float bottom = -(H - s.PvY - 1f) / S, top = bottom + H / S;
                if (top <= 0f) continue;
                float hw = s.Name.StartsWith("w_") ? s.MH - Px : float.MaxValue;   // a wall's cap (its top 16 rows) is depth, not height
                float fx = st.X + 0.5f, fy = st.Y + 1f;                            // the foot, map px y down (as TacticalGridView.PlaceStanding)
                // the rows to cut at: the foot, the wall's face top, the sprite's top
                float y0 = Mathf.Max(bottom, 0f); int ny = 0; _ys[ny++] = y0; if (hw > y0 && hw < top) _ys[ny++] = hw; _ys[ny++] = top;
                int baseV = pos.Count;
                for (int yi = 0; yi < ny; yi++)
                {
                    float y = _ys[yi];
                    float h = Mathf.Min(y, hw), extra = y - h, f = 1f - 0.35f * Mathf.Min(1f, h / 64f);
                    float v = ((y - bottom) * S) / H;                                 // 0 = sprite bottom
                    float ty = (fy - extra + ky * h) / Px;                            // map px y down -> world y up (negated)
                    for (int c = 0; c < 2; c++)
                    {
                        float lx = c == 0 ? left : right;
                        float wx = (fx + lx + kx * h) / Px;
                        pos.Add(new Vector3(wx, -ty, 0f));
                        uv.Add(new Vector2(((c == 0 ? s.X : s.X + s.W)) / aw, (ah - s.Y - s.H + v * H) / ah));
                        fall.Add(f);
                    }
                }
                for (int r = 0; r + 1 < ny; r++)
                {
                    int a = baseV + r * 2;
                    tri.Add(a); tri.Add(a + 2); tri.Add(a + 1); tri.Add(a + 1); tri.Add(a + 2); tri.Add(a + 3);
                }
            }
        }
    }
}
