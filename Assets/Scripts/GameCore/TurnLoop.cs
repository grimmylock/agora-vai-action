// The world round's shared parts: vision/aggro checks with idle wandering (CheckVisionAndWander, also run once per explored tile by
// TickAwareness), the minute clock's awareness tick, morale/flee reactions, calling for backup, and the end of a fight. (The turn-based
// PlayerEndTurn that used to sit here is gone: real time runs these from Rt.WorldTick.)
using System.Linq;
using GameData;

namespace GameCore
{
    public static class TurnLoop
    {
        /// <summary>Resolved once, the instant an NPC's morale actually breaks ("drop-and-run"): a chance they drop their weapon and any loose gear in the panic (their worn armor stays
        /// on their back; they're still alive and running, not a corpse - that's the
        /// includeWornArmor:false HumanLootSystem already exposes for exactly this case).</summary>
        public static void ResolveFleeReactions(HumanEnemy npc, Player player)
        {
            // Batch 48: no d20. They throw down what slows them: a heavy weapon, an empty one, or everything if they're
            // badly hurt. It lands on the ground where they stood (walk over it to pick it up), not in your pack.
            var w = npc.EquippedWeapon;
            bool heavy = CombatRules.Category(w?.Db) == "heavy", empty = w != null && !CombatRules.IsMelee(w) && !w.IsLoaded, hurt = npc.Hp * 4 <= npc.MaxHp;
            if (w != null && (heavy || empty || hurt))
            {
                GameLog.Write($"{npc.Name} throws down their gear to run faster!");
                HumanLootSystem.DropOnGround(npc);
            }
        }

        /// <summary>The distance inside which an enemy may spot you whether or not you can see it (see CheckVisionAndWander).</summary>
        public const int MutualSpotExempt = 3;
        static readonly System.Collections.Generic.HashSet<Mutant> Unaware = new System.Collections.Generic.HashSet<Mutant>();   // squads you've been told about (once each)

        /// <summary>Would this idle unit see that player now: hostile to them, inside its sight, and seen back (or right next to it). The local player's "seen back" is what their screen shows; a friend's is their own reach and a clear line.</summary>
        private static bool CanSee(Mutant e, Player p, IGridService grid)
        {
            if (EnemyAI.FriendlyToPlayer(e, p)) return false;
            int d = CombatantUtil.Distance(e, p);
            if (d > Contact.IdleSight(e, p)) return false;
            bool mutual = d <= MutualSpotExempt || (p == Player.Current ? Vision.Shows(e) : d <= Rt.Of(p).LookReach && Contact.Mutual(e, p));
            return mutual && grid.CheckLineOfSight(e.X, e.Y, p.X, p.Y);
        }

        /// <summary>Co-op: the nearest player this unit can see, so a friend behind its back, or one it has no quarrel with, does not hide one walking in front. Nobody in sight: the nearest.</summary>
        private static Player Watched(Mutant e, Player local, IGridService grid)
        {
            Player best = null; int near = int.MaxValue;
            if (Player.All.Count > 1)
                foreach (var p in Player.All)
                {
                    int d = CombatantUtil.Distance(e, p);
                    if (p.IsAlive() && d < near && CanSee(e, p, grid)) { best = p; near = d; }
                }
            return best ?? Rt.TargetOf(e, local);
        }

