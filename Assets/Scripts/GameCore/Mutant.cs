// Ported from script.js: class Mutant
// moveToward()/moveAwayFrom()/attack() depend on the grid/combat systems from later port steps
// (GameServices.Grid/Combat) — full logic ported here, not stubbed.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine; // Random.value — swap for System.Random if this data layer is ever used outside Unity

namespace GameCore
{
    public class Mutant : ICombatant
    {
        public string Name { get; protected set; }
        public int X { get; set; }
        public int Y { get; set; }

        public virtual string Faction => "Mutant";

        public MutantDef Db;

        public int MaxHp;
        public int Hp { get => _hp; set => _hp = Unkillable && value < 1 ? 1 : value; }
        int _hp;
        /// <summary>Boss 1: a boss can't drop below 1 HP by any road (shots, blades, bleeding, blasts, anomalies) - he breaks
        /// instead (Boss.cs), and only the execution kills him.</summary>
        public bool Unkillable;
        public float PhysDR { get; set; }
        public float AnomDR { get; set; }
        /// <summary>How many tiles it may cover in one think (squad wandering, tile choice, a Leap): the def's Mp stat as a movement
        /// range, minus 2 with a leg wound. (Real time has no movement points: walking is paced by RtAi.Speed.)</summary>
        public virtual float Reach { get { float r = Db?.Mp ?? 4; if (StatusEffects.Wound == "Leg") r = System.Math.Max(1, r - 2); return r; } }
        public int Ac { get; set; }
        public int AttackDamage;

        // New: MutantLootSystem.GrantDrop guards against a double-grant (e.g. if something else
        // still fires damage at an already-0-HP target) with this flag - set true the moment loot
        // is granted, checked before granting again.
        public bool LootGranted;
        public bool Named;          // file 09: a Named mutant - x1.5 HP, +2 to hit, a borrowed trait, better drops
        public int AttackBonus;
        public bool Interrogated;   // surrendered humans: one interrogation each

        /// <summary>Turns this mutant into a Named one (file 09, "After the ending").</summary>
        public void MakeNamed(string title)
        {
            Named = true;
            Name = $"{title} ({Name})";
            MaxHp = (int)(MaxHp * 1.5f);
            Hp = MaxHp;
            AttackBonus = 2;
            switch (Random.Range(0, 3))
            {
                case 0: ActiveCamouflage = true; IsCloaked = true; break;   // a Dread Prowler that can Cloak
                case 1: _packTacticsEnabled = true; break;
                default: ThroatLacerationChance = System.Math.Max(ThroatLacerationChance, 0.35f); break;
            }
            PanicThreshold = 0f;
        }

        // Stagger (file 04): 40%+ of max HP lost in one player turn costs a non-berserk mutant
        // its next turn. Counted by Weapon.Fire / Explosions, checked and reset by TurnLoop.
        public bool NoParry;           // set by MutantAttack.Strike for what cannot be parried (a spit, a thrown rock, a charge's body-slam); everything else a mutant does in melee can be (Parry.Try)

        protected float _agilityMod;
        public float ThroatLacerationChance;
        protected bool _packTacticsEnabled;
        public bool ActiveCamouflage;

        /// <summary>Cloak (Veil Prowler/Gaunt/Void Weaver): starts true for
        /// ActiveCamouflage mutants, cleared by Attack(). See RequiresDetectionCheck for what it
        /// means mechanically - untargetable beyond 4 tiles without a Perception check, always
        /// visible within 3 regardless of this flag.
        /// ponytail: nothing currently re-sets this true after Attack() clears it (that re-cloak-
        /// on-retreat behavior belongs in the master turn loop, out of scope here) - once a cloaked
        /// mutant swings once, it stays visible for the rest of the fight rather than fading back
        /// out. Upgrade path: TurnLoop.PlayerEndTurn's mutant-turn branch, symmetric with how it
        /// already resets Mp/aggro per turn.</summary>
        public bool IsCloaked;
        public int StalkRounds;   // Batch 61: rounds spent circling without a way to strike; after 2 it walks the long way in

        public float PanicThreshold;
        public string State = "normal"; // "normal" | "fleeing"

        public List<string> ActivePerks { get; } = new List<string>(); // Mutants don't have perks in the source data

