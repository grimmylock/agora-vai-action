// 2027-01-01: what the Specimen's bullet hell looks like with the live body. Nothing here decides anything: every orb, beam, cone and mark is read from the fight (BrainBoss's lists in the vat room, BulletKit and Hazards in the rematch) and drawn at its true place. What he fires leaves the height of his
// eyes and comes down to the plane it flies on within half a tile of a second, so it is seen to come out of him. In the vat room it is thought: violet, lit from inside; in the rematch it is hot blood and flesh.
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveSpecimen
    {
        static readonly Splashes Mind = new Splashes("psy"), Gore = new Splashes("blood"), Glass = new Splashes("water", "shard"); static readonly BossScene.Pic[][] _orb = new BossScene.Pic[2][], _glob = new BossScene.Pic[2][]; static readonly BossScene.Pic[] _beam = new BossScene.Pic[2]; static BossScene.Pic[] _void, _sac, _stone, _shard; static BossScene.Pic _puff; static bool _fxPics; static float _fxAt = -9f, _waveAt = -9f; static object _waveOf;
        const float Plane = 0.35f;
        static void ForgetFx() { Mind.Clear(); Gore.Clear(); Glass.Clear(); Green.Clear(); Was.N = Is_.N = 0; _fxAt = -9f; _waveOf = null; }
        static void FxPics() { if (_fxPics && _puff.W > 0f) return; _fxPics = true; for (int h = 0; h < 2; h++) { _orb[h] = BossScene.Row(h == 0 ? "orb" : "horb", 8); _glob[h] = BossScene.Row(h == 0 ? "psy_glob" : "hot_glob", 5); _beam[h] = BossScene.Of(h == 0 ? "beam" : "hbeam"); } _void = BossScene.Row("void", 4); _sac = BossScene.Row("sac", 4); _stone = BossScene.Row("stone", 5); _shard = BossScene.Row("shard", 5); _puff = BossScene.Of("puff"); if (_white.W <= 0f) { _white = BossScene.Of("white"); _soft = BossScene.Of("glow"); } }
        /// <summary>The attacks are drawn here and not by today's strips (CombatFxView).</summary>
        public static bool Owns => On && Time.time - _fxAt < 0.5f && Time.time >= _fxAt;

        // ---- what flew last picture and is gone in this one has burst on something ----
        sealed class Flying { public readonly int[] Id = new int[BulletKit.Cap]; public readonly float[] X = new float[BulletKit.Cap], Y = new float[BulletKit.Cap]; public int N; public void Add(int id, float x, float y) { if (N >= Id.Length) return; Id[N] = id; X[N] = x; Y[N++] = y; } }
        static Flying Was = new Flying(), Is_ = new Flying();
        static void Burst(bool hot, float now)
        {
            int j = 0, shown = 0; for (int i = 0; i < Was.N; i++) { if (j < Is_.N && Is_.Id[j] == Was.Id[i]) { j++; continue; } bool there = false; for (int k = 0; k < Is_.N && !there; k++) if (Is_.Id[k] == Was.Id[i]) { there = true; j = k + 1; } if (there || Net.Client || shown++ > 12) continue; (hot ? Gore : Mind).Splash(Was.X[i], Was.Y[i], Plane, 0.55f, now); BossScene.Lay(BossScene.Air, _soft, Was.X[i], Was.Y[i], Plane, 1.5f, 1.5f, 0f, hot ? BossScene.Tint(1f, 0.5f, 0.3f, 0.7f) : BossScene.Tint(0.8f, 0.6f, 1f, 0.7f)); }          // (a friend's orbs are new objects in every packet: no bursts there)
            (Was, Is_) = (Is_, Was); Is_.N = 0;
        }
        /// <summary>How high a shot flies `age` seconds after it left him at h0.</summary>
        static float Settle(float h0, float age) { float u = Mathf.Clamp01(age / 0.5f); return Plane + (h0 - Plane) * (1f - u) * (1f - u); }

        static void Orb(int hot, float x, float y, float high, float r, float age, int seed, float alpha = 1f) { float s = r * 2.93f * Mathf.Min(1f, 0.35f + age * 4f); BossScene.Lay(BossScene.Floor, _soft, x, y, 0f, r * 4.6f, r * 3.4f, 0f, hot == 1 ? BossScene.Tint(0.95f, 0.22f, 0.10f, 0.30f * alpha) : BossScene.Tint(0.55f, 0.25f, 1f, 0.30f * alpha)); BossScene.Lay(BossScene.Air, _orb[hot][((int)(age * 14f) + seed) & 7], x, y, high, s, s, seed * 53f % 360f, BossScene.See(alpha)); }
        static void Bolt(int hot, float x, float y, float high, float deg, float r, float age, int seed) { BossScene.Lay(BossScene.Floor, _soft, x, y, 0f, 1.5f, 1.0f, 0f, hot == 1 ? BossScene.Tint(0.95f, 0.22f, 0.10f, 0.34f) : BossScene.Tint(0.55f, 0.25f, 1f, 0.34f)); BossScene.Lay(BossScene.Air, _soft, x, y, high, r * 4.2f, r * 3.4f, 0f, hot == 1 ? BossScene.Tint(1f, 0.42f, 0.18f, 0.55f) : BossScene.Tint(0.66f, 0.38f, 1f, 0.55f)); float a = deg * Mathf.Deg2Rad, k = r / 0.3f; BossScene.Lay(BossScene.Air, _glob[hot][((int)(age * 16f) + seed) % 5], x - Mathf.Cos(a) * 0.22f * k, y - Mathf.Sin(a) * 0.22f * k, high, 1.35f * k, 0.84f * k, -deg, BossScene.See(1f)); }
        static void Chip(string look, float x, float y, float high, float age, int seed) { var c = look == "crate" || look == "desk" || look == "debris" ? BossScene.Tint(0.86f, 0.62f, 0.40f, 1f) : look == "growth" ? BossScene.Tint(0.80f, 0.34f, 0.30f, 1f) : BossScene.Tint(0.80f, 0.88f, 0.94f, 1f); BossScene.Lay(BossScene.Air, _soft, x, y, high, 0.9f, 0.9f, 0f, BossScene.Tint(0.66f, 0.38f, 1f, 0.40f)); BossScene.Lay(BossScene.Air, _stone[(seed & 127) % 5], x, y, high, 0.46f, 0.32f, age * 700f + seed * 31 % 360, c); }
        /// <summary>A beam along the floor from (x, y): it starts up in him and comes down to the plane it burns on.</summary>
        static void Ray(int hot, float x, float y, float h0, float deg, float len, float wide, float alpha, float now)
        {
            float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), px = x, py = -y + h0, pnx = 0f, pny = 0f; int n = Mathf.Max(2, Mathf.CeilToInt(len * 2f)); for (int k = 0; k <= n; k++)
            {
                float d = len * k / n, u = Mathf.Clamp01(d / 2.4f), h = Plane + (h0 - Plane) * (1f - u) * (1f - u), qx = x + c * d, qy = -(y + s * d) + h, dx = k == 0 ? c : qx - px, dy = k == 0 ? -s : qy - py, l = Mathf.Sqrt(dx * dx + dy * dy) + 1e-5f, w = wide * (1f + 0.10f * Mathf.Sin(now * 47f + d * 2.1f)), nx = -dy / l * w, ny = dx / l * w; if (k > 0) { float v = Mathf.Repeat(d * 0.25f - now * 2.3f, 0.85f); BossScene.Band(BossScene.Air, _beam[hot], px, py, pnx, pny, qx, qy, nx, ny, v, v + 0.14f, BossScene.See(alpha), BossScene.See(alpha)); if (k % 2 == 0) BossScene.Lay(BossScene.Floor, _soft, qx, y + s * d, 0f, 2.1f, 1.5f, 0f, hot == 1 ? BossScene.Tint(1f, 0.25f, 0.08f, 0.26f * alpha) : BossScene.Tint(0.55f, 0.25f, 1f, 0.26f * alpha)); } px = qx; py = qy; pnx = nx; pny = ny;
            }
            if (alpha < 0.9f) return; float ex = x + c * len, ey = y + s * len; BossScene.Lay(BossScene.Air, _soft, ex, ey, Plane, 1.5f + 0.3f * Mathf.Sin(now * 60f), 1.5f, 0f, hot == 1 ? BossScene.Tint(1f, 0.6f, 0.3f, 0.9f) : BossScene.Tint(0.85f, 0.7f, 1f, 0.9f)); if (Roll((int)(now * 60f), 2) < 0.5f) { var sp = hot == 1 ? Gore : Mind; sp.Add(Splashes.Bit.Drop, ex, ey, Plane, -c * 1.4f + (Roll((int)(now * 61f), 4) - 0.5f) * 2.4f, -s * 1.4f + (Roll((int)(now * 62f), 5) - 0.5f) * 2.4f, 1.6f, 0.10f, 0.7f, now); if (Roll((int)(now * 60f), 6) < 0.25f) sp.Dust(ex, ey, 0.5f, 2, 0.5f, now); }
        }

        // ---- the vat room ----
        static void VatFx(BrainBoss.Fight f, Body b, float now, float dt)
        {
            FxPics(); _fxAt = now; var F = BossScene.Floor; var A = BossScene.Air; var (cx, cy) = BrainBoss.Center(f); float h0 = b.High - 1f; if (b.Out(now, dt, "pulse")) { BossScene.Lay(A, _soft, cx, cy, h0, 7f, 6f, 0f, BossScene.Tint(0.8f, 0.6f, 1f, 0.6f)); Mind.Dust(cx, cy + 1.6f, 1.2f, 12, 3f, now); }
            for (int i = 0; i < BrainBoss.Orbs.Count; i++)
            {
                var o = BrainBoss.Orbs[i]; int id = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o), seed = Net.Client ? i : id & 1023; bool hangs = o.Hold > 0f; if (!hangs) Is_.Add(id, o.X, o.Y); float d = Mathf.Sqrt((o.X - cx) * (o.X - cx) + (o.Y - cy) * (o.Y - cy)), high = Settle(h0, hangs || o.R > 0f || o.Kind == "shard" || o.Rel > 0f ? 9f : Mathf.Max(o.Age, d / 6f));
                if (o.Kind == "bolt") Bolt(0, o.X, o.Y, high, Mathf.Atan2(o.Dy, o.Dx) * Mathf.Rad2Deg, 0.32f, o.Age, seed); else if (o.Kind == "shard") Chip(o.Look, o.X, o.Y, high, o.Age, seed); else if (o.Kind == "void") { BossScene.Lay(F, _soft, o.X, o.Y, 0f, 1.5f, 1.1f, 0f, BossScene.Tint(0.05f, 0f, 0.1f, 0.6f)); BossScene.Lay(A, _void[((int)(o.Age * 12f) + seed) & 3], o.X, o.Y, high, 1.05f, 1.05f, o.Age * 160f, BossScene.See(1f)); }
                else if (hangs && o.R <= 0f) { float u = Mathf.Clamp01(o.Age / 0.35f); Orb(0, o.X, o.Y, high, 0.3f * u, 1f, seed, u); for (int k = 0; k < 3; k++) { float a = k * 2.1f + seed, r = 0.7f * (1f - u); if (u < 1f) BossScene.Lay(A, _soft, o.X + Mathf.Cos(a) * r, o.Y + Mathf.Sin(a) * r, Plane, 0.3f, 0.3f, 0f, BossScene.Tint(0.8f, 0.6f, 1f, 0.8f * u)); } }          // (the closing ring: drawn together out of motes)
                else Orb(0, o.X, o.Y, high + (o.R > 0f && hangs ? 0.25f * Mathf.Clamp01(o.Hold - o.Age) : 0f), 0.3f, o.Age, seed);
            }
            Burst(false, now);
            for (int i = 0; i < BrainBoss.Beams.Count; i++) Ray(0, cx, cy, h0, BrainBoss.Beams[i].Angle, BrainBoss.Beams[i].Length, 0.52f, 1f, now);
            if (b.Winds && b.Kind == "laser" && Prey(f.Unit, cx, cy, out float px, out float py)) { float u = Mathf.Clamp01((now - b.WindAt) / b.WindLong), a = Mathf.Atan2(py - cy, px - cx) * Mathf.Rad2Deg + 90f; for (int k = 0; k < (f.Phase >= 3 ? 2 : 1); k++) Ray(0, cx, cy, h0, a + 180f * k, Reach(cx, cy, a + 180f * k), 0.05f + 0.07f * u, 0.16f + 0.34f * u, now); }          // where it will start: a thread of it
            for (int i = 0; i < BrainBoss.Cones.Count; i++) Cone(cx, cy, BrainBoss.Cones[i].Angle, BrainBoss.Cones[i].Length, 1f, now); if (BrainBoss.Cones.Count == 0 && b.Winds && b.Kind == "scan") { float u = Mathf.Clamp01((now - b.WindAt) / b.WindLong), a = Aim(f); Cone(cx, cy, a, Mathf.Min(14f, Reach(cx, cy, a)), 0.10f + 0.5f * u * u, now); if (f.Phase >= 3) Cone(cx, cy, a + 310f, Mathf.Min(14f, Reach(cx, cy, a + 310f)), 0.10f + 0.5f * u * u, now); }
            for (int i = 0; i < BrainBoss.Bursts.Count; i++)
            {
                var q = BrainBoss.Bursts[i]; int seed = (int)(q.X * 17f + q.Y * 31f) & 255; if (q.FiredAt < 0f) { float u = 1f - (q.At - now) / BrainBoss.BurstDelay; Mind.Mark(F, q.X, q.Y, BrainBoss.BurstR, u, q.At - now, seed, now); BossScene.Lay(A, _soft, q.X, q.Y, 0.1f, 2.4f * u, 1.6f * u, 0f, BossScene.Tint(0.6f, 0.3f, 1f, 0.35f * u)); }
                else { float u = (now - q.FiredAt) / 0.3f; if (now - q.FiredAt < dt + 0.001f) { Mind.Splash(q.X, q.Y, 0f, 2.6f, now); Mind.Dust(q.X, q.Y, 1.0f, 8, 1.8f, now); BossScene.Sound("hz_splash", q.X, q.Y, 0.8f, 0.7f, 0.18f); } BossScene.Lay(A, _soft, q.X, q.Y, 0.4f, 4.4f, 3.6f, 0f, BossScene.Tint(0.85f, 0.7f, 1f, 0.9f * Mathf.Clamp01(1f - u))); }
            }
            if (BrainBoss.Pulse != null) { if (_waveOf != (object)BrainBoss.Pulse) { _waveOf = BrainBoss.Pulse; _waveAt = now; } Mind.Crest(F, cx, cy, BrainBoss.Pulse.R, _waveAt, now); }
            if (now < f.PullUntil) Drag(cx, cy, h0, now); for (int i = 0; i < BrainBoss.Throws.Count; i++) { var t = BrainBoss.Throws[i]; float age = now - t.Born; if (age < dt + 0.001f) { Mind.Dust(t.X, t.Y + 0.4f, 0.8f, 7, 1.1f, now); Mind.Chips(t.X, t.Y + 0.3f, 6, 1.4f, now); BossScene.Sound("hz_slam_rock", t.X, t.Y, 0.6f, 1.2f, 0.1f); } BossScene.Lay(F, _soft, t.X, t.Y + 0.35f, 0f, 1.5f, 0.9f, 0f, BossScene.Tint(0f, 0f, 0f, 0.5f)); float w = t.Flying ? 1.9f : 1.7f + 0.3f * Mathf.Sin(now * 21f); BossScene.Lay(F, _soft, t.X, t.Y, 0.75f, w, w, 0f, BossScene.Tint(0.6f, 0.3f, 1f, 0.5f)); }
        }
        static float Reach(float x, float y, float deg) { float c = Mathf.Cos(deg * Mathf.Deg2Rad), s = Mathf.Sin(deg * Mathf.Deg2Rad), l = 0.5f; for (; l < 20f; l += 0.25f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x + c * l), Mathf.FloorToInt(y + s * l)); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; } return l; }
        /// <summary>The giant eye's look: pale light on the floor that fades out to its edges, where motes crawl; more drift in it.</summary>
        static void Cone(float x, float y, float deg, float len, float al, float now)
        {
            var F = BossScene.Floor; const int N = 18; float l0 = Mathf.Min(len + 1.5f, BrainBoss.ScanReach); for (int i = 0; i < N; i++) { float a0 = (deg + BrainBoss.ScanHalf * (i * 2f / N - 1f)) * Mathf.Deg2Rad, a1 = (deg + BrainBoss.ScanHalf * ((i + 1) * 2f / N - 1f)) * Mathf.Deg2Rad, mid = Mathf.Sin((i + 0.5f) / N * Mathf.PI), g = al * (0.16f + 0.84f * mid) * (0.9f + 0.1f * Mathf.Sin(now * 5f + i * 0.7f)); F.Put(x + Mathf.Cos(a0) * 0.6f, -(y + Mathf.Sin(a0) * 0.6f), x + Mathf.Cos(a1) * 0.6f, -(y + Mathf.Sin(a1) * 0.6f), x + Mathf.Cos(a1) * l0, -(y + Mathf.Sin(a1) * l0), x + Mathf.Cos(a0) * l0, -(y + Mathf.Sin(a0) * l0), _white.U0, _white.V0, _white.U1, _white.V1, BossScene.Tint(0.74f, 0.60f, 1f, 0.23f * g), BossScene.Tint(0.74f, 0.60f, 1f, 0.08f * g)); }
            for (int s = -1; s <= 1; s += 2) { float a = (deg + s * BrainBoss.ScanHalf) * Mathf.Deg2Rad, c = Mathf.Cos(a), n = Mathf.Sin(a), l = Mathf.Min(len + 1.5f, BrainBoss.ScanReach); int m = (int)(l / 0.22f); for (int k = 3; k < m; k++) { float d = (k + Roll(k, s + 5)) * 0.22f, o = 0.16f * (Roll(k, s + 9) - 0.5f); Mind.Bead(F, x + c * d - n * o, y + n * d + c * o, k, 11 + s, 0.5f, 0.5f * al, now); } }
            for (int k = 0; k < 14; k++) { float u = Mathf.Repeat(now * (0.2f + 0.15f * Roll(k, 1)) + Roll(k, 2), 1f), a = (deg + BrainBoss.ScanHalf * (Roll(k, 3) * 1.8f - 0.9f)) * Mathf.Deg2Rad, r = len * (0.2f + 0.8f * Roll(k, 4)); BossScene.Lay(BossScene.Air, _soft, x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, 0.2f + 0.8f * u, 0.16f, 0.16f, 0f, BossScene.Tint(0.85f, 0.75f, 1f, 0.6f * al * Mathf.Sin(u * Mathf.PI))); }
        }
        /// <summary>The pull: dust and motes run in along bent ways, the floor darkens toward him.</summary>
        static void Drag(float x, float y, float h0, float now)
        {
            BossScene.Lay(BossScene.Floor, _soft, x, y + 1f, 0f, 13f, 9f, 0f, BossScene.Tint(0.06f, 0f, 0.12f, 0.45f)); for (int k = 0; k < 70; k++) { float p = now * (0.45f + 0.35f * Roll(k, 1)) + Roll(k, 2); int turn = (int)p; p -= turn; float r = 11f * (1f - p * p) + 0.3f, a = Roll(k + turn * 70, 3) * 6.2832f + p * 1.3f, al = Mathf.Sin(Mathf.Min(1f, p * 1.3f) * Mathf.PI), c = Mathf.Cos(a), s = Mathf.Sin(a), h = Mathf.Lerp(0.15f, h0, p * p * p); var q = k % 3 == 0 ? _puff : _soft; float z = k % 3 == 0 ? 0.55f : 0.20f; BossScene.Lay(BossScene.Air, q, x + c * r, y + s * r, h, z * (1f + 1.5f * p), z * 0.8f, Mathf.Atan2(s, -c) * Mathf.Rad2Deg, k % 3 == 0 ? BossScene.Tint(0.45f, 0.42f, 0.48f, 0.22f * al) : BossScene.Tint(0.70f, 0.45f, 1f, 0.75f * al)); }
        }
        static bool Out(this Body b, float now, float dt, string kind) => b.Kind == kind && !b.Winds && now - b.LooseAt < dt + 0.001f && dt > 0f;

        /// <summary>What he throws on the room (the rig has six lights for a boss): his own glow, the tear in the air or the eye on its cord, his beams, the nearest shots.</summary>
        static void Lights(float now)
        {
            var b = _b; if (b == null || b.Dead) return; bool g = b.Grown; float u = b.Winds ? Mathf.Clamp01((now - b.WindAt) / b.WindLong) : Mathf.Clamp01(1f - (now - b.LooseAt) / 0.3f); void Glow(float x, float y, float r, float i) { if (g) FxLights.SceneGlow(x, y, r, i, 1f, 0.38f, 0.20f); else FxLights.SceneGlow(x, y, r, i, 0.62f, 0.36f, 1f); }
            Glow(b.X, -b.Y + b.High * 0.5f, 4f + 2f * u, 0.25f + 0.9f * u); if (!g && _v != null && _v.Rift > 0.05f) Glow(b.X + _v.Side * RiftAside, -b.Y + RiftBack + RiftHigh, 5f, 1.1f * Mathf.Min(1f, _v.Rift)); if (g && _e != null && _e.Glow > 0f) Glow(_e.X, -_e.Y + _e.High, 3.5f, 1.1f * _e.Glow);
            for (int i = 0; !g && i < BrainBoss.Beams.Count; i++) { var m = BrainBoss.Beams[i]; float a = m.Angle * Mathf.Deg2Rad; for (int k = 1; k <= 2; k++) Glow(b.X + Mathf.Cos(a) * m.Length * k / 2.2f, -(b.Y - 1f + Mathf.Sin(a) * m.Length * k / 2.2f), 4f, 1.1f); }
            for (int i = 0; g && i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind == "beam" && now >= h.TautAt && now < h.SlackAt) for (int k = 1; k <= 2; k++) Glow(Mathf.Lerp(h.Ax, h.Bx, k / 2.2f), -Mathf.Lerp(h.Ay, h.By, k / 2.2f), 4f, 1.1f); }
            var p = Player.Current; if (p == null) return; var (px, py) = Ballistics.Pos(p); float best = 36f, x = 0f, y = 0f; for (int i = 0; i < Was.N; i++) { float d = (Was.X[i] - px) * (Was.X[i] - px) + (Was.Y[i] - py) * (Was.Y[i] - py); if (d < best) { best = d; x = Was.X[i]; y = Was.Y[i]; } } if (best < 36f) Glow(x, -y, 2.5f, 0.7f);
        }

        // ---- the rematch ----
        static bool Beaming(float now, float x, float y) { for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind == "beam" && now >= h.TautAt && now < h.SlackAt && Mathf.Abs(h.Ax - x) + Mathf.Abs(h.Ay - y + 1f) < 1.2f) return true; } return false; }
        static void Drops(float x, float y, float now) { Gore.Splash(x, y + 0.4f, 0f, 2.6f, now); Gore.Dust(x, y + 0.3f, 1.3f, 10, 1.8f, now); BossScene.Sound("hz_slam_heavy", x, y, 1f, 0.9f, 0.35f); BossScene.Sound("hz_splash", x, y, 0.8f, 0.7f); }
        static void GrownFx(BossFrame f, Body b, float now, float dt)
        {
            FxPics(); _fxAt = now; var F = BossScene.Floor; var A = BossScene.Air; float h0 = b.High - 1f; { Over.N = 0; Lit(b, now); Draw(Over, BossScene.Sheet, b.Y + 0.35f, 1, false); }
            if (b.Out(now, dt, "pulse")) { BossScene.Lay(A, _soft, b.X, b.Y, b.High, 8f, 7f, 0f, BossScene.Tint(1f, 0.5f, 0.3f, 0.6f)); Gore.Dust(b.X, b.Y + 0.4f, 1.3f, 12, 3f, now); BossScene.Sound("hz_slam_heavy", b.X, b.Y, 0.9f, 0.7f, 0.35f); } if (_e != null && !_e.Dead && _e.Glow > 0f) { var (ex, ey) = (_e.X, _e.Y); BossScene.Lay(A, _soft, ex, ey + 0.05f, _e.High, 1.0f + 1.5f * _e.Glow, 0.9f + 1.3f * _e.Glow, 0f, BossScene.Tint(1f, 0.35f, 0.16f, 0.55f * _e.Glow)); for (int k = 0; k < 6; k++) { float a = k * 1.05f + now * 3f, r = 1.3f * (1f - Mathf.Repeat(_e.Glow * 2f + k * 0.17f, 1f)); BossScene.Lay(A, _soft, ex + Mathf.Cos(a) * r, ey + Mathf.Sin(a) * r * 0.8f, _e.High, 0.22f, 0.22f, 0f, BossScene.Tint(1f, 0.6f, 0.35f, 0.8f * _e.Glow)); } }
            for (int i = 0; i < BulletKit.Count; i++)
            {
                ref var q = ref BulletKit.Pool[i]; float t = now - q.Born; if (q.Look != SpecimenGrown.Flesh || q.Dead || !BulletKit.Pos(q, t, out float x, out float y)) continue; int seed = (q.Id >> 4) & 1023; if (q.Kind == BulletKit.Drop)
                {
                    float left = q.Hold - t; if (left > 0f) { Gore.Mark(F, x, y, q.Radius, t / q.Hold, left, seed, now); if (left < 0.55f) { float u = left / 0.55f; BossScene.Lay(A, _soft, x, y, 8f * u * u + 2f * u + 0.3f, 1.6f, 1.6f, 0f, BossScene.Tint(1f, 0.35f, 0.15f, 0.5f)); BossScene.Lay(A, _sac[2], x, y, 8f * u * u + 2f * u + 0.3f, 1.15f, 1.3f, u * 200f, BossScene.See(1f)); } } else if (-left < dt + 0.001f) { Gore.Splash(x, y, 0f, 2.1f, now); BossScene.Sound("hz_splash", x, y, 0.7f, 0.9f, 0.12f); } continue;
                }
                if (t < 0f) continue; bool held = t <= q.Hold && q.Hold > 0f; if (!held) Is_.Add(q.Id, x, y); bool own = Mathf.Abs(q.Ox - b.X) + Mathf.Abs(q.Oy - b.Y + 1f) < 0.7f, far = q.OrbitR > 0f && !own || (q.Id & 15) != 0; float high = far ? Plane : own ? Settle(h0, t) : Plane;
                if (q.Kind == BulletKit.Spore) { float k = Mathf.Clamp01(t / Mathf.Max(0.01f, q.Life)), beat = 1f + 0.10f * Mathf.Sin(now * (7f + 16f * k)), s = (0.85f + 0.55f * k) * beat * q.Radius / 0.4f, left = q.Life - t; BossScene.Lay(F, _soft, x, y + 0.1f, 0f, s * 1.5f, s, 0f, BossScene.Tint(0f, 0f, 0f, 0.45f)); BossScene.Lay(A, _soft, x, y, 0.3f, s * 2f, s * 2f, 0f, BossScene.Tint(1f, 0.35f, 0.15f, 0.22f + 0.5f * (left < 0.45f ? 1f : k * k))); BossScene.Lay(A, _sac[left < 0.35f ? 3 : Mathf.Min(2, (int)(k * 3.4f))], x, y, Mathf.Max(0.3f, high), s, s, 10f * Mathf.Sin(now * 5f + seed), BossScene.See(1f)); }
                else if (q.Kind == BulletKit.Shard) Orb(1, x, y, high, 0.2f, t + 1f, seed); else if (q.Kind == BulletKit.Bolt && !held) { BulletKit.Pos(q, t + 0.03f, out float x2, out float y2); Bolt(1, x, y, high, Mathf.Atan2(y2 - y, x2 - x) * Mathf.Rad2Deg, Mathf.Max(0.3f, q.Radius), t, seed); } else Orb(1, x, y, high, q.Radius, far && held ? t * 0.8f : t, seed, held && far ? Mathf.Clamp01(t * 3f) : 1f);
            }
            Burst(true, now);
            for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind != "beam" || now >= h.SlackAt) continue; float dx = h.Bx - h.Ax, dy = h.By - h.Ay, len = Mathf.Sqrt(dx * dx + dy * dy), deg = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, u = Mathf.Clamp01((now - h.Born) / Mathf.Max(0.05f, h.TautAt - h.Born)); bool his = Mathf.Abs(h.Ax - b.X) + Mathf.Abs(h.Ay - b.Y + 1f) < 1.2f; if (now < h.TautAt) Ray(1, h.Ax, h.Ay, his ? h0 : Plane, deg, len, 0.05f + 0.07f * u, 0.16f + 0.34f * u, now); else Ray(1, h.Ax, h.Ay, his ? h0 : Plane, deg, len, 0.52f, 1f, now); }
            for (int i = 0; i < BulletKit.Waves.Count; i++) { var w = BulletKit.Waves[i]; float r = (now - w.Start) * BulletKit.PulseSpeed; if (r > 0f && r < BulletKit.PulseReach) Gore.Crest(F, w.X, w.Y, r, w.Start, now); }
        }
    }
}
