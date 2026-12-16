// 2026-12-16 (Yan's brief): the Choir as an ORDINARY mutant: a slow, tanky knot of dead miners in the Tier 2-3 tunnels (behaviour "berserk", its grab is MutantAttack's "grab" clip). The retired boss
// (SingerBoss.cs, the Gallery Choir) is a different name and untouched.
// It is a CALLER: when it has noticed a player it stands and sings for SongSeconds, with the human caller's radio ring filling over its head (TacticalGridView); if the song ends, every unaware mutant
// within CallTiles comes to where the singer's target stands (Noise.Song). Killing it, or the target breaking line of sight, ends the song. It does not split on death.
// Host-side; a joined player's mirror gets the song's age through NetWorld (the pose slot the Gaunt uses: NetPose / Mirror), so the ring fills on their screen too.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class ChoirSong
    {
        public const string Name = "Choir";
        public const float SongSeconds = 4f, Again = 25f, BrokenWait = 6f; public const int CallTiles = 20, SingFrom = 14;
        class S { public float SingAt = -1f, NextSong, DeadAt = -1f; }
        static readonly Dictionary<Mutant, S> States = new Dictionary<Mutant, S>();
        static S Of(Mutant m) { if (!States.TryGetValue(m, out var s)) States[m] = s = new S(); return s; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() => States.Clear();

        public static bool Is(ICombatant u) => u is Mutant m && !(u is HumanEnemy) && m.Db?.Name == Name;
        public static bool Singing(Mutant m) => Is(m) && m.IsAlive() && States.TryGetValue(m, out var s) && s.SingAt >= 0f;
        /// <summary>0..1 of the song sung (the ring's fill).</summary>
        public static float Progress(Mutant m) => States.TryGetValue(m, out var s) && s.SingAt >= 0f ? Mathf.Clamp01((Time.time - s.SingAt) / SongSeconds) : 0f;

        /// <summary>Its frame in a fight (RtAi.TickMutant, before it walks or strikes); true = it is singing and stands still.</summary>
        public static bool Tick(Mutant m, Player p)
        {
            if (!Is(m)) return false;
            var s = Of(m); float now = Time.time;
            if (!m.IsAlive()) { s.SingAt = -1f; return false; }
            var grid = GameServices.RequireGrid();
            bool sees = p != null && p.IsAlive() && grid != null && grid.CheckLineOfSight(m.X, m.Y, p.X, p.Y);
            if (s.SingAt >= 0f)
            {
                if (!sees) { s.SingAt = -1f; s.NextSong = now + BrokenWait; GameLog.Write($"The {Name}'s song breaks off."); return false; }
                if (now - s.SingAt < SongSeconds) return true;
                s.SingAt = -1f; s.NextSong = now + Again;
                int n = Noise.Song(m.X, m.Y, CallTiles, p);
                GameLog.Write(n > 0 ? $"[ALERT] The {Name}'s song carries down the tunnels. Something answers." : $"The {Name}'s song echoes down the tunnels. Nothing answers.");
                return false;
            }
            if (!m.IsAggroed || !sees || now < s.NextSong || CombatantUtil.Distance(m, p) > SingFrom || CombatantUtil.IsAdjacent(m, p)) return false;   // (right next to you it fights instead)
            s.SingAt = now; GameLog.Write($"The {Name} begins to sing - every mouth at once.");
            return true;
        }

        // ---- the pictures (ArtSource/choir_build.py, from the boss's own clips): the song is the boss "note" (every mouth opens), its open frames looped; the death clip ----
        static readonly Vector2 Pivot = new Vector2(0.5f, 16f / 62f);
        static readonly float[] NoteMs = { 110, 140, 170, 200, 80, 126, 133, 140, 146, 153, 160, 166, 173 }, DeathMs = { 124, 128, 132, 137, 141, 145, 150, 154, 158, 162, 167, 171, 175 };
        static int At(float[] ms, float t) { float acc = 0f; for (int i = 0; i < ms.Length; i++) { acc += ms[i] / 1000f; if (t < acc) return i; } return -1; }
        public static Sprite Frame(Mutant m)
        {
            if (!Singing(m)) return null;
            var cells = UnitSprites.HDFx("choir_sing", 13, Pivot); if (cells == null) return null;
            float t = Time.time - States[m].SingAt; int i = At(NoteMs, t);
            return cells[i >= 0 ? i : 5 + (int)((t * 1000f) / 140f) % 7];                // past the clip: loop the mouths-open frames 5-11
        }
        public static Sprite DeathFrame(Mutant m)
        {
            if (!Is(m) || m.IsAlive()) return null;
            var cells = UnitSprites.HDFx("choir_death", 13, Pivot); if (cells == null) return null;
            var s = Of(m); if (s.DeadAt < 0f) s.DeadAt = Time.time;
            int i = At(DeathMs, Time.time - s.DeadAt); return cells[i >= 0 ? i : 12];
        }

        // ---- co-op: code 1 = singing, and how long ago it began in 1/20 s (NetWorld's pose slot) ----
        public static (byte code, byte t20) NetPose(Mutant m) => Singing(m) ? ((byte)1, (byte)Mathf.Clamp(Mathf.RoundToInt((Time.time - States[m].SingAt) * 20f), 0, 255)) : ((byte)0, (byte)0);
        public static void Mirror(Mutant m, int code, float age)
        {
            if (!Is(m)) return;
            var s = Of(m);
            if (code == 0) { s.SingAt = -1f; return; }
            float at = Time.time - age; if (s.SingAt < 0f || System.Math.Abs(s.SingAt - at) > 0.15f) s.SingAt = at;   // (code 0 = the snapshot no longer names it: the ring goes)
        }
    }
}
