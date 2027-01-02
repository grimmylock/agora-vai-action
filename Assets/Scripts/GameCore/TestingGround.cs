// Testing Ground (Yan, 2026-10-20: "an option at the menu for a 'testing ground' with enemy spawners and chests with all the
// loot for testing and stuff"). A small walled range of its own, started from the main menu: an armory crate with every
// weapon, armor and supply in the game (free, unlimited), a spawner terminal that puts any faction at any rank, or any
// mutant, on the spawn pad (or near you), and a lane of every kind of cover. It is a dev tool, outside the living world:
// no squads walk in, nothing seeds it, no anomalies (rule 7 is about the real maps).
using System.Collections.Generic;
using System.Linq;
using GameData;
using static GameCore.TileType;

namespace GameCore
{
    public static class TestingGround
    {
        public const string Zone = "testing_ground";
        public const string Armory = "Armory Crate", Spawner = "Spawner Terminal", Pad = "Spawn Pad";
        public const int W = 64, H = 40;

        public static bool Here => MacroState.Current != null && MacroState.Current.CurrentZoneId == Zone;

        /// <summary>The range: you arrive at the west end by the armory and the terminal; the spawn pad is 40 tiles east.
        /// Between them, lanes of cover: sandbags, concrete, wood (rounds go through), desks and barrels you can shove,
        /// an explosive barrel, a fence, brush, and a hut with a door and windows for room fights.</summary>
        public static MapLayout Map()
        {
            var c = new TerrainCanvas(W, H, TerrainCanvas.Seed(Zone));
            c.Paint(0, 0, W, H, GroundType.Grass);
            c.PaintNoise(GroundType.Dirt, 6f, 0.62f, 1);
            c.Keep(0, 0, W, H);                                                       // the dresser leaves it as drawn
            // the west yard: arrival, armory, terminal, on concrete
            c.Paint(2, 14, 10, 12, GroundType.Concrete);
            c.Landmark("arrive:" + Zone, 6, 20);
            c.Put(4, 16, HardCover, "lockers").Landmark(Armory, 4, 16);
            c.Put(4, 23, HardCover, "machine").Landmark(Spawner, 4, 23);
            // the spawn pad, east
            c.Paint(52, 15, 9, 10, GroundType.Concrete);
            c.Landmark(Pad, 56, 20);
            // lane 1 (north): hard cover - sandbags and concrete blocks at staggered ranges
            for (int x = 16; x <= 46; x += 6) { c.Put(x, 6, HardCover, "sandbags").Put(x + 1, 6, HardCover, "sandbags"); c.Put(x + 3, 10, HardCover, "block"); }
            // lane 2 (middle): light cover - wooden crates, desks to tip, rust barrels to kick, one explosive barrel
            for (int x = 18; x <= 44; x += 6) { c.Put(x, 17, ScatterCover, "crate"); c.Put(x + 2, 21, ScatterCover, "desk"); c.Put(x + 4, 24, ScatterCover, "rustbarrel"); }
            c.Put(34, 19, Barrel);
            // lane 3 (south): a fence line with a gap, brush, and a hut (door west, windows) to clear
            c.Fence(16, 30, 30, 30, gapAt: 23, gap: 2);
            c.ScatterIn(16, 32, 14, 5, ScatterCover, 0.18f, "brush");
            c.Building(36, 28, 9, 7, "wall", GroundType.Concrete, (36, 31));
            c.Put(40, 28, Solid, "window").Put(44, 31, Solid, "window");
            c.Put(39, 32, ScatterCover, "desk").Put(42, 30, HardCover, "lockers");
            c.Border(Solid, 1, 0, "wall");
            var m = c.ToMapLayout();
            m.FullSize = true;
            return m;
        }

        /// <summary>From the main menu: a fresh Scavenger dropped on the range with a fat purse, a big carry limit, and every
        /// faction hostile so whatever you spawn fights you.</summary>
        /// <summary>True from the main menu's Testing Ground until a new game or a load: the death screen offers Respawn.</summary>
        public static bool Session;
        static (int x, int y) _spawn;

        /// <summary>2027-01-02: walking the new Perimeter layout (TierMaps.PerimeterTest.cs), or one of its dungeons.</summary>
        public static bool OnPerimeterTest;

        /// <summary>The same for map 2 (TierMaps.ValleyTest.cs).</summary>
        public static bool OnValleyTest;

        /// <summary>The same for map 3 (TierMaps.HubTest.cs).</summary>
        public static bool OnHubTest;

        public static void HubTest(Player p)
        {
            OnHubTest = true; OnPerimeterTest = false; OnValleyTest = false; _again = () => HubTest(Player.Current); _againZone = TierMaps.HubTestZone;
            MacroState.Current.CurrentZoneId = TierMaps.HubTestZone; ZoneTravel.EnterZone(TierMaps.HubTestZone);
            GameLog.Write("[TESTING GROUND] The new Hub and Rail-Yards layout: no people yet. You start on the south road; the Hub's gate is up the road, on the right.");
        }

        /// <summary>Map 4 (TierMaps.BarracksTest.cs): no dungeons, so no flag to come back by.</summary>
        public static void BarracksTest(Player p)
        {
            OnPerimeterTest = OnValleyTest = OnHubTest = false; _again = () => BarracksTest(Player.Current); _againZone = TierMaps.BarracksTestZone;
            MacroState.Current.CurrentZoneId = TierMaps.BarracksTestZone; ZoneTravel.EnterZone(TierMaps.BarracksTestZone);
            GameLog.Write("[TESTING GROUND] The new Vanguard Barracks layout: no people yet. You start at the south gate; the road runs round the parade ground to the Barrier.");
        }

        public static void ValleyTest(Player p)
        {
            OnValleyTest = true; OnPerimeterTest = false; OnHubTest = false; _again = () => ValleyTest(Player.Current); _againZone = TierMaps.ValleyTestZone;
            MacroState.Current.CurrentZoneId = TierMaps.ValleyTestZone; ZoneTravel.EnterZone(TierMaps.ValleyTestZone);
            GameLog.Write("[TESTING GROUND] The new Black Valley and Industrial Basin layout: no people yet. You start at the factory gate; the road runs north.");
        }

