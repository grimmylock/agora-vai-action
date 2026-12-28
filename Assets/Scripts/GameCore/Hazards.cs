// THE HAZARD KIT (2026-12-07, BOSS_HAZARD_REWORK.md section 2): what every semi-bullet-hell mutant boss is made of. The boss's sprite is only a big, readable set piece; the danger is drawn and tested in code, so it is always exact.
// One grammar for every fight (the player learns it once):  PALE / DASHED = coming (telegraph)  ->  BRIGHT / SOLID = hurts (danger)  ->  GREY / LIMP = harmless (recovery).  A dive passes through a bright one (Rt.Untouchable).
// No hit without a tell: Add() never lets a telegraph be shorter than MinTele (0.6 s); the default is 0.9 s. A hazard expires on its own (the Weaver's cuttable cords are her own verb: WeaverBoss keeps its Thread class).
// Shapes: LINE (a lane or a beam: a capsule round A-B, Width wide), DISC (centre A, radius R), RING (centre A, radius R, Width thick), CONE (apex A, aimed at Angle degrees, Span wide, reach R).
// A hazard may move (Upd runs every frame on the host with the clock) and does its damage through Hit (default BrainBoss.Hurt: Damage, reduced by anomaly resistance; a boss passes its own, e.g. a weapon blow).
// SWEEP (a LINE): hurts only at a front that runs down it (the Elder Gaunt's Bone Rake and charge); the warning still shows the whole lane.
// Per boss colour: Tint is a key (Tints below, the view maps it to a colour); the shapes are shared. Colours are placeholders until Yan picks them.
// Co-op: the HOST ticks and hurts (Player.All, every body it knows); a client only draws the mirror NetWorld.WriteHazards/ApplyHazards fills (cap NetCap). Pure logic, no Unity types except Time/Player,
// so the harness can run FairnessProbe over any pattern (the idea of EelDodge made generic).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public enum HazardShape { Line = 0, Disc = 1, Ring = 2, Cone = 3 }

    public sealed class Hazard
    {
        public HazardShape Shape; public string Kind = "", Tint = "acid"; public object Owner;
        public float Ax, Ay, Bx, By;            // LINE: both ends. DISC/RING/CONE: A is the centre / apex.
        public float R, Width = 0.8f;           // DISC/RING/CONE: radius / reach. LINE/RING: how wide (full width) it is.
        public float Angle, Span;               // CONE: the aimed direction and the opening, in degrees (tile space, y down: Atan2(dy, dx))
        public float Born, TautAt, SlackAt, GoneAt;   // telegraph runs Born..TautAt, danger TautAt..SlackAt, recovery SlackAt..GoneAt
        public int Damage; public bool Once; public float Slow;       // Once: hurts a body one time only. Slow: x for this long after a touch (0 = none)
        public System.Action<Hazard, float> Upd; public System.Action<Hazard, Player> Hit;
        public readonly Dictionary<Player, float> HitAt = new Dictionary<Player, float>();
        public readonly Dictionary<Mutant, float> HoundHitAt = new Dictionary<Mutant, float>();   // 2026-12-20: hounds caught in it (Hound.TakeBlow)
        public float Sweep;                     // LINE, > 0 (2026-12-22): it hurts only at a front this long that runs from A to B over the danger window (shards bursting up along a lane, a body charging down it)
        /// <summary>How far along the lane the front is at `now` (tiles from A).</summary>
        public float FrontAt(float now) { float dx = Bx - Ax, dy = By - Ay; return Mathf.Sqrt(dx * dx + dy * dy) * Mathf.Clamp01((now - TautAt) / Mathf.Max(0.01f, SlackAt - TautAt)); }
        public bool SweepMisses(float px, float py, float foot, float now)
        {
            if (Sweep <= 0f) return false; float dx = Bx - Ax, dy = By - Ay, len = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), along = ((px - Ax) * dx + (py - Ay) * dy) / len, f = FrontAt(now);
            return along > f + foot || along < f - Sweep - foot;
        }
        public bool Sight;                      // host-only: needs a clear line from A to the body (a wall or pillar between = safe); set by bosses whose blow starts at their own body
        public bool Snapped;                    // the "it just went bright" effect has played
        public string Say = "You are caught";
        public string StateAt(float now) => now < TautAt ? "telegraph" : now < SlackAt ? "danger" : "recovery";
        public bool Harmless => Damage <= 0 && Hit == null;     // a marker (a lane the Prowlers will use): drawn, never hurts
    }

    public static class Hazards
    {
        public const float MinTele = 0.6f, DefaultTele = 0.9f, Recovery = 0.8f, Lockout = 0.6f, HalfFoot = 0.3f;
        /// <summary>A tracking telegraph (a beam, a lane, a lash) stops following its target this long before it goes bright: longer than Probe's Reaction (0.30), so a player who just stood still still has time (rough spots E4/W3, 2026-12-10).</summary>
        public const float AimLock = 0.45f;
        public const int NetCap = 30;
        /// <summary>Per boss colour keys, in wire order (append, never reorder). Placeholders: Yan decides the real colours later.</summary>
        public static readonly string[] Tints = { "acid", "amber", "lantern", "web", "pale", "volt", "ember", "tide", "psy", "flood", "bone" };   // (psy = the Specimen, 2026-12-10: added at the end so the indices that ride the snapshot keep their meaning)
        public static readonly List<Hazard> All = new List<Hazard>();
        static readonly List<Player> _tickBuf = new List<Player>();
        /// <summary>2026-12-10 (review E5): the living, standing players, into a caller's own reused buffer (no allocation per frame).</summary>
        public static List<Player> Standing(List<Player> into) { into.Clear(); var all = Player.All; for (int i = 0; i < all.Count; i++) { var p = all[i]; if (p.IsAlive() && !Body.Down(p)) into.Add(p); } return into; }
        static float _lastSnap = -9f;

        public static bool Detached;     // the harness builds patterns without adding them
        public static void Reset() { All.Clear(); }
        public static void ClearOwner(object owner) { All.RemoveAll(h => h.Owner == owner); }

        /// <summary>A new hazard: telegraph `tele` s (clamped to MinTele), then `danger` s bright, then Recovery s grey. Fill in the geometry on the result.</summary>
        public static Hazard Add(HazardShape shape, string kind, string tint, float now, float tele, float danger, int damage, object owner = null)
        {
            tele = Mathf.Max(MinTele, tele);
            var h = new Hazard { Shape = shape, Kind = kind, Tint = tint, Born = now, TautAt = now + tele, SlackAt = now + tele + danger, GoneAt = now + tele + danger + Recovery, Damage = damage, Owner = owner };
            if (!Detached) All.Add(h); return h;
        }

        // ---------------- geometry (pure: the harness uses it) ----------------

        public static float SegDist(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy, t = l2 < 1e-6f ? 0f : Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / l2);
            float cx = ax + t * dx - px, cy = ay + t * dy - py; return Mathf.Sqrt(cx * cx + cy * cy);
        }

        /// <summary>Is a body whose footprint is a disc of radius `foot` at (px,py) touching this hazard's shape right now (ignores the clock: callers test the state)?</summary>
        public static bool Overlaps(Hazard h, float px, float py, float foot)
        {
            switch (h.Shape)
            {
                case HazardShape.Line: return SegDist(px, py, h.Ax, h.Ay, h.Bx, h.By) <= h.Width * 0.5f + foot;
                case HazardShape.Disc: { float dx = px - h.Ax, dy = py - h.Ay, r = h.R + foot; return dx * dx + dy * dy <= r * r; }
                case HazardShape.Ring: { float dx = px - h.Ax, dy = py - h.Ay, d = Mathf.Sqrt(dx * dx + dy * dy); return Mathf.Abs(d - h.R) <= h.Width * 0.5f + foot; }
                default:
                    {
                        float dx = px - h.Ax, dy = py - h.Ay, d = Mathf.Sqrt(dx * dx + dy * dy); if (d > h.R + foot) return false; if (d < foot + 0.2f) return true;
                        float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, da = Mathf.Abs(Mathf.DeltaAngle(ang, h.Angle)), slack = Mathf.Asin(Mathf.Clamp01(foot / d)) * Mathf.Rad2Deg;   // the body's width widens the wedge a little
                        return da <= h.Span * 0.5f + slack;
                    }
            }
        }

        // ---------------- the host's frame ----------------

        /// <summary>Rt.WorldTick: move, expire, and hurt. A client only expires (its list is the mirror of the host's snapshot).</summary>
        public static void Tick(float dt)
        {
            if (All.Count == 0) return; float now = Time.time;
            if (Net.Client) { All.RemoveAll(h => now >= h.GoneAt); return; }
            var players = Standing(_tickBuf);   // 2026-12-10 (review E5): no LINQ per frame (perf rule 3)
            for (int i = 0; i < All.Count; i++)
            {
                var h = All[i]; h.Upd?.Invoke(h, now);
                if (now >= h.GoneAt) { All.RemoveAt(i--); continue; }
                if (now < h.TautAt || now >= h.SlackAt || h.Harmless) continue;
                foreach (var p in players)
                {
                    if (Rt.Untouchable(p)) continue;                                  // the dive goes through it
                    if (h.HitAt.TryGetValue(p, out var at) && (h.Once || now - at < Lockout)) continue;
                    var (px, py) = Ballistics.Pos(p); if (!Overlaps(h, px, py, HalfFoot) || h.SweepMisses(px, py, HalfFoot, now)) continue;
                    if (h.Sight && GameServices.Grid != null && !GameServices.Grid.CheckLineOfSight(Mathf.FloorToInt(h.Ax), Mathf.FloorToInt(h.Ay), Mathf.FloorToInt(px), Mathf.FloorToInt(py))) continue;
                    h.HitAt[p] = now;
                    if (h.Slow > 0f) Rt.Of(p).SlowUntil = Mathf.Max(Rt.Of(p).SlowUntil, now + h.Slow);
                    if (h.Hit != null) h.Hit(h, p); else BrainBoss.Hurt(p, h.Damage, h.Say);
                }
                var bossUnit = h.Damage > 0 ? null : (h.Owner as Boss.Fight)?.Unit;   // a blow with the boss's weapon (Hit set, no Damage number)
                if (h.Damage <= 0 && bossUnit?.EquippedWeapon == null) continue;    // (any other custom Hit: the hounds are spared, shortcut)
                var hounds = Hound.Units();   // 2026-12-20 (Yan): the hounds stand in boss fights too - caught, they dodge, parry a blow from the boss's body, or take it after their guard
                for (int k = 0; k < hounds.Count; k++)
                {
                    var u = hounds[k];
                    if (h.HoundHitAt.TryGetValue(u, out var at) && (h.Once || now - at < Lockout)) continue;
                    var (ux, uy) = Ballistics.Pos(u); if (!Overlaps(h, ux, uy, HalfFoot) || h.SweepMisses(ux, uy, HalfFoot, now)) continue;
                    if (h.Sight && GameServices.Grid != null && !GameServices.Grid.CheckLineOfSight(Mathf.FloorToInt(h.Ax), Mathf.FloorToInt(h.Ay), Mathf.FloorToInt(ux), Mathf.FloorToInt(uy))) continue;
                    h.HoundHitAt[u] = now; if (h.Damage > 0) Hound.TakeBlow(u, h.Damage, h.Sight); else Hound.TakeWeaponBlow(u, bossUnit, h.Sight || h.Kind == "lane" || h.Kind == "rush");   // (a lane or rush from its body is a blow too)
                }
            }
        }

        /// <summary>A physical blow from a hazard (a blast, a blade): Phys-DR and the armor scale count, like a gun round on the torso. BrainBoss.Hurt is the anomaly one.</summary>
        public static void HurtPhys(Player p, int dmg, string what)
        {
            int dealt = CombatRules.PhysicalDamage(dmg, "Standard", p.PhysDR * CombatRules.ArmorScale(p));
            p.Hp = System.Math.Max(0, p.Hp - dealt);
            if (p.IsAlive()) Body.Hit(p, "Torso", 0f, dealt, "Standard");
            GameLog.Write(Loc.Pt ? $"{Loc.T(what)}: {dealt} de dano." : $"{what} for {dealt}.");
            if (p.Hp <= 0) TurnLoop.CheckCombatEnd();
        }

        // ---------------- the fairness probe (EelDodge made generic) ----------------
        // For every standable tile: build the pattern as if the boss had just started it aimed at that tile; the player (speed v, reaction rt) may walk (8 directions, no corner cutting) to any tile the
        // pattern never touches during its danger window; he has (shortest telegraph that threatens his start tile) - rt seconds to get there. Walking through a telegraph is free. Pure logic.
        // A fair pattern is one where every start tile has an escape (the margin, in tiles, is the spare walking distance; the worst margin tells how tight the pattern is).
        public sealed class Result { public int Cases; public readonly List<string> Fails = new List<string>(); public float WorstMargin = float.PositiveInfinity; public string WorstWhere = ""; }

        public const float PlayerSpeed = 4.4f, Reaction = 0.30f, PlayerRadius = 0.40f, SampleStep = 0.05f;

        /// <summary>`pattern(sx, sy)` builds the hazards for a player standing at tile (sx,sy) at t = 0 (they use Hazards.All's clock only through the `now` they were given: pass 0). They are NOT added to All.</summary>
        public static Result Probe(string name, int w, int h, System.Func<int, int, bool> standable, System.Func<int, int, List<Hazard>> pattern, float speed = PlayerSpeed, float reaction = Reaction)
        {
            var res = new Result();
            for (int sx = 0; sx < w; sx++) for (int sy = 0; sy < h; sy++)
            {
                if (!standable(sx, sy)) continue; var hz = pattern(sx, sy); if (hz == null || hz.Count == 0) continue;
                res.Cases++; float cx = sx + 0.5f, cy = sy + 0.5f;
                // which hazards ever threaten the start tile, and how soon
                float tele = float.PositiveInfinity; foreach (var z in hz) if (!z.Harmless && Touches(z, cx, cy)) tele = Mathf.Min(tele, z.TautAt);
                if (float.IsPositiveInfinity(tele)) { Note(res, 99f, $"{name}: from {sx},{sy} (never threatened)"); continue; }
                float have = speed * (tele - reaction), need = Escape(w, h, standable, sx, sy, (x, y) => !hz.Any(z => !z.Harmless && Touches(z, x + 0.5f, y + 0.5f)));
                Note(res, have - need, $"{name}: from {sx},{sy}");
                if (need > have) res.Fails.Add($"{name}: from {sx},{sy} needs {need:0.0} tiles, has {have:0.0}");
            }
            return res;
        }
        static void Note(Result r, float margin, string where) { if (margin < r.WorstMargin) { r.WorstMargin = margin; r.WorstWhere = where; } }

        /// <summary>Does the hazard touch this point at any time in its danger window (a moving one is sampled)?</summary>
        public static bool Touches(Hazard z, float px, float py)
        {
            if (z.Upd == null) return Overlaps(z, px, py, PlayerRadius);
            for (float t = z.TautAt; t <= z.SlackAt + 1e-3f; t += SampleStep) { z.Upd(z, t); if (Overlaps(z, px, py, PlayerRadius)) return true; }
            return false;
        }

        static float Escape(int w, int h, System.Func<int, int, bool> standable, int sx, int sy, System.Func<int, int, bool> safe)
        {
            var dist = new float[w, h]; for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) dist[x, y] = float.PositiveInfinity;
            var open = new SortedSet<(float d, int x, int y)>(); dist[sx, sy] = 0; open.Add((0f, sx, sy));
            while (open.Count > 0)
            {
                var cur = open.Min; open.Remove(cur); if (cur.d > dist[cur.x, cur.y]) continue;
                if (safe(cur.x, cur.y)) return cur.d;
                for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue; int nx = cur.x + dx, ny = cur.y + dy;
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h || !standable(nx, ny)) continue;
                    if (dx != 0 && dy != 0 && (!standable(cur.x + dx, cur.y) || !standable(cur.x, cur.y + dy))) continue;
                    float nd = cur.d + (dx != 0 && dy != 0 ? 1.4142f : 1f);
                    if (nd < dist[nx, ny]) { dist[nx, ny] = nd; open.Add((nd, nx, ny)); }
                }
            }
            return float.PositiveInfinity;
        }
    }
}
