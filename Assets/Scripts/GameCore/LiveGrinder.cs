// 2027-01-01 (Yan: "work on the grinder"; GRINDER_PLAN.md): the Grinder as a model: a sculpted head and two sculpted stretches of body (ArtSource/mutants3d/grinder), laid one behind the other along a line in the air and bent to it, so he can lie, rear, arch and go under the floor. This file is the body; what he does is LiveGrinder.Live.cs.
// The line is in model units (32 a tile; x right, y away from us and twice as long as it looks, z up), from his tail end to his lip. What lies under the floor is cut off there.
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveGrinder
    {
        public const float Thick = 43.2f, HeadLong = 129.6f, Long = 128f; const float Unit = 32f, Step = 6f, Sin = 0.5f, Cos = 0.8660254f; const int Most = 400, Stretches = 36;          // (half his thickness, and how long each piece is)
        static LiveRig _head; static readonly LiveRig[] _body = new LiveRig[2]; static bool _tried; internal static readonly List<LiveSpecimen.Piece> Pieces = new List<LiveSpecimen.Piece>(16); static readonly UnityEngine.Mesh[] _mesh = new UnityEngine.Mesh[Slots]; static readonly PicHits[] _hit = new PicHits[Slots]; static readonly LiveSpecimen.Piece[] _last = new LiveSpecimen.Piece[Slots]; static readonly bool[] _built = new bool[Slots]; static float _taper, _past, _lead, _roll; static P[] _v, _n;
        // his tail thins over _taper, its tip _past behind the line's start; _lead: how much of him is already beyond the line's end, in the rock. The stretches share Slots meshes (_of: which one a slot shows)
        const int Slots = 16; static readonly int[] _of = new int[Slots]; static int Slot(int i) => i == 0 ? 0 : 1 + (i - 1) % (Slots - 1);
        static readonly P[] At = new P[Most], Way = new P[Most], Side = new P[Most], Up = new P[Most]; static int _count;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] internal static void Forget() { _head = _body[0] = _body[1] = null; _tried = false; Pieces.Clear(); _count = 0; System.Array.Clear(_built, 0, _built.Length); ForgetLive(); }
        static bool Load() { if (_tried) return _v != null; _tried = true; _v = _n = null; _head = LiveRig.Load("grinder_head"); _body[0] = LiveRig.Load("grinder_a"); _body[1] = LiveRig.Load("grinder_b"); if (_head == null || _body[0] == null || _body[1] == null) return false; int most = Mathf.Max(_head.Of.V.Length, Mathf.Max(_body[0].Of.V.Length, _body[1].Of.V.Length)); _v = new P[most]; _n = new P[most]; return true; }

        /// <summary>The line he lies along: a smooth curve through these points, the last one his lip.</summary>
        internal static void Lay(IReadOnlyList<P> line)
        {
            _count = 0; float left = 0f; for (int i = 0; i + 1 < line.Count; i++)
            {
                P a = line[Mathf.Max(0, i - 1)], b = line[i], c = line[i + 1], d = line[Mathf.Min(line.Count - 1, i + 2)]; var was = b; int n = Mathf.Max(4, Mathf.CeilToInt((c - b).Length / 2f)); if (_count == 0) At[_count++] = b;
                for (int k = 1; k <= n && _count < Most; k++) { float t = k / (float)n, t2 = t * t, t3 = t2 * t; var q = (b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * t2 + (b * 3f - a - c * 3f + d) * t3) * 0.5f; left += (q - was).Length; was = q; if (left >= Step) { left -= Step; At[_count++] = q; } }
            }
            for (int i = 0; i < _count; i++) Way[i] = (At[Mathf.Min(_count - 1, i + 1)] - At[Mathf.Max(0, i - 1)]).One; if (_count < 2) return;
            var up = new P(0f, 0f, 1f); up = up - Way[0] * up.Dot(Way[0]); Up[0] = up.Length > 0.1f ? up.One : new P(0f, 1f, 0f); for (int i = 1; i < _count; i++) { var u = Up[i - 1] - Way[i] * Up[i - 1].Dot(Way[i]); Up[i] = u.One; } for (int i = 0; i < _count; i++) Side[i] = Up[i].Cross(Way[i]);          // (carried along without a twist, so no fold turns over itself)
        }
        static float Len => (_count - 1) * Step;
        /// <summary>The body along the line. open: how far the mouth gapes (0..1); spin: how far the rings of teeth have turned; now moves the swelling that runs down him.</summary>
        /// <summary>all: every stretch is bent anew; else the far ones take turns, or (still) none that is there already.</summary>
        internal static void Build(float open, float spin, float now, bool all = true, bool still = false)
        {
            Pieces.Clear(); if (!Load() || _count < 4) return; float s = Len + _lead, row = 0f; bool near = false; for (int i = 0; i <= Stretches; i++)
            {
                float long_ = i == 0 ? HeadLong : Long; int c = Slot(i); if (s < 4f && i > 0) { for (int k = i; k < i + Slots - 1; k++) { int o = Slot(k); if (_of[o] >= i) _built[o] = false; } break; } if (!Seen(s, long_)) { if (_of[c] == i) _built[c] = false; s -= long_; near = false; continue; }
                bool fresh = !_built[c] || _of[c] != i || !still && (all || i < 2 || (_turn + i) % 3 == 0); if (fresh) { Piece(c, i == 0 ? _head : _body[i % 2], s, i, open, spin, now); _built[c] = true; _of[c] = i; } var q = _last[c];
                if (near) { var w = Way[Mathf.Clamp((int)(s / Step), 0, _count - 1)]; bool headNearer = w.y * -Cos + w.z * Sin > 0f; if (headNearer ? q.Row > row - 0.01f : q.Row < row + 0.01f) q.Row = row + (headNearer ? -0.01f : 0.01f); }          // at a joint what is nearer to us is drawn last: the fold over the tucked end, or the tucked end over the fold
                near = true;
                row = q.Row; Pieces.Add(q); s -= long_;
            }
        }
        static int _turn;
        /// <summary>Not wholly under the floor, and near enough to whoever plays here.</summary>
        static bool Seen(float front, float long_)
        {
            if (front - long_ > Len) return false; bool over = false; var p = Player.Current; for (float s = front; s >= front - long_ - 1f; s -= long_ / 4f) { var a = At[Mathf.Clamp((int)(s / Step), 0, _count - 1)]; if (a.z < -Thick * 1.05f || InRock(a.x / Unit, -a.y / (2f * Unit))) continue; if (!_live || p == null || Mathf.Abs(a.x / Unit - p.X) < 22f && Mathf.Abs(-a.y / (2f * Unit) - p.Y) < 15f) over = true; } return over;
        }
        static void Piece(int k, LiveRig g, float front, int turn, float open, float spin, float now)
        {
            var V = g.Of.V; var N = g.Of.N; float a = turn * 2.4f + _roll, ca = Mathf.Cos(a), sa = Mathf.Sin(a); if (k == 0) { ca = Mathf.Cos(_roll); sa = Mathf.Sin(_roll); } var hold = At[Mathf.Clamp((int)((front - Long * 0.5f) / Step), 0, _count - 1)]; float ax = hold.x, ay = hold.y; bool cut = Cut(hold, out var cn, out float cd); var h = _hit[k] ??= new PicHits(_v.Length); h.N = V.Length; h.F = g.Of.F; float row = 0f; int rows = 0; for (int i = 0; i < V.Length; i++)
            {
                var p = V[i]; var n = N[i]; if (k == 0)
                {
                    int bone = g.A[i]; if (bone >= 2 && bone <= 4) { float t = spin * (bone == 3 ? -1f : 1f), c = Mathf.Cos(t), d = Mathf.Sin(t), wide = 1f + open * (bone == 2 ? 0.16f : 0.08f); p = new P(p.x + open * (bone == 2 ? 7f : 3f), (p.y * c - p.z * d) * wide, (p.y * d + p.z * c) * wide); n = new P(n.x, n.y * c - n.z * d, n.y * d + n.z * c); }
                    else { float lip = bone == 0 ? 1f - g.W[i] : 0f; if (lip > 0f) { float wide = 1f + 0.20f * open * lip; p = new P(p.x + open * 6f * lip, p.y * wide, p.z * wide); } }
                }
                { p = new P(p.x, p.y * ca - p.z * sa, p.y * sa + p.z * ca); n = new P(n.x, n.y * ca - n.z * sa, n.y * sa + n.z * ca); }
                float s = front + p.x; if (_taper > 0f && s < -_past) s = -_past; float at = Mathf.Clamp(s / Step, 0f, _count - 1.001f), swell = 1f + 0.035f * Mathf.Sin(s * 0.035f - now * 2.6f); if (_taper > 0f && s + _past < _taper) { float e = Mathf.Clamp01((s + _past) / _taper); swell *= Mathf.Pow(e * (2f - e), 0.7f); } int j = (int)at; float u = at - j, w = 1f - u; var mid = At[j] * w + At[j + 1] * u; if (s < 0f) mid = mid + Way[0] * s; else if (s > Len) mid = mid + Way[_count - 1] * (s - Len); var x = Way[j] * w + Way[j + 1] * u; var y = Side[j] * w + Side[j + 1] * u; var z = Up[j] * w + Up[j + 1] * u;
                _v[i] = mid + (y * p.y + z * p.z) * swell; _n[i] = x * n.x + y * n.y + z * n.z; bool inside = false; if (cut) { float over = cn.Dot(_v[i]) + cd; if (over < 0f) { _v[i] = _v[i] - cn * over; inside = true; } } float pz = _v[i].z < 0f ? 0f : _v[i].z; h.X[i] = _v[i].x / Unit; h.Y[i] = -(_v[i].y * Sin + pz * Cos) / Unit; _v[i].x -= ax; _v[i].y -= ay; if (i % 16 == 0 && !inside) { row -= mid.y; rows++; }
            }
            var mesh = _mesh[k] ??= new UnityEngine.Mesh(); if (rows == 0) row = -ay; if (cut) { LiveMaw.Cuts = true; LiveMaw.CutN = cn; LiveMaw.CutD = cd + cn.x * ax + cn.y * ay; } LiveMaw.Build(_v, _n, 0f, true, g.Of, mesh); mesh.bounds = new Bounds(Vector3.zero, new Vector3(16f, 16f, 1f)); _last[k] = new LiveSpecimen.Piece { Mesh = mesh, Skin = g.Of.Skin, X = ax / Unit, Y = ay * Sin / Unit, Row = row / Mathf.Max(1, rows) / (2f * Unit), Nudge = 0, Lit = true, Tint = new Color(1f, 1f, 1f, 1f) };
        }
        internal static string SkinName(Texture2D t) => _head == null ? null : t == _head.Of.Skin ? "grinder_head" : t == _body[0].Of.Skin ? "grinder_a" : t == _body[1].Of.Skin ? "grinder_b" : null;
        /// <summary>A place on the map (tiles from the line's own middle, y down) at a height in tiles, as a point of the line.</summary>
        internal static P Place(float x, float yDown, float high) => new P(x * Unit, -yDown * 2f * Unit, high * Unit);
    }
}
