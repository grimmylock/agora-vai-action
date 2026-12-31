// Boss: the PALLID ELDER (Tier 1, the Secret Cave's Mutant Den; Yan renamed Mother Hollow on 2026-12-04, the class and the flag keep the old name for saves). A tall, fragile Pallid Prowler that keeps his distance.
// 2026-12-15 REMAKE (Yan: all mutant bosses but the brain are bad; Enter the Gungeon / Binding of Isaac; BOSS_REMAKE_ASSESSMENT_2026-12-15.md): no longer a Boss.cs duel with floor zones. He runs on the BOSS FRAME + BULLET KIT
// (BossFrame.cs, BulletKit.cs, the vat brain's loop made reusable): he never walks, the sprite is the tell (head down = a spit or a jet, head thrown up = a lob or a howl), what he fires travels, cover wears away, and he can be
// shot the whole fight. His clips are the old Pixel Lab strips (BossArt "pallid_elder"); the art faces right and he turns to his target only when a volley begins, never mid-move (BossFrame.FaceTarget).
// His own: ACID (BulletKit Look Acid: green blobs that drip), and three things no other boss has:
//  - the HOSE (Pat.Hose): the beam clip's jet as bullets, one every 0.07 s while the aim sweeps across you; cover stops it, one gap to slip through
//  - the SLICK (Pat.Slick): acid lobbed over everything; each blob lands after 1.4 s (a ring marks the spot), splashes, then lies as a pool for 7 s that burns whoever stands in it and EATS THE COVER under it
//  - the DEN ANSWERS: the three burrows that open on the den (the dark niches' tunnels). The howl marks a lane from a burrow and Prowlers charge down it; from the third crack the burrows themselves spit: three fans converge on where you stood
// Moves by crack (BagByPhase): 0 spit (fan), dribble (wave), HOSE, SLICK, hop | 1 + HOWL (brood), drool (arcing tears) | 2 + retch (ring with a gap), downpour (marked acid drops) | 3 + CROSSFIRE. He hops between four anchors of the den (fade, gone, lands).
// Co-op: the frame and the bullets ride the snapshot as events (NetWorld.WriteBullets); he is a database mirror (NetWorld "special" pallid_elder) that turns where the host turns (frame flag); the lane markers ride the hazard block; the brood are ordinary mirrored mutants.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class MotherHollow
    {
        public const string Lair = "Mutant Den", Zone = "secret_cave", Done = "mother_hollow_done", Trophy = "Pallid Elder's Skull", Name = "Pallid Elder", ArtKey = "pallid_elder"; public const byte Acid = 2;   // BulletKit Look 2: green blobs (CombatFxView.DrawBullets)
        public const float ChestDown = 0.92f;      // seconds into the death clip when his chest hits the floor
        public const float WakeRange = 10f, BroodMinDistance = 9f, DeathFor = 2.4f;
        public const float MouthDX = 1.5f, MouthDY = 1.25f;           // tiles from his feet to his mouth, forward and up (the jet leaves from there)
        public const float LobDX = 0.8f, LobDY = 2.5f, LobSeconds = BulletKit.SlickFlight;   // the howl pose: head thrown up (measured on boss_pallid_elder_howl frame 4 at his 0.8 scale); lobs leave from here
        public const int BroodPhase1 = 2, BroodPhase2 = 3, BroodCap = 4, MaxHp = 30800;   // co-op: +1 brood per extra living player (counted when the fight starts / when the howl runs)
        public const float LaneWidth = 1.4f, ChargeStep = 1f / 6f, BroodRunSeconds = 0.22f * (BroodPhase2 - 1) + 14f * ChargeStep + 0.3f;
        public static readonly List<Mutant> Brood = new List<Mutant>();

        public static readonly MutantDef Def = new MutantDef { Name = Name, Tier = 1, Hp = MaxHp, PhysDR = 0.0f, AnomDR = 0.0f, Ap = 0, Mp = 0, Ac = 10, AttackDamage = 0, Behavior = "boss", PanicThreshold = 0f };
        static MotherHollow()   // he is hit on his drawn outline (HitProfiles are keyed by the art; a Mutant is keyed by its def's name)
        {
            string from = "boss:" + ArtKey; var P = HitProfiles.All;
            if (P.ContainsKey(from)) P[Name] = P[from]; if (HitProfiles.Centre.ContainsKey(from)) HitProfiles.Centre[Name] = HitProfiles.Centre[from]; if (HitProfiles.Runs.ContainsKey(from)) HitProfiles.Runs[Name] = HitProfiles.Runs[from];
        }

        static readonly Dictionary<string, Pat> Pats = new Dictionary<string, Pat> { ["spit"] = Pat.Fan, ["dribble"] = Pat.Wave, ["hose"] = Pat.Hose, ["slick"] = Pat.Slick, ["drool"] = Pat.Curl, ["retch"] = Pat.GapRing, ["downpour"] = Pat.Rain };
        public static readonly string[][] Bag = { new[] { "spit", "dribble", "hose", "slick", "hop" }, new[] { "brood", "drool" }, new[] { "retch", "downpour" }, new[] { "crossfire" } };
        internal static readonly (int dx, int dy)[] AnchorAt = { (0, 0), (-9, -3), (9, -3), (0, 6) };                 // from the Mutant Den's mark
        static readonly (int dx, int dy)[] MouthAt = { (-13, 5), (-8, 8), (14, 5) };                          // where the west, south and east burrows open on the den (secret_cave_v2.py), from the same mark
        public static float WindOf(string k) => k == "brood" ? 1.0f : k == "crossfire" ? 0.9f : k == "hose" || k == "retch" ? 0.8f : k == "slick" || k == "drool" || k == "downpour" ? 0.7f : 0.6f;          // 2026-12-31: a little longer: each can be told by his body
        public static bool LobKind(string k) => k == "slick" || k == "drool" || k == "retch" || k == "downpour" || k == "brood" || k == "";   // head thrown up (the howl clip); the others lower the head (the beam clip)

        public static BossFrame Current { get { var f = BossFrame.Current; return f != null && !f.IsMirror && f.Unit?.Db == Def ? f : null; } }
        public static BossFrame Shown { get { var f = BossFrame.Current; return f != null && f.Unit?.Db == Def ? f : null; } }
        public static bool Active => Shown != null;

        // ---------------- the fight ----------------
        sealed class Charge { public Mutant M; public List<(int x, int y)> Path; public int I; public float Next; }
        static readonly List<Charge> Charges = new List<Charge>();
        static readonly List<(float at, System.Action run)> Later = new List<(float, System.Action)>();
        static readonly List<(Hazard h, int mx, int my)> Lanes = new List<(Hazard, int, int)>();      // the markers of the move that is winding up (a howl or a crossfire: never together)
        static bool _spawnedHere; static int _stage; static float _dyingAt = -1f;
        public static bool Charging(ICombatant u) { if (Charges.Count == 0 || !(u is Mutant m)) return false; for (int i = 0; i < Charges.Count; i++) if (Charges[i].M == m) return true; return false; }
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; Brood.Clear(); Later.Clear(); Charges.Clear(); Lanes.Clear(); _dyingAt = -1f; _stage = 0; _at = 0; _thud = false; _air = false; _leap = 0f; _slam = null; }

        /// <summary>Rt.WorldTick: his own frame (the brood, the cracks, the end) and, once her time has come, wake him when a player comes near the den.</summary>
        public static void Tick(float dt)
        {
            Brood.RemoveAll(m => m == null || !m.IsAlive() || !EncounterState.Enemies.Contains(m));
            var cur = Current; if (cur != null) { if (cur.Drained) TickEnd(cur); else TickFight(cur); } else if (!Net.Client) { Later.Clear(); Charges.Clear(); Lanes.Clear(); }
            if (Net.Mode == Net.Role.Client || TerrainMap.ZoneId != Zone || Story.Has(Done) || Player.Current == null) return;
            if (!(Story.Step("culvert") >= 4 && Story.Step("brute2") != 1)) return;                                    // the Brute's den first
            if (_spawnedHere || BossFrame.Current != null) return;
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= WakeRange)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y - 1);
            Spawn(x, y, true); _spawnedHere = true;
        }

        public static BossFrame Spawn(int x, int y, bool intro)
        {
            var u = new Mutant(Name, x, y, Def) { Hp = MaxHp, MaxHp = MaxHp }; EncounterState.Enemies.Add(u); Rt.SetOffset(u, 0f, 0f); Later.Clear(); Charges.Clear(); Lanes.Clear(); _dyingAt = -1f; _stage = 0; _at = 0; _thud = false; _air = false; _leap = 0f; _slam = null;
            var f = BossFrame.Begin(u, MaxHp); BulletKit.Tint = "acid"; BulletKit.Shelter = true;
            f.WakeReach = WakeRange; f.Look = Acid; f.FaceTarget = true; f.RotateTargets = true; f.Swivel = true;  f.EmitDy = -1f; f.GapBase = 5.2f; f.GapStep = 0.6f; f.TwinFrom = 2;       // gentler than the brain (2.2 / 0.3): he is the first boss a player meets
            f.Heavy = k => k == "hose" || k == "slick" || k == "brood" || k == "crossfire" || k == "hop"; f.BagByPhase = Bag; f.Wind = WindOf;
            var anchors = new List<(int x, int y)>(); foreach (var (dx, dy) in AnchorAt) { var a = TerrainMap.FindNearestEnterable(x + dx, y + dy); if (!anchors.Contains(a)) anchors.Add(a); }
            f.Anchors = anchors.ToArray(); f.At = 0; f.HomeX = f.Anchors[0].x; f.HomeY = f.Anchors[0].y; u.X = f.HomeX; u.Y = f.HomeY;
            f.Telegraph = Telegraph; f.Act = Act;
            f.OnStart = fr => { int n = LivingPlayers(); Boss.NameCard(Name.ToUpperInvariant(), "TOO TALL TO BE HUNTED"); };
            f.OnDrained = fr => { _dyingAt = Time.time; Hazards.Reset(); Lanes.Clear(); Later.Clear(); Charges.Clear(); foreach (var b in Brood) if (b.IsAlive()) b.IsAggroed = false; GameLog.Event("Its long legs fold under it, one joint at a time. In the dark the brood stops moving, then scatters."); };
            if (intro)
            {
                GameLog.Event("Something stands up in the dark of the den, one long joint at a time. It has been watching you cross the floor. Green light leaks out of its jaw.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.2f);
            }
            return f;
        }

        static int LivingPlayers() { int n = 0; for (int i = 0; i < Player.All.Count; i++) if (Player.All[i].IsAlive()) n++; return System.Math.Max(1, n); }
        public static int Cap => BroodCap + LivingPlayers() - 1;
        static List<Player> Targets(BossFrame f) => Player.All.Where(q => q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(q, f.Unit)).ToList();
        /// <summary>One of them, for the view (every machine).</summary>
        internal static bool Burrow(int i, out float x, out float y) { x = y = 0f; if (_lairIn != TerrainMap.ZoneId) { _lairIn = TerrainMap.ZoneId; _lair = null; var all = TerrainMap.Landmarks; for (int k = 0; all != null && k < all.Count; k++) if (all[k].Name == Lair) _lair = all[k]; } if (_lair == null) return false; x = _lair.X + MouthAt[i].dx + 0.5f; y = _lair.Y + MouthAt[i].dy + 0.5f; return true; }
        static string _lairIn; static LandmarkInstance _lair;
        /// <summary>The three burrow mouths on the den's edge (tile centres): the den's mark + MouthAt (the dark niches' tunnels open there).</summary>
        static List<(int x, int y)> Mouths(BossFrame f)
        {
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); int cx = l != null ? l.X : f.Anchors[0].x, cy = l != null ? l.Y : f.Anchors[0].y;
            var r = new List<(int, int)>(); foreach (var (dx, dy) in MouthAt) r.Add(TerrainMap.FindNearestEnterable(cx + dx, cy + dy)); return r;
        }

        /// <summary>A move begins winding up: the howl and the crossfire mark their lanes on the floor (faint lines from a burrow, aimed at you until just before the release).</summary>
        static void Telegraph(BossFrame f, BossFrame.Move m, Player t0)
        {
            // 2026-12-27: one brood at a time (Yan on the Gaunt: constant adds he could not deal with). While any of the last one lives, the howl's turn goes to the drool.
            if (m.Kind == "brood" && Brood.Any(b => b.IsAlive() && EncounterState.Enemies.Contains(b))) { m.Kind = "drool"; return; }
            if (m.Kind != "brood" && m.Kind != "crossfire") return;
            Lanes.Clear(); float now = Time.time, tele = m.WindUntil - now; var ts = Targets(f); if (ts.Count == 0) return;
            var all = Mouths(f);
            if (m.Kind == "brood")
            {
                var far = all.Where(l => ts.All(p => Mathf.Sqrt((p.X - l.x) * (p.X - l.x) + (p.Y - l.y) * (p.Y - l.y)) >= BroodMinDistance)).ToList(); if (far.Count > 0) all = far;
                all = all.OrderBy(_ => Random.value).Take(f.Phase >= 1 ? 2 : 1).ToList();
            }
            for (int i = 0; i < all.Count; i++)
            {
                var (x, y) = all[i]; var tg = ts[System.Math.Min(i, ts.Count - 1)];
                // a marker, never "danger": the howl's lane stays faint until the last Prowler has run it, then stops aiming just before the release
                var z = Lane(f, now, tele + (m.Kind == "brood" ? BroodRunSeconds : 0f), 0f, x + 0.5f, y + 0.5f, () => Ballistics.Pos(tg.IsAlive() ? tg : ts[0]), 3f, 14f, LaneWidth, null, m.WindUntil - Hazards.AimLock);
                Lanes.Add((z, x, y));
            }
        }

        /// <summary>What a move does on release.</summary>
        static void Act(BossFrame f, BossFrame.Move m, Player t, float now)
        {
            var h = f.Unit; var pos = TacticalGridView.GridToWorld(h.X, h.Y);
            if (m.Kind == "brood") { CombatFx.SoundAt("mother_howl", h.X, h.Y); Shake(0.1f); CombatFx.PxAt("elder_howl", h.X, h.Y); SendBrood(f, now); f.Done(m, now); return; }
            if (m.Kind == "crossfire")
            {
                foreach (var (z, mx, my) in Lanes) { BulletKit.Emit(Pat.Fan, mx + 0.5f, my + 0.5f, 0f, z.Bx, z.By, f.Phase, f.Look); Sfx.Play("acid_spit", TacticalGridView.GridToWorld(mx, my), 0.9f, 0.05f); }
                Lanes.Clear(); f.Done(m, now); return;
            }
            bool lob = LobKind(m.Kind); f.EmitDx = lob ? LobDX : MouthDX; f.EmitDy = -(lob ? LobDY : MouthDY);
            if (LivePallidElder.Mouth(f.Unit, m.Kind, out float mx_, out float my_)) { var (ux, uy) = Ballistics.Pos(f.Unit); f.EmitDx = (mx_ - ux) * (f.FaceLeft ? -1f : 1f); f.EmitDy = my_ - uy; }          // 2026-12-31: the live body: out of his mouth, whichever way he looks (Yan: OK)
            f.Emit(Pats[m.Kind], t); f.EmitDx = 0f; f.EmitDy = -1f;                                                       // (the cover pulse comes from his middle)
            Sfx.Play("acid_spit", pos, 1f, 0.04f); f.Done(m, now); if (m.Kind == "hose" || m.Kind == "retch") f.Next += m.Kind == "hose" ? 1.6f : 1f;          // 2026-12-31: spent, he hangs his head: your turn
        }

        static void SendBrood(BossFrame f, float now)
        {
            var mine = Lanes.ToList(); Lanes.Clear();
            int want = Mathf.Min(f.Phase >= 1 ? BroodPhase2 : BroodPhase1, Cap - Brood.Count);
            if (mine.Count == 0 || want <= 0) { GameLog.Write("He howls. Nothing more is left in the dark to answer."); return; }
            for (int k = 0; k < want; k++) { var l = mine[k % mine.Count]; Later.Add((now + 0.22f * k, () => SpawnCharger(f, l.h, l.mx, l.my))); }
            GameLog.Write($"The den answers: {want} pale shapes come down the lane.");
        }

        static void SpawnCharger(BossFrame f, Hazard lane, int nx, int ny)
        {
            if (f.Drained || Brood.Count >= Cap) return;
            var db = MutantDatabase.Tiers["tier1"]["PallidProwler"]; var (x, y) = TerrainMap.FindNearestEnterable(nx, ny); if (TerrainMap.UnitAt(x, y, null) != null) return;
            var m = EncounterGeneration.CreateMutantFromDb(db, x, y); m.IsAggroed = true; Rt.SetOffset(m, 0f, 0f); EncounterState.Enemies.Add(m); Brood.Add(m);
            Charges.Add(new Charge { M = m, Path = TilesAlong(lane.Ax, lane.Ay, lane.Bx, lane.By), Next = Time.time });
        }

        /// <summary>A dashed lane from (x0,y0) toward `aim` and a little past it (at most `max` tiles, stopped by walls). A marker unless it is given a Hit. (The Gallery Choir's grasp uses it too.)</summary>
        public static Hazard Lane(object owner, float now, float tele, float danger, float x0, float y0, System.Func<(float x, float y)> aim, float extend, float max, float width, System.Action<Hazard, Player> hit, float lockAt = -1f)
        {
            var z = Hazards.Add(HazardShape.Line, hit == null ? "lane" : "rush", "acid", now, tele, danger, 0, owner); z.Width = width; z.Hit = hit; float ang = 0f;
            if (lockAt < 0f) lockAt = z.TautAt - Hazards.AimLock;
            z.Upd = (th, n) =>
            {
                if (n < lockAt) { var (tx, ty) = aim(); ang = Mathf.Atan2(ty - y0, tx - x0) * Mathf.Rad2Deg; float d = Mathf.Sqrt((tx - x0) * (tx - x0) + (ty - y0) * (ty - y0)); th.R = Mathf.Min(max, d + extend); }
                float len = Mathf.Min(th.R, WeaverBoss.WallLen(x0, y0, ang, max)), r = ang * Mathf.Deg2Rad; th.Ax = x0; th.Ay = y0; th.Bx = x0 + Mathf.Cos(r) * len; th.By = y0 + Mathf.Sin(r) * len;
            };
            z.Upd(z, now); return z;
        }

        /// <summary>The tiles under a line, in order, no repeats.</summary>
        public static List<(int x, int y)> TilesAlong(float ax, float ay, float bx, float by)
        {
            var list = new List<(int x, int y)>(); float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy); int n = Mathf.Max(1, Mathf.CeilToInt(len / 0.4f));
            for (int i = 0; i <= n; i++) { var t = (Mathf.FloorToInt(ax + dx * i / n), Mathf.FloorToInt(ay + dy * i / n)); if (list.Count == 0 || list[list.Count - 1] != t) list.Add(t); }
            return list;
        }

        /// <summary>Host, every frame of the fight: scheduled spawns, the charging Prowlers, the cracks' effects.</summary>
        static void TickFight(BossFrame f)
        {
            if (Net.Client) return; float now = Time.time;
            if (f.HoppingOut && _slam == null) { var to = f.Anchors[f.At]; _slam = Hazards.Add(HazardShape.Disc, "slam", "bone", now, Mathf.Max(0.6f, f.HopUntil - now + LeapTime), 0.3f, SlamDamage, f); _slam.Ax = to.x + 0.5f; _slam.Ay = to.y + 0.5f; _slam.R = SlamR; _slam.Say = "The Pallid Elder comes down on you"; } else if (!f.HoppingOut && !_air) _slam = null;          // 2026-12-31: where he will come down is marked, and hurts
            if (f.At != _at) { if (!f.HoppingOut) { var from = f.Anchors[_at]; _at = f.At; Landed(f, from.x, from.y); } }      // (At changes when the hop is chosen, the landing is when HoppingOut ends)
            if (_air) Touchdown(f);
            for (int i = 0; i < Later.Count; i++) if (now >= Later[i].at) { var r = Later[i].run; Later.RemoveAt(i--); r(); }
            for (int i = 0; i < Charges.Count; i++)                                                           // the Prowlers: down the lane at 6 tiles a second, then the usual brain takes over
            {
                var c = Charges[i];
                if (c.M == null || !c.M.IsAlive()) { Charges.RemoveAt(i--); continue; }
                Player near = null; for (int k = 0; k < Player.All.Count; k++) { var q = Player.All[k]; if (q.IsAlive() && CombatantUtil.Distance(q, c.M) <= 1) { near = q; break; } }
                if (near != null) { if (!Rt.Untouchable(near) && !Body.Down(near)) { c.M.Attack(near); RtAi.Hold(c.M, 1.2f); CombatFx.PxAt("prowler_bite", c.M.X, c.M.Y, near.X + 0.5f, near.Y + 0.5f); } Charges.RemoveAt(i--); continue; }   // the run ends next to you with one bite
                if (c.I >= c.Path.Count) { Charges.RemoveAt(i--); continue; }
                if (now < c.Next) continue; c.Next = now + ChargeStep; var t = c.Path[c.I++];
                if (TerrainMap.CanEnterTile(t.x, t.y) && TerrainMap.UnitAt(t.x, t.y, c.M) == null) { c.M.X = t.x; c.M.Y = t.y; } else Charges.RemoveAt(i--);
            }
            if (f.Phase > _stage)
            {
                _stage = f.Phase; { Player on = null; for (int i = 0; i < Player.All.Count; i++) { var q = Player.All[i]; if (q.IsAlive() && !Body.Down(q) && (on == null || CombatantUtil.Distance(q, f.Unit) < CombatantUtil.Distance(on, f.Unit))) on = q; } if (on != null) { var (bx, by) = Ballistics.Pos(f.Unit); var (tx, ty) = Ballistics.Pos(on); BulletKit.Emit(Pat.Fall, bx, by, 0f, tx, ty, f.Phase, f.Look); } }          // 2026-12-31: his scream brings stones down from the roof: they hurt, and they are the new cover
                CombatFx.PxAt("elder_stage", f.Unit.X, f.Unit.Y); Shake(0.2f); CombatFx.SoundAt("mother_howl", f.Unit.X, f.Unit.Y, 0.7f, 1.35f);
                if (_stage == 3) { Boss.Splash("PHASE 4", "The dark niches are open."); CombatFx.SoundAt("boss_sting", f.Unit.X, f.Unit.Y, 0.8f, 1.25f); CombatFx.Push("aura", f.Unit, null, null).Now = true; GameLog.Event("Green light climbs its throat. The burrows round the den begin to glow."); }
            }
        }

        public const float SlamR = 1.9f, LeapTime = 0.42f; public const int SlamDamage = 130; static Hazard _slam;
        /// <summary>A stone has come down (BulletKit.Drops, every machine): the sound, the shake, the dust.</summary>
        internal static void Fallen(float x, float y, bool stays) { if (!LivePallidElder.On) CombatFx.PxAt("gaunt_rock", Mathf.FloorToInt(x), Mathf.FloorToInt(y)); LivePallidElder.StoneDown(x, y, stays); }
        static int _at; static bool _thud, _air;
        static void Shake(float amp) { foreach (var q in Player.All) { var fx = CombatFx.Push("camshake", q, null); fx.Seconds = amp; fx.Now = true; } }
        /// <summary>The hop's end: the view draws the slide to the new anchor as a leap (LiftOf); this is the dust and the thud when it comes down.</summary>
        static void Landed(BossFrame f, int fromX, int fromY)
        {
            CombatFx.SoundAt("hz_whoosh_heavy", fromX, fromY, 0.8f, 1f); CombatFx.PxAt("gaunt_rock", fromX, fromY); _air = true;
        }
        static void Touchdown(BossFrame f)
        {
            var u = f.Unit; var (ox, oy) = Rt.Offset(u); if (ox * ox + oy * oy > 0.25f) return;      // still sliding in
            _air = false; CombatFx.PxAt("elder_slam", u.X, u.Y); CombatFx.SoundAt("hz_slam_dull", u.X, u.Y); Shake(0.15f);
        }

        /// <summary>The end: held at 1 HP while the death clip plays, then he is gone for good.</summary>
        static void TickEnd(BossFrame f)
        {
            if (Net.Client) return;
            if (_dyingAt < 0f) _dyingAt = Time.time;
            if (!_thud && Time.time - _dyingAt >= ChestDown) { _thud = true; CombatFx.PxAt("elder_slam", f.Unit.X, f.Unit.Y); CombatFx.PxAt("acid_splash", f.Unit.X + (f.FaceLeft ? -2 : 2), f.Unit.Y); CombatFx.SoundAt("hz_slam_heavy", f.Unit.X, f.Unit.Y); Shake(0.25f); }
            if (Time.time - _dyingAt < DeathFor) return;
            EncounterState.Enemies.Remove(f.Unit); BossFrame.Reset(); BulletKit.Reset(); Story.Set(Done);
            foreach (var p in Player.All) p.AddItem(new InventoryItem { Id = "mother_hollow_skull", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 2.5f, Price = 1800 });
            Story.Journal("The Pallid Elder: something tall that kept its distance lived in the Secret Cave's Mutant Den. It is dead. Its skull is worth something to the right buyer.");
            TurnLoop.CheckCombatEnd();
        }

        // ---------------- the picture (UnitSprites.For) ----------------
        static float _windFrom = -99f, _deadAt = -1f, _windLen = 0.6f; static bool _wasWinding; static string _clip = "beam";
        /// <summary>His picture this frame: the death clip once drained; walking as he gathers to hop; while winding up the clip of what he is about to do (head down for a spit or a jet, thrown up for a lob or a howl), its lead-up stretched
        /// to the wind-up so the release lands on the clip's hit frame; else the idle loop. He turns only between volleys (BossFrame.FaceLeft).</summary>
        public static Sprite Sprite()
        {
            var a = BossArt.Of(ArtKey); var f = Shown; if (a == null || f == null) return null; float now = Time.time;
            if (f.Drained)
            {
                if (_deadAt < 0f) _deadAt = now; var ds = BossArt.Frames(a, "death"); if (ds == null) return null;
                int di = a.Clips["death"].IndexAt(now - _deadAt); return ds[di < 0 ? ds.Length - 1 : Mathf.Min(di, ds.Length - 1)];
            }
            _deadAt = -1f;
            // 2026-12-27: the hop is a coil, a leap and a landing (the coil re-uses the death clip's collapse frame: folded hind legs, head low)
            float lift = LiftOf(f.Unit);
            if (lift > 0.1f) { var ws = BossArt.Frames(a, "walk"); if (ws != null) return ws[Mathf.Min(LeapFrame, ws.Length - 1)]; }
            if (f.HoppingOut && now >= _coilAt) { var cf = BossArt.Frames(a, "death"); if (cf != null && cf.Length > CoilFrame) return cf[CoilFrame]; }
            if (!f.HoppingOut) _coilAt = now + CoilAfter;
            if (f.Phase > _shown) _hurtFrom = now; _shown = f.Phase;                       // each crack flinches him before the howl
            if (a.Clips.TryGetValue("hurt", out var hc)) { int hi = hc.IndexAt(now - _hurtFrom); if (now - _hurtFrom >= 0f && hi >= 0) { var hs = BossArt.Frames(a, "hurt"); if (hs != null) return hs[Mathf.Min(hi, hs.Length - 1)]; } }
            bool w = f.Winding && !f.HoppingOut;
            if (w && !_wasWinding) { _windFrom = now; string d = f.Doing; _clip = LobKind(d) ? "howl" : "beam"; _windLen = d == "" ? f.PulseWind : WindOf(d); }
            _wasWinding = w;
            if (a.Clips.TryGetValue(_clip, out var c))
            {
                float t = now - _windFrom, pre = Mathf.Max(0.05f, c.PreHitSeconds); t = t < _windLen ? t * pre / _windLen : pre + (t - _windLen);   // the lead-up fits the wind-up, the rest plays at its own pace
                int ci = c.IndexAt(t); if (ci >= 0) { var cs = BossArt.Frames(a, _clip); if (cs != null) return cs[Mathf.Min(ci, cs.Length - 1)]; }
            }
            var ids = BossArt.Frames(a, "idle"); if (ids == null) return null; return ids[Mathf.Clamp(a.Clips["idle"].IndexAt(now), 0, ids.Length - 1)];
        }
        const int LeapFrame = 5, CoilFrame = 2; const float CoilAfter = 0.2f;
        static float _coilAt, _hurtFrom = -99f, _leap; static int _shown;
        /// <summary>How high (tiles) he is drawn and hit while he leaps: an arc over the slide from one anchor to the next (the slide is his offset from the tile he has landed on, so it is the same on the host and a friend's screen).</summary>
        public static float LiftOf(ICombatant u)
        {
            if (OrderlyRoach.On) return OrderlyRoach.LiftOf(u);          // (the live Orderly on a wall or in the air)
            var f = Shown; if (f == null || f.Unit != u || f.Drained) return 0f;
            var (ox, oy) = Rt.Offset(u); float len = Mathf.Sqrt(ox * ox + oy * oy);
            if (len < 0.3f) { _leap = 0f; return 0f; }
            _leap = Mathf.Max(_leap, len); float p = 1f - len / _leap;
            return Mathf.Min(1.4f, _leap * 0.16f) * 4f * p * (1f - p);
        }
    }
}
