// Ported from script.js: attemptMove(), checkLineOfSight(), getMoveCost() (as the IGridService
// implementation). This is the concrete class you assign to GameServices.Grid once it's
// instantiated (e.g. from a bootstrap MonoBehaviour), which is what lights up Player.Move(),
// Mutant.MoveToward(), Weapon.Fire()'s line-of-sight check, etc. from the previous port step.
namespace GameCore
{
    public class TacticalGridSystem : IGridService
    {
        public bool CanEnterTile(int x, int y) => TerrainMap.CanEnterTile(x, y);

        /// <summary>Ported from getMoveCost(unit, x, y), extended with a real climb cost: moving
        /// to a higher tile costs +1 MP per point of elevation gained (descending is free).
        /// Difficult terrain costs 2 (file 00 §5); crossing cover costs 2, or 1 with Vault; a
        /// closed door costs 2 (1 to open it, 1 to step through).</summary>
        public float GetMoveCost(ICombatant unit, int x, int y) => StepCost(unit, unit.X, unit.Y, x, y);

        /// <summary>Batch 102 (Yan: free movement, diagonals): movement is paid by distance, so a diagonal step costs 1.5x
        /// (about its real length); squeezing diagonally between two blocked tiles' corners isn't a step at all.</summary>
        public const float Diagonal = 1.5f;
        public float StepCost(ICombatant unit, int fx, int fy, int tx, int ty)
        {
            if (LiveGaunt.Climbs && LiveGaunt.Blocked(unit, tx, ty)) return float.PositiveInfinity;
            bool diag = fx != tx && fy != ty;
            if (diag && (!CanEnterTile(tx, fy) || !CanEnterTile(fx, ty))) return float.PositiveInfinity;
            return BaseCost(unit, fx, fy, tx, ty) * (diag ? Diagonal : 1f);
        }

        private int BaseCost(ICombatant unit, int fx, int fy, int x, int y)
        {
            int baseCost;
            switch (TerrainMap.GetTile(x, y).Type)
            {
                case TileType.ScatterCover:
                case TileType.HardCover:
                    baseCost = CombatantUtil.HasPerk(unit, "Vault") ? 1 : 2; break;
                case TileType.Difficult:
                case TileType.Door:
                    baseCost = 2; break;
                default:
                    baseCost = 1; break;
            }
            int climb = System.Math.Max(0, TerrainMap.GetHeight(x, y) - TerrainMap.GetHeight(fx, fy));
            return (baseCost + climb) * (unit is Player sneak && sneak.Sneaking && EncounterState.InCombat ? 2 : 1);   // Batch 66: sneaking in a fight
        }

        /// <summary>Ported from attemptMove(unit, newX, newY).</summary>
        public bool AttemptMove(ICombatant unit, int newX, int newY)
        {
            if (BrainBoss.Is(unit) || BossFrame.Is(unit) && BossFrame.Current.Roam == null || WeaverBoss.Is(unit) || EelArena.Is(unit) || unit == Growths.Knot && unit != null) return false;               // Boss 2: a vat doesn't walk (Yan: "the boss dissapeared, started walking around")
            if (FerrymanBoss.Barred(unit, newX, newY)) return false;
            if (Lurker.Barred(unit, newX, newY)) return false;                                               // 2026-12-16: the Ferryman mutant never leaves the water                                         // 2026-12-09: the Ferryman keeps to the car deck
            bool isPlayer = unit is Player;
            string unitLabel = isPlayer ? "Player" : unit.Name;

            if (!CanEnterTile(newX, newY))
            {
                if (!(unit is Player && LabLocks.Nag(newX, newY))) GameLog.Write($"{unitLabel} cannot move: blocked by solid obstacle.");   // Boss 2: or a locked door
                return false;
            }

            if (TerrainMap.UnitAt(newX, newY, unit) != null)
                return false;                       // someone's standing there

            float cost = GetMoveCost(unit, newX, newY);
            if (float.IsInfinity(cost)) return false;   // a diagonal through a wall corner

            if (LiveGaunt.Climbs && LiveGaunt.Begin(unit, newX, newY)) return true;                  // onto low cover or off it: it climbs, and is there when it gets there

            if (TerrainMap.GetTile(newX, newY).Type == TileType.Door)
            {
                TerrainMap.SetTileType(newX, newY, TileType.DoorOpen);
                Sfx.Play("door_open", TacticalGridView.GridToWorld(newX, newY), 0.8f);
                GameLog.Write($"{unitLabel} opens a door.");
            }

            if (unit is Mutant walker) walker.Facing = (newX - unit.X, newY - unit.Y);   // Batch 66: they look where they walk
            unit.X = newX;
            unit.Y = newY;
            CombatFx.Step(unit, newX, newY);
            if (unit is Player mover) mover.MovedThisTurn = true;

            GameServices.AnomalyTrigger?.TriggerAnomalyIfPresent(unit);
            return true;
        }

        /// <summary>Ported from checkLineOfSight(startX, startY, targetX, targetY), extended with
        /// real height-interpolated blocking (walls and closed doors block; cover never does): walk the Bresenham path and linearly interpolate
        /// elevation between the two endpoints' heights - a tile that pokes up above that
        /// interpolated sightline blocks the shot, same as a solid obstacle would.</summary>
        public bool CheckLineOfSight(int startX, int startY, int targetX, int targetY)
        {
            // 2026-12-08 perf pass: the same Bresenham line as Pathfinding.GetStraightLinePath, walked in place - the list it built here was the biggest allocator of a fight frame (every enemy, every frame, several times)
            int startHeight = TerrainMap.GetHeight(startX, startY);
            int endHeight = TerrainMap.GetHeight(targetX, targetY);
            int dx = System.Math.Abs(targetX - startX), dy = System.Math.Abs(targetY - startY), sx = startX < targetX ? 1 : -1, sy = startY < targetY ? 1 : -1, err = dx - dy;
            int steps = System.Math.Max(dx, dy), x = startX, y = startY;

            for (int i = 0; i < steps; i++)
            {
                int e2 = err * 2;
                if (e2 > -dy) { err -= dy; x += sx; }
                if (e2 < dx) { err += dx; y += sy; }
                if (i == steps - 1) break;   // the last point is the target itself
                if (TerrainMap.BlocksSight(x, y))
                    return false;

                float t = (float)(i + 1) / steps;
                float sightlineHeight = startHeight + (endHeight - startHeight) * t;
                // +0.5 so a tile level with the sightline doesn't self-block on rounding.
                if (TerrainMap.GetHeight(x, y) > sightlineHeight + 0.5f)
                    return false;
            }
            return true;
        }

        public System.Collections.Generic.List<(int x, int y)> FindPath(int startX, int startY, int endX, int endY, ICombatant unit)
            => Pathfinding.FindPath(startX, startY, endX, endY, unit);
    }
}