        public static void PerimeterTest(Player p)
        {
            OnPerimeterTest = true; OnValleyTest = false; OnHubTest = false; _again = () => PerimeterTest(Player.Current); _againZone = TierMaps.PerimeterTestZone;   // (pause menu: BACK TO RANGE)
            MacroState.Current.CurrentZoneId = TierMaps.PerimeterTestZone; ZoneTravel.EnterZone(TierMaps.PerimeterTestZone);
            Tier1Story.TestDrainJob();
            GameLog.Write("[TESTING GROUND] The new Perimeter layout: no people yet. You start in the village; the road runs from the south-east to the north.");
        }

        public static void Start()
        {
            GameBootstrap.StartNewGame(new CharacterSpec(), Zone);
            var p = Player.Current;
            Session = true; OnPerimeterTest = false; OnValleyTest = false; OnHubTest = false; _spawn = (p.X, p.Y); _again = null; _againZone = null;
            foreach (var f in FactionDatabase.Factions.Keys) p.Reputation[f] = -3 * Player.RepPoint;
            p.Reputation["Wanderers"] = 0;   // 2026-12-11 (Yan): Wanderers stay Neutral on the range
            p.Ru = 999999; p.CarryCapacityBonus = 500; p.ApplyCarryEffects();
            Dummies.Clear(); Numbers.Clear(); LastHp.Clear(); Noted.Clear();
            SpawnDummy(13, 19, null, null); SpawnDummy(26, 19, "Raiders", "Rookie"); SpawnDummy(40, 19, "Garrison", "Veteran");   // 7, 20 and 34 tiles out
            GameLog.Write("[TESTING GROUND] E at the armory crate: any gear, free. E at the spawner terminal: any enemy, on the pad or near you.");
        }

        // ---------------- what the panel does ----------------

        public static readonly string[] Kinds = { "Standard", "HollowPoint", "ArmorPiercing", "Dart" };   // (a gun only gets the loads its caliber has: see RefillAmmo)

        public static InventoryItem ItemOf(ShopItemDef d, int qty = 1) => new InventoryItem
        { Id = d.Id, Name = d.Name, WeightKg = d.WeightKg, Qty = qty, Type = d.Type, Price = d.Price, Category = d.Category, Key = d.Key };

        /// <summary>The bosses' own weapons or suits (kept out of every shop and loot table, so ShopDatabase.Items lacks them): the armory lists them too, after the shop items.</summary>
        public static System.Collections.Generic.List<ShopItemDef> BossItems(bool weapons)
        {
            var l = new System.Collections.Generic.List<ShopItemDef>();
            if (weapons) { foreach (var c in GameData.WeaponDatabase.Categories) foreach (var w in c.Value) if (GameData.WeaponDatabase.Unique.Contains(w.Key)) l.Add(new ShopItemDef { Id = $"weapon_{c.Key}_{w.Key}", Name = w.Value.Name, Price = 0, WeightKg = w.Value.WeightKg ?? 3f, Type = "weapon", Category = c.Key, Key = w.Key, Tier = w.Value.Tier }); }
            else foreach (var t in GameData.ArmorDatabase.Tiers) foreach (var a in t.Value) if (GameData.ArmorDatabase.Unique.Contains(a.Key)) l.Add(new ShopItemDef { Id = $"armor_{t.Key}_{a.Key}", Name = a.Value.Name, Price = 0, WeightKg = a.Value.WeightKg ?? 4f, Type = "armor", Category = t.Key, Key = a.Key, Tier = int.Parse(t.Key.Replace("tier", "")) });
            return l;
        }

        public static void Take(Player p, ShopItemDef d, bool equip)
        {
            p.AddItem(ItemOf(d, d.Type == "weapon" || d.Type == "armor" ? 1 : 5));
            if (equip && d.Type == "weapon") { p.EquipWeaponFromInventory(d.Id); RefillAmmo(p); }
            else if (equip && d.Type == "armor") p.EquipArmorFromInventory(d.Id);
            p.ApplyCarryEffects();
            GameLog.Write($"[TESTING GROUND] {(equip ? "Equipped" : "Took")} {d.Name}.");
        }

        /// <summary>RT 7z-c: try two pistols - Point-Blank Execution and Gunslinger, a PSh-18 in each hand, full magazines.</summary>
        public static void GunslingerKit(Player p)
        {
            p.TakePerk("PointBlankExecution"); p.TakePerk("Gunslinger");
            var d = ShopDatabase.Items.First(i => i.Type == "weapon" && i.Category == "sidearm" && i.Key == "PSh18Pchela");
            if (CombatRules.Category(p.EquippedWeapon?.Db) != "sidearm") Take(p, d, true);
            p.AddItem(ItemOf(d));
            p.EquipOffhandFromInventory(d.Id);
            RefillAmmo(p);
            GameLog.Write("[TESTING GROUND] Two pistols: left button fires the right-hand gun, right button the left. R reloads both.");
        }

        // ======================= 2026-12-07 (Yan: "make it so every option for testing a boss sends the player to its arena with it instead of spawning the boss in the testing grounds") =======================
        // Every boss entry goes to the boss's REAL map and lair, with the boss placed the way the game places it (its own Spawn and intro), the lair's flags cleared so it can be fought again,
        // and you landing ~9 tiles from it on the side you would arrive from. Dying in the Testing Ground session restarts the same arena (Respawn); the pause menu's BACK TO RANGE returns to the range.

        static System.Action _again; static string _againZone;

        /// <summary>True while a boss arena (not the range) is being tested: the pause menu offers BACK TO RANGE.</summary>
        public static bool InArena => Session && !Here && _again != null && TerrainMap.ZoneId == _againZone;
        public static void BackToRange(Player p)
        {
            _again = null; _againZone = null; Boss.Reset(); Body.Reset();
            p.HealPermanent(p.MaxHp * 2); p.Hp = p.MaxHp; p.StatusEffects.Bleeding = false;
            if (!Here) { MacroState.Current.CurrentZoneId = Zone; ZoneTravel.EnterZone(Zone); }
            Clear(); p.X = _spawn.x; p.Y = _spawn.y; Rt.SetOffset(p, 0f, 0f);
            GameLog.Write("[TESTING GROUND] Back on the range.");
        }