        // Ambient-spawn / aggro state (read by the master turn loop, ported in the UI/game-loop
        // step — declared here since EncounterGeneration.cs already needs to set IsAggroed=false
        // on ambient spawns).
        public bool IsAggroed;
        // Batch 127c (Yan: "a detection system for enemies based on line of sight... yellow when they detect something and red
        // when they confirm"): 0-1, how close this unit is to spotting you (Contact.Notice); SpottedAt = Time.time it did.
        public float Alert, SpottedAt = -99f;
        /// <summary>How far it sees you by day. 2026-12-31 (Yan: the tile counts were from the turn-based game, "update based on the updated weapon ranges"): 20, a pistol's full-damage reach; people by their gun (HumanEnemy). Was 12 for everyone.</summary>
        public int VisionRange { get => _vision ?? DefaultVision; set => _vision = value; }
        private int? _vision;
        protected virtual int DefaultVision => 20;
        public (int x, int y)? PatrolTarget;
        public (int x, int y)? Heard;             // a noise it is walking over to check: it leaves its squad's ring until it gets there; not saved
        public int HeardUntil;                   // game minute it stops trying (a mate in the doorway is waited out, a spot it cannot reach is not forever)
        public float AlertUntil;
        public int RestUntil;                    // Batch 67: game minute an idle leader rests until (0 = walking); not saved
        /// <summary>Batch 128: turn to look at a tile (spotting you, shooting another squad, talking to you).</summary>
        public void FaceToward(int x, int y) { if (x != X || y != Y) Facing = (System.Math.Sign(x - X), System.Math.Sign(y - Y)); }
        public (int x, int y) Facing = (0, 1);   // Batch 66: last step taken; an idle guard sees far ahead, little behind   // Batch 62: game hour (Day*24+Hour) until which it watches harder after losing you

        // Added for the anomaly system generalization — see ICombatant.cs note.
        public StatusEffects StatusEffects { get; } = new StatusEffects();
        public float ArtifactAvoidanceBonus => 0f;
        public bool ArtifactAutoPassAnomalies => false;
        public object ActiveDetector => null;

        public Mutant(string name, int x, int y, MutantDef db = null)
        {
            Name = name;
            var spawn = TerrainMap.FindNearestEnterable(x, y);
            // don't stack on someone already standing there (groups spawn in a tight 3x3)
            for (int r = 1; r <= 3 && TerrainMap.UnitAt(spawn.x, spawn.y) != null; r++)
                for (int dy = -r; dy <= r; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        int nx = spawn.x + dx, ny = spawn.y + dy;
                        if (TerrainMap.UnitAt(spawn.x, spawn.y) == null) break;
                        if (nx < 0 || ny < 0 || nx >= TerrainMap.Width || ny >= TerrainMap.Height) continue;
                        if (TerrainMap.CanEnterTile(nx, ny) && TerrainMap.UnitAt(nx, ny) == null) spawn = (nx, ny);
                    }
            X = spawn.x;
            Y = spawn.y;
            Db = db;
            MaxHp = db?.Hp ?? 300;
            Hp = MaxHp;
            PhysDR = db?.PhysDR ?? 0f;
            AnomDR = db?.AnomDR ?? 0f;
            Ac = db?.Ac ?? 10;
            AttackDamage = db?.AttackDamage ?? 6;
            _agilityMod = db?.AgilityMod ?? 0;
            ThroatLacerationChance = db?.ThroatLacerationChance ?? 0f; // only Veil/Gaunts cause bleeding (file 04)
            _packTacticsEnabled = db?.PackTactics ?? false;
            ActiveCamouflage = db?.ActiveCamouflage ?? false;
            IsCloaked = ActiveCamouflage; // Cloak-capable mutants start every encounter cloaked
            PanicThreshold = db?.PanicThreshold ?? 0.25f;
            State = "normal";
        }

        public bool IsAlive() => Hp > 0;

        public float AgilityMod => _agilityMod;

        /// <summary>Ported from the `get packTactics()` accessor — true if another living pack member is adjacent.</summary>
        public bool PackTactics =>
            _packTacticsEnabled && EncounterState.Enemies.Any(other => other != this && other.IsAlive() && !(other is HumanEnemy)
                && (other.Db == Db || other._packTacticsEnabled) && CombatantUtil.Distance(this, other) <= 1);

