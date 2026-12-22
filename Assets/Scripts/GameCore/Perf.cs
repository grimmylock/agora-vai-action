// 2026-11-24 (Yan: survival mode "stutters A LOT, even with nothing happening on screen"): a hitch finder, since nothing here can be profiled without Unity. Wrap a part of the frame in `using (Perf.Sec("name"))`;
// any section that takes longer than SlowMs prints one line to the Console (UnityEngine.Debug.Log, "[PERF] name 14.2 ms") and the game log's tail, at most a few a second. Costs a Stopwatch read per section.
using System.Collections.Generic;
using System.Diagnostics;

namespace GameCore
{
    public static class Perf
    {
        public const double SlowMs = 6.0;
        static readonly Stopwatch Clock = Stopwatch.StartNew();
        static double _quietUntil;
        public static bool On = true;
        /// <summary>2026-11-29, phase 1 of the shadows scope: besides the slow-section lines, every section's call count, average and worst time, plus the frame times, are printed as ONE line every 5 s. Set `Perf.Summary = false` to silence it.</summary>
        public static bool Summary = true;
        static readonly Dictionary<string, Stat> Stats = new Dictionary<string, Stat>();
        struct Stat { public double Sum, Max; public int N; }
        static double _nextReport = 5000.0, _fSum, _fMax; static int _frames, _over33, _over50, _over100; static int _gc0, _gc1, _gc2; static long _alloc;
        /// <summary>Harness only: set to GC.GetAllocatedBytesForCurrentThread; every section then also logs the bytes it allocated (see PERFALLOC=1), the number that decides GC pauses.</summary>
        public static System.Func<long> AllocProbe; static readonly Dictionary<string, long> Allocs = new Dictionary<string, long>();
        public static void AddAlloc(string name, long bytes) { Allocs.TryGetValue(name, out var b); Allocs[name] = b + bytes; }
        public static string DumpAlloc() { var sb = new System.Text.StringBuilder(); var l = new List<KeyValuePair<string, long>>(Allocs); l.Sort((a, b) => b.Value.CompareTo(a.Value)); foreach (var kv in l) sb.Append(kv.Key).Append(' ').Append(kv.Value / 1024).Append(" KB; "); Allocs.Clear(); return sb.ToString(); }
        /// <summary>2026-12-08 (Yan: "unbearable stutter", [PERF] windows with 3-4 s frames and nothing in the per-section list to blame): every section's time within ONE frame is kept, and when a frame comes in over HitchMs the next Frame() call
        /// prints it as ONE line: the frame's time, its sections biggest first, how much of the frame ran in NO section (rendering, URP lights/shadows, the engine, a GC pause), the GC counts and the heap. Read that line first.</summary>
        public const double HitchMs = 100.0;
        static readonly Dictionary<string, double> FrameSecs = new Dictionary<string, double>(), LastSecs = new Dictionary<string, double>(); static int _hGc0, _hGc1, _hGc2;
        static void HitchLine(double frameMs)
        {
            foreach (var kv in LastSecs) { FrameSecs.TryGetValue(kv.Key, out var cur); if (kv.Value > cur) FrameSecs[kv.Key] = kv.Value; }   // 2026-12-22: Frame() runs mid-frame (PlayerController.Update), so the slow frame's earlier sections (TacticalGridView.Rebuild) were in the previous call's set and the line blamed "no section"
            var l = new List<KeyValuePair<string, double>>(FrameSecs); l.Sort((x, y) => y.Value.CompareTo(x.Value));
            var sb = new System.Text.StringBuilder("[PERF] HITCH " + frameMs.ToString("F0") + " ms frame. In sections: ");
            for (int i = 0; i < l.Count && i < 8; i++) sb.Append(l[i].Key).Append(' ').Append(l[i].Value.ToString("F1")).Append(" ms; ");
            double top = l.Count > 0 ? l[0].Value : 0;   // (sections nest - the biggest one is the whole Update - so "outside" is the frame minus the biggest top-level one, an estimate)
            int g0 = System.GC.CollectionCount(0), g1 = System.GC.CollectionCount(1), g2 = System.GC.CollectionCount(2);
            sb.Append("| about ").Append(System.Math.Max(0.0, frameMs - top).ToString("F0")).Append(" ms ran outside any section (rendering / lights / shadows / the engine / GC) | GC +").Append(g0 - _hGc0).Append("/").Append(g1 - _hGc1).Append("/").Append(g2 - _hGc2).Append(", heap ").Append(System.GC.GetTotalMemory(false) / 1048576).Append(" MB");
            _hGc0 = g0; _hGc1 = g1; _hGc2 = g2;
            UnityEngine.Debug.LogWarning(sb.ToString());
        }
        static void Add(string name, double ms) { Stats.TryGetValue(name, out var st); st.Sum += ms; st.N++; if (ms > st.Max) st.Max = ms; Stats[name] = st; }
        /// <summary>Call once per frame with the real (unscaled) frame time.</summary>
        public static void Frame(float dt)
        {
            if (!On || !Summary) return;
            double ms = dt * 1000.0; if (ms > HitchMs) HitchLine(ms); LastSecs.Clear(); foreach (var kv in FrameSecs) LastSecs[kv.Key] = kv.Value; FrameSecs.Clear(); _frames++; _fSum += ms; if (ms > _fMax) _fMax = ms; if (ms > 33.4) _over33++; if (ms > 50) _over50++; if (ms > 100) _over100++;
            double now = Clock.Elapsed.TotalMilliseconds; if (now < _nextReport || _frames < 30) return;
            _nextReport = now + 5000.0;
            var parts = new List<KeyValuePair<string, Stat>>(Stats); parts.Sort((a, b) => b.Value.Sum.CompareTo(a.Value.Sum));
            var sb = new System.Text.StringBuilder("[PERF] 5 s: " + _frames + " frames, avg " + (_fSum / _frames).ToString("F1") + " ms, worst " + _fMax.ToString("F0") + " ms, over 33 ms: " + _over33 + ", over 50: " + _over50 + ", over 100: " + _over100 + " | per frame: ");
            for (int i = 0; i < parts.Count && i < 9; i++) { var st = parts[i].Value; sb.Append(parts[i].Key).Append(' ').Append((st.Sum / _frames).ToString("F2")).Append(" ms (").Append(st.N).Append(" calls, worst ").Append(st.Max.ToString("F1")).Append(") ; "); }
            UnityEngine.Debug.Log(sb.ToString());
            int g0 = System.GC.CollectionCount(0), g1 = System.GC.CollectionCount(1), g2 = System.GC.CollectionCount(2); long al = System.GC.GetTotalMemory(false);
            UnityEngine.Debug.Log("[PERF] GC in those 5 s: gen0 " + (g0 - _gc0) + ", gen1 " + (g1 - _gc1) + ", gen2 " + (g2 - _gc2) + "; managed heap " + (al / 1048576) + " MB (" + ((al - _alloc) / 1024) + " KB change)");
            _gc0 = g0; _gc1 = g1; _gc2 = g2; _alloc = al;
            Stats.Clear(); _frames = _over33 = _over50 = _over100 = 0; _fSum = _fMax = 0;
        }

