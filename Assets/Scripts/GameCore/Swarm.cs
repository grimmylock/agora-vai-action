// 2026-12-17 (Yan: the Orderly as a swarm, ORDERLY_SWARM_PLAN.md; PROTOTYPE, Testing Ground only, never run in Unity): hundreds of small Orderly sprites that are only SIMULATED
// (a position, a velocity, a wing phase; no AI, no pathfinding, no unit): they crowd toward the nearest player, scatter and burn in the flamethrower's cone, and keep coming from a source point.
// Plus the flamethrower itself (one per player in the prototype, with its own fuel).
// Co-op: the host decides every bite (BrainBoss.Hurt) and every flame cone (it ticks the joined players' Input). A client runs the SAME cheap sim for the look only: NetWorld.WriteSwarm sends the
// start (source, count, seed, epoch) and the cones in the last 0.15 s; the bugs drift a little between screens and that is fine, nothing but the host's bites depends on them.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Swarm
    {
        public const int Max = 320;
        public const float FlameRange = 6f, FlameCos = 0.88f, ScareCos = 0.55f, Speed = 3.4f, BiteReach = 0.55f, BiteEvery = 0.45f, FlameLife = 0.15f, FuelMax = 100f, FuelPerSec = 12f;
        public struct Flame { public float X, Y, DX, DY, T; }
        public static bool On; public static int Epoch, Target, Seed; public static float OX, OY;
        public static readonly float[] X = new float[Max], Y = new float[Max], VX = new float[Max], VY = new float[Max], Ph = new float[Max], Fire = new float[Max];   // Fire > 0: burning, seconds left
        public static readonly bool[] Live = new bool[Max], Right = new bool[Max];   // Right: faces right (the art faces left): flips only when it really moves sideways, so a bug never spins
        public static int Alive, Burned, Bites;
        public static readonly List<Flame> Flames = new List<Flame>(), NetFlames = new List<Flame>();   // Flames: the ones this machine's players fire; NetFlames: what the host last sent
        public static readonly Dictionary<Player, float> Fuel = new Dictionary<Player, float>();
        static readonly Dictionary<Player, float> _cone = new Dictionary<Player, float>(), _bite = new Dictionary<Player, float>(); static uint _s; static float _fill, _fx; static bool _empty;

        static float Rnd() { _s = _s * 1664525u + 1013904223u; return ((_s >> 8) & 0xFFFFu) / 65535f; }

        public static void Start(float x, float y, int target, int seed, int epoch)
        {
            On = true; OX = x; OY = y; Target = Mathf.Clamp(target, 1, Max); Seed = seed; Epoch = epoch; _s = (uint)seed * 2654435761u + 1u; Alive = Burned = Bites = 0; _fill = 0f; _bite.Clear(); Flames.Clear(); NetFlames.Clear();
            for (int i = 0; i < Max; i++) Live[i] = false;
            for (int i = 0; i < Target / 2; i++) Spawn();                                    // half is there at once, the rest streams in
        }
        public static void StartHost(float x, float y, int target) => Start(x, y, target, (int)(Time.time * 1000f) & 0x7FFFFFFF, (Epoch + 1) & 255);
        public static void Stop() { for (int k = 0; k < Real.Count; k++) EncounterState.Enemies.Remove(Real[k]); Real.Clear(); _scorch.Clear(); On = false; Alive = 0; for (int i = 0; i < Max; i++) Live[i] = false; Flames.Clear(); NetFlames.Clear(); Fuel.Clear(); _cone.Clear(); }
        public static void Reset() { Stop(); Epoch = 0; _empty = false; }

        static void Spawn()
        {
            for (int i = 0; i < Max; i++) if (!Live[i])
            {
                float a = Rnd() * 6.2832f, r = 0.5f + Rnd() * 2.5f; X[i] = OX + Mathf.Cos(a) * r; Y[i] = OY + Mathf.Sin(a) * r; VX[i] = VY[i] = 0f; Ph[i] = Rnd() * 6.2832f; Fire[i] = 0f; Live[i] = true; Alive++; return;
            }
        }

        // ---- the real ones (Yan: "the ones that break off from the swarm attack with normal weapons; more players = more orderlys; when one dies another spawns from the swarm"): ordinary Mutants ("Orderly", MutantDatabase.Wards, little-Gaunt size),
        // PerPlayer of them for each living player, made out of a bug that is 7-16 tiles from the nearest player. Host only (they ride the normal enemy mirror).
        public const int PerPlayer = 3; public const float BreakEvery = 2f;
        public static readonly List<Mutant> Real = new List<Mutant>(); static float _nextBreak, _buzz; public static int Broke;
        static void Breakaway(float now)
        {
            int alive = 0; for (int p = 0; p < Player.All.Count; p++) if (Player.All[p].IsAlive()) alive++;
            for (int k = Real.Count - 1; k >= 0; k--) if (!Real[k].IsAlive() || !EncounterState.Enemies.Contains(Real[k])) Real.RemoveAt(k);
            if (alive == 0 || Real.Count >= PerPlayer * alive || now < _nextBreak || !GameData.MutantDatabase.Wards.TryGetValue("Orderly", out var def)) return;
            for (int i = 0; i < Max; i++)
            {
                if (!Live[i] || Fire[i] > 0f) continue; float bd = 1e9f; for (int p = 0; p < Player.All.Count; p++) { var pl = Player.All[p]; if (!pl.IsAlive()) continue; var (px, py) = Ballistics.Pos(pl); float d = (px - X[i]) * (px - X[i]) + (py - Y[i]) * (py - Y[i]); if (d < bd) bd = d; }
                if (bd < 49f || bd > 256f) continue; int bx = Mathf.FloorToInt(X[i]), by = Mathf.FloorToInt(Y[i]); if (!TerrainMap.CanEnterTile(bx, by)) continue;
                var m = new Mutant(def.Name, bx, by, def) { IsAggroed = true }; EncounterState.Enemies.Add(m); Real.Add(m); Live[i] = false; Alive--; Broke++; _nextBreak = now + BreakEvery; return;
            }
        }
        // The flame burns the real ones too (host): in the cone and in range, SCORCH damage every ScorchEvery s, as a blast does it (Explosions.Blast): HP, the kill picture, the kill credit.
        public const int ScorchDamage = 160; public const float ScorchEvery = 0.2f;
        static readonly Dictionary<Mutant, float> _scorch = new Dictionary<Mutant, float>();
        static void Scorch(float now)
        {
            for (int k = 0; k < Real.Count; k++)
            {
                var m = Real[k]; if (!m.IsAlive()) continue; var (mx, my) = Ballistics.Pos(m); _scorch.TryGetValue(m, out var next); if (now < next) continue;
                for (int f = 0; f < Flames.Count; f++)
                {
                    var c = Flames[f]; float fx = mx - c.X, fy = my - c.Y, fd = Mathf.Sqrt(fx * fx + fy * fy) + 0.0001f; if (fd > FlameRange || (fx * c.DX + fy * c.DY) / fd < FlameCos - 0.12f) continue;
                    _scorch[m] = now + ScorchEvery; m.Hp = Mathf.Max(0, m.Hp - ScorchDamage); m.StatusEffects.Bleeding = false; Boss.OnDamaged(m);
                    if (!m.IsAlive()) { var kf = CombatFx.Push("kill", null, m); kf.FromX = Mathf.RoundToInt(c.X); kf.FromY = Mathf.RoundToInt(c.Y); kf.Killed = true; kf.Overkill = 99; Weapon.OnTargetKilled(Player.All.Count > 0 ? Player.All[0] : null, m); }
                    break;
                }
            }
        }
        static bool Free(float x, float y) => TerrainMap.CanEnterTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y));

        public static void Tick(float dt)
        {
            if (!On || dt <= 0f) return;
            float now = Time.time; var fl = Net.Client ? NetFlames : Flames;
            for (int k = fl.Count - 1; k >= 0; k--) if (now - fl[k].T > FlameLife) fl.RemoveAt(k);
            _fill += 40f * dt; while (_fill >= 1f) { _fill -= 1f; if (Alive < Target) Spawn(); }           // the stream from the source
            for (int i = 0; i < Max; i++)
            {
                if (!Live[i]) continue;
                float bx = X[i], by = Y[i]; Ph[i] += dt * 22f;
                if (Fire[i] > 0f) { Fire[i] -= dt; if (Fire[i] <= 0f) { Live[i] = false; Alive--; Burned++; continue; } }
                float tx = bx, ty = by, bd = 1e9f; bool any = false;
                for (int p = 0; p < Player.All.Count; p++) { var pl = Player.All[p]; if (!pl.IsAlive()) continue; var (px, py) = Ballistics.Pos(pl); float d = (px - bx) * (px - bx) + (py - by) * (py - by); if (d < bd) { bd = d; tx = px; ty = py; any = true; } }
                float dx = tx - bx, dy = ty - by, len = Mathf.Sqrt(dx * dx + dy * dy) + 0.0001f; dx /= len; dy /= len;
                float w = Mathf.Sin(Ph[i] * 0.37f + i) * 0.5f; float ax = dx - dy * w, ay = dy + dx * w; if (!any) { ax = ay = 0f; }       // a crawling wobble toward you
                float sp = Speed * (0.8f + 0.4f * Mathf.Sin(i * 1.7f));
                for (int f = 0; f < fl.Count; f++)
                {
                    var c = fl[f]; float fx = bx - c.X, fy = by - c.Y, fd = Mathf.Sqrt(fx * fx + fy * fy) + 0.0001f; if (fd > FlameRange + 1.5f) continue;
                    float cos = (fx * c.DX + fy * c.DY) / fd;
                    if (cos > ScareCos) { ax = fx / fd; ay = fy / fd; sp *= 1.6f; if (cos > FlameCos && fd <= FlameRange && Fire[i] <= 0f) Fire[i] = 0.5f; }   // the wide cone scares them, the middle burns them
                }
                if (VX[i] > 0.6f) Right[i] = true; else if (VX[i] < -0.6f) Right[i] = false;
                VX[i] += (ax * sp - VX[i]) * Mathf.Min(1f, 8f * dt); VY[i] += (ay * sp - VY[i]) * Mathf.Min(1f, 8f * dt);
                float nx = bx + VX[i] * dt, ny = by + VY[i] * dt;
                if (Free(nx, ny)) { X[i] = nx; Y[i] = ny; } else if (Free(nx, by)) X[i] = nx; else if (Free(bx, ny)) Y[i] = ny; else { VX[i] = -VX[i] * 0.5f; VY[i] = -VY[i] * 0.5f; }
            }
            _buzz -= dt; if (_buzz <= 0f && Player.Current != null && Alive > 0)                                 // the drone: louder the closer and thicker the swarm (every machine, it is only sound)
            {
                _buzz = 0.55f; var (lx, ly) = Ballistics.Pos(Player.Current); int nr = 0; for (int i = 0; i < Max; i++) if (Live[i] && Mathf.Abs(X[i] - lx) < 10f && Mathf.Abs(Y[i] - ly) < 10f) nr++;
                if (nr > 0) Sfx.Play("swarm_buzz", null, Mathf.Clamp(nr / 60f, 0.12f, 1f), 0.06f);
            }
            if (Net.Client) return;                                                       // the bites are the host's
            Scorch(now);
            Breakaway(now);
            for (int p = 0; p < Player.All.Count; p++)
            {
                var pl = Player.All[p]; if (!pl.IsAlive() || Rt.Untouchable(pl)) continue; var (px, py) = Ballistics.Pos(pl); int n = 0;
                for (int i = 0; i < Max; i++) if (Live[i] && Fire[i] <= 0f && (X[i] - px) * (X[i] - px) + (Y[i] - py) * (Y[i] - py) <= BiteReach * BiteReach) n++;
                _bite.TryGetValue(pl, out var t); if (n == 0) { _bite[pl] = 0f; continue; }
                t += dt; if (t >= BiteEvery) { t = 0f; Bites++; BrainBoss.Hurt(pl, Mathf.Min(8, 1 + n / 3), "The swarm bites you"); } _bite[pl] = t;
            }
        }

        /// <summary>One player's trigger. True = the flame took it (the gun stays quiet). Host side for a joined friend too: the host ticks their Input.</summary>
        public static bool PlayerTick(Player p, Rt.Input i, float dt)
        {
            if (!Fuel.TryGetValue(p, out var f) || !i.Fire) return false;
            if (f <= 0f || i.Mouse == null) { if (f <= 0f && !_empty) { _empty = true; GameLog.Write("The flamethrower sputters: out of fuel."); } return true; }
            Fuel[p] = f - FuelPerSec * dt; var (px, py) = Ballistics.Pos(p); var m = i.Mouse.Value; float dx = m.x - px, dy = m.y - py, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.01f) return true; dx /= l; dy /= l;
            float now = Time.time; _cone.TryGetValue(p, out var last);
            if (now - last >= 0.05f) { _cone[p] = now; Flames.Add(new Flame { X = px, Y = py, DX = dx, DY = dy, T = now }); }   // (a cone every 1/20 s per player, each lives 0.15 s: no allocation, a few cones)
            if (now - _fx > 0.1f) { _fx = now; Sfx.Play("flame_burst", null, 0.7f, 0.08f); CombatFx.PxAt("flame_stream", Mathf.RoundToInt(px), Mathf.RoundToInt(py), px + dx * FlameRange, py + dy * FlameRange); }
            return true;
        }
        public static void Give(Player p) { Fuel[p] = FuelMax; _empty = false; }
    }
}
