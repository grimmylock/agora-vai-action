// Batch 30-31: what the player can see right now (Zero Sievert style). Line of sight is worked out
// once per move for every cell within MaxRadius; what is actually seen also depends on the light
// (Atmosphere: a short radius at night or in fog, plus the flashlight cone toward where you aim).
// Unseen cells are drawn darker, and the enemies standing in them are not drawn at all
// (TacticalGridView), can't be hovered for info and can't be click-targeted.
namespace GameCore
{
    public static class Vision
    {
        public const int MaxRadius = 50;   // Batch 65: was 13; real time: 30; 2026-11-17 (Yan): 50, so long guns and scopes can use their reach without zooming out (the camera pull, Rt.PullEdgeOf)
        /// <summary>Batch 127c (Yan: "an awareness meter for the player (perception stat boosts it)"): how far a hostile you can see
        /// raises the ! over your head and pulls the camera out to it - 14 tiles at Perception 10, +1 a point, at most your sight.</summary>
        public static int SenseRange(Player p) => System.Math.Max(8, System.Math.Min(MaxRadius, 14 + (p.Stats.P - 10)));
        public static bool Senses(Player p, Mutant e) => e.IsAlive() && !Companion.Is(e) && !EnemyAI.FriendlyToPlayer(e) && Shows(e)
            && CombatantUtil.Distance(p, e) <= SenseRange(p);
        public const float ConeHalfAngle = 1.17f;           // radians, ~67 degrees either side of the aim (2026-12-25, Yan: "30% wider": was 0.9; 2026-12-17 was 0.6)
        // Yan's first real-time playtest ("make the entire screen seeable as long as im looking at it (so where the cursor is
        // pointing)"): a look cone toward the mouse, ~50 degrees either side, that sees as far as the day allows - the screen's
        // edge in daylight (30), less in rain, fog and dusk, nothing extra at night (the flashlight does that). All round you
        // the old radius stays. LookReach is also how far an enemy may shoot you from (RtAi: a fair shot).
        public const float LookHalfAngle = 0.87f;
        public const float RadiusMul = 3f;
        /// <summary>A unit the story wants seen whatever the light (the Gaunt stepping out of the dark in "Taken").</summary>
        public static Mutant Spotlight;
        private static float _look, _radiusVis = MaxRadius, _lookVis;
        public static float LookReach => _look > 0f ? System.Math.Max(_look, _radius) : MaxRadius;
        const int LeanReach = 12;                           // leaning a step shows round corners this far (the cost was 4x the cone)
        private static bool[] _los, _show;
        private static int _w, _h, _px = int.MinValue, _py, _stamp = -1;
        private static object _tiles;
        private static float _radius = MaxRadius, _cone, _aim;
        public static int Version { get; private set; }      // bumps whenever what's seen changes (the overlay redraws then)
        public static float Radius => _radius;
        public static float ConeReach => _cone;
        public static float Aim => _aim;
        public static int PlayerX => _px;
        public static int PlayerY => _py;

        public static void Update(Player p, int worldStamp) => Update(p, worldStamp, MaxRadius, 0f, 0f);

