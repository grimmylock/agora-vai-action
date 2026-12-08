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
        Vector2 _eelHeadSm; bool _eelHeadInit; Vector2 _eelTailSm; float _eelSide = -1f, _eelHomeX = -6.5f, _eelHomeY = 6.5f;      // _eelSide: which side of the deck it rests on (-1 west, +1 east)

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

        const float EelLen = 35f;     // the baked body's length in tiles (140 samples x 0.25)
        static Vector2 EelBez(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float u) { float v = 1f - u; return v * v * v * p0 + 3f * v * v * u * p1 + 3f * v * u * u * p2 + u * u * u * p3; }
        static float EelPolyLen(List<Vector2> l) { float s = 0f; for (int i = 1; i < l.Count; i++) s += Vector2.Distance(l[i], l[i - 1]); return s; }

        /// <summary>Spine key points (screen space) head first: neck (an S-bend that sways) head -> pit coil, then the coil (a spiral in the water that takes up the remaining length), then the tail out of the coil to its tip.
        /// A travelling ripple (amp tiles) runs down the neck and the tail.</summary>
        List<Vector3> EelSpineKeys(EelDeck dk, Vector2 h, float hz, Vector2 tl, float tz, Vector2 home, float t, float amp, List<Vector3> gnd)
        {
            float sg = home.x > EelFightSpec.CoreW / 2f ? 1f : -1f; Vector2 A = home + new Vector2(sg * 3f, 0.3f); var neck = new List<Vector2>(); var nz = new List<float>();
            Vector2 d = A - h; float L = Mathf.Max(0.5f, d.magnitude); Vector2 perp = new Vector2(-d.y, d.x) / L; float bend = 0.16f * L * Mathf.Sin(t * 1.7f + 0.8f) + (dk != null && dk.Cur != null && dk.Cur.Kind == "head" ? 0.08f * L : 0f);
            Vector2 c1 = h + d * 0.33f + perp * bend, c2 = A - d * 0.3f - perp * bend * 0.6f;
            for (int i = 0; i <= 18; i++) { float u = i / 18f; neck.Add(EelBez(h, c1, c2, A, u)); nz.Add(Mathf.Lerp(hz, 0.25f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u * 1.3f)))); }
            // the tail: from the coil's exit point to the tip
            Vector2 exit = A + new Vector2(sg * 1.6f, 0.9f); var tailP = new List<Vector2>(); var tailZ = new List<float>(); Vector2 td = tl - exit; float TL = Mathf.Max(0.5f, td.magnitude); Vector2 tp = new Vector2(-td.y, td.x) / TL;
            Vector2 t1 = exit + td * 0.33f + tp * (0.12f * TL * Mathf.Sin(t * 1.4f)), t2 = tl - td * 0.3f - tp * (0.12f * TL * Mathf.Sin(t * 1.4f + 1f));
            for (int i = 0; i <= 14; i++) { float u = i / 14f; tailP.Add(EelBez(exit, t1, t2, tl, u)); tailZ.Add(Mathf.Lerp(0.25f, tz, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((u - 0.2f) * 1.25f)))); }
            float rest = Mathf.Max(0f, EelLen - EelPolyLen(neck) - EelPolyLen(tailP));
            var pts = new List<Vector3>(); float acc = 0f; int nn = neck.Count;
            for (int i = 0; i < nn; i++) { float u = i / (float)(nn - 1); var pp = neck[i] + new Vector2(-(d.y), d.x) / L * (amp * Mathf.Sin(u * 11f - t * 4.2f) * Mathf.SmoothStep(0f, 1f, u * 2f)); pts.Add(DW(pp.x, pp.y, nz[i])); gnd.Add(new Vector3(pp.x, pp.y, nz[i])); }
            // the coil: a spiral from the neck's end (A) in to the middle and out to the exit, laying down `rest` tiles
            float th = 0f, r0 = 2.1f; Vector2 last = A; int guard = 0;
            while (acc < rest && guard++ < 400)
            {
                th += 0.28f; float r = Mathf.Max(0.5f, r0 - 0.1f * th); var q = A + new Vector2(sg * Mathf.Cos(th + 3.14f), Mathf.Sin(th + 3.14f) * 0.55f) * r; acc += Vector2.Distance(q, last); last = q; pts.Add(DW(q.x, q.y, 0.2f)); gnd.Add(new Vector3(q.x, q.y, 0.2f));
            }
            for (int i = 0; i < tailP.Count; i++) { float u = i / (float)(tailP.Count - 1); var pp = tailP[i] + tp * (amp * Mathf.Sin(u * 9f - t * 4.2f) * Mathf.SmoothStep(0f, 1f, u * 2f)); pts.Add(DW(pp.x, pp.y, tailZ[i])); gnd.Add(new Vector3(pp.x, pp.y, tailZ[i])); }
            return pts;
        }

        /// <summary>The same even-by-arc-length resampling as EelResample, applied to a parallel list (the ground points).</summary>
        static Vector3[] EelResampleAux(List<Vector3> key, List<Vector3> aux)
        {
            var cum = new float[key.Count]; for (int i = 1; i < key.Count; i++) cum[i] = cum[i - 1] + Vector3.Distance(key[i], key[i - 1]);
            var o = new Vector3[EelN]; float total = Mathf.Max(0.01f, cum[key.Count - 1]); int k = 0;
            for (int i = 0; i < EelN; i++)
            {
                float s = total * i / (EelN - 1); while (k < key.Count - 2 && cum[k + 1] < s) k++;
                float seg = Mathf.Max(0.0001f, cum[k + 1] - cum[k]); o[i] = Vector3.Lerp(aux[k], aux[k + 1], Mathf.Clamp01((s - cum[k]) / seg));
            }
            return o;
        }

        void DrawEelBody()
        {
            var dk = EelArena.Deck; if (dk != null && Net.Client) dk.Now = Time.time;      // a client's mirror runs on its own clock (NetWorld.ApplyEel anchors the times to it)
            if (dk == null || !dk.Started || EelArena.Unit == null) { HideFrom(_envFx, 0); HideFrom(_eelBody, 0); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false); if (_eelClipSr != null) _eelClipSr.gameObject.SetActive(false); return; }
            float now = dk.Now, t = Time.time; float hp = EelArena.Hp / (float)EelArena.MaxHp; int stage = hp > 0.75f ? 0 : hp > 0.5f ? 1 : hp > 0.25f ? 2 : 3;
            int baseOrder = WorldArt.SortTop - 3000;
            // ---- the spine: the head and the tail are placed by the state, the BODY LENGTH IS ALWAYS THE SAME (35 tiles, as baked): the neck runs from the head to the pit's coil, the coil in the water takes up whatever
            // length is left (so a far-reaching head does not stretch or squash the body), and the tail runs on from it. A travelling ripple runs down the neck and tail so nothing is a rigid tube.
            bool pinned = dk.Pinned && dk.PinnedPole >= 0, dying = dk.Dead && now - dk.DeadAt < 3.2f;
            if (dk.Dead && !dying) { HideFrom(_envFx, 0); HideFrom(_eelBody, 0); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false); return; }
            if (_eelClipSr != null) _eelClipSr.gameObject.SetActive(false);
            var c = dk.Cur;
            // it rests in the open water BESIDE the deck (never over the gantry that runs north from it), on the side nearer to what it is about to hit
            float ease = 1f - Mathf.Exp(-Time.deltaTime * 14f); _eelHomeX = Mathf.Lerp(_eelHomeX, dk.HomeX, ease); _eelHomeY = Mathf.Lerp(_eelHomeY, dk.HomeYNow, ease);      // the logic's resting point (EelDeck.Slide: it glides, the hit target is the same point)
            _eelSide = _eelHomeX > EelFightSpec.CoreW / 2f ? 1f : -1f;
            Vector2 home = new Vector2(_eelHomeX, _eelHomeY); float sway = Mathf.Sin(t * 1.3f);
            Vector2 head = home + new Vector2(sway * 0.8f, 0.9f * Mathf.Sin(t * 2.1f)); float headZ = 0.5f; Vector2 tail = home + new Vector2(_eelSide * 12f + 2f * Mathf.Sin(t * 0.9f), -1f);      // trailing away from the deck
            float tailZ = 0.25f;
            float sinceSlam = now - dk.LastSlamAt; float amp = 0.3f; Color tint = Color.white;
            if (pinned || dying)
            {   // the head against the pole it was slammed into, the body arching back to the pit; shocked (flicker) while pinned, jerks up and slumps dark when it dies
                int pi = pinned ? dk.PinnedPole : EelArena.LastPole; var pole = EelFightSpec.Poles[Mathf.Clamp(pi, 0, 3)]; float toward = pole.x > EelFightSpec.CoreW / 2 ? -1.4f : 1.4f;
                head = new Vector2(pole.x + 0.5f + toward, pole.y + 0.9f); headZ = 0.25f; amp = 0.5f;
                if (pinned) { head += new Vector2(0.07f * Mathf.Sin(t * 60f), 0.05f * Mathf.Cos(t * 53f)); if (Mathf.FloorToInt(t * 16f) % 3 == 0) tint = new Color(0.7f, 0.93f, 1f, 1f); }
                else { float d = now - dk.DeadAt; headZ = d < 0.5f ? Mathf.Lerp(0.25f, 2.0f, Sm(0f, 0.5f, d)) : Mathf.Lerp(2.0f, 0.1f, Sm(0.5f, 1.6f, d)); head += new Vector2(0.05f * Mathf.Sin(t * 40f) * (1f - Sm(0.3f, 1f, d)), 0f); amp = 0.5f * (1f - Sm(0.5f, 2f, d)); tint = d < 0.4f ? new Color(0.8f, 0.95f, 1f, 1f) : Color.Lerp(Color.white, new Color(0.55f, 0.55f, 0.55f, 1f), Sm(0.4f, 2.5f, d)); }
                _eelHeadInit = false;
            }
            else if (dk.IsRunning)
            {
                float rx = dk.RunXNow; head = new Vector2(rx, EelFightSpec.SerpY(rx, dk.RunCentreNow, dk.RunPhaseNow)); headZ = 0.55f;
            }
            else if (c != null && c.Kind == "head")
            {
                float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)); Vector2 tgt = new Vector2(c.X, c.Y);
                head = Vector2.Lerp(home, tgt, Sm(0f, 0.8f, k)); headZ = Mathf.Lerp(0.5f, 3.0f, Sm(0f, 0.6f, k)) * (1f - Sm(0.86f, 1f, k)) + 0.15f * Sm(0.86f, 1f, k);      // up and over, then crashes down at the end
            }
            else if (c != null && c.Kind == "tail")
            {
                float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start));
                Vector2 tip = c.Side == 0 ? new Vector2(EelFightSpec.TailLength * 0.85f, c.Y) : c.Side == 1 ? new Vector2(EelFightSpec.CoreW - EelFightSpec.TailLength * 0.85f, c.Y) : c.Side == 2 ? new Vector2(c.X, EelFightSpec.TailLength * 0.85f) : new Vector2(c.X, EelFightSpec.CoreH - EelFightSpec.TailLength * 0.85f);
                tail = Vector2.Lerp(tail, tip, Sm(0f, 0.8f, k)); tailZ = Mathf.Lerp(0.25f, 3.2f, Sm(0f, 0.6f, k)) * (1f - Sm(0.86f, 1f, k)) + 0.15f * Sm(0.86f, 1f, k);
            }
            else if (sinceSlam < EelFightSpec.Expose + 0.45f && sinceSlam >= 0f && dk.LastSlamKind == 1)
            {
                float back = Sm(EelFightSpec.Expose, EelFightSpec.Expose + 0.45f, sinceSlam); head = Vector2.Lerp(new Vector2(dk.LastSlamX, dk.LastSlamY), home, back); headZ = Mathf.Lerp(0.15f, 0.5f, back);        // stays down a moment, then draws back
            }
            else if (sinceSlam < EelFightSpec.Expose + 0.45f && sinceSlam >= 0f && dk.LastSlamKind == 2)
            {
                float back = Sm(EelFightSpec.Expose, EelFightSpec.Expose + 0.45f, sinceSlam); tail = Vector2.Lerp(new Vector2(dk.LastSlamX, dk.LastSlamY), tail, back); tailZ = Mathf.Lerp(0.15f, 0.25f, back);
            }
            if (!_eelHeadInit) { _eelHeadSm = head; _eelTailSm = tail; _eelHeadInit = true; }
            float follow = (c != null && c.Kind == "head") || sinceSlam < 0.1f || dk.IsRunning || pinned || dying ? 1f : 1f - Mathf.Exp(-Time.deltaTime * 10f);                    // the attacks move on their own curves; the rest is eased
            _eelHeadSm = Vector2.Lerp(_eelHeadSm, head, follow); _eelTailSm = Vector2.Lerp(_eelTailSm, tail, (c != null && c.Kind == "tail") ? 1f : 1f - Mathf.Exp(-Time.deltaTime * 10f));
            var gnd = new List<Vector3>(); var key = EelSpineKeys(dk, _eelHeadSm, headZ, _eelTailSm, tailZ, home, t, amp, gnd);
            var sp = EelResample(key); var gr = EelResampleAux(key, gnd); var tmp = new Vector3[EelN];
            for (int pass = 0; pass < 4; pass++) { for (int i = 1; i < EelN - 1; i++) tmp[i] = sp[i] * 0.5f + (sp[i - 1] + sp[i + 1]) * 0.25f; for (int i = 1; i < EelN - 1; i++) sp[i] = tmp[i]; }
            var sl = EelBodySlices(stage); int n = 0;
            for (int i = 0; i + 1 < EelN; i++)
            {
                int i0 = Mathf.Max(0, i - 2), i1 = Mathf.Min(EelN - 1, i + 2); float ang = Mathf.Atan2(sp[i1].y - sp[i0].y, sp[i1].x - sp[i0].x) * Mathf.Rad2Deg; bool left = sp[Mathf.Min(EelN - 1, i + 1)].x < sp[Mathf.Max(0, i - 1)].x;
                float seg = Vector3.Distance(sp[i], sp[i + 1]);
                for (int kq = 0; kq < EelSub; kq++)
                {
                    var sr = Pooled(_eelBody, n++, "EelBody", 2); if (sr == null) continue; int si = i * EelSub + kq; if (si >= sl.Length || sl[si] == null) { sr.gameObject.SetActive(false); continue; }
                    sr.sprite = sl[si]; sr.flipX = left; bool wet = EelOverWater(gr[i].x, gr[i].y) && gr[i].z < 0.45f; Color col0 = wet ? new Color(0.5f, 0.62f, 0.66f, 0.82f) : Color.white;      // the part still under the surface: dark, cold and a little see-through
                    sr.color = dk.Shielded && ((i * 13 + Mathf.FloorToInt(t * 24f) * 7) % 11) < 3 ? new Color(0.7f, 0.93f, 1f, 1f) * (wet ? 0.8f : 1f) : tint * col0;       // the shield's flicker over the skin
                    sr.sortingOrder = TacticalGridView.SortAt(-(EelArena.Origin.y + gr[i].y)) + 2 + (EelN - i) / 20 - kq / 2;      // sorted by where it lies on the ground, like a unit: behind a pole that is in front of it
                    sr.transform.position = Vector3.Lerp(sp[i], sp[i + 1], kq / (float)EelSub); sr.transform.rotation = Quaternion.Euler(0f, 0f, left ? ang + 180f : ang);
                    sr.transform.localScale = new Vector3(Mathf.Clamp(seg / EelSub * 1.5f / (EelSliceW / EelPpu), 1f, 6f), 1f, 1f);
                }
            }
            HideFrom(_eelBody, n);
            if (_eelHeadSr == null) _eelHeadSr = NewSprite("EelHead", null, Color.white, _root, 2); var hs = EelHeadSprite(stage); _eelHeadSr.gameObject.SetActive(hs != null);
            if (hs != null)
            {
                bool faceLeft = sp[Mathf.Min(6, EelN - 1)].x >= sp[0].x;                                                      // the neck runs off to the right of the head: it looks left, as drawn
                _eelHeadSr.sprite = hs; _eelHeadSr.flipX = !faceLeft; _eelHeadSr.sortingOrder = TacticalGridView.SortAt(-(EelArena.Origin.y + gr[0].y)) + 12; _eelHeadSr.transform.position = sp[0]; _eelHeadSr.transform.rotation = Quaternion.identity;
                _eelHeadSr.color = dk.Shielded && Mathf.FloorToInt(t * 20f) % 3 == 0 ? new Color(0.7f, 0.93f, 1f, 1f) : tint;
            }
            DrawEelEnv(dk, gr, t, pinned);
            {
            }
        }
    }
}
