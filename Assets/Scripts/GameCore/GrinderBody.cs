// 2026-12-10 (Yan: "could the grinder get a body similar to the eel? ... bigger ... like 30% bigger than the eel"; "having it move around in the tunnels in its arena to get the player from all angles";
// answers: the five moves come out of the eight burrow holes, the body takes half damage, a few snapshot bytes are fine; the body lying across the arena after a Cross: my call, a LOW WALL you vault).
// The Grinder's body as a PATH out of a burrow hole: the head is HeadS tiles along it, the body runs back along the same path for Length tiles, and whatever lies before the path's start is
// in the tunnel (not drawn, not hit). A path is rebuilt only when a move starts (from a hole, the hole's mouth and a goal, or hole to hole for a Cross, or out of the floor for the Burrow);
// HeadS moves toward its goal every frame. 2027-01-01 (Yan: "when he goes to a burrow besides the current one he seems smaller than when he goes to one for away"): on the way to another hole HeadS runs on past the path's end, into the rock, until all Length tiles of him have gone by; only then does the tail show, however near the next hole is. The boss unit (the head's hit box) follows the head; "Grinder Body" units along the body pass HALF of what they take on to it.
// 2027-01-01 (Yan: "this sections where he stands still with the body across the arena, i don't get them"): he no longer lies across the room as a wall; a Cross runs straight on into the far hole. Held = a player holds him on a blade, Stunned = he lies dazed (GrinderGrind.cs, or a run into rubble).
// Host-side; a client mirrors the state from the props block (NetWorld) and lays the same path. Drawn by CombatFxView.GrinderBody.cs.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class GrinderBody
    {
        public const float Length = 45f, HalfWidth = 2f, Idle = 2.5f, PullSeconds = 1.5f, BodyShare = 0.5f, ProxyGap = 2.5f, MouthOut = 2.5f;
        public const float TrainSpeed = 14f, TrainPull = 34f, TrainGain = 45f;          // the head's pace from hole to hole; once it is in, the rest of him gathers speed up to TrainPull
        public const int MaxProxies = 16, ProxyHp = 1000000;
        public const string ProxyName = "Grinder Body";
        public static readonly MutantDef ProxyDef = new MutantDef { Name = ProxyName, Tier = 5, Hp = ProxyHp, PhysDR = 0f, AnomDR = 0f, Ap = 0, Mp = 0, Ac = 10, AttackDamage = 0, Behavior = "boss", PanicThreshold = 0f };

        // ---- state (the host's truth; NetWorld sends all of it) ----
        public static bool Active, Held, Stunned, Pinned, Dead;          // (Pinned: stunned with a spike of rock through his back: the body takes blows in full)
        public static int HoleA = -1, HoleB = -1;              // the hole the path starts in / ends in (-1: none: it starts out of the floor at (FromX, FromY), or ends at (ToX, ToY))
        public static float FromX, FromY, ToX, ToY;              // tile space (y down)
        public static float HeadS, HeadGoal, HeadSpeed = 8f;
        static bool _train;     // a TRAIN: hole to hole at TrainSpeed (a Cross is the attack)
        static float _pace = TrainSpeed, _holdS, _stunFrom = -1f, _stunUntil = -1f, _thenAt = -1f, _thenGoal, _thenSpeed;
        public static float PathLen => _len;

        static readonly List<Vector2> _pts = new List<Vector2>(); static readonly List<float> _cum = new List<float>(); static float _len;
        public static readonly List<Mutant> Proxies = new List<Mutant>();

        public static void Reset()
        {
            foreach (var p in Proxies) EncounterState.Enemies.Remove(p); Proxies.Clear(); GrinderGrind.Reset();
            _pend.On = false; _train = false; Active = Stunned = Pinned = Dead = false; HoleA = HoleB = -1; HeadS = HeadGoal = 0f; _stunFrom = _stunUntil = _thenAt = -1f; _pts.Clear(); _cum.Clear(); _len = 0f; _holesFor = null;
        }

        // ---- the holes: the 'H' cells of the Labyrinth's plan, and each one's mouth (2.5 tiles out into the room, along the axis that points in) ----
        static string _holesFor; static readonly List<(int x, int y)> _holes = new List<(int, int)>();
        public static List<(int x, int y)> Holes()
        {
            if (_holesFor != TerrainMap.ZoneId) { _holesFor = TerrainMap.ZoneId; _holes.Clear(); _holes.AddRange(ExcavatorBoss.Holes()); }
            return _holes;
        }
        public static int HoleAt(int x, int y) { var hs = Holes(); for (int i = 0; i < hs.Count; i++) if (hs[i].x == x && hs[i].y == y) return i; return -1; }
        public static (float x, float y) Mouth(int i)
        {
            var hs = Holes(); if (i < 0 || i >= hs.Count) return (FromX, FromY); var (hx, hy) = (hs[i].x + 0.5f, hs[i].y + 0.5f);
            var g = TerrainMap.Landmarks?.FirstOrDefault(l => l.Name == ExcavatorBoss.Lair); if (g == null) return (hx, hy);
            float dx = g.X + 0.5f - hx, dy = g.Y + 0.5f - hy; return Mathf.Abs(dy) > Mathf.Abs(dx) ? (hx, hy + Mathf.Sign(dy) * MouthOut) : (hx + Mathf.Sign(dx) * MouthOut, hy);
        }
        static (float x, float y) HoleCentre(int i) { var hs = Holes(); return i >= 0 && i < hs.Count ? (hs[i].x + 0.5f, hs[i].y + 0.5f) : (FromX, FromY); }

        // ---- the path: a Catmull-Rom curve through its control points, sampled every 0.25 tiles (no corners: the rings never fold) ----
        static readonly List<Vector2> _ctrl = new List<Vector2>();
        public static void Rebuild()
        {
            _ctrl.Clear(); var (ax, ay) = HoleA >= 0 ? HoleCentre(HoleA) : (FromX, FromY); _ctrl.Add(new Vector2(ax, ay));
            if (HoleA >= 0) { var (mx, my) = Mouth(HoleA); _ctrl.Add(new Vector2(mx, my)); }
            if (HoleB >= 0) { var (mx, my) = Mouth(HoleB); Round(mx, my); var (bx, by) = HoleCentre(HoleB); _ctrl.Add(new Vector2(mx, my)); _ctrl.Add(new Vector2(bx, by)); }
            else
            {
                Round(ToX, ToY); var last = _ctrl[_ctrl.Count - 1]; float dx = ToX - last.x, dy = ToY - last.y, l = Mathf.Sqrt(dx * dx + dy * dy);
                if (l < 0.3f) { dx = 0f; dy = -1f; l = 1f; } _ctrl.Add(new Vector2(ToX, ToY)); _ctrl.Add(new Vector2(ToX + dx / l * 4f, ToY + dy / l * 4f));   // a little beyond the goal, so the curve ends straight
            }
            _pts.Clear(); _cum.Clear(); _len = 0f;
            for (int i = 0; i < _ctrl.Count - 1; i++)
            {
                Vector2 p0 = _ctrl[Mathf.Max(0, i - 1)], p1 = _ctrl[i], p2 = _ctrl[i + 1], p3 = _ctrl[Mathf.Min(_ctrl.Count - 1, i + 2)];
                float seg = Mathf.Sqrt((p2.x - p1.x) * (p2.x - p1.x) + (p2.y - p1.y) * (p2.y - p1.y)); int n = Mathf.Max(2, Mathf.CeilToInt(seg / 0.25f));
                for (int k = 0; k < n; k++) Add(CatRom(p0, p1, p2, p3, k / (float)n));
            }
            Add(_ctrl[_ctrl.Count - 1]);
        }
        const float Berth = 2.1f;
        /// <summary>On the way from the last point to (x, y) he bends round a standing stalagmite. One right at the end is what he runs into, or stops before.</summary>
        static void Round(float x, float y)
        {
            if (!Stalagmites.Here) return; for (int n = 0; n < 4; n++)
            {
                var a = _ctrl[_ctrl.Count - 1]; float dx = x - a.x, dy = y - a.y, l2 = Mathf.Max(0.01f, dx * dx + dy * dy), l = Mathf.Sqrt(l2), near = 1f; int hit = -1; float side = 0f; for (int i = 0; i < Stalagmites.All.Length; i++)
                {
                    ref var s = ref Stalagmites.All[i]; if (!s.Up || s.Hangs) continue; float rx = s.Cx - a.x, ry = s.Cy - a.y, k = (rx * dx + ry * dy) / l2, off = (rx * dy - ry * dx) / l; if (k * l < 1f || (1f - k) * l < 2.4f || Mathf.Abs(off) > 1.6f || k >= near) continue; near = k; hit = i; side = off;
                }
                if (hit < 0) return; ref var h = ref Stalagmites.All[hit]; float w = side >= 0f ? -1f : 1f; _ctrl.Add(new Vector2(h.Cx + w * dy / l * Berth, h.Cy - w * dx / l * Berth));
            }
        }
        static void Add(Vector2 p)
        {
            if (_pts.Count > 0) { var q = _pts[_pts.Count - 1]; _len += Mathf.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y)); }
            _pts.Add(p); _cum.Add(_len);
        }
        static Vector2 CatRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return new Vector2(0.5f * (2f * p1.x + (-p0.x + p2.x) * t + (2f * p0.x - 5f * p1.x + 4f * p2.x - p3.x) * t2 + (-p0.x + 3f * p1.x - 3f * p2.x + p3.x) * t3),
                               0.5f * (2f * p1.y + (-p0.y + p2.y) * t + (2f * p0.y - 5f * p1.y + 4f * p2.y - p3.y) * t2 + (-p0.y + 3f * p1.y - 3f * p2.y + p3.y) * t3));
        }
        /// <summary>The point s tiles along the path (tile space), clamped to its ends.</summary>
        public static Vector2 At(float s)
        {
            int n = _pts.Count; if (n == 0) return new Vector2(FromX, FromY); if (s <= 0f) return _pts[0]; if (s >= _len) return _pts[n - 1];
            int lo = 0, hi = n - 1; while (hi - lo > 1) { int mid = (lo + hi) / 2; if (_cum[mid] < s) lo = mid; else hi = mid; }
            float k = (s - _cum[lo]) / Mathf.Max(1e-5f, _cum[hi] - _cum[lo]); return new Vector2(_pts[lo].x + (_pts[hi].x - _pts[lo].x) * k, _pts[lo].y + (_pts[hi].y - _pts[lo].y) * k);
        }
        /// <summary>Where the drawn and hittable body starts (the rest is in the tunnel he comes out of, or his tail is past).</summary>
        public static float VisibleFrom => Mathf.Max(0f, HeadS - Length);
        static float EndCap => _len;

        // ---- moves (the host calls these from ExcavatorBoss) ----
        /// <summary>Out of hole i (its head comes up out of the hole and stops `out` tiles past the mouth, looking at (gx, gy)).</summary>
        public static void Emerge(int i, float gx, float gy, float outTiles, float speed = 9f)
        {
            Active = true; _train = false; HoleA = i; HoleB = -1; var (mx, my) = Mouth(i);
            if (i < 0) { (mx, my) = (FromX, FromY); }
            float dx = gx - mx, dy = gy - my, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.5f) { dx = 0f; dy = 1f; l = 1f; }
            ToX = mx + dx / l * 14f; ToY = my + dy / l * 14f; Rebuild();
            HeadS = 0f; HeadGoal = Mathf.Min(_len, (i >= 0 ? MouthOut : 0f) + outTiles); HeadSpeed = speed; _thenAt = -1f;
        }
        // 2026-12-11 (Yan's playtest: the worm "teleports around ... just disappears sometimes"): a change of hole is no longer instant. The head first goes back down the hole
        // it is in (0.25 s), then comes up out of the new one (fast); what the next move asks of the body meanwhile (Aim, Go) waits and is done as soon as it is up.
        struct Pend { public bool On; public int Hole; public float Gx, Gy, Out; public bool Aim; public float Ax, Ay, AHead, ASpeed; public bool Go; public float GS, GSpeed, GAfter, GThen, GThenSpeed; }
        static Pend _pend;
        /// <summary>The hole the body is in, or is about to come up out of.</summary>
        public static int CurrentHole => _pend.On ? _pend.Hole : HoleA;
        public static bool Changing => _pend.On;
        /// <summary>Out and waiting between moves: the view lets the head and neck weave (it should never look frozen).</summary>
        public static bool Idling => Active && !Dead && !Held && !Stunned && !_pend.On && _thenAt < 0f && Mathf.Abs(HeadS - HeadGoal) < 0.01f && HeadS > 1f;
        /// <summary>To hole i: straight up if the head is down, else down first and up after.</summary>
        public static void MoveTo(int i, float gx, float gy, float outTiles)
        {
            if (!Out || Dead) { _pend.On = false; Emerge(i, gx, gy, outTiles, 16f); return; }
            _thenAt = -1f; HoleB = -1;
            _pend = new Pend { On = true, Hole = i, Gx = gx, Gy = gy, Out = outTiles }; HeadGoal = 0f; HeadSpeed = Mathf.Max(10f, HeadS / 0.25f);
        }
        static void Arrive()
        {
            var q = _pend; _pend.On = false; Emerge(q.Hole, q.Gx, q.Gy, q.Out, 16f);
            if (q.Aim) Aim(q.Ax, q.Ay, q.AHead, Mathf.Max(q.ASpeed, 16f));
            if (q.Go) Go(q.GS, q.GSpeed, q.GAfter, q.GThen, q.GThenSpeed);
        }
        /// <summary>Re-aim from the current hole toward (gx, gy) with the head `along` tiles out (the path is rebuilt; the head jumps to the same distance on the new path).</summary>
        public static void Aim(float gx, float gy, float headTo, float speed)
        {
            if (_pend.On) { _pend.Aim = true; _pend.Ax = gx; _pend.Ay = gy; _pend.AHead = headTo; _pend.ASpeed = speed; return; }
            float keep = HeadS; var (mx, my) = HoleA >= 0 ? Mouth(HoleA) : (FromX, FromY); float dx = gx - mx, dy = gy - my, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.5f) return;
            HoleB = -1; ToX = gx; ToY = gy; Rebuild(); HeadS = Mathf.Min(keep, _len); HeadGoal = Mathf.Min(_len, headTo); HeadSpeed = speed;
        }
        /// <summary>Hole A to hole B (or, with no holes, along the lane to (ex, ey)): the head runs it in `seconds`, and into hole B all of him runs on after it.</summary>
        public static void Cross(int a, int b, float sx, float sy, float ex, float ey, float seconds)
        {
            _pend.On = false; _train = false; Active = true; HoleA = a; HoleB = b; if (a < 0) { FromX = sx; FromY = sy; } ToX = ex; ToY = ey; Rebuild();
            HeadS = a >= 0 ? MouthOut : 0f; HeadSpeed = _pace = Mathf.Max(6f, (_len - HeadS) / Mathf.Max(0.1f, seconds)); HeadGoal = b >= 0 ? _len + Length : _len; _thenAt = -1f;
        }
        /// <summary>2026-12-21 (Yan: "like a train on tracks in between the holes"): from where it is out of hole a, the head runs the track mouth to mouth into hole b and the body streams after it;
        /// Tick pulls the tail through and the head comes up in b. Returns the seconds the whole shift takes.</summary>
        public static float Shift(int a, int b)
        {
            float keep = HeadS; Cross(a, b, 0f, 0f, 0f, 0f, 1f); _train = true; HeadS = Mathf.Min(keep > 0.1f ? keep : HeadS, _len); HeadSpeed = _pace = TrainSpeed;
            float gain = (TrainPull - TrainSpeed) / TrainGain, gone = (TrainSpeed + TrainPull) * 0.5f * gain; return (_len - HeadS) / TrainSpeed + gain + (Length - gone) / TrainPull;
        }
        public static bool Shifting => Active && _train && HoleB >= 0;
        /// <summary>Up out of the floor at (x, y) (the Burrow): the body rears `height` tiles up the screen out of a hole in the ground.</summary>
        public static void FromFloor(float x, float y, float height)
        {
            _pend.On = false; Active = true; HoleA = -1; HoleB = -1; FromX = x; FromY = y; ToX = x; ToY = y - height; Rebuild();
            HeadS = 0f; HeadGoal = height; HeadSpeed = 14f; _thenAt = -1f;
        }
        /// <summary>The head goes to s (tiles along the path) at `speed`, and later (after `after` seconds) to `then`.</summary>
        public static void Go(float s, float speed, float after = -1f, float then = 0f, float thenSpeed = 8f)
        {
            if (_pend.On) { _pend.Go = true; _pend.GS = s; _pend.GSpeed = speed; _pend.GAfter = after; _pend.GThen = then; _pend.GThenSpeed = thenSpeed; return; }
            HeadGoal = Mathf.Clamp(s, 0f, _len); HeadSpeed = speed; if (after >= 0f) { _thenAt = Time.time + after; _thenGoal = then; _thenSpeed = thenSpeed; } else _thenAt = -1f;
        }
        /// <summary>He is stopped with his mouth s tiles along (Held): what he was doing waits.</summary>
        public static void StopAt(float s) { _holdS = Mathf.Clamp(s, 0f, _len); }
        /// <summary>He drops where he is and lies dazed, from `after` seconds from now; then he goes on with what he was doing.</summary>
        public static void Stun(float seconds, float after = 0f) { _stunFrom = Time.time + after; _stunUntil = _stunFrom + seconds; if (after <= 0f) _holdS = HeadS; else _holdS = _len; }
        public static void Pin(float seconds) { Stun(seconds); Pinned = true; }
        /// <summary>Does any part of him that is out lie within r of this line?</summary>
        public static bool Under(float ax, float ay, float bx, float by, float r) { float to = Mathf.Min(HeadS, _len); for (float s = VisibleFrom; s <= to; s += 0.5f) { var q = At(s); if (Hazards.SegDist(q.x, q.y, ax, ay, bx, by) < r) return true; } return false; }
        /// <summary>How far along him the place nearest to (x, y) is, no nearer to his lip than `back`.</summary>
        public static float Nearest(float x, float y, float back) { float best = Mathf.Max(VisibleFrom, Mathf.Min(HeadS, _len) - back), bd = 1e9f, to = best; for (float s = VisibleFrom; s <= to; s += 0.25f) { var q = At(s); float d = (q.x - x) * (q.x - x) + (q.y - y) * (q.y - y); if (d < bd) { bd = d; best = s; } } return best; }
        public static Vector2 Head => At(HeadS);
        public static bool Out => Active && HeadS > (HoleA >= 0 ? 0.6f : 0.2f);
        /// <summary>How far along the path a tile-space point lies (the nearest sample), for a lane that stops at rubble.</summary>
        public static float SAt(float x, float y)
        {
            float best = 1e9f, s = 0f; for (int i = 0; i < _pts.Count; i++) { float dx = _pts[i].x - x, dy = _pts[i].y - y, d = dx * dx + dy * dy; if (d < best) { best = d; s = _cum[i]; } } return s;
        }

        // ---- every frame (host) ----
        public static void Tick(Boss.Fight f, float dt)
        {
            if (!Active || f == null) return; float now = Time.time;
            if (!Dead)
            {
                Stunned = now >= _stunFrom && now < _stunUntil; Pinned &= Stunned; if (Held || Stunned) { if (_thenAt >= 0f) _thenAt += dt; HeadS = Mathf.MoveTowards(HeadS, _holdS, 30f * dt); }
                else
                {
                    if (_thenAt >= 0f && now >= _thenAt) { _thenAt = -1f; HeadGoal = Mathf.Clamp(_thenGoal, 0f, _len); HeadSpeed = _thenSpeed; }
                    if (HoleB >= 0 && HeadGoal > _len) HeadSpeed = HeadS < _len ? _pace : Mathf.Min(TrainPull, HeadSpeed + TrainGain * dt);
                    HeadS = Mathf.MoveTowards(HeadS, HeadGoal, HeadSpeed * dt);
                }
                if (_pend.On && HeadS <= 0.01f) Arrive();
                if (HoleB >= 0 && HeadS >= _len + Length - 0.05f)
                {   // pulled all the way through: it now lives in hole B, its head comes back out there
                    int b = HoleB; var ts = Player.All.Where(q => q.IsAlive()).ToList(); var (px, py) = ts.Count > 0 ? Ballistics.Pos(ts[0]) : (FromX, FromY);
                    var hs = Holes(); if (b < hs.Count) { f.Unit.X = hs[b].x; f.Unit.Y = hs[b].y; } Emerge(b, px, py, Idle, 6f);
                }
            }
            PlaceUnit(f); SyncProxies(f);
        }

        /// <summary>The boss unit (its hit box, its bar) rides the head; in a hole it waits at the hole.</summary>
        static void PlaceUnit(Boss.Fight f)
        {
            var h = f.Unit; Vector2 p;
            if (Out) p = Head; else { var hs = Holes(); int i = HoleA; if (i >= 0 && i < hs.Count) p = new Vector2(hs[i].x + 0.5f, hs[i].y + 0.5f); else p = At(0f); }
            int tx = Mathf.FloorToInt(p.x), ty = Mathf.FloorToInt(p.y); h.X = tx; h.Y = ty; Rt.SetOffset(h, p.x - tx - 0.5f, p.y - ty - 0.5f);
        }

        // ---- the body's hit boxes: units every ProxyGap tiles along what is out (not the last 2 tiles behind the head: that is the head's); half of what they take goes to the boss ----
        static void SyncProxies(Boss.Fight f)
        {
            float from = VisibleFrom, to = Mathf.Min(HeadS, EndCap) - 2f; int want = Dead ? 0 : Mathf.Clamp(Mathf.FloorToInt((to - from) / ProxyGap) + 1, 0, MaxProxies);
            if (to <= from) want = 0;
            while (Proxies.Count < want) { var u = new Mutant(ProxyName, f.Unit.X, f.Unit.Y, ProxyDef) { Hp = ProxyHp, MaxHp = ProxyHp, IsAggroed = true }; Proxies.Add(u); }
            for (int i = 0; i < Proxies.Count; i++)
            {
                var u = Proxies[i]; int lost = ProxyHp - u.Hp;
                if (lost > 0 && !f.Finished && f.Unit.IsAlive()) { int pass = Mathf.Max(1, Mathf.RoundToInt(lost * (Pinned ? 1f : BodyShare))); f.Unit.Hp = Mathf.Max(0, f.Unit.Hp - pass); }
                u.Hp = ProxyHp;
                bool on = i < want; bool inList = EncounterState.Enemies.Contains(u);
                if (!on) { if (inList) EncounterState.Enemies.Remove(u); continue; }
                var p = At(to - i * ProxyGap); int tx = Mathf.FloorToInt(p.x), ty = Mathf.FloorToInt(p.y); u.X = tx; u.Y = ty; Rt.SetOffset(u, p.x - tx - 0.5f, p.y - ty - 0.5f);
                if (!inList) EncounterState.Enemies.Add(u);
            }
        }
        public static bool IsProxy(ICombatant u) => u is Mutant m && m.Name == ProxyName;

        /// <summary>The fight is over: the body stays where it fell, no more hit boxes.</summary>
        public static void Die() { Dead = true; Stunned = Pinned = false; GrinderGrind.Reset(); foreach (var p in Proxies) EncounterState.Enemies.Remove(p); Proxies.Clear(); }

        // ---- co-op: the props block carries the state (13 bytes while it is active, 14 while a player holds him, 1 when not); the client lays the same path ----
        public static void Write(BinaryWriter w)
        {
            if (!Active) { w.Write((byte)0); return; }
            w.Write((byte)(1 | (Dead ? 4 : 0) | (LiveGrinder.On ? 8 : 0) | (Held ? 16 : 0) | (Stunned ? 32 : 0) | (Pinned ? 64 : 0))); w.Write((sbyte)HoleA); w.Write((sbyte)HoleB);
            w.Write(Q(FromX)); w.Write(Q(FromY)); w.Write(Q(ToX)); w.Write(Q(ToY)); w.Write(Q(HeadS)); if (Held) w.Write((byte)(Mathf.Clamp01(GrinderGrind.Grip) * 255f));
        }
        static short Q(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 16f), short.MinValue, short.MaxValue);
        public sealed class NetIn { public bool Active, Held, Stunned, Pinned, Dead, Live; public int A, B; public float Fx, Fy, Tx, Ty, Head, Grip; }
        public static NetIn Read(BinaryReader r)
        {
            int flags = r.ReadByte(); if ((flags & 1) == 0) return new NetIn();
            return new NetIn { Active = true, Held = (flags & 16) != 0, Stunned = (flags & 32) != 0, Pinned = (flags & 64) != 0, Dead = (flags & 4) != 0, Live = (flags & 8) != 0, A = r.ReadSByte(), B = r.ReadSByte(), Fx = r.ReadInt16() / 16f, Fy = r.ReadInt16() / 16f, Tx = r.ReadInt16() / 16f, Ty = r.ReadInt16() / 16f, Head = r.ReadInt16() / 16f, Grip = (flags & 16) != 0 ? r.ReadByte() / 255f : 0f };
        }
        /// <summary>On a client: take the host's state; the path is rebuilt only when it changed.</summary>
        public static void Apply(NetIn o)
        {
            if (o == null) return;
            if (!o.Active) { Active = Held = Stunned = false; return; }
            LiveGrinder.On = o.Live; bool newPath = !Active || o.A != HoleA || o.B != HoleB || Mathf.Abs(o.Fx - FromX) > 0.05f || Mathf.Abs(o.Fy - FromY) > 0.05f || Mathf.Abs(o.Tx - ToX) > 0.05f || Mathf.Abs(o.Ty - ToY) > 0.05f;
            Active = true; Dead = o.Dead; HoleA = o.A; HoleB = o.B; FromX = o.Fx; FromY = o.Fy; ToX = o.Tx; ToY = o.Ty; if (newPath) Rebuild();
            HeadS = HeadGoal = o.Head;
            Held = o.Held; Stunned = o.Stunned; Pinned = o.Pinned; GrinderGrind.Grip = o.Grip; if (GrinderGrind.Holder() is Player q) GrinderGrind.Guard(q);
        }
    }
}
