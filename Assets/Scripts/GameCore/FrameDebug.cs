// 2026-12-06 (Yan: mutant and boss hitboxes and animation sync, "the Orderly doesn't line up", sprites that "bug a lot between their animations and almost never finish the full cycle"):
// the hitbox and frame debug view of the Testing Ground. F12 (editor / dev build, or the Testing Ground panel) turns it on. It is view-side only: nothing here changes a fight, a hit or a save,
// and nothing is networked, so in co-op each screen shows the enemies it draws (a client sees mirrors) and the keys act on the local screen only.
//  - every live enemy: its hit volumes (the F6 bands), a white line where the HIT model puts its feet (Ballistics.Pos + FeetBelow), a cyan cross where its sprite is anchored (the pivot, the tile's centre),
//    a grey box round the picture, the lowest opaque row of the picture as a green line (where its feet are DRAWN); a magenta box while the frame that lands the blow is up;
//  - the enemy nearest the mouse is the TARGET: the HUD line (FrameDebugHud) tells its clip and frame, how far the hit feet lie from the drawn feet, how the feet and the middle of this picture drift from the
//    stand picture, and how its last clips ended (a clip that was left before its last frame is "CUT": the jitter between animations);
//  - frame stepping: `,` and `.` pin the target on its previous / next frame of the clip it is playing (the animation code goes on underneath, the picture is held), `[` and `]` change clip, `/` lets it go.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class FrameDebug
    {
        public static bool On;
        /// <summary>The mouse in world space (TacticalGridView sets it every frame; null when no mouse or a menu is open).</summary>
        public static Vector3? Cursor;
        public static ICombatant Target;

        /// <summary>One strip a body can be drawn from: the frames, the one the blow lands on (-1 none), each one's milliseconds (null = unknown).</summary>
        public class Track { public string Name; public Sprite[] Frames; public int Hit = -1; public float[] Ms; public bool Loop; }
        public class Run { public string Track; public int Reached, Count; public float Seconds; public bool Cut => Count > 1 && Reached < Count; }

        public class St
        {
            public string Track; public int Idx = -1, Max = -1, Count; public Track Cur; public float Since;
            public readonly List<Run> Runs = new List<Run>(); public readonly Queue<float> Switches = new Queue<float>();
            public Track Pin; public int PinIdx; public bool Pinned;
            public Sprite Seen;
        }
        static readonly Dictionary<ICombatant, St> S = new Dictionary<ICombatant, St>();
        static readonly Dictionary<string, List<Track>> Cache = new Dictionary<string, List<Track>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { S.Clear(); Cache.Clear(); FeetCache.Clear(); On = false; Target = null; }

        public static void Toggle() { On = !On; Ballistics.ShowBoxes = On; if (!On) { Free(); Target = null; } GameLog.Write($"[DEV] frame debug {(On ? "on" : "off")}"); }
        public static St Of(ICombatant u) => u != null && S.TryGetValue(u, out var s) ? s : null;

        // ---- the strips a body is drawn from ----
        /// <summary>Every strip this body can be drawn from, in a fixed order (stand / idle first), or an empty list (a human, an unknown mutant).</summary>
        public static List<Track> Tracks(ICombatant u)
        {
            if (u is HumanEnemy h)
            {
                var f = Boss.Of(h); var a = f != null ? BossArt.Of(f.Def.Art) : null; if (a == null || !BossArt.Drawn(h)) return Empty;
                if (Cache.TryGetValue("boss:" + a.Key, out var bc) && bc.Count > 0) return bc;
                var l = new List<Track>(); var seen = new HashSet<Sprite[]>();
                foreach (var kv in a.Clips.OrderBy(k => k.Key == "idle" ? "" : k.Key))
                {
                    var fr = BossArt.Frames(a, kv.Key); if (fr == null || !seen.Add(fr)) continue;   // ("run" is the walk strip faster: one entry)
                    l.Add(new Track { Name = kv.Key, Frames = fr, Hit = kv.Value.Hit, Ms = kv.Value.Ms, Loop = kv.Value.Loop });
                }
                if (l.Count > 0) Cache["boss:" + a.Key] = l; return l;
            }
            if (u is Mutant m && !(u is HumanEnemy) && !BrainBoss.Is(m) && !BossFrame.Is(m))
            {
                string n = m.Db?.Name ?? m.Name; if (n == null) return Empty;
                if (Cache.TryGetValue("mut:" + n, out var mc) && mc.Count > 0) return mc;
                var l = new List<Track>(); var st = UnitSprites.HD(n); if (st != null) l.Add(new Track { Name = "stand", Frames = new[] { st } });
                var wk = UnitSprites.HDWalk(n); if (wk != null) l.Add(new Track { Name = "walk", Frames = wk, Loop = true });
                var rn = UnitSprites.HDRun(n); if (rn != null) l.Add(new Track { Name = "run", Frames = rn, Loop = true });
                if (MutantAttackData.Table.TryGetValue(n, out var atk))
                    foreach (var kv in atk.OrderBy(k => k.Key))
                    {
                        var fr = UnitSprites.HDAttack(n, kv.Key); if (fr == null) continue;
                        l.Add(new Track { Name = kv.Key, Frames = fr, Hit = kv.Value.Contact, Ms = kv.Value.Ms == null ? null : kv.Value.Ms.Select(x => (float)x).ToArray() });
                    }
                if (l.Count > 0) Cache["mut:" + n] = l; return l;
            }
            return Empty;
        }
        static readonly List<Track> Empty = new List<Track>();

        /// <summary>Which strip and frame a picture is (by reference: the strips are cached sprites), or (null, -1).</summary>
        public static (Track track, int idx) Identify(List<Track> tracks, Sprite s)
        {
            if (s == null) return (null, -1);
            foreach (var t in tracks) { int i = System.Array.IndexOf(t.Frames, s); if (i >= 0) return (t, i); }
            return (null, -1);
        }

        // ---- watching ----
        /// <summary>Called by the view after it has picked this enemy's picture for the frame: remembers which clip and frame it was and how clips end, then holds the picture if the unit is pinned.</summary>
        public static void Apply(ICombatant u, SpriteRenderer marker)
        {
            if (!On || u == null || marker == null) return;
            if (!S.TryGetValue(u, out var st)) S[u] = st = new St();
            float now = Time.time; var tr = Tracks(u); var (t, i) = Identify(tr, marker.sprite);
            string name = t != null ? t.Name : (marker.sprite == null ? "none" : "other");
            if (name != st.Track)
            {
                if (st.Track != null) { st.Runs.Add(new Run { Track = st.Track, Reached = st.Max + 1, Count = st.Count, Seconds = now - st.Since }); if (st.Runs.Count > 14) st.Runs.RemoveAt(0); }
                st.Track = name; st.Max = -1; st.Since = now; st.Switches.Enqueue(now);
            }
            while (st.Switches.Count > 0 && now - st.Switches.Peek() > 2f) st.Switches.Dequeue();
            st.Cur = t; st.Idx = i; st.Count = t != null ? t.Frames.Length : 0; if (i > st.Max) st.Max = i; st.Seen = marker.sprite;
            if (st.Pinned && st.Pin != null && st.PinIdx >= 0 && st.PinIdx < st.Pin.Frames.Length) marker.sprite = st.Pin.Frames[st.PinIdx];
        }

        /// <summary>Is the frame that lands this unit's blow up right now (live or pinned)?</summary>
        public static bool OnHitFrame(ICombatant u)
        {
            var st = Of(u); if (st == null) return false;
            var t = st.Pinned ? st.Pin : st.Cur; int i = st.Pinned ? st.PinIdx : st.Idx; return t != null && t.Hit >= 0 && i == t.Hit;
        }

        // ---- stepping (acts on the target) ----
        public static void Step(int d)
        {
            var st = Of(Target); if (st == null) return;
            if (!st.Pinned) { if (st.Cur == null) return; st.Pin = st.Cur; st.PinIdx = st.Idx; st.Pinned = true; }
            int n = st.Pin.Frames.Length; st.PinIdx = ((st.PinIdx + d) % n + n) % n;
        }
        public static void NextTrack(int d)
        {
            var st = Of(Target); if (st == null) return; var tr = Tracks(Target); if (tr.Count == 0) return;
            int at = st.Pinned ? tr.IndexOf(st.Pin) : st.Cur != null ? tr.IndexOf(st.Cur) : -1;
            int to = ((at + d) % tr.Count + tr.Count) % tr.Count; st.Pin = tr[to]; st.PinIdx = 0; st.Pinned = true;
        }
        public static void Free() { foreach (var s in S.Values) s.Pinned = false; }

        // ---- where the picture's feet are ----
        public struct Ink { public int Low, Top, Left, Right; public bool Ok; }
        static readonly Dictionary<Sprite, Ink> FeetCache = new Dictionary<Sprite, Ink>();
        /// <summary>The opaque pixels of a picture: its lowest, highest, leftmost and rightmost row/column, from the bottom-left of its own rectangle (cached; needs a readable texture, which the strips are).</summary>
        public static Ink InkOf(Sprite s)
        {
            if (s == null) return default;
            if (FeetCache.TryGetValue(s, out var k)) return k;
            k = default;
            try
            {
                var tex = s.texture; var px = tex.GetPixels32(); int x0 = (int)s.rect.x, y0 = (int)s.rect.y, w = (int)s.rect.width, h = (int)s.rect.height;
                int low = int.MaxValue, top = -1, left = int.MaxValue, right = -1;
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (px[(y0 + y) * tex.width + x0 + x].a > 0) { if (y < low) low = y; if (y > top) top = y; if (x < left) left = x; if (x > right) right = x; }
                if (top >= 0) k = new Ink { Low = low, Top = top, Left = left, Right = right, Ok = true };
            }
            catch (System.Exception) { }
            FeetCache[s] = k; return k;
        }

        /// <summary>World y of the lowest opaque pixel of the picture on this marker (its drawn feet), from the marker's anchor and scale; NaN when unknown.</summary>
        public static float DrawnFeetY(SpriteRenderer m)
        {
            var s = m != null ? m.sprite : null; var ink = InkOf(s); if (!ink.Ok) return float.NaN;
            return m.transform.position.y + (ink.Low - s.pivot.y) / s.pixelsPerUnit * m.transform.lossyScale.y;
        }

        // ---- the HUD line ----
        /// <summary>The text for the target (null when nothing is picked): its clip and frame, anchor numbers, and how its last clips ended.</summary>
        public static string Readout(ICombatant u, SpriteRenderer marker)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("FRAME DEBUG (F12 off)   , . step   [ ] clip   / free\n");
            if (u == null || marker == null) { sb.Append("point at an enemy"); return sb.ToString(); }
            var st = Of(u); string who = u is Mutant mm ? (mm.Db?.Name ?? mm.Name) : u.Name;
            var (ux, uy) = Ballistics.Pos(u); float hitFeet = -(uy + Ballistics.Feet(u)), drawn = DrawnFeetY(marker);
            sb.Append($"{who}  tile {u.X},{u.Y}  {(marker.flipX ? "mirrored" : "as drawn")}\n");
            if (st != null)
            {
                var t = st.Pinned ? st.Pin : st.Cur; int i = st.Pinned ? st.PinIdx : st.Idx;
                if (t != null)
                {
                    string ms = t.Ms != null && i >= 0 && i < t.Ms.Length ? $"  {t.Ms[i]:0} ms" : "";
                    sb.Append($"{(st.Pinned ? "PINNED" : "live")}: {t.Name} frame {i + 1}/{t.Frames.Length}{ms}{(t.Hit >= 0 ? $"  (blow lands on {t.Hit + 1})" : "")}{(OnHitFrame(u) ? "   << HIT FRAME >>" : "")}\n");
                    if (st.Pinned && st.Cur != null) sb.Append($"underneath it is playing {st.Cur.Name} {st.Idx + 1}/{st.Count}\n");
                }
                else sb.Append($"picture: {st.Track}  (not from a known strip)\n");
                if (!float.IsNaN(drawn)) sb.Append($"hit feet vs drawn feet: {(hitFeet - drawn >= 0 ? "+" : "")}{hitFeet - drawn:0.00} tiles (negative = the hit volume starts BELOW the drawn feet)\n");
                var ink = InkOf(marker.sprite); var tr = Tracks(u);
                if (ink.Ok && tr.Count > 0 && tr[0].Frames.Length > 0)
                {
                    var b = InkOf(tr[0].Frames[0]); var sp = marker.sprite;
                    if (b.Ok) sb.Append($"this picture vs the {tr[0].Name} picture: feet {ink.Low - b.Low:+0;-0;0} px, middle {((ink.Left + ink.Right) - (b.Left + b.Right)) / 2f:+0.#;-0.#;0} px  (at {sp.pixelsPerUnit:0} px a tile x scale {marker.transform.lossyScale.y:0.00})\n");
                }
                sb.Append($"clip changes in the last 2 s: {st.Switches.Count}\n");
                var last = st.Runs.Skip(System.Math.Max(0, st.Runs.Count - 7)).Select(r => r.Count > 1 ? $"{r.Track} {r.Reached}/{r.Count}{(r.Cut ? " CUT" : "")}" : r.Track);
                sb.Append("last clips: " + string.Join(" > ", last));
            }
            return sb.ToString();
        }
    }
}
