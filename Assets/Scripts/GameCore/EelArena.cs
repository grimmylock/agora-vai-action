// 2026-11-30: the game-side driver of the new eel fight (EelDeck.cs = the logic, EelFightSpec.cs = the numbers). It lives in the redone Depths level 3 (plan letters: the four poles are 'Ξ'; the core's
// origin is found from them), makes a plain stationary Mutant (the same trick as the old tail: AttackDamage 0, Ap 0, Mp 0, so the normal bullet/blade pipeline hits it) for the eel's HP bar and to take
// hits, and each world tick: maps Player.All onto DeckPlayers (co-op), starts the fight when someone steps on the cement core, feeds the HP the players took off the unit into EelDeck.Damage (and puts
// the held HP back), ticks the deck, and turns its events into damage, throws and log lines.
// 2026-12-07 (deck eel audit): the hit target FOLLOWS the eel (EelDeck.HitPos: resting in the water beside the deck, the head or tail lying on the deck after a slam, pinned at its pole) instead of standing on the gantry; the unit's HP is
// the deck's HP plus a Cushion so no single hit can kill the unit before the deck decides; a pin is the pole bait (no parry); the telegraphs are hazard-kit markers (they sync to co-op clients); a dragged player really is dragged and held down. The shield is grounded by the PARRY-AND-SLAM beat (Yan): with the shield up it mostly head-slams; parry a slam (Parry.Try, the normal guard) while standing within 2 tiles of a standing pole and the head is turned into the pole (EelDeck.ParryCheck / Pin). INTERIM: the unit is not drawn by anything but the normal mutant sprite; no cutscenes, no eel sprite yet, no net sync. Spawns only while Story flag eel_fled is unset.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using GameData;

namespace GameCore
{
    public static class EelArena
    {
        public static EelDeck Deck; public static Mutant Unit; public static (int x, int y) Origin;
        public const string Name = "The Drowner", Fled = "eel_fled", VaultKeyId = "story_gamma_vault_key";
        public static readonly (string name, int price, int qty)[] Parts = { ("Drowner's Shock Gland", 2400, 1), ("Drowner's Spine Plate", 900, 3), ("Drowner's Blind Eye", 1300, 2) };
        public static bool Is(ICombatant u) => Unit != null && u == Unit;
        public const int Cushion = 200000;      // the unit's HP above the deck's: a single frame's overkill (a rocket, a pile of pellets) cannot kill the unit before the deck has decided
        public static int Hp => Deck != null ? Deck.Hp : 0;
        public static void SetHp(int hp) { if (Deck != null) { Deck.Hp = hp; if (Unit != null) Unit.Hp = hp + Cushion; lastHp = hp + Cushion; } }
        public const int MaxHp = 20000;
        static readonly MutantDef Def = new MutantDef { Name = Name, Tier = 3, Hp = MaxHp, PhysDR = 0.1f, AnomDR = 0.3f, Ap = 0, Mp = 0, Ac = 10, AttackDamage = 0, Behavior = "boss", PanicThreshold = 0f };
        static readonly Dictionary<Player, float> LastPress = new Dictionary<Player, float>();   // the parry key: Rt.Of(p).GrabAt last seen (every press, no cooldown: it is also the mash)
        static readonly Dictionary<Player, DeckPlayer> Map = new Dictionary<Player, DeckPlayer>(); static readonly Dictionary<int, Player> ById = new Dictionary<int, Player>();
        public static readonly HashSet<(int x, int y)> Grid = new HashSet<(int, int)>();      // world tiles of the electrified ring and gantry
        public static int LastPole;      // the pole the eel was last pinned at (the view's death clip plays there)
        static int lastHp; static bool announced, spoiled;

        public static bool Active => Deck != null && !Deck.Dead;
        public static void Reset() { if (Deck != null) Hazards.ClearOwner(Deck); Grid.Clear(); Acc.Clear(); Applied.Clear(); Deck = null; Unit = null; Map.Clear(); LastPress.Clear(); ById.Clear(); announced = false; spoiled = false; }

        /// <summary>The core's top-left tile, from the plan's four poles; null if the level has none.</summary>
        public static (int x, int y)? FindOrigin(string[] rows)
        {
            var poles = new List<(int x, int y)>(); for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (rows[y][x] == 'Ξ') poles.Add((x, y));
            if (poles.Count != 4) return null; int mx = poles.Min(p => p.x), my = poles.Min(p => p.y); return (mx - EelFightSpec.Poles[0].x, my - EelFightSpec.Poles[0].y);
        }

