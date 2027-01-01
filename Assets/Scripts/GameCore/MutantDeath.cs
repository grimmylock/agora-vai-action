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

        // The Blind Maw's fall is done in code (Yan, 2026-12-02: "do the code version, no credits"): its stand sprite jolts and tips back for FallSeconds, then a drawn corpse
        // (Sprites/Mutants/anim/blind_maw_corpse.bytes, Yan's Gemini pose, 60x37 on the stand sprite's canvas) takes over and stays. TacticalGridView turns the marker by Tilt.
        public const float FallSeconds = 0.28f;
        /// <summary>The tip (degrees, toward the way it falls) `t` seconds after it died: a quick snap back, then it is thrown off its feet; 0 once the corpse is drawn (pure, for the tests).</summary>
        public static float TiltAt(float t)
        {
            if (t < 0f || t >= FallSeconds) return 0f;
            if (t < 0.10f) return 8f * Mathf.Clamp01(t / 0.05f);
            return Mathf.Lerp(8f, 32f, (t - 0.10f) / (FallSeconds - 0.10f));
        }
        // A drawn fall (Pixel Lab, stand sprite -> Yan's corpse pose; Yan, 2026-12-02: "add the in-between fall animation for the Blind Maw"): Sprites/Mutants/anim/<key>_fall.bytes, FallMs per cell, the
        // last cell (the corpse itself) is held. It replaces the code tip below for that mutant.
        static readonly System.Collections.Generic.Dictionary<string, int[]> FallClips = new System.Collections.Generic.Dictionary<string, int[]>
        {
            ["Blind Maw"] = new[] { 42, 36, 36, 36, 42, 42, 48, 48, 48, 48, 54, 900 },
            ["Dread Prowler"] = new[] { 60, 80, 90, 900 },    // 2026-12-06 (Yan sent a dead pose for each): ArtSource/make_prowler_death_pair.py
            ["Veil Prowler"] = new[] { 60, 80, 90, 900 },
            ["Blight Brute"] = new[] { 70, 90, 110, 1200 },   // 2026-12-06 (Yan sent a dead pose): ArtSource/make_brute_death.py
            ["Pallid Prowler"] = new[] { 60, 80, 90, 900 },   // 2026-12-06 (Yan: standing -> falling -> falling -> dead on its side; then his own dead pose, "try a code made one"): ArtSource/make_prowler_death_yan.py
        };
        public static int FallClipCell(string name, float secondsSinceDeath)
        {
            if (name == null || !FallClips.TryGetValue(name, out var ms)) return -1;
            float t = secondsSinceDeath * 1000f, acc = 0f;
            for (int i = 0; i < ms.Length - 1; i++) { acc += ms[i]; if (t < acc) return i; }
            return ms.Length - 1;
        }
        public static int FallClipMs(string name) { if (name == null || !FallClips.TryGetValue(name, out var ms)) return 0; int s = 0; for (int i = 0; i < ms.Length - 1; i++) s += ms[i]; return s; }
        static Sprite[] FallStrip(string name) => name != null && FallClips.TryGetValue(name, out var ms) ? UnitSprites.GauntAnim(name, "fall", ms.Length) : null;

        static Sprite Corpse(string name) { var f = name == null ? null : UnitSprites.GauntAnim(name, "corpse", 1); return f != null && f.Length > 0 ? f[0] : null; }
        static bool Eligible(Mutant m, string name) => m != null && name != null && !Gaunt.Is(m) && !Growths.Is(m) && !BrainBoss.Is(m) && !BossFrame.Is(m) && !WeaverBoss.Is(m) && !(m is HumanEnemy) && !CoopScale.IsBoss(m);

        /// <summary>Seconds since death (a corpse first seen lying counts as long dead), or -1 while alive.</summary>
        static float Age(Mutant m)
        {
            var s = Table.GetOrCreateValue(m);
            if (m.IsAlive()) { s.Alive = true; s.DiedAt = -1f; return -1f; }
            if (s.DiedAt < 0f) s.DiedAt = s.Alive ? Time.time : Time.time - 10f;
            return Time.time - s.DiedAt;
        }

        /// <summary>How far the picture is turned while it falls (0 when it has no code fall or is not falling).</summary>
        public static float Tilt(Mutant m, string name)
        {
            if (!Eligible(m, name) || Corpse(name) == null || FallStrip(name) != null) return 0f;
            float a = Age(m); return a < 0f ? 0f : TiltAt(a);
        }

        /// <summary>The fall picture for this dead mutant, or null (the stand-still sprite: no strip, or the jolt of a code fall).</summary>
        public static Sprite Frame(Mutant m, string name)
        {
            if (!Eligible(m, name)) return null;
            var fall = FallStrip(name);
            if (fall != null) { float a1 = Age(m); return a1 < 0f ? null : fall[FallClipCell(name, a1)]; }
            var corpse = Corpse(name);
            if (corpse != null) { float a0 = Age(m); return a0 >= FallSeconds ? corpse : null; }
            var frames = UnitSprites.GauntAnim(name, "death", Cells); if (frames == null) return null;
            var s = Table.GetOrCreateValue(m);
            if (m.IsAlive()) { s.Alive = true; s.DiedAt = -1f; return null; }
            if (s.DiedAt < 0f) s.DiedAt = s.Alive ? Time.time : Time.time - TotalMs / 1000f;     // seen alive then dead: play it; first seen dead: already lying
            return frames[CellAt(Time.time - s.DiedAt)];
        }
    }
}
