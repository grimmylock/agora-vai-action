// 2026-11-30: the numbers of the eel redo (Yan's attacks, ACTION_DESIGN.md "Eel attacks and arena rules") and the "no unavoidable attack" test that checks them.
// Pure data and geometry, no Unity: the fight code will read these constants, and the harness (EelDodge) tries every attack against a simulated player on every cement tile.
// Coordinates are CORE tiles: the 21 x 13 cement core of the feeding deck, x east, y south, tile (x, y) centred at (x + 0.5, y + 0.5). Round it is the 2-tile grated ring (electrified once the
// fight starts) and the gantry: standing there is never safe, so a safe tile is a cement tile.
using System;
using System.Collections.Generic;

namespace GameCore
{
    public static class EelFightSpec
    {
        public const int CoreW = 21, CoreH = 13;
        public static readonly (int x, int y)[] Poles = { (2, 2), (18, 2), (2, 10), (18, 10) };      // the four coils / power poles: blocked tiles (hard cover)
        public static readonly (int x, int y)[] Middle = { (9, 6), (10, 6), (11, 6) };               // the crane base and valve, where the body lies: blocked tiles

        // the player: the slowest fair assumption (sprint, a human reaction, no dive and no hazard hopping): the dive and a jump over a one-tile hazard are extra margin
        public const float PlayerSpeed = 4.4f, Reaction = 0.30f, PlayerRadius = 0.40f;

        // phase 2 (75 %): HEAD SLAM. Each slam is aimed at where the player stands when ITS OWN telegraph starts; an outline of this radius shows for Telegraph seconds, then it hits.
        public const float HeadRadius = 1.8f;
        public static float HeadTelegraph(int phase) => 0.95f;      // the SAME every phase: the fight gets harder by attacking more often (AttackGap), not by shortening the warning (the test showed 0.75 s cannot be escaped from the corners)
        public static int HeadHits(Random r) => 1 + r.Next(3);                                                // 1 to 3 slams
        // TAIL SLAM: two hits; a strip through the player's row or column, entering from one of the four sides, TailLength tiles in
        public const float TailHalfWidth = 0.9f, TailLength = 6f;
        public static float TailTelegraph(int phase) => 1.2f;      // constant for the same reason
        /// <summary>Seconds between one attack ending and the next one's telegraph starting: the difficulty dial (Yan: attacks more frequent at 50 % and again at 25 %).</summary>
        public static float AttackGap(int phase) => phase <= 2 ? 3.0f : phase == 3 ? 2.2f : phase == 4 ? 1.6f : 1.2f;

        // phase 3 (50 %): SERPENTINE. A zig-zag band of half-width BandHalf along a sine path from the west edge to the east edge; the whole band shows for SerpTelegraph, then the head runs it at HeadSpeed
        // tiles/s. The head bites whoever is in the band when it passes; the body is HARMLESS.
        public const float BandHalf = 1.2f, SerpAmplitude = 3.2f, SerpWavelength = 12f, HeadSpeed = 10f;
        public static readonly float[] SerpCentres = { 4.5f, 6.5f, 8.5f };
        public static readonly float[] SerpPhases = { 0f, 0.5f * (float)Math.PI, (float)Math.PI, 1.5f * (float)Math.PI };
        public static float SerpTelegraph(int phase) => phase == 3 ? 1.5f : 1.4f;
        // phase 4 (25 %): DOUBLE SERPENTINE: two runs one after the other. The second band's outline appears once the first head has left the deck (so the first band no longer matters), SerpTelegraph2 s before its head starts.
        public const float SerpTelegraph2 = 1.4f;
        // thrown juveniles: small electric hazards (one tile, shock damage per second), at most MaxHazards at once, apart from each other, the poles and the middle
        public const int MaxHazards = 6; public const float HazardApart = 3f, HazardLife = 9f, ThrowLandSafe = 1.0f;
        // 2026-12-07 (hazard rework): the POLE BAIT (no parry any more): while the shield is up and a player stands within PoleBait tiles of a standing pole, the next head slam is aimed AT that pole; whoever steps out of the circle in time
        // is untouched and the head crashes into the pole: the eel is pinned. EXPOSED WINDOWS: after a head or tail slam the head / tail lies on the deck for Expose seconds (guns AND blades reach it: it is on the cement); a shot at the eel
        // while it is in the water does SubmergedMult of its damage; pinned = x2, shielded = nothing. A torn pole's cable sparks CableLife seconds and goes out by itself. The eel rests HomeOut tiles beside the deck at HomeY.
        public const float PoleBait = 3.2f, Expose = 2.0f, SubmergedMult = 0.25f, CableLife = 12f, HomeOut = 6.5f, HomeY = 6.5f;
        public static readonly float[] Floors = { 0.75f, 0.50f, 0.25f, 0f };       // the HP fraction the eel is held at before pole 0, 1, 2, 3

