// Elder Gaunt baseline recording (2026-12-24): every move forced once in the real cavern, the real camera, flashlight aimed at him, 30 fps of game time, one folder of JPG frames + log.csv per move.
// Run: AUTOCHECK_PHASES=gauntrec AUTOCHECK_ONLY=none (GAUNTREC=clip1,clip2 limits it). Saves go to a temp folder, never the real save folder.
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
using UnityEngine.InputSystem.LowLevel;

public static partial class AutoCheck
{
    const BindingFlags Priv = BindingFlags.NonPublic | BindingFlags.Static;
    static void Gb(string field, object v) => typeof(GauntBoss).GetField(field, Priv).SetValue(null, v);
    static void GbCall(string method, params object[] a) => typeof(GauntBoss).GetMethod(method, Priv).Invoke(null, a);
    static Mouse _mouse;

    // Writing the mouse from the editor's update goes to the editor's buffers, so it is written again inside the game's own input update.
    static ICombatant _aimAt; static bool _hooked;
    static void AimAt(ICombatant e)
    {
        _aimAt = e; _aimPoint = null; if (_hooked) return; _hooked = true;
        InputSystem.onAfterUpdate += () =>
        {
            var cam = Camera.main; if (cam == null || _aimAt == null || _mouse == null || InputState.currentUpdateType != InputUpdateType.Dynamic) return;
            var (x, y) = _aimPoint ?? Ballistics.Pos(_aimAt);
            InputState.Change(_mouse.position, (Vector2)cam.WorldToScreenPoint(new Vector3(x, -y, 0f)));
        };
    }

    static void Grab(string path, RenderTexture rt, Texture2D tex)
    {
        foreach (var cam in Camera.allCameras.OrderBy(c => c.depth)) { var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old; }
        var prev = RenderTexture.active; RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply(); RenderTexture.active = prev;
        File.WriteAllBytes(path, tex.EncodeToJPG(92));
    }

