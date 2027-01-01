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
        public const int Max = 640, RunTarget = 520;   // 2026-12-18 (Yan: "very thin"): twice the bugs in the run
        public const float FlameRange = 6f, FlameCos = 0.88f, ScareCos = 0.55f, Speed = 3.4f, BiteReach = 0.55f, BiteEvery = 0.45f, FlameLife = 0.15f, FuelMax = 100f, FuelPerSec = 5f;
        public struct Flame { public float X, Y, DX, DY, T; }
        public static bool On, Run; public static int Epoch, Target, Seed; public static float OX, OY; static float _hx, _hy;   // Run: the Morgue run (infinite swarm that pushes you toward the hive), see RunTick
        public static readonly float[] X = new float[Max], Y = new float[Max], VX = new float[Max], VY = new float[Max], Ph = new float[Max], Fire = new float[Max];   // Fire > 0: burning, seconds left
        public static readonly float[] Hd = new float[Max];   // heading (radians, tile space y down): the top-down roach turns to face where it scuttles (2026-12-18)
        public static readonly bool[] Live = new bool[Max], Right = new bool[Max];   // Right: faces right (the art faces left): flips only when it really moves sideways, so a bug never spins
        public static int Alive, Burned, Bites;
        public static readonly List<Flame> Flames = new List<Flame>(), NetFlames = new List<Flame>();   // Flames: the ones this machine's players fire; NetFlames: what the host last sent
        public static readonly Dictionary<Player, float> Fuel = new Dictionary<Player, float>();
        static readonly Dictionary<Player, float> _cone = new Dictionary<Player, float>(), _bite = new Dictionary<Player, float>(); static uint _s; static float _fill, _fx; static bool _empty;

        static float Rnd() { _s = _s * 1664525u + 1013904223u; return ((_s >> 8) & 0xFFFFu) / 65535f; }

        public static void Start(float x, float y, int target, int seed, int epoch, bool run = false)
        {
            On = true; Run = run; Holding = -1; _hx = _hy = 0f; var hl = run ? TerrainMap.Landmarks?.Find(m => m.Name == OrderlyBoss.Lair) : null; if (hl != null) { _hx = hl.X; _hy = hl.Y; }
            OX = x; OY = y; Target = Mathf.Clamp(target, 1, Max); Seed = seed; Epoch = epoch; _s = (uint)seed * 2654435761u + 1u; Alive = Burned = Bites = 0; _fill = 0f; _bite.Clear(); Flames.Clear(); NetFlames.Clear();
            for (int i = 0; i < Max; i++) Live[i] = false;
            for (int i = 0; i < Target / 2; i++) Spawn();                                    // half is there at once, the rest streams in
        }
        public static void StartHost(float x, float y, int target, bool run = false) => Start(x, y, target, (int)(Time.time * 1000f) & 0x7FFFFFFF, (Epoch + 1) & 255, run);
        public static void Stop() { Run = false; Holding = -1; for (int k = 0; k < Real.Count; k++) EncounterState.Enemies.Remove(Real[k]); Real.Clear(); _scorch.Clear(); On = false; Alive = 0; for (int i = 0; i < Max; i++) Live[i] = false; Flames.Clear(); NetFlames.Clear(); Fuel.Clear(); _cone.Clear(); }
        /// <summary>The hive door shut (2026-12-18): the bugs are gone but the swarm stays ON (Target 0) so the torch, its fuel and its cones keep working and keep riding the snapshot; Hive.End stops it for good.</summary>
        public static void Quiet() { Run = false; Holding = -1; Target = 0; for (int k = 0; k < Real.Count; k++) EncounterState.Enemies.Remove(Real[k]); Real.Clear(); for (int i = 0; i < Max; i++) Live[i] = false; Alive = 0; }
        public static void Reset() { _pv.Clear(); Hive.Reset(); Stop(); Epoch = 0; _empty = false; _stage = 0; _torch = false; }

        // Run mode speed (Yan, 2026-12-17): the swarm closes at ~120% of the target's own speed (walk, sprint, whatever he does, at least walking pace) until it is 4 tiles from him, then it only creeps in.
        public const float RunChase = 1.2f, RunClose = 4f, RunCreep = 0.9f; const float RunCloseSq = RunClose * RunClose;
        static readonly Dictionary<Player, (float x, float y, float v)> _pv = new Dictionary<Player, (float, float, float)>();
        static void TrackSpeeds(float dt)
        {
            for (int p = 0; p < Player.All.Count; p++)
            {
                var pl = Player.All[p]; var (px, py) = Ballistics.Pos(pl);
                if (_pv.TryGetValue(pl, out var o)) { float s = Mathf.Sqrt((px - o.x) * (px - o.x) + (py - o.y) * (py - o.y)) / Mathf.Max(dt, 0.001f); _pv[pl] = (px, py, o.v + (Mathf.Min(s, 8f) - o.v) * Mathf.Min(1f, 6f * dt)); }
                else _pv[pl] = (px, py, 0f);
            }
        }
        static float Speed1(Player pl) => _pv.TryGetValue(pl, out var o) ? o.v : 0f;
        static int _ring;
        static void Spawn()
        {
            for (int i = 0; i < Max; i++) if (!Live[i])
            {
                if (Run && SpawnAround(i)) return; if (Run) return;   // (Run: no free spot this time, try again next tick)
                float a = Rnd() * 6.2832f, r = 0.5f + Rnd() * 2.5f; X[i] = OX + Mathf.Cos(a) * r; Y[i] = OY + Mathf.Sin(a) * r; VX[i] = VY[i] = 0f; Ph[i] = Rnd() * 6.2832f; Fire[i] = 0f; Live[i] = true; Alive++; return;
            }
        }

        // Run mode (Yan, 2026-12-17: after the torch the swarm is "infinite", pushes you toward the hive and swarms all round you): a bug appears on a ring 9-15 tiles from a living player, mostly BEHIND him
        // (the side away from the hive) so the pressure comes from the back and the flanks; the spot must be open floor with a clear straight line to the player (no spawning behind walls).
        static bool SpawnAround(int i)
        {
            int n = Player.All.Count; if (n == 0) return false;
            for (int tries = 0; tries < 12; tries++)
            {
                var pl = Player.All[_ring++ % n]; if (!pl.IsAlive()) continue; var (px, py) = Ballistics.Pos(pl);
                float a = Rnd() * 6.2832f, r = 9f + Rnd() * 6f, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                if (_hx > 0f && Holding < 0) { float hx = _hx - px, hy = _hy - py, hl = Mathf.Sqrt(hx * hx + hy * hy) + 0.0001f; if ((ca * hx + sa * hy) / hl > 0.3f && Rnd() < 0.6f) { ca = -ca; sa = -sa; } }   // facing the hive: flip it behind most of the time
                float x = px + ca * r, y = py + sa * r; if (!Free(x, y)) continue; bool clear = true;
                for (int k = 1; k < 6 && clear; k++) clear = Free(px + (x - px) * k / 6f, py + (y - py) * k / 6f);
                if (!clear) continue;
                X[i] = x; Y[i] = y; VX[i] = VY[i] = 0f; Ph[i] = Rnd() * 6.2832f; Fire[i] = 0f; Live[i] = true; Alive++; return true;
            }
            return false;
        }

        // The Morgue run, host side (the clients only see the swarm, the door and the fuel through the snapshot): 0 = waiting, 1 = the swarm is out, 2 = sealed (the Theatre).
        // Crossing the power door wakes the swarm (no torch yet: run); the torch lies on the control room's desk (LabLocks 'R': whoever opens it, the nearest player carries it: ONE flamethrower; ); when every living player is inside the Theatre the
        // hive door is shut (DoorAnim carries it to the clients), the swarm stays behind it, and the finale starts.
        // shortcut: the shut door wears the dead power door's art, and OrderlyFrame is still the finale until the hive is built.
        static int _stage; static bool _torch;
        // 2026-12-31 (Yan: "flamethrower sequences"): two rooms on the run where the way on is a slow door. Its crank (LabLocks) starts it; while it winds the swarm does not hang back, it comes all the way in, from every side.
        public static readonly (string crank, float secs, int x, int y, int w, int h)[] Holds = { ("crank1", 20f, 121, 24, 1, 3), ("crank2", 25f, 113, 29, 3, 1) };
        public const string HoldDoor = "door_hive_hold"; public static int Holding = -1; public static float HoldLeft;
        static void Doors(int k, TileType type, string look) { var h = Holds[k]; for (int x = h.x; x < h.x + h.w; x++) for (int y = h.y; y < h.y + h.h; y++) TerrainMap.SetTileType(x, y, type, look); }
        static void HoldTick(float dt)
        {
            for (int k = 0; k < Holds.Length && Holding < 0; k++)
                if (LabLocks.HasKind(Holds[k].crank) && TerrainMap.GetTile(Holds[k].x, Holds[k].y).Look == HoldDoor) { Holding = k; HoldLeft = Holds[k].secs; }
            if (Holding < 0) return;
            for (int p = 0; p < Player.All.Count; p++) FillReserve(Player.All[p], Time.time, dt);
            if ((HoldLeft -= dt) > 0f) return;
            Doors(Holding, TileType.DoorOpen, "door_power_on"); Holding = -1; Sfx.Play("explosion", null, 0.4f, 0.05f, 0.25f); GameLog.Event("The door slams up into its frame. Go.");
        }
        public static void RunTick(float dt)
        {
            if (Net.Client || TerrainMap.ZoneId != OrderlyBoss.MorgueZone || Story.Has(OrderlyBoss.Done) || OrderlyFrame.Active || Player.All.Count == 0) return;
            if (!_torch && LabLocks.HasKind("torch"))                                  // the desk's key is held: the flamethrower goes to whoever stands nearest the desk
            {
                Player best = null; float bd = 1e9f; for (int k = 0; k < Player.All.Count; k++) { var q = Player.All[k]; if (!q.IsAlive()) continue; float d = (q.X - 148) * (q.X - 148) + (q.Y - 7) * (q.Y - 7); if (d < bd) { bd = d; best = q; } }
                if (best != null) { GiveTorch(best); _torch = true; }
            }
            if (_stage == 0)
            {
                for (int k = 0; k < Player.All.Count; k++) { var p = Player.All[k]; if (p.IsAlive() && p.X >= 107 && p.X <= 152 && p.Y >= 13 && p.Y <= 19) { for (int h = 0; h < Holds.Length; h++) if (TerrainMap.GetTile(Holds[h].x, Holds[h].y).Look != "door_power_on") Doors(h, TileType.Door, HoldDoor); StartHost(p.X, p.Y, RunTarget, true); _stage = 1; GameLog.Event("The power door's lamp turns amber, and the whole dark behind you starts to move."); return; } }
                return;
            }
            if (_stage != 1) return;
            HoldTick(dt);
            int alive = 0, inside = 0; for (int k = 0; k < Player.All.Count; k++) { var p = Player.All[k]; if (!p.IsAlive()) continue; alive++; if (p.X >= 155) inside++; }
            if (alive == 0 || inside < alive) return;
            _stage = 2; for (int y = 30; y <= 32; y++) TerrainMap.SetTileType(153, y, TileType.Door, "door_hive_shut");   // (a closed door: DoorAnim swings it shut on every screen)
            Quiet(); GameLog.Event("The hive door slams behind you. On the far side the swarm piles against the steel, and then it goes quiet."); OrderlyBoss.StartFinale();
        }
        /// <summary>The Morgue Torch (one per fight): into the player's hands with a full tank. Shared by the Testing Ground entries and the Morgue run.</summary>
        public static void GiveTorch(Player p)
        {
            var torch = new GameData.ShopItemDef { Id = "weapon_shotgun_MorgueTorch", Name = "Morgue Torch", Price = 0, WeightKg = 4.2f, Type = "weapon", Category = "shotgun", Key = "MorgueTorch", Tier = 5 }; TestingGround.Take(p, torch, true); Give(p);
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
                var m = new Mutant(def.Name, bx, by, def) { IsAggroed = true }; EncounterState.Enemies.Add(m); Real.Add(m); Live[i] = false; Alive--; Broke++; _nextBreak = now + (Holding < 0 ? BreakEvery : BreakEvery * 0.5f); return;
            }
        }
        // The flame burns the real ones too (host): in the cone and in range, SCORCH damage every ScorchEvery s, as a blast does it (Explosions.Blast): HP, the kill picture, the kill credit.
        public const int ScorchDamage = 160; public const float ScorchEvery = 0.2f;
        static readonly Dictionary<Mutant, float> _scorch = new Dictionary<Mutant, float>();
        static void Scorch(float now)
        {
            Player killer = null; foreach (var kv in Fuel) { killer = kv.Key; break; }
            for (int k = EncounterState.Enemies.Count - 1; k >= 0; k--)                  // 2026-12-18 (Yan: "the flamethrower doesn't damage other enemy types"): EVERY enemy in the cone burns (humans, mutants, bosses, the hatcheries and the swarm's own Orderlies); backwards, a kill may leave the list
            {
                if (k >= EncounterState.Enemies.Count) continue; var m = EncounterState.Enemies[k]; if (!m.IsAlive()) continue; var (mx, my) = Ballistics.Pos(m); _scorch.TryGetValue(m, out var next); if (now < next) continue;
                for (int f = 0; f < Flames.Count; f++)
                {
                    var c = Flames[f]; float fx = mx - c.X, fy = my - c.Y, fd = Mathf.Sqrt(fx * fx + fy * fy) + 0.0001f; if (fd > FlameRange || (fx * c.DX + fy * c.DY) / fd < FlameCos - 0.12f) continue;
                    _scorch[m] = now + ScorchEvery; Burn(m, ScorchDamage, killer, c.X, c.Y);
                    break;
                }
            }
        }
        /// <summary>Fire damage to one enemy (host): the torch's cone and a molotov's pool both come here. A hatchery only takes this kind; a kill gets its picture and the credit.</summary>
        public static void Burn(Mutant m, int dmg, Player by, float fromX, float fromY)
        {
            if (Hive.Is(m)) Hive.Burned(m, dmg); else m.Hp = Mathf.Max(0, m.Hp - dmg);
            m.StatusEffects.Bleeding = false; Boss.OnDamaged(m);
            if (!m.IsAlive()) { var kf = CombatFx.Push("kill", null, m); kf.FromX = Mathf.RoundToInt(fromX); kf.FromY = Mathf.RoundToInt(fromY); kf.Killed = true; kf.Overkill = 99; Weapon.OnTargetKilled(by ?? (Player.All.Count > 0 ? Player.All[0] : null), m); }
        }
        /// <summary>A fuel cache on the run (LabLocks) or the hive door: every torch tank +60 (full = a full tank) and every living player gets molotovs (the ones without the torch need an answer too).</summary>
        public const float CacheFuel = 60f;
        public static void Resupply(bool full = false)
        {
            foreach (var p in new List<Player>(Fuel.Keys)) Fuel[p] = full ? FuelMax : Mathf.Min(FuelMax, Fuel[p] + CacheFuel); _empty = false;
            foreach (var p in Player.All) if (p.IsAlive()) p.AddItem(new InventoryItem { Id = "molotov", Name = "Molotov", Type = "consumable", Qty = full ? 3 : 2, WeightKg = 0.5f, Price = 120 });
            GameLog.Write(full ? "A porters' crate by the door: fire bottles, and the torch's tank topped up." : "A fuel cache: the torch's tank fills, and there are fire bottles in the crate.");
        }
        static bool Free(float x, float y) => TerrainMap.CanEnterTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y));

        public static void Tick(float dt)
        {
            if (!On || dt <= 0f) return;
            if (Target <= 0 && Alive > 0) { for (int i = 0; i < Max; i++) Live[i] = false; Alive = 0; }   // (a client told the swarm went quiet)
            float now = Time.time; var fl = Net.Client ? NetFlames : Flames; if (Run) TrackSpeeds(dt);
            for (int k = fl.Count - 1; k >= 0; k--) if (now - fl[k].T > FlameLife) fl.RemoveAt(k);
            _fill += (Run ? 90f : 40f) * dt; while (_fill >= 1f) { _fill -= 1f; if (Alive < Target) Spawn(); }           // the stream from the source
            for (int i = 0; i < Max; i++)
            {
                if (!Live[i]) continue;
                float bx = X[i], by = Y[i]; Ph[i] += dt * 22f;
                if (Fire[i] > 0f) { Fire[i] -= dt; if (Fire[i] <= 0f) { Live[i] = false; Alive--; Burned++; continue; } }
                float tx = bx, ty = by, bd = 1e9f, tsp = Rt.Walk; bool any = false;
                for (int p = 0; p < Player.All.Count; p++) { var pl = Player.All[p]; if (!pl.IsAlive()) continue; var (px, py) = Ballistics.Pos(pl); float d = (px - bx) * (px - bx) + (py - by) * (py - by); if (d < bd) { bd = d; tx = px; ty = py; any = true; if (Run) tsp = Mathf.Max(Rt.Walk, Speed1(pl)); } }
                float dx = tx - bx, dy = ty - by, len = Mathf.Sqrt(dx * dx + dy * dy) + 0.0001f; dx /= len; dy /= len;
                float w = Mathf.Sin(Ph[i] * 0.37f + i) * 0.5f; if (Run && bd > RunCloseSq) w += Mathf.Sin(i * 2.3f) * 0.45f; float ax = dx - dy * w, ay = dy + dx * w;   // (Run: each bug has its own approach angle, so the swarm fans across the whole corridor instead of queueing in one line) if (!any) { ax = ay = 0f; }       // a crawling wobble toward you
                float sp = Speed * (0.8f + 0.4f * Mathf.Sin(i * 1.7f));
                if (Run && Holding < 0) sp = (bd > RunCloseSq ? RunChase * tsp : RunCreep) * (0.92f + 0.16f * Mathf.Sin(i * 1.7f));   // Yan: ~120% of the player's own speed until it is 4 tiles away, then a slow creep (the torch keeps it off)
                for (int f = 0; f < fl.Count; f++)
                {
                    var c = fl[f]; float fx = bx - c.X, fy = by - c.Y, fd = Mathf.Sqrt(fx * fx + fy * fy) + 0.0001f; if (fd > FlameRange + 1.5f) continue;
                    float cos = (fx * c.DX + fy * c.DY) / fd;
                    if (cos > ScareCos) { ax = fx / fd; ay = fy / fd; sp *= 1.6f; if (cos > FlameCos && fd <= FlameRange && Fire[i] <= 0f) Fire[i] = 0.5f; }   // the wide cone scares them, the middle burns them
                }
                for (int q = 0; q < FirePools.All.Count; q++)
                {
                    var pl2 = FirePools.All[q]; float fx = bx - pl2.X, fy = by - pl2.Y, fd = Mathf.Sqrt(fx * fx + fy * fy) + 0.0001f; if (fd > FirePools.Radius + 1f) continue;
                    ax = fx / fd; ay = fy / fd; sp *= 1.4f; if (fd <= FirePools.Radius && Fire[i] <= 0f) Fire[i] = 0.5f;           // a pool scares them off its rim and burns what is in it
                }
                if (VX[i] > 0.6f) Right[i] = true; else if (VX[i] < -0.6f) Right[i] = false;
                if (VX[i] * VX[i] + VY[i] * VY[i] > 0.16f) { float ha = Mathf.Atan2(VY[i], VX[i]), dh = ha - Hd[i]; while (dh > 3.1416f) dh -= 6.2832f; while (dh < -3.1416f) dh += 6.2832f; Hd[i] += dh * Mathf.Min(1f, 14f * dt); }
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
            if (!i.Fire || p.EquippedWeaponKey != "MorgueTorch") return false;
            if (!Fuel.ContainsKey(p)) { if (Net.Client) return false; EnsureOn(p); Give(p); }   // 2026-12-21 (Yan: the torch fired shotgun shells outside the run): a torch from the armory / a shop / a drop has no tank yet; the first trigger pull fills it and keeps the swarm sim on (no bugs) so cones, scorch and the snapshot work anywhere
            var f = Fuel[p];   // 2026-12-18 (Yan: "my knife was throwing fire"): only the torch in hand breathes fire; any other weapon fires as itself
            if (f <= 0f || i.Mouse == null) { if (f <= 0f && !_empty) { _empty = true; GameLog.Write("The flamethrower sputters: out of fuel."); } return true; }
            Fuel[p] = f - (Hive.Active ? Hive.FuelPerSec : FuelPerSec) * dt; var (px, py) = Ballistics.Pos(p); var m = i.Mouse.Value; float dx = m.x - px, dy = m.y - py, l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 0.01f) return true; dx /= l; dy /= l;
            float now = Time.time; _cone.TryGetValue(p, out var last);
            if (now - last >= 0.05f) { _cone[p] = now; Flames.Add(new Flame { X = px, Y = py, DX = dx, DY = dy, T = now }); }   // (a cone every 1/20 s per player, each lives 0.15 s: no allocation, a few cones)
            if (now - _fx > 0.1f) { _fx = now; Sfx.Play("flame_burst", null, 0.7f, 0.08f); }   // (2026-12-18: the jet is drawn from the cones by CombatFxView.DrawJet, no stamped strip any more)
            return true;
        }
        // 2026-12-22 (boss review: an empty tank in the shut hive could not be won): a tank under Reserve fills back to it while the trigger is up. Reserve = a little more than the 20 fuel one hatchery costs (which gives 40 back).
        public const float Reserve = 25f, ReservePerSec = 2f;
        public static void FillReserve(Player p, float now, float dt)
        {
            if (!Fuel.TryGetValue(p, out var f) || f >= Reserve || _cone.TryGetValue(p, out var last) && now - last < 1f) return;
            Fuel[p] = Mathf.Min(Reserve, Mathf.Max(0f, f) + ReservePerSec * dt); if (Fuel[p] >= Reserve) _empty = false;
        }
        /// <summary>The one torch must stay in play: when its carrier is dead for good or gone, the nearest player still standing takes it up, with what was left in the tank.</summary>
        public static void PassTorch()
        {
            Player lost = null; foreach (var kv in Fuel) { if (kv.Key.IsAlive() && Player.All.Contains(kv.Key)) return; lost = kv.Key; }
            if (lost == null) return; Player best = null; int bd = int.MaxValue;
            for (int k = 0; k < Player.All.Count; k++) { var q = Player.All[k]; if (!q.IsAlive() || Body.Down(q)) continue; int d = CombatantUtil.Distance(q, lost); if (d < bd) { bd = d; best = q; } }
            if (best == null) return; float left = Fuel[lost]; Fuel.Remove(lost); GiveTorch(best); Fuel[best] = left; GameLog.Event("The torch is picked up off the tiles. It is still lit.");
        }
        /// <summary>The flame's machinery on with no bugs (Target 0): Tick, Scorch and the snapshot only run while On.</summary>
        public static void EnsureOn(Player p) { if (On) return; var (x, y) = Ballistics.Pos(p); StartHost(x, y, 1); Quiet(); }
        public static void Give(Player p) { Fuel[p] = FuelMax; _empty = false; }
    }
}
