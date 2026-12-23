// Pause stutter hunt (2026-12-23): on a big and a small map, pause and unpause the way PlayerController does (Rt.Paused + Time.timeScale) 6 times, wall time of every frame logged.
using System;
using System.Collections;
using System.Diagnostics;
using System.Text;
using GameCore;
using UnityEngine;

public static partial class AutoCheck
{
    static IEnumerator PauseTest()
    {
        for (int r = 0; r < 3; r++) { var sw = Stopwatch.StartNew(); int n = SaveSystem.Slots().Count; Prof.Add($"SaveSystem.Slots() #{r + 1}: {sw.Elapsed.TotalMilliseconds:F0} ms, {n} saves"); yield return null; }
        foreach (var z in new[] { "bonfire_village", "hospital_morgue" })
        {
            _case = "pause " + z; Go(z); yield return Idle(30); yield return Frames(120);
            var sb = new StringBuilder($"pause test on {z} (map {TerrainMap.ZoneId}, HUD mode {GameState.Current.Mode}, Rt.On {Rt.On}): ");
            for (int i = 1; i <= 6; i++)
            {
                Keep(); var w = Stopwatch.StartNew(); double worstP = 0, worstU = 0, last = 0;
                Rt.Paused = true; Time.timeScale = 0f;
                for (int f = 0; f < 90; f++) { yield return null; double t = w.Elapsed.TotalMilliseconds; if (t - last > worstP) worstP = t - last; last = t; }
                Rt.Paused = false; Time.timeScale = Rt.SlowMo ? Rt.SlowScale : 1f; w.Restart(); last = 0;
                for (int f = 0; f < 120; f++) { yield return null; double t = w.Elapsed.TotalMilliseconds; if (t - last > worstU) worstU = t - last; last = t; }
                sb.Append($"[#{i} worst frame while paused {worstP:F0} ms, after resume {worstU:F0} ms] ");
                if (worstP >= HitchMs) Hitches.Add($"pause {z} #{i}: a frame took {worstP:F0} ms while paused");
                if (worstU >= HitchMs) Hitches.Add($"pause {z} #{i}: a frame took {worstU:F0} ms after resume");
            }
            Prof.Add(sb.ToString());
        }
    }
}