        /// <summary>Vision/aggro check + idle wander for one enemy (no combat): run by the world round and once per explored tile.</summary>
        private static void CheckVisionAndWander(Mutant enemy, Player player, IGridService grid)
        {
            if (Shakedown.Approaching(enemy)) return;   // Batch 73: walking over to ask for the toll (Shakedown.Tick moves them)
            if (Tier2Story.Holds(enemy) || Tier3Annex.Holds(enemy) || StoryNpcs.Holds(enemy)) return;        // 2026-11-17: the Garrison squad of "Taken" is run by the story: no spotting you, no shouting, no wandering off
            if (!enemy.IsAggroed)
            {
                int distToPlayer = CombatantUtil.Distance(enemy, player);
                // Batch 74 (Yan: "raiders spotting me from outside of the screen"): seeing is mutual - an enemy only spots
                // you from somewhere you can see it too (in your sight and light), or from right next to you. The camera then
                // eases out to show it (TacticalGridView.FollowCamera). Nobody opens a fight from the dark or off screen.
                if (Vision.Shows(enemy) && enemy is HumanEnemy hh && !EnemyAI.FriendlyToPlayer(enemy, player) && Unaware.Add(enemy))
                {
                    // Batch 127 (Yan: "i have yet to win a player vs human enemies fight"): the surprise round was there but nothing said
                    // it was on offer. One line when you first see a squad that hasn't seen you.
                    foreach (var o in EncounterState.Enemies.OfType<HumanEnemy>()) if (o.FactionName == hh.FactionName && CombatantUtil.Distance(o, enemy) <= 12) Unaware.Add(o);
                    GameLog.Write($"{hh.FactionName} ahead. They haven't seen you - shoot first for a surprise round, or sneak (N) round them.");
                }
                float sight = Contact.IdleSight(enemy, player);
                bool sees = CanSee(enemy, player, grid);
                if (!Contact.Notice(enemy, player, sees, distToPlayer, sight)) return;   // Batch 127c: not yet - it stops and looks your way
                if (sees)
                {
                    if (Shakedown.TryStart(enemy, player)) return;   // Batch 72: a Tier 1 Raider gang wants its toll first
                    enemy.IsAggroed = true;
                    EncounterState.InCombat = true;
                    Contact.Spot(player);
                    GameLog.Write($"[ALERT] {enemy.Name} has spotted the Player!");
                    enemy.SpottedAt = UnityEngine.Time.time;
                    Banter.Spotted(enemy);   // Batch 129: "SOMEONE'S HERE!"
                }
            }
            if (!enemy.IsAggroed && NpcFights.Act(enemy, grid)) return;   // Batch 39: busy fighting another faction
            if (enemy.IsAggroed)
            {
                // aggroed on spawn (Hazard 4+) or still angry from your last visit: that's a fight
                if (EncounterState.IsActive(enemy) && !EncounterState.InCombat) { EncounterState.InCombat = true; Contact.Spot(player); }
                return;
            }

            // Batch 67 (Yan: "Npc's just move erratica around the map and do not seem to have a purpose, also waaaay too fast"):
            // each unit used to pick its own random spot within 5 tiles and walk 2 tiles a minute, twice your pace. Now a squad
            // moves as one: its leader walks to a spot 8-20 tiles off at half your pace, rests there 20-90 minutes, then moves
            // on; the others keep a loose ring around the leader. A squad leaving the zone still walks to its exit.
            var M = MacroState.Current;
            int minute = (int)((M.Day * 24f + M.Hour) * 60f);
            var exitTo = SquadManager.LeavingExit(enemy);        // Batch 37: a squad on its way out walks to its exit
            var squad = M.OfflineSquads.FirstOrDefault(q => q.Members.Contains(enemy));
            var lead = squad?.Members.FirstOrDefault(m => m.IsAlive() && EncounterState.Enemies.Contains(m)) ?? enemy;
            if (enemy.Heard != null && (enemy.PatrolTarget != enemy.Heard || CombatantUtil.Distance(enemy, enemy.Heard.Value.x, enemy.Heard.Value.y) <= 1)) enemy.Heard = null;
            bool follower = lead != enemy && exitTo == null && enemy.Heard == null;   // 2026-12-31: a follower that heard a shot goes to look, it used to be sent straight back to the ring
            if (exitTo != null) enemy.PatrolTarget = exitTo;
            else if (follower)
            {
                int slot = squad.Members.IndexOf(enemy);
                double a = slot * 2.4;                            // spread round the leader
                if (CombatantUtil.Distance(enemy, lead) <= 2) return;   // close enough: stand about
                enemy.PatrolTarget = TerrainMap.FindNearestEnterable(
                    System.Math.Min(System.Math.Max(0, lead.X + (int)System.Math.Round(System.Math.Cos(a) * 2)), TerrainMap.Width - 1),
                    System.Math.Min(System.Math.Max(0, lead.Y + (int)System.Math.Round(System.Math.Sin(a) * 2)), TerrainMap.Height - 1));
            }
            else if (enemy.PatrolTarget == null || CombatantUtil.Distance(enemy, enemy.PatrolTarget.Value.x, enemy.PatrolTarget.Value.y) == 0)
            {
                if (enemy.RestUntil == 0) { enemy.RestUntil = minute + enemy.RestFor; enemy.PatrolTarget = null; }
                if (minute < enemy.RestUntil) return;             // resting where it got to
                enemy.RestUntil = 0;
                // Batch 110: the squad's task picks the next stop (its home post, a patrol loop, a spot to scavenge, a post to take);
                // a map without landmarks keeps the old stroll 8-20 tiles off
                var stop = Posts.NextStop(squad, enemy, minute, out enemy.RestFor);
                int d = UnityEngine.Random.Range(8, 21); double ang = UnityEngine.Random.value * 6.283;
                int tx = stop?.x ?? enemy.X + (int)(System.Math.Cos(ang) * d), ty = stop?.y ?? enemy.Y + (int)(System.Math.Sin(ang) * d);
                // a walkable tile - a target inside a wall was never reached, so never replaced
                enemy.PatrolTarget = TerrainMap.FindNearestEnterable(
                    System.Math.Min(System.Math.Max(0, tx), TerrainMap.Width - 1), System.Math.Min(System.Math.Max(0, ty), TerrainMap.Height - 1));
                // the map overhaul: nobody wanders into a Safe Zone that isn't theirs (Bonfire Village has Wanderers only)
                var pt = enemy.PatrolTarget.Value;
                if (!SquadManager.MayWalkInto(squad?.Faction, pt.x, pt.y)) { enemy.PatrolTarget = null; enemy.RestUntil = minute + 30; return; }
            }
            // the leader walks at half your pace; real time: the followers too - the clock ticks 4.2 times a second there, so a tile
            // every tick was 4.2 tiles/s, faster than you walk (2.6) and twice their leader (Yan: "running REEEEALLY fast")
            if ((!follower || Rt.On) && exitTo == null && (minute + CombatantUtil.StableId(enemy)) % LiveMutants.CalmTicks(enemy) != 0) return;

            // Ambient wander gets its own small top-up rather than relying on the combat Mp pool,
            // which only ever gets refreshed for enemies that reach the aggroed combat branch.
            if (enemy.PatrolTarget != null && CombatantUtil.Distance(enemy, enemy.PatrolTarget.Value.x, enemy.PatrolTarget.Value.y) > 0
                && !enemy.WanderToward(enemy.PatrolTarget.Value.x, enemy.PatrolTarget.Value.y) && !(enemy.Heard != null && minute < enemy.HeardUntil)) enemy.PatrolTarget = null;   // one tile a minute at most
            if (exitTo != null && CombatantUtil.Distance(enemy, exitTo.Value.x, exitTo.Value.y) <= 1) SquadManager.StepOut(enemy);
        }

