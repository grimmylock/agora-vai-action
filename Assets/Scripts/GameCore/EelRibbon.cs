// 2026-12-10 (Yan: the eel is "very stiff and breaks several parts of the sprite during movement"): the body is no longer 280 rigid slices, each turned on its own (they gapped on the outside of a
// bend, overlapped on the inside, and flipped upside down one by one where the body ran up or down the screen). It is ONE ribbon of quads along the spine with Yan's straight strip mapped onto it
// continuously, so the skin bends and cannot break. The whole body takes the head's facing (the view keeps it from flickering), so there is no twist and no seam; a stretch
// running the other way shows its belly, like an eel rolling over. Pure maths (no Unity mesh types) so the harness can dump it and Tools/render/eel_ribbon_preview.py can draw it; CombatFxView.EelBody.cs puts it in Unity meshes.
using UnityEngine;

namespace GameCore
{
    public static class EelRibbon
    {
        /// <summary>Fill verts/uvs (2 per spine sample: the top edge then the bottom edge) for the spine `sp` (world units), a body `hw` world units from the spine to each edge.
        /// u runs 0 (head) .. uEnd along the strip; face = +1 when the head looks right (the back on the left of the way it runs), -1 when it looks left. Tight bends narrow the inside so the edges never fold over.</summary>
        public static void Build(Vector3[] sp, float hw, float uEnd, Vector3[] verts, Vector2[] uvs, float face = 1f)
        {
            int n = sp.Length;                                                                 // (component maths, no vector operators: the harness's stand-in Unity types fake those)
            for (int i = 0; i < n; i++)
            {
                Vector3 a = sp[Mathf.Max(0, i - 2)], b = sp[Mathf.Min(n - 1, i + 2)]; float tx = b.x - a.x, ty = b.y - a.y, tl = Mathf.Max(1e-5f, Mathf.Sqrt(tx * tx + ty * ty)); tx /= tl; ty /= tl;
                float nx = -ty, ny = tx;                                                                       // left of the way it runs (screen up when it runs right)
                float w = hw * Bend(sp, i);
                float s = face;                                                                                 // one facing for the whole body (the head's): no twist anywhere, so no seam; a stretch that runs the other way shows its belly, as a real eel rolling over would
                verts[2 * i] = new Vector3(sp[i].x + nx * w, sp[i].y + ny * w, sp[i].z); verts[2 * i + 1] = new Vector3(sp[i].x - nx * w, sp[i].y - ny * w, sp[i].z);
                float u = uEnd * i / (n - 1);
                uvs[2 * i] = new Vector2(u, 0.5f + 0.5f * s); uvs[2 * i + 1] = new Vector2(u, 0.5f - 0.5f * s);   // the twist: facing left, the 'left' edge is below, so it takes the belly row
            }
        }

        /// <summary>How much of the full width fits at sample i: the radius of the bend there over 1.6 world units, clamped 0.45..1 (a coil tighter than the body narrows, never folds).</summary>
        static float Bend(Vector3[] sp, int i)
        {
            int n = sp.Length; if (i < 2 || i > n - 3) return 1f;
            Vector3 a = sp[i - 2], b = sp[i], c = sp[i + 2];
            float ab = D(a, b), bc = D(b, c), ac = D(a, c), area2 = Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)); if (area2 < 1e-6f) return 1f;
            return Mathf.Clamp(ab * bc * ac / (2f * area2) / 1.6f, 0.45f, 1f);                                  // circumradius of the three points
        }
        static float D(Vector3 p, Vector3 q) => Mathf.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y));

        /// <summary>Triangles for samples [from, to] (inclusive): two per quad between neighbouring samples.</summary>
        public static int[] Tris(int from, int to)
        {
            int q = to - from; var t = new int[q * 6]; int k = 0;
            for (int i = 0; i < q; i++) { int v = 2 * i; t[k++] = v; t[k++] = v + 2; t[k++] = v + 1; t[k++] = v + 1; t[k++] = v + 2; t[k++] = v + 3; }
            return t;
        }
    }
}
