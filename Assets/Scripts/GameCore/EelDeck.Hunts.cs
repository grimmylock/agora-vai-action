// 2026-12-31 (Yan: "im not feeling the attacks"; "synchronize with the other chat and do it together"): three blows that are not "a line on the floor, step aside".
//  STRIKE  he rears up at an edge over somebody and bites three times fast, each bite aimed anew. Any of them can be parried; after the last (or a parried one) he lies there open.
//  HUNT    he comes onto the deck with his whole length and hunts somebody in curves for a few seconds, then out over another side. The head bites; his body is a moving wall: it hurts to touch, a dive goes over it.
//  COIL    he lays himself round somebody in a ring with one gap and pulls it tight: out by the gap, over him with a dive, or shoot him until he lets go.
// In a hunt and a coil his whole body lies along one line, the WAY (from where he came up to his head): what hurts, what is drawn (LiveEel.Hunts.cs) and what a friend sees come from it. A friend's machine lays it from the head's places (hunt) or from the numbers (coil): Follow.
using System;
using System.Collections.Generic;

namespace GameCore
{
    public sealed partial class EelDeck
    {
        public const float StrikeHalf = 1.15f, StrikeGap = 0.78f, StrikeLock = 0.44f, StrikeFar = 13f, HuntFor = 4.6f, HuntSpeed = 4.2f, RunIn = 9.5f, HuntBend = 1.35f, ChinAt = 4.4f, CoilLock = 1.35f, LeaveSpeed = 9f, DrainSpeed = 24f, BodyLong = 34f, WallHalf = 0.70f, CoilWide = 3.7f, CoilTight = 1.35f, CoilLays = 1.25f, CoilPulls = 3.3f, CoilTurn = 4.71f;
        const float StrikeDmg = 24f, WallDmg = 8f, SqueezeDmg = 38f, CoilShot = 0.02f; int _coilHp; readonly Dictionary<int, float> _touched = new Dictionary<int, float>();
        // the way: places from where he came up to his head, and how long it is up to each (his own measure, Far)
        public readonly float[] WayX = new float[420], WayY = new float[420], WayS = new float[420]; public int WayN;
        /// <summary>His whole body is on the way now.</summary>
        public bool Whole => Live && !Dead && !Pinned && Cur != null && (Cur.Kind == "hunt" || Cur.Kind == "coil") && Cur.SerpPhase >= 0.5f && WayN > 1;
        /// <summary>How far his head is past the end of the way (he is sliding off the deck after it).</summary>
        public float Past(float now) => Cur != null && Cur.Kind == "hunt" && Cur.SerpPhase > 2.5f ? (now - Cur.Start) * DrainSpeed : 0f;
        void Add(float x, float y) { if (WayN >= WayX.Length) { Array.Copy(WayX, 40, WayX, 0, WayN - 40); Array.Copy(WayY, 40, WayY, 0, WayN - 40); Array.Copy(WayS, 40, WayS, 0, WayN - 40); WayN -= 40; } WayX[WayN] = x; WayY[WayN] = y; WayS[WayN] = WayN == 0 ? 0f : WayS[WayN - 1] + Far(x, y, WayX[WayN - 1], WayY[WayN - 1]); WayN++; }
        /// <summary>His head has moved: the end of the way goes with it every frame, a place stays behind every 0.3 tile.</summary>
        void Tip(float x, float y) { if (WayN > 2 && Dist(WayX[WayN - 1], WayY[WayN - 1], WayX[WayN - 2], WayY[WayN - 2]) < 0.3f) WayN--; if (Dist(x, y, WayX[WayN - 1], WayY[WayN - 1]) > 0.01f) Add(x, y); }
        /// <summary>The place `back` behind the end of the way (his own measure).</summary>
        public (float x, float y) OnWay(float back)
        {
            if (WayN == 0) return (HomeX, HomeYNow); float s = WayS[WayN - 1] - back; if (s <= WayS[0]) return (WayX[0], WayY[0]); int lo = 0, hi = WayN - 1; while (hi - lo > 1) { int m = (lo + hi) / 2; if (WayS[m] <= s) lo = m; else hi = m; } float k = Math.Min(1f, (s - WayS[lo]) / Math.Max(1e-4f, WayS[hi] - WayS[lo])); return (WayX[lo] + (WayX[hi] - WayX[lo]) * k, WayY[lo] + (WayY[hi] - WayY[lo]) * k);
        }
        /// <summary>How near his body (not the head) is to a place, and where. skip: how much behind the head does not count.</summary>
        public float WallAt(float x, float y, float now, float skip, out float wx, out float wy)
        {
            wx = wy = 0f; float bd = 1e9f; if (WayN < 2) return bd; float end = WayS[WayN - 1], past = Past(now), from = end + past - BodyLong, to = Math.Min(end, end + past - skip); for (int i = 1; i < WayN; i++) { if (WayS[i] < from || WayS[i - 1] > to) continue; float ax = WayX[i - 1], ay = WayY[i - 1], bx = WayX[i], by = WayY[i], dx = bx - ax, dy = by - ay, k = Math.Max(0f, Math.Min(1f, ((x - ax) * dx + (y - ay) * dy) / Math.Max(1e-6f, dx * dx + dy * dy))), qx = ax + dx * k, qy = ay + dy * k, d = Dist(x, y, qx, qy); if (d < bd) { bd = d; wx = qx; wy = qy; } } return bd;
        }
        static float Turn(float a) { while (a > Math.PI) a -= 6.2831853f; while (a < -Math.PI) a += 6.2831853f; return a; }
        void Touches(IList<DeckPlayer> ps, float now, bool bites)
        {
            var (hx, hy) = OnWay(0f); foreach (var p in ps)
            {
                if (!Stands(p) || p.Leaps || _touched.TryGetValue(p.Id, out float at) && now - at < 1.0f) continue; if (bites && Dist(p.X, p.Y, hx, hy) < StrikeHalf + Foot) { _touched[p.Id] = now; Hurt(p, StrikeDmg, "strike", now); continue; }
                if (WallAt(p.X, p.Y, now, 1.6f, out float wx, out float wy) < WallHalf + Foot * 0.5f) { _touched[p.Id] = now; int n = Events.Count; Hurt(p, WallDmg, "wall", now); if (Events.Count > n) { Events[n].X2 = wx; Events[n].Y2 = wy; } }
            }
        }

