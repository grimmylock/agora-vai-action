// New (file 00 §13): rank-up milestones and perk picks. The player ranks up the moment every
// milestone for the next rank is met; Professional, Expert and Legend each grant a perk
// (picked in CharacterUI). Master and Legend need the Main Story (file 09), which isn't in the
// game yet, so those two can't be reached for now.
using System.Collections.Generic;
using System.Linq;
using GameData;

namespace GameCore
{
    public partial class Player
    {
        public int MaxTierReached = 1;
        public int QuestsCompleted;
        public int MaxMutantTierKilled;
        public int MaxNpcRankKilled = -1;      // CombatRules.RankIndex of the toughest human you killed
        public bool HiddenNodeCleared;
        public int ArcsFinished;
        public bool MainStoryAct3Done, MainStoryFinaleDone;   // set by the story once file 09 is in
        public int PendingPerkPicks;
        public int BonusMaxHp;   // permanent (the "Take it" ending)
        public List<string> DungeonsCleared = new List<string>();   // dungeons emptied of hostiles (Master/Legend milestones)
        public int NamedKilled;                                     // Named mutants and bosses killed

        // per-turn / per-fight perk trackers
        public bool MovedThisTurn, AdrenalineUsed;

        private static readonly string[] PerkRanks = { "Professional", "Expert", "Legend" };

        /// <summary>The milestones for `rank` (the one after the current), each with met/not met.</summary>
        public List<(string text, bool met)> MilestonesFor(string rank)
        {
            int prof = CombatRules.RankIndex("Professional"), legend = CombatRules.RankIndex("Legend");
            switch (rank)
            {
                case "Experienced": return new List<(string, bool)> { ("Reach a Tier 2 zone", MaxTierReached >= 2), ("Complete 1 quest", QuestsCompleted >= 1) };
                case "Professional": return new List<(string, bool)> { ("Complete 3 quests", QuestsCompleted >= 3), ("Kill a Tier 2 mutant or a Professional+ NPC", MaxMutantTierKilled >= 2 || MaxNpcRankKilled >= prof) };
                case "Veteran": return new List<(string, bool)> { ("Reach a Tier 3 zone", MaxTierReached >= 3), ("Clear a hidden sub-zone or finish an NPC storyline", HiddenNodeCleared || ArcsFinished >= 1) };
                case "Expert": return new List<(string, bool)> { ("Reach a Tier 4 zone", MaxTierReached >= 4), ("Kill a Tier 4 mutant", MaxMutantTierKilled >= 4), ("Finish an NPC storyline", ArcsFinished >= 1) };
                // Yan: "master and legend should not required the main story but they should be pretty hard to achieve, i'd like the
                // game to have a lot of playtime available": long goals across the big maps and their dungeons
                case "Master": return new List<(string, bool)> { ("Reach a Tier 5 zone", MaxTierReached >= 5), ("Kill a Tier 5 mutant or a Legend NPC", MaxMutantTierKilled >= 5 || MaxNpcRankKilled >= legend),
                    ($"Clear 6 dungeons ({DungeonsCleared.Count}/6)", DungeonsCleared.Count >= 6), ($"Finish 3 NPC storylines ({ArcsFinished}/3)", ArcsFinished >= 3) };
                case "Legend": return new List<(string, bool)> { ("Reach a Tier 6 zone", MaxTierReached >= 6), ($"Kill 3 Named mutants or bosses ({NamedKilled}/3)", NamedKilled >= 3),
                    ($"Clear 12 dungeons ({DungeonsCleared.Count}/12)", DungeonsCleared.Count >= 12), ($"Finish 6 NPC storylines ({ArcsFinished}/6)", ArcsFinished >= 6),
                    ($"Complete 40 quests ({QuestsCompleted}/40)", QuestsCompleted >= 40) };
                default: return new List<(string, bool)>();
            }
        }

        public string NextRank
        {
            get
            {
                int i = CombatRules.RankIndex(Rank) + 1;
                return i < CombatRules.RankOrder.Length ? CombatRules.RankOrder[i] : null;
            }
        }

