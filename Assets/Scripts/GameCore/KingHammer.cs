// 2026-12-11 (Yan, on the Scrap King: "spins his hammer around and throws it, like a beyblade"; the ground-pound ring and the scrap throw so kiting doesn't beat him): his three new moves, all on the hazard
// kit (Hazards.cs) so they follow its grammar (pale = coming, bright = hurts, grey = over) and ride the hazard block of the snapshot to every co-op client with no extra wire format.
//   kpound   the ground pound: a ring round him, hurts the band 2.6-4.2 tiles out (stand close, or out of it, or dive it)
//   kscrap   the scrap throw: a lane toward you (tracks until 0.3 s before it goes bright), for people who keep their distance
//   kjump    the jump slam (2026-12-16): he leaps and lands on you, a disc grows where he will land and LOCKS 1.0 s before he lands (he jumps 0.7 s before). Phase 1: one slam; phase 2: one slam per standing player, each a different player, one after the other
//   snet     Spool's wire net (2026-12-16): crossing wire lines through you, an X (phase 2: a 3-line star, one net per player), locked 1.0 s before bright
//   khammer  phase 2: the hammer spun out to where you stand and back: a path lane shows the route, a disc travels it
// The hammer itself: the disc is kind "spin"; CombatFxView.TickMelee draws his sledgehammer spinning on it (host and clients alike, the hazard block carries it) and HeldWeaponView hides it in his hands while it is away (Away).
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    public static class KingHammer
    {
        public const float PoundR = 3.4f, PoundBand = 1.6f, ScrapReach = 10f, ScrapWidth = 1.0f, HammerR = 1.1f, HammerSeconds = 1.5f, HammerRange = 9f;

        /// <summary>The King's weapon is in the air: a "spin" hazard is bright and this is his hammer. Read by the views on the host and on a client.</summary>
        public static bool Away(Weapon w)
        {
            if (w == null || !Spinning()) return false;
            for (int i = 0; i < Boss.Fights.Count; i++) { var f = Boss.Fights[i]; if (f.Def == Boss.King && f.Unit.EquippedWeapon == w) return true; }
            return false;
        }
        /// <summary>The bright spin hazard's position for the view, if any.</summary>
        public static bool Spinning() { float n = Time.time; for (int i = 0; i < Hazards.All.Count; i++) { var z = Hazards.All[i]; if (z.Kind == "spin" && n >= z.TautAt && n < z.SlackAt) return true; } return false; }
        // Co-op (2026-12-15): his own swing poses ride the boss block's Extra - pose + 1 (bits 0-2), winding up (bit 3), seconds since the wind-up / strike began in 0.02 s (bits 4-15) - so a client's mirror raises the same hammer.
        public static ushort NetExtra(Boss.Fight f)
        {
            if (f == null || f.Def != Boss.King) return 0;
            var mc = Melee.ChargeOf(f.Unit); float now = Time.time; bool wind = mc.SwingFrom >= 0f; float age = now - (wind ? mc.SwingFrom : mc.SwungAt);
            if (age < 0f || age > 20f) return 0;
            return (ushort)(((mc.Move & 7) + 1) | (wind ? 8 : 0) | (Mathf.Clamp(Mathf.RoundToInt(age * 50f), 0, 0xFFF) << 4));
        }
        public static void FromNet(Boss.Fight f, ushort x)
        {
            if (f == null || f.Def != Boss.King) return;
            var mc = Melee.ChargeOf(f.Unit); mc.PoseKey = HeldPoseMath.KingPoses; mc.Pace = f.Def.Pace; float now = Time.time;
            if ((x & 7) == 0) { mc.SwingFrom = -1f; return; }
            float age = (x >> 4) * 0.02f; mc.Move = (x & 7) - 1; mc.From = -1f;
            if ((x & 8) != 0) mc.SwingFrom = now - age; else { mc.SwingFrom = -1f; mc.SwungAt = now - age; }
        }
        public const float SlamR = 2.5f, SlamGap = 1.5f, SlamLock = 1.0f, SlamAir = 0.7f, SlamDanger = 0.25f;   // SlamLock: the disc stops following you this long before it goes bright (1.0 s - 0.3 s reaction at 4.4 tiles/s clears 2.5 R + 0.3 foot); SlamAir = the move's Leap, he jumps then
        static readonly System.Collections.Generic.List<Player> _slam = new System.Collections.Generic.List<Player>();   // who is still to be slammed, in order (host only; one King at a time)
        public static bool Is(string fx) => fx == "kpound" || fx == "kscrap" || fx == "khammer" || fx == "kjump" || fx == "vdash" || fx == "vzig" || fx == "snet";
        internal static System.Action<Hazard, Player> Blow(Boss.Fight f, float mult, float knock, bool needSight = false) => (z, q) =>
        {
            var h = f.Unit; if (h.EquippedWeapon == null || f.Finished || f.Broken) return;
            if (needSight && GameServices.Grid != null && !GameServices.Grid.CheckLineOfSight(h.X, h.Y, q.X, q.Y)) return;   // the ring and the spinning hammer do not reach through walls (the lane already stops at them)
            Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, mult); } finally { Parry.Unparryable = false; }
            if (knock > 0f) Rt.Knockdown(q, CombatantUtil.HasPerk(q, "Tumbler") ? knock * 0.5f : knock);
        };
        static Player Nearest(Boss.Fight f) { Player b = null; int bd = int.MaxValue; foreach (var q in Player.All) { if (!q.IsAlive() || Body.Down(q)) continue; int d = CombatantUtil.Distance(f.Unit, q); if (d < bd) { bd = d; b = q; } } return b; }

        /// <summary>Boss.Begin: the move's hazards appear now and the wind-up is their telegraph. Host only.</summary>
        public static void Telegraph(Boss.Fight f, Boss.Move m, float now)
        {
            if (f.Mirror || Net.Client) return; string fx = m.Effects[0]; float tele = Mathf.Max(Hazards.MinTele, f.StrikeAt - now); var t0 = Nearest(f); if (t0 == null) return; float mult = Boss.MultOf(m, 0);
            if (fx == "kpound")
            {
                var z = Hazards.Add(HazardShape.Ring, "ring", "ember", now, tele, 0.3f, 0, f); z.R = PoundR; z.Width = PoundBand; z.Hit = Blow(f, mult, 0.7f, true);
                z.Upd = (th, n) => { var (x, y) = Ballistics.Pos(f.Unit); th.Ax = x; th.Ay = y; };
            }
            else if (fx == "kscrap") Lane(f, now, tele, 0.3f, ScrapReach, ScrapWidth, "lane", t0, Blow(f, mult, 0f));
            else if (fx == "vdash")       // 2026-12-16 (Yan, on the Visor): a thin line that widens a little, then he dashes down it stabbing; tracks you until 0.8 s before it goes bright (0.3 s to react + a sidestep clears the half-tile line), so a step to the side beats it
            {
                var (x0, y0) = Ballistics.Pos(f.Unit); var (tx, ty) = Ballistics.Pos(t0); float reach = Mathf.Min(10f, Mathf.Sqrt((tx - x0) * (tx - x0) + (ty - y0) * (ty - y0)) + 3f);   // ends just past you
                var z = Lane(f, now, tele, 0.2f, reach, 0.5f, "lane", t0, Blow(f, mult, 0.4f), 0.8f); var aim = z.Upd; bool dashed = false;
                z.Upd = (th, n) =>
                {
                    if (!dashed) aim(th, n);      // (after the dash the line stays where it was: it must not follow him)
                    th.Width = n < th.TautAt ? Mathf.Lerp(0.15f, 0.5f, Mathf.Clamp01((n - th.Born) / (th.TautAt - th.Born))) : 0.5f;    // thin (0.15), then a bit wider (0.5)
                    if (dashed || n < th.TautAt || f.Finished || f.Broken) return; dashed = true;
                    int ex = Mathf.FloorToInt(th.Bx), ey = Mathf.FloorToInt(th.By); if (TerrainMap.CanEnterTile(ex, ey) && TerrainMap.UnitAt(ex, ey, f.Unit) == null) { f.Unit.X = ex; f.Unit.Y = ey; }   // Rt.Glide draws it as a rush
                };
            }
            else if (fx == "vzig") Zig(f, m, now, tele, t0, mult);
            else if (fx == "snet") WireNet(f, now, tele, t0, mult);
            else if (fx == "kjump")
            {
                _slam.Clear(); _slam.Add(t0);
                if (f.Phase == 2) foreach (var q in Player.All.Where(q => q != t0 && q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(f.Unit, q))) _slam.Add(q);   // one each, nearest first
                f.HitsLeft = _slam.Count; Slam(f, now, f.StrikeAt - now);
            }
            else if (fx == "khammer")
            {
                var (x0, y0) = Ballistics.Pos(f.Unit); var (tx, ty) = Ballistics.Pos(t0); float dx = tx - x0, dy = ty - y0, len = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= len; dy /= len;
                float reach = Mathf.Min(HammerRange, len + 2f); float ex = x0 + dx * reach, ey = y0 + dy * reach;        // aimed once, now: the lane shows the whole route
                var lane = Hazards.Add(HazardShape.Line, "lane", "ember", now, tele, HammerSeconds, 0, f); lane.Width = 0.5f; lane.Ax = x0; lane.Ay = y0; lane.Bx = ex; lane.By = ey;
                var d = Hazards.Add(HazardShape.Disc, "spin", "ember", now, tele, HammerSeconds, 0, f); d.R = HammerR; d.Once = true; d.Hit = Blow(f, mult, 0.5f, true); d.Ax = x0; d.Ay = y0;
                d.Upd = (th, n) => { float k = Mathf.Clamp01((n - th.TautAt) / HammerSeconds); k = k < 0.5f ? 2f * k : 2f - 2f * k; th.Ax = x0 + (ex - x0) * k; th.Ay = y0 + (ey - y0) * k; };
            }
        }

        /// <summary>The strike frame: the hazards already did their work; he only needs the weight of it.</summary>
        public static void Land(Boss.Fight f, string fx)
        {
            if (fx == "kjump")
            {   // the hammer lands: dust puff at his feet (a px strip rides the effect list to clients), a short shake on every player's own screen (camshake names its player), the yard rings
                var at = TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y); CombatFx.PxAt("king_slam", f.Unit.X, f.Unit.Y);
                foreach (var q in Player.All) { var sh = CombatFx.Push("camshake", q, null); sh.Seconds = 0.28f; sh.Now = true; }
                Sfx.Play("bucket_slam", at, 1f, 0.03f, 0.9f); Boss.HitStop(0.08f); Sfx.Play("hit_hard", at, 1f, 0.03f, 0.7f); if (_slam.Count > 0) Slam(f, Time.time, SlamGap * f.MoveSpeed); return; }
            if (fx == "vdash" || fx == "vzig") { Boss.HitStop(0.05f); Sfx.Play("swing", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 1f, 0.03f, 1.2f); return; }
            if (fx == "snet") { var at = TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y); Boss.HitStop(0.07f); Sfx.Play("swing", at, 1f, 0.03f, 0.8f); Sfx.Play("hit_hard", at, 1f, 0.03f, 0.9f); foreach (var q in Player.All) { var sh = CombatFx.Push("camshake", q, null); sh.Seconds = 0.18f; sh.Now = true; } return; }
            if (fx == "kpound") { Boss.HitStop(0.06f); Sfx.Play("hit_hard", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 1f, 0.03f, 0.6f); }
        }

        /// <summary>He comes down on the tile at (ax, ay), or the nearest free one within 2 (a Player on the centre does not block it; any other body does).</summary>
        static void LeapTo(Boss.Fight f, float ax, float ay)
        {
            int cx = Mathf.FloorToInt(ax), cy = Mathf.FloorToInt(ay), bx = f.Unit.X, by = f.Unit.Y, bd = int.MaxValue;     // he comes down on the centre tile (or the nearest free one)
                for (int dx = -2; dx <= 2; dx++) for (int dy = -2; dy <= 2; dy++)
                {
                    int tx = cx + dx, ty = cy + dy, d = System.Math.Max(System.Math.Abs(dx), System.Math.Abs(dy)); if (!TerrainMap.CanEnterTile(tx, ty)) continue;
                    var on = TerrainMap.UnitAt(tx, ty, f.Unit); if (on != null && !(on is Player)) continue;      // the centre itself (the hammer lands in the middle, even on a player); any other body blocks it
                    int sc = d * 10 + System.Math.Max(System.Math.Abs(tx - f.Unit.X), System.Math.Abs(ty - f.Unit.Y)); if (sc < bd) { bd = sc; bx = tx; by = ty; }
                }
            f.Unit.X = bx; f.Unit.Y = by;
        }

        /// <summary>One slam: a disc on the next target, growing for `tele` s (Hazards view), following until SlamLock before it goes bright; then he jumps (Boss.AirOf lifts him) to the tile beside it. The disc is the hit; he only needs to land.</summary>
        static void Slam(Boss.Fight f, float now, float tele)
        {
            var q = _slam[0]; _slam.RemoveAt(0); var (qx, qy) = Ballistics.Pos(q);
            var z = Hazards.Add(HazardShape.Disc, "disc", "ember", now, tele, SlamDanger, 0, f); z.R = SlamR; z.Once = true; z.Ax = qx; z.Ay = qy; z.Hit = Blow(f, Boss.MultOf(f.Doing, 0), 0.7f); bool jumped = false;
            z.Upd = (th, n) =>
            {
                if (n < th.TautAt - SlamLock) { var (x, y) = Ballistics.Pos(q); th.Ax = x; th.Ay = y; return; }     // locked from here on
                if (jumped || f.Finished || f.Broken || n < th.TautAt - SlamAir) return; jumped = true;
                LeapTo(f, th.Ax, th.Ay);   // Rt.Glide draws it as a slide, the air arc lifts it
            };
        }


        /// <summary>2026-12-16 (Yan, on the Verger: "similar to the Visor, line shapes, but his dash is a little slower and has more movement, like he zigzags"): three lines laid out at once as a Z (forward, back across at ZigTurn degrees, forward again) and he dashes down each in turn, ZigGap s apart.
        /// Only the first leg aims (at you, until ZigLock s before it goes bright); the others are drawn from it, so the whole path locks at once. Legs stop at walls. Hits = 3 on the move; each leg's strike frame is one Land.</summary>
        public const float ZigGap = 0.6f, ZigLock = 0.8f, ZigTurn = 110f, ZigWidth = 0.5f, ZigRush = 0.3f;
        public static bool OwnSwing(Boss.Move m) => m != null && m.Effects != null && System.Array.IndexOf(m.Effects, "vzig") >= 0;

        static void Zig(Boss.Fight f, Boss.Move m, float now, float tele, Player t0, float mult)
        {
            var (sx, sy) = Ballistics.Pos(f.Unit); float[] ang = { 0f }; var (tx, ty) = Ballistics.Pos(t0); ang[0] = Mathf.Atan2(ty - sy, tx - sx) * Mathf.Rad2Deg;
            float first = Mathf.Min(8f, Mathf.Sqrt((tx - sx) * (tx - sx) + (ty - sy) * (ty - sy)) + 2f); float side = Random.value < 0.5f ? 1f : -1f;
            float[] len = { first, 5f, 6f }; float[] turn = { 0f, side * ZigTurn, -side * ZigTurn };      // cumulative: forward, back across, forward again (a Z)
            for (int k = 0; k < 3; k++)
            {
                int leg = k; var z = Hazards.Add(HazardShape.Line, "lane", "ember", now, tele + k * ZigGap * f.MoveSpeed, 0.2f, 0, f); z.Width = ZigWidth; z.Hit = Blow(f, mult, 0.4f); bool dashed = false; float t1 = now + tele;      // t1 = leg 0's bright moment: the one the aim locks against
                z.Upd = (th, n) =>
                {
                    if (n < t1 - ZigLock) { var (qx, qy) = Ballistics.Pos(t0); ang[0] = Mathf.Atan2(qy - sy, qx - sx) * Mathf.Rad2Deg; }
                    float x = sx, y = sy, a = ang[0]; for (int j = 0; j <= leg; j++) { a += turn[j]; float r = a * Mathf.Deg2Rad, dx = Mathf.Cos(r), dy = Mathf.Sin(r), l = 0f; if (j == leg) th.Ax = x; if (j == leg) th.Ay = y; for (; l < len[j]; l += 0.25f) { var tl = TerrainMap.GetTile(Mathf.FloorToInt(x + dx * l), Mathf.FloorToInt(y + dy * l)); if (tl == null || tl.Type == TileType.Solid || tl.Type == TileType.Door) break; } x += dx * l; y += dy * l; }
                    th.Bx = x; th.By = y;
                    if (dashed || n < th.TautAt - ZigRush || f.Finished || f.Broken) return; dashed = true; if (leg > 0) { var mc = Melee.ChargeOf(f.Unit); mc.Move = m.Poses[leg % m.Poses.Length]; mc.From = -1f; mc.SwingFrom = -1f; mc.SwungAt = n - HeldPoseMath.WindUp / mc.Pace; }      // each later leg is its own slash: its chop starts as he sets off (the first one's wind-up is the move's own).  he sets off ZigRush early, so he arrives (and the scythe lands) as the leg goes bright
                    int ex = Mathf.FloorToInt(x), ey = Mathf.FloorToInt(y); if (TerrainMap.CanEnterTile(ex, ey) && TerrainMap.UnitAt(ex, ey, f.Unit) == null) { f.Unit.X = ex; f.Unit.Y = ey; }
                };
                z.Upd(z, now);
            }
        }

        /// <summary>2026-12-16 (Yan: "the slashes need to follow the motion"): while a Visor/Verger dash lane is about to go bright (0.5 s before) or has just (0.15 s after), the world point at the lane's end, in the units' own space; the held weapon is aimed at it, so each leg's cut runs along the dash. Hazards ride the snapshot, so a client's mirror does the same.</summary>
        public static bool DashAim(Boss.Fight f, out Vector3 world)
        {
            world = default; if (f == null || f.Unit == null || (f.Def != Boss.Visor && f.Def != Boss.Verger)) return false;
            float now = Time.time, best = float.MaxValue; var (ux, uy) = Ballistics.Pos(f.Unit); Hazard pick = null;
            for (int i = 0; i < Hazards.All.Count; i++)
            {
                var z = Hazards.All[i]; if (z.Shape != HazardShape.Line || z.Kind != "lane" || z.Width > 0.8f || now < z.TautAt - 0.5f || now > z.TautAt + 0.15f) continue;
                if ((z.Owner != null && z.Owner != f) || Hazards.SegDist(ux, uy, z.Ax, z.Ay, z.Bx, z.By) > 6f || z.TautAt >= best) continue;      // mirrors on a client carry no owner: nearness stands in best = z.TautAt; pick = z;
            }
            if (pick == null) return false; world = new Vector3(pick.Bx, -pick.By, 0f); return true;
        }

        /// <summary>2026-12-16 (Yan, on Spool: "try number 1"): the WIRE NET. He leaps onto you and whirls the bat; the wire lashes out as crossing lines through you (an X of two; phase 2: a three-line star, and every other standing player gets an X of their own, nearest first).
        /// Each net follows its target until NetLock s before it goes bright, then it is fixed: the wedges between the arms (and anywhere past NetHalf tiles out) are safe. The lines thin-to-wide as they come, stop at walls, and a player standing on several of them is hit once.</summary>
        public const float NetHalf = 4.5f, NetLock = 1.0f, NetAir = 0.5f, NetSpin = 0.8f, NetSpinR = 2.2f, NetWidth = 0.5f;
        static void WireNet(Boss.Fight f, float now, float tele, Player t0, float mult)
        {
            var targets = new List<Player> { t0 }; if (f.Phase == 2) foreach (var q in Player.All.Where(q => q != t0 && q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(f.Unit, q))) targets.Add(q);
            int arms = f.Phase == 2 ? 3 : 2; float base0 = Random.value * 180f;
            var once = new HashSet<Player>(); var blow = Blow(f, mult, 0.3f); System.Action<Hazard, Player> hit = (th, q) => { if (once.Add(q)) blow(th, q); };      // one hit in all, whichever wire or the spin catches you first
            var sp = Hazards.Add(HazardShape.Disc, "disc", "ember", now, tele, NetSpin, 0, f); sp.R = NetSpinR; sp.Hit = hit;      // the beyblade: the bat whirled round him, bright as the lines are
            sp.Upd = (th, n) => { var (x, y) = Ballistics.Pos(f.Unit); th.Ax = x; th.Ay = y; }; sp.Upd(sp, now);
            foreach (var tg in targets)
            {
                var (cx0, cy0) = Ballistics.Pos(tg); float[] c = { cx0, cy0 }; bool lead = tg == t0, jumped = false;
                for (int k = 0; k < arms; k++)
                {
                    bool first = k == 0; float a = (base0 + k * 180f / arms) * Mathf.Deg2Rad, dx = Mathf.Cos(a), dy = Mathf.Sin(a);
                    var z = Hazards.Add(HazardShape.Line, "lane", "ember", now, tele, 0.25f, 0, f); z.Width = 0.15f; z.Hit = hit;
                    z.Upd = (th, n) =>
                    {
                        if (n < th.TautAt - NetLock) { var (x, y) = Ballistics.Pos(tg); c[0] = x; c[1] = y; }
                        th.Width = n < th.TautAt ? Mathf.Lerp(0.15f, NetWidth, Mathf.Clamp01((n - th.Born) / (th.TautAt - th.Born))) : NetWidth;
                        float lo = 0f, hi = 0f;      // each half runs out from the centre and stops at a wall
                        for (; lo < NetHalf; lo += 0.25f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(c[0] - dx * lo), Mathf.FloorToInt(c[1] - dy * lo)); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; }
                        for (; hi < NetHalf; hi += 0.25f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(c[0] + dx * hi), Mathf.FloorToInt(c[1] + dy * hi)); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; }
                        th.Ax = c[0] - dx * lo; th.Ay = c[1] - dy * lo; th.Bx = c[0] + dx * hi; th.By = c[1] + dy * hi;
                        if (lead && first && !jumped && n >= th.TautAt - NetAir && !f.Finished && !f.Broken) { jumped = true; LeapTo(f, c[0], c[1]); }      // he leaps onto the centre of his net and whirls the bat there
                    };
                    z.Upd(z, now);
                }
            }
        }

        internal static Hazard Lane(Boss.Fight f, float now, float tele, float danger, float len, float width, string kind, Player t0, System.Action<Hazard, Player> hit, float aimLock = 0.3f)
        {
            var z = Hazards.Add(HazardShape.Line, kind, "ember", now, tele, danger, 0, f); z.Width = width; z.Hit = hit; float ang = 0f;
            z.Upd = (th, n) =>
            {
                var (x0, y0) = Ballistics.Pos(f.Unit); if (n < th.TautAt - aimLock && t0 != null) { var (tx, ty) = Ballistics.Pos(t0); ang = Mathf.Atan2(ty - y0, tx - x0) * Mathf.Rad2Deg; }
                float r = ang * Mathf.Deg2Rad, dx = Mathf.Cos(r), dy = Mathf.Sin(r), l = 0f;
                for (; l < len; l += 0.25f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x0 + dx * l), Mathf.FloorToInt(y0 + dy * l)); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; }
                th.Ax = x0; th.Ay = y0; th.Bx = x0 + dx * l; th.By = y0 + dy * l;
            };
            z.Upd(z, now); return z;
        }
    }
}
