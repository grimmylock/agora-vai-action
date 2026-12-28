// 2026-12-25 (Yan, on the previews: "everything feels much more alive now"; then "yes, the verger too"): the Scrap King and the Verger, posed instead of tilted.
// The weapon is a real 3D direction (shaft + blade) that swings round him, winds up behind him and drags through; the body answers it (steps, dips, throws his weight, hops) by moving whole pieces of his own
// sprite by whole pixels. Nothing is stretched and no arms are drawn. DuelPose is the pure maths, one per unit; DuelBody builds the body picture and cuts the weapon pictures (art: ArtSource/make_duel_art.py).
// 2026-12-26 (Yan: "add an alternate version of the scrap king to the game ... test with new moves"): only bosses with Boss.Fight.NewMoves use it (Testing Ground > "test with new moves"); everywhere else they fight as before.
// View only: it reads the swing on Melee.Charge (which the snapshot carries: DuelNet, KingHammer.FromNet), so a friend's mirror plays the same moves. Hits, reach and timing are Boss.cs's, untouched.
// 2026-12-26 (Yan: "Visor for now"): the Visor, a knife fighter: one hand on the knife, the other guards or is thrown back; he stands on his own crouch / lunge / stagger legs. His steps are real (DuelStep), so the picture adds no slide of its own.
// Units: sprite pixels, 16 a tile, x from the middle of the body, y up from the feet; angles in degrees, azimuth from the aim (+ = his left), elevation from the floor.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class DuelPose
    {
        public struct V { public float x, y, z; public V(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
            public static V operator +(V a, V b) => new V(a.x + b.x, a.y + b.y, a.z + b.z); public static V operator -(V a, V b) => new V(a.x - b.x, a.y - b.y, a.z - b.z); public static V operator *(V a, float k) => new V(a.x * k, a.y * k, a.z * k);
            public static float Dot(V a, V b) => a.x * b.x + a.y * b.y + a.z * b.z; public static V Cross(V a, V b) => new V(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); public V Unit() { float l = Mathf.Sqrt(Dot(this, this)); return l < 1e-6f ? new V(1f, 0f, 0f) : this * (1f / l); } }
        /// <summary>The weapon: the lower hand (z = how far behind him), the way the shaft points and the way the blade points, seen by the camera (z toward us).</summary>
        public struct Pose { public V H, D, F; }
        /// <summary>The body: chest sinks (Drop), head bows, weight (Lean -1/0/1), leg frame, twist, scarf (px, - = left behind), its lift, slide along the aim and hop (px).</summary>
        public struct Body { public int Drop, Bow, Lean, Leg, Tw, Sc, Lift; public float Sl, Hop; }
        struct Key { public float Az, El, R, H, Off; public Key(float az, float el, float r, float h, float off = 0f) { Az = az; El = el; R = r; H = h; Off = off; } }
        class Swing { public Key Co, Hit, Fo; public string Kind; public float S; public bool Whirl; public Swing(string kind, Key co, Key hit, Key fo, float s = 0f) { Kind = kind; Co = co; Hit = hit; Fo = fo; S = s; } }
        static Key K(float az, float el, float r, float h, float off = 0f) => new Key(az, el, r, h, off);
        static Swing Whirl() => new Swing("spin", K(0, 0, 6, 6.5f), K(0, 0, 6, 6.5f), K(0, 0, 6, 6.5f)) { Whirl = true };

        // coil, hit, follow-through per pose number (HeldPoseMath.Moves). Deep = aimed straight at us or away, where the plain arc would only show the weapon's edge.
        static readonly Swing[] KingSet = {
            new Swing("slam", K(-14, 150, 2, 14), K(8, -26, 7, 6), K(8, -32, 7, 5)), new Swing("heave", K(-150, 6, 4, 6.5f), K(24, -6, 6.5f, 5.5f), K(96, -4, 5, 5.5f)), new Swing("rise", K(-105, -12, 4.5f, 3.5f), K(12, 34, 6.5f, 9), K(60, 76, 3.5f, 15)),
            new Swing("pound", K(-10, 118, 1, 17), K(6, -48, 6, 7), K(6, -52, 6, 6)), new Swing("fling", K(-25, -158, 5, 5), K(0, 28, 8, 11), K(0, 50, 6, 14)), Whirl() };
        static readonly Swing[] KingDeep = {
            new Swing("slam", K(-42, 146, 2, 14), K(-18, -22, 7, 6), K(-16, -28, 7, 5)), null, new Swing("rise", K(100, -8, 4.5f, 3.5f), K(-38, 14, 6.5f, 8.5f), K(-80, 72, 3.5f, 14)),
            new Swing("pound", K(-48, 112, 1, 17), K(-16, -46, 6, 7), K(-15, -50, 6, 6)), new Swing("fling", K(-60, -150, 5, 5), K(-30, 26, 8, 11), K(-34, 50, 6, 14)), null };
        static readonly Swing[] KingUp = {      // away from us it lands on the far side of him, not under his feet
            new Swing("slam", K(-42, 146, 2, 14), K(-18, -6, 7, 9), K(-16, -6, 7, 8)), null, KingDeep[2], new Swing("pound", K(-48, 112, 1, 17), K(-16, -6, 6, 10), K(-15, -6, 6, 9)), KingDeep[4], null };
        static readonly Swing[] VergerSet = {
            new Swing("reap", default, default, default), new Swing("sweep", K(-150, 14, 3.5f, 8), K(22, -4, 6, 5.5f), K(82, -2, 5, 5.5f)), new Swing("rise", K(-105, -10, 4.5f, 3), K(12, 38, 6.5f, 9), K(62, 74, 4, 14)),
            new Swing("hook", K(8, 14, 10, 8), K(-34, -12, 3.5f, 5.5f), K(-56, -10, 3, 6)), new Swing("spin", K(-130, 8, 4, 7), K(382, -2, 7, 6), K(440, 0, 5.5f, 6), 0.26f), new Swing("low", K(-125, 2, 4, 4.5f), K(24, -9, 6.5f, 3), K(80, -7, 5.5f, 3)),
            new Swing("sweep", K(140, 12, 3.5f, 8), K(-22, -4, 6, 5.5f), K(-84, 2, 5, 6.5f)), new Swing("pound", K(-12, 108, 1, 17), K(6, -44, 6.5f, 7), K(6, -48, 6.5f, 6)), Whirl(),
            new Swing("fling", K(-145, 34, 4, 14), K(6, 12, 9, 9), K(28, 4, 7, 8)), new Swing("catch", K(8, 14, 9, 9), K(-50, 40, 5, 8), K(-70, 60, 4, 8)), new Swing("thrust", K(-6, 4, -4, 7), K(2, -2, 10, 7), K(4, -6, 9, 6.5f)),
            new Swing("bash", K(-20, 74, 2, 4), K(28, 66, 7, 4.5f), K(34, 60, 6, 4)), new Swing("rise", K(-125, -34, 4.5f, 6), K(16, 28, 6.5f, 8), K(66, 60, 4, 12)),
            new Swing("dash", K(-150, 14, 3.5f, 8), K(60, -5, 6.5f, 5), K(86, -2, 5, 5.5f)), new Swing("dash", K(130, -8, 4, 5), K(-60, 16, 6, 8), K(-84, 34, 4.5f, 11)) };
        static readonly Swing[] VergerDeep = { null, null, new Swing("rise", K(-100, -8, 4.5f, 3), K(38, 12, 6.5f, 8), K(82, 72, 4, 13)), null, null, new Swing("low", K(-96, 0, 4.5f, 4), K(24, -9, 6.5f, 3), K(80, -7, 5.5f, 3)), null,
            new Swing("pound", K(-48, 106, 1, 17), K(-18, -40, 6.5f, 7), K(-16, -44, 6.5f, 6)), null, null, null, null, null, new Swing("rise", K(-100, -30, 4.5f, 6), K(38, 12, 6.5f, 8), K(80, 60, 4, 12)), null, null };
        // the Visor (HeldPoseMath.Moves): backhand, rising cut, ice pick, thrust, spin, execution, jab, cross, feint
        static readonly Swing[] VisorSet = {
            new Swing("slash", K(135, 10, 5, 10, 60), K(-14, -4, 10, 8, 50), K(-70, -10, 7, 7, 40)), new Swing("low", K(-70, -38, 5, 2.5f), K(4, 48, 9, 12), K(24, 78, 7, 16)), new Swing("pick", K(-10, -52, 1, 19), K(0, -44, 9.5f, 8), K(2, -58, 9, 5)),
            new Swing("stab", K(-10, 0, -7, 7), K(0, 0, 11.5f, 8), K(0, -4, 10.5f, 7.5f)), new Swing("spin", K(120, 4, 5, 8, 30), K(-372, 0, 10, 8), K(-430, 0, 7, 8), 0.26f), new Swing("pick", K(-10, -50, -1, 21), K(0, -50, 9.5f, 5), K(0, -62, 9, 3)),
            new Swing("jab", K(-22, 4, 0, 6.5f), K(0, 2, 10.5f, 8.5f), K(0, 0, 10, 8)), new Swing("slash", K(118, -14, 5, 4.5f), K(-10, 18, 10, 10), K(-66, 34, 7, 12)), new Swing("feint", K(-20, 80, 4, 18), K(-62, 8, 5, 8), K(-66, 0, 5, 7)) };
        static readonly Swing[] VisorDeep = {      // the knife starts beside him, never hidden by him or over his visor
            null, new Swing("low", K(-78, -26, 6, 3), K(-24, 40, 8, 11), K(-50, 62, 7.5f, 13)), new Swing("pick", K(-58, -48, 5, 18, 40), K(-26, -44, 9.5f, 8), K(-22, -58, 9, 5)), new Swing("stab", K(-105, 0, 7, 7, 100), K(-14, 0, 11.5f, 8, 12), K(-14, -4, 10.5f, 7.5f, 12)), null,
            new Swing("pick", K(-50, -48, 5, 20, 40), K(-24, -50, 9.5f, 5), K(-22, -62, 9, 3)), new Swing("jab", K(-85, 4, 6.5f, 7, 75), K(-16, 2, 10.5f, 8.5f, 12), K(-16, 0, 9, 8, 12)), null, new Swing("feint", K(-62, 72, 6, 14), K(-62, 8, 5, 8), K(-66, 0, 5, 7)) };
        static readonly Swing[] VisorUp = { null, VisorDeep[1], new Swing("pick", K(-58, -48, 5, 18, 40), K(-26, 0, 9.5f, 11), K(-24, -8, 9, 8)), VisorDeep[3], null, new Swing("pick", K(-50, -48, 5, 20, 40), K(-26, 0, 9.5f, 11), K(-24, -8, 9, 8)), VisorDeep[6], null, VisorDeep[8] };
        static readonly float[] VisorStand = { 5.5f, 8f, -118, 1, Mathf.PI };
        /// <summary>His feet, per pose (sprite pixels): how far he winds up behind his spot, how far the blow carries him, the hop on the way in, the step to the side (DuelStep makes it real; the hop is only drawn).</summary>
        public static (float back, float hit, float hop, float side) TravelOf(int pose) => VisorSet[pose].Kind switch { "slash" => (-7f, 13f, 2f, 6f), "low" => (-6f, 13f, 8f, 5f), "pick" => (-7f, 13f, 0f, 0f), "stab" => (-9f, 17f, 1f, 0f), "jab" => (-6f, 11f, 2f, 6f), "spin" => (-5f, 13f, 3f, 0f), _ => (-4f, 6f, 2f, 6f) };
        public static float StrikeSeconds(int pose) => VisorSet[pose].S > 0f ? VisorSet[pose].S : 0.16f;

        // the Reap and his stance are given on the screen, per aim (right, down-right, down, up-right, up): hand x, y, the shaft's angle, its length on screen, the blade's roll. Down is held in his other hand's side (mirrored).
        static readonly float[][] ReapCo = { new[] { -3.4f, 15.6f, 208, 1, .3f }, new[] { -3.2f, 15.8f, 200, 1, .3f }, new[] { -1f, 16.8f, 172, 1, .3f }, new[] { -3.2f, 15.4f, 210, 1, .3f }, new[] { 1f, 15.8f, 242, .95f, .4f } };
        static readonly float[][] ReapHit = { new[] { 11.2f, 5f, -6, 1, -.3f }, new[] { 10f, 3.6f, -34, 1, -.35f }, new[] { 4.6f, 3f, -70, .92f, -.5f }, new[] { 10.4f, 9.4f, 26, 1, -.3f }, new[] { 5f, 13.6f, 72, .95f, -.75f } };
        static readonly float[][] ReapFo = { new[] { 9.2f, 3.6f, -17, 1, -.35f }, new[] { 8.2f, 2.6f, -50, 1, -.4f }, new[] { 3.2f, 2.2f, -92, .9f, -.55f }, new[] { 9.4f, 8f, 14, 1, -.35f }, new[] { 7f, 12.6f, 42, 1, -.6f } };
        static readonly float[][] VergerStand = { new[] { 6.4f, 5.4f, 99, 1, .3f }, new[] { 6.2f, 5.2f, 98, 1, .35f }, new[] { 6.4f, 5f, 95, 1, .35f }, new[] { 6f, 6.2f, 99, 1, .3f }, new[] { 6f, 6.2f, 97, 1, .3f } };
        static readonly float[] KingStand = { 4.5f, 5f, 66, 1, 0f };

        static Body B(int drop, int bow, int lean, int leg, float sl, int tw, float hop = 0f) => new Body { Drop = drop, Bow = bow, Lean = lean, Leg = leg, Sl = sl, Tw = tw, Hop = hop };
        static (Body co, Body hit) KindOf(string k) => k[0] == 'p' && k[1] == '_' ? SuitKind(k) : k switch
        {
            "sweep" => (B(1, 0, -1, 1, -2.5f, -1), B(1, 0, 1, 0, 4f, 1)), "low" => (B(2, 0, -1, 1, -2f, -1), B(2, 1, 1, 0, 4.5f, 1)), "rise" => (B(2, 1, -1, 1, -2f, -1), B(0, 0, 1, 2, 4.5f, 1, 3f)),
            "spin" => (B(1, 0, -1, 1, -1f, -1), B(1, 0, 1, 0, 4f, 1)), "reap" => (B(0, 0, -1, 1, -3.5f, -1), B(2, 1, 1, 0, 6f, 1)), "slam" => (B(0, 0, -1, 1, -3f, -1), B(2, 1, 1, 0, 4.5f, 1)),
            "pound" => (B(0, 0, -1, 0, -1.5f, -1), B(2, 1, 1, 0, 2.5f, 1)), "heave" => (B(2, 0, -1, 1, -3f, -1), B(1, 0, 1, 0, 4f, 1)), "fling" => (B(2, 1, -1, 1, -3.5f, -1), B(0, 0, 1, 0, 5f, 1, 2f)),
            "hook" => (B(1, 0, 1, 2, 4f, 1), B(1, 0, -1, 1, -2f, -1)), "catch" => (B(0, 0, 1, 2, 3f, 1), B(1, 0, -1, 1, -1.5f, -1)), "thrust" => (B(1, 0, -1, 1, -4f, -1), B(1, 1, 1, 2, 6.5f, 1)),
            "bash" => (B(2, 1, -1, 1, -4f, -1), B(1, 1, 1, 2, 7f, 1, 1f)), _ => (B(1, 0, -1, 1, -1f, -1), B(1, 0, 1, 2, 2f, 1)),      // dash: the rush itself carries him
        };

        // ---------------- state (one per drawn unit) ----------------
        public const int King = 0, Verger = 1, Visor = 2; public static readonly string[] Weapons = { "Sledgehammer", "VergerScythe", "SerratedTrenchKnife" };
        /// <summary>Which of them a pose set belongs to (Melee.Charge.PoseKey), -1 = none.</summary>
        public static int WhoOf(string poseKey) => poseKey == HeldPoseMath.KingPoses ? King : poseKey == HeldPoseMath.VergerPoses ? Verger : poseKey == HeldPoseMath.VisorPoses ? Visor : -1;
        static Swing[] SetOf(int who) => who >= Chop ? SuitSet(who) : who == King ? KingSet : who == Verger ? VergerSet : VisorSet;
        int _who; public int Who { get => _who; set { if (_who != value) { _who = value; _pose = _prev = -1; } } }      // another weapon's set: the swing in progress is not in it
        bool IsKing => Who == King; bool IsVerger => Who == Verger; public int Sheet;      // Sheet: 0 the Scrap King, 1 the Verger, 2 the Verger with his hat off, 3 the Visor
        public float Air; public V Off;                            // the Visor: how high a leap has him (tiles, set by the view); his other hand
        public Pose Now; public Body Stance; public bool Acting;   // Acting: the body has a picture of its own this frame; otherwise the unit's usual frames (idle, walk) are drawn
        public int Aim; public bool Left; public float SpinDeg; public bool Spins;
        int _pose = -1, _prev = -1; float _t0, _hit = -99f, _prevHit, _end, _go, _swung = -99f, _vel, _dx = 1f, _dy; bool _wind, _odd, _init, _strike; Pose _from; float _trem;
        public bool Striking(float now, float back) => _pose >= 0 && (SwingOf(_pose).Whirl ? _vel > 300f : now - back >= _go && now - back < _hit + 0.02f && now < _hit + 0.1f);

        /// <summary>One frame. `deg` = the aim on screen; `hitIn` = seconds to the next blow while he winds up (NaN when it is not known).</summary>
        public void Update(Melee.Charge c, float deg, float hitIn, float now, float dt)
        {
            _free = Real && Suit; if (Suit && _wind && c.SwingFrom < 0f) _let = now; Turn(deg); var st = IsKing ? HeldPoseMath.Style.King : IsVerger ? HeldPoseMath.Style.Verger : Who == Visor ? HeldPoseMath.Style.Visor : HeldPoseMath.Style.Chop; int n = SetOf(Who).Length, move = ((c.Move % n) + n) % n; float pace = Mathf.Max(0.1f, c.Pace);
            bool wind = c.SwingFrom >= 0f; float chop = HeldPoseMath.ChopOf(st, move) / pace, hitAt = c.SwungAt + HeldPoseMath.WindUp / pace + chop;
            if (wind && (!_wind || move != _pose)) Begin(move, Mathf.Min(now, c.SwingFrom), now);
            else if (!wind && c.SwungAt > _swung + 0.1f && !(_wind && move == _pose)) Begin(move, Mathf.Min(now, hitAt - chop), now);     // a swing with no wind-up of its own (the zigzag's later legs, the catch)
            var sw = _pose >= 0 ? SwingOf(_pose) : null; float s = sw != null && sw.S > 0f ? sw.S : chop;
            if (_pose >= 0)
            {
                if (wind) { _hit = float.IsNaN(hitIn) ? now + 9f : now + hitIn; _end = 0f; }
                else if (c.SwungAt > _swung + 0.1f) { if (!_wind || Suit) _hit = hitAt; else if (_hit > now + 2f) _hit = now + chop; }      // the counter's own time stands: in a quick string the pose clock runs late
                else if (_hit > now + (_wind ? 0f : 2f)) _pose = -1;                                 // the blow was called off
                if (!wind) _end = Mathf.Max(_end, _hit + (Suit ? HeldPoseMath.Follow : 0.35f));
                if (!wind && c.OpenUntil > _hit) _end = Mathf.Max(_end, c.OpenUntil); _go = Mathf.Max(_t0 + 0.1f, _hit - s); if (!wind && s > 0.3f) _go = _hit - s; if (_free && !SwingOf(_pose).Whirl) _go = RealGo();
                if (c.BrokenAt > _t0 && now - c.BrokenAt < 0.9f || !wind && now > _end + Tail) _pose = -1;
            }
            if (c.SwungAt > -50f) _swung = c.SwungAt; _wind = wind;
            bool whirling = _pose >= 0 && SwingOf(_pose).Whirl; _vel = whirling && (wind || now < _hit) ? Mathf.MoveTowards(_vel, 1250f, 4200f * dt) : _vel * Mathf.Exp(-dt / 0.3f);
            SpinDeg = whirling || _vel > 60f ? SpinDeg + _vel * dt : -90f; if (SpinDeg > 36000f) SpinDeg -= 36000f; _strike = _pose >= 0 && !whirling && now >= _go && now < _hit;
            _trem = c.FeintAt > 0f && now >= c.FeintAt && now < c.FeintAt + 0.4f ? -28f * Mathf.Sin((now - c.FeintAt) / 0.4f * Mathf.PI) * (Left ? -1f : 1f) : 0f;      // a held blow: the arm flicks
            var want = _pose >= 0 ? At(now) : Rest(c, now); if (_trem != 0f) want = Roll(want, _trem);
            Now = !_init || _strike || Real && Suit && _pose >= 0 && (whirling || now >= _go) || whirling && now - _t0 > 0.3f ? want : Mix(Now, want, 1f - Mathf.Exp(-dt / (_pose >= 0 ? 0.03f : 0.08f)));
            Stance = Who == Visor ? VisorAt(c, now) : BodyAt(c, now, whirling); if (Suit) { Stance.Leg = Walk; Stance.Drop = Mathf.Min(Stance.Drop, 1); Stance.Hop = 0f; } if (OneHand) { var o = OtherHand(); Off = _init ? Off + (o - Off) * (1f - Mathf.Exp(-dt / 0.025f)) : o; } _init = true; _free = false;
        }
        void Begin(int move, float t0, float now) { _prev = _pose >= 0 && now - _hit < 0.4f ? _pose : -1; _prevHit = _hit; _odd = _prev >= 0 && !_odd; _from = Now; _pose = move; _t0 = t0; _hit = now + 9f; _end = 0f; }

        void Turn(float deg)
        {
            float a = Mathf.Repeat(deg, 360f); if (a > 180f) a -= 360f; _dx = Mathf.Cos(a * Mathf.Deg2Rad); _dy = Mathf.Sin(a * Mathf.Deg2Rad);
            float e = Mathf.Atan2(_dy, Mathf.Abs(_dx)) * Mathf.Rad2Deg; float mid = Aim == 0 ? 0f : Aim == 1 ? -42f : Aim == 2 ? -90f : Aim == 3 ? 42f : 90f, half = Aim == 0 ? 17f : Aim == 1 || Aim == 3 ? 24f : 23f;
            if (!_init || Mathf.Abs(e - mid) > half + 5f) Aim = e < -67f ? 2 : e < -20f ? 1 : e <= 17f ? 0 : e <= 67f ? 3 : 4;      // 5 degrees of slack, so an aim on the line does not flicker
            if (Aim == 2 || Aim == 4) Left = false; else if (Mathf.Abs(_dx) > 0.05f) Left = _dx < 0f;
        }
        Swing SwingOf(int p) { bool deep = Aim == 2 || Aim == 4; var alt = !deep ? null : Suit ? Part(SuitAlt(Who, Aim == 4), p) : IsKing ? (Aim == 4 ? KingUp : KingDeep)[p] : IsVerger ? VergerDeep[p] : (Aim == 4 ? VisorUp : VisorDeep)[p]; return alt ?? SetOf(Who)[p]; }

        public static int Moves(int who) => SetOf(who).Length;

        // ---------------- the weapon ----------------
        static float Sm(float k) { k = Mathf.Clamp01(k); return k * k * (3f - 2f * k); }
        static V See(V v) => new V(v.x, 0.6f * v.y + 0.8f * v.z, -0.8f * v.y + 0.6f * v.z);      // the camera's tilt
        V World(float az, float el) { float fx = Left ? -_dx : _dx, a = az * Mathf.Deg2Rad, e = el * Mathf.Deg2Rad, gx = fx * Mathf.Cos(a) - _dy * Mathf.Sin(a), gy = _dy * Mathf.Cos(a) + fx * Mathf.Sin(a); return new V(gx * Mathf.Cos(e), gy * Mathf.Cos(e), Mathf.Sin(e)); }
        static Pose Axes(V h, V d, V f) { d = d.Unit(); f = (f - d * V.Dot(d, f)).Unit(); return new Pose { H = h, D = d, F = f }; }
        Pose Mirror(Pose p) => Left ? new Pose { H = new V(-p.H.x, p.H.y, p.H.z), D = new V(-p.D.x, p.D.y, p.D.z), F = new V(-p.F.x, p.F.y, p.F.z) } : p;
        Pose Lerp3(Key a, Key b, float k)
        {
            float q(float u, float v, float t) => u + (v - u) * t;
            var d = World(q(a.Az, b.Az, k) + q(a.Off, b.Off, k), q(a.El, b.El, k)); float j = k + 0.02f; var e = World(q(a.Az, b.Az, j) + q(a.Off, b.Off, j), q(a.El, b.El, j)) - d;      // the blade leads the way he swings
            if (V.Dot(e, e) < 1e-10f) e = World(a.Az, a.El - 90f); var g = World(q(a.Az, b.Az, k), 0f) * q(a.R, b.R, k);
            return Mirror(Seen(Axes(new V(g.x, 0.6f * g.y + q(a.H, b.H, k), g.y), See(d), See(e))));
        }
        /// <summary>A pose given on the screen.</summary>
        Pose Flat(float[] a, float[] b, float k, bool behind)
        {
            float q(int i) => a[i] + (b[i] - a[i]) * k; float an = q(2) * Mathf.Deg2Rad, ln = Mathf.Min(1f, q(3)), ro = q(4); var d = new V(ln * Mathf.Cos(an), ln * Mathf.Sin(an), Mathf.Sqrt(Mathf.Max(0f, 1f - ln * ln)));
            var p = new V(Mathf.Sin(an), -Mathf.Cos(an), 0f); var r = V.Cross(d, p); var f = p * Mathf.Cos(ro) + r * Mathf.Sin(ro); float hx = q(0); if (Aim == 2) { d.x = -d.x; f.x = -f.x; hx = -hx; }
            return Mirror(Seen(Axes(new V(hx, q(1), behind ? 30f : -30f), d, f)));
        }
        const float FlatMin = 0.72f, LongFull = 0.82f; static float LongMin = LongFull;      // players dodge on this shape: the shaft never points so far at us that it shrinks, and the weapon never shows only its edge
        static Pose Seen(Pose p)
        {
            if (_free) return p; var d = p.D; float l = Mathf.Sqrt(d.x * d.x + d.y * d.y); if (l > 1e-3f && l < LongMin) p = Axes(p.H, new V(d.x / l * LongMin, d.y / l * LongMin, (d.z < 0f ? -1f : 1f) * Mathf.Sqrt(1f - LongMin * LongMin)), p.F);
            var nv = V.Cross(p.D, p.F); float n = nv.z, f = p.F.z, a = Mathf.Sqrt(n * n + f * f); if (Mathf.Abs(n) >= FlatMin || a < 1e-3f) return p;
            float ph = Mathf.Atan2(f, n), lim = Mathf.Acos(Mathf.Min(FlatMin, a * 0.999f) / a), flip = n >= 0f ? 0f : Mathf.PI, r1 = Wrap(ph + lim + flip), r2 = Wrap(ph - lim + flip), r = Mathf.Abs(r1) < Mathf.Abs(r2) ? r1 : r2;
            p.F = p.F * Mathf.Cos(r) - nv * Mathf.Sin(r); return p;
        }
        float Tail => Suit ? SuitTail : 0.42f; public bool OneHand => Who == Visor || Who == Chop || Who == Knife;
        static float Wrap(float r) => r - 2f * Mathf.PI * Mathf.Round(r / (2f * Mathf.PI));
        static Pose Roll(Pose p, float deg) { float c = Mathf.Cos(deg * Mathf.Deg2Rad), s = Mathf.Sin(deg * Mathf.Deg2Rad); V t(V v) => new V(v.x * c - v.y * s, v.x * s + v.y * c, v.z); p.D = t(p.D); p.F = t(p.F); return p; }

        struct Q { public float w, x, y, z; }
        static Q Quat(Pose p)
        {
            var n = V.Cross(p.D, p.F); float a = p.D.x, b = p.F.y, c = n.z, t = a + b + c; Q q; float s;      // the columns are D, F, n
            if (t > 0f) { s = Mathf.Sqrt(t + 1f) * 2f; q = new Q { w = s / 4f, x = (p.F.z - n.y) / s, y = (n.x - p.D.z) / s, z = (p.D.y - p.F.x) / s }; }
            else if (a > b && a > c) { s = Mathf.Sqrt(Mathf.Max(1e-9f, 1f + a - b - c)) * 2f; q = new Q { w = (p.F.z - n.y) / s, x = s / 4f, y = (p.F.x + p.D.y) / s, z = (n.x + p.D.z) / s }; }
            else if (b > c) { s = Mathf.Sqrt(Mathf.Max(1e-9f, 1f + b - a - c)) * 2f; q = new Q { w = (n.x - p.D.z) / s, x = (p.F.x + p.D.y) / s, y = s / 4f, z = (n.y + p.F.z) / s }; }
            else { s = Mathf.Sqrt(Mathf.Max(1e-9f, 1f + c - a - b)) * 2f; q = new Q { w = (p.D.y - p.F.x) / s, x = (n.x + p.D.z) / s, y = (n.y + p.F.z) / s, z = s / 4f }; }
            return q;
        }
        /// <summary>The turn of a picture whose x runs along the shaft and whose lower side is the edge (Unity's z runs away from us).</summary>
        public static Quaternion Turn(Pose p) { var q = Quat(new Pose { D = new V(p.D.x, p.D.y, -p.D.z), F = new V(-p.F.x, -p.F.y, p.F.z) }); return new Quaternion(q.x, q.y, q.z, q.w); }
        /// <summary>From one pose to the other by the shortest turn.</summary>
        public static Pose Mix(Pose a, Pose b, float k)
        {
            if (k <= 0f) return a; if (k >= 1f) return b; Q p = Quat(a), q = Quat(b); float dot = p.w * q.w + p.x * q.x + p.y * q.y + p.z * q.z, sg = dot < 0f ? -1f : 1f; dot = Mathf.Min(1f, Mathf.Abs(dot));
            float th = Mathf.Acos(dot), si = Mathf.Sin(th), u = si < 1e-4f ? 1f - k : Mathf.Sin((1f - k) * th) / si, v = (si < 1e-4f ? k : Mathf.Sin(k * th) / si) * sg;
            float w = p.w * u + q.w * v, x = p.x * u + q.x * v, y = p.y * u + q.y * v, z = p.z * u + q.z * v, l = 1f / Mathf.Sqrt(w * w + x * x + y * y + z * z); w *= l; x *= l; y *= l; z *= l;
            return Seen(Axes(a.H + (b.H - a.H) * k, new V(1f - 2f * (y * y + z * z), 2f * (x * y + w * z), 2f * (x * z - w * y)), new V(2f * (x * y - w * z), 1f - 2f * (x * x + z * z), 2f * (y * z + w * x))));
        }

        bool Away => Aim >= 3;
        Pose Stand() => Suit ? Rested(Flat(SuitStand[Who - Chop], SuitStand[Who - Chop], 0f, Away)) : IsKing ? Flat(KingStand, KingStand, 0f, Away) : Who == Visor ? Flat(VisorStand, VisorStand, 0f, Away) : Flat(VergerStand[Aim], VergerStand[Aim], 0f, Away);
        Pose Rest(Melee.Charge c, float now) => Suit && Throwing(c, now) is Pose thrown ? thrown : now - c.BrokenAt < 0.9f ? Lerp3(K(-70, 40, 5, 9), K(-60, 40, 5, 9), 0f)                       // knocked aside
            : now - c.GuardAt < 0.5f ? Lerp3(K(-20, 24, 5, 6, 62), K(-10, 24, 5, 6, 62), 0f)                                                                  // the shaft held across him
            : c.OpenUntil > now && c.OpenFrom <= now ? Lerp3(K(30, -30, 5, 6), K(34, -30, 5, 6), 0f) : Stand();
        Pose Strike(int p, float k) { if (IsVerger && p == 0) return Flat(ReapCo[Aim], ReapHit[Aim], k, k < 0.4f != Away); var w = SwingOf(p); return Lerp3(w.Co, w.Hit, k); }
        Pose Follow(int p, float t) { t = Mathf.Clamp01((t - 0.07f) / 0.2f); float k = 1f - (1f - t) * (1f - t); if (IsVerger && p == 0) return Flat(ReapHit[Aim], ReapFo[Aim], k, Away); var w = SwingOf(p); return Lerp3(w.Hit, w.Fo, k); }
        Pose Spun(float back) => Lerp3(K(SpinDeg - _vel * back, 0, 6, 6.5f), K(SpinDeg - _vel * back + 60f, 0, 6, 6.5f), 0f);

        /// <summary>The weapon at `now` (the ghosts of a strike ask for a moment ago).</summary>
        public Pose At(float now)
        {
            if (Real && Suit) { bool was = _free; _free = true; var q = SwingOf(_pose).Whirl ? Posed(now) : RealAt(now); _free = was; return q; }
            if (!Suit || now < _go || now >= _hit) return Posed(now); LongMin = 0.5f; var p = Posed(now); LongMin = LongFull; return p;      // over his head, not round his side: for a frame it may point at us
        }
        Pose Posed(float now)
        {
            var w = SwingOf(_pose);
            if (w.Whirl) { var sp = Spun(Mathf.Max(0f, _lastNow - now)); float ti = now - _t0; _lastNow = Mathf.Max(_lastNow, now); if (_free && ti < RealWhirl) return WhirlIn(now, ti); if (_prev < 0 && ti < 0.3f) return Mix(_from, sp, Sm(ti / 0.3f)); float on = Suit ? 0.1f : 0.7f; return now < _hit + on ? sp : Mix(sp, Stand(), Sm((now - _hit - on) / (Suit ? SuitTail : 0.4f))); }
            if (now < _hit)
            {
                if (now >= _go) { float x = Mathf.Clamp01((now - _go) / Mathf.Max(0.02f, _hit - _go)); return Strike(_pose, _hit - _go > 0.4f ? Sm(x) : Mathf.Pow(x, 1.45f)); }
                float t = now - _t0, span = Mathf.Min(_go - _t0, 2f), bl = Suit ? Mathf.Min(HeldPoseMath.WindUp, span) : Mathf.Min(0.42f, span * (span > 0.4f ? 0.75f : 1f)), lag = _prev < 0 || Suit ? 0f : span < 0.2f ? 0f : span < 0.4f ? 0.08f : 0.16f;
                float k = Sm((t - lag) / Mathf.Max(0.06f, bl - lag + (span > 0.6f && !Suit ? 0.1f : 0f))); var from = _prev >= 0 ? Follow(_prev, now - _prevHit) : _from;
                if (Suit && Away && w.Kind == "p_down" && t < bl) { var top = Lerp3(K(-14, 100, 1, 16.5f), K(-14, 60, 1, 16.5f), 0f); float u = t / bl; return u < 0.6f ? Mix(from, top, Sm(u / 0.6f)) : Mix(top, Strike(_pose, 0f), Sm((u - 0.6f) / 0.4f)); }      // aimed away: up over his head first, then it drops behind his back
                var r = Mix(from, Strike(_pose, 0f), k);
                return t > bl + 0.15f ? Roll(r, 1.6f * Mathf.Sin(now * 31f)) : r;                 // the held wind-up trembles
            }
            float a = now - _hit; var e = Follow(_pose, a); if (now < _end) { e.H.y += 0.4f * Mathf.Sin(a * 7f) - Mathf.Min(1f, a) * 0.6f; return e; }      // spent: he breathes over it
            return Mix(e, Stand(), Sm((now - _end) / Tail));
        }
        float _lastNow;

        // ---------------- the body ----------------
        Body BodyAt(Melee.Charge c, float now, bool whirling)
        {
            var z = new Body(); Acting = false; Spins = false;
            if (Suit && _pose < 0 && (c.ThrowFrom >= 0f || now - c.ThrewAt >= 0f && now - c.ThrewAt < 0.2f)) { Acting = true; return c.ThrowFrom < 0f ? new Body { Lean = 1, Tw = 1, Drop = 1, Sl = 2f } : new Body { Lean = now - c.ThrowFrom > 0.1f ? -1 : 0, Tw = -1, Sl = -1.5f * Sm((now - c.ThrowFrom) / 0.2f) }; }      // lifted to throw: he leans back under it, then goes with it
            if (_pose < 0) { if (now - c.BrokenAt < 0.9f && now >= c.BrokenAt) { Acting = true; float b = now - c.BrokenAt; return new Body { Drop = 1, Bow = b > 0.15f ? 1 : 0, Lean = -1, Tw = -1, Leg = b < 0.3f ? 1 : b < 0.6f ? 2 : 0, Sl = -4f * Sm(b / 0.2f) * (1f - Sm((b - 0.6f) / 0.3f)), Sc = 4, Lift = 2 }; } return z; }
            Acting = true;
            if (whirling)
            {
                if (now < _hit + (Suit ? 0.1f : 0.45f)) { Spins = true; int st = (int)(SpinDeg / 60f) & 3; z.Drop = 1; z.Leg = st == 1 ? 1 : st == 3 ? 2 : 0; z.Sl = 2f * Sm((now - _t0 - 0.5f) / 0.5f); z.Sc = -4; z.Lift = 3; return z; }
                if (Suit) { Acting = false; return z; } float dz = now - _hit - 0.45f; z.Drop = now < _end && dz % 0.8f < 0.4f ? 2 : 1; z.Bow = now < _end ? 1 : 0; z.Lean = dz < 1.05f && now < _end ? (dz % 0.7f < 0.35f ? 1 : -1) : 0; z.Sl = 2f * (1f - Sm((now - _end) / 0.4f)); return z;
            }
            var kind = SwingOf(_pose).Kind; var (co, hi) = KindOf(kind); if (_odd) { co.Leg = Swap(co.Leg); hi.Leg = Swap(hi.Leg); }      // the feet take turns
            if (now >= _hit)
            {
                float t = now - _hit; var h = hi; if (t < 0.12f) { h.Sc = -6; h.Lift = 4; return h; }
                if (now < _end) { bool br = t % 1f < 0.5f; h.Hop = 0f; h.Leg = 0; h.Drop = hi.Drop > 0 && br && t > 0.5f ? 2 : 1; h.Bow = t > 0.3f ? 1 : 0; h.Sl = hi.Sl - (hi.Sl > 0f ? Mathf.Min(1f, t) : 0f); h.Sc = t < 0.22f ? -3 : t < 0.36f ? 2 : 0; h.Lift = t < 0.22f ? 2 : -2; return h; }
                float k = (now - _end) / (Tail - 0.02f); if (k >= 1f) { Acting = false; return z; }
                z.Drop = k < 0.5f ? 1 : 0; z.Leg = k > 0.3f && k < 0.7f ? 1 : 0; z.Sl = (hi.Sl - (hi.Sl > 0f ? 1f : 0f)) * (1f - Sm(k)); z.Sc = k < 0.6f ? 2 : 0; z.Lift = -1; return z;
            }
            var ph = _prev >= 0 ? KindOf(SwingOf(_prev).Kind).hit : z;
            if (now >= _go)
            {
                float k = Mathf.Clamp01((now - _go) / Mathf.Max(0.02f, _hit - _go)); var b = k < 0.3f ? co : hi; b.Sl = co.Sl + (hi.Sl - co.Sl) * Mathf.Pow(k, 1.3f); b.Sc = k < 0.3f ? -3 : -5; b.Lift = k < 0.6f ? 1 : 3;
                if (k < 0.85f) { b.Leg = co.Leg == 1 ? 2 : 1; b.Drop = Mathf.Min(b.Drop, 1); b.Bow = 0; }                                                       // the step: one foot is off the floor
                b.Hop = kind == "reap" || kind == "spin" ? 2f * Mathf.Sin(Mathf.PI * k) : hi.Hop * k; if (kind == "spin") { Spins = true; SpinDeg = 360f * k; } return b;
            }
            float t1 = now - _t0, sp1 = Mathf.Min(_go - _t0, 2f); if (_prev >= 0 && t1 < Mathf.Min(0.12f, sp1 * 0.4f)) { ph.Sc = -6; ph.Lift = 4; ph.Hop *= 1f - t1 / 0.14f; return ph; }
            var r = co; r.Sl = ph.Sl + (co.Sl - ph.Sl) * Sm(t1 / Mathf.Min(sp1, 0.4f)); r.Sc = t1 < 0.3f ? 4 : sp1 > 0.4f ? 1 : 3; r.Lift = t1 < 0.3f ? 0 : -2;
            if (sp1 > 0.5f)                                                                                      // a long wind-up: dip, rise back, settle, then a last snatch back
            {
                if (t1 < 0.14f) { r.Drop = 1; r.Leg = 0; r.Lean = 0; r.Tw = 0; }
                else if (now < _go - 0.16f) r.Leg = t1 < 0.3f ? 1 : 0;
                else { r.Sl -= 1.2f * Sm((now - _go + 0.16f) / 0.12f); r.Drop = Mathf.Min(2, co.Drop + 1); r.Sc = 3; }
            }
            return r;
        }
        // ---------------- the Visor's body: Leg = 0 standing, 1 / 2 walking, 3 crouch, 4 half crouch, 5 lunge, 6 half lunge, 7 stagger back, 8 half of it ----------------
        Body VisorAt(Melee.Charge c, float now)
        {
            var z = new Body { Tw = 1 }; Acting = Spins = false;
            if (_pose < 0) { float b = now - c.BrokenAt; if (b >= 0f && b < 0.9f) { Acting = true; z.Tw = -1; z.Leg = b < 0.3f ? 7 : b < 0.6f ? 8 : 4; } return z; }
            Acting = true; var kind = SwingOf(_pose).Kind; int wind = kind == "feint" ? 1 : -1;                // a feint opens forward and drops back
            if (now >= _hit)
            {
                float t = now - _hit; z.Tw = -wind; if (now < _end) { z.Leg = t < 0.34f ? 5 : t < 0.75f ? 6 : 4; z.Bow = kind == "pick" && t < 0.34f ? 1 : 0; z.Hop = kind == "low" ? 4f * Mathf.Max(0f, 1f - t / 0.12f) : 0f; return z; }      // the deep lunge, held, then he gathers himself
                float k = (now - _end) / 0.4f; z.Tw = 1; if (k >= 0.75f) { Acting = false; return z; } z.Leg = k < 0.35f ? 4 : 1; return z;
            }
            z.Tw = wind; if (Air > 0.19f) { z.Leg = _hit - now > 0.34f ? 6 : 3; return z; }                    // in the air: legs apart, then tucked before he lands
            float t1 = now - _t0, span = _go - _t0;
            if (now >= _go)
            {
                float k = Mathf.Clamp01((now - _go) / Mathf.Max(0.02f, _hit - _go)); if (k >= 0.3f) z.Tw = -wind; z.Hop = Mathf.Max(TravelOf(_pose).hop * 4f * k * (1f - k), kind == "low" ? 4f * k : 0f);
                if (kind == "spin" || kind == "slash" && _hit - _t0 > 0.3f) { Spins = true; SpinDeg = -360f * k; }      // he turns all the way round behind the blade
                int s5 = Mathf.Min(4, (int)(k * 5f)); z.Leg = kind == "spin" ? (s5 == 4 ? 5 : s5 == 1 ? 1 : s5 == 3 ? 2 : 6) : k < 0.4f ? 1 : k < 0.8f ? 6 : 5; return z;
            }
            if (span > 0.15f) { float k = Mathf.Clamp01(t1 / Mathf.Min(0.26f, span)); z.Hop = 16f * k * (1f - k); }      // springing back
            if (_prev >= 0 && t1 < Mathf.Min(0.12f, span * 0.45f)) { z.Leg = 5; z.Tw = 1; return z; } if (_prev >= 0 && t1 < Mathf.Min(0.24f, span * 0.7f)) { z.Leg = 6; return z; }
            bool early = span < 0.3f || t1 < Mathf.Max(0.16f, span * 0.45f); z.Leg = kind == "feint" ? 6 : early ? 4 : kind == "low" || kind == "spin" ? 3 : kind == "pick" || kind == "stab" ? 7 : 8; if (kind == "spin") z.Leg = 3; return z;
        }
        /// <summary>His free hand: up in front as a guard while he winds up, thrown back as the knife goes in.</summary>
        V OtherHand()
        {
            float ax = Aim == 0 ? 1f : Aim == 1 || Aim == 3 ? 0.75f : 0f, ay = Aim == 0 ? 0f : Aim == 1 ? -0.66f : Aim == 2 ? -1f : Aim == 3 ? 0.66f : 1f, q = !Acting ? 3.5f : Stance.Tw < 0 ? 5.5f : -4f;
            float x = ax * q + (ax == 0f ? 4f : 0f); if (Left) x = -x; return new V(x, 8f + 0.5f * ay * q + (q > 5f ? 1f : q < 0f ? -1f : 0f), ay * q + (q > 0f ? (ay > 0f ? 4f : -4f) : 0f));
        }
        static int Swap(int leg) => leg == 1 ? 2 : leg == 2 ? 1 : 0;

        /// <summary>How far the whole man is moved off his spot, in tiles.</summary>
        public (float x, float y) Offset(float now)
        {
            if (!Acting) return (0f, 0f); float jolt = _pose >= 0 && now >= _hit && now < _hit + 0.03f ? 1f : 0f;                                          // the floor's knock as it lands
            return (Stance.Sl * _dx / 16f, (Stance.Sl * _dy * 0.8f + Stance.Hop - jolt) / 16f);
        }
        /// <summary>Which body picture: every number that changes it, packed (DuelBody.Compose reads it back).</summary>
        public int BodyKey()
        {
            var b = Stance; float a = (Aim == 0 ? 0f : Aim == 1 ? -42f : Aim == 2 ? -90f : Aim == 3 ? 42f : 90f) + (Spins ? SpinDeg : 0f), c = Mathf.Cos(a * Mathf.Deg2Rad), s = Mathf.Sin(a * Mathf.Deg2Rad);
            int back = s > 0.3f ? 1 : 0, side = Mathf.Abs(c) < 0.4f ? 0 : c > 0f ? 1 : -1, dir = side != 0 ? side : Aim == 2 ? -1 : 1, m = Left ? -1 : 1, bow = b.Bow; if (side == 0 && (Aim == 2 || Aim == 4) && Aim == 2 && b.Lean > 0) bow = 1;
            if (Who == Visor) return 3 | back << 2 | (side * m + 1) << 3 | (b.Tw >= 0 ? 1 : 0) << 5 | (dir * m > 0 ? 1 : 0) << 6 | b.Leg << 7 | b.Bow << 11;
            int lx = b.Lean * side * m, hx = lx * (b.Lean > 0 ? 2 : 1), sc = IsKing ? 0 : Mathf.Clamp(b.Sc, -6, 6) * dir * m, lift = sc == 0 ? 0 : b.Lift, lvl = Aim == 0 && !Spins ? 1 : 0;
            return Sheet | back << 2 | (side * m + 1) << 3 | (b.Tw >= 0 ? 1 : 0) << 5 | lvl << 6 | b.Leg << 7 | b.Drop << 9 | bow << 11 | (lx + 1) << 12 | (hx + 2) << 14 | (sc + 6) << 17 | (lift + 2) << 21;
        }

        /// <summary>How a pose is drawn: the picture (tilt, roll), turned over or not, turned `deg` on the screen.</summary>
        public static (int tilt, int roll, bool flip, float deg) Cell(Pose p)
        {
            var n = V.Cross(p.D, p.F); float deg = Mathf.Atan2(p.D.y, p.D.x) * Mathf.Rad2Deg, tilt = Mathf.Asin(Mathf.Clamp(p.D.z, -1f, 1f)) * Mathf.Rad2Deg, roll = Mathf.Atan2(p.F.z, Mathf.Abs(n.z)) * Mathf.Rad2Deg;
            return (Mathf.Clamp(Mathf.RoundToInt(tilt / 17.5f) + 2, 0, 4), Mathf.Clamp(Mathf.RoundToInt(roll / 11f) + 4, 0, 8), n.z < 0f, deg);
        }
        public static bool Behind(Pose p) => p.H.z + (0.6f * p.D.y - 0.8f * p.D.z) * 12f > 0f;
    }

    /// <summary>The pictures: weapon cells cut from the baked sheet, bodies put together from the boss's own pieces the first time a stance is needed.</summary>
    public static class DuelBody
    {
        public const int W = 44, H = 34, X0 = 14, Y0 = 14;            // the body's canvas; his sprite's corner sits at (X0, Y0) from the top left
        static readonly Dictionary<int, Sprite> Made = new Dictionary<int, Sprite>(); static readonly Sprite[][] Cells = new Sprite[3][]; static readonly Texture2D[] Sheets = new Texture2D[3]; static readonly Color32[][] Px = new Color32[3][];      // King, Verger, Visor
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { Made.Clear(); for (int i = 0; i < 3; i++) { Todo[i] = null; Ready[i] = false; Cells[i] = null; Sheets[i] = null; Px[i] = null; } }

        // 2026-12-25 (Unity check: the first Feint Cut stopped the game 131 ms, the first Hook 50): every picture a boss needs is made before he fights: behind the loading screen on his own map
        // (TacticalGridView.RebuildSteps, for the Testing Ground's new-moves entries), and on a friend's machine a little each frame from the moment he is drawn (HeldWeapon.ShowDuel; his name card is on screen then). His sounds too.
        static readonly IEnumerator<int>[] Todo = new IEnumerator<int>[3]; static readonly bool[] Ready = new bool[3];
        /// <summary>Works for up to `ms`; true when everything is made.</summary>
        public static bool Warm(int i, float ms)
        {
            if (Ready[i]) return true; if (Weapon(i, 2, 4) == null) return Ready[i] = true;
            if (Todo[i] == null) { Todo[i] = Keys(i).GetEnumerator(); foreach (var n in Sounds[i]) Sfx.Preload(n); return false; }
            using (Perf.Sec("DuelWarm")) { float t0 = Time.realtimeSinceStartup; do { if (!Todo[i].MoveNext()) { Todo[i] = null; return Ready[i] = true; } if (Todo[i].Current >= 0) Body(Todo[i].Current); } while ((Time.realtimeSinceStartup - t0) * 1000f < ms); }
            return false;
        }
        static readonly string[][] Sounds = { new[] { "swing", "parry", "boss_sting", "bucket_slam" }, new[] { "swing", "parry", "boss_sting", "chain_drag" }, new[] { "swing", "parry", "boss_sting" } };
        /// <summary>Every body picture of his moves, found by playing them all: each move alone, then four more times on its heels, quick and slow (the feet take turns), from eight sides, with and without the hat. -1 = nothing new in this step.</summary>
        public static IEnumerable<int> Keys(int who)
        {
            if (who == DuelPose.Visor) { for (int k = 0; k < 240; k++) { int leg = Mathf.Min(k / 24, 8), q = k % 24; yield return 3 | (q & 1) << 2 | q / 8 << 3 | (q >> 1 & 1) << 5 | (q >> 2 & 1) << 6 | (k >= 216 ? 5 : leg) << 7 | (k >= 216 ? 1 : 0) << 11; } yield break; }      // the Visor's are few: all there are (the last 24: a lunge with the head down)
            bool king = who == DuelPose.King; var seen = new HashSet<int>(); int moves = DuelPose.Moves(who);
            foreach (float deg in Aims) for (int m = 0; m < moves; m++)
            {
                var d = new DuelPose { Who = who, Sheet = king ? 0 : 1 }; var c = new Melee.Charge { Move = m }; float now = 100f;
                for (int n = 0; n < 6; n++)
                {
                    if (n == 5) c.BrokenAt = now;                                                       // knocked aside
                    float wind = n == 0 ? 0.9f : n == 5 ? 0f : n == 1 || n == 4 ? 0.4f : 0.57f, hit = now + wind; c.SwingFrom = wind > 0f ? now : -1f; bool swung = wind <= 0f;
                    for (float end = hit + (n < 4 ? 0f : n == 4 ? 2.6f : 0.95f); now < end;)
                    {
                        float dt = Mathf.Abs(hit - now) < 0.2f ? 1f / 240f : 1f / 40f; now += dt;                // fine steps through the blow: some of its pictures last a sixtieth of a second
                        if (!swung && now >= hit - 0.1f) { swung = true; c.SwingFrom = -1f; c.SwungAt = now; c.OpenFrom = hit + 0.2f; c.OpenUntil = hit + 2f; }
                        d.Update(c, deg, hit - now, now, dt); int k = d.Acting ? d.BodyKey() : -1; if (k < 0 || !seen.Add(k)) yield return -1; else { yield return k; if (!king) yield return k ^ 3; }      // 1 and 2: with and without the hat
                    }
                    c.SwingFrom = -1f; if (n < 4) { now += 0.01f; d.Update(c, deg, 0f, now, 0.01f); }
                }
            }
        }
        static readonly float[] Aims = { 0f, 180f, -42f, 222f, -90f, 42f, 138f, 90f };
        /// <summary>What lies beside him when he is dead: the same thin picture he fought with (null = none of them; the usual drop).</summary>
        public static Sprite Dropped(ICombatant u, Weapon w)
        {
            if (u == null || w?.Db == null || !Melee.ChargeOf(u).NewPoses) return null; int who = DuelPose.WhoOf(Melee.ChargeOf(u).PoseKey); return who >= 0 && WeaponArt.Identify(w.Db).Item2 == DuelPose.Weapons[who] ? Weapon(who, 2, 4) : null;
        }

        static readonly string[] Names = { "king", "verger", "visor" }; static readonly (int w, int h, float gx, float gy)[] Cut = { (88, 60, 16f, 30f), (108, 62, 24f, 44f), (72, 40, 14f, 20f) };      // a weapon cell and the grip in it (make_duel_art.py)
        static Texture2D Load(string name)
        {
            var ta = Resources.Load<TextAsset>("Sprites/Duel/duel_" + name); if (ta == null) return null; var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); if (!t.LoadImage(ta.bytes)) return null;
            t.filterMode = FilterMode.Point; t.wrapMode = TextureWrapMode.Clamp; return t;
        }
        /// <summary>One of the 45 weapon pictures; null when the sheet is missing (the old drawing is used).</summary>
        public static Sprite Weapon(int i, int tilt, int roll)
        {
            var c = Cells[i];
            if (c == null)
            {
                var t = Load(Names[i] + "_weapon"); if (t == null) return null; var (w, h, gx, gy) = Cut[i]; if (t.width != w * 5 || t.height != h * 9) return null; c = Cells[i] = new Sprite[45];
                for (int r = 0; r < 9; r++) for (int k = 0; k < 5; k++) c[r * 5 + k] = Sprite.Create(t, new Rect(k * w, (8 - r) * h, w, h), new Vector2(gx / w, 1f - gy / h), 64f, 0, SpriteMeshType.FullRect);
            }
            return c[roll * 5 + tilt];
        }
        public static Sprite Body(int key)
        {
            if (Made.TryGetValue(key, out var s) && s != null) return s; var px = Pixels(key); if (px == null) return null;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(px); t.Apply();
            return Made[key] = Sprite.Create(t, new Rect(0, 0, W, H), new Vector2((X0 + 8f) / W, 1f - (Y0 + 8f) / H), 16f, 0, SpriteMeshType.FullRect);
        }
        static readonly Color32 Ink = C(0x141617), Coat = C(0x25252b), CoatLight = C(0x31313a), Red = C(0x9a1a22), RedLight = C(0xb8262e), RedDark = C(0x7e1a20);
        static Color32 C(int v) => new Color32((byte)(v >> 16), (byte)(v >> 8), (byte)v, 255);
        static readonly List<(int x, int y, Color32 c)> Pts = new List<(int, int, Color32)>();

        /// <summary>The body for a stance (DuelPose.BodyKey), rows bottom-up like every Unity texture.</summary>
        public static Color32[] Pixels(int key)
        {
            int sheet = key & 3, i = sheet == 0 ? 0 : sheet == 3 ? 2 : 1; if (Px[i] == null) { Sheets[i] = Load(Names[i] + "_body"); Px[i] = Sheets[i]?.GetPixels32(); } var src = Px[i]; if (src == null) return null; int sw = Sheets[i].width, sh = Sheets[i].height;
            int back = key >> 2 & 1, side = (key >> 3 & 3) - 1, tw = key >> 5 & 1, lvl = key >> 6 & 1, leg = key >> 7 & 3, drop = key >> 9 & 3, bow = key >> 11 & 1, lx = (key >> 12 & 3) - 1, hx = (key >> 14 & 7) - 2, sc = (key >> 17 & 15) - 6, lift = (key >> 21 & 7) - 2;
            int top = sheet == 2 ? 48 : 0, cell = (back * 6 + (side + 1) * 2 + tw) * 16; var o = new Color32[W * H];
            void Copy(int cx, int cy, int y0, int y1, int dx, int dy) { for (int y = y0; y < y1; y++) for (int x = 0; x < 16; x++) { var c = src[(sh - 1 - cy - y) * sw + cx + x]; if (c.a > 0) o[(H - 1 - Y0 - y - dy) * W + X0 + x + dx] = c; } }
            if (sheet == 3)                                                                                       // the Visor: his own crouch / lunge / stagger legs, the turned chest and head on top where that pose carries them
            {
                leg = key >> 7 & 15; bow = key >> 11 & 1; int d = (key >> 6 & 1) == 1 ? 1 : -1, down = leg == 3 || leg == 7 ? 1 : 0; hx = d * (leg == 5 ? 2 : leg == 6 ? 1 : leg == 7 ? -2 : leg == 8 ? -1 : 0); lx = d * (leg == 5 ? 2 : leg == 6 ? 1 : leg == 7 ? -1 : 0);
                if (leg < 3) Copy((back * 3 + leg) * 16, 32, 11, 16, 0, 0); else Copy((leg < 5 ? leg - 3 : 2 + (leg - 5) * 2 + (d > 0 ? 1 : 0)) * 16, 16 + back * 32, 11 + down, 16, 0, 0);
                Copy(cell, 0, 7, 11, lx, down); Copy(cell, 0, 0, 7, hx, down + bow); return o;
            }
            Copy(((back == 1 ? 3 : 0) + leg) * 16, top + 32, 12, 16, 0, 0);
            if (sc != 0) { int n = Mathf.Min(3, Mathf.Abs(sc) / 2 + 1), s = sc > 0 ? 1 : -1; Pts.Clear(); for (int q = 0; q < n; q++) { int x = X0 + (s > 0 ? 12 + q : 3 - q), y = Y0 + 12 - (q + 1) / 2; Pts.Add((x, y, Coat)); Pts.Add((x, y - 1, q > 0 ? CoatLight : Coat)); } Put(o); }      // the coat's tail
            Copy(cell, top + lvl * 16, 7, 12, lx, drop); Copy(cell, top + lvl * 16, 0, 7, hx, drop + bow);
            if (sc != 0)                                                                                          // his red scarf's loose end, flying from the neck
            {
                int n = Mathf.Abs(sc), s = sc > 0 ? 1 : -1, x0 = X0 + lx + (s > 0 ? 10 : 5), y0 = Y0 + 7 + drop; Pts.Clear();
                for (int q = 0; q <= n; q++) { int y = y0 - Mathf.RoundToInt(lift * q / (float)n + 0.6f * Mathf.Sin(q * 1.3f)); Pts.Add((x0 + s * q, y, q < n - 1 ? RedLight : Red)); Pts.Add((x0 + s * q, y + 1, q < n - 1 ? Red : RedDark)); } Put(o);
            }
            return o;
        }
        /// <summary>Coloured pixels with the sprites' own dark edge round them, only where nothing is drawn yet.</summary>
        static void Put(Color32[] o)
        {
            foreach (var (x, y, c) in Pts) if (In(x, y)) { var p = o[(H - 1 - y) * W + x]; if (p.a == 0 || p.r == Ink.r && p.g == Ink.g && p.b == Ink.b) o[(H - 1 - y) * W + x] = c; }
            foreach (var (x, y, _) in Pts) for (int k = 0; k < 4; k++) { int u = x + (k == 0 ? 1 : k == 1 ? -1 : 0), v = y + (k == 2 ? 1 : k == 3 ? -1 : 0); if (In(u, v) && o[(H - 1 - v) * W + u].a == 0) o[(H - 1 - v) * W + u] = Ink; }
        }
        static bool In(int x, int y) => x >= 0 && y >= 0 && x < W && y < H;
    }
}
