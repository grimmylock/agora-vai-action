// 2026-12-31: the small things a live boss throws about: crowns and drops of his liquid (acid or water), dust, steam, chips of stone, rings. Kept in a fixed list, drawn into BossScene's layers.
using UnityEngine;

namespace GameCore
{
    internal sealed class Splashes
    {
        internal enum Bit : byte { Crown, Drop, Dust, Steam, Chip, Ring, Foam }
        struct Spark { public Bit Kind; public float X, Y, High, Vx, Vy, Vz, Born, Long, Size; public int Seed; public bool Down; }
        readonly Spark[] _s = new Spark[260]; int _at; readonly string _of; readonly bool _acid; BossScene.Pic[] _crown, _pool, _drop, _stone, _ripple, _foam; BossScene.Pic _puff;
        public Splashes(string of) { _of = of; _acid = of == "acid"; }
        public void Clear() { for (int i = 0; i < _s.Length; i++) _s[i].Long = 0f; }
        static float Roll(int seed, int k) => LiveElder.Roll(seed, k);
        public void Add(Bit kind, float x, float y, float high, float vx, float vy, float vz, float size, float last, float now) { _at = (_at + 1) % _s.Length; _s[_at] = new Spark { Kind = kind, X = x, Y = y, High = high, Vx = vx, Vy = vy, Vz = vz, Born = now, Long = last, Size = size, Seed = _at * 37 + (int)(now * 60f) % 997 }; }
        public void Splash(float x, float y, float high, float size, float now, float up = 1f) { int s = (int)(x * 71f + y * 37f + now * 13f); if (high < 0.2f) Add(Bit.Crown, x, y, 0f, 0f, 0f, 0f, size, 0.42f + 0.10f * Mathf.Max(0f, size - 1.5f), now); int n = size > 2.5f ? 18 : size > 1f ? 9 : 5; for (int i = 0; i < n; i++) { float a = Roll(s, i) * 6.2832f, v = (0.8f + 1.6f * Roll(s, i + 20)) * size; Add(Bit.Drop, x, y, high, Mathf.Cos(a) * v, Mathf.Sin(a) * v, (1.6f + 2.2f * Roll(s, i + 40)) * up, (0.09f + 0.08f * Roll(s, i + 60)) * Mathf.Min(1.6f, Mathf.Max(1f, size * 0.6f)), 1.2f, now); } }
        public void Dust(float x, float y, float size, int n, float out_, float now) { int s = (int)(x * 53f + y * 91f + now * 17f); for (int i = 0; i < n; i++) { float a = (i + Roll(s, i)) / n * 6.2832f, v = out_ * (0.6f + 0.8f * Roll(s, i + 9)); Add(Bit.Dust, x + Mathf.Cos(a) * size * 0.3f, y + Mathf.Sin(a) * size * 0.3f, 0.05f, Mathf.Cos(a) * v, Mathf.Sin(a) * v * 0.8f, 0.15f, size * (0.8f + 0.5f * Roll(s, i + 30)), 0.7f + 0.4f * Roll(s, i + 50), now); } }
        public void Chips(float x, float y, int n, float v, float now) { int s = (int)(x * 31f + y * 57f + now * 11f); for (int i = 0; i < n; i++) { float a = Roll(s, i) * 6.2832f, q = v * (0.5f + Roll(s, i + 9)); Add(Bit.Chip, x, y, 0.1f, Mathf.Cos(a) * q, Mathf.Sin(a) * q, 2.2f + 2.4f * Roll(s, i + 30), 0.10f + 0.16f * Roll(s, i + 50), 2.6f, now); } }
        /// <summary>A chip's height after a seconds: up, down, one small hop, still. go: for how long it has travelled.</summary>
        static float Fly(in Spark s, float a, out float go) { float t1 = s.Vz / 4.5f, t2 = t1 * 0.45f; if (a < t1) { go = a; return s.High + s.Vz * a - 4.5f * a * a; } a -= t1; if (a < t2) { go = t1 + a * 0.5f; return 4.5f * a * (t2 - a); } go = t1 + t2 * 0.5f; return 0f; }
        public void Draw(float now)
        {
            if (_crown == null || _crown[0].W == 0f) { _crown = BossScene.Row(_of + "_crown", 6); _pool = BossScene.Row(_of + "_pool", 3); _drop = BossScene.Row(_of + "_drop", 3); _stone = BossScene.Row("stone", 5); _ripple = BossScene.Row("ripple", 3); _foam = BossScene.Row("foam", 3); _puff = BossScene.Of("puff"); } var F = BossScene.Floor; var A = BossScene.Air; for (int i = 0; i < _s.Length; i++)
            {
                ref var s = ref _s[i]; if (s.Long <= 0f) continue; float a = now - s.Born, k = a / s.Long; if (k >= 1f || a < 0f) { s.Long = 0f; continue; } switch (s.Kind)
                {
                    case Bit.Crown: BossScene.Stand(_crown[Mathf.Min(5, (int)(k * 6f))], s.X, s.Y, 0.55f * s.Size * 0.72f, 1.5f * s.Size, 1.12f * s.Size, 0f, BossScene.See(1f)); break;
                    case Bit.Ring: BossScene.Lay(s.High > 0.1f ? A : F, _ripple[Mathf.Min(2, (int)(k * 3f))], s.X, s.Y, s.High, s.Size * (0.6f + 2.6f * k), s.Size * (0.6f + 2.6f * k) * (s.High > 0.1f ? 1f : 0.72f), 0f, _acid ? BossScene.Tint(0.8f, 0.95f, 0.6f, 0.30f * (1f - k)) : BossScene.Tint(1f, 1f, 1f, 0.55f * (1f - k))); break;
                    case Bit.Foam: BossScene.Lay(F, _foam[s.Seed % 3], s.X + s.Vx * a, s.Y + s.Vy * a, 0f, s.Size * 1.5f * (0.7f + 0.6f * k), s.Size * (0.7f + 0.5f * k), 0f, BossScene.See(0.75f * (1f - k) * Mathf.Clamp01(k * 8f))); break;
                    case Bit.Dust: { float z = Mathf.Exp(-3f * a), go = (1f - z) / 3f; BossScene.Stand(_puff, s.X + s.Vx * go, s.Y + s.Vy * go, s.High + s.Vz * a, s.Size * (0.8f + 1.3f * k), s.Size * (0.7f + 1.0f * k), s.Seed % 360, BossScene.Tint(0.50f, 0.48f, 0.44f, 0.34f * (1f - k) * Mathf.Clamp01(a * 14f))); break; }
                    case Bit.Steam: BossScene.Lay(A, _puff, s.X + 0.05f * Mathf.Sin(now * 2f + s.Seed), s.Y, s.High + 0.7f * a, s.Size * (0.6f + 1.2f * k), s.Size * (0.7f + 1.5f * k), s.Seed % 360, _acid ? BossScene.Tint(0.62f, 0.78f, 0.42f, 0.16f * Mathf.Sin(Mathf.PI * k)) : BossScene.Tint(0.75f, 0.82f, 0.85f, 0.18f * Mathf.Sin(Mathf.PI * k))); break;
                    case Bit.Drop: { float z = s.High + s.Vz * a - 4.5f * a * a; if (z <= 0f) { if (!s.Down) { s.Down = true; s.Born = now; s.Long = 0.9f; s.X += s.Vx * a; s.Y += s.Vy * a; s.Vx = s.Vy = s.Vz = 0f; s.High = 0f; } } if (s.Down) BossScene.Lay(F, _pool[s.Seed % 3], s.X, s.Y, 0f, s.Size * 2.6f, s.Size * 1.9f, 0f, BossScene.See(0.8f * (1f - k))); else BossScene.Lay(A, _drop[s.Seed % 3], s.X + s.Vx * a, s.Y + s.Vy * a, z, s.Size * 1.5f, s.Size * 1.5f, 0f, BossScene.See(1f)); break; }
                    case Bit.Chip: { float z = Fly(s, a, out float go); BossScene.Stand(_stone[s.Seed % 5], s.X + s.Vx * go, s.Y + s.Vy * go, z + s.Size * 0.3f, s.Size, s.Size, z > 0.01f ? s.Seed * 40f + a * 500f : s.Seed * 40f, BossScene.See(Mathf.Clamp01((1f - k) * 3f))); break; }
                }
            }
        }
    }
}
