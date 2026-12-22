// Ported from script.js: chooseRandomAnomalyDefinition, spawnRandomAnomalies, getAnomalyAt,
// revealAnomaly, throwPlayerAway, performAnomalyCheck, processTurnStart, and
// triggerAnomalyIfPresent (wired here as the concrete IAnomalyTrigger from the grid step).
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    /// <summary>
    /// Assign `GameServices.AnomalyTrigger = new AnomalyTriggerService();` (alongside Grid/Combat)
    /// to make TacticalGridSystem.AttemptMove actually trigger anomaly checks on step-in, exactly
    /// like the original triggerAnomalyIfPresent(unit) hook.
    /// </summary>
    public class AnomalyTriggerService : IAnomalyTrigger
    {
        public void TriggerAnomalyIfPresent(ICombatant unit) => AnomalyEngine.TriggerAnomalyIfPresent(unit);
    }

    public static class AnomalyEngine
    {
        /// <summary>2026-11-23 (Yan: "remove invisible anomalies that spawn when you get close, we'll leave the anomalies for later"): the hidden anomaly fields are off: none are seeded, none trigger, none are loaded from a save. Set true to bring them back.</summary>
        public static bool Enabled = false;
        /// <summary>Ported from chooseRandomAnomalyDefinition().</summary>
        public static AnomalyDef ChooseRandomAnomalyDefinition()
        {
            var keys = AnomalyDatabase.All.Keys.ToList();
            if (keys.Count == 0) return null;
            return AnomalyDatabase.All[keys[Random.Range(0, keys.Count)]];
        }

        /// <summary>Ported from spawnRandomAnomalies(count = 6).</summary>
        public const float ClotSeconds = 30f, ToxicSeconds = 45f;
        public static void SpawnRandomAnomalies(int count = 6)
        {
            EncounterState.Anomalies.Clear(); if (!Enabled) return;
            int attempts = 0;
            var player = Player.Current;

            while (EncounterState.Anomalies.Count < count && attempts < 200)
            {
                int x = Random.Range(0, TerrainMap.Width);
                int y = Random.Range(0, TerrainMap.Height);
                bool onPlayer = player != null && x == player.X && y == player.Y;
                if (onPlayer || EncounterState.Anomalies.Any(an => an.X == x && an.Y == y))
                {
                    attempts++;
                    continue;
                }
                var db = ChooseRandomAnomalyDefinition();
                var anomaly = Anomaly.FromDb(db, x, y);
                if (anomaly != null) EncounterState.Anomalies.Add(anomaly);
            }

            GameLog.Write($"Generated {EncounterState.Anomalies.Count} hidden anomalies on the grid.");
        }

        /// <summary>Ported from getAnomalyAt(x, y).</summary>
        public static Anomaly GetAnomalyAt(int x, int y) =>
            EncounterState.Anomalies.FirstOrDefault(a => a.X == x && a.Y == y);

        /// <summary>Ported from revealAnomaly(anomaly).</summary>
        public static void RevealAnomaly(Anomaly anomaly)
        {
            if (anomaly == null || anomaly.Revealed) return;
            anomaly.Revealed = true;
            GameLog.Write($"{anomaly.DisplayName} anomaly has been revealed.");
        }

        /// <summary>Ported from throwPlayerAway(unit, anomaly).</summary>
        public static void ThrowPlayerAway(ICombatant unit, Anomaly anomaly)
        {
            int dx = System.Math.Sign(unit.X - anomaly.X);
            if (dx == 0) dx = 1;
            int dy = System.Math.Sign(unit.Y - anomaly.Y);
            if (dy == 0) dy = 1;

            unit.X = System.Math.Min(System.Math.Max(0, unit.X + dx * 2), TerrainMap.Width - 1);
            unit.Y = System.Math.Min(System.Math.Max(0, unit.Y + dy * 2), TerrainMap.Height - 1);

            bool isPlayer = unit is Player;
            GameLog.Write($"{(isPlayer ? "Player" : unit.Name)} is thrown to ({unit.X}, {unit.Y}).");
        }

        // ------------------------------------------------------------------ Batch 49: anomalies are spatial, not dice
        // No dodge roll: walking into an anomaly hurts. What protects you is seeing it first - your detector reveals
        // fields within its range as you walk (Clicker 3 tiles, Sniffer 6, Dowser 9, Seer 15; bare senses 1, i.e. the
        // tile next to you), a revealed field stops a click-walk and is routed around. Fields hold real artifacts:
        // a detector tells you which ones; searching (F, 2 AP, next to a revealed field) takes it - no roll.

        public const float ArtifactChance = 0.35f;

        /// <summary>Puts an artifact in the field with this chance (plus 10% per point of the zone's search bonus).</summary>
        public static void SeedArtifact(Anomaly a, int tier, string zoneId, float chance = ArtifactChance)
        {
            if (a == null || a.Artifact != null) return;
            if (Random.value >= chance + 0.1f * WorldEvents.ArtifactSearchBonus(zoneId)) return;
            a.Artifact = Economy.RollArtifact(tier)?.ToItem();
        }

        public static int DetectRange(ICombatant u)
        {
            int r = (u?.ActiveDetector as DetectorDef)?.RangeCm ?? 1;
            r += CombatantUtil.HasPerk(u, "AnomalyWhisperer") ? 2 : 0;
            r += (int)(u?.ArtifactAvoidanceBonus ?? 0);
            return System.Math.Max(1, r);
        }

        /// <summary>Ported from performAnomalyCheck(unit, anomaly). Batch 49: no avoidance roll - you're in it.</summary>
        public static void PerformAnomalyCheck(ICombatant unit, Anomaly anomaly)
        {
            bool isPlayer = unit is Player;
            string label = isPlayer ? "Player" : unit.Name;

            if (anomaly.Dc.HasValue && unit.ArtifactAutoPassAnomalies)
            {
                GameLog.Write($"{label}'s artifact automatically dodges the anomaly hazard.");
                return;
            }
            RevealAnomaly(anomaly);
            float anomDR = unit.AnomDR;
            int effectiveDamage = CombatRules.AnomalousDamage(anomaly.Damage, anomDR);   // same 75% cap as everything else

            if (anomaly.AnomalyType == "Radiation")
            {
                if (isPlayer && PlayerGearUtil.HasArmorMod("ClosedBreathing"))
                {
                    GameLog.Write("Closed-Breathing protects against the radiation pocket. No damage taken.");
                    return;
                }
                unit.Hp = System.Math.Max(0, unit.Hp - effectiveDamage);
                GameLog.Write($"{label} takes {effectiveDamage} radiation damage from the pocket.");
                if (isPlayer) unit.StatusEffects.Irradiated = true;
                return;
            }

            unit.Hp = System.Math.Max(0, unit.Hp - effectiveDamage);
            GameLog.Write($"{label} takes {effectiveDamage} anomaly damage.");

            if (anomaly.AnomalyType == "Pyre" && Random.value < 0.05f)   // ponytail: the old "natural 1" burn, kept as a 5% chance
            {
                PlayerGearUtil.RemoveRandomMedicalConsumable();
            }

            if (anomaly.AnomalyType == "Livewire")
            {
                GameLog.Write($"{label} is shocked by a Livewire failure.");
                CombatFx.Push("zap", unit, unit).Now = true;                                  // RT fx 3: the discharge (pixelfx zap)
            }

            if (anomaly.AnomalyType == "Acid Bloom")
            {
                unit.StatusEffects.ToxicBleed = true;
                CombatFx.PxAt("acid_splash", unit.X, unit.Y);                                  // RT fx 4: the bloom splashes
                GameLog.Write("Toxic Bleed has been inflicted and will deal 50 HP every 6 seconds until treated.");
            }

            if (anomaly.AnomalyType == "Spindle")
            {
                unit.StatusEffects.Prone = true;
                ThrowPlayerAway(unit, anomaly);
                GameLog.Write($"{label} is now prone and is knocked down.");
            }

        }

        /// <summary>The nearest revealed, unsearched anomaly on or next to the player.</summary>
        public static Anomaly SearchableNear(Player p) =>
            EncounterState.Anomalies.FirstOrDefault(a => a.Revealed && !a.Searched
                && System.Math.Max(System.Math.Abs(a.X - p.X), System.Math.Abs(a.Y - p.Y)) <= 1);

        /// <summary>Searches a revealed anomaly (file 03): 1 action (2 AP). Batch 49: no roll - if an artifact is lying in
        /// the field you take it. Fields refill after a Surge or an anomaly shift.</summary>
        public static bool TrySearchAnomaly(Player p)
        {
            var a = SearchableNear(p);
            if (a == null) return false;
            if (GameState.Current.CurrentTurn != Turn.Player) return true;
            a.Searched = true;
            GameLog.Write($"You comb the {a.DisplayName} field.");
            if (a.Artifact == null) { GameLog.Write("Nothing in this one. Fields fill up again after a Surge."); return true; }
            var art = a.Artifact; a.Artifact = null;
            p.AddItem(art);
            GameLog.Write($"[ARTIFACT] You pull a {art.Name} out of the anomaly! (worth ~{art.Price} RU)");
            p.ApplyCarryEffects();
            return true;
        }

        /// <summary>Batch 49: every step, anomalies within your detection range are revealed (any detector, not only the
        /// Seer). With a detector you also learn whether the field holds an artifact. Returns how many were found.</summary>
        public static int DetectorSweep(Player p)
        {
            int range = DetectRange(p), found = 0;
            bool detector = p.ActiveDetector is DetectorDef;
            foreach (var a in EncounterState.Anomalies)
                if (!a.Revealed && System.Math.Max(System.Math.Abs(a.X - p.X), System.Math.Abs(a.Y - p.Y)) <= range)
                {
                    RevealAnomaly(a);
                    found++;
                    if (!detector) GameLog.Write("  The air ahead shimmers wrong. You stop.");
                    else if (a.Artifact != null) GameLog.Write("  The detector chirps - there's something worth searching in there.");
                }
            return found;
        }

        /// <summary>Ported from triggerAnomalyIfPresent(unit).</summary>
        public static void TriggerAnomalyIfPresent(ICombatant unit)
        {
            if (!Enabled) return;
            var anomaly = GetAnomalyAt(unit.X, unit.Y);
            if (anomaly == null) return;
            if (!(unit is Player)) return;   // Batch 49: the Zone's own know where the fields are (the old dodge roll was their only protection)

            bool isPlayer = unit is Player;
            GameLog.Write($"{(isPlayer ? "Player" : unit.Name)} steps onto a hidden anomaly.");
            PerformAnomalyCheck(unit, anomaly);
        }

        /// <summary>Ported from processTurnStart(unit).</summary>
        public static void ProcessTurnStart(ICombatant unit)
        {
            bool isPlayer = unit is Player;
            string label = isPlayer ? "Player" : unit.Name;


            // New: NPCs and mutants bleed too (wounds, serrated blades, Prowler claws) - this
            // used to only ever tick for the player.
            if (!isPlayer && unit.IsAlive() && (unit.StatusEffects.Bleeding || unit.StatusEffects.ToxicBleed))
            {
                int bleed = (unit.StatusEffects.Bleeding ? 50 : 0) + (unit.StatusEffects.ToxicBleed ? 50 : 0);
                unit.Hp = System.Math.Max(0, unit.Hp - bleed);
                GameLog.Write($"{label} bleeds for {bleed} HP.");
                if (!unit.IsAlive()) Weapon.OnTargetKilled(null, unit);   // 2026-12-10 (review A4): a bleed-out is nobody's kill (it paid the host rep/XP/quest for any NPC that bled to death)
            }

            if (isPlayer)
            {
                var player = (Player)unit;
                DetectorSweep(player);

                if (player.StatusEffects.Bleeding && player.BleedImmune) { player.StatusEffects.Bleeding = false; GameLog.Write("The bleeding stops on its own."); }
                {   // 2026-11-23 (Yan: "bleeding and toxic never stop by themselves"): a light bleed clots after ClotSeconds (a Torso wound stays until it is bandaged), a toxic bleed wears off after ToxicSeconds; a perfect parry pauses both (SecondWind)
                    var rs = Rt.Of(player); var se = player.StatusEffects; float tnow = Time.time;
                    if (se.Bleeding) { if (rs.BleedSince < 0f) rs.BleedSince = tnow; else if (se.Wound != "Torso" && tnow - rs.BleedSince >= ClotSeconds) { se.Bleeding = false; rs.BleedSince = -1f; GameLog.Write("The bleeding clots."); } } else rs.BleedSince = -1f;
                    if (se.ToxicBleed) { if (rs.ToxicSince < 0f) rs.ToxicSince = tnow; else if (tnow - rs.ToxicSince >= ToxicSeconds) { se.ToxicBleed = false; rs.ToxicSince = -1f; GameLog.Write("The toxin runs its course."); } } else rs.ToxicSince = -1f;
                    if (tnow < rs.SecondWindUntil && (se.Bleeding || se.ToxicBleed)) GameLog.Write("Second wind: the bleeding holds off.");
                }   // Batch 90: Rosary / Heart of the Wound
                bool secondWind = Time.time < Rt.Of(player).SecondWindUntil || Body.Down(player);   // 2026-12-10 (Yan): a downed player is at ~1 HP; bleed/toxic ticks used to finish them - only the bleed-out timer may
                if (player.StatusEffects.Bleeding && !secondWind)
                {
                    player.TakeDamage(System.Math.Max(1, (int)(50 * player.ArtifactBleedMult)));
                    GameLog.Write($"Bleeding deals {System.Math.Max(1, (int)(50 * player.ArtifactBleedMult))} HP damage.");
                }
                if (player.StatusEffects.ToxicBleed && !secondWind)
                {
                    player.TakeDamage(System.Math.Max(1, (int)(50 * player.ArtifactBleedMult)));
                    GameLog.Write("Toxic Bleed deals 50 HP damage.");
                }
                if (player.TempHPDuration > 0)
                {
                    player.TempHPDuration -= 1;
                    if (player.TempHPDuration <= 0)
                    {
                        player.TempHPDuration = 0;
                        player.TempHP = 0;
                        GameLog.Write("Temporary HP has expired.");
                    }
                }

                if (player.ArtifactRegen > 0)
                {
                    player.HealPermanent((int)player.ArtifactRegen);
                    GameLog.Write($"Artifact passive regenerates {player.ArtifactRegen} HP.");
                }

                if (player.IsDepleted())
                {
                    var depletedStats = new List<string>();
                    if (player.Hunger <= 0) depletedStats.Add("hunger");
                    if (player.Thirst <= 0) depletedStats.Add("thirst");
                    if (player.Tiredness <= 0) depletedStats.Add("tiredness");
                    GameLog.Write($"[SURVIVAL WARNING] You are critically low on {string.Join(" and ", depletedStats)}! It costs you HP every round until you eat, drink or rest.");

                    // New: depletion had no cost - a player could sit at 0 hunger/thirst/tiredness indefinitely with nothing
                    // actually punishing it. 1 HP per depleted stat per turn is a mild, escalating
                    // tax (worse the more stats are empty at once) rather than a death sentence -
                    // ponytail: flat rate, not scaled by how deep into the negative a stat is
                    // (they're clamped at 0 anyway, see Player.Move/TravelToSector).
                    player.TakeDamage(depletedStats.Count * 10);
                    GameLog.Write($"Survival depletion deals {depletedStats.Count * 10} HP damage.");   // (the log said the old-scale number)
                }
            }
        }
    }
}
