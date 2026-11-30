// 2026-11-30: the game-side driver of the new eel fight (EelDeck.cs = the logic, EelFightSpec.cs = the numbers). It lives in the redone Depths level 3 (plan letters: the four poles are 'Ξ'; the core's
// origin is found from them), makes a plain stationary Mutant (the same trick as the old tail: AttackDamage 0, Ap 0, Mp 0, so the normal bullet/blade pipeline hits it) for the eel's HP bar and to take
// hits, and each world tick: maps Player.All onto DeckPlayers (co-op), starts the fight when someone steps on the cement core, feeds the HP the players took off the unit into EelDeck.Damage (and puts
// the held HP back), ticks the deck, and turns its events into damage, throws and log lines. The shield is grounded by the PARRY-AND-SLAM beat (Yan): with the shield up it mostly head-slams; parry a slam (Parry.Try, the normal guard) while standing within 2 tiles of a standing pole and the head is turned into the pole (EelDeck.ParryCheck / Pin). INTERIM: the unit is not drawn by anything but the normal mutant sprite; no cutscenes, no eel sprite yet, no net sync. Spawns only while Story flag eel_fled is unset.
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
        public static void SetHp(int hp) { if (Deck != null) { Deck.Hp = hp; lastHp = hp; } }
        public const int MaxHp = 20000;
        static readonly MutantDef Def = new MutantDef { Name = Name, Tier = 3, Hp = MaxHp, PhysDR = 0.1f, AnomDR = 0.3f, Ap = 0, Mp = 0, Ac = 10, AttackDamage = 0, Behavior = "boss", PanicThreshold = 0f };
        static readonly Dictionary<Player, DeckPlayer> Map = new Dictionary<Player, DeckPlayer>(); static readonly Dictionary<int, Player> ById = new Dictionary<int, Player>();
        public static readonly HashSet<(int x, int y)> Grid = new HashSet<(int, int)>();      // world tiles of the electrified ring and gantry
        public static int LastPole;      // the pole the eel was last pinned at (the view's death clip plays there)
        static int lastHp; static bool announced;

        public static bool Active => Deck != null && !Deck.Dead;
        public static void Reset() { Grid.Clear(); Deck = null; Unit = null; Map.Clear(); ById.Clear(); announced = false; }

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
            Origin = o.Value; BuildGrid(rows); Deck = new EelDeck(MaxHp, 20261130) { InGrid = dp => Grid.Contains((Mathf.FloorToInt(Origin.x + dp.X), Mathf.FloorToInt(Origin.y + dp.Y)))&& !dp.OnCore, ParryCheck = dp => ById.TryGetValue(dp.Id, out var pl) && Parry.Try(pl, Unit) != Parry.Result.None };
            Unit = new Mutant(Name, Origin.x + 10, Origin.y - 3, Def) { Hp = MaxHp }; EncounterState.Enemies.Add(Unit); lastHp = Unit.Hp;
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

        /// <summary>Per world tick (Rt.WorldTick). Real time only.</summary>
        public static void Tick(float dt)
        {
            if (Deck == null || Unit == null) return; var alive = Player.All.Where(p => p.IsAlive()).ToList(); if (alive.Count == 0) return;
            float now = Deck.Now;
            foreach (var p in alive)
            {
                if (!Map.TryGetValue(p, out var dp)) { dp = new DeckPlayer(Map.Count + 1, 0, 0); Map[p] = dp; ById[dp.Id] = p; }
                var (wx, wy) = Ballistics.Pos(p); dp.Hp = 1e9f; dp.Dead = false; if (!dp.Dragged) { dp.X = wx - Origin.x; dp.Y = wy - Origin.y; }
            }
            var dps = alive.Select(p => Map[p]).ToList();
            if (!Deck.Started)
            {
                if (dps.Any(d => d.OnCore && d.X > 1f && d.Y > 1f && d.X < EelFightSpec.CoreW - 1f && d.Y < EelFightSpec.CoreH - 1f)) { Deck.Start(0f); Unit.IsAggroed = true; GameLog.Event("The grating hums. Every plate on the deck's rim is live now."); }
                else return;
            }
            // what the players took off the unit goes into the deck (which may hold it at a threshold, shielded) and the deck's HP goes back onto the unit
            int took = lastHp - Unit.Hp; if (took > 0) Deck.Damage(took, Deck.Now);
            Unit.Hp = Deck.Hp; lastHp = Unit.Hp;
            if (Deck.Shielded) { if (!announced) { announced = true; GameLog.Event("The eel's skin crawls with a blue shield. Stand by a power pole, and parry its head slam into it."); } }
            else announced = false;
            Deck.Tick(dt, dps);
            foreach (var e in Deck.Events) Apply(e); Deck.Events.Clear();
            if (Deck.Dead) { Story.Set(Fled); EncounterState.Enemies.Remove(Unit); Unit.Hp = 0; GameLog.Event("The eel goes slack. The grating goes quiet."); Spoils(); }
        }

        static void Apply(EelDeck.Ev e)
        {
            Player p = e.Who >= 0 && ById.TryGetValue(e.Who, out var q) ? q : null;
            switch (e.Kind)
            {
                case "ring": case "hazard": case "head": case "tail": case "bite":
                    if (p == null) break; int dmg = Mathf.Max(1, Mathf.RoundToInt(e.Dmg * 10f));         // the deck's numbers are per 100 HP; the game's players have 1000
                    string what = e.Kind == "ring" ? "The grating shocks you" : e.Kind == "hazard" ? "A thrown eel shocks you" : e.Kind == "bite" ? "The eel's bite" : e.Kind == "head" ? "The head slams down" : "The tail sweeps you";
                    if (e.Kind == "ring" || e.Kind == "hazard") { _acc += dmg; if (_acc < 25) break; dmg = _acc; _acc = 0; }          // per-second damage arrives in small steps: apply it in lumps so the log is not spammed
                    Hurt(p, dmg, what, e.Kind == "ring" || e.Kind == "hazard" ? "Psi" : "Phys"); break;
                case "dragged": if (p != null) GameLog.Write("The eel drags you toward the water."); break;
                case "thrown": if (p != null) { var (wx, wy) = ToWorld(e.X, e.Y); p.X = Mathf.FloorToInt(wx); p.Y = Mathf.FloorToInt(wy); Rt.SetOffset(p, wx - p.X - 0.5f, wy - p.Y - 0.5f); GameLog.Write("The tail throws you back on the deck."); } break;
                case "grounded": LastPole = Deck.PinnedPole >= 0 ? Deck.PinnedPole : LastPole; GameLog.Event("The shield grounds out through the pole. The eel convulses."); break;
                case "torn": GameLog.Event("The pole tears loose. Cables spit sparks across the deck."); break;
            }
        }
        static int _acc;

        static void Hurt(Player p, int dmg, string what, string kind)
        {
            int dealt = Mathf.RoundToInt(dmg * (1f - Mathf.Min(0.75f, kind == "Psi" ? p.AnomDR : p.PhysDR)));
            p.Hp = System.Math.Max(0, p.Hp - dealt);
            if (p.IsAlive()) Body.Hit(p, "Torso", 0f, dealt, kind);
            GameLog.Write($"{what} for {dealt}.");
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
