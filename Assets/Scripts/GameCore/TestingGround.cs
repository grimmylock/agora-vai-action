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

        public static void Start()
        {
            GameBootstrap.StartNewGame(new CharacterSpec(), Zone);
            var p = Player.Current;
            Session = true; _spawn = (p.X, p.Y);
            foreach (var f in FactionDatabase.Factions.Keys) p.Reputation[f] = -3 * Player.RepPoint;
            p.Ru = 999999; p.CarryCapacityBonus = 500; p.ApplyCarryEffects();
            Dummies.Clear(); Numbers.Clear(); LastHp.Clear(); Noted.Clear();
            SpawnDummy(13, 19, null, null); SpawnDummy(26, 19, "Raiders", "Rookie"); SpawnDummy(40, 19, "Garrison", "Veteran");   // 7, 20 and 34 tiles out
            GameLog.Write("[TESTING GROUND] E at the armory crate: any gear, free. E at the spawner terminal: any enemy, on the pad or near you.");
        }

        // ---------------- what the panel does ----------------

        public static readonly string[] Kinds = { "Standard", "HollowPoint", "ArmorPiercing", "Dart" };   // (a gun only gets the loads its caliber has: see RefillAmmo)

        public static InventoryItem ItemOf(ShopItemDef d, int qty = 1) => new InventoryItem
        { Id = d.Id, Name = d.Name, WeightKg = d.WeightKg, Qty = qty, Type = d.Type, Price = d.Price, Category = d.Category, Key = d.Key };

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

        /// <summary>Boss 1: the Visor's duel on the range - the hatchet in your hand, him getting up 5 tiles in front of you.</summary>
        public static void VisorDuel(Player p)
        {
            var (x, y) = TerrainMap.FindNearestEnterable(p.X + 5, p.Y);
            Boss.WakeVisor(p, x, y);
        }

        /// <summary>Boss 4: Spool's duel on the range - him 5 tiles in front of you, the bat in his hands (F parries).</summary>
        public static void SpoolDuel(Player p)
        {
            var (x, y) = TerrainMap.FindNearestEnterable(p.X + 5, p.Y);
            SpoolBoss.Spawn(x, y, false);
        }

        /// <summary>The cathedral job on a short contract (8 Husks, then the Verger).</summary>
        public static void CathedralJobTest(Player p) => CathedralJob.StartTest(8);

        /// <summary>Boss 6: the Verger's duel on the range - him 6 tiles in front of you with the scythe (F parries).</summary>
        public static void VergerDuel(Player p)
        {
            // 2026-11-23 (Yan: "make his entry in the bossfight testing grounds send us to the cathedral"): the cathedral itself, you at the doors, him walking down from the altar end (his introduction plays)
            Boss.Reset(); EncounterState.Enemies.Clear(); EncounterState.InCombat = false; Story.Clear("verger_done");
            DungeonLairs.Skip(CathedralJob.Zone); MacroState.Current.CurrentZoneId = CathedralJob.Zone; ZoneTravel.EnterZone(CathedralJob.Zone);
            var door = CathedralJob.Mark("Cathedral Doors") ?? CathedralJob.Mark(CathedralJob.Rope); var altar = CathedralJob.Mark(CathedralJob.AltarMark) ?? CathedralJob.Mark(CathedralJob.Rope);
            if (door == null || altar == null) { var (fx, fy) = TerrainMap.FindNearestEnterable(p.X + 6, p.Y); VergerBoss.Spawn(fx, fy, false); return; }
            int k = 0; foreach (var q in Player.All) { int sx = System.Math.Sign(altar.X - door.X), sy = System.Math.Sign(altar.Y - door.Y); var (px, py) = TerrainMap.FindNearestEnterable(door.X + sx * 2 + k % 3, door.Y + sy * (2 + k / 3)); q.X = px; q.Y = py; Rt.SetOffset(q, 0f, 0f); k++; }
            var (x, y) = TerrainMap.FindNearestEnterable(altar.X, altar.Y + 1);
            VergerBoss.Spawn(x, y, true);
            GameLog.Write("[TESTING GROUND] The abandoned cathedral: you at the doors, the Verger coming down the nave from the altar. Main menu > Testing Ground to come back.");
        }

        /// <summary>2026-11-21: Mother Hollow on the range, 7 tiles in front of you (the range has no niches: her brood crawls in from 10 tiles round her).</summary>
        public static void MotherHollowFight(Player p)
        {
            var (x, y) = TerrainMap.FindNearestEnterable(p.X + 7, p.Y);
            MotherHollow.Spawn(x, y, false);
        }

        /// <summary>2026-11-21: the Singer on the range, 8 tiles in front of you (it never moves: find cover from its note).</summary>
        public static void SingerFight(Player p)
        {
            var (x, y) = TerrainMap.FindNearestEnterable(p.X + 8, p.Y);
            SingerBoss.Spawn(x, y, false);
        }

        /// <summary>2026-11-21: the Ferryman on the range, 6 tiles in front of you (don't look at the lantern when it flares).</summary>
        public static void FerrymanFight(Player p)
        {
            var (x, y) = TerrainMap.FindNearestEnterable(p.X + 6, p.Y);
            FerrymanBoss.Spawn(x, y, false);
        }

        /// <summary>2026-11-21: the Specimen, grown, on the range, 7 tiles in front of you.</summary>
        public static void SpecimenGrownFight(Player p)
        {
            var (x, y) = TerrainMap.FindNearestEnterable(p.X + 7, p.Y);
            SpecimenGrown.Spawn(x, y, false);
        }

        /// <summary>2026-11-21: the Excavator on the range, 9 tiles in front of you.</summary>
        public static void ExcavatorFight(Player p) { var (x, y) = TerrainMap.FindNearestEnterable(p.X + 9, p.Y); ExcavatorBoss.Spawn(x, y, false); }
        /// <summary>2026-11-21: the Orderly on the range, 6 tiles in front of you.</summary>
        public static void OrderlyFight(Player p) { var (x, y) = TerrainMap.FindNearestEnterable(p.X + 6, p.Y); OrderlyBoss.Spawn(x, y, false); }
        /// <summary>2026-11-21: the Orderly as a STALKER on the range: it roams six points on a ring round you, hunts what it sees or hears and cannot be hurt (the boiler power does not exist here: it never ends).</summary>
        public static void OrderlyStalkFight(Player p) { OrderlyBoss.RingWaypoints(p.X, p.Y, 14); OrderlyBoss.SpawnStalker(); GameLog.Write("[TESTING GROUND] The Orderly is loose on the range. It cannot be hurt. Stay out of its sight and quiet. Main menu > Testing Ground to come back."); }

        /// <summary>2026-11-23 (Yan: "add a testing ground entry to the orderly dungeon, spawning right at the beginning of the corridor"): the Hospital Morgue with the Orderly's story fresh, you standing at the WEST END of the long patrol corridor (Yan, 2026-11-23: "i meant the long patrol one"): the stalker is loose and patrolling it, the chase corridor and the big room lie east.</summary>
        public static void OrderlyChase(Player p)
        {
            Story.Clear(OrderlyBoss.Done); Story.Clear("orderly_stalking");
            MacroState.Current.CurrentZoneId = OrderlyBoss.MorgueZone; ZoneTravel.EnterZone(OrderlyBoss.MorgueZone);
            var (x, y) = TerrainMap.FindNearestEnterable(OrderlyBoss.PatrolStart.x, OrderlyBoss.PatrolStart.y);
            EncounterState.InCombat = false; p.X = x; p.Y = y; Rt.SetOffset(p, 0f, 0f); OrderlyBoss.Tick(0f);
            GameLog.Write("[TESTING GROUND] Hospital Morgue, the west end of the long corridor. The Orderly is loose and patrols it: use the rooms off it to hide, the chase corridor and the big room are east. Main menu > Testing Ground to come back.");
        }

        /// <summary>Boss 5: the Scrap King's duel on the range (the sledgehammer, F parries), him 5 tiles in front of you.</summary>
        public static void KingDuel(Player p)
        {
            var (x, y) = TerrainMap.FindNearestEnterable(p.X + 5, p.Y);
            var f = Boss.Spawn(Boss.King, x, y); f.NextMoveAt = UnityEngine.Time.time + 1.6f;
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
            WeaverBoss.Spawn(WeaverBoss.HomeX, WeaverBoss.HomeY);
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
            if (EelArena.Origin.x > 0) { var (x, y) = TerrainMap.FindNearestEnterable(EelArena.Origin.x + 10, EelArena.Origin.y - 8); p.X = x; p.Y = y; Rt.SetOffset(p, 0f, 0f); }      // the gantry, north of the deck
            if (EelArena.Unit != null && hpFraction < 1f) { EelArena.Unit.Hp = System.Math.Max(2, (int)(EelArena.MaxHp * hpFraction)); EelArena.SetHp(EelArena.Unit.Hp); }
            GameLog.Write("[TESTING GROUND] The Sump: four deep pools. Step onto the deck: the grating goes live. Stand at a pole while the eel is shielded. Main menu > Testing Ground to come back.");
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
            EncounterState.Enemies.RemoveAll(e => e != Companion.Current && !IsDummy(e));   // the dummies stay (the terminal adds more)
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
        public static void Tick()
        {
            float now = T;
            Numbers.RemoveAll(n => now - n.At > NumberSeconds);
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
                    LastHp[SpawnDummy(d.X, d.Y, d.Faction, d.Rank)] = int.MaxValue;   // (the fresh one's full HP isn't a hit)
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
