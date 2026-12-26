// 2026-12-26: a thrown grenade, smoke can or bottle in the air (until now it left the hand unseen and went off where it landed). It arrives as a "px" event "lob:<item>" (Explosions.Throw) on every machine, so friends see it too; new moves only (SuitPose.On).
// It leaves the hand, turns over in an arc, bounces once and lies there; a frag's last half second blinks. The rules (when and where it goes off) are Explosions.cs's. Never leaves anything behind: it is gone when its time is up.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        class Lob { public ICombatant By; public string Item; public Vector3 To, From; public float Leaves, Lands, Ends; public bool Off; public SpriteRenderer Sr, Shade; }
        readonly List<Lob> _lobs = new List<Lob>();

        /// <summary>Play: a "lob:" event starts one. True if it was one. Rounds = 1/100 s until it leaves the hand, Seconds = flight and fuse.</summary>
        bool TakeLob(FxEvent e, Vector3 from, Vector3 to)
        {
            if (e.Kind != "px" || !e.Px.StartsWith("lob:")) return false;
            string item = e.Px.Substring(4); float now = Time.time, dx = to.x - from.x, dy = to.y - from.y, d = Mathf.Sqrt(dx * dx + dy * dy); if (_lobs.Count > 15) return true;
            if (e.Actor is HumanEnemy) SuitAct.Thrown[e.Actor] = (now, item);
            var l = new Lob { By = e.Actor, Item = item, To = to, From = from, Leaves = now + Mathf.Max(e.Rounds * 0.01f, SuitAct.Release), Ends = now + e.Rounds * 0.01f + e.Seconds }; l.Lands = Mathf.Min(now + e.Rounds * 0.01f + Mathf.Max(d / Explosions.ThrowSpeed, 0.16f), Mathf.Max(l.Ends, l.Leaves + 0.1f)); l.Ends = Mathf.Max(l.Ends, l.Lands);
            l.Sr = NewSprite("Lob", HeldWeaponView.ItemSprite(item), Color.white, _root, 6); l.Shade = NewSprite("LobShade", null, new Color(0f, 0f, 0f, 0.3f), _root, 2); l.Sr.enabled = l.Shade.enabled = false; _lobs.Add(l); return true;
        }

        void DrawLobs()
        {
            float now = Time.time;
            for (int i = _lobs.Count - 1; i >= 0; i--)
            {
                var l = _lobs[i]; if (now >= l.Ends) { Object.Destroy(l.Sr.gameObject); Object.Destroy(l.Shade.gameObject); _lobs.RemoveAt(i); continue; }
                if (now < l.Leaves) continue;
                if (!l.Off)
                {
                    l.Off = true; l.Sr.enabled = l.Shade.enabled = true; var m = l.By != null ? _markerOf(l.By) : null; if (m != null) l.From = m.transform.position; if (l.By is HumanEnemy h && !h.IsAlive()) l.To = l.From + new Vector3(0.3f, -0.4f, 0f);      // killed with his arm back
                    float ax = l.To.x - l.From.x, ay = l.To.y - l.From.y, al = Mathf.Max(0.01f, Mathf.Sqrt(ax * ax + ay * ay)); if (al > 1f) l.From += new Vector3(ax / al * 0.55f, ay / al * 0.4f, 0f); Sfx.Play("swing", l.From, 0.45f, 0.06f, 1.2f);
                }
                float k = Mathf.Clamp01((now - l.Leaves) / Mathf.Max(0.01f, l.Lands - l.Leaves)), dist = Vector3.Distance(l.To, l.From), after = now - l.Lands, z = 0.65f * (1f - k) + (0.35f + 0.16f * dist) * 4f * k * (1f - k), spin = l.Item == "molotov" ? 620f : 900f, deg = (l.To.x < l.From.x ? 1f : -1f) * spin * (now - l.Leaves);
                if (after > 0f) { float b = Mathf.Clamp01(after / 0.26f); z = 0.22f * 4f * b * (1f - b); deg = (l.To.x < l.From.x ? 1f : -1f) * (spin * (l.Lands - l.Leaves) + 260f * b); }
                var g = l.From + (l.To - l.From) * k; int order = TacticalGridView.SortAt(g.y); l.Sr.transform.position = new Vector3(g.x, g.y - 0.3f + z, 0f); l.Sr.transform.localRotation = Quaternion.Euler(0f, 0f, deg); l.Sr.sortingOrder = order + 8;
                if (l.Item == "molotov") l.Sr.sprite = HeldWeaponView.ItemSprite(now % 0.16f < 0.08f ? "molotov_b" : "molotov");
                l.Sr.color = l.Item == "frag" && l.Ends - now < 0.5f && now % 0.12f < 0.05f ? new Color(1f, 0.45f, 0.35f) : Color.white;
                float w = 0.3f * (1f - 0.4f * Mathf.Clamp01(z)); l.Shade.transform.position = new Vector3(g.x, g.y - 0.42f, 0f); l.Shade.transform.localScale = new Vector3(w, w * 0.4f, 1f); l.Shade.sortingOrder = order - 2;
            }
        }
    }
}
