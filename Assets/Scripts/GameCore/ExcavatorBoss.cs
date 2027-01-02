// Boss: the Grinder (Tier 5, since 2026-12-08 in the Underground Labyrinth's last room, the Grinder's Gallery, under the Quarry Basin's Blast Shack - it was the Pit Floor in the open basin; the class keeps its old name, ExcavatorBoss, and the flag "excavator_done", for saves). REDONE 2026-11-21 from Yan's own ChatGPT drawing (boss_concepts/gpt/grinder_native.png):
// the Excavator (art style rejected) is replaced by a huge blind segmented worm that ate a quarry crew and their digger: a toothed round mouth, rusted spikes, boots and hands between its rings. Side on. Pixel Lab clips (BossArt key "grinder").
// The fight is Boss.cs with effects of its own:
//  - the Bite (red: a long lunge of the head; dive or get outside its reach), the Burrow Rush (red: it drives straight at you, 8 tiles);
//  - the Dig-Slam (red): it rears and crashes down on where you stood when it rose: everyone within SlamRadius of that spot is hit and knocked down;
//  - phase 2 (it goes berserk): the Double Bite.
// 2027-01-01 (Yan: "his ranged attack doesn't look good, remove it. Fight is fully against his body, no ranged"): the Scoop's thrown gravel is gone. Everything that hurts is his own body.
// It finds you when a player comes near the Pit Floor (a landmark of the Tier 5 map), once. Co-op: the nearest player; the slam and the gravel catch everyone in them. Host-side only.
// 2026-12-07: a HAZARD fight now (BOSS_HAZARD_REWORK.md 3.6; the kit is Hazards.cs). BITE = a lane from the head; DIG-SLAM = a disc where you stood, and it leaves a RUBBLE MOUND (a real low-cover tile for ~25 s: it
// shelters you, and a rush that runs into it STALLS); BURROW RUSH = a wide lane it runs down (a mound or the wall stalls it: x2 window 4 s); BURROW = a dashed ripple
// line to a marked disc, then it erupts there; DOUBLE BITE (phase 2) = two lanes. (The three crew targets between its rings were removed 2026-12-10, Yan.)
// 2026-12-10: the BODY (GrinderBody.cs, drawn by CombatFxView.GrinderBody.cs): every move comes out of one of the eight holes, the boss unit rides the head; the Burrow Rush is now the CROSS
// (hole to hole across the room, all of him after it; since 2027-01-01 he no longer stops and lies there); the body takes half damage. Death scene only. NOT built: the worm really vanishing under the ground (it stays drawn; it jumps at the eruption), the mound state on co-op clients (lanes and discs sync), phase 3.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class ExcavatorBoss
    {
        public const string Lair = "Grinder's Gallery", Done = "excavator_done", Trophy = "Grinder Tooth";
        public const float WakeRange = 18f, SlamRadius = 2.0f;

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "The Grinder", Title = "THE SHIFT NEVER ENDED", Weapon = "ExcavatorBucket", Armor = null, Hp = 214600, Faction = "Mutants", Rank = "Master", DoneFlag = Done, Vanishes = false,
            Art = "grinder", Creature = true, StepSeconds = 0.55f, Recover = 1.0f, Hazard = true, Rooted = true, Phase2At = 0.7f, Phase2Line = "The rings split along their seams. Something inside it starts to scream.",
            Moves = new[]
            {
                new Boss.Move { Name = "Bite", Wind = 1.1f, Danger = true, MaxDist = 40f, Mult = 1.3f, Effects = new[] { "grbite" }, Weight = 3, Open = 1.6f, Clip = "bite" },
                new Boss.Move { Name = "Dig-Slam", Wind = 1.2f, Danger = true, MaxDist = 40f, Mult = 1.6f, Effects = new[] { "grslam" }, Weight = 2, Open = 1.8f, Clip = "slam" },
                new Boss.Move { Name = "Burrow Rush", Wind = 1.0f, Danger = true, MaxDist = 40f, Mult = 1.5f, Effects = new[] { "grrush" }, Weight = 2, Cooldown = 8f, Open = 2.2f, Clip = "walk" },
                new Boss.Move { Name = "Burrow", Wind = 1.5f, Danger = true, MinDist = 3f, MaxDist = 40f, Mult = 1.4f, Effects = new[] { "grburrow" }, Weight = 2, Cooldown = 14f, Open = 2.0f, Clip = "slam" },
                new Boss.Move { Name = "Double Bite", Wind = 0.9f, Danger = true, MaxDist = 40f, Mult = 1.1f, Effects = new[] { "grbite" }, Weight = 3, Open = 2.0f, Phase2Only = true, Clip = "bite" },
            },
        };
        static ExcavatorBoss() { Def.Defeated = Defeated; }

        static bool _spawnedHere; static string _map;
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; _spat.at = -1f; _breaks.i = -1; Stalagmites.OnEnterZone(zoneId); Mounds.Clear(); GrinderBody.Reset(); Hazards.Reset(); }

        public static void Tick(float dt)
        {
            if (Net.Mode != Net.Role.Client) { var cur = Boss.Fights.FirstOrDefault(q => q.Def == Def && !q.Gone && !q.Mirror); FightTick(cur, dt); }
            if (Net.Mode == Net.Role.Client || Story.Has(Done) || Player.Current == null) return;
            if (_map != TerrainMap.ZoneId) { _map = TerrainMap.ZoneId; _spawnedHere = false; }
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) return;
            Boss.Fights.RemoveAll(f => f.Def == Def && !f.Finished && !EncounterState.Enemies.Contains(f.Unit));
            if (_spawnedHere || Boss.Fights.Any(f => f.Def == Def && !f.Gone)) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= WakeRange)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y);
            Spawn(x, y, true); _spawnedHere = true;
        }

        public static Boss.Fight Spawn(int x, int y, bool intro)
        {
            var f = Boss.Spawn(Def, x, y); Rt.SetOffset(f.Unit, 0f, 0f); GrinderBody.Reset(); Stalagmites.Restore(); Travel(f, true);
            if (!GrinderBody.Active) { GrinderBody.FromX = x + 0.5f; GrinderBody.FromY = y + 0.5f; var ts0 = Targets(f); var (gx, gy) = ts0.Count > 0 ? Ballistics.Pos(ts0[0]) : (x + 5f, y + 0.5f); GrinderBody.Emerge(-1, gx, gy, GrinderBody.Idle); }   // no holes (the harness arena): it comes up out of the floor where it stands
            f.NextMoveAt = Time.time + (intro ? 3.0f : 1.8f);
            if (intro)
            {
                GameLog.Event("The floor of the Gallery starts to shake. Something the width of a truck pushes up out of a burrow in the far wall, ringed with rusted teeth, and there are boots and hands between its rings that are still moving.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.4f); Sfx.Play("diesel", TacticalGridView.GridToWorld(x, y), 1f, 0f);
            }
            return f;
        }

        static void HitAround(Boss.Fight f, Boss.Move m, int hi, float cx, float cy, float radius, float knock)
        {
            var h = f.Unit; if (h.EquippedWeapon == null) return;
            foreach (var q in Player.All.Where(q => q.IsAlive()))
            {
                var (qx, qy) = Ballistics.Pos(q); float dx = qx - cx, dy = qy - cy; if (dx * dx + dy * dy > radius * radius) continue;
                if (Rt.Of(q).Diving || Rt.Untouchable(q)) { CombatFx.Push("dodge", q, h, null).Now = true; continue; }
                Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, Boss.MultOf(m, hi)); } finally { Parry.Unparryable = false; }
                if (knock > 0f) Rt.Knockdown(q, knock);
            }
        }

        /// <summary>The Dig-Slam's blow: the bucket lands on the spot its target stood on when it rose (Fight.AimX/AimY).</summary>
        public static void DigSlam(Boss.Fight f, Boss.Move m, int hi)
        {
            CombatFx.PxAt("grind_slam", f.AimX, f.AimY); Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(f.AimX, f.AimY), 1f, 0.03f); CombatFx.Push("stagger", f.Unit, null, null).Now = true;   // (boss fx pass: a dust slam, not fire) Boss.HitStopPublic(0.06f);
            HitAround(f, m, hi, f.AimX + 0.5f, f.AimY + 0.5f, SlamRadius, 0.8f);
        }


        // ======================= 2026-12-07: the Grinder as a HAZARD fight =======================
        public const float BiteReach = 10f, BiteWidth = 2.0f, RushWidth = 3.0f, RushMax = 16f, RushSeconds = 0.5f, RushSpeed = 30f, Front = 3f, EruptRadius = 2.4f, MoundSeconds = 25f, StallWindow = 4f, BiteWindow = 1.6f;
        public const int MaxMounds = 6;
        public sealed class Mound { public int X, Y; public float Until; public TileType PrevType; public string PrevLook; }
        public static readonly List<Mound> Mounds = new List<Mound>();
        // (the crew - three small targets between its rings - removed 2026-12-10, Yan: "removed")
        // ---- 2026-12-08: the Gallery. The worm lives in eight burrow holes round a rectangular arena (plan mark 'H' in the Labyrinth's plan); between moves it goes to another hole 5-14 tiles from the nearest player and strikes from there.
        // With no holes on the map (the harness arena) it stays where it is. NOT built: the travel along the wall as a slide (it jumps hole to hole with a puff).
        public static List<(int x, int y)> Holes()      // the 'H' cells of the Labyrinth's plan (landmarks of one name collapse into one, so the plan is the list)
        {
            var l = new List<(int, int)>(); if (TerrainMap.ZoneId != "underground_labyrinth") return l; var rows = TierDungeons.LabPlans["underground_labyrinth"];
            for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (rows[y][x] == 'H') l.Add((x, y)); return l;
        }
        public static bool Travel(Boss.Fight f, bool far = false)
        {
            var hs = Holes(); var ts = Targets(f); if (hs.Count == 0 || ts.Count == 0 || Net.Client || GrinderBody.Shifting) return false; var h = f.Unit; var (px, py) = Ballistics.Pos(ts[0]);
            float D((int x, int y) q) => Mathf.Sqrt((q.x + 0.5f - px) * (q.x + 0.5f - px) + (q.y + 0.5f - py) * (q.y + 0.5f - py));
            // 2026-12-11 (playtest: "teleporting around"): it stays in its hole for 2-3 moves while you are 5-14 tiles from it; it changes hole when you are too close, too far, or it has struck enough from here
            int curI = GrinderBody.CurrentHole; if (!far && curI >= 0 && curI < hs.Count && GrinderBody.Active && !GrinderBody.Dead) { float dc = D(hs[curI]); _movesHere++; if (dc >= 5f && dc <= 14f && _movesHere < _stayFor) return false; _stayFor = Random.Range(2, 4); }
            var cur = GrinderBody.CurrentHole >= 0 && GrinderBody.CurrentHole < hs.Count ? hs[GrinderBody.CurrentHole] : (h.X, h.Y); var pool = hs.Where(q => q != cur).ToList(); var near = pool.Where(q => D(q) >= 5f && D(q) <= 14f).ToList(); if (near.Count == 0) near = pool.Where(q => D(q) >= 5f).ToList(); if (near.Count > 0) pool = near;
            // 2026-12-21: a train runs mouth to mouth along a straight track; it picks a hole whose track keeps 3 tiles clear of every player (any hole if none does)
            bool Clear((int x, int y) q) { if (curI < 0 || curI >= hs.Count) return true; var (ax, ay) = GrinderBody.Mouth(curI); var (bx, by) = GrinderBody.Mouth(GrinderBody.HoleAt(q.x, q.y)); float lx = bx - ax, ly = by - ay, l2 = Mathf.Max(0.01f, lx * lx + ly * ly);
                return ts.All(t => { var (tx, ty) = Ballistics.Pos(t); float k = Mathf.Clamp01(((tx - ax) * lx + (ty - ay) * ly) / l2); return Dist(tx, ty, ax + lx * k, ay + ly * k) >= 3f; }); }
            if (!far && GrinderBody.Out && !GrinderBody.Dead && curI >= 0) { var cl = pool.Where(Clear).ToList(); if (cl.Count > 0) pool = cl; }
            var to = far ? pool.OrderByDescending(D).First() : pool[Random.Range(0, pool.Count)];
            if (!far && GrinderBody.Out && !GrinderBody.Dead && curI >= 0 && curI < hs.Count)
            {   // out of its hole: it does not vanish, it RUNS to the next one; the fight waits until it is up there
                var hd0 = GrinderBody.Head; CombatFx.PxAt("grind_dive", Mathf.FloorToInt(hd0.x), Mathf.FloorToInt(hd0.y)); Sfx.Play("diesel", TacticalGridView.GridToWorld(h.X, h.Y), 0.8f, 0.03f);
                f.NextMoveAt = Time.time + GrinderBody.Shift(curI, GrinderBody.HoleAt(to.x, to.y)) + 0.3f; _movesHere = 0; return true;
            }
            if (!far) { var hd = GrinderBody.Out ? GrinderBody.Head : GrinderBody.HoleA >= 0 ? new Vector2(GrinderBody.Mouth(GrinderBody.HoleA).x, GrinderBody.Mouth(GrinderBody.HoleA).y) : new Vector2(h.X + 0.5f, h.Y + 0.5f); CombatFx.PxAt("grind_dive", Mathf.FloorToInt(hd.x), Mathf.FloorToInt(hd.y)); }   // (boss fx pass: the floor rips where he goes under, dirt bursts where he comes up)
            h.X = to.x; h.Y = to.y; Rt.SetOffset(h, 0f, 0f); var (mx, my) = GrinderBody.Mouth(GrinderBody.HoleAt(to.x, to.y)); CombatFx.PxAt("grind_erupt", Mathf.FloorToInt(mx), Mathf.FloorToInt(my)); Sfx.Play("diesel", TacticalGridView.GridToWorld(to.x, to.y), 0.7f, 0.03f);
            GrinderBody.MoveTo(GrinderBody.HoleAt(to.x, to.y), px, py, GrinderBody.Idle); _movesHere = 0;   // 2026-12-10: the body: down its hole, up out of the new one (CombatFxView.GrinderBody.cs draws it)
            return true;
        }
        static List<ICombatant> Targets(Boss.Fight f) => BossAggro.Targets(f.Unit);   // 2026-12-20: players and hounds, nearest first (a hound biting it pulls it on); no hound = the old order
        static float Dir(Boss.Fight f) { var ts = Targets(f); return ts.Count > 0 && Ballistics.Pos(ts[0]).x < Ballistics.Pos(f.Unit).x ? -1f : 1f; }
        public static (float x, float y) Head(Boss.Fight f)
        {
            if (GrinderBody.Active) return GrinderBody.CurrentHole >= 0 ? GrinderBody.Mouth(GrinderBody.CurrentHole) : (GrinderBody.FromX + Dir(f) * 1.5f, GrinderBody.FromY - 0.5f);   // 2026-12-10: the unit rides the head now; moves start from the hole's mouth
            var (hx, hy) = Ballistics.Pos(f.Unit); var g = TerrainMap.Landmarks?.FirstOrDefault(l => l.Name == Lair);
            if (g != null && Holes().Contains((f.Unit.X, f.Unit.Y)))      // in a burrow hole: strike from the arena's mouth of the hole, along the axis that points into the room
            { float dx = g.X - hx, dy = g.Y - hy; return Mathf.Abs(dy) > Mathf.Abs(dx) ? (hx, hy + Mathf.Sign(dy) * 2.5f) : (hx + Mathf.Sign(dx) * 2.5f, hy); }
            return (hx + Dir(f) * 1.5f, hy - 0.5f);
        }
        static System.Action<Hazard, Player> Blow(Boss.Fight f, float mult, float knock) => (z, q) =>
        {
            var h = f.Unit; if (h.EquippedWeapon == null || f.Finished || f.Broken) return;
            Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, mult); } finally { Parry.Unparryable = false; }
            if (knock > 0f) Rt.Knockdown(q, knock);
        };
        /// <summary>A dash's blow: a blade held up in time stops it (GrinderGrind.cs).</summary>
        static System.Action<Hazard, Player> Dash(Boss.Fight f, float mult, float knock) { var blow = Blow(f, mult, knock); return (z, q) => { if (f.Finished || f.Broken || GrinderGrind.Catches(f, z, q, mult)) return; blow(z, q); }; }
        /// <summary>His mouth stops an arm's length before (x, y), on the way this dash goes; its other marks are gone.</summary>
        internal static bool Stopped(Boss.Fight f, Hazard z, float x, float y)
        {
            float now = Time.time; if (z.Kind == "rush" && _crossTo >= 0) StartRush(f, now); else if (z.Kind == "lane") GrinderBody.Aim(z.Bx, z.By, GrinderBody.SAt(z.Bx, z.By), 36f); if (GrinderBody.Changing) return false;
            float dx = z.Bx - z.Ax, dy = z.By - z.Ay, l = Mathf.Max(0.1f, Mathf.Sqrt(dx * dx + dy * dy)), arm = GrinderGrind.ArmsLength + 1.6f * Mathf.Sqrt(Mathf.Max(0f, -dy / l)); GrinderBody.StopAt(GrinderBody.SAt(x - dx / l * arm, y - dy / l * arm));          // (coming from below he would hide whoever holds him)
            if (z.Kind == "lane") GrinderBody.Go(GrinderBody.SAt(z.Bx, z.By), 36f, 0.3f, (GrinderBody.HoleA >= 0 ? GrinderBody.MouthOut : 0f) + GrinderBody.Idle, 10f);
            for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Owner != f) continue; if (h == z) h.SlackAt = now; else { h.TautAt = now + 9f; h.GoneAt = now; } } return true;
        }
        static (int i, float at, float dx, float dy) _breaks = (-1, 0f, 0f, 1f);          // the stalagmite his run ends in
        /// <summary>He is down for a while: nothing of his goes on, and he takes double.</summary>
        internal static void Stunned(Boss.Fight f, float seconds) { float now = Time.time; f.Doing = null; f.StaggerUntil = now + seconds; f.NextMoveAt = now + seconds + 0.6f; f.ExposedFrom = now; f.ExposedUntil = now + seconds; for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Owner != f) continue; if (now < h.TautAt) h.TautAt = now + 9f; h.GoneAt = now; } CombatFx.Push("stagger", f.Unit, null, null).Now = true; }
        static string Tint => LiveGrinder.On ? "bone" : "amber";          // (the live one: crumbs on the floor, no coloured marks)
        public static bool IsMound(int x, int y) => Mounds.Any(m => m.X == x && m.Y == y);

        /// <summary>A lane from (x0,y0) toward `aim` (tracks until Hazards.AimLock before it goes bright), stopped by walls and mounds.</summary>
        public static Hazard Lane(Boss.Fight f, float now, float tele, float danger, float x0, float y0, System.Func<(float x, float y)> aim, float len, float width, string kind, System.Action<Hazard, Player> hit)
        {
            var z = Hazards.Add(HazardShape.Line, kind, Tint, now, tele, danger, 0, f); z.Width = width; z.Hit = hit; float ang = 0f;
            z.Upd = (th, n) =>
            {
                if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = aim(); ang = Mathf.Atan2(ty - y0, tx - x0) * Mathf.Rad2Deg; }
                float r = ang * Mathf.Deg2Rad, dx = Mathf.Cos(r), dy = Mathf.Sin(r), l = 0f;
                for (; l < len; l += 0.25f) { if (l > 1f && Stalagmites.At(x0 + dx * l, y0 + dy * l, width * 0.5f + Stalagmites.Shelters) >= 0) break; int tx = Mathf.FloorToInt(x0 + dx * l), ty = Mathf.FloorToInt(y0 + dy * l); var t = TerrainMap.GetTile(tx, ty); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door || IsMound(tx, ty)) break; }
                th.Ax = x0; th.Ay = y0; th.Bx = x0 + dx * l; th.By = y0 + dy * l;
            };
            z.Upd(z, now); return z;
        }

        public static void Telegraph(Boss.Fight f, Boss.Move m, float now)
        {
            if (f.Mirror || Net.Client) return; string fx = m.Effects[0]; float tele = Mathf.Max(0f, f.StrikeAt - now); var ts = Targets(f); if (ts.Count == 0) return;
            var t0 = ts[0]; var (hx, hy) = Head(f); float mult = Boss.MultOf(m, 0); System.Func<(float x, float y)> aim = () => Ballistics.Pos(t0.IsAlive() ? t0 : ts[0]);
            var (ax0, ay0) = aim(); float mouthS = GrinderBody.HoleA >= 0 ? GrinderBody.MouthOut : 0f;
            if (fx == "grbite") { Lane(f, now, tele, 0.3f, hx, hy, aim, BiteReach, BiteWidth, "lane", Dash(f, mult, 0.5f)).Sweep = Front; GrinderBody.Aim(ax0, ay0, mouthS + 1.2f, 4f); }      // it draws back, looking at you
            else if (fx == "grslam") { float cx = f.AimX + 0.5f, cy = f.AimY + 0.5f; Stalagmites.Clear(ref cx, ref cy, 2.3f); f.AimX = Mathf.FloorToInt(cx); f.AimY = Mathf.FloorToInt(cy); GrinderBody.Aim(f.AimX + 0.5f, f.AimY + 0.5f, mouthS + Mathf.Max(1.5f, Dist(hx, hy, f.AimX + 0.5f, f.AimY + 0.5f) - 1f), Mathf.Max(6f, 1.2f * Dist(hx, hy, f.AimX + 0.5f, f.AimY + 0.5f))); }   // 2027-01-01: he reaches out over where you stand, mouth down
            if (fx == "grburrow") GrinderBody.Go(0f, 8f);                                                                                     // back down its hole: the ripple runs under the floor
            if (fx == "grbite") { }
            else if (fx == "grslam") { var z = Hazards.Add(HazardShape.Disc, "disc", Tint, now, tele, 0.35f, 0, f); z.Ax = f.AimX + 0.5f; z.Ay = f.AimY + 0.5f; z.R = SlamRadius; z.Once = true; z.Hit = Blow(f, mult, 0.8f); }
            else if (fx == "grrush")
            {   // 2026-12-10, the CROSS: out of this hole, straight across the room into the hole whose line passes closest to you (no holes: the old rush lane at you)
                int b = CrossTo(f, ax0, ay0); _crossTo = b;
                if (b >= 0) { var (bx, by) = GrinderBody.Mouth(b); float len = Dist(hx, hy, bx, by) + 0.3f; Lane(f, now, tele, Mathf.Max(RushSeconds, len / RushSpeed), hx, hy, () => (bx, by), len, RushWidth, "rush", Dash(f, mult, 0.6f)).Sweep = Front; }
                else Lane(f, now, tele, RushSeconds, hx, hy, aim, RushMax, RushWidth, "rush", Dash(f, mult, 0.6f)).Sweep = Front;
                GrinderBody.Aim(b >= 0 ? GrinderBody.Mouth(b).x : ax0, b >= 0 ? GrinderBody.Mouth(b).y : ay0, mouthS + 0.8f, 4f);
            }
            else if (fx == "grburrow")
            {
                var (px, py) = aim(); Stalagmites.Clear(ref px, ref py, 2.4f); var rip = Hazards.Add(HazardShape.Line, "lane", Tint, now, tele, 0.2f, 0, f); rip.Width = 0.8f; rip.Ax = hx; rip.Ay = hy; rip.Bx = px; rip.By = py;      // the ripple under the ground: a dashed marker line
                var z = Hazards.Add(HazardShape.Disc, "erupt", Tint, now, tele, 0.35f, 0, f); z.Ax = px; z.Ay = py; z.R = EruptRadius; z.Once = true; z.Hit = Blow(f, mult, 0.9f);
                z.Upd = (th, n) => { if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = aim(); Stalagmites.Clear(ref tx, ref ty, 2.4f); th.Ax = tx; th.Ay = ty; rip.Bx = tx; rip.By = ty; } };   // the outline follows you, then locks
            }
        }

        static float Dist(float ax, float ay, float bx, float by) => Mathf.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        static (float x, float y, float at) _spat = (0f, 0f, -1f);          // the rubble he leaves where he ate into the floor, when he lifts his mouth off it
        static int _crossTo = -1, _movesHere, _stayFor = 2;
        /// <summary>The hole to cross to: another hole at least 12 tiles from this one, whose line from mouth to mouth passes closest to (tx, ty). -1 with no holes.</summary>
        public static int CrossTo(Boss.Fight f, float tx, float ty)
        {
            var hs = GrinderBody.Holes(); int a = GrinderBody.CurrentHole; if (hs.Count < 2 || a < 0) return -1; var (ax, ay) = GrinderBody.Mouth(a); int best = -1; float bd = 1e9f;
            for (int i = 0; i < hs.Count; i++)
            {
                if (i == a) continue; var (bx, by) = GrinderBody.Mouth(i); float lx = bx - ax, ly = by - ay, l2 = lx * lx + ly * ly; if (l2 < 144f) continue;
                float k = Mathf.Clamp01(((tx - ax) * lx + (ty - ay) * ly) / l2), d = Dist(tx, ty, ax + lx * k, ay + ly * k); if (d < bd) { bd = d; best = i; }
            }
            return best;
        }
        /// <summary>The head's bite: out to the end of its lane fast, held, then back to the mouth.</summary>
        static void BiteBody(Boss.Fight f, Hazard z)
        {
            if (z == null) return; GrinderBody.Aim(z.Bx, z.By, GrinderBody.HeadS, 40f); float s = GrinderBody.SAt(z.Bx, z.By); float back = (GrinderBody.HoleA >= 0 ? GrinderBody.MouthOut : 0f) + GrinderBody.Idle;
            GrinderBody.Go(s, 36f, BiteWindow, back, 10f);
        }

        public static void Land(Boss.Fight f, Boss.Move m, string fx, int hi)
        {
            if (f.Mirror || Net.Client) return; float now = Time.time; var h = f.Unit; float idleS = (GrinderBody.HoleA >= 0 ? GrinderBody.MouthOut : 0f) + GrinderBody.Idle;
            if (fx == "grbite") BiteBody(f, Hazards.All.Where(q => q.Owner == f && q.Kind == "lane").OrderBy(q => Mathf.Abs(q.TautAt - now)).FirstOrDefault());
            else if (fx == "grslam") GrinderBody.Go(GrinderBody.SAt(f.AimX + 0.5f, f.AimY + 0.5f), 30f, BiteWindow + 0.4f, idleS, 8f);
            if (fx == "grbite")
            {
                Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(h.X, h.Y), 0.8f, 0.03f); f.ExposedFrom = now; f.ExposedUntil = now + BiteWindow;
                if (m.Name == "Double Bite" && hi == 0) { var ts = Targets(f); if (ts.Count > 0) { var t0 = ts[0]; var (hx, hy) = Head(f); Lane(f, now, Mathf.Max(Hazards.MinTele, m.Gap), 0.3f, hx, hy, () => Ballistics.Pos(t0.IsAlive() ? t0 : ts[0]), BiteReach, BiteWidth, "lane", Dash(f, Boss.MultOf(m, 0), 0.5f)).Sweep = Front; f.ExposedUntil = now + Mathf.Max(Hazards.MinTele, m.Gap) + BiteWindow;   /* review C3: the same delay as the second bite's telegraph */ } }
            }
            else if (fx == "grslam") { CombatFx.PxAt("grind_slam", f.AimX, f.AimY); Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(f.AimX, f.AimY), 1f, 0.03f); CombatFx.Push("stagger", h, null, null).Now = true; Boss.HitStopPublic(0.06f); Stalagmites.Shake(f.AimX + 0.5f, f.AimY + 0.5f); _spat = (f.AimX, f.AimY, now + BiteWindow + 0.45f); f.ExposedFrom = now; f.ExposedUntil = now + BiteWindow; }
            else if (fx == "grrush") StartRush(f, now);
            else if (fx == "grburrow")
            {
                var z = Hazards.All.Where(q => q.Owner == f && q.Kind == "erupt").OrderBy(q => Mathf.Abs(q.TautAt - now)).FirstOrDefault(); if (z == null) return;
                int x = h.X, y = h.Y; { float bd = 1e9f; for (int ox = -2; ox <= 2; ox++) for (int oy = -2; oy <= 2; oy++) { int cx = Mathf.FloorToInt(z.Ax) + ox, cy = Mathf.FloorToInt(z.Ay) + oy; if (!TerrainMap.CanEnterTile(cx, cy) || TerrainMap.UnitAt(cx, cy, h) != null) continue; float d = ox * ox + oy * oy + (ox == 0 && oy == 0 ? 0f : 0.5f); if (d < bd) { bd = d; x = cx; y = cy; } } } h.X = x; h.Y = y; Rt.SetOffset(h, 0f, 0f);
                CombatFx.PxAt("grind_erupt", x, y); Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(x, y), 1f, 0.03f); Boss.HitStopPublic(0.08f); f.ExposedFrom = now; f.ExposedUntil = now + 2f;
                GrinderBody.FromFloor(x + 0.5f, y + 0.5f, 3f); GrinderBody.Go(3f, 14f, 2f, 0f, 6f);     // it rears up out of the floor, and sinks again when the window shuts
            }
        }

        // ---- rubble mounds: a real low-cover tile where a slam lands (it shelters you and it stalls a rush), gone after MoundSeconds ----
        public static void AddMound(float fx, float fy, float now)
        {
            int x = Mathf.FloorToInt(fx), y = Mathf.FloorToInt(fy); var t = TerrainMap.GetTile(x, y);
            if (t == null || t.Type != TileType.Empty || TerrainMap.UnitAt(x, y, null) != null) return;
            if (Mounds.Count >= MaxMounds) RemoveMound(Mounds[0]);
            Mounds.Add(new Mound { X = x, Y = y, Until = now + MoundSeconds, PrevType = t.Type, PrevLook = t.Look }); TerrainMap.SetTileType(x, y, TileType.ScatterCover, "stones");
        }
        /// <summary>On a client (NetWorld.ApplyProps): the host's mounds are the truth; tiles change here the same way.</summary>
        public static void NetMounds(List<(int x, int y, float left)> l)
        {
            float now = Time.time; foreach (var m in Mounds.Where(m => !l.Any(q => q.x == m.X && q.y == m.Y)).ToList()) RemoveMound(m);
            foreach (var q in l)
            {
                var m = Mounds.FirstOrDefault(z => z.X == q.x && z.Y == q.y); if (m != null) { m.Until = now + q.left; continue; }
                var t = TerrainMap.GetTile(q.x, q.y); if (t == null) continue;
                Mounds.Add(new Mound { X = q.x, Y = q.y, Until = now + q.left, PrevType = t.Type, PrevLook = t.Look }); TerrainMap.SetTileType(q.x, q.y, TileType.ScatterCover, "stones");
            }
        }
        static void RemoveMound(Mound m) { Mounds.Remove(m); TerrainMap.SetTileType(m.X, m.Y, m.PrevType, m.PrevLook); }

        // ---- the Cross (was the Burrow Rush): the head runs the lane, the body follows it; a mound in the way stalls it and he lies there stunned ----
        static void StartRush(Boss.Fight f, float now)
        {
            var z = Hazards.All.FirstOrDefault(q => q.Owner == f && q.Kind == "rush"); if (z == null) return;
            float dx = z.Bx - z.Ax, dy = z.By - z.Ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.5f) return; dx /= len; dy /= len;
            CombatFx.PxAt("grind_dive", Mathf.FloorToInt(z.Ax), Mathf.FloorToInt(z.Ay));   // (boss fx pass: the floor rips where the rush goes under)
            Mound hit = null; for (float k = 0f; k <= 0.6f && hit == null; k += 0.2f) { int ex = Mathf.FloorToInt(z.Bx + dx * k), ey = Mathf.FloorToInt(z.By + dy * k); if (IsMound(ex, ey)) hit = Mounds.First(m => m.X == ex && m.Y == ey); }   // the lane stops at the rubble
            int rock = hit == null ? Stalagmites.At(z.Bx, z.By, RushWidth * 0.5f + Stalagmites.Shelters + 0.4f) : -1; bool stalls = hit != null || rock >= 0; int b = _crossTo; bool reaches = b >= 0 && !stalls && Dist(z.Bx, z.By, GrinderBody.Mouth(b).x, GrinderBody.Mouth(b).y) < 1.2f;
            float secs = Mathf.Max(RushSeconds, len / RushSpeed);
            if (reaches) GrinderBody.Cross(GrinderBody.CurrentHole, b, z.Ax, z.Ay, 0f, 0f, secs);
            else { var (sx, sy) = (z.Ax, z.Ay); GrinderBody.Cross(GrinderBody.CurrentHole, -1, sx, sy, z.Bx, z.By, secs); GrinderBody.Go(GrinderBody.SAt(z.Bx, z.By), GrinderBody.HeadSpeed, secs + 0.6f, (GrinderBody.HoleA >= 0 ? GrinderBody.MouthOut : 0f) + GrinderBody.Idle, 10f); if (stalls) { GrinderBody.Stun(StallWindow, secs); GrinderBody.StopAt(GrinderBody.SAt(z.Bx, z.By)); f.NextMoveAt = Mathf.Max(f.NextMoveAt, now + secs + StallWindow + 0.6f); } }
            f.ExposedFrom = now + secs; f.ExposedUntil = now + secs + (stalls ? StallWindow : BiteWindow);
            if (rock >= 0) { _breaks = (rock, now + secs * 0.96f, dx, dy); GameLog.Event("It drives into the stalagmite and smashes it. It lies there, stunned."); }
            if (hit != null) { RemoveMound(hit); CombatFx.Push("stagger", f.Unit, null, null).Now = true; Boss.HitStopPublic(0.1f); GameLog.Event("It drives into the rubble and stalls, jaws full of stone."); }
            Sfx.Play("diesel", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 1f, 0.03f); _crossTo = -1;
        }

        static void FightTick(Boss.Fight f, float dt)
        {
            float now = Time.time;
            if (f == null || f.Broken || f.Finished)
            {
                if (f != null) Hazards.ClearOwner(f); if (GrinderBody.Active && !GrinderBody.Dead) GrinderBody.Die();      // the body stays where it fell
                _spat.at = -1f; Stalagmites.Tick(null); foreach (var m in Mounds.ToList()) RemoveMound(m); return;
            }
            for (int i = Mounds.Count - 1; i >= 0; i--) if (now >= Mounds[i].Until) RemoveMound(Mounds[i]); if (_spat.at >= 0f && now >= _spat.at) { _spat.at = -1f; AddMound(_spat.x, _spat.y, now); }
            if (_breaks.i >= 0 && now >= _breaks.at) { Stalagmites.Smash(_breaks.i, _breaks.dx, _breaks.dy); _breaks.i = -1; } Stalagmites.Tick(f); GrinderGrind.Tick(f, dt); if (GrinderBody.Held || GrinderBody.Stunned || GrinderBody.HoleB >= 0) f.NextMoveAt = Mathf.Max(f.NextMoveAt, now + 0.35f);          // 2027-01-01: while he crosses, is held or lies stunned nothing else begins (the next move used to tear the body off to its own path)
            GrinderBody.Tick(f, dt);
        }

        static void Defeated(Player p, HumanEnemy h)
        {
            h.Inventory.Items.Add(new InventoryItem { Id = "grinder_tooth", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 2f, Price = 3600 });
            Story.Journal("The Grinder: a worm the width of a truck ate a quarry crew and their digger, and wore them. It is down in the workings under the Quarry Basin. You kept one of its rusted teeth.");
            GameLog.Event("Its rings go slack one by one. The hands between them open, and close, and stop. The gravel settles over what is left.");
        }
    }
}
