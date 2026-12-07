// 2026-12-01 (Yan: "the eel itself might have had to be animated together with the map, ... the eel interacts with it"): what makes the eel belong to the arena instead of floating over it. Hand-built (lines and soft
// discs, no credits): FOAM and expanding RIPPLES where the body goes in and out of the water, a soft SHADOW on the deck under raised parts, IMPACT marks where a slam lands (a crack decal that fades, a dust puff, a
// splash ring, jolted sparks on the grating), and a SPARK crown round the pole while the eel is pinned. The body itself is depth-sorted by its ground position (CombatFxView.EelBody.cs) so it passes behind the poles,
// and the part still under the surface is drawn dark and a little see-through. Never seen in Unity yet.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        readonly List<SpriteRenderer> _envFx = new List<SpriteRenderer>(); Sprite _envRing; float _lastSlamSeen = -99f;
        readonly List<(float t0, float x, float y, int kind, int seed)> _impacts = new List<(float, float, float, int, int)>();

        /// <summary>Is this core point in the water: outside the deck's grated ring and not on the gantry.</summary>
        static bool EelOverWater(float cx, float cy)
        {
            if (cx >= -2f && cy >= -2f && cx < EelFightSpec.CoreW + 2f && cy < EelFightSpec.CoreH + 2f) return false;
            return !EelArena.Grid.Contains((Mathf.FloorToInt(EelArena.Origin.x + cx), Mathf.FloorToInt(EelArena.Origin.y + cy)));
        }
        Sprite EnvRing()
        {
            if (_envRing != null) return _envRing; const int N = 64; var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float d = Mathf.Sqrt((x - N / 2f + .5f) * (x - N / 2f + .5f) + (y - N / 2f + .5f) * (y - N / 2f + .5f)) / (N / 2f); tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(1f - Mathf.Abs(d - 0.82f) / 0.12f) * (d < 1f ? 1f : 0f))); }
            tex.Apply(); return _envRing = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N / 2f, 0, SpriteMeshType.FullRect);
        }
        int Env(int n, Vector3 pos, float w, float h, float deg, int order, Color c, Sprite sp = null)
        {
            var sr = Pooled(_envFx, n++, "EelEnv", 2); if (sr == null) return n;
            sr.sprite = sp ?? White(); sr.sortingOrder = order; sr.color = c; sr.transform.position = pos; sr.transform.rotation = Quaternion.Euler(0f, 0f, deg); sr.transform.localScale = new Vector3(w, h, 1f); return n;
        }
        int EnvSeg(int n, Vector3 a, Vector3 b, float width, int order, Color c)
        {
            float dx = b.x - a.x, dy = b.y - a.y, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.004f) return n;
            return Env(n, (a + b) * 0.5f, len + 0.01f, width, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, order, c);
        }

        void DrawEelEnv(EelDeck dk, Vector3[] gr, float t, bool pinned)
        {
            int n = 0; float now = dk.Now;
            // a new slam: remember where, to leave its mark
            if (dk.LastSlamAt > _lastSlamSeen + 0.01f) { _lastSlamSeen = dk.LastSlamAt; _impacts.Add((t, dk.LastSlamX, dk.LastSlamY, dk.LastSlamKind, Mathf.FloorToInt(dk.LastSlamAt * 100f))); if (_impacts.Count > 12) _impacts.RemoveAt(0); Shake(0.18f); }
            // ---- along the body: a shadow under raised parts over the deck, ripples on the water, foam where it crosses the water's edge
            for (int i = 0; i < EelN - 1; i += 3)
            {
                var g = gr[i]; bool water = EelOverWater(g.x, g.y); int order = TacticalGridView.SortAt(-(EelArena.Origin.y + g.y)) - 2;
                if (!water && g.z > 0.25f) n = Env(n, DW(g.x, g.y + 0.1f), 0.9f + 0.15f * g.z, 0.5f + 0.1f * g.z, 0f, order, new Color(0f, 0f, 0f, Mathf.Clamp(0.10f + 0.07f * g.z, 0f, 0.32f)), DeckDisc());
                if (water && g.z < 0.7f && i % 6 == 0) { float u = (t * 0.7f + i * 0.37f) % 1f; n = Env(n, DW(g.x, g.y), 0.5f + 1.3f * u, 0.3f + 0.8f * u, 0f, 3, new Color(0.8f, 0.95f, 1f, 0.33f * (1f - u)), EnvRing()); }
                bool w2 = EelOverWater(gr[i + 1].x, gr[i + 1].y); if (water != w2 && Mathf.Min(g.z, gr[i + 1].z) < 0.9f)
                { float pulse = 0.5f + 0.5f * Mathf.Sin(t * 7f + i); n = Env(n, DW(g.x, g.y), 1.7f, 1.0f, 0f, 4, new Color(0.85f, 0.97f, 1f, 0.35f + 0.2f * pulse), EnvRing()); n = Env(n, DW(g.x, g.y), 1.2f, 0.7f, 0f, 4, new Color(0.9f, 1f, 1f, 0.2f), DeckDisc()); }
            }
            // ---- impact marks
            for (int q = _impacts.Count - 1; q >= 0; q--)
            {
                var im = _impacts[q]; float age = t - im.t0; if (age > 7f) { _impacts.RemoveAt(q); continue; }
                bool water = EelOverWater(im.x, im.y); int order = TacticalGridView.SortAt(-(EelArena.Origin.y + im.y)) - 4; var rnd = new System.Random(im.seed);
                if (!water)
                {
                    float fade = age < 5f ? 1f : (7f - age) / 2f;                                                                      // the crack stays, then fades
                    for (int r = 0; r < 7; r++)                                                                                            // a crack: jagged lines out from the point of impact
                    {
                        float ang = ((float)rnd.NextDouble() * 6.28f); Vector3 p0 = DW(im.x, im.y); float len = 0.5f + 0.9f * (float)rnd.NextDouble(); var prev = p0;
                        for (int sgm = 0; sgm < 3; sgm++) { ang += ((float)rnd.NextDouble() - 0.5f) * 1.2f; var nx = prev + new Vector3(Mathf.Cos(ang), Mathf.Sin(ang) * 0.6f, 0f) * (len / 3f); n = EnvSeg(n, prev, nx, 0.05f, order, new Color(0.04f, 0.05f, 0.05f, 0.7f * fade)); prev = nx; }
                    }
                    n = Env(n, DW(im.x, im.y), 1.0f, 0.55f, 0f, order - 1, new Color(0f, 0f, 0f, 0.22f * fade), DeckDisc());              // scorched/dented ground
                    if (age < 0.7f) for (int d = 0; d < 5; d++) { float u = age / 0.7f; float ang = (float)rnd.NextDouble() * 6.28f; var dp = DW(im.x + Mathf.Cos(ang) * (0.3f + 1.1f * u), im.y + Mathf.Sin(ang) * (0.2f + 0.7f * u), 0.15f + 0.5f * u); n = Env(n, dp, 0.5f + 0.5f * u, 0.4f + 0.4f * u, 0f, order + 20, new Color(0.62f, 0.6f, 0.55f, 0.34f * (1f - u)), DeckDisc()); }   // dust
                    if (age < 0.5f) for (int s = 0; s < 4; s++) { float ang = (float)rnd.NextDouble() * 6.28f; float len = 0.4f + 0.5f * (float)rnd.NextDouble(); n = EnvSeg(n, DW(im.x, im.y, 0.1f), DW(im.x + Mathf.Cos(ang) * len, im.y + Mathf.Sin(ang) * len * 0.6f, 0.2f), 0.04f, order + 21, new Color(0.9f, 0.97f, 1f, 1f - age / 0.5f)); }   // sparks off the grating
                }
                if (age < 0.8f) { float u = age / 0.8f; n = Env(n, DW(im.x, im.y), 0.6f + 2.4f * u, 0.35f + 1.4f * u, 0f, order + 22, new Color(0.9f, 0.98f, 1f, 0.55f * (1f - u)), EnvRing()); }     // the shock ring
            }
            // ---- pinned: a spark crown round the pole's top and arcs down to the head
            if (pinned && dk.PinnedPole >= 0)
            {
                var pole = EelFightSpec.Poles[dk.PinnedPole]; int order = TacticalGridView.SortAt(-(EelArena.Origin.y + pole.y + 1f)) + 30; var rnd = new System.Random(Mathf.FloorToInt(t * 16f) + pole.x * 7);
                var top = DW(pole.x + 0.5f, pole.y + 0.5f, 3.0f); var foot = DW(pole.x + 0.5f, pole.y + 0.5f, 0.2f); n = Env(n, foot, 1.8f, 1.0f, 0f, order - 5, new Color(0.45f, 0.8f, 1f, 0.35f), DeckDisc());
                for (int k = 0; k < 6; k++) { float ang = (float)rnd.NextDouble() * 6.28f; var p0 = top; for (int s2 = 0; s2 < 3; s2++) { ang += ((float)rnd.NextDouble() - 0.5f) * 1.6f; var nx = p0 + new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * (0.2f + 0.3f * (float)rnd.NextDouble()); n = EnvSeg(n, p0, nx, 0.045f, order, new Color(0.9f, 0.97f, 1f, 0.95f)); p0 = nx; } }
                for (int k = 0; k < 3; k++) { var p0 = Vector3.Lerp(top, foot, (float)rnd.NextDouble()); var nx = p0 + new Vector3(((float)rnd.NextDouble() - 0.5f) * 0.9f, ((float)rnd.NextDouble() - 0.5f) * 0.5f, 0f); n = EnvSeg(n, p0, nx, 0.05f, order, new Color(0.9f, 0.97f, 1f, 0.9f)); }
            }
            HideFrom(_envFx, n);
        }
    }
}
