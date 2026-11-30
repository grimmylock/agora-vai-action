// 2026-11-30: what the new eel fight shows that is not the eel itself (the eel's own art/clips come in the next batch): the TELEGRAPHS (the head slam's circle filling in, the tail strip, the serpentine's band),
// the SHIELD (a blue crawl round the pit's edge while the HP is held), the juveniles (they FLY out of the water along an arc with a shadow growing at the landing tile as the warning, then FLAIL on the deck:
// Fx/juv_fly.png and juv_flail.png, bent from the generated still by ArtSource/bosses/juvenile_anim.py), and sparking cable where a pole was torn off. All hand-built from lines and quads. Never seen in Unity yet.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        readonly List<SpriteRenderer> _deckQuads = new List<SpriteRenderer>(), _deckJuv = new List<SpriteRenderer>();
        Sprite[] _juvFly, _juvFlail; Sprite _deckDisc;

        static Sprite[] LoadJuv(string name, int n)
        {
            var tex = Resources.Load<Texture2D>("Sprites/Fx/" + name); var l = new Sprite[n]; if (tex == null) return l;
            tex.filterMode = FilterMode.Point; for (int i = 0; i < n; i++) l[i] = Sprite.Create(tex, new Rect(i * 48, 0, 48, 48), new Vector2(0.5f, 0.5f), 32f, 0, SpriteMeshType.FullRect); return l;
        }
        Sprite DeckDisc()
        {
            if (_deckDisc != null) return _deckDisc; const int N = 64; var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float d = Mathf.Sqrt((x - N / 2f + .5f) * (x - N / 2f + .5f) + (y - N / 2f + .5f) * (y - N / 2f + .5f)) / (N / 2f); tex.SetPixel(x, y, new Color(1, 1, 1, d < 1f ? 1f - Mathf.SmoothStep(0.7f, 1f, d) : 0f)); }
            tex.Apply(); return _deckDisc = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N / 2f, 0, SpriteMeshType.FullRect);      // two world units across: scale = the radius in tiles
        }
        int Quad(int n, Vector3 mid, float w, float h, float deg, int order, Color c, Sprite sp = null)
        {
            var sr = Pooled(_deckQuads, n++, "DeckFx", 2); if (sr == null) return n;
            sr.sprite = sp ?? White(); sr.sortingOrder = order; sr.color = c; sr.transform.position = mid; sr.transform.rotation = Quaternion.Euler(0f, 0f, deg); sr.transform.localScale = new Vector3(w, h, 1f); return n;
        }
        int Seg(int n, Vector3 a, Vector3 b, float width, int order, Color c)
        {
            float dx = b.x - a.x, dy = b.y - a.y, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.004f) return n;
            return Quad(n, (a + b) * 0.5f, len + 0.01f, width, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, order, c);
        }
        Vector3 DW(float cx, float cy, float up = 0f) { var (wx, wy) = EelArena.ToWorld(cx, cy); return W(wx, wy, up); }

        void DrawDeckFx()
        {
            var dk = EelArena.Deck; var pl = Player.Current;
            if (dk == null || !dk.Electrified || pl == null) { HideFrom(_deckQuads, 0); HideFrom(_deckJuv, 0); return; }
            float now = dk.Now, t = Time.time; int n = 0; int top = TacticalGridView.SortAt(-(EelArena.Origin.y - 6f));
            // ---- telegraphs: a faint red outline from the moment the attack is chosen, filling in until it lands (Cur.Hit); the serpentine's band stays until its head has run
            var c = dk.Cur;
            if (c != null)
            {
                float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)); var col = new Color(1f, 0.25f, 0.2f, 0.18f + 0.30f * k); var edge = new Color(1f, 0.55f, 0.45f, 0.55f + 0.4f * k);
                if (c.Kind == "head")
                {
                    float r = EelFightSpec.HeadRadius; n = Quad(n, DW(c.X, c.Y), r, r, 0f, top, new Color(col.r, col.g, col.b, 0.10f), DeckDisc()); n = Quad(n, DW(c.X, c.Y), r * k, r * k, 0f, top + 1, col, DeckDisc());
                    for (int i = 0; i < 28; i++) { float a0 = i / 28f * Mathf.PI * 2f, a1 = (i + 1) / 28f * Mathf.PI * 2f; n = Seg(n, DW(c.X + Mathf.Cos(a0) * r, c.Y + Mathf.Sin(a0) * r), DW(c.X + Mathf.Cos(a1) * r, c.Y + Mathf.Sin(a1) * r), 0.07f, top + 2, edge); }
                }
                else if (c.Kind == "tail")
                {
                    bool horiz = c.Side < 2; float L = EelFightSpec.TailLength, hw = EelFightSpec.TailHalfWidth; float cx, cy, w, h;
                    if (horiz) { w = L; h = hw * 2f; cy = c.Y; cx = c.Side == 0 ? L * 0.5f : EelFightSpec.CoreW - L * 0.5f; } else { w = hw * 2f; h = L; cx = c.X; cy = c.Side == 2 ? L * 0.5f : EelFightSpec.CoreH - L * 0.5f; }
                    var m = DW(cx, cy); n = Quad(n, m, w, h, 0f, top, new Color(col.r, col.g, col.b, 0.10f)); float fillW = horiz ? w * k : w, fillH = horiz ? h : h * k;
                    float fx = horiz ? (c.Side == 0 ? 0f : EelFightSpec.CoreW - L * k) + fillW * 0.5f : cx, fy = horiz ? cy : (c.Side == 2 ? 0f : EelFightSpec.CoreH - L * k) + fillH * 0.5f;
                    n = Quad(n, DW(fx, fy), fillW, fillH, 0f, top + 1, col);
                }
                else if (c.Kind == "serp" || c.Kind == "serp2")
                {
                    for (float x = -3f; x < EelFightSpec.CoreW + 3f; x += 0.5f)
                    {
                        float y0 = EelFightSpec.SerpY(x, c.Centre, c.SerpPhase), y1 = EelFightSpec.SerpY(x + 0.5f, c.Centre, c.SerpPhase); float hw = EelFightSpec.BandHalf;
                        n = Seg(n, DW(x, y0), DW(x + 0.5f, y1), hw * 2f, top, new Color(col.r, col.g, col.b, 0.14f + 0.12f * k));
                        n = Seg(n, DW(x, y0 - hw), DW(x + 0.5f, y1 - hw), 0.07f, top + 1, edge); n = Seg(n, DW(x, y0 + hw), DW(x + 0.5f, y1 + hw), 0.07f, top + 1, edge);
                    }
                }
            }
            // ---- the shield: while the HP is held, a blue crawl round the deck's rim, pulsing; the poles it can be grounded at glow
            if (dk.Shielded)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(t * 9f); var sc = new Color(0.4f, 0.75f, 1f, 0.35f + 0.3f * pulse);
                for (int i = 0; i < EelFightSpec.Poles.Length; i++) if (dk.Poles.Contains(EelFightSpec.Poles[i])) n = Quad(n, DW(EelFightSpec.Poles[i].x + 0.5f, EelFightSpec.Poles[i].y + 0.5f), 1.6f, 1.6f, 0f, top, new Color(0.45f, 0.8f, 1f, 0.10f + 0.18f * pulse), DeckDisc());
                float W0 = -1f, H0 = -1f, W1 = EelFightSpec.CoreW + 1f, H1 = EelFightSpec.CoreH + 1f; var rnd = new System.Random(Mathf.FloorToInt(t * 14f));
                for (int e = 0; e < 4; e++) for (int s = 0; s < 14; s++)
                {
                    float u = (float)rnd.NextDouble(), v = (float)rnd.NextDouble() * 0.6f; Vector3 a, b;
                    if (e == 0) { a = DW(W0 + u * (W1 - W0), H0); b = DW(W0 + (u + 0.08f) * (W1 - W0), H0 - v); } else if (e == 1) { a = DW(W0 + u * (W1 - W0), H1); b = DW(W0 + (u + 0.08f) * (W1 - W0), H1 + v); }
                    else if (e == 2) { a = DW(W0, H0 + u * (H1 - H0)); b = DW(W0 - v, H0 + (u + 0.08f) * (H1 - H0)); } else { a = DW(W1, H0 + u * (H1 - H0)); b = DW(W1 + v, H0 + (u + 0.08f) * (H1 - H0)); }
                    n = Seg(n, a, b, 0.05f, top + 3, new Color(0.9f, 0.97f, 1f, 0.9f));
                }
            }
            // ---- sparking cable where a pole was torn off: short crackles round the stump
            foreach (var hz in dk.Hazards)
            {
                if (!float.IsPositiveInfinity(hz.until)) continue; var rnd = new System.Random(hz.x * 31 + hz.y * 7 + Mathf.FloorToInt(t * 12f));
                if (rnd.NextDouble() < 0.35) continue; var p0 = DW(hz.x + 0.5f, hz.y + 0.5f, 0.1f); float ang = (float)rnd.NextDouble() * 6.28f;
                for (int s = 0; s < 3; s++) { ang += ((float)rnd.NextDouble() - 0.5f) * 2f; var q = p0 + new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * (0.2f + 0.2f * (float)rnd.NextDouble()); n = Seg(n, p0, q, 0.045f, top + 3, new Color(0.9f, 0.97f, 1f, 0.95f)); p0 = q; }
            }
            // ---- juveniles: the shadow at the landing tile growing through the flight, the eel flying the arc, then the flail on the deck
            _juvFly ??= LoadJuv("juv_fly", 4); _juvFlail ??= LoadJuv("juv_flail", 10); int j = 0;
            foreach (var f in dk.Air)
            {
                float u = Mathf.Clamp01((now - f.T0) / EelDeck.FlightSeconds); var land = DW(f.X1, f.Y1);
                n = Quad(n, land, 0.5f + 0.5f * u, 0.5f + 0.5f * u, 0f, top, new Color(0f, 0f, 0f, 0.15f + 0.30f * u), DeckDisc());
                float x = Mathf.Lerp(f.X0, f.X1, u), y = Mathf.Lerp(f.Y0, f.Y1, u), up = 2.4f * Mathf.Sin(u * Mathf.PI); var pos = DW(x, y, up); var nxt = DW(Mathf.Lerp(f.X0, f.X1, Mathf.Min(1f, u + 0.05f)), Mathf.Lerp(f.Y0, f.Y1, Mathf.Min(1f, u + 0.05f)), 2.4f * Mathf.Sin(Mathf.Min(1f, u + 0.05f) * Mathf.PI));
                var sr = Pooled(_deckJuv, j++, "DeckJuv", 2); if (sr == null) continue; var fr = _juvFly[Mathf.FloorToInt(t * 16f) % 4]; if (fr == null) continue;
                sr.sprite = fr; sr.sortingOrder = top + 20; sr.color = Color.white; sr.transform.position = pos; sr.transform.localScale = Vector3.one; sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(nxt.y - pos.y, nxt.x - pos.x) * Mathf.Rad2Deg - 90f);
            }
            foreach (var hz in dk.Hazards)
            {
                if (float.IsPositiveInfinity(hz.until)) continue; float left = hz.until - now; if (left <= 0f) continue;
                var sr = Pooled(_deckJuv, j++, "DeckJuv", 2); if (sr == null) continue; var fr = _juvFlail[(Mathf.FloorToInt(t * 14f) + hz.x * 3 + hz.y) % 10]; if (fr == null) continue;
                float fade = left < 1.2f ? left / 1.2f : 1f;                                                    // it dies away in the last second
                sr.sprite = fr; sr.sortingOrder = TacticalGridView.SortAt(-(EelArena.Origin.y + hz.y + 0.9f)) - 1; sr.color = new Color(1f, 1f, 1f, fade); sr.transform.position = DW(hz.x + 0.5f, hz.y + 0.6f); sr.transform.localScale = Vector3.one; sr.transform.rotation = Quaternion.identity;
            }
            HideFrom(_deckQuads, n); HideFrom(_deckJuv, j);
        }
    }
}
