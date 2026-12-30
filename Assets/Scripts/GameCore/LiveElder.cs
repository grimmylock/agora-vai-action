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
        static void Reset() { _model = null; _tried = false; Rows.Clear(); }
        static Model Get() { if (_model == null && !_tried) { _tried = true; _model = LiveMaw.Load("elder_gaunt", FilterMode.Bilinear); } return _model; }          // (fine paint: smoothed and with smaller copies, or it shimmers as he moves)

        /// <summary>One arm. At: where the wrist is; Hand: which way the hand points from there; Palm: which way its palm looks; Elbow: which way the elbow is pushed; Curl 0 an open hand, 1 a fist; Spread: the fingers apart; Index: that finger alone stays straight.</summary>
        internal struct Arm
        {
            public P At, Hand, Palm, Elbow; public float Curl, Spread, Index;
            public static Arm Mix(in Arm a, in Arm b, float t, P round) => new Arm { At = Swing(a.At - round, b.At - round, t) + round, Hand = a.Hand + (b.Hand - a.Hand) * t, Palm = a.Palm + (b.Palm - a.Palm) * t, Elbow = a.Elbow + (b.Elbow - a.Elbow) * t, Curl = Mathf.Lerp(a.Curl, b.Curl, t), Spread = Mathf.Lerp(a.Spread, b.Spread, t), Index = Mathf.Lerp(a.Index, b.Index, t) };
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

        /// <summary>Standing: hunched, the arms hanging, the nails just off the floor.</summary>
        internal static Act Stand => new Act { Jaw = 0.35f, R = new Arm { At = V(17f, -30f, 37f), Hand = V(0.35f, 0.05f, -1f), Palm = V(-1f, 0.3f, -0.2f), Elbow = V(-0.8f, -1f, 0.1f), Spread = 0.3f }, L = new Arm { At = V(24f, 29f, 37f), Hand = V(0.35f, -0.05f, -1f), Palm = V(-1f, -0.3f, -0.2f), Elbow = V(-0.5f, 1f, 0.1f), Spread = 0.3f } };

        /// <summary>What he does in each move, where the wind-up is fullest (and, below, what he looks like where there is none). Each must be told apart by the body alone (Yan).</summary>
        internal static readonly string[] Names = { "stand", "claw", "claw left", "lunge", "slam", "rake", "crouch", "pound", "press", "scream", "point", "roar", "crash", "smash", "rise", "death" };
        internal static Act Of(string move)
        {
            var a = Stand; switch (move)
            {
                case "claw":          // the first claw: the bare hand high behind his head, the chest wound away from you
                    a.Hips = V(-6f, 0f, -8f); a.Turn = -0.25f; a.Twist = -0.65f; a.Bend = -0.22f; a.Lean = 0.12f; a.Look = 0.10f; a.Nod = 0.12f; a.Jaw = 0.7f;
                    a.R = new Arm { At = V(-14f, -46f, 146f), Hand = V(-0.25f, -0.2f, 1f), Palm = V(1f, 0.2f, 0.2f), Elbow = V(-0.6f, -1f, 0.1f), Curl = 0.22f, Spread = 1f }; a.L = new Arm { At = V(38f, 20f, 52f), Hand = V(0.7f, -0.2f, -0.7f), Palm = V(-0.6f, -0.4f, -0.6f), Elbow = V(-0.2f, 1f, -0.2f), Curl = 0.2f, Spread = 0.6f }; break;
                case "claw left":          // the second comes from the other side and low: the dark arm swung wide out to his left
                    a.Hips = V(-2f, 0f, -16f); a.Turn = 0.30f; a.Twist = 0.70f; a.Bend = 0.10f; a.Lean = -0.10f; a.Look = -0.05f; a.Nod = 0.18f; a.Jaw = 0.7f;
                    a.L = new Arm { At = V(-22f, 74f, 60f), Hand = V(-0.5f, 1f, 0.05f), Palm = V(1f, 0.5f, 0f), Elbow = V(-0.6f, 0.2f, 1f), Curl = 0.18f, Spread = 1f }; a.R = new Arm { At = V(34f, -8f, 44f), Hand = V(0.6f, 0.4f, -0.8f), Palm = V(-0.7f, 0.5f, -0.4f), Elbow = V(-0.4f, -1f, 0f), Curl = 0.3f, Spread = 0.4f }; break;
                case "lunge":          // the third: sunk back on his heels like a spring, both elbows high behind him, both claws open beside his ribs
                    a.Hips = V(-22f, 0f, -24f); a.Bend = 0.10f; a.Nod = -0.05f; a.Jaw = 1f; a.Fl = V(10f, 2f, 0f); a.Fr = V(-6f, -2f, 0f); a.HeelR = 0.3f;
                    a.R = new Arm { At = V(-12f, -42f, 62f), Hand = V(1f, 0.05f, 0.15f), Palm = V(0f, 0.6f, -1f), Elbow = V(-1f, -0.35f, 0.9f), Curl = 0.2f, Spread = 1.2f }; a.L = new Arm { At = V(-6f, 42f, 62f), Hand = V(1f, -0.05f, 0.15f), Palm = V(0f, -0.6f, -1f), Elbow = V(-1f, 0.35f, 0.9f), Curl = 0.2f, Spread = 1.2f }; break;
                case "slam":          // the last of four: both fists thrown back over the shoulders, elbows high and wide, still crouched
                    a.Hips = V(-6f, 0f, -14f); a.Bend = -0.45f; a.Nod = 0.15f; a.Jaw = 1f;
                    a.R = new Arm { At = V(-34f, -20f, 132f), Hand = V(-0.8f, 0.3f, -0.3f), Palm = V(0.3f, 0.3f, -1f), Elbow = V(0.6f, -1f, 0.8f), Curl = 1f }; a.L = new Arm { At = V(-34f, 20f, 132f), Hand = V(-0.8f, -0.3f, -0.3f), Palm = V(0.3f, -0.3f, -1f), Elbow = V(0.6f, 1f, 0.8f), Curl = 1f }; break;
                case "rake":          // the bone rake: down on one hand, the other dragged as far back as it goes, nails already in the floor
                    a.Hips = V(-6f, 0f, -26f); a.Turn = -0.45f; a.Twist = -0.75f; a.Bend = 0.16f; a.Lean = 0.10f; a.Look = 0.10f; a.Nod = 0.10f; a.Jaw = 0.6f; a.Fl = V(10f, 4f, 0f); a.Fr = V(-6f, 0f, 0f);
                    a.R = new Arm { At = V(-72f, -52f, 25f), Hand = V(-0.8f, -0.3f, -0.55f), Palm = V(0.7f, 0.2f, -0.7f), Elbow = V(-0.2f, -0.5f, 1f), Curl = 0.15f, Spread = 1.2f }; a.L = new Arm { At = V(52f, 24f, 14f), Hand = V(1f, 0f, -0.35f), Palm = V(-0.3f, 0f, -1f), Elbow = V(0f, 1f, 0.3f), Curl = -0.12f, Spread = 1f }; break;
                case "crouch":          // before the charge: on all fours, rump up, the skull turned under so that the antlers point at you
                    a.Hips = V(-10f, 0f, -14f); a.Bow = 0.30f; a.Bend = 0.42f; a.Nod = 1.05f; a.Jaw = 0.1f; a.Fl = V(-14f, 0f, 0f); a.Fr = V(4f, 0f, 0f);
                    a.R = new Arm { At = V(42f, -34f, 13f), Hand = V(0.9f, 0f, -0.6f), Palm = V(-0.6f, 0f, -0.9f), Elbow = V(-0.8f, -1f, 0.2f), Curl = 0.8f }; a.L = new Arm { At = V(42f, 34f, 13f), Hand = V(0.9f, 0f, -0.6f), Palm = V(-0.6f, 0f, -0.9f), Elbow = V(-0.8f, 1f, 0.2f), Curl = 0.8f }; break;
                case "pound":          // the double ring: up to his full height, both fists together as high as they go
                    a.Hips = V(4f, 0f, 6f); a.Bow = -0.35f; a.Bend = -0.62f; a.Nod = -0.02f; a.Jaw = 0.8f; a.HeelL = a.HeelR = 0.35f;
                    a.R = new Arm { At = V(-22f, -9f, 188f), Hand = V(0.1f, 0.1f, 1f), Palm = V(1f, 0f, 0f), Elbow = V(-0.2f, -1f, 0f), Curl = 1f }; a.L = new Arm { At = V(-22f, 9f, 188f), Hand = V(0.1f, -0.1f, 1f), Palm = V(1f, 0f, 0f), Elbow = V(-0.2f, 1f, 0f), Curl = 1f }; break;
                case "press":          // the floor bursts: down on a knee, the bare hand laid flat on the floor, the other drawn up behind him like a wing
                    a.Hips = V(2f, 0f, -36f); a.Twist = 0.30f; a.Bend = 0.18f; a.Nod = 0.62f; a.Look = -0.15f; a.Jaw = 0.15f; a.Fr = V(-6f, 0f, 0f); a.HeelR = 0.9f; a.Fl = V(8f, 0f, 0f);
                    a.R = new Arm { At = V(46f, -16f, 8f), Hand = V(1f, 0f, -0.10f), Palm = V(-0.1f, 0f, -1f), Elbow = V(-0.3f, -1f, 0.5f), Curl = -0.10f, Spread = 1.6f }; a.L = new Arm { At = V(-34f, 48f, 118f), Hand = V(-0.7f, 0.2f, -0.7f), Palm = V(0.6f, 0f, -0.7f), Elbow = V(-0.2f, 0.7f, 1f), Curl = 0.45f, Spread = 0.6f }; break;
                case "scream":          // the call begins: the skull thrown back, the chest out, both arms flung down and behind, fingers wide
                    a.Hips = V(-2f, 0f, -8f); a.Bend = -0.30f; a.Nod = -1.05f; a.Jaw = 1.25f;
                    a.R = new Arm { At = V(-44f, -50f, 62f), Hand = V(-0.6f, -0.5f, -0.7f), Palm = V(0.8f, -0.2f, -0.5f), Elbow = V(-0.4f, -1f, 0.4f), Curl = 0.1f, Spread = 1.6f }; a.L = new Arm { At = V(-44f, 50f, 62f), Hand = V(-0.6f, 0.5f, -0.7f), Palm = V(0.8f, 0.2f, -0.5f), Elbow = V(-0.4f, 1f, 0.4f), Curl = 0.1f, Spread = 1.6f }; break;
                case "point":          // and lands: one long arm straight out, one finger
                    a.Hips = V(4f, 0f, -4f); a.Turn = 0.10f; a.Twist = 0.45f; a.Bend = -0.14f; a.Nod = 0.02f; a.Jaw = 1f;
                    a.R = new Arm { At = V(78f, -8f, 104f), Hand = V(1f, 0f, 0.04f), Palm = V(0f, 0.2f, -1f), Elbow = V(0f, -1f, -0.4f), Curl = 1f, Index = 1f }; a.L = new Arm { At = V(-6f, 32f, 40f), Hand = V(0.2f, 0f, -1f), Palm = V(-1f, -0.3f, 0f), Elbow = V(-0.6f, 1f, 0.1f), Curl = 0.3f, Spread = 0.2f }; break;
                case "roar":          // below forty per cent: reared up, both arms thrown wide open to the sides and up
                    a.Hips = V(2f, 0f, 2f); a.Bow = -0.20f; a.Bend = -0.55f; a.Nod = -0.75f; a.Jaw = 1.3f;
                    a.R = new Arm { At = V(-2f, -78f, 132f), Hand = V(0.1f, -0.8f, 0.7f), Palm = V(1f, 0f, 0.1f), Elbow = V(-0.5f, -0.2f, -1f), Curl = 0.25f, Spread = 1.6f }; a.L = new Arm { At = V(-2f, 78f, 132f), Hand = V(0.1f, 0.8f, 0.7f), Palm = V(1f, 0f, 0.1f), Elbow = V(-0.5f, 0.2f, -1f), Curl = 0.25f, Spread = 1.6f }; break;
                case "crash":          // run into the wall: on his knees, folded over one hand, the skull hanging. Open to you
                    a.Hips = V(6f, 0f, -46f); a.Bow = 0.10f; a.Bend = 0.40f; a.Lean = 0.14f; a.Nod = 0.50f; a.Tilt = 0.30f; a.Jaw = 0.25f; a.HeelL = a.HeelR = 1.0f; a.Fr = V(-6f, 0f, 0f); a.Fl = V(-22f, 0f, 0f);
                    a.R = new Arm { At = V(38f, -30f, 9f), Hand = V(0.9f, -0.2f, -0.12f), Palm = V(-0.3f, 0f, -1f), Elbow = V(-0.3f, -1f, 0.3f), Curl = 0.1f, Spread = 1f }; a.L = new Arm { At = V(12f, 34f, 10f), Hand = V(-0.6f, 0.3f, -0.4f), Palm = V(-0.2f, 0f, 1f), Elbow = V(0f, 1f, 0.2f), Curl = 0.35f }; break;
                case "smash":          // through a boulder: thrown sideways, one arm flung out to catch himself
                    a.Hips = V(0f, 6f, -14f); a.Tip = 0.16f; a.Turn = 0.2f; a.Twist = 0.35f; a.Lean = 0.34f; a.Bend = 0.12f; a.Nod = 0.42f; a.Tilt = 0.40f; a.Jaw = 0.5f; a.Fr = V(4f, -10f, 0f);
                    a.R = new Arm { At = V(32f, -58f, 20f), Hand = V(0.5f, -0.5f, -0.7f), Palm = V(-0.6f, 0.3f, -0.6f), Elbow = V(-0.4f, -0.6f, 1f), Curl = 0f, Spread = 1f }; a.L = new Arm { At = V(-24f, 62f, 104f), Hand = V(-0.3f, 1f, 0.3f), Palm = V(0.6f, 0f, -0.7f), Elbow = V(-0.6f, 0.3f, 0.8f), Curl = 0.2f, Spread = 1.2f }; break;
                case "rise":          // out of his pile of bones: folded small, pushing himself up on both hands
                    a.Hips = V(0f, 0f, -44f); a.Bow = 0.16f; a.Bend = 0.24f; a.Nod = 0.10f; a.Tilt = -0.2f; a.Look = 0.25f; a.Jaw = 0.6f; a.HeelL = a.HeelR = 0.8f; a.Fl = V(-20f, 4f, 0f);
                    a.R = new Arm { At = V(26f, -40f, 9f), Hand = V(0.8f, -0.4f, -0.05f), Palm = V(-0.1f, 0f, -1f), Elbow = V(-0.5f, -0.6f, 1f), Curl = 0f, Spread = 1f }; a.L = new Arm { At = V(26f, 40f, 9f), Hand = V(0.8f, 0.4f, -0.05f), Palm = V(-0.1f, 0f, -1f), Elbow = V(-0.5f, 0.6f, 1f), Curl = 0f, Spread = 1f }; break;
                case "death":          // on his knees, then over on his face, the arms where they fell
                    a.Hips = V(-4f, 0f, -47f); a.Bow = 0.30f; a.Bend = 0.38f; a.Lean = 0.30f; a.Twist = 0.15f; a.Nod = 0.02f; a.Tilt = 1.15f; a.Look = -0.35f; a.Jaw = 0.9f; a.HeelL = a.HeelR = 1.35f; a.Fr = V(-14f, 0f, 0f); a.Fl = V(-30f, 0f, 0f);
                    a.R = new Arm { At = V(56f, -50f, 6f), Hand = V(1f, -0.3f, 0.12f), Palm = V(0f, 0f, -1f), Elbow = V(-0.2f, -1f, 0.1f), Curl = 0.18f, Spread = 0.5f }; a.L = new Arm { At = V(-20f, 62f, 5f), Hand = V(-0.9f, 0.3f, 0f), Palm = V(0f, 0f, 1f), Elbow = V(0.6f, 1f, 0f), Curl = 0.4f }; break;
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
        static P Reach(Model m, int k, P a, P e, P pole, M body)
        {
            var j = m.J[k]; float L1 = m.L[k][0], L2 = m.L[k][1]; int t = 5 + k * 4; var r = e - a; float far = r.Length, max = (L1 + L2) * 0.995f, min = Mathf.Abs(L1 - L2) + 1f; if (far > max) { r = r * (max / far); far = max; } if (far < min) { r = r.One * min; far = min; } e = a + r;
            var u = r.One; pole = (pole - u * pole.Dot(u)).One; float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var mid = a + u * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along));
            var r0 = j[2] - j[0]; var u0 = r0.One; var p0 = j[1] - j[0]; p0 = p0 - u0 * p0.Dot(u0); var n0 = r0.Cross(p0); var n = r.Cross(pole); Turns[t] = Frame(j[1] - j[0], n0, mid - a, n); Turns[t + 1] = Frame(j[2] - j[1], n0, e - mid, n); From[t] = j[0]; To[t] = a; From[t + 1] = j[1]; To[t + 1] = mid; From[t + 2] = j[2]; To[t + 2] = e; return e;
        }
        static void Pose(Model m, in Act a, P[] into, P[] intoN)
        {
            float K = m.K; var hips = M.Sz(a.Turn) * M.Sx(a.Tip) * M.Sy(a.Bow); var chest = hips * M.Sz(a.Twist) * M.Sx(a.Lean) * M.Sy(a.Bend); var skull = M.Sz(a.Turn * 0.3f + a.Look) * M.Sy(a.Nod) * M.Sx(a.Tilt); var neck = M.Half(chest, skull); var w = m.Waist + a.Hips * K; var ho = new P(m.Up.x, 0f, m.Up.z);
            Turns[26] = hips; From[26] = m.Waist; To[26] = w; Turns[0] = chest; From[0] = m.Waist; To[0] = w; Turns[1] = neck; From[1] = m.Neck; To[1] = chest * (m.Neck - m.Waist) + w; Turns[2] = skull; From[2] = ho; To[2] = neck * (ho - m.Neck) + To[1]; Turns[4] = skull * M.Sy(0.62f * (a.Jaw - 0.75f)); From[4] = m.Down; To[4] = skull * (m.Down - ho) + To[2];          // (the jaw was built three quarters open)
            for (int k = 0; k < 2; k++)          // the arms
            {
                var arm = k == 0 ? a.R : a.L; var j = m.J[k]; int t = 5 + k * 4; float side = k == 0 ? -1f : 1f; var e = Reach(m, k, chest * (j[0] - m.Waist) + w, arm.At * K, arm.Elbow, chest); var hand = Frame(j[3] - j[2], new P(-1f, 0f, 0f), arm.Hand, arm.Palm); Turns[t + 2] = hand; Turns[t + 3] = hand; From[t + 3] = j[3]; To[t + 3] = hand * (j[3] - j[2]) + e;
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
        public static string NameOf(int move) => Names[move];
        /// <summary>The lowest corner of him in a move, and where his two fists or palms and the tips of his fingers are (tiles, x forward, y to his left, z up).</summary>
        internal static (float low, int bone, P r, P l) Ground(int move) { var m = Get(); Pose(m, Of(Names[move]), Vs, Ns); float low = 99f; int bone = 0; for (int i = 0; i < m.V.Length; i++) if (Vs[i].z < low) { low = Vs[i].z; bone = m.Bone[i]; } P At(int k) { var q = Turns[5 + k * 4 + 3] * ((m.Digits[k * 5 + 2][0] - m.J[k][3])) + To[5 + k * 4 + 3]; return q * (1f / 32f); } return (low / 32f, bone, At(0), At(1)); }
    }
}
