#if UNITY_5_3_OR_NEWER
// Draws the sun's shadows (WorldArt.BuildSunMesh) as one mesh under the standing sprites. Runs whenever the world is shown and the shader loads; if it can't, WorldArt.GpuSun stays false and the
// baked ground keeps casting them. Rebuilds when the camera moved ~6 tiles, a sprite was placed/removed, or the sun moved a game minute; the strength eases so clouds don't pop.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameCore
{
    public sealed class SunShadowView : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { var go = new GameObject("SunShadowView"); DontDestroyOnLoad(go); go.AddComponent<SunShadowView>(); }

        public static bool Enabled = true;   // the graphics option (Lighting2D.Quality) switches it
        Mesh _mesh; MeshRenderer _mr; UnityEngine.Material _mat; MeshFilter _mf;
        readonly List<Vector3> _pos = new List<Vector3>(); readonly List<Vector2> _uv = new List<Vector2>(); readonly List<float> _fall = new List<float>(); readonly List<Vector2> _fall2 = new List<Vector2>(); readonly List<int> _tri = new List<int>();
        float _cx, _cy; int _stamp = -1, _minute = -1; object _map; float _a, _kx, _ky;

        void Update()
        {
            var cam = Camera.main; bool want = Enabled && Lighting2D.Quality > 0 && cam != null && TacticalGridView.Standing != null && WorldArt.AtlasTexture != null;
            if (want && _mat == null) Setup();
            if (_mat == null) { WorldArt.GpuSun = false; return; }
            float target = 0f; bool sun = want && WorldArt.SunNow(out _kx, out _ky, out target);
            float tgt = sun ? target : 0f; _a = Mathf.MoveTowards(_a, tgt, Time.unscaledDeltaTime * 0.5f);
            WorldArt.GpuSun = want;                       // while on, the baked ground carries no sun shadows (TacticalGridView re-bakes once when this flips)
            _mr.enabled = want && _a > 0.01f;
            if (!_mr.enabled) { _stamp = -1; return; }
            _mat.color = new Color(26f / 255f, 24f / 255f, 40f / 255f, _a);
            var cp = cam.transform.position; int minute = (int)(MacroState.Current.Hour * 20f);   // the sun re-aims every 3 game minutes (~12 s): the shear change in between is under a pixel
            bool moved = Mathf.Abs(cp.x - _cx) > 6f || Mathf.Abs(cp.y - _cy) > 6f;
            if (!moved && _stamp == TacticalGridView.StandingStamp && minute == _minute && ReferenceEquals(_map, TerrainMap.Tiles)) return;
            _cx = cp.x; _cy = cp.y; _stamp = TacticalGridView.StandingStamp; _minute = minute; _map = TerrainMap.Tiles;
            using (Perf.Sec("SunShadowView.Build"))
            {
                float hh = cam.orthographicSize + 8f, hw = hh * cam.aspect + 8f;
                WorldArt.BuildSunMesh(TacticalGridView.Standing, _kx, _ky, Mathf.FloorToInt((cp.x - hw) * WorldArt.Px), Mathf.FloorToInt((-cp.y - hh) * WorldArt.Px), Mathf.CeilToInt((cp.x + hw) * WorldArt.Px), Mathf.CeilToInt((-cp.y + hh) * WorldArt.Px), _pos, _uv, _fall, _tri);
                _mesh.Clear(); _mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                _mesh.SetVertices(_pos); _mesh.SetUVs(0, _uv); _fall2.Clear(); foreach (float f in _fall) _fall2.Add(new Vector2(f, 0f)); _mesh.SetUVs(1, _fall2); _mesh.SetTriangles(_tri, 0, true);
            }
        }

        void Setup()
        {
            var sh = Resources.Load<Shader>("Shaders/AgoraSunShadow");
            if (sh == null || !sh.isSupported) { Debug.LogWarning("[SUN] Shaders/AgoraSunShadow missing or unsupported: sun shadows stay baked"); return; }
            _mat = new UnityEngine.Material(sh); _mat.mainTexture = WorldArt.AtlasTexture;
            _mesh = new Mesh { name = "SunShadows" }; _mesh.MarkDynamic();
            _mf = gameObject.AddComponent<MeshFilter>(); _mf.sharedMesh = _mesh;
            _mr = gameObject.AddComponent<MeshRenderer>(); _mr.sharedMaterial = _mat; _mr.sortingOrder = 50;   // over the ground bands (0) and flat decals, under everything that stands (SortBase 100 + row)
            _mr.shadowCastingMode = ShadowCastingMode.Off; _mr.receiveShadows = false;
        }
    }
}
#endif