        public static void OnEnterZone(string zone)
        {
            Reset(); if (zone != LabLocks.Depths3 || Story.Has(Fled)) return;
            if (!TierDungeons.LabPlans.TryGetValue(zone, out var rows)) return; var o = FindOrigin(rows); if (o == null) return;
            Origin = o.Value; BuildGrid(rows); Deck = new EelDeck(MaxHp, 20261130) { InGrid = dp => Grid.Contains((Mathf.FloorToInt(Origin.x + dp.X), Mathf.FloorToInt(Origin.y + dp.Y)))&& !dp.OnCore };
            Sump.Mend();          // (he lives: whoever lost to him finds the deck whole again, he needs its four poles)
            Unit = new Mutant(Name, Origin.x - 7, Origin.y + 6, Def) { Hp = MaxHp + Cushion }; EncounterState.Enemies.Add(Unit); lastHp = Unit.Hp; Rt.HoldSlide(Unit);      // (it rests in the water beside the deck; HitPos moves it; the slide is held so it never glides across the deck)
        }

        /// <summary>The live grating: the catwalk ('=') tiles in the two-tile band round the core, and every '=' tile joined to them (the gantry).</summary>
        public static void BuildGrid(string[] rows)
        {
            Grid.Clear(); var q = new Queue<(int, int)>();
            bool Cat(int x, int y) => y >= 0 && y < rows.Length && x >= 0 && x < rows[y].Length && rows[y][x] == '=';
            for (int y = Origin.y - 2; y < Origin.y + EelFightSpec.CoreH + 2; y++) for (int x = Origin.x - 2; x < Origin.x + EelFightSpec.CoreW + 2; x++)
            {
                bool inCore = x >= Origin.x && y >= Origin.y && x < Origin.x + EelFightSpec.CoreW && y < Origin.y + EelFightSpec.CoreH; if (inCore || !Cat(x, y)) continue;
                if (Grid.Add((x, y))) q.Enqueue((x, y));
            }
            while (q.Count > 0) { var (x, y) = q.Dequeue(); foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { int nx = x + dx, ny = y + dy; if (Cat(nx, ny) && Grid.Add((nx, ny))) q.Enqueue((nx, ny)); } }
        }

        public static (float x, float y) ToWorld(float cx, float cy) => (Origin.x + cx, Origin.y + cy);

        static readonly Dictionary<Player, int> Acc = new Dictionary<Player, int>();          // per-second damage arrives in small steps: collected per player, applied in lumps
        static readonly Dictionary<Player, float> Applied = new Dictionary<Player, float>();   // the ring stun already put on this player

        static void Place(Mutant u, float cx, float cy) { var (wx, wy) = ToWorld(cx, cy); int tx = Mathf.FloorToInt(wx), ty = Mathf.FloorToInt(wy); u.X = tx; u.Y = ty; Rt.SetOffset(u, wx - tx - 0.5f, wy - ty - 0.5f); }
        static void Place(Player p, float cx, float cy) { var (wx, wy) = ToWorld(cx, cy); int tx = Mathf.FloorToInt(wx), ty = Mathf.FloorToInt(wy); p.X = tx; p.Y = ty; Rt.SetOffset(p, wx - tx - 0.5f, wy - ty - 0.5f); }

