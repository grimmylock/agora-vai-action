// 2027-01-01 (Yan: "this boss will keep it's bullet hell style fight, but we need it to work with the blender models and effects"): the Specimen as a model posed every frame, in both his fights: the brain in the vat (BrainBoss.cs, Secret Lab Alpha) and the rematch
// (SpecimenGrown.cs, Secret Lab Gamma). View only: the fights keep every rule. What he does is read from the fight's own state, the host's or a friend's copy of it. The tank is LiveSpecimen.Vat.cs, the attacks LiveSpecimen.Fx.cs, where he is hit LiveSpecimen.Hits.cs.
// The body: two halves of a brain that can part along the cleft, seven eyes in the folds (each a ball and two lids), a stem that runs on into cords. What he is about to do can be told by it: the lids shut when he winds up, and then
//  ring, gapring: drawn in small | aimed, fan: the great eye stays half open on you | rip, shatter: tilted, shaking | spiral: wound round | laser, split: the cleft opens, light in it | close: pressed down | pull, spores: swollen | rain: rolled back, eyes to the ceiling
//  orbit: laid over on one side | wave: swung out | curtain: high up | hop: crouched, then he swims over | the wave of a crack: clenched as small as he goes | scan: every eye shut for as long as the giant one is open
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveSpecimen
    {
        /// <summary>The live Specimen instead of the old sprites (the Testing Ground switches it); the host's goes to a friend (Net.EncodeSnapshot).</summary>
        public static bool On;
        const float Unit = 32f, Sin = 0.5f, Cos = 0.8660254f, South = -Mathf.PI / 2f, Big = 1.9f; internal const int Eyes = 7;
        static LiveRig _small, _grown, _ball; static P[] _way, _wayBig; static bool _tried;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; _small = _grown = _ball = null; _tried = false; _tank = null; _shotAt = null; Forget(); }
        public static void Forget() { _b = null; _e = null; _v = null; _zone = null; Pieces.Clear(); ForgetFx(); }
        static bool Load()
        {
            if (_tried) return _ball != null; _tried = true; _small = LiveRig.Load("specimen"); _grown = LiveRig.Load("specimen_grown"); _way = Ways("specimen"); _wayBig = Ways("specimen_grown"); if (_small == null || _grown == null || _way == null || _wayBig == null) return false; _ball = LiveRig.Load("specimen_eye"); return _ball != null;
        }
        /// <summary>Which way each eye looks at rest.</summary>
        static P[] Ways(string key)
        {
            var t = Resources.Load<TextAsset>("Models/live_" + key + "_eyes"); if (t == null) return null; var c = System.Globalization.CultureInfo.InvariantCulture; var w = new P[Eyes]; int i = 0; foreach (var line in t.text.Split('\n')) { var q = line.Trim().Split(' '); if (q.Length < 7 || i >= Eyes) continue; w[i++] = new P(float.Parse(q[4], c), float.Parse(q[5], c), float.Parse(q[6], c)).One; } return i == Eyes ? w : null;
        }

        // ---- what is drawn: a list, for the scene and the films ----
        /// <summary>A mesh in the scene: its origin (X, Y up, in tiles), the floor row it is sorted by (y down) and a small step before or behind what shares it.</summary>
        internal struct Piece { public UnityEngine.Mesh Mesh; public Texture2D Skin; public float X, Y, Row; public int Nudge, Order; public bool Lit; public Color Tint; }          // Order: a layer of its own instead of the row: on the floor, over everything
        internal static readonly List<Piece> Pieces = new List<Piece>(12); static float _frameAt = -9f; static string _zone;
        static void Draw(UnityEngine.Mesh m, Texture2D skin, float x, float y, float row, int nudge, bool lit, Color tint) => Pieces.Add(new Piece { Mesh = m, Skin = skin, X = x, Y = y, Row = row, Nudge = nudge, Lit = lit, Tint = tint });
        static void Layer(Quads q, int order) { q.Hand(); if (q.N > 0) Pieces.Add(new Piece { Mesh = q.Mesh, Skin = _shotSheet, Order = order, Tint = Color.white }); }
        static void Draw(Quads q, Texture2D skin, float row, int nudge, bool lit) { q.Flat = lit; q.Hand(); if (q.N > 0) Draw(q.Mesh, skin, 0f, 0f, row, nudge, lit, Color.white); }
        /// <summary>Once a picture (CombatFxView, or a film): everything of him, from the state of the fights.</summary>
        internal static void Frame(float now)
        {
            if (_frameAt == now) return; if (!On || !Rt.On || !Load()) { if (_zone != null) Forget(); return; } if (_zone != TerrainMap.ZoneId) { Forget(); _zone = TerrainMap.ZoneId; }
            bool lab = _zone == BrainBoss.Lab; if (lab && Player.Current != null && Mathf.Abs(Player.Current.X - BrainBoss.VatX) + Mathf.Abs(Player.Current.Y - BrainBoss.VatY) > 45) lab = false;          // (the other end of the map: nobody sees the tank)
            var g = SpecimenGrown.Shown; if (!lab && g == null && !(_b != null && _b.Dead && _b.Grown)) { Pieces.Clear(); _frameAt = now; return; }
            float dt = now - _frameAt; if (dt < 0f || dt > 0.4f) dt = 0f; _frameAt = now; Pieces.Clear(); BossScene.Begin(now); Mind.Pictures(); Gore.Pictures(); if (lab) Vat(now, dt); else Grown(g, now, dt); Mind.Draw(now); Gore.Draw(now); Glass.Draw(now);
        }

        // ---- how he can be ----
        /// <summary>Sq: swollen (+) or drawn in (-); Part: the halves apart; Pitch: nodding forward; Roll: laid over to his left; Yaw: turned more; Up: tiles higher; Shake.</summary>
        internal struct Act { public float Sq, Part, Pitch, Roll, Yaw, Up, Shake; public static Act Mix(in Act a, in Act b, float t) { t = Mathf.Clamp01(t); return new Act { Sq = Mathf.Lerp(a.Sq, b.Sq, t), Part = Mathf.Lerp(a.Part, b.Part, t), Pitch = Mathf.Lerp(a.Pitch, b.Pitch, t), Roll = Mathf.Lerp(a.Roll, b.Roll, t), Yaw = Mathf.Lerp(a.Yaw, b.Yaw, t), Up = Mathf.Lerp(a.Up, b.Up, t), Shake = Mathf.Lerp(a.Shake, b.Shake, t) }; } }
        internal static Act Wound(string k)
        {
            switch (k)
            {
                case "ring": case "gapring": return new Act { Sq = -2.2f, Up = -0.08f, Shake = 0.25f };
                case "aimed": case "fan": return new Act { Sq = -0.7f, Pitch = -0.20f, Shake = 0.2f };
                case "rip": case "shatter": return new Act { Sq = -1f, Roll = 0.38f, Shake = 1f };
                case "spiral": return new Act { Sq = -1.5f, Yaw = -0.75f, Shake = 0.2f };
                case "laser": case "split": return new Act { Sq = 0.6f, Part = 0.20f, Pitch = 0.08f, Shake = 0.7f };
                case "close": return new Act { Sq = -1.6f, Pitch = 0.34f, Up = -0.1f, Shake = 0.8f };
                case "pull": case "return": return new Act { Sq = 2.2f, Part = 0.10f, Pitch = -0.28f, Shake = 0.4f };
                case "spores": return new Act { Sq = 2.6f, Up = 0.12f, Shake = 0.35f };
                case "rain": return new Act { Sq = -0.6f, Pitch = -0.55f, Up = 0.1f, Shake = 0.3f };
                case "orbit": return new Act { Sq = -0.8f, Roll = -0.42f, Shake = 0.15f };
                case "wave": return new Act { Sq = -0.8f, Roll = 0.28f, Yaw = 0.45f, Shake = 0.15f };
                case "curtain": return new Act { Sq = -0.4f, Pitch = -0.30f, Up = 0.55f, Shake = 0.3f };
                case "hop": return new Act { Sq = -2f, Pitch = 0.15f, Up = -0.35f, Shake = 0.3f };
                case "scan": return new Act { Sq = -0.9f, Pitch = 0.30f, Up = -0.08f, Shake = 0.15f };
                case "pulse": return new Act { Sq = -3f, Up = -0.18f, Shake = 1.4f };
            }
            return new Act { Sq = -1f, Shake = 0.3f };
        }
        internal static Act Loosed(string k)
        {
            switch (k)
            {
                case "ring": case "gapring": return new Act { Sq = 2.6f, Up = 0.10f };
                case "aimed": case "fan": return new Act { Sq = 1f, Pitch = 0.24f };
                case "rip": case "shatter": return new Act { Sq = 1f, Roll = -0.34f, Up = 0.14f };
                case "spiral": return new Act { Sq = 1f, Yaw = 0.3f };
                case "laser": return new Act { Sq = 1.2f, Part = 0.52f, Shake = 0.5f };
                case "split": return new Act { Sq = 1.4f, Part = 0.40f };
                case "close": return new Act { Sq = 1.2f, Pitch = -0.16f, Up = 0.1f };
                case "pull": case "return": return new Act { Sq = 1.4f, Part = 0.26f, Pitch = -0.2f, Shake = 0.5f };
                case "spores": return new Act { Sq = -1.8f, Up = 0.2f };
                case "rain": return new Act { Sq = 1.4f, Pitch = 0.1f, Up = 0.15f };
                case "orbit": return new Act { Sq = 1f, Roll = 0.25f };
                case "wave": return new Act { Sq = 1f, Roll = -0.28f, Yaw = -0.35f };
                case "curtain": return new Act { Sq = 1f, Pitch = 0.35f };
                case "scan": return new Act { Sq = -0.9f, Pitch = 0.30f, Up = -0.08f, Shake = 0.2f };
                case "pulse": return new Act { Sq = 3.2f, Part = 0.16f, Up = 0.22f };
            }
            return new Act { Sq = 1f };
        }

        // ---- how he is now ----
        /// <summary>What a fight says of him this picture.</summary>
        struct Word { public Mutant Of; public bool Awake, Winds, Still; public string Kind, Holds; public float Left; public int Phase; }
        sealed class Body
        {
            public Mutant Of; public bool Grown, Winds, Dead, Set; public float X, Y, High, Size = 1f, Yaw = South, Life, WindAt = -9f, WindLong = 0.6f, LooseAt = -9f, HurtAt = -9f, Died = -9f, Gone; public int Phase; public string Kind = ""; public Act Now; public readonly float[] Open = new float[Eyes], Blink = new float[Eyes]; public readonly P[] Look = new P[Eyes]; public readonly UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public Color Tint = Color.white; public float TintAt = -9f;
            public float FromX, FromY, GlideAt = -9f, GlideLong = 0.3f; public int WasX, WasY;
        }
        static Body _b; static readonly M[] Turns = new M[3 + 3 * Eyes]; static readonly P[] To = new P[3 + 3 * Eyes], Vs = new P[2400], Ns = new P[2400]; static M _whole; static float _scale, _open = 1f;          // _open: how much of a pose's gape there is room for (behind the glass: less)
        const float EyesBig = 1.6f;          // (his eyes are the tell: bigger in his folds than life, or nobody reads them at the game's distance)
        static M Scaled(M m, float k) => new M { a = m.a * k, b = m.b * k, c = m.c * k, d = m.d * k, e = m.e * k, f = m.f * k, g = m.g * k, h = m.h * k, i = m.i * k };
        /// <summary>The eyes that are awake at each crack: three at first, then one or two more each time.</summary>
        static bool Woken(int eye, int phase) => eye <= 2 || eye == 4 && phase >= 1 || eye >= 5 && phase >= 2 || phase >= 3;
        static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t);
        static float Roll(int seed, int k) => LiveElder.Roll(seed, k);

        static void Think(Body b, in Word w, float now, float dt)
        {
            b.Life += dt; if (w.Winds && !b.Winds || w.Winds && w.Kind != b.Kind) { b.WindAt = now; b.Kind = w.Kind; b.WindLong = Mathf.Max(0.2f, w.Left); b.LooseAt = -9f; } if (!w.Winds && b.Winds) b.LooseAt = now; b.Winds = w.Winds; if (w.Phase > b.Phase && b.Set) b.HurtAt = now; b.Phase = w.Phase;
            float t = b.Life; if (!b.Grown && b.Size <= InTank) _open = 0.66f; else _open = 1f; var idle = new Act { Sq = 0.45f * Mathf.Sin(t * 2.3f) + 0.25f * Mathf.Max(0f, Mathf.Sin(t * 7.1f)), Roll = 0.05f * Mathf.Sin(t * 0.9f), Pitch = 0.04f * Mathf.Sin(t * 1.13f + 1f), Up = 0.05f * Mathf.Sin(t * 1.5f) }; var a = idle; float loose = now - b.LooseAt;
            if (w.Still) a = new Act { Sq = -1.2f + 0.2f * Mathf.Sin(t * 0.8f), Roll = 0.30f, Pitch = 0.12f };
            else if (w.Holds != null) { a = Act.Mix(b.Now, Loosed(w.Holds), Soft(dt, 0.05f)); a.Shake = Loosed(w.Holds).Shake; if (w.Holds == "spiral") a.Yaw = 0.8f * Mathf.Sin((now - b.LooseAt) * 2.1f - 1.1f); }
            else if (b.Winds) { float u = (now - b.WindAt) / (b.WindLong * 0.6f); a = Act.Mix(idle, Wound(b.Kind), LiveGaunt.Ease(u)); a.Shake *= Mathf.Clamp01((now - b.WindAt) / b.WindLong); }
            else if (loose < 0.75f && b.Kind != "") a = loose < 0.07f ? Act.Mix(Wound(b.Kind), Loosed(b.Kind), loose / 0.07f) : Act.Mix(Loosed(b.Kind), idle, LiveGaunt.Ease((loose - 0.2f) / 0.5f));
            float h = (now - b.HurtAt) / 0.5f; if (h >= 0f && h < 1f) { float j = (1f - h) * Mathf.Sin(h * 30f); a.Roll += 0.30f * j; a.Sq -= 1.5f * (1f - h); a.Shake += 1f - h; } b.Now = a;
            float wide = loose < 0.4f ? 1.25f : 1f; for (int i = 0; i < Eyes; i++)
            {
                b.Blink[i] -= dt; if (b.Blink[i] < -0.14f) b.Blink[i] = 1.6f + 4.5f * Roll(i * 31 + (int)(now * 7f), i); float to = !w.Awake || !Woken(i, b.Phase) ? 0f : wide; if (b.Blink[i] < 0f && loose > 0.6f) to *= 0.15f; if (b.Winds || w.Holds == "scan") to = i == 0 && (b.Kind == "aimed" || b.Kind == "fan") ? 0.42f : b.Kind == "pull" && i <= 2 ? 0.2f : 0f; if (w.Holds == "laser") to *= 0.55f; if (h >= 0f && h < 0.9f) to = 0f;
                if (w.Still) to = 0f; if (b.Dead) to = i <= 1 ? 0.35f * Mathf.Clamp01(1.3f - (now - b.Died)) + 0.18f : 0f; b.Open[i] += (to - b.Open[i]) * Soft(dt, to < b.Open[i] ? 0.055f : 0.03f);
            }
            b.Set = true;
        }
        /// <summary>Bends the skin. tx, ty (tiles, y down): what he looks at; size: how big he is against the model.</summary>
        static void Pose(Body b, LiveRig g, P[] way, float tx, float ty, bool sees, float turns, float now, float dt)
        {
            var a = b.Now; float s = b.Size, want = South; if (sees) want += Mathf.Clamp(LiveGaunt.Wrap(Mathf.Atan2(-(ty - b.Y) / Sin, tx - b.X) - South), -turns, turns); b.Yaw += LiveGaunt.Wrap(want - b.Yaw) * Soft(dt, 0.45f); float shake = a.Shake; var j = new P(shake * 0.5f * Mathf.Sin(now * 71f), shake * 0.6f * Mathf.Sin(now * 83f + 1f), shake * 0.4f * Mathf.Sin(now * 97f + 2f));
            _whole = M.Sz(a.Yaw) * M.Sx(-a.Roll) * M.Sy(a.Pitch); _scale = s; var at = g.J[0]; Turns[0] = _whole; To[0] = _whole * at + j; float part = a.Part * _open; for (int i = 1; i < 3; i++) { Turns[i] = _whole * M.Sx(i == 1 ? -part : part); To[i] = To[0]; }
            float gx = (tx - b.X) * Unit, gy = -(ty - b.Y) / Sin * Unit, gz = -b.High / Cos * Unit, c = Mathf.Cos(b.Yaw), n = Mathf.Sin(b.Yaw); var goal = new P(gx * c + gy * n, -gx * n + gy * c, gz);          // what he looks at, in his own space
            for (int i = 0; i < Eyes; i++)
            {
                int k = 3 + i * 3, half = g.J[k].y >= 0f ? 1 : 2; var t = Turns[half]; var o = t * (g.J[k] - at) + To[half]; Turns[k] = t; To[k] = To[k + 1] = To[k + 2] = o; var d = way[i]; if (sees) { var q = t.Back * (goal - o * s).One; float dot = q.Dot(d); if (dot < 0.80f) q = (d + (q - d * dot).One * 0.72f).One; d = q; } if (b.Dead) d = (way[i] + new P(0f, 0.1f, 0.5f)).One; if (b.Look[i].Length < 0.5f) b.Look[i] = way[i]; b.Look[i] = (b.Look[i] + (d - b.Look[i]) * Soft(dt, 0.06f)).One;
                float big = b.Grown ? 1.35f : EyesBig; Turns[k] = Scaled(t * M.Between(way[i], b.Look[i]), big); var side = new P(0f, 0f, 1f).Cross(way[i]).One; Turns[k + 1] = Scaled(t * M.Spin(side, -1.15f * b.Open[i]), big); Turns[k + 2] = Scaled(t * M.Spin(side, 0.75f * b.Open[i]), big);
            }
            g.Skin(Turns, To, Vs, Ns, a.Sq * 0.42f); float fat = s * (1f + 0.018f * a.Sq), low = s * (1f + 0.010f * a.Sq); int nv = g.Of.V.Length; for (int i = 0; i < nv; i++) { ref var v = ref Vs[i]; v.x *= fat; v.y *= fat; v.z *= low; } if (!b.Grown && s <= InTank) { float wide = 0f, yc = Mathf.Cos(b.Yaw), ys = Mathf.Sin(b.Yaw); for (int i = 0; i < nv; i++) wide = Mathf.Max(wide, Mathf.Abs(Vs[i].x * yc - Vs[i].y * ys)); float glass = (DrumR - 0.6f) * 2f; if (wide > glass) { glass /= wide; for (int i = 0; i < nv; i++) { Vs[i].x *= glass; Vs[i].y *= glass; } } }          // spread too wide for his tank: pressed against the glass, never through it
            LiveMaw.Build(Vs, Ns, b.Yaw, false, g.Of, b.Mesh);
        }
        /// <summary>A point of him (model units at rest, bone), in the picture: tiles, x and y up.</summary>
        static (float x, float y) Seen(Body b, LiveRig g, int bone, P p) { var q = LiveGaunt.Turned((Turns[bone] * (p - g.J[bone]) + To[bone]) * _scale, b.Yaw); return (b.X + q.x / Unit, -b.Y + b.High + (q.z * Cos + q.y * Sin) / Unit); }

        // ---- the giant eye, and the one on the cord ----
        sealed class Ball { public Mutant Of; public bool Set, Dead; public float X, Y, High, Size, Yaw = South, Pitch, Open, Glow, LooseAt = -9f, Died = -9f, Spin; public P Look = new P(1f, 0f, 0f); public readonly UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public Color Tint = Color.white; public float TintAt = -9f; }
        static Ball _e; static readonly P[] Ev = new P[1000], En = new P[1000]; static readonly M[] Et = new M[4]; static readonly P[] Eo = new P[4];
        static void PoseBall(Ball e, float tx, float ty, float open, float turns, float now, float dt)
        {
            e.Open += (open - e.Open) * Soft(dt, open < e.Open ? 0.06f : 0.035f); float want = South + Mathf.Clamp(LiveGaunt.Wrap(Mathf.Atan2(-(ty - e.Y) / Sin, tx - e.X) - South), -turns, turns), far = Mathf.Max(0.5f, Mathf.Sqrt((tx - e.X) * (tx - e.X) + (ty - e.Y) * (ty - e.Y) * 4f)), down = Mathf.Clamp(Mathf.Atan2(e.High / Cos, far), 0f, 0.5f); if (!e.Set) { e.Yaw = want; e.Set = true; } if (e.Dead) e.Yaw += LiveGaunt.Wrap(South + (e.Yaw > South ? 0.5f : -0.5f) - e.Yaw) * Soft(dt, 0.14f); else { e.Yaw += LiveGaunt.Wrap(want - e.Yaw) * Soft(dt, 0.16f); e.Pitch += (down - 0.18f - e.Pitch) * Soft(dt, 0.2f); }
            float gx = (tx - e.X), gy = -(ty - e.Y) / Sin, c = Mathf.Cos(e.Yaw), s = Mathf.Sin(e.Yaw); var all = M.Sx(e.Spin) * M.Sy(e.Pitch); var d = all.Back * new P(gx * c + gy * s, -gx * s + gy * c, -e.High / Cos).One; if (d.x < 0.78f) { var o = new P(0f, d.y, d.z).One; d = new P(0.78f, o.y * 0.62f, o.z * 0.62f); } if (e.Dead) d = new P(0.72f, 0.2f, 0.66f); e.Look = (e.Look + (d - e.Look) * Soft(dt, 0.05f)).One;
            Et[0] = all; Et[1] = all * M.Between(new P(1f, 0f, 0f), e.Look); Et[2] = all * M.Sy(-1.0f * e.Open + 0.12f); Et[3] = all * M.Sy(0.62f * e.Open - 0.08f); for (int i = 0; i < 4; i++) Eo[i] = new P(0f, 0f, 0f); _ball.Skin(Et, Eo, Ev, En); int n = _ball.Of.V.Length; for (int i = 0; i < n; i++) Ev[i] = Ev[i] * e.Size; LiveMaw.Build(Ev, En, e.Yaw, false, _ball.Of, e.Mesh);
        }
        /// <summary>Where its nerve comes out of it, in the picture (tiles, y up).</summary>
        static (float x, float y) Root(Ball e) { var q = LiveGaunt.Turned(Et[0] * new P(-36f, 0f, 0f) * e.Size, e.Yaw); return (e.X + q.x / Unit, -e.Y + e.High + (q.z * Cos + q.y * Sin) / Unit); }

        // ---- cords: points on a string in the picture, pulled down, kept apart, swinging after what they hang on ----
        internal sealed class Strand
        {
            const int N = 11; readonly float[] _x = new float[N], _y = new float[N], _ox = new float[N], _oy = new float[N]; public float Long, W0, W1, Seed; bool _set;
            public float EndX => _x[N - 1]; public float EndY => _y[N - 1];
            /// <summary>From (ax, ay) to (bx, by) when it is tied at both ends; it lies on the floor at `floor` and stays between lo and hi.</summary>
            public void Step(float ax, float ay, bool tied, float bx, float by, float floor, float lo, float hi, float sway, float now, float dt)
            {
                if (!_set || Mathf.Abs(_x[0] - ax) + Mathf.Abs(_y[0] - ay) > 6f) { _set = true; for (int i = 0; i < N; i++) { float u = i / (N - 1f); _x[i] = _ox[i] = tied ? Mathf.Lerp(ax, bx, u) : ax + 0.02f * i; _y[i] = _oy[i] = tied ? Mathf.Lerp(ay, by, u) : Mathf.Max(floor, ay - Long * u); } }
                int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.017f), 0, 4); if (steps > 0) dt /= steps; for (int s = 0; s < steps; s++)
                {
                    for (int i = 1; i < N; i++) { float vx = (_x[i] - _ox[i]) * 0.94f, vy = (_y[i] - _oy[i]) * 0.94f; bool lies = _y[i] <= Rest(floor, i) + 0.01f; if (lies) vx *= 0.55f; _ox[i] = _x[i]; _oy[i] = _y[i]; _x[i] += vx + sway * Mathf.Sin(now * 1.7f + Seed * 5f + i * 0.55f) * dt * dt * (lies ? 0.3f : 1f); _y[i] += vy - 9f * dt * dt; }
                    float seg = Long / (N - 1); for (int k = 0; k < 8; k++) { _x[0] = ax; _y[0] = ay; if (tied) { _x[N - 1] = bx; _y[N - 1] = by; } for (int i = 0; i < N - 1; i++) { float dx = _x[i + 1] - _x[i], dy = _y[i + 1] - _y[i], d = Mathf.Sqrt(dx * dx + dy * dy) + 1e-5f, m = (d - seg) / d; if (tied && m < 0f) m *= 0.3f; float w = i == 0 ? 0f : 0.5f; _x[i] += dx * m * w; _y[i] += dy * m * w; _x[i + 1] -= dx * m * (1f - w); _y[i + 1] -= dy * m * (1f - w); } for (int i = 1; i < N; i++) { { float r = Rest(floor, i); if (_y[i] < r) _y[i] = r; } _x[i] = Mathf.Clamp(_x[i], lo, hi); } }
                }
                _x[0] = ax; _y[0] = ay; if (tied) { _x[N - 1] = bx; _y[N - 1] = by; }
            }
            /// <summary>Where each of its points comes to lie: no cord lies dead straight.</summary>
            float Rest(float floor, int i) => floor + 0.15f * Mathf.Sin(i * 1.25f + Seed * 7f) + 0.06f * Mathf.Sin(i * 2.7f + Seed * 3f);
            /// <summary>Laid as a ribbon; each piece of the curve cut in two so it bends and does not fold.</summary>
            public void Lay(Quads q, in BossScene.Pic p, Color32 c)
            {
                float px = _x[0], py = _y[0], nx = 0f, ny = 0f, run = Seed % 1f; const int Cut = 2; int all = (N - 1) * Cut; for (int k = 0; k <= all; k++)
                {
                    At(k / (float)Cut, out float x, out float y); At(Mathf.Min(N - 1f, k / (float)Cut + 0.25f), out float x1, out float y1); At(Mathf.Max(0f, k / (float)Cut - 0.25f), out float x0, out float y0); float dx = x1 - x0, dy = y1 - y0, l = Mathf.Sqrt(dx * dx + dy * dy) + 1e-5f, w = Mathf.Lerp(W0, W1, k / (float)all), mx = -dy / l * w, my = dx / l * w; if (k > 0) { float go = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py)) * 0.25f / Mathf.Max(0.4f, W0 * 2.6f), u = run % 0.7f; BossScene.Band(q, p, px, py, nx, ny, x, y, mx, my, u, Mathf.Min(1f, u + go), c, c); run += go; } px = x; py = y; nx = mx; ny = my;
                }
            }
            void At(float t, out float x, out float y)
            {
                int i = Mathf.Min(N - 2, (int)t); float f = t - i; int a = Mathf.Max(0, i - 1), d = Mathf.Min(N - 1, i + 2); float f2 = f * f, f3 = f2 * f, w0 = -0.5f * f3 + f2 - 0.5f * f, w1 = 1.5f * f3 - 2.5f * f2 + 1f, w2 = -1.5f * f3 + 2f * f2 + 0.5f * f, w3 = 0.5f * f3 - 0.5f * f2; x = _x[a] * w0 + _x[i] * w1 + _x[i + 1] * w2 + _x[d] * w3; y = _y[a] * w0 + _y[i] * w1 + _y[i + 1] * w2 + _y[d] * w3;
            }
        }
        static readonly Quads Cords = new Quads(), Front = new Quads(), Rope = new Quads(); static BossScene.Pic _nerve;

        // ---- the rematch ----
        static Strand[] _hang; static readonly P[] HangAt = { new P(-12f, 9f, -17f), new P(-6f, -13f, -15f), new P(4f, 11f, -14f), new P(8f, -9f, -16f), new P(-2f, 2f, -25f), new P(-16f, -6f, -12f), new P(1f, -1f, -25f) }; static readonly float[] HangLong = { 1.5f, 1.7f, 1.3f, 1.35f, 2.1f, 1.8f, 1.7f }; static Strand _cord; static float _eyeFell; static bool _torn;
        const float FloatsAt = 1.95f, FallsAt = 1.15f, EyeHigh = SpecimenGrown.EyeLift + 0.35f, EyeBig = 1.35f;
        static void Grown(BossFrame f, float now, float dt)
        {
            if (f != null && (_b == null || _b.Of != f.Unit)) { Forget(); _zone = TerrainMap.ZoneId; var (ux, uy) = Rt.Centre(f.Unit); _b = new Body { Of = f.Unit, Grown = true, Size = Big, X = ux, Y = uy, High = FloatsAt, WasX = f.Unit.X, WasY = f.Unit.Y, Phase = f.Phase }; _hang = new Strand[HangAt.Length]; for (int i = 0; i < _hang.Length; i++) _hang[i] = new Strand { Long = HangLong[i], W0 = i == 4 ? 0.17f : 0.085f, W1 = i == 4 ? 0.05f : 0.025f, Seed = i * 1.37f }; _cord = new Strand { Long = SpecimenGrown.CordLength * 1.12f, W0 = 0.14f, W1 = 0.11f, Seed = 4.1f }; }
            var b = _b; bool dead = f == null || f.Drained; if (dead && !b.Dead) { b.Dead = true; b.Died = now; } float s = now - b.Died, x = b.X, y = b.Y; if (!dead)
            {
                (x, y) = Rt.Centre(f.Unit); if (f.Unit.X != b.WasX || f.Unit.Y != b.WasY) { b.WasX = f.Unit.X; b.WasY = f.Unit.Y; if (now - b.GlideAt > 1.2f) { b.FromX = b.X; b.FromY = b.Y; b.GlideAt = now; b.GlideLong = 0.3f; } }          // a friend's copy does not know where he is going before he is there: it swims after him
                if (f.HoppingOut && !f.IsMirror && f.Anchors != null && now - b.GlideAt > 1.2f && f.HopUntil - now < f.HopOut * 0.62f) { b.FromX = b.X; b.FromY = b.Y; b.GlideAt = now; b.GlideLong = Mathf.Max(0.05f, f.HopUntil - now); } float u = Mathf.Clamp01((now - b.GlideAt) / b.GlideLong); if (f.HoppingOut && now - b.GlideAt < 1.2f && !f.IsMirror) { var to = f.Anchors[f.At]; x = to.x + 0.5f; y = to.y + 0.5f; } if (now - b.GlideAt < 1.2f) { u = LiveGaunt.Ease(u); x = Mathf.Lerp(b.FromX, x, u); y = Mathf.Lerp(b.FromY, y, u); }
            }
            float vx = dt > 0f ? (x - b.X) / dt : 0f; b.X = x; b.Y = y; bool sees = Prey(b.Of, x, y, out float tx, out float ty); var w = new Word { Of = b.Of, Awake = true, Phase = f?.Phase ?? b.Phase, Still = false }; if (!dead) { w.Winds = f.Winding; w.Kind = f.PulseAt >= 0f || f.Winding && f.Doing == "" ? f.HoppingOut ? "hop" : "pulse" : f.HoppingOut ? "hop" : f.Doing; w.Left = w.Kind == "pulse" ? f.PulseWind : w.Kind == "hop" ? f.HopOut : SpecimenGrown.WindOf(w.Kind); if (Beaming(now, b.X, b.Y)) w.Holds = "laser"; }
            Think(b, w, now, dt); float high = FloatsAt + b.Now.Up; if (now - b.GlideAt < b.GlideLong) { float u = (now - b.GlideAt) / b.GlideLong; high += 0.55f * Mathf.Sin(u * Mathf.PI); b.Now.Roll += Mathf.Clamp(-vx * 0.04f, -0.5f, 0.5f); b.Now.Sq += 1.5f * Mathf.Sin(u * Mathf.PI); }
            if (dead) { float fall = Mathf.Clamp01((s - FallsAt) / 0.42f); high = Mathf.Lerp(FloatsAt + 0.10f * Mathf.Sin(s * 19f) * Mathf.Clamp01(1f - s / FallsAt), 0.98f, fall * fall); if (s > FallsAt + 0.42f) high += 0.10f * Mathf.Max(0f, Mathf.Sin(Mathf.Min(1f, (s - FallsAt - 0.42f) / 0.22f) * Mathf.PI)); b.Now = Act.Mix(new Act { Shake = 1.4f, Sq = 1.5f * Mathf.Sin(s * 23f), Roll = 0.25f * Mathf.Sin(s * 11f) }, new Act { Sq = -2.6f, Roll = 0.42f, Pitch = 0.16f, Part = 0.14f }, (s - 0.9f) / 0.7f); if (dt > 0f && s >= FallsAt + 0.42f && s - dt < FallsAt + 0.42f) Drops(b.X, b.Y, now); }
            b.High = high; Pose(b, _grown, _wayBig, tx, ty, sees && !dead, 0.95f, now, dt); float row = b.Y + 0.35f; Cords.N = Front.N = Rope.N = 0; if (_nerve.W <= 0f) _nerve = BossScene.Of("nerve"); var white = BossScene.See(1f);
            for (int i = 0; i < _hang.Length; i++) { var (hx, hy) = Seen(b, _grown, 0, HangAt[i]); _hang[i].Step(hx, hy, false, 0f, 0f, -b.Y - 0.42f + 0.16f * (i % 4) - (i % 2) * 0.12f, -999f, 999f, 1.5f, now, dt); _hang[i].Lay(Cords, _nerve, white); }
            if (b.Dead && s > FallsAt + 0.3f) { float r = 2.9f * Mathf.Clamp01(0.35f + (s - FallsAt) * 0.25f); BossScene.Lay(BossScene.Floor, BossScene.Of("blood_pool1"), b.X, b.Y + 0.35f, 0f, r * 1.25f, r * 0.72f, 0f, BossScene.See(0.85f)); }
            EyeOn(f, b, now, dt, white); Draw(Cords, BossScene.Sheet, row, -3, true); Draw(b.Mesh, _grown.Of.Looks[Mathf.Min(b.Phase, _grown.Of.Looks.Length - 1)], b.X, -b.Y + b.High, row, 0, true, now - b.TintAt < 0.2f ? b.Tint : Color.white); if (Front.N > 0) Draw(Front, BossScene.Sheet, row, 2, true);
            if (f != null) GrownFx(f, b, now, dt);
        }
        /// <summary>The eye on its cord: it follows the fight's own eye; shot out, it drops where it was and stays there, the cord over the floor.</summary>
        static void EyeOn(BossFrame f, Body b, float now, float dt, Color32 white)
        {
            var m = f != null ? SpecimenGrown.Eye : null; if (m != null && (_e == null || _e.Of != m)) { _e = new Ball { Of = m, Size = EyeBig }; _eyeFell = 0f; _torn = false; } var e = _e; if (e == null) return; bool dead = m == null || !SpecimenGrown.EyeAlive; if (dead && !e.Dead) { e.Dead = true; e.Died = now; Gore.Splash(e.X, e.Y, e.High, 1.5f, now); BossScene.Sound("hit_flesh", e.X, e.Y, 1f, 0.7f, 0.25f); }
            float tx = e.X, ty = e.Y + 4f, open; if (!dead) { (e.X, e.Y) = Rt.Centre(m); bool sees = Prey(m, e.X, e.Y, out tx, out ty); if (!sees) ty = e.Y + 4f; float k = SpecimenGrown.EyeCharging ? SpecimenGrown.EyeChargeT : 0f; if (e.Glow > 0.5f && k == 0f) e.LooseAt = now; e.Glow = k; float r = now - e.LooseAt; open = k > 0f ? Mathf.Lerp(0.75f, 0.12f, Mathf.Clamp01(k * 1.4f)) : r < 0.35f ? 1.3f : Mathf.Repeat(b.Life, 5.3f) < 0.16f ? 0.1f : 0.85f; e.High = EyeHigh + 0.10f * Mathf.Sin(b.Life * 1.9f) + (r < 0.3f ? 0.14f * (1f - r / 0.3f) : 0f); }
            else { float s = now - e.Died, h = EyeHigh * (1f - s * s / 0.16f); open = s < 0.3f ? 1.4f : 0.45f; e.Glow = 0f; e.Spin = Mathf.Lerp(0f, 0.7f, s / 0.5f); e.Pitch = Mathf.Lerp(e.Pitch, 0.25f, Soft(dt, 0.2f)); if (h < 0.55f) { h = 0.55f; if (_eyeFell == 0f) { _eyeFell = now; Gore.Splash(e.X, e.Y + 0.2f, 0f, 1.6f, now); BossScene.Sound("hz_splash", e.X, e.Y, 0.9f, 0.9f, 0.1f); } h += 0.16f * Mathf.Max(0f, Mathf.Sin(Mathf.Min(1f, (now - _eyeFell) / 0.25f) * Mathf.PI)); } e.High = h; }
            PoseBall(e, tx, ty, open, 1.15f, now, dt); var (ax, ay) = Seen(b, _grown, 0, new P(-17f, 3f, 2f)); var (rx, ry) = Root(e); if (dead && !_torn && (ax - rx) * (ax - rx) + (ay - ry) * (ay - ry) > _cord.Long * _cord.Long * 1.25f) { _torn = true; _cord = new Strand { Long = _cord.Long, W0 = 0.11f, W1 = 0.09f, Seed = 4.1f }; Gore.Splash(ax, -ay + 1f, 1f, 1f, now); BossScene.Sound("hit_flesh", ax, -ay, 0.8f, 0.8f); }          // (he goes, the dead eye stays: the cord tears off him)
            if (_torn) { _cord.Step(rx, ry, false, 0f, 0f, -e.Y - 0.5f, -999f, 999f, 0.6f, now, dt); _cord.Lay(Rope, _nerve, white); Draw(Rope, BossScene.Sheet, e.Y + 0.35f, -1, true); } else { _cord.Step(ax, ay, true, rx, ry, Mathf.Min(-b.Y, -e.Y) - 0.35f, -999f, 999f, 1.2f, now, dt); _cord.Lay(Cords, _nerve, white); }
            Draw(e.Mesh, _ball.Of.Skin, e.X, -e.Y + e.High, e.Y + 0.35f, 0, true, now - e.TintAt < 0.2f ? e.Tint : Color.white);
        }
        /// <summary>The nearest player he can look at; false when there is none.</summary>
        static bool Prey(Mutant m, float x, float y, out float tx, out float ty) { if (m != null && LiveMutants.Prey(m, x, y, out tx, out ty)) return true; tx = x; ty = y + 4f; return false; }

        // ---- in the scene ----
        static bool Is(ICombatant u) => u != null && (BrainBoss.Is(u) || u is Mutant m && (m.Db == SpecimenGrown.BrainDef || m.Db == SpecimenGrown.EyeDef));
        public static bool Drawn(ICombatant u) => On && Rt.On && Is(u) && Load();
        static readonly HashSet<SpriteRenderer> Hid = new HashSet<SpriteRenderer>();
        /// <summary>Hides today's sprite (TacticalGridView) and takes over its tint (a hit flashes it).</summary>
        public static void Show(ICombatant u, SpriteRenderer marker) { bool on = Drawn(u); if (on) { marker.enabled = false; Hid.Add(marker); if (_b != null && _b.Of == u) { _b.Tint = marker.color; _b.Tint.a = 1f; _b.TintAt = Time.time; } else if (_e != null && _e.Of == u) { _e.Tint = marker.color; _e.Tint.a = 1f; _e.TintAt = Time.time; } } else if (Hid.Count > 0 && Hid.Remove(marker)) marker.enabled = true; }
        public static float ShadowWidth(ICombatant u) => !Drawn(u) ? 0f : BrainBoss.Is(u) ? 0.02f : u == SpecimenGrown.Eye ? 1.3f : 2.5f;

        /// <summary>For the films: which picture a piece wears.</summary>
        internal static string SkinName(Texture2D t) { if (t == BossScene.Sheet) return "boss_fx"; if (t == _tankSheet) return "vat"; if (t == _shotSheet) return "shots"; if (t == _ball.Of.Skin) return "specimen_eye"; for (int i = 0; i < 3 && _gear[i] != null; i++) for (int k = 0; k < 3; k++) if (t == _gear[i].Of.Looks[k]) return GearNames[i] + k; for (int i = 0; i < _small.Of.Looks.Length; i++) { if (t == _small.Of.Looks[i]) return "specimen" + i; if (t == _grown.Of.Looks[i]) return "specimen_grown" + i; } return null; }
        /// <summary>For the checks: how far the widest of his waking eyes is open, and how long he has been winding up.</summary>
        internal static float Opened() { float m = 0f; for (int i = 0; _b != null && i < Eyes; i++) m = Mathf.Max(m, _b.Open[i]); return m; } internal static float WoundFor() => _b == null || !_b.Winds ? 0f : Time.time - _b.WindAt;
        internal static (float x, float y, float high, string kind, float part, bool dead) StateOf() => _b == null ? default : (_b.X, _b.Y, _b.High, _b.Winds ? _b.Kind : Time.time - _b.LooseAt < 0.3f ? "!" + _b.Kind : null, _b.Now.Part, _b.Dead);
        static View _one;
        /// <summary>Every frame (CombatFxView).</summary>
        public static void Update_() { using (Perf.Sec("live specimen")) Frame(Time.time); if (Owns) Lights(Time.time); if (Pieces.Count > 0 && _one == null) { _one = new GameObject("LiveSpecimen").AddComponent<View>(); _one.L = Pieces; _one.Fresh = Fresh; } if (Pieces.Count > 0) BossScene.Need(); }
        static bool Fresh() => Time.time - _frameAt < 0.2f;
        /// <summary>Shows a list of pieces: his, or the growths' (LiveGrowths).</summary>
        internal sealed class View : MonoBehaviour
        {
            public List<Piece> L; public System.Func<bool> Fresh;
            sealed class Part { public GameObject Go; public MeshFilter F; public MeshRenderer R; public UnityEngine.Material Lit, Flat; public Texture2D Skin; public Color Tint = Color.white; } readonly List<Part> _parts = new List<Part>();
            void LateUpdate()
            {
                int n = L != null && Fresh() ? L.Count : 0; while (_parts.Count < n) { var p = new Part { Go = new GameObject("Part") }; p.Go.transform.SetParent(transform, false); p.F = p.Go.AddComponent<MeshFilter>(); p.R = p.Go.AddComponent<MeshRenderer>(); p.Lit = LiveElder.Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, null); p.Flat = LiveElder.Skinned("Sprites/Default", null, null); _parts.Add(p); }
                for (int i = 0; i < _parts.Count; i++)
                {
                    var p = _parts[i]; if (p.Go.activeSelf != i < n) p.Go.SetActive(i < n); if (i >= n) continue; var q = L[i]; if (p.Skin != q.Skin) { p.Skin = q.Skin; if (p.Lit != null) p.Lit.mainTexture = q.Skin; if (p.Flat != null) p.Flat.mainTexture = q.Skin; } if (p.F.sharedMesh != q.Mesh) p.F.sharedMesh = q.Mesh; var use = q.Lit && Lighting2D.On && p.Lit != null ? p.Lit : p.Flat; if (p.R.sharedMaterial != use) p.R.sharedMaterial = use;
                    if (p.Tint != q.Tint) { p.Tint = q.Tint; p.Lit?.SetColor("_White", q.Tint); p.Flat?.SetColor("_Color", q.Tint); } p.R.sortingOrder = q.Order != 0 ? q.Order : TacticalGridView.SortAt(-q.Row) + q.Nudge; p.Go.transform.localPosition = new Vector3(q.X, q.Y, 0f);
                }
            }
        }
    }
}
