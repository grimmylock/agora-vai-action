// Boss baselines (2026-12-24): Mind Weaver, Scrap King, Verger. Every move in the code forced once in the real arena, same capture and log.csv as GauntRec.
// Run: AUTOCHECK_PHASES=bossrec BOSSREC=weaver|king|verger AUTOCHECK_ONLY=none (BOSSCLIP=name,name limits it).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using GameCore;
using UnityEngine;
using UnityEngine.InputSystem;

public static partial class AutoCheck
{
    class Clip { public string Name; public float Seconds = 4f, Dist = 7f; public bool Intro, Free; public Action Setup, Go; public Action<int> Each; }

    // A tile `dist` from him in open floor (every tile on the way can be walked, so no wall in between), shorter if the room is small.
    static void PutNear(ICombatant e, float dist)
    {
        for (float d = dist; d >= 1f; d -= 1f)
            foreach (var deg in new[] { 180, 0, 90, 135, 45, 270, 225, 315, 160, 20, 110, 70 })
            {
                float cx = Mathf.Cos(deg * Mathf.Deg2Rad), cy = Mathf.Sin(deg * Mathf.Deg2Rad); bool open = true;
                for (float t = 1f; t <= d + 0.01f && open; t += 0.5f) open = TerrainMap.CanEnterTile(e.X + Mathf.RoundToInt(cx * t), e.Y + Mathf.RoundToInt(cy * t));
                if (!open) continue;
                Put(Player.Current, e.X + Mathf.RoundToInt(cx * d), e.Y + Mathf.RoundToInt(cy * d)); Rt.SetOffset(Player.Current, 0f, 0f); return;
            }
        Put(Player.Current, e.X - 1, e.Y);
    }

    static Boss.Fight Duel() => Boss.Fights.FirstOrDefault(f => !f.Finished);

    static List<Clip> DuelClips(Boss.Def def)
    {
        var list = new List<Clip> { new Clip { Name = "intro", Intro = true, Seconds = 5f }, new Clip { Name = "walk_up", Seconds = 4f, Dist = 8f, Go = () => Duel().NextStep = 0f } };
        foreach (var m in def.Moves)
        {
            float secs = m.Wind + 2.2f; for (int i = 1; i < m.Hits; i++) secs += Boss.GapBefore(m, i);
            if (m.Effects != null) secs += 1.2f;
            float dist = m.Name == "Jump slam" ? 5f : m.Name == "Ground pound" ? 3f : m.Name == "Toll" ? 3f : m.MinDist > 0f ? (m.MinDist + m.MaxDist) / 2f : m.Lunge > 0f ? Mathf.Min(m.Lunge, 4f) : 2f;
            bool p2 = m.Phase2Only || (m.BelowHp > 0f && m.BelowHp <= 0.25f); float hp = m.BelowHp > 0f ? m.BelowHp - 0.05f : p2 ? 0.45f : 1f; var mv = m;
            list.Add(new Clip { Name = m.Name.ToLowerInvariant().Replace(' ', '_').Replace("'", "") + (p2 ? "_p2" : ""), Seconds = secs, Dist = dist,
                Setup = () => { var f = Duel(); f.Unit.Hp = (int)(def.Hp * hp); if (p2) Phase2(f); },
                Go = () => { var f = Duel(); f.Strings = 0; f.NextStep = 0f; typeof(Boss).GetMethod("Begin", Priv).Invoke(null, new object[] { f, mv, Time.time, p2 && def != Boss.Verger ? 0.8f : 1f }); } });
        }
        if (def.HuskWaves != null) list.Add(new Clip { Name = "husk_call", Seconds = 9f, Dist = 5f, Setup = () => Duel().Unit.Hp = (int)(def.Hp * (def.HuskWaves[0] - 0.02f)), Go = () => Duel().NextMoveAt = 0f });
        list.Add(new Clip { Name = "phase2_change", Seconds = def == Boss.Verger ? 12f : 5f, Dist = 3f, Go = () => Duel().Unit.Hp = (int)(def.Hp * 0.49f) });
        list.Add(new Clip { Name = "broken_at_zero", Seconds = 4f, Dist = 3f, Go = () => { var f = Duel(); f.Unit.Hp = 1; Boss.OnDamaged(f.Unit); } });
        if (def == Boss.Verger)
        {
            list.Add(new Clip { Name = "idle", Seconds = 4f, Dist = 6f });
            var hook = list.First(c => c.Name == "hook"); bool begun = false;
            list.Add(new Clip { Name = "hook_parried_mash", Seconds = 7f, Dist = hook.Dist, Setup = () => begun = false, Go = hook.Go, Each = i =>
            {   // a perfect parry of the chain is what starts the tug-of-war; then 15 presses haul him in
                var f = Duel(); if (!begun && f.Doing?.Name == "Hook" && f.StrikeAt - Time.time < 0.05f) { begun = true; VergerHook.Begin(f, Player.Current, Time.time); }
                if (begun && i % 5 == 0) VergerHook.MashInput(Player.Current);
            } });
            var ch = list.First(c => c.Name == "phase2_change"); ch.Seconds = 14f; ch.Each = i => { if (i % 4 == 0) VergerPhase2.MashInput(Player.Current); };
        }
        if (def == Boss.King) { var j = list.First(c => c.Name == "jump_slam"); list.Add(new Clip { Name = "jump_slam_p2", Seconds = j.Seconds, Dist = j.Dist, Go = j.Go, Setup = () => { var f = Duel(); f.Unit.Hp = (int)(def.Hp * 0.45f); Phase2(f); } }); }
        return list;
    }

