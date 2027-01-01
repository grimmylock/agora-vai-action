// 2027-01-01 (Yan, on his plan for the brain: "Fix brain and shots"): the vat room's attacks, painted like the bosses and the rooms: small solids in hard texels (ArtSource/mutants3d/boss_fx/shots.py), 32 a tile, never scaled and never turned. Each attack has a shape of its own:
// ring a cell, spiral a drop with a tail, aimed a splinter, orbit a burr, the closing ring claws, the pull heavy lumps. They start inside the tank, behind its glass and its posts; the glass ripples where one goes through, and what flies away from you passes behind the tank. Only drawn: BrainBoss says where everything is.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveSpecimen
    {
        static readonly Quads Shots_ = new Quads(), Inside = new Quads(), Behind = new Quads(), OnGlass = new Quads(), OnFloor = new Quads(); static Texture2D _shotSheet; static Dictionary<string, (BossScene.Pic p, float x, float y)> _shotAt; static BossScene.Pic[] _cell, _drop, _dart, _hook, _burr, _lump, _pop, _flare, _rip, _ray, _front, _scorch;
        /// <summary>Something short: a burst (on the floor plane), a ripple (on the glass: X from the middle, Y up), a burn.</summary>
        struct Brief { public float X, Y, Born, Long; public int Seed; } static readonly Brief[] Pops = new Brief[48], Rips = new Brief[20], Burns = new Brief[64]; static int _popAt, _ripAt, _burnAt; static readonly float[] Far = new float[Rays]; const int Rays = 96; static float _ripped;
        static void ForgetShots() { System.Array.Clear(Pops, 0, Pops.Length); System.Array.Clear(Rips, 0, Rips.Length); System.Array.Clear(Burns, 0, Burns.Length); }
        static bool ShotPics()
        {
            if (_shotAt != null) return _shotSheet != null; _shotSheet = Sheet("live_shots", 512f, FilterMode.Point, _shotAt = new Dictionary<string, (BossScene.Pic, float, float)>()); if (_shotSheet == null) return false; BossScene.Pic[] Row(string n, int k) { var a = new BossScene.Pic[k]; for (int i = 0; i < k; i++) a[i] = _shotAt[n + i].p; return a; }
            _cell = Row("cell", 4); _drop = Row("drop", 16); _dart = Row("dart", 16); _hook = Row("hook", 16); _burr = Row("burr", 4); _lump = Row("lump", 4); _pop = Row("pop", 4); _flare = Row("flare", 4); _rip = Row("ripple", 4); _ray = Row("ray", 4); _front = Row("front", 4); _scorch = Row("scorch", 3); return true;
        }
        static int Way(float dx, float dy) => Mathf.RoundToInt(Mathf.Atan2(-dy, dx) / (Mathf.PI / 8f)) & 15;
        static float Grid(float v) => Mathf.Round(v * 32f) / 32f;
        /// <summary>A picture at its own size, on the grid of its own texels.</summary>
        static void Pix(Quads q, in BossScene.Pic p, float x, float up, float alpha = 1f) { float w = p.W / 64f, h = p.H / 64f; x = Grid(x - w); up = Grid(up - h); var c = BossScene.See(alpha); q.Put(x, up, x, up + h * 2f, x + w * 2f, up + h * 2f, x + w * 2f, up, p.U0, p.V0, p.U1, p.V1, c, c); }
        static void Burst_(float x, float y, float now) { Pops[_popAt = (_popAt + 1) % Pops.Length] = new Brief { X = x, Y = y, Born = now, Long = 0.24f }; Burn(x, y, 1.6f, now); }
        static void Burn(float x, float y, float last, float now) => Burns[_burnAt = (_burnAt + 1) % Burns.Length] = new Brief { X = x, Y = y, Born = now, Long = last, Seed = _burnAt };
        static void Ripple(float x, float up, float now) => Rips[_ripAt = (_ripAt + 1) % Rips.Length] = new Brief { X = Mathf.Clamp(x, -0.55f, 0.55f), Y = up, Born = now, Long = 0.34f };
        /// <summary>Which layer a place belongs to: in the tank (0), behind it (1), in front of everything (2). x, y from where he fires, up from the tank's foot.</summary>
        static int Where(float x, float y, float up) => x * x / 0.81f + y * y / 0.32f < 1f ? 0 : y < 0.6f && Mathf.Abs(x) < 1.35f && up < 5.4f && y < 0f ? 1 : 2;
        static Quads Of(int where) => where == 0 ? Inside : where == 1 ? Behind : Shots_;

        static void VatFx(BrainBoss.Fight f, Body b, float now, float dt)
        {
            Shots_.N = Inside.N = Behind.N = OnGlass.N = OnFloor.N = 0; FxPics(); if (!ShotPics()) return; _fxAt = now; var F = BossScene.Floor; var A = BossScene.Air; var (cx, cy) = BrainBoss.Center(f); float h0 = b.High - 1f, foot = -cy - 1f; if (b.Out(now, dt, "pulse")) { for (int i = 0; i < 3; i++) Ripple((i - 1) * 0.35f, h0 + 0.7f + 0.5f * (i & 1), now); Mind.Dust(cx, cy + 1.6f, 1.2f, 12, 3f, now); }
            for (int i = 0; i < BrainBoss.Orbs.Count; i++)
            {
                var o = BrainBoss.Orbs[i]; int id = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o), seed = Net.Client ? i : id & 1023; bool hangs = o.Hold > 0f, his = !hangs && o.R <= 0f && o.Kind != "shard" && o.Look != "close" && o.Look != "orbit"; if (!hangs) Is_.Add(id, o.X, o.Y); float dx = o.X - cx, dy = o.Y - cy, d = Mathf.Sqrt(dx * dx + dy * dy), high = his ? Settle(h0, Mathf.Max(o.Age, d / 6f)) : Plane, up = -o.Y + high; int at = his ? Where(dx, dy, up - foot) : 2; var q = Of(at); int spin = ((int)(o.Age * 12f) + seed) & 3;
                if (his && at == 2 && o.Dy > -0.35f) { float px = dx - o.Dx * o.Speed * dt, py = dy - o.Dy * o.Speed * dt; if (Where(px, py, 9f) == 0) Ripple(dx, up - foot, now); }
                if (o.Kind == "shard") { Chip(o.Look, o.X, o.Y, high, o.Age, seed); continue; }
                if (o.Kind == "bolt") Pix(q, _dart[Way(o.Dx, o.Dy)], o.X, up); else if (o.Kind == "void") Pix(q, _lump[((int)(o.Age * 7f) + seed) & 3], o.X, up); else if (o.Look == "spiral") Pix(q, _drop[Way(o.Dx, o.Dy)], o.X, up); else if (o.Look == "orbit") Pix(q, _burr[spin], o.X, up + (hangs ? 0.25f * Mathf.Clamp01(o.Hold - o.Age) : 0f));
                else if (o.Look == "close") { int k = hangs ? (int)(o.Age / 0.07f) : 9; Pix(q, k < 4 ? _pop[3 - k] : _hook[Way(o.Dx, o.Dy)], o.X, up); }          // (drawn together out of splinters)
                else Pix(q, _cell[spin], o.X, up); if (at == 2) Pix(OnFloor, _scorch[0], o.X, -o.Y - 0.05f, 0.45f);          // its shadow
            }
            Burst(false, now);
            for (int i = 0; i < BrainBoss.Beams.Count; i++) Beam(cx, cy, h0, foot, BrainBoss.Beams[i].Angle, BrainBoss.Beams[i].Length, now);
            if (b.Winds && b.Kind == "laser" && Prey(f.Unit, cx, cy, out float tx, out float ty)) { float u = Mathf.Clamp01((now - b.WindAt) / b.WindLong), a = Mathf.Atan2(ty - cy, tx - cx) * Mathf.Rad2Deg + 90f; for (int k = 0; k < (f.Phase >= 3 ? 2 : 1); k++) Thread_(cx, cy, h0, foot, a + 180f * k, Reach(cx, cy, a + 180f * k), u, now); }
            for (int i = 0; i < BrainBoss.Cones.Count; i++) Cone(cx, cy, BrainBoss.Cones[i].Angle, BrainBoss.Cones[i].Length, 1f, now); if (BrainBoss.Cones.Count == 0 && b.Winds && b.Kind == "scan") { float u = Mathf.Clamp01((now - b.WindAt) / b.WindLong), a = Aim(f); Cone(cx, cy, a, Mathf.Min(14f, Reach(cx, cy, a)), 0.10f + 0.5f * u * u, now); if (f.Phase >= 3) Cone(cx, cy, a + 310f, Mathf.Min(14f, Reach(cx, cy, a + 310f)), 0.10f + 0.5f * u * u, now); }
            for (int i = 0; i < BrainBoss.Bursts.Count; i++)
            {
                var q = BrainBoss.Bursts[i]; int seed = (int)(q.X * 17f + q.Y * 31f) & 255; if (q.FiredAt < 0f) { Mind.Mark(F, q.X, q.Y, BrainBoss.BurstR, 1f - (q.At - now) / BrainBoss.BurstDelay, q.At - now, seed, now); continue; }
                if (now - q.FiredAt < dt + 0.001f) { Mind.Dust(q.X, q.Y, 1.0f, 8, 1.8f, now); BossScene.Sound("hz_splash", q.X, q.Y, 0.8f, 0.7f, 0.18f); for (int k = 0; k < 9; k++) { float a = k * 0.698f, r = BrainBoss.BurstR * 0.62f; Burst_(q.X + Mathf.Cos(a) * r, q.Y + Mathf.Sin(a) * r, now); } } Pix(Shots_, _flare[(int)(now * 20f) & 3], q.X, -q.Y + 0.3f);
            }
            if (BrainBoss.Pulse != null) Wave(cx, cy, BrainBoss.Pulse, now);
            if (now < f.PullUntil) Drag(cx, cy, h0, now); for (int i = 0; i < BrainBoss.Throws.Count; i++) { var t = BrainBoss.Throws[i]; float age = now - t.Born; if (age < dt + 0.001f) { Mind.Dust(t.X, t.Y + 0.4f, 0.8f, 7, 1.1f, now); Mind.Chips(t.X, t.Y + 0.3f, 6, 1.4f, now); BossScene.Sound("hz_slam_rock", t.X, t.Y, 0.6f, 1.2f, 0.1f); } Pix(OnFloor, _scorch[1], t.X, -t.Y - 0.35f, 0.9f); BossScene.Lay(F, _soft, t.X, t.Y, 0.75f, 1.8f, 1.8f, 0f, BossScene.Tint(0.6f, 0.3f, 1f, 0.28f)); }
            Marks(now);
        }
        /// <summary>The short things: bursts, ripples on the glass, burns on the floor.</summary>
        static void Marks(float now)
        {
            if (!ShotPics()) return; float foot = -BrainBoss.VatY - 0.5f, mid = BrainBoss.VatX + 0.5f; if (BrainBoss.Current != null && !BrainBoss.Current.Gone) { mid = BrainBoss.Current.HomeX + 0.5f; foot = -BrainBoss.Current.HomeY - 0.5f; }
            for (int i = 0; i < Pops.Length; i++) { ref var p = ref Pops[i]; if (p.Long <= 0f) continue; float u = (now - p.Born) / p.Long; if (u >= 1f || u < 0f) { p.Long = 0f; continue; } Pix(Shots_, _pop[(int)(u * 4f)], p.X, -p.Y + Plane); }
            for (int i = 0; i < Rips.Length; i++) { ref var p = ref Rips[i]; if (p.Long <= 0f) continue; float u = (now - p.Born) / p.Long; if (u >= 1f || u < 0f) { p.Long = 0f; continue; } Pix(OnGlass, _rip[(int)(u * 4f)], mid + p.X, foot + p.Y); }
            for (int i = 0; i < Burns.Length; i++) { ref var p = ref Burns[i]; if (p.Long <= 0f) continue; float u = (now - p.Born) / p.Long; if (u >= 1f || u < 0f) { p.Long = 0f; continue; } Pix(OnFloor, _scorch[p.Seed % 3], p.X, -p.Y, Mathf.Ceil((1f - u) * 4f) * 0.16f); }
        }
        /// <summary>The beam: out of the cleft, through the glass, down to the plane it burns on; its edge is torn and never still; where it ends the floor burns.</summary>
        static void Beam(float x, float y, float h0, float foot, float deg, float len, float now)
        {
            float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), px = x, py = -y + h0, pnx = 0f, pny = 0f; int n = Mathf.Max(2, Mathf.CeilToInt(len * 2f)), run = (int)(now * 24f), was = 0; var see = BossScene.See(1f); var p = _ray[run & 3]; for (int k = 0; k <= n; k++)
            {
                float d = Mathf.Min(len, k * 0.5f), u = Mathf.Clamp01(d / 2.4f), h = Plane + (h0 - Plane) * (1f - u) * (1f - u), qx = x + c * d, qy = -(y + s * d) + h, dx = k == 0 ? c : qx - px, dy = k == 0 ? -s : qy - py, l = Mathf.Sqrt(dx * dx + dy * dy) + 1e-5f, w = 13f / 32f, nx = -dy / l * w, ny = dx / l * w; if (k > 0) { int at = Where(c * d, s * d, qy - foot); float v = ((k + run * 3) & 7) / 8f; BossScene.Band(Of(was), p, px, py, pnx, pny, qx, qy, nx, ny, v, v + 0.125f, see, see); if (was == 0 && at == 2) { Pix(OnGlass, _flare[(run >> 1) & 3], qx, qy, 0.9f); if (now - _ripped > 0.10f || now < _ripped) { _ripped = now; Ripple(c * 0.8f, qy - foot, now); } } was = at; } px = qx; py = qy; pnx = nx; pny = ny;
            }
            float ex = x + c * len, ey = y + s * len; Pix(Shots_, _flare[(run >> 1) & 3], ex, -ey + Plane); if (Roll(run, 2) < 0.5f) { Burn(ex - c * 0.3f, ey - s * 0.3f, 3f, now); Mind.Add(Splashes.Bit.Drop, ex, ey, Plane, -c * 1.4f + (Roll(run, 4) - 0.5f) * 2.4f, -s * 1.4f + (Roll(run, 5) - 0.5f) * 2.4f, 1.6f, 0.10f, 0.7f, now); }
        }
        /// <summary>Where the beam will start: crumbs of light along its line, more and more of them.</summary>
        static void Thread_(float x, float y, float h0, float foot, float deg, float len, float ready, float now)
        {
            float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a); var p = _ray[0]; int beat = (int)(now * 12f); for (int k = 2; k < (int)(len * 6f); k++) { if (Roll(k, beat & 7) > 0.25f + 0.55f * ready) continue; float d = k / 6f, u = Mathf.Clamp01(d / 2.4f), h = Plane + (h0 - Plane) * (1f - u) * (1f - u), up = Grid(-(y + s * d) + h), qx = Grid(x + c * d), w = (ready > 0.7f ? 2f : 1f) / 32f; var t = BossScene.Tint(0.80f, 0.66f, 1f, 0.45f + 0.55f * ready); Of(Where(c * d, s * d, up - foot)).Put(qx - w, up - w, qx - w, up + w, qx + w, up + w, qx + w, up - w, p.U0 + 0.001f, (p.V0 + p.V1) * 0.5f, p.U0 + 0.002f, (p.V0 + p.V1) * 0.5f + 0.001f, t, t); }
        }
        /// <summary>The wave of a crack: a steep front of it running over the floor to the walls.</summary>
        static void Wave(float x, float y, BrainBoss.Wave w, float now)
        {
            if (_waveOf != (object)w) { _waveOf = w; for (int i = 0; i < Rays; i++) Far[i] = Reach(x, y, i * 360f / Rays); } float r = w.R, fade = Mathf.Ceil(Mathf.Clamp01((BrainBoss.PulseReach - r) / 2.5f) * 5f) / 5f; var p = _front[(int)(now * 14f) & 3]; var see = BossScene.See(fade); const float H = 15f / 32f; for (int i = 0; i < Rays; i++) { int j = (i + 1) % Rays; if (r > Far[i] || r > Far[j]) continue; float a = i * 6.2832f / Rays, e = (i + 1) * 6.2832f / Rays, c0 = Mathf.Cos(a), s0 = -Mathf.Sin(a), c1 = Mathf.Cos(e), s1 = -Mathf.Sin(e), m = Mathf.Max(0.1f, r - H), u = (i & 3) * 0.25f, v = u + Mathf.Min(0.25f, r * 0.0328f); BossScene.Band(OnFloor, p, x + c0 * m, -y + s0 * m, c0 * H, s0 * H, x + c1 * m, -y + s1 * m, c1 * H, s1 * H, u, v, see, see); }
        }
    }
}