        // ---- strike ----
        void Strike(IList<DeckPlayer> ps, Tell c, float now)
        {
            var t = Prey(ps, c.Who); if (now < c.Hit - StrikeLock) { if (t != null) { c.Who = t.Id; float dx = t.X - HomeX, dy = t.Y - HomeYNow, k = Math.Min(1f, StrikeFar / Math.Max(0.1f, Far(t.X, t.Y, HomeX, HomeYNow))); c.X = HomeX + dx * k; c.Y = HomeYNow + dy * k; } return; } if (now < c.Hit) return;
            foreach (var p in ps) if (Stands(p) && Dist(p.X, p.Y, c.X, c.Y) < StrikeHalf + 0.5f && p.PressAt >= c.Hit - ParryWindow && p.PressAt <= now) { p.PressAt = -99f; Events.Add(new Ev("deflect") { Who = p.Id, X = c.X, Y = c.Y }); Down(c, c.X, c.Y, 1, now); Cur = null; return; }
            foreach (var p in ps) if (Stands(p) && Dist(p.X, p.Y, c.X, c.Y) < StrikeHalf + Foot) Hurt(p, StrikeDmg, "strike", now); if (++c.Done >= c.Hits) { Down(c, c.X, c.Y, 1, now); Cur = null; return; }
            Events.Add(new Ev("snap") { X = c.X, Y = c.Y }); c.Start = now; c.Hit = now + StrikeGap; t = Prey(ps, R.Next(2) == 0 ? c.Who : -1); if (t != null) c.Who = t.Id; Events.Add(new Ev("tell:strike") { X = c.X, Y = c.Y });
        }