        /// <summary>Per world tick (Rt.WorldTick). Real time only.</summary>
        public static void Tick(float dt)
        {
            if (Deck == null || Unit == null) return; var alive = Player.All.Where(p => p.IsAlive()).ToList(); if (alive.Count == 0) return;
            foreach (var p in alive)
            {
                if (!Map.TryGetValue(p, out var dp)) { dp = new DeckPlayer(Map.Count + 1, 0, 0); Map[p] = dp; ById[dp.Id] = p; }
                float ga = Rt.Of(p).GrabAt; if (LastPress.TryGetValue(p, out float lp) && ga > lp) { dp.PressAt = Deck.Now; dp.Presses++; } LastPress[p] = ga;
                var (wx, wy) = Ballistics.Pos(p); dp.Hp = 1e9f; dp.Dead = Body.Down(p); dp.Leaps = Rt.Of(p).Diving; if (!dp.Dragged) { dp.X = wx - Origin.x; dp.Y = wy - Origin.y; }      // a downed player is no target and takes no ring damage (he can be revived)
            }
            var dps = alive.Select(p => Map[p]).ToList();
            if (!Deck.Started)
            {
                if (dps.Any(d => d.OnCore && d.X > 1f && d.Y > 1f && d.X < EelFightSpec.CoreW - 1f && d.Y < EelFightSpec.CoreH - 1f)) { Deck.Start(0f); Unit.IsAggroed = true; GameLog.Event("The grating hums. Every plate on the deck's rim is live now."); }
                else return;
            }
            // what the players took off the unit goes into the deck (which scales it by what is exposed, holds it at a threshold, shielded) and the deck's HP goes back onto the unit
            int took = lastHp - Unit.Hp; if (took > 0) Deck.Damage(took, Deck.Now);
            Unit.Hp = Deck.Hp + Cushion; lastHp = Unit.Hp;
            if (Deck.Shielded) { if (!announced) { announced = true; GameLog.Event("The eel's skin crawls with a blue shield. Shots do nothing. When it rears back to bite, parry (F) as it lunges, then mash F to shut its jaws: you slam its head into the nearest pole."); } }
            else announced = false;
            Deck.Tick(dt, dps);
            foreach (var e in Deck.Events) Apply(e); Deck.Events.Clear();
            foreach (var p in alive)
            {
                var dp = Map[p];
                if (dp.Dragged) { Place(p, dp.X, dp.Y); Rt.Knockdown(p, 0.15f); }      // held under: carried to the water's edge, sprawled, until the tail throws him back
                else if (dp.StunUntil > Deck.Now && (!Applied.TryGetValue(p, out var st) || st != dp.StunUntil)) { Applied[p] = dp.StunUntil; Rt.Knockdown(p, EelDeck.RingStun); }      // the ring's short stun
            }
            if (Deck.HeadUp(Deck.Now) && Deck.Lane(Deck.Now, out float lx, out float ly)) foreach (var p in alive) Shove(p, Map[p], lx, ly, dt);
            if (!Deck.Dead) { var (hx, hy, _) = Deck.HitPos(Deck.Now); Place(Unit, hx, hy); }      // the hit target follows the eel (guns and blades reach what is on the deck; the water takes most of a shot)
            if (Deck.Dead) Deck.Now += dt;      // the deck's clock stops at death; the view's death animation (3.2 s) needs it to run out
            if (Deck.Dead && !spoiled) { spoiled = true; Hazards.ClearOwner(Deck); Story.Set(Fled); EncounterState.Enemies.Remove(Unit); Unit.Hp = 0; GameLog.Event("The eel goes slack. The grating goes quiet."); Spoils(); }
        }

        /// <summary>His neck lies there like a wall: whoever stands in it is pushed out to the side he is on.</summary>
        static void Shove(Player p, DeckPlayer d, float x, float y, float dt)
        {
            float rx = Deck.HomeX, ry = Deck.HomeYNow, off = EelDeck.OffLane(d.X, d.Y, rx, ry, x, y, out float along), len = EelDeck.Far(rx, ry, x, y); if (d.Dead || d.Dragged || off > 1.1f || along < 0f || along > len + 1f) return; float dx = (x - rx) / len, dy = (y - ry) * 2f / len, s = (d.X - rx) * dy - (d.Y - ry) * 2f * dx > 0f ? 1f : -1f, nx = d.X + dy * s * 5f * dt, ny = d.Y - dx * s * 2.5f * dt; var (wx, wy) = ToWorld(nx, ny);
            if (TerrainMap.CanEnterTile(Mathf.FloorToInt(wx), Mathf.FloorToInt(wy))) Place(p, nx, ny);
        }