        /// <summary>New: lighter-weight than a full PlayerEndTurn - just the vision/aggro + idle-
        /// wander pass for every enemy in the zone, no AP/MP refresh and no combat resolution.
        /// Called once per tile the player walks during free exploration (see
        /// PlayerController.WalkToward) so enemies can notice you - or wander past you - in near
        /// real time instead of only reacting in a batch whenever your MP happens to run out.
        /// Getting spotted here doesn't hand the enemy a free attack; it still needs an actual
        /// PlayerEndTurn() (Space, or running out of MP) to act on it.</summary>
        public static void TickAwareness()
        {
            if (GameState.Current.CurrentTurn != Turn.Player) return;
            var player = Player.Current;
            var grid = GameServices.Grid;
            if (player == null || grid == null) return;
            Mutant.SearchesLeft = 1; Pathfinding.NewFrame();   // route searches the wanderers may start this tick
            Stashes.Tick();   // Batch 126
            Tier1Story.Tick(); Tier2Jobs.Tick(); Tier3Story.Tick(); Tier4Story.Tick(); Tier5Story.Tick(); Tier6Story.Tick(); Tier7Story.Tick(); StoryNpcs.Tick();   // Story 4: jobs that finish on their own, the distress loop
            Banter.Tick(player);   // Batch 129: squads you can see talk, friends say hi: stashes move every 7 days; a locked chest's key finds a carrier

            foreach (var enemy in EncounterState.Enemies.ToList())
            {
                if (Hound.Is(enemy)) continue;                                          // 2026-12-18: Hound.Tick moves it (real time)
                if (Companion.Is(enemy)) Companion.Act(player, grid, false);   // Batch 69: follows you, holds fire while you sneak
                else if (enemy.IsAlive() && !TestingGround.IsDummy(enemy)) CheckVisionAndWander(enemy, Watched(enemy, player, grid), grid);   // co-op: the nearest player it could see
            }

            Shakedown.Tick(player);                         // Batch 73
            DepthsDressing.Tick();                          // 2026-11-30: the Depths' husks (only where the plan has Husk Posts)
            Death.TickPacks();                              // co-op: passers-by loot a dropped pack
            AnomalyEngine.DetectorSweep(player);
            ZoneTravel.SenseHiddenWays();                   // Batch 50
            QuestSystem.SenseClues();                       // Batch 50
            Atmosphere.Advance(Atmosphere.MinutesPerStep * (player.Sneaking && EncounterState.InCombat ? 2 : 1));   // Batch 31: a step is a minute (Batch 66: two sneaking; Batch 67: exploring, this is the clock's minute and sneaking costs time by walking slower)
            // Out of combat there are no turns (Batch 59) - a full move's worth of tiles counts as a round for the
            // Surge and for your own upkeep (bleeding, healing over time, smoke); enemies already react tile by tile above.
            if (!EncounterState.InCombat && ++_exploreTiles >= ExploreRoundTiles)
            {
                _exploreTiles = 0;
                if (MacroState.Current.SurgeRounds > 0) WorldEvents.TickSurge();
                player.Upkeep();
                AnomalyEngine.ProcessTurnStart(player);
                if (!player.IsAlive()) CheckCombatEnd();
            }
        }

