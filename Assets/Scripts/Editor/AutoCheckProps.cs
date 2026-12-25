// Redrawn props (2026-12-24): the same spots at normal play zoom, outdoors by day and night and in a dungeon. Run: AUTOCHECK_PHASES=props AUTOCHECK_ONLY=none.
// PROPSPOTS="zone,x,y;zone,x,y;..." fixes the spots (printed by the first run) so two builds are shot from the same tiles.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameCore;
using GameData;
using UnityEngine;
using UnityEngine.InputSystem;

public static partial class AutoCheck
{
    static readonly string[] NewLooks = { "rock", "stones", "tires", "rubble", "pipes" };

    // The 16x10 window holding the most kinds of redrawn props next to other props.
    static (int x, int y, int score) PropSpot(string focus)
    {
        var at = new List<(int x, int y, string look)>();
        for (int y = 0; y < 320; y++) for (int x = 0; x < 320; x++) { var t = TerrainMap.GetTile(x, y); if (t != null && !string.IsNullOrEmpty(t.Look)) at.Add((x, y, t.Look)); }
        var best = (x: 0, y: 0, score: -1);
        foreach (var c in at)
        {
            if (c.look != focus || TerrainMap.FindNearestEnterable(c.x, c.y) is var (ex, ey) && Math.Abs(ex - c.x) + Math.Abs(ey - c.y) > 4) continue;
            var near = at.Where(a => Math.Abs(a.x - c.x) <= 8 && Math.Abs(a.y - c.y) <= 5).GroupBy(a => a.look).ToList();
            int score = near.Where(g => g.Key == focus).Sum(g => 30 * Math.Min(g.Count(), 8)) + near.Where(g => NewLooks.Contains(g.Key)).Sum(g => 20 + Math.Min(g.Count(), 8)) + Math.Min(8, near.Count(g => !NewLooks.Contains(g.Key))) * 6;
            if (score > best.score) best = (c.x, c.y, score);
        }
        return best;
    }

    static IEnumerator Load(string zone)
    {
        MacroState.Current.CurrentZoneId = zone; ZoneTravel.EnterZone(zone); yield return null; yield return null;
        var w = System.Diagnostics.Stopwatch.StartNew(); while (TacticalGridView.Loading && w.Elapsed.TotalSeconds < 60) yield return null;
    }

    static IEnumerator Props()
    {
        SaveSystem.Root = Path.Combine(Path.GetTempPath(), "autocheck_saves");
        _mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>(); _mouse.MakeCurrent(); if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>();
        var given = Environment.GetEnvironmentVariable("PROPSPOTS");
        var spots = new List<(string zone, int x, int y)>();
        if (!string.IsNullOrEmpty(given)) foreach (var s in given.Split(';')) { var f = s.Split(','); spots.Add((f[0], int.Parse(f[1]), int.Parse(f[2]))); }
        else
        {
            var maps = new HashSet<string>(); var zones = MapLayoutDatabase.All.Keys.Where(id => MacroMapDatabase.Find(id) != null && maps.Add(MacroMapDatabase.MapOf(id))).ToList();
            var best = new Dictionary<string, (string zone, int x, int y, int score)>();
            foreach (var z in zones)
            {
                yield return Load(z);
                foreach (var look in new[] { "rubble", "pipes", "tires" }) { var sp = PropSpot(look); if (sp.score > 0) { Prof.Add($"props candidate {look} {z}: {sp.x},{sp.y} score {sp.score}"); if (!best.TryGetValue(look, out var was) || sp.score > was.score) best[look] = (z, sp.x, sp.y, sp.score); } }
            }
            foreach (var kv in best) spots.Add((kv.Value.zone, kv.Value.x, kv.Value.y));
        }
        Prof.Add("props spots " + string.Join(";", spots.Select(s => $"{s.zone},{s.x},{s.y}")));
        var rt = new RenderTexture(1440, 1080, 24); var tex = new Texture2D(1440, 1080, TextureFormat.RGB24, false);
        var dir = Path.Combine(_out, "rec", "props"); Directory.CreateDirectory(dir);
        for (int k = 0; k < spots.Count; k++)
        {
            var (zone, x, y) = spots[k]; yield return Load(zone);
            var p = Player.Current; var (px, py) = TerrainMap.FindNearestEnterable(x - 3, y + 1);
            foreach (var night in new[] { false })
            {
                string name = $"spot{k}_{zone}";
                for (int i = 0; i < 90; i++)
                {
                    MacroState.Current.Hour = night ? 0f : 12f; Atmosphere.Current = Weather.Clear; EncounterState.Enemies.Clear(); Keep(); Put(p, px, py);
                    _aimPoint = (px + 4f, py + 1f); AimAt(p); _aimPoint = (px + 4f, py + 1f); yield return null;
                }
                Grab(Path.Combine(dir, name + ".jpg"), rt, tex);
                var looks = new List<string>(); for (int dy = -6; dy <= 6; dy++) for (int dx = -9; dx <= 9; dx++) { var t = TerrainMap.GetTile(px + dx, py + dy); if (t != null && !string.IsNullOrEmpty(t.Look)) looks.Add(t.Look + (NewLooks.Contains(t.Look) ? $"@{dx},{dy}:{t.Type}" : "")); }
                Prof.Add($"props {name}: {zone} player {px},{py}; in view: {string.Join(" ", looks.GroupBy(l => l).Select(g => g.Key + (g.Count() > 1 ? "x" + g.Count() : "")))}");
            }
        }
        _aimAt = null; UnityEngine.Object.DestroyImmediate(rt); SaveSystem.Root = null;
    }
}
