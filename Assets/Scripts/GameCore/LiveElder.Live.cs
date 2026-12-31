// 2026-12-31: the Elder Gaunt on the map (Yan: "how does he look chasing a player?"): where his hands and feet are on the floor as he really moves and turns, and what he is doing now. The same way as LiveProwler: the floor is a
// stretched space (32 units a tile, up and down the screen counts double), a hand that is down stays exactly where it was put, and everything is worked out from his place, his target and the clock, so a friend's copy moves the same way.
// Not switched on in the game yet: only the harness calls it.
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using Model = GameCore.LiveMaw.Model;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveElder
    {
        const float Unit = 32f, Sin = 0.5f;
        struct Step { public bool Up; public float X, Y, FromX, FromY, T, Long; }
        sealed class Body
        {
            public float At = -9f, X, Y, Vx, Vy, Fast, Yaw, Turn, Way, Run, Go, Rage, Look, Act, Life, Died = -9f; public bool Set, Dead; public string Kind; public float Start; public Act From, Now; public readonly Step[] Steps = new Step[4];          // the limbs: right hand, left hand, right foot, left foot
            public readonly Mark[] Marks = new Mark[MarksMax]; public int NextMark, Beat; public float WasMs, MouthX, MouthY, MouthZ = 1f, MouthWay, MouthUp; public bool Fresh; public readonly float[] DragX = new float[2], DragY = new float[2], DragAt = { -9f, -9f };          // LiveElder.Floor.cs
        }
        /// <summary>The live Elder instead of today's sprite: a Testing Ground choice, off by default; the host's goes to a friend (Net.EncodeSnapshot).</summary>
        public static bool On;
        static readonly Dictionary<Mutant, Body> Bodies = new Dictionary<Mutant, Body>();
        public static void Forget() { Bodies.Clear(); Said.Clear(); ClearGround(); _drawnAt = -99f; if (_ground == null) _groundTried = false; }
        static readonly float[] Off = { CrawlHands, CrawlHands + 0.5f, 0f, 0.5f };
        static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t);

        /// <summary>What the fight has him do now (a claw combo or a pose of GauntBoss), and since when; null: he moves or waits.</summary>
        static string Doing(Mutant m, float now, out float start)
        {
            if (MutantAttack.ClipOf(m, out string k, out start) && ElderClips.Get(k) != null) return k; var p = Gaunt.Pose(m); if (p == null) return null; start = now - Gaunt.PoseMs(m) / 1000f; return p;
        }
        /// <summary>Where a limb lands, ahead of him and to the side, in his own units.</summary>
        static P Land(Model m, int k, float back) => new P((k < 2 ? CrawlHand : CrawlFoot) - back, k == 0 ? -33f : k == 1 ? 33f : k == 2 ? -18f : 18f, 0f) * m.K;

        static Body Tick(Mutant m, Model model, float now)
        {
            if (!Bodies.TryGetValue(m, out var b)) { if (now - _drawnAt > 5f) ClearGround(); if (Bodies.Count > 8) Bodies.Clear(); Bodies[m] = b = new Body(); }          // (another Elder after a while: another fight, on whole ground) if (b.Set && now == b.At) return b;
            var (cx, cy) = Rt.Centre(m); float x = cx * Unit, y = -cy * Unit / Sin, dt = now - b.At; bool has = LiveMutants.Prey(m, cx, cy, out float px, out float py); float tx = px * Unit, ty = -py * Unit / Sin;
            if (!b.Set || dt < 0f || dt > 0.4f || Mathf.Abs(x - b.X) + Mathf.Abs(y - b.Y) * Sin > 2f * Unit)
            {
                bool first = !b.Set; b.Set = true; b.X = x; b.Y = y; b.Vx = b.Vy = b.Turn = b.Go = 0f; b.Rage = Gaunt.Enraged(m) ? 1f : 0f; b.Act = 0f; b.Kind = null; if (m.IsAggroed && has) b.Yaw = Mathf.Atan2(ty - y, tx - x); else if (first) b.Yaw = UnitSprites.Flipped(m) ? Mathf.PI : 0f; dt = 0f; float half = StepPx(false) * 0.3f; for (int k = 0; k < 4; k++) { var h = LiveGaunt.Turned(Land(model, k, half), b.Yaw); b.Steps[k] = new Step { X = x + h.x, Y = y + h.y }; } b.Now = Stand;
            }
            if (!m.IsAlive()) { if (!b.Dead) { b.Dead = true; b.Died = now; b.From = b.Now; b.WasMs = 0f; } float s = (now - b.Died) * 1000f; b.Now = Act.Mix(b.From, At("death", s), s / 170f); Effects(b, m, model.K, "death", b.WasMs, s, now, 0f); b.WasMs = s; b.At = now; return b; } b.Dead = false;
            if (dt > 0f) { int n = Mathf.Clamp(Mathf.CeilToInt(dt * 60f - 0.01f), 1, 24); float sx = b.X, sy = b.Y; for (int i = 1; i <= n; i++) Move(b, m, model, sx + (x - sx) * i / n, sy + (y - sy) * i / n, dt / n, now - dt + dt * i / n, has, tx, ty); }
            b.At = now; return b;
        }

        /// <summary>Which way his rake's middle lane or his charge runs (in the stretched space), from the marks on the floor: he aims where they do, on a friend's screen too.</summary>
        static bool Lane(string kind, float now, out float yaw)
        {
            yaw = 0f; float x = 0f, y = 0f; for (int i = 0; i < Hazards.All.Count; i++) { var h = Hazards.All[i]; if (h.Kind != kind || h.Shape != HazardShape.Line || now >= h.TautAt + 0.1f) continue; float dx = h.Bx - h.Ax, dy = h.By - h.Ay, far = Mathf.Sqrt(dx * dx + dy * dy); if (far > 0.1f) { x += dx / far; y += dy / far; } } if (x * x + y * y < 0.01f) return false; yaw = Mathf.Atan2(-y / Sin, x); return true;
        }
        static void Move(Body b, Mutant m, Model model, float x, float y, float dt, float now, bool has, float tx, float ty)
        {
            b.Life += dt; float soft = Soft(dt, 0.06f); b.Vx += ((x - b.X) / dt - b.Vx) * soft; b.Vy += ((y - b.Y) / dt - b.Vy) * soft; float gone = Mathf.Sqrt((x - b.X) * (x - b.X) + (y - b.Y) * (y - b.Y)); b.X = x; b.Y = y; float v = Mathf.Sqrt(b.Vx * b.Vx + b.Vy * b.Vy); bool going = v > 12f;
            b.Rage = Mathf.MoveTowards(b.Rage, Gaunt.Enraged(m) ? 1f : 0f, dt / 0.6f); string doing = Doing(m, now, out float start); if (doing != b.Kind || doing != null && Mathf.Abs(start - b.Start) > 0.25f) { b.Kind = doing; b.Start = start; b.From = b.Now; b.Act = 0f; b.WasMs = 0f; b.Fresh = true; } b.Act = Mathf.MoveTowards(b.Act, 1f, dt / (doing != null ? 0.16f : 0.30f));
            // ---- which way: along his path, or at you. A heavy body: the turn builds up and dies away. Once a blow is on its way down he no longer follows you ----
            float want = b.Yaw, top = 3.4f; if (doing == "run") { if (going) want = Mathf.Atan2(b.Vy, b.Vx); top = 9f; } else if (doing != null) { top = 0f; float ms = (now - start) * 1000f; var hits = Hits(doing); if (has && m.IsAggroed) { want = Mathf.Atan2(ty - y, tx - x); top = doing == "crouch" ? 3.4f : 0f; for (int i = 0; i < hits.Length; i++) if (ms < hits[i]) { top = hits[i] - ms > 170f && (i == 0 || ms > hits[i - 1] + 200f) ? 2.8f : 0f; break; } } } else if (going) want = Mathf.Atan2(b.Vy, b.Vx); else if (m.IsAggroed && has) want = Mathf.Atan2(ty - y, tx - x);
            if ((doing == "rake" || doing == "crouch") && Lane(doing == "rake" ? "rake" : "charge", now, out float lane)) { want = lane; top = 3.4f; }
            float off = LiveGaunt.Wrap(want - b.Yaw); b.Turn += (Mathf.Clamp(off * 5f, -top, top) - b.Turn) * Soft(dt, 0.12f); b.Yaw = LiveGaunt.Wrap(b.Yaw + b.Turn * dt); b.Go += ((going || Mathf.Abs(b.Turn) > 0.5f ? 1f : 0f) - b.Go) * Soft(dt, 0.18f);
            // ---- the skull: always on you, as far as his neck goes; it lets go when he has lost you ----
            float see = m.IsAggroed && has ? Mathf.Clamp(LiveGaunt.Wrap(Mathf.Atan2(ty - y, tx - x) - b.Yaw), -1.0f, 1.0f) : 0f; b.Look += (see - b.Look) * Soft(dt, 0.14f);

            // ---- hands and feet ----
            float step = StepPx(false, b.Rage) * model.K, on = CrawlDown(b.Rage), stance = step * on; b.Way = Mathf.Repeat(b.Way + (gone + Mathf.Abs(b.Turn) * dt * 26f) / step, 1f); float speed = v + Mathf.Abs(b.Turn) * 26f; int up = 0; for (int k = 0; k < 4; k++) if (b.Steps[k].Up) up++; bool moves = going || Mathf.Abs(b.Turn) > 0.5f;
            for (int k = 0; k < 4; k++)
            {
                ref var f = ref b.Steps[k]; float ph = Mathf.Repeat(b.Way + Off[k], 1f); var home = LiveGaunt.Turned(Land(model, k, stance * 0.5f / model.K), b.Yaw); float ex = f.X - x - home.x, ey = f.Y - y - home.y, far = Mathf.Sqrt(ex * ex + ey * ey); if (!f.Up)
                {
                    bool due = moves && ph >= on && ph < 1f - (1f - on) * 0.35f, lost = far > stance * 0.54f, tidy = !moves && up == 0 && far > 14f; if (doing != null || !(due || lost || tidy)) continue;
                    f.Up = true; up++; f.T = 0f; f.FromX = f.X; f.FromY = f.Y; f.Long = due ? Mathf.Clamp((1f - ph) * step / speed, 0.14f, 0.55f) : 0.26f;
                }
                f.T += dt / f.Long; float left = Mathf.Max(0f, 1f - f.T) * f.Long; var to = LiveGaunt.Turned(Land(model, k, moves ? 0f : stance * 0.5f / model.K), b.Yaw + Mathf.Clamp(b.Turn * left, -0.7f, 0.7f)); float e = LiveGaunt.Ease(f.T); f.X = Mathf.Lerp(f.FromX, x + b.Vx * left + to.x, e); f.Y = Mathf.Lerp(f.FromY, y + b.Vy * left + to.y, e); if (f.T < 1f) continue; f.Up = false; if (moves) { var lands = LiveGaunt.Turned(new P(k < 2 ? Tip * model.K : 0f, 0f, 0f), b.Yaw); Leave(b, Fx.Step, (f.X + lands.x) / Unit, -(f.Y + lands.y) * Sin / Unit + LiveMutants.Ground, now, (k < 2 ? 0.62f : 0.48f) * (1f + 0.35f * b.Rage)); if (k < 2) Sound(b, "step_dirt", 0.55f + 0.3f * b.Rage, 0.6f); }
            }

            // ---- the pose ----
            Act to_; if (doing == "run") { b.Run += gone / (StepPx(true) * model.K); to_ = Gait(b.Run, true); } else if (doing != null) { b.Run = 0.95f; to_ = At(doing, (now - start) * 1000f); } else if (!m.IsAggroed && !going && b.Go < 0.1f) to_ = Stand;
            else { Limb L(int k) { var f = b.Steps[k]; var q = LiveGaunt.Turned(new P(f.X - x, f.Y - y, 0f), -b.Yaw) * (1f / model.K); float front = k < 2 ? CrawlHand : CrawlFoot; return new Limb { X = q.x, Y = q.y, Up = f.Up ? Mathf.Sin(Mathf.PI * Mathf.Clamp01(f.T)) : 0f, U = f.Up ? 1f + Mathf.Clamp01(f.T) : Mathf.Clamp01((front - q.x) / (stance / model.K)) }; } to_ = Crawl(b.Way, b.Rage, b.Go, L(0), L(1), L(2), L(3)); }
            if (doing != null) { float ms = (now - start) * 1000f; Effects(b, m, model.K, doing, b.WasMs, ms, now, gone); b.WasMs = ms; b.Fresh = false; } Rage(b, now - dt, now);
            to_.Look += b.Look * (doing == null ? 0.85f : doing == "crouch" || doing == "run" ? 0f : 0.35f); to_.Bend += 0.02f * Mathf.Sin(b.Life * 2.6f); to_.Hips.z += 0.8f * Mathf.Sin(b.Life * 2.6f + 0.8f);
            if (b.Act >= 1f) b.Now = to_; else { float w = LiveGaunt.Ease(b.Act), hop = 9f * Mathf.Sin(Mathf.PI * w); b.Now = Act.Mix(b.From, to_, w); b.Now.Fr.z += hop; b.Now.Fl.z += hop * 0.7f; }          // from the crawl into a move and back: the feet step over, they do not slide
            if (doing != null && b.Act > 0.6f) for (int k = 0; k < 4; k++) { var q = k == 0 ? b.Now.R.At : k == 1 ? b.Now.L.At : Feet[k - 2] + (k == 2 ? b.Now.Fr : b.Now.Fl); var g = LiveGaunt.Turned(new P(q.x, q.y, 0f) * model.K, b.Yaw); b.Steps[k] = new Step { X = x + g.x, Y = y + g.y }; }          // afterwards he crawls on from where they are
        }

        /// <summary>The Elder as he is now, for the harness and the films.</summary>
        public static bool PoseNow(Mutant m, float now, UnityEngine.Mesh into = null) { var model = Get(); if (model == null || !Gaunt.IsElder(m)) return false; var b = Tick(m, model, now); Pose(model, b.Now, Vs, Ns); Mouth(b, model); if (_drawnAt != now) { _drawnAt = now; Work(now); } if (into != null) LiveMaw.Build(Vs, Ns, b.Yaw, b.Dead, model, into); return true; }
        /// <summary>Which way his body points and his skull looks, whether each hand and foot is down and where it was put, and where his body really has it (tiles).</summary>
        internal static (float yaw, float look) FacingOf(Mutant m) => Bodies.TryGetValue(m, out var b) ? (b.Yaw, LiveGaunt.Wrap(b.Yaw + b.Now.Look)) : default;
        internal static (bool down, float off) LimbOf(Mutant m, int k) { if (!Bodies.TryGetValue(m, out var b) || b.Kind != null || b.Act < 1f || b.Dead) return default; int t = k < 2 ? 5 + k * 4 + 2 : 5 + k * 4 + 3; var q = LiveGaunt.Turned(To[t], b.Yaw); float dx = b.X + q.x - b.Steps[k].X, dy = (b.Y + q.y - b.Steps[k].Y) * Sin; return (!b.Steps[k].Up, Mathf.Sqrt(dx * dx + dy * dy) / Unit); }
    }
}
