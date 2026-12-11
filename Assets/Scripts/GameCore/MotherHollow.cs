// Boss: the PALLID ELDER (Tier 1, the Secret Cave's Mutant Den; Yan renamed Mother Hollow on 2026-12-04, the class and the flag keep the old name for saves). A tall, fragile Pallid Prowler that keeps his distance.
// A HAZARD fight (Hazards.cs kit, BOSS_HAZARD_REWORK.md 3.1): Boss.cs runs the body (move choice, clips, HP, death scene); each blow is telegraphed lines, rings and lanes (see "the fight" below). No parry, no execution.
// Co-op: he targets the nearest standing player; the hazards, his clip and his x2 window reach clients through the snapshot (NetWorld hazard and boss blocks). Drawn from Pixel Lab clips (BossArt.cs, key "pallid_elder").
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class MotherHollow
    {
        public const string Lair = "Mutant Den", Zone = "secret_cave", Done = "mother_hollow_done", Trophy = "Pallid Elder's Skull";
        public const float WakeRange = 10f, AcidRadius = 1.3f, BroodMinDistance = 9f;
        public const float MouthDX = 1.5f, MouthDY = 1.25f;           // tiles from his feet to his mouth, forward and up (the beam and the blob leave from there; CombatFxView.PxAimed uses the same)
        public const float BeamRange = 7f, LobSeconds = 1.5f, LobRadius = 2f;   // the stream is frames 3-6 of his clip (1.2 s), the strip's jet is about 6.5 tiles
        public const int BroodPhase1 = 2, BroodPhase2 = 3, BroodCap = 4;      // 2026-12-02 (Yan: "it spawns way too many adds"): was 3 / 5 / 6, and the Howl had no cooldown, so at range she howled every few seconds
        static readonly string[] Niches = { "Dark Niche West", "Dark Niche South", "Dark Niche East" };
        public static readonly List<Mutant> Brood = new List<Mutant>();

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "Pallid Elder", Title = "TOO TALL TO BE HUNTED", Weapon = "MotherJaws", Armor = null, Hp = 30800, Faction = "Mutants", Rank = "Veteran", DoneFlag = Done, Vanishes = false,
            Art = "pallid_elder", Creature = true, StepSeconds = 0.45f, Recover = 1.0f, KeepAt = 7, KeepAt2 = 4, Hazard = true, Phase2At = 0.7f, Phase2Line = "It stops backing away. The ground between you is its now.",
            Moves = new[]
            {
                new Boss.Move { Name = "Acid Beam", Wind = 1.5f, Danger = true, MinDist = 3f, MaxDist = 11f, Mult = 0.55f, Effects = new[] { "beam" }, Weight = 3, Cooldown = 5f, Open = 3.0f, Clip = "beam" },          // lines from his mouth (three from stage 2 on): leave the dashed ones; the 1.8 s after the sweep his jaw hangs open (x2)
                new Boss.Move { Name = "Acid Mortar", Wind = 1.3f, Danger = true, MinDist = 4f, MaxDist = 13f, Mult = 0.9f, Effects = new[] { "lob" }, Weight = 2, Cooldown = 6f, Open = 1.6f, Clip = "howl" },             // a pattern of rings; each blob lands 1.5 s after its ring appears
                new Boss.Move { Name = "Howl", Wind = 1.1f, Danger = true, MaxDist = 14f, Effects = new[] { "brood" }, Weight = 1, Cooldown = 25f, Open = 1.6f, Clip = "howl" },                                              // a lane from a dark niche, then the Prowlers charge down it
                new Boss.Move { Name = "Den Rush", Wind = 1.2f, Danger = true, MinDist = 3f, MaxDist = 12f, Mult = 1.0f, Effects = new[] { "dash" }, Weight = 2, Cooldown = 14f, Open = 2.4f, Phase2Only = true, Clip = "walk" },   // phase 2: a lane across the den; he runs it and slams into the end (x2 window)
                new Boss.Move { Name = "Mortar Volley", Wind = 1.3f, Hits = 3, Gaps = new[] { 0.7f, 0.7f }, Clips = new[] { "howl", "howl", "howl" }, MinDist = 4f, MaxDist = 13f, Mult = 0.7f, Effects = new[] { "lob", "lob", "lob" }, RedHits = new[] { true, true, true }, Weight = 2, Cooldown = 9f, Open = 2.0f, Phase2Only = true, Clip = "howl" },   // phase 2: three single rings, each aimed anew
                new Boss.Move { Name = "Light and Lane", Wind = 1.6f, Danger = true, MinDist = 4f, MaxDist = 11f, Mult = 0.55f, Effects = new[] { "lanebeam" }, Weight = 2, Cooldown = 18f, Open = 3.0f, BelowHp = 0.4f, Clip = "beam" },   // stage 3: the lines and a charge lane together
            },
        };
        static MotherHollow() { Def.Defeated = Defeated; }

        static bool _spawnedHere;
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; Brood.Clear(); Later.Clear(); Charges.Clear(); Lanes.Clear(); _dash = null; _stageFor = null; Hazards.Reset(); }

        /// <summary>Rt.WorldTick: wake her when a player comes near the den (once her time has come).</summary>
        public static void Tick(float dt)
        {
            Brood.RemoveAll(m => m == null || !m.IsAlive() || !EncounterState.Enemies.Contains(m));
            if (Net.Mode != Net.Role.Client) ElderTick();
            if (Net.Mode == Net.Role.Client || TerrainMap.ZoneId != Zone || Story.Has(Done) || Player.Current == null) return;
            if (!(Story.Step("culvert") >= 4 && Story.Step("brute2") != 1)) return;                                    // the Brute's den first
            Boss.Fights.RemoveAll(f => f.Def == Def && !f.Finished && !EncounterState.Enemies.Contains(f.Unit));   // you left and came back: she starts again
            if (_spawnedHere || Boss.Fights.Any(f => f.Def == Def && !f.Gone)) return;
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= WakeRange)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y - 1);
            Spawn(x, y, true); _spawnedHere = true;
        }

        public static Boss.Fight Spawn(int x, int y, bool intro)
        {
            var f = Boss.Spawn(Def, x, y); Rt.SetOffset(f.Unit, 0f, 0f);
            f.NextMoveAt = Time.time + (intro ? 2.8f : 1.6f);
            if (intro)
            {
                GameLog.Event("Something stands up in the dark of the den, one long joint at a time. It has been watching you cross the floor. Green light leaks out of its jaw.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.2f);
            }
            return f;
        }

        // ======================= 2026-12-07: the Pallid Elder as a HAZARD fight (BOSS_HAZARD_REWORK.md 3.1; the kit is Hazards.cs) =======================
        // Boss.cs still runs the body (move choice, wind-up clips, HP, death clip); what each blow DOES is hazards now: the telegraph appears when the move begins (Telegraph) and runs to the strike,
        // the strike (Land) only plays the effects and opens his x2 window. Beam = lines from his mouth (1 line; 3 from stage 2 on), Mortar = a pattern of rings (single / line / cross / ring), Howl = a dashed
        // lane from a dark niche and then the Prowlers CHARGE down it (small bullets you can shoot or dodge), Den Rush (stage 2+) = a lane he runs and slams into the end of, Light and Lane (stage 3) = lines and a lane together.
        // Stages by health: 1 above 70 %, 2 from 70 % (Boss phase 2: he stops backing away), 3 from 40 % (his own splash). Walls (cover) stop the beam lines; rings and lanes ignore them.
        public const float BroodRunSeconds = 0.22f * (BroodPhase2 - 1) + 14f * ChargeStep + 0.3f;   // how long a brood lane stays up after the strike
        public const float BeamWidth = 1.6f, BeamSeconds = 1.2f, FanDeg = 24f, ExposedAfterBeam = 1.8f, DashSeconds = 0.5f, DashStun = 1.0f, LaneWidth = 1.4f, ChargeStep = 1f / 6f;
        static readonly System.Func<float, float, float, float> Wall = (x, y, a) => WeaverBoss.WallLen(x, y, a, BeamRange);

        public static int Stage(Boss.Fight f) => f.Unit.Hp > f.Def.Hp * 0.7f ? 0 : f.Unit.Hp > f.Def.Hp * 0.4f ? 1 : 2;
        static List<Player> Targets(Boss.Fight f) => Player.All.Where(q => q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(q, f.Unit)).ToList();
        public static (float x, float y) Mouth(float hx, float hy, float tx) => (hx + (tx >= hx ? 1f : -1f) * MouthDX, hy - MouthDY);
        /// <summary>2026-12-11 (Yan's playtest: the mortar's "animation needs some syncing up"): the Mortar plays the howl clip, head thrown up: at its hit frame (4) the mouth is
        /// 0.8 tiles forward and 2.5 up from his feet (measured on boss_pallid_elder_howl frame 4 at his 0.8 scale), not where the beam leaves. The blobs leave from there.</summary>
        public const float LobDX = 0.8f, LobDY = 2.5f;
        public static (float x, float y) LobMouth(float hx, float hy, float tx) => (hx + (tx >= hx ? 1f : -1f) * LobDX, hy - LobDY);
        static System.Action<Hazard, Player> AcidHit(Boss.Fight f, float mult) => (z, q) =>
        {
            var h = f.Unit; if (h.EquippedWeapon == null || f.Finished || f.Broken) return;
            int hp0 = q.Hp; Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, mult); } finally { Parry.Unparryable = false; }
            if (q.Hp < hp0 && q.IsAlive()) q.StatusEffects.ToxicBleed = true;
        };

        // ---- pure pattern builders (the harness runs Hazards.Probe over these) ----
        /// <summary>`lines` beams from (mx,my) at where `aim` points, FanDeg apart. They follow the aim until Hazards.AimLock before they go bright, then stay. Cover stops them (wall).</summary>
        public static List<Hazard> BeamLines(object owner, float now, float tele, float mx, float my, System.Func<(float x, float y)> aim, int lines, System.Func<float, float, float, float> wall, System.Action<Hazard, Player> hit)
        {
            var list = new List<Hazard>();
            for (int k = 0; k < lines; k++)
            {
                float off = lines == 1 ? 0f : (k - (lines - 1) / 2f) * FanDeg, ang = 0f;
                var z = Hazards.Add(HazardShape.Line, "beam", "acid", now, tele, BeamSeconds, 0, owner); z.Width = BeamWidth; z.Hit = hit;
                z.Upd = (th, n) => { if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = aim(); ang = Mathf.Atan2(ty - my, tx - mx) * Mathf.Rad2Deg + off; } float len = Mathf.Min(BeamRange, wall(mx, my, ang)), r = ang * Mathf.Deg2Rad; th.Ax = mx; th.Ay = my; th.Bx = mx + Mathf.Cos(r) * len; th.By = my + Mathf.Sin(r) * len; };
                z.Upd(z, now); list.Add(z);
            }
            return list;
        }

        /// <summary>One ring or a pattern of them round (ax,ay): "single", "cross" (five), "ring" (six round the aim: the aim point itself is the hole), "line" (three walking from (mx,my) toward you, 0.45 s apart). Each blob lands `LobSeconds` after its ring appears.</summary>
        public static List<Hazard> DiscPattern(object owner, float now, string pat, float ax, float ay, float mx, float my, System.Action<Hazard, Player> hitBig, System.Action<Hazard, Player> hitSmall)
        {
            var list = new List<Hazard>();
            void Disc(float x, float y, float r, float extra, System.Action<Hazard, Player> hit) { var z = Hazards.Add(HazardShape.Disc, "disc", "acid", now, LobSeconds + extra, 0.35f, 0, owner); z.Ax = x; z.Ay = y; z.R = r; z.Once = true; z.Hit = hit; list.Add(z); }
            switch (pat)
            {
                case "cross": Disc(ax, ay, 1.6f, 0f, hitSmall); foreach (var (dx, dy) in new[] { (3.4f, 0f), (-3.4f, 0f), (0f, 3.4f), (0f, -3.4f) }) Disc(ax + dx, ay + dy, 1.6f, 0f, hitSmall); break;
                case "ring": for (int k = 0; k < 6; k++) { float a = k * Mathf.PI / 3f + 0.3f; Disc(ax + Mathf.Cos(a) * 4.2f, ay + Mathf.Sin(a) * 4.2f, 1.5f, 0f, hitSmall); } break;
                case "line":
                    { float dx = ax - mx, dy = ay - my, d = Mathf.Max(0.5f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= d; dy /= d; for (int k = 0; k < 3; k++) { float at = Mathf.Max(2.5f, d * (k + 1) / 3f); Disc(mx + dx * at, my + dy * at, 1.6f, 0.45f * k, hitBig); } break; }
                default: Disc(ax, ay, LobRadius, 0f, hitBig); break;
            }
            return list;
        }

        /// <summary>A dashed lane from (x0,y0) toward `aim` and a little past it (at most `max` tiles, stopped by walls). A marker unless it is given a Hit (the Den Rush).</summary>
        public static Hazard Lane(object owner, float now, float tele, float danger, float x0, float y0, System.Func<(float x, float y)> aim, float extend, float max, float width, System.Action<Hazard, Player> hit, float lockAt = -1f)
        {
            var z = Hazards.Add(HazardShape.Line, hit == null ? "lane" : "rush", "acid", now, tele, danger, 0, owner); z.Width = width; z.Hit = hit; float ang = 0f;
            if (lockAt < 0f) lockAt = z.TautAt - Hazards.AimLock;      // (a brood lane stays faint long after it stops aiming: the Prowlers run the line it held at the strike)
            z.Upd = (th, n) =>
            {
                if (n < lockAt) { var (tx, ty) = aim(); ang = Mathf.Atan2(ty - y0, tx - x0) * Mathf.Rad2Deg; float d = Mathf.Sqrt((tx - x0) * (tx - x0) + (ty - y0) * (ty - y0)); th.R = Mathf.Min(max, d + extend); }
                float len = Mathf.Min(th.R, WeaverBoss.WallLen(x0, y0, ang, max)), r = ang * Mathf.Deg2Rad; th.Ax = x0; th.Ay = y0; th.Bx = x0 + Mathf.Cos(r) * len; th.By = y0 + Mathf.Sin(r) * len;
            };
            z.Upd(z, now); return z;
        }

        // ---- the fight ----
        sealed class LaneInfo { public Boss.Fight F; public Hazard H; public int Nx, Ny; }
        sealed class Charge { public Mutant M; public List<(int x, int y)> Path; public int I; public float Next; }
        sealed class DashRun { public Boss.Fight F; public List<(int x, int y)> Path; public int I; public float Next, Step; }
        static readonly List<LaneInfo> Lanes = new List<LaneInfo>();
        static readonly List<Charge> Charges = new List<Charge>();
        static readonly List<(float at, System.Action run)> Later = new List<(float, System.Action)>();
        static DashRun _dash; static Boss.Fight _stageFor; static int _stage;
        public static bool Charging(ICombatant u) { if (Charges.Count == 0 || !(u is Mutant m)) return false; for (int i = 0; i < Charges.Count; i++) if (Charges[i].M == m) return true; return false; }

        /// <summary>Boss.Begin: a move starts. The hazards of a beam, a lane or a rush appear now (the telegraph runs to the strike); rings come with the blow.</summary>
        public static void Telegraph(Boss.Fight f, Boss.Move m, float now)
        {
            if (f.Mirror || Net.Client) return; string fx = m.Effects[0]; float tele = Mathf.Max(0f, f.StrikeAt - now); var ts = Targets(f); if (ts.Count == 0) return;
            var (hx, hy) = Ballistics.Pos(f.Unit); var t0 = ts[0];
            if (fx == "beam" || fx == "lanebeam")
            {
                var (mx, my) = Mouth(hx, hy, Ballistics.Pos(t0).x);
                BeamLines(f, now, tele, mx, my, () => Ballistics.Pos(t0.IsAlive() ? t0 : ts[0]), Stage(f) >= 1 ? 3 : 1, Wall, AcidHit(f, Boss.MultOf(m, 0)));
            }
            if (fx == "brood" || fx == "lanebeam") MakeLanes(f, now, tele, ts);
            if (fx == "dash") Lane(f, now, tele, DashSeconds, hx, hy, () => Ballistics.Pos(t0), 3f, 11f, 1.8f, AcidHit(f, Boss.MultOf(m, 0)));
        }

        static void MakeLanes(Boss.Fight f, float now, float tele, List<Player> ts)
        {
            if (Brood.Count >= BroodCap) return;
            var all = (TerrainMap.Landmarks ?? new List<LandmarkInstance>()).Where(l => Niches.Contains(l.Name)).Select(l => (l.X, l.Y)).ToList();
            var far = all.Where(l => ts.All(p => Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) >= BroodMinDistance)).ToList(); if (far.Count > 0) all = far;
            if (all.Count == 0) { var h = f.Unit; for (int k = 0; k < 8; k++) { float ang = k * Mathf.PI / 4f; all.Add((h.X + Mathf.RoundToInt(10f * Mathf.Cos(ang)), h.Y + Mathf.RoundToInt(10f * Mathf.Sin(ang)))); } }   // no niches (the Testing Ground): a ring 10 tiles round him
            int lanes = Stage(f) >= 1 ? 2 : 1; var pick = all.OrderBy(_ => Random.value).Take(lanes).ToList();
            for (int i = 0; i < pick.Count; i++)
            {
                var (x, y) = TerrainMap.FindNearestEnterable(pick[i].Item1, pick[i].Item2); var tg = ts[System.Math.Min(i, ts.Count - 1)];
                // rough spot E2: a marker, never "danger": it stays faint until the last Prowler has run it (spawned 0.22 s apart from the strike, 6 tiles a second down at most 14 tiles), and stops aiming at the strike
                float strike = now + Mathf.Max(Hazards.MinTele, tele);
                var z = Lane(f, now, tele + BroodRunSeconds, 0f, x + 0.5f, y + 0.5f, () => Ballistics.Pos(tg.IsAlive() ? tg : ts[0]), 3f, 14f, LaneWidth, null, strike - Hazards.AimLock);
                Lanes.Add(new LaneInfo { F = f, H = z, Nx = x, Ny = y });
            }
        }

        /// <summary>Boss.Land: the blow. The hazards are already there (beam, lanes, rush) or are made now (rings); this plays the effects, sends the Prowlers and opens his window.</summary>
        public static void Land(Boss.Fight f, Boss.Move m, string fx, int hi)
        {
            if (f.Mirror || Net.Client) return; float now = Time.time; var h = f.Unit; var ts = Targets(f);
            if (fx == "beam" || fx == "lanebeam")
            {
                Sfx.Play("acid_spit", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f);
                foreach (var z in Hazards.All.Where(z => z.Owner == f && z.Kind == "beam" && Mathf.Abs(z.TautAt - now) < 0.2f).ToList()) CombatFx.PxAt("elder_stream", h.X, h.Y, z.Bx, z.By);
                f.ExposedFrom = now + BeamSeconds; f.ExposedUntil = now + BeamSeconds + ExposedAfterBeam;
            }
            if (fx == "brood" || fx == "lanebeam") { if (fx == "brood") { Sfx.Play("mother_howl", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f); CombatFx.Push("stagger", h, null, null).Now = true; CombatFx.PxAt("elder_howl", h.X, h.Y); } SendBrood(f, now); }   // (boss fx pass: the howl is an acid bubble)
            if (fx == "lob")
            {
                Sfx.Play("acid_spit", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f);
                string pat = m.Hits > 1 ? "single" : Stage(f) == 0 ? (Random.value < 0.6f ? "single" : "line") : new[] { "single", "line", "cross", "ring" }[Random.Range(0, 4)];
                float big = Boss.MultOf(m, hi), small = big * 0.7f; var (hx, hy) = Ballistics.Pos(h);
                var aims = new List<(float x, float y)> { (f.AimX + 0.5f, f.AimY + 0.5f) }; if (pat == "single" && ts.Count > 1) aims.Add(Ballistics.Pos(ts[1]));   // co-op: a second ring for a second player
                foreach (var a in aims)
                {
                    var (mx, my) = LobMouth(hx, hy, a.x);
                    foreach (var z in DiscPattern(f, now, pat, a.x, a.y, mx, my, AcidHit(f, big), AcidHit(f, small))) { var zz = z; float at = zz.TautAt - LobSeconds; Later.Add((at, () => { if (!f.Broken && !f.Finished) CombatFx.PxAt("elder_blob", h.X, h.Y, zz.Ax, zz.Ay); })); }
                }
            }
            if (fx == "dash") StartDash(f, now);
        }

        static void SendBrood(Boss.Fight f, float now)
        {
            var mine = Lanes.Where(l => l.F == f).ToList(); Lanes.RemoveAll(l => l.F == f); if (mine.Count == 0) { GameLog.Write("He howls. Nothing more is left in the dark to answer."); return; }
            int want = Mathf.Min(Stage(f) >= 1 ? BroodPhase2 : BroodPhase1, BroodCap - Brood.Count);
            for (int k = 0; k < want; k++) { var l = mine[k % mine.Count]; Later.Add((now + 0.22f * k, () => SpawnCharger(f, l))); }
            GameLog.Write(want > 0 ? $"The den answers: {want} pale shapes come down the lane." : "He howls. Nothing more is left in the dark to answer.");
        }

        static void SpawnCharger(Boss.Fight f, LaneInfo l)
        {
            if (f.Broken || f.Finished || Brood.Count >= BroodCap) return;
            var db = MutantDatabase.Tiers["tier1"]["PallidProwler"]; var (x, y) = TerrainMap.FindNearestEnterable(l.Nx, l.Ny); if (TerrainMap.UnitAt(x, y, null) != null) return;
            var m = EncounterGeneration.CreateMutantFromDb(db, x, y); m.IsAggroed = true; Rt.SetOffset(m, 0f, 0f); EncounterState.Enemies.Add(m); Brood.Add(m);
            Charges.Add(new Charge { M = m, Path = TilesAlong(l.H.Ax, l.H.Ay, l.H.Bx, l.H.By), Next = Time.time });
        }

        /// <summary>The tiles under a line, in order, no repeats.</summary>
        public static List<(int x, int y)> TilesAlong(float ax, float ay, float bx, float by)
        {
            var list = new List<(int x, int y)>(); float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy); int n = Mathf.Max(1, Mathf.CeilToInt(len / 0.4f));
            for (int i = 0; i <= n; i++) { var t = (Mathf.FloorToInt(ax + dx * i / n), Mathf.FloorToInt(ay + dy * i / n)); if (list.Count == 0 || list[list.Count - 1] != t) list.Add(t); }
            return list;
        }

        static void StartDash(Boss.Fight f, float now)
        {
            var z = Hazards.All.FirstOrDefault(q => q.Owner == f && q.Kind == "rush"); if (z == null) return;
            var path = TilesAlong(z.Ax, z.Ay, z.Bx, z.By); var ok = new List<(int x, int y)>();
            foreach (var t in path) { if (t.x == f.Unit.X && t.y == f.Unit.Y) continue; if (!TerrainMap.CanEnterTile(t.x, t.y) || TerrainMap.UnitAt(t.x, t.y, f.Unit) != null) break; ok.Add(t); }
            if (ok.Count == 0) { Hazards.All.Remove(z); return; }   // rough spot E1: he cannot start the run (blocked at once): no run, so no hit along the lane either
            _dash = new DashRun { F = f, Path = ok, Step = DashSeconds / ok.Count, Next = now };
            f.ExposedFrom = now + DashSeconds; f.ExposedUntil = now + DashSeconds + DashStun + 0.6f;
            Sfx.Play("mother_howl", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 1f, 0.04f);
        }

        /// <summary>Tick: the host's frame of the fight (scheduled effects, charging Prowlers, the rush, the stages).</summary>
        static void ElderTick()
        {
            float now = Time.time; Boss.Fight f = null; for (int i = 0; i < Boss.Fights.Count; i++) { var q = Boss.Fights[i]; if (q.Def == Def && !q.Gone && !q.Mirror) { f = q; break; } }   // (E7: no LINQ per frame)
            if (f == null || f.Broken || f.Finished) { Later.Clear(); Charges.Clear(); Lanes.Clear(); _dash = null; _stageFor = null; if (f != null) Hazards.ClearOwner(f); return; }
            for (int i = 0; i < Later.Count; i++) if (now >= Later[i].at) { var r = Later[i].run; Later.RemoveAt(i--); r(); }
            for (int i = 0; i < Charges.Count; i++)                                                           // the Prowlers: down the lane at 6 tiles a second, then the usual brain takes over
            {
                var c = Charges[i];
                if (c.M == null || !c.M.IsAlive()) { Charges.RemoveAt(i--); continue; }
                Player near = null; for (int k = 0; k < Player.All.Count; k++) { var q = Player.All[k]; if (q.IsAlive() && CombatantUtil.Distance(q, c.M) <= 1) { near = q; break; } }
                if (near != null) { if (!Rt.Untouchable(near) && !Body.Down(near)) { c.M.Attack(near); RtAi.Hold(c.M, 1.2f); CombatFx.PxAt("prowler_bite", c.M.X, c.M.Y, near.X + 0.5f, near.Y + 0.5f); /* aimed from the prowler at whom it bites, 1.5 tiles (CombatFxView.PxPpu) */ } Charges.RemoveAt(i--); continue; }   // rough spot E3 (Yan): the run ends next to you with one bite
                if (c.I >= c.Path.Count) { Charges.RemoveAt(i--); continue; }
                if (now < c.Next) continue; c.Next = now + ChargeStep; var t = c.Path[c.I++];
                if (TerrainMap.CanEnterTile(t.x, t.y) && TerrainMap.UnitAt(t.x, t.y, c.M) == null) { c.M.X = t.x; c.M.Y = t.y; } else Charges.RemoveAt(i--);
            }
            if (_dash != null)
            {
                var d = _dash;
                if (d.F != f) _dash = null;
                else if (now >= d.Next) { d.Next = now + d.Step; var t = d.Path[d.I++]; f.Unit.X = t.x; f.Unit.Y = t.y; if (d.I >= d.Path.Count) { _dash = null; CombatFx.Push("stagger", f.Unit, null, null).Now = true; CombatFx.PxAt("elder_slam", f.Unit.X, f.Unit.Y); Boss.HitStop(0.12f); GameLog.Write("He slams into the end of the lane and stands there, winded."); } }
            }
            for (int i = 0; i < Hazards.All.Count; i++) { var z = Hazards.All[i]; if (z.Owner == f && !z.Snapped && now >= z.TautAt && z.Kind == "disc") { z.Snapped = true; CombatFx.PxAt("acid_splash", Mathf.FloorToInt(z.Ax), Mathf.FloorToInt(z.Ay)); Sfx.Play("acid_spit", TacticalGridView.GridToWorld(Mathf.FloorToInt(z.Ax), Mathf.FloorToInt(z.Ay)), 0.8f, 0.06f); } }
            if (_stageFor != f) { _stageFor = f; _stage = Stage(f); }
            int st = Stage(f);
            if (st > _stage) { _stage = st; CombatFx.PxAt("elder_stage", f.Unit.X, f.Unit.Y); if (st == 2) { Boss.Splash("PHASE 3", "The light and the lane, together."); Sfx.Play("boss_sting", null, 0.8f, 0f, 1.25f); CombatFx.Push("aura", f.Unit, null, null).Now = true; Boss.HitStop(0.25f); GameLog.Event("Green light climbs its throat. The dark niches are open."); } }
        }

        /// <summary>Her execution: the trophy, and the den's hoard is safe to take now.</summary>
        static void Defeated(Player p, HumanEnemy h)
        {
            h.Inventory.Items.Add(new InventoryItem { Id = "mother_hollow_skull", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 2.5f, Price = 1800 });
            foreach (var b in Brood.Where(b => b.IsAlive())) b.IsAggroed = false;
            Story.Journal("The Pallid Elder: something tall that kept its distance lived in the Secret Cave's Mutant Den. It is dead. Its skull is worth something to the right buyer.");
            GameLog.Event("Its long legs fold under it, one joint at a time. In the dark the brood stops moving, then scatters.");
        }
    }
}
