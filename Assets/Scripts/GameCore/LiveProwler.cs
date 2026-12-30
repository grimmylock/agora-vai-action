// 2026-12-31 (Yan: "Movement is LIVE. Reuse the four-legged code from LiveMaw.cs where it fits, but each one needs its own build and its own walk"): the Veil Prowler and the Dread Prowler posed every frame.
// The Veil: a stalking cat. It walks low and silent, the shoulder blades rolling over a level head; it hunts fast and flat, with no dog's gallop; before the leap it sinks and gathers, so the leap can be read. Its cloak is today's (MutantAttack.CloakFade).
// The Dread: heavier, lighter than the Maw. It rocks as it walks and lopes when it hunts; its mane of quills lies flat when it is calm, stands up when it hunts and shakes before the leap.
// View only, like LiveMaw.cs (whose model, drawing and way of planting feet it uses): it reads where the mutant is drawn, whom it hunts, its health, its cloak and which attack it plays, and writes nothing back. Every machine works the
// legs out for itself; only the host's switches are sent (Net.cs). Off by default (Testing Ground); today's sprites stay as the fallback.
using System;
using System.Collections.Generic;
using UnityEngine;
using Act = GameCore.LiveMaw.Act;
using M = GameCore.LiveGaunt.M;
using Model = GameCore.LiveMaw.Model;
using P = GameCore.LiveGaunt.P;
using Spring = GameCore.LiveGaunt.Spring;

namespace GameCore
{
    public static class LiveProwler
    {
        /// <summary>The live Veil and the live Dread, the host's choices (Testing Ground); off in every new or loaded game.</summary>
        public static bool Veil { get => Breeds[0].On; set => Breeds[0].On = value; }
        public static bool Dread { get => Breeds[1].On; set => Breeds[1].On = value; }
        public static bool Any { get { for (int i = 0; i < Breeds.Length; i++) if (Shown(Breeds[i])) return true; return false; } }
        /// <summary>The Pallid Prowler goes with the switch NEW MODELS (LiveMutants.On), in place of his pictures.</summary>
        static bool Shown(Breed k) => k == Breeds[2] ? LiveMutants.On : k.On;
        const float Unit = 32f, Sin = 0.5f; const int Limbs = 4;          // FR, FL, HR, HL

