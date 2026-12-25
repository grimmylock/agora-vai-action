// Automatic Unity check (2026-12-21): opens the game, loads every map and boss fight, saves a screenshot of each and writes a report
// of console errors and freezes. Run with Tools/autocheck/run.ps1 (Unity batchmode WITH graphics: -nographics cannot take screenshots).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using GameCore;
using GameData;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

public static partial class AutoCheck
{
    static string _out, _case = "startup"; static readonly Stack<IEnumerator> _stack = new Stack<IEnumerator>(); static int _lastFrame = -1;
    static readonly List<string> Prof = new List<string>();
    static readonly List<string> Errors = new List<string>(), Hitches = new List<string>(), Rows = new List<string>();
    static readonly object Lock = new object();
    const double HitchMs = 250;

    public static void Run()
    {
        _out = Path.GetFullPath(Path.Combine("Tools", "autocheck", "_out", DateTime.Now.ToString("yyyyMMdd_HHmmss")));
        Directory.CreateDirectory(Path.Combine(_out, "shots"));
        Application.logMessageReceivedThreaded += OnLog;
        UnityEngine.Profiling.Profiler.enabled = true; ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; ProfilerDriver.ClearAllFrames();
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        EditorApplication.playModeStateChanged += s =>
        {
            if (s == PlayModeStateChange.EnteredPlayMode) { _stack.Push(Main()); EditorApplication.update += Tick; }
        };
        EditorApplication.EnterPlaymode();
    }

