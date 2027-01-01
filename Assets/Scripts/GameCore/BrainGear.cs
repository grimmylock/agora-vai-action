// 2027-01-01 (Yan: "the bullet hell sprite thingy doesn't work, it doesn't fit the game anymore"; his plan: the brain throws the lab's own equipment; "Build the 16 pieces"): the rules of the thrown things. STEP 2 of the plan: 16 pieces (6 beakers, 5 flasks, 5 steel canisters), the ring and the return. The other attacks still shoot what they did. Off unless the Testing Ground turns it on.
// They stand on the lab tables round the vat. For a ring they shake, lift and travel to it high and slowly (harmless: that is the wind-up), circle it on even places and burst outward, low and fast. Glass breaks where it ends, steel bounces; there it lies. When half of them lie on the floor the next attack is the return: they shake, and are dragged back to the vat low and fast, over cover,
// circle it, and are the next ring. Nothing is made or used up: always 16, a broken one is one piece still. The host decides; seven bytes a piece go to a friend (NetWorld.WriteBrain).
// No physics engine: where a piece is follows from its state and how long it has been in it, so every screen agrees. Hurts only low and fast (Thrown, Return); high, slow or lying it is harmless.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class BrainGear
    {
        public enum St : byte { Home, Shake, Lift, Thrown, Lying, Rattle, Return, Circle, Gather }
        public sealed class Piece { public St State; public bool Broken, Struck, Called; public int No, Slot; public float X, Y, High, Age, Dx, Dy, Fx, Fy, Fh, Far, Speed; public float NetX, NetY, NetHigh; }
        public static bool On; public static readonly List<Piece> All = new List<Piece>();
        public const int Count = 16; public const float ShakeFor = 0.6f, LiftFor = 0.45f, GatherFor = 1.3f, RattleFor = 0.8f, TableTop = 0.64f, Hover = 1.5f, Low = 0.24f, LowFrom = 0.9f, CircleR = 2.3f, CircleTurn = 1.5f, Keep = 2f, ReturnSpeed = 5f;
        static float _turn; static int _slots;
        /// <summary>Which thing it is (0 beaker, 1 flask, 2 canister) and the colour of what is in it: both follow from its number, so nobody has to be told.</summary>
        public static int KindOf(int no) => no % 3; public static int LookOf(int no) => no / 3 % 3; public static bool Breaks(int no) => KindOf(no) != 2;
        static readonly string[] Words = { "A beaker smashes into you", "A flask smashes into you", "A steel canister slams into you" };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Boot() { On = false; Reset(); }
        public static void Reset() { All.Clear(); _turn = 0f; _slots = 0; }
        static void Go(Piece p, St s) { p.State = s; p.Age = 0f; p.Fx = p.X; p.Fy = p.Y; p.Fh = p.High; p.Struck = false; }
        /// <summary>The same numbers a friend gets: a 32nd of a tile.</summary>
        public static float Q(float v) => Mathf.Round(v * 32f) / 32f;
        static bool Stops(float x, float y) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y)); return t == null || t.Type == TileType.Solid || t.Type == TileType.HardCover || t.Type == TileType.Door || BrainBoss.CoverHp(t.Look) > 0; }

        public static void Tick(BrainBoss.Fight f, float dt, List<Player> players)
        {
            if (!On || f == null) { if (All.Count > 0) Reset(); return; } if (Net.Client) { Follow(dt); return; }
            if (All.Count == 0) Lay(f); var (cx, cy) = BrainBoss.Center(f); cy += 1f; _turn += CircleTurn * dt;
            for (int i = 0; i < All.Count; i++)
            {
                var p = All[i]; p.Age += dt; if (f.Drained && p.State != St.Lying && p.State != St.Home) { Land(p); continue; } switch (p.State)
                {
                    case St.Home: if (!Table(p.X, p.Y)) Land(p); break;          // its table was torn from under it
                    case St.Shake: if (p.Age >= ShakeFor) Go(p, St.Lift); break;
                    case St.Lift: p.High = Mathf.Lerp(p.Fh, Hover, LiveGaunt.Ease(p.Age / LiftFor)); if (p.Age >= LiftFor) Go(p, St.Gather); break;
                    case St.Gather: { var (x, y) = Place(p, cx, cy); float u = LiveGaunt.Ease(p.Age / GatherFor), was = LiveGaunt.Ease((p.Age - dt) / GatherFor), k = Mathf.Min(0.2f, (u - was) / Mathf.Max(0.001f, 1f - was)); float gx = (x - p.X) * k, gy = (y - p.Y) * k, g = Mathf.Sqrt(gx * gx + gy * gy), most = 11f * dt; if (g > most) { gx *= most / g; gy *= most / g; } p.X += gx; p.Y += gy; p.High = Mathf.Lerp(p.Fh, Hover, u); if (p.Age >= GatherFor) Go(p, St.Circle); break; }
                    case St.Circle: { float ox = p.X - cx, oy = (p.Y - cy) / 0.8f, far = Mathf.Lerp(CircleR, Mathf.Sqrt(ox * ox + oy * oy), Mathf.Exp(-dt * 6f)), a = Mathf.Atan2(oy, ox) + CircleTurn * dt, to = Mathf.DeltaAngle(a * Mathf.Rad2Deg, Angle(p) * Mathf.Rad2Deg) * Mathf.Deg2Rad; a += Mathf.Clamp(to, -3.2f * dt, 3.2f * dt); p.X = cx + Mathf.Cos(a) * far; p.Y = cy + Mathf.Sin(a) * far * 0.8f; p.High = Mathf.Lerp(p.Fh, Hover, LiveGaunt.Ease(p.Age / 0.7f)); break; }
                    case St.Thrown: { float go = p.Age * p.Speed; p.X = p.Fx + p.Dx * go; p.Y = p.Fy + p.Dy * go; p.High = Low + (p.Fh - Low) * Mathf.Pow(1f - Mathf.Clamp01(go / 1.5f), 2f); if (Hit(p, players) || go >= p.Far || go > 0.6f && Stops(p.X, p.Y)) Land(p); break; }
                    case St.Lying: if (p.Called && p.Age > 0.6f) { p.Called = false; if (!Near(p, players, Keep)) Go(p, St.Rattle); } break;
                    case St.Rattle: if (p.Age >= RattleFor) { p.Slot = _slots++; Go(p, St.Return); } break;
                    case St.Return: { float dx = cx - p.X, dy = cy - p.Y, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)), v = ReturnSpeed * Mathf.Clamp01(0.25f + p.Age * 2f); dx /= d; dy /= d; bool over = d > CircleR + 0.6f && (Stops(p.X + dx * 0.7f, p.Y + dy * 0.7f) || Stops(p.X, p.Y)); p.High = Mathf.MoveTowards(p.High, over ? 1.15f : Low, dt * (over ? 7f : 3.5f)); p.X += dx * v * dt; p.Y += dy * v * dt; Hit(p, players); if (d <= CircleR) Go(p, St.Circle); break; }          // (over a table or a crate it is too high to hurt: cover covers)
                }
            }
        }
        // ---- what the fight asks for ----
        /// <summary>The wind-up of a ring: as many as it wants come to the vat, those on the tables first, then from the floor. How long that takes.</summary>
        public static float Call(int want, List<Player> players)
        {
            int n = 0; bool far = false; _slots = 0; for (int pass = 0; pass < 3 && n < want; pass++) for (int i = 0; i < All.Count && n < want; i++)
            {
                var p = All[i]; bool comes = p.State == St.Shake || p.State == St.Lift || p.State == St.Gather; if (pass == 0 ? p.State != St.Circle && !comes : pass == 1 ? p.State != St.Home : p.State != St.Lying || p.Age < 0.6f || Near(p, players, 1f)) continue; p.Slot = n++; if (pass == 0) { far |= comes; continue; } far = true; if (pass == 1) Go(p, St.Shake); else Go(p, St.Gather);
            }
            _slots = Mathf.Max(1, n); return n == 0 ? 0.65f : far ? ShakeFor + LiftFor + GatherFor + 0.25f : 0.9f;
        }
        /// <summary>The ring: those at the vat fly outward, each from its own place. half: of half, every second one goes now, the rest with the next call.</summary>
        public static int Burst(float cx, float cy, float speed, bool half)
        {
            int n = 0, k = 0; for (int i = 0; i < All.Count; i++) { var p = All[i]; if (p.State != St.Circle || half && k++ % 2 == 1) continue; float dx = p.X - cx, dy = (p.Y - cy) / 0.8f, d = Mathf.Max(0.05f, Mathf.Sqrt(dx * dx + dy * dy)); p.Dx = dx / d; p.Dy = dy / d; p.Speed = speed; p.Far = 8f + p.No * 7 % 5 * 0.6f; Go(p, St.Thrown); n++; } return n;
        }
        /// <summary>Do so many lie about that they must come back first? (Half of all; one beside a player stays where it is.)</summary>
        public static bool Litter(List<Player> players) { int n = 0; for (int i = 0; i < All.Count; i++) if (All[i].State == St.Lying && All[i].Age > 0.6f && !Near(All[i], players, Keep)) n++; return n * 2 >= All.Count && n > 0; }
        /// <summary>The return: whatever lies about comes back to the vat.</summary>
        public static void Recall() { _slots = 0; for (int i = 0; i < All.Count; i++) if (All[i].State == St.Circle || All[i].State == St.Gather) All[i].Slot = _slots++; for (int i = 0; i < All.Count; i++) if (All[i].State == St.Lying) All[i].Called = true; }
        public static bool Busy() { for (int i = 0; i < All.Count; i++) if (All[i].State == St.Rattle || All[i].State == St.Return || All[i].State == St.Thrown && All[i].Age < 0.8f) return true; return false; }

        static float Angle(Piece p) => _turn + p.Slot * 6.2832f / Mathf.Max(1, _slots);
        static (float x, float y) Place(Piece p, float cx, float cy) { float a = Angle(p); return (cx + Mathf.Cos(a) * CircleR, cy + Mathf.Sin(a) * CircleR * 0.8f); }
        static bool Near(Piece p, List<Player> players, float r) { for (int i = 0; i < players.Count; i++) { var (x, y) = Ballistics.Pos(players[i]); if ((x - p.X) * (x - p.X) + (y - p.Y) * (y - p.Y) < r * r) return true; } return false; }
        /// <summary>Strikes whoever stands in its way, once a flight.</summary>
        static bool Hit(Piece p, List<Player> players)
        {
            if (p.High > LowFrom || p.Struck) return false; for (int i = 0; i < players.Count; i++) { var (x, y) = Ballistics.Pos(players[i]); const float r = BrainBoss.OrbRadius + 0.3f; if ((x - p.X) * (x - p.X) + (y - p.Y) * (y - p.Y) > r * r || Rt.Untouchable(players[i])) continue; p.Struck = true; BrainBoss.Hurt(players[i], BrainBoss.OrbDamage, p.Broken ? "Flying glass cuts you" : Words[KindOf(p.No)]); return true; } return false;
        }
        /// <summary>Down on a tile one can walk on (a step back from what stopped it); glass in pieces.</summary>
        static void Land(Piece p)
        {
            for (int k = 0; k < 8 && Stops(p.X, p.Y) && (p.Dx != 0f || p.Dy != 0f); k++) { p.X -= p.Dx * 0.25f; p.Y -= p.Dy * 0.25f; } if (Stops(p.X, p.Y)) { var (ix, iy) = TerrainMap.FindNearestEnterable(Mathf.FloorToInt(p.X), Mathf.FloorToInt(p.Y)); p.X = ix + 0.5f; p.Y = iy + 0.5f; } p.X = Q(p.X); p.Y = Q(p.Y); p.High = 0f; p.Called = false; if (Breaks(p.No)) p.Broken = true; Go(p, St.Lying);
        }
        static bool Table(float x, float y) => TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y))?.Look == "labtable";
        /// <summary>At the start two stand on each lab table, the nearest tables to the vat first.</summary>
        static void Lay(BrainBoss.Fight f)
        {
            int last = -1; float lastAt = -1f; while (All.Count < Count)
            {
                float best = 1e9f; int at = -1; for (int y = f.HomeY - 8; y <= f.HomeY + 8; y++) for (int x = f.HomeX - 12; x <= f.HomeX + 12; x++) { if (!Table(x, y)) continue; int id = y * TerrainMap.Width + x; float d = (x - f.HomeX) * (x - f.HomeX) + (y - f.HomeY) * (y - f.HomeY); if (d < lastAt || d == lastAt && id <= last || d >= best) continue; best = d; at = id; }
                if (at < 0) return; last = at; lastAt = best; for (int k = 0; k < 2 && All.Count < Count; k++) All.Add(new Piece { No = All.Count, X = at % TerrainMap.Width + (k == 0 ? 0.26f : 0.74f), Y = at / TerrainMap.Width + 0.62f, High = TableTop });
            }
        }

        // ---- a friend's machine: it draws what it is told and glides between two packets ----
        static void Follow(float dt) { float u = 1f - Mathf.Exp(-dt / 0.05f); for (int i = 0; i < All.Count; i++) { var p = All[i]; p.Age += dt; if (p.State == St.Lying || p.State == St.Rattle || (p.NetX - p.X) * (p.NetX - p.X) + (p.NetY - p.Y) * (p.NetY - p.Y) > 4f) { p.X = p.NetX; p.Y = p.NetY; p.High = p.NetHigh; continue; } p.X += (p.NetX - p.X) * u; p.Y += (p.NetY - p.Y) * u; p.High += (p.NetHigh - p.High) * u; } }
        public static void Write(System.IO.BinaryWriter w) { w.Write((byte)(On ? All.Count : 0)); if (!On) return; for (int i = 0; i < All.Count; i++) { var p = All[i]; w.Write((byte)((int)p.State | (p.Broken ? 128 : 0))); w.Write((short)Mathf.RoundToInt(p.X * 32f)); w.Write((short)Mathf.RoundToInt(p.Y * 32f)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(p.High * 64f), 0, 255)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(p.Age * 50f), 0, 255)); } }
        public struct In { public St State; public bool Broken; public float X, Y, High, Age; }
        public static List<In> Read(System.IO.BinaryReader r) { int n = r.ReadByte(); var l = new List<In>(n); for (int i = 0; i < n; i++) { int s = r.ReadByte(); l.Add(new In { State = (St)(s & 127), Broken = s > 127, X = r.ReadInt16() / 32f, Y = r.ReadInt16() / 32f, High = r.ReadByte() / 64f, Age = r.ReadByte() / 50f }); } return l; }
        public static void Apply(List<In> l) { On = l.Count > 0; while (All.Count > l.Count) All.RemoveAt(All.Count - 1); for (int i = 0; i < l.Count; i++) { var q = l[i]; bool first = i >= All.Count; if (first) All.Add(new Piece { No = i }); var p = All[i]; p.State = q.State; p.Broken = q.Broken; p.NetX = q.X; p.NetY = q.Y; p.NetHigh = q.High; if (q.Age < 5f || p.Age < 5f) p.Age = q.Age; if (first) { p.X = q.X; p.Y = q.Y; p.High = q.High; } } }
    }
}
