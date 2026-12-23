// 2026-12-23: Slots() speed-up check on a COPY of the save folder (env AUTOCHECK_SAVES = the copy's "saves" dir): time, same text as the old Apply, slot list, load three saves.
using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using GameCore;
using UnityEngine;

public static partial class AutoCheck
{
    static string OldApply(string json, (string Old, string New)[] key, (string Old, string New)[] ren)
    {
        foreach (var (o, n) in key) json = Regex.Replace(json, "(\"\\w*Key\"\\s*:\\s*\")" + Regex.Escape(o) + "\"", "${1}" + n + "\"");
        foreach (var (o, n) in ren) json = json.Replace("\"" + o + "\"", "\"" + n + "\"");
        return json;
    }

    static IEnumerator SavesTest()
    {
        var dir = Environment.GetEnvironmentVariable("AUTOCHECK_SAVES"); if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) { Prof.Add("saves: AUTOCHECK_SAVES not set (skipped)"); yield break; }
        _case = "saves"; SaveSystem.Root = dir;
        var bf = BindingFlags.NonPublic | BindingFlags.Static;
        var key = ((string, string)[])typeof(NameMigration).GetField("KeyFieldRenames", bf).GetValue(null); var ren = ((string, string)[])typeof(NameMigration).GetField("Renames", bf).GetValue(null);
        int files = 0, same = 0; double tNew = 0, tOld = 0;
        foreach (var f in Directory.GetFiles(dir, "*.json", SearchOption.AllDirectories))
        {
            var txt = File.ReadAllText(f); var sw = Stopwatch.StartNew(); var a = NameMigration.Apply(txt); tNew += sw.Elapsed.TotalMilliseconds;
            sw.Restart(); var b = OldApply(txt, key, ren); tOld += sw.Elapsed.TotalMilliseconds; files++; if (a == b) same++; else Errors.Add("[saves] Apply differs on " + Path.GetFileName(f));
        }
        Prof.Add($"saves: Apply new vs old text identical on {same}/{files} files; time new {tNew:F0} ms, old {tOld:F0} ms");
        for (int r = 0; r < 3; r++) { var sw = Stopwatch.StartNew(); int n = SaveSystem.Slots().Count; Prof.Add($"saves: Slots() #{r + 1}: {sw.Elapsed.TotalMilliseconds:F0} ms, {n} saves"); yield return null; }
        var slots = SaveSystem.Slots(); var sb = new StringBuilder("saves: slot list (order as the menu): ");
        foreach (var s in slots) sb.Append($"[{s.Name} | {s.Rank} | day {s.Day} | {s.Place} | {s.SavedAtUtc} | {s.CharacterId.Substring(0, 6)}] ");
        Prof.Add(sb.ToString());
        var pick = new[] { slots.Last(), slots[slots.Count / 2], slots.First() };
        foreach (var s in pick)
        {
            _case = "load " + s.Name; int errs = Errors.Count; var sw = Stopwatch.StartNew(); bool ok = false; string ex = null;
            try { ok = SaveSystem.Load(s.CharacterId); } catch (Exception e) { ex = e.GetType().Name + ": " + e.Message; Errors.Add("[load] " + e); }
            double ms = sw.Elapsed.TotalMilliseconds; yield return Idle(30); yield return Frames(60);
            Prof.Add($"saves: Load({s.Name}, saved {s.SavedAtUtc}) -> {ok} in {ms:F0} ms, map {TerrainMap.ZoneId}, player {(Player.Current != null ? Player.Current.CharacterName + " hp " + Player.Current.Hp : "none")}, new errors {Errors.Count - errs} {ex}");
        }
        SaveSystem.Root = null;
    }
}