    // A rock between the Elder and somewhere to stand, so the charge has a boulder to burst.
    static bool BehindRock(Mutant e, out int px, out int py)
    {
        px = py = 0; var best = float.MaxValue;
        for (int y = e.Y - 10; y <= e.Y + 10; y++) for (int x = e.X - 14; x <= e.X + 6; x++)
        {
            var t = TerrainMap.GetTile(x, y); if (t == null || t.Type != TileType.HardCover || t.Look != "rock") continue;
            float dx = x - e.X, dy = y - e.Y, d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 4f || d > 12f) continue;
            int bx = Mathf.RoundToInt(x + dx / d * 1.6f), by = Mathf.RoundToInt(y + dy / d * 1.6f); if (!TerrainMap.CanEnterTile(bx, by) || TerrainMap.GetTile(bx, by).Type == TileType.HardCover) continue;
            if (Mathf.Abs(d - 7f) < best) { best = Mathf.Abs(d - 7f); px = bx; py = by; }
        }
        return best < float.MaxValue;
    }

    class Move { public string Name; public float Hp = 1f; public int Phase; public float Dist = 7f, Seconds = 4f; public bool Intro, Stay, Rock, Dark, Low, Friend; public int Glow = -1; public Action<Mutant> Go; }

    static IEnumerator GauntRec()
    {
        SaveSystem.Root = Path.Combine(Path.GetTempPath(), "autocheck_saves");
        _mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>(); _mouse.MakeCurrent(); if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>();
        var moves = new List<Move> {
            new Move { Name = "01_intro", Intro = true, Seconds = 5f },
            new Move { Name = "20_glow_none", Seconds = 7.5f, Glow = 0 }, new Move { Name = "21_glow_on_him", Seconds = 7.5f, Glow = 1 }, new Move { Name = "22_glow_spots", Seconds = 7.5f, Glow = 2 },
            new Move { Name = "23_glow_both", Seconds = 7.5f, Glow = 3, Friend = true }, new Move { Name = "24_glow_both_alone", Seconds = 7.5f, Glow = 3 },
            new Move { Name = "00_dark", Dist = 6f, Seconds = 6f, Dark = true },
            new Move { Name = "13_rake_low", Seconds = 4f, Low = true, Go = e => GbCall("Rake", e, Player.Current, Time.time) },
            new Move { Name = "14_friend_host", Dist = 5f, Seconds = 8f, Friend = true, Go = e => GbCall("Rake", e, Player.Current, Time.time) },
            new Move { Name = "02_claw_2hit_p1", Dist = 1.4f, Stay = true, Seconds = 5f },
            new Move { Name = "03_rake_p1", Seconds = 4f, Go = e => GbCall("Rake", e, Player.Current, Time.time) },
            new Move { Name = "04_burrow_pack_p1", Seconds = 5f, Go = e => GbCall("Burrow", e, Time.time) },
            new Move { Name = "05_horde_75", Hp = 0.74f, Phase = 0, Seconds = 7f },
            new Move { Name = "06_claw_3hit_echo_p2", Hp = 0.7f, Phase = 1, Dist = 1.4f, Stay = true, Seconds = 6f },
            new Move { Name = "07_charge_boulder_p2", Hp = 0.7f, Phase = 1, Rock = true, Seconds = 5f, Go = e => GbCall("StartCharge", e, Player.Current, Time.time) },
            new Move { Name = "08_horde_roar_40", Hp = 0.39f, Phase = 1, Seconds = 7f },
            new Move { Name = "09_claw_4hit_slam_p3", Hp = 0.35f, Phase = 2, Dist = 1.4f, Stay = true, Seconds = 7f },
            new Move { Name = "10_charge_crash_p3", Hp = 0.35f, Phase = 2, Dist = -5f, Seconds = 7f, Go = e => GbCall("StartCharge", e, Player.Current, Time.time) },
            new Move { Name = "11_double_ring_p3", Hp = 0.35f, Phase = 2, Dist = 3f, Seconds = 4.5f, Go = e => GbCall("DoubleRing", e, Time.time) },
            new Move { Name = "12_death", Hp = 0.05f, Phase = 2, Dist = 5f, Seconds = 5f, Go = e => e.Hp = 0 },
        };
        var only = Environment.GetEnvironmentVariable("GAUNTREC");
        int W = 1440, H = 1080; var rt = new RenderTexture(W, H, 24); var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
        int was = Lighting2D.Quality;
        foreach (var m in moves)
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(m.Name)) continue;
            _case = "gauntrec " + m.Name; Time.captureFramerate = 0;
            var dir = Path.Combine(_out, "rec", m.Name); Directory.CreateDirectory(dir);
            if (m.Low) { Lighting2D.Quality = 0; Lighting2D.On = false; }
            Player friend = null;
            if (m.Glow >= 0) { UnityEngine.Random.InitState(7); }
            Tier3Annex.StartBossTest(m.Hp); bool wave = m.Name.Contains("horde"); if (GauntBoss.Current != null) Gb("_phase", wave ? 2 : m.Phase); yield return Idle(20);
            var w = System.Diagnostics.Stopwatch.StartNew(); while (GauntBoss.Current == null && w.Elapsed.TotalSeconds < 20) yield return null;
            var el = GauntBoss.Current; if (el == null) { Prof.Add($"gauntrec {m.Name}: the fight did not start"); continue; }
            var p = Player.Current;
            // phase as asked, and none of his own timed moves unless this clip forces it
            Gb("_phase", m.Phase); foreach (var f in new[] { "_nextRake", "_nextCharge", "_nextSlam", "_nextBurrow", "_next" }) Gb(f, 1e9f);
            Time.captureFramerate = 30;
            if (!m.Intro)
            {
                var up = ElderClips.Seconds("rise"); for (int i = 0; i < (int)((up + 1.5f) * 30); i++) { Keep(); Put1(p, el, m.Dist + Mathf.Sign(m.Dist) * 5f); AimAt(el); yield return null; }
                if (m.Rock && BehindRock(el, out var rx, out var ry)) Put(p, rx, ry); else { if (m.Rock) Prof.Add($"gauntrec {m.Name}: no boulder placement found"); Put1(p, el, m.Dist); }
                for (int i = 0; i < (m.Go != null ? 2 : 20) && !m.Stay; i++) { Keep(); AimAt(el); yield return null; }
            }
            else Put1(p, el, m.Dist);
            if (m.Friend) { friend = Player.Join(); Put(friend, p.X, p.Y + 2); ByOwner()[1UL] = friend; _wire.Clear(); Net.Link = new FakeLink(); Net.Mode = Net.Role.Host; }
            Prof.Add($"gauntrec {m.Name}: lighting quality {Lighting2D.Quality} (0 Low, 1 Medium, 2 High)");
            int gx = 0, gy = 0;
            if (m.Glow >= 0)
            {
                var glow = typeof(GauntBoss).Assembly.GetType("GameCore.GauntGlow");   // by reflection: builds without the lighting options must still compile
                if (glow != null) { glow.GetField("OnHim").SetValue(null, (m.Glow & 1) != 0); glow.GetField("Spots").SetValue(null, (m.Glow & 2) != 0); }
                var a = TerrainMap.Landmarks.Find(l => l.Name == Tier3Annex.Arena); (gx, gy) = TerrainMap.FindNearestEnterable(a.X, a.Y);
                el.X = gx; el.Y = gy; Rt.SetOffset(el, 0f, 0f); var (qx, qy) = TerrainMap.FindNearestEnterable(gx - 7, gy); Put(p, qx, qy); if (friend != null) Put(friend, qx, qy + 2);
                var far = typeof(TacticalGridView).GetField("CameraMaxHalfHeightTiles", Priv); typeof(TacticalGridView).GetField("_zoom", Priv).SetValue(null, (float)far.GetRawConstantValue());
                for (int i = 0; i < 90; i++) { Keep(); el.X = gx; el.Y = gy; Rt.SetOffset(el, 0f, 0f); AimAt(el); yield return null; }
                Prof.Add($"gauntrec {m.Name}: lighting options available {glow != null}, view half height {Camera.main.orthographicSize}");
            }
            if (Environment.GetEnvironmentVariable("GAUNTGLOW") == "1" && m.Glow < 0)
            {
                var glow = typeof(GauntBoss).Assembly.GetType("GameCore.GauntGlow"); glow?.GetField("OnHim").SetValue(null, true);
                Prof.Add($"gauntrec {m.Name}: light on him forced on: {glow != null}");
            }
            var inv = System.Globalization.CultureInfo.InvariantCulture; var log = new StringBuilder("frame,t,pose,attack,elder_hp,player_hp,hazards\n"); bool forced = false; float t0 = Time.time;
            for (int i = 0; i < (int)(m.Seconds * 30); i++)
            {
                if (i == 15 && wave) Gb("_phase", m.Phase);
                if (i == 6 && m.Go != null && !forced) { forced = true; try { m.Go(el); } catch (Exception e) { Errors.Add($"[gauntrec {m.Name}] " + e); } }
                if (p.IsAlive()) p.Hp = p.MaxHp;
                if (m.Stay && !MutantAttack.Playing(el) && Vector2.Distance(new Vector2(p.X, p.Y), new Vector2(el.X, el.Y)) > 2.2f) Put1(p, el, m.Dist);
                AimAt(el);
                if (m.Glow >= 0) { if (i < 135) { el.X = gx; el.Y = gy; Rt.SetOffset(el, 0f, 0f); } if (i >= 45) AimOff(el, 55f); if (i == 135) GbCall("Rake", el, p, Time.time); }
                if (m.Dark && i >= 60) { if (i == 120) p.FlashlightOn = false; AimOff(el, 55f); }
                if (m.Friend && m.Glow < 0 && i == 120) GbCall("DoubleRing", el, Time.time);
                if (friend != null) { friend.Hp = friend.MaxHp; _frame = i; if (i % 3 != 2) _wire.Add((i, Net.EncodeSnapshot())); }
                yield return null;
                Grab(Path.Combine(dir, $"f{i:D4}.jpg"), rt, tex);
                string pose = ""; try { pose = Gaunt.Pose(el) ?? ""; } catch { }
                var (ex, ey) = Ballistics.Pos(el); var cam = Camera.main; var sp = cam.WorldToViewportPoint(new Vector3(ex, -ey, 0f));
                log.Append(FormattableString.Invariant($"{i},{(Time.time - t0):F3},{pose},{(MutantAttack.Playing(el) ? "combo" : "")},{el.Hp},{p.Hp},\""));
                foreach (var h in Hazards.All) log.Append(FormattableString.Invariant($"{h.Kind}:{h.Shape}:{(h.TautAt - Time.time):F3};"));
                log.Append(FormattableString.Invariant($"\",{sp.x:F3},{sp.y:F3},{cam.orthographicSize:F2}\n"));
            }
            var mt = Rt.MouseTile(Mouse.current); Prof.Add($"gauntrec {m.Name}: mouse tile {mt}, look {Rt.Me.Look}, elder {Ballistics.Pos(el)}");
            File.WriteAllText(Path.Combine(dir, "log.csv"), log.ToString());
            Prof.Add($"gauntrec {m.Name}: {(int)(m.Seconds * 30)} frames, elder at {el.X},{el.Y}, player at {p.X},{p.Y}");
            if (m.Dark) p.FlashlightOn = true;
            if (m.Low) { Lighting2D.Quality = was; Lighting2D.On = was > 0; }
            if (friend != null) yield return FriendReplay(el.Name, rt, tex, (int)(m.Seconds * 30));
        }
        Time.captureFramerate = 0; UnityEngine.Object.DestroyImmediate(rt); SaveSystem.Root = null;
    }

    static void AimOff(ICombatant e, float degrees)
    {
        var (px, py) = Ballistics.Pos(Player.Current); var (x, y) = Ballistics.Pos(e); var v = Quaternion.Euler(0, 0, degrees) * new Vector3(x - px, y - py, 0);
        _aimPoint = (px + v.x, py + v.y);
    }
    static (float x, float y)? _aimPoint;

    // The joined friend's view: the host run's snapshots fed to this same process as a client (player 1), no relay session.
    static readonly List<(int frame, byte[] data)> _wire = new List<(int, byte[])>(); static int _frame;
    static Dictionary<ulong, Player> ByOwner() => (Dictionary<ulong, Player>)typeof(Net).GetField("ByOwner", Priv).GetValue(null);
    class FakeLink : INetLink
    {
        public void Host(Action<string> onCode, Action<string> onError) { }
        public void Join(string code, Action onJoined, Action<string> onError) { }
        public void Stop() { }
        public ulong LocalId => 1UL;
        public void SendToHost(byte[] data) { }
        public void SendToClients(byte[] data) { }
    }

    static IEnumerator FriendReplay(string elder, RenderTexture rt, Texture2D tex, int frames)
    {
        var dir = Path.Combine(_out, "rec", "15_friend_view"); Directory.CreateDirectory(dir);
        _case = "gauntrec friend view";
        ByOwner().Clear(); while (Player.All.Count > 1) Player.All.RemoveAt(1);
        ZoneTravel.EnterZone("bonfire_village"); Net.BecomeClient(); yield return Idle(10);
        int k = 0, found = 0;
        for (int i = 0; i < frames; i++)
        {
            while (k < _wire.Count && _wire[k].frame <= i) { try { Net.OnSnapshot(_wire[k].data); } catch (Exception e) { Errors.Add("[friend view] " + e); } k++; }
            var g = EncounterState.Enemies.FirstOrDefault(x => x.Name == elder); if (g != null) { found++; AimAt(g); }
            yield return null;
            Grab(Path.Combine(dir, $"f{i:D4}.jpg"), rt, tex);
        }
        Prof.Add($"gauntrec friend view: {_wire.Count} snapshots, elder seen on the client in {found}/{frames} frames, players {Player.All.Count}, map {TerrainMap.ZoneId}");
        Net.Mode = Net.Role.Off; Net.Link = null; Net.Reset();
    }

    // Stand `dist` tiles from him on the side the player comes in from (west), on the nearest tile that can be entered.
    static void Put1(Player p, Mutant e, float dist)
    {
        var (x, y) = TerrainMap.FindNearestEnterable(e.X - Mathf.RoundToInt(dist), e.Y); Put(p, x, y);
    }
}
