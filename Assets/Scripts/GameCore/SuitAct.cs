// 2026-12-26 (Yan: "work on the player/enemy npc animations until they're perfect"): what the hands do besides fighting, in the new moves (SuitPose.On): a grenade held and thrown, getting a friend up, searching, vaulting, going down, crawling and
// getting up; soldiers throw, climb over low cover and put their hands up. The same rules as the swings: the suit's own picture in whole pieces, floating gloves, his own legs. SuitAct says where everything is; HeldWeaponView draws it.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    /// <summary>One frame. Places are character pixels (x right, y down, 8 = his middle, 15 = his feet). Low / Floor: how far the weapon is lowered to LowDeg (Hang: the grip at that height beside his hip, off his chest), or laid down at his feet. Both: the weapon hand works too.</summary>
    public struct ActPose { public int Body; public float X, Y, Deg, X2, Y2, Deg2, Low, LowDeg, Hang, Floor, ItemDeg, OffX, OffY; public bool Front, Both; public string Item; }

    public static class SuitAct
    {
        public const float Windup = 0.4f, Release = 0.05f, FallTime = 0.28f, RiseTime = 0.45f, LandTime = 0.14f;      // Windup: a soldier's arm goes back before the grenade leaves it (you see it coming); yours is already back
        /// <summary>Soldiers' throws (from the "lob" event, on every machine): when.</summary>
        public static readonly Dictionary<ICombatant, (float at, string item)> Thrown = new Dictionary<ICombatant, (float, string)>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void Reset() => Thrown.Clear();
        public static string ItemOf(string throwable) => throwable == "fire" ? "molotov" : throwable;
        static float R(float r, float a, float b) => SuitGun.Ramp(r, a, b);
        static float L(float a, float b, float k) => a + (b - a) * k;
        public static bool Using(Rt.Act a) => a >= Rt.Act.Medkit && a <= Rt.Act.Ration;
        /// <summary>How long using one takes, as the moves are timed (Rt.UseSeconds; a splint's 4 s play the bandage's slower).</summary>
        public static float UseTime(Rt.Act a) => a == Rt.Act.Medkit ? 4f : a == Rt.Act.Bandage ? 3f : a == Rt.Act.Syringe ? 1.5f : 2.5f;
        public static bool Holding(Rt.Act a) => a >= Rt.Act.Frag && a <= Rt.Act.Molotov;

        /// <summary>a: what; t: 0 .. 1 through it; age: seconds since it began here; deg: where it is aimed (0 right, 90 up the screen); side: the weapon's side (1 right, -1 left); dist: how far a vault goes (tiles).</summary>
        public static ActPose Get(Rt.Act a, float t, float age, float deg, float side, bool back, int leg, float now, float dist, string item)
        {
            float ca = Mathf.Cos(deg * Mathf.Deg2Rad), sa = Mathf.Sin(deg * Mathf.Deg2Rad); int ds = Mathf.Abs(ca) < 0.4f ? 0 : ca > 0f ? 1 : -1, si = side > 0f ? 1 : -1, cx = 0, cy = 0, hx = 0, hy = 0, tw = ds, ch = ds, tuck = 0;
            var p = new ActPose { Front = true, LowDeg = -40f, Deg = 90f }; float beltX = 8f - side * 5f, coilX = 8f - side * 6.5f;
            switch (a)
            {
                case Rt.Act.Medkit: case Rt.Act.Bandage: case Rt.Act.Syringe: case Rt.Act.Ration: Use(ref p, a, t * UseTime(a), ds, si, back, beltX, ref cx, ref cy, ref hx, ref hy, ref tw, ref ch); break;
                case Rt.Act.Frag: case Rt.Act.Flash: case Rt.Act.Smoke: case Rt.Act.Molotov:      // out of the belt and up beside his head, ready
                {
                    float u = R(age, 0.06f, 0.3f); p.X = L(beltX, coilX, u) - side * 1.5f * Mathf.Sin(Mathf.PI * u); p.Y = L(12.5f, 4.5f, u) + (Mathf.Sin(now * 3f) > 0.3f ? 0.5f : 0f); p.Deg = u < 0.4f ? -90f : 90f; p.Item = age > 0.08f ? item : null; p.ItemDeg = side * 12f;
                    p.Low = 0.6f; hy = age < 0.17f ? 1 : 0; ch = u > 0.5f ? -si : ds; if (ds == 0) ch = u > 0.5f ? -si : 0; break;
                }
                case Rt.Act.Throw: Hurl(ref p, t * Rt.ThrowTime, ca, sa, ds, si, beltX, coilX, ref cx, ref cy, ref hx, ref hy, ref ch); break;
                case Rt.Act.Toss:                                                                    // a soldier: takes it out, leans back under it, throws
                {
                    if (age >= Windup - Release) { Hurl(ref p, age - Windup + Release, ca, sa, ds, si, beltX, coilX, ref cx, ref cy, ref hx, ref hy, ref ch); if (age < Windup) { p.Item = item; p.ItemDeg = side * 12f; } break; }
                    float u = R(age, 0.1f, 0.28f); p.X = L(beltX, coilX, u) - side * 1.5f * Mathf.Sin(Mathf.PI * u); p.Y = L(12.5f, 3.5f, u); p.Deg = u < 0.4f ? -90f : 90f; p.Item = age > 0.08f ? item : null; p.ItemDeg = side * 12f; p.Low = 0.6f * R(age, 0f, 0.12f);
                    hy = age < 0.16f ? 1 : 0; if (age > 0.2f) { cx = hx = -ds; ch = -si; if (ds == 0) cy = hy = sa > 0f ? 1 : 0; p.OffX = -1.5f * ca * R(age, 0.2f, 0.33f); p.OffY = -1.5f * sa * R(age, 0.2f, 0.33f); } break;
                }
                case Rt.Act.Interact:                                                                // bends, a hand goes down and rummages
                {
                    float k = R(t, 0f, 0.3f) * (1f - R(t, 0.74f, 1f)), w = k > 0.95f ? 1f : 0f; p.X = L(beltX, 8f + ca * 7.5f, k) + w * Mathf.Round(1.3f * Mathf.Sin(now * 19f)); p.Y = L(11f, 14f - sa * 3f, k) + w * 0.5f * Mathf.Round(Mathf.Sin(now * 31f)); p.Deg = k > 0.4f ? (back ? 90f : ds == 0 ? -90f : ds > 0 ? -40f : -140f) : -90f;
                    p.Low = 0.75f * k; p.LowDeg = -48f; p.Front = !back; if (k > 0.65f) { cy = 2; hy = 3; cx = hx = ds; } else if (k > 0.2f) { cy = 1; hy = 2; hx = ds; } break;
                }
                case Rt.Act.Revive: Revive(ref p, t * Rt.ReviveSeconds, ca, sa, ds, side, back, beltX, ref cx, ref cy, ref hx, ref hy); break;
                case Rt.Act.Vault:                                                                   // a hand on it, the legs tucked up over it, down on bent knees
                {
                    float d = dist * 16f, to = 0.55f * d - t * d, lift = 16f * Rt.VaultHeight * Mathf.Sin(Mathf.PI * t), on = R(t, 0f, 0.12f), off = R(t, 0.62f, 0.85f), m = Mathf.Clamp(to, -8f, 8f);
                    p.X = L(L(beltX, 8f + ca * m - side * 2f * Mathf.Abs(sa), on), beltX, off); p.Y = L(L(11f, Mathf.Min(17f, 11f - sa * m * 0.8f + lift), on), 9f, off); p.Deg = off > 0.5f ? 90f : -90f; p.Low = 0.7f * Mathf.Min(on, 1f - R(t, 0.8f, 1f)); p.LowDeg = 38f; p.Front = sa < 0.3f;
                    if (t < 0.12f) { cy = 1; hy = 2; } else if (t < 0.28f) { tuck = 1; cx = ds; hx = 2 * ds; if (ds == 0) hy = sa > 0f ? 0 : 1; } else if (t < 0.68f) { tuck = 2; cx = hx = ds; } else if (t < 0.84f) { leg = si > 0 ? 1 : 2; hx = 0; } else if (t < 0.95f) { cy = 2; hy = 3; } else { cy = 1; hy = 1; } break;
                }
                case Rt.Act.Climb:                                                                   // a soldier over low cover: up with a hand on it, a crouch on top, a hop down (t past 1: he lands)
                {
                    float on = R(t, 0f, 0.14f) * (1f - R(t, 0.4f, 0.5f)); p.X = L(beltX, 8f + ca * 6f - side * 2f * Mathf.Abs(sa), on); p.Y = L(11f, 13.5f - sa * 3f, on); p.Deg = -90f; p.Low = 0.6f * (1f - R(t, 0.9f, 1f)); p.LowDeg = t < 0.5f ? 35f : -30f; p.Front = sa < 0.3f;
                    if (t < 0.14f) { cy = 1; hy = 2; hx = ds; } else if (t < 0.4f) { tuck = 2; cx = ds; hx = ds; } else if (t < 0.62f) { cy = 2; hy = 2; } else if (t < 0.72f) { cy = 1; hy = 1; hx = ds; } else if (t < 1f) { tuck = 1; cx = ds; hx = ds; } else { cy = 2; hy = 3; } break;
                }
                case Rt.Act.Surrender:                                                               // flinches, lets go, and the hands go up and tremble
                {
                    float u = R(age, 0.14f, 0.42f), sh = u >= 1f && Mathf.Sin(now * 37f) > 0.55f ? 0.5f : 0f, sh2 = u >= 1f && Mathf.Sin(now * 31f + 2f) > 0.55f ? 0.5f : 0f; p.Both = true; float rise = 2.5f * Mathf.Sin(Mathf.PI * u); p.X = 8f - L(5f, 7f, u) - rise; p.X2 = 8f + L(5f, 7f, u) + rise; p.Y = L(11f, 1.5f, u) + sh; p.Y2 = L(11f, 1.5f, u) + sh2;
                    p.Deg = u < 0.35f ? -90f : 105f; p.Deg2 = u < 0.35f ? -90f : 75f; if (age < 0.14f) { cx = hx = -ds; hy = ds == 0 ? 1 : 0; } else hy = 1; float br = now % 2.3f; if (age > 0.6f && br < 0.35f) { cy = 1; hy = 2; } tw = (now % 4.1f) < 1.1f ? -1 : (now % 4.1f) < 2.4f ? ds : 1; break;
                }
                case Rt.Act.Fall:                                                                    // hit: rocks back, the knees go
                { float u = t; p.Both = true; p.X = 8f - L(7.5f, 6f, u); p.X2 = 8f + L(7.5f, 6f, u); p.Y = L(6f, 15f, u); p.Y2 = L(7f, 15f, u); p.Deg = u < 0.4f ? 150f : -90f; p.Deg2 = u < 0.4f ? 30f : -90f; if (t < 0.3f) { cx = -ds; hx = -2 * ds; if (ds == 0) hy = 1; } else if (t < 0.6f) { cy = 2; hy = 2; } else { cy = 3; hy = 4; hx = ds; } break; }
                case Rt.Act.Rise:                                                                    // both hands on the ground, pushes himself up, then takes the weapon that lay there
                { float u = R(t, 0.45f, 1f); p.Both = true; p.X = 8f - L(6.5f, 6f, u); p.X2 = 8f + L(6.5f, 6f, u); p.Y = p.Y2 = L(15f, 11.5f, u); p.Deg = p.Deg2 = -90f; p.Floor = 1f - R(t, 0.55f, 0.9f); if (t < 0.4f) { cy = 3; hy = t < 0.25f ? 4 : 3; hx = ds; } else if (t < 0.65f) { cy = 2; hy = 3; } else if (t < 0.85f) { cy = 1; hy = 2; } else hy = 1; break; }
            }
            p.Body = SuitBody.Key(back, tw, ch, leg, cx, cy, hx, Mathf.Min(4, hy), tuck); return p;
        }

        /// <summary>The gun hangs low enough beside him to be behind his body: a rifle's stock would hide his face and the item.</summary>
        public static bool Hung(ActPose p, float k) => p.Hang > 0f && p.Low * k > 0.4f;
        /// <summary>A gun's frame with the act's hands: the gun sinks (or is laid down at his feet), the other hand goes its own way. k: 0 .. 1, eased in and out.</summary>
        public static void Lower(ref HeldFrame f, ActPose p, float k)
        {
            float low = p.Low * k, fl = p.Floor * k, x0 = f.GunX, y0 = f.GunY; f.GunDeg = Mathf.LerpAngle(f.GunDeg, f.Left ? 180f - p.LowDeg : p.LowDeg, low); if (p.Hang > 0f) { f.GunX = L(f.GunX, 8f + (f.Left ? -5.5f : 5.5f), low); f.GunY = L(f.GunY, p.Hang, low); } else f.GunY += 1.5f * low * (p.LowDeg < 0f ? 1f : -1f);
            if (fl > 0f) { f.GunX = L(f.GunX, 8f + (f.Left ? 2f : -2f), fl); f.GunY = L(f.GunY, 16.5f, fl); f.GunDeg = Mathf.LerpAngle(f.GunDeg, f.Left ? 180f : 0f, fl); }
            f.GripX += f.GunX - x0; f.GripY += f.GunY - y0; if (p.Both) { f.GripX = L(f.GripX, p.X2, k); f.GripY = L(f.GripY, p.Y2, k); }
            if (!f.HasSupport) { f.HasSupport = true; f.SupX = p.X; f.SupY = p.Y; } f.SupX = L(f.SupX, p.X, k); f.SupY = L(f.SupY, p.Y, k); f.MagShown = true; f.MagDropped = false;
        }

        /// <summary>u: seconds since the arm came forward. Over the top, past his face, down across him.</summary>
        static void Hurl(ref ActPose p, float u, float ca, float sa, int ds, int si, float beltX, float coilX, ref int cx, ref int cy, ref int hx, ref int hy, ref int ch)
        {
            float rx = 8f + ca * 11.5f - si * 3f * Mathf.Abs(sa) * (1f - Mathf.Abs(ca)), ry = 5f - sa * 8.5f, fx = 8f + ca * 9.5f + si * 4f * (1f - Mathf.Abs(ca)), fy = 10.5f - sa * (sa > 0f ? 9f : 7f);
            if (u < 0.08f) { float k = u / 0.08f, m = 1f - k, tx = 8f - si * 2f, ty = -4f; p.X = m * m * coilX + 2f * m * k * tx + k * k * rx; p.Y = m * m * 3.5f + 2f * m * k * ty + k * k * ry; p.Deg = L(90f, Mathf.Atan2(sa, ca) * Mathf.Rad2Deg, k); }
            else if (u < 0.24f) { float k = R(u, 0.12f, 0.24f); p.X = L(rx, fx, k); p.Y = L(ry, fy, k); p.Deg = Mathf.Atan2(sa * 0.5f - 0.7f * k, ca) * Mathf.Rad2Deg; }
            else { float k = R(u, 0.27f, 0.42f); p.X = L(fx, beltX, k); p.Y = L(fy, 11.5f, k); p.Deg = -90f; }
            p.Low = 0.6f; p.LowDeg = L(-40f, -75f, R(u, 0f, 0.07f) * (1f - R(u, 0.2f, 0.36f))); p.Front = sa < 0.3f || u < 0.05f;
            if (u < 0.03f) { cx = hx = -ds; ch = -si; } else if (u < 0.2f) { cx = ds; hx = 2 * ds; cy = hy = 1; if (ds == 0) hy = sa > 0f ? 0 : 2; ch = ds == 0 ? si : ds; } else if (u < 0.3f) { hx = ds; hy = 1; }
            float step = 2.5f * R(u, 0.02f, 0.08f) * (1f - R(u, 0.2f, 0.36f)); p.OffX = ca * step; p.OffY = sa * step;
        }

        /// <summary>Something out of the belt and used on himself, the weapon hanging low in the other hand. s: seconds since he began (UseTime at the end).</summary>
        public const float UseDeg = -38f;      // how a weapon hangs while the other hand uses an item
        static void Use(ref ActPose p, Rt.Act a, float s, int ds, int si, bool back, float beltX, ref int cx, ref int cy, ref int hx, ref int hy, ref int tw, ref int ch)
        {
            float left = UseTime(a) - s; p.Low = R(s, 0f, 0.18f) * (1f - R(left, 0.18f, 0f)); p.LowDeg = UseDeg; p.Hang = 13.2f; p.Front = !back; p.X = beltX; p.Y = 12f; p.Deg = -90f; hy = 1; tw = ch = 0;
            if (a == Rt.Act.Medkit)                                                                  // the kit up in front of him and opened, a shot in the thigh, then a dressing round the chest
            {
                if (s < 1.1f) { float u = R(s, 0.12f, 0.34f) * (1f - R(s, 0.92f, 1.08f)); p.X = L(beltX, 8f - si * 1f, u); p.Y = L(12f, 8.5f, u) + (s > 0.5f && s < 0.86f && s % 0.18f < 0.09f ? 0.5f : 0f); p.Item = s <= 0.12f || s >= 1f ? null : s > 0.42f && s < 0.9f ? "medkit_open" : "medkit"; if (p.Item == "medkit_open") p.Y += 3.5f; hy = u > 0.5f ? 2 : 1; cy = u > 0.5f ? 1 : 0; return; }
                if (s < 1.9f) { Jab(ref p, s - 1.1f, si, beltX, ref cy, ref hy, ref hx, ref ch); return; }
                Wrap(ref p, s - 1.9f, UseTime(a) - 1.9f, si, back, beltX, ref cx, ref cy, ref hx, ref hy, ref tw, ref ch); return;
            }
            if (a == Rt.Act.Bandage) { Wrap(ref p, s, UseTime(a), si, back, beltX, ref cx, ref cy, ref hx, ref hy, ref tw, ref ch); return; }
            if (a == Rt.Act.Syringe) { Jab(ref p, Mathf.Max(0f, s - 0.15f), si, beltX, ref cy, ref hy, ref hx, ref ch); if (s > 1f) { hy = 0; hx = s < 1.2f ? -si : 0; tw = s < 1.2f ? si : 0; } return; }
            // food: up to his mouth three times, the head dips to it; he chews with the hand held at his chest
            float b = (s - 0.3f) / 0.62f, ph = b - Mathf.Floor(b), near = b < 0f || b >= 3f ? 0f : R(ph, 0f, 0.28f) * (1f - R(ph, 0.5f, 0.72f)), o = R(s, 0.1f, 0.3f) * R(left, 0.05f, 0.25f), sideX = back ? 8f - si * 5f : 8f - si * 1.5f + ds;
            p.X = L(beltX, L(8f - si * 4f, sideX, near), o); p.Y = L(12f, L(10.5f, 7.5f, near), o); p.Deg = o > 0.5f ? 90f : -90f; p.Item = s > 0.1f && left > 0.12f ? "ration" : null; p.ItemDeg = si * -28f * near;
            tw = ch = ds; hy = near > 0.9f ? 1 : near > 0.4f ? 0 : b > 0f && left > 0.2f && ph > 0.72f && (ph - 0.72f) % 0.14f < 0.07f ? 1 : 0;
        }
        /// <summary>A shot in the thigh: up beside his head, slammed down, held while it empties, pulled out. 0.85 s.</summary>
        static void Jab(ref ActPose p, float s, int si, float beltX, ref int cy, ref int hy, ref int hx, ref int ch)
        {
            float up = R(s, 0f, 0.24f), dn = R(s, 0.32f, 0.38f), off = R(s, 0.7f, 0.82f), tx = 8f - si * 4f; p.X = L(L(L(beltX, 8f - si * 7f, up), tx, dn), beltX, off); p.Y = L(L(L(12f, 4f, up), 10f, dn), 12f, off) - 1.5f * Mathf.Sin(Mathf.PI * off); p.Deg = up > 0.4f && s < 0.32f ? 90f : -90f;
            p.Item = s > 0.04f && s < 0.8f ? "syringe" : null; p.ItemDeg = s < 0.3f ? 90f - si * 15f : -90f;
            if (s < 0.1f) hy = 1; else if (s < 0.34f) { cy = 0; hy = 0; hx = 0; ch = -si; } else if (s < 0.46f) { cy = 2; hy = 4; hx = -si; } else if (s < 0.7f) { cy = 1; hy = 2 + (s % 0.12f < 0.06f ? 1 : 0); hx = -si; } else { cy = 0; hy = 1; }
        }
        /// <summary>A roll round his chest, passed behind his back each turn, the shoulders giving way to it; pulled tight at the end.</summary>
        static void Wrap(ref ActPose p, float s, float len, int si, bool back, float beltX, ref int cx, ref int cy, ref int hx, ref int hy, ref int tw, ref int ch)
        {
            float end = len - 0.62f; p.Item = s > 0.1f && s < len - 0.12f ? "bandage" : null; cy = 1; hy = 2;
            if (s < end)
            {
                float u = R(s, 0.1f, 0.3f), turns = Mathf.Max(1f, Mathf.Round((end - 0.3f) / 0.62f)), w = Mathf.Max(0f, s - 0.3f) / (end - 0.3f) * turns * Mathf.PI * 2f, c = Mathf.Cos(w), n = Mathf.Sin(w);      // starts on the free hand's side, across the front, round behind
                p.X = L(beltX, 8f - si * 6.5f * c, u); p.Y = L(12f, 9.5f + 1.5f * n, u); p.Front = back ? n < 0f : n >= 0f; int go = c > 0.45f ? -si : c < -0.45f ? si : 0; tw = 0; ch = back ? -go : go; hx = 0; p.Deg = n >= 0f ? (n > 0.5f ? 90f - si * 90f : -90f) : -90f; p.ItemDeg = p.X < 8f ? 0f : 180f; return;
            }
            float q = s - end, pull = R(q, 0.1f, 0.18f), rest = R(q, 0.42f, 0.6f); p.Front = !back; p.X = L(8f - si * (6.5f + 3f * pull), beltX, rest); p.Y = L(9.5f - 2.5f * pull + (q > 0.2f && q < 0.4f && q % 0.1f < 0.05f ? 0.5f : 0f), 12f, rest); p.Deg = rest > 0.5f ? -90f : si > 0 ? 180f : 0f; p.ItemDeg = si > 0 ? 0f : 180f; if (q > 0.12f && q < 0.42f) p.Item = "strip";
            if (q < 0.1f) return; if (q < 0.24f) { cy = 2; hy = 4; cx = hx = si; ch = si; } else if (q < 0.42f) { cy = 1; hy = 2; hx = si; ch = si; } else { cy = 0; hy = 1; }
        }

        /// <summary>Down beside him, the weapon on the ground: presses on his chest, a shot from the belt, then pulls him up.</summary>
        static void Revive(ref ActPose p, float s, float ca, float sa, int ds, float side, bool back, float beltX, ref int cx, ref int cy, ref int hx, ref int hy)
        {
            float dn = R(s, 0f, 0.24f), gx = 8f + ca * 8f, gy = 13.5f - sa * 4f, w = ds == 0 ? 2.2f : 1.4f; p.Both = true; p.Front = !back; p.Floor = dn; p.Deg = p.Deg2 = back ? 90f : ds == 0 ? -90f : ds > 0 ? -35f : -145f;
            cx = hx = ds; cy = 2; hy = 3; if (dn < 0.6f) { cy = 1; hy = 2; }
            float press = 0f, one = 0f; if (s > 0.3f && s < 1.8f) { float ph = (s - 0.3f) * 2.2f % 1f; press = ph < 0.4f ? Mathf.Sin(Mathf.PI * ph / 0.4f) : 0f; if (press > 0.5f) hy = 4; else cy = 1; }
            float lx = gx - w, rx = gx + w, y = gy + 1.5f * press - 1f * (1f - press); p.X = L(beltX, side > 0f ? lx : rx, dn); p.X2 = L(8f + side * 5f, side > 0f ? rx : lx, dn); p.Y = p.Y2 = L(11f, y, dn);
            if (s >= 1.8f && s < 2.4f)                                                               // the free hand: belt, up, down into him
            {
                one = R(s, 1.8f, 1.92f) - R(s, 1.98f, 2.08f); float up = R(s, 1.98f, 2.08f) - R(s, 2.14f, 2.18f), hx0 = p.X, hy0 = p.Y; p.X = L(hx0, beltX, one); p.Y = L(hy0, 12.5f, one) - 5f * up; p.Item = s > 1.92f ? "syringe" : null; p.ItemDeg = ds == 0 ? -90f : ds > 0 ? -60f : -120f; hy = s > 2.14f ? 4 : 3; cy = 2;
            }
            if (s >= 2.4f) { float k = R(s, 2.45f, 2.85f); p.Y = p.Y2 = gy - 6f * k; p.X -= ca * 3f * k; p.X2 -= ca * 3f * k; cy = k > 0.6f ? 0 : 1; hy = k > 0.6f ? 0 : 2; cx = hx = k > 0.35f ? -ds : ds; if (ds == 0) hy = Mathf.Max(hy, 1); p.Floor = 1f; }
        }

        /// <summary>Lying on his front, dragging himself: where a hand is (forward px along the way he crawls, out px to its side). phase 0 .. 1: it holds the ground while the body passes, then reaches ahead.</summary>
        public const float Grip = 0.62f, Pull = 10f; public const float CrawlCycle = Pull / Grip / 16f;      // tiles a cycle: the hand that holds stays where it is on the ground
        public static (float fwd, float side) CrawlHand(float phase, bool moving, float now, int which)
        {
            if (!moving) return which == 0 ? (7.5f + ((now % 1.7f) < 0.35f ? -1f : 0f), 4.5f) : (-1f, 4f);
            return phase < Grip ? (9.5f - Pull * phase / Grip, 5f) : (9.5f - Pull * (1f - R(phase, Grip, 1f)), 5f + Mathf.Sin(Mathf.PI * (phase - Grip) / (1f - Grip)));
        }
        /// <summary>0 left, 1 right, 2 up, 3 down the screen: the way his head points. Diagonals keep the one he had.</summary>
        public static int CrawlDir(int had, float dx, float dy) { float ax = Mathf.Abs(dx), ay = Mathf.Abs(dy); if (ax > ay * (had < 2 ? 0.7f : 1.4f)) return dx < 0f ? 0 : 1; return dy > 0f ? 2 : 3; }
        public static (float x, float y) CrawlAt(int dir, float fwd, float side) => dir == 0 ? (8f - fwd, 8.5f + side) : dir == 1 ? (8f + fwd, 8.5f + side) : dir == 2 ? (7.5f + side, 8f - fwd) : (8.5f + side, 8f + fwd);

        /// <summary>What a unit is doing, for its drawing.</summary>
        public static void Drive(HeldWeaponView h, ICombatant u, bool down)
        {
            float now = Time.time; h.Act = Rt.Act.None; h.ActDeg = float.NaN; h.ActT = 0f;
            if (u is Player p)
            {
                var (a, t, deg) = Rt.On ? Rt.ActOf(p) : (Rt.Act.None, 0f, float.NaN); bool use = a >= Rt.Act.Medkit && a <= Rt.Act.Ration; h.UseKind = use ? UseKinds[a - Rt.Act.Medkit] : null; h.UseT = use ? t : 0f; if (!h.SuitOn || !Rt.On) return;
                if (down != h.WasDown) { h.WasDown = down; h.DownAt = now; }
                if (down && UnitSprites.Pose(p, "lying", true) == null) return;      // a suit with no lying picture: as before
                if (down) { h.UseKind = null; h.Act = now - h.DownAt < FallTime ? Rt.Act.Fall : Rt.Act.Crawl; h.ActT = (now - h.DownAt) / FallTime; }
                else if (now - h.DownAt < RiseTime) { h.Act = Rt.Act.Rise; h.ActT = (now - h.DownAt) / RiseTime; }
                else { h.UseKind = null; h.Act = a; h.ActT = t; h.ActDeg = deg; }
            }
            else if (h.SuitOn && u is HumanEnemy e && e.IsAlive())
            {
                if (e.Morale == "Surrendered") { h.Act = Rt.Act.Surrender; return; }
                if (Thrown.TryGetValue(e, out var th)) { if (now - th.at < Windup + 0.35f) { h.Act = Rt.Act.Toss; return; } Thrown.Remove(e); }
                var (x, y) = Ballistics.Pos(e); float dx = x - h.ClimbX, dy = y - h.ClimbY; if (dx * dx + dy * dy > 1e-6f) { h.ClimbDx = dx; h.ClimbDy = dy; h.ClimbX = x; h.ClimbY = y; }
                h.Lift = Climbing(x, y, h.ClimbDx, h.ClimbDy, out float t); if (t > 0f) h.ClimbAt = now; else if (now - h.ClimbAt < LandTime) t = 1f; if (t > 0f) { h.Act = Rt.Act.Climb; h.ActT = t; h.ActDeg = Mathf.Atan2(-h.ClimbDy, h.ClimbDx) * Mathf.Rad2Deg; }
            }
        }
        static readonly string[] UseKinds = { "medkit", "bandage", "syringe", "ration" };

        /// <summary>How high a man on low cover stands (tiles) and how far through climbing over it he is (0 .. 1; 0 = not on any). wx, wy: where he is drawn (tile space).</summary>
        public static float Climbing(float wx, float wy, float dx, float dy, out float t)
        {
            t = 0f; int x = Mathf.FloorToInt(wx), y = Mathf.FloorToInt(wy); if (!Rt.Ledge(x, y)) return 0f; float ox = wx - x - 0.5f, oy = wy - y - 0.5f, edge = 0.5f - Mathf.Max(Mathf.Abs(ox), Mathf.Abs(oy)); bool leaving = ox * dx + oy * dy > 0.02f;
            t = Mathf.Clamp(leaving ? 1f - edge : edge, 0.001f, 0.999f); return Rt.VaultHeight * R(edge, 0f, 0.3f);
        }
    }
}
