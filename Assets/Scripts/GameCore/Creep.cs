// 2027-01-02 (Yan: "can these grows be animated starting from the middle point of the dungeon?"): the grown Specimen's overgrowth in Lab Gamma stirs, from the middle of the lab on, more and more towards him.
// Each piece of it (a picture of the map's own sheet, WorldArt.Carried) is drawn as a mesh whose points, one every 4 map pixels, wander a little: thin cords most, the heart of a nest hardly, nothing at a wall, a door or a room's edge.
// A slow beat of light runs through it towards the Signal Room, and it is livelier round a player's feet. How far each point may go is worked out when the sheet is packed (pack_map.py -> Resources/Sprites/creep_<map>.txt).
// A picture only, by this machine's clock: no rule, no collision, nothing for the network.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class Creep
    {
        public static bool On = true;
        const int Step = 4; const float Reach = 2.5f, Lively = 0.7f, Near = 3.2f * 16f, MarkX = 70.5f * 16f, MarkY = 38.5f * 16f;      // map pixels; the mark: SpecimenGrown's place in the Signal Room
        public sealed class Piece
        {
            public string Place; public int Cols, Rows; public float X0, Y0; public float[] Go, S1, C1, S2, C2, S3, C3;       // Go: how far a point may go, 0..1; then the sine and cosine of where in each wave it stands, so a frame needs no sines
            public float X(int i) => X0 + i % Cols * Step; public float Y(int i) => Y0 + i / Cols * Step;
        }
        static string _map; static Dictionary<string, Piece> _pieces;
        public static int Count => _pieces?.Count ?? 0;

        /// <summary>The piece a picture of this map is, or null: it lies still.</summary>
        public static Piece Of(string picture)
        {
            if (_map != TerrainMap.ZoneId) { _map = TerrainMap.ZoneId; _pieces = null; var t = Resources.Load<TextAsset>("Sprites/creep_" + _map); if (t != null && !string.IsNullOrEmpty(t.text)) _pieces = Read(t.text); }
            return On && _pieces != null && _pieces.TryGetValue(picture, out var p) ? p : null;
        }
        public static Dictionary<string, Piece> Read(string text)
        {
            var all = new Dictionary<string, Piece>();
            foreach (var l in text.Split('\n'))
            {
                var f = l.Split(' '); if (f.Length < 6) continue; var p = new Piece { X0 = int.Parse(f[1]), Y0 = int.Parse(f[2]), Cols = int.Parse(f[3]), Rows = int.Parse(f[4]), Place = f.Length > 6 ? f[6].Trim() : "" }; int n = p.Cols * p.Rows; if (f[5].Length < n) continue;
                p.Go = new float[n]; p.S1 = new float[n]; p.C1 = new float[n]; p.S2 = new float[n]; p.C2 = new float[n]; p.S3 = new float[n]; p.C3 = new float[n];
                for (int i = 0; i < n; i++)
                {
                    float x = p.X(i), y = p.Y(i), a = 0.21f * y + 0.8f * Mathf.Sin(0.045f * x), b = 0.19f * x + 0.9f * Mathf.Sin(0.05f * y), c = Mathf.Sqrt((x - MarkX) * (x - MarkX) + (y - MarkY) * (y - MarkY)) / 38f;
                    p.Go[i] = (f[5][i] - '0') / 60f; p.S1[i] = Mathf.Sin(a); p.C1[i] = Mathf.Cos(a); p.S2[i] = Mathf.Sin(b); p.C2[i] = Mathf.Cos(b); p.S3[i] = Mathf.Sin(c); p.C3[i] = Mathf.Cos(c);
                }
                all[f[0]] = p;
            }
            return all;
        }
        // where the players stand, map pixels (filled once a frame)
        static readonly float[] _px = new float[8], _py = new float[8]; static int _players;
        public static void Look() { _players = 0; for (int i = 0; i < Player.All.Count && _players < 8; i++) { var (x, y) = Rt.Centre(Player.All[i]); _px[_players] = x * 16f; _py[_players++] = y * 16f; } }

        /// <summary>Where every point of it is now: dx, dy in map pixels (y down), glow 0..1 the beat passing through. All pieces share one field, so they never part at their seams.</summary>
        public static void Pose(Piece p, float now, float[] dx, float[] dy, float[] glow)
        {
            float s1 = Mathf.Sin(1.7f * now), c1 = Mathf.Cos(1.7f * now), s2 = Mathf.Sin(1.35f * now), c2 = Mathf.Cos(1.35f * now), s3 = Mathf.Sin(2.1f * now), c3 = Mathf.Cos(2.1f * now), calm = 0.8f + 0.2f * Mathf.Sin(0.43f * now);
            for (int i = 0, n = p.Go.Length; i < n; i++)
            {
                float go = p.Go[i]; if (go <= 0f) { dx[i] = dy[i] = glow[i] = 0f; continue; }
                float stir = calm, x = p.X(i), y = p.Y(i); for (int k = 0; k < _players; k++) { float a = x - _px[k], b = y - _py[k], d = a * a + b * b; if (d < Near * Near) stir += Lively * (1f - d / (Near * Near)); }
                go *= Reach * (stir > 1.5f ? 1.5f : stir); dx[i] = go * (p.S1[i] * c1 + p.C1[i] * s1); dy[i] = 0.7f * go * (p.S2[i] * c2 + p.C2[i] * s2); float beat = p.S3[i] * c3 + p.C3[i] * s3; glow[i] = beat > 0f ? beat * beat * beat : 0f;
            }
        }

        // ---- drawing (TacticalGridView places it where the still picture would be)
        sealed class View { public Piece P; public GameObject Go; public MeshRenderer R; public UnityEngine.Mesh Mesh; public SpriteRenderer Still; }
        static readonly Dictionary<int, View> Views = new Dictionary<int, View>(); static UnityEngine.Material _lit, _flat; static Texture2D _skin; static float _next;
        static readonly float[] Dx = new float[256], Dy = new float[256], Glow = new float[256]; static readonly List<Vector3> V = new List<Vector3>(256); static readonly Color32[] C = new Color32[256];
        public static void Clear() { foreach (var v in Views.Values) if (v.Go != null) Object.Destroy(v.Go); Views.Clear(); }
        public static void Drop(int key) { if (!Views.TryGetValue(key, out var v)) return; if (v.Go != null) Object.Destroy(v.Go); if (v.Still != null) v.Still.enabled = true; Views.Remove(key); }
        public static void Place(int key, WorldArt.Spr s, SpriteRenderer still)
        {
            var p = Of(s.Name); if (p == null || s.Tex == null || p.Go.Length > 256) { Drop(key); return; }
            if (Views.TryGetValue(key, out var had) && had.P == p && had.Go != null) { still.enabled = false; return; }
            Drop(key); var v = new View { P = p, Go = new GameObject("Creep"), Mesh = new UnityEngine.Mesh(), Still = still }; v.Mesh.MarkDynamic(); v.Go.transform.SetParent(still.transform.parent, false); v.Go.AddComponent<MeshFilter>().sharedMesh = v.Mesh; v.R = v.Go.AddComponent<MeshRenderer>(); v.Go.AddComponent<LiveGun.OwnMesh>().Mesh = v.Mesh;
            if (_skin != s.Tex || _flat == null)
            {
                _skin = s.Tex; _lit = LiveElder.Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, s.Tex); _flat = LiveElder.Skinned("Sprites/Default", null, s.Tex); if (_lit != null && s.Nrm != null) _lit.SetTexture("_NormalMap", s.Nrm);
            }
            int n = p.Go.Length; var uv = new List<Vector2>(n); var tri = new List<int>(); var up = new List<Vector3>(n); V.Clear();
            for (int i = 0; i < n; i++) { uv.Add(new Vector2((s.X + i % p.Cols * Step * s.S) / (float)s.SrcW, 1f - (s.Y + i / p.Cols * Step * s.S) / (float)s.SrcH)); up.Add(new Vector3(0f, 0f, -1f)); V.Add(new Vector3(p.X(i) / 16f, -p.Y(i) / 16f, 0f)); C[i] = new Color32(255, 255, 255, 255); }
            for (int r = 0; r + 1 < p.Rows; r++) for (int c = 0; c + 1 < p.Cols; c++) { int a = r * p.Cols + c, b = a + p.Cols; tri.Add(a); tri.Add(a + 1); tri.Add(b); tri.Add(a + 1); tri.Add(b + 1); tri.Add(b); }
            v.Mesh.SetVertices(V); v.Mesh.SetUVs(0, uv); v.Mesh.SetColors(C, 0, n); v.Mesh.SetNormals(up); v.Mesh.SetTriangles(tri, 0);
#if UNITY_5_3_OR_NEWER
            var along = new List<Vector4>(n); for (int i = 0; i < n; i++) along.Add(new Vector4(1f, 0f, 0f, -1f)); v.Mesh.SetTangents(along); v.Mesh.bounds = new Bounds(new Vector3((p.X0 + p.Cols * 2f) / 16f, -(p.Y0 + p.Rows * 2f) / 16f, 0f), new Vector3(p.Cols / 4f + 1f, p.Rows / 4f + 1f, 1f));
#endif
            v.Go.transform.position = new Vector3(0f, 0f, 0.03f);              // behind the sprites' plane: this shader writes depth (LiveElder.View.cs)
            v.R.sortingLayerName = still.sortingLayerName; v.R.sortingOrder = still.sortingOrder; v.R.sharedMaterial = Lighting2D.On && _lit != null ? _lit : _flat; still.enabled = false; Views[key] = v;
        }
        /// <summary>Thirty times a second, only what the camera sees.</summary>
        public static void Tick(float now)
        {
            if (Views.Count == 0 || now < _next && _next - now < 1f) return; var cam = Camera.main; if (cam == null) return; _next = now + 1f / 30f;
            using (Perf.Sec("creep"))
            {
                Look(); var at = cam.transform.position; float h = cam.orthographicSize + 2f, w = h * Mathf.Max(1f, cam.aspect) + 2f; var use = Lighting2D.On && _lit != null ? _lit : _flat;
                foreach (var kv in Views)
                {
                    var v = kv.Value; var p = v.P; if (v.Go == null || p.X0 / 16f > at.x + w || (p.X0 + p.Cols * Step) / 16f < at.x - w || p.Y0 / 16f > -at.y + h || (p.Y0 + p.Rows * Step) / 16f < -at.y - h) continue;
                    if (v.R.sharedMaterial != use) v.R.sharedMaterial = use; Pose(p, now, Dx, Dy, Glow); V.Clear();
                    for (int i = 0; i < p.Go.Length; i++) { V.Add(new Vector3((p.X(i) + Dx[i]) / 16f, -(p.Y(i) + Dy[i]) / 16f, 0f)); byte b = Tone(p.Go[i], Glow[i]); C[i] = new Color32(b, b, b, 255); }
                    v.Mesh.SetVertices(V); v.Mesh.SetColors(C, 0, p.Go.Length);
                }
            }
        }
        static byte Tone(float go, float glow) => (byte)(255f * (1f - 0.24f * Mathf.Clamp01(go * 1.6f) * (1f - glow)));      // between beats a little darker than it was painted; the beat brings it back up

        // ---- the harness: the same field on a still picture (WorldArt.ComposePreviewAt); -1 = off
        public static float PreviewAt = -1f;
        /// <summary>Which pixel of the picture shows at (x, y) of it (sheet pixels, S to a map px), and how bright.</summary>
        public static void Source(Piece p, int S, float x, float y, float[] dx, float[] dy, float[] glow, out int sx, out int sy, out float tone)
        {
            float u = x, v = y, g = 0f, go = 0f;
            for (int k = 0; k < 3; k++)
            {
                float cx = Mathf.Clamp(u / (Step * S), 0f, p.Cols - 1.001f), cy = Mathf.Clamp(v / (Step * S), 0f, p.Rows - 1.001f); int i = (int)cy * p.Cols + (int)cx; float a = cx - (int)cx, b = cy - (int)cy;
                float At(float[] q) => (q[i] * (1 - a) + q[i + 1] * a) * (1 - b) + (q[i + p.Cols] * (1 - a) + q[i + p.Cols + 1] * a) * b;
                u = x - At(dx) * S; v = y - At(dy) * S; g = At(glow); go = At(p.Go);
            }
            sx = Mathf.FloorToInt(u); sy = Mathf.FloorToInt(v); tone = Tone(go, g) / 255f;
        }
    }
}