        private static int _exploreTiles;
        public static void ResetSession() { _exploreTiles = 0; Unaware.Clear(); }   // 2026-11-24: a new game does not inherit the old one's exploration count or the squads it was told about
        /// <summary>Exploring has no turns: this many tiles count as one round for upkeep (bleeding, healing over time, smoke) and the Surge.</summary>
        public const int ExploreRoundTiles = 25;   // 2026-11-19 (Yan: the 6-second effects "only in combat"): in real time a "tile" here is a game minute (1/4.2 s), so 4 made an exploring round ~0.95 s - bleeding, regeneration artifacts and the hunger tax ticked six times faster out of a fight than in one. 25 minutes = 6 s, the same round as Rt.RoundSeconds

        /// <summary>Batch 59: a fight that drags on gets the enemy on the radio. After 3 rounds per enemy it started
        /// with, the leader of the biggest human squad still fighting calls for help; if they're still up and in the
        /// fight at the end of the next round, the call goes out (SquadManager.CallReinforcements). Once a fight.</summary>
        public static void RadioForHelp()
        {
            var es = EncounterState.Enemies;
            if (EncounterState.FightRounds++ == 0) EncounterState.FightStartCount = es.Count(e => EncounterState.IsActive(e) && e.IsAggroed);
            if (EncounterState.HelpCalled) return;
            var caller = EncounterState.Caller;
            if (caller != null)
            {
                EncounterState.Caller = null;
                if (EnemyAI.IsOut(caller) || caller.Morale != "Steady") { GameLog.Write($"{caller.Name}'s call for help is cut off."); EncounterState.NextCall = EncounterState.FightRounds + 3; return; }   // someone else tries in 3 rounds
                EncounterState.HelpCalled = true;
                int n = SquadManager.CallReinforcements(caller.FactionName, MacroState.Current.CurrentZoneId, caller.X, caller.Y);
                GameLog.Write(n > 0 ? $"[RADIO] {caller.Name} got through - {caller.FactionName} backup is coming." : $"[RADIO] {caller.Name} calls for help, but nobody answers.");
                return;
            }
            if (EncounterState.FightRounds < System.Math.Max(EncounterState.NextCall, 3 * System.Math.Max(1, EncounterState.FightStartCount))) return;
            var side = es.OfType<HumanEnemy>().Where(h => !Husk.Is(h) && !Boss.Is(h) && !EnemyAI.IsOut(h) && h.IsAggroed && h.Morale == "Steady").GroupBy(h => h.FactionName).OrderByDescending(g => g.Count()).FirstOrDefault();
            if (side == null) return;
            var lead = EnemyAI.Leader(side.First());
            EncounterState.Caller = lead != null && lead.Morale == "Steady" ? lead : side.First();
            EncounterState.CallAt = UnityEngine.Time.time;
            GameLog.Write($"[ALERT] {EncounterState.Caller.Name} is yelling into the radio for backup!");
        }

