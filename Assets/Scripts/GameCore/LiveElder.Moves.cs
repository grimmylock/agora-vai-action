// 2026-12-31: the Elder Gaunt's moves in time (Yan could not judge the wind-ups from stills). Every hit time is read from ElderClips (the claws) or GauntBoss (the marked moves), never typed in: the pose follows the fight's clock.
// A move is a row of poses with the moment each is reached. A wind-up gets most of the way there and then creeps on, so that he is never frozen; a blow speeds up into its hit; the follow-through slows down.
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveElder
    {
        enum Ease { Smooth, Hit, Out }
        struct Key { public float Ms; public Act To; public Ease How; public Key(float ms, Act to, Ease how) { Ms = ms; To = to; How = how; } }
        static readonly Dictionary<string, Key[]> Rows = new Dictionary<string, Key[]>();
        static Act Change(string from, System.Func<Act, Act> with) => with(Of(from));

        /// <summary>The poses of the blows themselves: where each lands, on the way there, and just after.</summary>
        static Act Blow(string of, int when)          // when: 0 on the way, 1 the hit, 2 the follow-through
        {
            var a = Stand; switch (of)
            {
                case "claw":          // from above his right down across you
                    a.Hips = V(when == 0 ? 0f : 8f, 0f, when == 0 ? -8f : -18f); a.Turn = when == 0 ? 0f : 0.22f; a.Twist = when == 0 ? -0.1f : when == 1 ? 0.50f : 0.75f; a.Bend = when == 0 ? 0f : 0.22f; a.Nod = 0.2f; a.Jaw = 1f; a.Fr = V(when == 0 ? 6f : 14f, 0f, when == 0 ? 6f : 0f);
                    a.R = new Arm { At = when == 0 ? V(46f, -46f, 116f) : when == 1 ? V(48f, 2f, 28f) : V(18f, 42f, 26f), Hand = when == 0 ? V(0.8f, 0f, 0.6f) : when == 1 ? V(0.8f, 0.3f, -0.7f) : V(-0.1f, 1f, -0.4f), Palm = when == 0 ? V(0.6f, 0.4f, -0.8f) : V(-0.6f, 0.8f, -0.3f), Elbow = V(-0.3f, -1f, 0.2f), Curl = when == 2 ? 0.45f : 0.12f, Spread = 1f };
                    a.L = new Arm { At = V(-8f, 40f, 48f), Hand = V(-0.3f, 0.3f, -0.9f), Palm = V(-0.8f, -0.3f, 0f), Elbow = V(-0.7f, 1f, 0.2f), Curl = 0.3f, Spread = 0.5f }; break;
                case "claw left":          // low and flat, from his left
                    a.Hips = V(when == 0 ? 2f : 8f, 0f, -20f); a.Turn = when == 0 ? 0.05f : -0.22f; a.Twist = when == 0 ? 0.2f : when == 1 ? -0.45f : -0.75f; a.Bend = 0.20f; a.Nod = 0.2f; a.Jaw = 1f; a.Fl = V(when == 0 ? 6f : 12f, 0f, when == 0 ? 5f : 0f);
                    a.L = new Arm { At = when == 0 ? V(38f, 58f, 48f) : when == 1 ? V(50f, -2f, 38f) : V(14f, -44f, 42f), Hand = when == 0 ? V(0.7f, 0.8f, -0.1f) : when == 1 ? V(0.9f, -0.4f, -0.3f) : V(-0.2f, -1f, -0.2f), Palm = when == 0 ? V(0.7f, -0.7f, 0f) : V(-0.4f, -1f, 0f), Elbow = V(-0.3f, 1f, 0.5f), Curl = when == 2 ? 0.45f : 0.12f, Spread = 1f };
                    a.R = new Arm { At = V(-12f, -42f, 50f), Hand = V(-0.3f, -0.3f, -0.9f), Palm = V(-0.8f, 0.3f, 0f), Elbow = V(-0.7f, -1f, 0.2f), Curl = 0.3f, Spread = 0.5f }; break;
                case "lunge":          // thrown forward behind both claws, jaws first
                    a.Hips = V(when == 0 ? 4f : 22f, 0f, when == 0 ? -20f : -18f); a.Bow = when == 0 ? 0f : 0.16f; a.Bend = when == 0 ? 0.05f : 0.26f; a.Nod = 0f; a.Jaw = 1.25f; a.Fr = V(when == 0 ? 14f : 40f, 0f, when == 0 ? 8f : 0f); a.HeelL = when == 0 ? 0.3f : 0.6f;
                    for (int k = 0; k < 2; k++) { float s = k == 0 ? -1f : 1f; var arm = new Arm { At = when == 0 ? V(34f, s * 40f, 66f) : when == 1 ? V(62f, s * 14f, 44f) : V(46f, s * 22f, 26f), Hand = when == 2 ? V(0.5f, 0f, -0.9f) : V(1f, -s * 0.2f, -0.2f), Palm = when == 2 ? V(-0.9f, 0f, -0.4f) : V(-0.2f, -s * 0.5f, -1f), Elbow = V(-0.3f, s, 0.4f), Curl = when == 2 ? 0.5f : 0.05f, Spread = 1.1f }; if (k == 0) a.R = arm; else a.L = arm; } break;
                default:          // "slam" and "pound": both fists into the floor in front of his feet
                    a.Hips = V(when == 0 ? 0f : 4f, 0f, when == 0 ? -4f : when == 1 ? -30f : -26f); a.Bow = when == 0 ? 0f : 0.12f; a.Bend = when == 0 ? 0f : 0.46f; a.Nod = when == 0 ? 0.1f : 0.35f; a.Jaw = 1.1f;
                    for (int k = 0; k < 2; k++) { float s = k == 0 ? -1f : 1f; var arm = new Arm { At = when == 0 ? V(46f, s * 10f, 142f) : V(44f, s * 9f, when == 1 ? 14f : 18f), Hand = when == 0 ? V(1f, 0f, 0.3f) : V(0.35f, 0f, -1f), Palm = when == 0 ? V(0.3f, 0f, -1f) : V(-1f, 0f, -0.35f), Elbow = V(-0.2f, s, 0.2f), Curl = 1f }; if (k == 0) a.R = arm; else a.L = arm; } break;
            }
            return a;
        }

        /// <summary>One blow in a row of keys: the wind-up from `from`, held and creeping, then down so that it lands exactly `at`.</summary>
        static void Strike(List<Key> keys, string wind, float from, float at, float snap)
        {
            var w = Of(wind); var before = keys.Count > 0 ? keys[keys.Count - 1].To : Stand; float room = at - snap - from;
            keys.Add(new Key(from + room * 0.55f, Act.Mix(before, w, 0.9f), Ease.Smooth)); keys.Add(new Key(at - snap, w, Ease.Smooth)); keys.Add(new Key(at - snap * 0.4f, Blow(wind, 0), Ease.Hit)); keys.Add(new Key(at, Blow(wind, 1), Ease.Smooth)); keys.Add(new Key(at + 110f, Blow(wind, 2), Ease.Out));
        }

        static Key[] Row(string clip)
        {
            if (Rows.TryGetValue(clip, out var made)) return made; var k = new List<Key>(); float end = ElderClips.Seconds(clip == "press" ? "pound" : clip) * 1000f; k.Add(new Key(0f, Stand, Ease.Smooth));
            switch (clip)
            {
                case "combo2": case "combo3": case "combo4":
                    var hits = ElderClips.Get(clip).Contacts; for (int i = 0; i < hits.Length; i++) Strike(k, i == 0 ? "claw" : i == 1 ? "claw left" : i == 2 ? "lunge" : "slam", i == 0 ? 0f : hits[i - 1] + 110f, hits[i], i == 3 ? 150f : 100f); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "pound":
                {
                    float a = GauntBoss.PoundTele * 1000f, b = a + GauntBoss.RingGap * 1000f; Strike(k, "pound", 0f, a, 150f); Strike(k, "pound", a + 200f, b, 150f); k.Add(new Key(b + 350f, Blow("pound", 2), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                }
                case "rake":
                {
                    float a = GauntBoss.RakeTele * 1000f; var w = Of("rake"); k.Add(new Key(430f, Act.Mix(Stand, w, 0.9f), Ease.Smooth)); k.Add(new Key(a - 60f, w, Ease.Smooth));
                    Act Drag(P at, P hand, float turn) { var d = w; d.Hips = V(4f, 0f, -26f); d.Turn = turn * 0.5f; d.Twist = turn; d.Jaw = 1.1f; d.R = new Arm { At = at, Hand = hand, Palm = V(0.8f, 0.4f, -0.3f), Elbow = V(-0.3f, -1f, 0.4f), Curl = 0.25f, Spread = 1.2f }; return d; }
                    k.Add(new Key(a + 40f, Drag(V(0f, -60f, 19f), V(0f, -0.4f, -1f), -0.1f), Ease.Hit)); k.Add(new Key(a + 140f, Drag(V(58f, -18f, 22f), V(0.4f, 0f, -1f), 0.45f), Ease.Smooth)); k.Add(new Key(a + 330f, Drag(V(56f, 26f, 48f), V(0.9f, 0.5f, 0.2f), 0.75f), Ease.Out)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                }
                case "crouch": k.Add(new Key(380f, Act.Mix(Stand, Of("crouch"), 0.9f), Ease.Smooth)); k.Add(new Key(GauntBoss.ChargeTele * 1000f, Change("crouch", c => { c.Hips = c.Hips + V(-12f, 0f, -4f); return c; }), Ease.Smooth)); break;          // (it creeps back, like a cat about to jump)
                case "crash":          // the wall throws him back, he folds, and stays down for the whole time
                    k[0] = new Key(0f, Change("crouch", c => { c.Hips = V(8f, 0f, -8f); return c; }), Ease.Smooth); k.Add(new Key(90f, Change("roar", c => { c.Hips = V(-16f, 0f, -6f); c.Nod = -0.4f; return c; }), Ease.Out)); k.Add(new Key(420f, Of("crash"), Ease.Hit)); k.Add(new Key(560f, Change("crash", c => { c.Hips = c.Hips + V(0f, 0f, 5f); c.Nod -= 0.12f; return c; }), Ease.Out)); k.Add(new Key(760f, Of("crash"), Ease.Smooth)); k.Add(new Key(end, Change("crash", c => { c.Nod -= 0.10f; c.Bend -= 0.05f; return c; }), Ease.Smooth)); break;
                case "smash": k[0] = new Key(0f, Change("crouch", c => { c.Hips = V(8f, 0f, -8f); return c; }), Ease.Smooth); k.Add(new Key(180f, Of("smash"), Ease.Out)); k.Add(new Key(end - 280f, Change("smash", c => { c.Tip *= 0.5f; c.Lean *= 0.6f; return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "press":          // a hand laid on the floor and leant on; when the floor bursts he shoves down and the fingers dig in
                {
                    float a = GauntBoss.BurrowTele * 1000f; k.Add(new Key(420f, Act.Mix(Stand, Of("press"), 0.9f), Ease.Smooth)); k.Add(new Key(a - 90f, Of("press"), Ease.Smooth)); k.Add(new Key(a, Change("press", c => { c.Hips = c.Hips + V(6f, 0f, -5f); c.Bend += 0.12f; c.R.Curl = 0.3f; c.Jaw = 1f; c.L.At = V(-20f, 62f, 104f); return c; }), Ease.Hit)); k.Add(new Key(a + 500f, Change("press", c => { c.R.Curl = 0.3f; c.Jaw = 0.8f; return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                }
                case "scream":          // breathes in, screams, and then the arm snaps out
                    k.Add(new Key(330f, Change("stand", c => { c.Hips = V(0f, 0f, -14f); c.Bend = 0.25f; c.Nod = 0.5f; c.Jaw = 0.1f; return c; }), Ease.Smooth)); k.Add(new Key(600f, Of("scream"), Ease.Out)); k.Add(new Key(1390f, Of("scream"), Ease.Smooth)); k.Add(new Key(1560f, Of("point"), Ease.Hit)); k.Add(new Key(end - 300f, Change("point", c => { c.R.At = c.R.At + V(4f, 0f, 2f); return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "roar": k.Add(new Key(380f, Change("crouch", c => { c.Nod = 0.6f; c.Bow = 0.1f; return c; }), Ease.Smooth)); k.Add(new Key(740f, Of("roar"), Ease.Out)); k.Add(new Key(end - 430f, Of("roar"), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "rise": k[0] = new Key(0f, Change("rise", c => { c.Hips = V(0f, 0f, -48f); c.Bend = 0.38f; c.Nod = 0.45f; c.Jaw = 0f; return c; }), Ease.Smooth); k.Add(new Key(700f, Of("rise"), Ease.Smooth)); k.Add(new Key(1050f, Change("rise", c => { c.Hips = V(0f, 0f, -40f); c.Lean = 0.12f; c.Nod = 0.3f; return c; }), Ease.Smooth)); k.Add(new Key(1800f, Change("stand", c => { c.Hips = V(2f, 0f, 2f); c.Bend = -0.25f; c.Nod = -0.3f; c.Jaw = 0.9f; return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "death":          // hit, down on his knees, a last breath, over on his side
                    k.Add(new Key(170f, Change("scream", c => { c.Hips = V(-8f, 0f, -4f); c.Nod = -0.5f; return c; }), Ease.Out)); k.Add(new Key(950f, Change("crash", c => { c.Nod = 0.3f; c.Tilt = 0.1f; return c; }), Ease.Hit)); k.Add(new Key(1150f, Of("crash"), Ease.Out)); k.Add(new Key(1950f, Change("crash", c => { c.Nod -= 0.1f; return c; }), Ease.Smooth)); k.Add(new Key(2600f, Of("death"), Ease.Hit)); k.Add(new Key(2750f, Change("death", c => { c.Hips = c.Hips + V(0f, 0f, 2f); return c; }), Ease.Out)); k.Add(new Key(2950f, Of("death"), Ease.Smooth)); break;
            }
            return Rows[clip] = k.ToArray();
        }

        /// <summary>What he looks like `ms` into a move of the fight.</summary>
        internal static Act At(string clip, float ms)
        {
            var k = Row(clip); int i = 1; while (i < k.Length && ms >= k[i].Ms) i++; Act a; if (i >= k.Length) a = k[k.Length - 1].To; else { float t = Mathf.Clamp01((ms - k[i - 1].Ms) / Mathf.Max(1f, k[i].Ms - k[i - 1].Ms)); t = k[i].How == Ease.Hit ? t * t : k[i].How == Ease.Out ? 1f - (1f - t) * (1f - t) : t * t * (3f - 2f * t); a = Act.Mix(k[i - 1].To, k[i].To, t); }
            if (clip == "scream" && ms > 600f && ms < 1390f || clip == "roar" && ms > 740f && ms < 2400f) { a.Nod += 0.05f * Mathf.Sin(ms * 0.055f); a.Look += 0.07f * Mathf.Sin(ms * 0.021f); a.Jaw += 0.10f * Mathf.Sin(ms * 0.048f); }          // the scream shakes him
            return a;
        }

        /// <summary>Walking (run false) or charging. way: how far along his pair of steps, 0 to 1. A foot on the floor goes back exactly as fast as he goes forward: StepPx of his length for every pair.</summary>
        internal static float StepPx(bool run) => run ? 210f : 74f;
        internal static Act Gait(float way, bool run)
        {
            float down = run ? 0.32f : 0.64f, stance = StepPx(run) * down; var a = Stand; (P at, float heel, float fore) Foot(float p, float rest)
            {
                p -= Mathf.Floor(p); float x, z = 0f, heel = 0f; if (p < down) { float u = p / down; x = stance * (0.5f - u); heel = u > 0.7f ? (u - 0.7f) * 1.6f : 0f; } else { float u = (p - down) / (1f - down), s = u * u * (3f - 2f * u); x = stance * (s - 0.5f); z = (run ? 26f : 13f) * Mathf.Sin(u * Mathf.PI); heel = 0.48f * (1f - u) + (run ? 0.5f : 0.25f) * Mathf.Sin(u * Mathf.PI); }
                return (V(x + (run ? -18f : -31f) - rest, 0f, z), heel, x / stance * 2f);
            }
            var r = Foot(way, -41f); var l = Foot(way + 0.5f, -22f); a.Fr = r.at; a.Fl = l.at; a.HeelR = r.heel; a.HeelL = l.heel; float swing = (l.fore - r.fore) * 0.5f, bob = Mathf.Cos(way * Mathf.PI * 4f - (run ? 0.6f : 1.2f));          // swing: 1 his left foot in front
            if (run)
            {
                a.Hips = V(4f, 0f, -10f + 5f * bob); a.Bow = 0.30f; a.Bend = 0.34f + 0.05f * bob; a.Twist = -0.22f * swing; a.Turn = 0.10f * swing; a.Nod = 1.0f - 0.05f * bob; a.Jaw = 0.4f;
                a.R = new Arm { At = V(22f + 42f * swing, -36f, 26f + 16f * Mathf.Max(0f, -swing)), Hand = V(0.5f + 0.4f * swing, 0f, -1f), Palm = V(-1f, 0f, -0.3f), Elbow = V(-0.6f, -1f, 0.3f), Curl = 0.5f, Spread = 0.5f }; a.L = new Arm { At = V(22f - 42f * swing, 36f, 26f + 16f * Mathf.Max(0f, swing)), Hand = V(0.5f - 0.4f * swing, 0f, -1f), Palm = V(-1f, 0f, -0.3f), Elbow = V(-0.6f, 1f, 0.3f), Curl = 0.5f, Spread = 0.5f }; return a;
            }
            a.Hips = V(0f, 3f * Mathf.Sin(way * Mathf.PI * 2f + 0.6f) * -1f, -7f + 2.5f * bob); a.Turn = 0.10f * swing; a.Twist = -0.24f * swing; a.Tip = 0.05f * swing; a.Lean = -0.07f * swing; a.Bend = 0.06f + 0.03f * bob; a.Nod = 0.06f - 0.05f * bob; a.Look = 0.04f * swing;
            a.R = new Arm { At = V(17f + 20f * swing, -30f, 33f + 7f * Mathf.Abs(swing)), Hand = V(0.2f + 0.4f * swing, 0.05f, -1f), Palm = V(-1f, 0.3f, -0.2f), Elbow = V(-0.8f, -1f, 0.1f), Curl = 0.35f, Spread = 0.3f }; a.L = new Arm { At = V(17f - 20f * swing, 30f, 33f + 7f * Mathf.Abs(swing)), Hand = V(0.2f - 0.4f * swing, -0.05f, -1f), Palm = V(-1f, -0.3f, -0.2f), Elbow = V(-0.8f, 1f, 0.1f), Curl = 0.35f, Spread = 0.3f }; return a;
        }

        /// <summary>For the films: a whole move as the fight plays it, with half a second of standing before it. False when it is over.</summary>
        internal static Act Film(string what, float ms)
        {
            ms -= 400f; float Sec(string c) => ElderClips.Seconds(c) * 1000f; Act Back(Act from, float t) => Act.Mix(from, Stand, Mathf.SmoothStep(0f, 1f, t / 400f));
            if (what == "walk" || what == "enraged") { float speed = what == "walk" ? 1.6f : 2.6f; var w = Gait((ms + 400f) * 0.001f * speed * 45.5f / StepPx(false), false); if (what == "enraged") { w.Hips = w.Hips + V(2f, 0f, -9f); w.Bend += 0.16f; w.Jaw = 0.8f; } return w; }
            if (ms < 0f) return what == "rise" ? At("rise", 0f) : Stand;
            if (what == "charge wall" || what == "charge rock") { float a = GauntBoss.ChargeTele * 1000f, run = 900f; string end = what == "charge wall" ? "crash" : "smash"; if (ms < a) return At("crouch", ms); ms -= a; if (ms < run) return Act.Mix(At("crouch", a), Gait(ms * 0.001f * GauntBoss.ChargeSpeed * 45.5f / StepPx(true), true), ms / 160f); ms -= run; return ms < Sec(end) ? At(end, ms) : Back(At(end, Sec(end)), ms - Sec(end)); }
            return At(what, ms);
        }
        public static bool ShowFilm(string what, float ms, float yaw, UnityEngine.Mesh into) { var m = Get(); if (m == null) return false; var a = Film(what, ms); if (what != "death" || ms < 2600f) { a.Bend += 0.022f * Mathf.Sin(ms * 0.0026f); a.Hips.z += 0.8f * Mathf.Sin(ms * 0.0026f + 0.8f); } /* he breathes */ Pose(m, a, Vs, Ns); LiveMaw.Build(Vs, Ns, yaw, false, m, into); return true; }
    }
}