        // ---- hunt ----
        void Hunt(float dt, IList<DeckPlayer> ps, Tell c, float now)
        {
            if (c.SerpPhase < 0.5f) { if (now < c.Hit) return; _touched.Clear(); c.Centre = c.Side == 0 ? 0f : c.Side == 1 ? 3.1415927f : c.Side == 2 ? 1.5707964f : -1.5707964f; Comes(c); c.SerpPhase = 1f; c.Start = now; c.Hit = now + HuntFor; Events.Add(new Ev("hunts") { X = c.X, Y = c.Y }); return; }
            if (c.SerpPhase > 2.5f) { Touches(ps, now, false); if (Past(now) < BodyLong) return; Cur = null; WayN = 0; NextAttack = now + 0.3f + Rest; return; }
            bool leaves = c.SerpPhase > 1.5f; float goX, goY, speed = leaves ? LeaveSpeed : HuntSpeed, bend = leaves ? 2.9f : HuntBend; if (!leaves && now >= c.Hit) { c.SerpPhase = 2f; c.Start = now; leaves = true; Exit(c); }
            if (leaves) (goX, goY) = Gate(c.Side, _outAt); else { var t = Prey(ps, c.Who); if (t == null) { c.Hit = now; return; } c.Who = t.Id; goX = t.X; goY = t.Y; }
            float want = (float)Math.Atan2(goY - c.Y, goX - c.X), cx = (float)Math.Cos(c.Centre), cy = (float)Math.Sin(c.Centre);
            for (int i = 0; i <= EelFightSpec.Poles.Length; i++)
            {   // round the poles and what stands in the middle
                float px, py, room; if (i < EelFightSpec.Poles.Length) { var p = EelFightSpec.Poles[i]; if (!PoleBlocked(p.x, p.y)) continue; px = p.x + 0.5f; py = p.y + 0.5f; room = 1.7f; } else { px = 10.5f; py = 6.5f; room = 2.6f; } float dx = px - c.X, dy = py - c.Y, a = dx * cx + dy * cy, o = dx * cy - dy * cx; if (a < -0.5f || a > 4.2f || Math.Abs(o) > room) continue; want = c.Centre + (o >= 0f ? 1f : -1f) * 1.5f; break;
            }
            c.Centre = Turn(c.Centre + Math.Max(-bend * dt, Math.Min(bend * dt, Turn(want - c.Centre)))); c.X += (float)Math.Cos(c.Centre) * speed * dt; c.Y += (float)Math.Sin(c.Centre) * speed * dt; Tip(c.X, c.Y); Touches(ps, now, !leaves);          // (on his way out he only pushes: too fast to run from)
            bool out_ = c.X < -Out + 0.3f || c.X > EelFightSpec.CoreW + Out - 0.3f || c.Y < -3.1f || c.Y > EelFightSpec.CoreH + 3.3f; if (!leaves && now - c.Start > 1.2f && out_) { c.SerpPhase = 2f; leaves = true; } if (!leaves || !out_) return;
            c.SerpPhase = 3f; c.Start = now; HomeX = c.X; HomeYNow = c.Y; HomeSide = c.X > EelFightSpec.CoreW / 2f ? 1 : -1; Events.Add(new Ev("dives") { X = c.X, Y = c.Y });
        }
        /// <summary>His chin lies on the edge already: the way begins with him that far in.</summary>
        void Comes(Tell c) { WayN = 0; float dx = (float)Math.Cos(c.Centre), dy = (float)Math.Sin(c.Centre); for (int i = 0; i <= 11; i++) Add(HomeX + dx * ChinAt * i / 11f, HomeYNow + dy * ChinAt * i / 11f); c.X = HomeX + dx * ChinAt; c.Y = HomeYNow + dy * ChinAt; }
        float _outAt;
        /// <summary>The side he leaves by: near, and not much of a turn.</summary>
        void Exit(Tell c) { float best = 1e9f; for (int s = 0; s < 4; s++) { float at = At(s, s < 2 ? c.Y : c.X); var g = Gate(s, at); float d = Dist(g.x, g.y, c.X, c.Y) + 4f * Math.Abs(Turn((float)Math.Atan2(g.y - c.Y, g.x - c.X) - c.Centre)); if (d < best) { best = d; c.Side = s; _outAt = at; } } }

