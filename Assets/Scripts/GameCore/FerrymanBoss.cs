// Boss: the Ferryman (Tier 3, Stranded Ferry: the Car Deck; BOSS_CONCEPTS_V3.md 3, BOSS_ROSTER.md 4). REDONE 2026-11-21 from Yan's own ChatGPT drawing (ArtSource/mutants_anim/boss_concepts/gpt/ferryman_native.png, ferryman_from_gpt.py): a drowned
// corpse that became an anglerfish - a split torso for a mouth, rib teeth, four long human limbs bent backwards, a spine growing out of its back with a ship's lantern on it and a drowned face in the glass. Side on, crawls. Drawn from Pixel Lab clips (BossArt key "ferryman").
// The fight is Boss.cs with effects of its own:
//  - the Bite (white: parry it; a lunge across the deck) and the Claw (a long arm);
//  - the Lure (red): the lantern blazes: every player within FlareRange whose crosshair is ON the light (within FlareCone degrees) is dazzled: aim gone, dazed 2 s. "Don't look at it": a dive does not help;
//  - the Hands: it strikes the deck and drowned hands come up round it: everyone within HandsRange not diving is pulled down (knocked down, a little hurt);
//  - phase 2: the Reel (red: the lantern swings and the light hauls you toward the mouth, then the bite), the Double Claw.
// Co-op: it fights the nearest player; the lure and the hands catch everyone. Host-side only.
// 2026-12-09 (Yan: the new Car Deck, 64 x 19 dry): he is barred from leaving the deck (the Engine Trunk and the stern stair are not his); a target off the deck is only lured at; the Pounce crosses the deck; the TIDE is the phantom lake: a 3-tile band of water
// washes along the deck (phase 2: two, from both sides), dry in the lee of every wreck, slows 3 s and a hand comes up under whoever it caught; phase 3 (40 %): the glass cracks and each sweep leaves him open for 3 s.
// 2026-12-14 (Yan: "slapped on", "out of place"): the DARK DECK and the WATER LAYER. The deck's placed lights go out when the fight starts (Darken) and the lantern is the light (CombatFxView.Hazards.cs: a glow that follows Lamp()). RISE: the tide rises in 2 (phase 2: 3)
// zones 12 tiles wide (tint "flood": a Line hazard, 2 s to rise, 9 s up, 2.5 s ebb); wading slows, the lee of a wreck is dry. DIVE: he sinks in a flood zone (only the lantern is seen, bobbing across the water: the tell), 1.7 s later he surfaces under where you stood
// (a disc that tracks you until AimLock, then bright: knockdown) and is open (x2). With no flood up a Dive raises one instead. Submerged he takes SubScale of a hit. NO dive/emerge clips exist (only base canvases): the sprite fades out/in and the ripple strip marks the spot; code only.
// Co-op: the zones and the emerge disc are Hazards (they ride the hazard block); the submerged flag rides the boss block's Extra (NetExtra/FromNet), which also darkens a client's deck. NOT built: the deck tilting and rolling cars, the lantern as a breakable weak point, real dive/emerge clips.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class FerrymanBoss
    {
        public const string Lair = "Car Deck", Zone = "stranded_ferry", Done = "ferryman_done", Trophy = "Ferry Lantern";
        // The deck on the Stranded Ferry plan (ArtSource/plans/stranded_ferry_v2.py: car deck y 22..40, x 7..76 with the drained ramp); the Engine Trunk (x 47..49, y 41..46) and the stern stair (x 3..6) lie outside it.
        public const int DeckX0 = 7, DeckX1 = 76, DeckY0 = 22, DeckY1 = 40;
        public const float TideSpeed = 3.5f, TideWidth = 3f, TideTele = 1.5f, TideSlow = 3f, DryRadius = 1.4f, HandsR = 1.4f;
        public static bool OnDeckTile(int x, int y) => x >= DeckX0 && x <= DeckX1 && y >= DeckY0 && y <= DeckY1;
        static bool Here => TerrainMap.ZoneId == Zone;
        /// <summary>TacticalGridSystem.AttemptMove: the Ferryman never steps off the car deck (he would follow you into the 3-wide trunk, where no lane can be dodged).</summary>
        public static bool Barred(ICombatant u, int x, int y) => Here && !OnDeckTile(x, y) && Boss.Of(u) is Boss.Fight f && f.Def == Def;
        static bool OnDeck(ICombatant q) => !Here || OnDeckTile(q.X, q.Y);
        /// <summary>The wrecks on the deck: the dry islands (a tide goes round a car).</summary>
        static List<(int x, int y)> _wrecks;
        public static List<(int x, int y)> Wrecks()
        {
            if (_wrecks != null) return _wrecks; var l = new List<(int x, int y)>(); if (!Here) return l;
            for (int y = DeckY0; y <= DeckY1; y++) for (int x = DeckX0; x <= DeckX1; x++) if (TerrainMap.GetTile(x, y)?.Look == "wreck") l.Add((x, y));
            return _wrecks = l;      // cached (the view asks every frame); OnEnterZone forgets it
        }
        public static bool Dry(Player q) { var (qx, qy) = Ballistics.Pos(q); var w = Wrecks(); for (int i = 0; i < w.Count; i++) { var (wx, wy) = w[i]; float dx = qx - (wx + 0.5f), dy = qy - (wy + 0.5f); if (dx * dx + dy * dy <= DryRadius * DryRadius) return true; } return false; }

        public const float WakeRange = 12f, FlareRange = 10f, FlareCone = 30f, HandsRange = 6f;
        public const float FloodRise = 2f, FloodSeconds = 9f, FloodEbb = 2.5f, FloodW = 12f, SubScale = 0.15f, EmergeR = 2.2f, DiveSpeed = 9f, SinkFade = 0.5f, SurfaceFade = 0.3f;

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "The Ferryman", Title = "THE LAKE THAT IS NOT THERE", Weapon = "FerrymanHook", Armor = null, Hp = 97000, Faction = "Mutants", Rank = "Expert", DoneFlag = Done, Vanishes = false, Hazard = true, Phase2At = 0.7f,
            Art = "ferryman", Creature = true, StepSeconds = 0.42f, Recover = 1.0f, Phase2Line = "The lantern burns green-white. Water runs up the rails that should run down.",
            Moves = new[]
            {
                new Boss.Move { Name = "Bite", Wind = 0.9f, Danger = true, MaxDist = 6f, Mult = 1.1f, Effects = new[] { "fbite" }, Weight = 3, Open = 1.3f, Clip = "bite" },
                new Boss.Move { Name = "Claw", Wind = 0.8f, Danger = true, MaxDist = 4.5f, Mult = 0.8f, Effects = new[] { "fclaw" }, Weight = 3, Open = 1.1f, Clip = "claw" },
                new Boss.Move { Name = "Lure", Wind = 1.2f, Danger = true, MaxDist = FlareRange, Effects = new[] { "flare" }, Weight = 2, Open = 1.5f, Clip = "lure" },
                new Boss.Move { Name = "Hands", Wind = 1.0f, Danger = true, MaxDist = HandsRange, Mult = 0.4f, Effects = new[] { "hands" }, Weight = 2, Open = 1.6f, Clip = "claw" },
                new Boss.Move { Name = "Pounce", Wind = 1.1f, Danger = true, MinDist = 5, MaxDist = 14, Mult = 1.0f, Effects = new[] { "fpounce" }, Weight = 2, Open = 1.8f, Cooldown = 6f, Clip = "bite" },
                new Boss.Move { Name = "Tide", Wind = TideTele, Danger = true, MaxDist = 99, Effects = new[] { "tide" }, Weight = 2, Open = 1.6f, Cooldown = 14f, Clip = "claw" },
                new Boss.Move { Name = "Rise", Wind = FloodRise, Danger = true, MaxDist = 99, Effects = new[] { "frise" }, Weight = 2, Open = 1.0f, Cooldown = 22f, Clip = "lure" },
                new Boss.Move { Name = "Dive", Wind = 1.3f, Hits = 2, Gaps = new[] { 1.7f }, Mults = new[] { 0f, 1.3f }, Danger = true, MaxDist = 99, Effects = new[] { "fdive", "femerge" }, Weight = 3, Open = 2.4f, Cooldown = 12f, Clips = new[] { "lure", "bite" } },
                new Boss.Move { Name = "Reel", Wind = 1.1f, Danger = true, MaxDist = 10f, Mult = 1.0f, Effects = new[] { "freel" }, Weight = 2, Open = 1.6f, Phase2Only = true, Clip = "lure" },
                new Boss.Move { Name = "Double Claw", Wind = 0.7f, Danger = true, MaxDist = 4.5f, Mult = 0.8f, Effects = new[] { "fclaw" }, Weight = 2, Open = 1.6f, Phase2Only = true, Clip = "claw" },
            },
        };
        static FerrymanBoss() { Def.Defeated = Defeated; }

        static bool _spawnedHere, _dark, _diveOk; static (float x, float y)? _emerge;
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; _wrecks = null; _pounceTo = (-1f, -1f); _whiffed = false; _sub.Clear(); _emerge = null; Hazards.Reset(); if (_dark) { _dark = false; LightMap.Reset(); } }

        // ---- the dark deck: the placed lights go out while he lives; the lantern is the light (the view). Host on Spawn, a client when it first sees the mirror (FromNet); both relight when he is gone (Tick).
        public static void Darken() { if (_dark || TerrainMap.ZoneId != Zone) return; _dark = true; LightMap.Snuff(DeckX0 - 1, DeckY0 - 1, DeckX1 + 1, DeckY1 + 2); }
        static bool Alive() { for (int i = 0; i < Boss.Fights.Count; i++) { var q = Boss.Fights[i]; if (q.Def == Def && !q.Finished && !q.Gone) return true; } return false; }

        // ---- submerged: per fight (on, since when). DamageMult is read by Boss.DamageScale, Alpha by the unit's draw (TacticalGridView).
        static readonly Dictionary<Boss.Fight, (bool on, float at)> _sub = new Dictionary<Boss.Fight, (bool, float)>();
        public static bool Under(Boss.Fight f) => f != null && _sub.TryGetValue(f, out var s) && s.on;
        static void SetSub(Boss.Fight f, bool on) { if (Under(f) != on) _sub[f] = (on, Time.time); }
        public static float DamageMult(ICombatant u) => Under(Boss.Of(u)) ? SubScale : 1f;
        public static float Alpha(ICombatant u) { if (_sub.Count == 0 || !(Boss.Of(u) is Boss.Fight f) || !_sub.TryGetValue(f, out var s)) return 1f; float k = Time.time - s.at; return s.on ? 1f - Mathf.Clamp01(k / SinkFade) : Mathf.Clamp01(k / SurfaceFade); }
        public static ushort NetExtra(Boss.Fight f) => f != null && f.Def == Def && Under(f) ? (ushort)1 : (ushort)0;
        public static void FromNet(Boss.Fight f, ushort x) { if (f == null || f.Def != Def) return; SetSub(f, (x & 1) != 0); if (!f.Finished) Darken(); }

        public static void Tick(float dt)
        {
            if (_dark && !Alive()) { _dark = false; LightMap.Reset(); }
            if (Net.Mode != Net.Role.Client && _sub.Count > 0) for (int i = 0; i < Boss.Fights.Count; i++) { var q = Boss.Fights[i]; if (q.Def == Def && q.Doing == null && Under(q)) SetSub(q, false); }      // a dive cut short (death) never leaves him under
            if (Net.Mode == Net.Role.Client || TerrainMap.ZoneId != Zone || Story.Has(Done) || Player.Current == null) return;
            Boss.Fights.RemoveAll(f => f.Def == Def && !f.Finished && !EncounterState.Enemies.Contains(f.Unit));
            if (_spawnedHere || Boss.Fights.Any(f => f.Def == Def && !f.Gone)) return;
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= WakeRange)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y);
            Spawn(x, y, true); _spawnedHere = true;
        }

        public static Boss.Fight Spawn(int x, int y, bool intro)
        {
            var f = Boss.Spawn(Def, x, y); Rt.SetOffset(f.Unit, 0f, 0f); Darken();
            f.NextMoveAt = Time.time + (intro ? 2.8f : 1.6f);
            if (intro)
            {
                GameLog.Event("Water is running across the car deck from nowhere. In the middle of it something pale crawls toward you on long wrong arms, its chest split open for a mouth, and over its back a lantern burns green with a face pressed to the glass.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.2f);
            }
            return f;
        }

        /// <summary>Is this player's crosshair on him (within FlareCone degrees of the line from the player to him)? No crosshair known (a joined friend without one): yes.</summary>
        public static bool LooksAt(Player q, ICombatant u)
        {
            var aim = Rt.Of(q).AimAt; if (aim == null) return true;
            var (qx, qy) = Ballistics.Pos(q); var (ux, uy) = Ballistics.Pos(u);
            float ax = aim.Value.x - qx, ay = aim.Value.y - qy, bx = ux - qx, by = uy - qy;
            float la = Mathf.Sqrt(ax * ax + ay * ay), lb = Mathf.Sqrt(bx * bx + by * by); if (la < 0.01f || lb < 0.01f) return true;
            return (ax * bx + ay * by) / (la * lb) >= Mathf.Cos(FlareCone * Mathf.Deg2Rad);
        }

        public const float BiteReach = 6f, BiteWidth = 1.8f, ClawReach = 4.5f, ClawWidth = 1.3f, ReelReach = 10f, ReelWidth = 1.4f, LampLift = 0.9f, ConeSpan = 100f, SweepDeg = 60f, FlareSeconds = 1.7f, ReelHaul = 4.5f;
        static List<ICombatant> Targets(Boss.Fight f) => BossAggro.Targets(f.Unit);   // 2026-12-20: players and hounds, nearest first (a hound biting it pulls it on); no hound = the old order
        /// <summary>Where the lantern is (tile space, the drawing height taken off).</summary>
        public static (float x, float y) Lamp(Boss.Fight f)
        {
            var (x, y) = Ballistics.Pos(f.Unit);
            // 2026-12-07: the lantern follows the drawing (BossArt.Anchor reads it per frame off the strip: it rises with the Lure, swings off in the hurt clip). The cone and window lie on the ground, so only
            // part of the lantern's height is taken off (LampLift is that part at the idle pose, about 2 tiles up).
            if (BossArt.Anchor(f, "lantern", out float dx, out float up)) return (x + dx, y - up * (LampLift / 2.0f));
            return (x, y - LampLift);
        }
        static bool Clear(float x0, float y0, Player q) { var (qx, qy) = Ballistics.Pos(q); return GameServices.Grid == null || GameServices.Grid.CheckLineOfSight(Mathf.FloorToInt(x0), Mathf.FloorToInt(y0), Mathf.FloorToInt(qx), Mathf.FloorToInt(qy)); }
        static System.Action<Hazard, Player> Blow(Boss.Fight f, float mult, float knock, System.Action<Player> extra = null) => (z, q) =>
        {
            var h = f.Unit; if (h.EquippedWeapon == null || f.Finished || f.Broken) return;
            Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, mult); } finally { Parry.Unparryable = false; }
            if (knock > 0f) Rt.Knockdown(q, CombatantUtil.HasPerk(q, "Tumbler") ? knock * 0.5f : knock); extra?.Invoke(q);
        };
        /// <summary>A lane from the body toward the target (tracks until 0.3 s before it goes bright), stopped by walls.</summary>
        public static Hazard Lane(Boss.Fight f, float now, float tele, float danger, float len, float width, string kind, ICombatant t0, System.Action<Hazard, Player> hit)
        {
            var z = Hazards.Add(HazardShape.Line, kind, "lantern", now, tele, danger, 0, f); z.Width = width; z.Hit = hit; float ang = 0f;
            z.Upd = (th, n) =>
            {
                var (x0, y0) = Ballistics.Pos(f.Unit); if (n < th.TautAt - 0.3f && t0 != null) { var (tx, ty) = Ballistics.Pos(t0); ang = Mathf.Atan2(ty - y0, tx - x0) * Mathf.Rad2Deg; }
                float r = ang * Mathf.Deg2Rad, dx = Mathf.Cos(r), dy = Mathf.Sin(r), l = 0f;
                for (; l < len; l += 0.25f) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x0 + dx * l), Mathf.FloorToInt(y0 + dy * l)); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door) break; }
                th.Ax = x0; th.Ay = y0; th.Bx = x0 + dx * l; th.By = y0 + dy * l;
            };
            z.Upd(z, now); return z;
        }

        /// <summary>Boss.Begin: the blow's hazards appear now and the wind-up is their telegraph.</summary>
        public static void Telegraph(Boss.Fight f, Boss.Move m, float now)
        {
            if (f.Mirror || Net.Client) return; string fx = m.Effects[0]; float tele = Mathf.Max(0f, f.StrikeAt - now); var ts = Targets(f); if (ts.Count == 0) return; var t0 = ts[0]; float mult = Boss.MultOf(m, 0);
            _pounceTo = (-1f, -1f); _whiffed = fx != "flare" && fx != "tide" && fx != "frise" && !OnDeck(t0);      // 2026-12-10 (review A8): decided once, at the wind-up; Land reads it (it used to re-check the nearest player at the strike)
            if (_whiffed) return;      // a target off the deck (in the trunk): only the lantern and the tide reach it; the rest whiff
            if (fx == "fbite") Lane(f, now, tele, 0.3f, BiteReach, BiteWidth, "lane", t0, Blow(f, mult, 0.5f));
            else if (fx == "fclaw") Lane(f, now, tele, 0.25f, ClawReach, ClawWidth, "lane", t0, Blow(f, mult, 0f));
            else if (fx == "freel") Lane(f, now, tele, 0.35f, ReelReach, ReelWidth, "rush", t0, Blow(f, mult, 0f, q => { Boss.DragTo(f.Unit, q, ReelHaul); GameLog.Write("The green light hauls you toward its open chest."); }));
            else if (fx == "fpounce") Pounce(f, now, tele, t0, mult);
            else if (fx == "tide") Tide(f, now, Mathf.Max(Hazards.MinTele, tele), t0);
            else if (fx == "frise") Rise(f, now, Mathf.Max(FloodRise, tele), t0);
            else if (fx == "fdive") { _emerge = null; _diveOk = Floods(f).Count > 0; if (!_diveOk) Rise(f, now, Mathf.Max(FloodRise, tele), t0); }      // no water up: the dive raises it instead
            else if (fx == "hands")
            {
                var (hx, hy) = Ballistics.Pos(f.Unit); var z = Hazards.Add(HazardShape.Disc, "disc", "lantern", now, tele, 0.4f, 0, f); z.Ax = hx; z.Ay = hy; z.R = HandsRange; z.Once = true;
                z.Hit = Blow(f, mult, 1.0f, q => { GameLog.Write("Cold hands come up out of water that is not there and pull your legs out from under you."); CombatFx.PxAt("ferry_hands", q.X, q.Y); });
                z.Upd = (th, n) => { var (qx, qy) = Ballistics.Pos(f.Unit); th.Ax = qx; th.Ay = qy; };
            }
            else if (fx == "flare")
            {
                // the lantern sweep: a cone that turns across SweepDeg; only light that reaches you (no cover between) and that you are looking at dazzles
                var (lx, ly) = Lamp(f); float dir = Random.value < 0.5f ? 1f : -1f, a0 = 0f, danger = f.Phase == 2 ? FlareSeconds * 1.5f : FlareSeconds;      // phase 2: it sweeps out and back
                var z = Hazards.Add(HazardShape.Cone, "cone", "lantern", now, tele, danger, 0, f); z.Span = ConeSpan; z.R = FlareRange; z.Hit = (zz, q) => { if (f.Finished || f.Broken || !Clear(zz.Ax, zz.Ay, q)) return; Dazzle(f, q); };
                z.Upd = (th, n) =>
                {
                    var (ax, ay) = Lamp(f); th.Ax = ax; th.Ay = ay;
                    if (n < th.TautAt - 0.3f) { var (qx, qy) = Ballistics.Pos(t0.IsAlive() ? t0 : ts[0]); a0 = Mathf.Atan2(qy - ay, qx - ax) * Mathf.Rad2Deg - dir * SweepDeg / 2f; }
                    float k = Mathf.Clamp01((n - th.TautAt) / danger); if (f.Phase == 2) k = k < 0.5f ? 2f * k : 2f - 2f * k; th.Angle = a0 + dir * SweepDeg * k;
                };
                z.Upd(z, now); _ = lx; _ = ly;
            }
        }

        static (float x, float y) _pounceTo = (-1f, -1f); static bool _whiffed;
        /// <summary>The Pounce: a lane across the deck toward the nearest player (tracks until 0.3 s before it goes bright, then frozen); when it goes bright he is at its far end and everyone on it is hit. Sidestep or dive.</summary>
        static void Pounce(Boss.Fight f, float now, float tele, ICombatant t0, float mult)
        {
            var z = Hazards.Add(HazardShape.Line, "rush", "lantern", now, tele, 0.35f, 0, f); z.Width = 1.6f; z.Hit = Blow(f, mult, 0.8f); bool frozen = false; float ang = 0f;
            z.Upd = (th, n) =>
            {
                if (frozen) return; var (x0, y0) = Ballistics.Pos(f.Unit); var (tx, ty) = Ballistics.Pos(t0);
                if (n < th.TautAt - 0.3f) ang = Mathf.Atan2(ty - y0, tx - x0);
                else frozen = true;
                float dx = Mathf.Cos(ang), dy = Mathf.Sin(ang), want = Mathf.Min(14f, Mathf.Sqrt((tx - x0) * (tx - x0) + (ty - y0) * (ty - y0)) + 1.5f), l = 0f;
                for (; l < want; l += 0.25f) { int ix = Mathf.FloorToInt(x0 + dx * l), iy = Mathf.FloorToInt(y0 + dy * l); var t = TerrainMap.GetTile(ix, iy); if (t == null || t.Type == TileType.Solid || t.Type == TileType.Door || !OnDeckTile(ix, iy)) break; }
                th.Ax = x0; th.Ay = y0; th.Bx = x0 + dx * l; th.By = y0 + dy * l; if (frozen) _pounceTo = (th.Bx, th.By);
            };
            z.Upd(z, now);
        }

        /// <summary>The tide: a 3-tile band of water washes along the deck (it starts 16 tiles to one side of the nearest player and runs past him; phase 2: a second one comes from the other side). Whoever it catches, unless dry in the lee of a
        /// wreck or diving, is hurt a little and slowed 3 s, and a hand comes up under them (a disc with its own tell). The path is marked (dashed) 1.5 s before.</summary>
        static void Tide(Boss.Fight f, float now, float tele, ICombatant t0)
        {
            float tx = Ballistics.Pos(t0).x, dir = Random.value < 0.5f ? 1f : -1f, lo = DeckX0 + 1.5f, hi = DeckX1 - 0.5f;
            float a = Mathf.Clamp(tx - dir * 16f, lo, hi), b = Mathf.Clamp(tx + dir * 16f, lo, hi);
            if (Mathf.Abs(b - a) < 10f) { dir = -dir; a = Mathf.Clamp(tx - dir * 16f, lo, hi); b = Mathf.Clamp(tx + dir * 16f, lo, hi); }
            Band(f, now, tele, a, b); if (f.Phase == 2) Band(f, now, tele, b, a);
        }
        static void Band(Boss.Fight f, float now, float tele, float x0, float x1)     // 2026-12-10 (review C1): tele = the move's own wind-up (Tide Wind = TideTele), so the splash and the x2 window land when the water goes bright
        {
            float y0 = DeckY0, y1 = DeckY1 + 1f, dur = Mathf.Abs(x1 - x0) / TideSpeed;
            for (int k = 0; k < 2; k++) { var m = Hazards.Add(HazardShape.Line, "lane", "tide", now, tele, 0f, 0, f); m.Width = (y1 - y0) / 2f; m.Ax = x0; m.Bx = x1; m.Ay = m.By = y0 + (k + 0.5f) * m.Width; }   // the path, a harmless dashed marker (two strips: the net width byte tops out at 12)
            var z = Hazards.Add(HazardShape.Line, "lane", "tide", now, tele, dur, 0, f); z.Width = TideWidth; z.Once = true;
            z.Upd = (th, n) => { float x = Mathf.Lerp(x0, x1, Mathf.Clamp01((n - th.TautAt) / dur)); th.Ax = th.Bx = x; th.Ay = y0; th.By = y1; };
            var wet = Blow(f, 0.3f, 0f);
            z.Hit = (th, q) =>
            {
                if (f.Finished || f.Broken || Dry(q)) return; wet(th, q); Rt.Of(q).SlowUntil = Mathf.Max(Rt.Of(q).SlowUntil, Time.time + TideSlow);
                var (qx, qy) = Ballistics.Pos(q); var d = Hazards.Add(HazardShape.Disc, "disc", "tide", Time.time, 1.0f, 0.3f, 0, f); d.Ax = qx; d.Ay = qy; d.R = HandsR; d.Once = true;
                d.Hit = Blow(f, 0.4f, 1.0f, qq => GameLog.Write("Cold hands come up through the black water and pull your legs out from under you.")); CombatFx.PxAt("ferry_hands", q.X, q.Y);
                GameLog.Write("The water that is not there washes over you. It is cold, and it drags.");
            };
            z.Upd(z, now);
        }

        static List<Hazard> Floods(Boss.Fight f) { var l = new List<Hazard>(); float now = Time.time; foreach (var z in Hazards.All) if (z.Owner == f && z.Tint == "flood" && now < z.SlackAt) l.Add(z); return l; }
        /// <summary>RISE: 2 (phase 2: 3) zones. The first rises beside the nearest player (its edge 1 tile off him), the rest at random 14+ tiles from each other. Wading slows; the lee of a wreck is dry.</summary>
        static void Rise(Boss.Fight f, float now, float tele, ICombatant t0)
        {
            float lo = DeckX0 + 4f, hi = DeckX1 - 4f, tx = Ballistics.Pos(t0).x; var cs = new List<float> { Mathf.Clamp(tx + (Random.value < 0.5f ? -1f : 1f) * (FloodW / 2f + 1f), lo, hi) };
            for (int g = 0; cs.Count < (f.Phase == 2 ? 3 : 2) && g < 40; g++) { float c = Random.Range(lo, hi); if (cs.TrueForAll(x => Mathf.Abs(x - c) >= FloodW + 2f)) cs.Add(c); }
            foreach (float c in cs)
            {
                var z = Hazards.Add(HazardShape.Line, "lane", "flood", now, tele, FloodSeconds, 0, f); z.Width = FloodW; z.Ax = z.Bx = c; z.Ay = DeckY0; z.By = DeckY1 + 1f; z.GoneAt = z.SlackAt + FloodEbb;      // (the ebb: grey and fading)
                z.Hit = (th, q) => { if (f.Finished || f.Broken || Dry(q) || !OnDeck(q)) return; Rt.Of(q).SlowUntil = Mathf.Max(Rt.Of(q).SlowUntil, Time.time + 0.9f); };
            }
            Sfx.Play("drowned_hands", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 0.8f, 0.04f);
        }
        /// <summary>The surfacing: a disc under the nearest player (tracks until AimLock before it goes bright, then frozen); he glides toward it under the water (the lantern is his tell) and arrives when it goes bright.</summary>
        static void Emerge(Boss.Fight f, float now, float tele, ICombatant t0, float mult)
        {
            var z = Hazards.Add(HazardShape.Disc, "disc", "tide", now, tele, 0.35f, 0, f); z.R = EmergeR; z.Once = true; var (x0, y0) = Ballistics.Pos(t0); z.Ax = x0; z.Ay = y0; float last = now;
            z.Hit = Blow(f, mult, 1.0f, q => GameLog.Write("The black water opens under you and the thing comes up through it."));
            z.Upd = (th, n) =>
            {
                float dt = Mathf.Clamp(n - last, 0f, 0.1f); last = n;
                if (n < th.TautAt - Hazards.AimLock && t0.IsAlive()) { var (tx, ty) = Ballistics.Pos(t0); th.Ax = Mathf.Clamp(tx, DeckX0 + 0.5f, DeckX1 - 0.5f); th.Ay = Mathf.Clamp(ty, DeckY0 + 0.5f, DeckY1 - 0.5f); }
                _emerge = (th.Ax, th.Ay); if (!Under(f)) return;
                var (bx, by) = Ballistics.Pos(f.Unit); float dx = th.Ax - bx, dy = th.Ay - by, d = Mathf.Sqrt(dx * dx + dy * dy), st = Mathf.Min(d, DiveSpeed * dt); if (st > 0.001f) Arrive(f, bx + dx / d * st, by + dy / d * st);
            };
            z.Upd(z, now);
        }

        /// <summary>Boss.Land's slide: he arrives at the Pounce lane's end (the same tile-plus-offset slide as Boss.StepIn; Rt.Glide draws it).</summary>
        static void Arrive(Boss.Fight f, float tx, float ty)
        {
            var h = f.Unit; int x = Mathf.FloorToInt(tx), y = Mathf.FloorToInt(ty);
            if (OnDeckTile(x, y) && TerrainMap.CanEnterTile(x, y) && TerrainMap.UnitAt(x, y, h) == null) { h.X = x; h.Y = y; Rt.SetOffset(h, tx - x - 0.5f, ty - y - 0.5f); }
        }

        /// <summary>The cone's touch: damage and, if your crosshair is on the light, aim gone and dazed 2 s. Looking away only costs the damage.</summary>
        static void Dazzle(Boss.Fight f, Player q)
        {
            var h = f.Unit; if (h.EquippedWeapon != null) { Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, 0.5f); } finally { Parry.Unparryable = false; } }
            if (!LooksAt(q, h)) return; var aim = Gunplay.AimOf(q); aim.Steady = 0f; aim.Bloom = Gunplay.PlayerMaxBloom; Body.Concuss(q, 2f);
            GameLog.Write("You looked at the lantern. The face in the glass looked back, and the green light burns into your eyes.");
        }

        /// <summary>2026-12-11 (Yan's playtest: "his attacks have barely any visual effects"): a strip laid down the move's own lane, from its start to its end (CombatFxView.PxStretch sizes it to the lane).</summary>
        static void LaneFx(Boss.Fight f, string kind, string px)
        {
            Hazard z = null; foreach (var q in Hazards.All) if (q.Owner == f && q.Kind == kind && (z == null || q.Born > z.Born)) z = q;
            if (z != null) CombatFx.PxAt(px, Mathf.FloorToInt(z.Ax), Mathf.FloorToInt(z.Ay), z.Bx, z.By);
        }

        public static void Land(Boss.Fight f, Boss.Move m, string fx, int hi)
        {
            if (f.Mirror || Net.Client) return; float now = Time.time; var h = f.Unit;
            if (fx == "fdive" && !_whiffed && _diveOk)
            {
                SetSub(f, true); Sfx.Play("drowned_hands", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f); CombatFx.PxAt("ripples", h.X, h.Y);
                var ts = Targets(f); if (ts.Count > 0) Emerge(f, now, Mathf.Max(Hazards.MinTele, Boss.GapBefore(m, 1) * f.MoveSpeed), ts[0], Boss.MultOf(m, 1));
                return;                   // no opening while he is under
            }
            if (fx == "femerge" && !_whiffed && _emerge.HasValue) { var (ex, ey) = _emerge.Value; _emerge = null; SetSub(f, false); Arrive(f, ex, ey); Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(h.X, h.Y), 0.9f, 0.04f); CombatFx.PxAt("ferry_land", h.X, h.Y); }
            if (fx == "fdive") return;
            if (_whiffed) return;     // it whiffed at a target in the trunk (decided at the wind-up): no sound, no opening
            if (fx == "fpounce") { if (_pounceTo.x >= 0f) Arrive(f, _pounceTo.x, _pounceTo.y); Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(h.X, h.Y), 0.9f, 0.04f); CombatFx.PxAt("ferry_land", h.X, h.Y); }
            else if (fx == "tide") { Sfx.Play("drowned_hands", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f); }                       // (the hands come up under whoever the tide catches: Tide)
            else if (fx == "fbite") { Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(h.X, h.Y), 0.7f, 0.04f); LaneFx(f, "lane", "ferry_bite"); }
            else if (fx == "hands") { Sfx.Play("drowned_hands", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f); }                     // (the hands come up under each one caught: the disc's Hit)
            else if (fx == "flare") { Sfx.Play("lantern_flare", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.03f); var (lx, ly) = Lamp(f); CombatFx.PxAt("ferry_lure", Mathf.FloorToInt(lx), Mathf.FloorToInt(ly)); }
            if (fx == "fclaw") LaneFx(f, "lane", "ferry_claw"); else if (fx == "freel") LaneFx(f, "rush", "ferry_reel");
            if (fx == "fclaw" && m.Name == "Double Claw" && hi == 0) { var ts = Targets(f); if (ts.Count > 0) Lane(f, now, Hazards.MinTele, 0.25f, ClawReach, ClawWidth, "lane", ts[0], Blow(f, Boss.MultOf(m, 0), 0f)); }
            f.ExposedFrom = now; f.ExposedUntil = now + (fx == "flare" ? FlareSeconds * (f.Phase == 2 ? 1.5f : 1f) + (h.Hp <= h.MaxHp * 0.4f ? 3f : 0.5f) : m.Open * f.MoveSpeed);      // (review C4: x speed, like his idle) phase 3 (40 %): the glass is cracked, a sweep leaves him open for 3 s (the lantern as its own target is not built)
        }

        static void Defeated(Player p, HumanEnemy h)
        {
            var fd = Boss.Fights.FirstOrDefault(q => q.Def == Def); SetSub(fd, false); Hazards.ClearOwner(fd); h.Inventory.Items.Add(new InventoryItem { Id = "ferry_lantern", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 2f, Price = 2600 });
            Story.Journal("The Ferryman: on the Stranded Ferry's car deck something drowned and split open crawled through a lake that is not there, and lured with a lantern. The water is gone. The lantern is cold, and yours.");
            GameLog.Event("It folds flat onto the deck. The green light in the lantern gutters and goes out, and the water goes with it.");
        }
    }
}
