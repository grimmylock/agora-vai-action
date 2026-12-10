// Short-lived effect lights (Yan's visual polish brief, 2026-12-10: "the Elder's acid should light the room"). The effect code adds them; the Unity rig
// (Unity2D/Light2DRig.FxPoints) turns the live ones into pooled URP point lights, capped by Lighting2D.Quality (none on Low: the rig does not run).
// Plain C# so the harness compiles it. Positions are view-world units (CombatFxView's: x, -y in tiles). Nothing here travels on the wire:
// a client makes the same lights from the px FxEvents it already receives (NetWorld.TapFx -> CombatFxView.PxAimed).
using System.Collections.Generic;

namespace GameCore
{
    public static class FxLights
    {
        public struct L
        {
            public float X, Y, R, I, From, Until, Flicker; public float Cr, Cg, Cb;
            public bool Fade;                        // intensity falls to 0 over its life (a flare)
            public UnityEngine.Transform Follow;     // when set and alive, the light sits on it (a flying blob)
        }
        public static readonly List<L> All = new List<L>();
        const int Max = 32;

        /// <summary>A light at (x, y) of radius r tiles, live from `from` to `until` (Time.time).</summary>
        public static void Add(float x, float y, float r, float intensity, float cr, float cg, float cb, float from, float until, float flicker = 0f, bool fade = false, UnityEngine.Transform follow = null)
        {
            Prune(UnityEngine.Time.time);
            if (All.Count >= Max) All.RemoveAt(0);   // shortcut: the oldest goes first when 32 are live; a priority would only matter with several bosses at once
            All.Add(new L { X = x, Y = y, R = r, I = intensity, Cr = cr, Cg = cg, Cb = cb, From = from, Until = until, Flicker = flicker, Fade = fade, Follow = follow });
        }
        public static void Prune(float now) { for (int i = All.Count - 1; i >= 0; i--) if (All[i].Until < now) All.RemoveAt(i); }

        /// <summary>The intensity at `now` (0 when not yet on or over).</summary>
        public static float At(in L l, float now)
        {
            if (now < l.From || now > l.Until) return 0f;
            return l.Fade ? l.I * (l.Until - now) / UnityEngine.Mathf.Max(0.01f, l.Until - l.From) : l.I;
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => All.Clear();
    }
}