    static void OnLog(string msg, string stack, LogType t)
    {
        lock (Lock)
        {
            if (msg.Contains("SearchDatabase") || stack.Contains("SearchDatabase")) return;   // Unity's own indexer, not the game
            if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert)
                Errors.Add($"[{t}] [{_case}] {msg}\n    {stack.Split('\n').FirstOrDefault(l => l.Length > 0)}");
            else if (msg.StartsWith("[PERF]") && msg.Contains(" ms") && !msg.Contains("5 s:") && ParseMs(msg) >= 100) Hitches.Add($"[{_case}] " + msg);
        }
    }
    static double ParseMs(string m) { var p = m.Split(' '); for (int i = 1; i < p.Length; i++) if (p[i] == "ms" && double.TryParse(p[i - 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v)) return v; return 0; }

    static readonly Stopwatch _gap = Stopwatch.StartNew(); static int _gapDumps;
    static void Tick()
    {
        if (Time.frameCount == _lastFrame) return;   // step only when the game has drawn a new frame
        _lastFrame = Time.frameCount;
        double gap = _gap.Elapsed.TotalMilliseconds; _gap.Restart();
        if (gap >= 500 && _gapDumps < 10) { _gapDumps++; try { Dump($"{_case}: {gap:F0} ms between two frames"); } catch (Exception e) { Prof.Add("dump failed: " + e.Message); } }   // right after the slow frame, while the Profiler still holds it
        try { if (!Step()) Finish(0); }
        catch (Exception e) { Errors.Add("[AutoCheck crashed] " + e); Finish(1); }
    }

    // Runs nested coroutines: a yielded IEnumerator is run to its end before the parent goes on.
    static bool Step()
    {
        while (_stack.Count > 0)
        {
            if (!_stack.Peek().MoveNext()) { _stack.Pop(); continue; }
            if (_stack.Peek().Current is IEnumerator inner) { _stack.Push(inner); continue; }
            return true;
        }
        return false;
    }

    static IEnumerator Frames(int n) { int end = Time.frameCount + n; while (Time.frameCount < end) yield return null; }

    // The Unity Profiler's own record of the slow frame: the samples with the most self time, whole-frame GC allocation, where in the frame they sit.
    static void Dump(string label)
    {
        int last = ProfilerDriver.lastFrameIndex; HierarchyFrameDataView best = null;
        for (int f = Math.Max(ProfilerDriver.firstFrameIndex, last - 400); f <= last; f++)
        {
            var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnSelfTime, false);
            if (v == null || !v.valid) { v?.Dispose(); continue; }
            if (best == null || v.frameTimeMs > best.frameTimeMs) { best?.Dispose(); best = v; } else v.Dispose();
        }
        if (best == null) { Prof.Add(label + ": no profiler frame"); return; }
        var rows = new List<(float self, float total, float gc, string path)>(); var stack = new Stack<int>(); stack.Push(best.GetRootItemID()); var kids = new List<int>();
        while (stack.Count > 0)
        {
            int id = stack.Pop(); kids.Clear(); best.GetItemChildren(id, kids);
            foreach (var k in kids) { stack.Push(k); rows.Add((best.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnSelfTime), best.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnTotalTime), best.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnGcMemory), best.GetItemPath(k))); }
        }
        var sb = new StringBuilder($"### {label}: profiler frame {best.frameIndex}, cpu {best.frameTimeMs:F0} ms, gpu {best.frameGpuTimeMs:F0} ms\n| self ms | total ms | GC KB | path |\n|-|-|-|-|\n");
        foreach (var r in rows.OrderByDescending(r => r.self).Take(14)) sb.Append($"| {r.self:F0} | {r.total:F0} | {r.gc / 1024:F0} | {r.path} |\n");
        Prof.Add(sb.ToString()); best.Dispose();
    }

    // Batchmode has no Game view, so ScreenCapture gives nothing: render the cameras into a texture instead (world only, no HUD).
    static void Shot(string path)
    {
        int W = Screen.width, H = Screen.height;   // same size/aspect as the game view: overlays are sized from cam.aspect at tick time, so a different capture aspect shows their edges
        var rt = RenderTexture.GetTemporary(W, H, 24);
        foreach (var cam in Camera.allCameras.OrderBy(c => c.depth)) { var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old; }
        var prev = RenderTexture.active; RenderTexture.active = rt;
        var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
        RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
        File.WriteAllBytes(path, tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(tex);
    }

    // Loads something (timed), lets it run a bit, and screenshots it. A frame that takes >HitchMs is a freeze.
    static IEnumerator Case(string kind, string id, Action load, int settle = 20)
    {
        var only = Environment.GetEnvironmentVariable("AUTOCHECK_ONLY"); if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(id)) yield break;   // e.g. AUTOCHECK_ONLY=reactor_core,spool
        _case = kind + " " + id; ProfilerDriver.ClearAllFrames(); var sw = Stopwatch.StartNew(); string err = null;
        try { load(); } catch (Exception e) { err = e.GetType().Name + ": " + e.Message; Errors.Add($"[{kind} {id}] " + e); }
        double loadMs = sw.Elapsed.TotalMilliseconds;
        bool dumped = false; double worst = 0, readyMs = 0; var last = Stopwatch.StartNew(); int end = Time.frameCount + settle; bool waited = false;
        while (Time.frameCount < end || TacticalGridView.Loading || !waited) {
            if (Time.frameCount >= end && !waited) waited = true;   // the sliced map build starts one frame after the load call
            if (TacticalGridView.Loading) { readyMs = sw.Elapsed.TotalMilliseconds; if (readyMs > 60000) break; end = Time.frameCount + settle; } yield return null; double ms = last.Elapsed.TotalMilliseconds; last.Restart(); if (ms > worst) worst = ms; if (ms >= 500 && !dumped) { dumped = true; try { Dump(kind + " " + id + " (" + ms.ToString("F0") + " ms frame)"); } catch (Exception e) { Prof.Add("dump failed: " + e.Message); } } }
        string shot = Path.Combine(_out, "shots", kind + "_" + id + ".png");
        try { Shot(shot); } catch (Exception e) { Errors.Add("[screenshot " + id + "] " + e.Message); }
        if (loadMs >= HitchMs) Hitches.Add($"{kind} {id}: load froze the game {loadMs:F0} ms");
        if (worst >= HitchMs) Hitches.Add($"{kind} {id}: a frame took {worst:F0} ms after load");
        Rows.Add($"| {kind} | {id} | {loadMs:F0} | {readyMs:F0} | {worst:F0} | {(File.Exists(shot) ? "yes" : "NO")} | {err ?? ""} |");
    }

    static IEnumerator Main()
    {
        yield return Frames(30);
        GameBootstrap.StartNewGame(new CharacterSpec(), null, false);
        Prof.Add($"view info: Screen {Screen.width}x{Screen.height}, Camera.main.aspect {Camera.main?.aspect}");
        yield return Frames(10);
        var seen = new HashSet<string>();
        foreach (var id in MapLayoutDatabase.All.Keys.ToList())
        {
            if (MacroMapDatabase.Find(id) == null || !seen.Add(MacroMapDatabase.MapOf(id))) continue;   // a tier map is one map for all its regions
            var z = id;
            yield return Case("map", z, () => { MacroState.Current.CurrentZoneId = z; ZoneTravel.EnterZone(z); });
            if (z == "hospital_morgue" || z == "secret_lab_gamma")   // the sun re-bake runs the ground paint again when the hour moves
            {
                int k0 = 0; yield return Case("sun", z, () => { k0 = WorldArt.BakeKey(); MacroState.Current.Hour = (MacroState.Current.Hour + 3f) % 24f; }, 150);
                Prof.Add($"sun step on {z}: GpuSun {WorldArt.GpuSun}, BakeKey {k0} -> {WorldArt.BakeKey()}, hour now {MacroState.Current.Hour:F1}");
            }
        }
        var bosses = new List<(string, Action<Player>)> {
            ("visor", TestingGround.VisorDuel), ("spool", TestingGround.SpoolDuel), ("verger", TestingGround.VergerDuel),
            ("mother_hollow", TestingGround.MotherHollowFight), ("singer", TestingGround.SingerFight), ("ferryman", TestingGround.FerrymanFight),
            ("specimen", TestingGround.SpecimenGrownFight), ("excavator", TestingGround.ExcavatorFight), ("orderly", p => TestingGround.OrderlyFight(p)),
            ("king", TestingGround.KingDuel), ("brain", TestingGround.BrainFight), ("eel_sump", p => TestingGround.EelFight(p)),
            ("eel_platform1", p => TestingGround.EelPlatformFight(p, 1)), ("eel_platform2", p => TestingGround.EelPlatformFight(p, 2)) };
        foreach (var (name, fight) in bosses)
        {
            var f = fight;
            yield return Case("boss", name, () => { TestingGround.Start(); f(Player.Current); }, 90);
            try { TestingGround.Clear(); } catch { }
        }
        var ph = Environment.GetEnvironmentVariable("AUTOCHECK_PHASES");   // e.g. AUTOCHECK_PHASES=moves (default: all)
        bool On(string n) => string.IsNullOrEmpty(ph) || ph.Split(',').Contains(n);
        if (On("compare")) yield return Compare();
        if (On("roofs")) yield return Roofs();
        if (On("races")) yield return Races();
        if (On("moves")) yield return BossMoves();   // before "low": after the cases + low-lighting phase the Calm horde and the Marshal never engaged (2026-12-23, reproduced 2x; cause unknown, script state)
        if (!string.IsNullOrEmpty(ph) && On("gauntrec")) yield return GauntRec();
        if (!string.IsNullOrEmpty(ph) && On("marks")) yield return Marks();
        if (!string.IsNullOrEmpty(ph) && On("bossrec")) yield return BossRec();
        if (!string.IsNullOrEmpty(ph) && On("props")) yield return Props();
        if (On("pause")) yield return PauseTest();
        if (!string.IsNullOrEmpty(ph) && On("saves")) yield return SavesTest();
        if (On("low")) yield return LowLighting();
        if (On("weaver")) yield return WeaverTest();
        if (On("closeup")) yield return CloseUps();
        if (On("gaunt")) { var gm = typeof(AutoCheck).GetMethod("GauntTest", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); if (gm != null) yield return (IEnumerator)gm.Invoke(null, null); else Prof.Add("gaunt: no GauntTest in this build"); }   // AutoCheckGaunt.cs exists only while the Gaunt fight is under test
    }

    // ---- boss moves: stay in the fight long enough for the changed move to happen, and record what the game says about it ----
    // What CombatFxView is drawing for the hazards right now (its pooled "Hazard" sprites): proves the marks reach the screen and shows their colour.
    static string HazardSprites()
    {
        var sb = new StringBuilder(); int n = 0;
        foreach (var sr in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            if (sr.name == "Hazard" && sr.enabled && sr.gameObject.activeInHierarchy) { n++; if (n <= 6) sb.Append($"[{sr.color.r:F2},{sr.color.g:F2},{sr.color.b:F2},a{sr.color.a:F2} at {sr.transform.position.x:F0},{sr.transform.position.y:F0}] "); }
        return $"{n} active Hazard sprites {sb}; player at {Player.Current.X},{Player.Current.Y}; live hazards {Hazards.All.Count}";
    }
    static void Keep() { var p = Player.Current; if (p != null && p.IsAlive()) p.Hp = p.MaxHp; }
    static void Put(Player p, int x, int y) { p.X = x; p.Y = y; Rt.SetOffset(p, 0f, 0f); }
    static LandmarkInstance Lm(string n) => TerrainMap.Landmarks?.FirstOrDefault(l => l.Name == n);
    static void Pic(string name) { try { Shot(Path.Combine(_out, "shots", name + ".png")); } catch (Exception e) { Errors.Add("[shot " + name + "] " + e.Message); } }

    static IEnumerator BossMoves()
    {
        yield return CalmTest(); yield return MarshalTest(); yield return KingThrowTest(); yield return HiveTest();
    }

    // The Calm Voice (reactor_core): the horde call, his withdrawal while it lives, his return when it is dead, the violet floor patches.
    static IEnumerator CalmTest()
    {
        _case = "moves calm voice"; Atmosphere.Current = Weather.Clear; MacroState.Current.Hour = 12f;
        Prof.Add($"calm voice before Go: map {TerrainMap.ZoneId}, Loading {TacticalGridView.Loading}, timeScale {Time.timeScale}, spotlight {Vision.Spotlight != null}, Rt.On {Rt.On}, Boss.Fights {Boss.Fights.Count}, weaver fight {WeaverBoss.Current != null}, InCombat {EncounterState.InCombat}, player alive {Player.Current.IsAlive()}"); Go("reactor_core"); yield return Idle(30); yield return Frames(30); Prof.Add($"calm voice after Go: map {TerrainMap.ZoneId}, Loading {TacticalGridView.Loading}");
        var l = Lm(CalmArena.Centre); if (l == null) { Prof.Add("calm voice: no Calm Arena landmark on reactor_core (not tried)"); yield break; }
        var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); Put(Player.Current, x - 5, y);
        var f = CalmVoiceBoss.Spawn(x, y); var w = Stopwatch.StartNew();
        double tAway = -1, tBack = -1, tKill = -1; bool deflects = false, shotAway = false, shotBlot = false; int maxBlots = 0, hordeN = 0; var tints = new HashSet<string>();
        while (w.Elapsed.TotalSeconds < 90 && tBack < 0)
        {
            Keep(); double t = w.Elapsed.TotalSeconds;
            int blots = 0; foreach (var h in Hazards.All) if (h.Owner == f && h.Slow > 0f) { blots++; tints.Add(h.Tint); }
            if (blots > maxBlots) maxBlots = blots;
            if (blots >= 1 && !shotBlot && t > 8) { foreach (var h in Hazards.All) if (h.Owner == f && h.Slow > 0f) { Put(Player.Current, Mathf.RoundToInt(h.Ax) - 3, Mathf.RoundToInt(h.Ay)); break; } yield return Frames(20); shotBlot = true; Pic("calm_blots"); Prof.Add("calm voice blot draw: " + HazardSprites()); }
            if (Boss.Away(f.Unit))
            {
                if (tAway < 0) { tAway = t; foreach (var m in EncounterState.Enemies) if (m.IsAlive()) hordeN++; }
                deflects |= Boss.Deflects(f.Unit);
                if (!shotAway && t > tAway + 1.5) { shotAway = true; Pic("calm_horde_alone"); }
                if (tKill < 0 && t > tAway + 5) { tKill = t; foreach (var m in EncounterState.Enemies.ToList()) m.Hp = 0; }
            }
            else if (tAway >= 0 && tKill >= 0) tBack = t;
            yield return null;
        }
        yield return Frames(30); Pic("calm_back");
        Prof.Add($"calm voice state: On {CalmArena.On}, zone {TerrainMap.ZoneId}, Current set {CalmVoiceBoss.Current != null}, Gone {f.Gone}, Mirror {f.Mirror}, Broken {f.Broken}, Finished {f.Finished}, Hp {f.Unit.Hp}, Rt.On {Rt.On}, in Boss.Fights {Boss.Fights.Contains(f)}, enemies {EncounterState.Enemies.Count}");
        Prof.Add($"calm voice: horde call at {tAway:F1} s ({hordeN} mutants, calls {CalmArena.Calls}), withdrawn and deflecting {(deflects ? "yes" : "NO")}, horde killed at {tKill:F1} s, back in the fight at {tBack:F1} s ({(tBack >= 0 ? "ok" : "NEVER RETURNED")}); floor patches: max {maxBlots} at once, tints [{string.Join(",", tints)}] (want web = violet)");
    }

    // Marshal Varga (the hospital map): the revolver and the cover. Records how often his knife swatted while the gun was in his hand (must be 0) and shoots the room every 6 s.
    static IEnumerator MarshalTest()
    {
        _case = "moves marshal"; Go("hospital"); yield return Idle(30); yield return Frames(30);
        var l = Lm(MarshalBoss.Lair); if (l == null) { Prof.Add("marshal: no Admissions Hall landmark on map 'hospital' (not tried)"); yield break; }
        var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y); Put(Player.Current, x + 8, y); var f = MarshalBoss.Spawn(x, y); var h = (HumanEnemy)f.Unit;
        var w = Stopwatch.StartNew(); int drawnFrames = 0, drawnDeflect = 0, firedAtStart = MarshalBoss.Fired; double nextShot = 5; int shots = 0; float minD = 99, maxD = 0;
        while (w.Elapsed.TotalSeconds < 45 && !f.Finished && !f.Broken)
        {
            Keep(); if (MarshalBoss.Drawn(h)) { drawnFrames++; if (Boss.Deflects(h)) drawnDeflect++; }
            float d = Mathf.Abs(f.Unit.X - Player.Current.X) + Mathf.Abs(f.Unit.Y - Player.Current.Y); minD = Mathf.Min(minD, d); maxD = Mathf.Max(maxD, d);
            if (w.Elapsed.TotalSeconds > nextShot && shots < 6) { nextShot += 6; shots++; Pic($"marshal_{shots}"); }
            yield return null;
        }
        Prof.Add($"marshal: 45 s in the hall, revolver drawn on {drawnFrames} frames, knife swatting while it was drawn on {drawnDeflect} of them (want 0), rounds fired {MarshalBoss.Fired - firedAtStart}, distance to the player {minD:F0}..{maxD:F0} tiles; cover not judged by the script, see marshal_*.png");
    }

    // The Scrap King (scrapyard): the scrap throw must show as a danger (red) telegraph.
    static IEnumerator KingThrowTest()
    {
        _case = "moves scrap king"; TestingGround.Start(); TestingGround.KingDuel(Player.Current); yield return Frames(60);
        Boss.Fight f = null; foreach (var ff in Boss.Fights) if (ff.Def == Boss.King) f = ff;
        if (f == null) { Prof.Add("scrap king: no fight found (not tried)"); yield break; }
        var w = Stopwatch.StartNew(); bool seen = false; string danger = "";
        while (w.Elapsed.TotalSeconds < 120 && !seen && !f.Finished && !f.Broken)
        {
            Keep(); var pk = Player.Current; if (Mathf.Abs(f.Unit.X - pk.X) + Mathf.Abs(f.Unit.Y - pk.Y) < 6 && ((int)(w.Elapsed.TotalSeconds * 2) % 2 == 0)) Put(pk, f.Unit.X + 7, f.Unit.Y);   // the throw needs 4..10 tiles
            if (f.Doing != null && f.Doing.Name == "Scrap throw") { seen = true; danger = $"Danger={f.Doing.Danger}, NoCounter={f.Doing.NoCounter}"; yield return Frames(3); Pic("king_throw_a"); yield return Frames(15); Pic("king_throw_b"); Prof.Add("scrap king draw: " + HazardSprites()); }
            yield return null;
        }
        Prof.Add($"scrap king: throw {(seen ? $"seen at {w.Elapsed.TotalSeconds:F0} s ({danger}), shot king_throw.png" : "NOT TRIGGERED in 120 s")}");
        try { TestingGround.Clear(); } catch { }
    }

    // The Mind Weaver: still between moves, shot from every side as reliably, frame rate in the web phase (phase 3, most strands).
    static IEnumerator WeaverTest()
    {
        _case = "weaver"; TestingGround.Start(); TestingGround.WeaverFight(Player.Current); yield return Frames(120);
        var f = WeaverBoss.Current; if (f == null || f.Unit == null) { Prof.Add("weaver: no fight (not tried)"); yield break; }
        var u = f.Unit; Pic("weaver_start");
        // 1. still: her position (tile + offset) over 20 s, started or not
        var (x0, y0) = Ballistics.Pos(u); float minx = x0, maxx = x0, miny = y0, maxy = y0; var w = Stopwatch.StartNew();
        while (w.Elapsed.TotalSeconds < 20) { Keep(); var (x, y) = Ballistics.Pos(u); minx = Mathf.Min(minx, x); maxx = Mathf.Max(maxx, x); miny = Mathf.Min(miny, y); maxy = Mathf.Max(maxy, y); yield return null; }
        Prof.Add($"weaver still: centre {x0:F2},{y0:F2}; over 20 s x {minx:F2}..{maxx:F2}, y {miny:F2}..{maxy:F2} (want a spread of 0)");
        // 2. hit width by direction: rounds from 6 tiles out, 3 heights, lateral offsets -4..4 step 0.1, at the player's pad
        var bodies = new List<ICombatant> { u }; var sh = Player.Current; (x0, y0) = Ballistics.Pos(u);
        var names = new[] { "from the east", "from the north-east", "from the north", "from the north-west", "from the west", "from the south-west", "from the south", "from the south-east" };
        for (int d = 0; d < 8; d++)
        {
            float ang = d * Mathf.PI / 4f, ux = -Mathf.Cos(ang), uy = -Mathf.Sin(ang), px = -uy, py = ux;   // the round flies towards her from direction ang
            var hits = new int[3]; float lo = 99, hi = -99; int n = 0, walls = 0;
            for (int hi_ = 0; hi_ < 3; hi_++) for (float lat = -4f; lat <= 4.001f; lat += 0.1f)
            {
                float sx = x0 - ux * 6f + px * lat, sy = y0 - uy * 6f + py * lat; float hh = new[] { 0.25f, 0.5f, 0.8f }[hi_];
                var hit = Ballistics.Trace(sh, sx, sy, ux, uy, 12f, hh, bodies);
                if (hit.Wall) walls++;
                if (hit.Unit == u) { hits[hi_]++; n++; lo = Mathf.Min(lo, lat); hi = Mathf.Max(hi, lat); }
            }
            Prof.Add($"weaver hit {names[d]}: {n} of 243 rounds hit (low {hits[0]}, mid {hits[1]}, high {hits[2]}), lateral {(n > 0 ? $"{lo:F1}..{hi:F1}" : "none")}, stopped by a wall {walls}");
        }
        // 3. phase 3 (the web): frame times for 25 s
        u.Hp = (int)(WeaverBoss.MaxHp * 0.35f); for (int i = 0; i < 3; i++) WeaverBoss.OnDamaged(u); yield return Frames(30);
        Put(Player.Current, WeaverBoss.HomeX - 9, WeaverBoss.HomeY); Pic("weaver_web_0");
        var times = new List<double>(); var fw = Stopwatch.StartNew(); var last = Stopwatch.StartNew(); double shotAt = 6; int sn = 0;
        while (fw.Elapsed.TotalSeconds < 25) { Keep(); u.Hp = Mathf.Max(u.Hp, 1); yield return null; times.Add(last.Elapsed.TotalMilliseconds); last.Restart(); if (fw.Elapsed.TotalSeconds > shotAt && sn < 3) { sn++; shotAt += 6; Pic("weaver_web_" + sn); } }
        times.Sort(); double mean = times.Average(), p99 = times[(int)(times.Count * 0.99)];
        Prof.Add($"weaver phase {f.Phase}: web strands {WeaverBoss.Threads.Count} threads, frames {times.Count} in 25 s, mean {mean:F1} ms, p99 {p99:F1} ms, worst {times.Last():F0} ms; shots weaver_web_*.png");
        try { TestingGround.Clear(); } catch { }
    }

    // Close shots of the Grinder (code-drawn mouth) and the Orderly (re-baked strips): the boss cases' shots are too dark and far to judge the sprite.
    static IEnumerator CloseUps()
    {
        foreach (var (id, start) in new (string, Action<Player>)[] { ("excavator", TestingGround.ExcavatorFight), ("orderly", p => TestingGround.OrderlyFight(p, true)) })
        {
            _case = "closeup " + id; TestingGround.Start(); start(Player.Current); yield return Frames(120);
            Boss.Fight f = null; foreach (var ff in Boss.Fights) if (!ff.Finished) f = ff;
            if (f == null) foreach (var m in EncounterState.Enemies) if (m is HumanEnemy hh && Boss.Of(hh) is Boss.Fight bf) f = bf;
            if (f == null) { Prof.Add($"closeup {id}: no fight (Boss.Fights {Boss.Fights.Count}, enemies {EncounterState.Enemies.Count}) (not tried)"); continue; }
            for (int k = 0; k < 4; k++)
            {
                Keep(); var u = f.Unit; Put(Player.Current, u.X - 4 + (k % 2) * 8, u.Y + 1); yield return Frames(45); Keep(); Pic($"closeup_{id}_{k}");
                yield return Wall(2.5);
            }
            Prof.Add($"closeup {id}: 4 shots closeup_{id}_*.png (boss at {f.Unit.X},{f.Unit.Y})");
            try { TestingGround.Clear(); } catch { }
        }
    }

    // The hive (the Orderly's fight): an empty tank must fill back while the trigger is up.
    static IEnumerator HiveTest()
    {
        _case = "moves hive"; TestingGround.Start(); TestingGround.OrderlyFight(Player.Current, true); yield return Frames(120);
        var p = Player.Current; if (!Swarm.Fuel.ContainsKey(p)) Swarm.GiveTorch(p);
        if (!Hive.Active) { Prof.Add("hive: not active after OrderlyFight (not tried)"); try { TestingGround.Clear(); } catch { } yield break; }
        if (!Swarm.Fuel.ContainsKey(p)) { Prof.Add("hive: the player has no torch in the fuel table (not tried)"); try { TestingGround.Clear(); } catch { } yield break; }
        Swarm.Fuel[p] = 0f; var w = Stopwatch.StartNew(); var seen = new List<string>(); double next = 3;
        while (w.Elapsed.TotalSeconds < 21) { Keep(); if (w.Elapsed.TotalSeconds > next) { next += 3; seen.Add(Swarm.Fuel.TryGetValue(p, out var v) ? v.ToString("F0") : "?"); } yield return null; }
        Pic("hive_refilled"); Prof.Add($"hive: tank emptied, fuel every 3 s: {string.Join(", ", seen)} (reserve {Swarm.Reserve}, +{Swarm.ReservePerSec}/s while the trigger is up; want it to climb to the reserve)");
        try { TestingGround.Clear(); } catch { }
    }

    static bool _idleTimedOut;
    static IEnumerator Idle(int n) { yield return Frames(n); var w = Stopwatch.StartNew(); _idleTimedOut = false; while (TacticalGridView.Loading) { if (w.Elapsed.TotalSeconds > 60) { _idleTimedOut = true; break; } yield return null; } }
    static IEnumerator Wall(double sec) { var w = Stopwatch.StartNew(); while (w.Elapsed.TotalSeconds < sec) yield return null; }

    // Same view on two commits: clear weather, noon, one fixed map list. Waits 6 s around each load so the game's 5-second [PERF] summary holds that one rebuild alone.
    static IEnumerator Compare()
    {
        foreach (var z in new[] { "reactor_core", "abandoned_city", "scrapyard", "perimeter", "quarry_basin" })
        {
            _case = "cmp " + z; yield return Wall(6);
            Atmosphere.Current = Weather.Clear; MacroState.Current.Hour = 12f;
            Debug.Log("[AUTOCHECK] cmp start " + z); Go(z); yield return Idle(30); yield return Wall(6);
            Debug.Log("[AUTOCHECK] cmp end " + z);
            try { Shot(Path.Combine(_out, "shots", "cmp_" + z + ".png")); } catch (Exception e) { Errors.Add("[cmp shot] " + e.Message); }
        }
    }


    // Roofs: a hash of every roof's pixels per map (equal hashes = same roofs on two commits), then the player walks into the biggest building: its roof must open, the others stay shut.
    static IEnumerator Roofs()
    {
        foreach (var z in new[] { "reactor_core", "abandoned_city", "scrapyard", "perimeter" })
        {
            _case = "roofs " + z; Atmosphere.Current = Weather.Clear; MacroState.Current.Hour = 12f;
            Go(z); yield return Idle(30); yield return Frames(60);
            var bs = RoofView.Buildings; ulong h = 1469598103934665603UL; int n = 0;
            foreach (var b in bs) { n++; if (b.Base == null) continue; foreach (var c in b.Base) h = (h ^ (ulong)(c.r | c.g << 8 | c.b << 16 | c.a << 24)) * 1099511628211UL; }
            RoofView.Building big = null; int tx = -1, ty = -1;
            foreach (var b in bs.OrderByDescending(b => b.W * b.H))   // the biggest building that has a free tile inside
            {
                for (int y = b.Y0; y <= b.Y1 && tx < 0; y++) for (int x = b.X0; x <= b.X1; x++) if (RoofView.IdMap[y * TerrainMap.Width + x] == b.Id && !TileRules.BlocksMovement(TerrainMap.Tiles[y, x].Type)) { tx = x; ty = y; break; }
                if (tx >= 0) { big = b; break; }
            }
            if (big == null) { Prof.Add($"roofs {z}: no building with a free tile ({n} roofs)"); continue; }
            var pl = Player.Current; float before = big.Alpha; pl.X = tx; pl.Y = ty; Rt.SetOffset(pl, 0f, 0f);
            yield return Frames(90);
            int others = 0; float maxOther = 0; foreach (var b in bs) if (b != big) { others++; if (b.Alpha > maxOther) maxOther = b.Alpha; }
            bool ok = big.Alpha < 0.05f && before > 0.9f;
            Prof.Add($"roofs {z}: {n} roofs, pixel hash {h:X16}; biggest building {big.W}x{big.H} alpha {before:F2} -> {big.Alpha:F2} after walking in ({(ok ? "ok" : "FAILED")})");
            try { Shot(Path.Combine(_out, "shots", "roofin_" + z + ".png")); } catch (Exception e) { Errors.Add("[roof shot] " + e.Message); }
        }
    }

    // Enter a zone 1, 5 and 10 frames after the previous load started, big to small and back, and right after New Game: no error, no hang, the right map at the end.
    static IEnumerator Races()
    {
        var pairs = new[] { ("reactor_core", "testing_ground"), ("abandoned_city", "chapel_crypt"), ("scrapyard", "pumping_basement"), ("testing_ground", "reactor_core"), ("reactor_core", "abandoned_city") };
        int bad = 0, n = 0;
        foreach (int delay in new[] { 1, 5, 10, 40, 100, 200, 400 })
            foreach (var (a, b) in pairs)
            {
                _case = $"race {a}->{b} after {delay} frames"; n++;
                Go(a); for (int k = 0; k < delay; k++) { Keep(); yield return null; } Go(b); yield return Idle(30);
                string want = MacroMapDatabase.MapOf(b); int w = TerrainMap.Width, h = TerrainMap.Height;
                bool ok = !_idleTimedOut && !TacticalGridView.Loading && TerrainMap.ZoneId == want && TerrainMap.Tiles.GetLength(1) == w && TerrainMap.Tiles.GetLength(0) == h;
                if (!ok) bad++;
                Prof.Add($"race {a} -> {b}, {delay} frames: {(ok ? "ok" : "FAILED")} (map {TerrainMap.ZoneId}, want {want}, {w}x{h}, hung {_idleTimedOut})");
                if (delay == 1) { try { Shot(Path.Combine(_out, "shots", $"race_{a}_{b}.png")); } catch { } }
            }
        _case = "race after new game";
        GameBootstrap.StartNewGame(new CharacterSpec(), null, false); yield return Frames(2); Go("chapel_crypt"); yield return Idle(30);
        bool ok2 = !_idleTimedOut && !TacticalGridView.Loading && TerrainMap.ZoneId == MacroMapDatabase.MapOf("chapel_crypt");
        Prof.Add($"race right after New Game -> chapel_crypt: {(ok2 ? "ok" : "FAILED")} (map {TerrainMap.ZoneId}, hung {_idleTimedOut})");
        Prof.Add($"races: {n} switches, {bad} failed, after-New-Game {(ok2 ? "ok" : "FAILED")}");
    }
    static void Go(string z) { MacroState.Current.CurrentZoneId = z; ZoneTravel.EnterZone(z); }

    // Options > Lighting = Low means GpuSun is false and the sun is baked into the ground, re-baked on the thread pool when the hour steps.
    // Sets Lighting2D.Quality directly (never PlayerPrefs: that registry value is shared with the real game) and puts it back.
    static IEnumerator LowLighting()
    {
        int oldQ = Lighting2D.Quality, oldOn = Lighting2D.On ? 1 : 0; Lighting2D.Quality = 0; Lighting2D.On = false;
        _case = "low-lighting setup";
        string[] outdoor = { "perimeter", "scrapyard", "abandoned_city", "quarry_basin" };
        Go("perimeter"); yield return Idle(60);
        Atmosphere.Current = Weather.Clear; MacroState.Current.Hour = 9f; yield return Idle(120);
        Prof.Add($"low lighting: Quality {Lighting2D.Quality}, GpuSun {WorldArt.GpuSun}, BakeKey {WorldArt.BakeKey()} (perimeter, clear, 09:00)");
        // 1. sun steps outdoors, and the interior maps for the record
        _case = "low sun steps perimeter";
        for (int i = 0; i < 8; i++) { int k = WorldArt.BakeKey(); MacroState.Current.Hour += 0.2f; yield return Frames(20); Prof.Add($"  step {i}: BakeKey {k} -> {WorldArt.BakeKey()}"); }
        yield return Idle(200);
        foreach (var z in new[] { "hospital_morgue", "secret_lab_gamma" })
        {
            _case = "low sun steps " + z; Go(z); yield return Idle(60); int k = WorldArt.BakeKey(); MacroState.Current.Hour += 0.5f; yield return Idle(120);
            Prof.Add($"low sun {z}: interior, BakeKey {k} -> {WorldArt.BakeKey()} (-1 = no sun here, so no re-bake)");
        }
        // 2. an opened locker stays open across sun re-bakes
        _case = "low locker";
        foreach (var z in new[] { "perimeter", "scrapyard", "abandoned_city", "scavengers_hub", "vanguard_barracks", "quarry_basin" })
        {
            Go(z); yield return Idle(60); Atmosphere.Current = Weather.Clear; MacroState.Current.Hour = 9f; yield return Idle(120);
            int fx = -1, fy = -1;
            for (int y = 0; y < TerrainMap.Height && fx < 0; y++) for (int x = 0; x < TerrainMap.Width; x++) { var t = TerrainMap.Tiles[y, x]; if (t != null && t.Look != null && DoorAnim.Furniture.ContainsKey(t.Look) && !t.Opened) { fx = x; fy = y; break; } }
            if (fx < 0) { Prof.Add($"locker: no furniture tile on {z}"); continue; }
            var tile = TerrainMap.Tiles[fy, fx]; string look = tile.Look; tile.Opened = true; TerrainMap.DirtyTiles.Add((fx, fy));
            yield return Idle(60);
            string before = TacticalGridView.StandingCell(fx, fy, out var st0) ? st0.Spr?.Name : "(no standing sprite)";
            for (int i = 0; i < 6; i++) { MacroState.Current.Hour += 0.2f; yield return Frames(25); }
            yield return Idle(200);
            string after = TacticalGridView.StandingCell(fx, fy, out var st1) ? st1.Spr?.Name : "(no standing sprite)";
            Prof.Add($"locker on {z} at {fx},{fy} (look {look}): Opened {tile.Opened}; sprite before sun steps '{before}', after '{after}' -> {(before == after && tile.Opened ? "still open" : "CHANGED")}");
            break;
        }
        // 3. quick map switching, one of them right after a sun step
        _case = "low quick switching";
        for (int round = 0; round < 3; round++)
            foreach (var z in outdoor)
            {
                MacroState.Current.Hour += 0.2f; Go(z); yield return Frames(2 + round); MacroState.Current.Hour += 0.2f; yield return Frames(1);
            }
        yield return Idle(300);
        Prof.Add($"quick switching done: Loading {TacticalGridView.Loading}");
        Lighting2D.Quality = oldQ; Lighting2D.On = oldOn == 1; _case = "done";
    }


    static void Finish(int code)
    {
        var sb = new StringBuilder("# Auto check report\n\n");
        lock (Lock)
        {
            sb.Append($"Console errors: {Errors.Count} | freezes: {Hitches.Count}\n\n## Freezes\n");
            foreach (var h in Hitches.Distinct()) sb.Append("- " + h + "\n");
            sb.Append("\n## Console errors (grouped)\n");
            foreach (var g in Errors.GroupBy(e => e.Split('\n')[0]).OrderByDescending(g => g.Count())) sb.Append($"- x{g.Count()} {g.Key}\n  {g.First().Split('\n').Last()}\n");
            sb.Append("\n## Profiler: the slow frames\n" + string.Join("\n", Prof) + "\n");
            sb.Append("\n## Every case\n| kind | id | load ms | until ready ms | worst frame ms | screenshot | exception |\n|-|-|-|-|-|-|-|\n" + string.Join("\n", Rows) + "\n");
        }
        File.WriteAllText(Path.Combine(_out, "report.md"), sb.ToString());
        EditorApplication.Exit(code);
    }
}
