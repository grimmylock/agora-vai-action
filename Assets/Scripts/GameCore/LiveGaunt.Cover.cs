// 2026-12-30 (Yan: "YES to step 2 of climbing: the Gaunt may cross low cover in the game"): the little Gaunt climbs over low cover instead of walking through its picture. Testing Ground switch, off by default; the host's switch and the
// Gaunt's place reach a friend in the snapshot, so his copy climbs the same thing by itself (LiveGaunt.Climb.cs draws it from where it stands).
// Rules, on the host only: onto cover, along it and off it, it goes slowly (Tick), it can be shot all the while (Lift: its body is where it is drawn, and what it lies on does not cover it), and it neither strikes nor calls until it is
// down again. What is too tall to climb is a wall to it. No other mutant climbs.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveGaunt
    {
        public static bool Climbs;
        public const float ClimbSpeed = 0.8f, TooHigh = 0.87f;          // tiles a second on average, over 3 when it hunts; how tall a thing may be drawn (tiles)
        /// <summary>This one climbs: a little Gaunt, alive, posed live, with the switch on.</summary>
        public static bool Climber(ICombatant u) => Climbs && u != null && u.IsAlive() && Drawn(u);

        // ---- the low things of the map, from how their pictures stand ----
        struct Cell { public TileType Type; public string Look; public Low Low; public byte Kind; }          // Kind: 0 nothing to climb, 1 low, 2 too tall
        static readonly Dictionary<int, Cell> Cells = new Dictionary<int, Cell>(); static string _cellsOf; static bool _cellsSkin;
        /// <summary>What stands in rows is as high whichever way the row runs; one that runs up the screen only has a longer picture. 0 = any other thing.</summary>
        static float High(string what)
        {
            if (what == null) return 0f; int at = what.StartsWith("p_") ? 2 : 0; for (int i = 0; i < Rows.Length; i++) if (string.CompareOrdinal(what, at, Rows[i].look, 0, Rows[i].look.Length) == 0) return Rows[i].high; return 0f;
        }
        static readonly (string look, float high)[] Rows = { ("sandbags", 0.36f), ("fence", 0.60f), ("tires", 0.50f), ("logs", 0.42f), ("jersey", 0.62f), ("block", 0.60f), ("debris", 0.36f), ("trench", 0.32f) };
        static byte CellAt(int x, int y, out Low low)
        {
            low = default; var t = TerrainMap.GetTile(x, y); if (t.Type != TileType.HardCover && t.Type != TileType.ScatterCover && !(t.Type == TileType.Difficult && Props.Desk(t))) return 0;          // (a standing desk is kept as difficult ground, Props.cs)
            if (_cellsOf != TerrainMap.ZoneId || _cellsSkin != WorldArt.Skinned) { Cells.Clear(); _cellsOf = TerrainMap.ZoneId; _cellsSkin = WorldArt.Skinned; }
            int key = y * 4096 + x; if (Cells.TryGetValue(key, out var c) && c.Type == t.Type && (object)c.Look == (object)t.Look) { low = c.Low; return c.Kind; }
            c = new Cell { Type = t.Type, Look = t.Look }; string what = t.Look; float left = x + 0.1f, right = x + 0.9f, foot = y + 0.85f, tall = t.Look == "lockers" || t.Look == "cabinet" || t.Look == "machine" ? 1.8f : t.Type == TileType.HardCover ? 0.9f : 0.7f;          // (without its picture: the harness)
            if (WorldArt.StandingAt(x, y, out var st)) { left = Mathf.Max(x, st.Left / 16f); right = Mathf.Min(x + 1f, (st.Left + st.Spr.MW) / 16f); foot = Mathf.Min((st.Top + st.Spr.MH) / 16f, y + 1.1f); tall = st.Spr.MH / 16f; what = (st.Spr.Like ?? st.Spr).Name; }
            float known = High(what), deep = known > 0f ? Mathf.Clamp(tall - known, 0.12f, 1f) : Mathf.Clamp(tall * 0.32f, 0.12f, 0.5f), top = known > 0f ? known : tall - deep;          // a picture shows a thing's top and its front: about a third of it is top
            var stuff = Materials.At(x, y); c.Kind = (byte)(stuff == Material.Plant || right - left < 0.3f ? 0 : top > TooHigh ? 2 : 1); foot -= LiveMutants.Ground; c.Low = new Low { X0 = left, X1 = right, Y0 = foot - deep, Y1 = foot, Top = top }; Cells[key] = c; low = c.Low; return c.Kind;          // (a bush is no footing: it goes through it as before)
        }
        /// <summary>Cover it cannot climb, which stops it like a wall.</summary>
        public static bool Blocked(ICombatant u, int x, int y) => Climbs && Climber(u) && !(u.X == x && u.Y == y) && CellAt(x, y, out _) == 2;

        /// <summary>Whether something too tall to climb stands on the straight line to a tile it can see: then it must take a route, not walk straight at it.</summary>
        public static bool Walled(ICombatant u, int tx, int ty)
        {
            if (!Climbs || !Climber(u)) return false; int x = u.X, y = u.Y; for (int i = 0; i < 60 && (x != tx || y != ty); i++) { var (nx, ny) = Pathfinding.FirstStep(x, y, tx, ty); if (nx == x && ny == y) return false; x = nx; y = ny; if (Blocked(u, x, y)) return true; }
            return false;
        }
        static readonly List<Low> Nothing = new List<Low>();
        /// <summary>What it may put a hand on just now: the low cover round it and the bodies on the floor (looked up again on a new tile and twice a second).</summary>
        static void Around(Body b, Mutant m, float cx, float cy, float now)
        {
            if (Scripted.Count > 0) { Lows = Scripted; return; } if (!Climbs) { Lows = Nothing; return; }
            int x = Mathf.FloorToInt(cx), y = Mathf.FloorToInt(cy); Lows = b.Near2; if (b.NearX == x && b.NearY == y && now >= b.NearAt && now - b.NearAt < 0.5f) return; b.NearX = x; b.NearY = y; b.NearAt = now; Lows.Clear();
            for (int j = y - 3; j <= y + 3; j++) for (int i = x - 3; i <= x + 3; i++) if (CellAt(i, j, out var low) == 1) Lows.Add(low);
            var all = EncounterState.Enemies; for (int i = 0; i < all.Count; i++) { var u = all[i]; if (u == m || u.IsAlive() || u is Mutant && !(u is HumanEnemy)) continue; var (ux, uy) = Rt.Centre(u); if (Mathf.Abs(ux - cx) < 2.5f && Mathf.Abs(uy - cy) < 2.5f) Lows.Add(new Low { X0 = ux - 0.45f, X1 = ux + 0.45f, Y0 = uy - 0.20f, Y1 = uy + 0.10f, Top = 0.14f }); }
        }
        /// <summary>How far its body is lifted by what it is climbing (tiles, as drawn), from where it stands alone: the aim, the hit test and its shadow all read this.</summary>
        public static float Lift(ICombatant u)
        {
            if (!Climbs || !(u is Mutant) || !Drawn(u)) return 0f; var (cx, cy) = Rt.Centre(u); int x = Mathf.FloorToInt(cx), y = Mathf.FloorToInt(cy); float lift = 0f;
            for (int j = y - 1; j <= y + 1; j++) for (int i = x - 1; i <= x + 1; i++) { if (CellAt(i, j, out var o) != 1) continue; float ax = Mathf.Max(0f, Mathf.Max(o.X0 - cx, cx - o.X1)), ay = Mathf.Max(0f, Mathf.Max(o.Y0 - cy, cy - o.Y1)); lift = Mathf.Max(lift, o.Top * Ease(1f - Mathf.Sqrt(ax * ax + ay * ay) / 0.45f)); }
            return lift;
        }

        // ---- crossing: one tile after another, from floor to cover, from cover to cover, from cover to floor ----
        sealed class Crossing { public Mutant M; public int X, Y, FromX, FromY; public float Gx, Gy, Wait, Age; }
        static readonly List<Crossing> Crossings = new List<Crossing>();
        public static bool Crosses(ICombatant u) { for (int i = 0; i < Crossings.Count; i++) if (Crossings[i].M == u) return true; return false; }
        /// <summary>On cover, or on its way over it: it neither strikes nor calls.</summary>
        public static bool Climbing(ICombatant u) => Climbs && Climber(u) && (Crosses(u) || CellAt(u.X, u.Y, out _) == 1);
        /// <summary>A step it is about to take onto low cover, or off it, becomes a climb. False = an ordinary step.</summary>
        public static bool Begin(ICombatant u, int x, int y)
        {
            if (!Climbs || !Climber(u) || !Rt.On) return false; if (Crosses(u)) return true; if (x == u.X && y == u.Y || !TerrainMap.CanEnterTile(x, y) || TerrainMap.UnitAt(x, y, u) != null) return false; byte to = CellAt(x, y, out var low); if (to == 2 || to != 1 && CellAt(u.X, u.Y, out _) != 1) return false;
            var c = new Crossing { M = (Mutant)u, X = x, Y = y, FromX = u.X, FromY = u.Y, Gx = x + 0.5f, Gy = y + 0.5f }; if (to == 1) Middle(low, x, y, out c.Gx, out c.Gy); Crossings.Add(c); return true;
        }
        static void Middle(Low o, int x, int y, out float gx, out float gy) { gx = Mathf.Clamp((o.X0 + o.X1) * 0.5f, x + 0.15f, x + 0.85f); gy = Mathf.Clamp((o.Y0 + o.Y1) * 0.5f, y + 0.12f, y + 0.88f); }
        /// <summary>Host, every frame, before the enemies' own turns.</summary>
        public static void TickCrossings(float dt)
        {
            for (int i = Crossings.Count - 1; i >= 0; i--)
            {
                var c = Crossings[i]; var m = c.M; if (!Climber(m) || !EncounterState.Enemies.Contains(m)) { Crossings.RemoveAt(i); Rt.ReleaseSlide(m); continue; }
                if (m.StatusEffects.Prone || Gaunt.Busy(m) || dt <= 0f) continue;
                var (x, y) = Rt.Centre(m); float dx = c.Gx - x, dy = c.Gy - y, d = Mathf.Sqrt(dx * dx + dy * dy); c.Age += dt; float pull = Mathf.Sin(c.Age * 3.4f + 0.6f), steep = d > 0.001f ? Mathf.Sqrt(dx * dx + 3.2f * dy * dy) / d : 1f, step = Mathf.Min(d, ClimbSpeed * (0.55f + 0.9f * pull * pull) / steep * (m.StatusEffects.Wound == "Leg" ? 0.6f : 1f) * dt);          // hauled along pull by pull; up and down the screen its legs have twice as far to reach
                if (d > 0.001f) { x += dx / d * step; y += dy / d * step; } int tx = Mathf.FloorToInt(x), ty = Mathf.FloorToInt(y);
                if ((tx != m.X || ty != m.Y) && (!TerrainMap.CanEnterTile(tx, ty) || TerrainMap.UnitAt(tx, ty, m) != null))          // somebody stepped into its way: it waits, then goes back where it came from
                {
                    c.Wait += dt; if (c.Wait < 1.2f) continue; c.Wait = 0f; (c.X, c.Y, c.FromX, c.FromY) = (c.FromX, c.FromY, c.X, c.Y); if (CellAt(c.X, c.Y, out var back) == 1) Middle(back, c.X, c.Y, out c.Gx, out c.Gy); else { c.Gx = c.X + 0.5f; c.Gy = c.Y + 0.5f; } continue;
                }
                if (tx != m.X || ty != m.Y) { m.Facing = (System.Math.Sign(c.X - c.FromX), System.Math.Sign(c.Y - c.FromY)); m.X = tx; m.Y = ty; } Rt.PutFree(m, x, y);
                if (d - step <= 0.02f) { Crossings.RemoveAt(i); Rt.ReleaseSlide(m); }
            }
        }
        /// <summary>It stands on cover and nothing tells it to go on: down, on the side nearest its prey (or farthest, when it flees). Floor before more cover.</summary>
        public static void StepOff(Mutant m, ICombatant prey, bool flees)
        {
            int bx = 0, by = 0; float best = float.MaxValue; var grid = GameServices.Grid; if (grid == null) return;
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
            {
                int x = m.X + i, y = m.Y + j; if (i == 0 && j == 0 || !TerrainMap.CanEnterTile(x, y) || TerrainMap.UnitAt(x, y, m) != null || float.IsInfinity(grid.StepCost(m, m.X, m.Y, x, y))) continue;
                float far = prey == null ? 0f : Mathf.Sqrt((x - prey.X) * (x - prey.X) + (y - prey.Y) * (y - prey.Y)), cost = (flees ? -far : far) + (CellAt(x, y, out _) == 1 ? 50f : 0f) + (i != 0 && j != 0 ? 0.3f : 0f); if (cost < best) { best = cost; bx = x; by = y; }
            }
            if (best < float.MaxValue) Begin(m, bx, by);
        }

        /// <summary>For the view: what it stands behind is drawn behind the cover, the rest of it before. Sorting orders of the cover it is at (0 = none).</summary>
        static void Orders(Body b, out int under, out int over)
        {
            under = 0; over = 0; int x = b.NearX, y = b.NearY; for (int j = y - 1; j <= y + 1; j++) for (int i = x - 1; i <= x + 1; i++) if (CellAt(i, j, out _) == 1 && WorldArt.StandingAt(i, j, out var st)) { int s = st.Sort; if (under == 0 || s < under) under = s; if (s > over) over = s; }
        }
    }
}