        // ---- the live eel's warnings (EelDeck.Slams.cs): the hazard kit's own lanes, discs and fan, exactly what the deck hurts with; they follow him while he aims, and the kit carries them to a friend
        static void Mark(EelDeck.Tell c)
        {
            float tele = c.Hit - Deck.Now, now = Time.time; bool Off() => Deck == null || Deck.Cur != c && Deck.Also != c || c.Kind == "grab" && c.SerpPhase >= 2f || c.Kind == "bite" && c.Side >= 2; void Ends(Hazard z, float t) { if (Off() && t < z.TautAt) z.GoneAt = z.SlackAt = z.TautAt = t; }
            void Lane(float half) { var z = Hazards.Add(HazardShape.Line, "lane", "bone", now, tele, 0.3f, 0, Deck); z.Width = half * 2f; z.Upd = (q, t) => { Ends(q, t); if (Off()) return; var (gx, gy) = c.Kind == "slap" || c.Kind == "grab" ? EelDeck.Gate(c.Side, c.Centre) : (Deck.HomeX, Deck.HomeYNow); (q.Ax, q.Ay) = ToWorld(gx, gy); (q.Bx, q.By) = ToWorld(c.X, c.Y); }; z.Upd(z, now); }
            void Disc(float r) { var z = Hazards.Add(HazardShape.Disc, "disc", "bone", now, tele, 0.3f, 0, Deck); z.R = r; z.Upd = (q, t) => { Ends(q, t); if (!Off()) (q.Ax, q.Ay) = ToWorld(c.X, c.Y); }; z.Upd(z, now); }
            void Comes() { var z = Hazards.Add(HazardShape.Line, "lane", "bone", now, tele, 0.3f, 0, Deck); z.Width = EelDeck.StrikeHalf * 2f; z.Upd = (q, t) => { Ends(q, t); if (Off()) return; (q.Ax, q.Ay) = ToWorld(Deck.HomeX, Deck.HomeYNow); var (tx, ty) = Deck.ComesTo(c); (q.Bx, q.By) = ToWorld(tx, ty); }; z.Upd(z, now); }
            switch (c.Kind)
            {
                case "fall": case "whole": Lane(EelDeck.LaneHalf); Disc(EelDeck.HeadHalf); break; case "slap": Lane(EelDeck.SlapHalf); break; case "grab": Lane(EelDeck.SlapHalf); Disc(EelDeck.GrabReach); break; case "bite": Lane(EelDeck.LaneHalf); Disc(EelDeck.BiteReach); break; case "hurl": Disc(EelDeck.PoleReach); break; case "strike": Disc(EelDeck.StrikeHalf); break;
                case "coil": { var z = Hazards.Add(HazardShape.Ring, "ring", "bone", now, tele, 0.3f, 0, Deck); z.R = EelDeck.CoilWide; z.Width = EelDeck.WallHalf * 2f; z.Upd = (q, t) => { Ends(q, t); if (!Off()) (q.Ax, q.Ay) = ToWorld(c.X, c.Y); }; z.Upd(z, now); Comes(); break; }
                case "hunt": Comes(); break;
                case "pipes": Lane(EelDeck.LaneHalf); Disc(EelDeck.HeadHalf); break;
                case "whip": { var z = Hazards.Add(HazardShape.Cone, "cone", "bone", now, tele, System.Math.Abs(c.Y - c.X) / EelDeck.Fine / EelDeck.WhipTurn + 0.05f, 0, Deck); var (gx, gy) = EelDeck.Gate(c.Side, c.Centre); (z.Ax, z.Ay) = ToWorld(gx, gy); (z.Angle, z.Span) = EelDeck.Fan(c); z.R = EelDeck.WhipReach; z.Upd = Ends; break; }
                case "sweep": { var z = Hazards.Add(HazardShape.Cone, "cone", "bone", now, tele, System.Math.Abs(c.Y - c.X) / EelDeck.Fine / 0.75f + 0.25f, 0, Deck); (z.Ax, z.Ay) = ToWorld(Deck.HomeX, Deck.HomeYNow); (z.Angle, z.Span) = EelDeck.Fan(c); z.R = EelDeck.SweepReach + EelDeck.HeadHalf; z.Upd = Ends; break; }
            }
        }

