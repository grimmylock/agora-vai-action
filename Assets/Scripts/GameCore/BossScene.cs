// 2026-12-31: what the live bosses' attacks look like, for the Pallid Elder and the eel alike (the Elder Gaunt has his own, LiveElder.*): flat pictures and ribbons out of one sheet (ArtSource/mutants3d/boss_fx/pieces.py), laid down anew every picture in
// three layers: on the floor, standing among the bodies (sorted one by one), over everything. A boss's own file fills the layers from the state of the fight; this one only draws them. Nothing here decides anything and nothing is sent.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    /// <summary>A layer: a mesh made of quads in tiles (x right, y up: the map's rows are negative), each corner with its own colour. Flat: lit, so it needs to say which way it faces. No garbage once it has grown.</summary>
    internal sealed class Quads
    {
        const int Most = 6000; public readonly Vector3[] V = new Vector3[Most]; public readonly Vector2[] U = new Vector2[Most]; public readonly Color32[] C = new Color32[Most]; public readonly int[] T = new int[Most / 4 * 6]; public int N; public bool Flat; static readonly Vector3[] Toward = new Vector3[Most]; public UnityEngine.Mesh Mesh;
        public Quads() { for (int i = 0; i < Most / 4; i++) { T[i * 6] = i * 4; T[i * 6 + 1] = i * 4 + 1; T[i * 6 + 2] = i * 4 + 2; T[i * 6 + 3] = i * 4; T[i * 6 + 4] = i * 4 + 2; T[i * 6 + 5] = i * 4 + 3; } }
        /// <summary>Four corners, clockwise from the lower left as the picture lies: (u0, v0), (u0, v1), (u1, v1), (u1, v0).</summary>
        public void Put(float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy, float u0, float v0, float u1, float v1, Color32 c0, Color32 c1)
        {
            if (N + 4 > Most) return; V[N] = new Vector3(ax, ay, 0f); V[N + 1] = new Vector3(bx, by, 0f); V[N + 2] = new Vector3(cx, cy, 0f); V[N + 3] = new Vector3(dx, dy, 0f); U[N] = new Vector2(u0, v0); U[N + 1] = new Vector2(u0, v1); U[N + 2] = new Vector2(u1, v1); U[N + 3] = new Vector2(u1, v0); C[N] = C[N + 1] = c0; C[N + 2] = C[N + 3] = c1; N += 4;
        }
        public void Hand() { if (Mesh == null) { Mesh = new UnityEngine.Mesh(); Mesh.MarkDynamic(); } Mesh.Clear(); if (N == 0) return; Mesh.SetVertices(V, 0, N); Mesh.SetUVs(0, U, 0, N); Mesh.SetColors(C, 0, N); if (Flat) { if (Toward[0].z == 0f) for (int i = 0; i < Most; i++) Toward[i] = new Vector3(0f, 0f, -1f); Mesh.SetNormals(Toward, 0, N); } Mesh.SetTriangles(T, 0, N / 4 * 6, 0, false); Mesh.bounds = new Bounds(Vector3.zero, new Vector3(9999f, 9999f, 1f)); }
    }

    internal static partial class BossScene
    {
        internal struct Pic { public float U0, V0, U1, V1, W, H; }
        /// <summary>A picture that stands among the bodies: its middle, how high over its place on the floor (Y, y down) that is, its size in tiles, turned by Turn degrees; Row: which floor row it is sorted by.</summary>
        internal struct Stands { public Pic P; public float X, Y, High, W, H, Turn; public Color32 C; public bool Lit; }
        static Dictionary<string, Pic> _pics; static Texture2D _sheet; static bool _tried; internal static readonly Quads Floor = new Quads(), Air = new Quads(); internal static readonly List<Stands> Among = new List<Stands>(256); static float _filledAt = -9f; static int _filledIn = -1;
        internal static Texture2D Sheet { get { Load(); return _sheet; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void Reset() { _pics = null; _sheet = null; _tried = false; Floor.N = Air.N = 0; Floor.Mesh = Air.Mesh = null; Among.Clear(); _filledIn = -1; Heard.Clear(); }
        static void Load()
        {
            if (_pics != null || _tried) return; _tried = true; var places = Resources.Load<TextAsset>("Models/live_boss_fx_places"); if (places == null) return; var skins = LiveMaw.Skins_("Models/live_boss_fx", FilterMode.Bilinear); if (skins.Length > 0) _sheet = skins[0]; _pics = new Dictionary<string, Pic>(); var c = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var line in places.text.Split('\n')) { var q = line.Trim().Split(' '); if (q.Length < 5) continue; float x = float.Parse(q[1], c), y = float.Parse(q[2], c), w = float.Parse(q[3], c), h = float.Parse(q[4], c); _pics[q[0]] = new Pic { U0 = x / 1024f, V0 = y / 1024f, U1 = (x + w) / 1024f, V1 = (y + h) / 1024f, W = w, H = h }; }
        }
        internal static Pic Of(string name) { Load(); return _pics != null && _pics.TryGetValue(name, out var p) ? p : default; }
        /// <summary>The pictures name0, name1 ... as a list, looked up once.</summary>
        internal static Pic[] Row(string name, int n) { var a = new Pic[n]; for (int i = 0; i < n; i++) a[i] = Of(name + i); return a; }
        internal static bool Ready { get { Load(); return _pics != null; } }

        // ---- filling the layers ----
        /// <summary>Starts a new picture: whoever fills first in a frame empties the layers.</summary>
        internal static bool Begin(float now) { Load(); if (_filledAt == now) return false; _filledAt = now; Floor.N = Air.N = 0; Among.Clear(); return true; }
        internal static Color32 Tint(float r, float g, float b, float a) => new Color32((byte)Mathf.Clamp(r * 255f, 0f, 255f), (byte)Mathf.Clamp(g * 255f, 0f, 255f), (byte)Mathf.Clamp(b * 255f, 0f, 255f), (byte)Mathf.Clamp(a * 255f, 0f, 255f));
        internal static Color32 See(float a) => new Color32(255, 255, 255, (byte)Mathf.Clamp(a * 255f, 0f, 255f));
        /// <summary>A picture flat in a layer: middle (x, y down), lifted by high, w by h tiles, turned (degrees, against the clock on the screen).</summary>
        internal static void Lay(Quads q, in Pic p, float x, float y, float high, float w, float h, float turn, Color32 c)
        {
            float a = turn * Mathf.Deg2Rad, s = Mathf.Sin(a), k = Mathf.Cos(a), hx = w * 0.5f, hy = h * 0.5f, cx = x, cy = -y + high; q.Put(cx - hx * k + hy * s, cy - hx * s - hy * k, cx - hx * k - hy * s, cy - hx * s + hy * k, cx + hx * k - hy * s, cy + hx * s + hy * k, cx + hx * k + hy * s, cy + hx * s - hy * k, p.U0, p.V0, p.U1, p.V1, c, c);
        }
        internal static void Stand(in Pic p, float x, float y, float high, float w, float h, float turn, Color32 c, bool lit = false) { if (Among.Count < 400) Among.Add(new Stands { P = p, X = x, Y = y, High = high, W = w, H = h, Turn = turn, C = c, Lit = lit }); }
        /// <summary>One piece of a ribbon from (x0, y0) to (x1, y1) in layer space (y up), half as wide as h0 and h1 at its ends, the picture running from u0 to u1 of its length.</summary>
        internal static void Band(Quads q, in Pic p, float x0, float y0, float nx0, float ny0, float x1, float y1, float nx1, float ny1, float u0, float u1, Color32 c0, Color32 c1)
        {
            float a = Mathf.Lerp(p.U0, p.U1, u0), b = Mathf.Lerp(p.U0, p.U1, u1); q.Put(x0 - nx0, y0 - ny0, x0 + nx0, y0 + ny0, x1 + nx1, y1 + ny1, x1 - nx1, y1 - ny1, a, p.V0, b, p.V1, c0, c1);
        }
        internal static float Roll(int seed, int k) => LiveElder.Roll(seed, k);

        // ---- what is heard and felt ----
        internal static readonly List<LiveElder.Noise> Heard = new List<LiveElder.Noise>(16);
        internal static void Sound(string name, float x, float y, float loud, float pitch, float shake = 0f) { if (Heard.Count < 16) Heard.Add(new LiveElder.Noise { Sound = name, X = x, Y = y, Loud = loud, Pitch = pitch, Shake = shake }); }

        // ---- in the scene ----
        static View _one;
        public static void Need() { if (_one == null) { var go = new GameObject("BossScene"); _one = go.AddComponent<View>(); } }
        sealed class View : MonoBehaviour
        {
            GameObject _floor, _air; readonly List<SpriteRenderer> _stand = new List<SpriteRenderer>(); readonly List<float> _shows = new List<float>(); readonly Dictionary<float, Sprite> _sprites = new Dictionary<float, Sprite>(); UnityEngine.Material _unlit, _deadLit, _deadFlat; Texture2D _deadSkin; GameObject _dead; MeshRenderer _deadR;
            GameObject Layer(string name, Quads q, int order) { var go = new GameObject(name); go.transform.SetParent(transform, false); go.AddComponent<MeshFilter>().sharedMesh = q.Mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = LiveElder.Skinned("Sprites/Default", null, _sheet); r.sortingOrder = order; return go; }
            void LateUpdate()
            {
                if (!Ready || _sheet == null) return; bool live = Time.time - _filledAt < 0.05f; if (_floor != null) { if (_floor.activeSelf != live) _floor.SetActive(live); if (_air.activeSelf != live) _air.SetActive(live); }
                if (live) { Floor.Hand(); Air.Hand(); if (_floor == null) { _floor = Layer("BossFloor", Floor, 60); _air = Layer("BossAir", Air, WorldArt.SortTop + 9); } } int n = live ? Among.Count : 0; while (_stand.Count < n) { var go = new GameObject("Piece"); go.transform.SetParent(transform, false); _stand.Add(go.AddComponent<SpriteRenderer>()); _shows.Add(-1f); if (_unlit == null) _unlit = LiveElder.Skinned("Sprites/Default", null, null); }
                for (int i = 0; i < _stand.Count; i++)
                {
                    var r = _stand[i]; if (r.gameObject.activeSelf != i < n) r.gameObject.SetActive(i < n); if (i >= n) continue; var q = Among[i]; float key = q.P.U0 + q.P.V0 * 2048f; if (_shows[i] != key) { _shows[i] = key; if (!_sprites.TryGetValue(key, out var s)) _sprites[key] = s = Sprite.Create(_sheet, new Rect(q.P.U0 * 1024f, q.P.V0 * 1024f, q.P.W, q.P.H), new Vector2(0.5f, 0.5f), 32f); r.sprite = s; }
                    if (q.Lit) Lighting2D.OnSprite?.Invoke(r); else if (r.sharedMaterial != _unlit) r.sharedMaterial = _unlit; r.sortingOrder = TacticalGridView.SortAt(-q.Y); r.color = new Color(q.C.r / 255f, q.C.g / 255f, q.C.b / 255f, q.C.a / 255f); r.transform.localPosition = new Vector3(q.X, -q.Y + q.High, 0f); r.transform.localRotation = Quaternion.Euler(0f, 0f, q.Turn); r.transform.localScale = new Vector3(q.W * 32f / q.P.W, q.H * 32f / q.P.H, 1f);
                }
                bool lies = LivePallidElder.Lies(out var dead, out float dx, out float dy, out var skin) || LiveOrderly.Lies(out dead, out dx, out dy, out skin); if (lies && _dead != null && _deadSkin != skin) { Destroy(_dead); _dead = null; } if (lies) _deadSkin = skin; if (lies && _dead == null) { _dead = new GameObject("BossLies"); _dead.transform.SetParent(transform, false); _dead.AddComponent<MeshFilter>(); _deadR = _dead.AddComponent<MeshRenderer>(); _deadLit = LiveElder.Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, skin); _deadFlat = LiveElder.Skinned("Sprites/Default", null, skin); }
                if (_dead != null && _dead.activeSelf != lies) _dead.SetActive(lies); if (lies) { _dead.GetComponent<MeshFilter>().sharedMesh = dead; _deadR.sharedMaterial = Lighting2D.On && _deadLit != null ? _deadLit : _deadFlat; _deadR.sortingOrder = TacticalGridView.SortAt(-dy) - 24; _dead.transform.localPosition = new Vector3(dx, -dy - LiveMutants.Ground, 0f); }
                for (int i = 0; i < Heard.Count; i++) { var q = Heard[i]; if (q.Sound != null) Sfx.Play(q.Sound, new Vector3(q.X, -q.Y, 0f), q.Loud, 0.05f, q.Pitch); if (q.Shake > 0f && Player.Current != null) { var (px, py) = Rt.Centre(Player.Current); float far = Mathf.Sqrt((px - q.X) * (px - q.X) + (py - q.Y) * (py - q.Y)), amp = q.Shake * Mathf.Clamp01(1.25f - far / 14f); if (amp > 0.01f) CombatFxView.ShakeHere(amp); } } Heard.Clear();
            }
        }
    }
}
