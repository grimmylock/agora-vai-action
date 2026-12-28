// The players' new moves (SuitPose.cs) filmed in the real game (2026-12-26): AUTOCHECK_PHASES=suit. One picture sheet per weapon and aim in shots/suit_*.png: 30 frames a second, 12 across, 192x160 px a frame, cut round the player.
// AUTOCHECK_SUIT=FireAxe,VK74 limits the weapons; AUTOCHECK_SUIT=acts films only the other actions (throw, search, revive, vault, crawl; soldiers' throw, vault, hands up: suit_act_*); AUTOCHECK_SUIT=walk films walking, running and crouching in 8 directions, the weapon at rest (suit_walk_*); AUTOCHECK_SUIT=use films items being used and two pistols (suit_use_*, suit_two_*). Today's moves of the first two are filmed too (suit_old_*).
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
        _suitView = UnityEngine.Object.FindFirstObjectByType<TacticalGridView>(); Time.captureDeltaTime = 1f / 30f; LiveGun.On = Environment.GetEnvironmentVariable("AUTOCHECK_LIVE") == "1";      // the live 3D weapons, with their own swings
        try
        {
            if (only == null || only == "" || only == "acts") yield return SuitActs(p, x0, y0); if (only == "acts") yield break;
            if (only == null || only == "" || only == "use") yield return SuitUses(p, x0, y0); if (only == "use") yield break;
            if (only == null || only == "" || only == "walk") yield return SuitWalks(p, x0, y0); if (only == "walk") yield break;
            for (int i = 0; i < picks.Length; i++)
            {
                string cat = WeaponDatabase.Categories.FirstOrDefault(c => c.Value.ContainsKey(picks[i])).Key; var item = cat == null ? null : ShopDatabase.Items.FirstOrDefault(d => d.Type == "weapon" && d.Name == WeaponDatabase.Categories[cat][picks[i]].Name);
                if (item == null) { Prof.Add("suit: no shop item for " + picks[i]); continue; }
                TestingGround.Take(p, item, true);
                foreach (bool nw in i < 2 ? new[] { true, false } : new[] { true }) foreach (int deg in new[] { 0, 315, 270, 45, 90, 180 })
                {
                    SuitPose.On = nw; Put(p, x0, y0); Keep(); MacroState.Current.Hour = 12f; TerrainMap.GroundItems.Clear(); yield return Frames(20); yield return SuitClip($"suit_{(nw ? "" : "old_")}{picks[i]}_{deg}", p, cat == "melee", deg);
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
        finally { PlayerController.TestInput = null; PlayerController.TestAt = null; SuitPose.On = true; LiveGun.On = false; Time.captureDeltaTime = dt0; }
    }

    // Every other action, through the real controls where there are some. who = whom the camera follows; wide = 9 x 7.5 tiles instead of 3 x 2.5.
    static IEnumerator SuitAction(string name, ICombatant who, int frames, Func<int, Rt.Input> input, Action<int> each = null, float wide = 1f)
    {
        int f = 0, asked = -1; Rt.Input last = default; var cells = new List<Texture2D>();
        PlayerController.TestInput = () => { if (asked != f) { asked = f; last = input != null ? input(f) : default; } else { last.FireDown = last.Jump = last.Throw = false; } if (last.Mouse.HasValue) PlayerController.TestAt = new Vector3(last.Mouse.Value.x, -last.Mouse.Value.y, 0f); return last; };
        TerrainMap.GroundItems.Clear(); for (; f < frames; f++) { Keep(); MacroState.Current.Hour = 12f; try { each?.Invoke(f); } catch (Exception e) { Errors.Add("[" + name + "] " + e); break; } yield return null; cells.Add(SuitCell(who, wide)); }
        PlayerController.TestInput = null; PlayerController.TestAt = null; Prof.Add($"suit: {name}, {cells.Count} frames"); SuitSheet(name, cells);
    }
    static IEnumerator SuitActs(Player p, int x0, int y0)
    {
        SuitPose.On = true; void Gun(string cat, string key) => TestingGround.Take(p, ShopDatabase.Items.First(d => d.Type == "weapon" && d.Name == WeaponDatabase.Categories[cat][key].Name), true);
        foreach (string id in new[] { "fragGrenade", "smokeGrenade", "flashbang", "molotov" }) { var d = ShopDatabase.Items.FirstOrDefault(q => q.Id == id); if (d != null) for (int n = 0; n < 4; n++) TestingGround.Take(p, d, false); else Prof.Add("suit: not in the shop list: " + id); }
        (float x, float y) At(int deg, float far) { var q = Ballistics.Pos(p); float a = deg * Mathf.Deg2Rad; return (q.x + Mathf.Cos(a) * far, q.y - Mathf.Sin(a) * far); }
        // held 20 frames, thrown, 25 frames after
        foreach (var (cat, gun, item, degs) in new[] { ("assault", "VK74", "fragGrenade", new[] { 0, 315, 270, 45, 90, 180 }), ("sidearm", "WaldenP9", "molotov", new[] { 0, 270, 90 }), ("melee", "FireAxe", "smokeGrenade", new[] { 0, 270, 90 }), ("melee", "HuntingKnife", "flashbang", new[] { 0 }) })
        {
            Gun(cat, gun); foreach (int deg in degs)
            {
                Put(p, x0, y0); yield return Frames(45); p.ArmedThrowable = item; bool wide = gun == "WaldenP9" && deg == 0 || gun == "VK74" && deg == 180;
                yield return SuitAction($"suit_act_throw_{gun}_{item}_{deg}", p, wide ? 84 : 60, f => new Rt.Input { Mouse = At(deg, 3.5f), FireDown = f == 24, Fire = f == 24 }, null, wide ? 3f : 1f); p.ArmedThrowable = null; Explosions.Reset(); TerrainMap.Smoke.Clear();
            }
        }
        // search / pick up, with a gun, a pistol and an axe
        foreach (var (cat, gun) in new[] { ("assault", "VK74"), ("sidearm", "WaldenP9"), ("melee", "FireAxe") }) { Gun(cat, gun); foreach (int deg in new[] { 0, 270, 90 }) { Put(p, x0, y0); yield return Frames(30); var to = At(deg, 1f); yield return SuitAction($"suit_act_search_{gun}_{deg}", p, 36, f => new Rt.Input { Mouse = At(0, 4f) }, f => { if (f == 6) Rt.Reach(p, to.x - 0.5f, to.y - 0.5f); }); } }
        // crawl: downed, left, right, up, down, lying still, back on his feet
        Gun("assault", "VK74"); Put(p, x0, y0); yield return Frames(20);
        yield return SuitAction("suit_act_crawl", p, 230, f => new Rt.Input { Mouse = At(0, 4f), X = f < 30 || f >= 190 ? 0f : f < 70 ? -1f : f < 110 ? 1f : 0f, Y = f < 110 || f >= 190 ? 0f : f < 150 ? -1f : 1f }, f => { var b = Body.Of(p); if (f == 6) { b.Down = true; b.BleedOut = 60f; } if (f == 205) Body.GetUp(p); }); Body.Reset();
        // revive a friend lying on each side (he stays down until the three seconds are over)
        var pal = Player.Join(); pal.EquippedArmor = p.EquippedArmor;
        try
        {
            foreach (var (deg, dx, dy) in new[] { (0, 1, 0), (270, 0, 1), (90, 0, -1) })
            {
                Put(p, x0, y0); Put(pal, x0 + dx, y0 + dy); pal.Hp = pal.MaxHp; var b = Body.Of(pal); b.Down = true; b.BleedOut = 60f; yield return Frames(30);
                yield return SuitAction($"suit_act_revive_{deg}", p, 120, f => new Rt.Input { Mouse = At(deg, 1f), Use = f >= 6 && f < 104 });
            }
        }
        finally { Player.All.Remove(pal); Body.Reset(); }
        yield return Frames(10);
        // over low cover, player and then a soldier: the nearest piece with two free tiles before and after it
        foreach (var (deg, dx, dy) in new[] { (0, 1, 0), (270, 0, 1), (90, 0, -1) })
        {
            int bx = -1, by = -1, best = 9999; bool Free(int x, int y) => TerrainMap.CanEnterTile(x, y) && !Rt.Ledge(x, y);
            for (int y = 3; y < TerrainMap.Height - 3; y++) for (int x = 3; x < TerrainMap.Width - 3; x++) if (Rt.Ledge(x, y) && Free(x - dx, y - dy) && Free(x - 2 * dx, y - 2 * dy) && Free(x + dx, y + dy) && Free(x + 2 * dx, y + 2 * dy)) { int d = Mathf.Abs(x - x0) + Mathf.Abs(y - y0); if (d < best) { best = d; bx = x; by = y; } }
            if (bx < 0) { Prof.Add("suit: no low cover to vault, direction " + deg); continue; }
            foreach (var (cat, gun) in new[] { ("assault", "VK74"), ("melee", "FireAxe") }) { if (gun == "FireAxe" && deg != 0) continue; Gun(cat, gun); Put(p, bx - dx, by - dy); yield return Frames(45); yield return SuitAction($"suit_act_vault_{gun}_{deg}", p, 40, f => new Rt.Input { Mouse = At(deg, 4f), X = dx, Y = dy, Jump = f == 4 }, null, 1.5f); }
            Put(p, bx + 5 * dx + 3 * dy, by + 5 * dy + 3 * dx); var he = Soldier(p); if (he == null) continue; he.X = bx - dx; he.Y = by - dy; Rt.SetOffset(he, 0f, 0f); yield return Frames(20); int sx = he.X, sy = he.Y;
            yield return SuitAction($"suit_act_climb_{deg}", he, 60, null, f => { RtAi.Hold(he, 1f); RtAi.Pin(he, 1f); he.Hp = he.MaxHp; int k = f < 6 ? 0 : f < 26 ? 1 : 2; if (he.X != sx + k * dx || he.Y != sy + k * dy) { if (f == 6 || f == 26) { he.X = sx + k * dx; he.Y = sy + k * dy; } } }, 1.5f); try { TestingGround.Clear(); } catch { }
        }
        // a soldier throws, then gives up
        foreach (int deg in new[] { 0, 270, 90 })
        {
            int dx = deg == 0 ? 1 : 0, dy = deg == 270 ? 1 : deg == 90 ? -1 : 0; Put(p, x0, y0); var he = Soldier(p); if (he == null) continue; he.X = x0 - 4 * dx; he.Y = y0 - 4 * dy; if (!TerrainMap.CanEnterTile(he.X, he.Y)) { Prof.Add("suit: no room for the soldier, " + deg); } Rt.SetOffset(he, 0f, 0f); yield return Frames(20);
            yield return SuitAction($"suit_act_toss_{deg}", he, 60, null, f => { RtAi.Hold(he, 1f); he.Hp = he.MaxHp; if (f == 6) Explosions.Throw(he, ConsumableDatabase.All["smokeGrenade"], p.X, p.Y); }, deg == 0 ? 3f : 1f); Explosions.Reset(); TerrainMap.Smoke.Clear(); yield return Frames(30);
            yield return SuitAction($"suit_act_surrender_{deg}", he, 60, null, f => { he.Hp = he.MaxHp; if (f == 6) { he.Morale = "Surrendered"; he.EquippedWeapon = null; } }); try { TestingGround.Clear(); } catch { }
        }
        Put(p, x0, y0);
    }
    // medkit, bandage, stim and food with a rifle, a pistol, an axe, bare hands, crouched and walking; then a pistol in each hand: held, fired in turn, each reloaded, an act, a dive
    static IEnumerator SuitUses(Player p, int x0, int y0)
    {
        SuitPose.On = true; void Gun(string cat, string key) => TestingGround.Take(p, ShopDatabase.Items.First(d => d.Type == "weapon" && d.Name == WeaponDatabase.Categories[cat][key].Name), true);
        (float x, float y) At(int deg, float far) { var q = Ballistics.Pos(p); float a = deg * Mathf.Deg2Rad; return (q.x + Mathf.Cos(a) * far, q.y - Mathf.Sin(a) * far); }
        ConsumableDef Item(string kind) => ConsumableDatabase.All.Values.First(c => c.Throwable == null && !c.RepairKit && HeldPoseMath.UseKindOf(c.Id) == kind);
        foreach (var (cat, gun, kind, degs, how) in new[] {
            ("assault", "VK74", "medkit", new[] { 0, 270, 90, 180 }, ""), ("assault", "VK74", "bandage", new[] { 0, 270, 90 }, ""), ("assault", "VK74", "syringe", new[] { 0, 270, 90 }, ""), ("assault", "VK74", "ration", new[] { 0, 270, 90 }, ""),
            ("sidearm", "WaldenP9", "bandage", new[] { 180 }, ""), ("sidearm", "WaldenP9", "ration", new[] { 0 }, ""), ("melee", "FireAxe", "medkit", new[] { 0, 270, 90 }, ""), ("melee", "HuntingKnife", "ration", new[] { 0 }, ""),
            ("", "bare", "medkit", new[] { 0, 90 }, ""), ("assault", "VK74", "bandage", new[] { 0 }, "sneak"), ("assault", "VK74", "medkit", new[] { 0 }, "walk"), ("melee", "FireAxe", "ration", new[] { 180 }, "walk") })
        {
            if (cat != "") Gun(cat, gun); var had = p.EquippedWeapon; if (cat == "") p.EquippedWeapon = null; var d = Item(kind); int n = (int)(Rt.UseSeconds(d) * 30f) + 22;
            foreach (int deg in degs)
            {
                Put(p, x0, y0); yield return Frames(45);
                yield return SuitAction($"suit_use_{gun}_{kind}_{deg}{(how == "" ? "" : "_" + how)}", p, n, f => new Rt.Input { Mouse = At(deg, 4f), Sneak = how == "sneak", X = how == "walk" && f > 10 ? (deg == 0 ? 1f : -1f) : 0f }, f => { if (f == 6) { p.Hp = Mathf.Max(1, p.MaxHp / 2); Rt.BeginUse(p, d); } });
                Rt.Of(p).UsingId = null;
            }
            p.EquippedWeapon = had;
        }
        foreach (string key in new[] { "PSh18Pchela", "WaldenP9" })
        {
            Gun("sidearm", key); TestingGround.GunslingerKit(p); if (!p.Gunslinging) { Prof.Add("suit: no second pistol with " + key); continue; }
            int rl = (int)((Gunplay.For(p.EquippedWeapon).ReloadTime + Gunplay.For(p.OffhandWeapon).ReloadTime) * 30f);
            foreach (int deg in key == "WaldenP9" ? new[] { 0, 270 } : new[] { 0, 315, 270, 45, 90, 180 })
            {
                Put(p, x0, y0); TestingGround.RefillAmmo(p); yield return Frames(45); float a = deg * Mathf.Deg2Rad; int walk = 54 + rl;
                yield return SuitAction($"suit_two_{key}_{deg}", p, walk + 40, f => new Rt.Input { Mouse = At(deg, 4f), FireDown = f == 8 || f == 20 || f == 34 || f == walk + 12, Fire2Down = f == 14 || f == 26 || f == 34 || f == walk + 18 || key == "WaldenP9" && f == 70, Reload = f == 46, X = f >= walk ? Mathf.Round(Mathf.Cos(a)) : 0f, Y = f >= walk ? -Mathf.Round(Mathf.Sin(a)) : 0f });
            }
            if (key == "WaldenP9") continue; TestingGround.RefillAmmo(p); var band = Item("bandage");
            foreach (int deg in new[] { 0, 90 })
            {
                Put(p, x0, y0); yield return Frames(45); yield return SuitAction($"suit_two_bandage_{deg}", p, 112, f => new Rt.Input { Mouse = At(deg, 4f) }, f => { if (f == 6) Rt.BeginUse(p, band); }); Rt.Of(p).UsingId = null;
                Put(p, x0, y0); yield return Frames(45); var to = At(deg, 1f); yield return SuitAction($"suit_two_search_{deg}", p, 36, f => new Rt.Input { Mouse = At(deg, 4f) }, f => { if (f == 6) Rt.Reach(p, to.x - 0.5f, to.y - 0.5f); });
            }
            Put(p, x0, y0); yield return Frames(45); yield return SuitAction("suit_two_dive_0", p, 72, f => new Rt.Input { Mouse = At(0, 4f), X = f >= 6 && f < 10 ? 1f : 0f, Jump = f == 6, FireDown = f == 14 || f == 60, Fire2Down = f == 20 || f == 66 }, null, 1.5f);
            p.StowOffhand();
        }
        Put(p, x0, y0);
    }
    // rested walk, run and crouch in 8 directions; then: aimed and lowered again, a swing out of the rest and back, and walking backwards
    static IEnumerator SuitWalks(Player p, int x0, int y0)
    {
        SuitPose.On = true; (float x, float y) At(int deg) { var q = Ballistics.Pos(p); float a = deg * Mathf.Deg2Rad; return (q.x + Mathf.Cos(a) * 4f, q.y - Mathf.Sin(a) * 4f); }
        foreach (var (cat, gun) in new[] { ("assault", "VK74"), ("sidearm", "WaldenP9"), ("melee", "FireAxe"), ("", "bare") })
        {
            if (cat != "") TestingGround.Take(p, ShopDatabase.Items.First(d => d.Type == "weapon" && d.Name == WeaponDatabase.Categories[cat][gun].Name), true); var had = p.EquippedWeapon; if (cat == "") p.EquippedWeapon = null;
            foreach (string how in new[] { "walk", "run", "sneak" }) foreach (int deg in gun == "VK74" ? new[] { 0, 45, 90, 135, 180, 225, 270, 315 } : new[] { 0, 45, 225, 270 })
            {
                Put(p, x0, y0); yield return Frames(45); float a = deg * Mathf.Deg2Rad; bool still(int f) => f < 6 || f >= 42;
                yield return SuitAction($"suit_walk_{gun}_{how}_{deg}", p, 54, f => new Rt.Input { Mouse = At(deg), Sneak = how == "sneak", Sprint = how == "run" && !still(f), X = still(f) ? 0f : Mathf.Round(Mathf.Cos(a) * 1.2f), Y = still(f) ? 0f : -Mathf.Round(Mathf.Sin(a) * 1.2f) });
            }
            if (gun == "VK74" || gun == "WaldenP9") foreach (int deg in new[] { 0, 90 }) { Put(p, x0, y0); yield return Frames(45); yield return SuitAction($"suit_walk_{gun}_aim_{deg}", p, 60, f => new Rt.Input { Mouse = At(deg), Aim = f >= 10 && f < 30 }); }
            if (gun == "FireAxe") foreach (int deg in new[] { 0, 270, 90 }) { Put(p, x0, y0); yield return Frames(45); yield return SuitAction($"suit_walk_{gun}_swing_{deg}", p, 60, f => new Rt.Input { Mouse = At(deg), X = 1f, Fire = f >= 10 && f < 12, FireDown = f == 10 }); }
            Put(p, x0, y0); yield return Frames(45); yield return SuitAction($"suit_walk_{gun}_backward", p, 54, f => new Rt.Input { Mouse = At(0), X = -1f }); p.EquippedWeapon = had;
        }
        Put(p, x0, y0);
    }
    static HumanEnemy Soldier(Player p) { var men = TestingGround.SpawnHumans(p, "Raiders", "Veteran", 1, true, true); if (men == null || men.Count == 0) { Prof.Add("suit: no soldier spawned"); return null; } var he = men[0]; he.EquippedWeapon = p.MakeWeapon("assault", "VK74"); he.EquippedWeapon.Owner = he; he.EquippedWeapon.CurrentMagazine = he.EquippedWeapon.MagCapacity; return he; }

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
    static Texture2D SuitCell(ICombatant who, float wide = 1f)
    {
        var cam = Camera.main; var pos = cam.transform.position; float size = cam.orthographicSize; var mk = _suitView.MarkerOf(who)?.transform; var rt = RenderTexture.GetTemporary(SuitW, SuitH, 24); var old = cam.targetTexture;
        cam.targetTexture = rt; cam.orthographicSize = SuitH / 64f / 2f * wide; if (mk != null) cam.transform.position = new Vector3(mk.position.x, mk.position.y + 0.1f, pos.z); cam.Render(); cam.targetTexture = old; cam.orthographicSize = size; cam.transform.position = pos;
        var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(SuitW, SuitH, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, SuitW, SuitH), 0, 0); tex.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt); return tex;
    }
}
