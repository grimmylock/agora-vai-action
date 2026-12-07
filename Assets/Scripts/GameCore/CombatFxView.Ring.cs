// 2026-11-30 (Yan: "damage per second plus a short stun ... the electrified look must be a CONTINUOUS crackle along the grating and gantry, hand-built; the ready-made pixelfx lightning reads as a small explosion"):
// the electrified ring of the eel's deck. Drawn from plain lines and flat quads, no ready-made effects: a faint cold glow that breathes on every live grating tile near the player, short jagged white arcs
// that jump along and across the grating (re-rolled 18 times a second, so they flicker and never hold still), brighter and busier when a player stands on it or just touched it, and a hotter crackle
// round a pole while the eel is grounded. Tiles come from EelArena.Grid (the ring and the gantry); it shows from the moment the fight starts until the eel dies. Never seen in Unity yet.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        readonly List<SpriteRenderer> _ringGlow = new List<SpriteRenderer>(), _ringArc = new List<SpriteRenderer>();
        const float RingShow = 15f; const int RingArcMax = 260, RingGlowMax = 150;

        int RingLine(int n, Vector3 a, Vector3 b, int order, float glowW, float coreW, float glowA, float coreA)
        {
            float dx = b.x - a.x, dy = b.y - a.y, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.004f) return n;
            var mid = (a + b) * 0.5f; float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
            for (int layer = 0; layer < 2; layer++)
            {
                if (_ringArc.Count > RingArcMax * 2 && n >= RingArcMax * 2) return n;
                var sr = Pooled(_ringArc, n++, "RingArc", 2); if (sr == null) continue;
                sr.sprite = White(); sr.sortingOrder = order + layer;
                sr.color = layer == 0 ? new Color(0.4f, 0.75f, 1f, glowA) : new Color(0.93f, 0.98f, 1f, coreA);
                sr.transform.position = mid; sr.transform.rotation = Quaternion.Euler(0f, 0f, ang); sr.transform.localScale = new Vector3(len + 0.015f, layer == 0 ? glowW : coreW, 1f);
            }
            return n;
        }

        static uint RingHash(int x, int y, int k) { uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663) ^ (uint)(k * 83492791); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; return h; }
        static float R01(uint h, int salt) { uint v = h * 2654435761u + (uint)salt * 40503u; v ^= v >> 16; return (v & 0xFFFF) / 65535f; }

        void DrawRing()
        {
            var dk = EelArena.Deck; var pl = Player.Current; if (dk != null && Net.Client) dk.Now = Time.time;
            if (dk == null || !dk.Electrified || pl == null || EelArena.Grid.Count == 0) { HideFrom(_ringGlow, 0); HideFrom(_ringArc, 0); return; }
            float t = Time.time; int roll = Mathf.FloorToInt(t * 18f); var (px, py) = Ballistics.Pos(pl);
            int g = 0, a = 0;
            foreach (var (tx, ty) in EelArena.Grid)
            {
                float ddx = tx + 0.5f - px, ddy = ty + 0.5f - py; if (ddx * ddx + ddy * ddy > RingShow * RingShow) continue;
                bool hot = Mathf.Abs(ddx) < 0.9f && Mathf.Abs(ddy) < 0.9f;                                            // the player stands on it
                int order = TacticalGridView.SortAt(-(ty + 0.95f)) - 3;
                if (g < RingGlowMax)
                {
                    var sr = Pooled(_ringGlow, g++, "RingGlow", 2);
                    if (sr != null)
                    {
                        float breath = 0.5f + 0.5f * Mathf.Sin(t * 5f + (tx * 0.7f + ty * 1.3f)), flick = R01(RingHash(tx, ty, roll), 1);
                        sr.sprite = White(); sr.sortingOrder = order - 1; sr.color = new Color(0.45f, 0.8f, 1f, (hot ? 0.20f : 0.07f) + 0.05f * breath + 0.05f * flick);
                        sr.transform.position = W(tx + 0.5f, ty + 0.5f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = new Vector3(1f, 1f, 1f);
                    }
                }
                uint h = RingHash(tx, ty, roll); float chance = hot ? 0.95f : 0.30f;
                if (R01(h, 2) > chance) continue;
                int arcs = hot ? 2 : 1;
                for (int k = 0; k < arcs; k++)
                {
                    // a jagged arc of 3-5 short segments from a point on this tile toward a neighbour tile's edge (along the grating's run, or across it), floating a hair above the plates
                    var p0 = new Vector3(tx + R01(h, 10 + k), ty + R01(h, 20 + k), 0f); float ang = R01(h, 30 + k) * Mathf.PI * 2f; int segs = 3 + (int)(R01(h, 40 + k) * 3f);
                    var prev = W(p0.x, p0.y, 0.12f);
                    for (int s = 0; s < segs; s++)
                    {
                        ang += (R01(h, 50 + k * 7 + s) - 0.5f) * 2.2f; float len = 0.18f + 0.30f * R01(h, 70 + k * 7 + s);
                        var next = prev + new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * len;
                        a = RingLine(a, prev, next, order, 0.06f, 0.025f, hot ? 0.45f : 0.28f, 0.95f); prev = next;
                    }
                }
            }
            // a hotter crackle round a pole while the eel is grounded on it: short bright arcs jumping up and out from the pole's foot
            if (dk.Pinned && dk.PinnedPole >= 0)
            {
                var pole = EelFightSpec.Poles[dk.PinnedPole]; float cx = EelArena.Origin.x + pole.x + 0.5f, cy = EelArena.Origin.y + pole.y + 0.5f; uint h = RingHash(pole.x, pole.y, roll); int order = TacticalGridView.SortAt(-(cy + 1.2f)) + 4;
                for (int k = 0; k < 5; k++)
                {
                    float ang = R01(h, 90 + k) * Mathf.PI * 2f, r1 = 0.4f + 0.5f * R01(h, 100 + k), r2 = r1 + 0.5f + 0.6f * R01(h, 110 + k);
                    var q0 = W(cx + Mathf.Cos(ang) * r1, cy + Mathf.Sin(ang) * r1 * 0.6f, 0.5f * R01(h, 120 + k)); var qm = q0 + new Vector3(Mathf.Cos(ang + 0.5f), Mathf.Sin(ang + 0.5f), 0f) * 0.3f; var q1 = W(cx + Mathf.Cos(ang) * r2, cy + Mathf.Sin(ang) * r2 * 0.6f, 0.4f + 0.5f * R01(h, 130 + k));
                    a = RingLine(a, q0, qm, order, 0.09f, 0.035f, 0.5f, 1f); a = RingLine(a, qm, q1, order, 0.09f, 0.035f, 0.5f, 1f);
                }
            }
            HideFrom(_ringGlow, g); HideFrom(_ringArc, a);
        }
    }
}
