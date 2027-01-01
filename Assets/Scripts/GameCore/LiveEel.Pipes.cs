// 2027-01-01: how he comes out of the pipes in the north wall (rules: EelDeck.Pipes.cs). Out of the mouth he lies along one straight line, as far out as `_out`; what is behind the wall is cut off at it (LiveMaw.Cuts), and his length still slides in under the water after him. View only.
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveEel
    {
        const float Hidden = -1.5f, WallAt = 12.5f; static bool _pipe; static float _pipeX, _out, _gushAt; static P _pipeTo, _behind;          // the wall's face in his own measure (deck y -6.25); which mouth, how far out his nose is, where it points, where his root is drawn to behind the wall
        static P Mouth => V(_pipeX, WallAt - 0.1f, 0.62f);

        /// <summary>On his way in: under the water to the foot of the wall and on behind it. True: the pipe has him, everything is drawn.</summary>
        static bool PipeTick(EelDeck dk, EelDeck.Tell c, float ck, float since, float now, float dt)
        {
            if (!_pipe)
            {
                if (!dk.InPipe || dk.Dead) return false; bool late = c != null && c.Hit - ck < 1.0f; if (!late && !(_under && _hm.y > WallAt + 2f)) return false;
                _pipe = true; _pipeX = dk.HomeX; _out = Hidden; _behind = Flat(_hm); if (_behind.y < WallAt) _behind = V(_pipeX, WallAt + 2f, 0f); _under = false; _tailUp = 0f; _pipeTo = At(_pipeX, 6f); BossScene.Sound("eel_roar", Wx(_pipeX), Wy(-5.5f), 1f, 0.7f, 0.25f);
            }
            bool here = dk.InPipe && Mathf.Abs(dk.HomeX - _pipeX) < 0.1f && !dk.Dead, lies = here && c == null && since < dk.Lies - 0.25f && (dk.LastSlamKind == 1 || dk.LastSlamKind == 5); float want = Hidden, jaw = -0.3f, shake = 0f, waves = 0.12f;
            if (!here && _out <= Hidden + 0.01f) { if (!dk.InPipe || dk.Dead) { PipeEnds(); return false; } _pipeX = dk.HomeX; here = true; }
            if (here && c != null && c.Kind == "pipes")
            {
                float left = c.Hit - ck, gone = ck - c.Start; _pipeTo = At(c.X, c.Y); float far = Flat(_pipeTo - Mouth).Length + HeadMid, s = Mathf.Clamp01(1f - left / 0.16f); s *= s;
                want = gone < 0.15f ? Hidden : Mathf.Lerp(2.6f + 0.25f * Mathf.Sin(now * 5f), 1.1f, Sm(0.5f, 0.2f, left)); if (s > 0f) _out = Mathf.Lerp(1.1f, far, s); else _out = Mathf.MoveTowards(_out, want, dt * 9f); jaw = s > 0.9f ? 0.1f : Mathf.Lerp(0f, 1.3f, Sm(0.75f, 0.35f, left)); shake = left < 0.5f && s <= 0f ? 1f : 0f;
                if (left > 0.2f && now > _gushAt) { _gushAt = now + 0.06f; int n = (int)(now * 31f); for (int i = 0; i < 3; i++) Wet_.Add(Splashes.Bit.Foam, Wx(_pipeX) + 1.6f * (Roll(n, i) - 0.5f), Wy(-5.9f), 0.5f * Roll(n, i + 7), 0.8f * (Roll(n, i + 3) - 0.5f), 1.6f + 1.5f * Roll(n, i + 5), 0.8f, 0.9f, 0.8f, now); if ((n & 3) == 0) Wet_.Splash(Wx(_pipeX) + 1.2f * (Roll(n, 11) - 0.5f), Wy(-5.0f), 0f, 1.4f, now); }          // the mouth he will come from spills
            }
            else if (lies) { float slid = 0.35f * (1f - Mathf.Exp(-since * 7f)); _pipeTo = At(dk.LastSlamX, dk.LastSlamY); _out = Flat(_pipeTo - Mouth).Length + HeadMid + slid; bool burns = dk.LastSlamKind == 5; waves = 0.35f + 0.3f * (Spasm(since, 0.95f) + Spasm(since, 1.35f)); jaw = burns ? 1.0f + 0.3f * Mathf.Sin(now * 41f) : 0.55f + 0.10f * Mathf.Sin(since * 4.2f); shake = burns ? Mathf.Clamp01(1.5f - since) : 0f; }
            else { _out = Mathf.MoveTowards(_out, Hidden, dt * (16f + 2.2f * Mathf.Max(0f, _out))); waves = 0.45f; }          // back in, quicker the farther out he is
            // his length behind the wall: drawn on from the water until all of it is in
            _behind = V(_pipeX, Mathf.Min(WallAt + 36f, _behind.y + 45f * dt), 0f); _r = _behind; _r.z = -2f; _neckN = 40; Rope(dt); _hm = _r; _hmSet = true; _r = Mouth; _foot = _r; _tailN = 0; _loopAt = _ess = _coil = 0f; _under = false;
            var way = Flat(_pipeTo - Mouth).One; var side = V(-way.y, way.x, 0f); float back = _out - HeadLong; int last = -1; for (int i = 0; i < K; i++)
            {
                float s = back - i * Piece; if (s < -0.5f) { var t = Along(Mathf.Max(0f, i * Piece - 3f)); t.z = -1.30f; Sp[i] = s > -3f ? Mouth - way * s * -1f : t; continue; }
                last = i; var p = Mouth + way * s; float y = -p.y * Sin, env = Mathf.Clamp01(s / 4f) * (0.35f + 0.65f * Mathf.Clamp01(i * Piece / 3f)); p = p + side * (waves * env * Mathf.Sin(i * Piece * 0.8f + now * 6f)); p.z = y < -2.2f ? Mathf.Lerp(0.62f, 0.95f, Mathf.Clamp01((y + 6.2f) / 4f)) : 0.92f * Thick(i * Piece); Sp[i] = p;
            }
            var nose = Mouth + way * _out; float ny = -nose.y * Sin; nose.z = Mathf.Lerp(0.75f, 1.0f, Mathf.Clamp01((ny + 6.2f) / 4f)) + 0.25f * shake * Mathf.Sin(now * 40f) * 0.3f; _h = nose + side * (0.08f * shake * Mathf.Sin(now * 53f)); var joint = back > 0f ? Sp[0] : Mouth + way * back; _d = (_h - joint).One; _jaw += (jaw - _jaw) * Soft(dt, 0.04f); { var off = _h - _d * (HeadLong - 0.03f) - Sp[0]; if (back > 0f) for (int i = 0; i < 10 && i <= last; i++) { float u = 1f - i / 10f; Sp[i] = Sp[i] + off * (u * u); } }
            _neckN = last; Frames(); Effects(dk, c, ck, now, dt, dk.Dead, false); return true;
        }
        /// <summary>He has left the pipes: out under the wall again.</summary>
        static void PipeEnds() { _pipe = false; _hm = V(_pipeX, WallAt + 2f, -2f); _hmSet = true; for (int i = 0; i < _trail.Length; i++) _trail[i] = V(_pipeX, WallAt + 2f + i * Gap, -1.3f); _nf = 1f; _r = _hm; _h = _hm; _h.z = -2.4f; _under = true; _gateAt = _at; }

        // ---- the tail's whip ----
        static void Whips(EelDeck.Tell c, float ck, float now, float dt)
        {
            var g = EelDeck.Gate(c.Side, c.Centre); _tailRoot = Off_(c.Side, At(g.x, g.y, -1.7f)); _wind = 0f; float left = c.Hit - ck, gone = ck - c.Start, a = EelDeck.WhipAngle(c, ck), dir = Mathf.Sign(c.Y - c.X), rise = c.Done > 0 ? 1f : Sm(0.05f, 0.7f, gone), low = c.Done > 0 ? 1f : Sm(0.95f, 0.55f, left), pull = Sm(0.55f, 0.1f, left); if (left > 0f) a -= dir * 0.13f * pull; var (tx, ty) = EelDeck.WhipTip(c.Side, c.Centre, a, EelDeck.WhipReach * (left > 0f ? Mathf.Lerp(0.55f, 0.96f, low) : 1f)); var to = At(tx, ty, Mathf.Lerp(4.2f, 0.42f, low));
            if (left > 0f && left < 0.55f) to = to + V(0.07f * Mathf.Sin(now * 47f), 0.07f * Mathf.Sin(now * 39f), 0f); _tip = rise < 1f ? Mix(_tailRoot, to, rise) : to; float lag = left > 0f ? -0.25f * pull : 0.42f; var (lx, ly) = EelDeck.WhipTip(c.Side, c.Centre, a + dir * lag); _tailInto = Flat(At(lx, ly) - _tailRoot).One; _tailBend = low; _tailUp = Mathf.Max(_tailUp, Mathf.Clamp01(rise * 3f));
            if (left > 0f || dt <= 0f) return; for (int k = 0; k < 2; k++) { float r = k == 0 ? EelDeck.WhipReach - 0.5f : 4f + 10f * Roll((int)(now * 50f), k); var (x, y) = EelDeck.WhipTip(c.Side, c.Centre, a, r); if (Water(x, y)) { Wet_.Splash(Wx(x), Wy(y), 0f, 0.9f, now); continue; } Wet_.Dust(Wx(x), Wy(y), 0.45f, 1, 1.6f, now); }
            if (_whipped != c.Hit) { _whipped = c.Hit; BossScene.Sound("eel_slam", Wx(tx), Wy(ty), 0.9f, 1.7f, 0.25f); }
        }
        static float _whipped;
    }
}
