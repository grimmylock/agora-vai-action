// 2026-11-30: the eel of the redone fight, drawn from Yan's own drawing (never generated): his body baked as a STRAIGHT strip (boss_eel_body_s0..3.png, 1120 x 80, 140 samples x 8 columns, one wound stage each)
// is cut into thin slices that are laid along a SPINE this file builds every frame from EelDeck's state, turned along the way it runs; the head (his, in profile) goes on the end. The spine's shapes:
//   lurking: the head in the pit north of the deck, swaying, the body trailing away west; head slam: the head rises toward where the outline is and crashes on it when it fills in, stays a moment, goes back;
//   tail slam: the head stays in the pit and the TAIL end is the one that rears and crashes on the strip; serpentine: the head runs the sine band west to east with the body following along the same curve;
//   PINNED: the eel's own clip `pinned` (a rear pose, 620 x 340, anchored at the coil) is played with its head on the pole; DEAD: the clip `pierced`. Both clips are bent from his pixels by ArtSource/bosses/eel_anim.py.
// 2026-12-10 (Yan: "very stiff and breaks several parts of the sprite during movement ... it doesn't use the body's curvature for the moves"): the body is ONE ribbon mesh now (EelRibbon.cs,
// no slices to break), the head turns with its neck, and the moves wind the neck into an S before they strike (_eelCoil): head slam = rear back, hold, strike straight; BITE = rear back away
// from its mark, lunge low; jaws held = the head shakes against the grip; slammed = the head is driven in an arc onto the pole. Still never seen in Unity.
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
        Vector2 _eelHeadSm, _eelHeadV; bool _eelHeadInit; float _eelCoil, _eelCoilGoal, _eelFace = -1f; Vector2 _eelDir = Vector2.left; const float EelHeadBack = 1.6f; Vector2 _eelTailSm; float _eelSide = -1f, _eelHomeX = -6.5f, _eelHomeY = 6.5f;      // _eelSide: which side of the deck it rests on (-1 west, +1 east)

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
        // 2026-12-11 (Yan's playtest: "the old parry animation with closing its mouth also doesn't play"): the jaw frames of the first eel fight are back on the head.
        // boss_eel_jaw_s0..3.png (ArtSource/bosses/eel_bake_jaw.py, his drawing with the lower jaw swung): 7 frames 117 x 102, openness 0 / .2 / .4 / .6 / .8 / 1.0 (as drawn) / 1.4 (forced wide),
        // the same anchor as the head (116, 52: measured against frame 5). The bite: the mouth opens as it rears back, gapes on the lunge, closes as the jaw-holder mashes, shut on the slam.
        static readonly float[] EelJawOpen = { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f, 1.4f }; static readonly Sprite[][] EelJaws = new Sprite[4][];
        static Sprite EelJawSprite(int stage, float open)
        {
            if (EelJaws[stage] == null)
            {
                EelJaws[stage] = new Sprite[7]; var tex = Resources.Load<Texture2D>("Sprites/Fx/boss_eel_jaw_s" + stage);
                if (tex != null) { tex.filterMode = FilterMode.Point; for (int i = 0; i < 7; i++) EelJaws[stage][i] = Sprite.Create(tex, new Rect(i * 117, 0, 117, 102), new Vector2(116f / 117f, 1f - 52f / 102f), EelPpu, 0, SpriteMeshType.FullRect); }
            }
            int best = 0; for (int i = 1; i < 7; i++) if (Mathf.Abs(EelJawOpen[i] - open) < Mathf.Abs(EelJawOpen[best] - open)) best = i;
            return EelJaws[stage][best];
        }
        /// <summary>How open the mouth is for the current move (-1 = as drawn: the plain head sprite).</summary>
        static float EelMouth(EelDeck dk)
        {
            var c = dk.Cur; if (c == null || c.Kind != "bite") return -1f; float now = dk.Now;
            if (c.Side == 0) return now >= c.Hit - 0.15f ? 1.4f : Mathf.Clamp01((now - (c.Hit - EelDeck.BiteTell)) / EelDeck.BiteTell);   // opens as it rears back, gapes as it springs
            if (c.Side == 2) return Mathf.Clamp(1.4f * (1f - c.Centre), 0f, 1.4f);                                                          // the holder forces it shut press by press
            return 0f;                                                                                                                        // jaws shut, slammed into the pole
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
            Vector2 d = A - h; float L = Mathf.Max(0.5f, d.magnitude); Vector2 perp = new Vector2(-d.y, d.x) / L; float bend = L * (0.16f * Mathf.Sin(t * 1.7f + 0.8f) * (1f - _eelCoil) + 0.42f * _eelCoil);       // wound up (coil 1) = a deep S, ready to strike; struck (0) = nearly straight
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

        // ---- the body ribbon: EelRibbon's quads in a few chunks (each its own mesh, sorted by where that part lies on the ground, so a pole in front still hides the body behind it) ----
        const int EelChunk = 10; const float EelHalfW = EelBodyH / EelPpu * 0.5f;
        readonly Vector3[] _eelV = new Vector3[EelN * 2]; readonly Vector2[] _eelUv = new Vector2[EelN * 2];
        void DrawEelRibbon(EelDeck dk, Vector3[] sp, Vector3[] gr, int stage, float t, Color tint)
        {
            float hx = sp[Mathf.Min(8, EelN - 1)].x - sp[0].x;                                                    // > 0: the neck runs off to the right, the head looks left (as drawn)
            if (hx > 0.4f) _eelFace = -1f; else if (hx < -0.4f) _eelFace = 1f;                                       // hysteresis: a neck running straight up or down keeps its last facing (no flicker)
            EelRibbon.Build(sp, EelHalfW, (EelN - 1) * 8f / EelBodyW, _eelV, _eelUv, -_eelFace);
#if UNITY_5_3_OR_NEWER
            var tex = Resources.Load<Texture2D>("Sprites/Fx/boss_eel_body_s" + stage); if (tex == null) return; tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp;
            int chunks = (EelN - 1 + EelChunk - 1) / EelChunk;
            for (int ch = 0; ch < chunks; ch++)
            {
                int a = ch * EelChunk, b = Mathf.Min(EelN - 1, a + EelChunk); var mr = EelChunkRenderer(ch); var mesh = _eelMeshes[ch];
                if (mr.sharedMaterial.mainTexture != tex) mr.sharedMaterial.mainTexture = tex;
                int nv = (b - a + 1) * 2; var v = new Vector3[nv]; var uv = new Vector2[nv]; var col = new Color[nv];
                for (int i = a; i <= b; i++)
                {
                    bool wet = EelOverWater(gr[i].x, gr[i].y) && gr[i].z < 0.45f; Color c0 = wet ? new Color(0.5f, 0.62f, 0.66f, 0.82f) : Color.white;      // the part still under the surface: dark, cold, a little see-through
                    Color cc = dk.Shielded && ((i * 13 + Mathf.FloorToInt(t * 24f) * 7) % 11) < 3 ? new Color(0.7f, 0.93f, 1f, 1f) * (wet ? 0.8f : 1f) : tint * c0;   // the shield's flicker over the skin
                    for (int e = 0; e < 2; e++) { int k = (i - a) * 2 + e; v[k] = _eelV[2 * i + e]; uv[k] = _eelUv[2 * i + e]; col[k] = cc; }
                }
                mesh.Clear(); mesh.vertices = v; mesh.uv = uv; mesh.colors = col; mesh.triangles = EelRibbon.Tris(a, b);
                int mid = (a + b) / 2; mr.sortingOrder = TacticalGridView.SortAt(-(EelArena.Origin.y + gr[mid].y)) + 2 + (EelN - mid) / 20; mr.gameObject.SetActive(true);
            }
            for (int ch = chunks; ch < _eelChunks.Count; ch++) _eelChunks[ch].gameObject.SetActive(false);
#endif
            HideFrom(_eelBody, 0);                                                                                 // the old slices stay hidden
        }
#if UNITY_5_3_OR_NEWER
        readonly List<MeshRenderer> _eelChunks = new List<MeshRenderer>(); readonly List<Mesh> _eelMeshes = new List<Mesh>();
        MeshRenderer EelChunkRenderer(int i)
        {
            while (_eelChunks.Count <= i)
            {
                var go = new GameObject("EelRibbon" + _eelChunks.Count); go.transform.SetParent(_root, false);
                var mf = go.AddComponent<MeshFilter>(); var mesh = new Mesh { name = "EelRibbon" }; mesh.MarkDynamic(); mf.sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>(); var probe = _eelHeadSr != null ? _eelHeadSr : NewSprite("EelMatProbe", null, Color.white, _root, 2);   // the sprites' own (lit) material, so the ribbon is lit like everything else
                mr.sharedMaterial = new UnityEngine.Material(probe.sharedMaterial);
                _eelChunks.Add(mr); _eelMeshes.Add(mesh);
            }
            return _eelChunks[i];
        }
#endif

        void HideEelRibbon()
        {
#if UNITY_5_3_OR_NEWER
            foreach (var m in _eelChunks) if (m != null) m.gameObject.SetActive(false);
#endif
        }

        void DrawEelBody()
        {
            var dk = EelArena.Deck; if (dk != null && Net.Client) dk.Now = Time.time;      // a client's mirror runs on its own clock (NetWorld.ApplyEel anchors the times to it)
            if (LiveEel.On && LiveEel.PoseNow(Time.time)) { LiveEel.Need(); HideFrom(_envFx, 0); HideFrom(_eelBody, 0); HideEelRibbon(); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false); if (_eelClipSr != null) _eelClipSr.gameObject.SetActive(false); return; }          // 2026-12-31: the live one (LiveEel*.cs) draws himself, the water and the deck
            if (dk == null || !dk.Started || EelArena.Unit == null) { HideFrom(_envFx, 0); HideFrom(_eelBody, 0); HideEelRibbon(); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false); if (_eelClipSr != null) _eelClipSr.gameObject.SetActive(false); return; }
            float now = dk.Now, t = Time.time; float hp = EelArena.Hp / (float)EelArena.MaxHp; int stage = hp > 0.75f ? 0 : hp > 0.5f ? 1 : hp > 0.25f ? 2 : 3;
            int baseOrder = WorldArt.SortTop - 3000;
            // ---- the spine: the head and the tail are placed by the state, the BODY LENGTH IS ALWAYS THE SAME (35 tiles, as baked): the neck runs from the head to the pit's coil, the coil in the water takes up whatever
            // length is left (so a far-reaching head does not stretch or squash the body), and the tail runs on from it. A travelling ripple runs down the neck and tail so nothing is a rigid tube.
            bool pinned = dk.Pinned && dk.PinnedPole >= 0, dying = dk.Dead && now - dk.DeadAt < 3.2f;
            if (dk.Dead && !dying) { HideFrom(_envFx, 0); HideFrom(_eelBody, 0); HideEelRibbon(); if (_eelHeadSr != null) _eelHeadSr.gameObject.SetActive(false); return; }
            if (_eelClipSr != null) _eelClipSr.gameObject.SetActive(false);
            var c = dk.Cur;
            // it rests in the open water BESIDE the deck (never over the gantry that runs north from it), on the side nearer to what it is about to hit
            float ease = 1f - Mathf.Exp(-Time.deltaTime * 14f); _eelHomeX = Mathf.Lerp(_eelHomeX, dk.HomeX, ease); _eelHomeY = Mathf.Lerp(_eelHomeY, dk.HomeYNow, ease);      // the logic's resting point (EelDeck.Slide: it glides, the hit target is the same point)
            _eelSide = _eelHomeX > EelFightSpec.CoreW / 2f ? 1f : -1f;
            Vector2 home = new Vector2(_eelHomeX, _eelHomeY); float sway = Mathf.Sin(t * 1.3f);
            Vector2 head = home + new Vector2(sway * 0.8f, 0.9f * Mathf.Sin(t * 2.1f)); float headZ = 0.5f; Vector2 tail = home + new Vector2(_eelSide * 12f + 2f * Mathf.Sin(t * 0.9f), -1f);      // trailing away from the deck
            float tailZ = 0.25f;
            float sinceSlam = now - dk.LastSlamAt; float amp = 0.42f; Color tint = Color.white; _eelCoilGoal = 0f; bool exact = false;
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
            else if (c != null && c.Kind == "bite")
            {   // the bite: rear back away from its mark (S-coiled, head high), tremble, lunge low; held: the head strains against the grip; slammed: driven in an arc onto the pole
                Vector2 tgt = new Vector2(c.X, c.Y); Vector2 away = (home - tgt).normalized;
                if (c.Side == 0)
                {
                    float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)), lunge = Sm(0.88f, 1f, k);
                    Vector2 rear = home + away * 1.8f + new Vector2(0f, -0.8f);
                    head = Vector2.Lerp(Vector2.Lerp(home, rear, Sm(0f, 0.55f, k)), tgt, lunge) + (k > 0.55f && k < 0.88f ? new Vector2(0.07f * Mathf.Sin(t * 53f), 0.05f * Mathf.Cos(t * 47f)) : Vector2.zero);
                    headZ = Mathf.Lerp(0.5f, 2.4f, Sm(0f, 0.55f, k)) * (1f - lunge) + 0.45f * lunge; exact = lunge > 0f; _eelCoilGoal = k < 0.88f ? Sm(0f, 0.5f, k) : 0.1f;
                }
                else if (c.Side == 2)
                {
                    float sh = 0.16f * (1f - c.Centre); head = tgt + new Vector2(sh * Mathf.Sin(t * 31f), 0.7f * sh * Mathf.Cos(t * 37f)); headZ = 0.45f + 0.15f * c.Centre; _eelCoilGoal = 0.35f;
                }
                else
                {
                    int pi = dk.NearestPole(c.X, c.Y); var pole = EelFightSpec.Poles[Mathf.Clamp(pi, 0, 3)]; float toward = pole.x > EelFightSpec.CoreW / 2 ? -1.4f : 1.4f;
                    float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)); Vector2 to = new Vector2(pole.x + 0.5f + toward, pole.y + 0.9f);
                    head = Vector2.Lerp(tgt, to, Sm(0f, 1f, k)); headZ = 0.45f + 1.8f * Mathf.Sin(Mathf.PI * k) * (1f - k * 0.6f); _eelCoilGoal = 0f;
                }
            }
            else if (c != null && c.Kind == "head")
            {
                float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start)); Vector2 tgt = new Vector2(c.X, c.Y); Vector2 away = (home - tgt).normalized;
                Vector2 rear = home + away * 1.4f + new Vector2(0f, -0.6f); float strike = Sm(0.84f, 1f, k);                // rears back over the water, coiled, then strikes straight at the spot
                head = Vector2.Lerp(Vector2.Lerp(home, rear, Sm(0f, 0.5f, k)), tgt, strike) + (k > 0.5f && k < 0.84f ? new Vector2(0.06f * Mathf.Sin(t * 47f), 0.05f * Mathf.Cos(t * 41f)) : Vector2.zero);
                headZ = Mathf.Lerp(0.5f, 3.2f, Sm(0f, 0.5f, k)) * (1f - strike) + 0.15f * strike; exact = strike > 0f; _eelCoilGoal = k < 0.84f ? Sm(0f, 0.45f, k) : 0f;
            }
            else if (c != null && c.Kind == "tail")
            {
                float k = Mathf.Clamp01((now - c.Start) / Mathf.Max(0.05f, c.Hit - c.Start));
                Vector2 tip = c.Side == 0 ? new Vector2(EelFightSpec.TailLength * 0.95f, c.Y) : c.Side == 1 ? new Vector2(EelFightSpec.CoreW - EelFightSpec.TailLength * 0.95f, c.Y) : c.Side == 2 ? new Vector2(c.X, EelFightSpec.TailLength * 0.95f) : new Vector2(c.X, EelFightSpec.CoreH - EelFightSpec.TailLength * 0.95f);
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
            float follow = (c != null && (c.Kind == "head" || c.Kind == "bite")) || sinceSlam < 0.1f || dk.IsRunning || pinned || dying ? 1f : 1f - Mathf.Exp(-Time.deltaTime * 10f);                    // the attacks move on their own curves; the rest is eased
            // 2026-12-19 (review: stiff): the head is a spring-damper (zeta 0.6, 20 rad/s) after its own windup curve, so a strike overshoots its mark and settles; the run, the pin and the death stay exact
            if (dying || pinned || exact || dk.IsRunning || !_eelHeadInit) { _eelHeadSm = head; _eelHeadV = Vector2.zero; }
            else { float h3 = Mathf.Min(Time.deltaTime, 0.033f) / 3f; for (int s3 = 0; s3 < 3; s3++) { _eelHeadV += ((head - _eelHeadSm) * 420f - _eelHeadV * 24.6f) * h3; _eelHeadSm += _eelHeadV * h3; } }
            amp *= 1f + 0.6f * Mathf.Min(1f, _eelHeadV.magnitude / 12f);                                       // the ripple along the body swells while the head moves fast
            _eelTailSm = Vector2.Lerp(_eelTailSm, tail, (c != null && c.Kind == "tail") ? 1f : 1f - Mathf.Exp(-Time.deltaTime * 10f));
            _eelCoil = Mathf.Lerp(_eelCoil, _eelCoilGoal, 1f - Mathf.Exp(-Time.deltaTime * (_eelCoilGoal < _eelCoil ? 18f : 6f)));   // winds up slowly, snaps straight on the strike
            var gnd = new List<Vector3>(); var key = EelSpineKeys(dk, _eelHeadSm - _eelDir * EelHeadBack, headZ, _eelTailSm, tailZ, home, t, amp, gnd);
            var sp = EelResample(key); var gr = EelResampleAux(key, gnd); var tmp = new Vector3[EelN];
            for (int pass = 0; pass < 4; pass++) { for (int i = 1; i < EelN - 1; i++) tmp[i] = sp[i] * 0.5f + (sp[i - 1] + sp[i + 1]) * 0.25f; for (int i = 1; i < EelN - 1; i++) sp[i] = tmp[i]; }
            DrawEelRibbon(dk, sp, gr, stage, t, tint);
            if (_eelHeadSr == null) _eelHeadSr = NewSprite("EelHead", null, Color.white, _root, 2); float mouth = EelMouth(dk); var hs = mouth >= 0f ? (EelJawSprite(stage, mouth) ?? EelHeadSprite(stage)) : EelHeadSprite(stage); _eelHeadSr.gameObject.SetActive(hs != null);
            if (hs != null)
            {
                bool faceLeft = _eelFace < 0f;                                                                                 // the same facing the ribbon used (with its hysteresis)
                _eelHeadSr.sprite = hs; _eelHeadSr.flipX = !faceLeft; _eelHeadSr.sortingOrder = TacticalGridView.SortAt(-(EelArena.Origin.y + gr[0].y)) + 12; _eelHeadSr.transform.position = sp[0];
                Vector3 nd = sp[0] - sp[Mathf.Min(8, EelN - 1)]; float ha = Mathf.Atan2(nd.y, nd.x) * Mathf.Rad2Deg; float rot = faceLeft ? Mathf.DeltaAngle(180f, ha) : Mathf.DeltaAngle(0f, ha);   // the head turns with its neck
                _eelHeadSr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(rot, -40f, 40f));
                float ra = Mathf.Clamp(rot, -40f, 40f) * Mathf.Deg2Rad; _eelDir = new Vector2(Mathf.Cos(ra), Mathf.Sin(ra)) * (faceLeft ? -1f : 1f);
                _eelHeadSr.color = dk.Shielded && Mathf.FloorToInt(t * 20f) % 3 == 0 ? new Color(0.7f, 0.93f, 1f, 1f) : tint;
            }
            DrawEelEnv(dk, gr, t, pinned);
            {
            }
        }
    }
}
