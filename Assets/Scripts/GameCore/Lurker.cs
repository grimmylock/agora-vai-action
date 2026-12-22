// 2026-12-16 (Yan's brief): the Ferryman as an ORDINARY mutant, behaviour "lurk" (the old "ambush" idea, in water). The retired boss (FerrymanBoss.cs, "The Ferryman") is a different name and untouched.
// - It lives only in water and never leaves it (TacticalGridSystem.AttemptMove asks Barred). Placed by DungeonLairs, solo or in pairs, never spawned near you.
// - Under water only its lantern shows (a small glow in Vision.Glows). It cannot be hurt there: a round that finds it is a LANTERN hit (Gunplay's deflect branch asks LanternHit) - it surfaces blind for
//   BlindSeconds and is easy to hit; anything else that hurt it under water (a blade, a blast) is undone and counts the same.
// - Its one attack: it swims under you, a short tell (the old white glint), it rises, bites, and if the bite lands it drags you DragTiles toward the deeper water and knocks you down; then it sinks and swims off.
// Host-side; a joined player's mirror gets the phase and its age through NetWorld (the pose slot the Gaunt uses: NetPose / Mirror) and draws the same pictures (Frame).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Lurker
    {
        public const string Name = "Ferryman";
        // The pictures are the boss's own Pixel Lab clips cut at the water line (ArtSource/ferryman_lurk_build.py, ferryman_anims.json): the bite clip's wind-up is the bite's, played at 0.7 x.
        public const float TellSeconds = 0.6f, RiseSeconds = 0.3f, SinkSeconds = 0.3f, BlindSeconds = 3f, BiteEvery = 3.5f, SwimStep = 0.38f, DragTiles = 2f, BiteSpeed = 0.7f;
        static readonly float[] BiteMs = { 110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168 }, HurtMs = { 126, 132, 138, 144, 150, 156, 162, 168, 174 }, DeathMs = { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 };
        public const int BiteContact = 8;                                                       // the bite clip's frame where the jaws close
        public static readonly float BiteSeconds = Sum(BiteMs, 0, BiteContact) * BiteSpeed / 1000f, DragSeconds = Sum(BiteMs, BiteContact, BiteMs.Length) * BiteSpeed / 1000f;
        static float Sum(float[] a, int from, int to) { float t = 0f; for (int i = from; i < to; i++) t += a[i]; return t; }
        /// <summary>The frame of a clip `t` seconds in (ms per frame scaled by `speed`); holds the last.</summary>
        static int At(float[] ms, float t, float speed) { float acc = 0f; for (int i = 0; i < ms.Length; i++) { acc += ms[i] * speed / 1000f; if (t < acc) return i; } return ms.Length - 1; }
        public enum Phase { Under, Tell, Rise, Bite, Drag, Sink, Blind }
        class S { public Phase Ph; public float At, NextBite, NextStep, DeadAt = -1f; public int Hp = -1, Dir = 1; public (int x, int y)? Goal; public bool Mirror; }   // Dir: +1 bites to the right, -1 to the left
        static readonly Dictionary<Mutant, S> States = new Dictionary<Mutant, S>();
        static S Of(Mutant m) { if (!States.TryGetValue(m, out var s)) States[m] = s = new S(); return s; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { States.Clear(); _mine.Clear(); }

        public static bool Is(ICombatant u) => u is Mutant m && !(u is HumanEnemy) && m.Db?.Name == Name;
        public static bool Water(int x, int y) => x >= 0 && y >= 0 && x < TerrainMap.Width && y < TerrainMap.Height && TerrainMap.GetTile(x, y).Ground == GroundType.Water && TerrainMap.CanEnterTile(x, y);
        /// <summary>It never steps out of the water (AttemptMove).</summary>
        public static bool Barred(ICombatant u, int x, int y) => Is(u) && !Water(x, y);
        public static Phase PhaseOf(Mutant m) => States.TryGetValue(m, out var s) ? s.Ph : Phase.Under;
        /// <summary>Under the surface: only the lantern shows and it cannot be hurt.</summary>
        public static bool Submerged(Mutant m) => Is(m) && m.IsAlive() && (PhaseOf(m) == Phase.Under || PhaseOf(m) == Phase.Tell);

        /// <summary>2026-12-16 (Yan: "ok, fix it"): the outline it is hit on is what is drawn (HitProfiles, ArtSource/make_hit_profiles.py): under water only the lantern; biting, the lunge with its head out in front.</summary>
        public static string HitKey(Mutant m) { if (!Is(m) || !m.IsAlive()) return null; var ph = PhaseOf(m); return ph == Phase.Under || ph == Phase.Tell ? "Ferryman|sub" : ph == Phase.Bite || ph == Phase.Drag ? "Ferryman|bite" : null; }
        /// <summary>From the rise to the sinking it faces the one it bites (UnitSprites.Flipped; the art faces right).</summary>
        public static bool FaceOverride(Mutant m, out bool left) { left = false; if (!Is(m) || !States.TryGetValue(m, out var s) || s.Ph == Phase.Under) return false; left = s.Dir < 0; return true; }
        /// <summary>Its jaws reach BiteFrom..BiteTo tiles out in front of its centre (body centres) (where the drawn head lunges to), BiteSide either side of that line; nothing behind it.</summary>
        public const float BiteFrom = 0.2f, BiteTo = 1.7f, BiteSide = 0.9f;   // (the lunge outline reaches 1.4 tiles out: a body a tile in front is in it, two tiles is not)
        public static bool InBite(Mutant m, Player p, int dir)
        {
            if (p == null) return false; var (mx, my) = Ballistics.Pos(m); var (px, py) = Ballistics.Pos(p); float fwd = (px - mx) * dir;
            return fwd >= BiteFrom && fwd <= BiteTo && Mathf.Abs(py - my) <= BiteSide;
        }
        static int DirTo(Mutant m, Player p) => Ballistics.Pos(p).x < Ballistics.Pos(m).x ? -1 : 1;

        /// <summary>Gunplay: a round found it. Under water that is a lantern hit (true: the round is spent, no damage) and it comes up blind.</summary>
        public static bool LanternHit(ICombatant u)
        {
            if (!(u is Mutant m) || !Submerged(m)) return false;
            Blind(m); return true;
        }
        static void Blind(Mutant m)
        {
            var s = Of(m); s.Ph = Phase.Blind; s.At = Time.time;
            GameLog.Write($"The {Name}'s lantern bursts with light - it thrashes up out of the water, blind!");
        }

        /// <summary>Its frame in a fight (RtAi.TickMutant); true = it handled the frame (the usual walk and strike do not run for it).</summary>
        public static bool Tick(Mutant m, Player p)
        {
            if (!Is(m)) return false;
            var s = Of(m); float now = Time.time;
            if (!m.IsAlive()) return true;
            if (s.Hp >= 0 && m.Hp < s.Hp && (s.Ph == Phase.Under || s.Ph == Phase.Tell)) { m.Hp = s.Hp; Blind(m); }   // a blade or a blast found it under water: undone, and up it comes
            s.Hp = m.Hp;
            float t = now - s.At;
            switch (s.Ph)
            {
                case Phase.Blind: if (t >= BlindSeconds) Set(s, Phase.Sink, now); return true;
                case Phase.Rise: if (t >= RiseSeconds) Set(s, Phase.Bite, now); return true;
                case Phase.Bite:
                    if (t < BiteSeconds) return true;
                    Set(s, Phase.Drag, now);
                    if (p != null && p.IsAlive() && !Body.Down(p) && InBite(m, p, s.Dir))
                    {
                        m.LastHit = false; m.NoParry = true; bool ir = m.IgnoreRange; m.IgnoreRange = true; m.Attack(p); m.IgnoreRange = ir; m.NoParry = false;   // (InBite already measured the reach)     // jaws from below: no parry, a dive still slips it (Mutant.Attack)
                        if (m.LastHit && p.IsAlive()) Drag(m, p);
                    }
                    return true;
                case Phase.Drag: if (t >= DragSeconds) Set(s, Phase.Sink, now); return true;
                case Phase.Sink:
                    if (t < SinkSeconds) return true;
                    Set(s, Phase.Under, now); s.NextBite = now + BiteEvery; s.Goal = Away(m, p); return true;
                case Phase.Tell:
                    if (t < TellSeconds) return true;
                    if (p != null && InBite(m, p, s.Dir)) Set(s, Phase.Rise, now);                      // still in front of its jaws: up
                    else Set(s, Phase.Under, now);                                                      // it stepped off: back under, keep hunting
                    return true;
            }
            // under water: swim toward the water tile next to the target, or away after a bite
            if (p == null || !p.IsAlive() || Body.Down(p)) return true;
            if (now >= s.NextBite && InBite(m, p, DirTo(m, p))) { s.Dir = DirTo(m, p); Set(s, Phase.Tell, now); var tell = CombatFx.Push("glint", m, null); tell.Now = true; return true; }
            if (now < s.NextStep) return true;
            s.NextStep = now + SwimStep;
            var goal = now < s.NextBite && s.Goal.HasValue ? s.Goal.Value : BiteSpot(m, p);
            Swim(m, goal.Item1, goal.Item2);
            return true;
        }
        static void Set(S s, Phase ph, float now) { s.Ph = ph; s.At = now; }

        /// <summary>One step along the water toward (tx, ty): the free water tile next to it that is closest (greedy).
        /// shortcut: greedy, can sit at the end of a cove when the way round is longer; a water-only A* if it shows up in play.</summary>
        static void Swim(Mutant m, int tx, int ty)
        {
            int bx = m.X, by = m.Y; float best = (m.X - tx) * (m.X - tx) + (m.Y - ty) * (m.Y - ty);
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int x = m.X + dx, y = m.Y + dy; if ((dx == 0 && dy == 0) || !Water(x, y) || TerrainMap.UnitAt(x, y, m) != null) continue;
                    float d = (x - tx) * (x - tx) + (y - ty) * (y - ty); if (d < best) { best = d; bx = x; by = y; }
                }
            if (bx != m.X || by != m.Y) { m.Facing = (bx - m.X, by - m.Y); m.X = bx; m.Y = by; }
        }

        /// <summary>Where it swims to bite: a water tile level with the target, one or two tiles to the side it comes from (the jaws reach forward, not up or down); the target's own tile if none.</summary>
        static (int x, int y) BiteSpot(Mutant m, Player p)
        {
            int near = m.X <= p.X ? -1 : 1;                                                    // the side it comes from first
            for (int i = 0; i < 2; i++) for (int k = 1; k <= 2; k++) for (int dy = 0; dy < 3; dy++) { int x = p.X + (i == 0 ? near : -near) * k, y = p.Y + (dy == 0 ? 0 : dy == 1 ? -1 : 1); if (Water(x, y)) return (x, y); }
            return (p.X, p.Y);
        }

        /// <summary>After a bite it swims 3-5 tiles off before it comes again.</summary>
        static (int x, int y)? Away(Mutant m, Player p)
        {
            if (p == null) return null;
            int sx = System.Math.Sign(m.X - p.X), sy = System.Math.Sign(m.Y - p.Y); if (sx == 0 && sy == 0) sx = 1;
            for (int k = 5; k >= 3; k--) for (int turn = 0; turn < 3; turn++)
                {
                    int ax = turn == 1 ? -sy : turn == 2 ? sy : sx, ay = turn == 1 ? sx : turn == 2 ? -sx : sy;
                    if (Water(m.X + ax * k, m.Y + ay * k)) return (m.X + ax * k, m.Y + ay * k);
                }
            return null;
        }

        /// <summary>How much water is round a tile (the deeper water is where more of it is).</summary>
        public static int Depth(int x, int y) { int n = 0; for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++) if (Water(x + dx, y + dy)) n++; return n; }

        /// <summary>The bite landed: the player is hauled DragTiles toward the deeper water (Rt.Shove: walls stop it) and knocked down for a moment.</summary>
        public static void Drag(Mutant m, Player p)
        {
            int bdx = 0, bdy = 0, best = -1;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int d = Depth(p.X + dx * 2, p.Y + dy * 2); if (d > best) { best = d; bdx = dx; bdy = dy; }
                }
            float len = Mathf.Sqrt(bdx * bdx + bdy * bdy); if (len < 0.01f) return;
            Rt.Shove(p, bdx / len * DragTiles, bdy / len * DragTiles, 0.4f); Rt.Knockdown(p, 0.6f);
            GameLog.Write($"The {Name} drags you toward the deep water!");
        }

        // ---- the pictures (the view, host and client alike): ArtSource/ferryman_lurk_build.py's strip, 46 cells of 95 x 54:
        //      sub 0 | rise 1-2 | idle 3-10 | bite 11-23 | hurt 24-32 | death 33-45 ----
        const int Cells = 46, Idle = 3, Bite = 11, Hurt = 24, Death = 33;
        static readonly Vector2 Pivot = new Vector2(0.5f, 16f / 54f);
        static Sprite[] Strip() => UnitSprites.HDFx("ferryman_lurk", Cells, Pivot);
        public static Sprite Frame(Mutant m)
        {
            if (!Is(m) || !m.IsAlive()) return null;
            var cells = Strip(); if (cells == null) return null;
            var s = Of(m); float t = Time.time - s.At;
            switch (s.Ph)
            {
                case Phase.Rise: { int k = (int)(t / RiseSeconds * 3f); return cells[k <= 0 ? 1 : k == 1 ? 2 : Idle]; }
                case Phase.Bite: return cells[Bite + At(BiteMs, t, BiteSpeed)];
                case Phase.Drag: return cells[Bite + At(BiteMs, t + BiteSeconds, BiteSpeed)];
                case Phase.Sink: { int k = (int)(t / SinkSeconds * 3f); return cells[k <= 0 ? Idle : k == 1 ? 2 : 1]; }
                case Phase.Blind: return t < Sum(HurtMs, 0, HurtMs.Length) / 1000f ? cells[Hurt + At(HurtMs, t, 1f)] : cells[Idle + (int)(t / 0.15f) % 8];
                default: return cells[0];
            }
        }
        /// <summary>Its death: the boss's death clip, sinking, then its lantern floats (the view; from when it was first drawn dead, host and client alike).</summary>
        public static Sprite DeathFrame(Mutant m)
        {
            if (!Is(m) || m.IsAlive()) return null;
            var cells = Strip(); if (cells == null) return null;
            var s = Of(m); if (s.DeadAt < 0f) s.DeadAt = Time.time;
            return cells[Death + At(DeathMs, Time.time - s.DeadAt, 1f)];
        }

        static readonly List<(float x, float y, float r, float k)> _mine = new List<(float, float, float, float)>();
        /// <summary>Its lantern lights the water round it (Vision.Glows; refilled every frame by the view, only its own entries).</summary>
        public static void Glows()
        {
            for (int i = 0; i < _mine.Count; i++) Vision.Glows.Remove(_mine[i]);
            _mine.Clear();
            for (int i = 0; i < EncounterState.Enemies.Count; i++)
            {
                var e = EncounterState.Enemies[i];
                if (!Is(e) || !e.IsAlive()) continue;
                var (ox, oy) = Rt.Offset(e); var g = (e.X + 0.5f + ox, e.Y + 0.5f + oy, 2.6f, 0.55f); _mine.Add(g); Vision.Glows.Add(g);
            }
        }

        // ---- co-op: the phase (code bits 0-3 = phase + 1, bit 4 = it faces left) and its age in 1/20 s, in the snapshot's pose slot (NetWorld) ----
        public static (byte code, byte t20) NetPose(Mutant m)
        {
            if (!Is(m) || !States.TryGetValue(m, out var s)) return (0, 0);
            return ((byte)((int)s.Ph + 1 | (s.Dir < 0 ? 16 : 0)), (byte)Mathf.Clamp(Mathf.RoundToInt((Time.time - s.At) * 20f), 0, 255));
        }
        public static void Mirror(Mutant m, int code, float age)
        {
            if (!Is(m) || code <= 0) return;
            var s = Of(m); s.Mirror = true; s.Dir = (code & 16) != 0 ? -1 : 1; var ph = (Phase)System.Math.Min((code & 15) - 1, (int)Phase.Blind);
            if (s.Ph != ph || System.Math.Abs((Time.time - s.At) - age) > 0.15f) s.At = Time.time - age;
            s.Ph = ph;
        }
    }
}
