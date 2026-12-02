// 2026-12-02 (Yan's three executions): the scripted poses of an execution, for the executor and the victim, as keyframes in the same terms HeldPoseMath.MeleeFrame already uses
// - (off: the weapon's turn in degrees, hx/hy: where the fist is, lean: the body's tilt) plus a body-pose key (UnitSprites.PoseKeys: crouch, kneel, lean, lunge, stagger...).
// Pure and time-based (seconds since the execution began), so the harness can test it and a render can draw it. HeldPoseMath.MeleeFrame takes a Beat instead of the swing when Melee.Charge.ScriptKind is set.
// The FLOATING HANDS (Yan: "use the floating hands") can also be placed ABSOLUTELY: Beat.AbsK blends the fist / support hand from where the pose puts them to FistX/FistY and SupX/SupY, in the unit's own
// 16 x 16 cell facing right (mirrored for a unit that faces left). That is what ties the two units together: the steal's hands sit on the attacker's wrist, the slash's victim holds his throat.
// Sample takes the offset (relX, relY, character px) from the executor's cell to the victim's: relX is the distance TOWARD the victim (mirrored away for a left-facing executor), so an executor's hands can
// be anchored to wherever the victim's hands are. The victim's own absolute hands are in HIS frame with +x toward the executor (he faces the executor, so MeleeFrame mirrors them).
// 1 Slash (a blade, Yan 2026-12-02): the executor winds up high behind the shoulder and cuts DOWN through the neck in a diagonal slash; the victim drops his weapon, clutches his throat with both hands, blood runs
//   between the fingers, he sinks to his knees and falls (the head never leaves the body - Yan: it looked disconnected).
// 2 Crush (a blunt weapon): a low swing at the knee, he drops to his knees, an overhead blow to the head.
// 3 Steal (no melee weapon in hand, a human's melee blow incoming): the executor's hands close on the attacker's weapon wrist, they wrestle over it, he wrenches it free (the weapon changes hands), pulls it back
//   and drives it into the chest (a blade) or over the head (blunt).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class ExecPose
    {
        public struct Beat { public float Off, Hx, Hy, Lean; public string Body; public bool HideWeapon; public float AbsK, FistX, FistY, SupX, SupY; public bool Sup; }
        public const string Slash = "slash", Crush = "crush", StealBlade = "steal_blade", StealBlunt = "steal_blunt";
        public static bool Known(string kind) => kind == Slash || kind == Crush || kind == StealBlade || kind == StealBlunt;
        public static bool IsSteal(string kind) => kind == StealBlade || kind == StealBlunt;
        /// <summary>The character px from an executor's cell to the victim's when he stands at Execution.CloseTo (0.85 tiles).</summary>
        public const float RelX = 13.6f;

        /// <summary>When things happen, seconds after the start: `Cut` is the moment the blow crosses the target (the neck, the knee, the weapon changing hands), `Death` when he dies, `Total` when it is over.
        /// Slowed on purpose (Yan: "it needs to be slow enough to be readable").</summary>
        public static (float Cut, float Death, float Total) Timing(string kind) =>
            kind == Slash ? (0.70f, 1.70f, 2.2f)
            : kind == Crush ? (0.26f, 0.72f, 1.15f)
            : (0.85f, 1.40f, 2.2f);

        struct K { public float T, Off, Hx, Hy, Lean; public string Body; public bool Hide; }
        static K P(float t, float off, float hx, float hy, float lean, string body = null, bool hide = false) => new K { T = t, Off = off, Hx = hx, Hy = hy, Lean = lean, Body = body, Hide = hide };
        static float Sm(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }

        // ---- the executor ----
        static readonly K[] SlashDo = {
            P(0f, -5f, 0f, -2f, 0f),
            P(0.50f, -70f, -3f, -11f, 5f, "crouch_h"),               // wound up: the blade up behind the shoulder, the fist high (the game's "slash down from over the shoulder", a hand higher)
            P(0.62f, -75f, -3f, -11f, 6f, "crouch_h"),               // a beat at the top, so the blow is seen coming
            P(0.74f, 130f, 4f, -5f, -6f, "lunge_h"),                  // down through the neck, the blade level as it crosses (about 0.70)
            P(1.00f, 130f, 4f, -4f, -6f, "lunge"),                    // the follow-through, held while he goes down
            P(1.70f, 130f, 3f, -2f, -4f, "lunge"),
            P(2.20f, -5f, 0f, -2f, 0f),
        };
        static readonly K[] CrushDo = {
            P(0f, -5f, 0f, -2f, 0f),
            P(0.17f, -110f, -4f, 4f, 3f, "crouch_h"),                 // ankle reap: bent low, the weapon back by the floor
            P(0.28f, -275f, 5f, 5f, -6f, "lunge_h"),                  // the low swing through the knee
            P(0.42f, -275f, 5f, 5f, -6f, "lunge"),
            P(0.62f, -150f, -2f, -7f, 10f, "crouch_h"),               // the overhead wind-up (the slam)
            P(0.70f, 95f, 3f, 2f, -10f, "lunge_h"),                   // down onto the head
            P(0.90f, 95f, 3f, 2f, -10f, "lunge"),
            P(1.15f, -5f, 0f, -2f, 0f),
        };
        // the steal: the weapon is hidden until it is wrenched free (0.85), then it is his: pulled back, then driven in (blade) / lifted and brought down (blunt)
        static readonly K[] StealBladeDo = {
            P(0f, -25f, 0f, 0f, 4f, "lunge_h", true),                 // reaching for his wrist
            P(0.25f, -25f, 0f, 0f, 6f, "crouch_h", true),             // braced for the wrestle
            P(0.84f, -25f, 0f, 0f, 6f, "crouch_h", true),
            P(0.85f, -25f, 0f, 0f, 6f, "crouch_h"),                   // the weapon is his
            P(1.25f, 45f, 0f, 0f, 4f, "crouch_h"),                    // drawn back, level, pointing at him
            P(1.40f, 55f, 0f, 0f, -8f, "lunge_h"),                    // driven into the chest
            P(1.70f, 55f, 0f, 0f, -8f, "lunge"),
            P(2.20f, -5f, 0f, -2f, 0f),
        };
        static readonly K[] StealBluntDo = {
            P(0f, -25f, 0f, 0f, 4f, "lunge_h", true),
            P(0.25f, -25f, 0f, 0f, 6f, "crouch_h", true),
            P(0.84f, -25f, 0f, 0f, 6f, "crouch_h", true),
            P(0.85f, -25f, 0f, 0f, 6f, "crouch_h"),
            P(1.25f, -25f, 0f, 0f, 10f, "crouch_h"),                  // held up over his head
            P(1.40f, 95f, 0f, 0f, -10f, "lunge_h"),                   // down over the head
            P(1.70f, 95f, 0f, 0f, -10f, "lunge"),
            P(2.20f, -5f, 0f, -2f, 0f),
        };

        // ---- the victim ----
        static readonly K[] SlashVictim = {
            P(0f, -60f, -2f, -7f, 12f, "stagger_h"),                  // the broken guard: the weapon arm knocked up, rocked back
            P(0.50f, -60f, -2f, -7f, 12f, "stagger"),
            P(0.70f, -55f, -2f, -7f, 14f, "stagger_h", true),         // the cut: his weapon is gone from his hand (dropped)
            P(1.00f, 0f, 0f, 0f, 20f, "stagger", true),               // rocked back, both hands at his throat
            P(1.25f, 0f, 0f, 2f, 28f, "kneel", true),                 // down on his knees
            P(1.70f, 0f, 0f, 3f, 34f, "kneel_h", true),               // slumping forward
        };
        static readonly K[] CrushVictim = {
            P(0f, -60f, -2f, -7f, 12f, "stagger_h"),
            P(0.24f, -60f, -2f, -7f, 12f, "stagger"),
            P(0.30f, -10f, -2f, -2f, 15f, "kneel"),                   // the knee gives: down on it
            P(0.42f, 20f, 0f, 2f, 22f, "kneel_h"),                    // the head hangs
            P(0.72f, 20f, 0f, 3f, 26f, "kneel_h"),
        };
        static readonly K[] StealVictim = {
            P(0f, 130f, 3f, 2f, -6f, "lunge_h"),                      // his swing, at its end: the weapon pointing at the floor
            P(0.25f, 130f, 3f, 2f, -6f, "lunge_h"),
            P(0.37f, -25f, 0f, 0f, 8f, "lunge"),                      // the weapon up between them, both straining
            P(0.85f, -25f, 0f, 0f, 8f, "lunge"),
            P(0.95f, 0f, 0f, 0f, 14f, "stagger_h", true),             // disarmed: thrown back
            P(1.40f, 0f, 0f, 2f, 24f, "stagger", true),
        };

        static K[] Track(string kind, bool victim) =>
            kind == Slash ? (victim ? SlashVictim : SlashDo) : kind == Crush ? (victim ? CrushVictim : CrushDo)
            : kind == StealBlade ? (victim ? StealVictim : StealBladeDo) : kind == StealBlunt ? (victim ? StealVictim : StealBluntDo) : null;

        static readonly HashSet<string> Sided = new HashSet<string> { "lunge", "lunge_h", "stagger", "stagger_h", "lean", "lean_h", "sit", "sit_h" };
        /// <summary>The body-pose key as UnitSprites.Pose wants it: the facing ones carry _l / _r, crouch / kneel / lying do not.</summary>
        public static string BodyKey(string key, bool left) => key == null ? null : Sided.Contains(key) ? key + (left ? "_l" : "_r") : key;

        // ---- the steal's hands. The victim's weapon fist and support hand, in HIS frame (+x toward the executor, y down) ----
        /// <summary>His weapon fist: low in front at the end of his swing, then up between them wrestling, then flung back when it is torn away, then hanging.</summary>
        public static (float x, float y) VictimFist(float t)
        {
            if (t < 0.25f) return (14.5f, 11.5f);
            if (t < 0.85f) { float a = Sm((t - 0.25f) / 0.12f); return (Mathf.Lerp(14.5f, 12.5f, a) + 1.2f * a * Mathf.Sin(t * 30f), Mathf.Lerp(11.5f, 7.5f, a) + 1.4f * a * Mathf.Sin(t * 23f + 1f)); }
            float b = Sm((t - 0.85f) / 0.18f), c = Sm((t - 1.05f) / 0.35f);
            return (Mathf.Lerp(Mathf.Lerp(12.5f, 4.5f, b), 4f, c), Mathf.Lerp(Mathf.Lerp(7.5f, 5f, b), 10f, c));
        }
        public static (float x, float y) VictimSupport(float t)
        {
            if (t < 0.25f) return (10.5f, 10.5f);
            if (t < 0.85f) { float a = Sm((t - 0.25f) / 0.12f); return (Mathf.Lerp(10.5f, 10.2f, a), Mathf.Lerp(10.5f, 9.4f, a)); }
            float b = Sm((t - 0.85f) / 0.18f), c = Sm((t - 1.05f) / 0.35f);
            return (Mathf.Lerp(Mathf.Lerp(10.2f, 6f, b), 5f, c), Mathf.Lerp(Mathf.Lerp(9.4f, 6f, b), 10.5f, c));
        }

        /// <summary>The pose `t` seconds into this execution for the executor (victim = false) or the victim; false for an unknown kind. (relX, relY): from the executor's cell to the victim's, in character px, relX toward the victim.</summary>
        public static bool Sample(string kind, bool victim, float t, out Beat b, float relX = RelX, float relY = 0f)
        {
            b = default; var k = Track(kind, victim); if (k == null) return false;
            t = Mathf.Max(0f, t); int i = 0; while (i < k.Length - 1 && t >= k[i + 1].T) i++;
            var a = k[i]; var n = i + 1 < k.Length ? k[i + 1] : a;
            float u = n.T > a.T ? Mathf.Clamp01((t - a.T) / (n.T - a.T)) : 0f; u = Sm(u);
            b = new Beat { Off = Mathf.Lerp(a.Off, n.Off, u), Hx = Mathf.Lerp(a.Hx, n.Hx, u), Hy = Mathf.Lerp(a.Hy, n.Hy, u), Lean = Mathf.Lerp(a.Lean, n.Lean, u), Body = a.Body, HideWeapon = a.Hide };
            if (kind == Slash && victim)                                                     // both hands to his throat once the blade has gone through (blended in over 0.12 s)
            {
                var (cut, _, _) = Timing(kind); float k2 = Sm((t - cut) / 0.12f);
                if (k2 > 0f) { b.AbsK = k2; b.FistX = 9.4f + 0.3f * Mathf.Sin(t * 26f); b.FistY = 7.3f; b.SupX = 6.8f; b.SupY = 7.8f + 0.2f * Mathf.Sin(t * 19f); b.Sup = true; }
            }
            if (IsSteal(kind))
            {
                var (cut, death, total) = Timing(kind);
                if (victim) { var f = VictimFist(t); var s = VictimSupport(t); b.AbsK = 1f; b.FistX = f.x; b.FistY = f.y; b.SupX = s.x; b.SupY = s.y; b.Sup = true; }
                else
                {
                    // the executor's hands: on the victim's wrist until the wrench (he reaches for it first), then they hold the weapon
                    var f = VictimFist(t); var s = VictimSupport(t);
                    float fx = relX + (16f - f.x) - 1.0f, fy = relY + f.y + 0.8f, sx = relX + (16f - s.x) - 2.6f, sy = relY + s.y - 0.6f;   // (his frame is mirrored into ours, then a hand's width to our side)
                    float reach = Sm(t / 0.25f);
                    fx = Mathf.Lerp(11f, fx, reach); fy = Mathf.Lerp(10f, fy, reach); sx = Mathf.Lerp(8.5f, sx, reach); sy = Mathf.Lerp(9.8f, sy, reach);
                    if (t >= cut)
                    {
                        // from the wrench on: the weapon is his. Blade: back to his chest, then into the victim's. Blunt: up over his head, then down over the victim's.
                        bool blade = kind == StealBlade; float pull = Sm((t - cut) / 0.40f), hit = Sm((t - 1.25f) / 0.15f), rel = Sm((t - 1.70f) / 0.5f);
                        float f0x = blade ? 9.5f : 10.5f, f0y = blade ? 8.5f : 0.8f, s0x = blade ? 8f : 9.2f, s0y = blade ? 9.2f : 2.0f;
                        float f1x = relX - (blade ? 1.8f : 3.0f), f1y = relY + (blade ? 9.0f : 5.2f), s1x = relX - (blade ? 3.4f : 4.6f), s1y = relY + (blade ? 9.6f : 4.8f);
                        fx = Mathf.Lerp(Mathf.Lerp(fx, f0x, pull), f1x, hit); fy = Mathf.Lerp(Mathf.Lerp(fy, f0y, pull), f1y, hit);
                        sx = Mathf.Lerp(Mathf.Lerp(sx, s0x, pull), s1x, hit); sy = Mathf.Lerp(Mathf.Lerp(sy, s0y, pull), s1y, hit);
                        b.AbsK = 1f - rel;
                    }
                    else b.AbsK = 1f;
                    b.FistX = fx; b.FistY = fy; b.SupX = sx; b.SupY = sy; b.Sup = true;
                    if (t >= cut - 0.3f && t < cut) { b.Lean += 6f * Mathf.Sin((t - cut + 0.3f) / 0.3f * Mathf.PI); }   // the heave before it comes free
                }
            }
            return true;
        }

        // ---- the executor's FEET (Yan: "the executions are as much about the player's movement as they are about the enemy reaction"): where he is, in tiles, relative to where he stood when the execution began
        // (after the first slide in to CloseTo). `along` is toward the victim, `side` is to the right of that line (on screen with the victim to the right: down). Piecewise smooth.
        static readonly float[][] SlashMove = {   // t, along, side
            new[] { 0f, 0f, 0f }, new[] { 0.30f, -0.25f, 0f }, new[] { 0.50f, -0.45f, -0.10f },        // he coils BACK, away from him, the blade going up
            new[] { 0.62f, -0.45f, -0.10f },                                                            // a beat
            new[] { 0.74f, 0.05f, 0.35f },                                                              // and bursts forward and past him, the cut taken on the move
            new[] { 1.00f, 0f, 0.50f }, new[] { 2.20f, 0f, 0.50f } };                                   // out in front of him, watching him go
        static readonly float[][] CrushMove = {
            new[] { 0f, 0f, 0f }, new[] { 0.12f, -0.30f, 0f }, new[] { 0.28f, 0f, 0.15f }, new[] { 0.42f, 0f, 0.15f },   // back, then in for the knee
            new[] { 0.60f, -0.40f, 0f }, new[] { 0.70f, 0f, 0f }, new[] { 1.15f, 0f, 0f } };            // back again to gather, then in for the head
        static readonly float[][] StealMove = {
            new[] { 0f, 0f, 0f }, new[] { 0.25f, 0.03f, 0f }, new[] { 0.85f, 0f, 0f },                  // in on his wrist, braced (a sway is added)
            new[] { 1.00f, -0.40f, 0f }, new[] { 1.25f, -0.40f, 0f },                                   // the weapon tears free and he is hauled back with it
            new[] { 1.40f, 0f, 0f }, new[] { 2.20f, 0f, 0f } };                                         // and steps back in with the blow
        public static (float along, float side) Move(string kind, float t)
        {
            var k = kind == Slash ? SlashMove : kind == Crush ? CrushMove : IsSteal(kind) ? StealMove : null; if (k == null) return (0f, 0f);
            t = Mathf.Max(0f, t); int i = 0; while (i < k.Length - 1 && t >= k[i + 1][0]) i++;
            var a = k[i]; var n = i + 1 < k.Length ? k[i + 1] : a; float u = n[0] > a[0] ? Sm((t - a[0]) / (n[0] - a[0])) : 0f;
            float along = Mathf.Lerp(a[1], n[1], u), side = Mathf.Lerp(a[2], n[2], u);
            if (IsSteal(kind) && t >= 0.25f && t < 0.85f) along += 0.04f * Mathf.Sin(t * 30f);          // the wrestle rocks him to and fro
            return (along, side);
        }

        /// <summary>Where the weapon sits during the steal: the victim's own until `Timing.Cut`, the executor's after it. (false = the victim's hand.)</summary>
        public static bool WeaponWithExecutor(string kind, float t) => IsSteal(kind) && t >= Timing(kind).Cut;

        /// <summary>Blood: a slash's gush runs from the cut for a second (down the throat, between his fingers).</summary>
        public static bool Gushing(string kind, float t) { if (kind != Slash) return false; float c = Timing(kind).Cut; return t >= c && t < c + 1.0f; }
    }
}
