// The Mind Weaver's threads (WeaverBoss.cs), drawn every frame from WeaverBoss.Threads with pooled 1x1 quads (no sprites):
//   telegraph = a loose wavering strand being spun; taut = two strands braided round each other, humming; slack = limp yarn drooping and fading.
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
            // a woven strand: a polyline bowed sideways by a travelling wave (pinned at both ends), so a thread reads as spun cord and not a beam
            void Strand(float ax, float ay, float bx, float by, float amp, float wave, float phase, float width, Color col, int order = 9)
            {
                float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.01f) return;
                int steps = Mathf.Clamp(Mathf.CeilToInt(len / 0.7f), 2, 26); float nx = -dy / len, ny = dx / len, px = ax, py = ay;
                for (int i = 1; i <= steps; i++)
                {
                    float u = i / (float)steps, env = Mathf.Sin(u * Mathf.PI), off = amp * env * Mathf.Sin(u * len / wave * 6.2832f + phase);
                    float qx = ax + dx * u + nx * off, qy = ay + dy * u + ny * off; Seg(px, py, qx, qy, width, col, order); px = qx; py = qy;
                }
            }
            var f = WeaverBoss.Current;
            if (f != null && !f.Gone)
            {
                // the sweep's arc: the two end lines (ghosts) bound a faint fan of rays from her hand, so the whole danger wedge shows during the warning
                var gh = new List<WeaverBoss.Thread>(); foreach (var t in WeaverBoss.Threads) if (t.Kind == "ghost" && t.StateAt(now) == "telegraph") gh.Add(t);
                for (int gi = 0; gi + 1 < gh.Count; gi += 2)
                {
                    var g0 = gh[gi]; var g1 = gh[gi + 1]; float a0 = Mathf.Atan2(g0.By - g0.Ay, g0.Bx - g0.Ax), a1 = Mathf.Atan2(g1.By - g1.Ay, g1.Bx - g1.Ax), da = Mathf.DeltaAngle(a0 * Mathf.Rad2Deg, a1 * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                    for (int k = 1; k < 12; k++) { float an = a0 + da * k / 12f, ln = WeaverBoss.WallLen(g0.Ax, g0.Ay, an * Mathf.Rad2Deg); Strand(g0.Ax, g0.Ay, g0.Ax + Mathf.Cos(an) * ln, g0.Ay + Mathf.Sin(an) * ln, 0.18f, 1.6f, now * 3f + k, 0.07f, new Color(0.7f, 0.5f, 1f, 0.12f), 8); }   // loose strands, not ruled rays
                }
            }
            if (f != null && !f.Gone)
                foreach (var t in WeaverBoss.Threads)
                {
                    string st = t.StateAt(now); float ax = t.Ax, ay = t.Ay, bx = t.Bx, by = t.By, len = Mathf.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
                    if (len < 0.05f) continue;
                    if (st == "telegraph")                                                                 // THROWN: a weighted strand leaves her hand, arcs through the air and lands, paying out behind it; faint beads mark where it will lie
                    {
                        float k = 0.5f + 0.5f * Mathf.Sin(now * 8f), dur = Mathf.Max(0.15f, t.TautAt - t.Born), u = Mathf.Clamp01((now - t.Born) / dur);
                        var (fx0, fy0) = Ballistics.Pos(f.Unit); bool own = Mathf.Abs(ay - (fy0 - 0.4f * WeaverBoss.Sc)) < 1f && Mathf.Abs(Mathf.Abs(ax - fx0) - WeaverBoss.HandDx) < 1f;   // starts under one of her hands: the cord stays in that hand
                        float hx = own ? ax : fx0 + (bx >= fx0 ? WeaverBoss.HandDx : -WeaverBoss.HandDx), hy = fy0 - WeaverBoss.HandUp; bool far = !own;   // her raised hand on the side it is thrown to (the sprite's arms are ~4 tiles above her base)
                        float u1 = far ? Mathf.Clamp01(u / 0.3f) : 1f, u2 = far ? Mathf.Clamp01((u - 0.3f) / 0.7f) : u; u1 = 1f - (1f - u1) * (1f - u1); u2 = 1f - (1f - u2) * (1f - u2);
                        Color tc = new Color(0.82f, 0.7f, 1f, 0.75f);
                        if (far && u1 < 1f)                                                                // from her hand to this thread's start: a weight on a cord, arcing
                        {
                            float tx = Mathf.Lerp(hx, ax, u1), ty = Mathf.Lerp(hy, ay, u1) - Mathf.Sin(u1 * Mathf.PI) * 0.9f;
                            Strand(hx, hy, tx, ty, 0.3f, 1.2f, now * 9f, 0.05f, tc); Seg(tx - 0.09f, ty, tx + 0.09f, ty, 0.18f, new Color(1f, 0.92f, 1f, 0.95f), 10);
                        }
                        if (u2 > 0.02f)                                                                    // from its start across the floor: the tip flies on an arc, the cord trails loose behind it
                        {
                            float tx = ax + (bx - ax) * u2, ty = ay + (by - ay) * u2 - Mathf.Sin(u2 * Mathf.PI) * 0.7f * (1f - u2 * 0.4f);
                            float ox = own ? hx : ax, oy = own ? hy : ay;   // an own cord pays out from the raised hand, not from her base
                            Strand(ox, oy, tx, ty, 0.32f * (1f - u2) + 0.06f, 1.1f, now * 8f + ax, 0.055f, tc); Strand(ox, oy, tx, ty, 0.22f * (1f - u2) + 0.04f, 1.6f, -now * 6f + ay, 0.035f, new Color(0.65f, 0.5f, 0.95f, 0.5f));
                            Seg(tx - 0.09f, ty, tx + 0.09f, ty, 0.18f, new Color(1f, 0.92f, 1f, 0.95f), 10);
                        }
                        float ux = (bx - ax) / len, uy = (by - ay) / len;
                        for (float d = 0.3f; d < len; d += 0.9f) Seg(ax + ux * d - 0.04f, ay + uy * d, ax + ux * d + 0.04f, ay + uy * d, 0.09f, new Color(0.8f, 0.7f, 1f, 0.15f + 0.2f * k));   // the beads
                    }
                    else if (st == "taut" && t.Kind == "web")                                              // the phase 3 web: a dull, slightly sagging cord that hums when you touch it
                    {
                        Strand(ax, ay, bx, by, 0.12f, 2.8f, ax * 0.7f + ay, 0.07f, new Color(0.62f, 0.5f, 0.82f, 0.9f), 9); Strand(ax, ay, bx, by, 0.08f, 1.9f, ay * 0.9f - ax, 0.04f, new Color(0.88f, 0.8f, 1f, 0.55f), 9);
                    }
                    else if (st == "taut" && t.Kind == "heart")                                            // a heart strand: warm, glowing, breathing (cut it to open her)
                    {
                        float br = (0.65f + 0.35f * Mathf.Sin(now * 4f + ax)) * (WeaverBoss.HeartsCooling(f) ? 0.3f : 1f);   // W4 (Yan): dim while a cut heart's cooldown runs (cutting another does nothing then)
                        FxLights.Glow((ax + bx) * 0.5f, -(ay + by) * 0.5f, 2.5f, 0.7f * br, 1f, 0.6f, 0.65f);   // the heart strand lights the floor round it (boss brief task 1)
                        Seg(ax, ay, bx, by, 0.26f, new Color(1f, 0.55f, 0.7f, 0.16f * br)); Strand(ax, ay, bx, by, 0.1f, 2.2f, now * 2f, 0.1f, new Color(1f, 0.8f, 0.7f, br), 10); Strand(ax, ay, bx, by, 0.1f, 2.2f, now * 2f + Mathf.PI, 0.07f, new Color(1f, 0.5f, 0.75f, br), 10);
                    }
                    else if (st == "taut")                                                                 // landed: a rope of two strands twisted round each other, lying in a loose S (not a ruled line), humming
                    {
                        float hum = 0.03f * Mathf.Sin(now * 60f + ax * 3f), tw = now * 10f;
                        Seg(ax, ay, bx, by, 0.12f, new Color(0.75f, 0.45f, 1f, 0.12f));
                        Strand(ax, ay, bx, by, 0.15f + hum, 2.4f, 0.6f, 0.11f, new Color(1f, 0.86f, 0.95f, 1f), 10);
                        Strand(ax, ay, bx, by, 0.15f + hum, 2.4f, 0.6f + 0.35f * Mathf.Sin(tw), 0.085f, new Color(0.82f, 0.62f, 1f, 1f), 10);
                    }
                    else if (st == "residue")                                                              // a sticky leftover: dull grey-violet, a bead of light crawling along it, fades out the last second
                    {
                        float fade = Mathf.Clamp01((t.GoneAt - now) / 1f), u = (now * 0.6f + ax * 0.13f) % 1f, bx2 = Mathf.Lerp(ax, bx, u), by2 = Mathf.Lerp(ay, by, u);
                        Strand(ax, ay, bx, by, 0.12f, 0.8f, now * 1.5f + ax, 0.07f, new Color(0.5f, 0.42f, 0.62f, 0.7f * fade)); Seg(bx2 - 0.12f, by2, bx2 + 0.12f, by2, 0.12f, new Color(0.9f, 0.85f, 1f, 0.8f * fade), 10);
                    }
                    else                                                                                   // slack: goes limp, drifts and droops like loose yarn, fading
                    {
                        float fade = Mathf.Clamp01((t.GoneAt - now) / Mathf.Max(0.1f, t.GoneAt - t.SlackAt)), sag = 0.5f * (1f - fade) + 0.15f; var c = new Color(0.55f, 0.5f, 0.65f, 0.55f * fade);
                        Strand(ax, ay + sag * 0.5f, bx, by + sag, 0.22f * (1f - fade) + 0.06f, 1.1f, now * 2f + ax, 0.045f, c);
                    }
                    if ((st == "taut" || st == "slack") && Mathf.Abs(ay - (WeaverBoss.Hand(f).y)) < 1f && Mathf.Abs(ax - WeaverBoss.Hand(f).x) < 1f && t.Kind != "ghost")   // the end still in her raised hand: a loose cord hangs from it to where the thread lies
                    { float fd = st == "slack" ? Mathf.Clamp01((t.GoneAt - now) / Mathf.Max(0.1f, t.GoneAt - t.SlackAt)) : 1f; var (_, fy1) = Ballistics.Pos(f.Unit); Strand(ax, fy1 - WeaverBoss.HandUp, ax, ay, 0.22f, 1.4f, now * 3f, 0.06f, new Color(0.9f, 0.8f, 1f, 0.7f * fd)); }
                    if (t.Kind == "loom" && st != "slack") { foreach (var q in new[] { (ax, ay), (bx, by) }) { Seg(q.Item1 - 0.16f, q.Item2, q.Item1 + 0.16f, q.Item2, 0.3f, new Color(0.72f, 0.55f, 0.25f, 0.95f), 8); Seg(q.Item1 - 0.08f, q.Item2, q.Item1 + 0.08f, q.Item2, 0.14f, new Color(1f, 0.85f, 0.5f, 0.95f), 8); } }   // the brass floor plates it is tied to
                    if (t.Kind == "pull" && st == "taut")                                                  // the hook at the cord's end: a small J of two bars, turning
                    {
                        float hk = now * 6f; for (int h2 = 0; h2 < 2; h2++) { float an = hk + h2 * 2.2f; Seg(bx, by, bx + Mathf.Cos(an) * 0.35f, by + Mathf.Sin(an) * 0.35f, 0.09f, new Color(1f, 0.9f, 0.85f, 1f), 10); }
                    }
                    if (st == "taut" && (t.Kind == "web" || t.Kind == "snare" || t.Kind == "pull" || t.Kind == "cord"))   // 2026-12-19: a cuttable thread wears a cyan halo (the hint says: blade through the cyan)
                        Seg(ax, ay, bx, by, 0.3f, new Color(0.35f, 1f, 0.95f, 0.14f + 0.08f * Mathf.Sin(now * 6f + ax)), 9);
                    if (st != "slack" && st != "residue" && t.Kind != "ghost") { Color kc = st == "taut" ? new Color(1f, 0.85f, 0.9f, 0.9f) : new Color(0.85f, 0.75f, 1f, 0.5f); Seg(ax - 0.08f, ay, ax + 0.08f, ay, 0.16f, kc, 10); Seg(bx - 0.08f, by, bx + 0.08f, by, 0.16f, kc, 10); }
                }
            HideFrom(_thr, n);
        }
    }
}
