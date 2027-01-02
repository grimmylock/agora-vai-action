// The live Mind Weaver's threads: real silk, not beams. A thread leaves her fingers, hangs in the air over the line it will bite along, its shadow under it, and sinks; on the floor it snaps tight and raises dust; slack it lies limp. What holds her net, her snare, her hook or her dead runs to her hands. Warm ones are her own (cut them).
// Drawn from WeaverBoss.Threads, as the rules (or a friend's copy of them) have them; nothing is decided here.
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveWeaver
    {
        static BossScene.Pic _fibre, _white; struct Snap { public float X, Y, At; } static readonly List<Snap> Seen = new List<Snap>(64);
        static readonly Color Dull = new Color(0.66f, 0.60f, 0.74f), Live = new Color(0.98f, 0.92f, 1f), Warm = new Color(1f, 0.60f, 0.52f), Old = new Color(0.46f, 0.43f, 0.44f);
        static Color32 C(Color c, float a) => BossScene.Tint(c.r, c.g, c.b, a);
        static bool _bends; static float _cx, _cy, _cz; static void Bend(float x, float y, float z) { _bends = true; _cx = x; _cy = y; _cz = z; }          // (the next rope is drawn towards this place on its way)
        /// <summary>A rope through the air from (ax, ay) at height az to (bx, by) at bz: it sags, wavers by amp sideways, and has its shadow on the floor.</summary>
        static void Rope(Quads q, float ax, float ay, float az, float bx, float by, float bz, float sag, float amp, float wave, float phase, float thick, Color tone, float a0, float a1, float shade = 0.34f)
        {
            float dx = bx - ax, dy = by - ay, flat = Mathf.Sqrt(dx * dx + dy * dy), len = Mathf.Sqrt(flat * flat + (bz - az) * (bz - az)); bool bends = _bends; _bends = false; if (len < 0.05f) return; int n = Mathf.Clamp(Mathf.CeilToInt(len / (len > 12f ? 0.42f : 0.28f)), bends ? 8 : 2, 64); float nx = flat > 0.1f ? -dy / flat : 1f, ny = flat > 0.1f ? dx / flat : 0f, lx = 0f, ly = 0f, lsx = 0f, lsy = 0f;
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n, env = Mathf.Sin(u * Mathf.PI), off = amp * env * (Mathf.Sin(u * len / wave * 6.2832f + phase) + 0.45f * Mathf.Sin(u * len / wave * 14.1f + phase * 1.7f)), x = ax + dx * u + nx * off, y = ay + dy * u + ny * off, z = Mathf.Max(0.02f, az + (bz - az) * u - sag * env); if (bends) { float v = 1f - u, p = v * v, q0 = 2f * u * v, q1 = u * u; x = p * ax + q0 * _cx + q1 * bx + nx * off; y = p * ay + q0 * _cy + q1 * by + ny * off; z = Mathf.Max(0.02f, p * az + q0 * _cz + q1 * bz); } float sx = x, sy = -y + z, gy = -y - 0.03f; if (i > 0)
                {
                    float ex = sx - lx, ey = sy - ly, el = Mathf.Max(0.001f, Mathf.Sqrt(ex * ex + ey * ey)), hx = -ey / el * thick * 0.5f, hy = ex / el * thick * 0.5f; float a = Mathf.Lerp(a0, a1, u); if (shade > 0f && a > 0.03f) { float fx = x - lsx, fy = gy - lsy, fl = Mathf.Max(0.001f, Mathf.Sqrt(fx * fx + fy * fy)), w = thick * (0.55f + 0.5f * Mathf.Min(1f, z)); BossScene.Band(BossScene.Floor, _white, lsx, lsy, -fy / fl * w, fx / fl * w, x, gy, -fy / fl * w, fx / fl * w, 0.3f, 0.7f, BossScene.Tint(0f, 0f, 0f, shade * a * (1f - 0.45f * Mathf.Min(1f, z * 0.5f))), BossScene.Tint(0f, 0f, 0f, shade * a * (1f - 0.45f * Mathf.Min(1f, z * 0.5f)))); }
                    int part = i & 3; var c = C(tone, a); BossScene.Band(q, _fibre, lx, ly, hx, hy, sx, sy, hx, hy, part * 0.25f, part * 0.25f + 0.25f, c, c);
                }
                lx = sx; ly = sy; lsx = x; lsy = gy;
            }
        }
        static void Glint(Quads q, float x, float y, float high, float size, Color tone, float a) => BossScene.Lay(q, _white, x, y, high, size, size, 45f, C(tone, a));
        static bool Hit(WeaverBoss.Thread t, float now)
        {
            if (now < t.TautAt || now > t.TautAt + 0.15f) return false; float x = (t.Ax + t.Bx) * 0.5f, y = (t.Ay + t.By) * 0.5f; for (int i = Seen.Count - 1; i >= 0; i--) { if (now - Seen[i].At > 0.6f) { Seen.RemoveAt(i); continue; } if (Mathf.Abs(Seen[i].X - x) + Mathf.Abs(Seen[i].Y - y) < 0.6f) return false; } if (Seen.Count < 64) Seen.Add(new Snap { X = x, Y = y, At = now }); return true;
        }
        static void Silk(WeaverBoss.Fight f, float now)
        {
            if (_fibre.W <= 0f) { _fibre = BossScene.Of("silk"); _white = BossScene.Of("white"); } var A = BossScene.Air; var F = BossScene.Floor; int net = 0, loop = 0, dead = 0; bool right = -Mathf.Sin(_yaw) * f.Side < 0f; var (hx, hy, hz) = Tip(!right, 1); float still = Mathf.Floor(now * 20f);
            // what runs from hand to hand while she weaves
            if (!f.Drained && f.DyingAt < 0f && now >= f.OpenUntil && _does != "rake") { float a = _does == "weaves" || _does == "winds" || _does == "cradle" || _does == "loom" ? 0.85f : 0.35f; if (_does == "weaves") { var chest = _p[Torso]; for (int i = 0; i < 8; i++) { var (lx, ly, lz) = Tip(i < 4, i % 4 + 1); var (rx, ry, rz) = Where(chest.To[2] + chest.T[2] * new P(11f, i < 4 ? 3f : -3f, 21f - 5f * (i % 4))); Rope(A, lx, ly, lz, rx, ry, rz, 0.22f + 0.17f * (i % 4), 0.03f, 0.9f, now * 3f + i, 0.055f, Dull, a, a, 0f); } }          // as in Yan's frames: it runs from her fingers to her breastbone
                else for (int i = 0; i < 4; i++) { var (lx, ly, lz) = Tip(true, i); var (rx, ry, rz) = Tip(false, (i * 2 + 1) % 5); float d = Mathf.Abs(lx - rx) + Mathf.Abs(lz - rz); Rope(A, lx, ly, lz, rx, ry, rz, 0.10f + 0.28f * d * (0.6f + 0.25f * i), 0.03f, 0.9f, now * 3f + i, 0.055f, Dull, a, a, 0f); } }
            for (int i = 0; i < WeaverBoss.Threads.Count; i++)
            {
                var t = WeaverBoss.Threads[i]; float ax = t.Ax, ay = t.Ay, bx = t.Bx, by = t.By, dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.05f) continue; dx /= len; dy /= len; string st = t.StateAt(now); float u = Mathf.Clamp01((now - t.Born) / Mathf.Max(0.05f, t.TautAt - t.Born)), sink = Ease(u), phase = ax * 1.7f + ay * 0.9f, gone = st == "slack" ? Mathf.Clamp01((t.GoneAt - now) / Mathf.Max(0.1f, t.GoneAt - t.SlackAt)) : 1f; bool cuttable = t.Cuttable != null || Net.Client && (t.Kind == "web" || t.Kind == "snare" || t.Kind == "heart" || t.Kind == "cord"); if (t.Kind != "cord" && t.Kind != "web" && t.Kind != "heart" && t.Kind != "ghost" && t.Kind != "residue" && Hit(t, now)) { for (float d = 0.6f; d < len; d += 1.9f) Bits.Dust(ax + dx * d, ay + dy * d, 0.5f, 2, 0.6f, now); BossScene.Sound("swing", bx, by, 0.5f, 1.7f, t.Kind == "loom" ? 0.04f : 0.08f); }
                switch (t.Kind)
                {
                    case "ghost":
                        if (st != "telegraph") break; if (Mathf.Abs(ax - bx) < 0.05f) { float z = Mathf.Lerp(8f, 0.5f, sink); Rope(A, bx, by + 0.6f, 9f, bx, by + 0.6f, z, 0f, 0.16f, 1.1f, now * 4f + phase, 0.07f, Dull, 0f, 0.9f, 0f); LiveGrowths.Shade(bx, by + 0.7f, 0.5f, 0.3f * sink); break; }          // a string falls out of the dark onto a body
                        if (len > 3f && Mathf.Abs(ay - _y) < 1.5f) Rope(A, hx, hy, hz, bx, by, 1.2f * (1f - sink) + 0.1f, 0.5f, 0.35f * (1f - 0.6f * sink), 1.6f, now * 3f + phase, 0.06f, Dull, 0.7f, 0.35f, 0.25f); break;          // the ends of a sweep's arc
                    case "cord": { float fy = ay + WeaverBoss.CeilingUp; Rope(A, ax, fy, 9f, ax, fy, 1.0f, 0f, 0.05f, 1.3f, now * 5f + phase, 0.075f, Live, 0f, 0.95f, 0f); var (lx, ly, lz) = Tip(right, 1 + dead++ % 4); Rope(A, lx, ly, lz, lx + (ax - lx) * 0.25f, ly, lz + 5f, 0f, 0.05f, 1.2f, now * 5f, 0.05f, Dull, 0.9f, 0f, 0f); Glint(A, ax, fy, 1.2f + Mathf.Repeat(now * 1.6f + phase, 3f), 0.06f, Live, 0.6f); break; }
                    case "residue": { float fade = Mathf.Clamp01(t.GoneAt - now); Rope(F, ax, ay, 0.03f, bx, by, 0.03f, 0f, 0.16f, 1.5f, phase, 0.10f, Old, 0.8f * fade, 0.8f * fade, 0.5f); break; }
                    case "web": { float z = st == "telegraph" ? Mathf.Lerp(5f, 0.5f, sink) : 0.5f * gone, a = st == "telegraph" ? 0.3f + 0.5f * sink : 0.95f * gone; Rope(F, ax, ay, z + 0.5f, bx, by, z + 0.5f, 0.45f, 0.02f + 0.10f * (1f - gone), 2.6f, now * 1.3f + phase, 0.085f, Color.Lerp(Dull, Live, 0.45f), a, a, 0.5f); if (st == "taut") Glint(F, Mathf.Lerp(ax, bx, Mathf.Repeat(now * 0.13f + phase, 1f)), Mathf.Lerp(ay, by, Mathf.Repeat(now * 0.13f + phase, 1f)), 0.6f, 0.055f, Live, 0.5f); break; }
                    case "heart":
                        { float cool = WeaverBoss.HeartsCooling(f) ? 0.35f : 1f, br = (0.75f + 0.25f * Mathf.Sin(now * 4f + phase)) * cool, a = (st == "telegraph" ? sink : gone); var tone = Color.Lerp(Old, Warm, br); bool left = bx > ax + 2f; var (lx, ly, lz) = Mathf.Abs(bx - ax) < 2f ? (_x, _y, 3.6f) : Tip(-Mathf.Sin(_yaw) >= 0f == left, 2); Bend(ax + dx * 0.6f, ay + dy * 0.6f, 0.9f); Rope(A, lx, ly, lz, ax + dx * 2.4f, ay + dy * 2.4f, 0.8f, 0.2f, 0.03f, 1.4f, now * 3f, 0.13f, tone, a, a, 0.3f); Rope(F, ax + dx * 2.4f, ay + dy * 2.4f, 0.8f, bx, by, 1.1f, 0.35f, 0.03f, 2.2f, now * 2f + phase, 0.14f, tone, a, a, 0.5f); for (int k = 0; k < 3 && st == "taut"; k++) { float w = Mathf.Repeat(now * 0.22f + k / 3f, 1f); Glint(F, Mathf.Lerp(ax, bx, w), Mathf.Lerp(ay, by, w), 0.9f - 0.3f * Mathf.Sin(w * 3.14f), 0.075f, Live, 0.8f * br); } break; }
                    case "snare":
                        {   // a loop that falls round somebody, held in her fist
                            float z = st == "telegraph" ? Mathf.Lerp(3.2f, 0.45f, sink) : 0.45f * gone, a = st == "telegraph" ? 0.35f + 0.6f * sink : gone; bool front = loop % 12 < 6; Rope(front ? A : F, ax, ay, z, bx, by, z, 0f, st == "telegraph" ? 0.10f : 0.03f, 0.8f, now * 6f + phase, st == "taut" ? 0.12f : 0.085f, st == "taut" ? Live : Dull, a, a, 0.55f); if (loop % 12 == 9 && st != "slack") { Rope(A, hx, hy, hz, ax, ay, z, 0.5f, 0.06f, 1.5f, now * 4f, 0.075f, Dull, 0.9f, a, 0.25f); Glint(A, ax, ay, z, 0.16f, Warm, a); } loop++; break;
                        }
                    case "cradle":
                        {
                            float z = st == "telegraph" ? Mathf.Lerp(2.6f, 0.05f, sink) : 0.04f; var tone = st == "taut" ? Live : Dull; float a = st == "telegraph" ? 0.25f + 0.55f * sink : gone; Rope(F, ax, ay, z, bx, by, z, 0f, st == "taut" ? 0.03f : 0.22f * (1f - sink) + 0.15f * (1f - gone), 1.2f, (st == "taut" ? still * 2.1f : now * 4f) + phase, st == "taut" ? 0.13f : 0.085f, tone, a, a, 0.5f); if (st != "slack" && net < 7) { var (lx, ly, lz) = Tip(net % 2 == 0, net / 2 % 5); Rope(A, lx, ly, lz, ax, ay, z, 0.35f * (st == "taut" ? 0.3f : 1f), 0.05f, 1.6f, now * 4f + net, 0.055f, Dull, 0.85f, 0.25f * a, 0f); } net++; break;
                        }
                    case "loom":
                        { float wait = t.TautAt - now, z = st == "telegraph" ? Mathf.Lerp(0.04f, 1.25f, Mathf.Clamp01((wait - 0.12f) / 0.55f)) * Mathf.Clamp01((now - t.Born) / 0.3f) : 0.04f, a = st == "telegraph" ? 0.25f + 0.55f * Mathf.Clamp01(1f - (wait - 0.2f) / 0.9f) : gone; Rope(F, ax, ay, z, bx, by, z, 0f, st == "taut" ? 0.05f : 0.05f + 0.16f * (1f - gone), st == "taut" ? 5f : 2.5f, (st == "taut" ? still * 2.4f : now * 2f) + phase, st == "taut" ? 0.15f : 0.085f, st == "taut" ? Live : Dull, a, a, 0.5f); break; }
                    default:
                        {   // thrown out of her hand: lash, fan, sweep, hook
                            float fly = st == "telegraph" ? Ease(Mathf.Clamp01(u / 0.42f)) : 1f, z = st == "telegraph" ? Mathf.Lerp(1.5f, 0.04f, Mathf.Clamp01((u - 0.25f) / 0.7f)) : t.Kind == "pull" && st == "taut" ? 0.55f : 0.04f, a = st == "telegraph" ? 0.5f + 0.35f * sink : gone; var tone = st == "taut" ? Live : Dull; float first = Mathf.Min(3.4f, len * 0.5f), mx = ax + dx * first, my = ay + dy * first, ex = mx + (bx - mx) * fly, ey = my + (by - my) * fly; bool tight = st == "taut"; float amp = tight ? 0.045f : st == "slack" ? 0.20f * (1f - gone) + 0.06f : 0.30f * (1f - sink) + 0.05f, thick = tight ? 0.14f : 0.085f;
                            if (st != "slack" || gone > 0.6f) Bend(ax + dx * first * 0.25f, ay + dy * first * 0.25f, z); if (_bends) Rope(A, hx, hy, hz, mx, my, z, tight ? 0.05f : 0.35f, amp * 0.5f, 1.5f, now * 5f, thick * 0.8f, tone, a, a, 0.25f); Rope(F, mx, my, z, ex, ey, tight && t.Kind != "pull" ? 0.04f : z + (fly < 1f ? 0.5f * Mathf.Sin(fly * 3.14f) : 0f), 0f, amp, 1.5f, (tight ? still * 2.3f : now * 5f) + phase, thick, tone, a, a, 0.5f);
                            if (t.Kind == "pull") { float turn = now * 340f; BossScene.Lay(A, _white, ex, ey, z + 0.02f, 0.30f, 0.07f, turn, C(Old, a)); BossScene.Lay(A, _white, ex + 0.10f * Mathf.Cos(turn * Mathf.Deg2Rad), ey, z + 0.10f, 0.18f, 0.06f, turn + 100f, C(Old, a)); } else if (fly < 1f) Glint(A, ex, ey, z + 0.1f, 0.12f, Live, 0.9f); break;
                        }
                }
                if (cuttable && st == "taut" && (t.Kind == "pull" || t.Kind == "snare" && loop % 4 == 0)) Glint(A, Mathf.Lerp(ax, bx, Mathf.Repeat(now * 0.9f, 1f)), Mathf.Lerp(ay, by, Mathf.Repeat(now * 0.9f, 1f)), 0.55f, 0.13f, Live, 0.9f);
            }
            if (f.Drained) for (int i = 0; i < 7; i++)
            {   // what she hangs from: they part one after another
                float cut = f.DyingAt < 0f ? 9f : i * 0.2f - (now - f.DyingAt); if (cut < 0f) { if (cut > -0.05f) { Bits.Dust(_x, _y, 0.6f, 4, 0.8f, now); BossScene.Sound("weaver_snap", _x, _y, 0.8f, 1f + 0.06f * i, 0.1f); } continue; } var (lx, ly, lz) = i < 3 ? Tip(true, i + 1) : i < 6 ? Tip(false, i - 2) : (_x, _y, 5.4f); Rope(A, lx, ly, lz, lx + 0.25f * (i - 3), ly, lz + 7f, 0f, 0.02f, 1.6f, now * 2f + i, 0.075f, Live, 0.95f, 0f, 0f);
            }
        }
        /// <summary>What the rules mark with a spark (a cut, a hit) she shows as torn fibres (CombatFxView).</summary>
        internal static void Torn(float x, float y, string what) { float now = Time.time; Bits.Dust(x + 0.5f, y + 0.3f, what == "weaver_cut" ? 0.6f : 0.35f, what == "weaver_cut" ? 7 : 3, what == "weaver_cut" ? 1.4f : 0.8f, now); }
    }
}