        // ---- the FIXED attack positions (Yan, 2026-12-01, option 2: so each can be checked frame by frame in the real arena and authored one by one): a head slam lands on the SLAM SPOT nearest the player
        // (never nearer than the pole or the middle), a tail strip runs along the nearest of three ROWS (from the east/west) or COLUMNS (from the north/south). The "no unavoidable attack" test still
        // assumes the worst case (aimed exactly at the player), which a snapped attack never beats.
        public static readonly (float x, float y)[] SlamSpots =
        {
            (3.5f, 3f), (7f, 3f), (10.5f, 3f), (14f, 3f), (17.5f, 3f),
            (3.5f, 6.5f), (7f, 6.5f), (14f, 6.5f), (17.5f, 6.5f),                      // (the middle, 10.5 x 6.5, is the valve)
            (3.5f, 10f), (7f, 10f), (10.5f, 10f), (14f, 10f), (17.5f, 10f),
            (10.5f, 4.8f), (10.5f, 8.3f), (1.2f, 6.5f), (19.8f, 6.5f), (1.2f, 10.5f), (19.8f, 10.5f), (1.2f, 2.5f), (19.8f, 2.5f),      // beside the middle and along the rims, so nobody on the deck is far from a spot
        };
        public static readonly float[] TailRows = { 2.5f, 6.5f, 10.5f }, TailCols = { 3.5f, 10.5f, 17.5f };
        public static (float x, float y) SnapSlam(float x, float y)
        {
            (float x, float y) best = SlamSpots[0]; float bd = float.MaxValue;
            foreach (var s in SlamSpots) { float d = (s.x - x) * (s.x - x) + (s.y - y) * (s.y - y); if (d < bd) { bd = d; best = s; } }
            return best;
        }
        public static float SnapTo(float v, float[] lines) { float b = lines[0]; foreach (var l in lines) if (Math.Abs(l - v) < Math.Abs(b - v)) b = l; return b; }

        // ---- geometry
        public static bool Blocked(int x, int y, ISet<(int, int)> extra = null)
        {
            if (x < 0 || y < 0 || x >= CoreW || y >= CoreH) return true;                                  // off the core = the electrified ring
            foreach (var p in Poles) if (p.x == x && p.y == y) return true;
            foreach (var p in Middle) if (p.x == x && p.y == y) return true;
            return extra != null && extra.Contains((x, y));
        }

        /// <summary>Walking distance (tiles) from (sx, sy) to the nearest tile where isSafe is true, over free cement tiles (8 directions); infinity if none.</summary>
        public static float EscapeDistance(int sx, int sy, Func<int, int, bool> isSafe, ISet<(int, int)> blockedExtra = null)
        {
            var dist = new float[CoreW, CoreH]; for (int x = 0; x < CoreW; x++) for (int y = 0; y < CoreH; y++) dist[x, y] = float.PositiveInfinity;
            var open = new SortedSet<(float d, int x, int y)>(); dist[sx, sy] = 0; open.Add((0f, sx, sy));
            while (open.Count > 0)
            {
                var cur = open.Min; open.Remove(cur); if (cur.d > dist[cur.x, cur.y]) continue;
                if (isSafe(cur.x, cur.y)) return cur.d;
                for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue; int nx = cur.x + dx, ny = cur.y + dy;
                    if (Blocked(nx, ny, blockedExtra)) continue;
                    if (dx != 0 && dy != 0 && (Blocked(cur.x + dx, cur.y, blockedExtra) || Blocked(cur.x, cur.y + dy, blockedExtra))) continue;   // no cutting a blocked corner
                    float nd = cur.d + (dx != 0 && dy != 0 ? 1.4142f : 1f);
                    if (nd < dist[nx, ny]) { dist[nx, ny] = nd; open.Add((nd, nx, ny)); }
                }
            }
            return float.PositiveInfinity;
        }

