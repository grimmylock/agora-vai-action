// 2026-12-02 (Yan: "create a death animation for the mutants that still do not have one, excluding bosses"): the fall of the HD mutants that had none (Blight Brute, Blind Maw, the three Prowlers, the Ward trio).
// An 8-cell strip Sprites/Mutants/anim/<key>_death.bytes made by ArtSource/make_mutant_deaths.py (the sprite only turned whole, never redrawn); the Gaunts keep Gaunt.DeathFrame, bosses their own clips.
// A corpse that was already dead when it first came into view (never seen alive) shows the last cell at once, so loading a map does not replay every fall.
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameCore
{
    public static class MutantDeath
    {
        public const int Cells = 8;
        /// <summary>Milliseconds each cell stays up (the last one is held); the same for every mutant, see make_mutant_deaths.py.</summary>
        public static readonly int[] Ms = { 80, 80, 80, 80, 80, 80, 80, 500 };
        public static int TotalMs { get { int t = 0; foreach (var m in Ms) t += m; return t; } }

        class Seen { public bool Alive; public float DiedAt = -1f; }
        static readonly ConditionalWeakTable<Mutant, Seen> Table = new ConditionalWeakTable<Mutant, Seen>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { }

        /// <summary>Called every frame a mutant is drawn alive.</summary>
        public static void Mark(Mutant m) { if (m != null) { var s = Table.GetOrCreateValue(m); s.Alive = true; s.DiedAt = -1f; } }

        /// <summary>The cell for `secondsSinceDeath` (pure, for the tests).</summary>
        public static int CellAt(float secondsSinceDeath)
        {
            float t = secondsSinceDeath * 1000f, acc = 0f;
            for (int i = 0; i < Cells - 1; i++) { acc += Ms[i]; if (t < acc) return i; }
            return Cells - 1;
        }

        /// <summary>The fall picture for this dead mutant, or null (no strip: the old darkened stand-still sprite).</summary>
        public static Sprite Frame(Mutant m, string name)
        {
            if (m == null || name == null || Gaunt.Is(m) || BrainBoss.Is(m) || m is HumanEnemy) return null;
            var frames = UnitSprites.GauntAnim(name, "death", Cells); if (frames == null) return null;
            var s = Table.GetOrCreateValue(m);
            if (m.IsAlive()) { s.Alive = true; s.DiedAt = -1f; return null; }
            if (s.DiedAt < 0f) s.DiedAt = s.Alive ? Time.time : Time.time - TotalMs / 1000f;     // seen alive then dead: play it; first seen dead: already lying
            return frames[CellAt(Time.time - s.DiedAt)];
        }
    }
}
