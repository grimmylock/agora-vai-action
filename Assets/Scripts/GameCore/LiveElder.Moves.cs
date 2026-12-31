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

        /// <summary>The poses of the blows themselves. when: 0 on the way, 1 the hit, 2 dragged back after it. Every hand goes INTO the floor, a tile ahead of him and inside his mark, with his whole weight behind it: he falls onto it.</summary>
        static Act Blow(string of, int when)
        {
            var a = Stand; float x = when == 2 ? 36f : 44f, z = when == 2 ? 32f : 28f; var stab = V(0.25f, 0f, -1f); var back = V(-1f, 0f, -0.25f); switch (of)
            {
                case "claw":          // straight out and down, like a spear
                    a.Hips = when == 0 ? V(4f, 0f, -8f) : V(when == 1 ? 14f : 6f, 0f, when == 1 ? -30f : -26f); a.Bow = when == 0 ? 0f : 0.10f; a.Bend = when == 0 ? 0.02f : 0.24f; a.Twist = when == 0 ? 0.05f : 0.22f; a.Nod = when == 1 ? 0.14f : 0.02f; a.Jaw = 1.1f; a.Fr = when == 0 ? V(8f, 0f, 8f) : V(18f, 0f, 0f);
                    a.R = when == 0 ? A(0, V(48f, 12f, 82f), V(1f, 0f, -0.3f), V(-0.3f, 0f, -1f), V(-0.8f, 0.2f, 1f), 0f, 0f) : A(0, V(x, 8f, z), stab, back, V(-0.9f, 0.2f, 0.5f), when == 2 ? 0.35f : 0f, 0.3f); a.L = Folded(1); break;
                case "claw left":          // from straight above, like an axe
                    a.Hips = when == 0 ? V(2f, 0f, 0f) : V(when == 1 ? 16f : 8f, 0f, when == 1 ? -32f : -27f); a.Bow = when == 0 ? 0f : 0.10f; a.Bend = when == 0 ? -0.05f : 0.28f; a.Twist = when == 0 ? 0f : -0.20f; a.Nod = when == 1 ? 0.18f : 0.04f; a.Jaw = 1.1f; a.Fl = when == 0 ? V(4f, 6f, 8f) : V(12f, 12f, 0f);
                    a.L = when == 0 ? A(1, V(60f, 12f, 134f), V(1f, 0f, -0.4f), V(-0.4f, 0f, -1f), V(-0.4f, 0.4f, 1f), 0f, 0.1f) : A(1, V(x, 6f, z), stab, back, V(-0.9f, 0.2f, 0.5f), when == 2 ? 0.35f : 0f, 0.4f); a.R = Folded(0); a.R.At.y -= 8f; a.R.At.z += 8f; break;
                case "lunge":          // thrown at you off both feet, both arms like spears, the jaws after them
                    a.Hips = when == 0 ? V(10f, 0f, -4f) : V(when == 1 ? 30f : 24f, 0f, when == 1 ? -34f : -30f); a.Bow = when == 0 ? 0f : 0.14f; a.Bend = when == 0 ? 0f : 0.22f; a.Nod = when == 1 ? 0.10f : -0.05f; a.Jaw = when == 2 ? 0.2f : 1.35f; a.Fr = when == 0 ? V(30f, -8f, 12f) : V(36f, -14f, 0f); a.Fl = when == 0 ? V(8f, 8f, 12f) : V(14f, 14f, 0f); a.HeelL = when == 0 ? 0.7f : 0.1f;
                    for (int k = 0; k < 2; k++) { var arm = when == 0 ? A(k, V(62f, 12f, 72f), V(1f, 0f, -0.3f), V(-0.3f, 0f, -1f), V(-0.8f, 0.3f, 1f), 0f, 0f) : A(k, V(x + 6f, 9f, z), stab, back, V(-0.9f, 0.3f, 0.6f), when == 2 ? 0.4f : 0f, 0.4f); if (k == 0) a.R = arm; else a.L = arm; } break;
                default:          // "slam" and "pound": he drops like a felled tree, both fists first
                    a.Hips = when == 0 ? V(8f, 0f, 6f) : V(when == 1 ? 14f : 10f, 0f, when == 1 ? -40f : -34f); a.Bow = when == 0 ? -0.05f : 0.16f; a.Bend = when == 0 ? -0.08f : when == 1 ? 0.44f : 0.36f; a.Nod = when == 0 ? -0.05f : when == 1 ? 0.50f : 0.25f; a.Jaw = when == 1 ? 0.1f : 1.1f; if (when == 0) { a.Fr = V(6f, 0f, 9f); a.Fl = V(6f, 0f, 9f); a.HeelR = a.HeelL = 0.6f; }
                    for (int k = 0; k < 2; k++) { var arm = when == 0 ? A(k, V(56f, 7f, 150f), V(1f, 0f, 0.2f), V(0.2f, 0f, -1f), V(0f, 1f, 0.3f), 1f) : A(k, V(42f, 8f, 13f), V(0.35f, 0f, -1f), V(-1f, 0f, -0.35f), V(-0.8f, 0.6f, 0.4f), 1f); if (k == 0) a.R = arm; else a.L = arm; } break;
            }
            return a;
        }

        const float Fall = 80f, Freeze = 120f;          // ms: a blow comes down in two pictures, and everything stops on the hit
        /// <summary>One blow in a row of keys: the wind-up from `from`, held nearly still, then down so that it lands exactly `at`; there he stops dead, and only then drags the hand back.</summary>
        static void Strike(List<Key> keys, string wind, float from, float at, float freeze = Freeze)
        {
            var w = Of(wind); var before = keys[keys.Count - 1].To; float room = at - Fall - from; if (wind == "lunge") { var mid = Act.Mix(before, w, 0.5f); mid.R.At = V(30f, -46f, 66f); mid.L.At = V(34f, 46f, 66f); mid.R.Own = mid.L.Own = 0f; keys.Add(new Key(from + room * 0.3f, mid, Ease.Smooth)); }          // (his arms go back round his knees)
            keys.Add(new Key(from + room * 0.6f, Act.Mix(before, w, 0.93f), Ease.Smooth)); keys.Add(new Key(at - Fall, w, Ease.Smooth)); keys.Add(new Key(at - Fall * 0.45f, Blow(wind, 0), Ease.Hit)); keys.Add(new Key(at, Blow(wind, 1), Ease.Smooth)); keys.Add(new Key(at + freeze, Blow(wind, 1), Ease.Smooth));
            if (wind.StartsWith("claw") || wind == "lunge") keys.Add(new Key(at + freeze + 60f, Blow(wind, 2), Ease.Out));
        }

        static Key[] Row(string clip)
        {
            if (Rows.TryGetValue(clip, out var made)) return made; var k = new List<Key>(); float end = ElderClips.Seconds(clip == "press" ? "pound" : clip) * 1000f; k.Add(new Key(0f, Stand, Ease.Smooth));
            switch (clip)
            {
                case "combo2": case "combo3": case "combo4":
                    var hits = ElderClips.Get(clip).Contacts; for (int i = 0; i < hits.Length; i++) Strike(k, i == 0 ? "claw" : i == 1 ? "claw left" : i == 2 ? "lunge" : "slam", i == 0 ? 0f : hits[i - 1] + 180f, hits[i]); k.Add(new Key(end - 260f, hits.Length > 3 ? Blow("slam", 2) : Blow(hits.Length > 2 ? "lunge" : "claw left", 2), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "pound":
                {
                    float a = GauntBoss.PoundTele * 1000f, b = a + GauntBoss.RingGap * 1000f; Strike(k, "pound", 0f, a); Strike(k, "pound", a + Freeze, b); k.Add(new Key(b + 420f, Blow("pound", 2), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                }
                case "rake":
                {
                    float a = GauntBoss.RakeTele * 1000f; var w = Of("rake"); var wide = Act.Mix(Stand, w, 0.45f); wide.R.At = V(-8f, -52f, 50f); k.Add(new Key(210f, wide, Ease.Smooth)); k.Add(new Key(460f, Act.Mix(Stand, w, 0.93f), Ease.Out)); k.Add(new Key(a - 60f, w, Ease.Smooth));
                    Act Drag(P at, P hand, float twist, float curl) { var d = w; d.Hips = V(8f, 0f, -28f); d.Turn = 0f; d.Twist = twist; d.Bend = 0.16f; d.Jaw = 1.2f; d.R = A(0, at, hand, V(1f, 0f, -0.3f), V(-0.8f, 0.2f, 0.8f), curl, 0.9f); d.L = Folded(1); return d; }
                    k.Add(new Key(a, Drag(V(-10f, 44f, 23f), V(-0.3f, 0f, -1f), 0f, 0.2f), Ease.Hit)); k.Add(new Key(a + 70f, Drag(V(54f, 16f, 22f), V(0.3f, 0f, -1f), 0.24f, 0.2f), Ease.Smooth)); k.Add(new Key(a + 150f, Drag(V(74f, 8f, 66f), V(1f, 0f, 0.4f), 0.30f, 0.3f), Ease.Out)); k.Add(new Key(a + 400f, Drag(V(70f, 8f, 60f), V(1f, 0f, 0.2f), 0.28f, 0.3f), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                }
                case "crouch":          // before the charge: he drops on all fours, rakes the floor twice with the bare hand like a bull, then sinks back
                {
                    float a = GauntBoss.ChargeTele * 1000f; Act Scrape(float x, float z) => Change("crouch", c => { c.R = Paw(0, x, z); c.Twist = z > 0f ? -0.06f : 0.06f; return c; }); k.Add(new Key(330f, Of("crouch"), Ease.Hit));
                    for (int n = 0; n < 2; n++) { k.Add(new Key(440f + n * 230f, Scrape(62f, 14f), Ease.Smooth)); k.Add(new Key(490f + n * 230f, Scrape(60f, 0f), Ease.Hit)); k.Add(new Key(600f + n * 230f, Scrape(22f, 0f), Ease.Out)); }
                    k.Add(new Key(a - 60f, Change("crouch", c => { c.Hips = c.Hips + V(-14f, 0f, -12f); c.Bend += 0.06f; c.Jaw = 0.1f; return c; }), Ease.Smooth)); k.Add(new Key(a, Change("crouch", c => { c.Hips = c.Hips + V(-14f, 0f, -12f); c.Jaw = 1.1f; return c; }), Ease.Smooth)); break;
                }
                case "crash":          // the wall throws him back, he folds, and stays down for the whole time
                    k[0] = new Key(0f, Change("crouch", c => { c.Hips = V(8f, 0f, -8f); return c; }), Ease.Smooth); k.Add(new Key(90f, Change("roar", c => { c.Hips = V(-20f, 0f, -10f); c.Nod = -0.7f; c.Tilt = 0.4f; return c; }), Ease.Out)); k.Add(new Key(420f, Of("crash"), Ease.Hit)); k.Add(new Key(560f, Change("crash", c => { c.Hips = c.Hips + V(0f, 0f, 5f); c.Nod -= 0.12f; return c; }), Ease.Out)); k.Add(new Key(760f, Of("crash"), Ease.Smooth)); k.Add(new Key(end, Change("crash", c => { c.Nod -= 0.10f; c.Bend -= 0.05f; return c; }), Ease.Smooth)); break;
                case "smash": k[0] = new Key(0f, Change("crouch", c => { c.Hips = V(8f, 0f, -8f); return c; }), Ease.Smooth); k.Add(new Key(180f, Of("smash"), Ease.Out)); k.Add(new Key(end - 280f, Change("smash", c => { c.Tip *= 0.5f; c.Lean *= 0.6f; return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "press":          // a hand laid on the floor and leant on; when the floor bursts he shoves down and the fingers dig in
                {
                    float a = GauntBoss.BurrowTele * 1000f; k.Add(new Key(420f, Act.Mix(Stand, Of("press"), 0.9f), Ease.Smooth)); k.Add(new Key(a - 90f, Of("press"), Ease.Smooth)); k.Add(new Key(a, Change("press", c => { c.Hips = c.Hips + V(6f, 0f, -5f); c.Bend += 0.12f; c.R.Curl = 0.3f; c.Jaw = 1f; return c; }), Ease.Hit)); k.Add(new Key(a + 500f, Change("press", c => { c.R.Curl = 0.3f; c.Jaw = 0.8f; return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                }
                case "scream":          // breathes in, screams, and then the arm snaps out
                    k.Add(new Key(330f, Change("stand", c => { c.Hips = V(0f, 0f, -14f); c.Hips = V(-14f, 0f, -6f); c.Bend = -0.25f; c.Nod = 0.35f; c.Jaw = 0.05f; return c; }), Ease.Smooth)); k.Add(new Key(480f, Of("scream"), Ease.Hit)); k.Add(new Key(1390f, Of("scream"), Ease.Smooth)); k.Add(new Key(1470f, Of("point"), Ease.Hit)); k.Add(new Key(end - 300f, Change("point", c => { c.R.At = c.R.At + V(4f, 0f, 2f); return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "roar": k.Add(new Key(380f, Change("crouch", c => { c.Nod = 0.6f; c.Bow = 0.1f; return c; }), Ease.Smooth)); k.Add(new Key(740f, Of("roar"), Ease.Out)); k.Add(new Key(end - 430f, Of("roar"), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "rise": k[0] = new Key(0f, Change("rise", c => { c.Hips = V(0f, 0f, -48f); c.Bend = 0.38f; c.Nod = 0.45f; c.Jaw = 0f; return c; }), Ease.Smooth); k.Add(new Key(700f, Of("rise"), Ease.Smooth)); k.Add(new Key(1050f, Change("rise", c => { c.Hips = V(0f, 0f, -40f); c.Lean = 0.12f; c.Nod = 0.3f; return c; }), Ease.Smooth)); k.Add(new Key(1800f, Change("stand", c => { c.Hips = V(2f, 0f, 2f); c.Bend = -0.25f; c.Nod = -0.3f; c.Jaw = 0.9f; return c; }), Ease.Smooth)); k.Add(new Key(end, Stand, Ease.Smooth)); break;
                case "death":          // hit, down on his knees, a last breath, over on his side
                    k.Add(new Key(170f, Change("scream", c => { c.Hips = V(-8f, 0f, -4f); c.Nod = -0.5f; return c; }), Ease.Out)); k.Add(new Key(950f, Change("crash", c => { c.Nod = 0.3f; c.Tilt = 0.1f; return c; }), Ease.Hit)); k.Add(new Key(1150f, Of("crash"), Ease.Out)); k.Add(new Key(1950f, Change("crash", c => { c.Nod -= 0.1f; return c; }), Ease.Smooth)); k.Add(new Key(2600f, Of("death"), Ease.Hit)); k.Add(new Key(2750f, Change("death", c => { c.Hips = c.Hips + V(0f, 0f, 2f); return c; }), Ease.Out)); k.Add(new Key(2950f, Of("death"), Ease.Smooth)); break;
            }
            return Rows[clip] = k.ToArray();
        }

        static Act Raw(string clip, float ms)
        {
            var k = Row(clip); int i = 1; while (i < k.Length && ms >= k[i].Ms) i++; if (i >= k.Length) return k[k.Length - 1].To;
            float t = Mathf.Clamp01((ms - k[i - 1].Ms) / Mathf.Max(1f, k[i].Ms - k[i - 1].Ms)); t = k[i].How == Ease.Hit ? t * t : k[i].How == Ease.Out ? 1f - (1f - t) * (1f - t) : t * t * (3f - 2f * t); return Act.Mix(k[i - 1].To, k[i].To, t);
        }
        /// <summary>When the blows of a move land, ms.</summary>
        internal static float[] Hits(string clip) { if (HitsOf.TryGetValue(clip, out var h)) return h; float a; switch (clip) { case "combo2": case "combo3": case "combo4": h = System.Array.ConvertAll(ElderClips.Get(clip).Contacts, q => (float)q); break; case "rake": h = new[] { GauntBoss.RakeTele * 1000f }; break; case "pound": a = GauntBoss.PoundTele * 1000f; h = new[] { a, a + GauntBoss.RingGap * 1000f }; break; case "press": h = new[] { GauntBoss.BurrowTele * 1000f }; break; case "crash": h = new[] { 0f, 330f }; break; case "smash": h = new[] { 0f }; break; default: h = new float[0]; break; } return HitsOf[clip] = h; }
        static readonly Dictionary<string, float[]> HitsOf = new Dictionary<string, float[]>();

        /// <summary>What he looks like `ms` into a move of the fight. His weight goes first and his skull comes last (a heavy body never moves all at once), but the hands are on time; a hit goes back up through him.</summary>
        internal static Act At(string clip, float ms)
        {
            var a = Raw(clip, ms); var body = Raw(clip, ms + 35f); var skull = Raw(clip, ms - 45f); a.Hips = body.Hips; a.Bow = body.Bow; a.Bend = body.Bend; a.Twist = body.Twist; a.Turn = body.Turn; a.Nod = skull.Nod; a.Look = skull.Look; a.Tilt = skull.Tilt; a.Jaw = skull.Jaw;
            var hits = Hits(clip); for (int i = 0; i < hits.Length; i++) { float s = ms - hits[i]; if (s < 0f || s > 420f) continue; float hard = clip.StartsWith("combo") && i < 3 ? 0.6f : 1f, w = Mathf.Exp(-s / 95f) * Mathf.Sin(s * 0.075f) * hard; a.Hips = a.Hips + V(0f, 0f, 5f * w); a.Bend -= 0.05f * w; a.Nod += 0.13f * w; a.Tilt += 0.05f * w; }
            if (clip == "scream" && ms > 480f && ms < 1300f || clip == "roar" && ms > 740f && ms < 2400f) { a.Nod += 0.035f * Mathf.Sin(ms * 0.12f); a.Look += 0.05f * Mathf.Sin(ms * 0.031f); a.Tilt += 0.04f * Mathf.Sin(ms * 0.09f); a.Jaw += 0.08f * Mathf.Sin(ms * 0.10f); }          // it shakes him
            return a;
        }

        /// <summary>One foot (or hand) of a gait. p: how far along the step, 0 where it lands; it stays down for `down` of it and goes back over `stance` meanwhile, exactly as fast as he goes forward. Gives where it is along him (front: where it lands) and how high it is lifted (0 to 1).</summary>
        static (float x, float up, float u) Tread(float p, float down, float front, float stance)
        {
            p -= Mathf.Floor(p); if (p < down) return (front - stance * p / down, 0f, p / down); float u = (p - down) / (1f - down), s = u * u * (3f - 2f * u); return (front - stance * (1f - s), Mathf.Sin(u * Mathf.PI), 1f + u);
        }
        internal static float StepPx(bool run) => run ? 236f : 104f;
        /// <summary>Walking (run false) or charging. way: how far along his step, 0 to 1. rage: 0 stalking, 1 enraged.</summary>
        internal static Act Gait(float way, bool run, float rage = 0f)
        {
            var a = Stand; float turn = way * Mathf.PI * 2f; if (run)          // the charge: a gallop on all fours. The hind feet land together outside the hands, throw him forward, he stretches out, the hands catch him, and he folds up again
            {
                const float hind = 0.27f, fore = 0.24f; float px = StepPx(true); var r = Tread(way, hind, 2f, px * hind); var l = Tread(way + 0.09f, hind, 2f, px * hind); var hr = Tread(way + 0.50f, fore, 72f, px * fore); var hl = Tread(way + 0.60f, fore, 72f, px * fore);
                float open = -Mathf.Cos(turn - 0.55f), air = Mathf.Cos(2f * (turn - 2.35f)); a.Fr = V(r.x + 41f, -19f, 24f * r.up); a.Fl = V(l.x + 22f, 19f, 24f * l.up); a.HeelR = r.u < 1f ? Mathf.Max(0f, r.u - 0.4f) * 0.9f : 0.55f * (2f - r.u); a.HeelL = l.u < 1f ? Mathf.Max(0f, l.u - 0.4f) * 0.9f : 0.55f * (2f - l.u);          // open: 1 stretched, -1 folded up
                a.R = Paw(0, hr.x, 30f * hr.up); a.L = Paw(1, hl.x, 30f * hl.up); a.Hips = V(6f, 0f, -15f + 5f * air); a.Bow = 0.30f + 0.14f * open; a.Bend = 0.36f - 0.20f * open; a.Nod = 0.98f; a.Tilt = 0.05f * Mathf.Sin(turn); a.Jaw = 0.9f - 0.3f * open; return a;
            }
            // stalking you: the skull low and thrust out, below his shoulders, the jaws open; the claws held up in front of him, reaching with every step. The foot comes down hard and his weight drops onto it
            const float on = 0.62f; var fr = Tread(way, on, 2f, StepPx(false) * on); var fl = Tread(way + 0.5f, on, 2f, StepPx(false) * on); a.Fr = V(fr.x + 41f, -3f, 15f * fr.up); a.Fl = V(fl.x + 22f, 3f, 15f * fl.up); a.HeelR = fr.u < 1f ? Mathf.Max(0f, fr.u - 0.65f) * 1.3f : 0.45f * (2f - fr.u); a.HeelL = fl.u < 1f ? Mathf.Max(0f, fl.u - 0.65f) * 1.3f : 0.45f * (2f - fl.u);
            float side = Mathf.Cos(turn - 0.35f), drop = Mathf.Cos(2f * turn - 0.9f), late = Mathf.Cos(2f * turn - 1.7f);          // side: 1 as the right foot lands, -1 the left; drop: his weight coming down, twice a step; late: the skull after it
            a.Hips = V(4f, 0f, -15f - 4f * drop - 4f * rage); a.Bow = 0.12f + 0.05f * rage; a.Bend = 0.12f + 0.04f * drop + 0.06f * rage; a.Turn = -0.07f * side; a.Twist = 0.16f * side; a.Lean = 0.05f * side; a.Nod = 0.02f + 0.05f * late; a.Look = -0.05f * side; a.Jaw = 0.85f + 0.12f * late + 0.25f * rage;
            Arm Claw(int k, float reach) => A(k, V(47f + 13f * rage + (10f + 7f * rage) * reach, 22f, 54f + 5f * reach + 6f * rage), V(1f, 0f, -0.35f + 0.25f * reach), V(-0.2f, 0f, -1f), V(-0.8f, 0.25f, 0.9f), 0.32f - 0.22f * reach, 0.9f); a.R = Claw(0, -side); a.L = Claw(1, side); return a;
        }

        /// <summary>For the films: a whole move as the fight plays it, with half a second of standing before it. False when it is over.</summary>
        const float WalkFilm = 3f;          // tiles a second: his own speed in the game (RtAi.Speed), a quarter faster enraged
        internal static Act Film(string what, float ms)
        {
            ms -= 400f; float Sec(string c) => ElderClips.Seconds(c) * 1000f; Act Back(Act from, float t) => Act.Mix(from, Stand, Mathf.SmoothStep(0f, 1f, t / 400f));
            if (what == "walk" || what == "enraged") { float speed = what == "walk" ? WalkFilm : WalkFilm * 1.25f; return Gait((ms + 400f) * 0.001f * speed * 45.5f / StepPx(false), false, what == "walk" ? 0f : 1f); }
            if (ms < 0f) return what == "rise" ? At("rise", 0f) : Stand;
            if (what == "charge wall" || what == "charge rock") { float a = GauntBoss.ChargeTele * 1000f, run = 900f; string end = what == "charge wall" ? "crash" : "smash"; if (ms < a) return At("crouch", ms); ms -= a; if (ms < run) return Act.Mix(At("crouch", a), Gait(ms * 0.001f * GauntBoss.ChargeSpeed * 45.5f / StepPx(true), true), ms / 160f); ms -= run; return ms < Sec(end) ? At(end, ms) : Back(At(end, Sec(end)), ms - Sec(end)); }
            return At(what, ms);
        }
        public static bool ShowFilm(string what, float ms, float yaw, UnityEngine.Mesh into) { var m = Get(); if (m == null) return false; var a = Film(what, ms); if (what != "death" || ms < 2600f) { a.Bend += 0.022f * Mathf.Sin(ms * 0.0026f); a.Hips.z += 0.8f * Mathf.Sin(ms * 0.0026f + 0.8f); } /* he breathes */ Pose(m, a, Vs, Ns); LiveMaw.Build(Vs, Ns, yaw, false, m, into); return true; }
    }
}
