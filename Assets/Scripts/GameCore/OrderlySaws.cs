// 2026-12-31 (Yan: "purely physical with no ranged"; "start on the orderly's saw attacks"): what the live Orderly does to you. Every hit is one of his two saws or his weight, every blow is a chain of legs like the rest of his way (OrderlyRoach.cs), so a friend's machine shows the same:
//  PASS     stops, flings both saws open, runs through where you stand and on. A table in the way stops him. Can be parried.
//  COMBO    up close, 2 to 4 cuts from alternate sides, each with a short lunge. Can be parried, each cut by itself.
//  LEAP     from a wall, both saws first, onto your place. They stick in the floor: an opening.
//  SWOOP    over the room on his wings, low along a line through you.
//  RAIL     one saw in the floor, wall to wall, through the tables. It sticks in the wall: the long opening.
// The mark on the floor (tint "bone", the Elder Gaunt's crumbs) is the hazard itself: what is marked is what hurts, and he is drawn in the middle of it. He goes for one player at a time and changes to another after every blow. The host decides.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class OrderlyRoach
    {
        public const byte Pass = 1, Combo = 2, Leap = 3, Swoop = 4, Rail = 5, Reel = 9;          // Leg.Hole of a Wind, Rush, Coil, Drop, Fly, Stuck; for a Cut: which one it is
        public const float PassSpeed = 14f, RailSpeed = 15f, SwoopSpeed = 10.5f, CutLong = 0.52f, CutHits = 0.26f, CutReach = 2.5f, Tips = 1.4f, CutHalf = 70f, LeapHalf = 1.5f;
        static readonly string[] Told = { "", "The saw takes you as it passes", "The saw cuts you", "It comes down on you", "It cuts you from above", "The saw runs through you" };
        static readonly List<byte> _bag = new List<byte>(); static readonly List<Player> _who = new List<Player>(); static int _turn, _chained; static float _nextBlow, _stopX, _stopY; static int _landed; static Player _prey; static Hazard _mark; static bool _struck, _blow; static Mutant _me; static byte _lastBlow;
        static int Phase => OrderlyFrame.Shown?.Phase ?? 0;
        static void Fresh(float now) { _bag.Clear(); _nextBlow = now + 2.5f; _chained = 0; _prey = null; _mark = null; _struck = _blow = false; _lastBlow = 0; }

        static byte Draw()
        {
            if (_bag.Count == 0) { _bag.Add(Pass); _bag.Add(Combo); _bag.Add(Rail); if (Phase >= 1) _bag.Add(Leap); if (Phase >= 2) { _bag.Add(Swoop); _bag.Add(Combo); } for (int i = _bag.Count - 1; i > 0; i--) { int k = (int)(Rnd() * 0.999f * (i + 1)); (_bag[i], _bag[k]) = (_bag[k], _bag[i]); } }
            int at = 0; if (_bag[0] == _lastBlow && _bag.Count > 1) at = 1; byte b = _bag[at]; _bag.RemoveAt(at); return b;
        }
        /// <summary>The next blow, if it is time and he can get where it starts: false = he only runs about.</summary>
        static bool Blow(float now)
        {
            if (now < _nextBlow) return false; Hazards.Standing(_who); if (_who.Count == 0) return false; _prey = _who[_turn++ % _who.Count]; var (px, py) = Ballistics.Pos(_prey); for (int go = 0; go < 3; go++) { byte b = Draw(); if (!Setup(b, px, py)) continue; _lastBlow = b; return true; } return false;
        }
        static bool Setup(byte b, float px, float py)
        {
            if (b == Leap) return Climb(px, py, true); float near = b == Combo ? 2.1f : b == Rail ? 6f : 5f, far = b == Combo ? 2.5f : b == Rail ? 10f : 8f; var (x, y) = Last();
            for (int k = 0; k < 24; k++)
            {
                float a = k == 0 ? Mathf.Atan2(y - py, x - px) : Rnd(0f, 6.283f), r = Rnd(near, far), bx = px + Mathf.Cos(a) * r, by = py + Mathf.Sin(a) * r; if (!Inside(bx, by) || !Clear(x, y, bx, by) || Seen(bx, by) && k < 12) continue; if (b != Combo) { float len = Lane(bx, by, px - bx, py - by, b, out _); if (len < r + 1.5f) continue; }
                if (Far(x, y, bx, by) > 0.4f) RunTo(bx, by); if (b == Swoop) { Add(Way.Coil, px, py, 0f, 0.8f, 0, Swoop); return true; } Add(Way.Wind, px, py, 0f, b == Rail ? 1.05f : b == Combo ? 0.85f : 0.8f, 0, b); return true;
            }
            return false;
        }
        /// <summary>From half his health on he keeps out of the light: is this place in somebody's look (and lamp)?</summary>
        static bool Seen(float x, float y)
        {
            if (Phase < 2) return false; for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (!p.IsAlive()) continue; var (px, py) = Ballistics.Pos(p); float a = Mathf.Atan2(y - py, x - px) * Mathf.Rad2Deg; if (Mathf.Abs(Mathf.DeltaAngle(a, Look(p))) < 38f) return true; } return false;
        }
        /// <summary>How far he gets that way before something stops him. The rail saw goes through what stands on the floor; the pass and the swoop end on a tile he can stand on.</summary>
        static float Lane(float x, float y, float dx, float dy, byte b, out bool wall)
        {
            float d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), most = b == Rail ? 26f : d + 4.5f, len = 0f; dx /= d; dy /= d; wall = false; for (; len < most; len += 0.2f)
            {
                float ax = x + dx * len, ay = y + dy * len; int tx = Mathf.FloorToInt(ax), ty = Mathf.FloorToInt(ay); var t = TerrainMap.GetTile(tx, ty); bool hard = t == null || t.Type == TileType.Solid || t.Type == TileType.Door || t.Type == TileType.HardCover && BrainBoss.CoverHp(t.Look) <= 0 || ax < _x0 + 0.2f || ay < _y0 + 0.2f || ax > _x1 - 0.2f || ay > _y1 - 0.2f; if (hard) { wall = true; break; } if (b == Pass && BrainBoss.CoverHp(t.Look) > 0) break;
            }
            len -= wall && b == Rail ? 1.0f : 0.8f; if (b == Rail && wall) return len; for (; len > 1f; len -= 0.2f) if (TerrainMap.CanEnterTile(Mathf.FloorToInt(x + dx * len), Mathf.FloorToInt(y + dy * len))) break; return len;
        }

        // ---- the blows, leg by leg (the host) ----
        /// <summary>He starts to wind up: what he will hit is marked, and follows you until just before he goes.</summary>
        static void Marked(float now)
        {
            byte b = Now.Hole; float end = Now.Born + Now.Long; _struck = false; if (Now.Kind == Way.Cut) return; if (Now.Kind == Way.Wind && b == Combo) { _mark = Hazards.Add(HazardShape.Cone, "saw", "bone", now, end + CutHits - now, 0.05f, 0, Def); _mark.Span = CutHalf * 2f; _mark.R = CutReach; Aim(now); return; }
            if (b == Leap) { _mark = Hazards.Add(HazardShape.Disc, "leap", "bone", now, end + DropFor(Now.Ax, Now.Ay, Now.Bx, Now.By) - now, 0.12f, 38, Def); _mark.R = LeapHalf; } else { _mark = Hazards.Add(HazardShape.Line, b == Rail ? "rail" : "saw", "bone", now, end - now, 1f, b == Rail ? 40 : 30, Def); _mark.Width = b == Rail ? 2.4f : 2.8f; _mark.Sweep = 1.8f; }
            _mark.Once = true; _mark.Hit = Hit; Aim(now);
        }
        static float Look(Player p) { var at = Rt.Of(p).AimAt; if (!at.HasValue) return float.NaN; var (px, py) = Ballistics.Pos(p); return Mathf.Atan2(at.Value.y - py, at.Value.x - px) * Mathf.Rad2Deg; }
        static object Def => OrderlyFrame.Def;
        static float DropFor(float ax, float ay, float bx, float by) => 0.40f + 0.03f * Far(ax, ay, bx, by);
        static void Aim(float now)
        {
            if (_mark == null) return; float end = Now.Born + Now.Long; byte b = Now.Hole; if (_prey != null && now < end - (b == Combo ? 0.12f : b == Leap ? 0.12f : Hazards.AimLock)) { var (px, py) = Ballistics.Pos(_prey); if (b == Leap) { float d = Far(Now.Ax, Now.Ay, px, py), k = d > 13f ? 13f / d : 1f; px = Mathf.Clamp(Now.Ax + (px - Now.Ax) * k, _x0 + 1f, _x1 - 1f); py = Mathf.Clamp(Now.Ay + (py - Now.Ay) * k, _y0 + 1f, _y1 - 1f); if (!TerrainMap.CanEnterTile(Mathf.FloorToInt(px), Mathf.FloorToInt(py))) { px = Now.Bx; py = Now.By; } } Now.Bx = px; Now.By = py; }
            var m = _mark; float dx = Now.Bx - Now.Ax, dy = Now.By - Now.Ay; m.Ax = Now.Ax; m.Ay = Now.Ay; if (b == Combo) { m.Angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg; return; } if (b == Leap) { m.Ax = Now.Bx; m.Ay = Now.By; m.TautAt = end + DropFor(Now.Ax, Now.Ay, Now.Bx, Now.By); m.SlackAt = m.TautAt + 0.12f; m.GoneAt = m.SlackAt + 0.1f; return; }
            float len = Mathf.Max(0.5f, Lane(Now.Ax, Now.Ay, dx, dy, b, out _)), far = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= far; dy /= far; _stopX = Now.Ax + dx * len; _stopY = Now.Ay + dy * len; float tip = 0f; for (; tip < Tips; tip += 0.2f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(_stopX + dx * (tip + 0.2f)), Mathf.FloorToInt(_stopY + dy * (tip + 0.2f))); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; } len += tip; m.Bx = Now.Ax + dx * len; m.By = Now.Ay + dy * len; m.TautAt = end; m.SlackAt = end + len / SpeedOf(b);          // (the saws reach on past the place he stops at: so does the mark) m.GoneAt = m.SlackAt + 0.1f;
        }
        static float SpeedOf(byte b) => b == Pass ? PassSpeed : b == Rail ? RailSpeed : SwoopSpeed;
        /// <summary>The wind-up is over: the blow goes where the mark lies now.</summary>
        static void Loose()
        {
            byte b = Now.Hole; float dx = Now.Bx - Now.Ax, dy = Now.By - Now.Ay, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); int ph = Phase; if (b == Combo) { int n = ph >= 3 ? 4 : ph >= 2 ? 3 : 2; _landed = 0; for (int i = 0; i < n; i++) CutLeg(i, Now.Bx, Now.By); Stuck(Combo, 0.55f, 0f, 0f); return; }
            if (b == Leap) { float sec = DropFor(Now.Ax, Now.Ay, Now.Bx, Now.By); Add(Way.Drop, Now.Bx, Now.By, 0f, sec, Now.Side, Leap); Stuck(Leap, ph >= 3 ? 1.3f : 1.9f, dx / d, dy / d); return; }
            bool wall = false; if (b == Rail) Lane(Now.Ax, Now.Ay, dx, dy, b, out wall); float sx = _stopX, sy = _stopY, len = Far(Now.Ax, Now.Ay, sx, sy); if (b == Swoop) { Add(Way.Fly, sx, sy, 0f, len / SwoopSpeed, 0, Swoop); Land(1.2f, 0.6f); return; }
            Add(Way.Rush, sx, sy, 0f, len / SpeedOf(b), 0, b); if (b == Rail && wall) Stuck(Rail, ph >= 3 ? 2.2f : 3.0f, dx / d, dy / d); else Land(0.9f, 0.45f);
        }
        static void CutLeg(int i, float px, float py) { var (x, y) = Last(); float d = Far(x, y, px, py), go = Mathf.Clamp(d - 1.9f, 0.08f, 0.85f), bx = x + (px - x) / Mathf.Max(0.1f, d) * go, by = y + (py - y) / Mathf.Max(0.1f, d) * go; if (!Inside(bx, by) || !TerrainMap.CanEnterTile(Mathf.FloorToInt(bx), Mathf.FloorToInt(by))) { bx = x + (px - x) * 0.02f; by = y + (py - y) * 0.02f; } Add(Way.Cut, bx, by, 0f, CutLong, 0, i); }
        /// <summary>He hangs on his own saw, or gets his breath: he can be shot and cannot strike. B only says which way he looks.</summary>
        static void Stuck(byte why, float seconds, float dx, float dy) { var (x, y) = Last(); Add(Way.Stuck, x + dx * 0.05f, y + dy * 0.05f, 0f, seconds, 0, why); }

        /// <summary>Once a frame while a blow is on (the host): the aim, the moment a cut lands, the tables the rail saw meets.</summary>
        static void Blows(float now)
        {
            if (Now.Kind == Way.Wind || Now.Kind == Way.Coil && Now.Hole >= Pass && Now.Hole <= Rail) { if (_mark == null) Marked(now); else Aim(now); return; }
            if (Now.Kind != Way.Cut || _struck || now < Now.Born + CutHits) return; _struck = true; var (hx, hy, _) = At(now); float way = Mathf.Atan2(Now.By - Now.Ay, Now.Bx - Now.Ax) * Mathf.Rad2Deg; Hazards.Standing(_who);
            for (int i = 0; i < _who.Count; i++) { var p = _who[i]; if (Rt.Untouchable(p)) continue; var (px, py) = Ballistics.Pos(p); float d = Far(hx, hy, px, py); if (d > CutReach + Hazards.HalfFoot || d > 0.6f && Mathf.Abs(Mathf.DeltaAngle(way, Mathf.Atan2(py - hy, px - hx) * Mathf.Rad2Deg)) > CutHalf) continue; int was = p.Hp; Strike(p, 22, Combo, true); if (Now.Kind != Way.Cut) return; if (p.Hp < was && ++_landed >= 2) { Next.Clear(); Stuck(Combo, 0.8f, 0f, 0f); return; } }          // (two that land are enough: he draws back)
            if (_prey != null && Next.Count > 0 && Next[0].Kind == Way.Cut) { var (px, py) = Ballistics.Pos(_prey); int n = 0; while (Next.Count > 0 && Next[0].Kind == Way.Cut) { Next.RemoveAt(0); n++; } int first = Now.Hole + 1; float over = Next.Count > 0 ? Next[0].Long : 0.5f; Next.Clear(); for (int i = 0; i < n; i++) CutLeg(first + i, px, py); Stuck(Combo, over, 0f, 0f); }          // (every cut is aimed anew once the one before has fallen)
        }
        /// <summary>What stands in the rail saw's lane goes to pieces as he meets it (every machine, from the leg alone).</summary>
        static void Tables(float now)
        {
            if (Now.Kind != Way.Rush || Now.Hole != Rail) return; float len = Far(Now.Ax, Now.Ay, Now.Bx, Now.By), to = len * K(now) + 0.6f, cx = (Now.Bx - Now.Ax) / Mathf.Max(0.01f, len), cy = (Now.By - Now.Ay) / Mathf.Max(0.01f, len); for (float d = 0f; d <= to; d += 0.4f) for (int s = -1; s <= 1; s++) { int tx = Mathf.FloorToInt(Now.Ax + cx * d - cy * s * 0.7f), ty = Mathf.FloorToInt(Now.Ay + cy * d + cx * s * 0.7f); var t = TerrainMap.GetTile(tx, ty); if (t != null && BrainBoss.CoverHp(t.Look) > 0) BulletKit.Break(tx, ty, t.Look); }
        }
        static void Hit(Hazard h, Player p) { byte b = h.Kind == "rail" ? Rail : h.Kind == "leap" ? Leap : Now.Kind == Way.Fly ? Swoop : Pass; Strike(p, h.Damage, b, b == Pass); }
        static void Strike(Player p, int dmg, byte b, bool parry)
        {
            if (parry && _me != null) { var r = Parry.Try(p, _me); if (r == Parry.Result.Perfect) { Reels(); return; } if (r != Parry.Result.None) return; }
            EelArena.Hurt(p, dmg, Told[b], "Phys"); p.StatusEffects.Bleeding = true; Boss.HitStop(0.05f); var (px, py) = Ballistics.Pos(p); float dx = Now.Bx - Now.Ax, dy = Now.By - Now.Ay, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), push = b == Combo ? 0.5f : 1.6f; if (b == Leap) { dx = px - Now.Bx; dy = py - Now.By; d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); } Rt.Shove(p, dx / d * push, dy / d * push); if (b != Combo) Rt.Knockdown(p, 0.6f);
        }
        /// <summary>Turned aside at the last instant: his blow is over and he reels.</summary>
        static void Reels() { float now = Time.time; var (x, y, _) = At(now); float dx = Now.Bx - Now.Ax, dy = Now.By - Now.Ay; Hazards.ClearOwner(Def); _mark = null; _blow = true; Next.Clear(); Now = new Leg { Kind = Way.Stuck, Ax = x, Ay = y, Bx = x + dx * 0.02f, By = y + dy * 0.02f, Born = now, Long = 1.7f, Hole = Reel }; }
        /// <summary>His blow is over: how long until the next. In his last quarter he chains two.</summary>
        static void Rested(float now) { _mark = null; _blow = false; int ph = Phase; if (ph >= 3 && _chained == 0) { _chained = 1; _nextBlow = now; return; } _chained = 0; _nextBlow = now + (ph >= 3 ? 1.6f : ph == 2 ? 2.0f : ph == 1 ? 2.6f : 3.2f); }
    }
}
