// 2026-12-31: what the Orderly's fight looks like with the live body: slashes as red crescents with a white edge, blood that comes down in crowns, lies, and dries into the floor for good; the lane his saw will take cracks before he runs it and stays torn; pieces of the ceiling; the bag that drips a trail
// wherever he goes. Everything is read from the bullets, the hazards and the pose, which every machine has; nothing decides anything and nothing is sent.
using System.Collections.Generic;
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveOrderly
    {
        static readonly Splashes Gore = new Splashes("blood"); static BossScene.Pic[] _glob, _slash; static BossScene.Pic _glow, _white; static float _fxAt = -9f; static bool _spill;
        static readonly List<int> Landed_ = new List<int>(64); static readonly int[] WasId = new int[BulletKit.Cap], NowId = new int[BulletKit.Cap]; static readonly float[] WasX = new float[BulletKit.Cap], WasY = new float[BulletKit.Cap], NowX = new float[BulletKit.Cap], NowY = new float[BulletKit.Cap]; static int _was;
        static void ForgetFx() { Gore.Clear(); Landed_.Clear(); _was = 0; _fxAt = -9f; _corpseAt = -9f; _spill = false; }
        static void Pictures() { Gore.Pictures(); if (_glob != null && _glob[0].W > 0f) return; _glob = BossScene.Row("blood_glob", 5); _slash = BossScene.Row("slash", 4); _glow = BossScene.Of("glow"); _white = BossScene.Of("white"); }
        static float Roll(int seed, int k) => LiveElder.Roll(seed, k);

        static void Trod(float x, float y, float fast) { y += LiveMutants.Ground; Gore.Dust(x, y, 0.3f, fast > 4f ? 3 : 1, 0.25f + 0.1f * fast, _b.At); BossScene.Sound("step_hard", x, y, fast > 4f ? 0.7f : 0.45f, 0.75f, fast > 4f ? 0.05f : 0f); }
        /// <summary>A grille has come off (every machine): it and dust fly out into the room.</summary>
        internal static void Torn(float x, float y, int side) { BossScene.Sound("hz_slam_heavy", x, y, 1f, 1.5f, 0.3f); if (!On || Get() == null) return; float now = Time.time; Gore.Chips(x, y, 16, 3.6f, now); Gore.Dust(x, y, 1.2f, 10, 2.4f, now); }
        static float _pipeAt; static OrderlyRoach.Way _wayWas;
        /// <summary>The noises and marks of his way about: claws on the wall, the leap that lands, dust out of the ceiling where he crawls above it, and a rattle at the vent he is about to come out of.</summary>
        static void Roach(Body b, LiveRig g, float now, float dt)
        {
            if (!OrderlyRoach.On || dt <= 0f) return; var l = OrderlyRoach.Now; float x = b.X / Unit, y = -b.Y * Sin / Unit, u = OrderlyRoach.K(now); bool first = l.Kind != _wayWas; var was = _wayWas; _wayWas = l.Kind;
            float gy = y + LiveMutants.Ground; if (first) switch (l.Kind)
            {
                case OrderlyRoach.Way.Coil: BossScene.Sound("saw_scrape", x, y, 0.6f, 1.5f); if (l.Az < 0.5f) Gore.Dust(x, gy, 0.7f, 5, 0.8f, now); break;
                case OrderlyRoach.Way.Up: Gore.Dust(x, y, 0.9f, 7, 1.4f, now); Gore.Chips(x, y, 8, 1.8f, now); BossScene.Sound("hz_slam_dull", x, y, 0.8f, 1.15f, 0.12f); break;          // (he does not start climbing: he hits the wall)
                case OrderlyRoach.Way.Fly: case OrderlyRoach.Way.Drop: { float dx = l.Bx - l.Ax, dy = l.By - l.Ay, d = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); for (int i = 0; i < 9; i++) { float side = (Roll(i, 21) - 0.5f) * 2.2f, v = 1f + 2.2f * Roll(i, 22); Gore.Add(i % 3 == 0 ? Splashes.Bit.Chip : Splashes.Bit.Dust, x, gy, l.Az, (-dx * v + dy * side) / d, (-dy * v - dx * side) / d, i % 3 == 0 ? 1.5f + 2f * Roll(i, 23) : 0.2f, i % 3 == 0 ? 0.16f : 0.9f, i % 3 == 0 ? 2.4f : 0.8f, now); } BossScene.Sound("hz_slam_dull", x, y, 1f, 0.95f, 0.18f); BossScene.Sound("hz_lash", x, y, 0.8f, 0.6f); break; }          // (what he kicked himself off flies back the other way)
                case OrderlyRoach.Way.Stuck: if (l.Hole == OrderlyRoach.Leap) { Stuck(b, g, now, 0.36f); Gore.Dust(x, gy, 1.7f, 28, 5.5f, now); Gore.Dust(x, gy, 2.2f, 10, 1.6f, now); Gore.Chips(x, gy, 26, 3.6f, now); BossScene.Sound("hz_slam_heavy", x, y, 1f, 0.9f, 0.5f); BossScene.Sound("saw_scrape", x, y, 1f, 0.7f); } else if (l.Hole == OrderlyRoach.Pin) { Gore.Dust(x, gy, 1.3f, 18, 3.6f, now); Gore.Chips(x, gy, 10, 2.6f, now); BossScene.Sound("hz_slam_heavy", x, y, 1f, 1.1f, 0.4f); BossScene.Sound("saw_scrape", x, y, 1f, 1.3f); } else if (l.Hole == OrderlyRoach.Rail) { var q = Under(b, Tip(g, 0)); for (int i = 0; i < 16; i++) Gore.Add(i % 2 == 0 ? Splashes.Bit.Chip : Splashes.Bit.Dust, q.x, q.y, q.high, (l.Ax - l.Bx) * 20f * Roll(i, 31) + 2.4f * (Roll(i, 32) - 0.5f), (l.Ay - l.By) * 20f * Roll(i, 31) + 2.4f * (Roll(i, 33) - 0.5f), 0.4f + 1.8f * Roll(i, 34), i % 2 == 0 ? 0.18f : 1.1f, i % 2 == 0 ? 2.4f : 0.9f, now); BossScene.Sound("hz_slam_heavy", x, y, 1f, 1.05f, 0.5f); BossScene.Sound("saw_scrape", x, y, 1f, 1.2f); } break;
                case OrderlyRoach.Way.Cling when l.Hole == OrderlyRoach.Drip: BossScene.Sound("hz_squelch", x, y, 1f, 0.8f); break;
                case OrderlyRoach.Way.Wind: BossScene.Sound("saw_scrape", x, y, 0.9f, l.Hole == OrderlyRoach.Rail ? 0.75f : 1.15f); break;
                case OrderlyRoach.Way.Rush: { Gore.Dust(x, gy, 1.2f, 14, 2.6f, now); BossScene.Sound("hz_slam_dull", x, y, 0.9f, 1.1f, 0.15f); BossScene.Sound("hz_lash", x, y, 0.9f, 0.7f); break; }
                case OrderlyRoach.Way.In: case OrderlyRoach.Way.Out: Gore.Dust(x, y, 0.8f, 6, 1.6f, now); BossScene.Sound("hz_slam_dull", x, y, 0.8f, 1.6f, 0.08f); break;
                case OrderlyRoach.Way.Land: { bool hard = was != OrderlyRoach.Way.Out; Gore.Dust(x, gy, hard ? 1.5f : 0.9f, hard ? 26 : 7, hard ? 5.5f : 1.8f, now); if (hard) Gore.Dust(x, gy, 2.2f, 10, 1.6f, now); Gore.Chips(x, gy, hard ? 26 : 5, 3.4f, now); if (hard) LiveElder.Crack(LiveElder.Dig.Scuff, x, gy, 0.9f, now); BossScene.Sound(hard ? "hz_slam_heavy" : "hz_slam_dull", x, y, hard ? 1f : 0.8f, 1.05f, hard ? 0.42f : 0.15f); if (hard) BossScene.Sound("saw_scrape", x, y, 0.8f, 0.8f); break; }
            }
            if (l.Kind == OrderlyRoach.Way.Fly && dt > 0f) { float one = OrderlyRoach.Beat(now) / 6.2832f, prev = OrderlyRoach.Beat(now - dt) / 6.2832f; if (u < 0.7f && Mathf.Floor(one) != Mathf.Floor(prev)) { Gore.Dust(x, gy, 1.3f, 6, 1.7f, now); BossScene.Sound("hz_lash", x, y, 0.55f, 0.45f); } }          // (every stroke of the wings presses on the floor)
            if (l.Kind == OrderlyRoach.Way.Land && u < 0.7f && Mathf.Repeat(now, 0.05f) < dt) for (int i = 0; i < 4; i++) { ref var f = ref b.Feet[i]; Gore.Add(Splashes.Bit.Dust, f.X / Unit, -f.Y * Sin / Unit + LiveMutants.Ground, 0.03f, 0f, 0f, 0.2f, 0.45f, 0.7f, now); }
            _pipeAt -= dt; if (_pipeAt > 0f) return; if (l.Kind == OrderlyRoach.Way.Pipe) { _pipeAt = 0.13f; var (px, py, _) = OrderlyRoach.At(now); Gore.Dust(px, py, 0.35f, 2, 0.4f, now); if (l.Hole < OrderlyRoach.Vents.Count && l.Long - (now - l.Born) < 0.55f) { var v = OrderlyRoach.Vents[l.Hole]; Gore.Chips(v.X, v.Y, 3, 1.6f, now); Gore.Dust(v.X, v.Y, 0.6f, 3, 1f, now); BossScene.Sound("step_hard", v.X, v.Y, 1f, 1.9f, 0.05f); } else BossScene.Sound("step_hard", px, py, 0.6f, 1.5f); } else if (b.Stuck > 0.5f && l.Kind != OrderlyRoach.Way.Cling) { _pipeAt = 0.10f; Gore.Dust(x, y + 0.2f, 0.4f, 1, 0.5f, now); BossScene.Sound("step_hard", x, y, 0.6f, 1.3f); }
        }
        /// <summary>A piece of the ceiling has come down (every machine).</summary>
        internal static void PieceDown(float x, float y, bool stays) { BossScene.Sound("hz_slam_rock", x, y, 0.9f, stays ? 0.95f : 1.15f, 0.22f); if (!On || Get() == null) return; float now = Time.time; LiveElder.Crack(LiveElder.Dig.Crater, x, y, stays ? 0.40f : 0.55f, now); Gore.Dust(x, y, 0.95f, 7, 1.3f, now); Gore.Chips(x, y, stays ? 7 : 14, 2.2f, now); }
        /// <summary>Cover has gone to pieces under a blow (BulletKit.Worn, every machine).</summary>
        internal static void Broke(float x, float y) { if (!On || !OrderlyFrame.Active || Get() == null) return; float now = Time.time; Gore.Dust(x, y, 0.8f, 5, 1.2f, now); Gore.Chips(x, y, 12, 2.8f, now); BossScene.Sound("hz_slam_dull", x, y, 0.8f, 1.25f, 0.12f); }

        static void Effects(Body b, LiveRig g, float now, float dt, string show, float r, float fast)
        {
            float x = b.X / Unit, y = -b.Y * Sin / Unit + LiveMutants.Ground; bool starts = show != null && r < 0.05f && b.Mark_ != show; if (starts || show == null) b.Mark_ = show; if (starts) switch (show)
            {
                case "land": if (OrderlyRoach.On) break; LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.62f, now); Gore.Dust(x, y, 1.5f, 14, 2.6f, now); Gore.Chips(x, y, 14, 3f, now); BossScene.Sound("hz_slam_heavy", x, y, 1f, 0.95f, 0.45f); BossScene.Sound("saw_scrape", x, y, 0.9f, 0.9f); break;
                case "!cutr": case "!cutl": case "!chop": { var q = Under(b, Tip(g, show == "!cutl" ? 1 : 0)); BossScene.Sound("hz_lash", x, y, 1f, 1.15f, 0.08f); Gore.Dust(q.x, q.y, 0.5f, 4, 1.6f, now); if (show == "!chop") Stuck(b, g, now, 0.26f); break; }
                case "!cross": Stuck(b, g, now, 0.34f); BossScene.Sound("hz_lash", x, y, 0.9f, 0.8f, 0.10f); break;
                case "!wave": LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.55f, now); Stuck(b, g, now, 0.40f); Gore.Dust(x, y, 1.4f, 12, 3f, now); BossScene.Sound("hz_slam_heavy", x, y, 0.9f, 1f, 0.35f); break;
                case "!curtain": Stuck(b, g, now, 0.42f); BossScene.Sound("saw_scrape", x, y, 1f, 0.8f, 0.15f); break;
                case "!rain": { var q = Under(b, Turns[5] * (g.Throat - g.J[5]) + To[5]); for (int i = 0; i < 26; i++) Gore.Add(Splashes.Bit.Drop, q.x, q.y, q.high, (Roll(i, 1) - 0.5f) * 2.4f, (Roll(i, 2) - 0.5f) * 1.6f, 5f + 5f * Roll(i, 3), 0.10f + 0.08f * Roll(i, 4), 1.5f, now); BossScene.Sound("hz_squelch", x, y, 1f, 0.7f, 0.08f); break; }
                case "hurt": { var q = Under(b, To[0]); Gore.Splash(q.x, q.y, q.high, 1.3f, now); BossScene.Sound("gaunt_scream", x, y, 0.7f, 1.35f); break; }
            }
            Roach(b, g, now, dt); if (b.Gone) return;
            if (show == "rake" || show == "!rake" && fast > 2f) Sparks(b, g, now, show == "!rake");
            if ((show == "!rake" || show == "!pass") && fast > 2f && Mathf.Repeat(now, 0.10f) < dt) { Gore.Dust(x, y, 0.6f, 3, 1.0f, now); var q = Under(b, Tip(g, 0)); Gore.Chips(q.x, q.y, 2, 2.4f, now); }
            if (_spill) { _spill = false; var q = Under(b, BagAt(g)); Gore.Splash(q.x, q.y, q.high, 1.8f, now); for (int i = 0; i < 30; i++) { float a = Roll(i, 8) * 6.2832f, v = 0.6f + 2.4f * Roll(i, 9); Gore.Add(Splashes.Bit.Drop, q.x, q.y, q.high, Mathf.Cos(a) * v, Mathf.Sin(a) * v, 1.5f + 3f * Roll(i, 10), 0.10f + 0.10f * Roll(i, 11), 1.6f, now); } LiveElder.Stain(q.x, q.y, 0.95f, (int)(now * 7f)); BossScene.Sound("hz_splash", q.x, q.y, 1f, 0.8f, 0.15f); }
            if (b.Dead) { float s = now - b.Died; if (s >= Sinks && s - dt < Sinks) { LiveElder.Crack(LiveElder.Dig.Crater, x, y, 0.5f, now); Gore.Dust(x, y, 1.3f, 12, 2f, now); Gore.Splash(x, y, 0f, 1.7f, now); LiveElder.Stain(x - 0.2f, y + 0.1f, 1.45f, 77); BossScene.Sound("hz_slam_heavy", x, y, 0.8f, 0.9f, 0.3f); BossScene.Sound("hz_splash", x, y, 0.8f, 0.7f); } return; }
            // the bag drips; where he walks he leaves a trail
            b.Drip -= dt; if (b.Drip <= 0f && !b.Falling) { b.Drip = (_burst ? 0.10f : show == "drip" || show == "draw" || show == "sip" ? 0.07f : 0.45f) * (0.6f + 0.8f * Roll((int)(now * 50f), 3)); b.Drips = true; }
            b.Trail += fast * dt; if (b.Trail > (_burst ? 0.5f : 1.3f)) { b.Trail = 0f; int s = (int)(now * 31f); LiveElder.Stain(x + (Roll(s, 1) - 0.5f) * 0.7f, y + (Roll(s, 2) - 0.5f) * 0.5f, 0.05f + (_burst ? 0.13f : 0.08f) * Roll(s, 3), s); }
        }
        /// <summary>Both saws have gone into the floor.</summary>
        static void Stuck(Body b, LiveRig g, float now, float r) { for (int i = 0; i < 2; i++) { var q = Under(b, Tip(g, i)); LiveElder.Crack(LiveElder.Dig.Crater, q.x, q.y, r, now); Gore.Dust(q.x, q.y, 0.6f, 5, 1.1f, now); Gore.Chips(q.x, q.y, 6, 2.2f, now); } }
        static float _sparkAt, _sparkX, _sparkY, _sparkBack;
        static void Sparks(Body b, LiveRig g, float now, bool runs) { var q = Under(b, Tip(g, 0)); _sparkAt = now; _sparkX = q.x; _sparkY = q.y; _sparkBack = runs ? 1f : 0.45f; }

        static UnityEngine.Mesh _corpse; static float _corpseAt = -9f, _corpseX, _corpseY; static string _corpseIn;
        static void After(Body b, LiveRig g, float now)
        {
            LiveElder.GroundNow(now); if (!BossScene.Begin(now)) return; Pictures(); if (b.Drips) { b.Drips = false; var q = Under(b, BagAt(g)); Gore.Add(Splashes.Bit.Drop, q.x, q.y, q.high - 0.25f, 0f, 0f, -0.2f, 0.09f, 1.4f, now); }
            Fill(b, g, now); if (b.Dead) { _corpseAt = now; _corpseX = b.X / Unit; _corpseY = -b.Y * Sin / Unit; _corpseIn = TerrainMap.ZoneId; if (now - b.Died > 1.2f) { _corpse ??= new UnityEngine.Mesh(); LiveMaw.Build(Vs, Ns, b.Yaw, true, g.Of, _corpse); } }
        }
        /// <summary>His body stays where he fell (this session; the unit itself is gone when the death is over).</summary>
        internal static bool Lies(out UnityEngine.Mesh mesh, out float x, out float y, out Texture2D skin) { mesh = _corpse; x = _corpseX; y = _corpseY; skin = null; if (!On || _corpse == null || _corpseIn != TerrainMap.ZoneId || OrderlyFrame.Shown != null || _corpseAt < 0f) return false; skin = SkinOf(_burst); return true; }
        /// <summary>Whether the blood is drawn here and not by today's sprites (CombatFxView).</summary>
        public static bool OwnBlood => On && Time.time - _fxAt < 0.5f && Time.time >= _fxAt;

        static void Fill(Body b_, LiveRig g, float now)
        {
            _fxAt = now; var F = BossScene.Floor; var A = BossScene.Air; if (Landed_.Count > 60) Landed_.RemoveRange(0, 30);
            // ---- the slashes: what has gone since the last picture has cut into something ----
            int w = 0, n = 0; for (int i = 0; i < BulletKit.Count; i++) { ref var b = ref BulletKit.Pool[i]; if (b.Look != BulletKit.Blood || b.Dead || b.Kind > BulletKit.Shard) continue; float t = now - b.Born; if (t < 0f || !BulletKit.Pos(b, t, out var x, out var y)) continue; while (w < _was && WasId[w] != b.Id && Gone(WasId[w], i)) { Cut(WasX[w], WasY[w], now); w++; } if (w < _was && WasId[w] == b.Id) w++; NowId[n] = b.Id; NowX[n] = x; NowY[n++] = y; } for (; w < _was; w++) Cut(WasX[w], WasY[w], now); System.Array.Copy(NowId, WasId, n); System.Array.Copy(NowX, WasX, n); System.Array.Copy(NowY, WasY, n); _was = n;
            for (int i = 0; i < BulletKit.Count; i++)
            {
                ref var b = ref BulletKit.Pool[i]; if (b.Look != BulletKit.Blood || b.Dead) continue; float t = now - b.Born; if (t < 0f || !BulletKit.Pos(b, t, out var x, out var y)) continue; int seed = b.Id / 16;
                if (b.Kind == BulletKit.Stone) { Gore.Stone(F, b, x, y, t, seed, now); continue; }
                if (b.Kind == BulletKit.Drop)
                {
                    if (Walled(x, y)) continue; float left = b.Hold - t; if (left > 0f) { Gore.Mark(F, x, y, b.Radius, t / b.Hold, left, seed, now); if (left < 0.5f) { float h = left * 15f; BossScene.Lay(A, _glob[seed % 5], x, y, h + 0.2f, 1.9f, 1.05f, -90f, BossScene.Tint(1f, 0.60f, 0.56f, 1f)); } } else if (!Landed_.Contains(b.Id)) { Landed_.Add(b.Id); LiveElder.Stain(x, y, b.Radius * 0.62f, seed); Gore.Splash(x, y, 0f, 1.6f, now); BossScene.Sound("hz_splash", x, y, 0.6f, 0.85f); } continue;
                }
                if (b.Kind == BulletKit.Puddle)
                {
                    float flight = b.Acc < 0f ? -b.Speed / b.Acc : 0f; if (t < flight)
                    {
                        BulletKit.Pos(b, flight, out var lx, out var ly); if (Walled(lx, ly)) continue; Gore.Mark(F, lx, ly, b.Radius, t / flight, flight - t, seed, now); float k = t / flight, up = 0.35f + 2.9f * Mathf.Sin(Mathf.PI * k) + 1.7f * (1f - k) * (1f - k); BulletKit.Pos(b, t + 0.03f, out var x2, out var y2); float k2 = k + 0.03f / flight, up2 = 0.35f + 2.9f * Mathf.Sin(Mathf.PI * k2) + 1.7f * (1f - k2) * (1f - k2);
                        BossScene.Lay(F, _glow, x, y, 0f, 0.9f, 0.6f, 0f, BossScene.Tint(0f, 0f, 0f, 0.35f)); BossScene.Lay(A, _glob[(seed + (int)(now * 14f)) % 5], x, y, up, 2.4f, 1.5f, Mathf.Atan2(-(y2 - y) + up2 - up, x2 - x) * Mathf.Rad2Deg, BossScene.Tint(1f, 0.60f, 0.56f, 1f)); if (Roll(seed, (int)(now * 30f)) < 0.3f) Gore.Add(Splashes.Bit.Drop, x, y, up, 0f, 0f, 0f, 0.09f, 0.8f, now); continue;
                    }
                    if (!Landed_.Contains(b.Id)) { Landed_.Add(b.Id); LiveElder.Stain(x, y, b.Radius * 0.96f, seed); Gore.Splash(x, y, 0f, 1.9f, now); BossScene.Sound("hz_splash", x, y, 0.8f, 0.75f); } Gore.Pool(F, x, y, b.Radius, t - flight, b.Life - t, seed, now); continue;          // (when the pool has dried, the stain is what is left)
                }
                // a slash: its edge leads, its shadow and a little of its red run under it
                BulletKit.Pos(b, t + 0.03f, out var nx, out var ny); float size = b.Radius / 0.27f * (0.45f + 0.55f * Mathf.Clamp01(t * 9f)), way = Mathf.Atan2(-(ny - y), nx - x) * Mathf.Rad2Deg; BossScene.Lay(F, _glow, x, y, 0f, 1.5f * size, 1.0f * size, 0f, BossScene.Tint(0.80f, 0.10f, 0.08f, 0.17f)); BossScene.Lay(F, _glow, x, y, 0f, 0.7f * size, 0.45f * size, 0f, BossScene.Tint(0f, 0f, 0f, 0.42f));
                BossScene.Lay(A, _slash[(seed + (int)(now * 16f)) % 4], x, y, 0.35f, 0.74f * size, 1.12f * size, way, BossScene.See(1f)); if (Roll(seed, (int)(now * 20f)) < 0.03f) Gore.Add(Splashes.Bit.Drop, x, y, 0.35f, 0f, 0f, 0f, 0.07f, 0.6f, now);
            }
            for (int i = 0; i < BulletKit.Waves.Count; i++) { var v = BulletKit.Waves[i]; float r = (now - v.Start) * BulletKit.PulseSpeed; if (r > 0.2f && r < BulletKit.PulseReach) Gore.Crest(F, v.X, v.Y, r, v.Start, now); }
            var f = OrderlyFrame.Shown; if (f != null && !f.Drained && f.Winding && f.Doing == "" && b_.Winds) { float u = Mathf.Clamp01((now - b_.WindAt) / b_.WindLong); float cx = b_.X / Unit, cy = -b_.Y * Sin / Unit + LiveMutants.Ground; for (int k = 0; k < 90; k++) { float a = k * 2.399f, d = Mathf.Repeat(Roll(k, 1) - now * (0.5f + 0.5f * u), 1f) * 4.5f + 0.5f; Gore.Bead(F, cx + Mathf.Cos(a) * d, cy + Mathf.Sin(a) * d, k, 77, u, u * u, now); } }
            for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind == "lane" && now < h.SlackAt) Gore.Lane(F, h, now); }
            if (b_.Falling) { float left = b_.Born + FallFrom + FallFor - now, u = Mathf.Clamp01(1f - left / (FallFrom + FallFor)), x = b_.X / Unit, y = -b_.Y * Sin / Unit + LiveMutants.Ground; BossScene.Lay(F, _glow, x, y, 0f, 6.5f - 2f * u, 4.2f - 1.2f * u, 0f, BossScene.Tint(0f, 0f, 0f, 0.10f + 0.6f * u)); for (int k = 0; k < 10; k++) BossScene.Lay(A, _white, x + (Roll(k, 20) - 0.5f) * 2.4f, y + (Roll(k, 30) - 0.5f) * 1.2f, 8f * (1f - Mathf.Repeat(now * (1.1f + 0.5f * Roll(k, 5)) + Roll(k, 9), 1f)), 0.05f, 0.16f, 0f, BossScene.Tint(0.62f, 0.60f, 0.54f, 0.3f + 0.4f * u)); }
            if (now - _sparkAt < 0.03f && _sparkAt <= now) for (int k = 0; k < 9; k++) { int s = (int)(now * 40f) * 11 + k; float a = b_.Yaw + Mathf.PI + (Roll(s, 1) - 0.5f) * 1.3f, d = Roll(s, 2) * 1.1f * _sparkBack, h = Roll(s, 3) * 0.7f * _sparkBack; BossScene.Lay(A, _white, _sparkX + Mathf.Cos(a) * d, _sparkY - Mathf.Sin(a) * d * 0.6f, 0.05f + h * (1f - d * 0.5f), 0.13f, 0.035f, Mathf.Atan2(Mathf.Sin(a) * 0.6f + h, Mathf.Cos(a)) * Mathf.Rad2Deg, BossScene.Tint(1f, 0.80f - 0.35f * d, 0.45f - 0.35f * d, 0.95f)); }
            Smear(b_, g, now); Gore.Draw(now);
        }
        static readonly float[] _tipX = new float[2 * 8], _tipY = new float[2 * 8], _tipZ = new float[2 * 8], _tipT = new float[2 * 8]; static int _tipAt;
        /// <summary>Where a striking saw has just been: a dull streak that is gone in a tenth of a second.</summary>
        static void Smear(Body b, LiveRig g, float now)
        {
            string s = b.Shown_; bool on = s == "!cutr" || s == "!cutl" || s == "!chop" || s == "!pass" || s == "!rake" || s == "fly" && OrderlyRoach.Now.Hole == OrderlyRoach.Swoop; _tipAt = (_tipAt + 1) % 8; for (int k = 0; k < 2; k++) { int i = k * 8 + _tipAt; if (!on || s == "!cutr" && k == 1 || s == "!cutl" && k == 0) { _tipT[i] = -9f; continue; } var q = Under(b, Tip(g, k)); _tipX[i] = q.x; _tipY[i] = q.y; _tipZ[i] = Mathf.Max(0.02f, q.high); _tipT[i] = now; }
            for (int k = 0; k < 2; k++) for (int n = 0; n < 7; n++)
            {
                int i = k * 8 + (_tipAt - n + 8) % 8, j = k * 8 + (_tipAt - n + 7) % 8; float a0 = 1f - (now - _tipT[i]) / 0.15f, a1 = 1f - (now - _tipT[j]) / 0.15f; if (a0 <= 0f || a1 <= 0f) break; float x0 = _tipX[i], y0 = _tipZ[i] - _tipY[i], x1 = _tipX[j], y1 = _tipZ[j] - _tipY[j], dx = x1 - x0, dy = y1 - y0, d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 0.04f || d > 3f) continue; float w0 = 0.05f * a0, w1 = 0.05f * a1, nx = -dy / d, ny = dx / d;
                BossScene.Band(BossScene.Air, _white, x0, y0, nx * w0, ny * w0, x1, y1, nx * w1, ny * w1, 0f, 1f, BossScene.Tint(0.80f, 0.70f, 0.64f, 0.34f * a0), BossScene.Tint(0.70f, 0.42f, 0.38f, 0.34f * a1 * a1));
            }
        }
        /// <summary>A spot behind a wall or in it: nothing is seen of what comes down there.</summary>
        static bool Walled(float x, float y) { var t = TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y)); return t == null || t.Type == TileType.Solid; }
        static void Cut(float x, float y, float now) { Gore.Splash(x, y, 0.35f, 0.6f, now); int s = (int)(x * 13f + y * 57f + now * 3f); if (Roll(s, 1) < 0.35f) LiveElder.Stain(x, y, 0.10f + 0.10f * Roll(s, 2), s); }
        /// <summary>Not in the pool from here on: that one has gone. (Both lists run in the order the shots were born.)</summary>
        static bool Gone(int id, int from) { for (int i = from; i < BulletKit.Count; i++) if (BulletKit.Pool[i].Id == id && !BulletKit.Pool[i].Dead) return false; return true; }
    }
}
