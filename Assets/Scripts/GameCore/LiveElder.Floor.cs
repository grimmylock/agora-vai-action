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
        /// <summary>One drawing. Kind: 1 a puff of dust (soft, round), 2 a thing that flies (Index: which of the pieces, Piece*), 4 a drop, 5 a bone spike (Index 0-3; Wide: how far it is out of the ground, 1 all of it). X, Y in tiles on the map, High off the floor; Over: drawn over him.</summary>
        public struct Bit { public byte Kind; public int Index; public float X, Y, High, Size, Wide, Turn, Alpha; public bool Over; }
        const int MarksMax = 64; public const int BitsMax = 360;          // no more than this at once, whatever he does
        internal static float Roll(int seed, int i) { uint h = (uint)(seed * 73856093 ^ i * 83492791); h ^= h >> 13; h *= 1274126177u; h ^= h >> 16; return (h & 0xffff) / 65535f; }

        static void Leave(Body b, Fx what, float x, float y, float now, float big, float way = 0f, float length = 0f, float high = 0f)
        {
            if (what == Fx.Stab && big > 0.5f) { var g = Open(Dig.Gouge, x, y, now); g.Way = way; g.Wide = 0.75f + 0.25f * big; } else if (what == Fx.Slam) { var g = Open(Dig.Crater, x, y, now); g.R = 0.80f * Mathf.Min(1.15f, big); Lie(g); } else if (what == Fx.Crack) { var g = Open(Dig.Run, x, y, now); g.Way = way; g.Long = length; g.Sweep = big * 0.85f; Lie(g); }          // what lies on the floor afterwards is broken ground (LiveElder.Ground.cs)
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
            into.Clear(); if (!Bodies.TryGetValue(m, out var b)) return; for (int i = 0; i < MarksMax && into.Count < BitsMax; i++) { var q = b.Marks[(b.NextMark + MarksMax - 1 - i) % MarksMax]; if (q.What != Fx.None && now >= q.Born) Show(q, now - q.Born, into); } Thrown(now, into);          // the newest first: what does not fit is old
        }
        static void Add(List<Bit> into, byte kind, int index, float x, float y, float high, float size, float turn, float alpha, bool over = false, float wide = 0f) { if (alpha > 0.01f && into.Count < BitsMax) into.Add(new Bit { Kind = kind, Index = index, X = x, Y = y, High = high, Size = size, Turn = turn, Alpha = alpha, Over = over, Wide = wide }); }
        /// <summary>A puff: it swells fast, drifts, thins out.</summary>
        static void Puff(List<Bit> into, float x, float y, float high, float size, float t, float life, float alpha, float vx, float vy, float rise, bool over = false) { life *= 1.25f; float u = t / life; if (u >= 1f || u < 0f) return; float go = 1f - Mathf.Exp(-3.5f * u); Add(into, 1, 0, x + vx * go, y + vy * go, high + rise * go, size * (0.45f + 0.75f * go), 0f, 1.7f * alpha * Mathf.Clamp01(u * 12f) * (1f - u) * (1f - 0.6f * u), over); }
        /// <summary>A stone: thrown up, it falls, bounces once, lies there and fades.</summary>
        static void Stone(List<Bit> into, int seed, int i, float x, float y, float high, float t, float way, float fan, float speed, float up, float size, float lies, int[] kind)
        {
            float a = way + (Roll(seed, i) - 0.5f) * fan, v = speed * (0.5f + 0.8f * Roll(seed, i + 40)), u = up * (0.6f + 0.7f * Roll(seed, i + 80)), air = (u + Mathf.Sqrt(u * u + 18f * high)) / 9f, f = Mathf.Min(t, air), z = high + u * f - 4.5f * f * f; float hop = t - air, dx = v * f; if (hop > 0f) { float u2 = u * 0.25f, air2 = 2f * u2 / 9f, f2 = Mathf.Min(hop, air2); z = u2 * f2 - 4.5f * f2 * f2; dx += v * 0.35f * f2; }
            Add(into, 2, kind[(int)(Roll(seed, i + 200) * (kind.Length - 0.01f))], x + Mathf.Cos(a) * dx, y + Mathf.Sin(a) * dx * 0.8f, Mathf.Max(0f, z), size * 2f * (0.6f + 0.7f * Roll(seed, i + 120)), 400f * (Roll(seed, i + 160) - 0.5f) * Mathf.Min(t, air), Mathf.Clamp01((air + lies - t) / 0.5f), z > 0.15f);
        }
        // the flying pieces, by their place in Models/live_elder_fx_places.txt: 0-3 spikes, 4-7 rocks, 8-10 clods of earth, 11-13 chips of bone
        static readonly int[] Earth = { 8, 9, 10, 9, 10 }, Rubble = { 4, 5, 7, 7, 8, 9 }, Bones = { 9, 10, 11, 12, 13 };
        /// <summary>What the breaking ground throws up: the spikes of the rake and the bursts, the wall of dust that runs out with a wave, earth and stones.</summary>
        static void Thrown(float now, List<Bit> into)
        {
            for (int i = 0; i < BreaksMax && into.Count < BitsMax; i++)
            {
                var b = Breaks[i]; if (b == null || !b.Used) continue; float a = now - b.Blow; if (a > 3.5f) continue; float R(int k) => Roll(b.Seed + 7, k); switch (b.Kind)
                {
                    case Dig.Split:
                    {
                        float dx = Mathf.Cos(b.Way), dy = Mathf.Sin(b.Way), front = (now - b.Born) / 0.34f * b.Long; if (front > 0f && front < b.Long + 1.4f) for (int k = 0; k < 4; k++) { float d = front - k * 0.35f; if (d > 0f && d < b.Long) Puff(into, b.X + dx * d, b.Y + dy * d, 0.05f, 0.75f, 0.10f + 0.05f * k, 0.45f, 0.26f, 0f, 0f, 0.1f); }
                        for (int k = 0; k * 0.66f + 0.4f < b.Long - 0.3f; k++)
                        {
                            float d = k * 0.66f + 0.4f, age = a - b.Sweep * d / b.Long; if (age < 0f || age > 2.2f) continue; float off = k % 2 == 0 ? 0.16f : -0.16f, x = b.X + dx * d - dy * off, y = b.Y + dy * d + dx * off; Spike(into, b.Seed + k * 3, x, y, age, 0.55f + 0.25f * R(k + 20), 0.62f + 0.30f * R(k)); Puff(into, x, y, 0.1f, 0.62f, age, 0.65f, 0.34f, 0f, 0f, 0.35f); if (k % 2 == 0) for (int j = 0; j < 2; j++) Stone(into, b.Seed + k * 9, j, x, y, 0f, age, 0f, 6.283f, 1.5f, 2.6f, 0.28f, 0.8f, Bones);
                        }
                        break;
                    }
                    case Dig.Bulge: if (a < 0f) break;
                        if (!b.Rocks) for (int k = 0; k < 6; k++) { float w = k * 1.047f + R(k), r = k == 0 ? 0f : 0.55f + 0.2f * R(k + 9); Spike(into, b.Seed + k, b.X + Mathf.Cos(w) * r, b.Y + Mathf.Sin(w) * r * 0.75f, a - 0.02f * k, 0.55f + 0.2f * R(k + 30), k == 0 ? 1.05f : 0.60f + 0.25f * R(k + 40)); }
                        for (int k = 0; k < 7; k++) { float w = k * 0.9f; Puff(into, b.X + Mathf.Cos(w) * 0.4f, b.Y + Mathf.Sin(w) * 0.3f, 0.1f, 0.95f, a, 0.9f, 0.40f, Mathf.Cos(w) * 0.9f, Mathf.Sin(w) * 0.6f, 0.35f, k < 3); } for (int k = 0; k < (b.Rocks ? 18 : 9); k++) Stone(into, b.Seed, k, b.X, b.Y, b.Rocks ? 0.4f : 0f, a, 0f, 6.283f, b.Rocks ? 2.6f : 1.7f, 3.2f, b.Rocks ? 0.55f : 0.32f, 1.8f, b.Rocks ? Rubble : Bones); break;
                    case Dig.Disc: case Dig.Ring:
                    {
                        if (b.Kind == Dig.Disc && b.R < 3f || a < 0f) break; float lo = b.Kind == Dig.Ring ? b.R : 0.5f, hi = b.Kind == Dig.Ring ? b.R2 : b.R, go = 1f - Mathf.Exp(-a / 0.11f); int n = b.Kind == Dig.Ring ? 34 : 20; if (a < 1.4f) for (int k = 0; k < n; k++) { float w = (k + 0.4f * R(k)) / n * 6.283f, r = (lo + (hi - lo) * go) * (1f + 0.05f * R(k + 40)), u = a / 1.4f; Add(into, 1, 0, b.X + Mathf.Cos(w) * r, b.Y + Mathf.Sin(w) * r, 0.1f + 0.25f * a, 0.9f + 0.6f * u, 0f, 0.42f * (1f - u) * (1f - 0.5f * u)); }
                        for (int k = 0; k < n; k++) { float w = (k + R(k + 60)) / n * 6.283f, r = lo + (hi - lo) * (0.35f + 0.6f * R(k + 90)), age = a - WaveTime * (r - lo) / Mathf.Max(0.1f, hi - lo); if (age >= 0f) Stone(into, b.Seed + k, 0, b.X + Mathf.Cos(w) * r, b.Y + Mathf.Sin(w) * r, 0f, age, w, 0.8f, 0.9f, 3.0f, 0.36f, 1.4f, Rubble); } break;
                    }
                    case Dig.Trail: { float dx = Mathf.Cos(b.Way), dy = Mathf.Sin(b.Way), front = b.Sweep > 0f ? a / b.Sweep * b.Long : 0f; if (a > 0f && front < b.Long + 2f) for (int k = 0; k < 6; k++) { float d = front - 0.6f - k * 0.5f; if (d > 0f && d < b.Long) Puff(into, b.X + dx * d, b.Y + dy * d, 0.1f, 0.9f, 0.06f + 0.05f * k, 0.6f, 0.36f, -dx * 0.4f, -dy * 0.4f, 0.25f); } break; }
                }
            }
        }
        /// <summary>A bone spike: out in a blink, a little too far, it stands, and sinks back.</summary>
        static void Spike(List<Bit> into, int seed, float x, float y, float age, float stands, float size) { if (age < 0f) return; float up = Mathf.Min(1f, age / 0.06f) + (age > 0.06f ? 0.16f * Mathf.Exp(-(age - 0.06f) / 0.05f) : 0f); up *= 1f - Ramp((age - stands) / 0.28f); if (up > 0.04f) Add(into, 5, seed & 3, x, y, 0f, size, 10f * (Roll(seed, 5) - 0.5f), 1f, false, up); }
        static void Show(Mark q, float t, List<Bit> into)
        {
            float R(int i) => Roll(q.Seed, i); float big = q.Big; switch (q.What)
            {
                case Fx.Step: for (int i = 0; i < 3; i++) { float a = R(i) * 6.283f; Puff(into, q.X, q.Y, 0.02f, 0.42f * big, t, 0.55f + 0.2f * R(i + 9), 0.34f, Mathf.Cos(a) * 0.32f * big, Mathf.Sin(a) * 0.18f * big, 0.10f); } break;
                case Fx.Stab: for (int i = 0; i < 5; i++) { float a = q.Way + (R(i + 20) - 0.5f) * 4.5f; Puff(into, q.X, q.Y, 0.05f, 0.62f * big, t, 0.6f + 0.35f * R(i + 30), 0.46f, Mathf.Cos(a) * 0.6f * big, Mathf.Sin(a) * 0.36f * big, 0.28f * big, i < 2); } for (int i = 0; i < 9; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, q.Way + Mathf.PI, 3.2f, 1.7f * big, 2.8f * big, 0.30f, 1.8f, Earth); break;          // thrown toward him, the way the nails go
                case Fx.Slam: for (int i = 0; i < 5; i++) Puff(into, q.X + (R(i + 90) - 0.5f) * 0.8f, q.Y, 0.1f, 1.0f * big, t, 1.0f, 0.42f, (R(i + 94) - 0.5f) * 1.2f, 0f, 0.8f * big, true); for (int i = 0; i < 14; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, 0f, 6.283f, 2.6f * big, 3.8f, 0.40f, 2.4f, Rubble); break;
                case Fx.Groove: Puff(into, q.X, q.Y, 0.03f, 0.5f * big, t, 0.5f, 0.32f, Mathf.Cos(q.Way) * 0.3f, Mathf.Sin(q.Way) * 0.2f, 0.16f); break;
                case Fx.Kick: for (int i = 0; i < 4; i++) { float a = q.Way + (R(i) - 0.5f) * 1.1f; Puff(into, q.X, q.Y, 0.04f, 0.6f * big, t, 0.55f + 0.3f * R(i + 5), 0.40f, Mathf.Cos(a) * 1.1f * big, Mathf.Sin(a) * 0.8f * big, 0.30f); } for (int i = 0; i < 4; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, q.Way, 1.3f, 2.6f * big, 2.2f, 0.26f, 1.0f, Earth); break;
                case Fx.Rock: for (int i = 0; i < 9; i++) { float a = R(i) * 6.283f; Puff(into, q.X, q.Y, q.High, 0.9f * big, t, 0.8f + 0.5f * R(i + 10), 0.45f, Mathf.Cos(a) * 0.9f * big, Mathf.Sin(a) * 0.5f, 0.5f * Mathf.Sin(a), i < 5); } for (int i = 0; i < 16; i++) Stone(into, q.Seed, i, q.X, q.Y, q.High, t, q.Way + Mathf.PI, 3.8f, 1.9f * big, 1.8f, 0.46f * big, 2.6f, Rubble); break;
                case Fx.Fall: for (int i = 0; i < 12; i++) { float a = i * 0.524f + 0.3f * R(i); Puff(into, q.X + Mathf.Cos(a) * 0.5f * big, q.Y + Mathf.Sin(a) * 0.3f * big, 0.03f, 0.8f * big, t, 1.0f + 0.5f * R(i + 20), 0.36f, Mathf.Cos(a) * 0.9f * big, Mathf.Sin(a) * 0.6f * big, 0.14f); } for (int i = 0; i < 5; i++) Stone(into, q.Seed, i, q.X, q.Y, 0f, t, 0f, 6.283f, 1.2f, 1.6f, 0.26f, 1.6f, Earth); break;
                case Fx.Crack: if (t < q.Big) { float far = q.Long * Mathf.Clamp01(t / q.Big / 0.85f); for (int i = 0; i < 2; i++) { float hop = Mathf.Abs(Mathf.Sin(t * 14f + i * 1.7f)) * 0.16f; Add(into, 2, 9 + i, q.X + Mathf.Cos(q.Way) * far + (i - 0.5f) * 0.25f, q.Y + Mathf.Sin(q.Way) * far, hop, 0.5f, t * 300f, 0.9f); } Puff(into, q.X + Mathf.Cos(q.Way) * far, q.Y + Mathf.Sin(q.Way) * far, 0.05f, 0.6f, 0.12f, 0.5f, 0.3f, 0f, 0f, 0.1f); } break;          // Big: how long it takes to get there
                case Fx.Spit:          // Long 1: a drop that only falls
                    if (q.Long > 0f) { float z = q.High - 4.5f * t * t; if (z > 0f) Add(into, 4, 0, q.X, q.Y, z, 0.16f, 90f, 0.6f, true, 0.045f); break; }
                    for (int i = 0; i < 3; i++) { float a = q.Way + (R(i) - 0.5f) * 0.7f, v = (2.6f + 2.4f * R(i + 5)) * big, u = 0.6f + 1.4f * R(i + 9), z = q.High + u * t - 4.5f * t * t; if (z > 0f) Add(into, 4, 0, q.X + Mathf.Cos(a) * v * t, q.Y + Mathf.Sin(a) * v * t * 0.7f, z, 0.13f + 0.08f * R(i + 12), a * Mathf.Rad2Deg, 0.55f * Mathf.Clamp01((0.6f - t) / 0.25f), true, 0.045f); }
                    Puff(into, q.X, q.Y, q.High, 0.5f * big, t, 0.45f, 0.16f, Mathf.Cos(q.Way) * 1.1f * big, Mathf.Sin(q.Way) * 0.8f * big, 0.05f, true); break;
                case Fx.Roof: { float drop = Mathf.Max(0f, 3.4f - 2.2f * t * (1f + t)); for (int i = 0; i < 4; i++) Add(into, 1, 0, q.X + (R(i) - 0.5f) * 0.18f, q.Y, drop + 0.35f * i, 0.20f + 0.05f * i, 0f, drop > 0f ? 0.30f * Mathf.Clamp01(t * 5f) : 0f, true); float land = 0.87f; if (t > land) { Puff(into, q.X, q.Y, 0.05f, 0.7f * big, t - land, 0.9f, 0.30f, 0.15f, 0f, 0.1f); Stone(into, q.Seed, 1, q.X, q.Y, 0f, t - land, 0f, 6.283f, 0.5f, 0.8f, 0.24f, 1.6f, Earth); } break; }
                case Fx.Hop: for (int i = 0; i < 3; i++) { float z = 0.22f * big * Mathf.Abs(Mathf.Sin(t * 13f + i * 1.3f)) * Mathf.Clamp01((0.5f - t) / 0.3f); Add(into, 2, 7 + i, q.X + (R(i) - 0.5f) * 0.5f, q.Y + (R(i + 3) - 0.5f) * 0.3f, z, 0.55f + 0.2f * R(i + 6), 60f * R(i + 9), 0.95f * Mathf.Clamp01((1.4f - t) / 0.5f) * Mathf.Clamp01(t * 8f)); } break;
            }
        }
    }
}
