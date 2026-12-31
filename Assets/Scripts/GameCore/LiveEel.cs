// 2026-12-31 (Yan: "2 more bosses ... the EEL and the Pallid Elder. Apply the same as we did in the elder gaunt fight"): the eel as one body bent live: a head out of Blender (ArtSource/mutants3d/eel, after Yan's own drawing), and behind it 34 tiles of tube with a fin, of one length
// always. View only: EelDeck.cs keeps the fight. The body has three parts that pass into one another: the neck, which stands out of the water and does what the attack asks; the length in the water, a rope with weight that trails round the deck and is pulled along; the tail, which can
// come up on any side. When he runs across the deck, all of him follows the way his head went. What is under the surface is drawn dark and thin, what is under the deck is hidden: he can come up anywhere.
// Space: tiles, x to the right, y up the map and counted double (the floor is seen from above at a slant), z up from the water; the picture is x, y * Sin + z * Cos (LiveMaw.Build's camera).
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveEel
    {
        /// <summary>The live eel instead of today's drawing: a Testing Ground choice, off by default; the host's goes to a friend (Net.EncodeSnapshot).</summary>
        public static bool On;
        const float Sin = 0.5f, Cos = 0.8660254f, Long = 34f, Piece = 0.25f, Size = 0.86f, HeadLong = 3.9813f * Size; const float HeadMid = 1.25f;          // his nose lies this far past the middle of what his head hits
        const int K = 137, Round = 17, Links = 58, PerChunk = 6;
        static LiveRig _head; static bool _tried; static Texture2D[] _skins;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; _head = null; _tried = false; _skins = null; Forget(); }
        public static void Forget() { _set = false; _at = -9f; _drawn = -9f; ForgetFx(); }
        static LiveRig Get() { if (_head == null && !_tried) { _tried = true; _head = LiveRig.Load("eel_head"); _skins = LiveMaw.Skins_("Models/live_eel_body_skin", FilterMode.Bilinear); if (_skins.Length == 0) _head = null; } return _head; }
        public static bool Drawn => On && Rt.On && EelArena.Deck != null && Get() != null;
        /// <summary>Whether he is drawn here now and not by today's sprites (CombatFxView).</summary>
        public static bool Owns => On && Time.time - _drawn < 0.5f && Time.time >= _drawn;

        // ---- small helpers ----
        static P V(float x, float y, float z) => new P(x, y, z);
        /// <summary>A place on the deck (its own tiles, y down) in his space.</summary>
        static P At(float x, float y, float z = 0f) => new P(x, -y / Sin, z);
        static float Sm(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }
        static P Mix(P a, P b, float t) => a + (b - a) * t;
        static P Flat(P a) => new P(a.x, a.y, 0f);
        static float Soft(float dt, float t) => 1f - Mathf.Exp(-dt / t);
        static P Bez(P a, P b, P c, P d, float u) { float v = 1f - u; return a * (v * v * v) + b * (3f * v * v * u) + c * (3f * v * u * u) + d * (u * u * u); }
        /// <summary>How thick he is, s tiles behind the head: a neck, a deep chest, a long even body, a paddle of a tail.</summary>
        static float Thick(float s) => s < 7f ? Mathf.Lerp(0.86f, 1.06f, Sm(0f, 7f, s)) : s < 26f ? Mathf.Lerp(1.06f, 0.82f, Sm(12f, 26f, s)) : s < 32f ? Mathf.Lerp(0.82f, 0.62f, Sm(27f, 32f, s)) : Mathf.Lerp(0.62f, 0.03f, (s - 32f) / 2f);
        static float Fin(float s) => (s < 2f ? 0.25f + 0.2f * s : s < 24f ? 0.65f : Mathf.Lerp(0.65f, 1.05f, Sm(24f, 29f, s))) * Mathf.Clamp01((34.2f - s) * 0.7f);

        // ---- how he is now ----
        static bool _set; static float _at = -9f, _drawn = -9f, _jaw, _raise, _sway, _tailUp, _coil, _travel = -1f, _runLen, _was; static P _h, _d, _r, _tip, _tailRoot; static P _fromH, _fromD; static float _fromAt = -9f, _slamWas = -99f; static object _cur; static int _runWay = 1; static float _runC, _runP; static bool _ran; static int _tailSide = -1;
        static readonly P[] _rope = new P[Links], _old = new P[Links]; static readonly P[] Sp = new P[K], Up = new P[K], Tan = new P[K]; static int _neckN, _tailN;
        /// <summary>The nearest place in open water to come up out of, on this side of the deck, level with y.</summary>
        static P Edge(int side, float y) => At(side > 0 ? EelFightSpec.CoreW + 3.6f : -3.6f, Mathf.Clamp(y, 0.5f, EelFightSpec.CoreH - 0.5f), -1.1f);
        static bool Water(float x, float y) { if (x > -2.2f && y > -2.2f && x < EelFightSpec.CoreW + 2.2f && y < EelFightSpec.CoreH + 2.6f) return false; if (y < -8.6f || y > 21f || x < -13f || x > 34f) return false; return !(x > 8.6f && x < 12.4f && y < 0f); }

        static void Tick(EelDeck dk, float now)
        {
            float dt = now - _at; if (!_set || dt < 0f || dt > 0.5f) { _set = true; dt = 0f; float side = dk.HomeX > EelFightSpec.CoreW / 2f ? 1f : -1f; _r = At(dk.HomeX, dk.HomeYNow, -1f); _h = _r + V(-side * 2f, 0f, 0.6f); _d = V(-side, 0f, 0f); for (int i = 0; i < Links; i++) _rope[i] = _old[i] = Lying(i); _travel = -1f; _cur = null; _slamWas = dk.LastSlamAt; _ran = false; _tailUp = 0f; }
            _at = now; float ck = dk.Now; var c = dk.Cur; if (!ReferenceEquals(c, _cur) || c != null && c.Start != _was) { _cur = c; _was = c?.Start ?? 0f; _fromH = _h; _fromD = _d; _fromAt = now; } bool dead = dk.Dead, pinned = dk.Pinned && dk.PinnedPole >= 0; int hs = dk.HomeX > EelFightSpec.CoreW / 2f ? 1 : -1;
            // ---- the run: all of him follows the way of the head ----
            if (dk.IsRunning) { if (!_ran) { _ran = true; _runC = dk.RunCentreNow; _runP = dk.RunPhaseNow; _runWay = c != null && c.Side == 1 ? -1 : 1; _runLen = 0f; _way[0] = OnRun(0f); _far[0] = 0f; for (int q = 1; q < _way.Length; q++) { _way[q] = OnRun(q * 0.25f); _far[q] = _runLen += (_way[q] - _way[q - 1]).Length; } } _travel = Walked(Mathf.Abs(dk.RunXNow - EelDeck.RunFrom(_runWay < 0 ? 1 : 0))); } else { if (_ran) { _ran = false; } if (_travel >= 0f) { _travel += 19f * dt; if (_travel > _runLen + Long + 2f) { _travel = -1f; for (int i = 0; i < Links; i++) _rope[i] = _old[i] = Lying(i); } } }
            // ---- where the head wants to be, and what the neck does ----
            var home = At(dk.HomeX, dk.HomeYNow, -1f); var inward = V(-hs, 0f, 0f); P h = home + V(-hs * 2.6f, 0f, 1.0f + 0.12f * Mathf.Sin(now * 1.7f)) + V(0f, 0.7f * Mathf.Sin(now * 0.8f), 0f), d = (V(-hs, 0.25f * Mathf.Sin(now * 0.6f), 0.02f)).One, root = home; float jaw = -0.5f + 0.12f * Mathf.Sin(now * 1.3f), quick = 0.22f, coil = 0f, shake = 0f; bool exact = false; float since = ck - dk.LastSlamAt; int edgeSide = hs;
            if (dead || pinned)
            {
                int pi = pinned ? dk.PinnedPole : Mathf.Clamp(EelArena.LastPole, 0, 3); var pole = EelFightSpec.Poles[pi]; float toward = pole.x > EelFightSpec.CoreW / 2 ? -1f : 1f; var foot = At(pole.x + 0.5f + toward * 2.5f, pole.y + 1.2f, 0.95f);          // 2026-12-31: his neck lies against the pole and the head hangs past it (bent back on itself to bite it, he showed the cut end of his neck)
                edgeSide = toward > 0f ? -1 : 1; root = Edge(edgeSide, pole.y); d = V(toward, 0f, -0.05f).One; h = foot; jaw = 0.9f; exact = true;
                if (pinned) { h = h + V(0.07f * Mathf.Sin(now * 61f), 0.10f * Mathf.Cos(now * 53f), 0.06f * Mathf.Sin(now * 71f)); jaw = 0.7f + 0.4f * Mathf.Sin(now * 23f); shake = 1f; }
                else { float t = ck - dk.DeadAt; var high = foot + V(toward * 0.2f, 0f, 5.2f); var lies = At(pole.x + 0.5f + toward * 4.4f, pole.y + 1.9f, 0.62f); if (t < 0.7f) { h = Mix(foot, high, Sm(0f, 0.7f, t)); d = Mix(d, V(toward * 0.3f, 0f, 1f), Sm(0f, 0.6f, t)).One; jaw = 1.2f; shake = 1f; } else if (t < 1.5f) { h = high + V(0.10f * Mathf.Sin(now * 47f), 0f, 0f); d = V(toward * 0.25f, 0.12f * Mathf.Sin(now * 31f), 1f).One; jaw = 1.3f; shake = 1f; } else { float f = Mathf.Clamp01((t - 1.5f) / 0.55f); f *= f; h = Mix(high, lies, f); d = Mix(V(toward * 0.25f, 0f, 1f), V(toward * 0.55f, -0.75f, -0.03f), f).One; jaw = Mathf.Lerp(1.3f, 0.35f, Sm(1.6f, 3f, t)); } }
            }
            else if (dk.IsRunning) { var nape = AlongRun(_travel - HeadLong) + V(0f, 0f, 0.10f); h = AlongRun(_travel) + V(0f, 0f, 0.30f); d = (h - nape).One; h = nape + d * HeadLong; jaw = 0.75f + 0.25f * Mathf.Sin(now * 15f); exact = true; root = _way[_way.Length - 1]; }
            else if (c != null && c.Kind == "head" || c != null && c.Kind == "bite" && c.Side == 0)
            {
                bool bite = c.Kind == "bite"; edgeSide = hs; root = Edge(hs, Mathf.Lerp(dk.HomeYNow, c.Y, 0.6f)); var to = At(c.X, c.Y, bite ? 1.0f : 0.72f); to = to + Flat(to - root).One * HeadMid; float k = Mathf.Clamp01((ck - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)), rise = Sm(0f, bite ? 0.35f : 0.50f, k), s0 = bite ? 0.90f : 0.82f, strike = Mathf.Clamp01((k - s0) / (1f - s0)); strike *= strike; var way = Flat(to - root).One; var high = root + way * (bite ? 0.2f : 0.9f) + V(0f, 0f, bite ? 4.4f : 7.4f) - way * (1.3f * Sm(0.5f, s0, k)); var start = _fromH; h = Mix(Mix(start, high, rise), to, strike); if (strike > 0f && !bite) h.z = Mathf.Lerp(high.z, to.z, Mathf.Pow(strike, 1.35f));
                var look = (At(c.X, c.Y, 0.6f) - high).One; look = (look + way * 0.35f).One; var down = bite ? (way + V(0f, 0f, -0.10f)).One : (way + V(0f, 0f, -0.55f + 0.45f * Sm(0.8f, 1f, strike))).One; d = Mix(Mix(_fromD, look, rise), down, strike).One; jaw = Mathf.Lerp(-0.2f, bite ? 1.25f : 0.95f, Sm(0.25f, 0.7f, k)); if (strike > 0.92f) jaw = 0.1f; coil = Sm(0.2f, 0.7f, k) * (1f - strike); exact = strike > 0f; shake = k > 0.55f && strike <= 0f ? 0.5f : 0f; quick = 0.06f;
                if (!bite && dk.LastSlamKind == 1 && since >= 0f && since < 0.20f) { var lay = Flat(At(dk.LastSlamX, dk.LastSlamY) - root).One; h = At(dk.LastSlamX, dk.LastSlamY, 0.72f + 0.25f * Mathf.Abs(Mathf.Sin(since * 24f)) * Mathf.Exp(-since * 7f)) + lay * HeadMid; d = (lay + V(0f, 0f, -0.06f)).One; jaw = 0.1f; exact = true; shake = 0f; _fromH = h; _fromD = d; }          // (one blow of several: he has to come down before he can go up again)
            }
            else if (c != null && c.Kind == "bite" && c.Side == 2) { edgeSide = hs; root = Edge(hs, c.Y); var way = Flat(At(c.X, c.Y) - root).One; float left = 1f - c.Centre; h = At(c.X, c.Y, 1.15f) - way * 1.0f + V(0.13f * left * Mathf.Sin(now * 33f), 0.34f * left * Mathf.Sin(now * 27f), 0.12f * Mathf.Sin(now * 39f)); d = (way + V(0.10f * Mathf.Sin(now * 21f), 0.3f * left * Mathf.Sin(now * 17f), 0f)).One; jaw = Mathf.Lerp(1.3f, -0.5f, c.Centre); quick = 0.03f; }
            else if (c != null && c.Kind == "bite") { int pi = dk.NearestPole(c.X, c.Y); var pole = EelFightSpec.Poles[Mathf.Clamp(pi, 0, 3)]; float toward = pole.x > EelFightSpec.CoreW / 2 ? -1f : 1f; edgeSide = hs; root = Edge(hs, pole.y); float k = Mathf.Clamp01((ck - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)); var to = At(pole.x + 0.5f + toward * 2.5f, pole.y + 1.2f, 0.95f); h = Mix(_fromH, to, k * k); h.z += 3.4f * Mathf.Sin(Mathf.PI * k) * (1f - 0.4f * k); d = Mix(_fromD, V(toward, 0f, -0.05f), Sm(0f, 0.8f, k)).One; jaw = -0.6f; exact = true; }
            else if (since >= 0f && since < EelFightSpec.Expose + 0.6f && dk.LastSlamKind == 1)
            {
                edgeSide = hs; root = Edge(hs, Mathf.Lerp(dk.HomeYNow, dk.LastSlamY, 0.6f)); var way = Flat(At(dk.LastSlamX, dk.LastSlamY) - root).One; float back = Sm(EelFightSpec.Expose, EelFightSpec.Expose + 0.6f, since), jolt = Mathf.Exp(-since * 7f); var on = At(dk.LastSlamX, dk.LastSlamY, 0.70f + 0.30f * jolt * Mathf.Abs(Mathf.Sin(since * 24f))); h = Mix(on + way * (HeadMid - 0.25f * Sm(0.2f, 1.6f, since)), h, back); d = Mix((way + V(0f, 0f, -0.06f + 0.05f * Mathf.Sin(now * 2.4f))).One, d, back).One; jaw = 0.25f + 0.22f * Mathf.Sin(now * 3.1f) * Sm(0.3f, 0.8f, since); quick = 0.05f; exact = since < 0.2f; root = Mix(root, home, back);
            }
            else if (c != null && (c.Kind == "serp" || c.Kind == "serp2")) { float k = Mathf.Clamp01((ck - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)), left = c.Hit - ck; int way = c.Side == 1 ? -1 : 1; _runWay = way; _runC = c.Centre; _runP = c.SerpPhase; var gate = OnRun(0f); edgeSide = -way; root = Mix(home, gate + V(-way * 1.5f, 0f, -1.2f), Sm(0f, 0.4f, k)); float up = Sm(0.15f, 0.5f, k) * (1f - Sm(0.82f, 1f, k)); h = Mix(h, gate + V(way * 0.8f, 0f, 0.6f + 4.2f * up), Sm(0f, 0.45f, k)); d = Mix(d, V(way, 0.35f * Mathf.Sin(now * 5f) * up, 0.35f * up - 0.1f), Sm(0.1f, 0.5f, k)).One; jaw = Mathf.Lerp(jaw, 1.25f, Sm(0.3f, 0.5f, k)); quick = 0.08f; coil = 0.4f * up; shake = up > 0.9f ? 0.4f : 0f; if (left < 0.05f) exact = true; }
            else if (!dk.Started) { h.z = -1.7f; jaw = -0.6f; }          // before the fight: only a long dark shape under the surface
            else if (dk.Started && c == null && dk.NextAttack - ck < 0.9f && !Net.Client) { h.z += 0.8f * Sm(0.9f, 0.2f, dk.NextAttack - ck); }
            if (dk.Shielded && !exact) { h.z += 0.5f; shake = Mathf.Max(shake, 0.35f); }
            float ease = exact ? 1f : Soft(dt, quick); _h = Mix(_h, h, ease); _d = Mix(_d, d, exact ? 1f : Soft(dt, quick * 0.8f)).One; _jaw += (jaw - _jaw) * Soft(dt, 0.05f); _r = Mix(_r, root, dt == 0f ? 1f : Soft(dt, exact ? 0.05f : 0.12f)); _coil += (coil - _coil) * Soft(dt, coil < _coil ? 0.05f : 0.2f); _raise = shake; if (shake > 0f) { _h = _h + V(0.05f * shake * Mathf.Sin(now * 57f), 0.07f * shake * Mathf.Sin(now * 49f), 0.04f * shake * Mathf.Sin(now * 63f)); }
            Tail(dk, c, ck, since, now, dt); Rope(dt, now, hs); Spine(now, dk); Effects(dk, c, ck, now, dt, dead, pinned);
        }
        /// <summary>His way across the deck, x tiles from where the run starts: up out of the water, over the grating, the sine, and down again.</summary>
        static P OnRun(float x) { float lx = _runWay > 0 ? -3f + x : EelFightSpec.CoreW + 3f - x, edge = Mathf.Min(x, EelFightSpec.CoreW + 6f - x); return At(lx, EelFightSpec.SerpY(lx, _runC, _runP), Mathf.Lerp(-1.3f, 0.86f, Sm(-1.5f, 1.6f, edge))); }
