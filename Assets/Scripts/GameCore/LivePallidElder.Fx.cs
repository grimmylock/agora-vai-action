// 2026-12-31: what the Pallid Elder's attacks look like with the live body, in the same way as the Elder Gaunt's (soft dust, marks that start faint and grow clear, ground that stays broken): acid that flies as lumps of liquid, a jet in one piece, pools that eat a pit into
// the floor and leave it burnt, stones out of the roof, a wave of acid that breaks on the boulders. Everything is read from the bullets, the hazards and the pose, which every machine has; nothing decides anything and nothing is sent.
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LivePallidElder
    {
        // ---- small things that fly, spread and are gone ----
        enum Bit : byte { Crown, Drop, Dust, Steam, Chip, Ring }
        struct Spark { public Bit Kind; public float X, Y, High, Vx, Vy, Vz, Born, Long, Size; public int Seed; public bool Down; }
        static readonly Spark[] Sparks = new Spark[220]; static int _spark; static BossScene.Pic[] _glob, _crown, _pool, _bubble, _drop, _stone, _ripple; static BossScene.Pic _jet, _crest, _glow, _puff, _white; static float _fxAt = -9f;
        static readonly List<int> Landed_ = new List<int>(64); static readonly int[] WasId = new int[BulletKit.Cap]; static readonly float[] WasX = new float[BulletKit.Cap], WasY = new float[BulletKit.Cap]; static int _was; static readonly float[] Reach = new float[Rays]; static float _waveOf = -9f; const int Rays = 96;
        static void ForgetFx() { for (int i = 0; i < Sparks.Length; i++) Sparks[i].Long = 0f; Landed_.Clear(); _was = 0; _fxAt = -9f; _waveOf = -9f; _corpseAt = -9f; }
        static void Pictures() { if (_glob != null && _glob[0].W > 0f) return; _glob = BossScene.Row("acid_glob", 8); _crown = BossScene.Row("acid_crown", 6); _pool = BossScene.Row("acid_pool", 3); _bubble = BossScene.Row("acid_bubble", 3); _drop = BossScene.Row("acid_drop", 3); _stone = BossScene.Row("stone", 5); _ripple = BossScene.Row("ripple", 3); _jet = BossScene.Of("acid_jet"); _crest = BossScene.Of("acid_crest"); _glow = BossScene.Of("glow"); _puff = BossScene.Of("puff"); _white = BossScene.Of("white"); }
        static float Roll(int seed, int k) => LiveElder.Roll(seed, k);
        static void Add(Bit kind, float x, float y, float high, float vx, float vy, float vz, float size, float last, float now) { _spark = (_spark + 1) % Sparks.Length; Sparks[_spark] = new Spark { Kind = kind, X = x, Y = y, High = high, Vx = vx, Vy = vy, Vz = vz, Born = now, Long = last, Size = size, Seed = _spark * 37 + (int)(now * 60f) % 997 }; }
        static void Splash(float x, float y, float high, float size, float now) { int s = (int)(x * 71f + y * 37f + now * 13f); if (high < 0.2f) Add(Bit.Crown, x, y, 0f, 0f, 0f, 0f, size, 0.42f, now); int n = size > 1f ? 9 : 5; for (int i = 0; i < n; i++) { float a = Roll(s, i) * 6.2832f, v = (0.8f + 1.6f * Roll(s, i + 20)) * size; Add(Bit.Drop, x, y, high, Mathf.Cos(a) * v, Mathf.Sin(a) * v, 1.6f + 2.2f * Roll(s, i + 40), 0.09f + 0.08f * Roll(s, i + 60), 0.7f, now); } }
        static void Dust(float x, float y, float size, int n, float out_, float now) { int s = (int)(x * 53f + y * 91f + now * 17f); for (int i = 0; i < n; i++) { float a = (i + Roll(s, i)) / n * 6.2832f, v = out_ * (0.6f + 0.8f * Roll(s, i + 9)); Add(Bit.Dust, x + Mathf.Cos(a) * size * 0.3f, y + Mathf.Sin(a) * size * 0.3f, 0.05f, Mathf.Cos(a) * v, Mathf.Sin(a) * v * 0.8f, 0.15f, size * (0.8f + 0.5f * Roll(s, i + 30)), 0.7f + 0.4f * Roll(s, i + 50), now); } }
        static void Chips(float x, float y, int n, float v, float now) { int s = (int)(x * 31f + y * 57f + now * 11f); for (int i = 0; i < n; i++) { float a = Roll(s, i) * 6.2832f, q = v * (0.5f + Roll(s, i + 9)); Add(Bit.Chip, x, y, 0.1f, Mathf.Cos(a) * q, Mathf.Sin(a) * q, 2.2f + 2.4f * Roll(s, i + 30), 0.10f + 0.16f * Roll(s, i + 50), 2.6f, now); } }

        /// <summary>A foot is set down.</summary>
        static void Trod(Body b, int k, float x, float y) { y += LiveMutants.Ground; Dust(x, y, 0.4f, 2, 0.25f, b.At); BossScene.Sound("step_dirt", x, y, 0.4f, 0.8f); }
        /// <summary>A stone from the roof has come down (every machine).</summary>
        internal static void StoneDown(float x, float y, bool stays)
        {
            BossScene.Sound("hz_slam_rock", x, y, 0.9f, stays ? 0.85f : 1.05f, 0.22f); if (!On || Get() == null) return; float now = Time.time; LiveElder.Crack(LiveElder.Dig.Crater, x, y, stays ? 0.50f : 0.66f, now); Dust(x, y, 0.95f, 7, 1.3f, now); Chips(x, y, stays ? 7 : 14, 2.2f, now);
        }
        /// <summary>What his body does to the floor and the air, as it happens.</summary>
        static void Effects(Body b, LiveRig g, float now, float dt, string show, float u, float r)
        {
            float x = b.X / Unit, y = -b.Y * Sin / Unit + LiveMutants.Ground; bool starts = b.Blend <= dt / 0.05f && show != null && r < 0.05f && b.Mark_ != show; b.Mark_ = show; if (starts) switch (show)
            {
                case "land": LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.50f, now); Dust(x, y, 1.2f, 10, 2.0f, now); Chips(x, y, 10, 2.4f, now); BossScene.Sound("hz_slam_heavy", x, y, 0.9f, 0.9f, 0.35f); break;
                case "!wave": LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.62f, now); Dust(x, y, 1.4f, 12, 3f, now); Chips(x, y, 14, 3f, now); break;
                case "!crossfire": { var h = LiveGaunt.Turned(b.Spot[0], b.Yaw); float fx = (b.X + h.x) / Unit, fy = -(b.Y + h.y) * Sin / Unit + LiveMutants.Ground; LiveElder.Crack(LiveElder.Dig.Crater, fx, fy, 0.42f, now); Dust(fx, fy, 0.7f, 6, 1.2f, now); Chips(fx, fy, 6, 1.8f, now); BossScene.Sound("hz_slam_rock", fx, fy, 0.8f, 1f, 0.2f); break; }
                case "air": Dust(x, y, 1.0f, 8, 1.4f, now); Chips(x, y, 6, 1.8f, now); break;
            }
            if (b.Dead) { float s = now - b.Died; if (s >= MotherHollow.ChestDown && s - dt < MotherHollow.ChestDown) { LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.55f, now); Dust(x, y, 1.3f, 12, 2f, now); var h = LiveGaunt.Turned(new P(60f * g.K, 0f, 0f), b.Yaw); float mx = (b.X + h.x) / Unit, my = -(b.Y + h.y) * Sin / Unit + LiveMutants.Ground; LiveElder.Crack(LiveElder.Dig.Melt, mx, my, 0.8f, now); Splash(mx, my, 0f, 1.6f, now); } return; }
            if (show == "!hose" && Mathf.Repeat(now, 0.12f) < dt) { for (int k = 2; k < 4; k++) { var h = LiveGaunt.Turned(b.Spot[k], b.Yaw); Dust((b.X + h.x) / Unit, -(b.Y + h.y) * Sin / Unit + LiveMutants.Ground, 0.4f, 1, 0.8f, now); } }
            b.Drip -= dt; if (b.Drip <= 0f) { b.Drip = (show == null ? 0.55f : 0.16f) * (0.6f + 0.8f * Roll((int)(now * 50f), 3)); b.Drips = true; }
        }

        /// <summary>After the pose: what comes out of the mouth, then all the layers of the picture (once a picture).</summary>
        static void After(Body b, LiveRig g, float now)
        {
            LiveElder.GroundNow(now); if (!BossScene.Begin(now)) return; Pictures(); var q = Muzzle(g); var t = LiveGaunt.Turned(q, b.Yaw); float mx = (b.X + t.x) / Unit, my = -(b.Y + t.y) * Sin / Unit + LiveMutants.Ground, mz = t.z * 0.8660254f / Unit + b.Lift; if (b.Drips) { b.Drips = false; Add(Bit.Drop, mx, my, mz - 0.1f, 0f, 0f, -0.2f, 0.10f, 1.2f, now); }
            Fill(now, true, mx, my, mz); if (b.Dead) { _corpseAt = now; _corpseX = b.X / Unit; _corpseY = -b.Y * Sin / Unit; _corpseIn = TerrainMap.ZoneId; if (now - b.Died > 1.2f) { _corpse ??= new UnityEngine.Mesh(); LiveMaw.Build(Vs, Ns, b.Yaw, true, g.Of, _corpse); } }
        }
        static UnityEngine.Mesh _corpse; static float _corpseAt = -9f, _corpseX, _corpseY; static string _corpseIn;
        /// <summary>His body stays where he fell (this session; the unit itself is gone when the death is over).</summary>
        internal static bool Lies(out UnityEngine.Mesh mesh, out float x, out float y, out Texture2D skin) { mesh = _corpse; x = _corpseX; y = _corpseY; skin = null; if (!On || _corpse == null || _corpseIn != TerrainMap.ZoneId || MotherHollow.Shown != null || _corpseAt < 0f) return false; skin = Get().Of.Skin; return true; }
        /// <summary>Whether the acid is drawn here and not by today's sprites (CombatFxView).</summary>
        public static bool OwnAcid => On && Time.time - _fxAt < 0.5f && Time.time >= _fxAt;

        static void Fill(float now, bool him, float mx, float my, float mz)
        {
            float dt = Mathf.Clamp(now - _fxAt, 0f, 0.1f); _fxAt = now; var F = BossScene.Floor; var A = BossScene.Air; if (Landed_.Count > 60) Landed_.RemoveRange(0, 30);
            // ---- the bullets: what has gone since the last picture has burst on something ----
            int w = 0, n = 0; for (int i = 0; i < BulletKit.Count; i++) { ref var b = ref BulletKit.Pool[i]; if (b.Look != MotherHollow.Acid || b.Dead || b.Kind > BulletKit.Shard) continue; float t = now - b.Born; if (t < 0f || !BulletKit.Pos(b, t, out var x, out var y)) continue; while (w < _was && WasId[w] != b.Id && Gone(WasId[w], i)) { Splash(WasX[w], WasY[w], 0.35f, 0.75f, now); w++; } if (w < _was && WasId[w] == b.Id) w++; NowId[n] = b.Id; NowX[n] = x; NowY[n++] = y; } for (; w < _was; w++) Splash(WasX[w], WasY[w], 0.35f, 0.75f, now); System.Array.Copy(NowId, WasId, n); System.Array.Copy(NowX, WasX, n); System.Array.Copy(NowY, WasY, n); _was = n;
            for (int i = 0; i < BulletKit.Count; i++)
            {
                ref var b = ref BulletKit.Pool[i]; if (b.Look != MotherHollow.Acid || b.Dead) continue; float t = now - b.Born; if (t < 0f || !BulletKit.Pos(b, t, out var x, out var y)) continue; int seed = b.Id / 16;
                if (b.Kind == BulletKit.Stone) { Stone(F, b, x, y, t, seed, now); continue; }
                if (b.Kind == BulletKit.Drop)
                {
                    float left = b.Hold - t; if (left > 0f) { Mark(F, x, y, b.Radius, t / b.Hold, left, seed, now); if (left < 0.5f) { float h = left * 15f; BossScene.Lay(A, _glob[seed % 8], x, y, h + 0.2f, 1.9f, 1.05f, -90f, BossScene.See(1f)); } } else if (!Landed_.Contains(b.Id)) { Landed_.Add(b.Id); LiveElder.Crack(LiveElder.Dig.Melt, x, y, b.Radius * 0.72f, now); Splash(x, y, 0f, 1.5f, now); } continue;
                }
                if (b.Kind == BulletKit.Puddle)
                {
                    float flight = b.Acc < 0f ? -b.Speed / b.Acc : 0f; if (t < flight)
                    {
                        BulletKit.Pos(b, flight, out var lx, out var ly); Mark(F, lx, ly, b.Radius, t / flight, flight - t, seed, now); float k = t / flight, up = 0.35f + 2.9f * Mathf.Sin(Mathf.PI * k) + 1.4f * (1f - k) * (1f - k); BulletKit.Pos(b, t + 0.03f, out var x2, out var y2); float up2 = 0.35f + 2.9f * Mathf.Sin(Mathf.PI * (k + 0.03f / flight)) + 1.4f * (1f - k - 0.03f / flight) * (1f - k - 0.03f / flight);
                        BossScene.Lay(F, _glow, x, y, 0f, 0.9f, 0.6f, 0f, BossScene.Tint(0f, 0f, 0f, 0.35f)); BossScene.Lay(A, _glob[(seed + (int)(now * 14f)) % 8], x, y, up, 2.5f, 1.55f, Mathf.Atan2(-(y2 - y) + up2 - up, x2 - x) * Mathf.Rad2Deg, BossScene.See(1f)); if (Roll(seed, (int)(now * 30f)) < 0.25f) Add(Bit.Drop, x, y, up, 0f, 0f, 0f, 0.09f, 0.8f, now); continue;
                    }
                    if (!Landed_.Contains(b.Id)) { Landed_.Add(b.Id); LiveElder.Crack(LiveElder.Dig.Melt, x, y, b.Radius, now); Splash(x, y, 0f, 1.9f, now); } Pool(F, x, y, b.Radius, t - flight, b.Life - t, seed, now); continue;
                }
                // a shot: a lump with a tail, its shadow, a little of its light on the floor
                BulletKit.Pos(b, t + 0.03f, out var nx, out var ny); float size = Mathf.Max(0.75f, b.Radius / 0.3f) * (0.55f + 0.45f * Mathf.Clamp01(t * 7f)), way = Mathf.Atan2(-(ny - y), nx - x) * Mathf.Rad2Deg; BossScene.Lay(F, _glow, x, y, 0f, 1.7f * size, 1.1f * size, 0f, BossScene.Tint(0.42f, 0.75f, 0.12f, 0.16f)); BossScene.Lay(F, _glow, x, y, 0f, 0.75f * size, 0.45f * size, 0f, BossScene.Tint(0f, 0f, 0f, 0.40f));
                bool jet = false; if (b.Kind == BulletKit.Bolt && i + 1 < BulletKit.Count) { ref var e = ref BulletKit.Pool[i + 1]; if (!e.Dead && e.Id == b.Id + 16 && e.Born > b.Born + 0.02f && e.Born < b.Born + 0.1f) { float t2 = now - e.Born; float x2 = mx, y2 = my, h2 = mz; bool on = t2 < 0f ? him && t < 0.12f : BulletKit.Pos(e, t2, out x2, out y2); if (t2 >= 0f) h2 = 0.35f; if (on) { Stream(A, x, y, 0.35f + 0.25f * Mathf.Clamp01(1f - t * 2f), x2, y2, h2 + (t2 >= 0f ? 0.25f * Mathf.Clamp01(1f - t2 * 2f) : 0f), b.Id / 16 % 256, now); jet = true; } } }
                if (!jet || b.Kind != BulletKit.Bolt) BossScene.Lay(A, _glob[(seed + (int)(now * 14f)) % 8], x, y, 0.35f, 1.68f * size, 1.05f * size, way, BossScene.See(1f));
            }
            // ---- the wave of a crack: a crest of acid rolling out; behind a boulder it breaks, and there is the gap to stand in ----
            for (int i = 0; i < BulletKit.Waves.Count; i++) { var v = BulletKit.Waves[i]; float r = (now - v.Start) * BulletKit.PulseSpeed; if (r > 0.2f && r < BulletKit.PulseReach) Crest(F, v.X, v.Y, r, v.Start, now); }
            var f = MotherHollow.Shown; if (f != null && !f.Drained && f.Winding && !f.HoppingOut && f.Doing == "" && _b != null && _b.Winds) { float u = Mathf.Clamp01((now - _b.WindAt) / _b.WindLong); var (cx, cy) = (_b.X / Unit, -_b.Y * Sin / Unit + LiveMutants.Ground); for (int k = 0; k < 90; k++) { float a = k * 2.399f, d = Mathf.Repeat(Roll(k, 1) - now * (0.5f + 0.5f * u), 1f) * 4.5f + 0.5f; Bead(F, cx + Mathf.Cos(a) * d, cy + Mathf.Sin(a) * d, k, 77, u, u * u, now); } }          // all the wet of the floor runs in to him
            for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind == "lane" && h.Tint == "acid" && now < h.SlackAt) Lane(F, h, now); }
            if (f != null && !f.Drained) Burrows(F, f, now);
            // ---- drops, crowns, dust, steam ----
            for (int i = 0; i < Sparks.Length; i++)
            {
                ref var s = ref Sparks[i]; if (s.Long <= 0f) continue; float a = now - s.Born, k = a / s.Long; if (k >= 1f || a < 0f) { s.Long = 0f; continue; } switch (s.Kind)
                {
                    case Bit.Crown: BossScene.Stand(_crown[Mathf.Min(5, (int)(k * 6f))], s.X, s.Y, 0.55f * s.Size * 0.72f, 1.5f * s.Size, 1.12f * s.Size, 0f, BossScene.See(1f)); break;
                    case Bit.Ring: BossScene.Lay(A, _ripple[Mathf.Min(2, (int)(k * 3f))], s.X, s.Y, s.High, s.Size * (0.6f + 2.6f * k), s.Size * (0.6f + 2.6f * k), 0f, BossScene.Tint(0.8f, 0.95f, 0.6f, 0.30f * (1f - k))); break;
                    case Bit.Dust: { float z = Mathf.Exp(-3f * a), go = (1f - z) / 3f; BossScene.Stand(_puff, s.X + s.Vx * go, s.Y + s.Vy * go, s.High + s.Vz * a, s.Size * (0.8f + 1.3f * k), s.Size * (0.7f + 1.0f * k), s.Seed % 360, BossScene.Tint(0.50f, 0.48f, 0.44f, 0.34f * (1f - k) * Mathf.Clamp01(a * 14f))); break; }
                    case Bit.Steam: BossScene.Lay(A, _puff, s.X + 0.05f * Mathf.Sin(now * 2f + s.Seed), s.Y, s.High + 0.7f * a, s.Size * (0.6f + 1.2f * k), s.Size * (0.7f + 1.5f * k), s.Seed % 360, BossScene.Tint(0.62f, 0.78f, 0.42f, 0.16f * Mathf.Sin(Mathf.PI * k))); break;
                    case Bit.Drop: { float z = s.High + s.Vz * a - 4.5f * a * a; if (z <= 0f) { if (!s.Down) { s.Down = true; s.Born = now; s.Long = 0.9f; s.X += s.Vx * a; s.Y += s.Vy * a; s.Vx = s.Vy = s.Vz = 0f; s.High = 0f; } } if (s.Down) BossScene.Lay(F, _pool[s.Seed % 3], s.X, s.Y, 0f, s.Size * 2.6f, s.Size * 1.9f, 0f, BossScene.See(0.8f * (1f - k))); else BossScene.Lay(A, _drop[s.Seed % 3], s.X + s.Vx * a, s.Y + s.Vy * a, z, s.Size * 1.5f, s.Size * 1.5f, 0f, BossScene.See(1f)); break; }
                    case Bit.Chip: { float z = Fly(s, a, out float go); BossScene.Stand(_stone[s.Seed % 5], s.X + s.Vx * go, s.Y + s.Vy * go, z + s.Size * 0.3f, s.Size, s.Size, z > 0.01f ? s.Seed * 40f + a * 500f : s.Seed * 40f, BossScene.See(Mathf.Clamp01((1f - k) * 3f))); break; }
                }
            }
        }
        static readonly int[] NowId = new int[BulletKit.Cap]; static readonly float[] NowX = new float[BulletKit.Cap], NowY = new float[BulletKit.Cap];
        /// <summary>Not in the pool from here on: that one has gone. (Both lists run in the order the shots were born.)</summary>
        static bool Gone(int id, int from) { for (int i = from; i < BulletKit.Count; i++) if (BulletKit.Pool[i].Id == id && !BulletKit.Pool[i].Dead) return false; return true; }
        /// <summary>A chip's height after a seconds: up, down, one small hop, still. go: for how long it has travelled.</summary>
        static float Fly(in Spark s, float a, out float go) { float t1 = s.Vz / 4.5f, t2 = t1 * 0.45f; if (a < t1) { go = a; return s.High + s.Vz * a - 4.5f * a * a; } a -= t1; if (a < t2) { go = t1 + a * 0.5f; return 4.5f * a * (t2 - a); } go = t1 + t2 * 0.5f; return 0f; }

        /// <summary>One bead of a mark: a drop of acid that hops on the floor, faint first, clear in the last half second.</summary>
        static void Bead(Quads F, float x, float y, int k, int seed, float u, float clear, float now, bool stone = false)
        {
            if (Roll(seed, k + 100) > 0.40f + 0.30f * u + 0.40f * clear) return; float hop = Mathf.Abs(Mathf.Sin(now * (11f + 5f * Roll(seed, k + 200)) + k * 1.7f)) * (0.02f + 0.08f * u * u + 0.08f * clear), big = Roll(seed, k + 400), s = (0.055f + 0.085f * big * big) * (0.85f + 0.65f * clear); float al = 0.30f + 0.22f * u + 0.48f * clear; if (stone) BossScene.Lay(F, _white, x, y, hop, s * 0.55f, s * 0.45f, k * 31f, BossScene.Tint(0.62f, 0.60f, 0.54f, al)); else BossScene.Lay(F, _drop[k % 3], x, y, hop, s * 1.25f, s * 1.25f, 0f, BossScene.See(al));
        }
        static float Clear(float left) { float v = Mathf.Clamp01((0.5f - left) / 0.4f); return v * v * (3f - 2f * v); }
        /// <summary>Where acid will come down: its wet shadow grows, the edge is what will burn.</summary>
        static void Mark(Quads F, float x, float y, float r, float u, float left, int seed, float now)
        {
            u = Mathf.Clamp01(u); float clear = Clear(left); BossScene.Lay(F, _pool[seed % 3], x, y, 0f, r * 2f * (0.25f + 0.7f * u), r * 2f * (0.25f + 0.7f * u), seed * 47 % 360, BossScene.Tint(0.10f, 0.16f, 0.05f, 0.30f + 0.25f * u)); int n = (int)(r * 6.2832f / 0.085f); for (int k = 0; k < n; k++) { float a = (k + 1.4f * Roll(seed, k)) / n * 6.2832f, q = r + 0.08f * (Roll(seed, k + 700) - 0.5f); Bead(F, x + Mathf.Cos(a) * q, y + Mathf.Sin(a) * q, k, seed, u, clear, now); }
        }
        static void Stone(Quads F, in Bullet b, float x, float y, float t, int seed, float now)
        {
            float left = b.Hold - t; if (left <= 0f) return; float u = t / b.Hold, clear = Clear(left); BossScene.Lay(F, _glow, x, y, 0f, 3.0f - 0.7f * u, 2.6f - 0.6f * u, 0f, BossScene.Tint(0f, 0f, 0f, 0.15f + 0.55f * u)); int n = (int)(b.Radius * 6.2832f / 0.10f); for (int k = 0; k < n; k++) { float a = (k + 1.4f * Roll(seed, k)) / n * 6.2832f, q = b.Radius + 0.08f * (Roll(seed, k + 700) - 0.5f); Bead(F, x + Mathf.Cos(a) * q, y + Mathf.Sin(a) * q, k, seed, u, clear, now, true); }
            for (int k = 0; k < 6; k++) { float h = 7f * (1f - Mathf.Repeat(now * (1.1f + 0.5f * Roll(seed, k)) + Roll(seed, k + 9), 1f)); BossScene.Lay(BossScene.Air, _white, x + (Roll(seed, k + 20) - 0.5f) * 0.9f, y + (Roll(seed, k + 30) - 0.5f) * 0.7f, h, 0.05f, 0.16f, 0f, BossScene.Tint(0.62f, 0.60f, 0.54f, 0.25f + 0.45f * u)); }          // grit trickling from the roof
            if (left < BulletKit.StoneFall) { float h = left / BulletKit.StoneFall; BossScene.Lay(BossScene.Air, _stone[seed % 5], x, y, 9f * h * h + 4f * h + 0.45f, 1.45f, 1.45f, seed * 40f + h * 140f, BossScene.See(1f)); }
        }
        static void Pool(Quads F, float x, float y, float r, float age, float left, int seed, float now)
        {
            float al = Mathf.Clamp01(left / 1.4f) * Mathf.Clamp01(age * 6f), big = r * 2f * (0.55f + 0.33f * Mathf.Clamp01(age * 3f)) * (0.86f + 0.14f * Mathf.Clamp01(left / 1.4f)); BossScene.Lay(F, _glow, x, y, 0f, r * 4f, r * 3.6f, 0f, BossScene.Tint(0.40f, 0.72f, 0.12f, 0.20f * al)); BossScene.Lay(F, _pool[seed % 3], x, y, -0.05f, big * (1f + 0.012f * Mathf.Sin(now * 3f + seed)), big * (1f + 0.012f * Mathf.Cos(now * 2.6f + seed)), 0f, BossScene.See(al));
            for (int k = 0; k < 9; k++) { float c = now * (0.8f + 0.7f * Roll(seed, k)) + Roll(seed, k + 30) * 7f; int beat = (int)c; float p = c - beat, a = Roll(seed + beat, k + 60) * 6.2832f, d = Mathf.Sqrt(Roll(seed + beat, k + 90)) * r * 0.72f; BossScene.Lay(F, _bubble[p < 0.45f ? 0 : p < 0.86f ? 1 : 2], x + Mathf.Cos(a) * d, y + Mathf.Sin(a) * d, 0f, 0.34f * (0.5f + 0.7f * p), 0.34f * (0.5f + 0.7f * p), 0f, BossScene.See(al * 0.95f)); }
            int n = (int)(r * 6.2832f / 0.16f); for (int k = 0; k < n; k++) { float a = (k + Roll(seed, k)) / n * 6.2832f; Bead(F, x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, k, seed + 3, 0.6f, 0.25f * al, now); } if (Roll(seed, (int)(now * 20f)) < 0.05f * al) { float a = Roll(seed, (int)(now * 7f)) * 6.28f; Add(Bit.Steam, x + Mathf.Cos(a) * r * 0.5f, y + Mathf.Sin(a) * r * 0.5f, 0.1f, 0f, 0f, 0f, 0.7f, 1.3f, now); }
        }
        static void Stream(Quads A, float x0, float y0, float h0, float x1, float y1, float h1, int k, float now)
        {
            float ax = x0, ay = -y0 + h0, bx = x1, by = -y1 + h1, dx = bx - ax, dy = by - ay, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.01f || l > 3f) return; float w0 = 0.20f + 0.05f * Mathf.Sin(now * 23f + k * 1.9f), w1 = 0.20f + 0.05f * Mathf.Sin(now * 23f + (k + 1) * 1.9f), nx = -dy / l, ny = dx / l, u = Mathf.Repeat(k * 0.37f + now * 2.2f, 0.6f); BossScene.Band(A, _jet, ax, ay, nx * w0, ny * w0, bx, by, nx * w1, ny * w1, u, u + 0.38f, BossScene.See(1f), BossScene.See(1f));
        }
        static void Crest(Quads F, float x, float y, float r, float start, float now)
        {
            if (_waveOf != start) { _waveOf = start; for (int i = 0; i < Rays; i++) { float a = i * 6.2832f / Rays, l = 0.5f; while (l < BulletKit.PulseReach && !(TerrainMap.GetTile(Mathf.FloorToInt(x + Mathf.Cos(a) * l), Mathf.FloorToInt(y + Mathf.Sin(a) * l)) is var t && (t == null || t.Type == TileType.Solid))) l += 0.25f; Reach[i] = l; } }
            float fade = Mathf.Clamp01((BulletKit.PulseReach - r) / 2.5f), hi = 0.24f + 0.10f * Mathf.Sin(now * 9f); float Al(int i) { float a = i * 6.2832f / Rays; if (r > Reach[i]) return 0f; return fade * (BulletKit.Sheltered(x, y, x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r) ? 0.10f : 1f); }
            float a0 = Al(0); for (int i = 0; i < Rays; i++)
            {
                int j = (i + 1) % Rays; float a1 = Al(j); if (a0 > 0f || a1 > 0f) { float p = i * 6.2832f / Rays, q = (i + 1) * 6.2832f / Rays, c0 = Mathf.Cos(p), s0 = -Mathf.Sin(p), c1 = Mathf.Cos(q), s1 = -Mathf.Sin(q), rr = r - 0.42f, w = 0.62f, u = Mathf.Repeat(i * 0.5f, 1f); BossScene.Band(F, _crest, x + c0 * rr, -y + s0 * rr + hi * 0.5f, c0 * w, s0 * w + hi * 0.4f, x + c1 * rr, -y + s1 * rr + hi * 0.5f, c1 * w, s1 * w + hi * 0.4f, u, u + 0.5f, BossScene.See(a0), BossScene.See(a1)); if (Roll(i, (int)(now * 25f)) < 0.10f * a0) Add(Bit.Drop, x + c0 * r, y - s0 * r, 0.3f, c0 * 2.5f, -s0 * 2.5f, 1.8f, 0.12f, 0.8f, now); }
                a0 = a1;
            }
        }
        /// <summary>The lane the brood will come down, or a burrow's aim: wet runs along both its edges, drawn to you.</summary>
        static void Lane(Quads F, Hazard h, float now)
        {
            float dx = h.Bx - h.Ax, dy = h.By - h.Ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.3f) return; dx /= len; dy /= len; float u = Mathf.Clamp01((now - h.Born) / Mathf.Max(0.05f, h.TautAt - h.Born)), clear = now >= h.TautAt - Hazards.AimLock ? Clear(h.TautAt - now - 0.1f) : 0f; int n = (int)(len / 0.10f), seed = (int)(h.Ax * 7f + h.Ay * 13f); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < n; k++) { float d = k * 0.10f + 0.14f * Roll(seed, k), o = h.Width * 0.5f * s + 0.07f * (Roll(seed + s, k + 700) - 0.5f); Bead(F, h.Ax + dx * d - dy * o, h.Ay + dy * d + dx * o, k, seed + s, u, clear, now); }
            for (int k = 0; k < (int)(len * 2f); k++) { float d = Mathf.Repeat(Roll(seed, k + 900) * len + now * 3f, len), o = (Roll(seed, k + 950) - 0.5f) * h.Width * 0.7f; Bead(F, h.Ax + dx * d - dy * o, h.Ay + dy * d + dx * o, k + 2000, seed, u, clear * 0.6f, now); }
        }
        /// <summary>The three burrows of the den: green breath in them while they are about to answer, and always once he is nearly done.</summary>
        static void Burrows(Quads F, BossFrame f, float now)
        {
            bool calls = f.Winding && !f.HoppingOut && (f.Doing == "crossfire" || f.Doing == "brood"); if (!calls && f.Phase < 3) return; float al = (calls ? 0.55f : 0.22f) * (0.75f + 0.25f * Mathf.Sin(now * (calls ? 11f : 3f))); for (int i = 0; i < 3; i++) { if (!MotherHollow.Burrow(i, out float x, out float y)) return; BossScene.Lay(F, _glow, x, y, 0.2f, 4.2f, 3.2f, 0f, BossScene.Tint(0.45f, 0.85f, 0.15f, al)); for (int k = 0; k < 4; k++) if (Roll(i * 9 + k, (int)(now * 12f)) < (calls ? 0.10f : 0.03f)) Add(Bit.Steam, x + (Roll(k, (int)(now * 9f)) - 0.5f) * 1.6f, y, 0.2f, 0f, 0f, 0f, 1.0f, 1.4f, now); }
        }
    }
}
