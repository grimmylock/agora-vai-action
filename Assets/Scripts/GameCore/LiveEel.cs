// 2026-12-31 (Yan: "2 more bosses ... the EEL and the Pallid Elder. Apply the same as we did in the elder gaunt fight"): the eel as one body bent live: a head out of Blender (ArtSource/mutants3d/eel, after Yan's own drawing), and behind it 34 tiles of tube with a fin, of one length
// always. View only: EelDeck.cs keeps the fight. The body has three parts that pass into one another: the neck, which stands out of the water and does what the attack asks; the length in the water, a rope with weight that trails round the deck and is pulled along; the tail, which can
// come up on any side. What is under the surface is drawn dark and thin, what is under the deck is hidden: he can come up anywhere.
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
        const int K = 137, Round = 17, Links = 58, PerChunk = 4;
        static LiveRig _head; static bool _tried; static Texture2D[] _skins;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; _head = null; _tried = false; _skins = null; Forget(); }
        public static void Forget() { _set = false; _at = -9f; _drawn = -9f; ForgetSlams(); ForgetFx(); }
        static LiveRig Get() { if (_head == null && !_tried) { _tried = true; _head = LiveRig.Load("eel_head"); _skins = LiveMaw.Skins_("Models/live_eel_body_skin", FilterMode.Bilinear); if (_skins.Length == 0) _head = null; if (_head != null) WithPole(_head); } return _head; }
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
        static float Thick(float s) => s < 7f ? Mathf.Lerp(0.86f, 1.04f, Sm(0f, 7f, s)) : s < 24f ? Mathf.Lerp(1.04f, 0.78f, Sm(9f, 24f, s)) : 0.78f * Mathf.Pow(Mathf.Clamp01((34.15f - s) / 10.15f), 0.62f);
        static float Fin(float s) => (s < 2f ? 0.25f + 0.2f * s : s < 24f ? 0.65f : Mathf.Lerp(0.65f, 1.05f, Sm(24f, 29f, s))) * Mathf.Clamp01((34.2f - s) * 0.7f);

        // ---- how he is now ----
        static bool _set; static float _at = -9f, _drawn = -9f, _jaw, _raise, _sway, _tailUp, _coil, _was; static P _h, _d, _r, _tip, _tailRoot; static P _fromH, _fromD; static float _fromAt = -9f, _slamWas = -99f; static object _cur;
        static readonly P[] Sp = new P[K], Up = new P[K], Tan = new P[K]; static int _neckN, _tailN;
        static readonly P[] _wish = new P[K]; static P _foot, _outward;
        /// <summary>The neck as laid out, walked again from the head by somebody who cannot turn sharper than a body that thick can bend: it takes a wider loop where the way was folded short. It ends wherever it has gone deep; the length in the water hangs on there. Gives back how many pieces it took.</summary>
        static int Supple(int n, P from, P root)
        {
            const float most = 0.19f; for (int i = 0; i <= n; i++) { _wish[i] = Sp[i]; float off = Shore(Sp[i].x, -Sp[i].y * Sin); if (off < 1.4f) _wish[i].z = Mathf.Max(_wish[i].z, 0.65f - 0.4f * off); } float ahead = _h.z > 1.6f ? 2.4f : 1.4f; var t = _d * -1f; var p = from; bool sinks = false; int j = 1, q = 0, last = Mathf.Min(130, n + 40); while (q < last)
            {
                while (j < n && (_wish[j] - p).Length < ahead) j++; var want = (_wish[j] - p).One; if (j >= n) { var home = root - p; want = Flat(home).Length > 1.5f && !sinks ? home.One : V(0f, 0f, -1f); sinks |= Flat(home).Length <= 1.5f; } float a = Mathf.Acos(Mathf.Clamp(t.Dot(want), -1f, 1f)); if (a > most) { var side = want - t * t.Dot(want); if (side.Length < 0.01f) side = V(-t.y, t.x, 0.2f); t = (t * Mathf.Cos(most) + side.One * Mathf.Sin(most)).One; } else t = want; p = p + t * Piece; Sp[++q] = p; if (j >= n && p.z < -2f) break;
            }
            _foot = Sp[q]; return q;
        }
        /// <summary>How far a place is from the deck's edge and the walkway (x -2 to 0, north of it), out over the water (tiles; 0: over them).</summary>
        static float Shore(float x, float y) { float dx = Mathf.Max(-2f - x, x - EelFightSpec.CoreW - 2f), dy = Mathf.Max(-2f - y, y - EelFightSpec.CoreH - 2.6f), d = dx > 0f && dy > 0f ? Mathf.Sqrt(dx * dx + dy * dy) : Mathf.Max(dx, dy); if (y < 0f) d = Mathf.Min(d, Mathf.Max(-2f - x, x)); return Mathf.Max(0f, d); }
        static bool Water(float x, float y) { if (x > -2.2f && y > -2.2f && x < EelFightSpec.CoreW + 2.2f && y < EelFightSpec.CoreH + 2.6f) return false; if (y < (x > 0f && x < 25f ? -6f : -8f) || y > 20f || x < -15f || x > 35f) return false; return !(x > -2.2f && x < 0.2f && y < 0f); }          // (in the north the pit's wall stands in the water at y -6, ArtSource/plans/depths_v3_3.txt)

        static void Tick(EelDeck dk, float now)
        {
            float dt = now - _at; if (!_set || dt < 0f || dt > 0.5f) { _set = true; dt = 0f; float side = dk.HomeX > EelFightSpec.CoreW / 2f ? 1f : -1f; _r = At(dk.HomeX, dk.HomeYNow, -1f); _h = _r + V(-side * 2f, 0f, 0.6f); _d = V(-side, 0f, 0f); Lay(); _cur = null; _slamWas = dk.LastSlamAt; _tailUp = 0f; }
            _at = now; float ck = dk.Now; var c = dk.Cur; if (!ReferenceEquals(c, _cur) || c != null && c.Start != _was) { _cur = c; _was = c?.Start ?? 0f; _fromH = _h; _fromD = _d; _fromAt = now; }
            bool dead = dk.Dead, pinned = dk.Pinned && dk.PinnedPole >= 0;
            if (dk.Whole) { WholeTick(dk, c, ck, now, dt); Effects(dk, c, ck, now, dt, dead, pinned); return; } if (_onWay) WholeEnds(dk); if (PipeTick(dk, c, ck, ck - dk.LastSlamAt, now, dt)) return;
            P h = _h, d = _d, root = _r; float jaw = 0f, quick = 0.2f, coil = 0f, shake = 0f, since = ck - dk.LastSlamAt; bool exact = false; Act(dk, c, ck, since, now, dt, ref h, ref d, ref root, ref jaw, ref quick, ref coil, ref shake, ref exact);
            float ease = exact ? 1f : Soft(dt, quick); _h = Mix(_h, h, ease); _d = Mix(_d, d, exact ? 1f : Soft(dt, quick * 0.8f)).One; _jaw += (jaw - _jaw) * Soft(dt, 0.05f); _r = Mix(_r, root, dt == 0f ? 1f : Soft(dt, exact ? 0.05f : 0.12f)); _coil += (coil - _coil) * Soft(dt, coil < _coil ? 0.05f : 0.2f); _raise = shake; if (shake > 0f) { _h = _h + V(0.05f * shake * Mathf.Sin(now * 57f), 0.07f * shake * Mathf.Sin(now * 49f), 0.04f * shake * Mathf.Sin(now * 63f)); }
            Tail(dk, c, ck, since, now, dt); Rope(dt); Spine(now, dk); Effects(dk, c, ck, now, dt, dead, pinned);
        }
        /// <summary>Where the i-th point of his way lies before he has swum anywhere: round the deck, a few tiles off, away from the head.</summary>
        static P Lying(int i)
        {
            float s = i * Gap, hw = EelFightSpec.CoreW / 2f + 6.4f, hh = (EelFightSpec.CoreH / 2f + 5.6f) / Sin; var mid = At(EelFightSpec.CoreW / 2f, EelFightSpec.CoreH / 2f); bool east = _r.x > mid.x; float a0 = Mathf.Atan2((_r.y - mid.y) / hh, (_r.x - mid.x) / hw), a = a0 + (east ? -1f : 1f) * s / 19f; return V(mid.x + Mathf.Cos(a) * hw * 1.06f, mid.y + Mathf.Sin(a) * hh * 1.02f, -1.15f);
        }
        // His length under the water lies where he swam: every piece of him follows the one before it along the way his root went (points Gap tiles apart, the first where he is now). Curls loosen slowly. (Until 2026-12-31 it was a chain pulled about by forces: it trembled.)
        const float Gap = 0.5f; static readonly P[] _trail = new P[90]; static float _nf; static void Lay() { for (int i = 0; i < _trail.Length; i++) _trail[i] = Lying(i); _nf = 30f; }
        static void Rope(float dt)
        {
            var at = Flat(_r); at.z = -1.30f; if (Flat(at - _trail[1]).Length > 8f) Lay(); for (int go = 0; go < 20; go++) { var q = at - _trail[1]; float l = Flat(q).Length; if (l < Gap * 2f) break; for (int i = _trail.Length - 1; i > 1; i--) _trail[i] = _trail[i - 1]; _trail[1] = _trail[2] + q * (Gap / l); } _trail[0] = at; if (dt <= 0f) return;
            _nf += (_neckN - _nf) * Soft(dt, 0.35f); float ease = Mathf.Min(0.4f, dt * 1.2f); for (int i = 2; i < _trail.Length - 1; i++) _trail[i] = _trail[i] + ((_trail[i - 1] + _trail[i + 1]) * 0.5f - _trail[i]) * ease;
        }
        static P Along(float far) { float e = Flat(_trail[0] - _trail[1]).Length; if (far <= e) return Mix(_trail[0], _trail[1], Mathf.Clamp01(far / Mathf.Max(0.01f, e))); float u = 1f + (far - e) / Gap; int a = Mathf.Min(_trail.Length - 2, (int)u); return Mix(_trail[a], _trail[a + 1], Mathf.Min(1f, u - a)); }

        /// <summary>Lays all of him along one line: neck, rope, tail; then which way his back is at every point.</summary>
        static void Spine(float now, EelDeck dk)
        {
            var neck0 = _h - _d * (HeadLong - 0.03f); int n; var root = _r;
            {
                var way = Flat(_h - root); float far = way.Length; way = way * (1f / Mathf.Max(0.01f, far)); float high = Mathf.Max(0f, _h.z); var c1 = neck0 - _d * Mathf.Min(4.6f, 0.30f * (neck0 - root).Length + 0.5f); if (c1.z < 0.9f && neck0.z > 0f) c1.z = Mathf.Max(c1.z, 0.9f); var c2 = root + V(0f, 0f, 2.0f + 0.55f * high + 0.06f * far) - way * (2.6f * _coil * (0.4f + 0.12f * high)); { var across = V(-way.y, way.x, 0f) * (Mathf.Abs(way.x) > 0.5f ? Mathf.Sign(way.x) : _bend); var s1 = neck0 - _d * 2.6f - across * (2.6f + 0.25f * high) + V(0f, 0f, -0.25f * high); var s2 = root + across * (3.6f + 0.2f * high) + way * 1.0f + V(0f, 0f, 1.6f + 0.55f * high); c1 = Mix(c1, s1, _ess); c2 = Mix(c2, s2, _ess); }          // drawn back: the neck folds into an S from side to side, as a snake's does
                c1 = c1 + _bow * 0.5f; c2 = c2 + _bow; if (_loopAt > 0f) { c1 = Mix(c1, neck0 + _loopWay * Mathf.Max(1.5f * (1f - _loopIn), _loop - (neck0 - root).Dot(_loopWay)) + V(0f, 0f, 0.5f - 0.8f * _loopIn), _loopAt); c2 = Mix(c2, root + _loopWay * _loop + V(0f, 0f, 1.6f * (1f - _loopIn)), _loopAt); } else if (_h.z < -1f || high < 1.5f && far < 4f) { c1 = Mix(neck0, root, 0.33f); c2 = Mix(neck0, root, 0.66f); }
                float len = 0f; var was = neck0; for (int i = 1; i <= 24; i++) { var p = Bez(neck0, c1, c2, root, i / 24f); len += (p - was).Length; was = p; } n = Mathf.Clamp(Mathf.RoundToInt(len / Piece), 6, 120); int q = 0; float got = 0f; was = neck0; Sp[0] = neck0; for (int i = 1; i <= 160 && q < n; i++) { var p = Bez(neck0, c1, c2, root, i / 160f); float l = (p - was).Length; while (q < n && got + l >= (q + 1) * len / n - 1e-4f) { float u = ((q + 1) * len / n - got) / Mathf.Max(1e-5f, l); Sp[++q] = Mix(was, p, u); } got += l; was = p; } while (q < n) Sp[++q] = root;
                for (int i = 0; i <= n; i++) { float s = i * Piece, env = Mathf.Sin(Mathf.PI * i / n), wide = env * (0.20f + 0.75f * _waves); Sp[i] = Sp[i] + V(-way.y, way.x, 0f) * (wide * Mathf.Sin(s * Mathf.Lerp(0.85f, 0.60f, _waves - 0.9f) - _roll)) + V(0f, 0f, env * (0.08f + 0.28f * _waves) * Mathf.Sin(s * 1.1f - _roll * 0.8f)); if (!_under && !Water(Sp[i].x, -Sp[i].y * Sin)) Sp[i].z = Mathf.Max(Sp[i].z, 0.9f * Thick(s)); }          // a wave runs down him all the time; when he thrashes it throws him about
            }
            n = Supple(n, neck0, root); _neckN = n; int tail = 0; if (_tailUp > 0f)
            {
                var foot = _tailRoot; var c1 = foot + V(0f, 0f, 3.2f * (1f - 0.35f * _tailBend)) - _tailInto * (0.8f * (1f - _tailBend)); var c2 = _tip - (_tailBend > 0.5f ? _tailInto * 3f - V(0f, 0f, 0.35f) : V(0f, 0f, 3f) + _tailInto * 1.2f * (1f - _tailBend)); float len = 0f; var was = foot; for (int i = 1; i <= 20; i++) { var p = Bez(foot, c1, c2, _tip, i / 20f); len += (p - was).Length; was = p; } int ring = Mathf.RoundToInt(20f * _wind); tail = Mathf.Clamp(Mathf.RoundToInt(len / Piece), 4, 100) + ring; if (n + tail > K - 12) { tail = Mathf.Max(4, K - 12 - n); ring = Mathf.Min(ring, tail / 2); } for (int i = 0; i <= tail; i++) Sp[K - 1 - tail + i] = Bez(foot, c1, c2, _tip, Mathf.Min(1f, i / (float)(tail - ring))); for (int i = K - tail; i < K; i++) if (!Water(Sp[i].x, -Sp[i].y * Sin)) Sp[i].z = Mathf.Max(Sp[i].z, 0.9f * Thick(i * Piece));          // (on the deck, not in it)
            }
            _tailN = tail; int from = n, to = K - 1 - tail;
            var hang = _foot - Along(Mathf.Max(0f, (from - _nf) * Piece)); hang.z = 0f; for (int i = from + 1; i < to || tail == 0 && i <= to; i++)
            {
                float far = Mathf.Max(0f, (i - _nf) * Piece), s = i * Piece, env = Mathf.Clamp01((i - from) / 14f) * (tail == 0 ? 1f : Mathf.Clamp01((to - i) / 14f)); var p = Along(far); var t = Flat(Along(far + 0.6f) - Along(Mathf.Max(0f, far - 0.6f))); t = t.Length < 0.05f ? V(1f, 0f, 0f) : t.One; float w = 0.55f * env * Mathf.Sin(s * 0.55f - now * 1.6f); p = p + hang * Mathf.Exp((from - i) / 10f) + V(-t.y * w, t.x * w, 0f); p.z = Mathf.Min(-1.30f + 0.30f * env * Mathf.Sin(s * 0.36f - now * 0.8f), -Thick(s) - 0.05f); Sp[i] = p;
            }          // (his length stays under the surface, a dark coil: a hump of it above the water looked like a loose piece)
            if (tail > 0) Winds(dk.Cur, now);
            // the joins are eased, so nothing kinks; a neck folded short is rounded more
            for (int pass = 0; pass < 14; pass++) { for (int i = 1; i < n - 1; i++) Tan[i] = (Sp[i - 1] + Sp[i + 1]) * 0.25f + Sp[i] * 0.5f; for (int i = 1; i < n - 1; i++) Sp[i] = Tan[i]; }
            for (int pass = 0; pass < 3; pass++) { for (int i = 1; i < K - 1; i++) Tan[i] = (Sp[i + 1] - Sp[i - 1]).Length > 2f ? Sp[i] : (Sp[i - 1] + Sp[i + 1]) * 0.25f + Sp[i] * 0.5f; for (int i = 2; i < K - 1; i++) Sp[i] = Tan[i]; }
            if (!_under) for (int end = 0; end < (tail > 0 ? 2 : 1); end++)
            {   // what comes over the edge slopes up onto the deck; what has gone into the water once keeps clear of the edge
                int from_ = end == 0 ? 0 : K - 1, step = end == 0 ? 1 : -1, many = end == 0 ? n : tail; bool wet = false; var out_ = end == 0 ? _outward : _tailInto * -1f; for (int k = 0; k <= many; k++) { int i = from_ + k * step; float off = Shore(Sp[i].x, -Sp[i].y * Sin); if (!wet) { if (off >= 1.3f) { wet = true; continue; } Sp[i].z = Mathf.Max(Sp[i].z, 0.6f * Thick(i * Piece) - 2.2f * off); } else if (off < 1.2f && Sp[i].z < 1.2f) Sp[i] = Sp[i] + out_ * ((1.2f - off) * Mathf.Clamp01(1.2f - Sp[i].z)); }
                for (int pass = 0; pass < 14; pass++) { for (int k = 1; k < many - 1; k++) { int i = from_ + k * step; Tan[i] = (Sp[i - 1] + Sp[i + 1]) * 0.25f + Sp[i] * 0.5f; } for (int k = 1; k < many - 1; k++) { int i = from_ + k * step; Sp[i] = Tan[i]; } }          // (and no corner where the one becomes the other)
            }
            if (tail == 0) for (int pass = n < 40 ? -28 : 0; pass < 12; pass++) { int a = Mathf.Max(1, n - 14), b = Mathf.Min(K - 2, n + 10); for (int i = a; i <= b; i++) Tan[i] = (Sp[i - 1] + Sp[i + 1]) * 0.25f + Sp[i] * 0.5f; for (int i = a; i <= b; i++) Sp[i] = Tan[i]; }          // (where the neck goes over into the rest of him)
            Frames();
        }
        /// <summary>Which way he points and where his back is at every piece.</summary>
        static void Frames()
        {
            for (int i = 0; i < K; i++) Tan[i] = (Sp[Mathf.Max(0, i - 1)] - Sp[Mathf.Min(K - 1, i + 1)]).One; Tan[0] = _d;          // (towards the head)
            var up = V(0f, 0f, 1f) - Tan[0] * Tan[0].z; if (up.Length < 0.25f) up = Flat(_r - _h).One * (Tan[0].z < 0f ? -1f : 1f); up = Rolled(Tan[0], (up - Tan[0] * up.Dot(Tan[0])).One); Up[0] = up; for (int i = 1; i < K; i++) { up = (up - Tan[i] * up.Dot(Tan[i])).One; var level = V(0f, 0f, 1f) - Tan[i] * Tan[i].z; float can = level.Length; if (can > 0.3f) up = (up + level * (0.10f * can)).One; Up[i] = up; }
        }
        // ---- the skin ----
        /// <summary>A stretch of him that is sorted among the bodies by where it stands on the floor (Y, map tiles down): its mesh lies round the deck's corner, y up.</summary>
        internal sealed class Part { public UnityEngine.Mesh Mesh = new UnityEngine.Mesh(); public float Y; public bool Shows; public int From; }
        internal static readonly Part[] Parts = new Part[(K - 1 + PerChunk - 1) / PerChunk]; internal static readonly Part Skull = new Part(), Under = new Part(); static readonly Vector3[] Vv = new Vector3[K * (Round + 2)], Nn = new Vector3[K * (Round + 2)]; static readonly Vector2[] Uu = new Vector2[K * (Round + 2)]; static readonly int[] Tt = new int[K * (Round + 2) * 6]; static readonly P[] Hv = new P[4096], Hn = new P[4096]; static readonly M[] Ht = new M[2]; static readonly P[] Hp = new P[2]; static readonly int[] Order = new int[PerChunk]; static readonly float[] Depth = new float[PerChunk];
        static Vector3 See(P p, bool dry) { float z = dry ? Mathf.Max(0f, p.z) : p.z; return new Vector3(p.x, p.y * Sin + z * Cos, 0f); }
        /// <summary>In the picture; what is under water seems shallower than it is (and so stays clear of the deck's edge).</summary>
        static Vector3 Seen(P p) => new Vector3(p.x, p.y * Sin + (p.z < 0f ? p.z * 0.25f : p.z) * Cos, 0f);
        static Vector3 Face(P q) => new Vector3(q.x, q.z * Cos + q.y * Sin, q.y * Cos - q.z * Sin);
        static void Skin()
        {
            const int C = Round + 2; for (int part = 0; part < Parts.Length; part++)
            {
                var p = Parts[part] ??= new Part(); p.From = part * PerChunk; int a = p.From, b = Mathf.Min(K - 1, a + PerChunk), vn = 0, tn = 0; bool any = false; float low = -999f; for (int i = a; i < b; i++) any |= Dry(i) || Dry(i + 1); p.Shows = any; if (!any) continue;
                for (int i = a; i <= b; i++) { Rings(i, vn, true); vn += C; if (Dry(i)) low = low < -900f ? Near_(Sp[i]) : Mathf.Lerp(low, Near_(Sp[i]), 0.5f); }
                int m = b - a; for (int i = 0; i < m; i++) { Order[i] = i; var q = (Sp[a + i] + Sp[a + i + 1]) * 0.5f; Depth[i] = q.z * Sin - q.y * Cos; } System.Array.Sort(Depth, Order, 0, m); for (int o = 0; o < m; o++) { int i = Order[o]; if (Dry(a + i) || Dry(a + i + 1)) tn = Segment(i * C, tn, a + i); } p.Y = low + 0.35f; if (_pipe) p.Y = Mathf.Max(p.Y, -5.8f); Put(p.Mesh, vn, tn);
            }
            // what is under the surface: one dark shape, under everything
            { int vn = 0, tn = 0; for (int i = 0; i < K; i++) { Rings(i, vn, false); vn += C; } for (int i = K - 2; i >= 0; i--) if (Wet(i) && Wet(i + 1)) tn = Segment(i * C, tn, i); Under.Shows = tn > 0; if (tn > 0) Put(Under.Mesh, vn, tn); }
            // the head
            var g = _head; var f = _d; var up = Up[0]; var left = up.Cross(f).One; up = f.Cross(left).One; var turn = new M { a = f.x, b = left.x, c = up.x, d = f.y, e = left.y, f = up.y, g = f.z, h = left.z, i = up.z }; float sc = Size / 32f; Ht[0] = turn; Hp[0] = V(0f, 0f, 0f); Ht[1] = turn * M.Sy(0.42f * Mathf.Max(_jaw, -0.55f) - 0.02f); Hp[1] = turn * g.J[1]; g.Skin(Ht, Hp, Hv, Hn); var at = _h - _d * HeadLong; for (int i = 0; i < g.Of.V.Length; i++) { var q = Hv[i]; q = q * sc + at; if (q.z < 0f && !Water(q.x, -q.y * Sin)) q.z = 0f; Hz[i] = q.z; if (q.z < 0f) q.z *= 0.25f; Hv[i] = q * 32f; } PoleIn(at, f, left, up); if (_pipe) { LiveMaw.Cuts = true; LiveMaw.CutN = V(0f, -1f, 0f); LiveMaw.CutD = WallAt * 32f; } LiveMaw.Build(Hv, Hn, 0f, false, g.Of, Skull.Mesh); { int cn = Mathf.Min(g.Of.Corners, Hc.Length); for (int i = 0; i < cn; i++) Hc[i] = i < _poleC ? Sunk(Hz[g.Of.At[i]]) : _poleTint[i - _poleC]; Skull.Mesh.SetColors(Hc, 0, cn); } Skull.Shows = (_h.z > -1.6f || Dry(0)) && !_under; { var q = _h - _d * (HeadLong * 0.55f); Skull.Y = Near_(q) + 0.35f; if (_pipe) { Skull.Y = Mathf.Max(Skull.Y, -5.8f); Skull.Shows = _out > 0.1f; } }
        }
        /// <summary>Is piece i drawn over the water or the deck? The neck and the tail wherever they are above the surface (over the deck they lie on it, never in it: Spine); the length in between is only the dark shape; and nothing of the neck while he swims under the deck.</summary>
        static bool Dry(int i) => Sp[i].z > -Thick(i * Piece) - Clear_ && (i <= _neckN && !_under || _tailUp > 0.1f && i >= K - 1 - _tailN);
        /// <summary>What comes before what (tiles down the map): his place on the floor, and what stands high over it is nearer to us.</summary>
        static float Near_(P p) => -p.y * Sin + 0.2887f * Mathf.Max(0f, p.z);
        static bool Wet(int i) => Sp[i].z < Thick(i * Piece) * 0.6f && Water(Sp[i].x, -Sp[i].y * Sin);
        /// <summary>What of him is below the surface is seen through the water: darker, greener, gone three quarters of a tile down. He is never cut off at it.</summary>
        const float Clear_ = 0.75f; static Color32 Sunk(float z) { float w = Mathf.Clamp01(1f + z / Clear_); return new Color32((byte)Mathf.Lerp(70f, 255f, w), (byte)Mathf.Lerp(112f, 255f, w), (byte)Mathf.Lerp(108f, 255f, w), (byte)(255f * Mathf.Pow(w, 0.8f))); }
        static readonly Color32[] Cc = new Color32[K * (Round + 2)], Hc = new Color32[24000]; static readonly float[] Hz = new float[4096];
        static void Rings(int i, int v, bool dry)
        {
            float s = i * Piece, r = Thick(s) * (1f + 0.02f * Mathf.Sin(s * 2f - _at * 2.2f)); var c = Sp[i]; var n = Up[i]; var side = n.Cross(Tan[i]).One; float u = Mathf.Clamp01(s / Long);
            for (int j = 0; j < Round; j++) { float a = (j / (float)(Round - 1) - 0.5f) * 6.2831853f; var o = n * Mathf.Cos(a) + side * Mathf.Sin(a); var at = c + o * r; Vv[v + j] = Seen(at); Cc[v + j] = Sunk(dry ? at.z : 1f); Nn[v + j] = Face(o); Uu[v + j] = new Vector2(u, (j / (float)(Round - 1)) * 0.8f); }
            var root = c + n * (r * 0.92f); var tip = c + n * (r + Fin(s)) - Tan[i] * (0.25f * Fin(s)); Vv[v + Round] = Seen(root); Vv[v + Round + 1] = Seen(tip); Cc[v + Round] = Sunk(dry ? root.z : 1f); Cc[v + Round + 1] = Sunk(dry ? tip.z : 1f); Nn[v + Round] = Nn[v + Round + 1] = Face((side * (side.z * Sin - side.y * Cos > 0f ? 1f : -1f) + n * 0.5f).One); Uu[v + Round] = new Vector2(u, 0.803f); Uu[v + Round + 1] = new Vector2(u, 0.998f);
        }
        static int Segment(int v, int t, int i)
        {
            const int C = Round + 2; if ((Sp[i + 1] - Sp[i]).Length > 0.8f) return t;          // (a join under water that has not caught up yet: not drawn)
            bool behind = Up[i].z * Sin - Up[i].y * Cos < 0f; void Fin_() { int a = v + Round; Tt[t++] = a; Tt[t++] = a + 1; Tt[t++] = a + C + 1; Tt[t++] = a; Tt[t++] = a + C + 1; Tt[t++] = a + C; } if (behind) Fin_();
            for (int j = 0; j < Round - 1; j++) { int a = v + j, b = a + 1, c = a + C, d = c + 1; if (Turned(a, b, d)) { Tt[t++] = a; Tt[t++] = d; Tt[t++] = b; } if (Turned(a, d, c)) { Tt[t++] = a; Tt[t++] = c; Tt[t++] = d; } } if (!behind) Fin_(); return t;
        }
        /// <summary>Does this side of him look at us? (Unity's front is clockwise.)</summary>
        static bool Turned(int a, int b, int c) { var p = Vv[a]; var q = Vv[b]; var r = Vv[c]; return (q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y) > 0f; }
        static void Put(UnityEngine.Mesh m, int vn, int tn) { m.Clear(); m.SetVertices(Vv, 0, vn); m.SetNormals(Nn, 0, vn); m.SetColors(Cc, 0, vn); m.SetUVs(0, Uu, 0, vn); m.SetTriangles(Tt, 0, tn, 0, false); m.bounds = new Bounds(Vector3.zero, new Vector3(200f, 200f, 1f)); }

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