        /// <summary>Goes to `zone`, clears the world and the story flags in `clear`, and stands every player `dist` tiles from the landmark `lair`, on the side of the landmark `from` (default: where the zone's entry put you).
        /// Returns the lair's landmark (null: the map has none, you stay at the entry); the caller spawns the boss.</summary>
        static LandmarkInstance EnterArena(string zone, string lair, int dist, string from, System.Action again, params string[] clear)
        {
            _again = again; _againZone = zone;
            Boss.Reset(); foreach (var c in clear) Story.Clear(c);
            DungeonLairs.Skip(zone); MacroState.Current.CurrentZoneId = zone; ZoneTravel.EnterZone(zone);
            EncounterState.Enemies.RemoveAll(e => !(e is HumanEnemy h && h.Name == "Body in black armour")); EncounterState.InCombat = false;     // (a tier map's squads are walked in by EnterZone; the arena is the boss alone, and the Visor's body, which EnterZone laid down)
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == lair); if (l == null) return null;
            var fm = from == null ? null : TerrainMap.Landmarks.FirstOrDefault(m => m.Name == from);
            int ex = fm != null ? fm.X : Player.Current.X, ey = fm != null ? fm.Y : Player.Current.Y;
            float dx = ex - l.X, dy = ey - l.Y, len = UnityEngine.Mathf.Sqrt(dx * dx + dy * dy); if (len < 1f) { dx = -1f; dy = 0f; len = 1f; }
            int k = 0;
            foreach (var q in Player.All)
            {
                var (px, py) = TerrainMap.FindNearestEnterable(l.X + (int)(dx / len * dist) + k % 3, l.Y + (int)(dy / len * dist) + k / 3);
                q.X = px; q.Y = py; Rt.SetOffset(q, 0f, 0f); k++;
            }
            return l;
        }

        static void ArenaLog(string what) => GameLog.Write("[TESTING GROUND] " + what + " Dying restarts it; pause menu > BACK TO RANGE to leave.");

        /// <summary>Boss 1: the Visor in Secret Lab Beta's hidden wing: the wall already broken, you at the corridor's near end, his body in black armour in its room (E on it pulls the hatchet and he gets up).</summary>
        public static void VisorDuel(Player p) => VisorFight(p, false);
        public static void VisorDuelNew(Player p) => VisorFight(p, true);
        static void VisorFight(Player p, bool moves)
        {
            NewMoves = moves;      // (he gets up when you pull the hatchet: Boss.WakeVisor reads it)
            var l = EnterArena(Boss.VisorLab, Boss.VisorMark, 8, Boss.CrackedWall, () => VisorFight(Player.Current, moves), "visor_done");
            if (l == null) { var (x, y) = TerrainMap.FindNearestEnterable(p.X + 5, p.Y); Boss.WakeVisor(p, x, y).NewMoves = moves; return; }
            var w = TerrainMap.Landmarks.FirstOrDefault(m => m.Name == Boss.CrackedWall);
            if (w != null && TerrainMap.GetTile(w.X, w.Y).Type == TileType.Solid) TerrainMap.SetTileType(w.X, w.Y, TileType.Difficult, "rubble");
            ArenaLog("Secret Lab Beta, the hidden wing: the body in black armour lies ahead. E on it pulls the hatchet.");
        }

