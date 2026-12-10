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
    public static partial class ExecPose
    {
        public struct Beat { public float Off, Hx, Hy, Lean; public string Body; public bool HideWeapon; public float AbsK, FistX, FistY, SupX, SupY; public bool Sup; public float Wx, Wy; public LimbSet Limbs; public float[] Lm; public bool HasParts { get { if (Limbs == null || Lm == null) return false; foreach (var v in Lm) if (v != 0f) return true; return false; } } }   // Limbs / Lm (2026-12-02, editor): parts cut out of the body sprite (rectangles of the 16 x 16 cell, each with a joint) and, per limb, its shift (px, y down) and turn (degrees, + = counter-clockwise) about the joint, in the unit's facing frame: UnitParts draws the body in pieces when any is set
    // Hd* / Lg* (2026-12-02, editor): the head's and the legs' own shift (px, y down) and turn (degrees, + = counter-clockwise) about the neck / the hip, in the unit's facing frame: UnitParts draws the body in three pieces when any is set
    // Wx / Wy (2026-12-02, editor): the weapon's own shift away from the fist, in the unit's facing frame (px)
        public const string Slash = "slash", Crush = "crush", StealBlade = "steal_blade", StealChop = "steal_chop", StealBlunt = "steal_blunt";
        /// <summary>Parses executions.json now (at start-up) instead of on the first execution, where the 118 KB parse stalled the frame for over a second in the editor.</summary>
        public static void Warm() => Has(Slash);
        public static bool Known(string kind) => kind == Slash || kind == Crush || IsSteal(kind) || Has(kind);
        /// <summary>StealBlade: a knife (a point: stabbed into the chest); StealChop: an axe or hatchet (an edge: chopped into the neck and shoulder); StealBlunt: a club (over the head).</summary>
        public static bool IsSteal(string kind) => kind == StealBlade || kind == StealChop || kind == StealBlunt;
        /// <summary>The weapon is left IN him (it stays through the fall and on the corpse).</summary>
        public static bool Embeds(string kind) => Has(kind) ? Data(kind).Embeds : kind == StealBlade || kind == StealChop;
        /// <summary>The moment the hands close on the attacker's wrist (a small hit-stop), or -1.</summary>
        public static float ContactAt(string kind) => Has(kind) ? Data(kind).Contact : IsSteal(kind) ? 0.55f : -1f;
        /// <summary>The character px from an executor's cell to the victim's when he stands at Execution.CloseTo (0.85 tiles).</summary>
        public const float RelX = 13.6f;

        /// <summary>When things happen, seconds after the start: `Cut` is the moment the blow crosses the target (the neck, the knee, the weapon changing hands), `Death` when he dies, `Total` when it is over.
        /// Slowed on purpose (Yan: "it needs to be slow enough to be readable").</summary>
        public static (float Cut, float Death, float Total) Timing(string kind) => Has(kind) ? Data(kind).Timing :
            kind == Slash ? (0.70f, 1.70f, 2.2f)
            : kind == Crush ? (0.26f, 0.72f, 1.15f)
            : (1.30f, 1.95f, 2.8f);                               // the steal: the catch alone takes over half a second (Yan: slower and clearer)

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
        // the steal: 0 - 0.55 the hands reach for his wrist, 0.55 - 0.70 they close on it, 0.70 - 1.30 the wrestle, 1.30 the weapon tears free (it is hidden until then), 1.30 - 1.75 it is drawn back / lifted,
        // 1.75 - 1.90 the blow, 1.95 he dies, 2.0 the executor's hand lets go (the weapon stays in a stab or a chop: it is the victim's ragdoll that carries it)
        static readonly K[] StealBladeDo = {
            P(0f, -25f, 0f, 0f, 4f, "lunge_h", true), P(0.55f, -25f, 0f, 0f, 6f, "lunge_h", true), P(0.70f, -25f, 0f, 0f, 6f, "crouch_h", true), P(1.29f, -25f, 0f, 0f, 6f, "crouch_h", true),
            P(1.30f, -25f, 0f, 0f, 6f, "crouch_h"),
            P(1.75f, 45f, 0f, 0f, 4f, "crouch_h"),                    // drawn back to his hip, level, pointing at him
            P(1.90f, 55f, 0f, 0f, -8f, "lunge_h"),                    // driven into the chest
            P(2.00f, 55f, 0f, 0f, -8f, "lunge", true),                // he lets go: it stays in the victim
            P(2.80f, -5f, 0f, -2f, 0f),
        };
        static readonly K[] StealChopDo = {
            P(0f, -25f, 0f, 0f, 4f, "lunge_h", true), P(0.55f, -25f, 0f, 0f, 6f, "lunge_h", true), P(0.70f, -25f, 0f, 0f, 6f, "crouch_h", true), P(1.29f, -25f, 0f, 0f, 6f, "crouch_h", true),
            P(1.30f, -25f, 0f, 0f, 6f, "crouch_h"),
            P(1.75f, -55f, 0f, 0f, 10f, "crouch_h"),                  // the axe up and back behind his head
            P(1.90f, 110f, 0f, 0f, -10f, "lunge_h"),                  // chopped down into the base of the neck
            P(2.00f, 110f, 0f, 0f, -10f, "lunge", true),
            P(2.80f, -5f, 0f, -2f, 0f),
        };
        static readonly K[] StealBluntDo = {
            P(0f, -25f, 0f, 0f, 4f, "lunge_h", true), P(0.55f, -25f, 0f, 0f, 6f, "lunge_h", true), P(0.70f, -25f, 0f, 0f, 6f, "crouch_h", true), P(1.29f, -25f, 0f, 0f, 6f, "crouch_h", true),
            P(1.30f, -25f, 0f, 0f, 6f, "crouch_h"),
            P(1.75f, -55f, 0f, 0f, 10f, "crouch_h"),                  // up and back behind his head
            P(1.90f, 95f, 0f, 0f, -10f, "lunge_h"),                   // down over his head
            P(2.30f, 95f, 0f, 0f, -10f, "lunge"),
            P(2.80f, -5f, 0f, -2f, 0f),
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
            P(0f, -60f, 0f, 0f, -4f, "crouch_h"),                     // his weapon up: the blow he is throwing
            P(0.30f, 130f, 3f, 2f, -6f, "lunge_h"),                   // down: it has come all the way round, at the end of his swing
            P(0.55f, 130f, 3f, 2f, -6f, "lunge_h"),
            P(0.75f, -25f, 0f, 0f, 8f, "lunge"),                      // pushed back up between them, both straining
            P(1.29f, -25f, 0f, 0f, 8f, "lunge"),
            P(1.40f, 0f, 0f, 0f, 8f, "stagger_h", true),              // disarmed: thrown back, but upright enough that the blow reaches him
            P(1.88f, 0f, 0f, 0f, 8f, "stagger_h", true),
            P(1.95f, 0f, 0f, 2f, 24f, "stagger", true),               // and it throws him back as it lands
        };

        static K[] Track(string kind, bool victim) =>
            kind == Slash ? (victim ? SlashVictim : SlashDo) : kind == Crush ? (victim ? CrushVictim : CrushDo)
            : kind == StealBlade ? (victim ? StealVictim : StealBladeDo) : kind == StealChop ? (victim ? StealVictim : StealChopDo) : kind == StealBlunt ? (victim ? StealVictim : StealBluntDo) : null;

        static readonly HashSet<string> Sided = new HashSet<string> { "lunge", "lunge_h", "stagger", "stagger_h", "lean", "lean_h", "sit", "sit_h" };
        /// <summary>The body-pose key as UnitSprites.Pose wants it: the facing ones carry _l / _r, crouch / kneel / lying do not.</summary>
        public static string BodyKey(string key, bool left) => key == null ? null : Sided.Contains(key) ? key + (left ? "_l" : "_r") : key;

        // ---- the steal's hands. The victim's weapon fist and support hand, in HIS frame (+x toward the executor, y down) ----
        /// <summary>His weapon fist: the down-swing (0 - 0.30), held low in front while the hands reach (to 0.70), then up between them wrestling (0.70 - 1.30), flung back when it is torn away, then hanging.</summary>
        public static (float x, float y) VictimFist(float t)
        {
            if (t < 0.30f) { float a0 = Sm(t / 0.30f); return (Mathf.Lerp(12.5f, 14.5f, a0), Mathf.Lerp(4.0f, 11.5f, a0)); }
            if (t < 0.70f) return (14.5f, 11.5f);
            if (t < 1.30f) { float a = Sm((t - 0.70f) / 0.15f); return (Mathf.Lerp(14.5f, 12.5f, a) + 1.2f * a * Mathf.Sin(t * 30f), Mathf.Lerp(11.5f, 7.5f, a) + 1.4f * a * Mathf.Sin(t * 23f + 1f)); }
            float b = Sm((t - 1.30f) / 0.18f), c = Sm((t - 1.50f) / 0.35f);
            return (Mathf.Lerp(Mathf.Lerp(12.5f, 4.5f, b), 4f, c), Mathf.Lerp(Mathf.Lerp(7.5f, 5f, b), 10f, c));
        }
        public static (float x, float y) VictimSupport(float t)
        {
            if (t < 0.30f) { float a0 = Sm(t / 0.30f); return (10.5f, Mathf.Lerp(8f, 10.5f, a0)); }
            if (t < 0.70f) return (10.5f, 10.5f);
            if (t < 1.30f) { float a = Sm((t - 0.70f) / 0.15f); return (Mathf.Lerp(10.5f, 10.2f, a), Mathf.Lerp(10.5f, 9.4f, a)); }
            float b = Sm((t - 1.30f) / 0.18f), c = Sm((t - 1.50f) / 0.35f);
            return (Mathf.Lerp(Mathf.Lerp(10.2f, 6f, b), 5f, c), Mathf.Lerp(Mathf.Lerp(9.4f, 6f, b), 10.5f, c));
        }

        /// <summary>The pose `t` seconds into this execution for the executor (victim = false) or the victim; false for an unknown kind. (relX, relY): from the executor's cell to the victim's, in character px, relX toward the victim.</summary>
        public static bool Sample(string kind, bool victim, float t, out Beat b, float relX = RelX, float relY = 0f)
        {
            if (Has(kind)) return DataSample(Data(kind), victim, t, out b, relX, relY);
            return LegacySample(kind, victim, t, out b, relX, relY);
        }
        static bool LegacySample(string kind, bool victim, float t, out Beat b, float relX, float relY)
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
                    // the executor's hands: they REACH for his wrist (0 - 0.55), CLOSE on it (0.55 - 0.70), hold it through the wrestle, and from the wrench on they have the weapon
                    var f = VictimFist(t); var s = VictimSupport(t);
                    float clamp = Sm((t - 0.55f) / 0.15f), offx = Mathf.Lerp(1.5f, 0.8f, clamp);                 // the hands close the last pixel or two on the wrist
                    float fx = relX + (16f - f.x) - offx, fy = relY + f.y + 0.8f, sx = relX + (16f - s.x) - (offx + 1.6f), sy = relY + s.y - 0.6f;   // (his frame is mirrored into ours, then a hand's width to our side)
                    float reach = Sm(t / 0.55f);
                    fx = Mathf.Lerp(11f, fx, reach); fy = Mathf.Lerp(10f, fy, reach); sx = Mathf.Lerp(8.5f, sx, reach); sy = Mathf.Lerp(9.8f, sy, reach);
                    b.AbsK = 1f;
                    if (t >= cut)
                    {
                        // from the wrench on: the weapon is his. The HANDS travel (not just the weapon turning on the spot): a stab is drawn back to the hip and driven straight out; a chop or a club is cocked behind
                        // the head and brought over the top in an arc down onto the victim.
                        float pull = Sm((t - cut) / 0.45f), hit = Sm((t - 1.75f) / 0.15f), rel = Sm((t - 2.05f) / 0.5f);
                        float f0x, f0y, s0x, s0y, f1x, f1y, s1x, s1y;
                        if (kind == StealBlade) { f0x = 4.0f; f0y = 9.0f; s0x = 2.6f; s0y = 9.6f; f1x = relX - 1.8f; f1y = relY + 9.0f; s1x = relX - 3.4f; s1y = relY + 9.6f; }
                        else if (kind == StealChop) { f0x = 5.5f; f0y = 0.5f; s0x = 4.0f; s0y = 1.6f; f1x = relX + 0.4f; f1y = relY + 0.4f; s1x = relX - 1.2f; s1y = relY + 1.2f; }   // (the axe's head, a hand's length out and down, lands at the base of his neck)
                        else { f0x = 5.5f; f0y = 0.5f; s0x = 4.0f; s0y = 1.6f; f1x = relX - 1.4f; f1y = relY + 3.5f; s1x = relX - 3.0f; s1y = relY + 3.9f; }
                        fx = Mathf.Lerp(fx, f0x, pull); fy = Mathf.Lerp(fy, f0y, pull); sx = Mathf.Lerp(sx, s0x, pull); sy = Mathf.Lerp(sy, s0y, pull);
                        if (hit > 0f)
                        {
                            if (kind == StealBlade) { fx = Mathf.Lerp(fx, f1x, hit); fy = Mathf.Lerp(fy, f1y, hit); sx = Mathf.Lerp(sx, s1x, hit); sy = Mathf.Lerp(sy, s1y, hit); }
                            else   // an arc up and over: a quadratic Bezier through a control point high above him
                            {
                                float bu = hit, bv = 1f - hit; float cx = (f0x + f1x) * 0.5f + 3.0f, cy = Mathf.Min(f0y, f1y) - 7.5f, csx = cx - 1.6f, csy = cy + 1.1f;
                                fx = bv * bv * f0x + 2f * bv * bu * cx + bu * bu * f1x; fy = bv * bv * f0y + 2f * bv * bu * cy + bu * bu * f1y;
                                sx = bv * bv * s0x + 2f * bv * bu * csx + bu * bu * s1x; sy = bv * bv * s0y + 2f * bv * bu * csy + bu * bu * s1y;
                            }
                        }
                        b.AbsK = 1f - rel;
                    }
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
            new[] { 0f, 0f, 0f }, new[] { 0.55f, 0.02f, 0f }, new[] { 1.30f, 0f, 0f },                  // in on his wrist, braced (a sway is added)
            new[] { 1.45f, -0.40f, 0f }, new[] { 1.75f, -0.40f, 0f },                                   // the weapon tears free and he is hauled back with it
            new[] { 1.90f, 0f, 0f }, new[] { 2.80f, 0f, 0f } };                                         // and steps back in with the blow
        /// <summary>2026-12-02 (Yan: "make both bodies movable"): where the VICTIM's body is, in tiles from where he stood when the execution began: along = away from the executor (+) / toward him (-), side = to the right of that line
        /// (y down, as Move). Data only: the built-in tracks never moved him. Execution.Tick carries him there with Rt.SetSlide, so the hitbox and every view follow like any walking body.</summary>
        public static (float along, float side) VictimMove(string kind, float t) => Has(kind) ? DataMoveV(Data(kind), t) : (0f, 0f);
        /// <summary>The kinds in the data that are not one of the five the game triggers itself: animations made in the editor (see Execution.PlayCustom).</summary>
        public static List<string> CustomKinds() { var r = new List<string>(); foreach (var k in DataKinds) if (k != Slash && k != Crush && !IsSteal(k)) r.Add(k); return r; }
        /// <summary>2026-12-02: the executor may walk THROUGH the victim (a dodge that ends behind him); Rt.MoveBy then ignores the body gap. Data only (`passThrough`).</summary>
        public static bool PassThrough(string kind) => Has(kind) && Data(kind).PassThrough;
        /// <summary>2026-12-02: `victimTurns: false` - the victim keeps facing where he faced when it began (a shot from behind: he does not spin round to look at the man behind him). Data only.</summary>
        public static bool VictimKeepsFacing(string kind) => Has(kind) && Data(kind).VictimKeepsFacing;
        /// <summary>2026-12-02: the kill takes the victim's head off (the ragdoll tears the head, blood sprays, UnitMotionView gib 3). Data only (`headOff`).</summary>
        public static bool HeadOff(string kind) => Has(kind) && Data(kind).HeadOff;
        // ---- 2026-12-02 (Yan: "i don't know if the current placement will follow in other shotgun models since some are longer and shorter"): an animation tuned with one gun (`gunRef`) adapts to whatever gun the executor holds ----
        // Two things depend on the gun: where its fore-end is (the support hand) and how far its muzzle is from the grip (how close he must stand to put the barrel on a head). The grip is the weapon's pivot, so the fist is
        // already right. Lengths come from WeaponArt.GripOf ([grip x, y, support x, y, muzzle x, y] in the gun picture's virtual px: 2 of them are 1 character px) times the long-gun boost.
        static (float sx, float sy, float reach, bool ok) GunShape(string cat, string key)
        {
            var g = WeaponArt.GripOf(cat, key); if (g == null || g.Length < 6 || float.IsNaN(g[2]) || float.IsNaN(g[4])) return (0f, 0f, 0f, false); float b = WeaponArt.Boost(cat) * 0.5f;
            return ((g[2] - g[0]) * b, (g[3] - g[1]) * b, (g[4] - g[0]) * b, true);
        }
        /// <summary>How far the support hand must move (character px, in the cell, y down) to sit on the fore-end of THIS gun instead of the reference gun's, given the weapon's angle and whether the unit faces left. (0, 0) with no reference or no support point.</summary>
        public static (float x, float y) GunSupportDelta(string kind, string cat, string key, float deg, bool left)
        {
            if (!Has(kind) || Data(kind).GunRefKey == null) return (0f, 0f); var d = Data(kind); var a = GunShape(cat, key); var r = GunShape(d.GunRefCat, d.GunRefKey); if (!a.ok || !r.ok) return (0f, 0f);
            float dx = a.sx - r.sx, dy = a.sy - r.sy, rad = deg * Mathf.Deg2Rad, ly = left ? dy : -dy, wx = dx * Mathf.Cos(rad) - ly * Mathf.Sin(rad), wy = dx * Mathf.Sin(rad) + ly * Mathf.Cos(rad);   // (the picture's y is down, Unity's up; a left-facing unit's gun is drawn flipped)
            return (wx, -wy);
        }
        /// <summary>2026-12-03: `victimGun: true` - the victim holds a gun in this kind (the _vgun kinds): whatever gun he really has, his support hand goes to ITS fore-end (ForeEnd).</summary>
        public static bool VictimGun(string kind) => Has(kind) && Data(kind).VictimGun;
        /// <summary>Where the support hand sits relative to the main hand (character px, in the cell, y down) for THIS gun at this angle: the grip-to-fore-end vector turned like GunSupportDelta does. ok = false for a gun with no support point (a sidearm).</summary>
        public static (float x, float y, bool ok) ForeEnd(string cat, string key, float deg, bool left)
        {
            var a = GunShape(cat, key); if (!a.ok) return (0f, 0f, false);
            float rad = deg * Mathf.Deg2Rad, ly = left ? a.sy : -a.sy, wx = a.sx * Mathf.Cos(rad) - ly * Mathf.Sin(rad), wy = a.sx * Mathf.Sin(rad) + ly * Mathf.Cos(rad);
            return (wx, -wy, true);
        }
        /// <summary>2026-12-03 (Yan: sync the victim's hand to the gun's fixed points): `victimGunRef` = the gun the victim's poses were tuned with. The fist moves along the gun's axis so THIS gun's muzzle is where the reference gun's was (character px, in the cell, y down; at most 6 px).</summary>
        public static (float x, float y) VictimReachShift(string kind, string cat, string key, float deg)
        {
            if (!Has(kind) || Data(kind).VGunRefKey == null) return (0f, 0f); var d = Data(kind); var a = GunShape(cat, key); var r = GunShape(d.VGunRefCat, d.VGunRefKey); if (!a.ok || !r.ok) return (0f, 0f);
            float s = Mathf.Clamp(r.reach - a.reach, -6f, 6f), rad = deg * Mathf.Deg2Rad; return (s * Mathf.Cos(rad), -s * Mathf.Sin(rad));
        }
        /// <summary>How far (tiles, + = toward the victim) the executor must stand differently so THIS gun's muzzle is where the reference gun's was: it eases in over 0.12 s from `reachFrom` and holds to the end.</summary>
        public static float ReachDelta(string kind, float t, string cat, string key)
        {
            if (!Has(kind) || Data(kind).GunRefKey == null) return 0f; var d = Data(kind); var a = GunShape(cat, key); var r = GunShape(d.GunRefCat, d.GunRefKey); if (!a.ok || !r.ok) return 0f;
            return (r.reach - a.reach) / 16f * Sm((t - d.ReachFrom) / 0.12f);
        }
        /// <summary>2026-12-03: the class a VICTIM'S weapon routes by: ClassOf, except that a long melee weapon (grip to tip 22 px or more in the weapon's own picture: bat, machete, fire axe, sledgehammer) is "melee_long" - it reaches further than a knife, so a kind can back the executor off deeper
        /// (the data's routes: `"sidearm": {"melee_long": "dodge_shot_long"}`); with no route for it, it falls back to the class's `*` as before.</summary>
        public static string VictimClassOf(Weapon w)
        {
            var c = ClassOf(w); if ((c != "melee_blade" && c != "melee_blunt") || w?.Db == null) return c;
            var (cat, key) = WeaponArt.Identify(w.Db); var g = WeaponArt.GripOf(cat, key); return g != null && g.Length >= 5 && g[4] - g[0] >= 22f ? "melee_long" : c;
        }
        /// <summary>2026-12-02: a weapon's class for the routes: "unarmed", "melee_blade", "melee_blunt", or the gun category ("sidearm", "smg", "shotgun", "assault", "sniper", "heavy").</summary>
        public static string ClassOf(Weapon w)
        {
            if (w == null) return "unarmed";
            if (CombatRules.IsMelee(w)) return Melee.For(w).Blade ? "melee_blade" : "melee_blunt";
            return WeaponArt.Identify(w.Db).cat ?? "unarmed";
        }
        /// <summary>The animation for this pair of classes: the data's routes (victim-specific first, then "*"), else the built-in melee ones, else "generic" (the old E execution). Only a kind that exists comes back (or "generic").</summary>
        public static string Route(string execClass, string victimClass)
        {
            string r = null;
            if (Routes.TryGetValue(execClass, out var m) && ((victimClass != null && m.TryGetValue(victimClass, out r)) || m.TryGetValue("*", out r))) { }
            if (r == null) r = execClass == "melee_blade" ? Slash : execClass == "melee_blunt" ? Crush : "generic";
            return r == "generic" || Known(r) ? r : "generic";
        }
        /// <summary>The key of the gun this kind was tuned with (`gunRef`), or null.</summary>
        public static string GunRefOf(string kind) => Has(kind) ? Data(kind).GunRefKey : null;
        public static Ev[] EventsOf(string kind) => Has(kind) ? Data(kind).Events : new Ev[0];
        public static bool VictimMoves(string kind) => Has(kind) && Data(kind).VFeet.Length > 0;
        public static (float along, float side) Move(string kind, float t)
        {
            if (Has(kind)) return DataMove(Data(kind), t);
            var k = kind == Slash ? SlashMove : kind == Crush ? CrushMove : IsSteal(kind) ? StealMove : null; if (k == null) return (0f, 0f);
            t = Mathf.Max(0f, t); int i = 0; while (i < k.Length - 1 && t >= k[i + 1][0]) i++;
            var a = k[i]; var n = i + 1 < k.Length ? k[i + 1] : a; float u = n[0] > a[0] ? Sm((t - a[0]) / (n[0] - a[0])) : 0f;
            float along = Mathf.Lerp(a[1], n[1], u), side = Mathf.Lerp(a[2], n[2], u);
            if (IsSteal(kind) && t >= 0.70f && t < 1.30f) along += 0.03f * Mathf.Sin(t * 30f);          // the wrestle rocks him to and fro
            return (along, side);
        }

        /// <summary>Where the weapon sits during the steal: the victim's own until `Timing.Cut`, the executor's after it. (false = the victim's hand.)</summary>
        public static bool WeaponWithExecutor(string kind, float t) => Has(kind) ? (Data(kind).WeaponMoves && t >= Data(kind).Timing.Cut) : IsSteal(kind) && t >= Timing(kind).Cut;

        /// <summary>Blood: a slash's gush runs from the cut for a second (down the throat, between his fingers).</summary>
        public static bool Gushing(string kind, float t) { if (Has(kind)) { var d = Data(kind); return d.GushLen > 0f && t >= d.Timing.Cut && t < d.Timing.Cut + d.GushLen; } if (kind != Slash) return false; float c = Timing(kind).Cut; return t >= c && t < c + 1.0f; }
    }
}
