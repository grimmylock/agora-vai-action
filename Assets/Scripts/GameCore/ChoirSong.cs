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
        class S { public float SingAt = -1f, NextSong; }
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