        /// <summary>One kind: its build is the model, its walk and its temper are here. Travel: the ground a standing foot passes under it, in units (32 = a tile), walking and hunting; Duty: how much of a stride a foot stands;
        /// Steps, Runs: when in the stride each foot comes down; Low: how far it sinks, walking and hunting; Blade: how far the shoulder blades ride up; Rock: how much it rolls and pitches; Heavy: how hard its feet land; Tail: how it carries it.</summary>
        sealed class Breed
        {
            public string Name, Key; public bool On, Tried; public Model Model; public float WalkTravel, RunTravel, WalkDuty, RunDuty, LowWalk, LowRun, Blade, Rock, Bound, Heavy, TailCalm, TailHunt, TailSway, Lies = 5.4f, Gather, Sink = 1f, Arc, Jaw = 0.85f; public float[] Steps, Runs; public Act Wind, Bite, Wind2, Bite2; public float Tear, Tear2; public Texture2D[][] Thin;
            public Model Get() { if (Model == null && !Tried) { Tried = true; Model = LiveMaw.Load(Key); } return Model; }
        }
        static readonly Breed[] Breeds =
        {
            // the bites: Wind = gathered, Bite = the hit. The Veil: one short snap out of a crouch, then a rip from the side with the whole back in it
            new Breed { Name = "Veil Prowler", Key = "veil_prowler", WalkTravel = 17f, RunTravel = 23f, WalkDuty = 0.68f, RunDuty = 0.42f, LowWalk = -2.4f, LowRun = -5.6f, Blade = 2.4f, Rock = 0.35f, Bound = 0.05f, Heavy = 0.15f, TailCalm = 0f, TailHunt = 0.50f, TailSway = 1f, Arc = 13f, Steps = new[] { 0.75f, 0.25f, 0.50f, 0f }, Runs = new[] { 1.06f, 0.56f, 0.50f, 0f },
                Wind = new Act { Open = 0.55f, Fwd = -8f, Low = -4.5f, Nod = -0.10f, Rear = -0.10f }, Bite = new Act { Open = -0.1f, Fwd = 13f, Low = -1f, Nod = 0.12f, Rear = 0.06f, Step = 8f }, Tear = 0.5f,
                Wind2 = new Act { Open = 1f, Fwd = -7f, Low = -3.5f, Turn = 0.75f, Tilt = -0.55f, Twist = 0.40f, Rear = 0.10f, Paw = 5f }, Bite2 = new Act { Open = -0.1f, Fwd = 14f, Low = -2f, Nod = 0.06f, Turn = -0.55f, Tilt = 0.55f, Twist = -0.36f, Step = 9f }, Tear2 = 1f },
            // the Dread: up on its hind legs and down on you; then low, from below, and hauled back with its weight
            new Breed { Name = "Dread Prowler", Key = "dread_prowler", WalkTravel = 18f, RunTravel = 23f, WalkDuty = 0.64f, RunDuty = 0.40f, LowWalk = -0.8f, LowRun = -1.2f, Lies = 7.6f, Gather = 0.8f, Sink = 0.72f, Blade = 1.8f, Rock = 1f, Bound = 0.6f, Heavy = 0.6f, TailCalm = 0f, TailHunt = 0.30f, TailSway = 0.5f, Arc = 17f, Steps = new[] { 0.75f, 0.25f, 0.50f, 0f }, Runs = new[] { 1.02f, 0.86f, 0.24f, 0f },
                Wind = new Act { Open = 1f, Fwd = -8f, Low = 2f, Nod = -0.16f, Rear = 0.42f, Paw = 9f, Step = 3f }, Bite = new Act { Open = -0.1f, Fwd = 14f, Low = -4f, Nod = 0.24f, Rear = -0.16f, Step = 10f }, Tear = 0.8f,
                Wind2 = new Act { Open = 0.8f, Fwd = -9f, Low = -6f, Nod = 0.22f, Turn = 0.35f, Tilt = -0.65f, Twist = 0.25f, Rear = -0.10f }, Bite2 = new Act { Open = -0.1f, Fwd = 14f, Low = 2f, Nod = -0.26f, Turn = -0.25f, Tilt = 0.55f, Twist = -0.25f, Rear = 0.18f, Step = 8f }, Tear2 = 1.3f },
            // the Pallid (2026-12-31, Yan: "pallid prowler doesn't seem to move in the same way the gaunt and blind maw do"; he played pictures): a starved stray. Loose and quick on thin legs, head low, tail down; small nervous bites; he spits from a stretched neck
            new Breed { Name = "Pallid Prowler", Key = "pallid_prowler", WalkTravel = 13f, RunTravel = 16.5f, WalkDuty = 0.64f, RunDuty = 0.42f, LowWalk = -0.8f, LowRun = -2.4f, Blade = 1.2f, Rock = 0.5f, Bound = 0.45f, Heavy = 0.05f, Lies = 3.8f, TailCalm = -0.05f, TailHunt = 0.45f, TailSway = 0.7f, Arc = 10f, Jaw = 0.35f, Steps = new[] { 0.75f, 0.25f, 0.50f, 0f }, Runs = new[] { 1.04f, 0.62f, 0.42f, 0f },
                Wind = new Act { Open = 0.6f, Fwd = -6f, Low = -2.5f, Nod = -0.15f, Rear = -0.06f }, Bite = new Act { Open = -2f, Fwd = 11f, Nod = 0.16f, Rear = 0.05f, Step = 6f }, Tear = 0.8f,
                Wind2 = new Act { Open = 1f, Fwd = -5f, Low = -1.5f, Turn = 0.70f, Tilt = -0.45f, Twist = 0.30f, Rear = 0.08f, Paw = 3f }, Bite2 = new Act { Open = -2f, Fwd = 12f, Low = -1f, Nod = 0.10f, Turn = -0.50f, Tilt = 0.50f, Twist = -0.28f, Step = 7f }, Tear2 = 1.4f },
        };
        static Breed Of(ICombatant u) { if (u is Mutant m && !(u is HumanEnemy)) { string n = m.Db?.Name ?? m.Name; for (int i = 0; i < Breeds.Length; i++) if ((object)Breeds[i].Name == (object)n || Breeds[i].Name == n) return Breeds[i]; } return null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { foreach (var b in Breeds) { b.On = b.Tried = false; b.Model = null; b.Thin = null; } Forget(); }
        public static void Forget() { Bodies.Clear(); foreach (var b in Breeds) if (b.Model == null) b.Tried = false; }

        // ---- one of them ----
        struct Foot { public bool Up; public float X, Y, Yaw, FromX, FromY, FromYaw, ToX, ToY, T, Long, Lift, Heel; }
        sealed class Body
        {
            public float At = -9f, X, Y, Vx, Vy, Fast, Yaw, Turn, Phase, Hunt, Life, SinceLift = 1f, Px, Py, Look, LookTo, LookNext, Growl = -9f, Hurt = -9f, Struck = -9f, Died = -9f, Fall, Fly, Landed = -9f, Arc, Quick; public int Hp, Seed, Beat; public bool Set, Has, Dead, Aloft, Fresh = true, New = true; public string Kind; public Breed Of;
            public readonly Foot[] Feet = new Foot[Limbs]; public Spring Up, Fwd, Side, Roll, Pitch, Head, Bend, Sway, Lift, Mane; public Act Now; public readonly P[] V = new P[512], N = new P[512]; public readonly P[][] Joint = { new P[4], new P[4], new P[4], new P[4] }; public readonly P[] Claw = new P[Limbs], Elbow = new P[Limbs]; public readonly bool[] Torn = new bool[Limbs]; public readonly Spring[] Blade = new Spring[2]; public readonly float[] Reach = new float[2];
        }
        static readonly Dictionary<Mutant, Body> Bodies = new Dictionary<Mutant, Body>();
        static float Wrap(float a) => LiveGaunt.Wrap(a); static float Ease(float t) => LiveGaunt.Ease(t); static P Turned(P p, float yaw) => LiveGaunt.Turned(p, yaw);
        static float Odd(Body b, int salt) { uint h = (uint)(b.Seed * 73856093 ^ b.Beat * 19349663 ^ salt * 83492791); h ^= h >> 13; h *= 1274126177u; h ^= h >> 16; return (h & 0xffff) / 32767.5f - 1f; }          // chance of its own: the game's dice must not feel that it is drawn

        // speeds are in units a second in the stretched space (32 = a tile; up and down the screen counts double)
        static float Pace(float v) => Mathf.Clamp01((v - 40f) / 45f);          // 0 walking, 1 hunting
        static float Travel(Breed k, float v) => Mathf.Lerp(k.WalkTravel, k.RunTravel, Pace(v)) * Mathf.Lerp(0.7f, 1f, Mathf.Clamp01(v / 30f));
        static float Duty(Breed k, float v) => v < 96f ? Mathf.Lerp(k.WalkDuty, k.RunDuty, Pace(v)) : Mathf.Lerp(k.RunDuty, 0.24f, Mathf.Clamp01((v - 96f) / 200f));

        static Body Tick(Mutant m, Breed kind, Model model, float now)
        {
            if (!Bodies.TryGetValue(m, out var b)) { if (Bodies.Count > 60) Bodies.Clear(); Bodies[m] = b = new Body { Seed = CombatantUtil.StableId(m) & 0xffff }; } b.Of = kind; if (b.Set && now == b.At) return b;
            var (cx, cy) = Rt.Centre(m); float x = cx * Unit, y = -cy * Unit / Sin, dt = now - b.At, jump = Mathf.Abs(x - b.X) + Mathf.Abs(y - b.Y) * Sin; b.Has = LiveMutants.Prey(m, cx, cy, out float px, out float py); if (b.Has) { b.Px = px * Unit; b.Py = -py * Unit / Sin; }
            string play = null; float start = 0f; if (m.IsAlive() && MutantAttack.ClipOf(m, out string k, out start)) play = k; bool stands = !b.Set || dt < 0f || dt > 0.4f || jump > (play == "pounce" ? 6f : 1.4f) * Unit;
            if (!m.IsAlive())
            {
                if (!b.Dead) { bool seen = b.Set && dt >= 0f && dt < 0.4f; if (!seen) Stand(b, m, model, x, y); b.Dead = true; b.Kind = null; b.Aloft = false; b.Died = seen ? now : now - 9f; for (int i = 0; i < Limbs; i++) { ref var f = ref b.Feet[i]; f.FromX = f.X; f.FromY = f.Y; f.FromYaw = f.Yaw; } }
                Fallen(b, model, now); b.Quick = 1f - Mathf.Exp(-Mathf.Clamp(dt, 0f, 0.4f) / 0.045f); b.At = now; return b;
            }
            if (stands || b.Dead) { Stand(b, m, model, x, y); dt = 0f; }
            if (play != null && (play != b.Kind || Mathf.Abs(start - b.Struck) > 0.2f)) b.Struck = start; b.Kind = play;          // (a friend's snapshots wobble by a few hundredths: it keeps its first)
            if (m.Hp < b.Hp && dt > 0f && now - b.Hurt > 0.18f) Flinch(b, now); b.Hp = m.Hp;
            if (dt > 0f) { int n = Mathf.Clamp(Mathf.CeilToInt(dt * 60f - 0.01f), 1, 24); float sx = b.X, sy = b.Y; for (int i = 1; i <= n; i++) Move(b, m, model, sx + (x - sx) * i / n, sy + (y - sy) * i / n, dt / n, now - dt + dt * i / n); }
            var want = Attack(b, now); b.Now = b.Fresh ? want : Act.Mix(b.Now, want, 1f - Mathf.Exp(-Mathf.Clamp(dt, 0f, 0.4f) / (play != null ? 0.014f : 0.11f))); b.Fresh = false; b.Quick = 1f - Mathf.Exp(-Mathf.Clamp(dt, 0f, 0.4f) / 0.045f); if (dt <= 0f) b.New = true; b.At = now; return b;
        }
        static void Stand(Body b, Mutant m, Model model, float x, float y)
        {
            bool first = !b.Set; b.Set = b.Fresh = true; b.Dead = b.Aloft = false; b.Fall = b.Fly = b.Arc = 0f; b.X = x; b.Y = y; b.Vx = b.Vy = b.Fast = b.Turn = 0f; b.Up = b.Fwd = b.Side = b.Roll = b.Pitch = b.Head = b.Bend = b.Sway = b.Lift = b.Mane = default; b.Hp = m.Hp; b.Hunt = m.IsAggroed ? 1f : 0f; b.Mane.X = b.Hunt; b.Growl = b.Landed = -9f; b.Up.X = Mathf.Lerp(b.Of.LowWalk, b.Of.LowRun, b.Hunt);
            if (m.IsAggroed && b.Has) b.Yaw = Mathf.Atan2(b.Py - y, b.Px - x); else if (first) b.Yaw = UnitSprites.Flipped(m) ? Mathf.PI : 0f;
            for (int k = 0; k < Limbs; k++) Plant(b, model, k);
        }
        static void Plant(Body b, Model model, int k) { var h = Turned(model.J[k][3], b.Yaw); b.Feet[k] = new Foot { X = b.X + h.x, Y = b.Y + h.y, Yaw = b.Yaw }; }
        static void Flinch(Body b, float now)
        {
            b.Hurt = now; float from = b.Has ? Wrap(Mathf.Atan2(b.Py - b.Y, b.Px - b.X) - b.Yaw) : 0f, side = Mathf.Sin(from), light = 1.35f - 0.5f * b.Of.Heavy; b.Beat++;          // knocked away from where it is hurt from: the back buckles, the head jerks, it does not stop
            b.Side.V -= side * 70f * light; b.Roll.V += side * 2.4f * light; b.Fwd.V -= Mathf.Cos(from) * 60f * light; b.Pitch.V -= 1.5f * Mathf.Cos(from) * light; b.Bend.V -= 4.5f * light; b.Head.V += (side >= 0f ? -1f : 1f) * 10f; b.Up.V -= 40f * light; b.LookNext = 0f;
        }

        /// <summary>Where a foot stands under it. Gather: a body built standing spread draws its feet in under itself as it moves off.</summary>
        static P Home(Body b, Model m, int k) { var j = m.J[k][3]; float to = m.J[k][0].x + (k < 2 ? 1f : -3f) * m.K; j.x += (to - j.x) * b.Of.Gather * Mathf.Clamp01(b.Fast / 40f); return j; }
        static void Move(Body b, Mutant m, Model model, float x, float y, float dt, float now)
        {
            var o = b.Of; b.Life += dt; b.SinceLift += dt; float soft = 1f - Mathf.Exp(-dt / 0.05f), ax = b.Vx, ay = b.Vy; b.Vx += ((x - b.X) / dt - b.Vx) * soft; b.Vy += ((y - b.Y) / dt - b.Vy) * soft; b.X = x; b.Y = y; float v = Mathf.Sqrt(b.Vx * b.Vx + b.Vy * b.Vy); b.Fast += (v - b.Fast) * (1f - Mathf.Exp(-dt / 0.12f));
            bool going = v > 10f && b.Kind != "pounce"; if (m.IsAggroed && b.Hunt <= 0f && b.Kind == null) b.Growl = now; b.Hunt = Mathf.MoveTowards(b.Hunt, m.IsAggroed ? 1f : 0f, dt / 0.5f);
            float want = b.Yaw; if (b.Kind == "pounce" && b.Aloft) { if (v > 30f) want = Mathf.Atan2(b.Vy, b.Vx); } else if (going && b.Kind == null) want = Mathf.Atan2(b.Vy, b.Vx); else if ((b.Kind != null || m.IsAggroed) && b.Has) want = Mathf.Atan2(b.Py - y, b.Px - x);
            float off = Wrap(want - b.Yaw), top = 6.5f - 1.5f * o.Heavy, rate = Mathf.Clamp(off * 8f, -top, top); b.Turn += (rate - b.Turn) * (1f - Mathf.Exp(-dt / 0.07f)); b.Yaw = Wrap(b.Yaw + b.Turn * dt); float c = Mathf.Cos(b.Yaw), s = Mathf.Sin(b.Yaw), dx = going ? b.Vx / v : c, dy = going ? b.Vy / v : s;

            // ---- the leap: off the ground from the moment the game sends it off until the hit ----
            bool aloft = false; float since = now - b.Struck; if (b.Kind == "pounce" && MutantAttack.Anim(o.Name, "pounce") is GameData.AttackAnim leap) { float off0 = MutantAttack.LaunchMs(leap.Ms, leap.Travel) / 1000f, down = leap.ContactMs / 1000f; aloft = since >= off0 && since < down; float q = Mathf.Clamp01((since - off0) / (down - off0)); b.Arc = aloft ? o.Arc * 4f * q * (1f - q) : 0f; } else b.Arc = 0f;
            if (b.Aloft && !aloft) { b.Landed = now; b.Up.V -= 90f + 60f * o.Heavy; b.Pitch.V += 1.5f; b.Phase = 0f; for (int k = 0; k < Limbs; k++) { Plant(b, model, k); var r = Turned(new P(k < 2 ? 4f : -2f, 0f, 0f), b.Yaw); b.Feet[k].X += r.x; b.Feet[k].Y += r.y; } } b.Aloft = aloft; b.Fly = Mathf.MoveTowards(b.Fly, aloft ? 1f : 0f, dt / (aloft ? 0.05f : 0.07f));

            // ---- the feet ----
            float duty = Duty(o, v), travel = Travel(o, v), cycle = travel / duty, pace = Pace(v); if (going) b.Phase = Mathf.Repeat(b.Phase + v * dt / cycle, 1f); int up = 0; for (int k = 0; k < Limbs; k++) if (b.Feet[k].Up) up++; float worst = 0f; int next = -1;
            if (!aloft) for (int k = 0; k < Limbs; k++)
            {
                ref var f = ref b.Feet[k]; float ph = Mathf.Repeat(b.Phase - Mathf.Lerp(o.Steps[k], o.Runs[k], pace), 1f); var home = Turned(Home(b, model, k), b.Yaw);          // 0: it comes down; duty: it leaves the ground
                if (!f.Up)
                {
                    float ex = f.X - x - home.x, ey = f.Y - y - home.y, far = Mathf.Sqrt(ex * ex + ey * ey), behind = -(ex * dx + ey * dy); f.T += dt;
                    if (going && ph >= duty && ph < 1f - (1f - duty) * 0.25f && behind > -travel * 0.2f || far > travel * 0.5f + 6f) { Lift(b, k, going ? Mathf.Clamp((1f - Mathf.Max(ph, duty)) * cycle / v, 0.12f, 0.40f) : 0.22f, Mathf.Lerp(2.4f, 4.0f, pace)); up++; continue; }
                    if (!going) { far += 9f * Mathf.Abs(Wrap(f.Yaw - b.Yaw)); if (far > 5f && far > worst) { worst = far; next = k; } }
                    f.Heel = going ? 0.65f * Mathf.Pow(Mathf.Clamp01(behind / (travel * 0.55f)), 2f) : f.Heel * (1f - Mathf.Clamp01(dt / 0.1f)); continue;
                }
                f.T += dt / f.Long; float left = Mathf.Max(0f, 1f - f.T) * f.Long; if (f.T < 0.85f) { var h = Turned(Home(b, model, k), b.Yaw + Mathf.Clamp(b.Turn * left, -0.6f, 0.6f)); float lead = going ? travel * 0.5f : 0f, tx = x + b.Vx * left + h.x + dx * lead, ty = y + b.Vy * left + h.y + dy * lead, mind = f.T < 0.1f ? 1f : 1f - Mathf.Exp(-dt / 0.05f); f.ToX += (tx - f.ToX) * mind; f.ToY += (ty - f.ToY) * mind; }
                float e = Ease(f.T); f.X = Mathf.Lerp(f.FromX, f.ToX, e); f.Y = Mathf.Lerp(f.FromY, f.ToY, e); f.Yaw = f.FromYaw + Wrap(b.Yaw - f.FromYaw) * e; if (f.T < 1f) continue;
                f.Up = false; f.T = f.Heel = 0f; float hard = Mathf.Clamp01(v / 100f) * o.Heavy; b.Up.V -= (k < 2 ? 34f : 14f) * hard; b.Roll.V += (k % 2 == 0 ? -1f : 1f) * (k < 2 ? 0.8f : 0.4f) * hard; if (k < 2) b.Pitch.V += 0.5f * hard;
            }
            if (!aloft && next >= 0 && up < (b.Kind != null ? 2 : 1) && b.SinceLift > 0.06f) Lift(b, next, 0.22f, 2.4f);

            // ---- the trunk ----
            float w = 6.2831853f * b.Phase, run = Mathf.Clamp01((v - 30f) / 60f) * (going ? 1f : 0f), walk = Mathf.Clamp01(v / 30f) * (1f - run) * (going ? 1f : 0f), pull = ((b.Vx - ax) * c + (b.Vy - ay) * s) / dt, lean = Mathf.Clamp(b.Turn, -4f, 4f), bound = o.Bound * run;
            b.Roll.Go(Mathf.Cos(w - 1.2f) * o.Rock * (0.05f * walk + 0.03f * run) - lean * 0.035f, 2.6f, 0.6f, dt); b.Side.Go(Mathf.Cos(w - 1.2f) * o.Rock * 1.0f * walk, 2.4f, 0.6f, dt); b.Fwd.Go(Mathf.Clamp(-pull * 0.010f, -4f, 4f), 2.4f, 0.55f, dt);
            b.Pitch.Go(Mathf.Clamp(-pull * 0.0003f, -0.10f, 0.10f) + 0.10f * bound * Mathf.Sin(w - 2.0f), 3.2f, 0.55f, dt); b.Bend.Go(0.34f * bound * Mathf.Sin(w + 0.4f) + 0.05f * run * (1f - o.Bound) * Mathf.Sin(2f * w), 4f, 0.7f, dt);          // the back gathers and stretches
            b.Up.Go(Mathf.Lerp(o.LowWalk, o.LowRun, Mathf.Max(b.Hunt, run)) + 0.3f * Mathf.Sin(b.Life * 1.7f + b.Seed) * (1f - run) + 1.6f * bound * Mathf.Sin(w - 0.9f), 2.9f, 0.55f, dt); b.Head.Go(0f, 2.8f, 0.4f, dt);
            for (int k = 0; k < 2; k++) { ref var f = ref b.Feet[k]; float rel = b.Reach[k]; b.Blade[k].Go((f.Up ? -0.35f : 1f - Mathf.Min(1.4f, Mathf.Abs(rel) * 0.09f)) * o.Blade * Mathf.Clamp01(0.35f + v / 40f), 5f, 0.7f, dt); }          // a blade rides up while its leg carries, and sinks when it swings
            bool set = b.Kind == "pounce" && !aloft && since < 0.45f; float t2 = b.Life * (set ? 9f : 1.5f + b.Hunt) + b.Seed; b.Sway.Go(o.TailSway * (0.28f + (set ? 0.22f : 0f)) * Mathf.Sin(t2) * (1f - 0.6f * run) - lean * 0.12f, 2.2f, 0.45f, dt); b.Lift.Go(Mathf.Lerp(o.TailCalm, o.TailHunt, Mathf.Max(b.Hunt * 0.7f, run)) + (aloft ? 0.25f : 0f), 1.8f, 0.5f, dt);
            b.Mane.Go(set ? 1.15f : b.Kind != null ? 1.05f : b.Hunt, 2.6f, 0.45f, dt);

            // ---- the head: it has eyes. Calm it looks round slowly and holds; hunting it never lets go of you ----
            if (b.Hunt > 0.3f && b.Has) { var n = Turned(model.Neck, b.Yaw); b.LookTo = Mathf.Clamp(Wrap(Mathf.Atan2(b.Py - y - n.y, b.Px - x - n.x) - b.Yaw), -0.95f, 0.95f); }
            else if (b.Life >= b.LookNext) { b.Beat++; b.LookTo = 0.6f * Odd(b, 1); b.LookNext = b.Life + 1.6f + 0.9f * Odd(b, 2); }
            b.Look += (b.LookTo - b.Look) * (1f - Mathf.Exp(-dt / (b.Hunt > 0.3f ? 0.07f : 0.28f)));
        }
        static void Lift(Body b, int k, float time, float high) { ref var f = ref b.Feet[k]; b.Beat++; f.Up = true; f.T = 0f; f.Long = time * (1f + 0.05f * Odd(b, 3)); f.Lift = high * (k < 2 ? 1f : 0.8f) * (1f + 0.12f * Odd(b, 4)); f.FromX = f.ToX = f.X; f.FromY = f.ToY = f.Y; f.FromYaw = f.Yaw; b.SinceLift = 0f; }

        // ---- the attacks, at the game's own times (only read here) ----
        static Act Attack(Body b, float now)
        {
            var o = b.Of; float t = now - b.Struck; if (b.Kind != null && MutantAttack.Anim(o.Name, b.Kind) is GameData.AttackAnim a)
            {
                float hit = a.ContactMs / 1000f, all = a.TotalMs / 1000f; if (b.Kind == "spit") return Spit(t, hit, all); if (b.Kind == "pounce") return Leap(b, t, MutantAttack.LaunchMs(a.Ms, a.Travel) / 1000f, hit, all);
                bool two = b.Kind == "bite2"; float side = (b.Seed & 1) == 0 ? 1f : -1f, go = hit - 0.11f, up = go * 0.6f; Act wind = two ? o.Wind2 : o.Wind, bite = two ? o.Bite2 : o.Bite; wind.Turn *= side; wind.Tilt *= side; wind.Twist *= side; bite.Turn *= side; bite.Tilt *= side; bite.Twist *= side;
                if (t < up) { var w = Act.Mix(default, wind, Ease(t / up)); w.Open = wind.Open * Ease(t / (up * 0.8f)); return w; } if (t < go) { wind.Fwd -= 1.5f * (t - up) / (go - up); return wind; }
                wind.Fwd -= 1.5f; if (t < hit) { float q = (t - go) / 0.11f; var w = Act.Mix(wind, bite, q * q); w.Open = q < 0.72f ? 1f : Mathf.Lerp(1f, bite.Open, (q - 0.72f) / 0.28f); w.Paw = Mathf.Max(wind.Paw * (1f - q * q), 4f * Mathf.Sin(Mathf.PI * q)); return w; }
                float s = t - hit, tear = Mathf.Min(0.34f, (all - hit) * 0.7f), pull = two ? o.Tear2 : o.Tear; if (s < tear) { float q = s / tear, w = Mathf.Sin(s * 44f) * (1f - 0.5f * q) * Mathf.Clamp01(s / 0.04f) * pull; var h = bite; h.Turn = bite.Turn * (1f - q) + 0.42f * w * side; h.Tilt = bite.Tilt * (1f - q) - 0.38f * w * side; h.Twist = bite.Twist * (1f - q) + 0.14f * w * side; h.Fwd -= 11f * q * q; h.Nod -= 0.12f * q; h.Step = bite.Step * (1f - 0.4f * q); return h; }          // it has hold, and tears
                bite.Fwd -= 11f; bite.Nod -= 0.12f; bite.Turn = bite.Tilt = bite.Twist = 0f; bite.Step *= 0.6f; float r = Mathf.Clamp01((s - tear) / Mathf.Max(0.15f, all - hit - tear)); var end = Act.Mix(bite, default, Ease(r)); end.Open = 0.3f * Mathf.Sin(Mathf.PI * r); end.Paw = 2.5f * Mathf.Sin(Mathf.PI * r); return end;
            }
            float g = now - b.Growl; if (g < 0.95f) { float q = Ease(g / 0.18f) * (1f - Ease((g - 0.65f) / 0.30f)); return new Act { Open = 0.6f * q, Low = -1.5f * q, Nod = 0.06f * q, Turn = 0.03f * q * Mathf.Sin(g * 60f) }; }          // it has seen you: a snarl
            return default;
        }
        /// <summary>He draws his neck back and up, holds as it comes up his throat, throws his head at you with the mouth wide, and hangs there dripping.</summary>
        static Act Spit(float t, float hit, float all)
        {
            var back = new Act { Open = 0.1f, Fwd = -5f, Low = 0.5f, Nod = -0.45f, Rear = 0.16f }; var out_ = new Act { Open = 1.3f, Fwd = 7f, Low = -1.5f, Nod = 0.10f, Rear = -0.08f, Step = 3f }; float go = hit - 0.08f; if (t < go * 0.65f) return Act.Mix(default, back, Ease(t / (go * 0.65f)));
            if (t < go) { back.Fwd -= 1f; back.Nod += 0.05f * Mathf.Sin(t * 60f); return back; } if (t < hit) { float q = (t - go) / 0.08f; return Act.Mix(back, out_, q * q); } return t < hit + 0.12f ? out_ : Act.Mix(out_, default, Ease((t - hit - 0.12f) / Mathf.Max(0.1f, all - hit - 0.12f)));
        }
        /// <summary>It sinks, holds with its haunches working under it, and goes; mouth open and claws out in the air; it comes down with its front feet on you.</summary>
        static Act Leap(Body b, float t, float off, float hit, float all)
        {
            float sink = off * 0.55f; var low = new Act { Open = 0.25f, Fwd = -7f, Low = -7.5f * b.Of.Sink, Nod = -0.06f, Rear = -0.16f }; if (t < sink) return Act.Mix(default, low, Ease(t / sink));
            if (t < off) { low.Twist = 0.10f * Mathf.Sin((t - sink) * 42f); low.Fwd -= 2f * (t - sink) / (off - sink); return low; }
            var up = new Act { Open = 1f, Fwd = 2f, Nod = -0.05f, Rear = 0.40f }; var down = new Act { Open = 1f, Fwd = 5f, Low = -1f, Nod = 0.16f, Rear = -0.22f }; if (t < hit) { float q = (t - off) / (hit - off); return q < 0.35f ? Act.Mix(low, up, Ease(q / 0.35f)) : Act.Mix(up, down, Ease((q - 0.35f) / 0.65f)); }
            var land = new Act { Open = 0f, Fwd = 5f, Low = -5f, Nod = 0.26f, Rear = -0.16f, Step = 5f }; float s = t - hit; if (s < 0.10f) return Act.Mix(down, land, s / 0.10f); if (s < 0.24f) { land.Turn = 0.22f * Mathf.Sin((s - 0.10f) * 45f); return land; } return Act.Mix(land, default, Ease((s - 0.24f) / Mathf.Max(0.1f, all - hit - 0.24f)));
        }

        /// <summary>Dead: the front legs fold, it goes over on its side and lies there, legs out, mouth open.</summary>
        static void Fallen(Body b, Model m, float now)
        {
            float t = now - b.Died, side = (b.Seed & 1) == 0 ? 1f : -1f, chest = Ease(t / 0.28f), over = Ease((t - 0.16f) / 0.42f), thud = t > 0.58f ? Mathf.Exp(-(t - 0.58f) * 10f) * Mathf.Abs(Mathf.Sin((t - 0.58f) * 15f)) : 0f; b.Fall = over; b.Vx = b.Vy = b.Turn = b.Arc = 0f; b.Fly = 0f; b.Kind = null;
            float lie = m.Mid.z - b.Of.Lies * m.K; b.Pitch.X = 0.26f * chest * (1f - over); b.Up.X = Mathf.Lerp(b.Up.X, -(5f * m.K * chest * (1f - over) + lie * over) + 1.2f * thud, Mathf.Clamp01(t / 0.12f)); b.Roll.X = side * 1.36f * over; b.Side.X = 0f; b.Fwd.X = 3f * chest; b.Bend.X = -0.22f * over; b.Head.X = 0f; b.Look = Mathf.Lerp(b.Look, 0f, over); b.Sway.X = Mathf.Lerp(b.Sway.X, 0.18f * side, over); b.Lift.X = Mathf.Lerp(b.Lift.X, 0f, over); b.Mane.X = 0.35f + 0.65f * (1f - over); b.Blade[0].X = b.Blade[1].X = 0f;
            var still = new Act { Open = 0.55f, Nod = -0.05f }; b.Now = t > 3f ? still : Act.Mix(b.Now, still, 0.12f);
            for (int k = 0; k < Limbs; k++)
            {
                ref var f = ref b.Feet[k]; f.Up = false; f.Heel = 0f; var j = m.J[k]; float q = Ease((t - 0.08f) / 0.5f); bool above = j[3].y * side > 0f; var to = Turned(new P(j[0].x + (k < 2 ? (above ? 9f : 4f) : (above ? -8f : -3f)) * m.K, side * (above ? 15.5f : 12.5f) * m.K, 0f), b.Yaw); f.X = Mathf.Lerp(f.FromX, b.X + to.x, q); f.Y = Mathf.Lerp(f.FromY, b.Y + to.y, q); f.Yaw = f.FromYaw + side * 0.8f * q;
            }
        }

        // ---- the pose ----
        static readonly M[] Turns = new M[16], Rings = new M[16], Tails = new M[3]; static readonly P[] TailAt = new P[3]; static M _trunk, _hind; static P _at, _waist;
        static P OnTrunk(Model m, P p) => _trunk * (p - m.Mid) + m.Mid + _at; static P OnHind(Model m, P p) => _hind * (p - m.Waist) + _waist;
        static void Pose(Body b, Model m)
        {
            ref var a = ref b.Now; bool dead = b.Dead; _trunk = M.Sz(a.Twist) * M.Sx(b.Roll.X) * M.Sy(b.Pitch.X - a.Rear); _at = new P(b.Fwd.X + a.Fwd, b.Side.X, b.Up.X + a.Low + b.Arc); _waist = OnTrunk(m, m.Waist); _hind = _trunk * M.Sz(-1.3f * a.Twist) * M.Sy(b.Bend.X + (a.Rear > 0f && b.Fly < 0.5f ? 0.5f * a.Rear : 0f)); var mid = M.Half(_trunk, _hind);
            for (int k = 0; k < Limbs; k++) Leg(b, m, k); b.New = false; for (int i = 0; i < 16; i++) Rings[i] = i % 4 == 0 ? Turns[i] : M.Half(Turns[i - 1], Turns[i]);
            M still = M.Sx(b.Roll.X * (dead ? 1f : 0.25f)) * M.Sy(b.Pitch.X * (dead ? 1f : 0.3f)), head = still * M.Sz(b.Look * (b.Kind == null ? 1f : 0.5f) + a.Turn + 0.05f * b.Head.X) * M.Sy(a.Nod + (dead ? 0f : 0.04f * (1f - b.Hunt) * Mathf.Sin(b.Life * 1.1f))) * M.Sx(a.Tilt), half = M.Half(_trunk, head), lower = head * M.Sy(b.Of.Jaw * a.Open + (dead ? 0f : 0.03f * Mathf.Sin(b.Life * 2.6f)));          // the head keeps level while the shoulders work
            var neck = OnTrunk(m, m.Neck); if (!dead) neck.z -= 0.6f * (b.Up.X - Mathf.Lerp(b.Of.LowWalk, b.Of.LowRun, b.Hunt)); var hinge = head * (m.Down - m.Neck) + neck;
            var tail = _hind; var at = OnHind(m, m.Tail[0]); for (int i = 0; i < 3; i++) { float late = b.Sway.X * (i == 0 ? 1f : 1.25f) + (i == 0 || dead ? 0f : 0.10f * b.Of.TailSway * Mathf.Sin(b.Life * 1.9f - i * 1.1f)); tail = tail * M.Sz(late) * M.Sy(b.Lift.X * (i == 0 ? 1f : i == 1 ? 0.55f : -1.1f)); Tails[i] = tail; TailAt[i] = at; at = tail * (m.Tail[i + 1] - m.Tail[i]) + at; if (dead) at.z = Mathf.Max(at.z, 0.8f); }
            int bone = -1, ring = 0; M t = default; float px = 0f, py = 0f, pz = 0f, qx = 0f, qy = 0f, qz = 0f;
            for (int i = 0; i < m.V.Length; i++)
            {
                int n = m.Bone[i]; if (n != bone || m.Ring[i] != ring)
                {
                    bone = n; ring = m.Ring[i]; P from, to; switch (n)
                    {
                        case 0: if (ring != 0) { t = mid; from = m.Waist; to = _waist; } else { t = _trunk; from = m.Mid; to = m.Mid + _at; } break; case 1: t = half; from = m.Neck; to = neck; break; case 2: t = head; from = m.Neck; to = neck; break; case 4: t = lower; from = m.Down; to = hinge; break;
                        case 21: case 22: int s = n == 22 ? 0 : 1; t = _trunk; from = m.Mid; to = m.Mid + _at + _trunk * new P(-b.Reach[s] * 0.10f, 0f, b.Blade[s].X); break; case 23: case 24: case 25: t = Tails[n - 23]; from = m.Tail[n - 23]; to = TailAt[n - 23]; break; case 26: t = _hind; from = m.Waist; to = _waist; break;
                        default: int k = (n - 5) / 4, l = (n - 5) % 4; t = ring != 0 ? Rings[n - 5] : Turns[n - 5]; from = m.J[k][l]; to = b.Joint[k][l]; break;
                    }
                    px = from.x; py = from.y; pz = from.z; qx = to.x; qy = to.y; qz = to.z;
                }
                float x = m.V[i].x - px, y = m.V[i].y - py, z = m.V[i].z - pz; ref var v = ref b.V[i]; v.x = t.a * x + t.b * y + t.c * z + qx; v.y = t.d * x + t.e * y + t.f * z + qy; v.z = t.g * x + t.h * y + t.i * z + qz; x = m.N[i].x; y = m.N[i].y; z = m.N[i].z; ref var w = ref b.N[i]; w.x = t.a * x + t.b * y + t.c * z; w.y = t.d * x + t.e * y + t.f * z; w.z = t.g * x + t.h * y + t.i * z;
            }
            // ---- the mane: each quill is one corner that turns about its root. Modelled standing up; it lies back along the body when it is calm ----
            if (m.Quill.Length == 0) return; bool gathers = b.Kind == "pounce" && !b.Aloft && b.At - b.Struck < 0.45f; for (int i = 0; i < m.Quill.Length; i++)
            {
                int q = m.Quill[i]; var root = m.Root[i]; float lay = -0.95f * (1f - b.Mane.X) + (gathers ? 0.20f * Mathf.Sin(b.At * 75f + i * 2.4f) : 0.03f * Mathf.Sin(b.Life * 3f + i * 1.7f) * b.Hunt); var tip = M.Sy(lay) * (m.V[q] - root); bool back = m.Bone[q] == 26; b.V[q] = (back ? _hind : _trunk) * tip + (back ? OnHind(m, root) : OnTrunk(m, root));
            }
        }
        static readonly P[] InAir = { new P(9f, -1f, 9f), new P(11f, 1f, 7f), new P(-11f, -1f, 5f), new P(-13f, 1f, 7f) };          // where the feet hang on the way: front paws out ahead, hind legs trailing
        static void Leg(Body b, Model m, int k)
        {
            var j = m.J[k]; var o = b.Joint[k]; float L1 = m.L[k][0], L2 = m.L[k][1], L3 = m.L[k][2]; bool front = k < 2; int t = k * 4; ref var f = ref b.Feet[k]; var a = front ? OnTrunk(m, j[0]) : OnHind(m, j[0]); var spot = Turned(new P(f.X - b.X, f.Y - b.Y, 0f), -b.Yaw); spot.z = j[3].z; if (front) { b.Reach[k] = spot.x - j[3].x; spot.x += b.Now.Step; spot.z += b.Now.Paw * (k == 0 ? 1f : 0.8f); }
            float heel = f.Heel + (front ? 0.06f * b.Now.Paw : 0f), lean = Mathf.Clamp((spot.x - j[3].x) * 0.022f, -0.45f, 0.45f); if (f.Up && b.Fly <= 0f) { float u = Mathf.Clamp01(f.T), arc = Mathf.Sin(Mathf.PI * u); spot.z += f.Lift * arc; heel = f.Heel * (1f - u) * (1f - u) + 0.40f * arc; } if (b.Fall > 0f) spot.z = Mathf.Lerp(spot.z, j[3].y * _trunk.h > 0f ? 5.5f : 2f, b.Fall);
            if (b.Fly > 0f) { var hang = _trunk * (j[3] - m.Mid) + m.Mid + _at + InAir[k] * m.K; spot = spot * (1f - b.Fly) + hang * b.Fly; heel = Mathf.Lerp(heel, front ? -0.3f : 1.1f, b.Fly); }
            var turn = b.Fall > 0f ? M.Sz(Wrap(f.Yaw - b.Yaw)) * M.Sx(b.Roll.X * 0.8f) : M.Sz(Wrap(f.Yaw - b.Yaw) * (1f - b.Fly)); var paw = turn * M.Sy(heel); var tip = new P(1.6f * m.K, 0f, -j[3].z); var d = spot + turn * tip - paw * tip; var e = d + turn * (M.Sy(heel * 0.55f - lean) * (j[2] - j[3])); if (!b.Dead && b.Fly < 0.5f) e.z = Mathf.Min(e.z, a.z - 5f * m.K); var r = e - a; float far = r.Length, max = (L1 + L2) * 0.988f, min = Mathf.Abs(L1 - L2) + 0.5f; b.Torn[k] = false;
            float near = (L1 + L2) * 0.55f * Mathf.Clamp01(5f * f.T) * Mathf.Clamp01(5f * (1f - f.T)); if (f.Up && far < near) { float down = Mathf.Sqrt(Mathf.Max(0f, near * near - r.x * r.x - r.y * r.y)) + r.z; if (down > 0f) { e.z -= down; d.z = Mathf.Max(d.z - down, j[3].z); r = e - a; far = r.Length; } }          // a swinging foot never folds up right under the hip: the knee would whip round
            if (far > max) { e = a + r * (max / far); e = d + (e - d).One * L3; r = e - a; far = r.Length; if (far > max) { b.Torn[k] = !f.Up && !b.Dead && b.Fly <= 0f; e = a + r * (max / far); d = e + (d - e).One * L3; r = e - a; far = max; } } if (far < min) { e = a + r.One * min; r = e - a; far = min; }
            float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var u1 = r * (1f / far); float sideways = j[1].y > 0f ? 1f : -1f; var pole = new P(front ? -1f : 1f, sideways * (front ? 0.22f : 0.40f), front ? 0.10f : -0.20f); pole = (pole - u1 * pole.Dot(u1)).One; pole = b.Elbow[k] = b.New ? pole : (b.Elbow[k] + (pole - b.Elbow[k]) * b.Quick).One; pole = (pole - u1 * pole.Dot(u1)).One;          // elbows back, knees forward and out (a folded one never stands up over the back); never in an instant
            b.Claw[k] = d + paw * tip; o[0] = a; o[1] = a + u1 * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along)); o[2] = e; o[3] = d; for (int i = 0; i < 3; i++) Turns[t + i] = M.Between(j[i + 1] - j[i], o[i + 1] - o[i]); Turns[t + 3] = paw;
        }