        // ---- the telegraphs as hazard-kit markers (harmless: EelDeck does the damage): drawn by the kit's view and carried to co-op clients by the hazard block of the snapshot
        static void MarkHead(float cx, float cy, float tele)
        {
            var (wx, wy) = ToWorld(cx, cy); var z = Hazards.Add(HazardShape.Disc, "disc", LiveEel.On ? "bone" : "ember", Time.time, tele, 0.3f, 0, Deck); z.Ax = wx; z.Ay = wy; z.R = EelFightSpec.HeadRadius;
        }
        static void MarkTail(EelDeck.Tell c, float tele)
        {
            bool horiz = c.Side < 2; float L = EelFightSpec.TailLength; var z = Hazards.Add(HazardShape.Line, "lane", LiveEel.On ? "bone" : "ember", Time.time, tele, 0.3f, 0, Deck); z.Width = EelFightSpec.TailHalfWidth * 2f;
            float ax, ay, bx, by; if (horiz) { ay = by = c.Y; ax = c.Side == 0 ? 0f : EelFightSpec.CoreW; bx = c.Side == 0 ? L : EelFightSpec.CoreW - L; } else { ax = bx = c.X; ay = c.Side == 2 ? 0f : EelFightSpec.CoreH; by = c.Side == 2 ? L : EelFightSpec.CoreH - L; }
            var (wax, way) = ToWorld(ax, ay); var (wbx, wby) = ToWorld(bx, by); z.Ax = wax; z.Ay = way; z.Bx = wbx; z.By = wby;
        }
        /// <summary>The serpentine band as a chain of lane markers: each piece turns bright just when the head (HeadSpeed tiles/s) gets there, so pale = coming and bright = the head is here.</summary>
        static void MarkSerp(EelDeck.Tell c, float tele)
        {
            const float step = 1.5f;
            for (float x = -3f; x < EelFightSpec.CoreW + 3f; x += step)
            {
                float y0 = EelFightSpec.SerpY(x, c.Centre, c.SerpPhase), y1 = EelFightSpec.SerpY(x + step, c.Centre, c.SerpPhase);
                var z = Hazards.Add(HazardShape.Line, "lane", "ember", Time.time, tele + (c.Side == 1 ? EelFightSpec.CoreW + 3f - x - step : x + 3f) / EelFightSpec.HeadSpeed, step / EelFightSpec.HeadSpeed + 0.25f, 0, Deck); z.Width = EelFightSpec.BandHalf * 2f;
                var (ax, ay) = ToWorld(x, y0); var (bx, by) = ToWorld(x + step, y1); z.Ax = ax; z.Ay = ay; z.Bx = bx; z.By = by;
            }
        }

