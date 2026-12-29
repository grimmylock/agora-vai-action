// 2026-12-29 (Yan: "put both in the game behind a Testing Ground switch, off by default"): the Pallid Prowler and the little Gaunt as pictures of their new models (ArtSource/mutants3d), in eight
// directions, with today's attacks at today's times. View only: moves, damage, hit times and hit shapes are untouched. The pictures carry no light of their own and bring normal maps, so the 2D lights
// (Unity2D/Light2DRig.cs) shade them. Dead, screaming or climbing out of the ground they still wear today's art. The host's switch rides the snapshot (Net.cs).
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
        sealed class Art { public readonly Dictionary<string, Sprite[]> Clips = new Dictionary<string, Sprite[]>(); }   // eight directions one after another, each with all its pictures
        static readonly string[] Names = { "Pallid Prowler", Gaunt.Name };
        static readonly Dictionary<string, Art> Ready = new Dictionary<string, Art>();
        static IEnumerator<int> _load; static bool _tried;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; Ready.Clear(); Facing.Clear(); _load = null; _tried = false; }

        public static string Key(string name) => name.ToLowerInvariant().Replace(' ', '_');
        /// <summary>Reads the table; tile = pixels a tile, sheets = how many files.</summary>
        public static List<Pic> Parse(string text, out int tile, out int sheets)
        {
            var list = new List<Pic>(); tile = sheets = 0; var c = CultureInfo.InvariantCulture;
            foreach (var raw in text.Split('\n'))
            {
                var p = raw.Trim().Split(' '); if (p.Length < 3) continue;
                if (p[0] == "tile") { tile = int.Parse(p[1], c); sheets = int.Parse(p[2], c); continue; }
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
                var pics = Parse(table.text, out int tile, out int sheets); var col = new Texture2D[sheets]; var nrm = new Texture2D[sheets]; bool whole = true;
                for (int s = 0; s < sheets && whole; s++)
                {
                    whole = Read(at + "_" + s, false, out col[s]); yield return 0;
                    whole &= Read(at + "_" + s + "_n", true, out nrm[s]); yield return 0;
                }
                if (!whole) continue;
                float scale = name == Gaunt.Name ? Gaunt.ArtScale : 1f; var art = new Art(); var count = new Dictionary<string, int>();   // (the view draws a Gaunt at ArtScale: undone here, these pictures are already at their size)
                foreach (var q in pics) count[q.Clip] = Mathf.Max(count.TryGetValue(q.Clip, out int had) ? had : 0, q.Index + 1);
                foreach (var kv in count) art.Clips[kv.Key] = new Sprite[8 * kv.Value];
                foreach (var q in pics)
                    art.Clips[q.Clip][q.Dir * count[q.Clip] + q.Index] = Sprite.Create(col[q.Sheet], new Rect(q.X, q.Y, q.W, q.H), new Vector2(q.Gx / q.W, (q.Gy + Ground * tile) / q.H), tile * scale, 0, SpriteMeshType.FullRect, Vector4.zero, false,
                        new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = nrm[q.Sheet] } });
                Ready[name] = art; yield return 0;
            }
        }
        static bool Read(string file, bool linear, out Texture2D tex)
        {
            tex = null; var a = Resources.Load<TextAsset>(file); if (a == null) return false;
            tex = linear ? new Texture2D(2, 2, TextureFormat.RGBA32, false, true) : new Texture2D(2, 2, TextureFormat.RGBA32, false);   // linear: normals are directions, not colours
            tex.LoadImage(a.bytes); tex.filterMode = FilterMode.Bilinear; tex.wrapMode = TextureWrapMode.Clamp; tex.Apply(false, true); return true;
        }

        // ---- which way it faces: along its walk, and toward its target when it strikes or stands in a fight ----
        struct Face { public float X, Y; public int Dir; public bool Set; }
        static readonly Dictionary<Mutant, Face> Facing = new Dictionary<Mutant, Face>();
        /// <summary>0 right, 1 up and right, 2 up (away), 3, 4 left, 5, 6 down (toward you), 7: the nearest to a direction on the map (y down). It keeps `was` until the direction is well past the border, so it does not flicker between two.</summary>
        public static int DirOf(float dx, float dy, int was)
        {
            float a = Mathf.Atan2(-dy, dx) * Mathf.Rad2Deg; if (was >= 0 && Mathf.Abs(Mathf.DeltaAngle(a, was * 45f)) < 30f) return was;
            return ((Mathf.RoundToInt(a / 45f) % 8) + 8) % 8;
        }
        static int DirNow(Mutant m, bool strike)
        {
            var (x, y) = Rt.Centre(m); bool known = Facing.TryGetValue(m, out var f) && f.Set; float dx = x - f.X, dy = y - f.Y;
            if (!known) { f = new Face { X = x, Y = y, Dir = UnitSprites.Flipped(m) ? 4 : 0, Set = true }; }
            if (strike || m.IsAggroed && !Rt.Sliding(m))
            {
                if (Prey(m, x, y, out float px, out float py)) f.Dir = DirOf(px - x, py - y, f.Dir);
                f.X = x; f.Y = y;
            }
            else if (known && dx * dx + dy * dy > 0.0036f) { f.Dir = DirOf(dx, dy, f.Dir); f.X = x; f.Y = y; }   // 0.06 of a tile walked: enough to tell the direction
            Facing[m] = f; return f.Dir;
        }
        /// <summary>Whom it faces: the one its strike is for, else the nearest player still standing (the same on a friend's machine).</summary>
        static bool Prey(Mutant m, float x, float y, out float px, out float py)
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
                float ms = (now - start) * 1000f; clip = kind; dir = DirNow(m, true);
                index = a is ElderClips.ComboAnim ca ? ElderClips.CellAt(ca.Clip, ms) : MutantAttack.FrameIndexAt(a.Ms, ms); return true;
            }
            dir = DirNow(m, false); index = MutantWalk.Picture(m, now, MutantWalk.PictureSeconds(m, true), UnitSprites.WalkFrames); clip = index < 0 ? "stand" : "walk"; index = Mathf.Max(0, index); return true;
        }
        /// <summary>The picture itself, or null (today's art).</summary>
        public static Sprite Frame(Mutant m, string name, float now)
        {
            if (!On || name == null || !Ready.TryGetValue(name, out var art) || !Pick(m, name, now, out string clip, out int dir, out int i) || !art.Clips.TryGetValue(clip, out var s)) return null;
            return s[dir * (s.Length / 8) + i];
        }

        /// <summary>While it is drawn this way: how much wider than a man's its ground shadow is (long from the side, short from the front), measured before the view scales the marker; 0 = not drawn this way.</summary>
        public static float ShadowWidth(ICombatant u)
        {
            if (!On || !(u is Mutant m) || m is HumanEnemy || !m.IsAlive()) return 0f; string n = m.Db?.Name ?? m.Name;
            if (n == null || !Ready.ContainsKey(n) || !Facing.TryGetValue(m, out var f) || Gaunt.Is(m) && Gaunt.Pose(m) != null) return 0f;
            bool end = f.Dir == 2 || f.Dir == 6; return n == Gaunt.Name ? (end ? 1.8f : 2.4f) / Gaunt.ArtScale : end ? 1f : 1.8f;
        }
    }
}
