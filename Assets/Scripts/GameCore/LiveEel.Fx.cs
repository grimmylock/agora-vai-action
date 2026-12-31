// 2026-12-31: what the live eel does to the water, the deck and the air: splashes where he comes up, foam and rings where he goes through the surface, water running off him, a wet deck, concrete that breaks under his head and his tail (LiveElder.Ground), a scraped way where he
// ran, lightning over his skin while the shield is up and round the pole that grounds it, his young thrashing on the deck. Read from EelDeck and the pose; nothing decides anything, nothing is sent.
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveEel
    {
        static readonly Splashes Wet_ = new Splashes("water"); struct Damp { public float X, Y, Size, Born; } static readonly Damp[] Damps = new Damp[60]; static int _damp; static BossScene.Pic[] _pool, _drop, _bolt, _foam; static BossScene.Pic _glow, _white, _juv; static float _highWas, _tipWas, _foamAt, _ripAt = -99f, _bolts; static readonly List<int> _young = new List<int>(16);
        static void ForgetFx() { Wet_.Clear(); for (int i = 0; i < Damps.Length; i++) Damps[i].Size = 0f; _highWas = _tipWas = -9f; _foamAt = 0f; _ripAt = -99f; _young.Clear(); }
        static void Pictures() { if (_pool != null && _pool[0].W > 0f) return; _pool = BossScene.Row("water_pool", 3); _drop = BossScene.Row("water_drop", 3); _bolt = BossScene.Row("bolt", 5); _foam = BossScene.Row("foam", 3); _glow = BossScene.Of("glow"); _white = BossScene.Of("white"); _juv = BossScene.Of("juv"); }
        static float Roll(int seed, int k) => LiveElder.Roll(seed, k);
        static float Mx(P p) => EelArena.Origin.x + p.x; static float My(P p) => EelArena.Origin.y - p.y * Sin; static float Wx(float x) => EelArena.Origin.x + x; static float Wy(float y) => EelArena.Origin.y + y;
        static void Damp_(float wx, float wy, float size, float now) { _damp = (_damp + 1) % Damps.Length; Damps[_damp] = new Damp { X = wx, Y = wy, Size = size, Born = now }; }
        /// <summary>Where the neck goes through the surface: the middle of him there, not the root of the neck, which lies deeper and farther on.</summary>
        static P Entry() { for (int i = 1; i <= _neckN && i < K; i++) if (Sp[i].z <= 0f) return Sp[i]; return _r; }
        static void Boil(P at, float size, float now) { float x = Mx(at), y = My(at); Wet_.Splash(x, y, 0f, size, now, 1.5f); for (int i = 0; i < 5; i++) { float a = i * 1.2566f + now; Wet_.Add(Splashes.Bit.Foam, x + Mathf.Cos(a) * size * 0.45f, y + Mathf.Sin(a) * size * 0.3f, 0f, Mathf.Cos(a) * 0.7f, Mathf.Sin(a) * 0.5f, 0f, size * 0.8f, 1.6f, now); } for (int i = 0; i < 2; i++) Wet_.Add(Splashes.Bit.Ring, x, y, 0f, 0f, 0f, 0f, size * (1.0f + 0.5f * i), 1.1f + 0.4f * i, now); }

        static void Effects(EelDeck dk, EelDeck.Tell c, float ck, float now, float dt, bool dead, bool pinned)
        {
            if (dt <= 0f || !dk.Started) return; float high = _h.z; if (high > 1.9f && _highWas <= 1.9f && high - _highWas > 0.2f * dt) { Boil(Entry(), 2.6f, now); BossScene.Sound("eel_splash_big", Mx(_r), My(_r), 0.9f, 1f, 0.12f); if (c != null && c.Kind != "head") BossScene.Sound("eel_roar", Mx(_r), My(_r), 0.8f, 0.95f); } _highWas = high;
            float tip = _tailUp > 0f ? _tip.z : -9f; if (tip > 0.8f && _tipWas <= 0.8f && c != null && c.Kind == "tail") { Boil(_tailRoot, 2.4f, now); BossScene.Sound("eel_splash_big", Mx(_tailRoot), My(_tailRoot), 0.9f, 1.1f, 0.10f); } _tipWas = tip;
            // ---- a blow has landed ----
            if (dk.LastSlamAt > _slamWas + 0.01f)
            {
                _slamWas = dk.LastSlamAt; float x = Wx(dk.LastSlamX), y = Wy(dk.LastSlamY); if (dk.LastSlamKind == 1) { bool pole = dk.Pinned; if (!pole) LiveElder.Crack(LiveElder.Dig.Crater, x, y + 0.2f, 0.55f, now); Wet_.Dust(x, y, 1.5f, 12, 2.6f, now); Wet_.Chips(x, y, pole ? 6 : 16, 3f, now); Wet_.Splash(x, y, 0f, 2.6f, now, 1.3f); for (int i = 0; i < 5; i++) Damp_(x + (Roll(i, (int)(now * 9f)) - 0.5f) * 3.2f, y + (Roll(i + 9, (int)(now * 9f)) - 0.5f) * 2.4f, 1.0f + 1.3f * Roll(i + 3, 7), now); BossScene.Sound("eel_slam", x, y, 1f, 1f, 0.45f); }
                else { var a = _tailRoot; for (int i = 0; i < 6; i++) { var p = a + (_tip - a) * ((i + 1.2f) / 7f); float px = Mx(p), py = My(p); if (Water(p.x, -p.y * Sin)) continue; Wet_.Dust(px, py, 0.9f, 3, 1.8f, now); Wet_.Chips(px, py, 4, 2.4f, now); Wet_.Splash(px, py, 0f, 1.3f, now); Damp_(px, py, 1.9f, now); } BossScene.Sound("eel_slam", Mx(_tip), My(_tip), 1f, 1.15f, 0.40f); }
            }
            // ---- the run scrapes the deck open ----
            if (dk.IsRunning) { float x = dk.RunXNow; if (x > -1.5f && x < EelFightSpec.CoreW + 1.5f) { if (Mathf.Abs(x - _ripAt) > 2.6f) { float x1 = x + _runWay * 2.4f, y0 = EelFightSpec.SerpY(x, _runC, _runP), y1 = EelFightSpec.SerpY(x1, _runC, _runP); LiveElder.Rip(Wx(x), Wy(y0) + 0.3f, Wx(x1), Wy(y1) + 0.3f, 1.1f, 0.22f, now); _ripAt = x; Damp_(Wx(x), Wy(y0), 2.4f, now); } if (Mathf.Repeat(now, 0.05f) < dt) { float wx = Mx(_h), wy = My(_h); Wet_.Chips(wx, wy, 2, 2.6f, now); Wet_.Dust(wx, wy, 0.8f, 2, 1.6f, now); if (Mathf.Repeat(now, 0.15f) < dt) Wet_.Splash(wx, wy, 0.4f, 0.55f, now); } } } else _ripAt = -99f;
            // ---- where he goes through the surface: foam, rings; what runs off him ----
            _foamAt -= dt; if (_foamAt <= 0f)
            {
                _foamAt = 0.09f; int n = (int)(now * 11f); for (int t = 0; t < 3; t++) { int i = (int)(Roll(n, t) * (K - 2)); var p = Sp[i]; float r = Thick(i * Piece); if (p.z < -r || p.z > r * 0.8f || !Water(p.x, -p.y * Sin)) continue; Wet_.Add(Splashes.Bit.Foam, Mx(p), My(p) + 0.1f, 0f, 0f, 0f, 0f, 0.7f + 0.5f * Roll(n, t + 5), 1.2f, now); if (t == 0) Wet_.Add(Splashes.Bit.Ring, Mx(p), My(p), 0f, 0f, 0f, 0f, 0.9f, 1.3f, now); }
                if (_h.z > 1.2f || dk.Exposed(ck)) { var on = Entry(); Wet_.Add(Splashes.Bit.Foam, Mx(on) + (Roll(n, 7) - 0.5f) * 1.6f, My(on) + (Roll(n, 8) - 0.5f) * 0.9f, 0f, 0f, 0f, 0f, 1.2f, 0.8f, now); Wet_.Add(Splashes.Bit.Ring, Mx(on), My(on), 0f, 0f, 0f, 0f, 1.5f, 1.0f, now); } if (_tailUp > 0.5f) Wet_.Add(Splashes.Bit.Foam, Mx(_tailRoot) + (Roll(n, 17) - 0.5f) * 1.4f, My(_tailRoot) + (Roll(n, 18) - 0.5f), 0f, 0f, 0f, 0f, 1.1f, 0.8f, now);
                for (int t = 0; t < 4; t++) { int i = (int)(Roll(n, t + 30) * K); if (i >= K) i = K - 1; var p = Sp[i]; if (p.z < 1.3f) continue; Wet_.Add(Splashes.Bit.Drop, Mx(p), My(p), (p.z - Thick(i * Piece)) * Cos, 0f, 0f, -0.4f, 0.09f + 0.05f * Roll(n, t + 40), 1.4f, now); if (Roll(n, t + 50) < 0.12f && !Water(p.x, -p.y * Sin)) Damp_(Mx(p), My(p), 0.6f, now); }
            }
            if (dead) { float t = ck - dk.DeadAt; if (t > 2.05f && t - dt <= 2.05f) { float x = Mx(_h), y = My(_h); LiveElder.Crack(LiveElder.Dig.Crater, x, y + 0.2f, 0.95f, now); Wet_.Dust(x, y, 1.8f, 14, 3f, now); Wet_.Chips(x, y, 18, 3f, now); Wet_.Splash(x, y, 0f, 2.8f, now); BossScene.Sound("eel_slam", x, y, 1f, 0.8f, 0.6f); } }
            for (int i = 0; i < dk.Hazards.Count; i++) { var h = dk.Hazards[i]; int id = h.x * 100 + h.y + (h.cable ? 10000 : 0); if (_young.Contains(id)) continue; _young.Add(id); if (_young.Count > 14) _young.RemoveAt(0); if (!h.cable) { Wet_.Splash(Wx(h.x + 0.5f), Wy(h.y + 0.5f), 0f, 1.0f, now); Damp_(Wx(h.x + 0.5f), Wy(h.y + 0.5f), 1.1f, now); } else { LiveElder.Crack(LiveElder.Dig.Crater, Wx(h.x + 0.5f), Wy(h.y + 0.6f), 0.7f, now); Wet_.Chips(Wx(h.x + 0.5f), Wy(h.y + 0.5f), 14, 3f, now); Wet_.Dust(Wx(h.x + 0.5f), Wy(h.y + 0.5f), 1.2f, 8, 2f, now); } }
        }

        static void After(EelDeck dk, float now)
        {
            LiveElder.GroundNow(now); if (!BossScene.Begin(now)) return; Pictures(); var F = BossScene.Floor; var A = BossScene.Air; float ck = dk.Now; var c = dk.Cur; int beat = (int)(now * 22f);
            for (int i = 0; i < Damps.Length; i++) { var q = Damps[i]; float a = now - q.Born; if (q.Size <= 0f || a > 12f || a < 0f) continue; BossScene.Lay(F, _pool[i % 3], q.X, q.Y, 0f, q.Size * (0.6f + 0.4f * Mathf.Clamp01(a * 4f)), q.Size * 0.8f * (0.6f + 0.4f * Mathf.Clamp01(a * 4f)), i * 40f, BossScene.Tint(0.16f, 0.20f, 0.20f, 0.34f * Mathf.Clamp01((12f - a) / 4f))); }
            // the shadow of what stands over the deck
            for (int i = 0; i < K; i += 3) { var p = Sp[i]; if (p.z < 0.4f || Water(p.x, -p.y * Sin)) continue; float r = Thick(i * Piece) * 2.6f + 0.12f * p.z; BossScene.Lay(F, _glow, Mx(p), My(p) + 0.15f, 0f, r, r * 0.7f, 0f, BossScene.Tint(0f, 0f, 0f, Mathf.Clamp(0.42f - 0.035f * p.z, 0.12f, 0.42f))); }
            if (c != null && !dk.Dead && ck < c.Hit) { float u = Mathf.Clamp01((ck - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)); if (c.Kind == "head" || c.Kind == "bite" && c.Side == 0 && c.Done == 1) BossScene.Lay(F, _glow, Wx(c.X), Wy(c.Y), 0f, 5.2f - 1.6f * u, 4.4f - 1.4f * u, 0f, BossScene.Tint(0f, 0f, 0f, 0.10f + 0.42f * u)); if (c.Kind.StartsWith("serp") && !dk.IsRunning) Band_(F, c.Centre, c.SerpPhase, u, c.Hit - ck, now, -9f, 99f); } if (dk.IsRunning) { bool west = _runWay > 0; Band_(F, _runC, _runP, 1f, 0f, now, west ? dk.RunXNow : -9f, west ? 99f : dk.RunXNow); }
            // ---- his young ----
            for (int i = 0; i < dk.Air.Count; i++) { var f = dk.Air[i]; float u = Mathf.Clamp01((ck - f.T0) / EelDeck.FlightSeconds), x = Mathf.Lerp(f.X0, f.X1, u), y = Mathf.Lerp(f.Y0, f.Y1, u); float g = 1f - u; BossScene.Lay(F, _glow, Wx(f.X1), Wy(f.Y1), 0f, 1.0f + 0.8f * g, 0.8f + 0.6f * g, 0f, BossScene.Tint(0f, 0f, 0f, 0.15f + 0.35f * u)); for (int k = 0; k < 26; k++) { float a = k / 26f * 6.2832f; Bead(F, Wx(f.X1) + Mathf.Cos(a) * 0.55f, Wy(f.Y1) + Mathf.Sin(a) * 0.55f, k, f.Tx * 7 + f.Ty, u, Mathf.Clamp01((u - 0.4f) * 2f), now); } Young(A, Wx(x), Wy(y), 2.6f * Mathf.Sin(u * Mathf.PI), (f.X1 > f.X0 ? 0f : 180f) + 40f * (0.5f - u), 1.9f, i * 7, now, 1f); }
            for (int i = 0; i < dk.Hazards.Count; i++)
            {
                var h = dk.Hazards[i]; float left = h.until - ck; if (left <= 0f) continue; float x = Wx(h.x + 0.5f), y = Wy(h.y + 0.5f); int seed = h.x * 31 + h.y * 7; if (!h.cable) { float al = Mathf.Clamp01(left / 1.2f), hop = Mathf.Abs(Mathf.Sin(now * 9f + seed)) * 0.28f * al; BossScene.Lay(F, _glow, x, y, 0f, 1.9f, 1.5f, 0f, BossScene.Tint(0.35f, 0.65f, 1f, 0.22f * al)); Young(A, x, y, hop + 0.1f, 40f * Mathf.Sin(now * 5f + seed) + seed * 50f, 1.8f, seed, now, al); }
                for (int b = 0; b < (h.cable ? 3 : 2); b++) if (Roll(seed + b, beat) < (h.cable ? 0.7f : 0.45f)) { float a = Roll(seed + b, beat + 3) * 360f; BossScene.Lay(A, _bolt[(beat + b + seed) % 5], x + (Roll(seed, beat + b) - 0.5f) * 0.6f, y, 0.15f + 0.4f * Roll(seed + b, beat + 9), 1.1f, 0.34f, a, BossScene.See(0.95f)); }
            }
            // ---- lightning: over his skin while the shield is up; round the pole that grounds him ----
            if (dk.Shielded || dk.Pinned || dk.Dead && ck - dk.DeadAt < 1.6f) { int n = dk.Pinned ? 16 : 11; for (int b = 0; b < n; b++) { int i = (int)(Roll(beat, b) * (K - 8)); var p = Sp[i]; var q = Sp[i + 5]; if (p.z < -0.5f || q.z < -0.5f) continue; float w = (Roll(beat, b + 40) - 0.5f) * 1.7f * Thick(i * Piece), ax = Mx(p), ay = -My(p) + p.z * Cos + w, bx = Mx(q), by = -My(q) + q.z * Cos + w; Zap(A, ax, ay, bx, by, 0.36f, beat + b); } }
            if (dk.Shielded) for (int i = 0; i < dk.Poles.Count; i++) { var q = dk.Poles[i]; float x = Wx(q.x + 0.5f), y = Wy(q.y + 0.5f), al = 0.5f + 0.5f * Mathf.Sin(now * 7f); BossScene.Lay(F, _glow, x, y, 0.1f, 3.4f, 2.6f, 0f, BossScene.Tint(0.45f, 0.75f, 1f, 0.20f + 0.20f * al)); if (Roll(q.x * 9 + q.y, beat) < 0.35f) BossScene.Lay(A, _bolt[beat % 5], x, y, 1.0f + Roll(beat, i) * 1.4f, 0.9f, 0.3f, 90f + 30f * Roll(beat, i + 5), BossScene.See(0.9f)); }          // the poles that can ground it
            if (dk.Pinned && dk.PinnedPole >= 0) { var q = EelFightSpec.Poles[dk.PinnedPole]; float x = Wx(q.x + 0.5f), y = -Wy(q.y + 0.5f); for (int b = 0; b < 4; b++) Zap(A, x + (Roll(beat, b + 60) - 0.5f) * 0.3f, y + 2.9f - b * 0.6f, Mx(_h) + (Roll(beat, b + 70) - 0.5f) * 1.6f, -My(_h) + _h.z * Cos + (Roll(beat, b + 80) - 0.3f) * 1.6f, 0.55f, beat + b * 3); BossScene.Lay(F, _glow, x, -y, 0f, 6f, 4.5f, 0f, BossScene.Tint(0.45f, 0.75f, 1f, 0.35f)); }
            Wet_.Draw(now);
        }
        static void Zap(Quads A, float ax, float ay, float bx, float by, float wide, int seed) { float dx = bx - ax, dy = by - ay, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.05f || l > 9f) return; float nx = -dy / l * wide * 0.5f, ny = dx / l * wide * 0.5f; BossScene.Band(A, _bolt[(seed % 5 + 5) % 5], ax, ay, nx, ny, bx, by, nx, ny, 0f, 1f, BossScene.See(0.95f), BossScene.See(0.95f)); }
        /// <summary>A bead of a mark: spray and grit hopping on the deck, faint first, clear in the last half second.</summary>
        static void Bead(Quads F, float x, float y, int k, int seed, float u, float clear, float now)
        {
            if (Roll(seed, k + 100) > 0.40f + 0.30f * u + 0.40f * clear) return; float hop = Mathf.Abs(Mathf.Sin(now * (12f + 5f * Roll(seed, k + 200)) + k * 1.7f)) * (0.02f + 0.08f * u * u + 0.09f * clear), big = Roll(seed, k + 400), s = (0.05f + 0.07f * big * big) * (0.9f + 0.7f * clear), al = 0.35f + 0.20f * u + 0.45f * clear; if (Roll(seed, k + 500) < 0.5f) BossScene.Lay(F, _drop[k % 3], x, y, hop, s * 1.5f, s * 1.5f, 0f, BossScene.Tint(1f, 1f, 1f, al)); else BossScene.Lay(F, _white, x, y, hop, s * 0.6f, s * 0.5f, k * 31f, BossScene.Tint(0.80f, 0.86f, 0.84f, al));
        }
        /// <summary>The way he will run: both edges of it, the grit between them already trembling along.</summary>
        static void Band_(Quads F, float centre, float phase, float u, float left, float now, float from, float to)
        {
            float clear = Mathf.Clamp01((0.6f - left) / 0.45f); clear = clear * clear * (3f - 2f * clear); int seed = (int)(centre * 10f + phase * 7f); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 270; k++) { float x = -2f + k * 0.093f + 0.12f * Roll(seed + s, k); if (x < from || x > to || x > EelFightSpec.CoreW + 2f) continue; float y = EelFightSpec.SerpY(x, centre, phase), dy = EelFightSpec.SerpY(x + 0.1f, centre, phase) - y, l = Mathf.Sqrt(0.01f + dy * dy), o = EelFightSpec.BandHalf * s + 0.10f * (Roll(seed + s, k + 700) - 0.5f); Bead(F, Wx(x - dy / l * o), Wy(y + 0.1f / l * o) + LiveMutants.Ground, k, seed + s, u, clear, now); }
            for (int k = 0; k < 70; k++) { float x = -2f + Mathf.Repeat(Roll(seed, k + 900) * 25f + _runWay * now * 5f, 25f); if (x < from || x > to) continue; float y = EelFightSpec.SerpY(x, centre, phase) + (Roll(seed, k + 950) - 0.5f) * EelFightSpec.BandHalf * 1.7f; Bead(F, Wx(x), Wy(y) + LiveMutants.Ground, k + 3000, seed, u, clear * 0.6f, now); }
        }
        /// <summary>A young one: its picture bent along a line that lashes.</summary>
        static void Young(Quads A, float x, float y, float high, float turn, float len, int seed, float now, float al)
        {
            float a = turn * Mathf.Deg2Rad, px = 0f, py = 0f, ca = 0f, sa = 0f; const int n = 9; float X(int i, out float yy) { float s = (i / (float)n - 0.5f) * len, w = 0.16f * len * Mathf.Sin(i * 0.85f - now * 17f + seed) * (0.4f + i / (float)n); yy = -y + high + s * Mathf.Sin(a) + w * Mathf.Cos(a); return x + s * Mathf.Cos(a) - w * Mathf.Sin(a); }
            for (int i = 0; i <= n; i++) { float cx = X(i, out float cy), nx = X(Mathf.Min(n, i + 1), out float ny), bx = X(Mathf.Max(0, i - 1), out float by), dx = nx - bx, dy = ny - by, l = Mathf.Sqrt(dx * dx + dy * dy) + 1e-4f, hx = -dy / l * 0.15f * len * 0.75f, hy = dx / l * 0.15f * len * 0.75f; if (i > 0) BossScene.Band(A, _juv, px, py, ca, sa, cx, cy, hx, hy, (i - 1) / (float)n, i / (float)n, BossScene.Tint(0.62f, 0.66f, 0.62f, al), BossScene.Tint(0.62f, 0.66f, 0.62f, al)); px = cx; py = cy; ca = hx; sa = hy; }
        }

        // ---- in the scene ----
        static EelView _view; internal static void Need() { if (_view == null) { var go = new GameObject("LiveEel"); _view = go.AddComponent<EelView>(); } BossScene.Need(); LiveElder.NeedGround(); }
        sealed class EelView : MonoBehaviour
        {
            readonly GameObject[] _go = new GameObject[Parts.Length + 2]; readonly MeshRenderer[] _r = new MeshRenderer[Parts.Length + 2]; UnityEngine.Material _bodyLit, _bodyFlat, _headLit, _headFlat, _deep;
            void Show(int i, Part p, UnityEngine.Material m, int order) { bool on = p != null && p.Shows; if (_go[i] == null) { if (!on) return; _go[i] = new GameObject("Eel" + i); _go[i].transform.SetParent(transform, false); _go[i].AddComponent<MeshFilter>().sharedMesh = p.Mesh; _r[i] = _go[i].AddComponent<MeshRenderer>(); } if (_go[i].activeSelf != on) _go[i].SetActive(on); if (!on) return; if (_r[i].sharedMaterial != m) _r[i].sharedMaterial = m; _r[i].sortingOrder = order; }
            void LateUpdate()
            {
                bool on = Owns; if (!on) { for (int i = 0; i < _go.Length; i++) if (_go[i] != null && _go[i].activeSelf) _go[i].SetActive(false); return; } if (_bodyFlat == null) { _bodyLit = LiveElder.Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, BodySkin); _bodyFlat = LiveElder.Skinned("Sprites/Default", null, BodySkin); _headLit = LiveElder.Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, HeadSkin); _headFlat = LiveElder.Skinned("Sprites/Default", null, HeadSkin); _deep = LiveElder.Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", "Sprites/Default", BodySkin); _deep?.SetColor("_White", Deep); _deep?.SetColor("_Color", Deep); }
                var body = BodySkin; var head = HeadSkin; if (_bodyFlat.mainTexture != body) { if (_bodyLit != null) _bodyLit.mainTexture = body; _bodyFlat.mainTexture = body; _deep.mainTexture = body; if (_headLit != null) _headLit.mainTexture = head; _headFlat.mainTexture = head; } bool lit = Lighting2D.On; var bm = lit && _bodyLit != null ? _bodyLit : _bodyFlat; var hm = lit && _headLit != null ? _headLit : _headFlat; transform.position = new Vector3(EelArena.Origin.x, -EelArena.Origin.y, 0f);
                for (int i = 0; i < Parts.Length; i++) Show(i, Parts[i], bm, Parts[i] == null ? 0 : SortOf(Parts[i])); Show(Parts.Length, Skull, hm, SortOf(Parts[0]) + (FacesAway ? -1 : 1)); Show(Parts.Length + 1, Under, _deep, 57);
            }
        }
        internal static readonly Color Deep = new Color(0.34f, 0.48f, 0.50f, 0.50f);
        static int SortOf(Part p) => TacticalGridView.SortAt(-(EelArena.Origin.y + p.Y));
    }
}
