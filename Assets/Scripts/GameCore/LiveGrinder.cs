// 2027-01-01 (Yan: "work on the grinder"; GRINDER_PLAN.md): the Grinder as a model: a sculpted head and two sculpted stretches of body (ArtSource/mutants3d/grinder), laid one behind the other along a line in the air and bent to it, so he can lie, rear, arch and go under the floor. STEP 1: only the body; nothing in the game draws it yet.
// The line is in model units (32 a tile; x right, y away from us and twice as long as it looks, z up), from his tail end to his lip. What lies under the floor is cut off there.
using System.Collections.Generic;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static class LiveGrinder
    {
        public const float Thick = 43.2f, HeadLong = 129.6f, Long = 128f; const float Unit = 32f, Step = 6f, Sin = 0.5f, Cos = 0.8660254f; const int Most = 400, Stretches = 14;          // (half his thickness, and how long each piece is)
        static LiveRig _head; static readonly LiveRig[] _body = new LiveRig[2]; static bool _tried; internal static readonly List<LiveSpecimen.Piece> Pieces = new List<LiveSpecimen.Piece>(16); static readonly UnityEngine.Mesh[] _mesh = new UnityEngine.Mesh[Stretches + 1]; static P[] _v, _n;
        static readonly P[] At = new P[Most], Way = new P[Most], Side = new P[Most], Up = new P[Most]; static int _count;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] internal static void Forget() { _head = _body[0] = _body[1] = null; _tried = false; Pieces.Clear(); _count = 0; }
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
        internal static void Build(float open, float spin, float now)
        {
            Pieces.Clear(); if (!Load() || _count < 4) return; float s = Len; Piece(0, _head, s, 0, open, spin, now); s -= HeadLong; for (int i = 1; i <= Stretches && s > 4f; i++, s -= Long)
            {
                Piece(i, _body[i % 2], s, i, 0f, 0f, now); var w = Way[Mathf.Clamp((int)(s / Step), 0, _count - 1)]; bool headNearer = w.y * -Cos + w.z * Sin > 0f; var q = Pieces[i]; float r = Pieces[i - 1].Row; if (headNearer ? q.Row > r - 0.01f : q.Row < r + 0.01f) { q.Row = r + (headNearer ? -0.01f : 0.01f); Pieces[i] = q; }          // at a joint what is nearer to us is drawn last: the fold over the tucked end, or the tucked end over the fold
            }
        }
        static void Piece(int k, LiveRig g, float front, int turn, float open, float spin, float now)
        {
            var V = g.Of.V; var N = g.Of.N; float a = turn * 2.4f, ca = Mathf.Cos(a), sa = Mathf.Sin(a); if (k == 0) { ca = 1f; sa = 0f; } float row = 0f; int rows = 0; for (int i = 0; i < V.Length; i++)
            {
                var p = V[i]; var n = N[i]; if (k == 0)
                {
                    int bone = g.A[i]; if (bone >= 2 && bone <= 4) { float t = spin * (bone == 3 ? -1f : 1f), c = Mathf.Cos(t), d = Mathf.Sin(t), wide = 1f + open * (bone == 2 ? 0.16f : 0.08f); p = new P(p.x + open * (bone == 2 ? 7f : 3f), (p.y * c - p.z * d) * wide, (p.y * d + p.z * c) * wide); n = new P(n.x, n.y * c - n.z * d, n.y * d + n.z * c); }
                    else { float lip = bone == 0 ? 1f - g.W[i] : 0f; if (lip > 0f) { float wide = 1f + 0.20f * open * lip; p = new P(p.x + open * 6f * lip, p.y * wide, p.z * wide); } }
                }
                else { p = new P(p.x, p.y * ca - p.z * sa, p.y * sa + p.z * ca); n = new P(n.x, n.y * ca - n.z * sa, n.y * sa + n.z * ca); }
                float s = front + p.x, at = Mathf.Clamp(s / Step, 0f, _count - 1.001f), swell = 1f + 0.035f * Mathf.Sin(s * 0.035f - now * 2.6f); int j = (int)at; float u = at - j, w = 1f - u; var mid = At[j] * w + At[j + 1] * u; if (s < 0f) mid = mid + Way[0] * s; else if (s > Len) mid = mid + Way[_count - 1] * (s - Len); var x = Way[j] * w + Way[j + 1] * u; var y = Side[j] * w + Side[j + 1] * u; var z = Up[j] * w + Up[j + 1] * u;
                _v[i] = mid + (y * p.y + z * p.z) * swell; _n[i] = x * n.x + y * n.y + z * n.z; if (i % 16 == 0) { row -= mid.y; rows++; }
            }
            var mesh = _mesh[k] ??= new UnityEngine.Mesh(); LiveMaw.Build(_v, _n, 0f, true, g.Of, mesh); Pieces.Add(new LiveSpecimen.Piece { Mesh = mesh, Skin = g.Of.Skin, Row = row / Mathf.Max(1, rows) / (2f * Unit), Nudge = 0, Lit = true, Tint = new Color(1f, 1f, 1f, 1f) });
        }
        internal static string SkinName(Texture2D t) => _head == null ? null : t == _head.Of.Skin ? "grinder_head" : t == _body[0].Of.Skin ? "grinder_a" : t == _body[1].Of.Skin ? "grinder_b" : null;
        /// <summary>A place on the map (tiles from the line's own middle, y down) at a height in tiles, as a point of the line.</summary>
        internal static P Place(float x, float yDown, float high) => new P(x * Unit, -yDown * 2f * Unit, high * Unit);
    }
}