        /// <summary>Ported from isFleeing().</summary>
        public virtual bool IsFleeing() =>
            State == "fleeing";   // 2026-11-23: the health-share clause is gone for good (Yan asked in 9bm, 2026-11-22: CheckPanic was emptied but this property still tested PanicThreshold, so low mutants still ran off and vanished)

        /// <summary>Ported from checkPanic().</summary>
        public void CheckPanic()
        {
            // 2026-11-22 (Yan: "remove the flees at HP% code, it's making the fights bug out and mutants never finish the fight and just disappear"): nothing flees at a health share any more,
            // mutants or humans. PanicThreshold stays in the data and does nothing; a mutant fights to the death.
        }

        /// <summary>Ported from moveToward(target). Returns whether a step was actually taken.</summary>
        public string Carries;     // Batch 126: the key to a locked stash on this map (Stashes)
        public int RestFor = 45;   // Batch 110: how long the squad rests at its next stop (Posts.NextStop)

        public virtual bool MoveToward(ICombatant target) => MoveToward(target.X, target.Y);

        /// <summary>
        /// Overload accepting a raw coordinate, since the original's moveToward(target) was called
        /// both with a full unit (target.x/target.y) and with plain {x,y} patrol-point objects
        /// (see the ambient-wander loop, ported in the game-loop step). Same logic either way.
        /// </summary>
        // Perf (2026-12-06, Yan: "still stuttering a lot in the overworld"): a wandering unit asked A* for the WHOLE route to its stop (8-100+ tiles on a 200x200 map) every time it took ONE step,
        // for every walker on the map, 2 times a second each. It now keeps the route it found and follows it; a new search only when the target changes, a step is blocked or it was pushed off the route.
        List<(int x, int y)> _walk; int _walkAt, _walkX = -1, _walkY = -1;
        /// <summary>Route searches the wanderers may start in the current world tick (TurnLoop.TickAwareness resets it). One A* over a 200x200 map is 10-30 ms in the harness and several
        /// hundred in the Editor (Yan's Console, 2026-12-06: TickAwareness 270-390 ms, 7 times a second); the rest of the walkers wait a tick for their turn.</summary>
        public static int SearchesLeft = 1;
        public bool WanderToward(int targetX, int targetY)
        {
            var grid = GameServices.RequireGrid();
            if (_walk != null && _walkX == targetX && _walkY == targetY && _walkAt >= 1 && _walkAt < _walk.Count && _walk[_walkAt - 1] == (X, Y))
            {
                var n = _walk[_walkAt];
                if (grid.CanEnterTile(n.x, n.y) && TerrainMap.UnitAt(n.x, n.y, this) == null && grid.AttemptMove(this, n.x, n.y)) { _walkAt++; return true; }
            }
            if (SearchesLeft <= 0) return true;              // not this tick: keep the target, try again next tick
            SearchesLeft--;
            _walk = grid.FindPath(X, Y, targetX, targetY, this); _walkX = targetX; _walkY = targetY; _walkAt = 1;
            if (_walk.Count > 1)
            {
                var n = _walk[1];
                if (grid.CanEnterTile(n.x, n.y) && TerrainMap.UnitAt(n.x, n.y, this) == null && grid.AttemptMove(this, n.x, n.y)) { _walkAt = 2; return true; }
                // a squadmate in the way (out of a fight): trade places with it (as MoveToward does)
                if (!EncounterState.InCombat && Pathfinding.SquadLeader(this) && TerrainMap.UnitAt(n.x, n.y, this) is Mutant mate
                    && MacroState.Current.OfflineSquads.Any(q => q.Members.Contains(this) && q.Members.Contains(mate)))
                { mate.X = X; mate.Y = Y; X = n.x; Y = n.y; _walkAt = 2; return true; }
            }
            _walk = null;
            int fx = X + System.Math.Sign(targetX - X), fy = Y + System.Math.Sign(targetY - Y);   // no route: the straight step, if it can be taken
            return grid.CanEnterTile(fx, fy) && grid.AttemptMove(this, fx, fy);
        }

