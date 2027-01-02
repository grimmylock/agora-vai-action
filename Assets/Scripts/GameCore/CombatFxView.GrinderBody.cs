// 2026-12-10 (Yan: the Grinder gets "a body similar to the eel", 30% bigger, coming out of the tunnels): the worm as GrinderBody's path, drawn like the eel's ribbon.
// The body is ONE ribbon of quads along the visible part of the path (from the hole, or the tail, to the head) with the code-drawn strip boss_grinder_body.png
// (ArtSource/grinder_body_test.py export: 45 x 3.25 tiles, u = 0 at the head) mapped by distance from the head, so it never stretches; the head is the old sprite's mouth
// at 4x (Yan's pick), turned with the neck (at most 40 degrees) and mirrored when the neck runs off to the left. A slow ripple runs along it so it is never a rigid tube.
// Buffers are kept (no allocation per frame); the meshes are in chunks so props in front of a stretch still hide it.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        const int GrN = 184, GrChunk = 20; const float GrStep = 0.25f;
        readonly Dictionary<int, Vector3[]> _grSpBy = new Dictionary<int, Vector3[]>();
        readonly Vector3[] _grV = new Vector3[GrN * 2]; readonly Vector2[] _grUv = new Vector2[GrN * 2];
        float _grFace = 1f; SpriteRenderer _grHead;

        void DrawGrinder()
        {
            LiveStalagmites.Update_(); LiveGrinder.Update_(); if (LiveGrinder.Owns || !GrinderBody.Active || GrinderBody.PathLen <= 0f) { HideGrinder(); return; }
            float to = Mathf.Min(GrinderBody.HeadS, GrinderBody.PathLen), from = GrinderBody.VisibleFrom, len = to - from;
            if (len < 0.3f) { HideGrinder(); return; }                                                    // down its hole: nothing is out
            int n = Mathf.Clamp(Mathf.CeilToInt(len / GrStep) + 1, 2, GrN); float t = Time.time; bool still = GrinderBody.Stunned || GrinderBody.Dead;
            if (!_grSpBy.TryGetValue(n, out var sp)) _grSpBy[n] = sp = new Vector3[n];
            for (int i = 0; i < n; i++)
            {   // head first (i = 0), tile space -> world (x, -y); a ripple across the body, none at the ends, none when it lies still
                float s = to - len * i / (n - 1); var p = GrinderBody.At(s); var a = GrinderBody.At(s - 0.5f); var b = GrinderBody.At(s + 0.5f);
                float tx = b.x - a.x, ty = b.y - a.y, tl = Mathf.Max(1e-4f, Mathf.Sqrt(tx * tx + ty * ty)); float edge = Mathf.Min(1f, Mathf.Min(i, n - 1 - i) / 12f);
                float w = still ? 0f : 0.13f * edge * Mathf.Sin(t * 2.2f - s * 0.45f);
                if (GrinderBody.Idling) w += 0.5f * Mathf.Max(0f, 1f - i / 22f) * Mathf.Sin(t * 1.3f + i * 0.08f);    // 2026-12-11 (playtest): between moves the head and neck weave, looking for you
                sp[i] = new Vector3(p.x - ty / tl * w, -(p.y + tx / tl * w), 0f);
            }
            float hx = sp[Mathf.Min(8, n - 1)].x - sp[0].x;                                               // > 0: the neck runs off to the right, the head looks left (as the sprite is drawn)
            if (hx > 0.4f) _grFace = -1f; else if (hx < -0.4f) _grFace = 1f;
            for (int i = 0; i < n * 2; i++) { _grV[i] = Vector3.zero; _grUv[i] = Vector2.zero; }
            BuildGrinder(sp, n, len / GrinderBody.Length);
            Color tint = GrinderBody.Dead ? new Color(0.55f, 0.52f, 0.5f, 1f) : Color.white;
#if UNITY_5_3_OR_NEWER
            var tex = Resources.Load<Texture2D>("Sprites/Fx/boss_grinder_body"); if (tex == null) { HideGrinder(); return; } tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp;
            int chunks = (n - 1 + GrChunk - 1) / GrChunk;
            for (int ch = 0; ch < chunks; ch++)
            {
                int a = ch * GrChunk, b = Mathf.Min(n - 1, a + GrChunk); var mr = GrChunkRenderer(ch); var mesh = _grMeshes[ch]; int nv = (b - a + 1) * 2;
                if (mr.sharedMaterial.mainTexture != tex) mr.sharedMaterial.mainTexture = tex;
                var v = _grChunkV[ch]; var uv = _grChunkUv[ch]; var col = _grChunkC[ch]; v.Clear(); uv.Clear(); col.Clear();
                for (int k = a * 2; k < (b + 1) * 2; k++) { v.Add(_grV[k]); uv.Add(_grUv[k]); col.Add(tint); }
                mesh.Clear(); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetColors(col); mesh.SetTriangles(GrTris(b - a), 0);
                int mid = (a + b) / 2; mr.sortingOrder = TacticalGridView.SortAt(sp[mid].y) + 2; mr.gameObject.SetActive(nv > 2);
            }
            for (int ch = chunks; ch < _grChunks.Count; ch++) _grChunks[ch].gameObject.SetActive(false);
#endif
            // the head: a code-drawn maw, turned and squashed to the heading (below)
            if (_grHead == null) _grHead = NewSprite("GrinderHead", null, Color.white, _root, 2);
            var hs = GrinderHead(); _grHead.gameObject.SetActive(hs != null); if (hs == null) return;
            // 2026-12-23 (Yan: "fix the grinder's mouth with code draw stuff ... make it so it fits the angle"): the code-drawn maw (grinder_body_test.py maw()) is a round mouth seen head-on; it points where the neck points
            // (rotated to the heading) and is squashed along it by how far it faces away from the camera: straight down the screen = a full circle, sideways = an oval, up the screen = a flat dome (darker)
            float nx = sp[0].x - sp[Mathf.Min(4, n - 1)].x, ny = sp[0].y - sp[Mathf.Min(4, n - 1)].y, nl = Mathf.Max(1e-3f, Mathf.Sqrt(nx * nx + ny * ny));
            float toCam = 0.5f * (1f - ny / nl), sq = 0.35f + 0.65f * toCam;                                   // world y is up: ny < 0 = heading down the screen
            _grHead.sprite = hs; _grHead.flipX = false; _grHead.color = new Color(tint.r * (0.65f + 0.35f * toCam), tint.g * (0.65f + 0.35f * toCam), tint.b * (0.65f + 0.35f * toCam), 1f);
            _grHead.transform.position = sp[0]; _grHead.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(ny, nx) * Mathf.Rad2Deg); _grHead.transform.localScale = new Vector3(sq, 1f, 1f);
            _grHead.sortingOrder = TacticalGridView.SortAt(sp[0].y) + 12;
        }

        /// <summary>EelRibbon's quads for the first n samples (its Build takes a whole array; this one reads n of them into the kept buffers): u from 0 at the head to uEnd.</summary>
        void BuildGrinder(Vector3[] sp, int n, float uEnd)
        {
            EelRibbon.Build(sp, GrinderBody.HalfWidth, uEnd, _grBuildV(n), _grBuildUv(n), -_grFace);
            var bv = _grBuildV(n); var buv = _grBuildUv(n); for (int i = 0; i < n * 2; i++) { _grV[i] = bv[i]; _grUv[i] = buv[i]; }
        }
        readonly Dictionary<int, Vector3[]> _grBv = new Dictionary<int, Vector3[]>(); readonly Dictionary<int, Vector2[]> _grBuv = new Dictionary<int, Vector2[]>();
        Vector3[] _grBuildV(int n) { if (!_grBv.TryGetValue(n, out var a)) _grBv[n] = a = new Vector3[n * 2]; return a; }
        Vector2[] _grBuildUv(int n) { if (!_grBuv.TryGetValue(n, out var a)) _grBuv[n] = a = new Vector2[n * 2]; return a; }
        readonly Dictionary<int, int[]> _grTris = new Dictionary<int, int[]>();
        int[] GrTris(int q) { if (!_grTris.TryGetValue(q, out var t)) _grTris[q] = t = EelRibbon.Tris(0, q); return t; }

        Sprite _grHeadSprite; bool _grHeadTried;
        Sprite GrinderHead()
        {
            if (_grHeadTried) return _grHeadSprite; _grHeadTried = true;
#if UNITY_5_3_OR_NEWER
            var tex = Resources.Load<Texture2D>("Sprites/Fx/boss_grinder_head"); if (tex == null) return null; tex.filterMode = FilterMode.Point;
            _grHeadSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 32f);
