// 2027-01-01: the thrown equipment as it is seen: a real little model (ArtSource/mutants3d/specimen/gear.py) whose parts come apart when it breaks. Each part's fall, its bounces and how it comes to lie follow from the piece's number and its age alone (BrainGear), so every machine shows the same splinters in the same places.
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    public static partial class LiveSpecimen
    {
        const int GearMax = 48, Parts = 5; static LiveRig _beaker; static bool _gearTried; static readonly UnityEngine.Mesh[] _gearMesh = new UnityEngine.Mesh[GearMax]; static readonly BrainGear.St[] _gearWas = new BrainGear.St[GearMax]; static readonly bool[] _gearKnown = new bool[GearMax]; static readonly P[] Gv = new P[400], Gn = new P[400]; static readonly M[] Gt = new M[Parts]; static readonly P[] Go_ = new P[Parts];
        struct Stain { public float X, Y, R, Born; public int Seed; } static readonly Stain[] Stains = new Stain[24]; static int _stainAt;
        static void ForgetGear() { System.Array.Clear(_gearKnown, 0, GearMax); System.Array.Clear(Stains, 0, Stains.Length); }
        /// <summary>How each part comes to rest: the base upright, the walls on their backs, the lip flat.</summary>
        static M Rest(int k) => k == 0 ? M.I : k == 1 ? M.Sx(-1.45f) * M.Sz(0.3f) : k == 2 ? M.Sx(1.5f) * M.Sz(-0.5f) : M.Sy(0.35f);
        static float RestHigh(int k) => k == 0 ? 2.1f : k == 3 ? 2.2f : 3.6f;          // how high its middle lies (model units)
        /// <summary>A falling splinter's height, `t` seconds after the blow: down, a hop, a smaller one, still.</summary>
        static float Hop(float t, float from) { if (t < 0.16f) { float u = t / 0.16f; return from * (1f - u * u) + 0.18f * Mathf.Sin(u * Mathf.PI); } t -= 0.16f; if (t < 0.24f) return 0.20f * Mathf.Sin(t / 0.24f * Mathf.PI); t -= 0.24f; return t < 0.14f ? 0.06f * Mathf.Sin(t / 0.14f * Mathf.PI) : 0f; }
        static P Tiles(float x, float yDown, float high) => new P(x * Unit, -yDown / Sin * Unit, high / Cos * Unit);

        static void Gear(float now, float dt)
        {
            if (!BrainGear.On || BrainGear.All.Count == 0) return; if (_beaker == null) { if (_gearTried) return; _gearTried = true; _beaker = LiveRig.Load("gear_beaker"); if (_beaker == null) return; }
            for (int i = 0; i < Stains.Length; i++) { ref var s = ref Stains[i]; if (s.R <= 0f) continue; Puddle(s.X, s.Y, s.R * LiveGaunt.Ease((now - s.Born) / 0.35f), s.Seed); }
            for (int i = 0; i < BrainGear.All.Count && i < GearMax; i++)
            {
                var p = BrainGear.All[i]; if (!_gearKnown[i]) { _gearKnown[i] = true; _gearWas[i] = p.State; } else if (_gearWas[i] != p.State) { Happens(p, _gearWas[i], i, now); _gearWas[i] = p.State; } bool low = p.High < BrainGear.LowFrom, flies = p.State == BrainGear.St.Thrown || p.State == BrainGear.St.Return, home = p.State <= BrainGear.St.Shake && !p.Broken;
                if (!home) Shade(p.X, p.Y + 0.05f, p.State == BrainGear.St.Lying || p.State == BrainGear.St.Rattle ? 0.30f : 0.20f + 0.10f * Mathf.Clamp01(p.High), flies && low ? 0.72f : p.State == BrainGear.St.Lying ? 0.30f : 0.26f);
                if ((p.State == BrainGear.St.Rattle || p.State == BrainGear.St.Return) && Roll((int)(now * 50f), i) < (p.State == BrainGear.St.Return ? 0.6f : 0.25f)) { float tx = BrainBoss.VatX + 0.5f - p.X, ty = BrainBoss.VatY + 0.5f - p.Y, d = Mathf.Sqrt(tx * tx + ty * ty) + 0.01f; Glass.Add(Splashes.Bit.Dust, p.X + 0.25f * (Roll((int)(now * 51f), i) - 0.5f), p.Y + 0.1f, 0.03f, tx / d * 1.6f, ty / d * 1.6f, 0.05f, 0.34f, 0.6f, now); }          // dust drags towards the vat
                PoseGear(p, i, now); var mesh = _gearMesh[i] ??= new UnityEngine.Mesh(); LiveMaw.Build(Gv, Gn, 0f, false, _beaker.Of, mesh); Draw(mesh, _beaker.Of.Skin, p.X, -p.Y, home ? p.Y + 0.6f : p.Y + 0.25f, 0, true, Color.white);
            }
        }
        static void PoseGear(BrainGear.Piece p, int seed, float now)
        {
            float t = p.Age; bool lies = p.State == BrainGear.St.Lying, rattles = p.State == BrainGear.St.Rattle; if (!p.Broken)
            {
                var turn = M.Sz(seed * 1.7f + 0.4f); float dx = 0f, high = p.High; if (p.State == BrainGear.St.Shake) { float k = Mathf.Clamp01(t / BrainGear.ShakeFor); turn = M.Sx(0.16f * k * Mathf.Sin(now * 61f)) * M.Sy(0.14f * k * Mathf.Sin(now * 53f)) * turn; dx = 0.018f * k * Mathf.Sin(now * 71f); high += 0.03f * k * Mathf.Abs(Mathf.Sin(now * 31f)); }
                else if (p.State == BrainGear.St.Lift || p.State == BrainGear.St.Circle) turn = M.Spin(new P(0.5f, 1f, 0.3f), 1.1f * LiveGaunt.Ease(t / BrainGear.LiftFor) + 0.25f * Mathf.Sin(now * 5f)) * turn; else if (p.State == BrainGear.St.Thrown) turn = M.Spin(new P(0.5f, 1f, 0.3f), 1.1f + t * 13f) * turn;
                var mid = new P(0f, 0f, 7.5f); bool stands = p.State <= BrainGear.St.Shake; var at = Tiles(dx, 0f, high) + (stands ? new P(0f, 0f, 0f) : mid); for (int k = 0; k < Parts; k++) { Gt[k] = turn; Go_[k] = turn * (_beaker.J[k] - (stands ? new P(0f, 0f, 0f) : mid)) + at; }
            }
            else
            {
                float clump = lies ? 0f : rattles ? 0f : p.State == BrainGear.St.Return ? LiveGaunt.Ease(t / 0.35f) : 1f; for (int k = 0; k < Parts; k++)
                {
                    if (k == 4) { Gt[k] = default; Go_[k] = new P(0f, 0f, -40f); continue; } float a = k * 1.57f + 1.3f * Roll(seed, k) + 0.5f, r = k == 0 ? 0.07f : 0.20f + 0.20f * Roll(seed, k + 9), e = lies ? LiveGaunt.Ease(t / 0.42f) : 1f, out_ = Mathf.Lerp(r * e, 0.13f, clump), turnBy = a + clump * (t * 5f + seed), x = Mathf.Cos(turnBy) * out_, y = Mathf.Sin(turnBy) * out_ * 0.75f, z = lies ? Hop(t - 0.02f * k, 0.25f) : Mathf.Lerp(0f, p.High + 0.10f * Mathf.Sin(t * 9f + k * 2f), clump); var axis = new P(Roll(seed, k + 20) - 0.5f, Roll(seed, k + 30) - 0.5f, 0.2f).One; var turn = M.Sz(a * 2f) * Rest(k); if (lies && t < 0.54f) turn = M.Spin(axis, (1f - e) * (7f + 3f * k)) * turn; if (clump > 0f) turn = M.Spin(axis, clump * (t * (8f + k) + k)) * turn;
                    if (rattles) { float q = Mathf.Clamp01(t / BrainGear.RattleFor); turn = M.Spin(axis, 0.22f * q * Mathf.Sin(now * (57f + 7f * k))) * turn; z += 0.05f * q * Mathf.Abs(Mathf.Sin(now * (29f + 3f * k))); x += 0.02f * q * Mathf.Sin(now * 67f + k); }
                    Gt[k] = turn; Go_[k] = Tiles(x, y, z) + new P(0f, 0f, RestHigh(k));
                }
            }
            _beaker.Skin(Gt, Go_, Gv, Gn);
        }
        /// <summary>A piece has changed what it does (seen alike on every machine).</summary>
        static void Happens(BrainGear.Piece p, BrainGear.St was, int i, float now)
        {
            if (p.State == BrainGear.St.Shake || p.State == BrainGear.St.Rattle) BossScene.Sound("weaver_crack", p.X, p.Y, 0.18f, 2f); if (p.State == BrainGear.St.Thrown) BossScene.Sound("swing", p.X, p.Y, 0.8f, 1.2f); if (p.State != BrainGear.St.Lying) return; bool again = was == BrainGear.St.Thrown && Stained(p); BossScene.Sound("weaver_crack", p.X, p.Y, 0.8f, 1.7f, 0.06f);
            int s = (int)(p.X * 71f + p.Y * 37f); for (int k = 0; k < (again ? 4 : 9); k++) { float a = Roll(s, k) * 6.2832f, v = 0.7f + 1.8f * Roll(s, k + 20); Glass.Add(Splashes.Bit.Chip, p.X, p.Y, 0.2f, Mathf.Cos(a) * v, Mathf.Sin(a) * v, 1.0f + 1.2f * Roll(s, k + 40), 0.07f + 0.07f * Roll(s, k + 60), 5f, now); } if (!again) Stains[_stainAt = (_stainAt + 1) % Stains.Length] = new Stain { X = p.X, Y = p.Y + 0.05f, R = 0.42f, Born = now, Seed = s };
        }
        /// <summary>It holds no liquid any more once it has broken: one stain each.</summary>
        static bool Stained(BrainGear.Piece p) { for (int i = 0; i < Stains.Length; i++) if (Stains[i].R > 0f) return true; return false; }          // shortcut: one piece; a flag for each when there are 48
        static void Shade(float x, float y, float r, float a) => Fan(x, y, r, r * 0.55f, 0, 0f, BossScene.Tint(0f, 0f, 0f, a));
        static void Puddle(float x, float y, float r, int seed) { if (r < 0.02f) return; Fan(x, y, r * 1.12f, r * 0.74f, seed, 0.34f, BossScene.Tint(0.24f, 0.12f, 0.02f, 0.55f)); Fan(x - 0.02f, y - 0.02f, r * 0.94f, r * 0.60f, seed, 0.34f, BossScene.Tint(0.62f, 0.36f, 0.08f, 0.62f)); Fan(x - r * 0.25f, y - r * 0.16f, r * 0.34f, r * 0.16f, seed + 5, 0.4f, BossScene.Tint(0.90f, 0.62f, 0.24f, 0.55f)); }
        /// <summary>A flat shape on the floor, twelve-sided, its edge as ragged as `rough` says.</summary>
        static void Fan(float x, float y, float rx, float ry, int seed, float rough, Color32 c) { const int N = 12; for (int i = 0; i < N; i += 2) { float R(int k) => 1f - rough * Roll(seed, (k % N) + 80); float a0 = i * 6.2832f / N, a1 = (i + 1) * 6.2832f / N, a2 = (i + 2) * 6.2832f / N, r0 = R(i), r1 = R(i + 1), r2 = R(i + 2); BossScene.Floor.Put(x, -y, x + Mathf.Cos(a2) * rx * r2, -y + Mathf.Sin(a2) * ry * r2, x + Mathf.Cos(a1) * rx * r1, -y + Mathf.Sin(a1) * ry * r1, x + Mathf.Cos(a0) * rx * r0, -y + Mathf.Sin(a0) * ry * r0, _white.U0, _white.V0, _white.U1, _white.V1, c, c); } }
    }
}