        // ---- coil ----
        /// <summary>How wide the ring is now, and how much of it he has laid (0..1).</summary>
        public static (float wide, float laid) Ring(Tell c, float now) => c.SerpPhase < 1.5f ? (CoilWide, Math.Min(1f, Math.Max(0f, (now - c.Start) / CoilLays))) : (CoilWide + (CoilTight - CoilWide) * Math.Min(1f, Math.Max(0f, (now - c.Start) / CoilPulls)), 1f);
        /// <summary>Where the ring begins, as an angle round its middle: a little past the side he comes from, so that the gap is on that side too.</summary>
        public static float RingFrom(Tell c, float gx, float gy) => (float)Math.Atan2(gy - c.Y, gx - c.X) + 0.87f;
        /// <summary>The marked strip he comes in along: straight in from the edge (hunt), or from the edge to where the ring begins (coil).</summary>
        public (float x, float y) ComesTo(Tell c)
        {
            if (c.Kind == "coil") { float a = RingFrom(c, HomeX, HomeYNow); return (c.X + (float)Math.Cos(a) * CoilWide, c.Y + (float)Math.Sin(a) * CoilWide); } return (HomeX + (c.Side == 0 ? RunIn : c.Side == 1 ? -RunIn : 0f), HomeYNow + (c.Side == 2 ? RunIn : c.Side == 3 ? -RunIn : 0f));
        }
        void LayRing(Tell c, float now)
        {
            var (wide, laid) = Ring(c, now); float a0 = RingFrom(c, HomeX, HomeYNow), ix = c.X + (float)Math.Cos(a0) * wide, iy = c.Y + (float)Math.Sin(a0) * wide, qx = ix + (float)Math.Sin(a0) * 2.6f, qy = iy - (float)Math.Cos(a0) * 2.6f, all = 6f + CoilTurn * wide, go = ChinAt + laid * (all - ChinAt); WayN = 0;
            for (int i = 0; i <= 14; i++) { float u = i / 14f; if (u * 6f > go && i > 1) break; float v = 1f - u; Add(v * v * HomeX + 2f * v * u * qx + u * u * ix, v * v * HomeYNow + 2f * v * u * qy + u * u * iy); } float turn = Math.Max(0f, (go - 6f) / wide); int n = (int)(turn / 0.09f); for (int i = 1; i <= n; i++) { float a = a0 + i * 0.09f; Add(c.X + (float)Math.Cos(a) * wide, c.Y + (float)Math.Sin(a) * wide); }
        }
        void Coil(IList<DeckPlayer> ps, Tell c, float now)
        {
            if (c.SerpPhase < 0.5f) { var t = Prey(ps, c.Who); if (now < c.Hit - CoilLock && t != null) { c.X = Math.Max(2.5f, Math.Min(EelFightSpec.CoreW - 2.5f, t.X)); c.Y = Math.Max(3f, Math.Min(EelFightSpec.CoreH - 3f, t.Y)); } if (now < c.Hit) return; c.SerpPhase = 1f; c.Start = now; c.Hit = now + CoilLays; _touched.Clear(); _coilHp = Hp; LayRing(c, now); Events.Add(new Ev("hunts") { X = HomeX, Y = HomeYNow }); return; }
            LayRing(c, now); Touches(ps, now, false); if (c.SerpPhase < 1.5f) { if (now >= c.Hit) { c.SerpPhase = 2f; c.Start = now; c.Hit = now + CoilPulls; } return; }
            bool shot = _coilHp - Hp >= MaxHp * CoilShot; if (!shot && now < c.Hit) return; if (!shot) foreach (var p in ps) if (Stands(p) && Dist(p.X, p.Y, c.X, c.Y) < CoilTight + 0.4f) Hurt(p, SqueezeDmg, "squeeze", now); Events.Add(new Ev(shot ? "letsgo" : "squeezed") { X = c.X, Y = c.Y });
            var (hx, hy) = OnWay(0f); var (bx, by) = OnWay(0.8f); c.Kind = "hunt"; c.X = hx; c.Y = hy; c.Centre = (float)Math.Atan2(hy - by, hx - bx); c.SerpPhase = 2f; c.Start = now; Exit(c);          // off again the way a hunt ends
        }
        /// <summary>A friend's machine: lays the way from what the host has sent.</summary>
        public void Follow(float now)
        {
            var c = Cur; if (c == null || c.SerpPhase < 0.5f || c.Kind != "hunt" && c.Kind != "coil") { if (c == null || c.Kind != "hunt") WayN = 0; return; } if (c.Kind == "coil") { LayRing(c, now); return; } if (WayN == 0) { float x = c.X, y = c.Y, a = c.Centre; c.Centre = HomeX < -1f ? 0f : HomeX > EelFightSpec.CoreW + 1f ? 3.1415927f : HomeYNow < 0f ? 1.5707964f : -1.5707964f; Comes(c); c.X = x; c.Y = y; c.Centre = a; } if (c.SerpPhase < 2.5f) Tip(c.X, c.Y);
        }
    }
}
