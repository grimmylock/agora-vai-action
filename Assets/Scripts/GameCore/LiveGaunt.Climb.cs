// 2026-12-29 (Yan: "the live Gaunt crawling over objects"): the ground has a height, and hands, trunk, drawing order go by it. This is the look only; the game's rules for it are in LiveGaunt.Cover.cs. While there is nothing low
// round it (`Lows` is empty) nothing here does anything and the Gaunt goes as before.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveGaunt
    {
        /// <summary>A low object: the ground it covers on the map (tiles, y down) and how far above that ground its top is DRAWN (tiles up the screen).</summary>
        public struct Low { public float X0, Y0, X1, Y1, Top; }
        public static readonly List<Low> Scripted = new List<Low>(); static List<Low> Lows = Scripted;          // Scripted: the harness's own things; Lows: those of the Gaunt being worked on (LiveGaunt.Cover.cs, Around)
        /// <summary>The same box in the space it is posed in (LiveGaunt: up and down the screen counts double, and a height is drawn shortened by the camera).</summary>
        static void Box(Low o, out float x0, out float y0, out float x1, out float y1, out float top) { x0 = o.X0 * Unit; x1 = o.X1 * Unit; y0 = -o.Y1 * Unit / Sin; y1 = -o.Y0 * Unit / Sin; top = o.Top * Unit / Cos; }
        static float HeightAt(float x, float y) { float h = 0f; for (int i = 0; i < Lows.Count; i++) { Box(Lows[i], out float x0, out float y0, out float x1, out float y1, out float top); if (x >= x0 && x <= x1 && y >= y0 && y <= y1) h = Mathf.Max(h, top); } return h; }
        /// <summary>Whether anything low is within its reach.</summary>
        static bool Rough(float x, float y) { for (int i = 0; i < Lows.Count; i++) { Box(Lows[i], out float x0, out float y0, out float x1, out float y1, out _); if (x > x0 - 110f && x < x1 + 110f && y > y0 - 110f && y < y1 + 110f) return true; } return false; }

        const float Grip = 2.5f, Clear = 7.5f, Aside = 24f;          // how far in from an edge a claw takes hold; how far from its foot the floor is free
        /// <summary>A good place for a hand near (x, y): on top, or gripping the edge, or on the free floor; never half over an edge, never against the side. `up`: at an edge it would rather climb than stay down.</summary>
        static void Hold(ref float x, ref float y, out float z, bool up, float dx = 0f, float dy = 0f)
        {
            z = 0f;
            for (int i = 0; i < Lows.Count; i++)
            {
                Box(Lows[i], out float x0, out float y0, out float x1, out float y1, out float top);
                if (up)          // beside the thing it is crossing, not ahead of it or behind: the hand comes in onto the top
                {
                    float nx = Mathf.Clamp(x, x0 + Grip, x1 - Grip), ny = Mathf.Clamp(y, y0 + Grip, y1 - Grip), ax = nx - x, ay = ny - y, far = Mathf.Sqrt(ax * ax + ay * ay); if (far > 0f && far < Aside && Mathf.Abs(ax * dx + ay * dy) < 0.45f * far + 2f) { x = nx; y = ny; z = top; return; }
                }
                if (x < x0 - Clear || x > x1 + Clear || y < y0 - Clear || y > y1 + Clear) continue;
                bool over = x >= x0 && x <= x1 && y >= y0 && y <= y1;
                if (over || up) { x = Mathf.Clamp(x, x0 + Grip, x1 - Grip); y = Mathf.Clamp(y, y0 + Grip, y1 - Grip); z = top; return; }
                float l = x - (x0 - Clear), r = x1 + Clear - x, d = y - (y0 - Clear), u = y1 + Clear - y, m = Mathf.Min(Mathf.Min(l, r), Mathf.Min(d, u)); float ox = x; if (m == l) x = x0 - Clear; else if (m == r) x = x1 + Clear; else if (m == d) y = y0 - Clear; else y = y1 + Clear; if (HeightAt(x, y) > 0f) { x = ox; y = d < u ? y0 - Clear : y1 + Clear; } return;          // (not off the end of one into the next beside it)
            }
        }
        /// <summary>Staying up there: the nearest grip on what it is on (the floor is out of reach).</summary>
        static void Perch(float bodyX, float bodyY, ref float x, ref float y, out float z)
        {
            z = 0f; for (int i = 0; i < Lows.Count; i++) { Box(Lows[i], out float x0, out float y0, out float x1, out float y1, out float top); if (bodyX < x0 || bodyX > x1 || bodyY < y0 || bodyY > y1) continue; x = Mathf.Clamp(x, x0 + Grip, x1 - Grip); y = Mathf.Clamp(y, y0 + Grip, y1 - Grip); z = top; return; }
        }
        /// <summary>The highest thing between two places.</summary>
        static float Between(float ax, float ay, float bx, float by) { float h = 0f; for (int i = 0; i <= 32; i++) h = Mathf.Max(h, HeightAt(Mathf.Lerp(ax, bx, i / 32f), Mathf.Lerp(ay, by, i / 32f))); return h; }
        /// <summary>It does not reach past a thing it is not over yet: the hand takes hold of the top on the way.</summary>
        static void Grab(float ax, float ay, ref float x, ref float y, float bodyX, float bodyY, float dx, float dy)
        {
            for (int i = 1; i < 32; i++) { float px = Mathf.Lerp(ax, x, i / 32f), py = Mathf.Lerp(ay, y, i / 32f); if (HeightAt(px, py) < 2f) continue; if ((px - bodyX) * dx + (py - bodyY) * dy > 9f) { x = px; y = py; } return; }
        }
        /// <summary>A hand on its way up or down: first up past the edge, then over, then down onto its place. Returns how far over it is (0..1) and sets the height.</summary>
        static float Over(ref Foot f, float t)
        {
            t = Mathf.Clamp01(t); if (f.Apex <= 0f) { f.Z = 0f; return Ease(t); }
            f.Z = t < 0.40f ? Mathf.Lerp(f.FromZ, f.Apex, Ease(t / 0.40f)) : t < 0.70f ? f.Apex : Mathf.Lerp(f.Apex, f.ToZ, Ease((t - 0.70f) / 0.30f)); return Ease((t - 0.30f) / 0.46f);
        }

        /// <summary>How much of a limb is used up, straight from its shoulder or hip to its place, heights and all.</summary>
        static float Used(Body b, Model m, int k, float rx, float ry, float z) { float up = m.J[k][0].z - 1.2f - 8.5f * b.Crouch + b.Rise.X + (k < 2 ? 12f : -12f) * Mathf.Sin(b.Slope.X) - z - m.J[k][3].z; return Mathf.Sqrt(rx * rx + ry * ry + up * up) / (m.L[k][0] + m.L[k][1] + 0.6f * m.L[k][2]); }
        /// <summary>A body on its way: the hand goes onto it, even if that is a little to the side of where it would have stepped.</summary>
        static bool Lean(float bodyX, float bodyY, float dx, float dy, ref float x, ref float y, out float z)
        {
            z = 0f;
            for (int i = 0; i < Lows.Count; i++)
            {
                Box(Lows[i], out float x0, out float y0, out float x1, out float y1, out float top); if (top > Flat) continue;
                float nx = Mathf.Clamp(x, x0 + Grip, x1 - Grip), ny = Mathf.Clamp(y, y0 + Grip, y1 - Grip), far = Mathf.Sqrt((nx - x) * (nx - x) + (ny - y) * (ny - y)), ahead = (nx - bodyX) * dx + (ny - bodyY) * dy;
                if (far < 20f && ahead > 4f && ahead < 42f) { x = nx; y = ny; z = top; return true; }
            }
            return false;
        }
        const float Flat = 14f, Press = 7f;          // up to this high a thing is leant on, not climbed; how far leaning on it lifts the chest
        /// <summary>Climbing, the third arm lends a hand: it takes hold of the edge ahead while the trunk goes up and over, and folds again. Nothing ahead to hold: it stays folded over the back.</summary>
        static void Edge(Body b, float dt)
        {
            float c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw), at = -1f; if (b.Rough > 0.3f && b.Kind == null) for (int i = 4; i < 15; i++) { float d = i * 2.5f, h = HeightAt(b.X + c * d, b.Y + s * d); if (h > Flat) { at = d; b.HookZ = h; } }          // the far edge of what is within reach
            if (at > 0f) { float mind = b.Hook <= 0f ? 1f : 1f - Mathf.Exp(-dt / 0.10f), side = -5f; b.HookX += (b.X + c * at - s * side - b.HookX) * mind; b.HookY += (b.Y + s * at + c * side - b.HookY) * mind; }
            b.Hook = Mathf.MoveTowards(b.Hook, at > 0f ? 1f : 0f, dt / 0.35f);
        }
        /// <summary>What holds it up: the trunk's height and slope come from the limbs it hangs on (one in the air already counts for where it is going), and its belly never drags through what it lies over.</summary>
        static void Carry(Body b, Model m, float dt)
        {
            if (Lows.Count == 0 && b.Rise.X == 0f && b.Rise.V == 0f) return;
            float front = 0f, back = 0f; for (int k = 0; k < Limbs; k++) { ref var f = ref b.Feet[k]; float z = f.Up ? Mathf.Lerp(f.FromZ, f.ToZ, Ease(f.T * 1.3f)) : f.Z; if (k < 2) front += z / 2f; else back += z / 2f; }
            float slope = Mathf.Atan2(front - back, 30f) * 0.85f, rise = (front + back) / 2f, c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw), need = 0f, rest = Mid.z - 1.2f - 8.5f * b.Crouch;
            for (int i = 0; i < 8; i++) { float at = -18f + 6f * i, h = HeightAt(b.X + at * c, b.Y + at * s); if (h > 0f) need = Mathf.Max(need, h + 13f - (rest + rise + (at - Mid.x) * Mathf.Sin(slope))); }
            for (int k = 0; k < 2; k++) { ref var f = ref b.Feet[k]; if (!f.Up && f.Z > 0f && f.Z < Flat) { rise += Press * 0.5f; slope += 0.05f; } }          // hands on something flat, a body: it presses on it and its chest comes up
            float dip = 0f; for (int k = 0; k < Limbs && front + back > 0f; k++) { ref var f = ref b.Feet[k]; float z = f.Up ? f.ToZ : f.Z, fx = f.Up ? f.ToX : f.X, fy = f.Up ? f.ToY : f.Y; var j = Turned(m.J[k][0], b.Yaw); float rx = fx - b.X - j.x, ry = fy - b.Y - j.y, all = 0.92f * (m.L[k][0] + m.L[k][1] + 0.6f * m.L[k][2]), up = m.J[k][0].z - 1.2f - 8.5f * b.Crouch + rise + (k < 2 ? 12f : -12f) * Mathf.Sin(slope) - z - m.J[k][3].z; dip = Mathf.Max(dip, up - Mathf.Sqrt(Mathf.Max(0f, all * all - rx * rx - ry * ry))); }
            rise -= Mathf.Min(dip, 12f); if (dip > 0f) need = Mathf.Max(0f, need - 7f + Mathf.Min(dip, 12f));          // reaching down it lets itself down, as far as its belly allows
            b.Rise.Go(rise + need, 2.0f, 0.75f, dt); b.Slope.Go(slope, 1.9f, 0.7f, dt); if (Lows.Count == 0 && Mathf.Abs(b.Rise.X) + Mathf.Abs(b.Rise.V) < 0.01f) b.Rise = b.Slope = default;
        }

        /// <summary>Whether a low object stands between this point and us: the ray from it toward the camera, 30 degrees up, goes through the box.</summary>
        static bool Hidden(float x, float y, float z)
        {
            for (int i = 0; i < Lows.Count; i++)
            {
                Box(Lows[i], out float x0, out float y0, out float x1, out float y1, out float top); if (x <= x0 || x >= x1 || y <= y1 - 0.5f || z >= top) continue;
                if (z + (y - y1) * Sin / Cos < top) return true;
            }
            return false;
        }
        /// <summary>For the film: how many of the mesh's corners (its first ones) belong to triangles that stand behind a low object; how high the ground under its middle is drawn; and, for the checks, the worst a claw or a limb goes into an object.</summary>
        public static int Behind; public static float TopUnder(Mutant m) => Bodies.TryGetValue(m, out var b) ? (At(b) ? HeightAt(b.X, b.Y) : 0f) * Cos / Unit : 0f;          static bool At(Body b) { Lows = Scripted.Count > 0 ? Scripted : Climbs ? b.Near2 : Nothing; return true; }
        public static (float claw, float limb, float air) Depth(Mutant m)
        {
            float claw = 0f, limb = 0f, air = 0f; if (!Bodies.TryGetValue(m, out var b)) return default; At(b);
            for (int k = 0; k < Limbs; k++)
            {
                var o = b.Joint[k]; var tip = World(b, (b.Claw[k] + o[3]) * 0.5f); tip.z = World(b, b.Claw[k]).z; float h = HeightAt(tip.x, tip.y); claw = Mathf.Max(claw, h - tip.z); if (!b.Feet[k].Up) air = Mathf.Max(air, tip.z - h);
                for (int i = 1; i < 3; i++) for (int q = 1; q < 6; q++) { var p = World(b, o[i] + (o[i + 1] - o[i]) * (q / 6f)); limb = Mathf.Max(limb, HeightAt(p.x, p.y) - p.z); }
            }
            return (claw / Unit, limb / Unit, air / Unit);
        }
        static P World(Body b, P p) { p = Turned(p, b.Yaw); return new P(p.x + b.X, p.y + b.Y, p.z); }
        public static (float rise, float slope) TrunkOf(Mutant m) => Bodies.TryGetValue(m, out var b) ? (b.Rise.X / Unit, b.Slope.X) : default;
    }
}