        /// <summary>Boss 4: Spool at the Scrapyard's Dog Kennels, on his crate with the bat.</summary>
        public static void SpoolDuel(Player p)
        {
            var l = EnterArena("scrapyard", SpoolBoss.Lair, 9, null, () => SpoolDuel(Player.Current), SpoolBoss.Done, "spool_spared", "rooke_sided");
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 5, p.Y); SpoolBoss.Spawn(fx, fy, false); return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y + 1); SpoolBoss.Spawn(x, y, true);
            ArenaLog("The Dog Kennels: Spool on his crate (F parries).");
        }

        /// <summary>Boss 5: the Scrap King at his Nest (the Scrapyard's tallest pile), sledgehammer (F parries).</summary>
        public static void KingDuel(Player p) => KingFight(p, false);
        /// <summary>2026-12-26 (Yan: "scrap king - test with new moves"): the same fight, drawn with the new poses (DuelPose). The Verger's below too. A joined friend sees whichever the host picked.</summary>
        public static void KingDuelNew(Player p) => KingFight(p, true);
        public static bool NewMoves;      // the last of these fights asked for was a new-moves one: the map load makes its pictures
        static void KingFight(Player p, bool moves)
        {
            NewMoves = moves;
            var l = EnterArena("scrapyard", Tier2Jobs.King, 9, null, () => KingFight(Player.Current, moves), "king_done", "king_exiled");
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 5, p.Y); var g = Boss.Spawn(Boss.King, fx, fy); g.NewMoves = moves; g.NextMoveAt = UnityEngine.Time.time + 1.6f; return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y + 1);
            var f = Boss.Spawn(Boss.King, x, y); f.NewMoves = moves; f.NextMoveAt = UnityEngine.Time.time + 2.6f; Rt.SetOffset(f.Unit, 0f, 0f);
            Story.Cutscene(x + 0.5f, y + 0.5f, 2.0f);
            ArenaLog("The Scrap King's Nest: the King on his pile with the sledgehammer (F parries)." + (moves ? " New moves." : ""));
        }

        /// <summary>Boss: the Array Commander in the Antenna Grid's Control Bunker (shield while his guards live, Tolik's tackle, the 3-minute broadcast; F parries the white blows).</summary>
        public static void ArrayDuel(Player p)
        {
            var l = EnterArena("antenna_grid", ArrayCommander.Lair, 12, null, () => ArrayDuel(Player.Current), ArrayCommander.Done, ArrayCommander.PeakFlag);
            ArrayCommander.Reset();
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 6, p.Y); ArrayCommander.Spawn(fx, fy); return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y + 1); ArrayCommander.Intro(x, y);
            ArenaLog("The Control Bunker: the Array Commander. Kill his guards, wait for Tolik, you have 3 minutes.");
        }

        /// <summary>The cathedral job on a short contract (8 Husks, then the Verger).</summary>
        public static void CathedralJobTest(Player p) => CathedralJob.StartTest(8);

        /// <summary>Boss 6: the Verger's duel on the range - him 6 tiles in front of you with the scythe (F parries).</summary>
        public static void VergerDuel(Player p) => VergerFight(p, false);
        public static void VergerDuelNew(Player p) => VergerFight(p, true);
        static void VergerFight(Player p, bool moves)
        {
            NewMoves = moves;
            // 2026-11-23 (Yan: "make his entry in the bossfight testing grounds send us to the cathedral"): the cathedral itself, you at the doors, him walking down from the altar end (his introduction plays)
            Boss.Reset(); EncounterState.Enemies.Clear(); EncounterState.InCombat = false; Story.Clear("verger_done");
            DungeonLairs.Skip(CathedralJob.Zone); MacroState.Current.CurrentZoneId = CathedralJob.Zone; ZoneTravel.EnterZone(CathedralJob.Zone);
            var door = CathedralJob.Mark("Cathedral Doors") ?? CathedralJob.Mark(CathedralJob.Rope); var altar = CathedralJob.Mark(CathedralJob.AltarMark) ?? CathedralJob.Mark(CathedralJob.Rope);
            if (door == null || altar == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 6, p.Y); VergerBoss.Spawn(fx, fy, false).NewMoves = moves; return; }
            int k = 0; foreach (var q in Player.All) { int sx = System.Math.Sign(altar.X - door.X), sy = System.Math.Sign(altar.Y - door.Y); var (px, py) = TerrainMap.FindNearestEnterable(door.X + sx * 2 + k % 3, door.Y + sy * (2 + k / 3)); q.X = px; q.Y = py; Rt.SetOffset(q, 0f, 0f); k++; }
            var (x, y) = TerrainMap.FindNearestEnterable(altar.X, altar.Y + 1);
            VergerBoss.Spawn(x, y, true).NewMoves = moves;
            GameLog.Write("[TESTING GROUND] The abandoned cathedral: you at the doors, the Verger coming down the nave from the altar. Main menu > Testing Ground to come back.");
        }

        /// <summary>Boss: the Pallid Elder in the Mutant Den (the secret cave): its niches, hazard lanes and brood as in the game; it stands up as you come into the den.</summary>
        public static void MotherHollowFight(Player p)
        {
            var l = EnterArena(MotherHollow.Zone, MotherHollow.Lair, 10, null, () => MotherHollowFight(Player.Current), MotherHollow.Done);
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 7, p.Y); MotherHollow.Spawn(fx, fy, false); return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y - 1); MotherHollow.Spawn(x, y, true);
            ArenaLog("The Mutant Den: the Pallid Elder stands up (he never walks except to hop: weave the acid, mind the pools that eat the cover, shoot the brood).");
        }

        /// <summary>Boss: the Gallery Choir (the Singer) at Miners' Rest in the valley mine: it never moves, find cover from its note.</summary>
        public static void SingerFight(Player p)
        {
            var l = EnterArena(SingerBoss.Zone, SingerBoss.Lair, 10, null, () => SingerFight(Player.Current), SingerBoss.Done);
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 8, p.Y); SingerBoss.Spawn(fx, fy, false); return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); SingerBoss.Spawn(x, y, true);
            ArenaLog("Miners' Rest: the Gallery Choir at the head of the gallery (cover from its note, dive the grasp, parry the crush).");
        }

        /// <summary>Boss: the Ferryman on the Stranded Ferry's car deck (don't look at the lantern when it flares).</summary>
        public static void FerrymanFight(Player p)
        {
            var l = EnterArena(FerrymanBoss.Zone, FerrymanBoss.Lair, 10, null, () => FerrymanFight(Player.Current), FerrymanBoss.Done);
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 6, p.Y); FerrymanBoss.Spawn(fx, fy, false); return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); FerrymanBoss.Spawn(x, y, true);
            ArenaLog("The Stranded Ferry's car deck: the Ferryman crawls out of the water (parry the bite, dive the hands, look away from the lantern).");
        }

        /// <summary>Boss: the Specimen, grown, in Gamma's Signal Room (with the story flag that the brain escaped Alpha).</summary>
        public static void SpecimenGrownFight(Player p)
        {
            var l = EnterArena(SpecimenGrown.Zone, SpecimenGrown.Lair, 10, null, () => SpecimenGrownFight(Player.Current), SpecimenGrown.Done);
            Story.Set(BrainBoss.Escaped);
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 7, p.Y); SpecimenGrown.Spawn(fx, fy, false); return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); SpecimenGrown.Spawn(x, y, true);
            ArenaLog("Secret Lab Gamma's Signal Room: the Specimen, grown, with its eye (it never moves except to hop: weave the bullets, shoot the eye off its cord).");
        }

        /// <summary>Boss: the Grinder in its Gallery (the Underground Labyrinth's last room, from the tunnel mouth) (dive the bite and the rush, step out of the slam and the gravel).</summary>
        public static void ExcavatorFight(Player p)
        {
            var l = EnterArena("underground_labyrinth", ExcavatorBoss.Lair, 15, "Gallery Tunnel", () => ExcavatorFight(Player.Current), ExcavatorBoss.Done);
            if (l == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 9, p.Y); ExcavatorBoss.Spawn(fx, fy, false); return; }
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); ExcavatorBoss.Spawn(x, y, true);
            ArenaLog("The Grinder's Gallery: the worm rises out of one of its burrows.");
        }

        /// <summary>Boss: the Orderly in the Hospital Morgue. `toTheatre` false: the real flow, the west end of the patrol corridor with the stalker loose (it cannot be hurt; reach the big room and the fight starts).
        /// True: you stand in the Autopsy Theatre itself and the finale begins.</summary>
        public static void OrderlyFight(Player p, bool toTheatre = false)
        {
            OrderlyChase(p);
            if (!toTheatre) return;
            var th = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == OrderlyBoss.Lair); if (th == null) return;
            int k = 0; foreach (var q in Player.All) { var (x, y) = TerrainMap.FindNearestEnterable(th.X - 5 + k % 3, th.Y + 5 + k / 3); q.X = x; q.Y = y; Rt.SetOffset(q, 0f, 0f); k++; }
            _again = () => OrderlyFight(Player.Current, true);
            OrderlyBoss.StartFinale();                                      // (2026-12-17: no stalker to hand over any more: the finale starts as the hive door would shut it)
            var of = OrderlyFrame.Current?.Unit;                          // (2026-12-16: the finale is the frame boss now)
            if (of != null) { var (ox, oy) = TerrainMap.FindNearestEnterable(th.X, th.Y - 3); of.X = ox; of.Y = oy; Rt.SetOffset(of, 0f, 0f); }   // (the stalker was somewhere down the corridor: it is in the room, as it would be at the finale)
            ArenaLog("The Autopsy Theatre: the Orderly.");
        }
        /// <summary>2026-12-31: the same with the hives already burnt: he comes down out of the ceiling.</summary>
        public static void OrderlyAlone(Player p) { OrderlyFight(p, true); _again = () => OrderlyAlone(Player.Current); Hive.Reset(); Swarm.Stop(); OrderlyBoss.Descend(); ArenaLog("The Autopsy Theatre: the hives are burnt, and the Orderly comes down."); }

        /// <summary>2026-12-17 (the swarm prototype, ORDERLY_SWARM_PLAN.md): the Morgue corridor, a flamethrower in every player's hands, a swarm of small Orderlies streaming in from the west end. Hold the left button to burn them off; the fuel runs out. Prototype: no real (shootable) Orderlies yet.</summary>
        public static void OrderlySwarm(Player p)
        {
            OrderlyChase(p); _again = () => OrderlySwarm(Player.Current);   // 2026-12-21 (Yan): starts like a real run, at the Landing; the torch is on the control-room desk, not in your hands
        }

        /// <summary>2026-11-23 (Yan: "add a testing ground entry to the orderly dungeon, spawning right at the beginning of the corridor"): the Hospital Morgue with the Orderly's story fresh, you standing at the WEST END of the long patrol corridor (Yan, 2026-11-23: "i meant the long patrol one"): the stalker is loose and patrolling it, the chase corridor and the big room lie east.</summary>
        public static void OrderlyChase(Player p)
        {
            _again = () => OrderlyFight(Player.Current, false); _againZone = OrderlyBoss.MorgueZone; Boss.Reset(); Swarm.Reset();
            Story.Clear(OrderlyBoss.Done); Story.Clear("orderly_stalking");
            // a fresh run every time: the torch, the cranks and the opened doors of the last one are forgotten; the boiler's power is on (the real game earns it), or the door at x106 is dead
            foreach (var key in LabLocks.KeysOf(OrderlyBoss.MorgueZone)) MacroState.Current.Keys.Remove(key); MacroState.Current.PersistedZoneTerrain.Remove(OrderlyBoss.MorgueZone);
            MacroState.Current.CurrentZoneId = OrderlyBoss.MorgueZone; ZoneTravel.EnterZone(OrderlyBoss.MorgueZone);
            var power = LabLocks.Key("power"); MacroState.Current.Keys.Add(power); LabLocks.Granted(power, false);
            var (x, y) = TerrainMap.FindNearestEnterable(104, 16);   // 2026-12-17: the stalker is gone; you start at the Landing's east door and the power door's far side wakes the swarm (Swarm.RunTick)
            EncounterState.InCombat = false; foreach (var q in Player.All) { q.X = x; q.Y = y; Rt.SetOffset(q, 0f, 0f); }   // co-op: everyone starts together
            GameLog.Write("[TESTING GROUND] Hospital Morgue, the Landing. Walk east through the power door: the swarm wakes and chases you. The torch hangs in the control room off the chase corridor; the hive door (south hall, east end) shuts behind you. Main menu > Testing Ground to come back.");
        }

        /// <summary>Boss 2 (Yan: "add a 'go to brain boss' button in the testing ground, if you just spawn him there the fight wont work"):
        /// the brain needs its own room - the lab's breakable cover, the walls that stop its orbs and beams, the pulse's reach - so this
        /// takes you to Secret Lab Alpha with your range kit: the vat fresh (even if it escaped before), the lab's other occupants
        /// gone, you at the room's south side. Back to the range: the main menu's Testing Ground.</summary>
        /// <summary>Tier 5: the Mind Weaver in the Lattice Foundry's Coil Hall (WeaverBoss.cs; threads). You stand at the hall's west side; the Weaver is in the middle.</summary>
        public static void WeaverFight(Player p)
        {
            MacroState.Current.StoryFlags.Remove("f:" + WeaverBoss.DoneFlag);
            MacroState.Current.CurrentZoneId = WeaverBoss.Zone;
            ZoneTravel.EnterZone(WeaverBoss.Zone);
            EncounterState.Enemies.RemoveAll(e => !WeaverBoss.Is(e));
            EncounterState.InCombat = false;
            WeaverBoss.LayBodies(WeaverBoss.Spawn(WeaverBoss.HomeX, WeaverBoss.HomeY));   // the hall's dead husks she strings up
            var (x, y) = TerrainMap.FindNearestEnterable(27, 23);
            p.X = x; p.Y = y; Rt.SetOffset(p, 0f, 0f);
            GameLog.Write("[TESTING GROUND] The Coil Hall. The Mind Weaver hangs in the middle of the hall: dashed = coming, bright = hurts, a melee swing cuts a loop. Main menu > Testing Ground to come back.");
        }

        public static void BrainFight(Player p)
        {
            MacroState.Current.StoryFlags.Remove("f:" + BrainBoss.Escaped);
            MacroState.Current.CurrentZoneId = BrainBoss.Lab;
            ZoneTravel.EnterZone(BrainBoss.Lab);
            EncounterState.Enemies.RemoveAll(e => !BrainBoss.Is(e));
            EncounterState.InCombat = false;
            var (x, y) = TerrainMap.FindNearestEnterable(BrainBoss.VatX, BrainBoss.VatY + 7);
            p.X = x; p.Y = y; Rt.SetOffset(p, 0f, 0f);
            GameLog.Write("[TESTING GROUND] Secret Lab Alpha, the vat room. Walk up to it. Main menu > Testing Ground to come back.");
        }

        /// <summary>Story, Tier 2 beat 1 "Taken" (Yan, 2026-11-16: "add the mission to the testing ground, a button that takes us directly to the cutscene where we're kidnapped and the mission starts"):
        /// the Scrapyard at the Gatehouse and the grab begins at once (Tier2Story.StartForTest); the rest is the real mission. Press it again to start over.</summary>
        public static void TakenMission(Player p)
        {
            Tier2Story.StartForTest();
            GameLog.Write("[TESTING GROUND] Tier 2, \"Taken\": the Scrapyard at the Gatehouse, the grab starts now. Your guns go in the Garrison's box and come back at the top of the hatch. Main menu > Testing Ground to come back.");
        }

        /// <summary>"Taken" from the hatch down: no grab or interrogation, straight into the maze with the squad behind you.</summary>
        public static void TakenTunnels(Player p)
        {
            Tier2Story.StartForTest(tunnels: true);
            GameLog.Write("[TESTING GROUND] \"Taken\", the tunnels: find the lab door before they lose patience. Main menu > Testing Ground to come back.");
        }

        /// <summary>Bonfire Village at the Medic's House door, everybody left where they live: its Blender version or today's art.</summary>
        public static void MedicsHouse(bool blender)
        {
            WorldArt.Blender = blender; const string home = "bonfire_village";
            MacroState.Current.CurrentZoneId = home; ZoneTravel.EnterZone(home);
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == "Medic's House"); int k = 0;
            if (l != null) foreach (var q in Player.All) { var (x, y) = TerrainMap.FindNearestEnterable(l.X + k++, l.Y + 2); q.X = x; q.Y = y; Rt.SetOffset(q, 0f, 0f); }
            GameLog.Write("[TESTING GROUND] Bonfire Village, the Medic's House. Main menu > Testing Ground to come back.");
        }

        /// <summary>A map drawn in Blender or as today, at its way in: one entry a finished map (TestingGroundUI).</summary>
        public static void BlenderMap(string zone, bool blender)
        {
            WorldArt.Blender = blender; MacroState.Current.CurrentZoneId = zone; ZoneTravel.EnterZone(zone);
            GameLog.Write("[TESTING GROUND] " + (GameData.MacroMapDatabase.Find(zone)?.Name ?? zone) + ". Main menu > Testing Ground to come back.");
        }

        /// <summary>Boss 3: the platform form (Levels 1-2 of Sub-Station Depths): the flooded level with its water deep again and the eel in it. `level` 1 or 2.</summary>
        public static void EelPlatformFight(Player p, int level)
        {
            string zone = level == 2 ? LabLocks.Depths2 : LabLocks.Depths1; var keys = MacroState.Current.Keys;
            foreach (var k in new[] { "depths_drain1", "depths_drain2", "depths_drain3" }) keys.Remove(k);
            keys.Add("depths_staff"); keys.Add("depths_fuse"); keys.Add("depths_power"); if (level == 2) keys.Add("depths_drain1");        // the way down is open; level 2's pump needs level 1's (its own water stays deep)
            MacroState.Current.CurrentZoneId = zone; ZoneTravel.EnterZone(zone);
            EncounterState.Enemies.Clear(); EncounterState.InCombat = false;
            var up = TerrainMap.Landmarks.FirstOrDefault(l => l.Name == "Stairs Up");                 // 2026-11-18 (Yan: "the player spawns in the water ... and is unable to move"): EnterZone had no way in to use here, so you landed on the old map's coordinates; stand on the level's own way in
            if (up != null) { var (ux, uy) = TerrainMap.FindNearestEnterable(up.X, up.Y + 1); p.X = ux; p.Y = uy; Rt.SetOffset(p, 0f, 0f); }
            GameLog.Write($"[TESTING GROUND] Sub-Station Depths, level {level}: deep water and the eel, which hunts you across the catwalks. Run the pump to drain it. Main menu > Testing Ground to come back.");
        }

        /// <summary>Boss 3: the eel's arena (Sub-Station Depths, the Sump): four deep pools, the eel fresh (even if it fled before), you on the steps down into the room - it comes when you step in.</summary>
        public static void EelFight(Player p, float hpFraction = 1f)
        {
            MacroState.Current.StoryFlags.Remove("f:" + EelArena.Fled);
            MacroState.Current.CurrentZoneId = LabLocks.Depths3;
            ZoneTravel.EnterZone(LabLocks.Depths3);
            EncounterState.Enemies.RemoveAll(e => !EelArena.Is(e)); EncounterState.InCombat = false;
            if (EelArena.Origin.x > 0) { var (x, y) = TerrainMap.FindNearestEnterable(EelArena.Origin.x - 2, EelArena.Origin.y - 8); p.X = x; p.Y = y; Rt.SetOffset(p, 0f, 0f); }      // the ledge at the walkway, north-west of the deck
            if (EelArena.Unit != null && hpFraction < 1f) EelArena.SetHp(System.Math.Max(2, (int)(EelArena.MaxHp * hpFraction)));
            GameLog.Write("[TESTING GROUND] The Sump. Down the walkway and onto the deck: the grating goes live. Stand at a pole while the eel is shielded. Main menu > Testing Ground to come back.");
        }

        /// <summary>Yan: "when i die in the testing ground i have to leave to the menu, add a respawn button in the death screen only for
        /// there". Back on your feet with your kit: on the range at the start (the range cleared, the dummies kept), or - died to the
        /// brain - straight back into a fresh brain fight.</summary>
        public static void Respawn(Player p)
        {
            Body.Reset();
            p.HealPermanent(p.MaxHp * 2); p.Hp = p.MaxHp; p.StatusEffects.Bleeding = false;
            var s = Rt.Of(p); s.DiveUntil = -1f; s.ProneUntil = -1f; s.Stamina = Rt.StaminaMax; s.Slow = false; Rt.SetSlow(false);
            GameState.Current.CurrentTurn = Turn.Player;
            if (Tier2Story.InProgress && (TerrainMap.ZoneId == Tier2Story.Maze || TerrainMap.ZoneId == "scrapyard")) { TakenMission(p); return; }   // died in the mission: straight back to the grab
            if (Tier4Story.SiegeOn) { Tier4Story.StartForTest(); return; }                               // died in the siege: straight back to the dawn
            if (TerrainMap.ZoneId == BrainBoss.Lab) { BrainFight(p); return; }
            if (TerrainMap.ZoneId == LabLocks.Depths3) { EelFight(p); return; }
            if (InArena) { _again(); GameLog.Write("[TESTING GROUND] Respawned at the arena."); return; }   // died in a boss arena: the same fight again
            if (!Here) { MacroState.Current.CurrentZoneId = Zone; ZoneTravel.EnterZone(Zone); }
            Clear();
            p.X = _spawn.x; p.Y = _spawn.y; Rt.SetOffset(p, 0f, 0f);
            GameLog.Write("[TESTING GROUND] Respawned.");
        }

        /// <summary>300 rounds of every ammo kind for every gun you carry, and full magazines.</summary>
        public static void RefillAmmo(Player p)
        {
            var guns = p.Inventory.Items.Where(i => i.Type == "weapon" && i.Category != "melee")
                .Select(i => WeaponDatabase.Categories.TryGetValue(i.Category ?? "", out var cat) && cat.TryGetValue(i.Key ?? "", out var d) ? d : null)
                .Concat(new[] { p.EquippedWeapon?.Db, p.SecondaryWeapon?.Db }).Where(d => d != null && d.Range != "Adjacent").Distinct();
            foreach (var d in guns) foreach (var k in Ammo.Kinds(d)) Ammo.Add(p.Inventory, Ammo.Key(d, k), 300 - Ammo.Get(p.Inventory, Ammo.Key(d, k)));      // every load of the gun's own caliber
            foreach (var w in new[] { p.EquippedWeapon, p.SecondaryWeapon, p.OffhandWeapon }) if (w != null && !CombatRules.IsMelee(w)) { w.CurrentMagazine = w.MagCapacity; w.IsJammed = false; }
            GameLog.Write("[TESTING GROUND] Ammo topped up.");
        }

        public static void Heal(Player p)
        {
            if (Body.Down(p)) Body.GetUp(p);
            p.HealPermanent(p.MaxHp * 2);
            p.StatusEffects.Bleeding = false;
            GameLog.Write("[TESTING GROUND] Patched up.");
        }

        public static void Clear()
        {
            EncounterState.Enemies.RemoveAll(e => !Companion.Is(e) && !IsDummy(e));   // the dummies stay (the terminal adds more)
            EncounterState.InCombat = false;
            GameLog.Write("[TESTING GROUND] Range cleared.");
        }

        /// <summary>Rank -> the tier its gear is drawn for (Rookie/Experienced 1 ... Legend 6).</summary>
        public static int TierOf(string rank) => System.Math.Max(1, CombatRules.RankIndex(rank));

        /// <summary>`n` of a faction at a rank: on the pad, or 8 tiles in front of you (east). Aware = they know where you are.</summary>
        public static List<HumanEnemy> SpawnHumans(Player p, string faction, string rank, int n, bool near, bool aware)
        {
            var list = new List<HumanEnemy>();
            foreach (var (x, y) in Spots(p, n, near))
            {
                var (w, a) = EncounterGeneration.PickFactionLoadout(faction, rank, TierOf(rank), isLeader: list.Count == 0);
                var h = new HumanEnemy($"{faction} {rank}", x, y, faction, rank, w, a) { IsAggroed = aware };
                HumanLootSystem.RollSpawnStash(h, TierOf(rank));
                EncounterState.Enemies.Add(h); list.Add(h);
            }
            Spawned(n, $"{faction} {rank}", aware);
            return list;
        }

        public static List<Mutant> SpawnMutants(Player p, MutantDef def, int n, bool near, bool aware)
        {
            var list = new List<Mutant>();
            foreach (var (x, y) in Spots(p, n, near))
            {
                var m = EncounterGeneration.CreateMutantFromDb(def, x, y); m.IsAggroed = aware;
                EncounterState.Enemies.Add(m); list.Add(m);
            }
            Spawned(n, def.Name, aware);
            return list;
        }

        public static IEnumerable<MutantDef> AllMutants() => MutantDatabase.Tiers.OrderBy(t => t.Key).SelectMany(t => t.Value.Values).Concat(new[] { Gaunt.ElderDef }).Concat(MutantDatabase.Wards.Values);   // 2026-11-17: the Elder Gaunt (story-only otherwise) can be spawned on the range too

        static void Spawned(int n, string what, bool aware)
        {
            if (aware && EncounterState.Enemies.Any(e => e.IsAlive() && e.IsAggroed && !IsDummy(e) && !EnemyAI.FriendlyToPlayer(e))) EncounterState.InCombat = true;
            GameLog.Write($"[TESTING GROUND] {n} x {what} {(aware ? "- they know you're here" : "- unaware")}.");
        }

        static List<(int x, int y)> Spots(Player p, int n, bool near)
        {
            var pad = TerrainMap.Landmarks.FirstOrDefault(l => l.Name == Pad);
            var (cx, cy) = near || pad == null ? (System.Math.Min(TerrainMap.Width - 2, p.X + 8), p.Y) : (pad.X, pad.Y);
            var taken = new HashSet<(int, int)>(EncounterState.Enemies.Where(e => e.IsAlive()).Select(e => (e.X, e.Y))) { (p.X, p.Y) };
            var spots = new List<(int, int)>();
            for (int i = 0; i < n; i++)
            {
                var s = TerrainMap.FindNearestEnterable(cx, cy);
                for (int k = 0; k < 30 && taken.Contains(s); k++) s = TerrainMap.FindNearestEnterable(cx + UnityEngine.Random.Range(-3, 4), cy + UnityEngine.Random.Range(-3, 4));
                taken.Add(s); spots.Add(s);
            }
            return spots;
        }

        // ---------------- target dummies and damage numbers ----------------
        // Yan: "add a target dummy that shows damage numbers". A dummy is a person kitted as a faction at a rank (or bare) who
        // never moves, shoots, wanders or notices you. Every hit on the range shows its damage over the target (head hits
        // yellow, kills red); a dummy heals fully 3 s after its last hit, and one you drop stands up again 3 s later, so
        // you can count the hits to kill. ponytail: it uses the faction's own person sprite, not a straw dummy of its own.

        public const string DummyFaction = "Target Dummy";
        public const float ResetAfter = 3f;
        public class Dummy { public HumanEnemy H; public int X, Y; public string Faction, Rank; public float LastHit = -99f; public int Hits, Total; }
        public static readonly List<Dummy> Dummies = new List<Dummy>();
        public class Number { public ICombatant Who; public string Text; public int Kind; public float At; }   // Kind: 0 body, 1 head, 2 kill
        public static readonly List<Number> Numbers = new List<Number>();
        public const float NumberSeconds = 1.1f;
        public static float Now = -1f;                                            // the harness sets the clock; the game uses Time.time
        static float T => Now >= 0f ? Now : UnityEngine.Time.time;
        static readonly Dictionary<ICombatant, int> LastHp = new Dictionary<ICombatant, int>(), Noted = new Dictionary<ICombatant, int>();

        public static bool IsDummy(ICombatant u) => u is HumanEnemy h && h.FactionName == DummyFaction;

        /// <summary>A dummy at (x, y) wearing what `faction` gives a `rank` (null faction: no armor at all). Unarmed.</summary>
        // 2026-12-03 (execution test): a human at 15 % of his health holding a gun or blade of the chosen class, 8 tiles out, so a Space (or E) execution can be tried at once without wounding anyone first.
        public static bool WoundedAwake;
        public static readonly string[] WoundedClasses = { "Pistol", "SMG", "Shotgun", "Assault rifle", "Sniper rifle", "Heavy gun", "Knife", "Club", "Unarmed" };
        public static HumanEnemy SpawnWounded(Player p, string cls)
        {
            var (cat, key) = cls switch { "Pistol" => ("sidearm", "Halden45Service"), "SMG" => ("smg", "CorvanWasp9"), "Shotgun" => ("shotgun", "Kaban12"), "Assault rifle" => ("assault", "CorvanBattleRifle"), "Sniper rifle" => ("sniper", "SV2Strela"),
                "Heavy gun" => ("heavy", "CorvanLMG"), "Knife" => ("melee", "HuntingKnife"), "Club" => ("melee", "WoodenBaseballBat"), _ => ((string)null, (string)null) };
            WeaponDef wd = cat != null && WeaponDatabase.Categories.TryGetValue(cat, out var c) && c.TryGetValue(key, out var d) ? d : null;
            var (x, y) = Spots(p, 1, true)[0]; var armor = EncounterGeneration.PickFactionLoadout("Raiders", "Veteran", TierOf("Veteran")).armor;
            var h = new HumanEnemy("Wounded " + cls, x, y, "Raiders", "Veteran", wd, armor) { IsAggroed = WoundedAwake };
            h.Hp = System.Math.Max(1, (int)(h.MaxHp * 0.15f)); EncounterState.Enemies.Add(h);
            GameLog.Write($"[TESTING GROUND] A wounded {cls.ToLower()} man ({h.Hp}/{h.MaxHp} HP), {(WoundedAwake ? "awake" : "asleep")}. Walk up and press SPACE (or E).");
            return h;
        }

        public static HumanEnemy SpawnDummy(int x, int y, string faction, string rank)
        {
            var armor = faction == null ? null : EncounterGeneration.PickFactionLoadout(faction, rank, TierOf(rank)).armor;
            var h = new HumanEnemy(faction == null ? "Target Dummy" : $"Dummy ({faction} {rank})", x, y, DummyFaction, rank ?? "Rookie", null, armor) { IsAggroed = false };
            EncounterState.Enemies.Add(h);
            Dummies.Add(new Dummy { H = h, X = x, Y = y, Faction = faction, Rank = rank });
            return h;
        }

        public static HumanEnemy SpawnDummy(Player p, string faction, string rank, bool near)
        {
            var (x, y) = Spots(p, 1, near)[0];
            GameLog.Write($"[TESTING GROUND] A target dummy{(faction == null ? " with no armor" : $" kitted as a {faction} {rank}")}.");
            return SpawnDummy(x, y, faction, rank);
        }

        /// <summary>Gunplay.Resolve and Melee.Strike tell us the part a hit landed on; any other damage (a blast, bleeding)
        /// shows up as plain numbers from the HP change in Tick.</summary>
        public static void Note(ICombatant u, int dmg, string part)
        {
            if (!Here || u == null || dmg <= 0) return;
            Noted[u] = (Noted.TryGetValue(u, out var n) ? n : 0) + dmg;
            Show(u, dmg, part);
        }

        static void Show(ICombatant u, int dmg, string part)
        {
            bool dead = !u.IsAlive(); string numText = $"{dmg}{(part != null ? " " + part.ToLowerInvariant() : "")}{(dead ? " KILL" : "")}"; int numKind = dead ? 2 : part == "Head" ? 1 : 0;
            Numbers.Add(new Number { Who = u, Text = numText, Kind = numKind, At = T }); NetWorld.TapNumber(u, numText, numKind);      // co-op: the friends' numbers
            var d = Dummies.FirstOrDefault(q => q.H == u);
            if (d == null) return;
            d.Hits++; d.Total += dmg; d.LastHit = T;
            if (dead) GameLog.Write($"[TESTING GROUND] {d.H.Name} down: {d.Hits} hit{(d.Hits == 1 ? "" : "s")}, {d.Total} damage.");
        }

        /// <summary>Every frame on the range (Rt.WorldTick): dummies stay put and unaware, heal or stand up again, and HP lost
        /// without a Note becomes a number too.</summary>
        /// <summary>Old damage numbers go. A joined friend runs only this of Tick.</summary>
        public static void ExpireNumbers() { float now = T; for (int i = Numbers.Count - 1; i >= 0; i--) if (now - Numbers[i].At > NumberSeconds) Numbers.RemoveAt(i); }

        public static void Tick()
        {
            float now = T;
            ExpireNumbers();
            foreach (var e in EncounterState.Enemies.ToList())
            {
                int hp = e.Hp, last = LastHp.TryGetValue(e, out var l) ? l : hp, noted = Noted.TryGetValue(e, out var n) ? n : 0;
                if (last - hp > noted) Show(e, last - hp - noted, null);
                LastHp[e] = hp; Noted.Remove(e);
            }
            foreach (var d in Dummies.ToList())
            {
                d.H.IsAggroed = false;
                if (now - d.LastHit < ResetAfter) continue;
                if (!d.H.IsAlive())
                {
                    EncounterState.Enemies.Remove(d.H); Dummies.Remove(d); LastHp.Remove(d.H);
                    SpawnDummy(d.X, d.Y, d.Faction, d.Rank);   // (not put in LastHp: the fresh one's full HP isn't a hit, and a huge "last" showed as 2147... damage)
                }
                else if (d.Hits > 0)
                {
                    Body.Forget(d.H); d.H.Hp = d.H.MaxHp; d.H.StatusEffects.Bleeding = false; d.Hits = 0; d.Total = 0;
                    LastHp[d.H] = d.H.Hp;
                }
            }
        }

        /// <summary>E next to the crate or the terminal opens the panel on that page.</summary>
        public static bool TryInteract(Player p)
        {
            if (!Here) return false;
            foreach (var l in TerrainMap.Landmarks)
            {
                if (System.Math.Max(System.Math.Abs(l.X - p.X), System.Math.Abs(l.Y - p.Y)) > 2) continue;
                if (l.Name == Armory) { TestingGroundUI.Open(false); return true; }
                if (l.Name == Spawner) { TestingGroundUI.Open(true); return true; }
            }
            return false;
        }
    }
}