    // Put him in phase 2 without playing the change: the Verger's hat off and his afterimage on, as VergerPhase2 leaves him.
    static void Phase2(Boss.Fight f)
    {
        f.Phase = 2; if (f.Def != Boss.Verger) return;
        f.Unit.EquippedArmor = (ArmorDefOf(f.Unit.EquippedArmor));
        VergerPhase2.Done = true;
        foreach (var (n, v) in new (string, object)[] { ("_f", f), ("_done", true) }) typeof(VergerPhase2).GetField(n, BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, v);
    }
    static GameData.ArmorDef ArmorDefOf(GameData.ArmorDef a) => (GameData.ArmorDef)typeof(Boss).GetMethod("Bare", Priv).Invoke(null, new object[] { a });

    static void WeaverMove(string kind, float wind)
    {
        var f = WeaverBoss.Current; float w = Time.time + wind; f.Moves.Add(new WeaverBoss.Move { Kind = kind, WindUntil = w, DoneAt = w });
        CombatFx.Push("charge", f.Unit, Player.Current, null).Now = true;
        Sfx.Play("weaver_hum", TacticalGridView.GridToWorld(f.Unit.X, f.Unit.Y), 0.8f, 0.05f);
    }
    static void WeaverHp(int phase, float hp) { var f = WeaverBoss.Current; f.Phase = phase; f.Unit.Hp = (int)(WeaverBoss.MaxHp * hp); }

    static List<Clip> WeaverClips()
    {
        var list = new List<Clip> { new Clip { Name = "intro_idle", Intro = true, Seconds = 5f } };
        foreach (var (k, wind, secs, phase) in new[] { ("lash", .65f, 3f, 0), ("fan", .65f, 3.5f, 0), ("sweep", .85f, 5f, 0), ("cradle", .8f, 6f, 0), ("loom", .8f, 6f, 1), ("snare", .85f, 6f, 1), ("pull", .8f, 6f, 1), ("puppets", .85f, 8f, 1) })
            list.Add(new Clip { Name = k + (phase > 0 ? "_p2" : ""), Seconds = secs, Setup = () => WeaverHp(phase, phase == 0 ? 1f : .65f), Go = () => WeaverMove(k, wind) });
        list.Add(new Clip { Name = "crack_70", Seconds = 3f, Setup = () => WeaverHp(0, .69f), Go = () => WeaverBoss.OnDamaged(WeaverBoss.Current.Unit) });
        list.Add(new Clip { Name = "crack_40_web", Seconds = 7f, Setup = () => WeaverHp(1, .39f), Go = () => WeaverBoss.OnDamaged(WeaverBoss.Current.Unit) });
        list.Add(new Clip { Name = "web_with_sweep_p3", Seconds = 7f, Setup = () => { WeaverHp(1, .39f); WeaverBoss.OnDamaged(WeaverBoss.Current.Unit); }, Go = () => WeaverMove("sweep", .85f) });
        Action web = () => { WeaverHp(1, .39f); WeaverBoss.OnDamaged(WeaverBoss.Current.Unit); };
        list.Add(new Clip { Name = "extra_residue_after_loom", Seconds = 12f, Setup = () => WeaverHp(1, .65f), Go = () => WeaverMove("loom", .8f) });
        list.Add(new Clip { Name = "extra_cut_heart_strand", Seconds = 6f, Setup = web, Each = i => { if (i == 60) foreach (var t in WeaverBoss.Threads) if (t.Kind == "heart" && t.Cuttable != null) { t.Cuttable.Cut = true; break; } } });
        list.Add(new Clip { Name = "extra_fan_p3", Seconds = 6f, Setup = web, Go = () => WeaverMove("fan", .65f) });
        list.Add(new Clip { Name = "extra_wake_through_door", Intro = true, Seconds = 8f });
        list.Add(new Clip { Name = "death", Seconds = 8f, Setup = () => WeaverHp(2, .05f), Go = () => { WeaverBoss.Current.Unit.Hp = 1; WeaverBoss.OnDamaged(WeaverBoss.Current.Unit); } });
        return list;
    }