        /// <summary>The path of a serpentine: y at column x (tile units), for a centre line and a phase.</summary>
        public static float SerpY(float x, float centre, float phase) => centre + SerpAmplitude * (float)Math.Sin(2.0 * Math.PI * (x + 2f) / SerpWavelength + phase);
        /// <summary>Distance from a point to the serpentine polyline (sampled).</summary>
        public static float DistToSerp(float px, float py, float centre, float phase)
        {
            float best = float.MaxValue;
            for (float x = -3f; x <= CoreW + 3f; x += 0.25f) { float y = SerpY(x, centre, phase), dx = px - x, dy = py - y; best = Math.Min(best, dx * dx + dy * dy); }
            return (float)Math.Sqrt(best);
        }
        public static HashSet<(int, int)> BandTiles(float centre, float phase)
        {
            var s = new HashSet<(int, int)>();
            for (int x = 0; x < CoreW; x++) for (int y = 0; y < CoreH; y++) if (DistToSerp(x + 0.5f, y + 0.5f, centre, phase) < BandHalf + PlayerRadius) s.Add((x, y));
            return s;
        }

        /// <summary>A throw: the nearest free cement tile to the deck's middle (never a hazard, a pole or the ring); null if none.</summary>
        public static (int, int)? ThrowLanding(ISet<(int, int)> hazards)
        {
            (int, int)? best = null; float bd = float.MaxValue;
            for (int x = 0; x < CoreW; x++) for (int y = 0; y < CoreH; y++)
            {
                if (Blocked(x, y, hazards)) continue; float d = (x - 10f) * (x - 10f) + (y - 6f) * (y - 6f); if (d < bd) { bd = d; best = (x, y); }
            }
            return best;
        }
    }

    /// <summary>The test: every attack against a player standing anywhere on the core.</summary>
    public static class EelDodge
    {
        public sealed class Result { public int Cases; public List<string> Fails = new List<string>(); public float WorstMargin = float.PositiveInfinity; public string WorstWhere = ""; }

        /// <summary>Random valid hazard layouts (the thrown juveniles): MaxHazards tiles, HazardApart tiles from each other, off the poles and the middle.</summary>
        public static List<HashSet<(int, int)>> HazardLayouts(int n, int seed)
        {
            var r = new Random(seed); var all = new List<HashSet<(int, int)>> { new HashSet<(int, int)>() };
            for (int i = 0; i < n; i++)
            {
                var h = new HashSet<(int, int)>(); int tries = 0;
                while (h.Count < EelFightSpec.MaxHazards && tries++ < 400)
                {
                    int x = r.Next(EelFightSpec.CoreW), y = r.Next(EelFightSpec.CoreH); if (EelFightSpec.Blocked(x, y)) continue;
                    bool ok = true; foreach (var o in h) if ((o.Item1 - x) * (o.Item1 - x) + (o.Item2 - y) * (o.Item2 - y) < EelFightSpec.HazardApart * EelFightSpec.HazardApart) { ok = false; break; }
                    foreach (var p in EelFightSpec.Poles) if ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y) < 4) ok = false;     // a hazard never lands within 2 tiles of a pole
                    if (ok) h.Add((x, y));
                }
                all.Add(h);
            }
            return all;
        }

        static void Note(Result res, float margin, string where) { if (margin < res.WorstMargin) { res.WorstMargin = margin; res.WorstWhere = where; } }

        /// <summary>Each case: from a start tile, the walking distance to a safe tile must be at most speed x (telegraph - reaction); the margin is the spare distance in tiles.</summary>
        public static Result Run(int layouts = 60, int seed = 11)
        {
            var res = new Result(); float v = EelFightSpec.PlayerSpeed, rt = EelFightSpec.Reaction;
            foreach (var haz in HazardLayouts(layouts, seed))
            {
                // the landing of a throw must exist, and the free cement must stay in one piece
                res.Cases++; if (EelFightSpec.ThrowLanding(haz) == null) res.Fails.Add("no landing tile for a throw");
                for (int sx = 0; sx < EelFightSpec.CoreW; sx++) for (int sy = 0; sy < EelFightSpec.CoreH; sy++)
                {
                    if (EelFightSpec.Blocked(sx, sy, haz)) continue;
                    for (int phase = 2; phase <= 4; phase++)
                    {
                        // head slam aimed at the start tile
                        float need = EelFightSpec.EscapeDistance(sx, sy, (x, y) => (x - sx) * (x - sx) + (y - sy) * (y - sy) >= (EelFightSpec.HeadRadius + EelFightSpec.PlayerRadius) * (EelFightSpec.HeadRadius + EelFightSpec.PlayerRadius), haz);
                        float have = v * (EelFightSpec.HeadTelegraph(phase) - rt); res.Cases++; Note(res, have - need, $"head slam, phase {phase}, from {sx},{sy}");
                        if (need > have) res.Fails.Add($"head slam phase {phase}: from {sx},{sy} needs {need:0.0} tiles, has {have:0.0}");
                        // tail slam through the start tile's row or column, entering from each side
                        for (int side = 0; side < 4; side++)
                        {
                            bool horiz = side < 2; int dirSign = side % 2 == 0 ? 1 : -1;   // 0: from west, 1: from east, 2: from north, 3: from south
                            Func<int, int, bool> safe = (x, y) =>
                            {
                                float perp = horiz ? Math.Abs(y - sy) : Math.Abs(x - sx); if (perp >= EelFightSpec.TailHalfWidth + EelFightSpec.PlayerRadius) return true;
                                float along = horiz ? (side == 0 ? x + 0.5f : EelFightSpec.CoreW - x - 0.5f) : (side == 2 ? y + 0.5f : EelFightSpec.CoreH - y - 0.5f);
                                return along > EelFightSpec.TailLength + EelFightSpec.PlayerRadius;
                            };
                            float n2 = EelFightSpec.EscapeDistance(sx, sy, safe, haz), h2 = v * (EelFightSpec.TailTelegraph(phase) - rt); res.Cases++; Note(res, h2 - n2, $"tail slam, phase {phase}, side {side}, from {sx},{sy}");
                            if (n2 > h2) res.Fails.Add($"tail slam phase {phase} side {side}: from {sx},{sy} needs {n2:0.0}, has {h2:0.0}");
                        }
                    }
                }
                // serpentines: every centre and phase; from every start tile
                foreach (var c in EelFightSpec.SerpCentres) foreach (var ph in EelFightSpec.SerpPhases)
                {
                    var band = EelFightSpec.BandTiles(c, ph);
                    for (int phase = 3; phase <= 4; phase++)
                    {
                        float have = v * (EelFightSpec.SerpTelegraph(phase) - rt);
                        for (int sx = 0; sx < EelFightSpec.CoreW; sx++) for (int sy = 0; sy < EelFightSpec.CoreH; sy++)
                        {
                            if (EelFightSpec.Blocked(sx, sy, haz)) continue;
                            float need = EelFightSpec.EscapeDistance(sx, sy, (x, y) => !band.Contains((x, y)), haz); res.Cases++; Note(res, have - need, $"serpentine c{c} p{ph:0.0}, phase {phase}, from {sx},{sy}");
                            if (need > have) res.Fails.Add($"serpentine centre {c} phase {ph:0.0} (fight phase {phase}): from {sx},{sy} needs {need:0.0}, has {have:0.0}");
                        }
                    }
                    // the double: one after the other, so the second band is a plain serpentine with its own (shorter) warning, from anywhere
                    {
                        float have2 = v * (EelFightSpec.SerpTelegraph2 - rt);
                        for (int sx = 0; sx < EelFightSpec.CoreW; sx++) for (int sy = 0; sy < EelFightSpec.CoreH; sy++)
                        {
                            if (EelFightSpec.Blocked(sx, sy, haz)) continue;
                            float need = EelFightSpec.EscapeDistance(sx, sy, (x, y) => !band.Contains((x, y)), haz); res.Cases++; Note(res, have2 - need, $"double serpentine second run c{c} p{ph:0.0}, from {sx},{sy}");
                            if (need > have2) res.Fails.Add($"double serpentine second run (centre {c} phase {ph:0.0}): from {sx},{sy} needs {need:0.0}, has {have2:0.0}");
                        }
                    }
                }
            }
            return res;
        }
    }
}
