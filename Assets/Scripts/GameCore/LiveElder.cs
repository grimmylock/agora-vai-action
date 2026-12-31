// 2026-12-31 (Yan: "THE ELDER GAUNT, our first live 3D boss ... he gets HIS OWN BODY"): the Elder Gaunt as a model posed every frame. Two long arms, two bent legs, a neck, a skull with a jaw, and ten fingers that close.
// View only, like LiveGaunt.cs and LiveMaw.cs (whose vector maths, model file, camera and drawing it uses). GauntBoss.cs keeps the fight: its rules, times, marks and damage. A pose reads the clock and never sets it.
// STEP 3a, the wind-ups: this file holds the skeleton and what the body does in each move at its fullest wind-up (Moves). Not in the game yet: the walk, the blows, the switch and the co-op part come after Yan has seen the wind-ups side by side.
// Places are in pixels of today's sprite (as the body was drawn: x forward, y to his left, z up from the floor), so a pose can be read off the drawing; Model.K brings them to size.
using System;
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using Model = GameCore.LiveMaw.Model;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveElder
    {
        static Model _model; static bool _tried;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = DirtEverywhere = false; _model = null; _tried = false; Rows.Clear(); HitsOf.Clear(); Forget(); _ground = null; _groundTried = false; System.Array.Clear(Breaks, 0, Breaks.Length); _edge = null; Hides.Clear(); }
        static Model Get() { if (_model == null && !_tried) { _tried = true; _model = LiveMaw.Load("elder_gaunt", FilterMode.Bilinear); } return _model; }          // (fine paint: smoothed and with smaller copies, or it shimmers as he moves)

        /// <summary>One arm. At: where the wrist is; Hand: which way the hand points from there; Palm: which way its palm looks; Elbow: which way the elbow is pushed; Curl 0 an open hand, 1 a fist; Spread: the fingers apart; Index: that finger alone stays straight. Own: 1 when the place goes along with his shoulder, 0 when it is a place on the floor or in the air.</summary>
        internal struct Arm
        {
            public P At, Hand, Palm, Elbow; public float Curl, Spread, Index, Own;
            public static Arm Mix(in Arm a, in Arm b, float t, P round) => new Arm { At = Swing(a.At - round, b.At - round, t) + round, Hand = a.Hand + (b.Hand - a.Hand) * t, Palm = a.Palm + (b.Palm - a.Palm) * t, Elbow = a.Elbow + (b.Elbow - a.Elbow) * t, Curl = Mathf.Lerp(a.Curl, b.Curl, t), Spread = Mathf.Lerp(a.Spread, b.Spread, t), Index = Mathf.Lerp(a.Index, b.Index, t), Own = Mathf.Lerp(a.Own, b.Own, t) };
        }
        /// <summary>The whole body. Hips: how far the pelvis is moved; Bow, Turn, Tip: pelvis nose down, to his left, over to a side; Bend, Twist, Lean: the chest against the pelvis, the same three; Nod, Look, Tilt: the skull, against the floor and not against the chest; Jaw 0 shut to 1 wide; R, L the arms; Fr, Fl the feet, from where they stand, w = heel up.</summary>
        internal struct Act
        {
            public P Hips; public float Bow, Turn, Tip, Bend, Twist, Lean, Nod, Look, Tilt, Jaw; public Arm R, L; public P Fr, Fl; public float HeelR, HeelL;
            public static Act Mix(in Act a, in Act b, float t_) { float t = Mathf.Clamp01(t_); return new Act
            {
                Hips = a.Hips + (b.Hips - a.Hips) * t, Bow = Mathf.Lerp(a.Bow, b.Bow, t), Turn = Mathf.Lerp(a.Turn, b.Turn, t), Tip = Mathf.Lerp(a.Tip, b.Tip, t), Bend = Mathf.Lerp(a.Bend, b.Bend, t), Twist = Mathf.Lerp(a.Twist, b.Twist, t), Lean = Mathf.Lerp(a.Lean, b.Lean, t), Nod = Mathf.Lerp(a.Nod, b.Nod, t), Look = Mathf.Lerp(a.Look, b.Look, t),
                Tilt = Mathf.Lerp(a.Tilt, b.Tilt, t), Jaw = Mathf.Lerp(a.Jaw, b.Jaw, t), R = Arm.Mix(a.R, b.R, t, new P(4f, -15f, 96f)), L = Arm.Mix(a.L, b.L, t, new P(4f, 15f, 96f)), Fr = a.Fr + (b.Fr - a.Fr) * t, Fl = a.Fl + (b.Fl - a.Fl) * t, HeelR = Mathf.Lerp(a.HeelR, b.HeelR, t), HeelL = Mathf.Lerp(a.HeelL, b.HeelL, t)
            }; }
        }
        /// <summary>From one place to another round the shoulder, not in a straight line through him.</summary>
        static P Swing(P a, P b, float t) { t = Mathf.Clamp01(t); var way = a.One + (b.One - a.One) * t; return way.Length < 0.05f ? a + (b - a) * t : way.One * Mathf.Lerp(a.Length, b.Length, t); }
        static P V(float x, float y, float z) => new P(x, y, z);

        /// <summary>One of his arms: k 0 the right (bare) one, 1 the left; side to side is given as if for the left and turned over for the right.</summary>
        static Arm A(int k, P at, P hand, P palm, P elbow, float curl = 0f, float spread = 0.3f, float index = 0f) { float s = k == 0 ? -1f : 1f; P S(P q) => new P(q.x, q.y * s, q.z); return new Arm { At = S(at), Hand = S(hand), Palm = S(palm), Elbow = S(elbow), Curl = curl, Spread = spread, Index = index }; }
        /// <summary>The long arm folded away: the elbow stands high up behind his back, the hand hangs against his ribs. All his claws begin here (Yan: the first set was "kinda monkey-ish": elbows out to the sides, arms swinging round him; today's sprite folds and stabs, like a mantis).</summary>
        static Arm Folded(int k, float back = 0f) { var a = A(k, V(-25f - back * 0.4f, 31f, 88f), V(0.35f, 0f, -1f), V(-1f, 0f, -0.35f), V(-0.6f, 0.15f, 0.9f), 0.15f, 0.1f); a.Own = 1f; return a; }
        /// <summary>A hand as a forefoot: x ahead of him, z off the floor; the claws forward, the elbow back, the two close together (the hind feet pass outside them).</summary>
        static Arm Paw(int k, float x, float z) => A(k, V(x, 13f, 13f + z), V(1f, 0f, -0.42f - z * 0.03f), V(-0.42f - z * 0.03f, 0f, -1f), V(-0.6f, 0.12f, 1f), 0.10f + z * 0.02f, 0.9f);
        /// <summary>Standing: his back level, the skull held out in front, the long arms hanging dead from the shoulders, close together.</summary>
        internal static Act Stand => new Act { Jaw = 0.35f, R = A(0, V(28f, 21f, 37f), V(0.3f, 0f, -1f), V(-1f, -0.2f, -0.2f), V(-1f, 0.25f, 0.25f), 0.1f, 0.15f), L = A(1, V(37f, 20f, 38f), V(0.3f, 0f, -1f), V(-1f, -0.2f, -0.2f), V(-1f, 0.25f, 0.25f), 0.1f, 0.15f) };

        /// <summary>What he does in each move, where the wind-up is fullest (and, below, what he looks like where there is none). Each must be told apart by the body alone (Yan). His back and skull stay in one line: he turns little and never swings.</summary>
        internal static readonly string[] Names = { "stand", "claw", "claw left", "lunge", "slam", "rake", "crouch", "pound", "press", "scream", "point", "roar", "crash", "smash", "rise", "death" };
        internal static Act Of(string move)
        {
            var a = Stand; switch (move)
            {
                case "claw": a.Hips = V(-18f, 0f, -10f); a.Bend = 0.04f; a.Twist = -0.26f; a.Look = 0.05f; a.Nod = 0f; a.Jaw = 0.6f; a.HeelR = 0.2f; a.R = Folded(0, 10f); break;          // the bare arm folded behind him, about to stab
                case "claw left": a.Hips = V(-8f, 0f, 2f); a.Bend = -0.28f; a.Twist = 0.15f; a.Nod = 0.10f; a.Jaw = 0.8f; a.L = A(1, V(2f, 17f, 176f), V(1f, 0f, -0.9f), V(-0.8f, 0f, -1f), V(-1f, 0.3f, 0f), 0.1f, 0.2f); a.R = A(0, V(24f, 20f, 42f), V(0.2f, 0f, -1f), V(-1f, 0f, 0f), V(-1f, 0.3f, 0.3f), 0.3f, 0.1f); break;          // the dark arm straight up, the hand bent over like the blade of a scythe
                case "lunge": a.Hips = V(-24f, 0f, -26f); a.Bow = 0.10f; a.Bend = 0.06f; a.Nod = -0.02f; a.Jaw = 0.1f; a.R = Folded(0, 16f); a.L = Folded(1, 16f); a.HeelL = a.HeelR = 0.2f; break;          // both arms folded, sunk right down, the jaws shut
                case "slam": a.Hips = V(-6f, 0f, 0f); a.Bend = -0.40f; a.Nod = 0.12f; a.Jaw = 1f; for (int k = 0; k < 2; k++) { var arm = A(k, V(-18f, 10f, 158f), V(-0.9f, 0f, -0.5f), V(0.4f, 0f, -1f), V(0.9f, 0.35f, 1f), 0.9f); if (k == 0) a.R = arm; else a.L = arm; } break;          // both fists behind his head, the elbows pointing at you
                case "rake": a.Hips = V(-8f, 0f, -22f); a.Bow = 0.06f; a.Bend = 0.08f; a.Twist = -0.38f; a.Turn = -0.18f; a.Look = 0.05f; a.Nod = 0.04f; a.Jaw = 0.5f; a.R = A(0, V(-70f, 30f, 24f), V(-0.7f, 0.1f, -0.8f), V(0.7f, 0f, -0.7f), V(-0.2f, 0.2f, 1f), 0.12f, 0.9f); a.L = A(1, V(40f, 18f, 24f), V(0.6f, 0f, -1f), V(-1f, 0f, -0.4f), V(-0.7f, 0.3f, 0.7f), 0.05f, 0.5f); break;          // the bare arm all the way back, nails in the floor
                case "crouch": a.Hips = V(-14f, 0f, -14f); a.Bow = 0.30f; a.Bend = 0.34f; a.Nod = 1.0f; a.Jaw = 0.5f; a.Fr = V(-4f, -6f, 0f); a.Fl = V(-14f, 6f, 0f); for (int k = 0; k < 2; k++) { var arm = Paw(k, 46f, 0f); if (k == 0) a.R = arm; else a.L = arm; } break;          // down on all fours, rump up, the antlers levelled at you
                case "pound": a.Hips = V(6f, 0f, 8f); a.Bow = -0.42f; a.Bend = -0.66f; a.Nod = -0.10f; a.Jaw = 0.9f; a.HeelL = a.HeelR = 0.4f; for (int k = 0; k < 2; k++) { var arm = A(k, V(-26f, 7f, 192f), V(-0.2f, 0f, 1f), V(1f, 0f, 0f), V(0.2f, 1f, 0f), 1f); if (k == 0) a.R = arm; else a.L = arm; } break;          // up to his full height
                case "press": a.Hips = V(4f, 0f, -26f); a.Bow = 0.08f; a.Bend = 0.22f; a.Nod = 0.62f; a.Tilt = 0.35f; a.Look = 0.12f; a.Jaw = 0.1f; a.R = A(0, V(46f, 12f, 8f), V(1f, 0f, -0.05f), V(0f, 0f, -1f), V(-0.5f, 0.3f, 0.8f), -0.1f, 1.5f); a.L = Folded(1, 4f); break;          // one hand flat on the floor, the skull tilted over it as if it listened
                case "scream": a.Hips = V(6f, 0f, -14f); a.Bow = 0.05f; a.Bend = 0.02f; a.Nod = -0.30f; a.Jaw = 1.3f; a.R = A(0, V(-28f, 38f, 56f), V(-0.4f, 0.3f, -1f), V(1f, 0f, -0.4f), V(-1f, 0.3f, 0.4f), 0.1f, 1.2f); a.L = A(1, V(-28f, 38f, 56f), V(-0.4f, 0.3f, -1f), V(1f, 0f, -0.4f), V(-1f, 0.3f, 0.4f), 0.1f, 1.2f); break;          // the neck stretched out at you, the arms drawn back along him
                case "point": a.Hips = V(-4f, 0f, 2f); a.Bend = -0.20f; a.Twist = 0.16f; a.Nod = 0.02f; a.Jaw = 0.9f; a.R = A(0, V(84f, 6f, 112f), V(1f, 0f, 0f), V(0f, 0f, -1f), V(-0.2f, 0.3f, -1f), 0.9f, 0f, 1f); break;
                case "roar": a.Hips = V(2f, 0f, 2f); a.Bow = -0.25f; a.Bend = -0.52f; a.Nod = -1.25f; a.Jaw = 1.35f; for (int k = 0; k < 2; k++) { var arm = A(k, V(-30f, 40f, 60f), V(-0.4f, 0.3f, -1f), V(1f, 0f, -0.3f), V(-1f, 0.3f, -0.1f), 0.15f, 1.5f); if (k == 0) a.R = arm; else a.L = arm; } break;          // his spine bent back like a bow, the skull straight up, the arms stiff behind him
                case "crash": a.Hips = V(6f, 0f, -44f); a.Bow = 0.10f; a.Bend = 0.38f; a.Lean = 0.14f; a.Nod = 0.50f; a.Tilt = 0.30f; a.Jaw = 0.25f; a.HeelL = a.HeelR = 1.0f; a.Fr = V(-6f, 0f, 0f); a.Fl = V(-22f, 0f, 0f); a.R = A(0, V(42f, 30f, 9f), V(0.9f, 0.1f, -0.1f), V(-0.1f, 0f, -1f), V(-0.8f, 0.5f, 0.6f), 0.1f, 0.8f); a.L = A(1, V(14f, 42f, 9f), V(-0.6f, 0.2f, 0f), V(0f, 0f, 1f), V(-0.4f, 0.6f, 0.6f), 0.35f); break;
                case "smash": a.Hips = V(4f, 6f, -20f); a.Tip = 0.16f; a.Turn = 0.2f; a.Lean = 0.30f; a.Bend = 0.16f; a.Nod = 0.42f; a.Tilt = 0.40f; a.Jaw = 0.5f; a.Fr = V(4f, -8f, 0f); a.R = A(0, V(36f, 34f, 16f), V(0.6f, 0.2f, -0.6f), V(-0.5f, 0f, -0.8f), V(-0.8f, 0.3f, 0.7f), 0f, 0.9f); a.L = Folded(1, 8f); break;          // one hand down to catch himself
                case "rise": a.Hips = V(0f, 0f, -44f); a.Bow = 0.16f; a.Bend = 0.24f; a.Nod = 0.10f; a.Tilt = -0.2f; a.Look = 0.25f; a.Jaw = 0.6f; a.HeelL = a.HeelR = 0.8f; a.Fl = V(-20f, 4f, 0f); for (int k = 0; k < 2; k++) { var arm = A(k, V(32f, 24f, 9f), V(0.8f, 0.15f, -0.05f), V(-0.1f, 0f, -1f), V(-0.8f, 0.3f, 1f), 0f, 0.8f); if (k == 0) a.R = arm; else a.L = arm; } break;
                case "death": a.Hips = V(-4f, 0f, -47f); a.Bow = 0.30f; a.Bend = 0.38f; a.Lean = 0.30f; a.Twist = 0.15f; a.Nod = 0.02f; a.Tilt = 1.15f; a.Look = -0.35f; a.Jaw = 0.9f; a.HeelL = a.HeelR = 1.35f; a.Fr = V(-14f, 0f, 0f); a.Fl = V(-30f, 0f, 0f); a.R = A(0, V(58f, 36f, 6f), V(1f, 0.2f, 0.1f), V(0f, 0f, -1f), V(-0.3f, 1f, 0.1f), 0.18f, 0.4f); a.L = A(1, V(-20f, 50f, 5f), V(-0.9f, 0.3f, 0f), V(0f, 0f, 1f), V(0.6f, 1f, 0f), 0.4f); break;
            }
            return a;
        }

        // ---- the skeleton ----
        /// <summary>A turn given by two directions it must bring together: d0 onto d, and n0 as near to n as that leaves.</summary>
        static M Frame(P d0, P n0, P d, P n)
        {
            d0 = d0.One; d = d.One; n0 = (n0 - d0 * n0.Dot(d0)).One; n = (n - d * n.Dot(d)).One; var s0 = d0.Cross(n0); var s = d.Cross(n);
            return new M { a = d.x * d0.x + n.x * n0.x + s.x * s0.x, b = d.x * d0.y + n.x * n0.y + s.x * s0.y, c = d.x * d0.z + n.x * n0.z + s.x * s0.z, d = d.y * d0.x + n.y * n0.x + s.y * s0.x, e = d.y * d0.y + n.y * n0.y + s.y * s0.y, f = d.y * d0.z + n.y * n0.z + s.y * s0.z, g = d.z * d0.x + n.z * n0.x + s.z * s0.x, h = d.z * d0.y + n.z * n0.y + s.z * s0.y, i = d.z * d0.z + n.z * n0.z + s.z * s0.z };
        }
        static readonly M[] Turns = new M[57]; static readonly P[] From = new P[57], To = new P[57], Vs = new P[2048], Ns = new P[2048]; static readonly int[] Parent = new int[57];
        static readonly P[] Feet = { new P(-41f, -18f, 5f), new P(-22f, 18f, 5f) };          // where the balls of his feet stand (R, L): one a little behind the other
        /// <summary>Two bones and what hangs at their end: a the root, e where the second one must end, pole the way the joint between is pushed. Leaves their turns in Turns[t], Turns[t + 1] and gives back where the end really is (never out of reach).</summary>
        /// <summary>By how much an arm or a leg was too short for what a pose asked, since it was last set to 0 (for the harness: in a step, that is a hand or foot that slides).</summary>
        internal static float Short; internal static int ShortOf;
        static P Reach(Model m, int k, P a, P e, P pole, M body)
        {
            var j = m.J[k]; float L1 = m.L[k][0], L2 = m.L[k][1]; int t = 5 + k * 4; var r = e - a; float far = r.Length, max = (L1 + L2) * 0.995f, min = Mathf.Abs(L1 - L2) + 1f; if (far > max) { if (far - max > Short) { Short = far - max; ShortOf = k; } r = r * (max / far); far = max; } if (far < min) { r = r.One * min; far = min; } e = a + r;
            var u = r.One; pole = (pole - u * pole.Dot(u)).One; float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var mid = a + u * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along));
            var r0 = j[2] - j[0]; var u0 = r0.One; var p0 = j[1] - j[0]; p0 = p0 - u0 * p0.Dot(u0); var n0 = r0.Cross(p0); var n = r.Cross(pole); Turns[t] = Frame(j[1] - j[0], n0, mid - a, n); Turns[t + 1] = Frame(j[2] - j[1], n0, e - mid, n); From[t] = j[0]; To[t] = a; From[t + 1] = j[1]; To[t + 1] = mid; From[t + 2] = j[2]; To[t + 2] = e; return e;
        }
        static void Pose(Model m, in Act a, P[] into, P[] intoN)
        {
            float K = m.K; var hips = M.Sz(a.Turn) * M.Sx(a.Tip) * M.Sy(a.Bow); var chest = hips * M.Sz(a.Twist) * M.Sx(a.Lean) * M.Sy(a.Bend); var skull = M.Sz(a.Turn * 0.3f + a.Look) * M.Sy(a.Nod) * M.Sx(a.Tilt); var neck = M.Half(chest, skull); var w = m.Waist + a.Hips * K; var ho = new P(m.Up.x, 0f, m.Up.z);
            Turns[26] = hips; From[26] = m.Waist; To[26] = w; Turns[0] = chest; From[0] = m.Waist; To[0] = w; Turns[1] = neck; From[1] = m.Neck; To[1] = chest * (m.Neck - m.Waist) + w; Turns[2] = skull; From[2] = ho; To[2] = neck * (ho - m.Neck) + To[1]; Turns[4] = skull * M.Sy(0.62f * (a.Jaw - 0.75f)); From[4] = m.Down; To[4] = skull * (m.Down - ho) + To[2];          // (the jaw was built three quarters open)
            for (int k = 0; k < 2; k++)          // the arms
            {
                var arm = k == 0 ? a.R : a.L; var j = m.J[k]; int t = 5 + k * 4; float side = k == 0 ? -1f : 1f; var top = chest * (j[0] - m.Waist) + w; var e = Reach(m, k, top, arm.At * K + (top - j[0]) * arm.Own, arm.Elbow, chest); var hand = Frame(j[3] - j[2], new P(-1f, 0f, 0f), arm.Hand, arm.Palm); Turns[t + 2] = hand; Turns[t + 3] = hand; From[t + 3] = j[3]; To[t + 3] = hand * (j[3] - j[2]) + e;
                var down = (j[3] - j[2]).One; var palm = new P(-1f, 0f, 0f); palm = (palm - down * palm.Dot(down)).One; var across = down.Cross(palm);          // at rest: the fingers' way, the palm's way, and the hinge they close about
                for (int f = 0; f < 5; f++)
                {
                    int d = 27 + k * 15 + f * 3; var D = m.Digits[k * 5 + f]; bool thumb = k == 0 ? f == 0 : f == 4, index = k == 0 ? f == 1 : f == 3; float curl = index ? arm.Curl * (1f - arm.Index) : arm.Curl, out_ = (D[1] - D[0]).Dot(across) > 0f ? 1f : -1f, wide = (f - 2) * (k == 0 ? 1f : 1f); if (thumb) curl *= 0.7f;
                    var T = hand * M.Spin(palm, 0.16f * arm.Spread * Fan(D, down, across)) * M.Spin(across, curl * 1.35f + (index ? -0.25f * arm.Index : 0f)); Turns[d] = T; From[d] = D[0]; To[d] = hand * (D[0] - j[2]) + e; var T1 = T * M.Spin(across, curl * 1.55f + (index ? 0.15f * arm.Index : 0f)); Turns[d + 1] = T1; From[d + 1] = D[1]; To[d + 1] = T * (D[1] - D[0]) + To[d]; Turns[d + 2] = T1 * M.Spin(across, curl * 1.15f + (index ? -0.55f * arm.Index : 0f)); From[d + 2] = D[2]; To[d + 2] = T1 * (D[2] - D[1]) + To[d + 1];
                }
            }
            for (int k = 2; k < 4; k++)          // the legs: on their toes, the heel (the hock) behind
            {
                var j = m.J[k]; int t = 5 + k * 4; var off = k == 2 ? a.Fr : a.Fl; float heel = k == 2 ? a.HeelR : a.HeelL, side = k == 2 ? -1f : 1f; var ball = (Feet[k - 2] + off) * K; var way = M.Sz(-side * -0.12f); var foot = way * M.Sy(heel * 0.35f); var shank = way * M.Sy(heel); var hock = ball + shank * (j[2] - j[3]); hock = Reach(m, k, hips * (j[0] - m.Waist) + w, hock, new P(1f, side * 0.35f, 0.25f), hips);
                Turns[t + 2] = Frame(j[3] - j[2], new P(1f, 0f, 0f), ball - hock, way * new P(1f, 0f, 0f)); Turns[t + 3] = foot; From[t + 3] = j[3]; To[t + 3] = Turns[t + 2] * (j[3] - j[2]) + hock;
            }
            int bone = -1, ring = 0; M tn = default; P from = default, to = default; for (int i = 0; i < m.V.Length; i++)
            {
                int n = m.Bone[i]; if (n != bone || m.Ring[i] != ring) { bone = n; ring = m.Ring[i]; int up = ring == 0 ? -1 : n == 0 ? 26 : n >= 27 ? n - 1 : n >= 5 && n <= 20 && (n - 5) % 4 != 0 ? n - 1 : -1; tn = up < 0 ? Turns[n] : M.Half(Turns[up], Turns[n]); from = From[n]; to = To[n]; }
                into[i] = tn * (m.V[i] - from) + to; intoN[i] = tn * m.N[i];
            }
        }
        /// <summary>Which side of the hand a finger grows on (-1 to 1): it is spread that way.</summary>
        static float Fan(P[] d, P down, P across) { float s = (d[1] - d[0]).One.Dot(across); return Mathf.Clamp(s * 3f, -1f, 1f); }

        // ---- for the harness and the films ----
        public static int Count => Names.Length;
        /// <summary>One of his moves at its fullest wind-up, turned to `yaw`, as the game would draw it. The mesh is in tiles round his place on the floor.</summary>
        public static bool Show(int move, float yaw, UnityEngine.Mesh into) { var m = Get(); if (m == null) return false; Pose(m, Of(Names[move]), Vs, Ns); LiveMaw.Build(Vs, Ns, yaw, false, m, into); return true; }
        /// <summary>The room between his arms and his legs in a film, in tiles: below 0 they go through each other. A limb counts as a rod as thick as the model's.</summary>
        internal static float Room(string what, float ms)
        {
            var m = Get(); Pose(m, Film(what, ms), Vs, Ns); return RoomNow(); }
        internal static float RoomNow()
        {
            float least = 99f; for (int k = 0; k < 2; k++) for (int g = 2; g < 4; g++) for (int i = 1; i < 4; i++) for (int j = 0; j < 3; j++)
            { int a = 5 + k * 4 + i, l = 5 + g * 4 + j; var tip = To[27 + k * 15 + 8]; least = Mathf.Min(least, Apart(To[a], i == 3 ? tip : To[a + 1], To[l], To[l + 1]) - (i == 1 ? 2.2f : 1.5f) - (j == 0 ? 3.6f : j == 1 ? 2.2f : 1.6f)); } return least / 32f;
        }
        /// <summary>Where the tips of his middle fingers are `ms` into a move, in tiles (x forward, y to his left, z up).</summary>
        internal static (P r, P l) Tips(string clip, float ms) { var m = Get(); Pose(m, At(clip, ms), Vs, Ns); P T(int k) { int d = 27 + k * 15 + 8; return (Turns[d] * ((m.Digits[k * 5 + 2][2] - m.Digits[k * 5 + 2][1]) * 1.0f) + To[d]) * (1f / 32f); } return (T(0), T(1)); }
        static float Apart(P a, P b, P c, P d) { float least = 1e9f; for (int i = 0; i <= 8; i++) { var p = a + (b - a) * (i / 8f); var e = d - c; float t = Mathf.Clamp01((p - c).Dot(e) / Mathf.Max(0.001f, e.Dot(e))); least = Mathf.Min(least, (p - (c + e * t)).Length); } return least; }
        public static string NameOf(int move) => Names[move];
        /// <summary>The lowest corner of him in a move, and where his two fists or palms and the tips of his fingers are (tiles, x forward, y to his left, z up).</summary>
        internal static (float low, int bone, P r, P l) Ground(int move) { var m = Get(); Pose(m, Of(Names[move]), Vs, Ns); float low = 99f; int bone = 0; for (int i = 0; i < m.V.Length; i++) if (Vs[i].z < low) { low = Vs[i].z; bone = m.Bone[i]; } P At(int k) { var q = Turns[5 + k * 4 + 3] * ((m.Digits[k * 5 + 2][0] - m.J[k][3])) + To[5 + k * 4 + 3]; return q * (1f / 32f); } return (low / 32f, bone, At(0), At(1)); }
    }
}
