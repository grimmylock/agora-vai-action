// 2027-01-01 (Yan: "the bullet hell sprite thingy doesn't work, it doesn't fit the game anymore"; his plan: the brain throws the lab's own equipment): the rules of one thrown thing. STEP 1 of the plan: a single beaker, to look at before the rest is built. Off unless the Testing Ground turns it on.
// It stands on the lab table, shakes, lifts, is thrown at where somebody stood, breaks, lies there, rattles, is dragged back to the vat low and fast, circles it, and is thrown again as the same lump of splinters. Nothing is made or used up. The host decides; seven bytes a piece go to a friend (NetWorld.WriteBrain).
// No physics engine: where a piece is follows from its state and how long it has been in it, so every screen agrees. Hurts only low and fast (Thrown, Return); high, slow or lying it is harmless.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class BrainGear
    {
        public enum St : byte { Home, Shake, Lift, Thrown, Lying, Rattle, Return, Circle }
        public sealed class Piece { public St State; public bool Broken, Struck; public float X, Y, High, Age, Dx, Dy, Fx, Fy, Fh, Far, HomeX, HomeY; public float NetX, NetY, NetHigh; }
        public static bool On; public static readonly List<Piece> All = new List<Piece>();
        public const float ShakeFor = 0.6f, LiftFor = 0.75f, LieFor = 2.4f, RattleFor = 0.8f, CircleFor = 1.5f, TableTop = 0.64f, Hover = 1.5f, Low = 0.24f, LowFrom = 0.9f, CircleR = 2.1f, Keep = 2f, ReturnSpeed = 5f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Boot() { On = false; All.Clear(); }
        public static void Reset() => All.Clear();
        static void Go(Piece p, St s) { p.State = s; p.Age = 0f; p.Fx = p.X; p.Fy = p.Y; p.Fh = p.High; p.Struck = false; }
        /// <summary>The same numbers a friend gets: a 32nd of a tile.</summary>
        public static float Q(float v) => Mathf.Round(v * 32f) / 32f;
        static bool Stops(float x, float y) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y)); return t == null || t.Type == TileType.Solid || t.Type == TileType.HardCover || t.Type == TileType.Door || BrainBoss.CoverHp(t.Look) > 0; }

        public static void Tick(BrainBoss.Fight f, float dt, List<Player> players)
        {
            if (!On || f == null) { if (All.Count > 0) All.Clear(); return; } if (Net.Client) { Follow(dt); return; }
            if (All.Count == 0) { var (hx, hy) = Table(f); if (hx < 0f) return; All.Add(new Piece { X = hx, Y = hy, HomeX = hx, HomeY = hy, High = TableTop }); } var (cx, cy) = BrainBoss.Center(f); cy += 1f;
            for (int i = 0; i < All.Count; i++)
            {
                var p = All[i]; p.Age += dt; if (f.Drained && p.State != St.Lying && p.State != St.Home) { Land(p); continue; } switch (p.State)
                {
                    case St.Home: if (f.Started && !f.Drained && players.Count > 0 && p.Age > 1.6f) Go(p, St.Shake); break;
                    case St.Shake: if (p.Age >= ShakeFor) Go(p, St.Lift); break;
                    case St.Lift: { float u = LiveGaunt.Ease(p.Age / LiftFor); p.High = Mathf.Lerp(p.Fh, Hover, u); if (p.Age >= LiftFor + 0.25f) Throw(p, players); break; }
                    case St.Thrown: { float go = p.Age * BrainBoss.BoltSpeed * 1.25f, was = Mathf.Sqrt((p.X - p.Fx) * (p.X - p.Fx) + (p.Y - p.Fy) * (p.Y - p.Fy)); p.X = p.Fx + p.Dx * go; p.Y = p.Fy + p.Dy * go; p.High = Low + (p.Fh - Low) * Mathf.Pow(1f - Mathf.Clamp01(go / Mathf.Max(1.5f, p.Far * 0.6f)), 2f); if (Hit(p, players, BrainBoss.BoltDamage) || go >= p.Far || was > 0.6f && Stops(p.X, p.Y)) Land(p); break; }
                    case St.Lying: if (p.Age >= LieFor && !f.Drained && !Near(p, players, Keep)) Go(p, St.Rattle); break;
                    case St.Rattle: if (p.Age >= RattleFor) Go(p, St.Return); break;
                    case St.Return: { float dx = cx - p.X, dy = cy - p.Y, d = Mathf.Sqrt(dx * dx + dy * dy), v = ReturnSpeed * Mathf.Clamp01(0.25f + p.Age * 2f); p.X += dx / Mathf.Max(0.01f, d) * v * dt; p.Y += dy / Mathf.Max(0.01f, d) * v * dt; p.High = Mathf.MoveTowards(p.High, Low, dt * 1.5f); Hit(p, players, BrainBoss.ShardDamage); if (d <= CircleR) Go(p, St.Circle); break; }
                    case St.Circle: { float a = Mathf.Atan2(p.Fy - cy, p.Fx - cx) + p.Age * 2.4f; p.X = cx + Mathf.Cos(a) * CircleR; p.Y = cy + Mathf.Sin(a) * CircleR * 0.8f; p.High = Mathf.Lerp(p.Fh, Hover, LiveGaunt.Ease(p.Age / 0.8f)); if (p.Age >= CircleFor) Throw(p, players); break; }
                }
            }
        }
        static void Throw(Piece p, List<Player> players)
        {
            Player to = null; float best = 1e9f; for (int i = 0; i < players.Count; i++) { var (px, py) = Ballistics.Pos(players[i]); float d = (px - p.X) * (px - p.X) + (py - p.Y) * (py - p.Y); if (d < best) { best = d; to = players[i]; } } if (to == null) return; var (tx, ty) = Ballistics.Pos(to); best = Mathf.Max(0.3f, Mathf.Sqrt(best)); p.Dx = (tx - p.X) / best; p.Dy = (ty - p.Y) / best; p.Far = best + 0.5f; Go(p, St.Thrown);
        }
        static bool Near(Piece p, List<Player> players, float r) { for (int i = 0; i < players.Count; i++) { var (x, y) = Ballistics.Pos(players[i]); if ((x - p.X) * (x - p.X) + (y - p.Y) * (y - p.Y) < r * r) return true; } return false; }
        /// <summary>Strikes whoever stands in its way, once a flight.</summary>
        static bool Hit(Piece p, List<Player> players, int damage) { if (p.High > LowFrom || p.Struck) return false; for (int i = 0; i < players.Count; i++) { var (x, y) = Ballistics.Pos(players[i]); const float r = BrainBoss.OrbRadius + 0.3f; if ((x - p.X) * (x - p.X) + (y - p.Y) * (y - p.Y) > r * r || Rt.Untouchable(players[i])) continue; p.Struck = true; BrainBoss.Hurt(players[i], damage, p.Broken ? "Flying glass cuts you" : "A beaker smashes into you"); return true; } return false; }
        /// <summary>Down, in pieces, on a tile one can walk on (a step back from what stopped it).</summary>
        static void Land(Piece p) { for (int k = 0; k < 8 && Stops(p.X, p.Y); k++) { p.X -= p.Dx * 0.25f; p.Y -= p.Dy * 0.25f; } p.X = Q(p.X); p.Y = Q(p.Y); p.High = 0f; p.Broken = true; Go(p, St.Lying); }
        /// <summary>The lab table nearest to the vat on its west side; (-1, -1) when none is left.</summary>
        static (float x, float y) Table(BrainBoss.Fight f) { float best = 1e9f, bx = -1f, by = -1f; for (int y = f.HomeY - 8; y <= f.HomeY + 8; y++) for (int x = f.HomeX - 11; x < f.HomeX; x++) { var t = TerrainMap.GetTile(x, y); if (t == null || t.Look != "labtable") continue; float d = (x - f.HomeX) * (x - f.HomeX) + (y - f.HomeY) * (y - f.HomeY); if (d < best) { best = d; bx = x + 0.72f; by = y + 0.62f; } } return (bx, by); }

        // ---- a friend's machine: it draws what it is told and glides between two packets ----
        static void Follow(float dt) { float u = 1f - Mathf.Exp(-dt / 0.05f); for (int i = 0; i < All.Count; i++) { var p = All[i]; p.Age += dt; if (p.State == St.Lying || p.State == St.Rattle || (p.NetX - p.X) * (p.NetX - p.X) + (p.NetY - p.Y) * (p.NetY - p.Y) > 4f) { p.X = p.NetX; p.Y = p.NetY; p.High = p.NetHigh; continue; } p.X += (p.NetX - p.X) * u; p.Y += (p.NetY - p.Y) * u; p.High += (p.NetHigh - p.High) * u; } }
        public static void Write(System.IO.BinaryWriter w) { w.Write((byte)(On ? All.Count : 0)); if (!On) return; for (int i = 0; i < All.Count; i++) { var p = All[i]; w.Write((byte)((int)p.State | (p.Broken ? 128 : 0))); w.Write((short)Mathf.RoundToInt(p.X * 32f)); w.Write((short)Mathf.RoundToInt(p.Y * 32f)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(p.High * 64f), 0, 255)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(p.Age * 50f), 0, 255)); } }
        public struct In { public St State; public bool Broken; public float X, Y, High, Age; }
        public static List<In> Read(System.IO.BinaryReader r) { int n = r.ReadByte(); var l = new List<In>(n); for (int i = 0; i < n; i++) { int s = r.ReadByte(); l.Add(new In { State = (St)(s & 127), Broken = s > 127, X = r.ReadInt16() / 32f, Y = r.ReadInt16() / 32f, High = r.ReadByte() / 64f, Age = r.ReadByte() / 50f }); } return l; }
        public static void Apply(List<In> l) { On = l.Count > 0; while (All.Count > l.Count) All.RemoveAt(All.Count - 1); for (int i = 0; i < l.Count; i++) { var q = l[i]; bool first = i >= All.Count; if (first) All.Add(new Piece()); var p = All[i]; p.State = q.State; p.Broken = q.Broken; p.NetX = q.X; p.NetY = q.Y; p.NetHigh = q.High; if (q.Age < 5f || p.Age < 5f) p.Age = q.Age; if (first) { p.X = q.X; p.Y = q.Y; p.High = q.High; } } }
    }
}