        /// <summary>2026-12-08 (Yan: the Taken horde scene "destroys the fps"): ~55 chasers each ran a full A* (5 ms in the harness, 50+ in the Editor, because the pack in the corridor blocked every route) on every step.
        /// A fight's chase now (1) steps along the straight line when it is clear (the common case: no search at all), (2) else follows a kept route toward a target that has not moved far, (3) else searches, ignoring
        /// pack mates (they move) and at most ChaseSearches times a frame (Rt.WorldTick resets it); the rest wait a step. Same result for co-op: the target is whichever player the caller passes.</summary>
        public static int ChaseSearches = 2;
        public bool ChaseToward(int tx, int ty)
        {
            var grid = GameServices.RequireGrid();
            int dx = System.Math.Sign(tx - X), dy = System.Math.Sign(ty - Y);
            if (dx == 0 && dy == 0) return false;
            if (System.Math.Max(System.Math.Abs(tx - X), System.Math.Abs(ty - Y)) <= 40 && grid.CheckLineOfSight(X, Y, tx, ty) && !(LiveGaunt.Climbs && LiveGaunt.Walled(this, tx, ty)))
            {
                var c = Pathfinding.FirstStep(X, Y, tx, ty);
                if (StepTo(grid, c.x, c.y)) { _walk = null; return true; }
                int ax = System.Math.Abs(tx - X), ay = System.Math.Abs(ty - Y);   // blocked (a pack mate, a corner): one of the two neighbours that still close in
                int sx = dx != 0 ? dx : 1, sy = dy != 0 ? dy : 1;
                for (int k = 0; k < 3; k++)   // (no array: this runs per chaser per step)
                {
                    int ax2 = ax >= ay ? X + dx : k == 0 ? X : k == 1 ? X + sx : X - sx, ay2 = ax >= ay ? (k == 0 ? Y : k == 1 ? Y + sy : Y - sy) : Y + dy;
                    if ((ax2, ay2) != c && StepTo(grid, ax2, ay2)) { _walk = null; return true; }
                }
            }
            if (FollowKept(grid, tx, ty)) return true;
            if (ChaseSearches <= 0) return false;
            ChaseSearches--;
            Pathfinding.IgnoreMutants = true;
            try { _walk = grid.FindPath(X, Y, tx, ty, this); } finally { Pathfinding.IgnoreMutants = false; }
            _walkX = tx; _walkY = ty; _walkAt = 1;
            if (_walk.Count > 1 && StepTo(grid, _walk[1].x, _walk[1].y)) { _walkAt = 2; return true; }
            _walk = null; return false;
        }
        /// <summary>Takes the next step of the route found earlier when this unit is still on it and the target has not moved more than 2 tiles (shared by ChaseToward and MoveToward: one search serves many steps).</summary>
        bool FollowKept(IGridService grid, int tx, int ty)
        {
            if (_walk == null || _walkAt < 1 || _walkAt >= _walk.Count || _walk[_walkAt - 1] != (X, Y) || System.Math.Max(System.Math.Abs(_walkX - tx), System.Math.Abs(_walkY - ty)) > 2) return false;
            var n = _walk[_walkAt]; if (!StepTo(grid, n.x, n.y)) return false; _walkAt++; return true;
        }
        bool StepTo(IGridService grid, int x, int y) => grid.CanEnterTile(x, y) && TerrainMap.UnitAt(x, y, this) == null && grid.AttemptMove(this, x, y);

        public virtual bool MoveToward(int targetX, int targetY)
        {
            var grid = GameServices.RequireGrid();
            if (Rt.On && FollowKept(grid, targetX, targetY)) return true;   // 2026-12-08 perf pass: a walker keeps its route instead of a fresh A* every step
            var path = grid.FindPath(X, Y, targetX, targetY, this);

            if (path.Count > 1)
            {
                var nextStep = path[1];
                if (grid.AttemptMove(this, nextStep.x, nextStep.y))
                {
                    if (Rt.On) { _walk = path; _walkX = targetX; _walkY = targetY; _walkAt = 2; }
                    return true;
                }
                // Batch 126: a squadmate in the way (out of a fight): trade places with it
                if (!EncounterState.InCombat && Pathfinding.SquadLeader(this) && TerrainMap.UnitAt(nextStep.x, nextStep.y, this) is Mutant mate
                    && MacroState.Current.OfflineSquads.Any(q => q.Members.Contains(this) && q.Members.Contains(mate)))
                {
                    mate.X = X; mate.Y = Y; X = nextStep.x; Y = nextStep.y;
                    return true;
                }
            }

            // Fallback linear movement if A* found no valid route (e.g. no path exists at all).
            // Only attempt it when the guessed tile is actually enterable - previously this called
            // AttemptMove blind, which logs its own "blocked by solid obstacle" message on every
            // miss. Since a solid guess is common (any diagonal-ish direction has good odds of
            // hitting a wall), that spammed the log every time A* legitimately found nothing AND
            // silently ate the unit's move attempt for the turn, which is why enemies could look
            // like they were closing in (real A* steps taken earlier the same turn/tick were
            // silent successes) but then stall out short of attack range.
            int dx = System.Math.Sign(targetX - X);
            int dy = System.Math.Sign(targetY - Y);
            int fallbackX = X + dx, fallbackY = Y + dy;
            if (!grid.CanEnterTile(fallbackX, fallbackY)) return false;
            return grid.AttemptMove(this, fallbackX, fallbackY);
        }