        // Rank XP (Yan, 2026-10-20: "build an xp system for the ranks, make it so the milestones award rank xp instead of the rank
        // itself, also dying can't knock you down ranks, just removes XP and it goes down to 0 if it removes more than the player
        // has"). Exp is the progress toward the next rank; it carries over on a rank-up. Every milestone, of any rank, pays its
        // rank's share once (a rank's milestones together fill that rank's bar); quests and kills pay a little more, so XP lost
        // to deaths can be earned back.
        public static int XpToNext(string next) => next switch
        {
            "Experienced" => 200, "Professional" => 300, "Veteran" => 400, "Expert" => 600, "Master" => 2500, "Legend" => 6000, _ => 0,   // the top two: a long way
        };
        public const int QuestXp = 50;
        // co-op (Yan, 2026-12-27: "everyone, but reduce xp a bit"): everyone near the kill gets this share of its XP. Both numbers are ours, tune freely.
        public const float CoopKillShare = 0.8f;
        public const int KillShareRange = 30;   // tiles from the body
        public static int KillXp(ICombatant t) => t is HumanEnemy pb && WeaverBoss.Bodies.Contains(pb) ? 0   // the Weaver's strung-up dead rise again and again: no XP (Yan, 2026-12-10)
            : t is HumanEnemy h ? 5 + 5 * CombatRules.RankIndex(h.Rank) : t is Mutant m && m.Db != null ? 5 * m.Db.Tier : 0;
        public List<string> MilestonesDone = new List<string>();   // "Rank:text", each paid once

        public void GainXp(int xp, string why = null)
        {
            if (xp <= 0) return;
            if (Net.Guest(this)) { Net.GuestXp(this, xp); return; }
            Exp += xp;
            if (why != null) GameLog.Write($"+{xp} XP: {why}.");
            CheckRankUp();
        }

        /// <summary>Death costs XP toward the next rank - never a rank, never below 0.</summary>
        public void LoseXp(int xp)
        {
            if (Net.Guest(this)) { if (xp > 0) Net.GuestXp(this, -xp); return; }
            int lost = System.Math.Min(Exp, System.Math.Max(0, xp));
            Exp -= lost;
            if (lost > 0) GameLog.Write($"-{lost} XP.");
        }

        /// <summary>Pays any milestone newly met, then ranks up as far as the XP goes. Call after anything that can meet one.</summary>
        public void CheckRankUp()
        {
            if (Net.Guest(this)) return;   // a friend ranks up on their own machine
            while (NextRank != null)
            {
                var next = NextRank;
                var ms = MilestonesFor(next);                             // only the next rank's milestones pay (in order, as the sheet shows);
                foreach (var (text, met) in ms)                           // ones met early pay once their rank is next
                    if (met && !MilestonesDone.Contains(next + ":" + text.Split(" (")[0]))   // keyed without the "(3/6)" count
                    {
                        MilestonesDone.Add(next + ":" + text.Split(" (")[0]);
                        int xp = XpToNext(next) / System.Math.Max(1, ms.Count);
                        Exp += xp;
                        GameLog.Write($"[MILESTONE] {text}: +{xp} XP.");
                    }
                if (Exp < XpToNext(next)) return;
                Exp -= XpToNext(next);
                Rank = next;
                GameLog.Write($"[RANK UP] You are now {next}.");
                GameLog.Write($"  Attack/AC modifier {CombatRules.RankMod(Rank):+0;-0;0}.");
                if (PerkRanks.Contains(next))
                {
                    PendingPerkPicks++;
                    GameLog.Write("  You can pick a new perk (P).");
                    CharacterUI.ShowPerkPick();
                }
                ApplyCarryEffects();
            }
        }

        public void NoteZoneTier(int tier)
        {
            if (tier <= MaxTierReached) return;
            MaxTierReached = tier;
            CheckRankUp();
        }

        public void NoteKill(ICombatant target)
        {
            if (Net.Guest(this)) { Net.GuestKill(this, target); ShareKillXp(target); return; }
            if (target is HumanEnemy h) MaxNpcRankKilled = System.Math.Max(MaxNpcRankKilled, CombatRules.RankIndex(h.Rank));
            else if (target is Mutant m && m.Db != null) MaxMutantTierKilled = System.Math.Max(MaxMutantTierKilled, m.Db.Tier);
            var zone = MacroMapDatabase.Find(MacroState.Current.CurrentZoneId);
            if (zone?.AccessCondition != null && !HiddenNodeCleared && !EncounterState.Enemies.Any(e => e.IsAlive()))
            {
                HiddenNodeCleared = true;
                GameLog.Write($"You've cleared {zone.Name}.");
            }
            if (target is Mutant nm && nm.Named) NamedKilled++;
            var map = MacroMapDatabase.Find(TerrainMap.ZoneId);
            if (map != null && map.IsDungeon && !map.Upstairs && !DungeonsCleared.Contains(map.Id)
                && !EncounterState.Enemies.Any(e => e.IsAlive() && !Companion.Is(e) && !EnemyAI.FriendlyToPlayer(e)))
            {
                DungeonsCleared.Add(map.Id);
                GameLog.Write($"[DUNGEON CLEARED] {map.Name} ({DungeonsCleared.Count} so far).");
            }
            ShareKillXp(target);
        }

