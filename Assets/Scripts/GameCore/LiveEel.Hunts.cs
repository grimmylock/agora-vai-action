// 2026-12-31: how the strikes, the hunt and the coil look (EelDeck.Hunts.cs has the rules). In a hunt and a coil every piece of him lies on the way his head has gone: over the edge, across the deck, back into the water. View only; the way is the deck's (a friend's machine lays its own from what the host sends).
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveEel
    {
        static bool _onWay; static float _wayFrom, _dragAt; static readonly P[] _fromSp = new P[K], _next = new P[90]; static P _fromHead, _fromLook; static int _bites; static float _biteOf = -9f;
        /// <summary>A place on him `back` behind the end of the way: on it, before its beginning (where he lay in the water), or past its end (his head is under already).</summary>
        static P OnHim(EelDeck dk, float back, float len)
        {
            if (back < 0f)
            {   // off the deck: a little straight on, then round, so that he lies curled in the water beside it
                const float on = 2.5f, round = 4f; var (ex, ey) = dk.OnWay(0f); var (bx, by) = dk.OnWay(1f); var way = Flat(At(ex, ey) - At(bx, by)); way = way.Length < 0.02f ? Flat(_d).One : way.One; var side = V(-way.y, way.x, 0f); float a = Mathf.Max(0f, -back - on) / round; var q = At(ex, ey) + way * (Mathf.Min(on, -back) + round * Mathf.Sin(a)) + side * (round * (1f - Mathf.Cos(a))); q.z = -1.45f; return q;
            } if (back > len) { var start = dk.OnWay(1e6f); var t = Along(back - len); t = t + Flat(At(start.x, start.y) - _trail[0]) * Mathf.Exp((len - back) / 2.5f); t.z = -1.45f; return t; } var (x, y) = dk.OnWay(back); return At(x, y);
        }
        /// <summary>How high his middle is there: on the deck, sloping down over its edge, under water.</summary>
        static float Rides(P p, float s) => Mathf.Max(0.92f * Thick(s) - 2.0f * Shore(p.x, -p.y * Sin), -1.45f);
        static void WholeTick(EelDeck dk, EelDeck.Tell c, float ck, float now, float dt)
        {
            if (!_onWay) { _onWay = true; _wayFrom = now; for (int i = 0; i < K; i++) _fromSp[i] = Sp[i]; _fromHead = _h; _fromLook = _d; var (gx, gy) = dk.OnWay(1e6f); Boil(At(gx, gy, 0f), 3.2f, now); BossScene.Sound("eel_roar", Wx(gx), Wy(gy), 1f, 0.9f, 0.35f); BossScene.Sound("eel_splash_big", Wx(gx), Wy(gy), 1f, 0.9f, 0.2f); }
            bool ring = c.Kind == "coil", pulls = ring && c.SerpPhase > 1.5f; float len = dk.WayS[dk.WayN - 1], past = dk.Past(ck), blend = Sm(0f, 0.22f, now - _wayFrom), rear = HeadLong - HeadMid; _under = false; _tailUp = 0f; _tailN = 0; _neckN = K - 1; _loopAt = 0f; _coil = _raise = _ess = 0f;
            var end = OnHim(dk, -past, len); var way = Flat(end - OnHim(dk, 1.1f - past, len)); way = way.Length < 0.02f ? Flat(_d).One : way.One; var side = V(-way.y, way.x, 0f); float gait = Mathf.Sin(now * 7f), wet = Mathf.Clamp01((Shore(end.x, -end.y * Sin) + past * 0.8f) / 2.2f); var h = end + way * HeadMid + side * (ring ? 0f : 0.22f * gait); h.z = Mathf.Lerp(ring ? 0.85f : 1.05f + 0.22f * Mathf.Sin(now * 5f), -1.6f, wet); float low = Rides(OnHim(dk, rear - past, len), 0f), pitch = Mathf.Clamp((h.z - low) / HeadLong, -0.8f, 0.8f); var d = (way + side * (ring ? 0.15f * Mathf.Sin(now * 2f) : 0.18f * Mathf.Cos(now * 7f)) + V(0f, 0f, pitch)).One;
            float ease = Net.Client ? Soft(dt, 0.07f) : 1f; h = Mix(_fromHead, h, blend); d = Mix(_fromLook, d, blend).One; _h = Mix(_h, h, blend < 1f ? 1f : ease); _d = Mix(_d, d, Soft(dt, 0.06f)).One; float bite = Mathf.Abs(Mathf.Sin(now * 6.5f)); _jaw += ((past > 0f ? -0.4f : ring ? 0.25f : 0.15f + 1.0f * bite) - _jaw) * Soft(dt, 0.04f); _r = OnHim(dk, len, len); _foot = _r;
            var joint = _h - _d * (HeadLong - 0.03f); for (int i = 0; i < K; i++)
            {
                float s = i * Piece, back = rear + s - past; var p = OnHim(dk, back, len); if (back >= -2.5f && back <= len)
                {
                    var t = Flat(OnHim(dk, back - 0.5f, len) - OnHim(dk, back + 0.5f, len)); if (t.Length > 0.01f) { t = t.One; float env = Mathf.Clamp01(s / 3f) * Mathf.Clamp01((len - back) / 3f) * Mathf.Clamp01((back + 2.5f) / 2.5f), w = (ring ? 0.10f : 0.30f) * env * Mathf.Sin(s * 0.8f + now * (pulls ? 3f : 5f)); p = p + V(-t.y * w, t.x * w, 0f); }
                    p.z = Rides(p, s) + (Shore(p.x, -p.y * Sin) > 0f ? 0f : pulls ? 0.12f + 0.10f * Mathf.Sin(s * 1.6f - now * 6f) : 0.05f * Mathf.Sin(s * 1.1f - now * 4f));
                }
                Sp[i] = blend < 1f ? Mix(_fromSp[i], p, blend) : p;
            }
            { var off = joint - Sp[0]; for (int i = 0; i < 14; i++) { float u = 1f - i / 14f; Sp[i] = Sp[i] + off * (u * u); } }          // (the neck joins the head where the head is)
            // where he crosses himself the newer length lies on top
            for (int i = 0; i < K - 16; i += 1) { if (Sp[i].z < 0f) continue; float up = 0f; for (int j = i + 14; j < K; j += 2) { if (Sp[j].z < 0f) continue; float l = Flat(Sp[i] - Sp[j]).Length; if (l < 1.7f) up = Mathf.Max(up, 1f - l / 1.7f); } if (up > 0f) { var q = Sp[i]; q.z += 1.5f * up * Thick(i * Piece); Sp[i] = q; } }
            if (blend < 1f)
            {   // between two shapes his pieces bunch up: spread them evenly again
                const int m = 64; float all = 0f; for (int i = 1; i <= m; i++) all += (Sp[i] - Sp[i - 1]).Length; float got = 0f; int q = 0; Tan[0] = Sp[0]; for (int i = 1; i <= m; i++) { float l = (Sp[i] - Sp[i - 1]).Length; while (q < m && got + l >= (q + 1) * all / m - 1e-4f) { q++; Tan[q] = Mix(Sp[i - 1], Sp[i], Mathf.Clamp01((q * all / m - got) / Mathf.Max(1e-5f, l))); } got += l; } while (q < m) Tan[++q] = Sp[m]; for (int i = 0; i <= m; i++) Sp[i] = Tan[i];
            }
            for (int pass = 0; pass < (blend < 1f ? 60 : 6); pass++) { for (int i = 1; i < K - 1; i++) Tan[i] = (Sp[i + 1] - Sp[i - 1]).Length > 2f ? Sp[i] : (Sp[i - 1] + Sp[i + 1]) * 0.25f + Sp[i] * 0.5f; for (int i = 1; i < K - 1; i++) Sp[i] = Tan[i]; }
            Frames(); for (int i = 0; i < _next.Length; i++) { var q = OnHim(dk, i * Gap - past, len); q.z = -1.30f; _next[i] = q; }
            // what it does to the deck
            _dragAt -= dt; if (dt <= 0f || _dragAt > 0f) return; _dragAt = 0.05f; int n = (int)(now * 23f); for (int k = 0; k < 4; k++) { int i = 1 + (int)(Roll(n, k) * (K - 3)); var p = Sp[i]; float px = Mx(p), py = My(p); if (Water(p.x, -p.y * Sin)) { if (Mathf.Abs(p.z) < 0.7f) Wet_.Splash(px, py, 0f, 1.0f, now); continue; } if (Sp[i].z < 0f) continue; Wet_.Dust(px, py, 0.8f, 2, 1.4f, now); if (k == 0) Damp_(px, py, 1.6f, now); } if (past <= 0f && wet < 0.5f && !pulls) { Wet_.Dust(Mx(_h), My(_h), 0.9f, 3, 1.8f, now); if ((n & 3) == 0) BossScene.Sound("eel_slam", Mx(_h), My(_h), 0.35f, 1.6f, 0.05f); } else if (pulls && (n & 7) == 0) BossScene.Sound("eel_slam", Wx(c.X), Wy(c.Y), 0.4f, 0.7f, 0.10f);
        }
        /// <summary>He is off the deck: his length lies in the water where the way led.</summary>
        static void WholeEnds(EelDeck dk) { _onWay = false; for (int i = 0; i < _trail.Length; i++) _trail[i] = _next[i]; _r = _hm = Flat(_trail[0]); _r.z = _hm.z = -2.0f; _hmSet = true; _h = _r; _h.z = -2.4f; _under = true; _gate = At(dk.HomeX, dk.HomeYNow, -2.0f); _gateAt = _at; _nf = 1f; }

        /// <summary>One of three fast bites: up over somebody, and down like a heron.</summary>
        static void Strikes(EelDeck.Tell c, float ck, float gone, P root, ref P h, ref P d, ref float jaw, ref float ess, ref float shake)
        {
            var on = At(c.X, c.Y, 0.80f); var way = Flat(on - root).One; float far = Flat(on - root).Length, left = c.Hit - ck; var mark = on + way * HeadMid; var cock = root + way * Mathf.Max(2.2f, far - 3.6f) + V(-way.y, way.x, 0f) * (0.7f * Mathf.Sin(c.Start * 9f)) + V(0f, 0f, c.Done == 0 ? 5.4f : 4.3f); float rise = c.Done == 0 ? Sm(0f, 0.75f, gone) : Sm(0.05f, 0.40f, gone), s = Mathf.Clamp01(1f - left / 0.15f); s *= s;
            h = Mix(Mix(_fromH, cock, rise), mark, s); var look = (on - cock).One; d = Mix(Mix(_fromD, look, rise).One, (way + V(0f, 0f, -0.35f * (1f - s))).One, s).One; jaw = s > 0.85f ? -0.1f : Mathf.Lerp(0.1f, 1.35f, rise); ess = 0.55f * rise * (1f - s); shake = rise > 0.95f && s <= 0f ? 0.35f : 0f;
        }
        static void Bitten(EelDeck.Tell c, float now) { if (c == null || c.Kind != "strike" && c.Kind != "pipes") { _bites = 0; return; } if (c.Done == 0) _bites = 0; if (c.Done <= _bites) return; _bites = c.Done; float x = Mx(_h - _d * HeadMid), y = My(Flat(_h - _d * HeadMid)); Wet_.Dust(x, y, 1.1f, 10, 3.2f, now); Wet_.Chips(x, y, 9, 3f, now); LiveElder.Crack(LiveElder.Dig.Scuff, x, y, 0.9f, now); BossScene.Sound("eel_slam", x, y, 0.9f, 1.45f, 0.35f); }
    }
}
