using System.Collections.Generic;
using UnityEngine;

// 2026-11-23 (Yan: "we'll need to add a new system for the clarity in the attacks ... a kinda 'counter' on top of their heads signaling the combo ... the space between each dot would be relative to when the move comes out, so 2 attacks / mini delay /
// 2 attacks / mini delay / 1 attack ... kinda like a rhythm game"): while a boss is in a move, a row of marks floats over his head: one per blow still to come, laid out to the RIGHT of a notch above his head at 0.55 tiles per second, so the gap between
// two marks IS the real gap between the two blows (Boss.BeatsOf). They slide toward the notch and are spent as each blow lands. White = parry it, red = dive it. The old single red flash at the glint stays as the "now" cue.
// View only, host-side: the clients do not see a boss's moves yet (the networking carries no boss state), so no counter there.
namespace GameCore
{
    public class BossBeatsView
    {
        const float PerSecond = 0.55f, LookAhead = 3.4f, HeadHeight = 1.15f, MarkW = 0.2f, MarkH = 0.07f;
        const int MaxMarks = 8;
        readonly Transform _root; readonly System.Func<ICombatant, SpriteRenderer> _markerOf;
        readonly Dictionary<object, List<SpriteRenderer>> _marks = new Dictionary<object, List<SpriteRenderer>>();
        readonly List<Boss.Beat> _beats = new List<Boss.Beat>(); readonly List<(float dx, bool red, float alpha)> _layout = new List<(float, bool, float)>(); static Sprite _px;

        /// <summary>The layout, pure (tested): where each mark sits to the right of the notch (tiles) and how opaque it is.</summary>
        public static void Layout(List<Boss.Beat> beats, List<(float dx, bool red, float alpha)> into)
        {
            into.Clear();
            foreach (var b in beats) { if (b.In > LookAhead || into.Count >= MaxMarks) continue; into.Add((Mathf.Max(0f, b.In) * PerSecond, b.Red, Mathf.Clamp01(1f - Mathf.Max(0f, b.In - (LookAhead - 0.5f)) / 0.5f))); }
        }
        public BossBeatsView(Transform root, System.Func<ICombatant, SpriteRenderer> markerOf) { _root = root; _markerOf = markerOf; }
        static Sprite Px() { if (_px != null) return _px; var t = new Texture2D(1, 1, TextureFormat.RGBA32, false); t.SetPixel(0, 0, Color.white); t.Apply(); t.filterMode = FilterMode.Point; return _px = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f, 0, SpriteMeshType.FullRect); }

        SpriteRenderer Mark(List<SpriteRenderer> list, int i)
        {
            while (list.Count <= i) { var go = new GameObject("BossBeat"); go.transform.SetParent(_root, false); var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = Px(); sr.sortingOrder = WorldArt.SortTop + 14; list.Add(sr); }
            return list[i];
        }
        readonly List<(ICombatant by, float inSec)> _npc = new List<(ICombatant, float)>(); readonly List<Boss.Beat> _one = new List<Boss.Beat>(); readonly HashSet<object> _live = new HashSet<object>(); readonly List<object> _gone = new List<object>();
        public void Tick()
        {
            _live.Clear();
            foreach (var f in Boss.Fights) { Boss.BeatsOf(f, _beats); Draw(f, f.Unit, _beats, !f.Gone && Time.time - f.FeintAt < 0.6f, f.Gone); }
            // 2026-12-11 (Yan: melee enemies need the rhythm marker too): a human's swing, one mark until it lands (Melee.NpcSwing); a boss draws his own row above
            Melee.NpcBeats(_npc);
            for (int i = 0; i < _npc.Count; i++) { var u = _npc[i].by; if (Boss.Is(u)) continue; _one.Clear(); _one.Add(new Boss.Beat { In = _npc[i].inSec, Red = false }); Draw(u, u, _one, false, false); }
            // 2026-12-11 (Yan: the Gaunt boss had none): the Elder's slam (a dive clears it) and its scream (take cover) are red
            if (GauntBoss.NextBeat(out float gin)) { _one.Clear(); _one.Add(new Boss.Beat { In = gin, Red = true }); Draw(GauntBoss.Current, GauntBoss.Current, _one, false, false); }
            _gone.Clear(); foreach (var k in _marks.Keys) if (!_live.Contains(k)) _gone.Add(k);
            foreach (var k in _gone) { var l = _marks[k]; for (int i = 0; i < l.Count; i++) if (l[i] != null) Object.Destroy(l[i].gameObject); _marks.Remove(k); }
        }
        void Draw(object key, ICombatant unit, List<Boss.Beat> beats, bool held, bool gone)
        {
            if (key == null) return; _live.Add(key);
            if (!_marks.TryGetValue(key, out var list)) { list = new List<SpriteRenderer>(); _marks[key] = list; }
            var marker = unit != null ? _markerOf(unit) : null; int shown = 0;
            if (marker != null && marker.gameObject.activeInHierarchy && beats.Count > 0 && !gone)
            {
                var head = marker.transform.position + new Vector3(0f, HeadHeight, 0f);
                var notch = Mark(list, 0); notch.transform.position = head; notch.transform.localScale = new Vector3(0.05f, 0.2f, 1f); notch.color = new Color(1f, 1f, 1f, 0.55f); notch.gameObject.SetActive(true); shown = 1;   // the notch: where a blow is "now"
                Layout(beats, _layout); int mi = 0;      // a feint: the held blow's mark (the first) pulses amber while it slides back
                foreach (var (dx, red, alpha) in _layout)
                {
                    var m = Mark(list, shown++); m.transform.position = head + new Vector3(dx, 0f, 0f); m.transform.localScale = new Vector3(MarkW, MarkH, 1f);
                    m.color = red ? new Color(1f, 0.22f, 0.16f, alpha) : new Color(1f, 1f, 0.92f, alpha);
                    if (held && mi == 0) { m.color = Color.Lerp(new Color(1f, 0.72f, 0.18f, alpha), new Color(1f, 1f, 0.92f, alpha), 0.5f + 0.5f * Mathf.Sin(Time.time * 22f)); m.transform.localScale = new Vector3(MarkW * 1.4f, MarkH * 1.6f, 1f); }
                    mi++; m.gameObject.SetActive(true);
                }
            }
            for (int i = shown; i < list.Count; i++) list[i].gameObject.SetActive(false);
        }
    }
}
