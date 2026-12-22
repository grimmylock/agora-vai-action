// 2026-12-18 (Yan: "pressing the mouse middle button pings a place, and if an enemy is pinged the squad/dog focuses it"): the ping's mark, on every machine (it arrives as a "px" event, Squad.Ping).
// A ground ping: a yellow ring that pulses on the spot and a chevron bobbing over it. An enemy ping: the same in red, riding on the enemy (its marker) for the whole time. 3 s, fading out at the end.
// Plain quads (White), no ready-made effect. Never seen in Unity yet.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        const float PingLife = 3f; const int PingSegments = 18;
        class PingMark { public Vector3 At; public ICombatant On; public float Born; public bool Foe; }
        readonly List<PingMark> _pingMarks = new List<PingMark>();
        readonly List<SpriteRenderer> _pingSr = new List<SpriteRenderer>();

        /// <summary>Play: a "ping" / "ping_focus" px event becomes a mark. True if it was one.</summary>
        bool TakePing(FxEvent e, Vector3 from)
        {
            if (e.Kind != "px" || (e.Px != "ping" && e.Px != "ping_focus")) return false;
            if (_pingMarks.Count > 8) _pingMarks.RemoveAt(0);
            _pingMarks.Add(new PingMark { At = from, On = e.Actor, Born = Time.time, Foe = e.Px == "ping_focus" });
            Sfx.Play("ui_click", null, 0.5f, 0f, 1.4f);
            return true;
        }

        void DrawPings()
        {
            int n = 0; float now = Time.time;
            for (int i = 0; i < _pingMarks.Count; i++)
            {
                var pm = _pingMarks[i]; float t = now - pm.Born;
                if (t > PingLife || (pm.On != null && !pm.On.IsAlive())) { _pingMarks.RemoveAt(i--); continue; }
                var mk = pm.On != null ? _markerOf(pm.On) : null; if (mk != null) pm.At = mk.transform.position;
                float a = Mathf.Clamp01((PingLife - t) / 0.5f), r = 0.45f + 0.12f * Mathf.Sin(t * 9f);
                var col = pm.Foe ? new Color(1f, 0.3f, 0.22f, 0.9f * a) : new Color(1f, 0.85f, 0.3f, 0.9f * a);
                var c0 = pm.At + new Vector3(0f, pm.Foe ? -0.35f : 0f, 0f);
                for (int k = 0; k < PingSegments; k++)                                          // the ring on the ground
                {
                    float a0 = k * Mathf.PI * 2f / PingSegments, a1 = (k + 1) * Mathf.PI * 2f / PingSegments;
                    n = PingLine(n, c0 + new Vector3(Mathf.Cos(a0) * r, Mathf.Sin(a0) * r * 0.55f, 0f), c0 + new Vector3(Mathf.Cos(a1) * r, Mathf.Sin(a1) * r * 0.55f, 0f), col, 0.06f);
                }
                var tip = pm.At + new Vector3(0f, (pm.Foe ? 1.5f : 0.8f) + 0.12f * Mathf.Sin(t * 6f), 0f);   // the chevron over it, pointing down
                n = PingLine(n, tip + new Vector3(-0.22f, 0.25f, 0f), tip, col, 0.08f);
                n = PingLine(n, tip + new Vector3(0.22f, 0.25f, 0f), tip, col, 0.08f);
            }
            HideFrom(_pingSr, n);
        }

        int PingLine(int n, Vector3 a, Vector3 b, Color col, float w)
        {
            float dx = b.x - a.x, dy = b.y - a.y, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.002f) return n;
            var sr = Pooled(_pingSr, n++, "Ping", 12); if (sr == null) return n;
            sr.sprite = White(); sr.color = col;
            sr.transform.position = (a + b) * 0.5f; sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg); sr.transform.localScale = new Vector3(len + w * 0.5f, w, 1f);
            return n;
        }
    }
}