        /// <summary>Call once per frame; cheap when nothing changed. aim = radians, world angle (y up).</summary>
        public static void Update(Player p, int worldStamp, float radius, float cone, float aim, float look = 0f)
        {
            if (p == null) return;
            // Yan, 2026-11-17: "anything inside a radius triple of what it is now around the player is visible, and anything in the player's direction of vision fov is visible regardless of distance,
            // right now they just pop in and out" - the all-round radius is tripled (underground 2.5 -> 7.5), and the look cone, when there is one, reaches the whole line-of-sight range (MaxRadius).
            // ...for what the GAME counts as seen (Sees/Shows). What is DRAWN lit stays as it was (Light(visual: true): the old radius, the flashlight cone, the day's look cone) - Yan: "i didn't mean a GLOW around
            // the character, only the front of him should be illuminated in a cone by the flashlight, the rest should be dark".
            _radiusVis = System.Math.Min(radius * 2f, MaxRadius);   // 2026-12-10 (Yan: flashlight too weak): the drawn light circle round you is doubled (the sight radius below is not)
            _lookVis = System.Math.Min(look, MaxRadius);
            radius = System.Math.Min(radius * RadiusMul, MaxRadius); if (look > 0f) look = MaxRadius;
            bool moved = _los == null || p.X != _px || p.Y != _py || worldStamp != _stamp || !ReferenceEquals(_tiles, TerrainMap.Tiles);
            bool lit = System.Math.Abs(radius - _radius) > 0.25f || System.Math.Abs(cone - _cone) > 0.25f
                       || System.Math.Abs(System.Math.Min(look, MaxRadius) - _look) > 0.25f
                       || (cone > 0f || look > 0f) && System.Math.Abs(System.Math.IEEERemainder(aim - _aim, 2 * System.Math.PI)) > 0.08f;
            if (!moved && !lit) return;
            _radius = System.Math.Min(radius, MaxRadius); _cone = System.Math.Min(cone, MaxRadius); _aim = aim; _look = System.Math.Min(look, MaxRadius);
            Version++;
            if (!moved) return;
            Moves++;
            _px = p.X; _py = p.Y; _stamp = worldStamp; _tiles = TerrainMap.Tiles;
            _w = TerrainMap.Width; _h = TerrainMap.Height;
            if (_los == null || _los.Length != _w * _h) _los = new bool[_w * _h]; else System.Array.Clear(_los, 0, _los.Length);
            var grid = GameServices.Grid;
            // Perf (2026-12-06, Yan: "still stuttering a lot in the overworld"): this pass runs on every tile crossed and used to call grid.CheckLineOfSight ~7,800 times, each building a
            // List of its whole Bresenham line (a few MB of garbage per pass -> GC hitches) and hitting Dictionary/GetTile per step. Same rule, now on a flat per-pass copy of the window
            // (blocks sight, height) and a line walk with no allocation.
            BuildWindow(p.X, p.Y);
            _fastLos = grid is TacticalGridSystem;   // any other grid (a test double) keeps its own rule
            for (int y = p.Y - MaxRadius; y <= p.Y + MaxRadius; y++)
                for (int x = p.X - MaxRadius; x <= p.X + MaxRadius; x++)
                {
                    if (x < 0 || y < 0 || x >= _w || y >= _h) continue;
                    int dx = x - p.X, dy = y - p.Y;
                    if (dx * dx + dy * dy > MaxRadius * MaxRadius) continue;
                    _los[y * _w + x] = dx * dx + dy * dy <= 2 || grid == null || Los(grid, p.X, p.Y, x, y);
                }
            // what's drawn as seen also counts what you'd see leaning one step (into a doorway, round a corner):
            // a single cell's line of sight hugs walls and leaves room corners dark. Gameplay (Sees) stays strict.
            if (_show == null || _show.Length != _los.Length) _show = new bool[_los.Length];
            System.Array.Copy(_los, _show, _los.Length);
            if (grid != null)
                for (int n = 0; n < 4; n++)
                {
                    int ox = p.X + (n == 0 ? 1 : n == 1 ? -1 : 0), oy = p.Y + (n == 2 ? 1 : n == 3 ? -1 : 0);
                    if (ox < 0 || oy < 0 || ox >= _w || oy >= _h || TerrainMap.BlocksSight(ox, oy)) continue;
                    for (int y = oy - LeanReach; y <= oy + LeanReach; y++)
                        for (int x = ox - LeanReach; x <= ox + LeanReach; x++)
                        {
                            if (x < 0 || y < 0 || x >= _w || y >= _h || _show[y * _w + x]) continue;
                            int dx = x - p.X, dy = y - p.Y;
                            if (dx * dx + dy * dy > LeanReach * LeanReach) continue;
                            if (Los(grid, ox, oy, x, y)) _show[y * _w + x] = true;
                        }
                }
        }

        /// <summary>Is a point (in tiles, anywhere inside a cell) in sight, leaning included? The same blockers as Los, along a straight line: the roof's cut is drawn by it. Picture only.</summary>
        public static bool SeesPoint(float x, float y)
        {
            if (_show == null) return true;
            float dx = x - _px - 0.5f, dy = y - _py - 0.5f;
            if (dx * dx + dy * dy > MaxRadius * MaxRadius) return false;
            float cx = _px + 0.5f, cy = _py + 0.5f;
            if (Ray(cx, cy, x, y) || Ray(cx - Sway, cy, x, y) || Ray(cx + Sway, cy, x, y) || Ray(cx, cy - Sway, x, y) || Ray(cx, cy + Sway, x, y)) return true;   // swaying within your own tile: a window shows about as much as the tile rule says it does
            if (dx * dx + dy * dy <= LeanReach * LeanReach)
                for (int n = 0; n < 4; n++)
                {
                    int ox = _px + (n == 0 ? 1 : n == 1 ? -1 : 0), oy = _py + (n == 2 ? 1 : n == 3 ? -1 : 0);
                    if (ox >= 0 && oy >= 0 && ox < _w && oy < _h && !TerrainMap.BlocksSight(ox, oy) && Ray(ox + 0.5f, oy + 0.5f, x, y)) return true;
                }
            return false;
        }