        /// <summary>Ported from moveAwayFrom(target). Returns whether a step was actually taken.</summary>
        public virtual bool MoveAwayFrom(ICombatant target)
        {
            int dx = System.Math.Sign(X - target.X);
            if (dx == 0) dx = Random.value < 0.5f ? -1 : 1;
            int dy = System.Math.Sign(Y - target.Y);
            if (dy == 0) dy = Random.value < 0.5f ? -1 : 1;

            int newX = System.Math.Min(System.Math.Max(0, X + dx), TerrainMap.Width - 1);
            int newY = System.Math.Min(System.Math.Max(0, Y + dy), TerrainMap.Height - 1);

            if (!GameServices.RequireGrid().AttemptMove(this, newX, newY))
                return false;

            return true;
        }


        /// <summary>New: Behavior=="ranged" mutants (MindWeaver/PsiBlast, VoidWeaver/NeuralOverload)
        /// deliberately hold position instead of closing to melee when the player is 2-5 tiles away
        /// in LoS (see TurnLoop's movementTarget==null branch) - but Attack() used to require strict
        /// adjacency regardless, so those mutants just stood there doing nothing for as long as the
        /// player stayed in that band. Shared by TurnLoop's engage check and Attack()'s own guard so
        /// both agree on what "in range" means for a given mutant.
        /// ponytail: same flat AttackDamage/to-hit as a melee hit, not a distinct psi damage type
        /// or an AnomDR-specific formula - upgrade if you want psi attacks to feel mechanically
        /// different from a claw swipe, not just longer-ranged.</summary>
        public const int RangedEngageTiles = 5;

        public bool IsInEngageRange(ICombatant target) =>
            Db?.Behavior == "ranged"
                ? CombatantUtil.Distance(this, target) <= RangedEngageTiles && GameServices.RequireGrid().CheckLineOfSight(X, Y, target.X, target.Y)
                : CombatantUtil.IsAdjacent(this, target);

        /// <summary>New: the Mutants &amp; Factions reference's 12+Tier DC formula - used both for
        /// Cloak detection (Veil Prowler 14, Gaunt 15, Void Weaver 17) and for the Agility
        /// dodge check against a Dread Prowler's Leap Attack. Read by PlayerController's target-
        /// selection guard.</summary>
        public int MutantCheckDC => 12 + (Db?.Tier ?? 1);

        /// <summary>True if a cloaked mutant at this distance from you can't be made out (Batch 49: beyond CloakSpotRange,
        /// no roll). Vision.Shows uses it, so it's neither drawn nor targetable.</summary>
        public bool RequiresDetectionCheck(int attackerDistance) => IsCloaked && attackerDistance > CloakSpotRange();

        /// <summary>Batch 49: how close you must be to make out a cloaked mutant - 3 tiles plus your Perception modifier,
        /// shortened by weather and dark like enemy sight (at least 1). Beyond it the mutant isn't drawn or targetable;
        /// there's no Perception roll any more.</summary>
        public static int CloakSpotRange()
        {
            var p = Player.Current;
            return System.Math.Max(1, (int)System.Math.Round((3 + (p?.PerceptionMod ?? 0)) * Atmosphere.SightFactor()));
        }

        public bool HiddenByCloak() => Player.Current != null && RequiresDetectionCheck(CombatantUtil.Distance(Player.Current, this));

