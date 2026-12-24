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

        /// <summary>Steady glows rebuilt every frame by the views from state the client already has (hazards, heart strands, shield poles, lit lamps): the rig draws them after All.
        /// Rebuilt, not added once: a client's hazards are new objects every snapshot (NetWorld.ApplyHazards), so there is no identity to "add once" to. Empty when the lights are off (Low).</summary>
        public static readonly List<L> Frame = new List<L>();
        public const int FrameMax = 6, HazardMax = 3;
        /// <summary>Lights that are part of the place (GauntGlow), rebuilt every frame like Frame but with their own pool in the rig, so they never push out a hazard's glow.</summary>
        public static readonly List<L> Scene = new List<L>();
        public const int SceneMax = 14;
        public static void SceneGlow(float x, float y, float r, float intensity, float cr, float cg, float cb)
        {
            if (!Lighting2D.On || Scene.Count >= SceneMax) return;
            Scene.Add(new L { X = x, Y = y, R = r, I = intensity, Cr = cr, Cg = cg, Cb = cb, From = float.MinValue, Until = float.MaxValue });
        }
        public static void Glow(float x, float y, float r, float intensity, float cr, float cg, float cb, float flicker = 0f)
        {
            if (!Lighting2D.On || Frame.Count >= FrameMax || intensity <= 0f) return;
            Frame.Add(new L { X = x, Y = y, R = r, I = intensity, Cr = cr, Cg = cg, Cb = cb, From = float.MinValue, Until = float.MaxValue, Flicker = flicker });
        }
        /// <summary>One glow per hazard centre for the brightest few: danger first (full), then late telegraphs (faint, growing). Positions in view-world units (x, -y).</summary>
        public static void FromHazards(List<Hazard> all, float now, System.Func<string, UnityEngine.Color> tint)
        {
            if (!Lighting2D.On) return; int n = 0;
            for (int pass = 0; pass < 2 && n < HazardMax; pass++)
                for (int i = 0; i < all.Count && n < HazardMax; i++)
                {
                    var h = all[i]; string st = h.StateAt(now); float k;
                    if (h.Shape == HazardShape.Ring) continue;      // a ring's centre is the safe hole: a light there paints it as danger
                    if (pass == 0) { if (st != "danger") continue; k = 1f; }
                    else { if (st != "telegraph") continue; float u = (now - h.Born) / UnityEngine.Mathf.Max(0.05f, h.TautAt - h.Born); if (u < 0.5f) continue; k = 0.35f * u; }
                    float cx = h.Ax, cy = h.Ay, r;
                    if (h.Shape == HazardShape.Line) { cx = (h.Ax + h.Bx) * 0.5f; cy = (h.Ay + h.By) * 0.5f; r = 0.5f * UnityEngine.Mathf.Sqrt((h.Bx - h.Ax) * (h.Bx - h.Ax) + (h.By - h.Ay) * (h.By - h.Ay)); }
                    else if (h.Shape == HazardShape.Cone) { float a = h.Angle * UnityEngine.Mathf.Deg2Rad; cx += UnityEngine.Mathf.Cos(a) * h.R * 0.5f; cy += UnityEngine.Mathf.Sin(a) * h.R * 0.5f; r = h.R * 0.6f; }
                    else r = h.R + 1f;
                    var c = tint(h.Tint); Glow(cx, -cy, UnityEngine.Mathf.Clamp(r, 2f, 4f), k, c.r, c.g, c.b, 0.25f); n++;
                }
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { All.Clear(); Frame.Clear(); Scene.Clear(); }
    }
}
