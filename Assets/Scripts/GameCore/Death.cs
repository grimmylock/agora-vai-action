// Yan (2026-10-20): three death states when playing together.
//  1. Downed (Body.cs): crawl about, a friend holding E gets you up.
//  2. Dead: you bleed out (or are finished off) while a friend is still standing. You lose reputation and one equipped item
//     (primary, secondary or armor) wears one step; a friend can bring you back with E, but only out of combat.
//  3. DEAD DEAD: the whole squad is dead. Everyone comes back at the last camp - a bonfire you made camp at (E at the fire), or
//     Bonfire Village by default - each with their armor one step more worn, half the pack gone, and the reputation penalty.
// Solo play wipes the moment you die and wakes at the camp too (Yan, 2026-11-08); since 2026-11-16 as a RESCUE (Death.Rescue: a note, a medkit, a bandage, some consumables gone, gear a condition lower, no pack dropped); only the Testing Ground keeps the death screen (TestingGround.Session). Yan: deaths cost rank XP
// (Player.LoseXp: never a rank, never below 0) - no reputation; what leaves your pack lies where you fell (DropPack).
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Death
    {
        public static bool Coop => Player.All.Count > 1;
        public const int DeadXp = 50, WipeXp = 100;                                  // knobs: rank XP lost (toward the next rank)
        public const float ReviveHp = 0.25f;                                         // a dead friend comes back on a quarter of their HP

        /// <summary>Every frame: a player who just died (co-op, friends still up) takes the dead penalty once.</summary>
        public static void Tick()
        {
            if (!Coop) return;
            foreach (var p in Player.All)
            {
                var s = Rt.Of(p);
                if (p.IsAlive()) { s.Dead = false; continue; }
                if (s.Dead) continue;
                s.Dead = true;
                GameLog.Event("A squadmate is dead. Get them back on their feet once the fighting's over (hold E over them).");
                p.LoseXp(DeadXp);
                if (Net.Guest(p)) Net.GuestWear(p); else WearOne(p);
            }
        }

        /// <summary>Out of combat, a friend holding E brings a dead player back (Rt.PlayerTick).</summary>
        public static void Revive(Player p)
        {
            Body.Forget(p);
            p.StatusEffects.Bleeding = false;
            p.HealPermanent(Mathf.Max(1, Mathf.RoundToInt(p.MaxHp * ReviveHp)));
            Rt.Of(p).Dead = false;
            GameLog.Event("Your squadmate gasps back to life.");
        }

        /// <summary>The whole squad is dead: everyone back at the last camp, with the wipe penalties.</summary>
        public static void Wipe()
        {
            var m = MacroState.Current;
            string zone = m.CampZone ?? "bonfire_village";
            GameLog.Event("[SQUAD WIPED] The Zone takes its toll. You come to by the camp fire.");
            bool solo = Player.All.Count == 1;
            if (solo) GameLog.Event("[YOU WERE SAVED] Someone found you and dragged you back to the camp fire.");
            foreach (var p in Player.All)
            {
                if (solo) Rescue(p);                                                       // Yan (2026-11-16): someone "saved" you - a note, a medkit and a bandage, but you pay for it
                else if (Net.Guest(p)) Net.GuestWipe(p);                                   // the same rule, run on their own machine
                else
                {
                    if (p.EquippedArmor != null && !ItemCondition.IsBroken(p.EquippedArmorCondition)) p.EquippedArmorCondition = ItemCondition.Worse(p.EquippedArmorCondition);
                    var pack = p.Inventory.Items.ToList();
                    DropPack(p, pack.OrderBy(_ => Random.value).Take(pack.Count / 2).ToList());   // half the pack, where you fell
                }
                p.LoseXp(WipeXp);
                Body.Forget(p); p.StatusEffects.Bleeding = false; p.HealPermanent(p.MaxHp * 2);
                var s = Rt.Of(p); s.Dead = false; s.DiveUntil = s.ProneUntil = s.VaultFrom = -1f; s.UsingId = null;
                p.ApplyCarryEffects();
            }
            Rt.SetSlow(false);
            EncounterState.InCombat = false; EncounterState.ResetFight();
            if (!MacroMapDatabase.SameMap(zone, TerrainMap.ZoneId)) ZoneTravel.EnterZone(zone);
            foreach (var e in EncounterState.Enemies) e.IsAggroed = false;
            var (cx, cy) = m.CampX >= 0 ? (m.CampX, m.CampY) : TerrainMap.ArrivalAnchor(zone) ?? (Player.Current.X, Player.Current.Y);
            int i = 0;
            foreach (var p in Player.All)                                            // round the fire
            {
                var spot = TerrainMap.FindNearestEnterable(cx + (i % 3) - 1, cy + 1 + i / 3); i++;
                p.X = spot.x; p.Y = spot.y; Rt.SetOffset(p, 0f, 0f);
            }
            GameState.Current.CurrentTurn = Turn.Player;
        }

        static readonly string[] RescueNotes =
        {
            "Found you face down on the road. Stitched what I could, took a few things for the trouble. Medkit's on me. Don't die where I can see.",
            "You were still breathing, so I dragged you. Your pockets are lighter - I have a family. There's a bandage and a medkit. Be quicker next time.",
            "Not my business, but someone had to. Cleaned you up and left you by the fire. Some of your supplies went on the stitching. Good luck out there.",
            "Heard the shooting, found you after. Your gear took a beating and so did you. Left what medicine I could spare. Ask nobody who I am.",
            "I don't know who you are. You owe me a couple of tins and a favour. The medkit's yours.",
        };
        /// <summary>Yan, 2026-11-16: solo death uses the camp respawn and "someone saved you": they leave a note, a basic medkit and one bandage, but some of your consumables are gone and your weapons and armor can be one condition lower.</summary>
        public static void Rescue(Player p)
        {
            int lost = 0;
            foreach (var it in p.Inventory.Items.Where(i => i.Type == "consumable").ToList())                // some consumables are gone: each stack loses a random third to two thirds of its count (a single one goes half the time)
            {
                int take = it.Qty <= 1 ? (Random.value < 0.5f ? 1 : 0) : Mathf.Clamp(Mathf.RoundToInt(it.Qty * Random.Range(0.33f, 0.67f)), 1, it.Qty);
                if (take <= 0) continue;
                lost += take; it.Qty -= take; if (it.Qty <= 0) p.Inventory.Items.Remove(it);
            }
            int worn = 0;                                                                                     // weapons and armor "can be" a condition lower: each a coin flip
            void Wear(ref string cond, bool present) { if (present && !ItemCondition.IsBroken(cond) && Random.value < 0.5f) { cond = ItemCondition.Worse(cond); worn++; } }
            if (p.EquippedWeapon != null) { var c = p.EquippedWeapon.Condition; Wear(ref c, true); p.EquippedWeapon.Condition = c; }
            if (p.SecondaryWeapon != null) { var c = p.SecondaryWeapon.Condition; Wear(ref c, true); p.SecondaryWeapon.Condition = c; }
            if (p.EquippedArmor != null) { var c = p.EquippedArmorCondition; Wear(ref c, true); p.EquippedArmorCondition = c; }
            foreach (var it in p.Inventory.Items.Where(i => (i.Type == "weapon" || i.Type == "armor"))) { var c = it.Condition; Wear(ref c, true); it.Condition = c; }
            foreach (var id in new[] { "basicMedkit", "bandage" })
            {
                var d = ShopDatabase.Find(id);
                if (d != null) p.AddItem(new InventoryItem { Id = d.Id, Name = d.Name, WeightKg = d.WeightKg, Qty = 1, Type = d.Type, Price = d.Price });
            }
            GameLog.Event($"There is a note pinned to your jacket: \"{RescueNotes[Random.Range(0, RescueNotes.Length)]}\"");
            GameLog.Event($"You find a medkit and a bandage beside you. {(lost > 0 ? $"{lost} of your supplies are missing. " : "")}{(worn > 0 ? "Your gear looks more worn than you remember." : "")}".TrimEnd());
        }

        /// <summary>E at a bonfire: the squad comes back here if it wipes. True if there was a fire to camp at.</summary>
        public static bool AtFire(Player p) => TerrainMap.GetTile(p.X, p.Y).Look == "campfire"
                || TerrainMap.GetAdjacentCoords(p.X, p.Y).Any(a => TerrainMap.GetTile(a.x, a.y).Look == "campfire");

        public static bool TryCamp(Player p)
        {
            if (!AtFire(p)) return false;
            var m = MacroState.Current;
            m.CampZone = m.CurrentZoneId; m.CampX = p.X; m.CampY = p.Y;
            GameLog.Event("You make camp by the fire. If the whole squad falls, this is where you'll wake.");
            return true;
        }

        // ---- what you drop on a wipe lies where you fell; people passing by help themselves ----
        public class Pack { public int X, Y; public string Zone; public System.Collections.Generic.List<GroundItem> Items = new System.Collections.Generic.List<GroundItem>(); }
        public static readonly System.Collections.Generic.List<Pack> Packs = new System.Collections.Generic.List<Pack>();
        public const int LootSight = 10;                                             // tiles: a passer-by notices a dropped pack

        static void DropPack(Player p, System.Collections.Generic.List<InventoryItem> items)
        {
            foreach (var it in items) p.Inventory.Items.Remove(it);
            DropPackAt(p.X, p.Y, TerrainMap.ZoneId, items);
        }

        /// <summary>A dropped pack on the ground of `zone`, which by now may not be the loaded map.</summary>
        public static void DropPackAt(int x, int y, string zone, System.Collections.Generic.List<InventoryItem> items)
        {
            if (items.Count == 0 || zone == null) return;
            var ground = TerrainMap.GroundItems;
            if (zone != TerrainMap.ZoneId && !MacroState.Current.PersistedZoneGroundItems.TryGetValue(zone, out ground))
                MacroState.Current.PersistedZoneGroundItems[zone] = ground = new System.Collections.Generic.List<GroundItem>();
            var pack = new Pack { X = x, Y = y, Zone = zone };
            foreach (var it in items)
            {
                var g = new GroundItem { X = x, Y = y, Item = it };
                ground.Add(g); pack.Items.Add(g);
            }
            Packs.Add(pack);
            GameLog.Event($"Some of your gear is left lying where you fell ({items.Count} item{(items.Count == 1 ? "" : "s")}).");
        }

        /// <summary>Yan: "if enemies are nearby they can loot it, so the player needs to kill them to get them back". Each minute
        /// (TurnLoop.TickAwareness): the nearest hostile person within 10 tiles who isn't fighting walks to a dropped pack and,
        /// on reaching it, takes what's still there into his own inventory - kill him and it's on his body. Mutants don't loot.</summary>
        public static void TickPacks()
        {
            foreach (var pack in Packs.ToList())
            {
                pack.Items.RemoveAll(g => !TerrainMap.GroundItems.Contains(g));      // picked up already (by you or a friend)
                if (pack.Items.Count == 0 || pack.Zone != TerrainMap.ZoneId) { if (pack.Items.Count == 0) Packs.Remove(pack); continue; }
                var taker = EncounterState.Enemies.OfType<HumanEnemy>()
                    .Where(h => h.IsAlive() && !h.IsAggroed && !Companion.Is(h) && !EnemyAI.FriendlyToPlayer(h) && !TestingGround.IsDummy(h)
                        && System.Math.Max(System.Math.Abs(h.X - pack.X), System.Math.Abs(h.Y - pack.Y)) <= LootSight)
                    .OrderBy(h => System.Math.Max(System.Math.Abs(h.X - pack.X), System.Math.Abs(h.Y - pack.Y))).FirstOrDefault();
                if (taker == null) continue;
                if (System.Math.Max(System.Math.Abs(taker.X - pack.X), System.Math.Abs(taker.Y - pack.Y)) > 1) { taker.PatrolTarget = (pack.X, pack.Y); continue; }
                foreach (var g in pack.Items) { TerrainMap.GroundItems.Remove(g); taker.Inventory.Items.Add(g.Item); }
                GameLog.Event($"{taker.Name} goes through the gear you left behind and pockets it.");
                Packs.Remove(pack);
            }
        }

        public static void WearOne(Player p)
        {
            var picks = new System.Collections.Generic.List<System.Action>();
            if (p.EquippedWeapon != null && !ItemCondition.IsBroken(p.EquippedWeapon.Condition)) picks.Add(() => p.EquippedWeapon.Condition = ItemCondition.Worse(p.EquippedWeapon.Condition));
            if (p.SecondaryWeapon != null && !ItemCondition.IsBroken(p.SecondaryWeapon.Condition)) picks.Add(() => p.SecondaryWeapon.Condition = ItemCondition.Worse(p.SecondaryWeapon.Condition));
            if (p.EquippedArmor != null && !ItemCondition.IsBroken(p.EquippedArmorCondition)) picks.Add(() => p.EquippedArmorCondition = ItemCondition.Worse(p.EquippedArmorCondition));
            if (picks.Count > 0) picks[Random.Range(0, picks.Count)]();
        }
    }
}
