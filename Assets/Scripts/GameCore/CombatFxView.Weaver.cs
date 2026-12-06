// The Mind Weaver's threads (WeaverBoss.cs), drawn every frame from WeaverBoss.Threads with pooled 1x1 quads (no sprites):
//   telegraph = a dashed, pale violet hairline; taut = a bright warm-white core with a soft glow and a shiver; slack = a grey-violet sagging curve that fades.
// Ends are tied with small knots. Draw order: over the ground, under units (order 8-9 like the brain's lines). First-pass look (never run in Unity).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        readonly List<SpriteRenderer> _thr = new List<SpriteRenderer>();

        void DrawThreads()
        {
            int n = 0; float now = Time.time;
            void Seg(float ax, float ay, float bx, float by, float width, Color col, int order = 9)
            {
                float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.01f) return;
                var sr = Pooled(_thr, n++, "Thread", order); if (sr == null) return;
                sr.sprite = White(); sr.color = col;
                sr.transform.position = W((ax + bx) / 2f, (ay + by) / 2f, 0.3f);
                sr.transform.rotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);   // tile space is y down
                sr.transform.localScale = new Vector3(len, width, 1f);
            }
            var f = WeaverBoss.Current;
            if (f != null && !f.Gone)
                foreach (var t in WeaverBoss.Threads)
                {
                    string st = t.StateAt(now); float ax = t.Ax, ay = t.Ay, bx = t.Bx, by = t.By, len = Mathf.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
                    if (len < 0.05f) continue;
                    if (st == "telegraph")
                    {
                        float k = 0.5f + 0.5f * Mathf.Sin(now * 8f), ux = (bx - ax) / len, uy = (by - ay) / len, dash = 0.35f;
                        for (float d = 0f; d < len; d += dash * 2f) { float e = Mathf.Min(len, d + dash); Seg(ax + ux * d, ay + uy * d, ax + ux * e, ay + uy * e, 0.06f, new Color(0.8f, 0.7f, 1f, 0.35f + 0.3f * k)); }
                    }
                    else if (st == "taut")
                    {
                        float shiver = 0.04f * Mathf.Sin(now * 70f + ax * 3f);
                        Seg(ax, ay, bx, by, 0.22f + shiver, new Color(1f, 0.7f, 0.85f, 0.22f));            // the glow
                        Seg(ax, ay, bx, by, 0.07f, new Color(1f, 0.96f, 0.92f, 1f), 10);                  // the core
                    }
                    else if (st == "residue")                                                              // a sticky leftover: dull grey-violet, a bead of light crawling along it, fades out the last second
                    {
                        float fade = Mathf.Clamp01((t.GoneAt - now) / 1f), u = (now * 0.6f + ax * 0.13f) % 1f, bx2 = Mathf.Lerp(ax, bx, u), by2 = Mathf.Lerp(ay, by, u);
                        Seg(ax, ay, bx, by, 0.09f, new Color(0.5f, 0.42f, 0.62f, 0.7f * fade)); Seg(bx2 - 0.12f, by2, bx2 + 0.12f, by2, 0.12f, new Color(0.9f, 0.85f, 1f, 0.8f * fade), 10);
                    }
                    else                                                                                   // slack: sags into three segments and fades
                    {
                        float fade = Mathf.Clamp01((t.GoneAt - now) / Mathf.Max(0.1f, t.GoneAt - t.SlackAt)), sag = 0.5f * (1f - fade) + 0.15f, mx = (ax + bx) / 2f, my = (ay + by) / 2f + sag; var c = new Color(0.55f, 0.5f, 0.65f, 0.55f * fade);
                        Seg(ax, ay, mx, my, 0.05f, c); Seg(mx, my, bx, by, 0.05f, c);
                    }
                    if (st != "slack" && st != "residue" && t.Kind != "ghost") { Color kc = st == "taut" ? new Color(1f, 0.85f, 0.9f, 0.9f) : new Color(0.85f, 0.75f, 1f, 0.5f); Seg(ax - 0.08f, ay, ax + 0.08f, ay, 0.16f, kc, 10); Seg(bx - 0.08f, by, bx + 0.08f, by, 0.16f, kc, 10); }
                }
            HideFrom(_thr, n);
        }
    }
}