        /// <summary>A pixelfx strip at deck coordinates (core tiles); it rides the px events to co-op clients.</summary>
        static void Px(string name, float x, float y) => CombatFx.PxAt(name, Mathf.FloorToInt(Origin.x + x), Mathf.FloorToInt(Origin.y + y));
        static void Apply(EelDeck.Ev e)
        {
            Player p = e.Who >= 0 && ById.TryGetValue(e.Who, out var q) ? q : null;
            var c = Deck.Cur; float tele = c != null ? Mathf.Max(Hazards.MinTele, c.Hit - Deck.Now) : Hazards.DefaultTele;
            switch (e.Kind)
            {
                case "tell:fall": case "tell:whole": case "tell:sweep": case "tell:grab": case "tell:hurl": case "tell:strike": case "tell:hunt": case "tell:coil": case "tell:pipes": case "tell:whip": if (c != null) Mark(c); break;
                case "tell:slap": if (Deck.Also != null) Mark(Deck.Also); break;
                case "tell:bite" when EelDeck.Live: if (c != null && c.Done == 0) Mark(c); break;
                case "tell:head": if (c != null) MarkHead(c.X, c.Y, tele); break;
                case "tell:bite": if (c != null) MarkHead(e.X, e.Y, tele); break;
                case "tell:tail": if (c != null) MarkTail(c, tele); break;
                case "tell:serp": case "tell:serp2": if (c != null) MarkSerp(c, tele); break;
                case "shield_timeout": GameLog.Event("Nobody grounded it. The shield gutters out, and the eel thrashes a pole loose on its own."); break;
                case "slam": Px("splash", e.X, e.Y); Boss.HitStopPublic(LiveEel.On && Deck.LastSlamKind == 1 ? 0.11f : 0.05f); break;                       // 2026-12-19: a slam splashes and stops the frame for a beat (the view shakes the camera)
                case "ring": case "hazard": case "head": case "tail": case "bite": case "crush": case "sweep": case "pole": case "slap": case "strike": case "wall": case "squeeze": case "whip":
                    if (p == null) break; int dmg = Mathf.Max(1, Mathf.RoundToInt(e.Dmg * 10f));         // the deck's numbers are per 100 HP; the game's players have 1000
                    string what = e.Kind == "ring" ? "The grating shocks you" : e.Kind == "hazard" ? "A thrown eel shocks you" : e.Kind == "bite" ? "The eel's bite" : e.Kind == "head" ? "The head slams down" : e.Kind == "crush" ? "The eel falls on you" : e.Kind == "sweep" ? "The neck sweeps you off your feet" : e.Kind == "pole" ? "The pole hits you" : e.Kind == "slap" ? "The tail comes down on you" : e.Kind == "strike" ? "The eel bites you" : e.Kind == "whip" ? "The tail knocks your legs away" : e.Kind == "wall" ? "The eel's body throws you aside" : e.Kind == "squeeze" ? "The coils crush you" : EelDeck.Live ? "The tail winds round you" : "The tail sweeps you"; if (e.Kind == "crush" || e.Kind == "sweep" || e.Kind == "pole" || e.Kind == "slap" || e.Kind == "whip") Rt.Knockdown(p, 0.5f);
                    if (e.Kind == "ring" || e.Kind == "hazard") { Acc.TryGetValue(p, out int acc); acc += dmg; if (acc < 25) { Acc[p] = acc; break; } dmg = acc; Acc[p] = 0; }          // per-second damage arrives in small steps: apply it in lumps so the log is not spammed
                    if (e.Kind == "wall" || e.Kind == "strike") { float sx = e.X - (e.Kind == "wall" ? e.X2 : c != null ? c.X : e.X), sy = e.Y - (e.Kind == "wall" ? e.Y2 : c != null ? c.Y : e.Y), sl = Mathf.Sqrt(sx * sx + sy * sy); if (sl > 0.05f) Rt.Shove(p, sx / sl * 1.3f, sy / sl * 1.3f, 0.25f); } if (e.Kind == "squeeze") Rt.Knockdown(p, 0.8f); Hurt(p, dmg, what, e.Kind == "ring" || e.Kind == "hazard" ? "Psi" : "Phys"); break;
                case "deflect": if (p != null) { GameLog.Write("You turn its bite aside. It crashes onto the deck."); CombatFx.PxAt("parry", Mathf.FloorToInt(Origin.x + e.X), Mathf.FloorToInt(Origin.y + e.Y)); Boss.HitStopPublic(0.12f); } break;
                case "letsgo": GameLog.Event("It lets go!"); break; case "snap": Boss.HitStopPublic(0.03f); break;
                case "dragged": if (p != null) GameLog.Write("The eel drags you toward the water."); break;
                case "thrown": if (p != null) { Place(p, e.X, e.Y); GameLog.Write("The tail throws you back on the deck."); } break;
                case "grounded": if (EelDeck.Live) Fell(e.X, e.Y); Px("thunderclap", e.X + 0.5f, e.Y + 0.5f); LastPole = Deck.PinnedPole >= 0 ? Deck.PinnedPole : LastPole; GameLog.Event("The head crashes into the pole and the shield grounds out. The eel convulses: now it takes double, from guns and blades."); break;
                case "electrify": Px("thunderclap", EelFightSpec.CoreW / 2f, EelFightSpec.CoreH / 2f); break;   // (boss fx pass: the deck comes alive)
                case "shield": Px("eel_shield", Deck.HomeX, Deck.HomeYNow); break;                                 // the electric shield goes up round it
                case "juvenile_land": Px("zap_hit", e.X, e.Y); break;
                case "parry": if (p != null) { GameLog.Event("You catch its jaws! Mash the parry key to shut them."); CombatFx.PxAt("parry", Mathf.FloorToInt(Origin.x + e.X), Mathf.FloorToInt(Origin.y + e.Y)); Boss.HitStopPublic(0.12f); } break;
                case "jawshut": GameLog.Event("The jaws slam shut. You drive its head into the pole."); break;
                case "polehit": GameLog.Write("The eel crashes into the pole. The current runs through it."); break;
                case "breaks": Breaks(e.X, e.Y, e.X2, e.Y2, e.Dur > 0f); break;
                case "torn": Fell(e.X, e.Y); Px("eel_torn", e.X + 0.5f, e.Y + 0.5f); GameLog.Event("The pole tears loose. Cables spit sparks across the deck."); break;
            }
        }

