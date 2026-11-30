// 2026-11-30: the eel of the redone fight, drawn from Yan's own drawing (never generated): his body baked as a STRAIGHT strip (boss_eel_body_s0..3.png, 1120 x 80, 140 samples x 8 columns, one wound stage each)
// is cut into thin slices that are laid along a SPINE this file builds every frame from EelDeck's state, turned along the way it runs; the head (his, in profile) goes on the end. The spine's shapes:
//   lurking: the head in the pit north of the deck, swaying, the body trailing away west; head slam: the head rises toward where the outline is and crashes on it when it fills in, stays a moment, goes back;
//   tail slam: the head stays in the pit and the TAIL end is the one that rears and crashes on the strip; serpentine: the head runs the sine band west to east with the body following along the same curve;
//   PINNED: the eel's own clip `pinned` (a rear pose, 620 x 340, anchored at the coil) is played with its head on the pole; DEAD: the clip `pierced`. Both clips are bent from his pixels by ArtSource/bosses/eel_anim.py.
// First pass, never seen in Unity: smoothing, slice stretch and the sort order are the old fight's (EelSump view) numbers, the shapes are new. The old per-segment 'thin the inside of a bend' trick is left out.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        const float EelPpu = 32f; const int EelBodyW = 1120, EelBodyH = 80, EelSliceW = 6, EelSub = 2, EelN = 140, EelHeadW = 117, EelHeadH = 92;
        static readonly Sprite[][] EelSlices = new Sprite[4][]; static readonly Sprite[] EelHeads = new Sprite[4]; static Sprite[] _eelPinned, _eelPierced;
        readonly List<SpriteRenderer> _eelBody = new List<SpriteRenderer>(); SpriteRenderer _eelHeadSr, _eelClipSr;
        Vector2 _eelHeadSm; bool _eelHeadInit; Vector2 _eelTailSm;

        static Sprite[] EelBodySlices(int stage)
        {
            if (EelSlices[stage] != null) return EelSlices[stage]; int cnt = EelN * EelSub;
            var tex = Resources.Load<Texture2D>("Sprites/Fx/boss_eel_body_s" + stage); if (tex == null) return EelSlices[stage] = new Sprite[cnt];
            tex.filterMode = FilterMode.Point; var l = new Sprite[cnt];
            for (int q = 0; q < cnt; q++) l[q] = Sprite.Create(tex, new Rect(Mathf.Clamp(q * (8 / EelSub) - 1, 0, EelBodyW - EelSliceW), 0, EelSliceW, EelBodyH), new Vector2(0.5f, 0.5f), EelPpu, 0, SpriteMeshType.FullRect);
            return EelSlices[stage] = l;
        }
        static Sprite EelHeadSprite(int stage)
        {
            if (EelHeads[stage] != null) return EelHeads[stage]; var tex = Resources.Load<Texture2D>("Sprites/Fx/boss_eel_head_s" + stage); if (tex == null) return null;
            tex.filterMode = FilterMode.Point; return EelHeads[stage] = Sprite.Create(tex, new Rect(0, 0, EelHeadW, EelHeadH), new Vector2(116f / EelHeadW, 1f - 52f / EelHeadH), EelPpu, 0, SpriteMeshType.FullRect);   // anchor: where the body grows from
        }
        static Sprite[] EelClip(string name, int n)
        {
            var tex = Resources.Load<Texture2D>("Sprites/Fx/boss_eel_" + name); var l = new Sprite[n]; if (tex == null) return l; tex.filterMode = FilterMode.Point;
            for (int i = 0; i < n; i++) l[i] = Sprite.Create(tex, new Rect(i * 620, 0, 620, 340), new Vector2(450f / 620f, 1f - 235f / 340f), EelPpu, 0, SpriteMeshType.FullRect); return l;
        }

        static float Sm(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }

        /// <summary>Resample a polyline of screen points (x, y; z already folded into y) into EelN points evenly along it.</summary>
        static Vector3[] EelResample(List<Vector3> key)
        {
            var cum = new float[key.Count]; for (int i = 1; i < key.Count; i++) cum[i] = cum[i - 1] + Vector3.Distance(key[i], key[i - 1]);
            var o = new Vector3[EelN]; float total = Mathf.Max(0.01f, cum[key.Count - 1]); int k = 0;
            for (int i = 0; i < EelN; i++)
            {
                float s = total * i / (EelN - 1); while (k < key.Count - 2 && cum[k + 1] < s) k++;
                float seg = Mathf.Max(0.0001f, cum[k + 1] - cum[k]); o[i] = Vector3.Lerp(key[k], key[k + 1], Mathf.Clamp01((s - cum[k]) / seg));
            }
            return o;
        }

        void DrawEelBody()
        {
            var dk = EelArena.Deck;
            if (dk == null || !dk.Started || EelArena.Unit == null) { HideFrom(_eelBody, 0); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false); if (_eelClipSr != null) _eelClipSr.gameObject.SetActive(false); return; }
            float now = dk.Now, t = Time.time; float hp = EelArena.Unit.Hp / (float)EelArena.MaxHp; int stage = hp > 0.75f ? 0 : hp > 0.5f ? 1 : hp > 0.25f ? 2 : 3;
            int baseOrder = WorldArt.SortTop - 3000;
            // ---- the clips: pinned (head on the pole) and pierced (the death)
            bool pinned = dk.Pinned && dk.PinnedPole >= 0, dying = dk.Dead && now - dk.DeadAt < 22f / 15f + 1.5f;
            if (pinned || dying)
            {
                HideFrom(_eelBody, 0); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false);
                int pi = pinned ? dk.PinnedPole : EelArena.LastPole; var pole = EelFightSpec.Poles[Mathf.Clamp(pi, 0, 3)]; bool east = pole.x > EelFightSpec.CoreW / 2;
                _eelPinned ??= EelClip("pinned", 10); _eelPierced ??= EelClip("pierced", 22);
                float mx = 273.4f / 32f, my = 73.9f / 32f;                                                    // the clip's head (mouth point) sits 8.5 tiles left of and 2.3 above its anchor: put that on the pole
                float ax = pole.x + 0.5f + (east ? -mx : mx), ay = pole.y + 0.5f + my;
                if (_eelClipSr == null) _eelClipSr = NewSprite("EelClip", null, Color.white, _root, 2); _eelClipSr.gameObject.SetActive(true);
                Sprite fr = pinned ? _eelPinned[Mathf.FloorToInt(t * 15f) % 10] : _eelPierced[Mathf.Clamp(Mathf.FloorToInt((now - dk.DeadAt) * 15f), 0, 21)];
                _eelClipSr.sprite = fr; _eelClipSr.flipX = east; _eelClipSr.sortingOrder = baseOrder; _eelClipSr.color = Color.white; _eelClipSr.transform.position = DW(ax, ay); _eelClipSr.transform.rotation = Quaternion.identity; _eelClipSr.transform.localScale = Vector3.one;
                return;
            }
            if (_eelClipSr != null) _eelClipSr.gameObject.SetActive(false);
            if (dk.Dead) { HideFrom(_eelBody, 0); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false); return; }
            // ---- the spine's key points (core coordinates; y down), head first. The rest place: in the pit north of the deck.
            Vector2 home = new Vector2(10.5f, -6.5f); float sway = Mathf.Sin(t * 1.3f);
            Vector2 head = home + new Vector2(sway * 1.2f, 0.6f * Mathf.Sin(t * 2.1f)); float headZ = 0.5f; Vector2 tail = home + new Vector2(-12f + 2f * Mathf.Sin(t * 0.9f), -1f); float tailZ = 0.25f;
            var c = dk.Cur; float sinceSlam = now - dk.LastSlamAt;
            if (dk.IsRunning)
            {
                float rx = dk.RunXNow; head = new Vector2(rx, EelFightSpec.SerpY(rx, dk.RunCentreNow, dk.RunPhaseNow)); headZ = 0.55f;
            }
            else if (c != null && c.Kind == "head")
            {
                float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)); Vector2 tgt = new Vector2(c.X, c.Y);
                head = Vector2.Lerp(home, tgt, Sm(0f, 0.8f, k)); headZ = Mathf.Lerp(0.5f, 3.0f, Sm(0f, 0.6f, k)) * (1f - Sm(0.86f, 1f, k)) + 0.15f * Sm(0.86f, 1f, k);      // up and over, then crashes down at the end
            }
            else if (c != null && (c.Kind == "tail"))
            {
                float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start));
                Vector2 tip = c.Side == 0 ? new Vector2(EelFightSpec.TailLength * 0.85f, c.Y) : c.Side == 1 ? new Vector2(EelFightSpec.CoreW - EelFightSpec.TailLength * 0.85f, c.Y) : c.Side == 2 ? new Vector2(c.X, EelFightSpec.TailLength * 0.85f) : new Vector2(c.X, EelFightSpec.CoreH - EelFightSpec.TailLength * 0.85f);
                tail = Vector2.Lerp(tail, tip, Sm(0f, 0.8f, k)); tailZ = Mathf.Lerp(0.25f, 3.2f, Sm(0f, 0.6f, k)) * (1f - Sm(0.86f, 1f, k)) + 0.15f * Sm(0.86f, 1f, k);
            }
            else if (sinceSlam < 0.9f && sinceSlam >= 0f && dk.LastSlamKind == 1)
            {
                float back = Sm(0.45f, 0.9f, sinceSlam); head = Vector2.Lerp(new Vector2(dk.LastSlamX, dk.LastSlamY), home, back); headZ = Mathf.Lerp(0.15f, 0.5f, back);        // stays down a moment, then draws back
            }
            else if (sinceSlam < 0.9f && sinceSlam >= 0f && dk.LastSlamKind == 2)
            {
                float back = Sm(0.45f, 0.9f, sinceSlam); tail = Vector2.Lerp(new Vector2(dk.LastSlamX, dk.LastSlamY), tail, back); tailZ = Mathf.Lerp(0.15f, 0.25f, back);
            }
            if (!_eelHeadInit) { _eelHeadSm = head; _eelTailSm = tail; _eelHeadInit = true; }
            float follow = (c != null && c.Kind == "head") || sinceSlam < 0.1f || dk.IsRunning ? 1f : 1f - Mathf.Exp(-Time.deltaTime * 10f);                                  // the attacks move on their own curves; the rest is eased
            _eelHeadSm = Vector2.Lerp(_eelHeadSm, head, follow); _eelTailSm = Vector2.Lerp(_eelTailSm, tail, (c != null && c.Kind == "tail") ? 1f : 1f - Mathf.Exp(-Time.deltaTime * 10f));
            var key = new List<Vector3>(); Vector2 h2 = _eelHeadSm, t2 = _eelTailSm;
            if (dk.IsRunning)
            {   // the body follows along the same sine the head runs: sample the band behind it (west of it), straight on past the west edge
                for (int i = 0; i < 40; i++) { float x = h2.x - i * 0.9f; float y = x >= -3f ? EelFightSpec.SerpY(x, dk.RunCentreNow, dk.RunPhaseNow) : EelFightSpec.SerpY(-3f, dk.RunCentreNow, dk.RunPhaseNow); key.Add(DW(x, y, 0.5f)); }
            }
            else
            {
                Vector2 mid = home + new Vector2(-3f, 0.3f);                                                                  // the coil's middle, in the pit
                var cps = new[] { h2, Vector2.Lerp(h2, mid, 0.5f) + new Vector2(0f, -0.8f), mid, Vector2.Lerp(mid, t2, 0.5f) + new Vector2(0f, 0.6f), t2 };
                float[] zs = { headZ, Mathf.Lerp(headZ, 0.3f, 0.5f), 0.25f, Mathf.Lerp(0.25f, tailZ, 0.5f), tailZ };
                for (int s = 0; s <= 36; s++)
                {
                    float u = s / 36f * 4f; int a = Mathf.Min(3, Mathf.FloorToInt(u)); float f = u - a;                       // Catmull-ish: a plain piecewise blend of the five points, smoothed below
                    var p = Vector2.Lerp(cps[a], cps[a + 1], f); float z = Mathf.Lerp(zs[a], zs[a + 1], f);
                    float arch = Mathf.Sin(Mathf.PI * Mathf.Clamp01(s / 36f)) * (c != null && c.Kind == "head" ? 0.6f : 0.0f); key.Add(DW(p.x, p.y, z + arch));
                }
            }
            var sp = EelResample(key); var tmp = new Vector3[EelN];
            for (int pass = 0; pass < 4; pass++) { for (int i = 1; i < EelN - 1; i++) tmp[i] = sp[i] * 0.5f + (sp[i - 1] + sp[i + 1]) * 0.25f; for (int i = 1; i < EelN - 1; i++) sp[i] = tmp[i]; }
            var sl = EelBodySlices(stage); int n = 0;
            for (int i = 0; i + 1 < EelN; i++)
            {
                int i0 = Mathf.Max(0, i - 2), i1 = Mathf.Min(EelN - 1, i + 2); float ang = Mathf.Atan2(sp[i1].y - sp[i0].y, sp[i1].x - sp[i0].x) * Mathf.Rad2Deg; bool left = sp[Mathf.Min(EelN - 1, i + 1)].x < sp[Mathf.Max(0, i - 1)].x;
                float seg = Vector3.Distance(sp[i], sp[i + 1]);
                for (int kq = 0; kq < EelSub; kq++)
                {
                    var sr = Pooled(_eelBody, n++, "EelBody", 2); if (sr == null) continue; int si = i * EelSub + kq; if (si >= sl.Length || sl[si] == null) { sr.gameObject.SetActive(false); continue; }
                    sr.sprite = sl[si]; sr.flipX = left; sr.color = dk.Shielded && ((i * 13 + Mathf.FloorToInt(t * 24f) * 7) % 11) < 3 ? new Color(0.7f, 0.93f, 1f, 1f) : Color.white;       // the shield's flicker over the skin
                    sr.sortingOrder = baseOrder + (EelN - i) * EelSub - kq; sr.transform.position = Vector3.Lerp(sp[i], sp[i + 1], kq / (float)EelSub); sr.transform.rotation = Quaternion.Euler(0f, 0f, left ? ang + 180f : ang);
                    sr.transform.localScale = new Vector3(Mathf.Clamp(seg / EelSub * 1.5f / (EelSliceW / EelPpu), 1f, 6f), 1f, 1f);
                }
            }
            HideFrom(_eelBody, n);
            if (_eelHeadSr == null) _eelHeadSr = NewSprite("EelHead", null, Color.white, _root, 2); var hs = EelHeadSprite(stage); _eelHeadSr.gameObject.SetActive(hs != null);
            if (hs != null)
            {
                bool faceLeft = sp[Mathf.Min(6, EelN - 1)].x >= sp[0].x;                                                      // the neck runs off to the right of the head: it looks left, as drawn
                _eelHeadSr.sprite = hs; _eelHeadSr.flipX = !faceLeft; _eelHeadSr.sortingOrder = baseOrder + EelN * EelSub + 2; _eelHeadSr.transform.position = sp[0]; _eelHeadSr.transform.rotation = Quaternion.identity;
                _eelHeadSr.color = dk.Shielded && Mathf.FloorToInt(t * 20f) % 3 == 0 ? new Color(0.7f, 0.93f, 1f, 1f) : Color.white;
            }
        }
    }
}