    static IEnumerator BossRec()
    {
        SaveSystem.Root = Path.Combine(Path.GetTempPath(), "autocheck_saves");
        _mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>(); _mouse.MakeCurrent(); if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>();
        var which = Environment.GetEnvironmentVariable("BOSSREC"); bool weaver = which == "weaver";
        var clips = weaver ? WeaverClips() : DuelClips(which == "king" ? Boss.King : Boss.Verger);
        var only = Environment.GetEnvironmentVariable("BOSSCLIP");
        int W = 1440, H = 1080; var rt = new RenderTexture(W, H, 24); var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
        for (int n = 0; n < clips.Count; n++)
        {
            var c = clips[n]; var name = $"{n + 1:D2}_{c.Name}";
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(c.Name)) continue;
            _case = "bossrec " + which + " " + name; Time.captureFramerate = 0;
            var dir = Path.Combine(_out, "rec", name); Directory.CreateDirectory(dir);
            try { TestingGround.Clear(); } catch { }
            ICombatant u = null; bool ready = false;
            try
            {
                TestingGround.Start();
                if (weaver) { TestingGround.WeaverFight(Player.Current); u = WeaverBoss.Current.Unit; }
                else { if (which == "king") TestingGround.KingDuel(Player.Current); else TestingGround.VergerDuel(Player.Current); u = Duel().Unit; var f = Duel(); f.NextMoveAt = f.NextStep = 1e9f; }
                ready = true;
            }
            catch (Exception e) { Errors.Add($"[bossrec {name}] " + e); }
            if (!ready) continue;
            var p = Player.Current; if (weaver) WeaverBoss.Current.Next = 1e9f;
            bool door = c.Name == "extra_wake_through_door"; var walk = new List<(int x, int y)>();
            if (door)
            {
                WeaverBoss.Reset(); EncounterState.Enemies.Clear(); EncounterState.InCombat = false; u = p;
                // walk the floor from inside the hall out through a doorway: the first tile 3 steps beyond InHall, path back reversed
                var from = new Dictionary<(int, int), (int, int)> { [(27, 23)] = (27, 23) }; var queue = new Queue<(int x, int y, int outside)>(); queue.Enqueue((27, 23, 0));
                while (queue.Count > 0 && walk.Count == 0 && from.Count < 6000)
                {
                    var (x, y, o) = queue.Dequeue();
                    if (o >= 4) { for (var q = (x, y); q != (27, 23) && true; q = from[q]) walk.Add(q); break; }
                    foreach (var nb in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                        if (!from.ContainsKey(nb) && TerrainMap.CanEnterTile(nb.Item1, nb.Item2)) { from[nb] = (x, y); queue.Enqueue((nb.Item1, nb.Item2, WeaverBoss.InHall(nb.Item1, nb.Item2) ? 0 : o + 1)); }
                }
                if (walk.Count > 16) walk = walk.Take(16).ToList();
                if (walk.Count == 0)
                {   // the hall is shut (its doors are keyed): start at the reachable tile farthest from her, the doorway end
                    var far = from.Keys.OrderByDescending(q => Mathf.Abs(q.Item1 - 36) + Mathf.Abs(q.Item2 - 23)).First();
                    for (var q = far; q != (27, 23); q = from[q]) walk.Add(q);
                    Prof.Add($"bossrec weaver door: hall floor reaches {from.Count} tiles, farthest {far}");
                }
                Prof.Add($"bossrec weaver door walk {walk.Count} from {(walk.Count > 0 ? walk[0] : (0, 0))}"); if (walk.Count > 0) Put(p, walk[0].x, walk[0].y);
            }
            Time.captureFramerate = 30;
            if (!c.Intro)
            {
                for (int i = 0; i < 150; i++) { Keep(); AimAt(u); if (i == 60) PutNear(u, c.Dist); yield return null; }     // the introduction and camera hold play out first
                PutNear(u, c.Dist); try { c.Setup?.Invoke(); } catch (Exception e) { Errors.Add($"[bossrec {name}] " + e); }
                for (int i = 0; i < 10; i++) { Keep(); AimAt(u); yield return null; }
            }
            var inv = System.Globalization.CultureInfo.InvariantCulture; var log = new StringBuilder("frame,t,pose,attack,elder_hp,player_hp,hazards\n"); float t0 = Time.time;
            Boss.Move prev = null; int prevHit = 0; float prevStrike = 0f;
            for (int i = 0; i < (int)(c.Seconds * 30); i++)
            {
                if (i == 10 && c.Go != null) try { c.Go(); } catch (Exception e) { Errors.Add($"[bossrec {name}] " + e); }
                if (p.IsAlive()) p.Hp = p.MaxHp;
                if (door) { if (i % 10 == 0 && i / 10 < walk.Count) Put(p, walk[i / 10].x, walk[i / 10].y); if (WeaverBoss.Current != null) u = WeaverBoss.Current.Unit; }
                var f = weaver ? null : Duel();
                if (f != null && f.Doing == null && c.Name != "husk_call") f.NextMoveAt = 1e9f;      // only the clip's own move
                if (weaver && !door && WeaverBoss.Current != null) WeaverBoss.Current.Next = 1e9f;
                if (c.Each != null) try { c.Each(i); } catch (Exception e) { Errors.Add($"[bossrec {name}] " + e); c.Each = null; }
                AimAt(door && u == (ICombatant)p ? null : u); yield return null;
                Grab(Path.Combine(dir, $"f{i:D4}.jpg"), rt, tex);
                f = weaver ? null : Duel();
                var (ex, ey) = Ballistics.Pos(u); var cam = Camera.main; var sp = cam.WorldToViewportPoint(new Vector3(ex, -ey, 0f));
                string pose = f?.Doing?.Name ?? (weaver && WeaverBoss.Current != null && WeaverBoss.Current.Moves.Count > 0 ? WeaverBoss.Current.Moves[0].Kind : "");
                log.Append(FormattableString.Invariant($"{i},{(Time.time - t0):F3},{pose},,{u.Hp},{p.Hp},\""));
                foreach (var h in Hazards.All) log.Append(FormattableString.Invariant($"{h.Kind}:{h.Shape}:{(h.TautAt - Time.time):F3};"));
                if (weaver) foreach (var th in WeaverBoss.Threads) log.Append(FormattableString.Invariant($"{th.Kind}:Thread:{(th.TautAt - Time.time):F3};"));
                // a duel blow as a mark: seconds until it lands; 0.000 on the frame it has landed
                if (prev != null && (f?.Doing != prev || prev.Hits - f.HitsLeft != prevHit) && prevStrike <= Time.time + 0.05f) log.Append($"hit{prevHit + 1}:Swing:0.000;");
                else if (f?.Doing != null) log.Append(FormattableString.Invariant($"hit{f.Doing.Hits - f.HitsLeft + 1}:Swing:{Mathf.Max(0.001f, f.StrikeAt - Time.time):F3};"));
                prev = f?.Doing; if (prev != null) { prevHit = prev.Hits - f.HitsLeft; prevStrike = f.StrikeAt; }
                log.Append(FormattableString.Invariant($"\",{sp.x:F3},{sp.y:F3},{cam.orthographicSize:F2}\n"));
            }
            File.WriteAllText(Path.Combine(dir, "log.csv"), log.ToString());
            Prof.Add($"bossrec {which} {name}: {(int)(c.Seconds * 30)} frames, boss at {u.X},{u.Y} hp {u.Hp}, player at {p.X},{p.Y}");
        }
        Time.captureFramerate = 0; UnityEngine.Object.DestroyImmediate(rt); try { TestingGround.Clear(); } catch { } SaveSystem.Root = null;
    }
}