        /// <summary>Ported from attack(target), on the design's rules (file 04): d20 + Agility vs
        /// AC (advantage with Pack Tactics), natural 20 doubles. Claws and bites are physical -
        /// armor Phys-DR reduces them (Gaunt ignores 20% of it); psi blasts (Mind/Void
        /// Weaver) only see Anom-DR, and cover applies against them. Hits can wound humans.</summary>
        public float DamageMult = 1f;      // MutantAttack: a spit hits for a share of a bite
        public bool IgnoreRange;           // MutantAttack: the spit's glob lands from a distance
        public bool LastHit;               // did the last Attack() hit? (MutantAttack reads it for its knockdown / bleeding)
        public virtual void Attack(ICombatant target)
        {
            LastHit = false;
            if (!IgnoreRange && !IsInEngageRange(target)) return;

            if (ActiveCamouflage) IsCloaked = false; // attacking breaks Cloak

            bool psi = Db != null && (Db.PsiBlast || Db.NeuralOverload);
            bool advantage = PackTactics;
            string who = target is Player ? "Player" : target.Name;
            GameLog.Write($"{Name} {(psi ? "lashes out with a psi blast at" : "attacks")} {who}{(advantage ? " with Pack Tactics" : "")}.");
            var fx = CombatFx.Push("strike", this, target);
            fx.Psi = psi;

            if (target is Player diver && Rt.Of(diver).Diving) { GameLog.Write($"You dive under {Name}'s strike."); return; }
            if (target is Player held && Rt.Untouchable(held)) return;                                  // 2026-12-02: mid-execution, nothing lands
            if (!psi && !NoParry && target is Player par && Parry.Try(par, this) != Parry.Result.None) { fx.Hit = false; return; }   // 2026-11-17 (Yan): a bite, claw, swipe or slam can be parried like a blade: perfect = it staggers
            if (!psi && Hound.Is(target) && Hound.Defends(this, target)) { fx.Hit = false; return; }   // 2026-12-20: a hound dodges or parries (Hound roles)
            // real time: no dice - in reach when it strikes = hit
            float raw = AttackDamage * DamageMult;
            int damage = psi
                ? CombatRules.AnomalousDamage(raw, target.AnomDR)
                : CombatRules.PhysicalDamage(raw, "Standard", target.PhysDR, Db?.ArmorPierce ?? 0f);
            if (Hound.Is(target)) damage = Hound.Guarded(target, damage);   // a Maw hound's hide
            bool houndBite = Hound.Is(this), tAcid = target.StatusEffects.ToxicBleed, tBleed = target.StatusEffects.Bleeding;
            if (houndBite) damage = Hound.BiteDamage(this, target, damage);   // 2026-12-24: more on a burning / bleeding target (per form)
            int hpBefore = target.Hp;
            target.Hp = System.Math.Max(0, target.Hp - damage);
            if (houndBite) Hound.Bit(this, target, hpBefore - target.Hp, tAcid || tBleed, tBleed);   // its leech, acid, bleed, kill heal (Hound.Bites)
            if (!psi && target is Player cp) CrownJob.Reprisal(this, cp, damage);          // the Crown of Scrap: a tenth of a bite or claw goes back
            fx.Hit = true; LastHit = true; fx.Killed = !target.IsAlive(); fx.Overkill = damage - hpBefore;
            GameLog.Write($"{Name} hits {who} for {damage} {(psi ? "psi " : "")}damage. {who} HP is now {target.Hp}.");
            if (!psi) CombatRules.CheckWound(target, 0, CombatRules.HitWounds(1f, null));   // Batch 60

            if (target.IsAlive())
            {
                if (ThroatLacerationChance > 0 && Random.value < ThroatLacerationChance)
                {
                    target.StatusEffects.Bleeding = true;
                    GameLog.Write($"{who} is slashed open and starts bleeding.");
                }
                if (Db != null && Db.ToxicBite && Random.Range(1, 21) >= 17)
                {
                    target.StatusEffects.ToxicBleed = true;
                    GameLog.Write($"The bite festers: {who} suffers Toxic Bleed.");
                }
            }
            else if (target is HumanEnemy) Weapon.OnTargetKilled(this, target);

            if (ActiveCamouflage)   // Batch 51: a cloaked hunter always strikes and slips back (was a 15% coin flip)
            {
                GameLog.Write($"{Name} fades back into cover after the strike.");
                if (!Rt.On) MoveAwayFrom(target);   // 2026-11-22: in real time the retreat is MutantAttack.AfterAttack (a glided walk); this instant tile step was the Veil's teleport at the moment of contact
            }
        }
    }
}
