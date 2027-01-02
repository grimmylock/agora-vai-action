// 2027-01-02 (Yan: "move onto the mind weaver boss, build model, color it and create the fight based on the current one"): the Mind Weaver as a model (ArtSource/mutants3d/weaver, after his six frames), posed every frame. Her rules are WeaverBoss.cs; this is the body, LiveWeaver.Silk.cs her threads, LiveWeaver.Hits.cs where she is hit.
// What she does is read from what every machine has: the threads (kind, when they bite, when they fall slack), which hand she throws with, the phase, how far she is gone. Her hands do the work: they wind up, throw, draw a net together, pluck the loom, close a fist on a snare, reel in the hook, lead the dead on their strings; between attacks they never stop weaving.
// Body space: 32 a tile, x where she looks, y to her left, z up from the floor under her; a hand is sent to a place and the arm bends after it.
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveWeaver
    {
        /// <summary>The live Weaver instead of the sprite (the Testing Ground switches it); the host's rides to a friend with her block (NetWorld.WriteWeaver).</summary>
        public static bool On; const float Unit = 32f, Sin = 0.5f, Cos = 0.8660254f;
        static LiveRig _head, _torso, _armR, _armL, _tail; static bool _tried; internal static readonly List<LiveSpecimen.Piece> Pieces = new List<LiveSpecimen.Piece>(6);
        sealed class Part { public LiveRig G; public readonly UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public P[] V, N; public M[] T; public P[] To; public PicHits Hit; public float Near; public Part(LiveRig g) { G = g; V = new P[g.Of.V.Length]; N = new P[V.Length]; T = new M[g.J.Length]; To = new P[g.J.Length]; Hit = new PicHits(V.Length); } }
        static Part[] _p; const int Tail = 0, Torso = 1, Head = 2, ArmR = 3, ArmL = 4; static readonly int[] _order = { 0, 1, 2, 3, 4 };
        /// <summary>A hand: where, which way the fingers point, which way the palm looks, how far they are bent and spread, how busy.</summary>
        struct Hand { public P At, F, N; public float Curl, Spread, Work; }
        struct Pose { public Hand R, L; public float Lean, Roll, Twist, Pitch, Turn, Tilt, Jaw, Flare, Lift, Sway; }
        static Pose _now; static float _frameAt = -9f, _yaw = -1.5708f, _x, _y, _vx, _vy, _life, _phaseAt = -9f, _seenAt; static int _phase; static bool _known; static Mutant _of; static string _zone; static WeaverBoss.Thread _act; static string _does = "weaves"; static bool _corpse; static readonly Splashes Bits = new Splashes("psy");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Boot() { _p = null; _tried = false; Forget(); }
        public static void Forget() { Pieces.Clear(); _known = false; _of = null; _corpse = false; _frameAt = -9f; _phase = 0; _phaseAt = -9f; _zone = null; _act = null; Bits.Clear(); Seen.Clear(); _now = default; }
        static bool Load() { if (_tried) return _p != null; _tried = true; _head = LiveRig.Load("weaver_head"); _torso = LiveRig.Load("weaver_torso"); _armR = LiveRig.Load("weaver_arm_l"); _armL = LiveRig.Load("weaver_arm_r"); _tail = LiveRig.Load("weaver_tail"); if (_head == null || _torso == null || _armR == null || _armL == null || _tail == null) return false; _p = new[] { new Part(_tail), new Part(_torso), new Part(_head), new Part(_armR), new Part(_armL) }; return true; }
        public static bool Owns => On && _known && Time.time - _frameAt < 0.3f; static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t); static float Ease(float t) => LiveGaunt.Ease(t); static float Roll(int a, int b) => LiveElder.Roll(a, b);

        internal static void Frame(float now)
        {
            if (_frameAt == now) return; var f = WeaverBoss.Current; bool here = f != null && !f.Gone; if (_zone != null && _zone != TerrainMap.ZoneId || !On || !Rt.On || !here && !_corpse || !Load()) { if (_known || _corpse) Forget(); return; } _zone = TerrainMap.ZoneId; float dt = now - _frameAt; if (dt < 0f || dt > 0.4f) dt = 0f; _frameAt = now; _life += dt; BossScene.Begin(now); Bits.Pictures();
            if (!here) { Pieces.Clear(); Show(); Bits.Draw(now); return; } if (_corpse) { Forget(); _zone = TerrainMap.ZoneId; _frameAt = now; }
            var u = f.Unit; var (x, y) = Ballistics.Pos(u); bool first = !_known || _of != u; if (first) { _x = x; _y = y; _vx = _vy = 0f; _phase = f.Phase; _of = u; _now = Weave(now); } else if (dt > 0f) { float k = Soft(dt, 0.12f); _vx += ((x - _x) / dt - _vx) * k; _vy += ((y - _y) / dt - _vy) * k; _x = x; _y = y; } _known = true; if (f.Phase != _phase) { _phase = f.Phase; _phaseAt = now; Bits.Dust(_x, _y, 1.4f, 14, 2.4f, now); Bits.Chips(_x, _y, 16, 2.6f, now); BossScene.Sound("mv_weaver_alert", _x, _y, 1f, 0.75f, 0.35f); }
            if (f.DyingAt < 0f && LiveMutants.Prey(u, _x, _y, out float px, out float py)) { float to = Mathf.Atan2(-(py - _y), px - _x), d = Mathf.DeltaAngle(_yaw * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad; if (first) _yaw = to; else _yaw += Mathf.Clamp(d * Soft(dt, 0.35f), -2.2f * dt, 2.2f * dt); }
            var want = Act(f, now, out float quick); float q = Soft(dt, quick); if (first) _now = want; else Mix(ref _now, want, q); Place(now, f.DyingAt >= 0f && now - f.DyingAt > 1.5f); Silk(f, now); Pieces.Clear(); Show(); Bits.Draw(now);
            float h = Mathf.Clamp01(_now.Lift / 30f); LiveGrowths.Shade(_x, _y + 0.05f, 0.85f + 0.35f * h, 0.42f - 0.14f * h); if (f.DyingAt >= 0f && now - f.DyingAt > WeaverBoss.DeathFor - 0.1f) _corpse = true;
        }
        static void Show() { for (int i = 0; i < 5; i++) { int k = _order[i]; var p = _p[k]; Pieces.Add(new LiveSpecimen.Piece { Mesh = p.Mesh, Skin = p.G.Of.Skin, X = _x, Y = -_y, Row = _y + 0.1f, Nudge = i, Lit = true, Tint = new Color(1f, 1f, 1f, 1f) }); } }

        // ---- how she holds herself ----
        static Hand At(float x, float y, float z, P f, P n, float curl, float spread, float work = 0f) => new Hand { At = new P(x, y, z), F = f, N = n, Curl = curl, Spread = spread, Work = work };
        static Hand Other(Hand h) { h.At.y = -h.At.y; h.F.y = -h.F.y; h.N.y = -h.N.y; return h; }
        static void Mix(ref Hand a, in Hand b, float t) { a.At = a.At + (b.At - a.At) * t; a.F = a.F + (b.F - a.F) * t; a.N = a.N + (b.N - a.N) * t; a.Curl += (b.Curl - a.Curl) * t; a.Spread += (b.Spread - a.Spread) * t; a.Work += (b.Work - a.Work) * t; }
        static void Mix(ref Pose a, in Pose b, float t) { Mix(ref a.R, b.R, t); Mix(ref a.L, b.L, t); a.Lean += (b.Lean - a.Lean) * t; a.Roll += (b.Roll - a.Roll) * t; a.Twist += (b.Twist - a.Twist) * t; a.Pitch += (b.Pitch - a.Pitch) * t; a.Turn += (b.Turn - a.Turn) * t; a.Tilt += (b.Tilt - a.Tilt) * t; a.Jaw += (b.Jaw - a.Jaw) * t; a.Flare += (b.Flare - a.Flare) * t; a.Lift += (b.Lift - a.Lift) * t; a.Sway += (b.Sway - a.Sway) * t; }
        /// <summary>Nothing to do: she weaves before her ribs, one hand over the other, and now and then draws the threads up to look at them.</summary>
        static Pose Weave(float now)
        {
            float a = now * 1.9f, up = 0.55f + 0.45f * Mathf.Sin(now * 0.45f); var p = new Pose { Lean = 0.30f, Pitch = 0.16f - 0.20f * up, Jaw = 0.10f + 0.05f * Mathf.Sin(now * 0.9f), Tilt = 0.20f * Mathf.Sin(now * 0.7f), Turn = 0.10f * Mathf.Sin(now * 0.53f), Flare = 0.05f * Mathf.Sin(now * 1.1f), Lift = 11f + 3.5f * Mathf.Sin(now * 1.15f), Roll = 0.05f * Mathf.Sin(now * 0.8f), Sway = 1f };
            p.R = At(Mathf.Lerp(40f, 16f, up) + 5f * Mathf.Cos(a), Mathf.Lerp(-44f, -58f, up) + 6f * Mathf.Sin(a), Mathf.Lerp(126f, 178f, up) + 7f * Mathf.Cos(a * 1.3f), new P(0.55f, 0.55f, Mathf.Lerp(0.35f, 1f, up)), new P(-0.3f, 0.5f, -0.8f + up * 0.6f), 0.55f, 0.15f, 0.55f);
            p.L = At(Mathf.Lerp(40f, 16f, up) + 5f * Mathf.Cos(a + 3.1f), Mathf.Lerp(44f, 58f, up) + 6f * Mathf.Sin(a + 2.2f), Mathf.Lerp(132f, 172f, up) + 7f * Mathf.Cos(a * 1.3f + 3.1f), new P(0.55f, -0.55f, Mathf.Lerp(0.35f, 1f, up)), new P(-0.3f, -0.5f, -0.8f + up * 0.6f), 0.55f, 0.15f, 0.55f); return p;
        }
        static readonly P Fore = new P(1f, 0f, 0f), Down = new P(0f, 0f, -1f);
        static Pose Act(WeaverBoss.Fight f, float now, out float quick)
        {
            quick = 0.22f; var p = Weave(now); _does = "weaves"; float s = -Mathf.Sin(_yaw) * f.Side >= 0f ? 1f : -1f; if (f.DyingAt >= 0f) { Dies(ref p, now - f.DyingAt, ref quick); return p; }
            if (f.Drained)
            {   // she hangs from her own threads, arms drawn up, head on her breast
                _does = "hangs"; quick = 0.30f; var hang = At(-2f, 30f, 196f + 2f * Mathf.Sin(now * 1.7f), new P(0.1f, -0.2f, 0.6f), new P(0.6f, 0f, -0.6f), 0.95f, 0.05f); p.L = hang; p.R = Other(hang); p.R.At.z += 7f; p.Lean = 0.25f; p.Pitch = 0.85f; p.Tilt = 0.35f; p.Jaw = 0.35f; p.Lift = 7f + 1.5f * Mathf.Sin(now * 1.3f); p.Roll = 0.10f * Mathf.Sin(now * 1.1f); p.Turn = 0f; p.Flare = -0.1f; p.Sway = 0.5f; return p;
            }
            if (now - _phaseAt < 1.3f)
            {   // a third of her is gone: flung open, the crown with her
                float k = (now - _phaseAt) / 1.3f; _does = "cracks"; quick = k < 0.3f ? 0.05f : 0.25f; p.L = At(-8f, 62f, 168f, new P(0f, 1f, 0.3f), new P(0.9f, 0f, 0.3f), 0.2f, 0.5f, 0.3f); p.R = Other(p.L); p.R.At.z = 128f; p.Lean = -0.30f; p.Pitch = -0.45f; p.Jaw = 0.55f; p.Flare = 0.42f; p.Lift = 24f; p.Tilt = 0.2f * Mathf.Sin(now * 31f) * (1f - k); return p;
            }
            if (now < f.OpenUntil) { _does = "open"; quick = 0.14f; var sag = At(20f, 27f, 84f, new P(0.2f, 0.1f, -1f), new P(0.3f, -0.9f, 0f), 0.5f, 0f); p.L = sag; p.R = Other(sag); p.R.At.z += 9f; p.Lean = 0.62f; p.Pitch = 0.55f; p.Tilt = 0.25f; p.Jaw = 0.45f; p.Lift = 4f + 1.2f * Mathf.Sin(now * 2.3f); p.Sway = 0.4f; return p; }
            bool strings = false; WeaverBoss.Thread t = null; for (int i = 0; i < WeaverBoss.Threads.Count; i++) { var o = WeaverBoss.Threads[i]; if (o.Kind == "cord") { strings = true; continue; } if (!Mine(o.Kind) || now > o.SlackAt + 0.25f) continue; if (t == null || o.Born > t.Born + 0.02f || o.Kind == "pull" && t.Kind != "pull") t = o; }
            Hazard rake = null; for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind == "rake" && now < h.SlackAt + 0.3f) rake = h; } _act = t; int art = WeaverBoss.ArtFrame; ref var near = ref (s > 0f ? ref p.L : ref p.R); ref var off = ref (s > 0f ? ref p.R : ref p.L);
            if (f.Phase >= 2) { var wide = At(6f, 50f, 158f + 3f * Mathf.Sin(now * 2.1f), new P(0.2f, 0.5f, 0.8f), new P(0.9f, -0.2f, 0.2f), 0.45f, 0.35f, 0.3f); p.L = wide; p.R = Other(wide); p.Lean = 0.02f; p.Pitch = 0.05f; }          // the whole hall hangs from her hands
            if (strings) { var lead = At(26f, 30f * -s, 178f + 9f * Mathf.Sin(now * 3.1f), new P(0.8f, 0f, -0.55f), new P(-0.5f, 0f, -0.9f), 0.35f, 0.4f, 1.1f); off = lead; p.Tilt = -0.12f * s; }          // one hand leads the dead
            if (rake != null)
            {
                _does = "rake"; float dx = rake.Ax - _x, dy = -(rake.Ay - _y), c = Mathf.Cos(_yaw), n = Mathf.Sin(_yaw), fx = dx * c + dy * n, fy = (-dx * n + dy * c), r = s; float u = (now - rake.Born) / Mathf.Max(0.05f, rake.TautAt - rake.Born); if (now < rake.TautAt) { quick = 0.12f; near = At(-16f, 46f * r, 176f, new P(0.4f, 0.2f * r, 0.9f), new P(0.9f, 0f, -0.3f), 0.75f, 0.45f); off = At(24f, -26f * r, 120f, new P(0.8f, 0.3f * r, 0f), Down, 0.5f, 0.3f); p.Lean = -0.12f - 0.10f * Ease(u); p.Twist = 0.45f * r * Ease(u); p.Jaw = 0.3f * Ease(u); p.Lift = 9f; }
                else { quick = 0.035f; near = At(Mathf.Clamp(fx * 32f, 20f, 58f), Mathf.Clamp(fy * 32f - 14f * r, -40f, 40f), 24f, new P(0.5f, -0.2f * r, -0.9f), new P(-0.8f, -0.4f * r, -0.3f), 0.35f, 0.4f); off = At(-10f, -44f * r, 130f, new P(-0.3f, -0.8f * r, 0.1f), Down, 0.3f, 0.3f); p.Lean = 0.72f; p.Twist = -0.45f * r; p.Jaw = 0.6f; p.Pitch = 0.1f; p.Lift = 3f; } return p;
            }
            if (t == null || now < t.Born)
            {   // she winds up: the hands go up, then close over her crown and gather
                if (art <= 2 && WeaverBoss.Winding(f) || art <= 2 && Net.Client) { _does = "winds"; quick = 0.13f; bool first = art == 0; var w = first ? At(10f, 54f, 176f, new P(0.1f, 0.25f, 1f), new P(0.9f, -0.3f, 0f), 0.15f, 0.5f) : At(13f, 23f, 184f, new P(0.35f, -0.55f, 0.8f), new P(0.3f, -0.8f, -0.4f), 0.95f, 0.1f, 0.3f); p.L = w; p.R = Other(w); p.Lean = first ? 0f : 0.12f; p.Pitch = first ? -0.08f : 0.18f; p.Tilt = first ? 0f : 0.22f * s; p.Flare = first ? 0.1f : 0.24f; p.Lift = first ? 16f : 9f; p.Jaw = first ? 0f : 0.14f; }
                return p;
            }
            _does = t.Kind; bool before = now < t.TautAt; float k0 = Mathf.Clamp01((now - t.Born) / Mathf.Max(0.05f, t.TautAt - t.Born)), held = Mathf.Clamp01((now - t.TautAt) / Mathf.Max(0.05f, Mathf.Min(6f, t.SlackAt - t.TautAt))); p.Sway = 1.4f; switch (t.Kind)
            {
                case "lash": case "pull":
                    if (before) { quick = k0 < 0.3f ? 0.06f : 0.16f; near = At(54f, 15f * s, 142f, new P(1f, 0.05f * s, -0.15f), new P(0f, 0.1f * s, -1f), 0.12f, 0.45f); off = At(-12f, -42f * s, 178f, new P(-0.4f, -0.5f * s, 0.7f), new P(0.8f, 0f, 0.2f), 0.5f, 0.35f); p.Lean = 0.30f; p.Twist = -0.38f * s; p.Jaw = 0.22f; p.Lift = 13f; }
                    else if (t.Kind == "lash") { quick = 0.05f; near = At(28f, 34f * s, 88f, new P(0.5f, 0.3f * s, -0.8f), new P(-0.4f, -0.6f * s, -0.5f), 1.0f, 0f); off = At(8f, -44f * s, 166f, new P(0.1f, -0.6f * s, 0.7f), new P(0.8f, 0f, 0f), 0.4f, 0.3f); p.Lean = 0.10f; p.Twist = 0.30f * s; p.Lift = 16f; p.Jaw = 0.3f; }
                    else { float a = now * 6.5f; quick = 0.07f; near = At(34f + 15f * Mathf.Cos(a), 10f * s, 118f + 9f * Mathf.Sin(a), new P(1f, -0.2f * s, 0f), new P(0f, -0.7f * s, -0.6f), 0.95f, 0f); off = At(34f - 15f * Mathf.Cos(a), -10f * s, 118f - 9f * Mathf.Sin(a), new P(1f, 0.2f * s, 0f), new P(0f, 0.7f * s, -0.6f), 0.95f, 0f); p.Lean = -0.14f; p.Jaw = 0.4f; p.Pitch = 0.3f; } break;          // hand over hand
                case "fan": break;
                case "sweep":
                    { float a = Mathf.Atan2(-(t.By - t.Ay), t.Bx - t.Ax) - _yaw; a = Mathf.Atan2(Mathf.Sin(a), Mathf.Cos(a)); float r = Mathf.Clamp(a, -1.9f, 1.9f); quick = before ? 0.14f : 0.05f; near = At(4f + 50f * Mathf.Cos(r), 8f * s + 50f * Mathf.Sin(r), before ? 150f : 124f, new P(Mathf.Cos(r), Mathf.Sin(r), -0.15f), Down, 0.1f, 0.25f); off = At(-10f, -40f * s, 156f, new P(0f, -0.7f * s, 0.6f), new P(0.8f, 0f, 0f), 0.4f, 0.3f); p.Twist = Mathf.Clamp(r * 0.5f, -0.7f, 0.7f); p.Turn = Mathf.Clamp(r * 0.3f, -0.5f, 0.5f); p.Lean = 0.2f; p.Jaw = before ? 0.1f : 0.35f; break; }
                case "cradle":
                    { float w = before ? Mathf.Lerp(14f, 44f, Ease(k0 * 1.3f)) : Mathf.Lerp(44f, 7f, Ease(held)); quick = 0.08f; var h = At(36f, w, 136f, new P(0.75f, -0.15f, 0.65f), new P(0.1f, -1f, 0f), before ? 0.15f : 0.15f + 0.7f * held, 0.55f, before ? 0.35f : 0.1f); p.L = h; p.R = Other(h); p.Lean = 0.14f; p.Pitch = 0.25f; p.Flare = 0.15f; p.Jaw = before ? 0f : 0.2f; break; }
                case "loom":
                    { int row = 0; float best = 9f; for (int i = 0; i < WeaverBoss.Threads.Count; i++) { var o = WeaverBoss.Threads[i]; if (o.Kind == "loom" && Mathf.Abs(now - o.TautAt) < best) { best = Mathf.Abs(now - o.TautAt); row = i; } } float flick = Mathf.Clamp01(1f - best / 0.13f), side = row % 2 == 0 ? 1f : -1f; quick = 0.07f; var h = At(26f, 50f, 112f, new P(0.6f, 0.65f, -0.1f), Down, 0.3f, 0.5f, 0.5f); p.L = h; p.R = Other(h); ref var pl = ref (side > 0f ? ref p.L : ref p.R); pl.At.z += 30f * flick; pl.Curl += 0.7f * flick; p.Roll = 0.12f * side * flick; p.Lean = 0.26f; p.Pitch = 0.35f; p.Tilt = 0.15f * side; break; }
                case "snare":
                    { quick = 0.10f; near = At(50f, 10f * s, 140f, new P(0.9f, 0f, 0.35f), new P(0f, 0f, 1f), before ? 0.1f : 0.1f + 1.35f * held, before ? 0.6f : 0.6f * (1f - held)); off = At(-4f, -34f * s, 150f, new P(0.3f, -0.4f * s, 0.8f), new P(0.8f, 0f, 0f), 0.6f, 0.2f); p.Lean = 0.2f; p.Pitch = 0.1f; p.Tilt = 0.28f * s; p.Jaw = before ? 0f : 0.3f * held; break; }          // a fist that closes as the loop does
            }
            return p;
        }
        static bool Mine(string k) => k == "lash" || k == "sweep" || k == "cradle" || k == "loom" || k == "snare" || k == "pull";
        /// <summary>Her own threads let go of her one by one: an arm, the other, then all of her.</summary>
        static void Dies(ref Pose p, float t, ref float quick)
        {
            _does = "dies"; var up = At(-2f, 30f, 198f, new P(0.1f, -0.2f, 0.6f), new P(0.6f, 0f, -0.6f), 0.95f, 0.05f); var limp = At(14f, 24f, 78f, new P(0.1f, 0f, -1f), new P(0.3f, -0.9f, 0f), 0.6f, 0f); p.R = t < 0.5f ? Other(up) : Other(limp); p.L = t < 1.0f ? up : limp; p.Roll = t < 0.5f ? 0f : t < 1f ? -0.35f : 0f; p.Lean = 0.35f; p.Pitch = 0.9f; p.Tilt = 0.35f; p.Jaw = 0.5f; p.Lift = 6f; p.Sway = 0.3f; quick = 0.10f; if (t < 1.4f) return;
            quick = 0.09f; p.Lean = 2.05f; p.Lift = 0f; p.Roll = 0.10f; p.Pitch = -0.35f; p.Tilt = 0.6f; p.Turn = 0.3f; p.Flare = 0.25f; p.R = At(96f, -52f, 5f, new P(0.8f, -0.5f, 0f), Down, 0.25f, 0.2f); p.L = At(58f, 62f, 5f, new P(0.2f, 1f, 0f), Down, 0.5f, 0.1f);
        }

        // ---- the joints ----
        static void Place(float now, bool down)
        {
            ref var p = ref _now; float fx = _vx * Mathf.Cos(_yaw) - _vy * Mathf.Sin(_yaw), fy = -_vx * Mathf.Sin(_yaw) - _vy * Mathf.Cos(_yaw); var t = _p[Torso]; var J = _torso.J; float lying = Mathf.Clamp01((p.Lean - 1.1f) / 0.9f), lean = p.Lean + 0.035f * fx;
            t.T[0] = M.Sy(0.20f * lean + 0.9f * lying) * M.Sx(0.3f * p.Roll - 0.03f * fy); t.To[0] = new P(J[0].x, J[0].y, Mathf.Lerp(J[0].z + p.Lift, 15f, lying)); float each = (lean - 0.20f * lean - 0.9f * lying) / 3f; for (int k = 1; k < 4; k++) { t.T[k] = t.T[k - 1] * M.Sy(k == 3 ? each * 0.5f : each * 1.25f) * M.Sx(p.Roll * 0.25f) * M.Sz(p.Twist * (k == 2 ? 0.6f : 0.2f)); t.To[k] = t.To[k - 1] + t.T[k - 1] * (J[k] - J[k - 1]); } Skin(t);
            var h = _p[Head]; var H = _head.J; h.T[0] = t.T[3] * M.Sz(p.Turn) * M.Sy(p.Pitch) * M.Sx(p.Tilt); h.To[0] = t.To[3] + t.T[3] * (H[0] - J[3]); h.T[1] = h.T[0] * M.Sy(p.Jaw + 0.02f * Mathf.Sin(now * 9f)); h.To[1] = h.To[0] + h.T[0] * (H[1] - H[0]); for (int k = 2; k < 9; k++) { var o = new P(H[k].x + 2f, H[k].y, 0f).One; h.T[k] = h.T[0] * M.Spin(new P(-o.y, o.x, 0f), p.Flare + 0.03f * Mathf.Sin(now * 1.7f + k * 1.9f)); h.To[k] = h.To[0] + h.T[0] * (H[k] - H[0]); } Skin(h);
            var q = _p[Tail]; var K = _tail.J; for (int k = 0; k < 8; k++) { float a = now * 1.35f - k * 0.55f, far = 0.25f + 0.11f * k, drag = lying > 0f ? 0f : 0.05f * k; var bend = M.Sy(0.085f * p.Sway * far * Mathf.Sin(a) + Mathf.Clamp(fx * 0.014f, -0.05f, 0.05f) * drag * 10f * 0.4f - (k == 0 ? 0.25f * lean * (1f - lying) : 0f) + lying * 0.03f) * M.Sx(0.10f * p.Sway * far * Mathf.Sin(a * 0.83f + 1f) + Mathf.Clamp(fy * 0.014f, -0.05f, 0.05f) * drag * 4f + lying * 0.05f * Mathf.Sin(k * 1.3f)); q.T[k] = k == 0 ? t.T[0] * bend : q.T[k - 1] * bend; q.To[k] = k == 0 ? t.To[0] + t.T[0] * (K[0] - J[0]) : q.To[k - 1] + q.T[k - 1] * (K[k] - K[k - 1]); } Skin(q);
            Arm(_p[ArmR], p.R, -1f, now); Arm(_p[ArmL], p.L, 1f, now); float c = Mathf.Cos(_yaw), s = Mathf.Sin(_yaw); for (int i = 0; i < 5; i++) { var g = _p[i]; LiveMaw.Build(g.V, g.N, _yaw, down, g.G.Of, g.Mesh, false); var at = i == Torso ? t.To[2] : i == Head ? h.To[0] : i == Tail ? q.To[3] : (g.To[1] + g.To[2] * 2f) * (1f / 3f); if (i == Torso) at = at + t.T[2] * new P(4f, 0f, 0f); g.Near = at.z * Sin - (at.x * s + at.y * c) * Cos; }
            for (int i = 1; i < 5; i++) { int o = _order[i], j = i - 1; while (j >= 0 && _p[_order[j]].Near > _p[o].Near) { _order[j + 1] = _order[j]; j--; } _order[j + 1] = o; }          // what is nearer to us is drawn later
        }
        static void Skin(Part p) => p.G.Skin(p.T, p.To, p.V, p.N);
        /// <summary>The arm bends so that the hand gets where it is sent; the forearm turns half way with it; then the fingers.</summary>
        static void Arm(Part a, in Hand h, float side, float now)
        {
            var t = _p[Torso]; var J = a.G.J; var top = t.To[2] + t.T[2] * (new P(-0.5f, 20.2f * side, 138.5f) - _torso.J[2]); float L1 = J[1].x, L2 = J[2].x - J[1].x; var to = h.At; to.z += _now.Lift * (to.z > 30f ? 1f : 0f); var r = to - top; float far = r.Length, max = (L1 + L2) * 0.985f, min = 12f; if (far > max) { r = r * (max / far); far = max; } if (far < min) { r = far < 0.1f ? new P(min, 0f, 0f) : r * (min / far); far = min; } var wrist = top + r; var u = r * (1f / far);
            var pole = new P(-0.35f, 1f * side, -0.75f); pole = (pole - u * pole.Dot(u)).One; float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var elbow = top + u * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along)); var F = h.F.One; var z = h.N * -1f; z = z - F * z.Dot(F); z = z.Length < 0.05f ? new P(0f, 0f, 1f) : z.One; var hand = Axes(F, z); var d = (wrist - elbow).One; var zf = z - d * z.Dot(d); if (zf.Length < 0.15f) { zf = new P(0f, 0f, 1f); zf = zf - d * zf.Dot(d); } var e = (elbow - top).One; var ze = zf.One - e * zf.One.Dot(e); if (ze.Length < 0.15f) { ze = new P(0f, 0f, 1f) - e * e.z; if (ze.Length < 0.15f) ze = new P(1f, 0f, 0f); }
            a.T[0] = Axes(e, ze.One); a.To[0] = top; a.T[1] = Axes(d, zf.One); a.To[1] = elbow; a.T[2] = hand; a.To[2] = wrist; for (int f = 0; f < 5; f++)
            {
                int k = 3 + 3 * f; float busy = h.Work * 0.42f * Mathf.Sin(now * 5.3f + f * 1.25f + side), curl = Mathf.Max(-0.2f, h.Curl * (f == 0 ? 0.55f : 1f) + busy), fan = h.Spread * (f == 0 ? 0.5f : 0.34f * (2.2f - f)) * side * -1f; var m = hand * M.Sz(-fan) * M.Sy(0.8f * curl); var at = wrist + hand * (J[k] - J[2]); a.T[k] = m; a.To[k] = at; for (int i = 1; i < 3; i++) { at = at + m * (J[k + i] - J[k + i - 1]); m = m * M.Sy((i == 1 ? 1.0f : 0.75f) * curl + 0.10f); a.T[k + i] = m; a.To[k + i] = at; }
            }
            Skin(a);
        }
        static M Axes(P x, P z) { var y = z.Cross(x); return new M { a = x.x, b = y.x, c = z.x, d = x.y, e = y.y, f = z.y, g = x.z, h = y.z, i = z.z }; }
        /// <summary>Where the tip of a finger is on the map: tiles, y down, and how high.</summary>
        static (float x, float y, float high) Tip(bool left, int finger)
        {
            var a = _p[left ? ArmL : ArmR]; int k = 5 + 3 * finger; var q = a.To[k] + a.T[k] * new P(9f, 0f, 0f); return Where(q);
        }
        static (float x, float y, float high) Where(P q)
        {
            float c = Mathf.Cos(_yaw), s = Mathf.Sin(_yaw), x = q.x * c - q.y * s, y = q.x * s + q.y * c; return (_x + x / Unit, _y - y * Sin / Unit, Mathf.Max(0f, q.z * Cos / Unit));
        }

        internal static string SkinName(Texture2D t) => _p == null ? null : t == _head.Of.Skin ? "weaver_head" : t == _torso.Of.Skin ? "weaver_torso" : t == _armR.Of.Skin ? "weaver_arm_l" : t == _armL.Of.Skin ? "weaver_arm_r" : t == _tail.Of.Skin ? "weaver_tail" : null;
        internal static (string does, float x, float y, float yaw, P hand) StateOf() => (_does, _x, _y, _yaw, _known ? _p[ArmR].To[2] : default);
        static LiveSpecimen.View _one; static bool Fresh() => Time.time - _frameAt < 0.2f;
        /// <summary>Every frame (CombatFxView).</summary>
        public static void Update_() { if (!On && !_known && !_corpse) return; using (Perf.Sec("live weaver")) Frame(Time.time); if (Pieces.Count == 0) return; if (_one == null) { _one = new GameObject("LiveWeaver").AddComponent<LiveSpecimen.View>(); _one.L = Pieces; _one.Fresh = Fresh; } BossScene.Need(); }
        public static float ShadowWidth(ICombatant u) => On && Rt.On && WeaverBoss.Is(u) && Load() ? 0.02f : 0f;          // (she lays her own)
        static readonly HashSet<SpriteRenderer> Hid = new HashSet<SpriteRenderer>();
        /// <summary>Hides the sprite while the model stands for her (TacticalGridView).</summary>
        public static void Show(ICombatant u, SpriteRenderer marker) { bool on = On && Rt.On && WeaverBoss.Is(u) && Load(); if (on) { marker.enabled = false; Hid.Add(marker); } else if (Hid.Count > 0 && Hid.Remove(marker)) marker.enabled = true; }
    }
}
