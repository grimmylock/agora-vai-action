// Boss: the Ferryman (Tier 3, Stranded Ferry: the Car Deck; BOSS_CONCEPTS_V3.md 3, BOSS_ROSTER.md 4). REDONE 2026-11-21 from Yan's own ChatGPT drawing (ArtSource/mutants_anim/boss_concepts/gpt/ferryman_native.png, ferryman_from_gpt.py): a drowned
// corpse that became an anglerfish - a split torso for a mouth, rib teeth, four long human limbs bent backwards, a spine growing out of its back with a ship's lantern on it and a drowned face in the glass. Side on, crawls. Drawn from Pixel Lab clips (BossArt key "ferryman").
// The fight is Boss.cs with effects of its own:
//  - the Bite (white: parry it; a lunge across the deck) and the Claw (a long arm);
//  - the Lure (red): the lantern blazes: every player within FlareRange whose crosshair is ON the light (within FlareCone degrees) is dazzled: aim gone, dazed 2 s. "Don't look at it": a dive does not help;
//  - the Hands: it strikes the deck and drowned hands come up round it: everyone within HandsRange not diving is pulled down (knocked down, a little hurt);
//  - phase 2: the Reel (red: the lantern swings and the light hauls you toward the mouth, then the bite), the Double Claw.
// Co-op: it fights the nearest player; the lure and the hands catch everyone. Host-side only.
// NOT built from the brief yet: the phantom lake (water slow zones), the deck tilting and rolling cars, the dive and ambush from the water (the dive / emerge clips exist), the lantern as a breakable weak point.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class FerrymanBoss
    {
        public const string Lair = "Car Deck", Zone = "stranded_ferry", Done = "ferryman_done", Trophy = "Ferry Lantern";
        public const float WakeRange = 12f, FlareRange = 10f, FlareCone = 30f, HandsRange = 6f;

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
                new Boss.Move { Name = "Reel", Wind = 1.1f, Danger = true, MaxDist = 10f, Mult = 1.0f, Effects = new[] { "freel" }, Weight = 2, Open = 1.6f, Phase2Only = true, Clip = "lure" },
                new Boss.Move { Name = "Double Claw", Wind = 0.7f, Danger = true, MaxDist = 4.5f, Mult = 0.8f, Effects = new[] { "fclaw" }, Weight = 2, Open = 1.6f, Phase2Only = true, Clip = "claw" },
            },
        };
        static FerrymanBoss() { Def.Defeated = Defeated; }

        static bool _spawnedHere;
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; Hazards.Reset(); }

        public static void Tick(float dt)
        {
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
            var f = Boss.Spawn(Def, x, y); Rt.SetOffset(f.Unit, 0f, 0f);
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
        static List<Player> Targets(Boss.Fight f) => Player.All.Where(q => q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(q, f.Unit)).ToList();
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
        public static Hazard Lane(Boss.Fight f, float now, float tele, float danger, float len, float width, string kind, Player t0, System.Action<Hazard, Player> hit)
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
            if (fx == "fbite") Lane(f, now, tele, 0.3f, BiteReach, BiteWidth, "lane", t0, Blow(f, mult, 0.5f));
            else if (fx == "fclaw") Lane(f, now, tele, 0.25f, ClawReach, ClawWidth, "lane", t0, Blow(f, mult, 0f));
            else if (fx == "freel") Lane(f, now, tele, 0.35f, ReelReach, ReelWidth, "rush", t0, Blow(f, mult, 0f, q => { Boss.DragTo(f.Unit, q, ReelHaul); GameLog.Write("The green light hauls you toward its open chest."); }));
            else if (fx == "hands")
            {
                var (hx, hy) = Ballistics.Pos(f.Unit); var z = Hazards.Add(HazardShape.Disc, "disc", "lantern", now, tele, 0.4f, 0, f); z.Ax = hx; z.Ay = hy; z.R = HandsRange; z.Once = true;
                z.Hit = Blow(f, mult, 1.0f, q => GameLog.Write("Cold hands come up out of water that is not there and pull your legs out from under you."));
                z.Upd = (th, n) => { var (qx, qy) = Ballistics.Pos(f.Unit); th.Ax = qx; th.Ay = qy; };
            }
            else if (fx == "flare")
            {
                // the lantern sweep: a cone that turns across SweepDeg; only light that reaches you (no cover between) and that you are looking at dazzles
                var (lx, ly) = Lamp(f); float dir = Random.value < 0.5f ? 1f : -1f, a0 = 0f, danger = FlareSeconds;
                var z = Hazards.Add(HazardShape.Cone, "cone", "lantern", now, tele, danger, 0, f); z.Span = ConeSpan; z.R = FlareRange; z.Hit = (zz, q) => { if (f.Finished || f.Broken || !Clear(zz.Ax, zz.Ay, q)) return; Dazzle(f, q); };
                z.Upd = (th, n) =>
                {
                    var (ax, ay) = Lamp(f); th.Ax = ax; th.Ay = ay;
                    if (n < th.TautAt - 0.3f) { var (qx, qy) = Ballistics.Pos(t0.IsAlive() ? t0 : ts[0]); a0 = Mathf.Atan2(qy - ay, qx - ax) * Mathf.Rad2Deg - dir * SweepDeg / 2f; }
                    float k = Mathf.Clamp01((n - th.TautAt) / danger); th.Angle = a0 + dir * SweepDeg * k;
                };
                z.Upd(z, now); _ = lx; _ = ly;
            }
        }

        /// <summary>The cone's touch: damage and, if your crosshair is on the light, aim gone and dazed 2 s. Looking away only costs the damage.</summary>
        static void Dazzle(Boss.Fight f, Player q)
        {
            var h = f.Unit; if (h.EquippedWeapon != null) { Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, 0.5f); } finally { Parry.Unparryable = false; } }
            if (!LooksAt(q, h)) return; var aim = Gunplay.AimOf(q); aim.Steady = 0f; aim.Bloom = Gunplay.PlayerMaxBloom; Body.Concuss(q, 2f);
            GameLog.Write("You looked at the lantern. The face in the glass looked back, and the green light burns into your eyes.");
        }

        public static void Land(Boss.Fight f, Boss.Move m, string fx, int hi)
        {
            if (f.Mirror || Net.Client) return; float now = Time.time; var h = f.Unit;
            if (fx == "fbite") Sfx.Play("bucket_slam", TacticalGridView.GridToWorld(h.X, h.Y), 0.7f, 0.04f);
            else if (fx == "hands") { Sfx.Play("drowned_hands", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f); CombatFx.PxAt("splash", h.X, h.Y); }
            else if (fx == "flare") { CombatFx.PxAt("thunderclap", h.X, h.Y); Sfx.Play("lantern_flare", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.03f); }
            if (fx == "fclaw" && m.Name == "Double Claw" && hi == 0) { var ts = Targets(f); if (ts.Count > 0) Lane(f, now, Hazards.MinTele, 0.25f, ClawReach, ClawWidth, "lane", ts[0], Blow(f, Boss.MultOf(m, 0), 0f)); }
            f.ExposedFrom = now; f.ExposedUntil = now + (fx == "flare" ? FlareSeconds + 0.5f : m.Open);
        }

        static void Defeated(Player p, HumanEnemy h)
        {
            Hazards.ClearOwner(Boss.Fights.FirstOrDefault(q => q.Def == Def)); h.Inventory.Items.Add(new InventoryItem { Id = "ferry_lantern", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 2f, Price = 2600 });
            Story.Journal("The Ferryman: on the Stranded Ferry's car deck something drowned and split open crawled through a lake that is not there, and lured with a lantern. The water is gone. The lantern is cold, and yours.");
            GameLog.Event("It folds flat onto the deck. The green light in the lantern gutters and goes out, and the water goes with it.");
        }
    }
}
