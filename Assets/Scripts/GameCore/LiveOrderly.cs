// 2026-12-31 (Yan: "you can do the orderly bossfight that was scrapped, bring him back as a boss after burning the hives in the morgue"): the Orderly as a model posed every frame: a man bent over backwards on four long limbs, his head hanging, two arms that end in bone saws,
// a body bag for wings and a pole with a bag of blood in his spine. View only, like LivePallidElder.cs: OrderlyFrame.cs keeps the fight. It reads what he winds up (BossFrame, the host's or a friend's mirror of it) and the slashes that leave him (BulletKit: the same on every machine).
// Every move can be told by the body alone:
//  fan: both saws flung wide open | cross: both high over his head, crossed | draw: sunk back on his haunches, the pole bent back like a catapult | rake: one saw stood in the floor, low as a sprinter | rain: up on his hind legs, the head whipped up
//  curtain: crouched, both saws hooked into the floor at his sides | spiral: wound up small, saws folded in, then out and round | drip: flat on the floor, the saws round the bag | the wave of a crack: on his toes, saws straight up at the ceiling
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveOrderly
    {
        /// <summary>The live Orderly instead of the old sprite (on since 2026-12-31; the Testing Ground can switch it off); the host's goes to a friend (Net.EncodeSnapshot).</summary>
        public static bool On = true;
        static LiveRig _rig; static bool _tried; const float Unit = 32f, Sin = 0.5f, FallFrom = 0.9f, FallFor = 0.45f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = true; _rig = null; _tried = false; Forget(); }
        public static void Forget() { _b = null; ForgetFx(); }
        static LiveRig Get() { if (_rig == null && !_tried) { _tried = true; _rig = LiveRig.Load("orderly_boss"); } return _rig; }

        // ---- what the body can do ----
        /// <summary>One saw arm: how steep each bone stands (0 level, + up; past a quarter turn it leans back), Out how far the whole arm is swung outward, Cut the blade more than that, Roll the blade about itself.</summary>
        internal struct Arm { public float U, F, B, Out, Cut, Roll; public static Arm Mix(in Arm a, in Arm b, float t) => new Arm { U = Mathf.Lerp(a.U, b.U, t), F = Mathf.Lerp(a.F, b.F, t), B = Mathf.Lerp(a.B, b.B, t), Out = Mathf.Lerp(a.Out, b.Out, t), Cut = Mathf.Lerp(a.Cut, b.Cut, t), Roll = Mathf.Lerp(a.Roll, b.Roll, t) }; }
        /// <summary>Hips: the waist moved; Bow, Tip, Turn: the pelvis; Bend, Lean, Twist: the chest against it; Nod, Side, Tilt: the head (0 as it hangs at rest, + Nod = the crown swung back under him); Pole: leaning forward; Wing: 0 as at rest to 1 spread; Fr, Fl, Hr, Hl: each hand moved from where it stands; Heel.</summary>
        internal struct Act
        {
            public P Hips, Fr, Fl, Hr, Hl; public Arm R, L; public float Bow, Tip, Turn, Bend, Lean, Twist, Nod, Side, Tilt, Pole, Wing, Heel;
            static P Mid(P a, P b, float t) => a + (b - a) * t;
            public static Act Mix(in Act a, in Act b, float t) { t = Mathf.Clamp01(t); return new Act { Hips = Mid(a.Hips, b.Hips, t), Fr = Mid(a.Fr, b.Fr, t), Fl = Mid(a.Fl, b.Fl, t), Hr = Mid(a.Hr, b.Hr, t), Hl = Mid(a.Hl, b.Hl, t), R = Arm.Mix(a.R, b.R, t), L = Arm.Mix(a.L, b.L, t), Bow = Mathf.Lerp(a.Bow, b.Bow, t), Tip = Mathf.Lerp(a.Tip, b.Tip, t), Turn = Mathf.Lerp(a.Turn, b.Turn, t), Bend = Mathf.Lerp(a.Bend, b.Bend, t), Lean = Mathf.Lerp(a.Lean, b.Lean, t), Twist = Mathf.Lerp(a.Twist, b.Twist, t), Nod = Mathf.Lerp(a.Nod, b.Nod, t), Side = Mathf.Lerp(a.Side, b.Side, t), Tilt = Mathf.Lerp(a.Tilt, b.Tilt, t), Pole = Mathf.Lerp(a.Pole, b.Pole, t), Wing = Mathf.Lerp(a.Wing, b.Wing, t), Heel = Mathf.Lerp(a.Heel, b.Heel, t) }; }
        }
        static P V(float x, float y, float z) => new P(x, y, z);
        static Arm Ar(float u, float f, float b, float out_, float cut = 0f, float roll = 0f) => new Arm { U = u * Mathf.Deg2Rad, F = f * Mathf.Deg2Rad, B = b * Mathf.Deg2Rad, Out = out_ * Mathf.Deg2Rad, Cut = cut * Mathf.Deg2Rad, Roll = roll * Mathf.Deg2Rad };
        internal static Act Stand => new Act { R = Ar(-34f, 63f, -52f, 15f, -10f), L = Ar(-30f, 68f, -48f, 15f, -10f) };
        internal static readonly string[] Names = { "stand", "fan", "cross", "draw", "rake", "rain", "curtain", "spiral", "drip", "wave" };
        /// <summary>A move at its fullest wind-up.</summary>
        internal static Act Wound(string move)
        {
            var a = Stand; switch (move)
            {
                case "fan": a.Hips = V(-9f, 0f, -6f); a.Bow = -0.10f; a.R = Ar(12f, 28f, 14f, 78f, 26f, 80f); a.L = Ar(12f, 28f, 14f, 78f, 26f, 80f); a.Wing = 0.5f; a.Nod = -0.25f; a.Pole = -0.12f; break;
                case "cross": a.Hips = V(-12f, 0f, 2f); a.Bow = -0.26f; a.R = Ar(58f, 98f, 132f, -6f, -26f); a.L = Ar(58f, 98f, 132f, -6f, -26f); a.Nod = -0.35f; a.Wing = 0.3f; a.Heel = 0.12f; a.Pole = -0.2f; break;
                case "draw": a.Hips = V(-15f, 0f, -20f); a.Bow = -0.20f; a.Pole = -0.95f; a.R = Ar(-45f, 30f, -30f, 40f); a.L = Ar(40f, 125f, 165f, 0f, 0f); a.Wing = -0.35f; a.Nod = 0.25f; a.Fr = V(5f, -5f, 0f); a.Fl = V(5f, 5f, 0f); break;
                case "rake": a.Hips = V(-13f, 0f, -21f); a.Bow = 0.16f; a.Lean = 0.12f; a.R = Ar(-38f, -28f, -66f, 34f, 0f); a.L = Ar(48f, 118f, 155f, 20f, 0f); a.Nod = 0.35f; a.Pole = -0.35f; a.Wing = 0.25f; a.Hr = V(-8f, -3f, 0f); a.Hl = V(9f, 3f, 0f); break;
                case "rain": a.Hips = V(-15f, 0f, 6f); a.Bow = -0.62f; a.Bend = -0.12f; a.R = Ar(20f, 65f, 95f, 74f, 0f, 40f); a.L = Ar(20f, 65f, 95f, 74f, 0f, 40f); a.Nod = 0.75f; a.Wing = 0.9f; a.Fr = V(-2f, 0f, 34f); a.Fl = V(-6f, 0f, 27f); a.Pole = 0.3f; a.Heel = 0.05f; break;
                case "curtain": a.Hips = V(1f, 0f, -24f); a.Bow = 0.10f; a.R = Ar(-32f, -14f, -72f, 72f, 0f); a.L = Ar(-32f, -14f, -72f, 72f, 0f); a.Nod = 0.30f; a.Wing = -0.2f; a.Pole = 0.35f; a.Fr = V(4f, 6f, 0f); a.Fl = V(4f, -6f, 0f); break;
                case "spiral": a.Hips = V(-2f, 0f, -17f); a.Twist = -0.55f; a.R = Ar(-15f, 82f, -86f, -12f, -14f); a.L = Ar(-15f, 82f, -86f, -12f, -14f); a.Nod = 0.55f; a.Side = -0.5f; a.Wing = -0.55f; a.Fr = V(-9f, 3f, 0f); a.Fl = V(-9f, -3f, 0f); a.Hr = V(9f, 3f, 0f); a.Hl = V(9f, -3f, 0f); a.Pole = 0.15f; break;
                case "drip": a.Hips = V(-2f, 0f, -29f); a.Bow = -0.05f; a.R = Ar(62f, 118f, 172f, 12f, 8f); a.L = Ar(62f, 118f, 172f, 12f, 8f); a.Pole = 0.05f; a.Nod = 0.45f; a.Wing = -0.5f; a.Fr = V(9f, -9f, 0f); a.Fl = V(9f, 9f, 0f); a.Hr = V(-7f, -8f, 0f); a.Hl = V(-7f, 8f, 0f); break;
                case "pass": a.Hips = V(-12f, 0f, -22f); a.Bow = 0.12f; a.R = Ar(10f, 56f, 14f, 42f, 2f, 80f); a.L = Ar(10f, 56f, 14f, 42f, 2f, 80f); a.Wing = 0.1f; a.Nod = -0.5f; a.Pole = -0.5f; a.Hr = V(-7f, -3f, 0f); a.Hl = V(7f, 3f, 0f); break;
                case "cutr": a.Hips = V(-9f, 0f, -8f); a.Bow = -0.08f; a.Twist = -0.70f; a.R = Ar(12f, 34f, 40f, 96f, 24f, 60f); a.L = Ar(-20f, 70f, -10f, -4f); a.Nod = -0.3f; a.Side = 0.35f; a.Wing = 0.5f; a.Pole = -0.3f; a.Fl = V(6f, 3f, 0f); break;
                case "cutl": a.Hips = V(-6f, 0f, -8f); a.Bow = -0.08f; a.Twist = 0.70f; a.L = Ar(12f, 34f, 40f, 96f, 24f, 60f); a.R = Ar(-20f, 70f, -10f, -4f); a.Nod = -0.3f; a.Side = -0.35f; a.Wing = 0.5f; a.Pole = -0.3f; a.Fr = V(6f, -3f, 0f); break;
                case "chop": a.Hips = V(-13f, 0f, 3f); a.Bow = -0.34f; a.R = Ar(64f, 100f, 128f, 6f, -20f); a.L = Ar(64f, 100f, 128f, 6f, -20f); a.Nod = -0.5f; a.Wing = 0.9f; a.Heel = 0.15f; a.Pole = -0.3f; a.Fr = V(-2f, 0f, 14f); a.Fl = V(-2f, 0f, 14f); break;
                case "wave": a.Hips = V(-2f, 0f, 8f); a.Bow = -0.14f; a.Bend = -0.10f; a.R = Ar(66f, 84f, 82f, 24f, -10f); a.L = Ar(66f, 84f, 82f, 24f, -10f); a.Nod = -0.5f; a.Wing = 1f; a.Heel = 0.30f; a.Pole = -0.25f; break;
            }
            return a;
        }
        /// <summary>The same move as it lets go.</summary>
        internal static Act Loosed(string move)
        {
            var a = Stand; switch (move)
            {
                case "fan": a.Hips = V(8f, 0f, -9f); a.Bow = 0.07f; a.R = Ar(-16f, -4f, -10f, -12f, -34f, 80f); a.L = Ar(-8f, 6f, 0f, -12f, -34f, 80f); a.Wing = -0.1f; a.Nod = 0.30f; a.Pole = 0.35f; break;
                case "cross": a.Hips = V(9f, 0f, -17f); a.Bow = 0.16f; a.R = Ar(-24f, -16f, -34f, 2f, -30f); a.L = Ar(-24f, -16f, -34f, 2f, -30f); a.Nod = 0.42f; a.Pole = 0.5f; a.Wing = 0.4f; break;
                case "draw": a.Hips = V(5f, 0f, -3f); a.Bow = 0.10f; a.Pole = 1.05f; a.R = Ar(-40f, 40f, -40f, 44f); a.L = Ar(5f, 40f, 5f, 10f); a.Nod = -0.45f; a.Wing = 0.35f; break;
                case "rake": a.Hips = V(9f, 0f, -15f); a.Bow = 0.14f; a.Lean = 0.14f; a.R = Ar(-42f, -40f, -44f, 16f, 0f); a.L = Ar(30f, 105f, 150f, 26f, 0f); a.Nod = 0.75f; a.Pole = -0.75f; a.Wing = 0.8f; break;
                case "rain": a.Hips = V(-6f, 0f, 9f); a.Bow = -0.70f; a.Bend = -0.16f; a.R = Ar(10f, 30f, 25f, 82f, 0f, 40f); a.L = Ar(10f, 30f, 25f, 82f, 0f, 40f); a.Nod = -1.15f; a.Wing = 0.7f; a.Fr = V(6f, -6f, 36f); a.Fl = V(2f, 6f, 30f); a.Pole = -0.5f; break;
                case "curtain": a.Hips = V(-3f, 0f, 3f); a.Bow = -0.18f; a.R = Ar(26f, 48f, 40f, 88f, 12f, 30f); a.L = Ar(26f, 48f, 40f, 88f, 12f, 30f); a.Nod = -0.55f; a.Wing = 0.8f; a.Pole = -0.35f; break;
                case "spiral": a.Hips = V(0f, 0f, -11f); a.R = Ar(-4f, 2f, -4f, 52f, 6f, 80f); a.L = Ar(-4f, 2f, -4f, 52f, 6f, 80f); a.Nod = -0.45f; a.Wing = 0.7f; a.Pole = -0.30f; break;
                case "drip": a.Hips = V(0f, 0f, 1f); a.Bow = -0.10f; a.R = Ar(20f, 80f, 40f, 40f); a.L = Ar(20f, 80f, 40f, 40f); a.Nod = -0.6f; a.Wing = 0.6f; break;
                case "pass": a.Hips = V(8f, 0f, -20f); a.Bow = 0.10f; a.R = Ar(-14f, 24f, -18f, 20f, -8f, 80f); a.L = Ar(-14f, 24f, -18f, 9f, -4f, 80f); a.Wing = -0.2f; a.Nod = -0.75f; a.Pole = -0.8f; break;
                case "cutr": a.Hips = V(10f, 0f, -13f); a.Bow = 0.12f; a.Twist = 0.62f; a.R = Ar(-20f, 14f, -22f, -14f, -16f, 80f); a.L = Ar(20f, 80f, 60f, 50f); a.Nod = 0.25f; a.Side = -0.5f; a.Wing = 0.1f; a.Pole = 0.4f; a.Fr = V(12f, 2f, 0f); break;
                case "cutl": a.Hips = V(10f, 0f, -13f); a.Bow = 0.12f; a.Twist = -0.62f; a.L = Ar(-20f, 14f, -22f, -14f, -16f, 80f); a.R = Ar(20f, 80f, 60f, 50f); a.Nod = 0.25f; a.Side = 0.5f; a.Wing = 0.1f; a.Pole = 0.4f; a.Fl = V(12f, -2f, 0f); break;
                case "chop": a.Hips = V(13f, 0f, -24f); a.Bow = 0.24f; a.R = Ar(-34f, -26f, -46f, 6f, -10f); a.L = Ar(-34f, -26f, -46f, 6f, -10f); a.Nod = 0.5f; a.Wing = 0.6f; a.Pole = 0.8f; a.Fr = V(10f, -6f, 0f); a.Fl = V(10f, 6f, 0f); break;
                case "wave": a.Hips = V(4f, 0f, -25f); a.Bow = 0.08f; a.R = Ar(-38f, -26f, -70f, 28f, 0f); a.L = Ar(-38f, -26f, -70f, 28f, 0f); a.Nod = 0.4f; a.Wing = 0.6f; a.Pole = 0.7f; a.Fr = V(7f, -8f, 0f); a.Fl = V(7f, 8f, 0f); break;
            }
            return a;
        }
        /// <summary>Running like vermin: the body slung low between the limbs, saws folded back along it, the head thrown up to see.</summary>
        static Act Scuttle => new Act { Hips = V(3f, 0f, -15f), Bow = 0.06f, R = Ar(16f, 128f, 164f, 26f), L = Ar(16f, 128f, 164f, 26f), Nod = -0.45f, Pole = -0.55f, Wing = -0.35f, Fr = V(5f, -7f, 0f), Fl = V(5f, 7f, 0f), Hr = V(-4f, -7f, 0f), Hl = V(-4f, 7f, 0f) };
        static Act Falls => new Act { R = Ar(40f, 80f, 60f, 60f), L = Ar(48f, 88f, 70f, 60f), Wing = 1.1f, Nod = -0.6f, Pole = 0.4f, Fr = V(10f, -6f, 14f), Fl = V(12f, 6f, 10f), Hr = V(-8f, -6f, 12f), Hl = V(-10f, 6f, 8f), Heel = 0.7f };
        static Act Landed => new Act { Hips = V(5f, 0f, -36f), Bow = 0.16f, R = Ar(-30f, 20f, -40f, 50f), L = Ar(-30f, 20f, -40f, 50f), Wing = -0.2f, Nod = 0.6f, Pole = 0.7f, Fr = V(9f, -9f, 0f), Fl = V(9f, 9f, 0f), Hr = V(-6f, -7f, 0f), Hl = V(-6f, 7f, 0f) };
        /// <summary>Bunched up on all four before he leaps or flies: as low as he goes, weight back, wings lifting off him.</summary>
        static Act Coiled => new Act { Hips = V(-11f, 0f, -29f), Bow = 0.16f, R = Ar(30f, 128f, 160f, 34f), L = Ar(30f, 128f, 160f, 34f), Wing = 0.9f, Nod = -0.2f, Pole = -0.8f, Fr = V(6f, -7f, 0f), Fl = V(6f, 7f, 0f), Hr = V(9f, -6f, 0f), Hl = V(9f, 6f, 0f) };
        /// <summary>The kick: every limb he pushed off with trails out behind.</summary>
        static Act Kicked => new Act { Hips = V(5f, 0f, 6f), Bow = -0.12f, R = Ar(30f, 60f, 40f, 24f), L = Ar(30f, 60f, 40f, 24f), Wing = 1.2f, Nod = -0.7f, Pole = -0.9f, Fr = V(-4f, -3f, 8f), Fl = V(-4f, 3f, 8f), Hr = V(-22f, -3f, 6f), Hl = V(-22f, 3f, 6f), Heel = 0.9f };
        /// <summary>Hanging under his wings, limbs loose, both saws straight down.</summary>
        static Act Hangs => new Act { Hips = V(0f, 0f, 3f), Bow = 0.10f, R = Ar(-56f, -34f, -64f, 22f), L = Ar(-56f, -34f, -64f, 22f), Nod = 0.15f, Pole = -0.45f, Fr = V(4f, -5f, 12f), Fl = V(1f, 5f, 8f), Hr = V(-12f, -5f, 8f), Hl = V(-9f, 5f, 4f), Heel = 0.8f };
        /// <summary>Low over the floor, both saws hanging in front of him and out to the sides.</summary>
        static Act Reaps => new Act { Hips = V(2f, 0f, 2f), Bow = 0.12f, R = Ar(-40f, -50f, -34f, 26f, 2f, 60f), L = Ar(-40f, -50f, -34f, 26f, 2f, 60f), Nod = -0.6f, Pole = -0.6f, Fr = V(-2f, -5f, 15f), Fl = V(-5f, 5f, 13f), Hr = V(-16f, -5f, 12f), Hl = V(-13f, 5f, 9f), Heel = 0.9f };
        /// <summary>Coming down on you: limbs reaching for the floor, saws thrown up over him.</summary>
        static Act Dives => new Act { Hips = V(4f, 0f, 2f), Bow = 0.05f, R = Ar(62f, 100f, 128f, 30f), L = Ar(62f, 100f, 128f, 30f), Wing = 0.5f, Nod = -0.9f, Pole = 0.3f, Fr = V(15f, -8f, 6f), Fl = V(15f, 8f, 6f), Hr = V(4f, -7f, 13f), Hl = V(4f, 7f, 13f), Heel = 0.3f };
        static readonly string[] Winds_ = { null, "pass", "cutr", null, null, "rake" }, Goes_ = { null, "!pass", null, null, null, "!rake" }, Raised = { "cutr", "cutl", "cutr", "chop" }, Cuts_ = { "!cutr", "!cutl", "!cutr", "!chop" };
        /// <summary>What a leg of his way shows when it is a blow (OrderlySaws.cs), else null.</summary>
        static string Saws(float now) { var l = OrderlyRoach.Now; int h = Mathf.Min(l.Hole, 5); switch (l.Kind) { case OrderlyRoach.Way.Wind: return Winds_[h]; case OrderlyRoach.Way.Rush: return Goes_[h]; case OrderlyRoach.Way.Cut: h = Mathf.Min(h, 3); return now - l.Born < OrderlyRoach.CutHits - 0.10f ? Raised[h] : Cuts_[h]; case OrderlyRoach.Way.Stuck: return l.Hole == OrderlyRoach.Pin ? "pin" : l.Hole == OrderlyRoach.Leap ? "floor" : l.Hole == OrderlyRoach.Rail ? "in" : l.Hole == OrderlyRoach.Reel ? "reel" : "breath"; } return null; }
        /// <summary>Hanging on his own saws: pulls, gives up for a moment, pulls again. v: seconds stuck, left: seconds to go.</summary>
        static Act Caught(bool wall, float v, float left)
        {
            float pull = Mathf.Clamp01(Mathf.Sin(v * 8.5f) * 1.6f) * Mathf.Clamp01((v - 0.35f) / 0.2f); var a = new Act(); if (wall) { a.Hips = V(6f - 9f * pull, 0f, -14f + 3f * pull); a.Bow = 0.10f - 0.12f * pull; a.R = Ar(4f, -6f + 10f * pull, -2f, 4f, 0f); a.L = Ar(-34f, 30f, -40f, 46f); a.Twist = 0.25f; a.Nod = 0.3f - 0.8f * pull; a.Pole = 0.5f - 0.9f * pull; a.Wing = 0.2f + 0.6f * pull; a.Fr = V(8f, -4f, 0f); a.Fl = V(8f, 4f, 0f); }
            else { a.Hips = V(5f - 6f * pull, 0f, -17f + 6f * pull); a.Bow = 0.20f - 0.16f * pull; a.R = Ar(4f, -34f, -80f, 20f); a.L = Ar(4f, -34f, -80f, 20f); a.Nod = 0.55f - 0.7f * pull; a.Pole = 0.6f - 0.9f * pull; a.Wing = 0.1f + 0.7f * pull; a.Fr = V(9f, -9f, 0f); a.Fl = V(9f, 9f, 0f); a.Hr = V(-5f, -6f, 0f); a.Hl = V(-5f, 6f, 0f); }
            return left < 0.22f ? Act.Mix(Coiled, a, left / 0.22f) : a;
        }
        /// <summary>Over somebody he has thrown down: hands at both sides of them, the saws working and coming closer. k: 0 just landed to 1 closed.</summary>
        static Act Holds(float r, float k)
        {
            float saw = Mathf.Sin(r * 17f), fight = 0.5f * Mathf.Sin(r * 23f) + 0.5f * Mathf.Sin(r * 31f + 1f); var a = new Act { Hips = V(9f, 1.6f * fight, -13f), Bow = 0.16f, Tip = 0.05f * fight, Twist = 0.05f * fight, Nod = -0.35f - 0.12f * saw, Pole = 0.35f, Wing = 0.8f + 0.12f * fight, Fr = V(13f, -9f, 0f), Fl = V(13f, 9f, 0f), Hr = V(6f, -7f, 0f), Hl = V(6f, 7f, 0f) };
            var up = Ar(34f, 62f, -22f, 58f, -30f, 60f); var shut = Ar(-6f, 10f, -46f, 16f, -34f, 60f); a.R = Arm.Mix(up, shut, k); a.L = a.R; a.R.B += 0.16f * saw; a.L.B -= 0.16f * saw; a.R.U += 0.05f * saw; a.L.U -= 0.05f * saw; return a;
        }
        static Act Flinch => new Act { Hips = V(-9f, 0f, -4f), Bow = -0.15f, Lean = -0.12f, R = Ar(10f, 95f, 60f, 58f), L = Ar(-30f, 95f, 30f, 40f), Nod = -0.9f, Tilt = 0.5f, Side = 0.4f, Pole = -0.55f, Wing = 0.8f };
        /// <summary>His end, by seconds: he jerks up, one front hand folds under him, then the hind ones; the saws drop, the pole tips over, he lies on his folded limbs.</summary>
        internal const float Sinks = 1.25f;
        static Act Dying(float s)
        {
            var jerk = Flinch; jerk.Hips.z = 4f; jerk.Nod = -1.2f; jerk.Wing = 1.1f; var knee = new Act { Hips = V(5f, -4f, -22f), Bow = 0.24f, Tip = -0.16f, R = Ar(-40f, 10f, -48f, 40f), L = Ar(30f, 90f, 70f, 50f), Nod = 0.5f, Tilt = 0.3f, Pole = 0.35f, Wing = 0.4f, Fr = V(-14f, -10f, 0f), Fl = V(3f, 6f, 0f) };
            var down = new Act { Hips = V(2f, -5f, -47f), Bow = 0.03f, Tip = -0.13f, R = Ar(-62f, -14f, -20f, 62f, 0f, 60f), L = Ar(-55f, -12f, -16f, 40f, 0f, 60f), Nod = 1.05f, Side = 0.4f, Tilt = 0.5f, Pole = 1.25f, Wing = -0.35f, Fr = V(7f, -17f, 0f), Fl = V(16f, 14f, 0f), Hr = V(-8f, -14f, 0f), Hl = V(-15f, 13f, 0f) }; var rest = down; rest.Wing = -0.6f; rest.Nod = 1.2f; rest.Hips.z = -48f;
            if (s < 0.24f) return Act.Mix(Stand, jerk, LiveGaunt.Ease(s / 0.16f)); if (s < 0.72f) return Act.Mix(jerk, knee, LiveGaunt.Ease((s - 0.24f) / 0.34f)); if (s < Sinks) { float u = (s - 0.72f) / (Sinks - 0.72f); return Act.Mix(knee, down, u * u); } if (s < Sinks + 0.16f) { var hop = down; float w = Mathf.Sin((s - Sinks) / 0.16f * Mathf.PI); hop.Hips.z += 3f * w; hop.Wing += 0.4f * w; return hop; } return Act.Mix(down, rest, (s - Sinks - 0.16f) / 1.0f);
        }

        // ---- the skeleton ----
        static readonly M[] Turns = new M[32]; static readonly P[] To = new P[32], Vs = new P[2048], Ns = new P[2048];
        static M Aim(P rest, float steep, float round, float roll) { float e0 = Mathf.Atan2(rest.z, Mathf.Sqrt(rest.x * rest.x + rest.y * rest.y)), y0 = Mathf.Atan2(rest.y, rest.x); return M.Sz(round) * M.Sy(-steep) * M.Sx(roll) * M.Sy(e0) * M.Sz(-y0); }
        static void Pose(LiveRig g, in Act a, P[] foot, float[] yaw, float heelUp, float[] lifted, bool skin = true)
        {
            float K = g.K; var J = g.J; var hips = M.Sz(a.Turn) * M.Sx(a.Tip) * M.Sy(a.Bow); var chest = hips * M.Sz(a.Twist) * M.Sx(a.Lean) * M.Sy(a.Bend); var w = J[0] + a.Hips * K; Turns[1] = hips; To[1] = w; Turns[0] = chest; To[0] = w;
            var head = M.Sz(a.Turn + a.Twist + a.Side) * M.Sy(a.Nod) * M.Sx(a.Tilt); var at = chest * (J[2] - J[0]) + w; for (int i = 0; i < 3; i++) { float u = (i + 1) / 4f; var t = M.Sz(a.Turn + a.Twist + a.Side * u) * M.Sy(Mathf.Lerp(a.Bow + a.Bend, a.Nod, u)) * M.Sx(Mathf.Lerp(a.Tip + a.Lean, a.Tilt, u)); Turns[2 + i] = t; To[2 + i] = at; at = t * (J[3 + i] - J[2 + i]) + at; } Turns[5] = Turns[6] = head; To[5] = at; To[6] = head * (J[6] - J[5]) + at;
            Turns[7] = chest * M.Sy(a.Pole * 0.8f + 0.05f * Mathf.Sin(_sway * 1.3f)) * M.Sx(0.05f * Mathf.Sin(_sway)); To[7] = chest * (J[7] - J[0]) + w; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1f : -1f, f = a.Wing + 0.05f * Mathf.Sin(_sway * 0.9f + i * 1.7f); Turns[8 + i] = hips * M.Sz(-s * 0.55f * f) * M.Sy(0.42f * f) * M.Sx(-s * 0.35f * f); To[8 + i] = hips * (J[8 + i] - J[1]) + w; }
            for (int i = 0; i < 2; i++) { int k = 26 + i * 3; float s = i == 0 ? -1f : 1f; var r = i == 0 ? a.R : a.L; var tip = g.Nose; if (i == 1) tip.y = -tip.y; Turns[k] = chest * Aim(J[k + 1] - J[k], r.U, s * r.Out, 0f); To[k] = chest * (J[k] - J[0]) + w; Turns[k + 1] = chest * Aim(J[k + 2] - J[k + 1], r.F, s * r.Out, 0f); To[k + 1] = Turns[k] * (J[k + 1] - J[k]) + To[k]; Turns[k + 2] = chest * Aim(tip - J[k + 2], r.B, s * (r.Out + r.Cut), s * r.Roll); To[k + 2] = Turns[k + 1] * (J[k + 2] - J[k + 1]) + To[k + 1]; }
            for (int k = 0; k < 4; k++) { int b = 10 + k * 4; bool front = k < 2; var top = (front ? chest : hips) * (J[b] - J[0]) + w; float out_ = k % 2 == 0 ? -1f : 1f, heel = heelUp + a.Heel + lifted[k] * 0.5f; g.Leg(b, top, foot[k], front ? heel : -heel, M.Sz(yaw[k]), new P(front ? 0.35f : -0.35f, out_ * 0.6f, 1f), Turns, To); }
            if (skin) g.Skin(Turns, To, Vs, Ns, _burst ? -4.2f * K : 0.5f * K * Mathf.Sin(_sway * 2f));
        }
        /// <summary>The point of a saw (0 right, 1 left), in his own space.</summary>
        static P Tip(LiveRig g, int i) { var q = g.Nose; if (i == 1) q.y = -q.y; int k = 28 + i * 3; return Turns[k] * (q - g.J[k]) + To[k]; }
        /// <summary>The bag on its hook.</summary>
        static P BagAt(LiveRig g) => Turns[7] * (new P(-46f, -1f, 138f) * g.K - g.J[7]) + To[7];

        // ---- how he is now ----
        struct Foot { public bool Up; public float X, Y, Yaw, FromX, FromY, FromYaw, T, Long; }
        sealed class Body
        {
            public Mutant Of; public float At = -9f, X, Y, Vx, Vy, Yaw, Turn, Life, Gait, Born, WindAt = -9f, WindLong = 0.6f, LooseAt = -9f, LastShot = -9f, ShotWay = float.NaN, HurtAt = -9f, LandAt = -9f, Died = -9f, Look, Lift, Fire, Drip, Swing, SwingV, Trail, Air, Stuck, Stride, Vz, Pitch, Slid; public byte Wall; public bool Hang, Crawl, Gone; public OrderlyRoach.Way Way_; public int Phase; public bool Set, Winds, Falling, Dead, Jumped, Drips, Dash, Went; public string Kind = "", Shown_, Mark_; public Act Now, From; public float Blend = 1f; public readonly Foot[] Feet = new Foot[4];
            public readonly P[] Spot = new P[4], Set_ = new P[4]; public readonly float[] Hop = new float[4], Way = new float[4], Lifted = new float[4];
        }
        static Body _b; static float _sway; static bool _burst; static Mutant _burstOf;
        /// <summary>The bag has gone (CombatFxView, on every machine, from the effect the host sends).</summary>
        internal static void BagGone() { var b = _b; if (b == null || _burst) return; _burst = true; _burstOf = b.Of; _spill = true; }
        static P Home(LiveRig g, int k) { var j = g.J[10 + k * 4 + 3]; return new P(j.x, j.y, 0f); }
        static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t);
        static void Shots(Body b, float now)
        {
            b.Fire = 0f; for (int i = 0; i < BulletKit.Count; i++) { ref var q = ref BulletKit.Pool[i]; if (q.Look != BulletKit.Blood || q.Kind == BulletKit.Drop || q.Kind == BulletKit.Stone) continue; float dx = q.Ox * Unit - b.X, dy = -q.Oy * Unit / Sin - b.Y; if (dx * dx + dy * dy * 0.25f > 190f * 190f) continue; if (q.Born > now) b.Fire = Mathf.Max(b.Fire, q.Born - now); else if (q.Born > b.LastShot) { b.LastShot = q.Born; float way = Mathf.Atan2(-Mathf.Sin(q.Ang * Mathf.Deg2Rad) / Sin, Mathf.Cos(q.Ang * Mathf.Deg2Rad)); if (float.IsNaN(b.ShotWay) || Mathf.Abs(LiveGaunt.Wrap(way - b.ShotWay)) < 0.8f) b.ShotWay = way; } }
        }
        static Body Tick(Mutant m, LiveRig g, float now)
        {
            var b = _b; if (b == null || b.Of != m) { if (b == null || now - b.At > 5f) ForgetFx(); if (_burstOf != m) _burst = false; b = _b = new Body { Of = m, Born = now }; if (m.Hp < m.MaxHp) b.Born = now - 9f; } if (b.Set && now == b.At) return b;
            var f = OrderlyFrame.Shown; var (cx, cy) = Rt.Centre(m); float x = cx * Unit, y = -cy * Unit / Sin, dt = now - b.At; bool has = LiveMutants.Prey(m, cx, cy, out float px, out float py); float tx = px * Unit, ty = -py * Unit / Sin;
            if (!b.Set || dt < 0f || dt > 0.4f) { b.Set = true; b.X = x; b.Y = y; b.Vx = b.Vy = 0f; b.Phase = f?.Phase ?? 0; b.Yaw = has ? Mathf.Atan2(ty - y, tx - x) : 0f; b.Turn = 0f; dt = 0f; Ground(b, g); b.Now = b.From = Stand; b.Blend = 1f; }
            float jx = x - b.X, jy = (y - b.Y) * Sin; if (dt > 0f && !b.Jumped && jx * jx + jy * jy > 32f * 32f) { b.Jumped = true; x = b.X; y = b.Y; } else b.Jumped = false;          // (the rush: his place has jumped, the slide that carries him there starts with the next picture)
            bool roach = OrderlyRoach.On && !(f?.Drained ?? true); var way_ = roach ? OrderlyRoach.Now.Kind : OrderlyRoach.Way.Stop; { float air = roach ? OrderlyRoach.At(now).z : 0f; if (dt > 0f) b.Vz += ((air - b.Air) / dt - b.Vz) * Soft(dt, 0.05f); b.Air = air; } bool walls = roach && OrderlyRoach.Walled; if (walls) b.Wall = OrderlyRoach.Now.Side; b.Stuck = Mathf.MoveTowards(b.Stuck, walls ? 1f : 0f, dt / (walls ? 0.16f : 0.22f)); b.Gone = way_ == OrderlyRoach.Way.Pipe; bool hang = way_ == OrderlyRoach.Way.Drop || way_ == OrderlyRoach.Way.Fly; if (b.Hang && !hang) { b.LandAt = now; b.SwingV -= 5.5f; Ground(b, g); } b.Hang = hang; b.Slid = way_ == OrderlyRoach.Way.Land && dt > 0f ? 1f : 0f; if (b.Slid > 0f) for (int k = 0; k < 4; k++) { b.Feet[k].X += x - b.X; b.Feet[k].Y += y - b.Y; } bool crawl = walls || way_ == OrderlyRoach.Way.In || way_ == OrderlyRoach.Way.Out || b.Gone; if (b.Crawl && !crawl && !hang) Ground(b, g); b.Crawl = crawl; b.Way_ = way_;
            float past = now - b.Born; bool falling = past < FallFrom + FallFor && past >= 0f; if (dt > 0f) { float s = Soft(dt, 0.07f), vx = (x - b.X) / dt, vy = (y - b.Y) / dt, was = b.Vx * Mathf.Cos(b.Yaw) + b.Vy * Mathf.Sin(b.Yaw); b.Vx += (vx - b.Vx) * s; b.Vy += (vy - b.Vy) * s; float gain = b.Vx * Mathf.Cos(b.Yaw) + b.Vy * Mathf.Sin(b.Yaw) - was; b.SwingV += gain * 0.020f - (b.Swing * 60f + b.SwingV * 5f) * dt; b.Swing = Mathf.Clamp(b.Swing + b.SwingV * dt, -0.6f, 0.6f); }          // (the head and the bag swing after him)
            b.At = now; b.Life += dt; b.X = x; b.Y = y; { float t = Mathf.Clamp01((past - FallFrom) / FallFor); b.Lift = falling ? 11f * (1f - t * t) : 0f; } bool dead = f == null || f.Unit != m || f.Drained; if (dead && !b.Dead) { b.Dead = true; b.Died = now; b.From = b.Now; b.Blend = 0f; } if (!dead) b.Dead = false; if (!falling && b.Falling) { b.LandAt = now; Ground(b, g); } b.Falling = falling;
            float fast = Mathf.Sqrt(b.Vx * b.Vx + b.Vy * b.Vy * Sin * Sin) / Unit; string show = null; float u = 0f, r = 0f; if (!b.Dead && f != null)
            {
                Shots(b, now); bool winds = f.Winding; if (winds && !b.Winds) { b.WindAt = now; b.Kind = f.Doing == "" ? "wave" : f.Doing; b.WindLong = f.Doing == "" ? f.PulseWind : OrderlyFrame.WindOf(f.Doing); b.LooseAt = -9f; b.ShotWay = float.NaN; } if (!winds && b.Winds) b.LooseAt = now; b.Winds = winds; if (f.Phase > b.Phase) b.HurtAt = now; b.Phase = f.Phase;
                float hold = b.Kind == "wave" || b.Kind == "rain" ? 0.7f : b.Kind == "cross" || b.Kind == "curtain" || b.Kind == "draw" || b.Kind == "drip" ? 0.5f : 0.3f; if (falling) show = "air"; else if (hang) show = way_ == OrderlyRoach.Way.Fly ? "fly" : "leap"; else if (way_ == OrderlyRoach.Way.Coil) show = "coil"; else if (walls) show = OrderlyRoach.Now.Kind == OrderlyRoach.Way.Cling && OrderlyRoach.Now.Hole == OrderlyRoach.Drip ? "sip" : "wall"; else if (way_ == OrderlyRoach.Way.Land || way_ != OrderlyRoach.Way.Stuck && now - b.LandAt < (roach ? 0.3f : 0.6f)) { show = "land"; r = now - b.LandAt; } else if (roach && (show = Saws(now)) != null) { var l = OrderlyRoach.Now; r = now - l.Born; u = l.Kind == OrderlyRoach.Way.Wind ? OrderlyRoach.K(now) : 0f; if (l.Kind == OrderlyRoach.Way.Cut && show[0] == '!') r -= OrderlyRoach.CutHits - 0.10f; } else if (now - b.HurtAt < 0.32f) { show = "hurt"; r = now - b.HurtAt; } else if (winds) { show = b.Kind; u = (now - b.WindAt) / b.WindLong; } else if (b.LooseAt > 0f && (now - b.LooseAt < hold || b.Kind == "rake" && fast > 4.6f && now - b.LooseAt < 3f || b.Kind != "rake" && b.Kind != "curtain" && (b.Fire > 0f && b.Fire < 0.8f || now - b.LastShot < 0.2f))) { show = "!" + b.Kind; r = now - b.LooseAt; }
            }
            if (show != b.Shown_) { b.From = b.Now; b.Blend = 0f; b.Shown_ = show; }
            // ---- which way: at you; walking and rushing, the way he goes; while he slashes round himself, after the slashes ----
            float want = b.Yaw, top = 2.6f; bool spins = show == "!spiral" && !float.IsNaN(b.ShotWay), runs = fast > 0.8f; if (!b.Dead && has) want = Mathf.Atan2(ty - y, tx - x); if (roach && (runs || walls || crawl) && show != null && show[0] != '!') { } if (way_ == OrderlyRoach.Way.Coil && !walls || way_ == OrderlyRoach.Way.Wind || way_ == OrderlyRoach.Way.Cut) { var l = OrderlyRoach.Now; want = Mathf.Atan2(-(l.By - l.Ay) / Sin, l.Bx - l.Ax); top = 12f; } else if (way_ == OrderlyRoach.Way.Rush) { want = Mathf.Atan2(b.Vy, b.Vx); top = fast > 3f ? 12f : 0f; } else if (way_ == OrderlyRoach.Way.Land || way_ == OrderlyRoach.Way.Stuck) top = 0f; else if (walls || b.Stuck > 0.5f && show == "wall") { float along = b.Wall == 2 ? b.Vx / Unit : b.Vy * Sin / Unit, vz = b.Vz; if (along * along + vz * vz > 1f) want = b.Wall == 2 ? Mathf.Atan2(vz, along) : b.Wall == 0 ? Mathf.Atan2(along, -vz) : Mathf.Atan2(along, vz); else if (has) { float to_ = b.Wall == 2 ? tx - x : ty - y; want = b.Wall == 2 ? Mathf.Atan2(-0.8f, Mathf.Sign(to_)) : b.Wall == 0 ? Mathf.Atan2(Mathf.Sign(to_), 0.8f) : Mathf.Atan2(Mathf.Sign(to_), -0.8f); } top = 14f; } else if ((hang || crawl) && runs) { want = Mathf.Atan2(b.Vy, b.Vx); top = 14f; } else if (show == "!rake" && runs) { want = Mathf.Atan2(b.Vy, b.Vx); top = 9f; } else if (spins) { want = b.ShotWay; top = 3.2f; } else if (show == null && runs) { want = Mathf.Atan2(b.Vy, b.Vx); top = roach ? 16f : 5f; } else if (roach && show == null) top = 7f; else if (show != null && show[0] == '!' || b.Dead || falling) top = 0f;
            float off = LiveGaunt.Wrap(want - b.Yaw); b.Turn += (Mathf.Clamp(off * (spins ? 9f : roach ? 16f : 5f), -top, top) - b.Turn) * Soft(dt, roach ? 0.025f : 0.08f); b.Yaw = LiveGaunt.Wrap(b.Yaw + b.Turn * dt); float see = 0f; if (!b.Dead && has) see = Mathf.Clamp(LiveGaunt.Wrap(Mathf.Atan2(ty - y, tx - x) - b.Yaw), -1.0f, 1.0f); if (spins || show == "!rake") see = 0f; b.Look += (see - b.Look) * Soft(dt, 0.14f);
            // ---- the pose ----
            Act to; float shake = 0f; if (b.Dead) to = Dying(now - b.Died); else if (show == null) { to = Stand; if (runs) { float q = Mathf.Clamp01((fast - 0.8f) / 1.6f), h = Mathf.Clamp01((fast - 3.2f) / 1f); to.Hips.z -= 5f * q + 6f * h; to.Hips.x += 4f * h; to.Bow += 0.05f * q + 0.05f * h; to.R = Arm.Mix(to.R, Ar(4f, 74f, 0f, 34f), h); to.L = Arm.Mix(to.L, Ar(-6f, 66f, -14f, 34f), h); to.Pole -= 0.25f * h; to.Wing += 0.35f * h; if (roach) to = Act.Mix(to, Scuttle, Mathf.Clamp01((fast - 3f) / 3f)); } else if (roach) to = Act.Mix(Scuttle, Stand, 0.35f); }
            else if (show == "air") to = Falls; else if (show == "wall") { to = Scuttle; to.Nod = way_ == OrderlyRoach.Way.Cling ? -0.9f : 0.1f; to.Wing = way_ == OrderlyRoach.Way.Cling ? 0.25f + 0.25f * Mathf.Sin(now * 23f) : -0.2f; } else if (show == "sip") { to = Wound("drip"); float q = Mathf.Sin(now * 5f); to.Hips.z += 6f + 2f * q; to.R.Out -= 0.16f * q; to.L.Out -= 0.16f * q; to.Pole = 0.25f + 0.08f * q; to.Nod = 0.9f; to.Wing = -0.2f; } else if (show == "pin") to = Holds(r, Mathf.Clamp01(r / OrderlyRoach.PinLong)); else if (show == "coil") { to = Coiled; shake = OrderlyRoach.K(now); if (walls) to.Wing = 0.2f; else to.Wing += 0.25f * Mathf.Sin(now * 60f) * shake; } else if (show == "leap") { float k = OrderlyRoach.K(now); to = Act.Mix(Kicked, Dives, LiveGaunt.Ease((k - 0.15f) / 0.45f)); if (OrderlyRoach.Now.Hole == OrderlyRoach.Leap && k > 0.72f) { var hit = Ar(8f, -30f, -78f, 18f); float w = LiveGaunt.Ease((k - 0.72f) / 0.2f); to.R = Arm.Mix(to.R, hit, w); to.L = Arm.Mix(to.L, hit, w); } } else if (show == "fly" && OrderlyRoach.Now.Hole == OrderlyRoach.Swoop) { float k = OrderlyRoach.K(now), w = Mathf.Cos(OrderlyRoach.Beat(now)); to = Act.Mix(Kicked, Reaps, LiveGaunt.Ease((k - 0.12f) / 0.2f)); if (k > 0.88f) to = Act.Mix(to, Dives, (k - 0.88f) / 0.12f); to.Wing = 0.6f - 0.95f * w; to.Hips.z += 2f * w; } else if (show == "fly") { float k = OrderlyRoach.K(now); to = k < 0.68f ? Act.Mix(Kicked, Hangs, LiveGaunt.Ease((k - 0.10f) / 0.18f)) : Act.Mix(Hangs, Dives, LiveGaunt.Ease((k - 0.68f) / 0.22f)); float w = Mathf.Cos(OrderlyRoach.Beat(now)), row = 1f - Mathf.Clamp01((k - 0.70f) / 0.12f); to.Wing = Mathf.Lerp(1.15f, 0.55f - 1.05f * w, row); to.Hips.z += 2f * w * row; to.Hr.x += 3f * w * row; to.Hl.x += 3f * w * row; } else if (show == "floor" || show == "in") to = Caught(show == "in", r, OrderlyRoach.Now.Long - r); else if (show == "reel") { to = Flinch; float w = 1f - Mathf.Clamp01((OrderlyRoach.Now.Long - r) / 0.3f); to.Tilt += 0.4f * Mathf.Sin(r * 9f); to.Lean += 0.14f * Mathf.Sin(r * 7f); to.Hips.y += 5f * Mathf.Sin(r * 7f); to.Hips.z -= 10f * Mathf.Clamp01(r / 0.5f); to = Act.Mix(to, Scuttle, w); } else if (show == "breath") to = Act.Mix(Loosed("cutr"), Scuttle, LiveGaunt.Ease(r / 0.45f)); else if (show == "land") to = roach ? Act.Mix(Landed, Scuttle, LiveGaunt.Ease((r - 0.24f) / 0.26f)) : Act.Mix(Landed, Stand, LiveGaunt.Ease((r - 0.16f) / 0.44f)); else if (show == "hurt") to = Act.Mix(Flinch, Stand, LiveGaunt.Ease((r - 0.14f) / 0.18f)); else if (show[0] != '!') { to = Wound(show); shake = Mathf.Clamp01((u - 0.5f) / 0.3f); if (show == "drip") { to.R.Out += 0.14f * Mathf.Sin(now * 9f); to.L.Out += 0.14f * Mathf.Sin(now * 9f); } if (show == "rake") to.R.Out += 0.05f * Mathf.Sin(now * 40f) * shake; }
            else
            {
                string k = show.Substring(1); to = Loosed(k); if (k == "fan" && b.Fire > 0f) { float back = Mathf.Clamp01((now - b.LastShot - 0.10f) / 0.22f); to = Act.Mix(to, Wound(k), 0.85f * back); }          // every volley is a cut of its own
                else if (k == "cross" && b.Fire > 0f) { float back = Mathf.Clamp01((now - b.LastShot - 0.08f) / 0.16f); to = Act.Mix(to, Wound(k), 0.55f * back); } else if (k == "draw" && b.Fire > 0f) { float back = Mathf.Clamp01((now - b.LastShot - 0.07f) / 0.12f); to.Pole = Mathf.Lerp(to.Pole, -0.2f, back); } else if (k == "rain") { to.Nod += 0.12f * Mathf.Sin(now * 38f); to.Hips.x += 0.8f * Mathf.Sin(now * 61f); } else if (k == "spiral") { to.R.Out += 0.25f * Mathf.Sin(r * 14f); to.L.Out -= 0.25f * Mathf.Sin(r * 14f); }
            }
            float quick = show == "coil" ? 0.12f : way_ == OrderlyRoach.Way.Cut && show != null ? show[0] == '!' ? 0.16f : 0.13f : way_ == OrderlyRoach.Way.Wind ? 0.24f : show == "floor" || show == "in" ? 0.03f : show == "reel" ? 0.06f : show == "land" && roach ? 0.035f : show == "fly" || show == "leap" ? 0.05f : show == null ? roach ? 0.10f : 0.34f : show == "wall" || show == "leap" || show == "fly" ? 0.09f : show == "air" ? 0.10f : show == "land" || show == "hurt" ? 0.06f : show[0] == '!' ? 0.08f : Mathf.Max(0.22f, b.WindLong * 0.60f); if (b.Dead) quick = 0.12f;
            to.Side += b.Look * 0.8f; if (roach && !runs && !walls && show == null) { float w = Mathf.Floor(now * 5f), tw = Roll((int)w, 3) < 0.35f ? 1f : 0f; to.Side += tw * (Roll((int)w, 4) - 0.5f) * 1.3f; to.Tilt += tw * (Roll((int)w, 5) - 0.5f) * 0.9f; to.R.B += tw * 0.25f * (Roll((int)w, 6) - 0.5f); to.L.F += tw * 0.25f * (Roll((int)w, 7) - 0.5f); } else if (!b.Dead) { to.Hips.z += 0.8f * Mathf.Sin(b.Life * 2.6f); to.Bend += 0.022f * Mathf.Sin(b.Life * 2.6f + 0.7f); to.Tilt += 0.10f * Mathf.Sin(b.Life * 1.3f); to.R.F += 0.05f * Mathf.Sin(b.Life * 1.9f); to.L.F += 0.05f * Mathf.Sin(b.Life * 1.6f + 1f); to.R.B += 0.06f * Mathf.Sin(b.Life * 2.3f + 2f); to.L.B += 0.06f * Mathf.Sin(b.Life * 2.1f); }
            b.Blend = Mathf.MoveTowards(b.Blend, 1f, dt / quick); b.Now = b.Blend >= 1f ? to : Act.Mix(b.From, to, LiveGaunt.Ease(b.Blend)); b.Now.Nod += b.Swing * 0.7f; b.Now.Pole -= b.Swing * 0.8f; if (shake > 0f) { b.Now.R.B += 0.05f * shake * Mathf.Sin(now * 61f); b.Now.L.B += 0.05f * shake * Mathf.Sin(now * 53f); b.Now.Hips.y += 0.5f * shake * Mathf.Sin(now * 55f); }
            if (runs && show == null && !b.Dead) { float g2 = b.Gait * 6.2832f; b.Now.Hips.z += 2.2f * Mathf.Cos(g2 * 2f); b.Now.Lean += 0.06f * Mathf.Sin(g2); b.Now.Twist += 0.08f * Mathf.Sin(g2); }
            { float tip = 0f, k = OrderlyRoach.On ? OrderlyRoach.K(now) : 0f; if (show == "leap") tip = Mathf.Lerp(-0.35f, 0.75f, LiveGaunt.Ease(k / 0.6f)); else if (show == "fly") tip = k < 0.24f ? -0.65f * Mathf.Sin(Mathf.PI * k / 0.24f) : k < 0.66f ? 0.12f + 0.05f * Mathf.Sin(OrderlyRoach.Beat(now)) : Mathf.Lerp(0.12f, 0.62f, LiveGaunt.Ease((k - 0.66f) / 0.2f)); b.Pitch += (tip - b.Pitch) * Soft(dt, b.Hang ? 0.05f : 0.018f); }          // (the whole of him: nose up as he kicks off, down as he dives)
            Walk(b, g, dt, show != null && show[0] == '!' && !spins && show != "!rake" && show != "!pass", fast); _sway = b.Life * 1.8f; Effects(b, g, now, dt, show, r, fast); return b;
        }
        static void Ground(Body b, LiveRig g) { for (int k = 0; k < 4; k++) { var h = LiveGaunt.Turned(Home(g, k), b.Yaw); b.Feet[k] = new Foot { X = b.X + h.x, Y = b.Y + h.y, Yaw = b.Yaw }; } }
        /// <summary>Two hands across from each other go at once, the other two while they stand; each is put down as far ahead as he will have moved past it. Standing or turning, whichever is left behind steps after him.</summary>
        static void Walk(Body b, LiveRig g, float dt, bool planted, float fast)
        {
            bool air = b.Falling || b.Hang; bool goes = fast > 0.8f && !b.Dead && !air; bool dash = ((b.Shown_ == "!rake" || b.Shown_ == "!pass") && fast > 5.5f || b.Crawl) && !b.Dead && !air; b.Stride += b.Crawl ? dt * 5.5f * Mathf.Sqrt(fast * fast + b.Vz * b.Vz) : dt * 30f; if (dash != b.Dash) { b.Dash = dash; if (!air) Ground(b, g); } if (dash) goes = false; float beat = Mathf.Clamp(1.5f * Unit / Mathf.Max(1f, Mathf.Sqrt(b.Vx * b.Vx + b.Vy * b.Vy)), OrderlyRoach.On ? 0.13f : 0.24f, 0.5f); if (goes && !b.Went) b.Gait = 0f; b.Went = goes; if (goes) b.Gait = Mathf.Repeat(b.Gait + dt / beat, 1f);
            int up = 0; for (int k = 0; k < 4; k++) if (b.Feet[k].Up) up++; int worst = -1; float far = 10f; if (!goes && !dash && !air && !b.Dead) for (int k = 0; k < 4; k++) { if (b.Feet[k].Up) continue; var h = LiveGaunt.Turned(Home(g, k), b.Yaw); float ex = b.X + h.x - b.Feet[k].X, ey = b.Y + h.y - b.Feet[k].Y, d = Mathf.Sqrt(ex * ex + ey * ey) + 16f * Mathf.Abs(LiveGaunt.Wrap(b.Yaw - b.Feet[k].Yaw)); if (d > far) { far = d; worst = k; } }
            for (int k = 0; k < 4; k++) { bool begin; float long_; if (goes) { float p = Mathf.Repeat(b.Gait + (k == 0 || k == 3 ? 0f : 0.5f), 1f); begin = p < 0.42f && p > 0.0f; long_ = beat * 0.46f; } else { begin = k == worst && up < (far > 30f ? 3 : far > 18f ? 2 : 1) && !(planted && far < 20f); long_ = far > 24f ? 0.11f : far > 18f ? 0.16f : 0.24f; } ref var f = ref b.Feet[k]; bool late = false; if (!f.Up && !dash && !air && !b.Dead) { var h = LiveGaunt.Turned(Home(g, k), b.Yaw); float ex = b.X + h.x - f.X, ey = b.Y + h.y - f.Y; late = ex * ex + ey * ey > 38f * 38f; if (late) long_ = 0.10f; } if (f.Up || !late && (!begin || goes && Mathf.Repeat(b.Gait + (k == 0 || k == 3 ? 0f : 0.5f), 1f) > 0.2f)) continue; f.Up = true; f.T = 0f; f.Long = long_; f.FromX = f.X; f.FromY = f.Y; f.FromYaw = f.Yaw; }
            for (int k = 0; k < 4; k++)
            {
                ref var f = ref b.Feet[k]; float lift = 0f; if (f.Up) { f.T += dt / f.Long; float e = LiveGaunt.Ease(f.T), ahead = goes ? (1f - Mathf.Clamp01(f.T)) * f.Long + beat * 0.27f : 0f; var h = LiveGaunt.Turned(Home(g, k), b.Yaw + b.Turn * (goes ? 0.08f : (1f - Mathf.Clamp01(f.T)) * f.Long + 0.12f)); float sx = b.Vx * ahead, sy = b.Vy * ahead, far_ = Mathf.Sqrt(sx * sx + sy * sy); if (far_ > 27f) { sx *= 27f / far_; sy *= 27f / far_; } f.X = Mathf.Lerp(f.FromX, b.X + h.x + sx, e); f.Y = Mathf.Lerp(f.FromY, b.Y + h.y + sy, e); f.Yaw = f.FromYaw + LiveGaunt.Wrap(b.Yaw - f.FromYaw) * e; lift = Mathf.Sin(Mathf.PI * Mathf.Clamp01(f.T)); if (f.T >= 1f) { f.Up = false; lift = 0f; Trod(f.X / Unit, -f.Y * Sin / Unit, fast); } }
                var a = k == 0 ? b.Now.Fr : k == 1 ? b.Now.Fl : k == 2 ? b.Now.Hr : b.Now.Hl; float rest = g.J[10 + k * 4 + 3].z; P s; if (dash) { var h = Home(g, k); float w = Mathf.Sin(b.Stride + (k == 0 || k == 3 ? 0f : Mathf.PI)); s = new P(h.x * 0.9f + 11f * w, h.y, rest); lift = Mathf.Max(0f, Mathf.Cos(b.Stride + (k == 0 || k == 3 ? 0f : Mathf.PI))) * 0.7f; b.Way[k] = 0f; f.X = b.X + LiveGaunt.Turned(h, b.Yaw).x; f.Y = b.Y + LiveGaunt.Turned(h, b.Yaw).y; f.Yaw = b.Yaw; f.Up = false; } else if (air) { var h = Home(g, k); s = new P(h.x, h.y, rest); b.Way[k] = 0f; } else { s = LiveGaunt.Turned(new P(f.X - b.X, f.Y - b.Y, 0f), -b.Yaw); b.Way[k] = LiveGaunt.Wrap(f.Yaw - b.Yaw); }
                { float ox = a.x - b.Set_[k].x, oy = a.y - b.Set_[k].y, sped = Mathf.Sqrt(ox * ox + oy * oy) / Mathf.Max(0.001f, dt); b.Set_[k] = a; if (dt > 0f && !air && !b.Dead) lift = Mathf.Max(lift, b.Hop[k] = Mathf.MoveTowards(b.Hop[k], Mathf.Clamp01(sped / 50f) * 0.45f, dt * 6f)); if (!air) s.z = rest + 13f * g.K * lift; }
                b.Spot[k] = s + a * g.K; b.Lifted[k] = Mathf.Max(lift, Mathf.Clamp01(a.z / 20f));
            }
        }
        static void PoseNow_(Body b, LiveRig g)
        {
            // neither his crown nor a saw goes into the floor by more than its point: the body gives way upward
            var a = b.Now; float least = 3f * g.K; for (int i = 0; i < 5; i++) { Pose(g, a, b.Spot, b.Way, 0f, b.Lifted, false); var crown = Turns[5] * (g.J[5] + new P(2f, 0f, -35f) * g.K - g.J[5]) + To[5]; float deep = least - crown.z; if (deep > 0f) { a.Nod += a.Nod > 0.05f ? Mathf.Clamp(deep / (34f * g.K), 0.02f, 0.4f) : -Mathf.Clamp(deep / (34f * g.K), 0.02f, 0.4f); } bool more = deep > 0f; for (int k = 0; k < 2; k++) { float under = (b.Shown_ == "floor" ? -24f : -2f) * g.K - Tip(g, k).z; if (under <= 0f) continue; more = true; float give = Mathf.Clamp(under / (62f * g.K), 0.01f, 0.4f); if (k == 0) { a.R.B += give; a.R.F += give * 0.3f; } else { a.L.B += give; a.L.F += give * 0.3f; } } if (!more) break; }
            g.Skin(Turns, To, Vs, Ns, _burst ? -4.2f * g.K : 0.5f * g.K * Mathf.Sin(_sway * 2f));
        }

        /// <summary>How he hangs on a wall (the floor turned up against it), and where a wall or the floor cuts him off.</summary>
        static void Place_(Body b)
        {
            if (!OrderlyRoach.On || b.Dead) return; bool hole = b.Way_ == OrderlyRoach.Way.In || b.Way_ == OrderlyRoach.Way.Out; if (b.Stuck <= 0f && !hole) { if (Mathf.Abs(b.Pitch) > 0.01f) Tipped(b); return; } float a = b.Stuck * 1.5708f; var turn = b.Wall == 2 ? M.Sx(a) : M.Sy(b.Wall == 0 ? a : -a); var off = (b.Wall == 2 ? V(0f, 0.5f / Sin, 0f) : V(b.Wall == 0 ? -0.45f : 0.45f, 0f, 0f)) * (Unit * b.Stuck); float sink = 0f; int side = hole ? OrderlyRoach.Now.Side : 9;
            if (side == 3) { sink = b.Air * Unit / 0.8660254f; float k = OrderlyRoach.K(b.At); a = b.Way_ == OrderlyRoach.Way.In ? Mathf.Clamp01(k * 2f) : -Mathf.Clamp01((1f - k) * 1.6f); turn = M.Sz(b.Yaw) * M.Sy(a * 1.1f); } else if (b.Stuck > 0f) turn = turn * M.Sz(b.Yaw); else turn = M.Sz(b.Yaw);
            int n = Get().Of.V.Length; for (int i = 0; i < n; i++) { var p = turn * Vs[i] + off; p.z += sink; Vs[i] = p; Ns[i] = turn * Ns[i]; } _turned = true; if (!hole) return; var v = OrderlyRoach.Vents[Mathf.Min(OrderlyRoach.Now.Hole, OrderlyRoach.Vents.Count - 1)]; LiveMaw.Cuts = true; if (side == 3) { LiveMaw.CutN = V(0f, 0f, 1f); LiveMaw.CutD = 0f; } else if (side == 2) { LiveMaw.CutN = V(0f, -1f, 0f); LiveMaw.CutD = -v.Y * Unit / Sin - b.Y; } else { LiveMaw.CutN = V(side == 0 ? 1f : -1f, 0f, 0f); LiveMaw.CutD = side == 0 ? b.X - v.X * Unit : v.X * Unit - b.X; }
        }
        /// <summary>Tipped about his hips, and never into the floor.</summary>
        static void Tipped(Body b)
        {
            var g = Get(); int n = g.Of.V.Length; var up = V(0f, 0f, g.J[0].z); var turn = M.Sz(b.Yaw) * M.Sy(b.Pitch); float low = 0f, air = Mathf.Max(0f, b.Air) * Unit / 0.8660254f; for (int i = 0; i < n; i++) { var p = turn * (Vs[i] - up) + up; Vs[i] = p; Ns[i] = turn * Ns[i]; low = Mathf.Min(low, p.z + air); } if (low < 0f) for (int i = 0; i < n; i++) Vs[i].z -= low; _turned = true;
        }
        static bool _turned;
        /// <summary>He is in the pipes: nothing to draw.</summary>
        internal static bool InPipes => _b != null && _b.Gone;

        // ---- where his blows leave him ----
        /// <summary>Where a move's slashes leave him (tiles, y down, as BossFrame.Emitter gives it): between the points of the saws as it lets go, or out of the bag; false when he is not drawn this way.</summary>
        internal static bool Hands(Mutant m, string kind, out float x, out float y)
        {
            x = y = 0f; if (!On) return false; var g = Get(); var b = _b; if (g == null || b == null || b.Of != m || Time.time - b.At > 0.3f) return false; Pose(g, Loosed(kind), b.Spot, b.Way, 0f, b.Lifted, false); P q; if (kind == "draw") q = BagAt(g); else { q = (Tip(g, 0) + Tip(g, 1)) * 0.5f; if (kind == "spiral") { q.x *= 0.3f; q.y *= 0.3f; } }
            (x, y) = OnMap(b, q); y += 0.35f; for (int i = 0; i < 8 && BulletKit.Blocks(x, y); i++) { var (cx, cy) = Ballistics.Pos(m); x += (cx - x) * 0.25f; y += (cy - y) * 0.25f; } return true;
        }
        static (float x, float y) OnMap(Body b, P q) { var t = LiveGaunt.Turned(q, b.Yaw); return ((b.X + t.x) / Unit, -(b.Y * Sin + t.y * Sin + t.z * 0.8660254f) / Unit + LiveMutants.Ground - b.Lift - Mathf.Max(0f, b.Air)); }
        /// <summary>The place on the floor under a point of him (tiles, y down) and how high it hangs.</summary>
        static (float x, float y, float high) Under(Body b, P q) { var t = LiveGaunt.Turned(q, b.Yaw); return ((b.X + t.x) / Unit, -(b.Y + t.y) * Sin / Unit + LiveMutants.Ground, t.z * 0.8660254f / Unit + b.Lift + Mathf.Max(0f, b.Air)); }

        // ---- in the scene ----
        static bool Is(ICombatant u) => u is Mutant m && m.Db == OrderlyFrame.Def;
        public static bool Drawn(ICombatant u) => On && Rt.On && Is(u) && Get() != null;
        sealed class Hide { public GameObject Go; public MeshRenderer R; public UnityEngine.Mesh Mesh; public UnityEngine.Material Lit, Flat, Lit1, Flat1; public Color Tint = Color.white; }
        static readonly Dictionary<SpriteRenderer, Hide> Hides = new Dictionary<SpriteRenderer, Hide>();
        static Texture2D SkinOf(bool burst) { var l = Get().Of.Looks; return l[burst && l.Length > 1 ? 1 : 0]; }
        public static void Show(ICombatant u, SpriteRenderer marker, float tile)
        {
            bool on = Drawn(u); Hides.TryGetValue(marker, out var s); if (!on && s == null) return; if (on) marker.enabled = false; else { if (s.Go != null && s.Go.activeSelf) { s.Go.SetActive(false); marker.enabled = true; } return; }
            var m = (Mutant)u; if (s == null || s.Go == null)
            {
                s = Hides[marker] = new Hide { Go = new GameObject("LiveOrderly"), Mesh = new UnityEngine.Mesh() }; s.Mesh.MarkDynamic(); s.Go.transform.SetParent(marker.transform, false); s.Go.AddComponent<MeshFilter>().sharedMesh = s.Mesh; s.R = s.Go.AddComponent<MeshRenderer>(); s.Go.AddComponent<LiveGun.OwnMesh>().Mesh = s.Mesh; const string lit = "Universal Render Pipeline/2D/Mesh2D-Lit-Default"; s.Lit = LiveElder.Skinned(lit, null, SkinOf(false)); s.Flat = LiveElder.Skinned("Sprites/Default", null, SkinOf(false)); s.Lit1 = LiveElder.Skinned(lit, null, SkinOf(true)); s.Flat1 = LiveElder.Skinned("Sprites/Default", null, SkinOf(true));
            }
            if (!s.Go.activeSelf) s.Go.SetActive(true); using (Perf.Sec("live orderly")) PoseNow(m, Time.time, s.Mesh); float k = tile / Mathf.Max(0.01f, marker.transform.localScale.y); s.Go.transform.localScale = new Vector3(k, k, 1f); s.Go.transform.rotation = Quaternion.identity; s.Go.transform.position = marker.transform.position + new Vector3(0f, (_b.Lift - LiveMutants.Ground) * tile, 0f);
            if (s.R.enabled == _b.Gone) s.R.enabled = !_b.Gone; bool lights = Lighting2D.On && s.Lit != null; var use = lights ? _burst ? s.Lit1 : s.Lit : _burst ? s.Flat1 : s.Flat; if (s.R.sharedMaterial != use) s.R.sharedMaterial = use; s.R.sortingOrder = marker.sortingOrder; s.R.sortingLayerID = marker.sortingLayerID; if (marker.color != s.Tint) { s.Tint = marker.color; s.Lit?.SetColor("_White", s.Tint); s.Lit1?.SetColor("_White", s.Tint); s.Flat?.SetColor("_Color", s.Tint); s.Flat1?.SetColor("_Color", s.Tint); } BossScene.Need(); LiveElder.NeedGround();
        }
        public static float ShadowWidth(ICombatant u) { if (!Drawn(u) || _b == null || _b.Of != u) return 0f; float s = Mathf.Abs(Mathf.Sin(_b.Yaw)); return _b.Gone ? 0f : Mathf.Lerp(3.3f, 2.0f, s * s) * Mathf.Clamp01(1.1f - (_b.Lift + Mathf.Max(0f, _b.Air)) * 0.1f); }

        // ---- for the view, the harness and the films ----
        public static bool PoseNow(Mutant m, float now, UnityEngine.Mesh into = null) { var g = Get(); if (g == null || !Is(m)) return false; var b = Tick(m, g, now); PoseNow_(b, g); After(b, g, now); _turned = false; Place_(b); if (b.Shown_ == "floor") { LiveMaw.Cuts = true; LiveMaw.CutN = V(0f, 0f, 1f); LiveMaw.CutD = 0f; } if (into != null) LiveMaw.Build(Vs, Ns, _turned ? 0f : b.Yaw, b.Dead, g.Of, into); LiveMaw.Cuts = false; return true; }
        internal static void Show(string move, bool loose, float yaw, UnityEngine.Mesh into)
        {
            var g = Get(); var a = loose ? Loosed(move) : Wound(move); var spot = new P[4]; for (int k = 0; k < 4; k++) { var h = Home(g, k); h.z = g.J[10 + k * 4 + 3].z; spot[k] = h + (k == 0 ? a.Fr : k == 1 ? a.Fl : k == 2 ? a.Hr : a.Hl) * g.K; } Pose(g, a, spot, new float[4], 0f, new[] { Mathf.Clamp01(a.Fr.z / 20f), Mathf.Clamp01(a.Fl.z / 20f), 0f, 0f }); LiveMaw.Build(Vs, Ns, yaw, false, g.Of, into);
        }
        internal static (float yaw, string shows, float low, float lift, bool burst) StateOf() { float low = 99f; var g = Get(); if (_b.Crawl || _b.Stuck > 0f) return (_b.Yaw, _b.Shown_, 0f, _b.Lift + Mathf.Max(0f, _b.Air), _burst); for (int i = 0; i < g.Of.V.Length; i++) low = Mathf.Min(low, Vs[i].z); return (_b.Yaw, _b.Shown_, low / Unit + Mathf.Max(0f, _b.Air) / 0.8660254f, _b.Lift + Mathf.Max(0f, _b.Air), _burst); }
        /// <summary>The place on the floor under the point of a saw (0 right, 1 left) and how high it is, as drawn just now.</summary>
        internal static (float x, float y, float high) SawAt(int k) { var q = Under(_b, Tip(Get(), k)); return (q.x, q.y - LiveMutants.Ground, q.high); }
        internal static float Slip() { float worst = 0f; if (_b == null || _b.Falling || _b.Hang || _b.Crawl || _b.Dead || _b.Dash) return 0f; for (int k = 0; k < 4; k++) { if (_b.Feet[k].Up || _b.Lifted[k] > 0f) continue; var q = To[10 + k * 4 + 3] - _b.Spot[k]; worst = Mathf.Max(worst, q.Length / Unit); } return worst; }
    }
}
