// Draws the height shadows (WorldArt.Heights.cs) over the lit world as one quad that darkens: it keeps the part of each pixel's light that really reaches it. Light2DRig lists the lights.
// Off unless the Testing Ground switch is on and URP lights run (Lighting Medium or High).
// People cast URP's own shadows (Light2DRig.UnitCasters). shortcut: against a raised thing a person is a box round their feet; give units their own height maps if it shows.
using UnityEngine;

namespace GameCore
{
    public sealed class HeightShadowView : MonoBehaviour
    {
        const int Margin = 96, Lights = 8, Units = 16;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { var go = new GameObject("HeightShadowView"); DontDestroyOnLoad(go); go.AddComponent<HeightShadowView>(); }

        UnityEngine.Material _mat; Mesh _mesh; MeshRenderer _mr; Texture2D _floorTex, _screenTex; byte[] _floor, _screen;
        int _x0, _y0, _w, _h, _stamp = -1; object _tiles; float _next;
        readonly Vector4[] _a = new Vector4[Lights], _b = new Vector4[Lights], _c = new Vector4[Lights], _u = new Vector4[Units];

        void LateUpdate()
        {
            var cam = Camera.main; var p = Player.Current;
            bool on = WorldArt.HeightShadows && Lighting2D.On && p != null && cam != null && TerrainMap.Tiles != null && WorldArt.Ready;
            if (on && _mat == null)
            {
                var sh = Resources.Load<Shader>("Shaders/AgoraHeightShadow");
                if (sh == null || !sh.isSupported) { Debug.LogWarning("[SHADOWS] Shaders/AgoraHeightShadow missing or unsupported"); WorldArt.HeightShadows = false; return; }
                _mat = new UnityEngine.Material(sh); _mesh = new Mesh { name = "HeightShadows" };
                gameObject.AddComponent<MeshFilter>().sharedMesh = _mesh; _mr = gameObject.AddComponent<MeshRenderer>(); _mr.sharedMaterial = _mat; _mr.sortingOrder = WorldArt.SortTop - 41;   // over everything that stands, under the sight mask and effects
            }
            if (_mr != null) _mr.enabled = on;
            if (!on) return;

            var cp = cam.transform.position; float hh = cam.orthographicSize, hw = hh * cam.aspect;
            int vx0 = Mathf.FloorToInt((cp.x - hw) * WorldArt.Px), vx1 = Mathf.CeilToInt((cp.x + hw) * WorldArt.Px), vy0 = Mathf.FloorToInt((-cp.y - hh) * WorldArt.Px), vy1 = Mathf.CeilToInt((-cp.y + hh) * WorldArt.Px);
            bool moved = vx0 < _x0 + Margin / 2 || vy0 < _y0 + Margin / 2 || vx1 > _x0 + _w - Margin / 2 || vy1 > _y0 + _h - Margin / 2 || !ReferenceEquals(_tiles, TerrainMap.Tiles);
            if (moved || _stamp != TacticalGridView.StandingStamp && Time.unscaledTime >= _next)
                using (Perf.Sec("HeightShadowView.Compose")) Compose(vx0 - Margin, vy0 - Margin, vx1 - vx0 + 2 * Margin, vy1 - vy0 + 2 * Margin);

            var lights = WorldArt.ShadowLights; int n = Mathf.Min(lights.Count, Lights);
            for (int i = 0; i < n; i++) { var l = lights[i]; _a[i] = new Vector4(l.X, l.Y, l.H, l.Power); _b[i] = new Vector4(l.DirX, l.DirY, l.CosOuter, l.CosInner); _c[i] = new Vector4(l.Inner, l.Outer, 0f, 0f); }
            int units = 0;
            void Put(Vector3? q)
            {
                if (!q.HasValue || units >= Units) return;
                float x = q.Value.x * WorldArt.Px, y = -q.Value.y * WorldArt.Px + 6f;
                if (x > _x0 && x < _x0 + _w && y > _y0 && y < _y0 + _h) _u[units++] = new Vector4(x, y, 0f, 0f);   // only those near enough to show
            }
            for (int i = 0; i < Player.All.Count; i++) { var pl = Player.All[i]; if (pl != null && pl.Hp > 0) Put(TacticalGridView.UnitPos(pl)); }
            var en = EncounterState.Enemies; for (int i = 0; i < en.Count; i++) if (en[i] != null && en[i].IsAlive()) Put(TacticalGridView.UnitPos(en[i]));
            _mat.SetVectorArray("_LA", _a); _mat.SetVectorArray("_LB", _b); _mat.SetVectorArray("_LC", _c); _mat.SetVectorArray("_Units", _u);
            _mat.SetVector("_Counts", new Vector4(n, units, WorldArt.ShadowAmbient, 0f));
        }

        void Compose(int x0, int y0, int w, int h)
        {
            if (w != _w || h != _h)
            {
                if (_floorTex != null) { Destroy(_floorTex); Destroy(_screenTex); }
                _floor = new byte[w * h]; _screen = new byte[w * h];
                _floorTex = new Texture2D(w, h, TextureFormat.R8, false, true); _screenTex = new Texture2D(w, h, TextureFormat.R8, false, true);
            }
            _x0 = x0; _y0 = y0; _w = w; _h = h; _stamp = TacticalGridView.StandingStamp; _tiles = TerrainMap.Tiles; _next = Time.unscaledTime + 0.25f;
            WorldArt.ComposeHeights(TacticalGridView.Standing, x0, y0, w, h, _floor, _screen);
            _floorTex.SetPixelData(_floor, 0); _floorTex.Apply(false); _screenTex.SetPixelData(_screen, 0); _screenTex.Apply(false);
            _mat.SetTexture("_Floor", _floorTex); _mat.SetTexture("_Screen", _screenTex); _mat.SetVector("_Window", new Vector4(x0, y0, w, h));
            float u = 1f / WorldArt.Px, l = x0 * u, r = (x0 + w) * u, top = -y0 * u, bot = -(y0 + h) * u;
            _mesh.Clear();
            _mesh.vertices = new[] { new Vector3(l, top, 0f), new Vector3(r, top, 0f), new Vector3(l, bot, 0f), new Vector3(r, bot, 0f) };
            _mesh.triangles = new[] { 0, 1, 2, 2, 1, 3 };
        }
    }
}