        /// <summary>Harness: every section's total ms / worst ms / calls since the last call, then cleared.</summary>
        public static string Dump() { var sb = new System.Text.StringBuilder(); foreach (var kv in Stats) sb.Append(kv.Key).Append(" ").Append(kv.Value.Sum.ToString("F0")).Append("/").Append(kv.Value.Max.ToString("F1")).Append("/").Append(kv.Value.N).Append("  "); Stats.Clear(); return sb.ToString(); }

        public readonly struct Scope : System.IDisposable
        {
            readonly string _name; readonly double _t0; readonly long _a0;
            public Scope(string name) { _name = name; _t0 = Clock.Elapsed.TotalMilliseconds; _a0 = AllocProbe != null ? AllocProbe() : 0; }
            public void Dispose()
            {
                if (!On) return;
                if (AllocProbe != null) AddAlloc(_name, AllocProbe() - _a0);
                double now = Clock.Elapsed.TotalMilliseconds, ms = now - _t0;
                if (Summary) { Add(_name, ms); FrameSecs.TryGetValue(_name, out var fs); FrameSecs[_name] = fs + ms; }
                if (ms < SlowMs || now < _quietUntil) return;
                _quietUntil = now + 250.0;                                   // a few lines a second at most
                UnityEngine.Debug.Log("[PERF] " + _name + " " + ms.ToString("F1") + " ms");
            }
        }
        public static Scope Sec(string name) => new Scope(name);
    }
}