        /// <summary>2026-12-31: a pole that is torn off is gone from the map too: a stump you can walk over (a friend's machine: NetWorld.ApplyEel).</summary>
        internal static void Fell(float cx, float cy) => Sump.Fell(Origin.x + Mathf.FloorToInt(cx), Origin.y + Mathf.FloorToInt(cy));
        /// <summary>The great slam goes through the grating: where his neck lies over it, it bends, and the second time it goes; with his whole length on it, it goes at once under the middle of him (host; a friend's machine gets the tiles with the doors', DoorAnim). Whoever stood on a tile that goes is put back on the concrete.</summary>
        internal static void Breaks(float ax, float ay, float bx, float by, bool whole)
        {
            for (int y = -2; y < EelFightSpec.CoreH + 2; y++) for (int x = -2; x < EelFightSpec.CoreW + 2; x++)
            {
                int wx = Origin.x + x, wy = Origin.y + y, was = Sump.State(wx, wy); float off = Hazards.SegDist(x + 0.5f, y + 0.5f, ax, ay, bx, by); if (was < 0 || off > EelDeck.LaneHalf || !Sump.Break(wx, wy, whole && off < 0.6f ? 2 : was + 1) || Sump.State(wx, wy) != 2) continue;
                foreach (var p in Player.All) if (Ballistics.Pos(p) is var at && Mathf.FloorToInt(at.x) == wx && Mathf.FloorToInt(at.y) == wy) Place(p, Mathf.Clamp(at.x - Origin.x, 0.5f, EelFightSpec.CoreW - 0.5f), Mathf.Clamp(at.y - Origin.y, 0.5f, EelFightSpec.CoreH - 0.5f));
            }
        }
        internal static void Hurt(Player p, int dmg, string what, string kind)
        {
            int dealt = Mathf.RoundToInt(dmg * (1f - Mathf.Min(0.75f, kind == "Psi" ? p.AnomDR : p.PhysDR)));
            p.Hp = System.Math.Max(0, p.Hp - dealt);
            if (p.IsAlive()) Body.Hit(p, "Torso", 0f, dealt, kind);
            GameLog.Write(Loc.Pt ? $"{Loc.T(what)}: {dealt} de dano." : $"{what} for {dealt}.");
            if (p.Hp <= 0) TurnLoop.CheckCombatEnd();
        }

        /// <summary>The last pump (the basin valve) cannot be run while the eel lives (the old rule): true = blocked, and says so.</summary>
        public static bool BlocksPump(string grantsKey)
        {
            if (grantsKey == null || grantsKey != LabLocks.Key("drain3") || TerrainMap.ZoneId != LabLocks.Depths3 || Story.Has(Fled)) return false;
            GameLog.Event("The valve's wheel sits on the deck, under the live grating, and something huge is circling the pit. Nobody is turning it until the eel is put down.");
            return true;
        }

        /// <summary>The reward (Yan 2026-11-07, kept): an armoured corpse in the middle of the deck (a HumanEnemy in a Lab Coat, like the other dead scientists) carries THE STORY KEY, the eel's parts and a tier-3 chest's worth of loot.</summary>
        static void Spoils()
        {
            var coat = ArmorDatabase.Tiers.Values.SelectMany(t => t.Values).FirstOrDefault(a => a.Name == "Lab Coat");
            var (wx, wy) = ToWorld(10.5f, 8.5f); var tile = TerrainMap.FindNearestEnterable(Mathf.FloorToInt(wx), Mathf.FloorToInt(wy));
            var body = new HumanEnemy("Dead surveyor", tile.x, tile.y, "Surveyors", "Veteran", null, coat) { Hp = 0 }; EncounterState.Enemies.Add(body); var inv = body.Inventory.Items;
            inv.Add(new InventoryItem { Id = VaultKeyId, Name = "Sealed Vault key (Depths crew)", Type = "key", Qty = 1, WeightKg = 0.1f, Price = 0 });
            foreach (var (name, price, qty) in Parts) inv.Add(new InventoryItem { Id = "eel_part_" + name.Replace("'", "").Replace(' ', '_').ToLowerInvariant(), Name = name, Type = "mutantPart", Qty = qty, WeightKg = 2.5f, Price = price, Category = "4" });
            HumanLootSystem.RollSpawnStash(body, 3);
            GameLog.Event("A body lies where the eel did, a lab coat soaked dark. Something heavy is in its pocket.");
        }
    }
}
