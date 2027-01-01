// 2027-01-01 (Yan: "maybe one of them blocks a door completely and attacks with the little tentacles, maybe small tentacle-like mutant growths attack the player too"; his OK: "Build both"): what has grown out of the Specimen in Secret Lab Gamma. Rules only; the bodies are LiveGrowths.cs.
// NERVELING: lies in the growth on the floor from the middle of the lab on. Somebody comes near (or it is hurt): it tears loose, scuttles at them, crouches, leaps at the head. Side step, dive, parry or shoot it out of the air; if it lands it holds on, bites and covers the eyes until the parry key has been
//   tapped often enough (a friend beside you can pull too) or a friend has shot it off. Only one is ever on, or leaping at, the same player.
// NERVE KNOT: has grown over the Signal Room's only door. Four arms: one draws back, then lashes along the floor where you stood. Each arm can be shot off; enough hurt at once and it pulls shut for a moment. Dead it tears open down the middle and the door is free for good (a story flag), so nobody is ever stuck behind it.
// The host runs them. They are ordinary Mutants of MutantDatabase.Wards, so a friend's mirror carries their place and health; what they are doing rides in the two pose bytes, the knot's arms in Write (1 byte without a knot, 18 with).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Growths
    {
        public const string Small = "Nerveling", Big = "Nerve Knot", Zone = "secret_lab_gamma";
        public const int DoorX = 69, DoorY = 29, Presses = 7, Arms = 4;
        public const float Wakes = 3.6f, StirFor = 0.8f, Speed = 3.1f, LeapFrom = 2.7f, CrouchFor = 0.5f, AimLocks = 0.14f, LeapFor = 0.40f, LeapHigh = 1.05f, TumbleFor = 1.1f, Grip = 0.5f, BiteEvery = 0.85f, Reach = 3.3f, DrawFor = 0.75f, ArmLocks = 0.24f, WhipFor = 0.18f, BackFor = 0.8f, ArmHalf = 0.34f, FliesOff = 0.30f, Head = 0.30f;
        const int LandsFor = 8, BiteFor = 5, WhipsFor = 16, ArmHp = 480;
        public enum St : byte { Lies = 1, Stirs, Scuttles, Crouches, Leaps, Clings, Tumbles }
        public sealed class Nerve { public Mutant U; public St State = St.Lies; public float At, Fx, Fy, Tx, Ty, Long, NextStep, NextLeap, WakeAt = -1f, BiteAt, PressAt, Held; public bool Free, Struck; public Player On; public int Hp, Id = -1; }
        public enum Does : byte { Rests, Draws, Whips, Back, Gone }
        public struct Arm { public Does State; public float At, Dx, Dy; public int Hp; public bool Struck; }
        public static readonly List<Nerve> All = new List<Nerve>(16); public static Mutant Knot; public static readonly Arm[] Arm_ = new Arm[Arms]; public static float ShutAt = -9f;
        /// <summary>Where each arm comes out of the heap, from its middle (x east, y south).</summary>
        public static readonly float[] RootX = { -1.45f, -0.55f, 0.55f, 1.45f }, RootY = { -0.35f, -0.62f, -0.62f, -0.35f };
        /// <summary>Where they lie: on the patches of ArtSource/blender/rooms/growth.py, from the middle of the lab on, thicker towards him.</summary>
        static readonly (float x, float y)[] Spots = { (42.6f, 27.9f), (54.2f, 47.5f), (49.5f, 33.5f), (49.5f, 41.5f), (63.5f, 21.5f), (62.2f, 27.5f), (66.0f, 26.7f), (74.0f, 26.7f), (76.2f, 27.6f) };
        static string _zone; static int _knotHp; static float _hurt; static readonly float[] _next = new float[8]; public const float ShutFor = 1.3f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { All.Clear(); Knot = null; _zone = null; ShutAt = -9f; System.Array.Clear(Arm_, 0, Arms); }
        public static bool Is(ICombatant u) => u is Mutant m && (m.Name == Small || m.Name == Big);
        /// <summary>The door it has grown over cannot be walked into while it lives.</summary>
        public static bool Blocks(int x, int y) => Knot != null && y == DoorY && (x == DoorX || x == DoorX + 1) && Knot.IsAlive();
        static List<string> Flags => MacroState.Current.StoryFlags;
        static bool Mark(string f) { if (Flags.Contains(f)) return false; Flags.Add(f); return true; }

        public static void OnEnterZone(string zone)
        {
            Reset(); if (zone != Zone || !Rt.On || Net.Client) return; EncounterState.Enemies.RemoveAll(Is); Grow(Flags.Contains("growth:knot"));
            for (int i = 0; i < Spots.Length; i++) if (!Flags.Contains("growth:" + i)) { var (x, y) = TerrainMap.FindNearestEnterable(Mathf.FloorToInt(Spots[i].x), Mathf.FloorToInt(Spots[i].y)); Add(x, y, false).Id = i; }
        }
        public static Nerve Add(int x, int y, bool awake)
        {
            _zone = TerrainMap.ZoneId; var d = GameData.MutantDatabase.Wards[Small]; var m = new Mutant(Small, x, y, d); m.X = x; m.Y = y; Rt.SetOffset(m, 0f, 0f); EncounterState.Enemies.Add(m); var n = new Nerve { U = m, Hp = m.Hp, At = Time.time }; All.Add(n); Place(n, x + 0.5f, y + 0.5f); if (awake) Go(n, St.Stirs); return n;
        }
        /// <summary>The heap in the door; torn: already dead, as it lies there ever after.</summary>
        static void Grow(bool torn)
        {
            _zone = TerrainMap.ZoneId; var d = GameData.MutantDatabase.Wards[Big]; var m = new Mutant(Big, DoorX, DoorY - 1, d); m.X = DoorX; m.Y = DoorY - 1; EncounterState.Enemies.Add(m); Rt.SetOffset(m, 0.5f, -0.15f);          // over the door's frame, on the corridor's side of it
            Rt.SetSlide(m, 0f, 0f); if (torn) m.Hp = 0; Knot = m; _knotHp = m.Hp; _hurt = 0f; for (int i = 0; i < Arms; i++) Arm_[i] = new Arm { Hp = ArmHp, State = torn ? Does.Gone : Does.Rests };
        }

        static void Go(Nerve n, St s) { bool slept = n.State == St.Lies; n.State = s; n.At = Time.time; if (slept && s != St.Lies) { n.U.IsAggroed = true; EncounterState.InCombat = true; } }
        static void Place(Nerve n, float x, float y) { int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y); n.U.X = ix; n.U.Y = iy; Rt.SetOffset(n.U, x - ix - 0.5f, y - iy - 0.5f); Rt.SetSlide(n.U, 0f, 0f); }
        static bool Open(float x, float y) => TerrainMap.CanEnterTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y));
        static float Far(float ax, float ay, float bx, float by) => Mathf.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        static Player Nearest(float x, float y, out float far) { Player b = null; far = 1e9f; for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (p == null || !p.IsAlive() || Body.Down(p)) continue; var (px, py) = Ballistics.Pos(p); float d = Far(x, y, px, py); if (d < far) { far = d; b = p; } } return b; }
        /// <summary>Is one of them already on this player, or about to leap at them?</summary>
        static bool Taken(Player p) { for (int i = 0; i < All.Count; i++) if (All[i].On == p && All[i].U.IsAlive() && (All[i].State == St.Crouches || All[i].State == St.Leaps || All[i].State == St.Clings)) return true; return false; }

        /// <summary>Every frame (Rt.WorldTick); on a friend's machine it only forgets what is gone.</summary>
        public static void Tick(float dt)
        {
            if (_zone == null) return; if (_zone != TerrainMap.ZoneId) { Reset(); return; } for (int i = All.Count - 1; i >= 0; i--) if (!EncounterState.Enemies.Contains(All[i].U)) All.RemoveAt(i); if (Knot != null && !EncounterState.Enemies.Contains(Knot)) Knot = null; if (Net.Client) return;
            float now = Time.time; for (int i = 0; i < All.Count; i++) Nerves(All[i], now); if (Knot != null) Heap(now);
        }

        // ---- the small ones ----
        static void Nerves(Nerve n, float now)
        {
            var u = n.U; if (!u.IsAlive()) { if (n.Held >= 0f) { n.Held = -1f; n.On = null; if (n.Id >= 0) Mark("growth:" + n.Id); } return; }
            int lost = n.Hp - u.Hp; n.Hp = u.Hp; var (x, y) = Ballistics.Pos(u); var p = Nearest(x, y, out float d); float t = now - n.At; if (p == null) { if (n.State == St.Clings) Off(n, 0f, 0.6f); n.On = null; return; }
            switch (n.State)
            {
                case St.Lies:
                    if (lost > 0) { Go(n, St.Stirs); return; } if (n.WakeAt < 0f) { if (d < Wakes && GameServices.Grid.CheckLineOfSight(u.X, u.Y, p.X, p.Y)) { n.WakeAt = now; for (int i = 0, k = 1; i < All.Count; i++) { var o = All[i]; if (o == n || o.State != St.Lies || o.WakeAt >= 0f) continue; var (ox, oy) = Ballistics.Pos(o.U); if (Far(x, y, ox, oy) < 5f) o.WakeAt = now + 0.9f * k++; } } return; }          // the ones beside it come loose after it, one by one
                    if (now >= n.WakeAt) Go(n, St.Stirs); return;
                case St.Stirs: if (t >= StirFor) Scuttle(n, now, 0.2f); return;
                case St.Scuttles:
                    if (d < LeapFrom && now >= n.NextLeap && !Taken(p) && GameServices.Grid.CheckLineOfSight(u.X, u.Y, p.X, p.Y)) { if (n.Free) n.Free = false; var (cx, cy) = Rt.Centre(u); Place(n, cx, cy); n.On = p; Go(n, St.Crouches); return; }
                    if (Mathf.Repeat(now + n.Id * 0.37f, 1.0f) > 0.80f) return; if (d < 1.5f) return;          // it runs in bursts
                    if (Rt.WalkFreeTo(u, p, Speed, 1.4f)) { n.Free = true; return; } if (now >= n.NextStep) { if (n.Free) { n.Free = false; Rt.ReleaseSlide(u); } n.NextStep = now + 1f / Speed; u.ChaseToward(p.X, p.Y); } return;
                case St.Crouches:
                    if (n.On == null || !n.On.IsAlive() || Body.Down(n.On)) { Scuttle(n, now, 0.5f); return; } if (t < CrouchFor - AimLocks) { (n.Tx, n.Ty) = Ballistics.Pos(n.On); return; } if (t < CrouchFor) return;          // where you stood just before it goes: a step is enough
                    { float gx = n.Tx - x, gy = n.Ty - y, g = Mathf.Max(0.05f, Far(x, y, n.Tx, n.Ty)), go = Mathf.Clamp(g + 0.6f, 1.2f, 3.4f); n.Fx = x; n.Fy = y; n.Tx = x + gx / g * go; n.Ty = y + gy / g * go; n.Struck = false; Go(n, St.Leaps); return; }
                case St.Leaps:
                    {
                        float k = Mathf.Clamp01(t / LeapFor), nx = Mathf.Lerp(n.Fx, n.Tx, k), ny = Mathf.Lerp(n.Fy, n.Ty, k); if (!Open(nx, ny)) { Tumble(n); return; } Place(n, nx, ny);
                        for (int i = 0; i < Player.All.Count && !n.Struck && k > 0.15f; i++) { var q = Player.All[i]; if (q == null || !q.IsAlive() || Body.Down(q) || q != n.On && Taken(q)) continue; var (px, py) = Ballistics.Pos(q); if (Far(nx, ny, px, py) > Grip || Rt.Untouchable(q)) continue; n.Struck = true; if (Parry.Try(q, u) != Parry.Result.None) { Tumble(n); return; } Land(n, q, now); return; }
                        if (k >= 1f) Tumble(n); return;
                    }
                case St.Clings:
                    {
                        var q = n.On; if (q == null || !q.IsAlive() || Body.Down(q) || !Player.All.Contains(q)) { Off(n, 0f, 0.6f); return; } var (px, py) = Ballistics.Pos(q); Place(n, px, py); Rt.Of(q).SlowUntil = now + 0.15f; float ga = Rt.Of(q).GrabAt; if (ga > n.PressAt) { n.PressAt = ga; n.Held += 1f; }
                        for (int i = 0; i < Player.All.Count; i++) { var o = Player.All[i]; if (o == q || o == null || !o.IsAlive() || Body.Down(o) || Rt.Of(o).GrabAt < now - Time.deltaTime * 0.5f) continue; var (ox, oy) = Ballistics.Pos(o); if (Far(ox, oy, px, py) < 1.7f) n.Held += 2f; }          // a friend pulls
                        if (n.Held >= Presses || lost > 0) { Off(n, lost > 0 ? 0.9f : 1.5f, TumbleFor); return; } if (now >= n.BiteAt) { n.BiteAt = now + BiteEvery; EelArena.Hurt(q, BiteFor, "The nerveling bites", "Phys"); } return;
                    }
                case St.Tumbles: if (n.Long > 0f) { float k = Mathf.Clamp01(t / n.Long); Place(n, Mathf.Lerp(n.Fx, n.Tx, k), Mathf.Lerp(n.Fy, n.Ty, k)); if (k >= 1f) n.Long = 0f; } if (t >= TumbleFor) Scuttle(n, now, 1.0f); return;
            }
        }
        static void Scuttle(Nerve n, float now, float wait) { n.On = null; n.NextLeap = now + wait; n.NextStep = now; Rt.ReleaseSlide(n.U); Go(n, St.Scuttles); }
        static void Tumble(Nerve n) { n.On = null; n.Long = 0f; var (x, y) = Ballistics.Pos(n.U); if (!Open(x, y)) { var (fx, fy) = TerrainMap.FindNearestEnterable(n.U.X, n.U.Y); Place(n, fx + 0.5f, fy + 0.5f); } else if (!Open(x, y - 0.5f)) Place(n, x, Mathf.Floor(y) + 0.5f); Go(n, St.Tumbles);          // (not with its back up the wall)
        }
        static void Land(Nerve n, Player q, float now)
        {
            n.On = q; n.Held = 0f; n.PressAt = Rt.Of(q).GrabAt; n.BiteAt = now + BiteEvery; Go(n, St.Clings); EelArena.Hurt(q, LandsFor, "A nerveling lands on your face", "Phys"); Boss.HitStop(0.05f); GameLog.Event("It has you by the head. Mash the parry key!");
        }
        /// <summary>It comes off and is thrown `far` tiles behind whoever had it on, or wherever there is floor.</summary>
        static void Off(Nerve n, float far, float rolls)
        {
            n.On = null; var (x, y) = Ballistics.Pos(n.U); for (int k = 0; k < 8 && far > 0f; k++) { float a = Random.Range(0f, 6.2832f), nx = x + Mathf.Cos(a) * far, ny = y + Mathf.Sin(a) * far; if (!Open(nx, ny) || !Open(nx, ny - 0.5f) || !Open((x + nx) * 0.5f, (y + ny) * 0.5f)) continue; n.Fx = x; n.Fy = y; n.Tx = nx; n.Ty = ny; n.Long = FliesOff; break; } Go(n, St.Tumbles); n.At -= TumbleFor - rolls;
        }
        /// <summary>Has one of them got hold of this player (any machine), and how far have they got it off?</summary>
        public static bool HoldsNow(Player p, out float free)
        {
            free = 0f; if (_zone == null || p == null) return false; for (int i = 0; i < All.Count; i++) { var n = All[i]; if (n.State != St.Clings || !n.U.IsAlive()) continue; if (Net.Client) { var (px, py) = Ballistics.Pos(p); var (x, y) = Ballistics.Pos(n.U); if (Far(px, py, x, y) > 0.6f) continue; float ga = Rt.Of(p).GrabAt; if (ga > n.PressAt) { if (n.PressAt > 0f) n.Held += 1f; n.PressAt = ga; } } else if (n.On != p) continue; free = Mathf.Clamp01(n.Held / Presses); return true; } return false;
        }

        // ---- the heap in the door ----
        static void Heap(float now)
        {
            var (cx, cy) = Rt.Centre(Knot); if (!Knot.IsAlive()) { if (Mark("growth:knot")) { GameLog.Event("The knot tears open down the middle. Behind it, the Signal Room's door."); for (int i = 0; i < Arms; i++) if (Arm_[i].State != Does.Gone) { Arm_[i].State = Does.Gone; Arm_[i].At = now; } } return; }
            int lost = _knotHp - Knot.Hp; _knotHp = Knot.Hp; if (lost > 0) { int a = LiveGrowths.LastArm(now); if (a >= 0 && Arm_[a].State != Does.Gone) { Arm_[a].Hp -= lost; if (Arm_[a].Hp <= 0) { Arm_[a].State = Does.Gone; Arm_[a].At = now; } } _hurt += lost; if (_hurt > Knot.MaxHp * 0.16f) { _hurt = 0f; ShutAt = now; for (int i = 0; i < Arms; i++) if (Arm_[i].State == Does.Draws) { Arm_[i].State = Does.Back; Arm_[i].At = now; } } }
            bool any = false; for (int i = 0; i < Player.All.Count; i++)
            {
                var p = Player.All[i]; if (p == null || !p.IsAlive()) continue; var (px, py) = Ballistics.Pos(p); float dx = (px - cx) / 1.75f, dy = (py - cy) / 0.72f, d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 1f) { if (d < 0.01f) { dy = -1f; d = 1f; } float k = (1f - d) / d; Rt.MoveBy(p, dx * k * 1.75f, dy * k * 0.72f); }          // nobody stands in it
                if (Body.Down(p) || py > cy + 0.9f) continue; d = Far(px, py, cx, cy); if (d > Reach + 1.3f) continue; any = true; int slot = i % _next.Length; if (now < _next[slot] || now < ShutAt + ShutFor) continue; int best = -1; float bd = Reach; for (int a = 0; a < Arms; a++) { if (Arm_[a].State != Does.Rests) continue; float q = Far(px, py, cx + RootX[a], cy + RootY[a]); if (q < bd) { bd = q; best = a; } } if (best < 0) continue; _next[slot] = now + Random.Range(1.5f, 2.2f); Arm_[best].State = Does.Draws; Arm_[best].At = now; Aim(best, cx, cy, px, py);          // one arm a player: with friends it strikes at each of them
            }
            if (any && !Knot.IsAggroed) { Knot.IsAggroed = true; EncounterState.InCombat = true; }
            for (int a = 0; a < Arms; a++)
            {
                ref var m = ref Arm_[a]; float t = now - m.At; if (m.State == Does.Draws) { if (t < DrawFor - ArmLocks) { var p = Nearest(cx + RootX[a] + m.Dx * 2f, cy + RootY[a] + m.Dy * 2f, out float d); if (p != null && d < 2.2f) { var (px, py) = Ballistics.Pos(p); Aim(a, cx, cy, px, py); } } else if (t >= DrawFor) { m.State = Does.Whips; m.At = now; m.Struck = false; } }
                else if (m.State == Does.Whips) { if (t >= WhipFor * 0.6f && !m.Struck) { m.Struck = true; Lash(a, cx, cy, now); } if (t >= WhipFor) { m.State = Does.Back; m.At = now; } } else if (m.State == Does.Back && t >= BackFor) { m.State = Does.Rests; m.At = now; }
            }
        }
        static void Aim(int a, float cx, float cy, float px, float py) { float dx = px - cx - RootX[a], dy = py - cy - RootY[a], d = Mathf.Max(0.05f, Mathf.Sqrt(dx * dx + dy * dy)); Arm_[a].Dx = dx / d; Arm_[a].Dy = dy / d; }
        static void Lash(int a, float cx, float cy, float now)
        {
            var m = Arm_[a]; float rx = cx + RootX[a], ry = cy + RootY[a]; for (int i = 0; i < Player.All.Count; i++)
            {
                var p = Player.All[i]; if (p == null || !p.IsAlive() || Body.Down(p)) continue; var (px, py) = Ballistics.Pos(p); float k = Mathf.Clamp((px - rx) * m.Dx + (py - ry) * m.Dy, 0f, Reach); if (Far(px, py, rx + m.Dx * k, ry + m.Dy * k) > ArmHalf + Hazards.HalfFoot || Rt.Untouchable(p)) continue;
                if (Parry.Try(p, Knot) != Parry.Result.None) { _next[i % _next.Length] = now + 2.6f; continue; } EelArena.Hurt(p, WhipsFor, "A root lashes you", "Phys"); Rt.Shove(p, m.Dx * 0.9f, m.Dy * 0.9f, 0.25f);
            }
        }

        // ---- a friend's machine ----
        public static (byte code, byte t20) NetPose(Mutant m) { if (m == Knot) return (1, 0); for (int i = 0; i < All.Count; i++) if (All[i].U == m) return ((byte)All[i].State, (byte)Mathf.Clamp(Mathf.RoundToInt((Time.time - All[i].At) * 20f), 0, 255)); return (0, 0); }
        public static void Mirror(Mutant m, int code, float age)
        {
            _zone = TerrainMap.ZoneId; if (m.Name == Big) { Knot = m; return; } if (code == 0) return; Nerve n = null; for (int i = 0; i < All.Count && n == null; i++) if (All[i].U == m) n = All[i]; if (n == null) All.Add(n = new Nerve { U = m }); if (n.State != (St)code) { n.State = (St)code; n.At = Time.time - age; n.Held = 0f; n.PressAt = -1f; }
        }
        /// <summary>How many bytes of the packet the enemies must leave free for what NetPose and Write add.</summary>
        public static int NetReserve() => _zone == null ? 0 : 2 * All.Count + 20;          // (the one idle byte is in the packet's own slack)
        public static void Write(System.IO.BinaryWriter w)
        {
            bool on = Knot != null && Knot.IsAlive(); w.Write((byte)(!on ? 0 : Time.time < ShutAt + ShutFor ? 2 : 1)); if (!on) return; w.Write((byte)Mathf.Clamp(Mathf.RoundToInt((Time.time - ShutAt) * 50f), 0, 255)); for (int i = 0; i < Arms; i++) { var a = Arm_[i]; w.Write((byte)a.State); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt((Time.time - a.At) * 50f), 0, 255)); w.Write((sbyte)Mathf.RoundToInt(a.Dx * 100f)); w.Write((sbyte)Mathf.RoundToInt(a.Dy * 100f)); }
        }
        public sealed class In { public int Shut; public float ShutAge; public readonly Arm[] A = new Arm[Arms]; }
        public static In Read(System.IO.BinaryReader r) { var o = new In { Shut = r.ReadByte() }; if (o.Shut == 0) return o; o.ShutAge = r.ReadByte() / 50f; for (int i = 0; i < Arms; i++) { o.A[i].State = (Does)r.ReadByte(); o.A[i].At = r.ReadByte() / 50f; o.A[i].Dx = r.ReadSByte() / 100f; o.A[i].Dy = r.ReadSByte() / 100f; } return o; }
        public static void Apply(In o) { if (o == null || o.Shut == 0) { if (Knot != null && !Knot.IsAlive()) for (int i = 0; i < Arms; i++) if (Arm_[i].State != Does.Gone) { Arm_[i].State = Does.Gone; Arm_[i].At = Time.time; } return; } ShutAt = o.Shut == 2 ? Time.time - o.ShutAge : -9f; for (int i = 0; i < Arms; i++) { ref var a = ref Arm_[i]; var q = o.A[i]; if (a.State != q.State || q.At < 4f && Mathf.Abs(Time.time - a.At - q.At) > 0.15f) a.At = Time.time - q.At; a.State = q.State; a.Dx = q.Dx; a.Dy = q.Dy; } }
    }
}
