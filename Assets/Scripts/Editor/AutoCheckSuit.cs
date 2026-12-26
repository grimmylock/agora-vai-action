// The players' new moves (SuitPose.cs) filmed in the real game (2026-12-26): AUTOCHECK_PHASES=suit. One picture sheet per weapon and aim in shots/suit_*.png: 30 frames a second, 12 across, 192x160 px a frame, cut round the player.
// AUTOCHECK_SUIT=FireAxe,VK74 limits the weapons. Today's moves of the first two are filmed too (suit_old_*).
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
    static TacticalGridView _suitView; const int SuitW = 192, SuitH = 160;
    static IEnumerator SuitTest()
    {
        var only = Environment.GetEnvironmentVariable("AUTOCHECK_SUIT"); var picks = string.IsNullOrEmpty(only) ? new[] { "FireAxe", "VK74", "SteppeMachete", "HuntingKnife", "BayouPump", "SV2Strela", "VosaVz62", "PL74", "RK12Kuvalda", "WaldenP9" } : only.Split(',');
        _case = "suit"; TestingGround.Start(); yield return Idle(60); try { TestingGround.Clear(); } catch { } var p = Player.Current; int x0 = p.X, y0 = p.Y; Atmosphere.Current = Weather.Clear; MacroState.Current.Hour = 12f; float dt0 = Time.captureDeltaTime;
        var suit = ShopDatabase.Items.FirstOrDefault(d => d.Name == "Contractor Plate Carrier"); if (suit != null) TestingGround.Take(p, suit, true); else Prof.Add("suit: no Contractor Plate Carrier in the shop list (filmed in the starting clothes)");
        if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>(); if (Mouse.current == null) InputSystem.AddDevice<Mouse>();      // batch mode has neither, and without a keyboard the world stands still
        _suitView = UnityEngine.Object.FindFirstObjectByType<TacticalGridView>(); Time.captureDeltaTime = 1f / 30f;
        try
        {
            for (int i = 0; i < picks.Length; i++)
            {
                string cat = WeaponDatabase.Categories.FirstOrDefault(c => c.Value.ContainsKey(picks[i])).Key; var item = cat == null ? null : ShopDatabase.Items.FirstOrDefault(d => d.Type == "weapon" && d.Name == WeaponDatabase.Categories[cat][picks[i]].Name);
                if (item == null) { Prof.Add("suit: no shop item for " + picks[i]); continue; }
                TestingGround.Take(p, item, true);
                foreach (bool nw in i < 2 ? new[] { true, false } : new[] { true }) foreach (int deg in new[] { 0, 315, 270, 45, 90, 180 })
                {
                    if (!nw && deg != 0 && deg != 270) continue; SuitPose.On = nw; Put(p, x0, y0); Keep(); MacroState.Current.Hour = 12f; TerrainMap.GroundItems.Clear(); yield return Frames(20); yield return SuitClip($"suit_{(nw ? "" : "old_")}{picks[i]}_{deg}", p, cat == "melee", deg);
                    TestingGround.RefillAmmo(p);
                }
                if (i < 2) { SuitPose.On = true; Put(p, x0, y0); Keep(); MacroState.Current.Hour = 12f; yield return Frames(20); yield return SuitClip($"suit_sneak_{picks[i]}_0", p, cat == "melee", 0); TestingGround.RefillAmmo(p); }
            }
            // ordinary soldiers in a real fight: one with a blade, one with a rifle, 12 s each, the camera on him
            foreach (string key in new[] { "Hatchet", "VK74" })
            {
                SuitPose.On = true; MacroState.Current.Hour = 12f; Put(p, x0, y0); Keep(); var men = TestingGround.SpawnHumans(p, "Raiders", "Veteran", 1, true, true); var he = men != null && men.Count > 0 ? men[0] : null; if (he == null) { Prof.Add("suit: no soldier spawned for " + key); continue; }
                string cat = WeaponDatabase.Categories.First(c => c.Value.ContainsKey(key)).Key; he.EquippedWeapon = p.MakeWeapon(cat, key); he.EquippedWeapon.Owner = he; he.EquippedWeapon.CurrentMagazine = he.EquippedWeapon.MagCapacity; var cells = new List<Texture2D>();
                for (int f = 0; f < 360 && he.IsAlive(); f++) { Keep(); he.Hp = he.MaxHp; yield return null; if (f >= 60) cells.Add(SuitCell(he)); }
                SuitSheet("suit_soldier_" + key, cells); try { TestingGround.Clear(); } catch { }
            }
        }
        finally { PlayerController.TestInput = null; PlayerController.TestAt = null; SuitPose.On = false; Time.captureDeltaTime = dt0; }
    }

    // melee: four quick clicks, a held swing, then two swings while walking. A gun: raised, a burst, a reload, then walking on the aim with a second burst.
    static IEnumerator SuitClip(string name, Player p, bool melee, int deg)
    {
        float a = deg * Mathf.Deg2Rad, dx = Mathf.Cos(a), dy = -Mathf.Sin(a), rl = melee ? 0f : Gunplay.For(p.EquippedWeapon).ReloadTime, end = melee ? 4.6f : 1.4f + rl + 1.6f, t = -0.2f; bool was = false; var cells = new List<Texture2D>();
        float walk = melee ? 3.4f : 1.4f + rl;
        PlayerController.TestInput = () =>
        {
            var pos = Ballistics.Pos(p); bool fire = melee ? t >= 0f && t < 1.7f && t % 0.13f < 0.06f || t >= 2.2f && t < 2.8f || t >= walk + 0.2f && t < walk + 0.9f && t % 0.13f < 0.06f : t >= 0.3f && t < 0.6f || t >= walk + 0.5f && t < walk + 0.8f;
            PlayerController.TestAt = new Vector3(pos.x + dx * 4f, -(pos.y + dy * 4f), 0f); var i = new Rt.Input { Mouse = (pos.x + dx * 4f, pos.y + dy * 4f), Sneak = name.StartsWith("suit_sneak"), Aim = !melee && t >= 0f, Fire = fire, FireDown = fire && !was, Reload = !melee && t >= 1.2f && t < 1.2f + Time.deltaTime, X = t >= walk ? Mathf.Round(dx * 1.2f) : 0f, Y = t >= walk ? Mathf.Round(dy * 1.2f) : 0f }; was = fire; return i;
        };
        for (; t < end; t += 1f / 30f) { Keep(); yield return null; try { cells.Add(SuitCell(p)); } catch (Exception e) { Errors.Add("[" + name + "] " + e); break; } }
        PlayerController.TestInput = null; PlayerController.TestAt = null; int n = cells.Count; SuitSheet(name, cells); Prof.Add($"suit: {name}, {n} frames, new moves {SuitPose.On}, weapon {p.EquippedWeapon?.Db?.Name}");
    }
    static void SuitSheet(string name, List<Texture2D> cells)
    {
        int cols = 12, rows = (cells.Count + cols - 1) / cols; if (cells.Count == 0) return; var sheet = new Texture2D(cols * SuitW, rows * SuitH, TextureFormat.RGB24, false);
        for (int i = 0; i < cells.Count; i++) { sheet.SetPixels(i % cols * SuitW, (rows - 1 - i / cols) * SuitH, SuitW, SuitH, cells[i].GetPixels()); UnityEngine.Object.DestroyImmediate(cells[i]); }
        sheet.Apply(); File.WriteAllBytes(Path.Combine(_out, "shots", name + ".png"), sheet.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(sheet);
    }
    // the main camera, moved over the player for one picture: 64 px a tile, 4 per art pixel
    static Texture2D SuitCell(ICombatant who)
    {
        var cam = Camera.main; var pos = cam.transform.position; float size = cam.orthographicSize; var mk = _suitView.MarkerOf(who)?.transform; var rt = RenderTexture.GetTemporary(SuitW, SuitH, 24); var old = cam.targetTexture;
        cam.targetTexture = rt; cam.orthographicSize = SuitH / 64f / 2f; if (mk != null) cam.transform.position = new Vector3(mk.position.x, mk.position.y + 0.1f, pos.z); cam.Render(); cam.targetTexture = old; cam.orthographicSize = size; cam.transform.position = pos;
        var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(SuitW, SuitH, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, SuitW, SuitH), 0, 0); tex.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt); return tex;
    }
}