        // ---- in the scene (as LiveMaw.Show) ----
        sealed class Skin { public GameObject Go; public MeshRenderer R; public UnityEngine.Mesh Mesh; public UnityEngine.Material Lit, Flat; public Color Tint = Color.white; public Mutant Lying; public Mutant Who; public int Hole = -1, Look; }
        static readonly Dictionary<SpriteRenderer, Skin> Skins = new Dictionary<SpriteRenderer, Skin>();
        public static bool Drawn(ICombatant u) => Rt.On && Any && Of(u) is Breed b && Shown(b) && b.Get() != null;
        /// <summary>The cloak's dissolve, as today's sprite does it: the skin breaks up in squares, six steps from whole to gone (then the thin, whole shape stands there). Cut from its own skin the first time.</summary>
        static Texture2D Holed(Breed k, Model m, int look, int step)
        {
            if (step < 0) return m.Looks[look]; if (k.Thin == null) k.Thin = new Texture2D[m.Looks.Length][]; if (k.Thin[look] == null)
            {
                var thin = k.Thin[look] = new Texture2D[6]; var px = m.Looks[look].GetPixels32(); int w = m.Skin.width; for (int s = 0; s < 6; s++)
                {
                    var q = new Color32[px.Length]; for (int i = 0; i < q.Length; i++) { uint h = (uint)(i % w / 2 * 73856093 ^ i / w / 2 * 19349663); h ^= h >> 13; h *= 1274126177u; h ^= h >> 16; q[i] = px[i]; if ((h & 1023) < 1024 * (s + 0.5f) / 6f * 0.7f) q[i].a = 0; }
                    var t = thin[s] = new Texture2D(w, m.Skin.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(q); t.Apply();
                }
            }
            return k.Thin[look][step];
        }
        public static void Show(ICombatant u, SpriteRenderer marker, float tile, bool dying)
        {
            bool on = Drawn(u); Skins.TryGetValue(marker, out var s); if (!on && s == null) return; if (on) marker.enabled = false; else { if (s.Go != null && s.Go.activeSelf) { s.Go.SetActive(false); marker.enabled = !LiveGaunt.Drawn(u) && !LiveMaw.Drawn(u); } return; }
            var kind = Of(u); var model = kind.Get(); var m = (Mutant)u; if (s == null || s.Go == null)
            {
                s = Skins[marker] = new Skin { Go = new GameObject("LiveProwler"), Mesh = new UnityEngine.Mesh() }; s.Mesh.MarkDynamic(); s.Go.transform.SetParent(marker.transform, false); s.Go.AddComponent<MeshFilter>().sharedMesh = s.Mesh; s.R = s.Go.AddComponent<MeshRenderer>(); s.Go.AddComponent<LiveGun.OwnMesh>().Mesh = s.Mesh;
                var lit = Shader.Find("Universal Render Pipeline/2D/Mesh2D-Lit-Default"); var flat = Shader.Find("Sprites/Default"); if (lit != null) s.Lit = new UnityEngine.Material(lit); if (flat != null) s.Flat = new UnityEngine.Material(flat);          // (both can be seen through: the cloak)
            }
            float cloak = m.IsAlive() ? MutantAttack.CloakFade(m, Time.time) : 0f; int hole = MutantAttack.DissolveIndex(cloak); if (s.Who != m || s.Hole != hole) { if (s.Who != m) { s.Who = m; s.Look = NetWorld.LookOf(m, model.Looks.Length); } s.Hole = hole; var skin = Holed(kind, model, s.Look, hole); if (s.Lit != null) s.Lit.mainTexture = skin; if (s.Flat != null) s.Flat.mainTexture = skin; }
            if (!s.Go.activeSelf) s.Go.SetActive(true); if (!(dying && s.Lying != u) && s.Lying != u) using (Perf.Sec("live prowler")) { var b = Tick(m, kind, model, Time.time); Pose(b, model); LiveMaw.Build(b.V, b.N, b.Yaw, b.Dead, model, s.Mesh, cloak > 0.03f); s.Lying = b.Dead && Time.time - b.Died > 3.2f ? m : null; }          // (the killing blow still on its way: it holds as it is; a body at rest is not worked out again)
            float k = tile / Mathf.Max(0.01f, marker.transform.localScale.y); s.Go.transform.localScale = new Vector3(k, k, 1f); s.Go.transform.rotation = Quaternion.identity; s.Go.transform.localPosition = new Vector3(0f, -LiveMutants.Ground * k, 0f);
            var use = Lighting2D.On && s.Lit != null ? s.Lit : s.Flat; if (s.R.sharedMaterial != use) s.R.sharedMaterial = use; s.R.sortingOrder = marker.sortingOrder; s.R.sortingLayerID = marker.sortingLayerID; if (marker.color != s.Tint) { s.Tint = marker.color; s.Lit?.SetColor("_White", s.Tint); s.Flat?.SetColor("_Color", s.Tint); }          // the marker's own colour carries the cloak: 30% of him is left, as today
        }
        /// <summary>How much wider than a man's its ground shadow is; 0 = not drawn this way.</summary>
        public static float ShadowWidth(ICombatant u) { if (!Drawn(u) || !Bodies.TryGetValue((Mutant)u, out var b)) return 0f; float s = Mathf.Abs(Mathf.Sin(b.Yaw)); return Mathf.Lerp(2.2f, 1.4f, s * s) * (b.Of == Breeds[1] ? 1.25f : b.Of == Breeds[2] ? 0.8f : 1f); }

        // ---- for the harness and the films (ArtSource/mutants3d/maw_show.py) ----
        public static bool PoseNow(Mutant m, float now, UnityEngine.Mesh into = null) { if (!Drawn(m)) return false; var k = Of(m); var model = k.Get(); var b = Tick(m, k, model, now); Pose(b, model); if (into != null) LiveMaw.Build(b.V, b.N, b.Yaw, b.Dead, model, into, MutantAttack.CloakFade(m, now) > 0.03f); return true; }
        public static (bool planted, bool torn, float x, float y) FootOf(Mutant m, int k) { if (!Bodies.TryGetValue(m, out var b)) return default; var d = Turned(b.Claw[k], b.Yaw); return (!b.Feet[k].Up && b.Fly <= 0f && !(k < 2 && (b.Now.Paw > 0.2f || b.Now.Step > 0.2f)), b.Torn[k], (b.X + d.x) / Unit, -(b.Y + d.y) * Sin / Unit); }
        /// <summary>How open the mouth is, which way the body and the head point, how far the trunk is ahead of its place and above its rest (tiles), whether it is in the air, how far the quills stand (0 flat, 1 up).</summary>
        public static (float open, float body, float head, float fwd, float high, bool aloft, float mane) StateOf(Mutant m) => Bodies.TryGetValue(m, out var b) ? (b.Now.Open, b.Yaw, Wrap(b.Yaw + b.Look + b.Now.Turn), (b.Fwd.X + b.Now.Fwd) / Unit, (b.Up.X + b.Now.Low + b.Arc) / Unit, b.Aloft, b.Mane.X) : default;
        /// <summary>Which of its looks it wears, and of how many.</summary>
        public static (int look, int of) LookOf(Mutant m) { int n = Of(m)?.Get()?.Looks.Length ?? 0; return (NetWorld.LookOf(m, n), n); }
        public static int Corners(Mutant m, float[] into) { if (!Bodies.TryGetValue(m, out var b)) return 0; int n = b.Of.Get().V.Length; for (int i = 0; i < n; i++) { into[i * 3] = b.V[i].x; into[i * 3 + 1] = b.V[i].y; into[i * 3 + 2] = b.V[i].z; } return n; }
        /// <summary>How high the highest corner of the trunk and of the head lie, the lowest corner of all, and how far the head's middle wanders up and down (tiles).</summary>
        public static (float back, float head, float low, float nose) TopsOf(Mutant m) { if (!Bodies.TryGetValue(m, out var b)) return default; var model = b.Of.Get(); float back = -99f, head = -99f, low = 99f, sum = 0f; int n = 0; for (int i = 0; i < model.V.Length; i++) { float z = b.V[i].z; int q = model.Bone[i]; if (q == 0 || q == 26) back = Mathf.Max(back, z); else if (q == 2 || q == 4) head = Mathf.Max(head, z); if (q == 2) { sum += z; n++; } low = Mathf.Min(low, z); } return (back / Unit, head / Unit, low / Unit, sum / Mathf.Max(1, n) / Unit); }
    }
}
