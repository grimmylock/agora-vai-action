// 2026-12-02 (Yan: "build separate head and legs movement", then "add a cut sprite tool, where I can remove sections of a sprite and make them a new limb I can move"): a unit drawn in pieces while an
// execution's pose asks for it. A track of executions.json may define LIMBS (ExecPose.Limb): rectangles of the 16 x 16 body cell (the editor's cut tool makes them) each with a joint; a pose key moves and
// turns them (ExecPose.Beat.Lm). While any limb is moved, the body sprite showing (a square cell: 16 px as drawn, 32 doubled) is cut into the limbs' rectangles and BODY pieces (the rest of the cell, split into
// rectangles by BodyRects, so nothing is drawn twice and nothing is missing); the largest body piece stays on the unit's marker, the others and every limb are child sprites of it, so the lean, the slide, the hands
// and the weapon (children of the marker too) carry them all along. A limb turns about its joint and is shifted by its dx / dy; the shift and the turn mirror for a unit facing left, like the hands and the lean.
// The same rectangles are cut from whichever body sprite is showing (a pose sheet, the standing cell, another suit), so a limb is a REGION of the cell, not of one picture.
// Nothing happens unless a scripted beat has a limb moved: then Apply is the only thing that touches the marker, every frame, after the unit art was chosen (that is picked again every frame, so there is nothing
// to put back; the pieces are just hidden when the beat has none). Not drawn in pieces: a sprite that is not a square cell (the walking frames), a hidden or dead unit.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class UnitParts
    {
        class Cut { public Sprite[] Body; public int[][] BodyRects; public Sprite[] Limbs; }
        static readonly Dictionary<(Sprite, string), Cut> Cuts = new Dictionary<(Sprite, string), Cut>();
        static readonly Dictionary<SpriteRenderer, List<SpriteRenderer>> Kids = new Dictionary<SpriteRenderer, List<SpriteRenderer>>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetCaches() { Cuts.Clear(); Kids.Clear(); }

        /// <summary>The cell minus the limbs' rectangles, as non-overlapping rectangles {x, y, w, h} in cell px: the cell is cut along every limb edge into a grid, the grid cells no limb covers are merged along rows, then rows with the same span are merged down.</summary>
        public static List<int[]> BodyRects(ExecPose.Limb[] limbs)
        {
            var xs = new SortedSet<int> { 0, 16 }; var ys = new SortedSet<int> { 0, 16 };
            foreach (var l in limbs) { xs.Add(l.X); xs.Add(l.X + l.W); ys.Add(l.Y); ys.Add(l.Y + l.H); }
            var X = new List<int>(xs); var Y = new List<int>(ys); var rows = new List<List<int[]>>();
            for (int j = 0; j + 1 < Y.Count; j++)
            {
                var row = new List<int[]>(); int start = -1;
                for (int i = 0; i <= X.Count - 1; i++)
                {
                    bool free = false;
                    if (i + 1 < X.Count) { free = true; foreach (var l in limbs) if (X[i] >= l.X && X[i + 1] <= l.X + l.W && Y[j] >= l.Y && Y[j + 1] <= l.Y + l.H) { free = false; break; } }
                    if (free && start < 0) start = X[i];
                    if (!free && start >= 0) { row.Add(new[] { start, Y[j], X[i] - start, Y[j + 1] - Y[j] }); start = -1; }
                }
                rows.Add(row);
            }
            var outp = new List<int[]>(); var open = new List<int[]>();
            foreach (var row in rows)
            {
                var next = new List<int[]>();
                foreach (var r in row)
                {
                    int[] up = null; foreach (var o in open) if (o[0] == r[0] && o[2] == r[2] && o[1] + o[3] == r[1]) { up = o; break; }
                    if (up != null) { up[3] += r[3]; next.Add(up); open.Remove(up); } else next.Add(new[] { r[0], r[1], r[2], r[3] });
                }
                foreach (var o in open) outp.Add(o);
                open = next;
            }
            foreach (var o in open) outp.Add(o);
            return outp;
        }

        static Cut Cutting(Sprite s, ExecPose.LimbSet set)
        {
            if (s == null || s.texture == null || set == null || set.L.Length == 0) return null;
            var r = s.rect; if (r.width < 16f || Mathf.Abs(r.width - r.height) > 0.5f) return null;
            if (Cuts.TryGetValue((s, set.Key), out var have)) return have;
            float f = r.width / 16f, ppu = s.pixelsPerUnit;
            Rect Tex(int x, int y, int w, int h) => new Rect(r.x + x * f, r.y + (16 - y - h) * f, w * f, h * f);       // cell px (y down from the top) -> texture px (y up)
            var c = new Cut { BodyRects = BodyRects(set.L).ToArray() };
            c.Body = new Sprite[c.BodyRects.Length];
            for (int i = 0; i < c.Body.Length; i++) { var b = c.BodyRects[i]; c.Body[i] = Sprite.Create(s.texture, Tex(b[0], b[1], b[2], b[3]), new Vector2((8f - b[0]) / b[2], 1f - (8f - b[1]) / b[3]), ppu, 0, SpriteMeshType.FullRect); }   // every body piece pivots on the cell's centre: all of them sit in place at the marker's origin
            c.Limbs = new Sprite[set.L.Length];
            for (int i = 0; i < c.Limbs.Length; i++) { var l = set.L[i]; c.Limbs[i] = Sprite.Create(s.texture, Tex(l.X, l.Y, l.W, l.H), new Vector2((l.Px - l.X) / l.W, 1f - (l.Py - l.Y) / l.H), ppu, 0, SpriteMeshType.FullRect); }   // a limb pivots on its joint
            return Cuts[(s, set.Key)] = c;
        }

        /// <summary>Called every frame for a unit's marker after its art and its hands were set. `left` = the unit faces left (shifts and turns mirror, as the hands and the lean do).</summary>
        public static void Apply(SpriteRenderer m, ExecPose.Beat? beat, bool left)
        {
            if (m == null) return;
            Kids.TryGetValue(m, out var kids);
            Cut cut = null;
            if (beat.HasValue && beat.Value.HasParts && m.enabled && m.gameObject.activeSelf && m.color.a > 0.01f) cut = Cutting(m.sprite, beat.Value.Limbs);
            if (cut == null) { if (kids != null) foreach (var k in kids) k.enabled = false; return; }
            if (kids == null)
            {
                if (Kids.Count > 64) { var dead = new List<SpriteRenderer>(); foreach (var k in Kids.Keys) if (k == null) dead.Add(k); foreach (var k in dead) Kids.Remove(k); }
                kids = Kids[m] = new List<SpriteRenderer>();
            }
            int need = cut.Body.Length - 1 + cut.Limbs.Length; while (kids.Count < need) kids.Add(Make(m, "Piece" + kids.Count));
            var b = beat.Value; float side = left ? -1f : 1f; int n = 0;
            m.sprite = cut.Body[Largest(cut)];                                                                                        // the marker keeps the biggest body piece (never a null sprite for the code that reads it later)
            for (int i = 0; i < cut.Body.Length; i++) { if (i == Largest(cut)) continue; Place(kids[n++], m, cut.Body[i], Vector3.zero, 0f, 0f, 0f, 0); }
            var set = b.Limbs;
            for (int i = 0; i < cut.Limbs.Length; i++)
            {
                var l = set.L[i]; float dx = b.Lm[i * 3], dy = b.Lm[i * 3 + 1], rot = b.Lm[i * 3 + 2];
                Place(kids[n++], m, cut.Limbs[i], new Vector3((l.Px - 8f) / 16f, -(l.Py - 8f) / 16f, 0f), side * dx, dy, side * rot, l.Back ? -1 : 1);   // (cell y is down, Unity's up)
            }
            for (; n < kids.Count; n++) kids[n].enabled = false;
        }

        static int Largest(Cut c) { int best = 0, area = -1; for (int i = 0; i < c.BodyRects.Length; i++) { int a = c.BodyRects[i][2] * c.BodyRects[i][3]; if (a > area) { area = a; best = i; } } return best; }

        static SpriteRenderer Make(SpriteRenderer m, string name)
        {
            var go = new GameObject(name); go.transform.SetParent(m.transform, false); go.layer = m.gameObject.layer;
            return go.AddComponent<SpriteRenderer>();
        }

        static void Place(SpriteRenderer c, SpriteRenderer m, Sprite s, Vector3 joint, float dx, float dy, float rot, int order)
        {
            c.enabled = true; c.sprite = s; c.color = m.color; c.flipX = m.flipX; c.flipY = m.flipY; c.sharedMaterial = m.sharedMaterial; c.sortingLayerID = m.sortingLayerID; c.sortingOrder = m.sortingOrder + order;
            c.transform.localPosition = joint + new Vector3(dx / 16f, -dy / 16f, 0f);
            c.transform.localRotation = Quaternion.Euler(0f, 0f, rot);
        }
    }
}
