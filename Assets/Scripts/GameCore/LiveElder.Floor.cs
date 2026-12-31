// 2026-12-31 (Yan: "lets finish the fight first, all effects and attacks"): what the Elder's body does to the floor and the air: dust where a hand or foot comes down, cracks and chips where his nails go in, a groove behind a dragging claw, clods
// thrown back by his charge, rock from the wall, spit from his jaws. Plan: plans/LIVE_BOSS_ATTACKS.md, "The Elder's effects". It starts at the real hand, foot or mouth and runs off the pose's clock on every machine, so nothing is sent to a friend.
// The fight's own marks (CombatFxView.Hazards.cs) are the rules and are not touched: dust is the colour of the floor, thin, and gone within a second or so.
// Pure: Move and Mouth leave marks, Bits turns them into drawings; the view (and the harness's films) only draw what Bits gives.
using System.Collections.Generic;
using UnityEngine;
using Model = GameCore.LiveMaw.Model;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveElder
    {
        enum Fx : byte { None, Step, Stab, Slam, Groove, Kick, Rock, Fall, Crack, Spit, Roof, Hop }
        /// <summary>Something his body did at a place (tiles, y down as on the map): how big, how high off the floor, which way (radians, y down), how far it runs.</summary>
        struct Mark { public Fx What; public float X, Y, High, Born, Big, Way, Long; public int Seed; }
        /// <summary>One drawing. Kind: 0 a crack (Index 0-2, Steps of 0.5 tile shown), 1 a puff of dust (soft, round), 2 a stone (Index 4 or 14), 3 a scratch (a dark thin streak, Size long, Wide wide), 4 a drop. X, Y in tiles on the map, High off the floor; Over: drawn over him.</summary>
        public struct Bit { public byte Kind; public int Index, Steps; public float X, Y, High, Size, Wide, Turn, Alpha; public bool Over; }
        const int MarksMax = 64; public const int BitsMax = 220;          // no more than this at once, whatever he does
        static float Roll(int seed, int i) { uint h = (uint)(seed * 73856093 ^ i * 83492791); h ^= h >> 13; h *= 1274126177u; h ^= h >> 16; return (h & 0xffff) / 65535f; }

        static void Leave(Body b, Fx what, float x, float y, float now, float big, float way = 0f, float length = 0f, float high = 0f)
        {
            b.Beat++; b.Marks[b.NextMark] = new Mark { What = what, X = x, Y = y, High = high, Born = now, Big = big, Way = way, Long = length, Seed = b.Beat * 31 + (int)(x * 7f) }; b.NextMark = (b.NextMark + 1) % MarksMax;
        }
        /// <summary>A place given in his own units (x ahead, y to his left) as a place on the map, where he is drawn standing (a little below his tile's middle).</summary>
        static (float x, float y) Spot(Body b, float x, float y, float K) { var q = LiveGaunt.Turned(new P(x * K, y * K, 0f), b.Yaw); return ((b.X + q.x) / Unit, -(b.Y + q.y) * Sin / Unit + LiveMutants.Ground); }
        static float MapWay(Body b) => Mathf.Atan2(-Mathf.Sin(b.Yaw) * Sin, Mathf.Cos(b.Yaw));
        const float Tip = 9f;          // from the wrist to where the nails go in, on the floor

        /// <summary>What the move he is in does between two moments (ms).</summary>
        static void Effects(Body b, Mutant m, float K, string doing, float was, float ms, float now, float gone)
        {
            float way = MapWay(b); bool At_(float t) => was < t && ms >= t; void Put(Fx what, float x, float y, float big, float length = 0f, float high = 0f) { var s = Spot(b, x, y, K); Leave(b, what, s.x, s.y, now, big, way, length, high); }
            var hits = Hits(doing); switch (doing)
            {
                case "combo2": case "combo3": case "combo4":
                    for (int i = 0; i < hits.Length; i++) if (At_(hits[i]))
                    {
                        if (i == 3) { Put(Fx.Slam, 22f, 0f, 1f); Thump(b, "hz_slam_heavy", 0f, 1f); continue; } var a = Blow(i == 0 ? "claw" : i == 1 ? "claw left" : "lunge", 1);
                        if (i != 1) Put(Fx.Stab, a.R.At.x + Tip, a.R.At.y, i == 2 ? 0.85f : 0.75f); if (i != 0) Put(Fx.Stab, a.L.At.x + Tip, a.L.At.y, i == 2 ? 0.85f : 0.75f); Thump(b, "claw", i == 2 ? 0.10f : 0.06f, 0.8f); Sound(b, "hit_dirt", 0.8f, i == 2 ? 0.7f : 0.9f);
                    }
                    else if (i < 3 && ms > hits[i] + Freeze && ms < hits[i] + Freeze + 70f) { var a = b.Now; if (i != 1) Drag(b, 0, a.R.At.x + Tip, a.R.At.y, K, now, 0.5f); if (i != 0) Drag(b, 1, a.L.At.x + Tip, a.L.At.y, K, now, 0.5f); }          // the nails pulled out toward him
                    break;
                case "pound": for (int i = 0; i < hits.Length; i++) if (At_(hits[i])) { Put(Fx.Slam, 22f, 0f, i == 0 ? 0.9f : 1.3f); Sound(b, "hz_slam_heavy", 1f, i == 0 ? 0.95f : 0.85f); } break;
                case "rake":
                    if (At_(430f)) { Put(Fx.Stab, -76f, -30f, 0.35f); Sound(b, "hit_dirt", 0.5f, 1.1f); } if (ms > hits[0] - 60f && ms < hits[0] + 80f) Drag(b, 0, b.Now.R.At.x + Tip * 0.6f, b.Now.R.At.y, K, now, 1f);
                    if (At_(hits[0])) { Put(Fx.Stab, 20f, -30f, 0.8f); Thump(b, "claw", 0.10f, 1f); } if (At_(hits[0] + 75f)) Put(Fx.Kick, 60f, -16f, 1.2f); break;
                case "crouch":
                    if (At_(320f)) { Put(Fx.Step, 52f, -13f, 0.8f); Put(Fx.Step, 52f, 13f, 0.8f); Thump(b, "hz_slam_dull", 0.05f, 0.7f); }
                    for (int n = 0; n < 2; n++) { float s = 490f + n * 230f; if (ms > s && ms < s + 110f) Drag(b, 0, b.Now.R.At.x + Tip, b.Now.R.At.y, K, now, 0.8f); if (At_(s + 90f)) { var q = Spot(b, 24f, -13f, K); Leave(b, Fx.Kick, q.x, q.y, now, 0.7f, way + Mathf.PI); Sound(b, "hit_dirt", 0.6f, 1.1f); } } break;
                case "run":          // a hand or foot comes down: the same moments Gait has them land
                {
                    float p1 = b.Run, p0 = p1 - gone / (StepPx(true) * K); for (int k = 0; k < 4; k++)
                    {
                        float at = k == 0 ? 0.45f : k == 1 ? 0.37f : k == 2 ? 1f : 0.93f, n = Mathf.Floor(p1 - at) - Mathf.Floor(p0 - at); if (n < 1f) continue; bool hand = k < 2; var q = Spot(b, hand ? 84f : 27f, (k % 2 == 0 ? -1f : 1f) * (hand ? 13f : 30f), K);
                        Leave(b, Fx.Kick, q.x, q.y, now, hand ? 0.8f : 1.1f, way + Mathf.PI); Leave(b, Fx.Step, q.x, q.y, now, 1f); if (k % 2 == 1) Thump(b, "hz_slam_dull", 0.05f, hand ? 0.7f : 0.9f);
                    }
                    break;
                }
                case "crash": if (At_(0f) || was <= 0f && ms > 0f && b.Fresh) { Put(Fx.Rock, 78f, 0f, 1.3f, 0f, 1.1f); for (int i = 0; i < 6; i++) Leave(b, Fx.Roof, b.X / Unit + (Roll(b.Beat, i) - 0.5f) * 5f, -b.Y * Sin / Unit + LiveMutants.Ground + (Roll(b.Beat, 9 + i) - 0.5f) * 3f, now + 0.08f * i, 0.8f); Sound(b, "hz_slam_rock", 1f, 0.8f); } if (At_(400f)) { Put(Fx.Fall, 16f, 0f, 0.9f); Thump(b, "hz_slam_dull", 0.08f, 1f); } break;
                case "smash": if (was <= 0f && ms > 0f && b.Fresh) { Put(Fx.Rock, 60f, 0f, 1f, 0f, 0.7f); Sound(b, "hz_slam_rock", 0.9f, 1f); } if (At_(170f)) Put(Fx.Stab, 42f, -34f, 0.6f); break;
                case "press":          // from his hand the floor splits toward every place it is going to burst
                    if (At_(420f)) { Put(Fx.Step, 56f, -12f, 0.9f); Sound(b, "hit_dirt", 0.8f, 0.8f); var q = Spot(b, 58f, -12f, K); for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind != "burrow" || h.TautAt < now) continue; float dx = h.Ax - q.x, dy = h.Ay - q.y, far = Mathf.Sqrt(dx * dx + dy * dy) - h.R * 0.6f; if (far > 0.5f) Leave(b, Fx.Crack, q.x, q.y, now, Mathf.Max(0.3f, h.TautAt - now), Mathf.Atan2(dy, dx), Mathf.Min(far, 12f)); } }
                    if (At_(hits[0])) { Put(Fx.Stab, 58f, -12f, 0.9f); Thump(b, "hz_slam_heavy", 0.12f, 0.9f); } break;
                case "rise": if (was <= 0f && ms > 0f) Put(Fx.Rock, 10f, 0f, 0.8f, 0f, 0.3f); if (At_(700f)) { Put(Fx.Step, 42f, -24f, 0.9f); Put(Fx.Step, 42f, 24f, 0.9f); Sound(b, "hit_dirt", 0.8f, 0.7f); } if (At_(1500f)) Put(Fx.Fall, 0f, 0f, 0.7f); break;
                case "death": if (At_(950f)) { Put(Fx.Fall, 4f, 0f, 0.9f); Thump(b, "hz_slam_dull", 0.12f, 1f); } if (At_(2600f)) { Put(Fx.Fall, 24f, 0f, 1.5f); Thump(b, "hz_slam_heavy", 0.20f, 0.8f); } break;
            }
            if ((doing == "scream" && ms > 480f && ms < 1300f || doing == "roar" && ms > 740f && ms < 2400f) && Mathf.Floor(ms / 70f) > Mathf.Floor(was / 70f)) { float roar = doing == "roar" ? 1f : 0f; Leave(b, Fx.Spit, b.MouthX, b.MouthY, now, 0.8f + 0.4f * roar, b.MouthWay, 0f, b.MouthZ); if (Mathf.Floor(ms / 210f) > Mathf.Floor(was / 210f)) { float a = Roll(b.Beat, 3) * 6.283f, r = 0.8f + 2.4f * Roll(b.Beat, 4); Leave(b, Fx.Hop, b.X / Unit + Mathf.Cos(a) * r, -b.Y * Sin / Unit + LiveMutants.Ground + Mathf.Sin(a) * r * 0.8f, now, 0.7f + 0.3f * roar); if (roar > 0f) Thump(b, null, 0.05f, 0f); } }
        }
        /// <summary>A groove: a point is left wherever the claw has gone a little farther.</summary>
        static void Drag(Body b, int k, float x, float y, float K, float now, float big)
        {
            var s = Spot(b, x, y, K); float dx = s.x - b.DragX[k], dy = s.y - b.DragY[k], far = Mathf.Sqrt(dx * dx + dy * dy); bool fresh = now - b.DragAt[k] > 0.1f; if (!fresh && far < 0.10f) return; if (!fresh && far < 2.5f) Leave(b, Fx.Groove, b.DragX[k], b.DragY[k], now, big, Mathf.Atan2(dy, dx), far + 0.05f); b.DragX[k] = s.x; b.DragY[k] = s.y; b.DragAt[k] = now;
        }

        // ---- what is heard and felt: said once per moment, played by the view on this machine alone ----
        public struct Noise { public string Sound; public float X, Y, Loud, Pitch, Shake; }
        static readonly List<Noise> Said = new List<Noise>(16);
        static void Sound(Body b, string name, float loud, float pitch) { if (Said.Count < 16) Said.Add(new Noise { Sound = name, X = b.X / Unit, Y = -b.Y * Sin / Unit, Loud = loud, Pitch = pitch }); }
        static void Thump(Body b, string name, float shake, float loud) { if (Said.Count < 16) Said.Add(new Noise { Sound = name, X = b.X / Unit, Y = -b.Y * Sin / Unit, Loud = loud, Pitch = 0.9f, Shake = shake }); }
        /// <summary>Takes what there is to hear and feel since the last time.</summary>
        public static void Hear(List<Noise> into) { into.Clear(); into.AddRange(Said); Said.Clear(); }

        /// <summary>In his last phase he drools, and now and then dust comes down from the roof.</summary>
        static void Rage(Body b, float was, float now)
        {
            if (b.Rage < 0.5f) return; if (Mathf.Floor(now / 0.45f) > Mathf.Floor(was / 0.45f) && Roll((int)(now / 0.45f), 1) > 0.35f) Leave(b, Fx.Spit, b.MouthX, b.MouthY, now, 0.25f, b.MouthWay, 1f, b.MouthZ);
            if (Mathf.Floor(now / 1.7f) > Mathf.Floor(was / 1.7f) && Roll((int)(now / 1.7f), 2) > 0.45f) { int s = (int)(now / 1.7f); Leave(b, Fx.Roof, b.X / Unit + (Roll(s, 3) - 0.5f) * 9f, -b.Y * Sin / Unit + LiveMutants.Ground + (Roll(s, 4) - 0.5f) * 6f, now, 1f); }
        }
        /// <summary>Where his mouth is, from the pose just made.</summary>
        static void Mouth(Body b, Model m)
        {
            var tip = Turns[2] * new P(19f * m.K * 1.3f, 0f, -4f * m.K) + To[2]; var q = LiveGaunt.Turned(tip, b.Yaw); b.MouthX = (b.X + q.x) / Unit; b.MouthY = -(b.Y + q.y) * Sin / Unit + LiveMutants.Ground; b.MouthZ = Mathf.Max(0.05f, q.z * Mathf.Sqrt(1f - Sin * Sin) / Unit); var d = LiveGaunt.Turned(Turns[2] * new P(1f, 0f, 0f), b.Yaw); b.MouthWay = Mathf.Atan2(-d.y * Sin, d.x); b.MouthUp = d.z;
        }

        /// <summary>Everything his marks show at `now`, for one Elder. Clears `into` first.</summary>
        public static void Bits(Mutant m, float now, List<Bit> into)
        {
            into.Clear(); if (!Bodies.TryGetValue(m, out var b)) return; for (int i = 0; i < MarksMax && into.Count < BitsMax; i++) { var q = b.Marks[(b.NextMark + MarksMax - 1 - i) % MarksMax]; if (q.What != Fx.None && now >= q.Born) Show(q, now - q.Born, into); }          // the newest first: what does not fit is old
        }
        static void Add(List<Bit> into, byte kind, int index, float x, float y, float high, float size, float turn, float alpha, bool over = false, float wide = 0f, int steps = 0) { if (alpha > 0.01f && into.Count < BitsMax) into.Add(new Bit { Kind = kind, Index = index, X = x, Y = y, High = high, Size = size, Turn = turn, Alpha = alpha, Over = over, Wide = wide, Steps = steps }); }
        /// <summary>A puff: it swells fast, drifts, thins out.</summary>
        static void Puff(List<Bit> into, float x, float y, float high, float size, float t, float life, float alpha, float vx, float vy, float rise, bool over = false) { life *= 1.25f; float u = t / life; if (u >= 1f || u < 0f) return; float go = 1f - Mathf.Exp(-3.5f * u); Add(into, 1, 0, x + vx * go, y + vy * go, high + rise * go, size * (0.45f + 0.75f * go), 0f, 1.7f * alpha * Mathf.Clamp01(u * 12f) * (1f - u) * (1f - 0.6f * u), over); }
        /// <summary>A stone: thrown up, it falls, bounces once, lies there and fades.</summary>
        static void Stone(List<Bit> into, int seed, int i, float x, float y, float high, float t, float way, float fan, float speed, float up, float size, float lies)
        {
            float a = way + (Roll(seed, i) - 0.5f) * fan, v = speed * (0.5f + 0.8f * Roll(seed, i + 40)), u = up * (0.6f + 0.7f * Roll(seed, i + 80)), air = (u + Mathf.Sqrt(u * u + 18f * high)) / 9f, f = Mathf.Min(t, air), z = high + u * f - 4.5f * f * f; float hop = t - air, dx = v * f; if (hop > 0f) { float u2 = u * 0.25f, air2 = 2f * u2 / 9f, f2 = Mathf.Min(hop, air2); z = u2 * f2 - 4.5f * f2 * f2; dx += v * 0.35f * f2; }
            Add(into, 2, i % 2 == 0 ? 4 : 14, x + Mathf.Cos(a) * dx, y + Mathf.Sin(a) * dx * 0.8f, Mathf.Max(0f, z), size * (0.6f + 0.7f * Roll(seed, i + 120)), 400f * (Roll(seed, i + 160) - 0.5f) * Mathf.Min(t, air), Mathf.Clamp01((air + lies - t) / 0.5f), z > 0.15f);
        }
        static void Show(Mark q, float t, List<Bit> into)
        {
            float R(int i) => Roll(q.Seed, i); float big = q.Big; switch (q.What)
            {
                case Fx.Step: for (int i = 0; i < 3; i++) { float a = R(i) * 6.283f; Puff(into, q.X, q.Y, 0.02f, 0.42f * big, t, 0.55f + 0.2f * R(i + 9), 0.34f, Mathf.Cos(a) * 0.32f * big, Mathf.Sin(a) * 0.18f * big, 0.10f); } break;
                case Fx.Stab:
                {
                    float grow = LiveGaunt.Ease(t / 0.09f), fade = Mathf.Clamp01((3.2f - t) / 0.9f); for (int i = 0; i < 5; i++) Add(into, 0, (q.Seed + i) % 3 < 0 ? 0 : (q.Seed + i) % 3, q.X, q.Y, 0f, big * 0.42f * grow, q.Way * Mathf.Rad2Deg + 36f + i * 72f + 44f * (R(i + 4) - 0.5f), 0.85f * fade, false, 0f, 3 + (int)(R(i + 8) * 3.99f));
                    for (int i = 0; i < 5; i++) { float a = q.Way + (R(i + 20) - 0.5f) * 4.5f; Puff(into, q.X, q.Y, 0.05f, 0.62f * big, t, 0.6f + 0.35f * R(i + 30), 0.46f, Mathf.Cos(a) * 0.6f * big, Mathf.Sin(a) * 0.36f * big, 0.28f * big, i < 2); } for (int i = 0; i < 6; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, q.Way, 4.6f, 1.5f * big, 2.6f * big, 0.30f, 1.8f); break;
                }
                case Fx.Slam:
                {
                    float grow = LiveGaunt.Ease(t / 0.12f), fade = Mathf.Clamp01((4.4f - t) / 1.1f); for (int i = 0; i < 8; i++) Add(into, 0, (int)(R(i + 60) * 2.99f), q.X + Mathf.Cos(i * 0.785f) * 0.12f, q.Y + Mathf.Sin(i * 0.785f) * 0.08f, 0f, big * (0.34f + 0.12f * R(i)) * grow, i * 45f + 34f * (R(i + 7) - 0.5f), 0.8f * fade, false, 0f, 5 + (int)(R(i + 14) * 4.99f));
                    for (int i = 0; i < 18; i++) { float a = i * 0.349f + 0.2f * R(i + 20), far = (1.9f + 0.9f * R(i + 40)) * big; Puff(into, q.X + Mathf.Cos(a) * 0.3f, q.Y + Mathf.Sin(a) * 0.2f, 0.05f, 0.85f * big, t, 0.75f + 0.35f * R(i + 60), 0.42f, Mathf.Cos(a) * far, Mathf.Sin(a) * far * 0.8f, 0.18f); }          // a wall of dust runs outward
                    for (int i = 0; i < 4; i++) Puff(into, q.X + (R(i + 90) - 0.5f) * 0.6f, q.Y, 0.1f, 0.9f * big, t, 0.9f, 0.40f, (R(i + 94) - 0.5f) * 0.8f, 0f, 0.8f * big, true); for (int i = 0; i < 14; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, 0f, 6.283f, 2.6f * big, 3.6f, 0.38f, 2.4f); break;
                }
                case Fx.Groove: for (int i = -1; i <= 1; i++) { float s = i * 0.10f * q.Big; Add(into, 3, 0, q.X - Mathf.Sin(q.Way) * s, q.Y + Mathf.Cos(q.Way) * s, 0f, q.Long, q.Way * Mathf.Rad2Deg, 0.75f * Mathf.Clamp01((3f - t) / 0.9f), false, 0.055f * (1f - 0.25f * i * i)); } Puff(into, q.X, q.Y, 0.03f, 0.5f * big, t, 0.5f, 0.32f, Mathf.Cos(q.Way) * 0.3f, Mathf.Sin(q.Way) * 0.2f, 0.16f); break;
                case Fx.Kick: for (int i = 0; i < 4; i++) { float a = q.Way + (R(i) - 0.5f) * 1.1f; Puff(into, q.X, q.Y, 0.04f, 0.6f * big, t, 0.55f + 0.3f * R(i + 5), 0.40f, Mathf.Cos(a) * 1.1f * big, Mathf.Sin(a) * 0.8f * big, 0.30f); } for (int i = 0; i < 4; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, q.Way, 1.3f, 2.6f * big, 2.2f, 0.26f, 1.0f); break;
                case Fx.Rock: for (int i = 0; i < 9; i++) { float a = R(i) * 6.283f; Puff(into, q.X, q.Y, q.High, 0.9f * big, t, 0.8f + 0.5f * R(i + 10), 0.45f, Mathf.Cos(a) * 0.9f * big, Mathf.Sin(a) * 0.5f, 0.5f * Mathf.Sin(a), i < 5); } for (int i = 0; i < 16; i++) Stone(into, q.Seed, i, q.X, q.Y, q.High, t, q.Way + Mathf.PI, 3.8f, 1.9f * big, 1.8f, 0.46f * big, 2.6f); break;
                case Fx.Fall: for (int i = 0; i < 12; i++) { float a = i * 0.524f + 0.3f * R(i); Puff(into, q.X + Mathf.Cos(a) * 0.5f * big, q.Y + Mathf.Sin(a) * 0.3f * big, 0.03f, 0.8f * big, t, 1.0f + 0.5f * R(i + 20), 0.36f, Mathf.Cos(a) * 0.9f * big, Mathf.Sin(a) * 0.6f * big, 0.14f); } for (int i = 0; i < 5; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, 0f, 6.283f, 1.2f, 1.6f, 0.26f, 1.6f); break;
                case Fx.Crack:          // Big: how long it takes to get there
                {
                    float far = q.Long * Mathf.Clamp01(t / q.Big), fade = Mathf.Clamp01((q.Big + 1.8f - t) / 0.8f); for (int k = 0; k * 2.1f < far; k++) { float left = Mathf.Min(2.1f, far - k * 2.1f), wob = (R(k) - 0.5f) * 0.30f; Add(into, 0, (int)(R(k + 5) * 2.99f), q.X + Mathf.Cos(q.Way) * k * 2.1f - Mathf.Sin(q.Way) * wob, q.Y + Mathf.Sin(q.Way) * k * 2.1f + Mathf.Cos(q.Way) * wob, 0f, 0.6f, q.Way * Mathf.Rad2Deg, 0.95f * fade, false, 0f, Mathf.Max(1, Mathf.RoundToInt(left / 0.3f))); }
                    if (t < q.Big) for (int i = 0; i < 2; i++) { float hop = Mathf.Abs(Mathf.Sin(t * 14f + i * 1.7f)) * 0.16f; Add(into, 2, 4 + 10 * i, q.X + Mathf.Cos(q.Way) * far + (i - 0.5f) * 0.25f, q.Y + Mathf.Sin(q.Way) * far, hop, 0.24f, t * 300f, 0.9f); } break;
                }
                case Fx.Spit:          // Long 1: a drop that only falls
                    if (q.Long > 0f) { float z = q.High - 4.5f * t * t; if (z > 0f) Add(into, 4, 0, q.X, q.Y, z, 0.16f, 90f, 0.6f, true, 0.045f); break; }
                    for (int i = 0; i < 3; i++) { float a = q.Way + (R(i) - 0.5f) * 0.7f, v = (2.6f + 2.4f * R(i + 5)) * big, u = 0.6f + 1.4f * R(i + 9), z = q.High + u * t - 4.5f * t * t; if (z > 0f) Add(into, 4, 0, q.X + Mathf.Cos(a) * v * t, q.Y + Mathf.Sin(a) * v * t * 0.7f, z, 0.13f + 0.08f * R(i + 12), a * Mathf.Rad2Deg, 0.55f * Mathf.Clamp01((0.6f - t) / 0.25f), true, 0.045f); }
                    Puff(into, q.X, q.Y, q.High, 0.5f * big, t, 0.45f, 0.16f, Mathf.Cos(q.Way) * 1.1f * big, Mathf.Sin(q.Way) * 0.8f * big, 0.05f, true); break;
                case Fx.Roof: { float drop = Mathf.Max(0f, 3.4f - 2.2f * t * (1f + t)); for (int i = 0; i < 4; i++) Add(into, 1, 0, q.X + (R(i) - 0.5f) * 0.18f, q.Y, drop + 0.35f * i, 0.20f + 0.05f * i, 0f, drop > 0f ? 0.30f * Mathf.Clamp01(t * 5f) : 0f, true); float land = 0.87f; if (t > land) { Puff(into, q.X, q.Y, 0.05f, 0.7f * big, t - land, 0.9f, 0.30f, 0.15f, 0f, 0.1f); Stone(into, q.Seed, 1, q.X, q.Y, 0f, t - land, 0f, 6.283f, 0.5f, 0.8f, 0.24f, 1.6f); } break; }
                case Fx.Hop: for (int i = 0; i < 3; i++) { float z = 0.22f * big * Mathf.Abs(Mathf.Sin(t * 13f + i * 1.3f)) * Mathf.Clamp01((0.5f - t) / 0.3f); Add(into, 2, 4 + 10 * (i % 2), q.X + (R(i) - 0.5f) * 0.5f, q.Y + (R(i + 3) - 0.5f) * 0.3f, z, 0.24f + 0.12f * R(i + 6), 60f * R(i + 9), 0.95f * Mathf.Clamp01((1.4f - t) / 0.5f) * Mathf.Clamp01(t * 8f)); } break;
            }
        }
    }
}
