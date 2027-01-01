// 2026-12-31: how the live eel moves in his own fight (EelDeck.Slams.cs): what the head, the neck and the tail do in every blow, and the poles he bites, bends, tears out and throws. View only; everything is read from EelDeck (the same on a friend's machine).
using UnityEngine;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveEel
    {
        const float Snap = 0.20f, Coil = 0.75f, High = 6.5f;          // a blow: he rises, draws himself back into a tight S until Coil seconds before it lands, holds it, and snaps out of it in the last Snap seconds
        static bool _under; static P _gate; static float _gateAt = -9f; static float _rose = -9f; static float _ess, _waves, _roll, _bend = 1f; static P _hm, _bow; static float _angle; static bool _hmSet; struct Wreck { public float X, Y, Turn; public bool Used; } static readonly Wreck[] Wrecks = new Wreck[4]; static int _held = -1, _torn = -1, _heldWas = -1; static float _deadPole = -1f;
        static void ForgetSlams() { _pipe = false; _onWay = false; _bites = 0; _hmSet = false; _bow = V(0f, 0f, 0f); _ess = _waves = _roll = 0f; _under = false; _rose = -9f; for (int i = 0; i < Wrecks.Length; i++) Wrecks[i].Used = false; _held = _torn = _heldWas = -1; _deadPole = -1f; }
        /// <summary>Whom he looks at: the nearest player on his feet, on the deck's own floor.</summary>
        static P Prey(P from) { P best = At(EelFightSpec.CoreW / 2f, EelFightSpec.CoreH / 2f); float bd = 1e9f; for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (!p.IsAlive()) continue; var (x, y) = Ballistics.Pos(p); var q = At(x - EelArena.Origin.x, y - EelArena.Origin.y); float d = Flat(q - from).Length; if (d < bd) { bd = d; best = q; } } return best; }
        static P PoleAt(int i, float z) { var q = EelFightSpec.Poles[Mathf.Clamp(i, 0, 3)]; return At(q.x + 0.5f, q.y + 0.7f, z); }
        /// <summary>How each blow is drawn back: where the head is in the tightest S (from the gate; way = towards the mark, side = across), so that they can be told apart: tall for a fall, reared to the sky for the whole length, wound low to one side for a sweep, low and level for a bite.</summary>
        static P Drawn_(string k, P root, P way, P side, float turn) => k == "whole" ? root + way * 0.4f + V(0f, 0f, 5.6f) : k == "sweep" ? root + way * 0.3f + side * (3.4f * turn) + V(0f, 0f, 2.1f) : k == "bite" ? root + way * 2.2f + V(0f, 0f, 2.0f) : root + way * 1.2f + V(0f, 0f, 4.2f);
        /// <summary>The snap: from the S to the mark, over the top for a fall, flat for a bite.</summary>
        static P Snaps(P from, P to, float s, float arch) { var p = from + (to - from) * s; p.z += arch * Mathf.Sin(Mathf.PI * Mathf.Pow(s, 0.8f)); return p; }
        /// <summary>From standing to lying along `way`, `len` tiles long: a felled tree. s 0..1.</summary>
        static P Felled(P root, P way, float len, float lean, float s) { float a = Mathf.Lerp(-lean, 1.5708f, s), r = Mathf.Lerp(High, len, s * s); var p = Flat(root) + way * (r * Mathf.Sin(a)); p.z = Mathf.Lerp(High * Mathf.Cos(lean), 0.74f, Mathf.Clamp01(1f - Mathf.Cos(a) * (1f - 0.15f * s))); return p; }

        /// <summary>Where the head and the root of the neck want to be now.</summary>
        static void Act(EelDeck dk, EelDeck.Tell c, float ck, float since, float now, float dt, ref P h, ref P d, ref P root, ref float jaw, ref float quick, ref float coil, ref float shake, ref bool exact)
        {
            var home = dk.InPipe ? V(dk.HomeX, WallAt + 30f, -2f) : At(dk.HomeX, dk.HomeYNow, -2.0f); if (!_hmSet) { _hmSet = true; _hm = home; } if (Flat(home - _gate).Length > 0.05f) { _gate = home; _gateAt = now; } bool slides = since >= dk.Lies - 0.35f && since < dk.Lies + Slips - 0.35f && (dk.LastSlamKind == 1 || dk.LastSlamKind == 5) && !dk.Dead && !dk.Pinned && c == null, leaves = Flat(home - _hm).Length > 0.35f && !slides; if (!_under && !leaves && !slides) _hm = Mix(_hm, home, Soft(dt, 0.07f)); var go = home - _hm;          // to another side: first he goes down where he is, then along under the water and under the deck, then up again (EelDeck only moves his gate)
            if (leaves && !_under && _h.z < -1.3f && !dk.Dead) { _under = true; } if (_under) { float d_ = go.Length, step = (dk.InPipe ? 45f : 27f) * dt; _hm = d_ <= step ? home : _hm + go * (step / d_); if (d_ <= step + 0.3f && now - _gateAt > 0.14f) { _under = false; _rose = now; _hm = home; var into = Flat(At(EelFightSpec.CoreW / 2f, EelFightSpec.CoreH / 2f) - home).One; _h = _fromH = home; _d = _fromD = (into * 0.5f + V(0f, 0f, 1f)).One; } } bool dives = (leaves || _under) && dk.Started && !dk.Dead && !dk.Pinned; root = _hm; var mid = At(EelFightSpec.CoreW / 2f, EelFightSpec.CoreH / 2f); bool ns = dk.HomeYNow < -1f || dk.HomeYNow > EelFightSpec.CoreH + 1f; var inward = ns ? V(0f, dk.HomeYNow < 0f ? -1f : 1f, 0f) : V(dk.HomeX < mid.x ? 1f : -1f, 0f, 0f); root = root - inward * (ns ? 2.2f : 1.2f); var bow = V(0f, 0f, 0f); _held = -1; _clamp = 0f; _outward = inward * -1f;          // (drawn from a tile farther out than the rules' gate: room to bend down again behind the edge)
            // at rest: he stands out of the water beside the deck, sways, and never takes his eyes off you
            var prey = Prey(root); var side = V(-inward.y, inward.x, 0f); h = root + inward * (5.6f + 0.5f * Mathf.Sin(now * 0.9f)) + side * (1.1f * Mathf.Sin(now * 1.15f)) + V(0f, 0f, 4.6f + 0.35f * Mathf.Sin(now * 1.9f)); d = ((prey + V(0f, 0f, 0.8f) - h).One + inward * 0.5f).One; jaw = -0.2f + 0.22f * Mathf.Sin(now * 1.3f); quick = 0.22f; coil = 0f;
            float ess = 0f, waves = 0f; _loopAt = 0f; float left = c != null ? c.Hit - ck : 0f, gone = c != null ? ck - c.Start : 0f; string k = c?.Kind;
            if (dk.Dead) { Die(dk, ck - dk.DeadAt, now, root, inward, ref h, ref d, ref jaw, ref shake, ref exact); _bow = bow; return; }
            if (dk.Pinned && dk.PinnedPole >= 0)
            {   // his teeth are locked round the pole and the current goes through him
                var way = Flat(PoleAt(dk.PinnedPole, 0f) - root).One; float wild = 0.6f + 0.4f * Mathf.Sin(now * 5f); float t = Mathf.Clamp01((ck - dk.LastSlamAt) / EelDeck.PinSeconds); Bitten(dk.PinnedPole, way, 0.06f + 0.34f * t * t + 0.05f * Mathf.Sin(now * 19f), 0.07f * wild * Mathf.Sin(now * 13f) + 0.02f * Mathf.Sin(now * 61f), ref h, ref d); _clamp = 1f; jaw = Bites + 0.04f * Mathf.Sin(now * 67f); shake = 1f; exact = true; bow = Flat(V(-way.y, way.x, 0f)) * (2.4f * wild * Mathf.Sin(now * 13f)); _held = dk.PinnedPole;
            }
            else if (k == "hurl")
            {   // he pulls it out of the floor, stands up with it across his jaws, winds up, and throws it
                int pole = Mathf.RoundToInt(c.SerpPhase); var grip = PoleAt(pole, 1.75f); var way = Flat(grip - root).One; var at = At(c.X, c.Y); var aim = Flat(at - root).One; float bite = Sm(0f, 0.18f, gone), pull = Sm(0.25f, 0.75f, gone), wind = Sm(left > 1.0f ? 1f : 0f, 1f, 0f), cast = Mathf.Clamp01((0.62f - left) / 0.22f); wind = Sm(1.5f, 0.75f, left); cast *= cast;
                var up = root + aim * (1.6f - 3.0f * wind) + V(0f, 0f, 7.0f); P gh = h, gd = d; Bitten(pole, Flat(PoleAt(pole, 0f) - root).One, 0.40f - 0.55f * Sm(0.05f, 0.30f, gone) + 0.06f * Mathf.Sin(now * 31f), 0.10f * Mathf.Sin(now * 23f), ref gh, ref gd); _clamp = 1f - Sm(0.35f, 1.0f, gone); var shows = (aim * 0.5f + V(0f, -0.85f, 0f)).One;          // (up there he turns his face to us: the pole lies across his jaws for all to see)
                h = Mix(Mix(_fromH, gh, bite), up, pull); d = Mix(gd, (shows + V(0f, 0f, 0.35f * wind)).One, pull).One; h = Mix(h, root + aim * 4.6f + V(0f, 0f, 4.6f), cast); d = Mix(d, (aim + V(0f, 0f, -0.35f)).One, cast).One; jaw = left > 0.42f ? Bites : 1.5f; shake = pull < 1f ? 0.9f : left > 0.8f ? 0.45f : 0f; exact = true; quick = 0.05f; coil = 0.8f * pull * (1f - cast); if (left > 0.42f && gone > 0.1f) _held = pole; if (left < 0.10f) h = h + V(0f, 0f, -0.4f);
            }
            else if (k == "fall" || k == "whole")
            {
                // low in a tight S at the edge; out of it straight up, a tower over the deck; there he hangs for an instant; and he topples, slowly at first and then all at once
                bool all = k == "whole"; float total = Mathf.Max(0.8f, c.Hit - c.Start), draw = Sm(0.05f, Mathf.Max(0.35f, total - Shoots - 0.35f), gone), up_ = Mathf.Clamp01((Shoots - left) / (Shoots - Topples)), s = Mathf.Clamp01(1f - left / Topples); up_ = 1f - (1f - up_) * (1f - up_); s = Mathf.Pow(s, 2.1f); var to = At(c.X, c.Y, 0.74f); var way = Flat(to - root).One; to = to + way * HeadMid; float len = Flat(to - root).Length, high = all ? 10f : 8.6f, lean = 0.16f; var look = (At(c.X, c.Y, 0.5f) - h).One;
                var back = Drawn_(k, root, way, side, 0f); var tower = root + way * (high * Mathf.Sin(lean)) + V(0f, 0f, high * Mathf.Cos(lean)); h = Mix(Mix(_fromH, back, draw), tower, up_); d = Mix(Mix(_fromD, (look + way * 0.6f).One, draw).One, (way * 0.75f + V(0f, 0f, 0.35f)).One, up_).One; ess = draw * (1f - up_); if (s > 0f) { float a = Mathf.Lerp(lean, 1.5708f, s), r = Mathf.Lerp(high, len, s * s); h = Flat(root) + way * (r * Mathf.Sin(a)); h.z = Mathf.Lerp(high * Mathf.Cos(lean), 0.74f, Mathf.Clamp01(1f - Mathf.Cos(a) / Mathf.Cos(lean))); d = Mix(d, (way + V(0f, 0f, -0.75f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, s * 1.05f)))).One, Mathf.Clamp01(s * 4f)).One; bow = V(0f, 0f, 1.6f * Mathf.Sin(Mathf.PI * s)) + way * (1.2f * Mathf.Sin(Mathf.PI * s)); }
                exact = gone > 0.05f; jaw = s > 0f ? 0.4f + 0.9f * s : Mathf.Lerp(-0.1f, 1.2f, up_); shake = up_ > 0.9f && s <= 0f ? 0.5f : 0f; waves = up_ > 0.3f ? -0.27f : 0.25f;          // (as he comes down the wave is pulled out of him: he lands straight, in his lane)
                if (c.Start - dk.LastSlamAt < 0.1f && gone < 0.26f) { Lying(dk, since, now, root, ref h, ref d, ref jaw); exact = true; _fromH = h; _fromD = d; shake = 0f; ess = 0f; waves = 1f; }          // (one of several: he has to land before he can go up again)
            }
            else if (k == "strike") { Strikes(c, ck, Mathf.Min(gone, now - _rose), root, ref h, ref d, ref jaw, ref ess, ref shake); exact = true; waves = 0.15f; }
            else if (k == "hunt" || k == "coil")
            {   // before he comes: he stands up at the edge, looks at you, and puts his chin on the deck
                var to = root + inward * 5.2f; float up = Sm(0f, 0.5f, Mathf.Min(gone, now - _rose)), low = Sm(0.45f, 0.05f, left); h = Mix(Mix(_fromH, to + V(0f, 0f, 4.4f), up), to + inward * 0.8f + V(0f, 0f, 1.1f), low); d = Mix(Mix(_fromD, ((prey + V(0f, 0f, 0.8f) - h).One + inward * 0.4f).One, up).One, inward, low).One; jaw = 0.2f + 0.9f * up * (1f - low); exact = true; shake = up > 0.95f ? 0.3f : 0f;
            }
            else if (k == "sweep")
            {
                P Dir(float an) { var (tx, ty) = EelDeck.SweepTip(c.Side, 0f, 0f, an); return V(tx, -ty / Sin, 0f); } float turn = c.Y > c.X ? 1f : -1f, a = c.Centre / EelDeck.Fine; var full = Dir(a); var way = full.One;
                if (left > 0f)
                {   // wound back to the side he starts from, low over the water; then the neck is thrown out flat along the fan's edge
                    float total = c.Hit - c.Start, draw = Sm(0.15f, total - Coil, gone), s = Mathf.Clamp01(1f - left / Snap); s *= s; var away = Dir(a - turn * 1.2f).One; var back = Drawn_(k, root, way, away, 0.8f); h = Mix(_fromH, back, draw); h.z += 1.6f * Mathf.Sin(Mathf.PI * draw); d = Mix(_fromD, (way + V(0f, 0f, -0.05f)).One, draw).One; ess = 0.75f * draw * (1f - s); if (s > 0f) { var to = root + full; to.z = 0.74f; h = Snaps(back, to, s, 0.5f); d = way; } jaw = 0.9f * draw * (1f - s); exact = true; shake = draw > 0.95f && s <= 0f ? 0.5f : 0f; bow = away * (1.8f * draw * (1f - s)); _angle = a;
                }
                else { _angle = Net.Client ? _angle + (a - _angle) * Soft(dt, 0.04f) : a; full = Dir(_angle); way = full.One; var on = (Dir(_angle + turn * 0.1f) - full).One; float far = Mathf.Clamp01(-left / 0.35f); h = root + full; h.z = 0.74f + 0.06f * Mathf.Sin(now * 31f); d = (way + on * (0.42f * far)).One; jaw = 0.35f; bow = on * (-1.6f * far); exact = true; waves = 0.35f; }
            }
            else if (k == "bite" && c.Side == 0)
            {
                var to = At(c.X, c.Y, 1.0f); var way = Flat(to - root).One; to = to + way * HeadMid; float s = Mathf.Clamp01(1f - left / 0.17f); s *= s; float rise = Sm(0f, 0.55f, gone), draw = Sm(Coil + 0.4f, Coil, left); var back = Drawn_(k, root, way, side, 0f); var watch = root + way * 4.0f + V(0f, 0f, 3.6f); h = Mix(Mix(_fromH, watch, rise), back, draw); d = Mix(_fromD, ((to - h).One + way * 0.7f).One, rise).One; ess = draw * (1f - s); if (s > 0f) { h = Snaps(back, to, s, 0.3f); d = Mix(d, (way + V(0f, 0f, -0.10f)).One, s).One; } jaw = s > 0.9f ? 0.1f : Mathf.Lerp(-0.2f, 1.35f, draw); exact = true; shake = draw > 0.95f && s <= 0f ? 0.7f : 0f; waves = 0.2f;
            }
            else if (k == "bite" && c.Side == 2) { var way = Flat(At(c.X, c.Y) - root).One; float open = 1f - c.Centre; h = At(c.X, c.Y, 1.15f) + way * 0.35f + V(0.13f * open * Mathf.Sin(now * 33f), 0.34f * open * Mathf.Sin(now * 27f), 0.12f * Mathf.Sin(now * 39f)); d = (way + V(0.10f * Mathf.Sin(now * 21f), 0.3f * open * Mathf.Sin(now * 17f), 0f)).One; jaw = Mathf.Lerp(1.3f, -0.5f, c.Centre); quick = 0.03f; bow = V(-way.y, way.x, 0f) * (1.4f * open * Mathf.Sin(now * 9f)); }
            else if (k == "bite") { int pi = Mathf.Clamp(Mathf.RoundToInt(c.SerpPhase), 0, 3); var way = Flat(PoleAt(pi, 0f) - root).One; float s = Mathf.Clamp01(gone / Mathf.Max(0.05f, c.Hit - c.Start)); var to = h; var on = d; Bitten(pi, way, 0.06f, 0f, ref to, ref on); _clamp = Sm(0.25f, 0.85f, s); h = Mix(_fromH, to, s * s); h.z += 3.2f * Mathf.Sin(Mathf.PI * s) * (1f - 0.4f * s); d = Mix(_fromD, way, Sm(0f, 0.8f, s)).One; jaw = s > 0.35f ? Mathf.Lerp(1.9f, Bites, Sm(0.85f, 1f, s)) : -0.5f; exact = true; }
            else if (since >= 0f && since < dk.Lies + Slips - 0.35f && (dk.LastSlamKind == 1 || dk.LastSlamKind == 5) && dk.Started)
            {
                Lying(dk, since, now, root, ref h, ref d, ref jaw); exact = true; if (since < 0.1f) _turnTo = (root.y - At(0f, EelFightSpec.CoreH / 2f).y) * Flat(h - root).x > 0f ? -1f : 1f; waves = since < 0.10f ? -0.27f : dk.LastSlamKind == 5 ? 0.7f : 0.85f + 0.4f * (Spasm(since, 0.95f) + Spasm(since, 1.35f)); if (dk.LastSlamKind == 5) { float hurt = Mathf.Clamp01(1.5f - since); shake = hurt; jaw = Mathf.Lerp(jaw, 1.0f + 0.3f * Mathf.Sin(now * 41f), hurt); }
                float back = Mathf.Clamp01((since - dk.Lies + 0.35f) / Slips); if (back > 0f) Slides(back, now, root, ref h, ref d, ref jaw, ref waves);
            }
            else if (!dk.Started) { h = root + inward * 2f; h.z = -1.7f; d = inward; jaw = -0.6f; coil = 0f; }          // before the fight: only a long dark shape under the surface
            if (dives) { var way = Flat(go).Length > 0.3f ? Flat(go).One : inward; h = root + (_under ? way * 1.5f : inward * 0.2f); h.z = -2.3f; d = _under ? way : (inward * 0.4f + V(0f, 0f, -1f)).One; quick = _under ? 0.02f : 0.10f; jaw = -0.6f; coil = ess = shake = 0f; waves = 0f; exact = false; _fromH = _h; _fromD = _d; } else if (now - _rose < 0.45f && dk.Started) { exact = false; quick = 0.09f; }
            if (dk.Shielded && !exact) shake = Mathf.Max(shake, 0.35f); _bow = Mix(_bow, bow, Soft(dt, 0.06f)); if (_ess < 0.03f && c != null) _bend = ((int)(c.Start * 7f) & 1) == 0 ? 1f : -1f; _ess += (ess - _ess) * Soft(dt, ess < _ess ? 0.03f : 0.08f); _waves += (waves - _waves) * Soft(dt, waves < 0f ? 0.03f : 0.16f); _roll += dt * (since > 0.1f && since < dk.Lies - 0.35f && dk.LastSlamKind == 1 ? 0.22f + 5f * (Spasm(since, 0.95f) + Spasm(since, 1.35f)) : 3.2f + 8f * _waves);
        }
        /// <summary>Off the deck again the way a snake goes: he lifts his head, turns round beside himself, and slides back along his own body and head first over the edge. t 0..1.</summary>
        static void Slides(float t, float now, P root, ref P h, ref P d, ref float jaw, ref float waves)
        {
            const float R = 1.45f; var way = Flat(h - root); float len = way.Length; way = way * (1f / Mathf.Max(0.1f, len)); var side = V(-way.y, way.x, 0f) * _turnTo; float th = Mathf.PI * Sm(0f, 0.36f, t), go = Mathf.Clamp01((t - 0.24f) / 0.50f); go = go * go * (1.7f - 0.7f * go); float x = Mathf.Lerp(len, 0.4f, go) + R * Mathf.Sin(th), wig = 0.35f * Mathf.Sin(now * 10f) * Mathf.Sin(Mathf.PI * go), off = Mathf.Clamp01((3.4f - x) / 2.4f); var from = h; var to = Flat(root) + way * x + side * (R * (1f - Mathf.Cos(th)) + wig); to.z = 0.80f + 1.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.38f)) + 0.5f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(off * 2f)) - 3.4f * off * off; h = Mix(from, to, Sm(0f, 0.10f, t));
            d = (way * Mathf.Cos(th) + side * (Mathf.Sin(th) + 0.3f * Mathf.Cos(now * 10f) * Mathf.Sin(Mathf.PI * go)) + V(0f, 0f, 0.05f + 0.10f * Mathf.Sin(th) - 0.55f * off)).One; { float in_ = Sm(0.62f, 0.86f, t); d = Mix(d, (side - way * 0.25f + V(0f, 0f, 0.05f - 0.35f * off)).One, in_).One; h = h + side * (1.2f * in_); } jaw = Mathf.Lerp(jaw, -0.4f, Sm(0f, 0.3f, t)); waves = 0.7f; _loopAt = Sm(0.26f, 0.44f, t); _loopWay = way; _loopIn = Sm(0.62f, 0.86f, t); _loop = Mathf.Min(Mathf.Lerp(len + 1.2f, -0.6f, Mathf.Pow(Sm(0.30f, 0.90f, t), 1.2f)), 9.6f + 0.5f * x) * 1.333f;          // (his own length runs out through the bend and over the edge after him)
        }
        static float Spasm(float t, float at) { float u = (t - at) / 0.22f; return u <= 0f || u >= 1f ? 0f : Mathf.Sin(Mathf.PI * u); }
        static float _turnTo = 1f; static float _loop, _loopAt, _loopIn; static P _loopWay; const float Slips = 1.85f, Shoots = 0.86f, Topples = 0.46f;
        static void Lying(EelDeck dk, float since, float now, P root, ref P h, ref P d, ref float jaw)
        {
            // the blow has knocked him silly: he bounces once, slides on a little, and lies there with all his weight, jaw open, breathing, a spasm now and then; then he starts awake
            var on = At(dk.LastSlamX, dk.LastSlamY); var way = Flat(on - root).One; var side = V(-way.y, way.x, 0f); bool burns = dk.LastSlamKind == 5; float slid = 1f - Mathf.Exp(-since * 7f), hop = since < 0.42f ? Mathf.Abs(Mathf.Sin(since / 0.21f * Mathf.PI)) * (since < 0.21f ? 0.55f : 0.16f) : 0f, breath = Mathf.Sin(since * 4.2f), jerk = Spasm(since, 0.95f) + 0.7f * Spasm(since, 1.35f), wakes = Sm(dk.Lies - 0.55f, dk.Lies - 0.35f, since), roll = _turnTo * 0.35f * Sm(0.1f, 0.5f, since) * (1f - wakes);
            h = on + way * (HeadMid + 0.35f * slid) + side * (roll + 0.25f * jerk * Mathf.Sin(since * 60f)); h.z = 0.70f + hop + 0.05f * breath + 0.35f * jerk + 0.9f * wakes; d = (way + side * (0.30f * roll + 0.35f * jerk * Mathf.Sin(since * 47f)) + V(0f, 0f, -0.04f + 0.25f * hop + 0.3f * wakes)).One; jaw = burns ? 1.0f : 0.55f + 0.10f * breath + 0.5f * jerk - 0.6f * wakes;
        }
        /// <summary>The last pole comes out with him: he stands up with it, burning, and goes down along the deck.</summary>
        static void Die(EelDeck dk, float t, float now, P root, P inward, ref P h, ref P d, ref float jaw, ref float shake, ref bool exact)
        {
            int pole = Mathf.Clamp(EelArena.LastPole, 0, 3); var grip = PoleAt(pole, 1.75f); var way = Flat(grip - root).One; var stand = root + way * 1.2f + V(0f, 0f, High); var aim = (At(10.5f, 9.8f) - root); aim = Flat(aim).One; exact = true; if (t < 0.7f) { Bitten(pole, way, 0.4f, 0f, ref h, ref d); _clamp = 1f - Sm(0.1f, 0.7f, t); h = Mix(h, stand, Sm(0f, 0.7f, t)); d = Mix(d, V(way.x * 0.3f, way.y * 0.3f, 1f), Sm(0f, 0.6f, t)).One; } else if (t < 1.7f) { h = stand + V(0.10f * Mathf.Sin(now * 47f), 0.14f * Mathf.Sin(now * 31f), 0f); d = V(way.x * 0.3f, way.y * 0.3f + 0.12f * Mathf.Sin(now * 31f), 1f).One; }
            else { float s = Mathf.Pow(Mathf.Clamp01((t - 1.7f) / 0.42f), 1.6f), land = t - 2.12f; h = Felled(root, aim, 13f, -0.05f, s); if (land > 0f) h.z = 0.70f + 0.5f * Mathf.Exp(-land * 6f) * Mathf.Abs(Mathf.Sin(land * 15f)); d = Mix(V(way.x * 0.3f, way.y * 0.3f, 1f), (aim + V(0f, 0f, -0.03f)).One, Mathf.Clamp01(s * 1.3f)).One; }
            jaw = t < 2.1f ? Bites : Mathf.Lerp(Bites, 0.34f, Sm(2.1f, 3.4f, t)); shake = t < 1.7f ? 1f : 0f; _held = t < 1.95f ? pole : -1;
        }

        /// <summary>The tail: out of the water on another side, hanging over its prey, down like a whip, round it, and off into the water with it.</summary>
        static void Tail(EelDeck dk, EelDeck.Tell c, float ck, float since, float now, float dt)
        {
            var o = dk.Also; if (o != null && !dk.Dead && !dk.Pinned)
            {   // the second threat: stood straight up out of the water like a mast, bent back, and down flat along its lane
                var g = EelDeck.Gate(o.Side, o.Centre); _tailRoot = Off_(o.Side, At(g.x, g.y, -1.7f)); var to = At(o.X, o.Y); var run = Flat(to - _tailRoot); float len = run.Length; _tailInto = run.One; _wind = 0f; float left = o.Hit - ck, gone = ck - o.Start; if (left > 0f) { float rise = Sm(0.05f, 0.75f, gone), lean = 0.10f + 0.42f * Sm(0.75f, 0.3f, left), s = Mathf.Pow(Mathf.Clamp01(1f - left / 0.18f), 1.6f), a = Mathf.Lerp(-lean, 1.5708f, s), r = Mathf.Lerp(7.4f, len, s); var up = Flat(_tailRoot) + _tailInto * (r * Mathf.Sin(a)); up.z = Mathf.Max(0.4f, 7.4f * Mathf.Cos(a) * (1f - 0.3f * s)); _tip = Mix(_tailRoot, up, rise); if (left < 0.75f && s <= 0f) _tip = _tip + V(0.10f * Mathf.Sin(now * 41f), 0.10f * Mathf.Cos(now * 37f), 0f); _tailBend = s; _tailUp = Mathf.Max(_tailUp, Mathf.Clamp01(rise * 3f)); }
                else { float t = -left, back = Sm(0.45f, EelDeck.SlapStays, t); var whip = V(-_tailInto.y, _tailInto.x, 0f); _tip = Mix(to + V(0f, 0f, 0.4f + 0.9f * Mathf.Exp(-t * 6f) * Mathf.Abs(Mathf.Sin(t * 19f))) + whip * (0.7f * Mathf.Sin(t * 13f)), _tailRoot, back); _tailBend = 1f - back; _tailUp = 1f - Sm(0.9f, 1f, back); } return;
            }
            if (c != null && c.Kind == "whip" && !dk.Dead) { Whips(c, ck, now, dt); return; }
            bool grabs = c != null && c.Kind == "grab" && !dk.Dead, lies = !grabs && dk.LastSlamKind == 2 && since >= 0f && since < EelFightSpec.Expose + 0.6f && !dk.Dead && !dk.Pinned; if (!grabs && !lies) { _tip = Mix(_tip, _tailRoot, Soft(dt, 0.08f)); _tailUp = Mathf.MoveTowards(_tailUp, 0f, dt / 0.35f); _wind = 0f; return; }
            if (grabs) { var g = EelDeck.Gate(c.Side, c.Centre); _tailRoot = Off_(c.Side, At(g.x, g.y, -1.7f)); var on = At(c.X, c.Y, 0.35f); _tailInto = Flat(on - _tailRoot).One; float left = c.Hit - ck, gone = ck - c.Start; if (c.SerpPhase < 2f) { float rise = Sm(0.1f, 0.85f, gone), s = Mathf.Clamp01(1f - left / 0.16f); s *= s; var over = on - _tailInto * (0.9f + 1.4f * Sm(0.8f, 0.2f, left)) + V(0.35f * Mathf.Sin(now * 3.1f), 0.5f * Mathf.Sin(now * 2.3f), 4.6f + 0.8f * Sm(0.8f, 0.2f, left)); _tip = Mix(Mix(_tailRoot, over, rise), on, s); if (left < 0.75f && s <= 0f) _tip = _tip + V(0.09f * Mathf.Sin(now * 41f), 0.09f * Mathf.Cos(now * 37f), 0f); _tailBend = s; _tailUp = Mathf.Max(_tailUp, Mathf.Clamp01(rise * 3f)); _wind = 0f; }
                else { _wind = Mathf.MoveTowards(_wind, left > 0.5f ? 1f : 0f, dt / 0.16f); float lift = Sm(0f, 0.3f, gone) * Sm(0.9f, 1.4f, left); _tip = Mix(_tip, on + V(0f, 0f, 0.25f + 0.5f * lift + (left < 0.5f ? 3.2f : -0.9f * Sm(1.2f, 0.8f, left))), Soft(dt, 0.05f)); _tailBend = 0.8f; _tailUp = 1f; } return; }
            { float back = Sm(EelFightSpec.Expose - 0.3f, EelFightSpec.Expose + 0.4f, since); var on = At(dk.LastSlamX, dk.LastSlamY, 0.38f); _tip = Mix(on + V(0f, 0f, 0.35f * Mathf.Exp(-since * 8f) * Mathf.Abs(Mathf.Sin(since * 26f))) + V(-_tailInto.y, _tailInto.x, 0f) * (0.3f * Mathf.Sin(now * 3.4f)), _tailRoot, back); _tailBend = 1f - back; _tailUp = back >= 1f ? 0f : 1f; _wind = 0f; }
        }
        static P Off_(int side, P p) => side == 0 ? p + V(-1f, 0f, 0f) : side == 1 ? p + V(1f, 0f, 0f) : p + V(0f, side == 2 ? 2f : -2f, 0f);
        static float _tailBend, _wind; static P _tailInto;
        /// <summary>The end of the tail wound round what it holds.</summary>
        static void Winds(EelDeck.Tell c, float now) { if (_wind <= 0f || c == null || c.Kind != "grab") return; const int n = 20; var on = At(c.X, c.Y, 0f); float a0 = Mathf.Atan2(-_tailInto.y, -_tailInto.x); for (int i = 0; i < n; i++) { float u = i / (float)(n - 1), a = a0 + u * 8.4f, r = 0.62f + 0.10f * (1f - u); var q = on + V(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0.30f + 0.85f * u + 0.05f * Mathf.Sin(now * 21f)); int k = K - n + i; Sp[k] = Mix(Sp[k], q, _wind * Mathf.Clamp01(u * 4f)); } }

        // ---- the poles: from the moment his jaws lock on one it is his (EelArena.Fell took it off the map) ----
        static BossScene.Pic _rod; const float RodLong = PoleLong, RodWide = 0.52f;
        /// <summary>The rod between two places in the picture (tiles, y up), foot first.</summary>
        static void Rod(Quads q, float ax, float ay, float bx, float by) { float dx = bx - ax, dy = by - ay, l = Mathf.Sqrt(dx * dx + dy * dy) + 1e-4f, nx = -dy / l * RodWide * 0.5f, ny = dx / l * RodWide * 0.5f; var w = BossScene.Tint(0.86f, 0.88f, 0.88f, 1f); BossScene.Band(q, _rod, ax, ay, nx, ny, bx, by, nx, ny, 0f, 1f, w, w); }
        static void DrawPoles(EelDeck dk, EelDeck.Tell c, float ck, float now)
        {
            if (_rod.W <= 0f) _rod = BossScene.Of("rod"); int beat = (int)(now * 22f);
            for (int i = 0; i < Wrecks.Length; i++) if (Wrecks[i].Used) { ref var w = ref Wrecks[i]; float cx = Mathf.Cos(w.Turn) * RodLong * 0.5f, cy = Mathf.Sin(w.Turn) * RodLong * 0.5f; BossScene.Lay(BossScene.Floor, _glow, w.X, w.Y + 0.12f, 0f, RodLong * 1.1f, 0.9f, w.Turn * Mathf.Rad2Deg, BossScene.Tint(0f, 0f, 0f, 0.4f)); Rod(BossScene.Floor, w.X - cx, -w.Y - cy, w.X + cx, -w.Y + cy); }
            if (_held >= 0)
            {   // between his teeth (LiveEel.Pole.cs): here only the sparks that run along it
                var end = _poleMid - _poleWay * (PoleLong * 0.5f); _from = (Mx(_poleMid), -My(_poleMid) + _poleMid.z * Cos, Mathf.Atan2(_poleWay.y * Sin + _poleWay.z * Cos, _poleWay.x)); float ex = Mx(end), ey = -My(end) + end.z * Cos; for (int b = 0; b < 3; b++) if (Roll(beat, b + 90) < 0.6f) Zap(BossScene.Air, ex, ey, ex + (Roll(beat, b) - 0.5f) * 1.8f, ey - 0.9f * Roll(beat, b + 5), 0.3f, beat + b);
            }
            else if (c != null && c.Kind == "hurl" && ck < c.Hit && c.Hit - ck <= 0.42f)
            {   // in the air
                float u = 1f - (c.Hit - ck) / 0.42f, a = _from.a - u * 7.6f, x = Mathf.Lerp(_from.x, Wx(c.X), u), y = Mathf.Lerp(_from.y, -Wy(c.Y), u) + 1.6f * Mathf.Sin(u * Mathf.PI) * (1f - 0.4f * u), cx = Mathf.Cos(a) * RodLong * 0.5f, cy = Mathf.Sin(a) * RodLong * 0.5f; Rod(BossScene.Air, x - cx, y - cy, x + cx, y + cy);
            }
        }
        static (float x, float y, float a) _from;
    }
}