        const float Sway = 0.45f;
        static bool Ray(float x0, float y0, float tx, float ty)
        {
            float dx = tx - x0, dy = ty - y0;
            int ex = (int)x0, ey = (int)y0, x = ex, y = ey, endX = (int)tx, endY = (int)ty, sx = dx > 0 ? 1 : -1, sy = dy > 0 ? 1 : -1;
            float stepX = dx == 0 ? float.MaxValue : System.Math.Abs(1f / dx), stepY = dy == 0 ? float.MaxValue : System.Math.Abs(1f / dy), nextX = stepX * (dx > 0 ? ex + 1 - x0 : x0 - ex), nextY = stepY * (dy > 0 ? ey + 1 - y0 : y0 - ey);
            int h0 = _winH[(ey - _wy0) * WinW + ex - _wx0], h1 = _winH[(endY - _wy0) * WinW + endX - _wx0];   // this pass's window (no tile lookups: this runs thousands of times a step)
            for (int n = System.Math.Abs(endX - x) + System.Math.Abs(endY - y); n > 1; n--)   // every tile crossed between the two ends
            {
                float t;
                if (nextX < nextY) { t = nextX; nextX += stepX; x += sx; } else { t = nextY; nextY += stepY; y += sy; }
                int k = (y - _wy0) * WinW + x - _wx0;
                if (_winBlock[k] || _winH[k] > h0 + (h1 - h0) * t + 0.5f) return false;
            }
            return true;
        }

        // ---- the per-pass window: blocks-sight and height of every tile within MaxRadius + 1 of the player (one TerrainMap lookup per tile instead of one per ray step)
        const int WinR = MaxRadius + 1, WinW = WinR * 2 + 1;
        static readonly bool[] _winBlock = new bool[WinW * WinW];
        static readonly short[] _winH = new short[WinW * WinW];
        static int _wx0, _wy0; static bool _fastLos;
        static void BuildWindow(int cx, int cy)
        {
            _wx0 = cx - WinR; _wy0 = cy - WinR;
            for (int y = 0; y < WinW; y++)
                for (int x = 0; x < WinW; x++)
                {
                    int gx = _wx0 + x, gy = _wy0 + y;
                    if (gx < 0 || gy < 0 || gx >= TerrainMap.Width || gy >= TerrainMap.Height) { _winBlock[y * WinW + x] = true; _winH[y * WinW + x] = 0; continue; }   // never read: a line between two map cells stays on the map
                    _winBlock[y * WinW + x] = TerrainMap.BlocksSight(gx, gy);
                    _winH[y * WinW + x] = (short)TerrainMap.GetHeight(gx, gy);
                }
        }

        /// <summary>Same answer as TacticalGridSystem.CheckLineOfSight (Bresenham from a to b; a tile in between that blocks sight, or stands higher than the sightline + 0.5, stops it), read from the window.</summary>
        static bool Los(IGridService grid, int sx0, int sy0, int tx, int ty)
        {
            if (!_fastLos) return grid.CheckLineOfSight(sx0, sy0, tx, ty);
            int x0 = sx0, y0 = sy0;
            int dx = System.Math.Abs(tx - x0), dy = System.Math.Abs(ty - y0);
            int sx = x0 < tx ? 1 : -1, sy = y0 < ty ? 1 : -1, err = dx - dy;
            int steps = System.Math.Max(dx, dy);                     // Bresenham here makes exactly max(dx, dy) moves
            int h0 = _winH[(y0 - _wy0) * WinW + (x0 - _wx0)], h1 = _winH[(ty - _wy0) * WinW + (tx - _wx0)];
            for (int i = 1; i < steps; i++)
            {
                int e2 = err * 2;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
                int k = (y0 - _wy0) * WinW + (x0 - _wx0);
                if (_winBlock[k]) return false;
                if (_winH[k] > h0 + (h1 - h0) * ((float)i / steps) + 0.5f) return false;
            }
            return true;
        }

        /// <summary>Things that glow in the dark (the eel: Yan, 2026-11-06, its body was lost in the black): tile-space centre, radius in tiles and strength 0..1, refilled every frame by the view
        /// that owns them. They light the picture's dark overlay and count in Sees like any other light.</summary>
        public static readonly System.Collections.Generic.List<(float x, float y, float r, float k)> Glows = new System.Collections.Generic.List<(float x, float y, float r, float k)>();

