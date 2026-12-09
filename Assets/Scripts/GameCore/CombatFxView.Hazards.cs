// The hazard kit's picture (Hazards.cs), drawn every frame from Hazards.All with pooled quads and two small procedural sprites. First-pass look, never run in Unity.
// One grammar for every boss: PALE + DASHED + breathing = coming (telegraph), BRIGHT + SOLID with a white core = hurts (danger), GREY and fading = harmless (recovery). The tint is per boss (Hazards.Tints; placeholder colours).
// Also: while the Pallid Elder stands outside your light only his green maw shows (a small pulsing glow where his mouth is).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        readonly List<SpriteRenderer> _hz = new List<SpriteRenderer>();
        static Sprite _discSprite;
        static Sprite DiscSprite()
        {
            if (_discSprite != null) return _discSprite;
            const int S = 64; var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; var px = new Color32[S * S];
            for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float d = Mathf.Sqrt((x - 31.5f) * (x - 31.5f) + (y - 31.5f) * (y - 31.5f)); px[y * S + x] = d <= 31.5f ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0); }
            tex.SetPixels32(px); tex.Apply(); return _discSprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
        }
        static Color HazardTint(string tint)
        {
            switch (tint) { case "amber": return new Color(1f, 0.72f, 0.2f); case "lantern": return new Color(0.3f, 0.9f, 0.85f); case "web": return new Color(0.82f, 0.7f, 1f); case "pale": return new Color(0.92f, 0.92f, 0.92f); case "volt": return new Color(0.45f, 0.75f, 1f); case "ember": return new Color(1f, 0.25f, 0.2f); case "tide": return new Color(0.15f, 0.45f, 0.85f); default: return new Color(0.55f, 0.95f, 0.2f); }
        }

        void DrawHazards()
        {
            int n = 0; float now = Time.time;
            void Quad(float ax, float ay, float bx, float by, float width, Color col, int order = 3)
            {
                float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.01f) return;
                var sr = Pooled(_hz, n++, "Hazard", order); if (sr == null) return; sr.sortingOrder = order >= 8 ? WorldArt.SortTop + order : order;
                sr.sprite = White(); sr.color = col; sr.transform.position = W((ax + bx) / 2f, (ay + by) / 2f, 0.1f);
                sr.transform.rotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(dy, dx) * Mathf.Rad2Deg); sr.transform.localScale = new Vector3(len, width, 1f);
            }
            void Round(Sprite spr, float cx, float cy, float radius, Color col, int order = 3)
            {
                var sr = Pooled(_hz, n++, "Hazard", order); if (sr == null) return; sr.sortingOrder = order >= 8 ? WorldArt.SortTop + order : order;
                sr.sprite = spr; sr.color = col; sr.transform.position = W(cx, cy, 0.1f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one * 2f * radius;
            }
            foreach (var h in Hazards.All)
            {
                string st = h.StateAt(now); var tint = HazardTint(h.Tint); float tele = Mathf.Max(0.05f, h.TautAt - h.Born), u = Mathf.Clamp01((now - h.Born) / tele), breathe = 0.5f + 0.5f * Mathf.Sin(now * 9f);
                float fade = st == "recovery" ? Mathf.Clamp01((h.GoneAt - now) / Mathf.Max(0.1f, h.GoneAt - h.SlackAt)) : 1f;
                Color col = st == "telegraph" ? new Color(tint.r, tint.g, tint.b, 0.08f + 0.10f * u + 0.04f * breathe) : st == "danger" ? new Color(tint.r, tint.g, tint.b, 0.45f) : new Color(0.55f, 0.55f, 0.55f, 0.18f * fade);
                bool faint = h.Tint == "ember";      // Yan's pick for the eel (2026-12-07, style B): a soft ground tint, no edges, no dashes; same timing
                if (faint) { col = st == "telegraph" ? new Color(tint.r, tint.g, tint.b, 0.05f + 0.11f * u) : st == "danger" ? new Color(tint.r, tint.g, tint.b, 0.22f) : new Color(0.55f, 0.55f, 0.55f, 0.15f * fade); }
                if (h.Shape == HazardShape.Disc && h.R > 6f) col.a *= 0.5f;      // a huge disc (the mind pulse) must not wash the whole room
                Color edge = st == "telegraph" ? new Color(tint.r, tint.g, tint.b, 0.3f + 0.2f * u) : st == "danger" ? new Color(1f, 1f, 0.9f, 0.6f) : new Color(0.7f, 0.7f, 0.7f, 0.3f * fade);
                switch (h.Shape)
                {
                    case HazardShape.Line:
                        {
                            float dx = h.Bx - h.Ax, dy = h.By - h.Ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.05f) break; float ux = dx / len, uy = dy / len, nx = -uy * h.Width * 0.5f, ny = ux * h.Width * 0.5f;
                            Quad(h.Ax, h.Ay, h.Bx, h.By, h.Width, col);
                            if (faint) { }
                            else if (st == "danger") Quad(h.Ax, h.Ay, h.Bx, h.By, Mathf.Max(0.12f, h.Width * 0.3f), edge, 4);
                            else if (st == "telegraph") for (float d = 0f; d < len; d += 0.9f) { float e = Mathf.Min(len, d + 0.5f); foreach (int sgn in new[] { -1, 1 }) Quad(h.Ax + ux * d + nx * sgn, h.Ay + uy * d + ny * sgn, h.Ax + ux * e + nx * sgn, h.Ay + uy * e + ny * sgn, 0.08f, edge, 4); }   // dashed edges
                            break;
                        }
                    case HazardShape.Disc:
                        Round(DiscSprite(), h.Ax, h.Ay, h.R * (st == "telegraph" ? 0.35f + 0.65f * u : 1f), col);                  // the blob comes down: the fill grows to the ring
                        if (st != "recovery" && !faint) Round(RingSprite(), h.Ax, h.Ay, h.R, edge, 4);
                        break;
                    case HazardShape.Ring:
                        Round(RingSprite(), h.Ax, h.Ay, h.R, edge, 4); Round(RingSprite(), h.Ax, h.Ay, h.R + h.Width * 0.5f, col, 3); Round(RingSprite(), h.Ax, h.Ay, Mathf.Max(0.1f, h.R - h.Width * 0.5f), col, 3);
                        break;
                    default:                                                                                                    // CONE: a fan of rays
                        for (int k = 0; k <= 8; k++) { float a = (h.Angle - h.Span * 0.5f + h.Span * k / 8f) * Mathf.Deg2Rad; Quad(h.Ax, h.Ay, h.Ax + Mathf.Cos(a) * h.R, h.Ay + Mathf.Sin(a) * h.R, k == 0 || k == 8 ? 0.12f : 0.3f, k == 0 || k == 8 ? edge : col, 3); }
                        break;
                }
            }
            // the Ferryman's tide: the dry lee of every wreck (the water goes round a car), shown while a band runs
            bool tide = false; foreach (var th in Hazards.All) if (th.Tint == "tide" && th.StateAt(now) != "recovery") { tide = true; break; }      // (a client's mirror has no damage, so it cannot tell a band from its marker: both show the lee)
            if (tide) { var wr = FerrymanBoss.Wrecks(); for (int i = 0; i < wr.Count; i++) Round(DiscSprite(), wr[i].x + 0.5f, wr[i].y + 0.5f, FerrymanBoss.DryRadius, new Color(0.75f, 0.7f, 0.6f, 0.3f), 5); }
            // the Gallery Choir's helmet lamps: a burning glow on each face (a lit lamp is a target; a broken one is a dark ring that relights); first pass, no sprite
            for (int i = 0; i < SingerBoss.Lamps.Count; i++)
            {
                var l = SingerBoss.Lamps[i]; if (l.U == null) continue; var (lx, ly) = Ballistics.Pos(l.U); var lc = HazardTint("amber"); float pulse = 0.5f + 0.5f * Mathf.Sin(now * 6f + i);
                if (!l.Down) { Round(DiscSprite(), lx, ly - 0.5f, 0.45f, new Color(lc.r, lc.g, lc.b, 0.25f + 0.2f * pulse), 9); Round(DiscSprite(), lx, ly - 0.5f, 0.2f, new Color(1f, 0.95f, 0.7f, 0.9f), 10); }
                else Round(RingSprite(), lx, ly - 0.5f, 0.35f, new Color(0.5f, 0.5f, 0.5f, 0.45f), 9);
            }
            // the Grinder's crew: three small rusty targets (a disc each; the unit itself is not drawn)
            foreach (var cu in ExcavatorBoss.Crew) { if (!cu.IsAlive()) continue; var (cx, cy) = Ballistics.Pos(cu); Round(DiscSprite(), cx, cy - 0.4f, 0.4f, new Color(0.75f, 0.45f, 0.2f, 0.55f), 9); Round(DiscSprite(), cx, cy - 0.4f, 0.18f, new Color(1f, 0.8f, 0.5f, 0.9f), 10); }
            // the Pallid Elder in the dark: only his maw shows
            foreach (var f in Boss.Fights)
            {
                if (f.Def != MotherHollow.Def || f.Gone || f.Finished || f.Broken || !f.Unit.IsAlive() || Vision.Shows(f.Unit)) continue;
                var (hx, hy) = Ballistics.Pos(f.Unit); Player near = null; float bd = float.MaxValue; foreach (var q in Player.All) { float d = CombatantUtil.Distance(q, f.Unit); if (q.IsAlive() && d < bd) { bd = d; near = q; } }
                var (mx, my) = MotherHollow.Mouth(hx, hy, near != null ? Ballistics.Pos(near).x : hx + 1f); var gc = HazardTint("acid"); float pulse = 0.5f + 0.5f * Mathf.Sin(now * 3.2f);
                Round(DiscSprite(), mx, my, 0.9f, new Color(gc.r, gc.g, gc.b, 0.10f + 0.06f * pulse), 9); Round(DiscSprite(), mx, my, 0.4f, new Color(gc.r, gc.g, gc.b, 0.55f + 0.25f * pulse), 10);
            }
            HideFrom(_hz, n);
        }
    }
}
