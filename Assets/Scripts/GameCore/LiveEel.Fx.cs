// 2026-12-31: what the live eel does to the water, the deck and the air: splashes where he comes up, foam and rings where he goes through the surface, water running off him, a wet deck, concrete that breaks under his head and his tail (LiveElder.Ground), steam from the valve he falls on, lightning over his skin while the shield is up and round the pole that grounds it. Read from EelDeck and the pose; nothing decides anything, nothing is sent.
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveEel
    {
        static readonly Splashes Wet_ = new Splashes("water"); struct Damp { public float X, Y, Size, Born; } static readonly Damp[] Damps = new Damp[110]; static int _damp; static BossScene.Pic[] _pool, _drop, _bolt, _foam; static BossScene.Pic _glow, _white; static BossScene.Pic[] _grate; struct Bent_ { public float X, Y; public int K; } static readonly Bent_[] Bents = new Bent_[14]; static int _bents; static float _slapWas = -9f; static float _highWas, _tipWas, _foamAt;
        static void ForgetFx() { Wet_.Clear(); for (int i = 0; i < Damps.Length; i++) Damps[i].Size = 0f; _highWas = _tipWas = -9f; _foamAt = 0f; _swept = _steam = _shock = _cried = -9f; _burst = (0f, 0f, -9f); _bents = 0; _slapWas = -9f; }
        static void Pictures() { if (_pool != null && _pool[0].W > 0f) return; _pool = BossScene.Row("water_pool", 3); _drop = BossScene.Row("water_drop", 3); _bolt = BossScene.Row("bolt", 5); _foam = BossScene.Row("foam", 3); _glow = BossScene.Of("glow"); _white = BossScene.Of("white"); _grate = BossScene.Row("grate", 3); }
        static float Roll(int seed, int k) => LiveElder.Roll(seed, k);
        static float Mx(P p) => EelArena.Origin.x + p.x; static float My(P p) => EelArena.Origin.y - p.y * Sin; static float Wx(float x) => EelArena.Origin.x + x; static float Wy(float y) => EelArena.Origin.y + y;
        static void Damp_(float wx, float wy, float size, float now) { _damp = (_damp + 1) % Damps.Length; Damps[_damp] = new Damp { X = wx, Y = wy, Size = size, Born = now }; }
        /// <summary>Where the neck goes through the surface: the middle of him there, not the root of the neck, which lies deeper and farther on.</summary>
        static P Entry() { for (int i = 1; i <= _neckN && i < K; i++) if (Sp[i].z <= 0f) return Sp[i]; return _r; }
        static void Boil(P at, float size, float now) { float x = Mx(at), y = My(at); Wet_.Splash(x, y, 0f, size, now, 1.5f); for (int i = 0; i < 5; i++) { float a = i * 1.2566f + now; Wet_.Add(Splashes.Bit.Foam, x + Mathf.Cos(a) * size * 0.45f, y + Mathf.Sin(a) * size * 0.3f, 0f, Mathf.Cos(a) * 0.7f, Mathf.Sin(a) * 0.5f, 0f, size * 0.8f, 1.6f, now); } for (int i = 0; i < 2; i++) Wet_.Add(Splashes.Bit.Ring, x, y, 0f, 0f, 0f, 0f, size * (1.0f + 0.5f * i), 1.1f + 0.4f * i, now); }

        static void Effects(EelDeck dk, EelDeck.Tell c, float ck, float now, float dt, bool dead, bool pinned)
        {
            if (dt <= 0f || !dk.Started) return; float high = _h.z; if (high > 1.9f && _highWas <= 1.9f && high - _highWas > 0.2f * dt) { Boil(Entry(), 2.6f, now); BossScene.Sound("eel_splash_big", Mx(_r), My(_r), 0.9f, 1f, 0.12f); } _highWas = high;
            float tip = _tailUp > 0f ? _tip.z : -9f; if (tip > 0.8f && _tipWas <= 0.8f && c != null && c.Kind == "grab") { Boil(_tailRoot, 2.4f, now); BossScene.Sound("eel_splash_big", Mx(_tailRoot), My(_tailRoot), 0.9f, 1.1f, 0.10f); } _tipWas = tip;
            // ---- a blow has landed ----
            if (dk.LastSlamAt > _slamWas + 0.01f)
            {
                _slamWas = dk.LastSlamAt; int kind = dk.LastSlamKind, seed = (int)(now * 9f); float x = Wx(dk.LastSlamX), y = Wy(dk.LastSlamY); bool swept = c == null && _swept > now - 0.3f; if (kind == 1 && dk.Pinned) { Wet_.Dust(x, y, 1.5f, 12, 2.6f, now); Wet_.Chips(x, y, 8, 3f, now); BossScene.Sound("eel_slam", x, y, 1f, 1f, 0.45f); }
                else if (kind == 1 || kind == 5)
                {
                    float ax = Mx(_r), ay = My(_r), dx = x - ax, dy = y - ay, l = Mathf.Sqrt(dx * dx + dy * dy) + 0.01f; dx /= l; dy /= l; if (!swept)
                    {   // the whole length of him: dust, water and hairline cracks along it; only the head of a long fall breaks the floor
                        bool heavy = Far_(ax, ay, x, y) > 17f; if (kind == 1) LiveElder.Crack(LiveElder.Dig.Crater, x, y + 0.2f, heavy ? 0.85f : 0.5f, now); for (float s = 1.5f; s < l; s += 1.1f) { float px = ax + dx * s, py = ay + dy * s; if (Water(px - EelArena.Origin.x, py - EelArena.Origin.y)) { Wet_.Splash(px, py, 0f, 1.7f, now, 1.2f); continue; } Wet_.Dust(px, py, 1.1f, 4, 2.2f, now); if (Roll(seed, (int)(s * 9f)) < 0.5f) Wet_.Chips(px, py, 3, 2.6f, now); Wet_.Splash(px, py, 0f, 1.1f, now); Damp_(px, py + 0.1f, 1.7f + 0.8f * Roll(seed, (int)(s * 7f)), now); }
                        Buckle(ax, ay, x, y, now); LiveElder.Rip(x - dx * 4f, y - dy * 4f, x + dx * 0.8f, y + dy * 0.8f, 0.8f, 0.2f, now); Wash(ax, ay, dx, dy, now); Wet_.Dust(x, y, 1.7f, 12, 3f, now); Wet_.Chips(x, y, 14, 3.2f, now); BossScene.Sound("eel_splash_big", ax, ay, 1f, 0.9f, 0.1f); if (_steam < now) { float vx = Wx(10.5f), vy = Wy(6.8f), a = (vx - ax) * dx + (vy - ay) * dy, off = Mathf.Abs((vx - ax) * dy - (vy - ay) * dx); if (off < 1.1f && a > 0f && a < l + 1f) _steam = now + 5f; }
                    }
                    BossScene.Sound("eel_slam", x, y, 1f, swept ? 1.2f : 0.95f, swept ? 0.35f : 0.9f); if (kind == 5) { _shock = now; BossScene.Sound("eel_roar", x, y, 1f, 1.25f, 0.3f); }
                }
                else if (kind == 2) { Wet_.Dust(x, y, 0.9f, 6, 2f, now); Wet_.Chips(x, y, 6, 2.4f, now); Wet_.Splash(x, y, 0f, 1.4f, now); Damp_(x, y, 1.9f, now); BossScene.Sound("eel_slam", x, y, 0.8f, 1.35f, 0.25f); }
                else if (kind == 4) { for (int i = 0; i < Wrecks.Length; i++) if (!Wrecks[i].Used) { Wrecks[i] = new Wreck { X = x, Y = y + 0.1f, Turn = 0.12f + 0.5f * (Roll(seed, 3) - 0.5f), Used = true }; break; } LiveElder.Crack(LiveElder.Dig.Crater, x, y + 0.2f, 0.75f, now); Wet_.Dust(x, y, 1.8f, 12, 2.8f, now); Wet_.Chips(x, y, 18, 3.4f, now); _burst = (x, y, now); BossScene.Sound("eel_slam", x, y, 1f, 1.5f, 0.6f); }
            }
            // ---- the tail's own blow ----
            { var o = dk.Also; if (o != null && ck >= o.Hit && _slapWas < o.Start + 0.01f) { _slapWas = ck; var a = _tailRoot; float tx = Wx(o.X), ty = Wy(o.Y), ax = Mx(a), ay = My(a), l = Mathf.Sqrt((tx - ax) * (tx - ax) + (ty - ay) * (ty - ay)) + 0.01f, dx = (tx - ax) / l, dy = (ty - ay) / l; Buckle(ax, ay, tx, ty, now); Wash(ax, ay, dx, dy, now); for (float s = 1.5f; s < l; s += 1.0f) { float px = ax + dx * s, py = ay + dy * s; if (Water(px - EelArena.Origin.x, py - EelArena.Origin.y)) continue; Wet_.Dust(px, py, 0.9f, 3, 2f, now); if (((int)(s * 3f) & 1) == 0) Wet_.Chips(px, py, 3, 2.6f, now); Wet_.Splash(px, py, 0f, 1.0f, now); Damp_(px, py + 0.1f, 1.7f, now); } LiveElder.Crack(LiveElder.Dig.Crater, tx, ty, 0.5f, now); BossScene.Sound("eel_slam", tx, ty, 1f, 1.15f, 0.55f); }
              if (o != null && ck - o.Start > 0.12f && ck - o.Start - dt <= 0.12f) { Boil(_tailRoot, 2.4f, now); BossScene.Sound("eel_splash_big", Mx(_tailRoot), My(_tailRoot), 1f, 1.1f, 0.10f); } }
            // ---- thrashing on the deck: chips, spray off his skin, the wet stain he leaves ----
            if (dk.HeadUp(ck) && since_(dk, ck) > 0.15f && !pinned && Mathf.Repeat(now, 0.16f) < dt) for (int k = 0; k < 3; k++) { int i = 1 + (int)(Roll((int)(now * 17f), k + 3) * Mathf.Max(1, _neckN - 2)); var p = Sp[i]; if (Water(p.x, -p.y * Sin)) { Wet_.Splash(Mx(p), My(p), 0f, 0.8f, now); continue; } float px = Mx(p), py = My(p); Damp_(px, py + 0.1f, 1.5f + 0.6f * Roll(k, i), now); if (k == 0) { Wet_.Dust(px, py, 0.6f, 1, 1.6f, now); Wet_.Splash(px, py, 0.3f, 0.6f, now); } }
            // ---- the neck drags over the deck ----
            if (c != null && c.Kind == "sweep" && ck >= c.Hit) { if (_swept < now - 0.5f) { BossScene.Sound("eel_slam", Mx(_h), My(_h), 0.8f, 1.1f, 0.35f); Wash(Mx(_r), My(_r), Flat(_h - _r).One.x, 0f, now); } _swept = now; if (Mathf.Repeat(now, 0.05f) < dt) for (int k = 0; k < 4; k++) { int i = (int)(Roll((int)(now * 20f), k) * Mathf.Max(1, _neckN)); var p = Sp[i]; float px = Mx(p), py = My(p); if (Water(p.x, -p.y * Sin)) { Wet_.Splash(px, py, 0f, 0.8f, now); continue; } Wet_.Dust(px, py, 0.9f, 2, 1.8f, now); Wet_.Chips(px, py, 1, 2.4f, now); if (k == 0) Damp_(px, py, 1.5f, now); } }
            // ---- off the deck again, dragging water behind him ----
            { float s = ck - dk.LastSlamAt - dk.Lies; if (s > 0f && s < 0.8f && (dk.LastSlamKind == 1 || dk.LastSlamKind == 5) && !dead && !pinned && Mathf.Repeat(now, 0.07f) < dt) { Wet_.Dust(Mx(_h), My(_h), 0.6f, 2, 1.2f, now); Damp_(Mx(_h), My(_h), 1.5f, now); } }
            // ---- a pole comes out of the floor ----
            if (_heldWas >= 0 && c != null && c.Kind == "hurl" && _torn != _heldWas && ck - c.Start > 0.3f) { _torn = _heldWas; var q = EelFightSpec.Poles[_torn]; float x = Wx(q.x + 0.5f), y = Wy(q.y + 0.8f); _burst = (x, y, now); LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.7f, now); Wet_.Chips(x, y, 18, 3.4f, now); Wet_.Dust(x, y, 1.4f, 10, 2.2f, now); BossScene.Sound("eel_slam", x, y, 1f, 1.3f, 0.5f); BossScene.Sound("eel_roar", x, y, 1f, 0.9f, 0.2f); } _heldWas = _held;
            if (c != null && (c.Kind == "fall" || c.Kind == "whole" || c.Kind == "bite" && c.Side == 0) && c.Hit - ck < 1.0f && _cried != c.Hit) { _cried = c.Hit; BossScene.Sound("eel_roar", Mx(_h), My(_h), 1f, c.Kind == "bite" ? 1.2f : 0.95f, 0.12f); }
            // ---- the valve he fell on blows steam ----
            if (_steam > now && Mathf.Repeat(now, 0.05f) < dt) { int n = (int)(now * 20f); for (int i = 0; i < 2; i++) Wet_.Add(Splashes.Bit.Foam, Wx(10.7f) + 0.2f * (Roll(n, i) - 0.5f), Wy(6.7f), 0.8f, 1.2f + 1.4f * Roll(n, i + 3), 0.3f * (Roll(n, i + 5) - 0.5f), 3.2f + 1.5f * Roll(n, i + 7), 0.6f + 0.6f * Roll(n, i + 9), 0.8f, now); }
            // ---- where he goes through the surface: foam, rings; what runs off him ----
            _foamAt -= dt; if (_foamAt <= 0f)
            {
                _foamAt = 0.09f; int n = (int)(now * 11f); for (int t = 0; t < 3; t++) { int i = (int)(Roll(n, t) * (K - 2)); var p = Sp[i]; float r = Thick(i * Piece); if (p.z < -r || p.z > r * 0.8f || !Water(p.x, -p.y * Sin)) continue; Wet_.Add(Splashes.Bit.Foam, Mx(p), My(p) + 0.1f, 0f, 0f, 0f, 0f, 0.7f + 0.5f * Roll(n, t + 5), 1.2f, now); if (t == 0) Wet_.Add(Splashes.Bit.Ring, Mx(p), My(p), 0f, 0f, 0f, 0f, 0.9f, 1.3f, now); }
                var on = Entry(); if (_swim < 0.3f && Water(on.x, -on.y * Sin) && (_h.z > 1.2f || dk.Exposed(ck))) { Wet_.Add(Splashes.Bit.Foam, Mx(on) + (Roll(n, 7) - 0.5f) * 1.6f, My(on) + (Roll(n, 8) - 0.5f) * 0.9f, 0f, 0f, 0f, 0f, 1.2f, 0.8f, now); Wet_.Add(Splashes.Bit.Ring, Mx(on), My(on), 0f, 0f, 0f, 0f, 1.5f, 1.0f, now); } if (_tailUp > 0.5f) Wet_.Add(Splashes.Bit.Foam, Mx(_tailRoot) + (Roll(n, 17) - 0.5f) * 1.4f, My(_tailRoot) + (Roll(n, 18) - 0.5f), 0f, 0f, 0f, 0f, 1.1f, 0.8f, now);
                for (int t = 0; t < 4; t++) { int i = (int)(Roll(n, t + 30) * K); if (i >= K) i = K - 1; var p = Sp[i]; if (p.z < 1.3f) continue; Wet_.Add(Splashes.Bit.Drop, Mx(p), My(p), (p.z - Thick(i * Piece)) * Cos, 0f, 0f, -0.4f, 0.09f + 0.05f * Roll(n, t + 40), 1.4f, now); if (Roll(n, t + 50) < 0.12f && !pinned && !Water(p.x, -p.y * Sin)) Damp_(Mx(p), My(p), 0.6f, now); }
            }
            if (dead) { float t = ck - dk.DeadAt; if (t > 2.12f && t - dt <= 2.12f) { if (!Wrecks[3].Used) Wrecks[3] = new Wreck { X = Mx(_h) - 2.2f, Y = My(_h) + 1.1f, Turn = 0.3f, Used = true }; float x = Mx(_h), y = My(_h); LiveElder.Crack(LiveElder.Dig.Crater, x, y + 0.2f, 0.95f, now); Wet_.Dust(x, y, 1.8f, 14, 3f, now); Wet_.Chips(x, y, 18, 3f, now); Wet_.Splash(x, y, 0f, 2.8f, now); BossScene.Sound("eel_slam", x, y, 1f, 0.8f, 0.6f); } }
        }

        static float since_(EelDeck dk, float ck) => ck - dk.LastSlamAt;
        /// <summary>The live grating gives way where he comes down across it (a picture on it: it stays as dangerous as it was).</summary>
        static void Buckle(float ax, float ay, float bx, float by, float now)
        {
            float dx = bx - ax, dy = by - ay, l = Mathf.Sqrt(dx * dx + dy * dy) + 0.01f; float last = -9f; for (float s = 0f; s < l; s += 0.25f) { float x = ax + dx / l * s, y = ay + dy / l * s, gx = x - EelArena.Origin.x, gy = y - EelArena.Origin.y; bool ring = gx > -2f && gy > -2f && gx < EelFightSpec.CoreW + 2f && gy < EelFightSpec.CoreH + 2f && !(gx > 0f && gy > 0f && gx < EelFightSpec.CoreW && gy < EelFightSpec.CoreH); if (!ring || s - last < 1.1f) continue; bool same = false; for (int i = 0; i < Bents.Length && i < _bents; i++) same |= Mathf.Abs(Bents[i].X - x) < 0.9f && Mathf.Abs(Bents[i].Y - y) < 0.8f; if (same) continue; last = s; Bents[_bents % Bents.Length] = new Bent_ { X = x, Y = y, K = (int)(Roll(_bents, 11) * 2.99f) }; _bents++; Wet_.Chips(x, y, 5, 3.4f, now); }
        }
        /// <summary>The hazard kit's warnings for his blows (tint "ember": EelArena.Mark), drawn with the rest of him so that they lie under him: a red field that fills, dashes running round its edge while it is coming, all of it bright when it hurts. Host and friend draw them from the same list.</summary>
        static void Marks(Quads F, float now)
        {
            for (int i = 0; i < Hazards.All.Count; i++)
            {
                var h = Hazards.All[i]; if (h.Tint != "ember" || now >= h.SlackAt + 0.25f) continue; bool hurts = now >= h.TautAt; float u = Mathf.Clamp01((now - h.Born) / Mathf.Max(0.05f, h.TautAt - h.Born)), fade = Mathf.Clamp01(1f - (now - h.SlackAt) / 0.25f); var fill = BossScene.Tint(1f, 0.24f, 0.17f, (hurts ? h.Shape == HazardShape.Cone ? 0.15f : 0.28f : 0.06f + 0.14f * u) * fade); var edge = BossScene.Tint(1f, hurts ? 0.62f : 0.40f, hurts ? 0.45f : 0.30f, (hurts ? 0.95f : 0.40f + 0.50f * u) * fade); _edgeN = 0;
                if (h.Shape == HazardShape.Line)
                {
                    float dx = h.Bx - h.Ax, dy = h.By - h.Ay, l = Mathf.Sqrt(dx * dx + dy * dy) + 0.01f, w = h.Width * 0.5f; dx /= l; dy /= l; BossScene.Band(F, _white, h.Ax, -h.Ay, dy * w, dx * w, h.Bx, -h.By, dy * w, dx * w, 0f, 1f, fill, fill); Fan_(F, h.Bx, h.By, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg - 90f, 180f, w, 8, fill);
                    float a = Mathf.Atan2(dy, dx); Edge(h.Ax - dy * w, h.Ay + dx * w); Edge(h.Bx - dy * w, h.By + dx * w); for (int k = 1; k < 8; k++) Edge(h.Bx + Mathf.Cos(a + 1.5708f - k * 0.3927f) * w, h.By + Mathf.Sin(a + 1.5708f - k * 0.3927f) * w); Edge(h.Bx + dy * w, h.By - dx * w); Edge(h.Ax + dy * w, h.Ay - dx * w);
                }
                else if (h.Shape == HazardShape.Disc) { Fan_(F, h.Ax, h.Ay, 0f, 360f, h.R, 28, fill); for (int k = 0; k <= 28; k++) Edge(h.Ax + Mathf.Cos(k * 0.2244f) * h.R, h.Ay + Mathf.Sin(k * 0.2244f) * h.R); }
                else if (h.Shape == HazardShape.Cone) { Fan_(F, h.Ax, h.Ay, h.Angle - h.Span * 0.5f, h.Span, h.R, 24, fill); Edge(h.Ax, h.Ay); for (int k = 0; k <= 24; k++) { float a = (h.Angle - h.Span * 0.5f + h.Span * k / 24f) * Mathf.Deg2Rad; Edge(h.Ax + Mathf.Cos(a) * h.R, h.Ay + Mathf.Sin(a) * h.R); } Edge(h.Ax, h.Ay); }
                Dashes(F, hurts, now, edge);
            }
        }
        static readonly Vector2[] _edge = new Vector2[32]; static int _edgeN; static void Edge(float x, float y) { if (_edgeN < _edge.Length) _edge[_edgeN++] = new Vector2(x, y); }
        static void Fan_(Quads F, float x, float y, float from, float span, float r, int n, Color32 c) { for (int k = 0; k < n; k++) { float a = (from + span * (k + 0.5f) / n) * Mathf.Deg2Rad, t = span / n * 0.5f * Mathf.Deg2Rad, half = r * Mathf.Sin(t) / Mathf.Cos(t); BossScene.Band(F, _white, x, -y, 0f, 0f, x + Mathf.Cos(a) * r, -y - Mathf.Sin(a) * r, Mathf.Sin(a) * half, Mathf.Cos(a) * half, 0f, 1f, c, c); } }
        /// <summary>The edge that was just laid out: whole when it hurts, dashes on the move before.</summary>
        static void Dashes(Quads F, bool whole, float now, Color32 c)
        {
            const float on = 0.55f, step = 0.95f, wide = 0.055f; float along = whole ? 0f : -Mathf.Repeat(now * 1.6f, step); for (int i = 1; i < _edgeN; i++) { var a = _edge[i - 1]; var b = _edge[i]; float dx = b.x - a.x, dy = b.y - a.y, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.001f) continue; dx /= l; dy /= l; void Bit(float s, float e) { BossScene.Band(F, _white, a.x + dx * s, -a.y - dy * s, dy * wide, dx * wide, a.x + dx * e, -a.y - dy * e, dy * wide, dx * wide, 0f, 1f, c, c); } if (whole) { Bit(0f, l); continue; } for (float s = along; s < l; s += step) { float e = Mathf.Min(l, s + on); if (e > 0f) Bit(Mathf.Max(0f, s), e); } along = Mathf.Repeat(along - l, step) - step; }
        }
        /// <summary>Water thrown over the edge of the deck where he comes down.</summary>
        static void Wash(float ax, float ay, float dx, float dy, float now) { for (int i = 0; i < 9; i++) { float s = 1.2f + 3.6f * Roll(i, (int)(now * 7f)), o = (Roll(i + 20, (int)(now * 7f)) - 0.5f) * 6f, x = ax + dx * s - dy * o, y = ay + dy * s + dx * o; Wet_.Splash(x, y, 0f, 0.9f + 0.9f * Roll(i + 40, 3), now, 1.4f); Wet_.Add(Splashes.Bit.Foam, x, y, 0f, dx * 2.2f, dy * 1.6f, 0f, 1.4f, 1.1f, now); if (!Water(x - EelArena.Origin.x, y - EelArena.Origin.y)) Damp_(x + dx, y + dy, 2.6f, now); } }
        static float Far_(float ax, float ay, float bx, float by) => EelDeck.Far(ax, ay, bx, by); static float _swept = -9f, _steam = -9f, _shock = -9f, _cried = -9f; static (float x, float y, float at) _burst = (0f, 0f, -9f);

        static void After(EelDeck dk, float now)
        {
            LiveElder.GroundNow(now); if (!BossScene.Begin(now)) return; Pictures(); var F = BossScene.Floor; var A = BossScene.Air; float ck = dk.Now; var c = dk.Cur; int beat = (int)(now * 22f);
            for (int i = 0; i < Damps.Length; i++) { var q = Damps[i]; float a = now - q.Born; if (q.Size <= 0f || a > 16f || a < 0f) continue; BossScene.Lay(F, _pool[i % 3], q.X, q.Y, 0f, q.Size * (0.6f + 0.4f * Mathf.Clamp01(a * 4f)), q.Size * 0.8f * (0.6f + 0.4f * Mathf.Clamp01(a * 4f)), i * 40f, BossScene.Tint(0.16f, 0.20f, 0.20f, 0.24f * Mathf.Clamp01((16f - a) / 6f))); }
            for (int i = 0; i < Bents.Length && i < _bents; i++) BossScene.Lay(F, _grate[Bents[i].K], Bents[i].X, Bents[i].Y, 0f, 2.0f, 1.75f, 0f, BossScene.Tint(0.80f, 0.84f, 0.86f, 1f));
            Marks(F, now);
            // his weight on the deck: a dark, tight shadow under every piece that lies on it, a wide faint one under what stands over it
            for (int i = 0; i < K; i += 2) { var p = Sp[i]; float r = Thick(i * Piece); if (p.z < -0.2f || Water(p.x, -p.y * Sin)) continue; float high = Mathf.Max(0f, p.z - r), near = Mathf.Clamp01(1f - high / 1.2f); if (near > 0f) BossScene.Lay(F, _glow, Mx(p), My(p) + 0.32f, 0f, r * 3.3f, r * 2.1f, 0f, BossScene.Tint(0f, 0f, 0f, 0.62f * near)); else if (i % 4 == 0) BossScene.Lay(F, _glow, Mx(p), My(p) + 0.15f, 0f, r * 2.6f + 0.2f * high, (r * 2.6f + 0.2f * high) * 0.7f, 0f, BossScene.Tint(0f, 0f, 0f, Mathf.Clamp(0.40f - 0.035f * high, 0.12f, 0.40f))); }
            { var q = _h - _d * 1.7f; if (q.z > 0f && q.z < 2f && !Water(q.x, -q.y * Sin)) BossScene.Lay(F, _glow, Mx(q), My(q) + 0.35f, 0f, 4.2f, 2.3f, 0f, BossScene.Tint(0f, 0f, 0f, 0.6f * Mathf.Clamp01(1.5f - 0.75f * q.z))); }
            DrawPoles(dk, c, ck, now);
            // the live grating under his neck, the stumps of the poles, what the last blow set off
            bool lane = dk.Started && !dk.Dead && dk.Lane(ck, out _, out _); if (lane) for (int i = 2; i < _neckN; i++) { var p = Sp[i]; float gx = p.x, gy = -p.y * Sin; bool grate = gx > -2f && gx < 0f || gx > 21f && gx < 23f || gy > -2f && gy < 0f || gy > 13f && gy < 15f; if (grate && p.z < 1.6f && Roll(beat, i) < 0.22f) Zap(A, Mx(p) + (Roll(beat, i + 50) - 0.5f) * 1.6f, -My(p) - 0.5f, Mx(p) + (Roll(beat, i + 60) - 0.5f) * 2.4f, -My(p) + 0.3f * Roll(beat, i + 70), 0.30f, beat + i); }
            if (now - _burst.at < 0.7f) for (int b = 0; b < 7; b++) { float a = Roll(beat, b) * 6.2832f, l = 0.8f + 1.8f * Roll(beat, b + 9); Zap(A, _burst.x, -_burst.y + 0.2f, _burst.x + Mathf.Cos(a) * l, -_burst.y + 0.2f + Mathf.Sin(a) * l * 0.7f, 0.42f, beat + b); }
            for (int i = 0; i < dk.Hazards.Count; i++) { var h = dk.Hazards[i]; if (!h.cable || h.until <= ck) continue; float x = Wx(h.x + 0.5f), y = Wy(h.y + 0.5f); int seed = h.x * 31 + h.y * 7; BossScene.Lay(F, _glow, x, y, 0f, 2.4f, 1.8f, 0f, BossScene.Tint(0.35f, 0.65f, 1f, 0.16f + 0.14f * Roll(seed, beat))); for (int b = 0; b < 3; b++) if (Roll(seed + b, beat) < 0.7f) BossScene.Lay(A, _bolt[(beat + b + seed) % 5], x + (Roll(seed, beat + b) - 0.5f) * 0.6f, y, 0.15f + 0.4f * Roll(seed + b, beat + 9), 1.1f, 0.34f, Roll(seed + b, beat + 3) * 360f, BossScene.See(0.95f)); }
            // ---- lightning: over his skin while the shield is up; round the pole that grounds him ----
            if (dk.Shielded || dk.Pinned || now - _shock < 1.4f || dk.Dead && ck - dk.DeadAt < 1.7f) { int n = dk.Pinned ? 18 : 11; for (int b = 0; b < n; b++) { int i = (int)(Roll(beat, b) * (K - 8)); var p = Sp[i]; var q = Sp[i + 5]; if (p.z < -0.5f || q.z < -0.5f) continue; float w = (Roll(beat, b + 40) - 0.5f) * 1.7f * Thick(i * Piece), ax = Mx(p), ay = -My(p) + p.z * Cos + w, bx = Mx(q), by = -My(q) + q.z * Cos + w; Zap(A, ax, ay, bx, by, 0.36f, beat + b); } }
            if (dk.Shielded) for (int i = 0; i < dk.Poles.Count; i++) { var q = dk.Poles[i]; float x = Wx(q.x + 0.5f), y = Wy(q.y + 0.5f), al = 0.5f + 0.5f * Mathf.Sin(now * 7f); BossScene.Lay(F, _glow, x, y, 0.1f, 3.4f, 2.6f, 0f, BossScene.Tint(0.45f, 0.75f, 1f, 0.20f + 0.20f * al)); if (Roll(q.x * 9 + q.y, beat) < 0.35f) BossScene.Lay(A, _bolt[beat % 5], x, y, 1.0f + Roll(beat, i) * 1.4f, 0.9f, 0.3f, 90f + 30f * Roll(beat, i + 5), BossScene.See(0.9f)); }          // the poles that can ground it
            if (dk.Pinned && dk.PinnedPole >= 0) { var q = EelFightSpec.Poles[dk.PinnedPole]; float x = Wx(q.x + 0.5f), y = -Wy(q.y + 0.5f); for (int b = 0; b < 4; b++) Zap(A, x + (Roll(beat, b + 60) - 0.5f) * 0.3f, y + 2.9f - b * 0.6f, Mx(_h) + (Roll(beat, b + 70) - 0.5f) * 1.6f, -My(_h) + _h.z * Cos + (Roll(beat, b + 80) - 0.3f) * 1.6f, 0.55f, beat + b * 3); BossScene.Lay(F, _glow, x, -y, 0f, 6f, 4.5f, 0f, BossScene.Tint(0.45f, 0.75f, 1f, 0.35f)); }
            Wet_.Draw(now);
        }
        static void Zap(Quads A, float ax, float ay, float bx, float by, float wide, int seed) { float dx = bx - ax, dy = by - ay, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.05f || l > 9f) return; float nx = -dy / l * wide * 0.5f, ny = dx / l * wide * 0.5f; BossScene.Band(A, _bolt[(seed % 5 + 5) % 5], ax, ay, nx, ny, bx, by, nx, ny, 0f, 1f, BossScene.See(0.95f), BossScene.See(0.95f)); }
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