#endif
            return _grHeadSprite;
        }

        void HideGrinder()
        {
            if (_grHead != null) _grHead.gameObject.SetActive(false);
#if UNITY_5_3_OR_NEWER
            for (int ch = 0; ch < _grChunks.Count; ch++) _grChunks[ch].gameObject.SetActive(false);
#endif
        }
#if UNITY_5_3_OR_NEWER
        readonly List<MeshRenderer> _grChunks = new List<MeshRenderer>(); readonly List<Mesh> _grMeshes = new List<Mesh>();
        readonly List<List<Vector3>> _grChunkV = new List<List<Vector3>>(); readonly List<List<Vector2>> _grChunkUv = new List<List<Vector2>>(); readonly List<List<Color>> _grChunkC = new List<List<Color>>();
        MeshRenderer GrChunkRenderer(int i)
        {
            while (_grChunks.Count <= i)
            {
                var go = new GameObject("GrinderRibbon" + _grChunks.Count); go.transform.SetParent(_root, false);
                var mf = go.AddComponent<MeshFilter>(); var mesh = new Mesh { name = "GrinderRibbon" }; mesh.MarkDynamic(); mf.sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>(); var probe = _grHead != null ? _grHead : NewSprite("GrinderMatProbe", null, Color.white, _root, 2);   // the sprites' own (lit) material
                mr.sharedMaterial = new UnityEngine.Material(probe.sharedMaterial);
                _grChunks.Add(mr); _grMeshes.Add(mesh); _grChunkV.Add(new List<Vector3>(GrChunk * 2 + 2)); _grChunkUv.Add(new List<Vector2>(GrChunk * 2 + 2)); _grChunkC.Add(new List<Color>(GrChunk * 2 + 2));
            }
            return _grChunks[i];
        }
#endif
    }
}
