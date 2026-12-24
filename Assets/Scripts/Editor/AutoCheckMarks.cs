// Floor-mark stills from other hazard bosses (2026-12-24, the square-patch fix in CombatFxView.Hazards.cs): same framing as the Gaunt recorder, flashlight on the boss, a still whenever a new kind of mark is up.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameCore;
using UnityEngine;
using UnityEngine.InputSystem;

public static partial class AutoCheck
{
    static IEnumerator Marks()
    {
        SaveSystem.Root = Path.Combine(Path.GetTempPath(), "autocheck_saves");
        _mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>(); _mouse.MakeCurrent(); if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>();
        var bosses = new (string, Action<Player>)[] { ("mother_hollow", TestingGround.MotherHollowFight), ("specimen", TestingGround.SpecimenGrownFight), ("excavator", TestingGround.ExcavatorFight), ("singer", TestingGround.SingerFight), ("ferryman", TestingGround.FerrymanFight) };
        var rt = new RenderTexture(1440, 1080, 24); var tex = new Texture2D(1440, 1080, TextureFormat.RGB24, false);
        var dir = Path.Combine(_out, "marks"); Directory.CreateDirectory(dir);
        foreach (var (name, fight) in bosses)
        {
            _case = "marks " + name; Time.captureFramerate = 0;
            TestingGround.Start(); fight(Player.Current); yield return Idle(20);
            var p = Player.Current; Boss.Fight f = null; foreach (var ff in Boss.Fights) if (!ff.Finished) f = ff;
            Mutant boss = (f?.Unit as Mutant) ?? EncounterState.Enemies.OfType<Mutant>().Where(m => m.IsAlive()).OrderByDescending(m => m.MaxHp).FirstOrDefault();
            if (boss == null) { Prof.Add($"marks {name}: no boss found"); continue; }
            Time.captureFramerate = 30; var seen = new Dictionary<string, int>(); int shots = 0;
            for (int i = 0; i < 1500 && shots < 8 && boss.IsAlive(); i++)
            {
                if (p.IsAlive()) p.Hp = p.MaxHp; if (i % 240 == 0) { boss.IsAggroed = true; var (nx, ny) = TerrainMap.FindNearestEnterable(boss.X - 6, boss.Y + 1); Put(p, nx, ny); } AimAt(boss); yield return null;
                string key = null;
                foreach (var h in Hazards.All) { if (h.TautAt < Time.time) continue; var k = $"{h.Shape}_{h.Kind}"; if (!seen.ContainsKey(k)) seen[k] = i; if (i - seen[k] == 12) key = k; }   // 0.4 s after the mark appears
                if (key == null && seen.Count == 0 && i > 60 && i % 150 == 0) key = "t" + i;
                if (key != null) { shots++; Grab(Path.Combine(dir, $"{name}_{shots}_{key}.jpg"), rt, tex); }
            }
            Prof.Add($"marks {name}: {shots} stills, marks [{string.Join(",", seen.Keys)}], boss {boss.Name} {boss.GetType().Name} at {boss.X},{boss.Y}, fights {Boss.Fights.Count}, player {p.X},{p.Y}");
        }
        Time.captureFramerate = 0; UnityEngine.Object.DestroyImmediate(rt); SaveSystem.Root = null;
    }
}