static readonly P[] _way = new P[(EelFightSpec.CoreW + 6) * 4 + 1]; static readonly float[] _far = new float[(EelFightSpec.CoreW + 6) * 4 + 1]; static float Walked(float x) { float q = Mathf.Clamp(x * 4f, 0f, _way.Length - 1.001f); int i = (int)q; return Mathf.Lerp(_far[i], _far[i + 1], q - i); }

        /// <summary>The tail, for the slap: it comes up out of the water on the side of the strip, stands over the deck, bends back, and falls along it.</summary>
        static void Tail(EelDeck dk, EelDeck.Tell c, float ck, float since, float now, float dt)
        {
            bool tell = c != null && c.Kind == "tail" && !dk.Dead, lies = !tell && dk.LastSlamKind == 2 && since >= 0f && since < EelFightSpec.Expose + 0.5f && !dk.Dead && !dk.Pinned; if (!tell && !lies) { _tailUp = Mathf.MoveTowards(_tailUp, 0f, dt / 0.35f); return; }
            int side = tell ? c.Side : _tailSide; if (side < 0) return; float k = tell ? Mathf.Clamp01((ck - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)) : 1f, x = tell ? c.X : dk.LastSlamX, y = tell ? c.Y : dk.LastSlamY; if (tell && side != _tailSide) { if (_tailUp > 0.05f && k < 0.2f) { _tailUp = Mathf.MoveTowards(_tailUp, 0f, dt / 0.16f); return; } _tailSide = side; }
            P into = side == 0 ? V(1f, 0f, 0f) : side == 1 ? V(-1f, 0f, 0f) : side == 2 ? V(0f, -1f, 0f) : V(0f, 1f, 0f), foot = side == 0 ? At(-3.4f, y, -1.2f) : side == 1 ? At(EelFightSpec.CoreW + 3.4f, y, -1.2f) : side == 2 ? At(x, -3.4f, -1.2f) : At(x, EelFightSpec.CoreH + 4.2f, -1.2f); float far = (EelFightSpec.TailLength * 0.95f + (side == 3 ? 4.2f : 3.4f)) * (side < 2 ? 1f : 2f); var down = foot + into * far; down.z = 0.55f;
            var high = foot + into * (0.6f - 2.0f * Sm(0.45f, 0.78f, k)) + V(0f, 0f, 9.0f); float rise = Sm(0.14f, 0.55f, k), slap = Mathf.Clamp01((k - 0.82f) / 0.18f); slap *= slap; var tip = Mix(foot + V(0f, 0f, -1f), high, rise); if (slap > 0f) { float a = slap * 1.5708f; tip = foot + into * (far * Mathf.Sin(a)) + V(0f, 0f, 1.7f + 7.4f * Mathf.Cos(a)); tip.z = Mathf.Max(0.55f, tip.z - 1.7f * slap); } if (k > 0.55f && slap <= 0f) tip = tip + V(0.12f * Mathf.Sin(now * 41f), 0.12f * Mathf.Cos(now * 37f), 0f);
            if (lies) { float back = Sm(EelFightSpec.Expose, EelFightSpec.Expose + 0.5f, since); tip = Mix(down + V(0f, 0f, 0.35f * Mathf.Exp(-since * 8f) * Mathf.Abs(Mathf.Sin(since * 26f))) + into * (0.15f * Mathf.Sin(now * 2.2f)), foot + V(0f, 0f, -1f), back); if (back >= 1f) _tailSide = -1; }
            _tip = tip; _tailRoot = foot; _tailBend = slap; _tailInto = into; _tailUp = tell ? Mathf.Max(_tailUp, Mathf.Clamp01(rise * 3f)) : 1f;
        }
        static float _tailBend; static P _tailInto;

        /// <summary>Where the i-th link of the rope would lie in peace: round the deck, a few tiles off, away from the head.</summary>
        static P Lying(int i)
        {
            float s = i * (Long - 6f) / (Links - 1), hw = EelFightSpec.CoreW / 2f + 6.4f, hh = (EelFightSpec.CoreH / 2f + 5.6f) / Sin; var mid = At(EelFightSpec.CoreW / 2f, EelFightSpec.CoreH / 2f); bool east = _r.x > mid.x; float a0 = Mathf.Atan2((_r.y - mid.y) / hh, (_r.x - mid.x) / hw), a = a0 + (east ? -1f : 1f) * s / 19f; return V(mid.x + Mathf.Cos(a) * hw * 1.06f, mid.y + Mathf.Sin(a) * hh * 1.02f, -1.15f);
        }
        static void Rope(float dt, float now, int side)
        {
            if (dt <= 0f) return; int n = Mathf.Clamp(Mathf.CeilToInt(dt * 60f), 1, 12); float h = dt / n; float len = Mathf.Max(8f, Long - _neckN * Piece - (_tailUp > 0f ? _tailN * Piece : 0f)), gap = len / (Links - 1); var top = Flat(_r); top.z = -1.15f; for (int step = 0; step < n; step++)
            {
                for (int i = 1; i < Links; i++) { var v = (_rope[i] - _old[i]) * Mathf.Exp(-2.2f * h); var want = Lying(i) - _rope[i]; _old[i] = _rope[i]; _rope[i] = _rope[i] + v + want * (1.1f * h * h * 60f * 0.10f); }
                _rope[0] = _old[0] = top; bool held = _tailUp > 0.3f; if (held) { var e = Flat(_tailRoot); e.z = -1.15f; _rope[Links - 1] = Mix(_rope[Links - 1], e, Soft(h, 0.10f)); }
                for (int it = 0; it < 10; it++) for (int i = 1; i < Links; i++) { var q = _rope[i] - _rope[i - 1]; float l = q.Length + 1e-4f, over = (l - gap) / l; if (i == 1) _rope[i] = _rope[i] - q * over; else if (held && i == Links - 1) _rope[i - 1] = _rope[i - 1] + q * over; else { _rope[i] = _rope[i] - q * (over * 0.5f); _rope[i - 1] = _rope[i - 1] + q * (over * 0.5f); } }
            }
        }

        /// <summary>Lays all of him along one line: neck, rope, tail; then which way his back is at every point.</summary>
        static void Spine(float now, EelDeck dk)
        {
            var neck0 = _h - _d * (HeadLong - 0.03f); int n; var root = _r; bool runs = _travel >= 0f && dk.IsRunning; if (runs) { n = 0; }
            else
            {
                var way = Flat(_h - root); float far = way.Length; way = way * (1f / Mathf.Max(0.01f, far)); float high = Mathf.Max(0f, _h.z); var c1 = neck0 - _d * (0.30f * (neck0 - root).Length + 0.5f); if (c1.z < 0.9f && neck0.z > 0f) c1.z = Mathf.Max(c1.z, 0.9f); var c2 = root + V(0f, 0f, 2.0f + 0.55f * high + 0.06f * far) - way * (2.6f * _coil * (0.4f + 0.12f * high)); if (high < 1.5f && far < 4f) { c1 = Mix(neck0, root, 0.33f); c2 = Mix(neck0, root, 0.66f); }
                float len = 0f; var was = neck0; for (int i = 1; i <= 24; i++) { var p = Bez(neck0, c1, c2, root, i / 24f); len += (p - was).Length; was = p; } n = Mathf.Clamp(Mathf.RoundToInt(len / Piece), 6, 96); int q = 0; float got = 0f; was = neck0; Sp[0] = neck0; for (int i = 1; i <= 160 && q < n; i++) { var p = Bez(neck0, c1, c2, root, i / 160f); float l = (p - was).Length; while (q < n && got + l >= (q + 1) * len / n - 1e-4f) { float u = ((q + 1) * len / n - got) / Mathf.Max(1e-5f, l); Sp[++q] = Mix(was, p, u); } got += l; was = p; } while (q < n) Sp[++q] = root;
                for (int i = 0; i <= n; i++) { float s = i * Piece, env = Mathf.Sin(Mathf.PI * i / n); Sp[i] = Sp[i] + V(0f, 0.16f * env * Mathf.Sin(s * 0.9f - now * 3.1f), 0.07f * env * Mathf.Sin(s * 1.1f - now * 2.3f)); }
            }
            _neckN = n; int tail = 0; if (_tailUp > 0f && _travel < 0f)
            {
                var foot = _tailRoot; var c1 = foot + V(0f, 0f, 3.2f * (1f - 0.35f * _tailBend)) - _tailInto * (0.8f * (1f - _tailBend)); var c2 = _tip - (_tailBend > 0.5f ? _tailInto * 3f - V(0f, 0f, 0.35f) : V(0f, 0f, 3f) + _tailInto * 1.2f * (1f - _tailBend)); float len = 0f; var was = foot; for (int i = 1; i <= 20; i++) { var p = Bez(foot, c1, c2, _tip, i / 20f); len += (p - was).Length; was = p; } tail = Mathf.Clamp(Mathf.RoundToInt(len / Piece), 4, 60); if (n + tail > K - 12) tail = Mathf.Max(4, K - 12 - n); for (int i = 0; i <= tail; i++) Sp[K - 1 - tail + i] = Bez(foot, c1, c2, _tip, i / (float)tail);
            }
            _tailN = tail; int from = n, to = K - 1 - tail; if (_travel >= 0f)
            {
                float lead = runs ? HeadLong : 0f; for (int i = runs ? 0 : n + 1; i < K; i++) { float d = _travel - (i - (runs ? 0 : n)) * Piece - lead; if (d > _runLen) { Sp[i] = _r + V(0.6f * Mathf.Sin(i * 0.4f), 0.6f * Mathf.Cos(i * 0.4f), -1.2f); continue; } Sp[i] = AlongRun(d); }
            }
            else for (int i = from + 1; i < to || tail == 0 && i <= to; i++) { float u = (i - from) / (float)Mathf.Max(1, to - from) * (Links - 1); int a = Mathf.Min(Links - 2, (int)u); var p = Mix(_rope[a], _rope[a + 1], u - a); var t = Flat(_rope[a + 1] - _rope[a]).One; float s = i * Piece, env = Mathf.Clamp01((i - from) / 14f) * (tail == 0 ? 1f : Mathf.Clamp01((to - i) / 14f)), w = 0.75f * env * Mathf.Sin(s * 0.62f - now * 2.6f); p = p + V(-t.y * w, t.x * w, 0f); p.z = -1.30f + 0.85f * env * Mathf.Sin(s * 0.36f - now * 1.1f) * (0.6f + 0.4f * Mathf.Sin(now * 0.23f)); Sp[i] = p; }
            // the joins are eased, so nothing kinks
            for (int pass = 0; pass < 3; pass++) { for (int i = 1; i < K - 1; i++) Tan[i] = (Sp[i - 1] + Sp[i + 1]) * 0.25f + Sp[i] * 0.5f; for (int i = runs ? 1 : 2; i < K - 1; i++) Sp[i] = Tan[i]; }
            for (int i = 0; i < K; i++) Tan[i] = (Sp[Mathf.Max(0, i - 1)] - Sp[Mathf.Min(K - 1, i + 1)]).One; Tan[0] = _d;          // (towards the head)
            var up = V(0f, 0f, 1f) - Tan[0] * Tan[0].z; if (up.Length < 0.25f) up = Flat(_r - _h).One * (Tan[0].z < 0f ? -1f : 1f); up = (up - Tan[0] * up.Dot(Tan[0])).One; Up[0] = up; for (int i = 1; i < K; i++) { up = (up - Tan[i] * up.Dot(Tan[i])).One; var level = V(0f, 0f, 1f) - Tan[i] * Tan[i].z; float can = level.Length; if (can > 0.3f) up = (up + level * (0.10f * can)).One; Up[i] = up; }
        }
        /// <summary>The place d tiles along his way across the deck (before it: still in the water behind it).</summary>
        static P AlongRun(float d) { if (d < 0f) return _way[0] + V(_runWay * d, 0.8f * Mathf.Sin(d * 0.6f), -0.2f); int lo = 0, hi = _way.Length - 1; if (d >= _runLen) return _way[hi]; while (hi - lo > 1) { int m = (lo + hi) / 2; if (_far[m] > d) hi = m; else lo = m; } return Mix(_way[lo], _way[hi], (d - _far[lo]) / Mathf.Max(1e-5f, _far[hi] - _far[lo])); }

        // ---- the skin ----
        /// <summary>A stretch of him that is sorted among the bodies by where it stands on the floor (Y, map tiles down): its mesh lies round the deck's corner, y up.</summary>
        internal sealed class Part { public UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public float Y; public bool Shows; public int From; }
        internal static readonly Part[] Parts = new Part[(K - 1 + PerChunk - 1) / PerChunk]; internal static readonly Part Skull = new Part(), Under = new Part(); static readonly Vector3[] Vv = new Vector3[K * (Round + 2)], Nn = new Vector3[K * (Round + 2)]; static readonly Vector2[] Uu = new Vector2[K * (Round + 2)]; static readonly int[] Tt = new int[K * (Round + 2) * 6]; static readonly P[] Hv = new P[4096], Hn = new P[4096]; static readonly M[] Ht = new M[2]; static readonly P[] Hp = new P[2]; static readonly int[] Order = new int[PerChunk]; static readonly float[] Depth = new float[PerChunk];
        static Vector3 See(P p, bool dry) { float z = dry ? Mathf.Max(0f, p.z) : p.z; return new Vector3(p.x, p.y * Sin + z * Cos, 0f); }
        static Vector3 Face(P q) => new Vector3(q.x, q.z * Cos + q.y * Sin, q.y * Cos - q.z * Sin);
        static void Skin()
        {
            const int C = Round + 2; for (int part = 0; part < Parts.Length; part++)
            {
                var p = Parts[part] ??= new Part(); p.From = part * PerChunk; int a = p.From, b = Mathf.Min(K - 1, a + PerChunk), vn = 0, tn = 0; bool any = false; float low = -999f; for (int i = a; i < b; i++) any |= Dry(i) || Dry(i + 1); p.Shows = any; if (!any) continue;
                for (int i = a; i <= b; i++) { Rings(i, vn, true); vn += C; if (Dry(i)) low = Mathf.Max(low, -Sp[i].y * Sin); }
                int m = b - a; for (int i = 0; i < m; i++) { Order[i] = i; var q = (Sp[a + i] + Sp[a + i + 1]) * 0.5f; Depth[i] = q.z * Sin - q.y * Cos; } System.Array.Sort(Depth, Order, 0, m); for (int o = 0; o < m; o++) { int i = Order[o]; if (Dry(a + i) || Dry(a + i + 1)) tn = Segment(i * C, tn, a + i); } p.Y = low + 0.35f; Put(p.Mesh, vn, tn);
            }
            // what is under the surface: one dark shape, under everything
            { int vn = 0, tn = 0; for (int i = 0; i < K; i++) { Rings(i, vn, false); vn += C; } for (int i = K - 2; i >= 0; i--) if (Wet(i) && Wet(i + 1)) tn = Segment(i * C, tn, i); Under.Shows = tn > 0; if (tn > 0) Put(Under.Mesh, vn, tn); }
            // the head
            var g = _head; var f = _d; var up = Up[0]; var left = up.Cross(f).One; up = f.Cross(left).One; var turn = new M { a = f.x, b = left.x, c = up.x, d = f.y, e = left.y, f = up.y, g = f.z, h = left.z, i = up.z }; float sc = Size / 32f; Ht[0] = turn; Hp[0] = V(0f, 0f, 0f); Ht[1] = turn * M.Sy(0.42f * Mathf.Max(_jaw, -0.55f) - 0.02f); Hp[1] = turn * g.J[1]; g.Skin(Ht, Hp, Hv, Hn); var at = _h - _d * HeadLong; for (int i = 0; i < g.Of.V.Length; i++) { var q = Hv[i]; q = q * sc + at; if (q.z < 0f) q.z = 0f; Hv[i] = q * 32f; } LiveMaw.Build(Hv, Hn, 0f, false, g.Of, Skull.Mesh); Skull.Shows = _h.z > -0.75f; Skull.Y = -(_h.y * Sin) + 0.45f;
        }
        static bool Dry(int i) => Sp[i].z > -Thick(i * Piece) && (Sp[i].z > 0.45f || Water(Sp[i].x, -Sp[i].y * Sin));          // (what swims under the deck is not seen on it)
        internal static bool FacesAway => _d.y > 0.1f;
        static bool Wet(int i) => Sp[i].z < Thick(i * Piece) * 0.6f && Water(Sp[i].x, -Sp[i].y * Sin);
        static void Rings(int i, int v, bool dry)
        {
            float s = i * Piece, r = Thick(s) * (1f + 0.02f * Mathf.Sin(s * 2f - _at * 2.2f)); var c = Sp[i]; float line = Mathf.Lerp(Mathf.Sqrt(Mathf.Max(0f, r * r - c.z * c.z)), r, Mathf.Clamp01((Mathf.Abs(Tan[i].z) - 0.5f) * 2f)); if (c.z < -r) line = 0f; var n = Up[i];          // (where he goes under, his outline is the water's edge on his back: it narrows to nothing, it is not cut off)
             var side = n.Cross(Tan[i]).One; float u = Mathf.Clamp01(s / Long); for (int j = 0; j < Round; j++) { float a = (j / (float)(Round - 1) - 0.5f) * 6.2831853f, k = Mathf.Cos(a), l = Mathf.Sin(a); var o = n * k + side * l; var at = c + o * r; if (dry && at.z < 0f) { float q = Mathf.Sqrt(o.x * o.x + o.y * o.y) + 1e-4f, to = Mathf.Min(q * r, line); at = V(c.x + o.x / q * to, c.y + o.y / q * to, 0f); } Vv[v + j] = See(at, dry); Nn[v + j] = Face(o); Uu[v + j] = new Vector2(u, (j / (float)(Round - 1)) * 0.8f); }
            var root = c + n * (r * 0.92f); var tip = c + n * (r + Fin(s)) - Tan[i] * (0.25f * Fin(s)); if (dry && tip.z < 0f) tip = root;  Vv[v + Round] = See(root, dry); Vv[v + Round + 1] = See(tip, dry); Nn[v + Round] = Nn[v + Round + 1] = Face((side * (side.z * Sin - side.y * Cos > 0f ? 1f : -1f) + n * 0.5f).One); Uu[v + Round] = new Vector2(u, 0.803f); Uu[v + Round + 1] = new Vector2(u, 0.998f);
        }
        static int Segment(int v, int t, int i)
        {
            const int C = Round + 2; if ((Sp[i + 1] - Sp[i]).Length > 0.8f) return t;          // (a join under water that has not caught up yet: not drawn)
            bool behind = Up[i].z * Sin - Up[i].y * Cos < 0f; void Fin_() { int a = v + Round; Tt[t++] = a; Tt[t++] = a + 1; Tt[t++] = a + C + 1; Tt[t++] = a; Tt[t++] = a + C + 1; Tt[t++] = a + C; } if (behind) Fin_();
            for (int j = 0; j < Round - 1; j++) { int a = v + j, b = a + 1, c = a + C, d = c + 1; if (Turned(a, b, d)) { Tt[t++] = a; Tt[t++] = d; Tt[t++] = b; } if (Turned(a, d, c)) { Tt[t++] = a; Tt[t++] = c; Tt[t++] = d; } } if (!behind) Fin_(); return t;
        }
        /// <summary>Does this side of him look at us? (Unity's front is clockwise.)</summary>
        static bool Turned(int a, int b, int c) { var p = Vv[a]; var q = Vv[b]; var r = Vv[c]; return (q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y) > 0f; }
        static void Put(UnityEngine.Mesh m, int vn, int tn) { m.Clear(); m.SetVertices(Vv, 0, vn); m.SetNormals(Nn, 0, vn); m.SetUVs(0, Uu, 0, vn); m.SetTriangles(Tt, 0, tn, 0, false); m.bounds = new Bounds(Vector3.zero, new Vector3(200f, 200f, 1f)); }

        // ---- for the view, the harness and the films ----
        /// <summary>Which of his four skins he wears: more wounds with every pole that has gone.</summary>
        internal static int Stage { get { float hp = EelArena.Hp / (float)EelArena.MaxHp; return EelArena.Deck != null && EelArena.Deck.Dead || hp <= 0.25f ? 3 : hp <= 0.5f ? 2 : hp <= 0.75f ? 1 : 0; } }
        internal static Texture2D BodySkin => _skins == null ? null : _skins[Mathf.Min(Stage, _skins.Length - 1)]; internal static Texture2D HeadSkin => _head?.Of.Looks[Mathf.Min(Stage, _head.Of.Looks.Length - 1)];
        public static bool PoseNow(float now) { if (!Drawn) return false; if (now != _at) { Tick(EelArena.Deck, now); Skin(); } _drawn = now; After(EelArena.Deck, now); return true; }
        /// <summary>His nose (the deck's tiles, y down; height), how far he is stretched beyond his length, and how sharp his sharpest bend is above the water (radians a piece).</summary>
        internal static (float x, float y) Middle => (_h.x - _d.x * HeadMid, -(_h.y - _d.y * HeadMid) * Sin);
        internal static (float x, float y, float z, float stretch, float bend) StateOf() { float worst = 0f, bend = 0f; for (int i = 1; i < K; i++) { worst = Mathf.Max(worst, (Sp[i] - Sp[i - 1]).Length / Piece); if (i < K - 1 && Sp[i].z > 0f) bend = Mathf.Max(bend, Mathf.Acos(Mathf.Clamp(Tan[i].Dot(Tan[i + 1]), -1f, 1f))); } return (_h.x, -_h.y * Sin, _h.z, worst, bend); }
        internal static P Bone(int i) => Sp[i]; internal static int Bones => K;
    }
}
