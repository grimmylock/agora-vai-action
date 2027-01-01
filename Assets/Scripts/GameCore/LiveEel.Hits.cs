// 2026-12-31 (Yan: "hits must follow the drawn body in every pose, including the build-up and the thrash"): where the live eel can be hit is where he is drawn, piece by piece, on the machine that decides (the host poses him too). Read by Ballistics.Trace (rounds), Rt.UnitUnder (the crosshair) and Melee.
// A piece of him is a disc in the picture: its middle over a place on the floor (tiles, y down) and `high` tiles above it. A round is drawn at its place on the floor + half a tile (the feet line) - its height; the two are compared there.
using UnityEngine;

namespace GameCore
{
    public static partial class LiveEel
    {
        /// <summary>Is this the live eel, drawn now?</summary>
        internal static bool Hits(ICombatant u) => On && Owns && EelArena.Is(u);
        const float Skin_ = 0.92f;
        static bool Bare(int i) => Dry(i) && Sp[i].z > -0.5f * Thick(i * Piece);
        /// <summary>Piece i (-1: the head): its place on the floor, how high its middle is drawn, how thick it is. False: under water.</summary>
        static bool PieceAt(int i, out float x, out float y, out float high, out float r)
        {
            if (i < 0) { var q = _h - _d * 1.7f; x = Mx(q); y = My(q); high = Mathf.Max(0f, q.z) * Cos; r = 1.05f; return _h.z > -0.4f; }
            var p = Sp[i]; x = Mx(p); y = My(p); high = Mathf.Max(0f, p.z) * Cos; r = Thick(i * Piece) * Skin_; return Bare(i);
        }
        /// <summary>The crosshair at (ax, ay): is it on him, and on the floor under which part of him?</summary>
        internal static bool Aimed(float ax, float ay, out float fx, out float fy, out float high)
        {
            fx = fy = high = 0f; float bd = 1e9f; bool on = false; for (int i = -1; i < K; i += i < 0 ? 1 : 2) { if (!PieceAt(i, out float x, out float y, out float z, out float r)) continue; float dx = ax - x, dy = ay - (y - z), d = dx * dx + dy * dy; if (d > r * r || d >= bd) continue; bd = d; on = true; fx = x; fy = y; high = y + Ballistics.FeetBelow - ay; } return on;
        }
        /// <summary>A round from (x0, y0) along (dx, dy) at height h: where it first meets him.</summary>
        internal static bool Struck(float x0, float y0, float dx, float dy, float range, float h, float behind, float pad, out float at, out float side)
        {
            at = 1e9f; side = 0f; float sy = y0 + Ballistics.FeetBelow - h; for (int i = -1; i < K; i++) { if (!PieceAt(i, out float x, out float y, out float z, out float r)) continue; float rx = x - x0, ry = y - z - sy, t = rx * dx + ry * dy; if (t <= behind && behind < 0f && rx * rx + ry * ry < r * r) t = 0.001f;          // (already inside him: a round that climbs jumps a little between two steps and must not slip past)
                if (t <= behind || t > range + 0.0001f || t >= at) continue; float s = rx * dy - ry * dx; if (Mathf.Abs(s) > r + pad) continue; at = t; side = s; } return at < 1e8f;
        }
        // for the checks: a piece, the tail's tip, how far a place in the picture is from him
        internal static bool PieceOf(int i, out float x, out float y, out float high, out float r) => PieceAt(i, out x, out y, out high, out r);
        internal static (float x, float y, bool up) TailOf() => (_tip.x, -_tip.y * Sin - _tip.z * Cos, _tailUp > 0.5f);
        /// <summary>Loose bits: places where his body stops short on the deck with a cut end (a piece that is drawn beside one that is not, neither at the water nor at his nose or the tip of his tail), and a neck without its head.</summary>
        internal static int Cut_() { int n = 0; for (int i = 0; i < K - 1; i++) { bool a = Dry(i), b = Dry(i + 1); if (a == b) continue; int gone = a ? i + 1 : i, seen = a ? i : i + 1; if (!Water(Sp[gone].x, -Sp[gone].y * Sin) && !(_pipe && Sp[gone].y > 11f) && Sp[seen].z + Thick(seen * Piece) > -0.4f) n++; } if (Dry(0) && !Skull.Shows) n++; for (int i = 0; i < K - 1; i++) if (Dry(i) && Dry(i + 1) && (Sp[i + 1] - Sp[i]).Length > 0.8f) n++; return n; }
        /// <summary>The sharpest visible bend (radians a piece) and where: a body this thick folds from about 0.35.</summary>
        internal static (float bend, int at) Kink() { float worst = 0f; int at = -1; for (int i = 1; i < K - 2; i++) { if (!Dry(i) || !Dry(i + 1) || Sp[i].z + Thick(i * Piece) < 0f || i >= K - 8) continue; float b = Mathf.Acos(Mathf.Clamp(Tan[i].Dot(Tan[i + 1]), -1f, 1f)) * Mathf.Min(1f, Thick(i * Piece)); if (b > worst) { worst = b; at = i; } } return (worst, at); }
        internal static string CutSay() { string o = ""; if (Kink().bend > 0.6f) { int at = Kink().at; for (int i = Mathf.Max(0, at - 5); i <= Mathf.Min(K - 1, at + 5); i++) o += $" ({Sp[i].x:0.0},{Sp[i].y:0.0},{Sp[i].z:0.0})"; } for (int i = 0; i < K - 1; i++) { bool a = Dry(i), b = Dry(i + 1); int gone = a ? i + 1 : i; if (a != b && !Water(Sp[gone].x, -Sp[gone].y * Sin) && !(_pipe && Sp[gone].y > 11f)) o += $" {i}:{Sp[gone].x:0.0},{-Sp[gone].y * Sin:0.0},{Sp[gone].z:0.00}"; if (a && b && (Sp[i + 1] - Sp[i]).Length > 0.8f) o += " gap" + i; } return o + $" neck {_neckN} tail {_tailN} up {_tailUp:0.0} under {_under} skull {Skull.Shows}"; }
        internal static float Clear(float ax, float ay) { float bd = 99f; for (int i = -1; i < K; i++) if (PieceAt(i, out float x, out float y, out float z, out float r)) bd = Mathf.Min(bd, Mathf.Sqrt((ax - x) * (ax - x) + (ay - y + z) * (ay - y + z)) - r); return bd; }
        /// <summary>How far the drawn neck strays sideways from the lane that is marked and hurts, over the deck, in tiles (for the checks).</summary>
        internal static bool OffLaneNow(out float worst) { worst = 0f; var dk = EelArena.Deck; if (dk == null || !dk.Lane(dk.Now, out float x, out float y)) return false; for (int i = 0; i < _neckN; i++) { var p = Sp[i]; float px = p.x, py = -p.y * Sin; if (Water(px, py)) continue; worst = Mathf.Max(worst, Hazards.SegDist(px, py, dk.HomeX, dk.HomeYNow, x, y)); } return true; }
        /// <summary>The nearest place of him a blade can reach from (px, py): the parts low enough over the floor.</summary>
        internal static (float x, float y) Near(float px, float py)
        {
            float bd = 1e9f, bx = -999f, by = -999f; for (int i = -1; i < K; i++) { if (!PieceAt(i, out float x, out float y, out float z, out float r) || z - r > 1.2f) continue; float dx = x - px, dy = y - py, d = Mathf.Sqrt(dx * dx + dy * dy), give = Mathf.Min(r * 0.8f, Mathf.Max(0f, d - 0.1f)); if (d - give >= bd) continue; bd = d - give; float k = give / Mathf.Max(0.01f, d); bx = x - dx * k; by = y - dy * k; } return (bx, by);
        }
    }
}