        void ShareKillXp(ICombatant target)
        {
            int xp = KillXp(target);
            if (Player.All.Count < 2 || xp <= 0) { GainXp(xp); return; }
            int share = System.Math.Max(1, (int)System.Math.Round(xp * CoopKillShare));
            foreach (var p in Player.All) if (p == this || p.IsAlive() && CombatantUtil.Distance(p, target) <= KillShareRange) p.GainXp(share);
        }

        public void NoteQuestDone(QuestDef q)
        {
            if (Net.Guest(this)) { Net.GuestQuest(this, q.Stage > 0 && !QuestDatabase.All.Any(o => o.NpcId == q.NpcId && o.Stage > q.Stage)); return; }
            QuestsCompleted++;
            if (q.Stage > 0 && !QuestDatabase.All.Any(o => o.NpcId == q.NpcId && o.Stage > q.Stage))
            {
                ArcsFinished++;
                GameLog.Write("That was the end of their story.");
            }
            GainXp(QuestXp, "job done");
        }





        // ---- Gunslinger (file 05): a second sidearm in the off hand ----
        public Weapon OffhandWeapon;
        public string OffhandKey;

        public bool Gunslinging => OffhandWeapon != null && (Net.Mode != Net.Role.Off && this != Current || CombatantUtil.HasPerk(this, "Gunslinger"))      // (a friend's copy knows no perks, on either end: it gets the second pistol only when it is drawn)
            && CombatRules.Category(EquippedWeapon?.Db) == "sidearm";

        /// <summary>Puts a sidearm from the pack into the off hand (Gunslinger only); the old
        /// off-hand gun goes back into the pack.</summary>
        public void EquipOffhandFromInventory(string itemId)
        {
            var item = Inventory.Items.FirstOrDefault(i => i.Id == itemId && i.Type == "weapon" && i.Category == "sidearm");
            if (item == null) return;
            if (!CombatantUtil.HasPerk(this, "Gunslinger")) { GameLog.Write("You need the Gunslinger perk to fight two-handed."); return; }
            StowOffhand();
            RemoveItem(itemId, 1);
            OffhandWeapon = MakeWeapon("sidearm", item.Key);
            if (OffhandWeapon == null) return;
            OffhandWeapon.Condition = string.IsNullOrEmpty(item.Condition) ? ItemCondition.Working : item.Condition;
            OffhandWeapon.Upgrades = Upgrades.Parse(item.Upgrades);
            OffhandWeapon.ApplyUpgrades();
            OffhandKey = item.Key;
            GameLog.Write($"Off hand: {OffhandWeapon.Name}. Left mouse fires the right-hand gun, right mouse the left.");
            ApplyCarryEffects();
        }

        public void StowOffhand()
        {
            if (OffhandWeapon == null) return;
            var d = ShopDatabase.Items.FirstOrDefault(i => i.Type == "weapon" && i.Category == "sidearm" && i.Key == OffhandKey);
            if (d != null) AddItem(new InventoryItem { Id = d.Id, Name = d.Name, WeightKg = d.WeightKg, Qty = 1, Type = "weapon", Price = d.Price,
                Category = "sidearm", Key = OffhandKey, Condition = OffhandWeapon.Condition, Upgrades = Upgrades.Join(OffhandWeapon.Upgrades), Optic = OffhandWeapon.Optic, Under = OffhandWeapon.Under });
            OffhandWeapon = null; OffhandKey = null;
            ApplyCarryEffects();
        }

        public Weapon MakeWeapon(string category, string key)
        {
            var db = WeaponDatabase.Get(category, key);
            if (db == null) return null;
            int mag = db.MagCapacity ?? db.CylinderCapacity ?? 1;
            var w = new Weapon(db.Name ?? key, db.BaseDamage > 0 ? db.BaseDamage : 1, mag, "Standard",
                new Dictionary<string, int> { ["Standard"] = 0, ["HollowPoint"] = 0, ["ArmorPiercing"] = 0 });
            w.Owner = this; w.Db = db; w.RangeTiles = RangeUtil.ParseRangeToTiles(db.Range);
            return w;
        }

        public bool TakePerk(string key)
        {
            if (!PerkDatabase.All.ContainsKey(key) || ActivePerks.Contains(key)) return false;
            var req = PerkDatabase.All[key].Requires;
            if (req != null && !ActivePerks.Contains(req)) { GameLog.Write($"{PerkDatabase.All[key].Name} needs {PerkDatabase.All[req].Name} first."); return false; }
            ActivePerks.Add(key);
            GameLog.Write($"Perk gained: {PerkDatabase.All[key].Name} - {PerkDatabase.All[key].Description}");
            ApplyCarryEffects();
            return true;
        }
    }
}
