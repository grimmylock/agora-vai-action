// 2026-12-29 (Yan: "put both in the game behind a Testing Ground switch, off by default"): the Pallid Prowler and the little Gaunt as pictures of their new models (ArtSource/mutants3d), in eight
// directions, with today's attacks at today's times: damage, hit times and hit shapes are untouched. The pictures carry no light of their own and bring normal maps, so the 2D lights
// (Unity2D/Light2DRig.cs) shade them. Dead, screaming or climbing out of the ground they still wear today's art. The host's switch rides the snapshot (Net.cs).
// 2026-12-29 (Yan: "at game speed the feet slide about 5x"): a slow walk and a real run in sixteen directions. The picture is chosen by the ground covered, never by the clock: every machine works it out from how
// the body moves on its own screen, so a friend sees the same steps. Each clip says how many tiles one cycle covers in each direction. While the switch is on the two of them also stroll slower when calm (CalmTicks).
using System.Collections.Generic;
using System.Globalization;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class LiveMutants
    {
        /// <summary>The Testing Ground's switch (or, on a joined friend's machine, the host's). Off in every new or loaded game.</summary>
        public static bool On;
        /// <summary>How far below the middle of its tile the ground under a mutant is, in tiles: feet and shadow both stand on it.</summary>
        public const float Ground = 0.44f;
        /// <summary>One line of the table export_game.py writes: a picture's place on its sheet, and where the ground under the body is, in pixels from its lower left corner.</summary>
        public struct Pic { public string Clip; public int Dir, Index, Sheet, X, Y, W, H; public float Gx, Gy; }
        sealed class Art { public readonly Dictionary<string, Sprite[]> Clips = new Dictionary<string, Sprite[]>(); public Gait Walk, Start, Run, Open, Near, B; }   // one direction after another, each with all its pictures
        /// <summary>A gait: how many pictures, and the tiles one cycle covers in each of the sixteen directions (the camera shortens a step that goes up or down the screen), and in which pictures it may turn.</summary>
        public sealed class Gait { public int Pictures; public float[] Tiles; public bool[] Turn; public bool Holds; }
        /// <summary>How it goes now. A calm one walks. When it spots you it goes over to its chase in one cycle (Start), then keeps it up; a Gaunt that has come close opens its third arm (Open, half a cycle) and keeps it out (Near).</summary>
        enum Way : byte { Walk, Start, Run, Open, Near }
        static readonly string[] ClipOf = { "walk", "start", "run", "open", "near" };
        /// <summary>Version B of the Prowler's chase: the gallop. The host's choice, off in every new game.</summary>
        public static bool Gallop;
        /// <summary>How close its prey must be, in tiles, for the Gaunt to open its third arm.</summary>
        public const float ArmAt = 6.5f;
        static Gait GaitOf(string name, Way w) { if (!Ready.TryGetValue(name, out var a)) return null; switch (w) { case Way.Walk: return a.Walk; case Way.Start: return a.Start; case Way.Run: return Gallop && a.B != null ? a.B : a.Run; case Way.Open: return a.Open; default: return a.Near; } }
        /// <summary>How it goes on when a cycle is over (every way starts on the same foot, so nothing jumps).</summary>
        static Way Next(Way w, Mutant m, string name, float x, float y)
        {
            if (!m.IsAggroed) return Way.Walk;
            if (w == Way.Walk) return Gallop && GaitOf(name, Way.Run) != null && Ready[name].B != null ? Way.Run : Way.Start;
            if (w == Way.Start) w = Way.Run;
            return w == Way.Run && GaitOf(name, Way.Open) != null && Prey(m, x, y, out float px, out float py) && (px - x) * (px - x) + (py - y) * (py - y) < ArmAt * ArmAt ? Way.Open : w;
        }
        static readonly string[] Names = { "Pallid Prowler", Gaunt.Name };
        static readonly Dictionary<string, Art> Ready = new Dictionary<string, Art>();
        static IEnumerator<int> _load; static bool _tried;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; Ready.Clear(); Facing.Clear(); _load = null; _tried = false; }

        public static string Key(string name) => name.ToLowerInvariant().Replace(' ', '_');
        /// <summary>Reads the table; tile = pixels a tile, sheets = how many files.</summary>
        public static List<Pic> Parse(string text, out int tile, out int sheets, Dictionary<string, Gait> gaits = null)
        {
            var list = new List<Pic>(); tile = sheets = 0; var c = CultureInfo.InvariantCulture;
            foreach (var raw in text.Split('\n'))
            {
                var p = raw.Trim().Split(' '); if (p.Length < 3) continue;
                if (p[0] == "tile") { tile = int.Parse(p[1], c); sheets = int.Parse(p[2], c); continue; }
                if (p[0] == "cycle") { if (gaits != null) { var g = new Gait { Pictures = int.Parse(p[2], c), Tiles = new float[Directions] }; for (int i = 0; i < Directions; i++) g.Tiles[i] = float.Parse(p[3 + i], c); g.Turn = new bool[g.Pictures]; for (int i = 0; i < g.Pictures; i++) if (p[3 + Directions][i] == '1') g.Turn[i] = g.Holds = true; gaits[p[1]] = g; } continue; }
                list.Add(new Pic { Clip = p[0], Dir = int.Parse(p[1], c), Index = int.Parse(p[2], c), Sheet = int.Parse(p[3], c), X = int.Parse(p[4], c), Y = int.Parse(p[5], c), W = int.Parse(p[6], c), H = int.Parse(p[7], c), Gx = float.Parse(p[8], c), Gy = float.Parse(p[9], c) });
            }
            return list;
        }

        /// <summary>Called by the view every frame: while the switch is on, reads one sheet a frame until all are in (today's art shows until then).</summary>
        public static void Step()
        {
            if (!On) { if (Facing.Count > 0) Facing.Clear(); return; }
            if (_tried) return;
            using (Perf.Sec("LiveMutants.Load")) { if (_load == null) _load = Load(); if (!_load.MoveNext()) { _load = null; _tried = true; } }
        }
        static IEnumerator<int> Load()
        {
            foreach (var name in Names)
            {
                string at = "Sprites/Mutants/live/" + Key(name); var table = Resources.Load<TextAsset>(at); if (table == null) continue;
                var gaits = new Dictionary<string, Gait>(); var pics = Parse(table.text, out int tile, out int sheets, gaits); var col = new Texture2D[sheets]; var nrm = new Texture2D[sheets]; bool whole = true;
                for (int s = 0; s < sheets && whole; s++)
                {
                    whole = Read(at + "_" + s, false, out col[s]); yield return 0;
                    whole &= Read(at + "_" + s + "_n", true, out nrm[s]); yield return 0;
                }
                if (!whole) continue;
                float scale = name == Gaunt.Name ? Gaunt.ArtScale : 1f; var art = new Art(); var count = new Dictionary<string, int>();   // (the view draws a Gaunt at ArtScale: undone here, these pictures are already at their size)
                foreach (var q in pics) count[q.Clip] = Mathf.Max(count.TryGetValue(q.Clip, out int had) ? had : 0, q.Index + 1);
                foreach (var kv in count) art.Clips[kv.Key] = new Sprite[Turns(kv.Key) * kv.Value];
                foreach (var q in pics)
                    art.Clips[q.Clip][q.Dir * count[q.Clip] + q.Index] = Sprite.Create(col[q.Sheet], new Rect(q.X, q.Y, q.W, q.H), new Vector2(q.Gx / q.W, (q.Gy + Ground * tile) / q.H), tile * scale, 0, SpriteMeshType.FullRect, Vector4.zero, false,
                        new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = nrm[q.Sheet] } });
                gaits.TryGetValue("walk", out art.Walk); gaits.TryGetValue("start", out art.Start); gaits.TryGetValue("run", out art.Run); gaits.TryGetValue("open", out art.Open); gaits.TryGetValue("near", out art.Near); gaits.TryGetValue("gallop", out art.B); Ready[name] = art; yield return 0;
            }
        }
        static bool Read(string file, bool linear, out Texture2D tex)
        {
            tex = null; var a = Resources.Load<TextAsset>(file); if (a == null) return false;
            tex = linear ? new Texture2D(2, 2, TextureFormat.RGBA32, false, true) : new Texture2D(2, 2, TextureFormat.RGBA32, false);   // linear: normals are directions, not colours
            tex.LoadImage(a.bytes); tex.filterMode = FilterMode.Bilinear; tex.wrapMode = TextureWrapMode.Clamp; tex.Apply(false, true); return true;
        }

        // ---- how it goes: worked out from where its body is drawn, frame by frame ----
        public const int Directions = 16;
        /// <summary>How many directions a clip has: sixteen to stand and go in, eight to strike in.</summary>
        public static int Turns(string clip) => clip == "bite" || clip == "bite2" || clip == "spit" || clip == "stab" || clip == "swipe" ? 8 : Directions;
        /// <summary>The most a planted foot may slip while one picture is up, in tiles. A picture that covers more ground holds the body back to it for the rest (Shift), so the foot stays and the body goes in small steps.</summary>
        public const float Slip = 0.032f;
        struct Face { public float X, Y, Vx, Vy, Cycle, Shift, Tilt, Lean, MovedAt; public int Dir; public Way Way; public bool Set, Drawn; }
        static readonly Dictionary<Mutant, Face> Facing = new Dictionary<Mutant, Face>();
        /// <summary>The nearest of `turns` directions to one on the map (y down): 0 right, then counter-clockwise, a quarter of them is up (away). It keeps `was` until the direction is well past the border, so it does not flicker between two.</summary>
        public static int DirOf(float dx, float dy, int was, int turns = Directions)
        {
            float a = Mathf.Atan2(-dy, dx) * Mathf.Rad2Deg, one = 360f / turns; if (was >= 0 && Mathf.Abs(Mathf.DeltaAngle(a, was * one)) < one * 0.62f) return was;
            return ((Mathf.RoundToInt(a / one) % turns) + turns) % turns;
        }
        /// <summary>One frame of it: turns it, and moves its gait on by the ground its body has covered since the last. Called once a frame by the view; a second call the same frame changes nothing.</summary>
        static Face Go(Mutant m, string name, bool strike, float now, out bool moving)
        {
            var (x, y) = Rt.Centre(m); if (!Facing.TryGetValue(m, out var f) || !f.Set) f = new Face { X = x, Y = y, Dir = UnitSprites.Flipped(m) ? Directions / 2 : 0, Set = true, MovedAt = -1f };
            float dx = x - f.X, dy = y - f.Y, d = Mathf.Sqrt(dx * dx + dy * dy); f.X = x; f.Y = y; f.Shift = 0f; f.Tilt = 0f;
            if (d > 0.8f) { f.Vx = f.Vy = 0f; f.MovedAt = -1f; }                                   // a teleport is no step
            else if (d > 1e-5f)
            {
                if ((f.MovedAt < 0f || now - f.MovedAt >= 0.12f) && m.IsAggroed && Prey(m, x, y, out float hx, out float hy))          // a hunter sets off at its prey: a steadier first line than one step (a friend's first positions are rounded)
                {
                    hx -= x; hy -= y; float h = Mathf.Sqrt(hx * hx + hy * hy); f.Vx = f.Vy = 0f; if (h > 0.1f && (hx * dx + hy * dy) / (h * d) > 0.9f) { f.Vx = hx / h; f.Vy = hy / h; }
                }
                float v = Mathf.Sqrt(f.Vx * f.Vx + f.Vy * f.Vy); bool straight = v > 0.5f && (f.Vx * dx + f.Vy * dy) / (v * d) > 0.95f;          // a friend gets rounded positions: going straight they are evened out over more ground, or the feet tremble
                float keep = Mathf.Exp(-d / (straight ? 0.5f : 0.10f)); f.Vx = f.Vx * keep + dx / d * (1f - keep); f.Vy = f.Vy * keep + dy / d * (1f - keep); bool going = f.MovedAt >= 0f && now - f.MovedAt < 0.12f; f.MovedAt = now;
                float a = Mathf.Atan2(-f.Vy, f.Vx) * Mathf.Rad2Deg;
                if (!going) { f.Cycle = 0f; f.Way = f.Way <= Way.Start || !m.IsAggroed ? Next(Way.Walk, m, name, x, y) : f.Way == Way.Open ? Way.Near : f.Way; }          // it sets off
                var g = GaitOf(name, f.Way); bool turn = !going || g == null || !g.Holds;
                if (g != null && going)
                {
                    int was = (int)(f.Cycle * g.Pictures); f.Cycle += d / g.Tiles[f.Dir]; int at = (int)(f.Cycle * g.Pictures);
                    for (int i = was + 1; i <= at && !turn; i++) turn = g.Turn[i % g.Pictures];                       // (the picture that has just come up)
                    if (f.Way == Way.Open && f.Cycle >= 0.5f) f.Way = Way.Near;
                    if (f.Cycle >= 1f) { float over = (f.Cycle - 1f) * g.Tiles[f.Dir]; f.Way = Next(f.Way, m, name, x, y); g = GaitOf(name, f.Way); f.Cycle = g == null ? 0f : Mathf.Repeat(over / g.Tiles[f.Dir], 1f); }
                }
                // hunting it turns between its steps, when the fewest feet stand: otherwise it keeps its line (unless it must go somewhere else altogether), or those feet would be swept over the ground
                bool planted = !turn && Mathf.Abs(Mathf.DeltaAngle(f.Dir * 360f / Directions + f.Lean, a)) < 45f;
                if (!strike && !planted) { f.Dir = DirOf(f.Vx, f.Vy, f.Dir); f.Lean = Mathf.Clamp(Mathf.DeltaAngle(f.Dir * 360f / Directions, a), -15f, 15f); }   // Lean: the few degrees between this picture's direction and its own
            }
            moving = !strike && f.MovedAt >= 0f && now - f.MovedAt < 0.12f;
            if (!moving && (strike || m.IsAggroed) && Prey(m, x, y, out float px, out float py)) f.Dir = DirOf(px - x, py - y, f.Dir);
            return f;
        }
        /// <summary>With the switch on, how many ticks of the clock (4.2 a second) a calm one takes to walk a tile: five make a slow walk (0.84 tiles a second; everybody else takes two).</summary>
        public static int CalmTicks(Mutant m) => On && m != null && !(m is HumanEnemy) && !m.IsAggroed && (m.Db?.Name == Names[0] || m.Db?.Name == Names[1]) ? 5 : 2;
        /// <summary>And how fast its body then goes over to the next tile (sx, sy still to go), so that it arrives just as the next step comes; 0 = as everybody.</summary>
        public static float CalmPace(ICombatant u, float sx, float sy)
        {
            float far = Mathf.Max(Mathf.Abs(sx), Mathf.Abs(sy)); if (!On || far <= 0f || far > 1.6f || !(u is Mutant m) || CalmTicks(m) == 2) return 0f;
            return 0.84f * (Net.Client ? 1.15f : 1.02f) * Mathf.Sqrt(sx * sx + sy * sy) / far;
        }
        /// <summary>Whom it faces: the one its strike is for, else the nearest player still standing (the same on a friend's machine).</summary>
        internal static bool Prey(Mutant m, float x, float y, out float px, out float py)
        {
            px = py = 0f; if (MutantAttack.OtherTarget(m) is ICombatant o) { (px, py) = Rt.Centre(o); return true; }
            float best = float.MaxValue;
            for (int i = 0; i < Player.All.Count; i++)
            {
                var p = Player.All[i]; if (p == null || !p.IsAlive() || Body.Down(p)) continue;
                var (ax, ay) = Rt.Centre(p); float d = (ax - x) * (ax - x) + (ay - y) * (ay - y); if (d < best) { best = d; px = ax; py = ay; }
            }
            return best < float.MaxValue;
        }

        /// <summary>Which picture to show now: the clip, the direction and the number; false = today's art (switch off, another mutant, dead, screaming, rising).</summary>
        public static bool Pick(Mutant m, string name, float now, out string clip, out int dir, out int index)
        {
            clip = null; dir = index = 0;
            if (!On || !Rt.On || m == null || m is HumanEnemy || !m.IsAlive() || name != Names[0] && name != Names[1]) return false;
            if (Gaunt.Is(m) && Gaunt.Pose(m) != null) return false;
            if (MutantAttack.ClipOf(m, out string kind, out float start) && MutantAttack.Anim(name, kind) is AttackAnim a && kind != "claw")
            {
                float ms = (now - start) * 1000f; clip = kind; Facing[m] = Go(m, name, true, now, out _); dir = ((Facing[m].Dir + 1) / 2) % 8;
                index = a is ElderClips.ComboAnim ca ? ElderClips.CellAt(ca.Clip, ms) : MutantAttack.FrameIndexAt(a.Ms, ms); return true;
            }
            var f = Go(m, name, false, now, out bool moving); dir = f.Dir; clip = "stand";
            if (moving && GaitOf(name, f.Way) is Gait g)
            {
                clip = f.Way == Way.Run && Gallop && Ready[name].B == g ? "gallop" : ClipOf[(int)f.Way]; float at = f.Cycle * g.Pictures, step = g.Tiles[dir] / g.Pictures; index = Mathf.Min((int)at, g.Pictures - 1);
                f.Shift = (at - index) * step - Mathf.Min(Slip, step) * (at - index - 0.5f);   // never more than half of Slip from where the foot belongs, whatever the length of a step
                f.Tilt = f.Lean;
            }
            Facing[m] = f; return true;
        }
        /// <summary>How far to draw it from where it stands (tiles, y down) and how far to lean the picture (degrees, counter-clockwise), so that the foot on the ground stays there.</summary>
        public static bool Settle(ICombatant u, out float x, out float y, out float tilt)
        {
            x = y = tilt = 0f; if (!On || LiveGaunt.Drawn(u) || LiveProwler.Drawn(u) || !(u is Mutant m) || !Facing.TryGetValue(m, out var f) || f.Shift == 0f && f.Tilt == 0f) return false;
            float v = Mathf.Sqrt(f.Vx * f.Vx + f.Vy * f.Vy); if (v < 1e-4f) return false; x = -f.Shift * f.Vx / v; y = -f.Shift * f.Vy / v; tilt = f.Tilt; return true;
        }
        /// <summary>The picture itself, or null (today's art).</summary>
        public static Sprite Frame(Mutant m, string name, float now)
        {
            if (!On || name == null || !Ready.TryGetValue(name, out var art) || !Pick(m, name, now, out string clip, out int dir, out int i) || !art.Clips.TryGetValue(clip, out var s)) return null;
            return s[dir * (s.Length / Turns(clip)) + i];
        }

        /// <summary>While it is drawn this way: how much wider than a man's its ground shadow is (long from the side, short from the front), measured before the view scales the marker; 0 = not drawn this way.</summary>
        public static float ShadowWidth(ICombatant u)
        {
            if (!On || !(u is Mutant m) || m is HumanEnemy || !m.IsAlive()) return 0f; string n = m.Db?.Name ?? m.Name;
            if (n == null || !Ready.ContainsKey(n) || !Facing.TryGetValue(m, out var f) || Gaunt.Is(m) && Gaunt.Pose(m) != null) return 0f;
            bool end = f.Dir % 8 >= 3 && f.Dir % 8 <= 5; return n == Gaunt.Name ? (end ? 1.8f : 2.4f) / Gaunt.ArtScale : end ? 1f : 1.8f;
        }
    }
}
