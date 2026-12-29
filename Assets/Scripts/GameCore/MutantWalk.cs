// 2026-11-11 (Yan: "the walking animation for those 2 are fine, put them in"): which frame of a mutant's walk strip to draw. A mutant walks on screen while Rt.Glide is sliding its body toward
// where its tile says it is, so the same rule serves NPCs and co-op mirrors (a client sees tile jumps from the snapshot and slides them the same way); no state is networked.
// Pallid and Veil Prowler have a strip (UnitSprites.HDWalk); everyone else keeps the stand-still sprite. Standing still, dead, or not in real time: the stand-still sprite.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class MutantWalk
    {
        /// <summary>Seconds a picture stays up (the animator's own speed: 8 pictures in 1.0 s). Tuning: the mutants cross the ground faster than these feet were drawn for (about 2.4 tiles a second), so the feet skate a little at any speed.</summary>
        public const float FrameSeconds = 0.125f;
        /// <summary>A mutant that stopped sliding less than this long ago still counts as walking: Glide ends a hair before the next tile step, which would otherwise flicker to the stand-still sprite.</summary>
        public const float HoldSeconds = 0.25f;
        /// <summary>Seconds a picture of the gallop stays up (8 pictures in 0.64 s: a canine at a run).</summary>
        public const float RunFrameSeconds = 0.08f;

        /// <summary>2026-12-06 (Yan: the PNG-strip mutants "almost never finish the full animation cycle so they jitter"): when the slide stops, the walk is not cut to the stand sprite mid-stride (the 8-picture cycle is 1 s, a pack's stop-and-go or a
        /// reached goal gave a fraction of it every time); it plays on to the end of the cycle it is in, at most this long past the hold, and a walk that starts again inside that window carries on instead of restarting at picture 0.</summary>
        public const float WindDownSeconds = 0.6f;

        /// <summary>Is the walk still showing at `now`? `start` = when this walk began, `lastSlide` = when the body last slid (0 = never): pure, for the tests.</summary>
        public static bool Active(float now, float start, float lastSlide, float cycle)
        {
            if (lastSlide <= 0f) return false;
            float since = now - lastSlide; if (since < HoldSeconds) return true;
            if (since >= HoldSeconds + WindDownSeconds || cycle <= 0f) return false;
            float stopAt = lastSlide + HoldSeconds, end = start + Mathf.Ceil((stopAt - start) / cycle - 0.0001f) * cycle;
            return now < end;
        }

        static readonly Dictionary<ICombatant, (float start, float lastSlide)> State = new Dictionary<ICombatant, (float, float)>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => State.Clear();

        /// <summary>The picture for this moment: 0..WalkFrames-1 counted from when the walk began; pure, for the tests.</summary>
        public static int FrameAt(float now, float start) => Mathf.Max(0, Mathf.FloorToInt((now - start) / FrameSeconds)) % UnitSprites.WalkFrames;

        /// <summary>The walk-strip frame to draw for this mutant now, or null (stand-still sprite).</summary>
        public static Sprite Frame(Mutant m, string name, float now)
        {
            if (!Rt.On || m == null || !m.IsAlive()) return null;
            var walk = UnitSprites.HDWalk(name);
            if (walk == null) return null;
            var run = m.IsAggroed ? UnitSprites.HDRun(name) : null;                // Yan, 2026-11-16: it RUNS once it has detected enemies (IsAggroed, which co-op mirrors get from the snapshot), WALKS while it has not
            var frames = run ?? walk; float fs = PictureSeconds(m, run != null);
            int i = Picture(m, now, fs, frames.Length); return i < 0 ? null : frames[i];
        }

        /// <summary>Seconds a picture stays up (the Gaunt's legs were drawn for its own ground speed). `runs`: it has a quicker gait for the hunt.</summary>
        public static float PictureSeconds(Mutant m, bool runs) => Gaunt.Is(m) ? (Gaunt.IsElder(m) ? (m.IsAggroed ? Gaunt.ElderRunFrameSeconds : Gaunt.ElderWalkFrameSeconds) : m.IsAggroed ? Gaunt.RunFrameSeconds : Gaunt.WalkFrameSeconds) : runs && m.IsAggroed ? RunFrameSeconds : FrameSeconds;
        /// <summary>Which of the `count` walk pictures is up now, `fs` seconds each, or -1 (standing).</summary>
        public static int Picture(Mutant m, float now, float fs, int count)
        {
            State.TryGetValue(m, out var st);
            float cycle = fs * count; bool walking = Active(now, st.start, st.lastSlide, cycle);
            if (Rt.Sliding(m))
            {
                if (!walking) st.start = now;                         // a new walk begins on its first picture
                st.lastSlide = now; walking = true;
            }
            State[m] = st;
            return walking ? Mathf.Max(0, Mathf.FloorToInt((now - st.start) / fs)) % count : -1;
        }
    }
}
