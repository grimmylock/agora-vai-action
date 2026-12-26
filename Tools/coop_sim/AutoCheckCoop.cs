// Simulated co-op: two copies of the game, one hosting and one joining over Netcode on 127.0.0.1. The joining copy drives; the host
// answers requests left as files in COOP_DIR. Test-only; lives in throwaway copies of the project.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using GameCore;
using GameData;
using UnityEngine;
using UnityEngine.InputSystem;

public static partial class AutoCheck
{
    static string CoopDir => Environment.GetEnvironmentVariable("COOP_DIR");
    static string Role => Environment.GetEnvironmentVariable("COOP_ROLE");
    static StreamWriter _log; static int _shotN, _req;
    static string _res;
    static readonly List<float> _track = new List<float>(); static bool _tracking;

    static void Say(string s) { _log.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {s}"); _log.Flush(); Prof.Add(s); }
    static string F(float v) => v.ToString("F2", CultureInfo.InvariantCulture);
    static Player Friend => Player.All.FirstOrDefault(x => x != Player.Current);

    static string State(Player p)
    {
        if (p == null) return "none";
        var (ox, oy) = Rt.Offset(p); var g = p.EquippedWeapon;
        var stock = string.Join(",", p.Inventory.Items.Where(x => x.Type == "consumable").GroupBy(x => x.Id).OrderBy(x => x.Key).Select(x => x.Key + ":" + x.Sum(y => y.Qty)));
        int reserve = g?.Db == null ? 0 : Ammo.Get(p.Inventory, Ammo.Key(g.Db, g.CurrentAmmoType));
        return $"pos={F(p.X + ox)},{F(p.Y + oy)} hp={p.Hp} down={Body.Down(p)} gun={g?.Db?.Name ?? "-"} mag={g?.CurrentMagazine ?? 0} reserve={reserve} stock={stock}";
    }

    // one frame of the world, with a picture every 15th and the movement track
    static IEnumerator W(int frames)
    {
        for (int i = 0; i < frames; i++)
        {
            yield return null;
            if (_tracking) { var p = Role == "host" ? Friend : Player.Current; if (p != null) { var (ox, oy) = Rt.Offset(p); _track.Add(p.X + ox); } }
            if (Time.frameCount % 15 == 0 && !TacticalGridView.Loading) { try { Shot(Path.Combine(_out, "shots", $"f_{_shotN++:D5}.png")); } catch { } }
        }
    }
    static IEnumerator Until(Func<bool> ok, float seconds, string what)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!ok()) { if (sw.Elapsed.TotalSeconds > seconds) { Say("TIMEOUT waiting for " + what); yield break; } yield return W(1); }
    }

    static IEnumerator CoopTest()
    {
        _case = "coop"; Application.targetFrameRate = 60; QualitySettings.vSyncCount = 0;
        if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>(); if (Mouse.current == null) InputSystem.AddDevice<Mouse>();
        _log = new StreamWriter(Path.Combine(CoopDir, Role + ".log"));
        yield return Role == "host" ? CoopHost() : CoopClient();
        _log.Close();
    }

    // ------------------------------------------------ host
    static IEnumerator CoopHost()
    {
        GameBootstrap.StartNewGame(new CharacterSpec(), null, true);
        yield return Until(() => !TacticalGridView.Loading, 120, "host new game");
        MacroState.Current.CurrentZoneId = "perimeter"; ZoneTravel.EnterZone("perimeter");
        yield return W(5); yield return Until(() => !TacticalGridView.Loading, 120, "host map");
        Net.Host(); yield return Until(() => Net.Mode == Net.Role.Host, 30, "hosting");
        Say("hosting: " + Net.Status); File.WriteAllText(Path.Combine(CoopDir, "hosting"), "1");
        int n = 0; var idle = System.Diagnostics.Stopwatch.StartNew(); bool clean = true; HumanEnemy body = null; bool revive = false;
        PlayerController.TestInput = () => new Rt.Input { Use = revive };
        while (idle.Elapsed.TotalSeconds < 420)
        {
            var h = Player.Current; if (h.IsAlive()) h.Hp = h.MaxHp; MacroState.Current.Hour = 12f; Atmosphere.Current = Weather.Clear;
            if (clean) EncounterState.Enemies.RemoveAll(e => e != body && e.IsAlive());
            yield return W(1);
            var path = Path.Combine(CoopDir, $"req_{n}"); if (!File.Exists(path)) continue;
            yield return W(2); var a = File.ReadAllText(path).Split(' '); idle.Restart(); var f = Friend; var res = new StringBuilder();
            try
            {
                switch (a[0])
                {
                    case "state": res.Append(State(f)); if (f != null) res.Append($" ru={f.Ru} perks={string.Join("|", f.ActivePerks)} name={f.CharacterName}"); break;
                    case "hurt": f.Hp = f.MaxHp / 3; res.Append("hp=" + f.Hp); break;
                    case "corpse": case "enemy":
                        clean = true; body = TestingGround.SpawnHumans(f, "Raiders", "Veteran", 1, true, a[0] == "enemy")[0];
                        body.X = f.X + (a[0] == "corpse" ? 1 : 4); body.Y = f.Y; Rt.SetOffset(body, 0f, 0f);
                        if (a[0] == "corpse") { body.Hp = 0; body.Ru = 137; body.Inventory.Items.Add(new InventoryItem { Id = "bandage", Name = "Bandage", Type = "consumable", Qty = 2, WeightKg = 0.2f }); }
                        else { body.Hp = 1; }
                        res.Append($"at={body.X},{body.Y} hp={body.Hp} ru={body.Ru} items={string.Join(",", body.Inventory.Items.Select(x => x.Id + ":" + x.Qty))}"); break;
                    case "body": res.Append(body == null ? "none" : $"hp={body.Hp} ru={body.Ru} items={string.Join(",", body.Inventory.Items.Select(x => x.Id + ":" + x.Qty))}"); break;
                    case "ground": res.Append(string.Join(",", TerrainMap.GetGroundItemsAt(f.X, f.Y).Select(x => x.Item.Id + ":" + x.Item.Qty))); break;
                    case "job":
                        var q = QuestDatabase.All.First(x => x.Stage == 0); QuestSystem.AcceptQuest(q.Id);
                        var aq = Player.Current.ActiveQuests.First(x => x.QuestId == q.Id);
                        typeof(QuestSystem).GetMethod("CompleteQuest", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, new object[] { Player.Current, aq });
                        res.Append($"done={q.Id} radiant={q.Radiant}"); break;
                    case "travel": MacroState.Current.CurrentZoneId = a[1]; ZoneTravel.EnterZone(a[1]); res.Append(TerrainMap.ZoneId); break;
                    case "where": res.Append($"host {h.X},{h.Y} friend {f.X},{f.Y} friendTileOpen={TerrainMap.FindNearestEnterable(f.X, f.Y) == (f.X, f.Y)}"); break;
                    case "turnin":
                        var ui = typeof(ChoiceUI).GetField("_instance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
                        var panel = typeof(ChoiceUI).GetField("_panel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(ui) as GameObject;
                        var buttons = panel == null ? null : panel.GetComponentsInChildren<UnityEngine.UI.Button>();
                        if (buttons == null || buttons.Length == 0) res.Append("no choice window"); else { res.Append($"host ru before {h.Ru}"); buttons[0].onClick.Invoke(); res.Append($" after {h.Ru}, friend ru on host {f.Ru}"); } break;
                    case "down": f.Hp = 0; res.Append($"down={Body.Down(f)}"); break;
                    case "revive": var at = TerrainMap.FindNearestEnterable(f.X + 1, f.Y); h.X = at.x; h.Y = at.y; Rt.SetOffset(h, 0f, 0f); revive = true; res.Append($"host at {h.X},{h.Y} friend {f.X},{f.Y}"); break;
                    case "revivestop": revive = false; res.Append($"down={Body.Down(f)} hp={f.Hp}"); break;
                    case "trackon": _track.Clear(); _tracking = true; break;
                    case "trackoff": _tracking = false; res.Append(Stalls()); break;
                    case "players": res.Append(Player.All.Count); break;
                    case "quit": res.Append("bye"); break;
                }
            }
            catch (Exception e) { res.Append("HOSTERROR " + e); Errors.Add("[coop host] " + e); }
            if (a[0] == "travel") yield return Until(() => !TacticalGridView.Loading, 120, "host travel");
            Say($"req {n}: {string.Join(" ", a)} -> {res}");
            File.WriteAllText(Path.Combine(CoopDir, $"res_{n}.tmp"), res.ToString()); File.Move(Path.Combine(CoopDir, $"res_{n}.tmp"), Path.Combine(CoopDir, $"res_{n}"));
            n++; if (a[0] == "quit") break;
        }
        PlayerController.TestInput = null; yield return W(60);
    }

    /// <summary>While the friend held "right": how far, and the longest run of frames without any movement.</summary>
    static string Stalls()
    {
        int first = -1, last = -1; for (int i = 1; i < _track.Count; i++) if (Math.Abs(_track[i] - _track[i - 1]) > 0.001f) { if (first < 0) first = i; last = i; }
        if (first < 0) return "never moved";
        int longest = 0, run = 0, still = 0; float jump = 0;
        for (int i = first; i <= last; i++) { float d = Math.Abs(_track[i] - _track[i - 1]); if (d <= 0.001f) { run++; still++; longest = Math.Max(longest, run); } else run = 0; jump = Math.Max(jump, d); }
        return $"moved={F(_track[_track.Count - 1] - _track[0])} frames={last - first + 1} still={still} longestStill={longest} biggestStep={F(jump)}";
    }

    // ------------------------------------------------ client
    static IEnumerator Ask(string line)
    {
        File.WriteAllText(Path.Combine(CoopDir, $"req_{_req}.tmp"), line); File.Move(Path.Combine(CoopDir, $"req_{_req}.tmp"), Path.Combine(CoopDir, $"req_{_req}"));
        var p = Path.Combine(CoopDir, $"res_{_req}"); _res = "no answer";
        yield return Until(() => File.Exists(p), 90, "host answer to " + line);
        if (File.Exists(p)) { yield return W(1); _res = File.ReadAllText(p); }
        _req++;
    }
    static Rt.Input _in;
    static IEnumerator Press(Rt.Input i, int hold, int after = 40)
    {
        _in = i; yield return W(1); _in.FireDown = false; _in.Throw = false; _in.Jump = false; _in.Reload = false; _in.Quick = 0; yield return W(hold); _in = default; yield return W(after);
    }
    static IEnumerator Compare(string step)
    {
        yield return W(45); yield return Ask("state");
        var me = Player.Current; var mine = State(me) + $" ru={me.Ru} perks={string.Join("|", me.ActivePerks)} name={me.CharacterName}";
        Dictionary<string, string> Parse(string s) => s.Split(' ').Where(x => x.Contains('=')).ToDictionary(x => x.Substring(0, x.IndexOf('=')), x => x.Substring(x.IndexOf('=') + 1));
        var a = Parse(mine); var b = Parse(_res); var bad = new List<string>();
        foreach (var k in a.Keys)
        {
            if (!b.TryGetValue(k, out var v)) continue;
            if (k == "pos") { var x = a[k].Split(','); var y = v.Split(','); if (Math.Abs(float.Parse(x[0], CultureInfo.InvariantCulture) - float.Parse(y[0], CultureInfo.InvariantCulture)) > 0.3f || Math.Abs(float.Parse(x[1], CultureInfo.InvariantCulture) - float.Parse(y[1], CultureInfo.InvariantCulture)) > 0.3f) bad.Add($"{k}: friend {a[k]} host {v}"); }
            else if (a[k] != v) bad.Add($"{k}: friend {a[k]} host {v}");
        }
        Say($"COMPARE {step}: {(bad.Count == 0 ? "same" : "MISMATCH " + string.Join("; ", bad))}\n   friend: {mine} exp={me.Exp} rank={me.Rank} items={me.Inventory.Items.Count}\n   host:   {_res}");
        try { Shot(Path.Combine(_out, "shots", "step_" + step.Replace(' ', '_') + ".png")); } catch { }
    }

    static IEnumerator CoopClient()
    {
        yield return Until(() => File.Exists(Path.Combine(CoopDir, "hosting")), 400, "the host");
        // a character of the friend's own, saved on this copy's save folder, with something to use
        GameBootstrap.StartNewGame(new CharacterSpec(), null, true);
        yield return Until(() => !TacticalGridView.Loading, 120, "friend new game");
        var p = Player.Current; p.CharacterName = "Friend";
        foreach (var d in ShopDatabase.Items.Where(i => i.Id == "bandage" || i.Id == "fragGrenade" || i.Type == "weapon" && i.Key == "PSh18Pchela").GroupBy(i => i.Id).Select(g => g.First())) TestingGround.Take(p, d, d.Type == "weapon");
        p.SetQuick(0, "bandage"); p.Ru = 2000; SaveSystem.Save(); Say($"friend's character saved: {State(p)} ru={p.Ru}");

        Action<Rt.Input> none = null; PlayerController.TestInput = () => _in;
        void Join() => Net.Join("LOCAL", () => Net.TakeCharacter(fresh => GameBootstrap.StartNewGame(new CharacterSpec(), null, save: fresh)));
        Join(); yield return Until(() => Net.Mode == Net.Role.Client, 60, "joining");
        Say("join: " + Net.Status); yield return W(30); yield return Until(() => !TacticalGridView.Loading && TerrainMap.ZoneId == "perimeter", 120, "the host's map");
        yield return W(180); yield return Compare("join");
        p = Player.Current;

        yield return Ask("trackon"); _track.Clear(); _tracking = true;
        yield return Press(new Rt.Input { X = 1 }, 120, 30);
        _tracking = false; yield return Ask("trackoff"); Say("MOVE host sees: " + _res + " | friend sees: " + Stalls()); yield return Compare("move right");
        yield return Press(new Rt.Input { Y = 1 }, 45); yield return Compare("move down");

        (float x, float y) Ahead() => (Player.Current.X + 6, Player.Current.Y);
        int mag0 = p.EquippedWeapon?.CurrentMagazine ?? 0;
        for (int i = 0; i < 3; i++) yield return Press(new Rt.Input { Aim = true, Fire = true, FireDown = true, Mouse = Ahead() }, 4, 30);
        Say($"SHOOT mag {mag0} -> {p.EquippedWeapon?.CurrentMagazine}"); yield return Compare("shoot");
        yield return Press(new Rt.Input { Reload = true }, 2, 240); yield return Compare("reload");

        var before = p.EquippedWeapon?.Db?.Name; p.CycleWeapons(); yield return W(60); Say($"SWITCH {before} -> {p.EquippedWeapon?.Db?.Name ?? "-"}"); yield return Compare("switch weapon");
        p.CycleWeapons(); yield return W(60); Say($"SWITCH back -> {p.EquippedWeapon?.Db?.Name ?? "-"}"); yield return Compare("switch back");

        yield return Ask("hurt"); yield return W(60); int hp0 = p.Hp; yield return Press(new Rt.Input { Quick = 1 }, 2, 360); Say($"BANDAGE hp {hp0} -> {p.Hp}"); yield return Compare("bandage");
        p.SetQuick(1, "basicMedkit"); hp0 = p.Hp; yield return Press(new Rt.Input { Quick = 2 }, 2, 480); Say($"MEDKIT hp {hp0} -> {p.Hp}"); yield return Compare("medkit");

        yield return Press(new Rt.Input { Throw = true, Mouse = Ahead() }, 2, 60); Say("GRENADE armed: " + (p.ArmedThrowable ?? "nothing"));
        yield return Press(new Rt.Input { Fire = true, FireDown = true, Mouse = Ahead() }, 4, 300); yield return Compare("grenade");
        for (int i = 0; i < 6 && p.ArmedThrowable != null; i++) yield return Press(new Rt.Input { Throw = true, Mouse = Ahead() }, 2, 40); Say("GRENADE put away, armed now: " + (p.ArmedThrowable ?? "nothing"));

        yield return Ask("corpse"); Say("LOOT body on host: " + _res); yield return W(120);
        int ru0 = p.Ru, n0 = p.Inventory.Items.Count;
        yield return Press(new Rt.Input { Use = true }, 6, 90);
        var v = Net.LootView;
        Say("LOOT friend's window: " + (v == null ? "NOT OPEN" : $"ru={v.Ru} items={string.Join(",", v.Inventory.Items.Select(x => x.Id + ":" + x.Qty))}"));
        if (v != null) { Net.TakeAll(); Net.TakeRu(); yield return W(120); Say($"LOOT taken: ru {ru0} -> {p.Ru}, items {n0} -> {p.Inventory.Items.Count}"); }
        yield return Ask("body"); Say("LOOT body on host after: " + _res); yield return Compare("loot");
        Net.CloseLoot(); foreach (var ui in UnityEngine.Object.FindObjectsByType<CorpseLootUI>(FindObjectsSortMode.None)) ui.gameObject.SendMessage("Close", SendMessageOptions.DontRequireReceiver); HudView.CloseOldPanels(); GameState.Current.ModalOpen = false;

        var drop = p.Inventory.Items.FirstOrDefault(x => x.Id == "bandage");
        if (drop == null) Say("DROP: no bandage to drop");
        else
        {
            bool ok = p.DropItem(drop.Id, 1); yield return W(90); yield return Ask("ground"); Say($"DROP ok={ok}, host ground at friend: {_res}"); yield return Compare("drop");
            yield return Press(new Rt.Input { Use = true }, 6, 120); yield return Ask("ground"); Say("PICKUP host ground after: " + _res); yield return Compare("pick up");
        }

        yield return Ask("enemy"); Say("KILL target: " + _res);
        var at = _res.Split(' ')[0].Substring(3).Split(','); var aim = (float.Parse(at[0]), float.Parse(at[1]));
        yield return W(60); int xp0 = p.Exp;
        for (int i = 0; i < 8; i++) { yield return Press(new Rt.Input { Aim = true, Fire = true, FireDown = true, Mouse = aim }, 4, 40); yield return Ask("body"); Say($"KILL shot {i}: mag {p.EquippedWeapon?.CurrentMagazine} jammed {p.EquippedWeapon?.IsJammed} armed {p.ArmedThrowable ?? "-"} down {Body.Down(p)} hp {p.Hp} target {_res.Split(' ')[0]}"); if (_res.StartsWith("hp=0 ")) break; }
        yield return W(90); Say($"KILL target after: {_res}; friend xp {xp0} -> {p.Exp}, mag now {p.EquippedWeapon?.CurrentMagazine}"); yield return Compare("kill");

        ru0 = p.Ru; ShopSystem.BuyItem("bandage"); yield return W(90); Say($"SHOP buy bandage: ru {ru0} -> {p.Ru}"); yield return Compare("shop");
        Say($"PERK take RecoilControl: {p.TakePerk("RecoilControl")}"); yield return W(720); yield return Compare("perk");

        ru0 = p.Ru; xp0 = p.Exp; yield return Ask("job"); Say("JOB host: " + _res); yield return W(60); yield return Ask("turnin"); Say("JOB turned in by the host: " + _res); yield return W(120); Say($"JOB friend: ru {ru0} -> {p.Ru}, xp {xp0} -> {p.Exp}"); yield return Compare("shared job");

        yield return Ask("travel scavengers_hub"); Say("TRAVEL host went to " + _res); yield return W(60);
        yield return Until(() => !TacticalGridView.Loading && TerrainMap.ZoneId == "scavengers_hub", 90, "following the host");
        yield return W(180); Say("TRAVEL friend map: " + TerrainMap.ZoneId); yield return Ask("where"); Say("TRAVEL positions: " + _res); yield return Compare("travel");
        yield return Press(new Rt.Input { X = -1 }, 45); yield return Compare("move after travel");

        yield return Ask("down"); Say("DOWN host: " + _res); yield return W(90); Say($"DOWN friend sees down={Body.Down(p)}"); yield return Compare("down");
        yield return Ask("revive"); Say("REVIVE: " + _res); yield return W(600); yield return Ask("revivestop"); Say($"REVIVE host: {_res}; friend down={Body.Down(p)}"); yield return Compare("revive");

        var keep = $"name={p.CharacterName} ru={p.Ru} exp={p.Exp} perks={string.Join("|", p.ActivePerks)} items={string.Join(",", p.Inventory.Items.Select(x => x.Id + ":" + x.Qty).OrderBy(x => x))} gun={p.EquippedWeapon?.Db?.Name}";
        Net.Leave(); yield return W(180); yield return Ask("players"); Say($"LEAVE: host now has {_res} player(s)"); Say("LEAVE kept: " + keep);
        Join(); yield return Until(() => Net.Mode == Net.Role.Client, 60, "rejoining"); yield return W(30); yield return Until(() => !TacticalGridView.Loading && TerrainMap.ZoneId == "scavengers_hub", 120, "the map again"); yield return W(180);
        p = Player.Current; Say($"REJOIN: name={p.CharacterName} ru={p.Ru} exp={p.Exp} perks={string.Join("|", p.ActivePerks)} items={string.Join(",", p.Inventory.Items.Select(x => x.Id + ":" + x.Qty).OrderBy(x => x))} gun={p.EquippedWeapon?.Db?.Name}");
        yield return Compare("rejoin");

        yield return Ask("quit"); PlayerController.TestInput = null; Net.Leave(); yield return W(30);
    }
}
