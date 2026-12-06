// 2026-12-06: the drawing half of the frame debug view (FrameDebug.cs). Called from TickBoxes while FrameDebug.On; reuses its line pool (BoxLine).
// Per live enemy: white = where the HIT model puts its feet, cyan cross = the sprite's anchor (pivot), green = the lowest opaque row of the picture (where its feet are DRAWN),
// grey box = the picture, yellow box = the target (nearest the mouse), magenta box = the frame that lands the blow is up. A gap between the white and the green line is a hitbox that does not line up.
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        struct DbgBox { public float x, y, width, height; public DbgBox(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; } public float xMin => x; public float yMin => y; public float xMax => x + width; public float yMax => y + height; }
        void DbgRect(DbgBox r, Color c, float t = 0.03f)
        {
            BoxLine(r.xMin, r.yMax, r.xMax, r.yMax, c); BoxLine(r.xMin, r.yMin, r.xMax, r.yMin, c);
            BoxLine(r.xMin, r.yMin, r.xMin, r.yMax, c); BoxLine(r.xMax, r.yMin, r.xMax, r.yMax, c);
        }

        void TickFrameDebug()
        {
            ICombatant best = null; float bestD = 5f;
            var cur = FrameDebug.Cursor; var pinned = FrameDebug.Of(FrameDebug.Target);
            bool keep = pinned != null && pinned.Pinned && FrameDebug.Target != null && FrameDebug.Target.IsAlive();
            foreach (var u in EncounterState.Enemies)
            {
                if (u == null || !u.IsAlive()) continue;
                var m = _markerOf(u); if (m == null || m.sprite == null || !m.gameObject.activeInHierarchy) continue;
                var (ux, uy) = Ballistics.Pos(u); float feet = -(uy + Ballistics.FeetBelow);
                var sp = m.sprite; var sc = m.transform.lossyScale; var bb = sp.bounds; float fx = m.flipX ? -1f : 1f;
                float cx = m.transform.position.x + bb.center.x * sc.x * fx, cy = m.transform.position.y + bb.center.y * sc.y, ex = bb.size.x * 0.5f * sc.x, ey = bb.size.y * 0.5f * sc.y;
                var box = new DbgBox(cx - ex, cy - ey, ex * 2f, ey * 2f);
                if (cur.HasValue && !keep) { float dx = Mathf.Max(Mathf.Max(box.xMin - cur.Value.x, 0f), cur.Value.x - box.xMax), dy = Mathf.Max(Mathf.Max(box.yMin - cur.Value.y, 0f), cur.Value.y - box.yMax), d = Mathf.Sqrt(dx * dx + dy * dy); if (d < bestD) { bestD = d; best = u; } }
                bool isT = u == FrameDebug.Target, hit = FrameDebug.OnHitFrame(u);
                DbgRect(box, hit ? new Color(1f, 0.1f, 1f, 0.9f) : isT ? new Color(1f, 0.95f, 0.2f, 0.8f) : new Color(0.7f, 0.7f, 0.7f, 0.45f));
                if (hit) DbgRect(new DbgBox(box.x + 0.04f, box.y + 0.04f, box.width - 0.08f, box.height - 0.08f), new Color(1f, 0.1f, 1f, 0.9f));
                BoxLine(ux - 0.7f, feet, ux + 0.7f, feet, new Color(1f, 1f, 1f, 0.9f));                                       // the hit model's feet
                var p = m.transform.position; BoxLine(p.x - 0.12f, p.y, p.x + 0.12f, p.y, new Color(0.2f, 0.9f, 1f, 0.95f)); BoxLine(p.x, p.y - 0.12f, p.x, p.y + 0.12f, new Color(0.2f, 0.9f, 1f, 0.95f));   // the anchor
                float df = FrameDebug.DrawnFeetY(m); if (!float.IsNaN(df)) BoxLine(box.xMin, df, box.xMax, df, new Color(0.3f, 1f, 0.3f, 0.9f));   // the drawn feet
            }
            if (!keep && best != null) FrameDebug.Target = best; else if (!keep && cur.HasValue) FrameDebug.Target = null;
        }
    }
}
