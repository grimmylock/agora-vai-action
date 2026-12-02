// 2026-12-02 (Yan's three executions): the scripted poses of an execution, for the executor and the victim, as keyframes in the same terms HeldPoseMath.MeleeFrame already uses
// - (off: the weapon's turn in degrees, hx/hy: where the fist is, lean: the body's tilt) plus a body-pose key (UnitSprites.PoseKeys: crouch, kneel, lean, lunge, stagger...).
// Pure and time-based (seconds since the execution began), so the harness can test it and a render can draw it. The numbers are borrowed from the existing moves (sweep, ankle reap, overhead slam,
// guard, broken guard, the Visor's execution pose), see HeldPoseMath.Moves; HeldPoseMath.MeleeFrame takes a Beat instead of the swing when Melee.Charge.ScriptKind is set.
// 1 Slash (a blade): the enemy's arm is up (guard broken), the executor winds up high, sweeps round at neck height, the blade passes through the neck, blood runs down, he falls.
// 2 Crush (a blunt weapon): a low swing at the knee, he drops to his knees, an overhead blow to the head.
// 3 Steal (the executor has no melee weapon in hand and is attacked): he catches the swinging arm, wrenches the weapon away, drives it into the chest (blade) or over the head (blunt).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class ExecPose
    {
        public struct Beat { public float Off, Hx, Hy, Lean; public string Body; public bool HideWeapon; }
        public const string Slash = "slash", Crush = "crush", StealBlade = "steal_blade", StealBlunt = "steal_blunt";
        public static bool Known(string kind) => kind == Slash || kind == Crush || kind == StealBlade || kind == StealBlunt;

        /// <summary>When things happen, seconds after the start: `Cut` is the moment the blow crosses the target (the neck, the knee, the weapon changing hands), `Death` when he dies, `Total` when it is over.</summary>
        public static (float Cut, float Death, float Total) Timing(string kind) =>
            kind == Slash ? (0.36f, 0.55f, 0.95f)
            : kind == Crush ? (0.26f, 0.72f, 1.15f)
            : (0.22f, 0.72f, 1.2f);

        struct K { public float T, Off, Hx, Hy, Lean; public string Body; public bool Hide; }
        static K P(float t, float off, float hx, float hy, float lean, string body = null, bool hide = false) => new K { T = t, Off = off, Hx = hx, Hy = hy, Lean = lean, Body = body, Hide = hide };

        // ---- the executor ----
        static readonly K[] SlashDo = {
            P(0f, -5f, 0f, -2f, 0f),
            P(0.24f, -135f, -3f, -6f, 5f, "crouch_h"),               // wound up: the blade behind him, the fist high (the sweep's start, a hand higher so it comes round at the neck)
            P(0.31f, -140f, -3f, -6f, 6f, "crouch_h"),               // a beat at the top
            P(0.40f, -275f, 5f, -6f, -8f, "lunge_h"),                 // the sweep: round in front at neck height (the blade crosses the neck at 0.36)
            P(0.55f, -275f, 5f, -5f, -8f, "lunge"),
            P(0.95f, -5f, 0f, -2f, 0f),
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
        static readonly K[] StealBladeDo = {
            P(0f, -95f, 1f, -4f, 2f, "crouch_h", true),               // both hands up to catch the arm (his weapon is still in his own hand)
            P(0.22f, -95f, 1f, -4f, 2f, "crouch_h"),                  // it is in the executor's hands now
            P(0.52f, -70f, 0f, -2f, 3f, "crouch_h"),                  // the wrestle (shaken in Sample)
            P(0.58f, 45f, -3f, 0f, 4f, "crouch_h"),                   // pulled back to the hip: the stab
            P(0.70f, 55f, 5f, 0f, -8f, "lunge_h"),                    // driven into the chest
            P(0.95f, 55f, 5f, 0f, -8f, "lunge"),
            P(1.2f, -5f, 0f, -2f, 0f),
        };
        static readonly K[] StealBluntDo = {
            P(0f, -95f, 1f, -4f, 2f, "crouch_h", true),
            P(0.22f, -95f, 1f, -4f, 2f, "crouch_h"),
            P(0.52f, -70f, 0f, -2f, 3f, "crouch_h"),
            P(0.60f, -150f, -2f, -7f, 10f, "crouch_h"),               // lifted overhead
            P(0.70f, 95f, 3f, 2f, -10f, "lunge_h"),                   // down over his head
            P(0.95f, 95f, 3f, 2f, -10f, "lunge"),
            P(1.2f, -5f, 0f, -2f, 0f),
        };

        // ---- the victim ----
        static readonly K[] SlashVictim = {
            P(0f, -60f, -2f, -7f, 12f, "stagger_h"),                  // the broken guard: the weapon arm knocked up, rocked back
            P(0.30f, -60f, -2f, -7f, 12f, "stagger"),
            P(0.40f, -30f, -4f, -9f, 24f, "stagger_h"),               // the head thrown back as the blade goes through
            P(0.55f, 20f, -3f, -3f, 32f, "stagger"),                  // the arm drops slack
        };
        static readonly K[] CrushVictim = {
            P(0f, -60f, -2f, -7f, 12f, "stagger_h"),
            P(0.24f, -60f, -2f, -7f, 12f, "stagger"),
            P(0.30f, -10f, -2f, -2f, 15f, "kneel"),                   // the knee gives: down on it
            P(0.42f, 20f, 0f, 2f, 22f, "kneel_h"),                    // the head hangs
            P(0.72f, 20f, 0f, 3f, 26f, "kneel_h"),
        };
        static readonly K[] StealVictim = {
            P(0f, 130f, 3f, 2f, -6f, "lunge_h"),                      // his swing, at its end
            P(0.22f, 130f, 3f, 2f, -6f, "lunge_h"),
            P(0.30f, -5f, 0f, 0f, 10f, "stagger_h", true),            // disarmed: empty hands, thrown forward
            P(0.72f, 0f, 0f, 2f, 20f, "stagger", true),
        };

        static K[] Track(string kind, bool victim) =>
            kind == Slash ? (victim ? SlashVictim : SlashDo) : kind == Crush ? (victim ? CrushVictim : CrushDo)
            : kind == StealBlade ? (victim ? StealVictim : StealBladeDo) : kind == StealBlunt ? (victim ? StealVictim : StealBluntDo) : null;

        static readonly HashSet<string> Sided = new HashSet<string> { "lunge", "lunge_h", "stagger", "stagger_h", "lean", "lean_h", "sit", "sit_h" };
        /// <summary>The body-pose key as UnitSprites.Pose wants it: the facing ones carry _l / _r, crouch / kneel / lying do not.</summary>
        public static string BodyKey(string key, bool left) => key == null ? null : Sided.Contains(key) ? key + (left ? "_l" : "_r") : key;

        /// <summary>The pose `t` seconds into this execution for the executor (victim = false) or the victim; false for an unknown kind.</summary>
        public static bool Sample(string kind, bool victim, float t, out Beat b)
        {
            b = default; var k = Track(kind, victim); if (k == null) return false;
            t = Mathf.Max(0f, t); int i = 0; while (i < k.Length - 1 && t >= k[i + 1].T) i++;
            var a = k[i]; var n = i + 1 < k.Length ? k[i + 1] : a;
            float u = n.T > a.T ? Mathf.Clamp01((t - a.T) / (n.T - a.T)) : 0f; u = u * u * (3f - 2f * u);
            b = new Beat { Off = Mathf.Lerp(a.Off, n.Off, u), Hx = Mathf.Lerp(a.Hx, n.Hx, u), Hy = Mathf.Lerp(a.Hy, n.Hy, u), Lean = Mathf.Lerp(a.Lean, n.Lean, u), Body = a.Body, HideWeapon = a.Hide };
            if ((kind == StealBlade || kind == StealBlunt) && t >= 0.22f && t < 0.52f)            // the wrestle: both sets of hands fight over it
            { float w = Mathf.Sin(t * 45f); if (victim) { b.Lean += 3f * w; } else { b.Off += 12f * w; b.Hx += 1f * w; } }
            return true;
        }

        /// <summary>Where the weapon sits during the steal: the victim's own until `Timing.Cut`, the executor's after it. (false = the victim's hand.)</summary>
        public static bool WeaponWithExecutor(string kind, float t) => (kind == StealBlade || kind == StealBlunt) && t >= Timing(kind).Cut;

        /// <summary>A slash cuts through the neck: from `From` to `To` the head and the body are drawn as two pieces (the blade passes between them) and the head is pushed `Shove` character pixels back and up.</summary>
        public static bool SplitNeck(string kind, float t, out float shove)
        {
            shove = 0f; if (kind != Slash) return false;
            var (cut, death, _) = Timing(kind);
            if (t < cut - 0.08f || t >= death) return false;
            shove = t < cut ? 0f : Mathf.Lerp(0f, 2.5f, Mathf.Clamp01((t - cut) / 0.12f));
            return true;
        }

        /// <summary>Blood: `Gush` runs from the cut for 0.35 s (a neck, running down); `Knee` is a splash at the knee strike; `Head` at the overhead blow and at a steal's blow.</summary>
        public static bool Gushing(string kind, float t) { if (kind != Slash) return false; float c = Timing(kind).Cut; return t >= c && t < c + 0.35f; }
    }
}