        /// <summary>0..1 light from the glowing things at a point, whether or not the player's line of sight reaches it (the overlay uses this for cells the player cannot see: a glow is seen from afar).</summary>
        /// <summary>Where the story's spotlight is lit (the Gaunt at the broken wall): a little dim light there, so it is seen standing in the dark rather than glowing.</summary>
        public static (float x, float y)? SpotAt;
        public static float GlowAt(float x, float y)
        {
            float v = 0f;
            if (Spotlight != null && SpotAt.HasValue) { float sx = x - SpotAt.Value.x, sy = y - SpotAt.Value.y, sd = (float)System.Math.Sqrt(sx * sx + sy * sy); if (sd < 5.5f) v = 0.42f * (1f - sd / 5.5f); }
            for (int i = 0; i < Glows.Count; i++) { var g = Glows[i]; float gx = x - g.x, gy = y - g.y, gd = (float)System.Math.Sqrt(gx * gx + gy * gy); if (gd < g.r) v = System.Math.Max(v, g.k * (1f - gd / g.r)); }
            return v;
        }

        /// <summary>Counts line-of-sight passes only (Version also moves when the light or the aim does): what InSight and SeesPoint answer changes only with it.</summary>
        public static int Moves { get; private set; }
        public static void Reset() { Moves++; Spotlight = null; _los = null; _show = null; _px = int.MinValue; _radius = MaxRadius; _cone = 0f; _look = 0f; Version++; }

        /// <summary>0..1 how lit a cell is from the player's own light (1 inside the radius, the cone
        /// fading toward its edges and its reach). Line of sight not included.</summary>
        public static float Light(float x, float y, bool lamps = true, bool visual = false)
        {
            float rad = visual ? _radiusVis : _radius, lk = visual ? _lookVis : _look;
            float dx = x - _px, dy = y - _py, d = (float)System.Math.Sqrt(dx * dx + dy * dy);
            float near = System.Math.Max(Clamp01((rad - d) / 1.5f + 0.3f), lamps ? LightMap.At((int)System.Math.Round(x), (int)System.Math.Round(y)) : 0f);   // Batch 92: lamps (lamps = false: the picture's own light pass draws them, with shadows)
            if (Glows.Count > 0) near = System.Math.Max(near, GlowAt(x, y));
            if (_cone <= 0f && lk <= 0f || d < 0.5f) return near;
            float ang = (float)System.Math.Atan2(-dy, dx);                      // grid y points down; aim is world (y up)
            float da = (float)System.Math.Abs(System.Math.IEEERemainder(ang - _aim, 2 * System.Math.PI));
            float cone = _cone <= 0f ? 0f : Clamp01((ConeHalfAngle - da) / 0.25f) * Clamp01((_cone - d) / 3f);
            float look = lk <= 0f ? 0f : Clamp01((LookHalfAngle - da) / 0.25f + 0.3f) * Clamp01((lk - d) / 1.5f + 0.3f);
            return System.Math.Max(near, System.Math.Max(cone, look));
        }

        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        /// <summary>Batch 123: false until line of sight has been worked out for the current map (Sees answers "yes" before
        /// that, which let a toll be asked from off screen right after the view was rebuilt).</summary>
        public static bool Ready => _los != null;

        internal static bool RawLos(int x, int y) => _los != null && x >= 0 && y >= 0 && x < _w && y < _h && _los[y * _w + x];   // the line-of-sight pass alone (the harness compares it with TacticalGridSystem.CheckLineOfSight)
        public static bool Sees(int x, int y)
        {
            if (_los == null) return true;
            if (x < 0 || y < 0 || x >= _w || y >= _h || !_los[y * _w + x]) return false;
            return Light(x, y) > 0.35f;
        }

        /// <summary>Living enemies are only shown, described and targetable while seen; bodies stay put.</summary>
        // 2026-12-27: the Pallid Elder always shows while his fight is on (with the soft light on him; in the dark he was a mouth and nothing else)
        public static bool Shows(ICombatant u) => u == null || (u == Spotlight && u.IsAlive()) || MotherHollow.Shown is { } den && den.Unit == u && u.IsAlive() || !u.IsAlive() || Sees(u.X, u.Y) && !(u is Mutant m && m.HiddenByCloak());   // Batch 49: cloak hides

        /// <summary>Drawn as in sight (ignoring light): line of sight from the player's cell or one step from it.
        /// The overlay keeps lit-but-blocked cells dark; roofs come off rooms seen into.</summary>
        public static bool InSight(int x, int y) => _show == null || x >= 0 && y >= 0 && x < _w && y < _h && _show[y * _w + x];
    }
}