        /// <summary>
        /// New: nothing previously ended an encounter on victory (only player death was handled,
        /// and only checked at end-of-turn) — a fight you won just sat there forever. Call this
        /// after anything that might have killed the last combatant on either side: here at
        /// end-of-turn, and from PlayerController right after the player's attack so a win is
        /// recognized immediately instead of requiring an extra End Turn press.
        /// </summary>
        /// <summary>Every player is dead (solo: you are).</summary>
        public static bool AllDead => Player.All.Count == 0 ? Player.Current == null || Player.Current.Hp <= 0 : Player.All.All(pl => pl.Hp <= 0);

        public static void CheckCombatEnd()
        {
            if (GameState.Current.Mode != GameMode.Tactical) return;
            if (GameState.Current.CurrentTurn == Turn.CombatOver) return;

            var player = Player.Current;
            if (player != null && AllDead && (Death.Coop || !TestingGround.Session)) { Death.Wipe(); return; }   // DEAD DEAD - everyone back at the camp; solo too (Yan, 2026-11-08: "yes" to the camp respawn when you die alone). The Testing Ground keeps its own death screen.
            if (player != null && AllDead)                           // co-op (Yan): "game over only if everyone dies"
            {
                GameLog.Write("Player has fallen. Combat ends.");
                GameState.Current.CurrentTurn = Turn.CombatOver;
                return;
            }

            // Victory: a fight was on and nobody hostile is left standing - dead, fled or surrendered.
            // Corpses (and surrendered NPCs) stay on the map so they can still be looted; anyone
            // who ran is gone.
            if (EncounterState.InCombat && !EncounterState.AnyActive())
            {
                EncounterState.InCombat = false;
                EncounterState.ResetFight();
                EncounterState.Enemies.RemoveAll(e => e.IsAlive() && e.IsFleeing());
                // Stay right here on the map and hand control straight back - there's no separate
                // "Overworld" to fall back to anymore, so unlike the player-death case above,
                // CombatOver can't be left standing (PlayerController blocks all input unless
                // CurrentTurn == Player, which would otherwise freeze exploration the instant you
                // win a fight). The defeated squad members are already marked dead in place (see
                // SquadManager), so re-entering this zone later won't respawn them.
                GameLog.Write("All hostiles down. Area secured.");
                player.Upkeep();
                GameState.Current.CurrentTurn = Turn.Player;
                QuestSystem.CheckClearZone();   // a fight can end by surrender or flight, not just a kill
            }
        }
    }
}
