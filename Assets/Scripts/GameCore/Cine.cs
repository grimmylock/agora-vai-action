// 2026-12-07 (CUTSCENES_DESIGN.md, Yan: toolkit first, then "Taken"'s door as the pilot): one small scene runner. A scene is a list of beats on a clock; it replaces the stage counters of DoorScene and friends.
//  - Beat.Do runs on EVERY machine (camera, bars, fade, sounds: pure visuals); Beat.HostDo only on the host (world changes, lines, saves). Both fire once, in time order.
//  - Co-op (built in, not a follow-up): the host puts (scene id, elapsed) in the snapshot (Write/Read, 3 bytes); a client starts the same scene from the same list and runs its own clock for the camera, the bars and
//    the fade, resyncing when it drifts. Actors are the host's units (they already reach clients as mirrors); lines go through the log, which already syncs.
//  - Skip: everyone alive holds ESC for HoldSeconds (Yan: "everyone holds"); a joined player's hold travels in Rt.Input.Skip. A skip fires the host beats still to come (so the alarm still starts), then ends.
//  - No prompts yet: Yan said the card swipe is cutscene only. A later prompt beat would read the actor's Rt.Input.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class Cine
    {
        public class Beat { public float At; public Action Do, HostDo; }
        public class Scene
        {
            public string Id; public float Length; public Action Begin, End; public Func<Player, Rt.Input?> Script; public Func<(float x, float y)?> Face; public List<Beat> Beats = new List<Beat>();     // Begin / End: host only
            public Scene Add(float at, Action everywhere, Action hostOnly = null) { Beats.Add(new Beat { At = at, Do = everywhere, HostDo = hostOnly }); Beats.Sort((a, b) => a.At.CompareTo(b.At)); return this; }
        }

        public const float HoldSeconds = 1.2f;
        static List<Scene> _known;
        public static List<Scene> Known => _known ?? (_known = NewKnown());   // the wire id of a scene is its place in this list + 1: add new scenes at the END (same order on every machine)
        static List<Scene> NewKnown() { var l = new List<Scene> { Tier2Story.DoorScene }; Tier5Story.Register(l); Tier6Story.Register(l); Tier7Story.Register(l); return l; }
        static Scene _cur; static float _t0, _hold; static int _next;
        public static bool Active => _cur != null;
        public static string CurId => _cur?.Id; public static float Elapsed => _cur == null ? 0f : Time.time - _t0;     // for views that draw a scene's props
        public static float SkipShare => Mathf.Clamp01(_hold / HoldSeconds);
        public static int Held, Needed;                                            // for the "SKIP 1/3" label

        public static void Reset() { _cur = null; _hold = 0f; }

        /// <summary>Host (or solo): play a scene now.</summary>
        public static Player Actor;                                                // who the scene is about (the player who pressed E): the one who walks to the reader; the others stand still
        public static void Play(Scene s, Player actor = null) { Actor = actor; Open(s, 0f); s.Begin?.Invoke(); }
        /// <summary>Host: the scene's own controls for a player (walk to a spot, face a point); null = stands still as in any cutscene.</summary>
        public static Rt.Input? ScriptFor(Player p) => _cur != null && p != null && p == Actor && !Net.Client ? _cur.Script?.Invoke(p) : null;
        /// <summary>Every machine: where the actor looks while the scene runs (the view uses it in place of the mouse).</summary>
        public static (float x, float y)? FaceOf(ICombatant u) => _cur != null && u != null && u == Actor ? _cur.Face?.Invoke() : null;

        // catchUp (a client joining the scene late): the visual beats already past still run, so the camera and bars are right.
        // shortcut: past sounds replay too, only for a client that connects mid-scene; mark sound beats "late-safe" if that ever matters.
        static void Open(Scene s, float elapsed, bool catchUp = false) { _cur = s; _t0 = Time.time - elapsed; _next = 0; _hold = 0f; while (_next < s.Beats.Count && s.Beats[_next].At < elapsed - 0.001f) { if (catchUp) s.Beats[_next].Do?.Invoke(); _next++; } }

        /// <summary>The camera frame every scene uses: locked on a tile point at a zoom, with the bars.</summary>
        public static void Cam(float x, float y, float half, float rate = 3f) { Story.CamLock = (x, y); Story.CamHalf = half; Story.CamRate = rate; Story.Letterbox = true; }

        static void Finish(bool host) { var s = _cur; _cur = null; _hold = 0f; if (host) s?.End?.Invoke(); }

        /// <summary>Every frame on every machine. `host`: this machine runs the world (solo or co-op host).</summary>
        public static void Tick(float now, bool host)
        {
            if (_cur == null) return;
            var s = _cur; float t = now - _t0;
            Story.CutsceneUntil = now + 0.4f; Story.Letterbox = true;                 // players stand still (PlayerController); the bars stay up
            while (_next < s.Beats.Count && s.Beats[_next].At <= t) { var b = s.Beats[_next++]; b.Do?.Invoke(); if (host) b.HostDo?.Invoke(); }
            if (!host) return;                                                         // a client's scene ends when the snapshot says so
            if (SkipHeld()) _hold += Time.deltaTime; else _hold = 0f;
            if (_hold >= HoldSeconds) { for (; _next < s.Beats.Count; _next++) s.Beats[_next].HostDo?.Invoke(); Finish(true); return; }
            if (t >= s.Length) Finish(true);
        }

        /// <summary>Everyone alive must hold ESC (the host's own key, and each joined player's Rt.Input.Skip).</summary>
        static bool SkipHeld()
        {
            var live = Player.All.Where(p => p != null && p.IsAlive()).ToList(); Needed = live.Count; Held = 0;
            foreach (var p in live) if (p == Player.Current ? LocalSkip : Rt.Remote.TryGetValue(p, out var i) && i.Skip) Held++;
            return Needed > 0 && Held == Needed;
        }
        public static bool LocalSkip;                                                  // set by PlayerController from the keyboard each frame

        // ---------------- the snapshot: 3 bytes (scene id, 0 = none; elapsed in 10 ms); the actor travels in NetWorld.WriteScene ----------------

        public static void Write(BinaryWriter w) { w.Write((byte)(_cur == null ? 0 : Known.IndexOf(_cur) + 1)); w.Write((ushort)Mathf.Clamp(Mathf.RoundToInt((Time.time - _t0) * 100f), 0, 65535)); }
        public class NetIn { public int Id; public float T; }
        public static NetIn Read(BinaryReader r) => new NetIn { Id = r.ReadByte(), T = r.ReadUInt16() / 100f };

        /// <summary>Client: what the host says is playing. A new scene starts from the host's elapsed time; a running one only resyncs when it drifts more than 0.3 s.</summary>
        public static void Mirror(NetIn n)
        {
            if (n == null) return;
            if (n.Id == 0 || n.Id > Known.Count) { if (_cur != null) { Finish(false); Story.CineEnd(); } return; }
            var s = Known[n.Id - 1];
            if (_cur != s) { Open(s, n.T, true); return; }
            if (Mathf.Abs((Time.time - _t0) - n.T) > 0.3f) _t0 = Time.time - n.T;
        }
    }
}
