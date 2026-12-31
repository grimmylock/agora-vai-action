// Boss: the Orderly (Tier 6, the Hospital Morgue; BOSS_CONCEPTS_V3.md 4, BOSS_ROSTER.md 11). REDONE 2026-11-21 from Yan's own ChatGPT drawing (ArtSource/mutants_anim/boss_concepts/gpt/orderly_native.png): an insect made of a hospital patient -
// a long pale torso stretched into a thorax, both arms grown into bone-saw blades held up like a mantis, a black body bag fused over its back like wing cases, six thin legs of forearms, a face on its belly, an IV pole
// with a bag of dark blood growing out of its back. Side on. Drawn from Pixel Lab clips (BossArt key "orderly"). The fight is a heavy duel on Boss.cs:
//  - the Saw (white: parry the sweep), the Chop (red: both blades down: dive or step out), the Grab (red: caught, slammed down and pulled to it);
//  - the Drip: it squeezes the IV bag and mends DripHeal of its health, unless you hurt it by DripBreak of its health while it does it (the bag bursts: no heal, and it bleeds).
//    It can drip DripMax times a fight. A tool for the player (rule 6): stop it, and it is the weaker for the rest of the fight;
//  - phase 2: the Saw Rush (red, a lunge: the saw, the chop and the lamp tear in a row; Double Saw removed 2026-11-23: it had no animation of its own).
// 2026-11-21 (Yan: "a kind of stalker type enemy, that roams the halls of the dungeon and has to be avoided until the final confrontation", "stays in the morgue", then his sketch of the map: a big corridor with rooms, a locked
// door, a chase corridor and one big room where the fight happens): in the Hospital Morgue it is a STALKER until you reach the big room. It spawns far from you, quietly, and patrols the long corridor (rooms are where you hide
// from it; it goes into one only to look at a noise or to hunt). Yellow "!" over it while its notice fills, red when it has found you. It notices you by sight (line of sight, nearer and brighter = faster: crouching and standing
// in the dark help) and by sound (a shot sends it RUNNING to the spot; running footsteps near it count); it hunts a little faster than you walk, slower than you sprint, loses you after a few seconds without sight, goes to the last
// place it saw or heard you, and gives up. It takes NO damage and has no boss bar. Caught, it grabs you (the Catch: near lethal) and then retreats for a while. The office key opens the locked door at the corridor's east end;
// the moment you step into the chase corridor beyond it, it hunts you down it (the obstacles are yours to weave through: you can outrun it, it can catch you). Reach the big room (the Autopsy Theatre) and the stalk ends: the
// Orderly proper (killable, its moves above) fights you there. Co-op: it notices the most visible player.
// NOT built from the brief yet: the lights going out (the cave darkness), the bag as a separate target on its back.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class OrderlyBoss
    {
        public const string Lair = "Autopsy Theatre", Done = "orderly_done", Trophy = "Ward Name Tag";
        public const float LashRange = 7f, LashDrag = 4.5f, BagMult = 2.5f, BagIntegrity = 38500f, WakeRange = 10f, DripHeal = 0.06f, DripBreak = 0.03f; public const int DripMax = 3;
        static readonly Dictionary<Boss.Fight, (int hp, int used, bool burst)> _drip = new Dictionary<Boss.Fight, (int, int, bool)>();

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "The Orderly", Title = "HE IS STILL ON SHIFT", Weapon = "OrderlySaw", Armor = null, Hp = 257600, Faction = "Mutants", Rank = "Legend", DoneFlag = Done, Vanishes = false, Hazard = true,
            Art = "orderly", Creature = true, Pursues = true, StepSeconds = 0.45f, Recover = 1.0f, Phase2Line = "It tears the drip out of its back. What runs out of the tube is black.",
            Moves = new[]
            {
                // 2026-12-14 (Yan: "area attacks like the hazard fights"): every blow is a hazard on the floor (HAZARD kit: no parry, body always hittable, x2 in its windows, a death scene); the Saw sweeps a cone, the Chop falls on a disc in front of him, the Grab is a lane that hauls you in
                new Boss.Move { Name = "Saw", Wind = 0.9f, Danger = true, MaxDist = 3.2f, Mult = 1.0f, Effects = new[] { "osaw" }, Weight = 3, Open = 1.4f, Clip = "saw" },
                new Boss.Move { Name = "Chop", Wind = 1.1f, Danger = true, MaxDist = 3.5f, Mult = 1.6f, Effects = new[] { "ochop" }, Weight = 2, Open = 2.0f, Clip = "chop" },
                new Boss.Move { Name = "Grab", Wind = 1.0f, Danger = true, MaxDist = 3.5f, Mult = 1.1f, Effects = new[] { "oslab" }, Weight = 2, Open = 1.8f, Clip = "grab" },
                new Boss.Move { Name = "Tube Lash", Wind = 1.15f, Danger = true, MinDist = 3.5f, MaxDist = LashRange, Mult = 0.9f, Effects = new[] { "olash" }, Weight = 3, Open = 1.5f, Clip = "grab" },   // 2026-11-22: ends free kiting
                new Boss.Move { Name = "Drip", Wind = 1.6f, MaxDist = 20f, Effects = new[] { "drip" }, Weight = 1, Open = 0.8f, Phase1Only = true, Cooldown = 25f, Clip = "drip" },
                new Boss.Move { Name = "Pounce", Wind = 1.0f, Danger = true, MinDist = 4, MaxDist = 14, Hits = 1, Mult = 1.0f, Effects = new[] { "orush" }, Weight = 4, Open = 1.6f, Clip = "saw" },   // 2026-12-15: the answer to a player who kites at range (video: he stood and dripped while shot): a lane lunge that carries him in
                new Boss.Move { Name = "Saw Rush", Wind = 1.0f, Hits = 3, Danger = true, Gaps = new[] { 0.9f, 0.75f }, Mults = new[] { 0.8f, 0.9f, 1.2f }, Effects = new[] { "orush", "ochop", "osaw" }, Weight = 2, Open = 2.2f, Phase2Only = true, Clips = new[] { "saw", "chop", "lamp_tear" } },   // the rush lane carries him in, then the chop disc, then the saw cone (each hazard is laid when the last one lands: gaps x0.8 in phase 2 stay over the 0.6 s floor)
            },
        };
        static OrderlyBoss() { Def.Defeated = Defeated; }

        static bool _spawnedHere; static string _map;
        public const string MorgueZone = "hospital_morgue";
        public const float PatrolStep = 0.62f, HuntStep = 0.29f, Sight = 18f, FootstepRange = 6f, GiveUpAfter = 6f, RetreatFor = 9f;   // seconds per tile (walk 2.6 t/s = 0.38, sprint 4.4 = 0.23)
        public static readonly Boss.Move CatchMove = new Boss.Move { Name = "Catch", Wind = 0.7f, Danger = true, MaxDist = 2f, Mult = 1.6f, Effects = new[] { "slab" }, Weight = 0, Open = 1.2f, Clip = "grab" };   // (Yan: a noise hunt "kills you": the catch is near lethal)
        class St { public int Mode; public (int x, int y) Wp; public float NextStep, WaitUntil, StuckAt, LoseAt, RetreatUntil, CatchAt; public (int x, int y)? Heard; public bool HeardShot; public Player Target; public bool Catching, Chasing; public (int x, int y) LastSeen; public bool HasWp; public int Stuck; }
        // modes: 0 patrol, 1 investigate, 2 hunt, 3 retreat
        static readonly Dictionary<Boss.Fight, St> _st = new Dictionary<Boss.Fight, St>();
        static readonly List<(int x, int y)> _wps = new List<(int, int)>();
        public static void OnEnterZone(string zoneId) { Swarm.Reset(); Hive.Reset(); _spawnedHere = false; _drip.Clear(); _bag.Clear(); _st.Clear(); _wps.Clear(); }

        static (int x, int y)? Lm(string name) { var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == name); return l == null ? ((int, int)?)null : (l.X, l.Y); }
        /// <summary>Past the locked door: the chase corridor (horizontal: from the landmark at its west end eastward, six tiles either side).</summary>
        public static bool InChase(Player p) { var l = Lm("Chase Corridor"); return l != null && p.IsAlive() && p.X >= l.Value.x - 1 && System.Math.Abs(p.Y - l.Value.y) <= 6; }
        /// <summary>In the big room: the Autopsy Theatre's landmark is its middle.</summary>
        /// <summary>The theatre's floor, wall to wall (tiles), from its mark: 15 to each side, 11 up, 15 down (ArtSource/plans/autopsy_theatre.py).</summary>
        internal static (int x0, int y0, int x1, int y1)? InRoom() { var l = TerrainMap.ZoneId == MorgueZone ? Lm(Lair) : null; return l == null ? ((int, int, int, int)?)null : (l.Value.x - 15, l.Value.y - 11, l.Value.x + 15, l.Value.y + 15); }
        public static bool InTheatre(Player p) { var l = Lm(Lair); return l != null && p.IsAlive() && System.Math.Abs(p.X - l.Value.x) <= 15 && System.Math.Abs(p.Y - l.Value.y) <= 14; }   // (the theatre is 31 x 27 since 2026-12-17)

        public static void Tick(float dt)
        {
            if (Net.Mode == Net.Role.Client || Story.Has(Done) || Player.Current == null) return;
            if (_map != TerrainMap.ZoneId) { _map = TerrainMap.ZoneId; _spawnedHere = false; _st.Clear(); _wps.Clear(); }
            Boss.Fights.RemoveAll(f => f.Def == Def && !f.Finished && !EncounterState.Enemies.Contains(f.Unit));
            foreach (var f in Boss.Fights.Where(f => f.Def == Def && f.Stalking && !f.Gone).ToList()) if (Player.All.Any(InTheatre)) EndStalk(f);   // you reached the big room: the finale
            if (TerrainMap.ZoneId != MorgueZone || _spawnedHere || OrderlyFrame.Active || Boss.Fights.Any(f => f.Def == Def && !f.Gone)) return;
            if (!StalkerOn || !Player.All.Any(p => p.IsAlive())) return;
            BuildWaypoints();
            SpawnStalker(); _spawnedHere = true;
        }

        /// <summary>The roaming points (Yan: "patrolling the corridors and you use the rooms to dodge it"): tiles of the morgue's two corridors (dungeon_plans.py hospital_morgue: the long corridor, x 4..93, y 13..19). Rooms are never waypoints; it only goes into one to hunt or to look.</summary>
        /// <summary>The west end of the long patrol corridor (the Testing Ground puts you here).</summary>
        public static (int x, int y) PatrolStart => (6, 16);
        static readonly (int x, int y)[] CorridorPoints = { (7, 16), (17, 16), (27, 16), (37, 16), (47, 16), (57, 16), (67, 16), (77, 16), (87, 16), (92, 16) };
        static void BuildWaypoints()
        {
            _wps.Clear();
            foreach (var (x, y) in CorridorPoints) { if (x >= TerrainMap.Width || y >= TerrainMap.Height) continue; var pt = TerrainMap.FindNearestEnterable(x, y); if (!_wps.Contains(pt) && System.Math.Max(System.Math.Abs(pt.x - x), System.Math.Abs(pt.y - y)) <= 2) _wps.Add(pt); }
        }
        /// <summary>For the Testing Ground (no morgue): six walkable points on a ring round (cx, cy).</summary>
        public static void RingWaypoints(int cx, int cy, int r)
        {
            _wps.Clear();
            for (int i = 0; i < 6; i++) { double a = i * Mathf.PI / 3; _wps.Add(TerrainMap.FindNearestEnterable(cx + (int)(Mathf.Cos((float)a) * r), cy + (int)(Mathf.Sin((float)a) * r))); }
        }

        public static Boss.Fight SpawnStalker()
        {
            var p = Player.Current; (int x, int y) best = _wps.Count > 0 ? _wps[0] : (p.X + 12, p.Y);
            int bd = -1; foreach (var w in _wps) { int d = int.MaxValue; foreach (var q in Player.All) d = System.Math.Min(d, CombatantUtil.Distance(q, w.x, w.y)); if (Player.All.Count == 0) d = CombatantUtil.Distance(p, w.x, w.y); if (d > bd) { bd = d; best = w; } }   // the room farthest from every player (2026-12-10, review B7: was the host only)
            var (x2, y2) = TerrainMap.FindNearestEnterable(best.x, best.y);
            var f = Boss.Spawn(Def, x2, y2, true); f.Stalking = true; Rt.SetOffset(f.Unit, 0f, 0f); f.Unit.Alert = 0f;
            _st[f] = new St { Mode = 0, WaitUntil = Time.time + 6f, NextStep = Time.time };
            return f;
        }

        public static Boss.Fight Spawn(int x, int y, bool intro)
        {
            var f = Boss.Spawn(Def, x, y); Rt.SetOffset(f.Unit, 0f, 0f); _drip.Remove(f);
            f.NextMoveAt = Time.time + (intro ? 3.0f : 1.8f);
            if (intro)
            {
                GameLog.Event("Between the two steel tables something unfolds from the ceiling: a patient stretched into an insect, both arms grown into saw blades, a black body bag split open on its back. A bag of dark blood swings on a pole out of its spine, and the blades scream on the tiles.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.4f); Sfx.Play("saw_scrape", TacticalGridView.GridToWorld(x, y), 1f, 0f);
            }
            return f;
        }

        public static string DebugState(Boss.Fight f) { var st = State(f); return $"mode {st.Mode} wp {st.Wp} has {st.HasWp} stuck {st.Stuck} wait {st.WaitUntil - Time.time:0.0} wps {_wps.Count}"; }
        static St State(Boss.Fight f) { if (!_st.TryGetValue(f, out var st)) { st = new St { WaitUntil = Time.time + 3f }; _st[f] = st; } return st; }

        /// <summary>The finale: it stops roaming. The Orderly proper (killable, its own moves) comes for the nearest player.</summary>
        /// <summary>2026-12-17 (Yan: the big stalker goes; the swarm is the chase, see Swarm.RunTick): off. The code stays until Yan OKs deleting it (Boss.cs duel moves are dead code too).</summary>
        public static bool StalkerOn = false;
        /// <summary>The hive door has shut (Swarm.RunTick): the finale starts in the Theatre. Interim: OrderlyFrame, until the hive fight replaces it.</summary>
        public static void StartFinale()
        {
            var l = Lm(Lair); var (x, y) = TerrainMap.FindNearestEnterable(l?.x ?? 170, (l?.y ?? 19) - 8);
            if (UseHive) { Hive.Start(); return; }
            Boss.NameCard(Def.Name.ToUpperInvariant(), Def.Title); Sfx.Play("boss_sting", null, 1f, 0f);
            GameLog.Event("Then the sawing starts, and it is very close, and there is nowhere left to run.");
            OrderlyFrame.Spawn(x, y, false);
        }
        /// <summary>The hives are burnt: he comes down out of the ceiling, as far from everybody as the middle of the room allows.</summary>
        public static void Descend()
        {
            var l = Lm(Lair); int cx = l?.x ?? 169, cy = l?.y ?? 19, bx = cx, by = cy; float best = -1f;
            for (int k = 0; k < 8; k++) { var (x, y) = TerrainMap.FindNearestEnterable(cx + Mathf.RoundToInt(8f * Mathf.Cos(k * 0.785f)), cy + Mathf.RoundToInt(6f * Mathf.Sin(k * 0.785f))); float d = 99f; for (int i = 0; i < Player.All.Count; i++) if (Player.All[i].IsAlive()) d = Mathf.Min(d, CombatantUtil.Distance(Player.All[i], x, y)); if (d > best) { best = d; bx = x; by = y; } }
            Boss.NameCard(Def.Name.ToUpperInvariant(), Def.Title); Sfx.Play("boss_sting", null, 1f, 0f);
            GameLog.Event("The lamps swing. What nursed the hive lets go of the ceiling: a patient folded over backwards, two arms grown into bone saws, a bag of dark blood on a pole in his spine.");
            OrderlyFrame.Spawn(bx, by, true);
        }
        /// <summary>2026-12-17: the finale is the hive (Hive.cs), then him (Descend). false = the old frame boss (OrderlyFrame), kept reachable until Yan OKs deleting it.</summary>
        public static bool UseHive = true;

        public static void EndStalk(Boss.Fight f)
        {
            f.Stalking = false; int x = f.Unit.X, y = f.Unit.Y; Boss.Fights.Remove(f); EncounterState.Enemies.Remove(f.Unit); _st.Remove(f);      // 2026-12-16: the stalker's work is done; the finale is the frame boss OrderlyFrame (its Def and Moves below are only the stalker's now: the catch)
            Boss.NameCard(Def.Name.ToUpperInvariant(), Def.Title); Sfx.Play("boss_sting", null, 1f, 0f);
            GameLog.Event("The door at the foot of the corridor swings shut behind you, and the room goes quiet. Then the sawing starts, and it is very close, and there is nowhere left to run.");
            OrderlyFrame.Spawn(x, y, false);
        }

        /// <summary>Noise.Make: a shot or blast. A stalker within hearing goes to look (unless it is hunting or retreating).</summary>
        public static void Heard(int x, int y, int radius, ICombatant source)
        {
            if (!(source is Player)) return;
            foreach (var f in Boss.Fights) { if (f.Def != Def || !f.Stalking || f.Gone) continue; var st = State(f); if (st.Mode >= 2) continue; if (CombatantUtil.Distance(f.Unit, x, y) > radius) continue; st.Mode = 1; st.Heard = TerrainMap.FindNearestEnterable(x, y); st.HeardShot = true; st.HasWp = false; f.Unit.Alert = Mathf.Max(f.Unit.Alert, 0.55f); }   // a shot: it RUNS there
        }

        /// <summary>The first step into the chase corridor: it gives you a lead (if it is close it is set back down the long corridor), the sting, a line.</summary>
        static void BeginChase(Boss.Fight f, St st, Player runner)
        {
            var h = f.Unit; var door = Lm("Chase Corridor");
            if (door != null && CombatantUtil.Distance(h, runner) < 14) { var (bx, by) = TerrainMap.FindNearestEnterable(door.Value.x - 19, door.Value.y - 1); h.X = bx; h.Y = by; Rt.SetOffset(h, 0f, 0f); }
            h.Alert = 1f; st.HasWp = false; Sfx.Play("boss_sting", null, 0.9f, 0f, 1.1f);
            GameLog.Event("The key turns, and somewhere behind you in the corridor the sawing starts, and comes toward you. Run.");
        }

        /// <summary>Boss.Tick while it roams and nothing is in progress: senses, then patrol / investigate / hunt / retreat.</summary>
        public static void StalkTick(Boss.Fight f)
        {
            var h = f.Unit; float now = Time.time; if (f.Broken || f.Finished || !h.IsAlive()) return; var st = State(f);
            if (now < f.StaggerUntil) return;
            if (st.Catching) { st.Catching = false; st.Mode = 3; st.RetreatUntil = now + (st.Chasing ? 4f : RetreatFor); st.HasWp = false; h.Alert = 0f; h.IsAggroed = false; st.Target = null; }
            // ---- the chase: you are in the corridor past the locked door
            var runner = Player.All.FirstOrDefault(InChase);
            if (runner != null && st.Mode != 3) { if (!st.Chasing) { st.Chasing = true; BeginChase(f, st, runner); } st.Mode = 2; st.Target = runner; st.LoseAt = now + 30f; h.IsAggroed = true; h.SpottedAt = now; }
            else if (runner == null) st.Chasing = false;
            // ---- senses
            Player seen = null; float bestGain = 0f; bool sees = false;
            foreach (var p in Player.All)
            {
                if (!p.IsAlive()) continue; int d = CombatantUtil.Distance(h, p); float gain = 0f;
                bool los = d <= Sight && GameServices.Grid != null && GameServices.Grid.CheckLineOfSight(h.X, h.Y, p.X, p.Y);
                if (los)
                {
                    float light = Mathf.Clamp01(Vision.Light(p.X, p.Y)); gain = (1f - d / Sight) * (0.3f + 0.7f * light) * (p.Sneaking ? 0.5f : 1f) * (Rt.Of(p).Moving > 0 ? (Rt.Of(p).Moving > 1 ? 1.3f : 1f) : 0.6f); sees = true;
                    if (d <= 3) gain = Mathf.Max(gain, 0.8f);                                       // at arm's length it knows
                }
                else if (d <= FootstepRange && Rt.Of(p).Moving > 1 && !p.Sneaking) gain = 0.3f;          // running footsteps through a wall
                if (gain > bestGain) { bestGain = gain; seen = p; }
            }
            if (st.Mode == 3 && now < st.RetreatUntil) { }                                          // retreating: it does not notice for a while
            else if (st.Mode == 2) { if (sees && seen != null) { st.Target = seen; st.LoseAt = now + GiveUpAfter; st.LastSeen = (seen.X, seen.Y); } }
            else
            {
                if (bestGain > 0f) { h.Alert = Mathf.Min(1f, h.Alert + bestGain * 1.1f * Time.deltaTime); if (seen != null) st.LastSeen = (seen.X, seen.Y); }
                else h.Alert = Mathf.Max(0f, h.Alert - 0.25f * Time.deltaTime);
                if (h.Alert >= 1f && seen != null) { st.Mode = 2; st.Target = seen; st.LoseAt = now + GiveUpAfter; h.IsAggroed = true; h.SpottedAt = now; Sfx.Play("boss_sting", null, 0.7f, 0f, 1.2f); GameLog.Write("It has found you."); }
            }
            if (st.Mode == 3 && now >= st.RetreatUntil) { st.Mode = 0; st.HasWp = false; st.WaitUntil = now + 2f; }
            // ---- movement / the catch
            if (st.Mode == 2)
            {
                var t = st.Target; if (t == null || !t.IsAlive()) { t = Player.All.Where(p => p.IsAlive()).OrderBy(p => CombatantUtil.Distance(h, p)).FirstOrDefault(); st.Target = t; if (t == null) return; }
                h.SpottedAt = now;
                int dist = CombatantUtil.Distance(h, t);
                if (dist <= 1 && now >= st.CatchAt) { st.CatchAt = now + 4f; st.Catching = true; Boss.Begin(f, CatchMove, now, 1f); return; }
                if (now >= st.LoseAt) { st.Mode = 1; st.Heard = st.LastSeen; st.HeardShot = false; st.HasWp = false; h.IsAggroed = false; h.Alert = 0.6f; return; }   // lost you: go to where it last saw you
                if (now >= st.NextStep && dist > 1) { st.NextStep = now + (st.Chasing ? HuntStep * 1.05f : HuntStep); h.MoveToward(t.X, t.Y); }
                return;
            }
            h.IsAggroed = false;
            if (st.Mode == 1 && st.Heard != null)
            {
                var hp = st.Heard.Value; int dd = CombatantUtil.Distance(h, hp.x, hp.y);
                if (dd <= 1) { st.Heard = null; st.HeardShot = false; st.WaitUntil = now + 3f; }
                else if (now >= st.NextStep) { st.NextStep = now + (st.HeardShot ? HuntStep : PatrolStep * 0.8f); h.MoveToward(hp.x, hp.y); }
                return;
            }
            if (st.Mode == 1) { if (now >= st.WaitUntil) st.Mode = 0; return; }
            // patrol / retreat: walk to a waypoint, listen there, pick the next
            if (now < st.WaitUntil) return;
            if (!st.HasWp || CombatantUtil.Distance(h, st.Wp.x, st.Wp.y) <= 1 || st.Stuck > 12)
            {
                if (st.HasWp && st.Stuck <= 12) st.WaitUntil = now + Random.Range(2f, 4.5f);
                st.Stuck = 0; if (_wps.Count == 0) BuildWaypoints(); if (_wps.Count == 0) return;
                var cands = _wps.Where(w => CombatantUtil.Distance(h, w.x, w.y) > 3).ToList(); if (cands.Count == 0) cands = _wps;
                if (st.Mode == 3) st.Wp = cands.OrderByDescending(w => Player.All.Where(p => p.IsAlive()).Select(p => CombatantUtil.Distance(p, w.x, w.y)).DefaultIfEmpty(0).Min()).First();   // away from you
                else st.Wp = cands[Random.Range(0, cands.Count)];
                st.HasWp = true; if (now < st.WaitUntil) return;
            }
            if (now >= st.NextStep) { st.NextStep = now + PatrolStep; int x0 = h.X, y0 = h.Y; h.MoveToward(st.Wp.x, st.Wp.y); if (h.X == x0 && h.Y == y0) st.Stuck++; else st.Stuck = 0; }
        }

        static readonly Dictionary<Boss.Fight, float> _bag = new Dictionary<Boss.Fight, float>();
        /// <summary>A round in the IV bag (Ballistics: the crosshair on the upper back): ×BagMult damage, and the bag only holds BagIntegrity of it. When it is gone it bursts: no more Drip, it bleeds, and it is open for 2.5 s.</summary>
        public static float BagHit(Boss.Fight f, float raw)
        {
            if (f.Broken || f.Finished || f.Stalking) return raw; _drip.TryGetValue(f, out var d); if (d.burst) return raw;
            float left = (_bag.TryGetValue(f, out var b) ? b : BagIntegrity) - raw; _bag[f] = left;
            if (left <= 0f) BurstBag(f, "Your round tears the IV bag open. Black fluid sprays across the tiles and it screams.");
            return raw * BagMult;
        }
        static void BurstBag(Boss.Fight f, string line)
        {
            _drip.TryGetValue(f, out var d); _drip[f] = (f.Unit.Hp, d.used, true); f.Unit.StatusEffects.Bleeding = true; f.StaggerUntil = Time.time + 2.5f; f.Doing = null; f.OpenUntil = f.StaggerUntil;
            Sfx.Play("hit_hard", null, 1f, 0.03f, 0.7f); GameLog.Event(line);
        }
        public static bool BagBurst(Boss.Fight f) => _drip.TryGetValue(f, out var d) && d.burst;

        /// <summary>Phase 2 begins: it rips the room's lamp off the rail. Every placed light within the theatre goes out: you need the flashlight to read its telegraphs.</summary>
        /// <summary>Boss fx pass (2026-12-10, Yan: "the orderly needs some blood/slash like effects"): the Saw sweeps (aimed at you), the Chop cleaves where you stand. Called from Boss.Land.</summary>
        /// 2026-12-10 (Yan: make the effects match the hitboxes): called after his step-in, laid from him to the end of the blade's real reach (Melee.Shape) toward you, not onto you wherever you stand.
        public static void StrikeFx(Boss.Fight f, Player p, string kind = null)
        {
            if (f.Def != Def || p == null || f.Doing == null || f.Unit.EquippedWeapon == null) return; var h = f.Unit; kind ??= f.Doing.Name == "Chop" ? "Chop" : "Saw";
            if (f.Doing.Name != "Saw" && f.Doing.Name != "Saw Rush" && f.Doing.Name != "Chop") return;
            var (hx, hy) = Ballistics.Pos(h); var (px, py) = Ballistics.Pos(p); float dx = px - hx, dy = py - hy, l = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy));
            float reach = Melee.Shape(h.EquippedWeapon, 0, h).reach;
            CombatFx.PxAt(kind == "Chop" ? "ord_chop" : "ord_saw", h.X, h.Y, hx + dx / l * reach, hy + dy / l * reach);
        }
        public static void Phase2(Boss.Fight f)
        {
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) { return; }
            BossArt.Play(f, "lamp_tear"); for (int k = 0; k < 2; k++) CombatFx.PxAt("ord_lamp", l.X + (k * 2 - 1) * 2, l.Y - 1);   // (boss fx pass: the lamp sprays sparks)   // the blade bites the lamp rail: sparks along it
            LightMap.Snuff(l.X - 12, l.Y - 12, l.X + 12, l.Y + 12); Sfx.Play("saw_scrape", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 1f, 0f, 0.8f);
            GameLog.Event("It hooks the lamp rail with a saw blade and tears it out of the ceiling. The light goes with it.");
        }

        // ---- 2026-12-14 the hazard kit (Hazards.cs): the blow's floor marker appears at the wind-up, goes bright at the strike
        public const float SawReach = 3.4f, SawSpan = 120f, ChopAhead = 1.8f, ChopR = 1.9f, SlabLen = 3.8f, RushLen = 6f;
        static (float x, float y) _rushTo = (-1f, -1f);
        static List<Player> Targets(Boss.Fight f) => Player.All.Where(q => q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(q, f.Unit)).ToList();
        static System.Action<Hazard, Player> Blow(Boss.Fight f, float mult, float knock, System.Action<Player> extra = null) => (z, q) =>
        {
            var h = f.Unit; if (h.EquippedWeapon == null || f.Finished || f.Broken) return; int hp0 = q.Hp;
            Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, mult); } finally { Parry.Unparryable = false; }
            if (q.Hp >= hp0) return; if (knock > 0f) Rt.Knockdown(q, CombatantUtil.HasPerk(q, "Tumbler") ? knock * 0.5f : knock); extra?.Invoke(q);
        };
        static float AngTo(Boss.Fight f, Player t) { var (x0, y0) = Ballistics.Pos(f.Unit); var (tx, ty) = Ballistics.Pos(t); return Mathf.Atan2(ty - y0, tx - x0); }
        /// <summary>A lane from him toward the target (tracks until AimLock before it goes bright), stopped by walls.</summary>
        static Hazard Lane(Boss.Fight f, float now, float tele, float danger, float len, float width, string kind, Player t0, System.Action<Hazard, Player> hit, bool rush = false)
        {
            var z = Hazards.Add(HazardShape.Line, kind, "pale", now, tele, danger, 0, f); z.Width = width; z.Hit = hit; float ang = AngTo(f, t0); bool frozen = false;
            z.Upd = (th, n) =>
            {
                if (frozen) return; var (x0, y0) = Ballistics.Pos(f.Unit); var (tx, ty) = Ballistics.Pos(t0);
                if (n < th.TautAt - Hazards.AimLock) ang = Mathf.Atan2(ty - y0, tx - x0); else frozen = true;
                float dx = Mathf.Cos(ang), dy = Mathf.Sin(ang), want = rush ? Mathf.Min(len, Mathf.Sqrt((tx - x0) * (tx - x0) + (ty - y0) * (ty - y0)) + 1.5f) : len, l = 0f;
                for (; l < want; l += 0.25f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x0 + dx * l), Mathf.FloorToInt(y0 + dy * l)); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; }
                th.Ax = x0; th.Ay = y0; th.Bx = x0 + dx * l; th.By = y0 + dy * l; if (rush && frozen) _rushTo = (th.Bx, th.By);
            };
            z.Upd(z, now); return z;
        }

        /// <summary>Boss.Begin: the blow's hazards appear now and the wind-up is their telegraph.</summary>
        public static void Telegraph(Boss.Fight f, Boss.Move m, float now)
        {
            if (f.Mirror || Net.Client) return; string fx = m.Effects[0];
            if (fx == "drip") { f.ExposedFrom = now; f.ExposedUntil = f.StrikeAt + 0.4f; return; }      // squeezing the bag: he is open (x2) the whole time: the player's chance to burst it
            if (fx == "slab") return;                                                                   // the stalker's Catch stays instant (Slab)
            var ts = Targets(f); if (ts.Count == 0) return; Lay(f, fx, m, 0, now, Mathf.Max(0f, f.StrikeAt - now), ts[0]);
        }
        static void Lay(Boss.Fight f, string fx, Boss.Move m, int hi, float now, float tele, Player t0)
        {
            float mult = Boss.MultOf(m, hi); var h = f.Unit;
            if (fx == "osaw")
            {
                var (hx, hy) = Ballistics.Pos(h); var z = Hazards.Add(HazardShape.Cone, "cone", "pale", now, tele, 0.3f, 0, f); z.Span = SawSpan; z.R = SawReach; z.Sight = true; z.Hit = Blow(f, mult, 0f); float a = AngTo(f, t0) * Mathf.Rad2Deg;
                z.Upd = (th, n) => { var (x, y) = Ballistics.Pos(f.Unit); th.Ax = x; th.Ay = y; if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = Ballistics.Pos(t0); a = Mathf.Atan2(ty - y, tx - x) * Mathf.Rad2Deg; } th.Angle = a; };
                z.Upd(z, now); _ = hx; _ = hy;
            }
            else if (fx == "ochop")
            {
                var z = Hazards.Add(HazardShape.Disc, "disc", "pale", now, tele, 0.35f, 0, f); z.R = ChopR; z.Sight = true; z.Hit = Blow(f, mult, 0.6f); float a = AngTo(f, t0);
                z.Upd = (th, n) => { var (x, y) = Ballistics.Pos(f.Unit); if (n < th.TautAt - Hazards.AimLock) { var (tx, ty) = Ballistics.Pos(t0); a = Mathf.Atan2(ty - y, tx - x); } th.Ax = x + Mathf.Cos(a) * ChopAhead; th.Ay = y + Mathf.Sin(a) * ChopAhead; };
                z.Upd(z, now);
            }
            else if (fx == "oslab") Lane(f, now, tele, 0.3f, SlabLen, 1.5f, "lane", t0, Blow(f, mult, 1.2f, q => { CombatFx.PxAt("ord_slash", q.X, q.Y); Boss.DragTo(h, q, 1.5f); Sfx.Play("hit_hard", null, 1f, 0.03f); GameLog.Write("Thin grey legs close on you, lift you and slam you down on the tiles."); }));
            else if (fx == "olash") Lane(f, now, tele, 0.3f, LashRange + 1f, 1.1f, "lane", t0, Blow(f, mult, 0f, q => { Boss.DragTo(h, q, LashDrag); GameLog.Write("The tubes lash round your legs and haul you across the floor."); }));
            else if (fx == "orush") { _rushTo = (-1f, -1f); Lane(f, now, tele, 0.35f, RushLen, 1.7f, "rush", t0, Blow(f, mult, 0f), true); }
        }

        /// <summary>Boss.Land: the sounds and strips; the blow itself is the hazard going bright. A string lays its next hazard here.</summary>
        public static void Land(Boss.Fight f, Boss.Move m, string fx, int hi)
        {
            if (f.Mirror || Net.Client) return; float now = Time.time; var h = f.Unit; var ts = Targets(f); var t = ts.Count > 0 ? ts[0] : null;
            if (fx == "olash") { Sfx.Play("drip_squeeze", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.05f, 0.7f); if (t != null) { CombatFx.Push("tubelash", h, t, null).Now = true; CombatFx.PxAt("ord_lash", h.X, h.Y, t.X + 0.5f, t.Y + 0.5f); } }
            else if (fx == "osaw" || fx == "ochop") { if (t != null) StrikeFx(f, t, fx == "ochop" ? "Chop" : "Saw"); }
            else if (fx == "orush" && _rushTo.x >= 0f) { int x = Mathf.FloorToInt(_rushTo.x), y = Mathf.FloorToInt(_rushTo.y); if (TerrainMap.CanEnterTile(x, y) && TerrainMap.UnitAt(x, y, h) == null) { h.X = x; h.Y = y; Rt.SetOffset(h, _rushTo.x - x - 0.5f, _rushTo.y - y - 0.5f); } }
            if (hi + 1 < m.Hits && t != null) Lay(f, m.Effects[System.Math.Min(hi + 1, m.Effects.Length - 1)], m, hi + 1, now, Mathf.Max(Hazards.MinTele, Boss.GapBefore(m, hi + 1) * f.MoveSpeed), t);
            else { f.ExposedFrom = now; f.ExposedUntil = now + m.Open * f.MoveSpeed; }
        }

        /// <summary>Boss.Begin of the Drip: remember his health, to see whether the bag bursts.</summary>
        public static void DripBegins(Boss.Fight f) { _drip.TryGetValue(f, out var d); _drip[f] = (f.Unit.Hp, d.used, d.burst); }
        public static int DripsUsed(Boss.Fight f) => _drip.TryGetValue(f, out var d) ? d.used : 0;
        public static bool Burst(Boss.Fight f) => _drip.TryGetValue(f, out var d) && d.burst;
        /// <summary>The Drip's blow: he mends DripHeal of his health, unless he lost DripBreak of it since he began (the bag burst), or he has used it DripMax times.</summary>
        public static void Drip(Boss.Fight f)
        {
            var h = f.Unit; _drip.TryGetValue(f, out var d);
            if (d.burst || d.used >= DripMax) { GameLog.Write("It squeezes the bag. Nothing comes out of it."); return; }
            if (d.hp - h.Hp >= Def.Hp * DripBreak) { _drip[f] = (h.Hp, d.used, true); h.StatusEffects.Bleeding = true; GameLog.Event("The IV bag bursts. Black fluid sprays over the tiles, and it bleeds."); CombatFx.PxAt("ord_bag", h.X, h.Y); return; }
            Sfx.Play("drip_squeeze", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.05f);
            int heal = Mathf.RoundToInt(Def.Hp * DripHeal); h.Hp = Mathf.Min(h.MaxHp, h.Hp + heal); _drip[f] = (h.Hp, d.used + 1, false);
            GameLog.Write("It squeezes the bag on its pole. Dark fluid runs down the tube into it, and it straightens.");
        }

        /// <summary>The Grab's blow: whoever is in front of him is caught, slammed down (knocked down 1.2 s) and pulled to his feet.</summary>
        public static void Slab(Boss.Fight f, Player p, Boss.Move m, int hi)
        {
            var h = f.Unit; if (p == null || h.EquippedWeapon == null || CombatantUtil.Distance(h, p) > 2) return;
            if (Rt.Of(p).Diving || Rt.Untouchable(p)) { GameLog.Write("DODGED!"); CombatFx.Push("dodge", p, h, null).Now = true; return; }
            int hp0 = p.Hp; Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, p, Boss.MultOf(m, hi)); } finally { Parry.Unparryable = false; }
            if (p.Hp < hp0) { CombatFx.PxAt("ord_slash", p.X, p.Y); Rt.Knockdown(p, 1.2f); Boss.DragTo(h, p, 1.5f); Sfx.Play("hit_hard", null, 1f, 0.03f); GameLog.Write("Thin grey legs close on you, lift you and slam you down on the tiles."); }
        }

        static void Defeated(Player p, HumanEnemy h)
        {
            h.Inventory.Items.Add(new InventoryItem { Id = "orderly_tag", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 0.1f, Price = 4200 });
            Story.Journal("The Orderly: something that had been a patient and had become an insect kept the Hospital Morgue. It is down. Its ward name tag reads a name nobody has said in years.");
            GameLog.Event("Its legs fold one by one. The IV pole tips over and rings on the tiles, and the face on its belly goes on screaming without a sound.");
        }
    }
}
