using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameCore
{
    /// <summary>2026-12-28 TEST (Yan: "isn't it a 3d model?"): the RK-12 as a real model instead of pictures. Resources/Models/rk12_mesh.bytes (ArtSource/weapons/model3d/live_export.py) is posed, turned
    /// and flattened here into an ordinary 2D mesh, far triangles first, so it draws and sorts like a sprite: no depth buffer, no special renderer features. View only; off by default (Testing Ground).</summary>
    public static class LiveGun
    {
        public const string Key = "RK12Kuvalda";
        public const float PixelsPerTile = 32f * 7.17f;      // the model is in the big drawing's pixels (WeaponArt.PixelsPerUnit x Dense)
        const int CacheMax = 200;
        public static bool On;

        sealed class Part { public int Group; public Vector3[] V; public Vector2[] U; }
        static Part[] _parts; static float[] _piv; static bool _tried;
        static UnityEngine.Material _lit, _flat;
        static readonly Dictionary<int, UnityEngine.Mesh> Cache = new Dictionary<int, UnityEngine.Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = false; _parts = null; _tried = false; _lit = _flat = null; Cache.Clear(); }

        public static bool Ready
        {
            get
            {
                if (!_tried) { _tried = true; Load(); }
                return _parts != null;
            }
        }
        public static UnityEngine.Material Material(bool lit) => lit && _lit != null ? _lit : _flat;

        static void Load()
        {
            var mesh = Resources.Load<TextAsset>("Models/rk12_mesh"); var atlas = Resources.Load<TextAsset>("Models/rk12_atlas");
            if (mesh == null || atlas == null) return;
            var lit = Shader.Find("Universal Render Pipeline/2D/Mesh2D-Lit-Default"); var flat = Shader.Find("Universal Render Pipeline/Unlit");
            if (flat == null) return;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(atlas.bytes); tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp;
            _flat = new UnityEngine.Material(flat) { mainTexture = tex };
            if (lit != null) _lit = new UnityEngine.Material(lit) { mainTexture = tex };
            _parts = Read(mesh.bytes, out _piv);
        }

        static Part[] Read(byte[] data, out float[] piv)
        {
            using var r = new BinaryReader(new MemoryStream(data));
            var parts = new Part[r.ReadInt32()]; piv = new float[6]; for (int i = 0; i < 6; i++) piv[i] = r.ReadSingle();
            for (int i = 0; i < parts.Length; i++)
            {
                var p = parts[i] = new Part { Group = r.ReadInt32() }; int n = r.ReadInt32() * 3; p.V = new Vector3[n]; p.U = new Vector2[n];
                for (int j = 0; j < n; j++) { p.V[j] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); p.U[j] = new Vector2(r.ReadSingle(), r.ReadSingle()); }
            }
            return parts;
        }

        /// <summary>Turns (x, z) by deg about a point: the hammer and the trigger.</summary>
        static Vector3 AboutY(Vector3 v, float px, float pz, float deg)
        {
            float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), x = v.x - px, z = v.z - pz;
            return new Vector3(px + x * c + z * s, v.y, pz - x * s + z * c);
        }
        /// <summary>Turns (y, z) by deg about a line along the gun at height pz: the drum, its swing, and the roll toward the camera.</summary>
        static Vector3 AboutX(Vector3 v, float pz, float deg)
        {
            float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), z = v.z - pz;
            return new Vector3(v.x, v.y * c - z * s, pz + v.y * s + z * c);
        }

        /// <summary>The gun flattened for one pose, in tiles, the grip at (0,0), muzzle to +x (to -x facing left: that side of the model shows, not a mirror).
        /// roll 0..18 = 5 degrees each, top toward the camera; hammer 0..4 (trigger with it); turn 0..3 = 18 degrees of drum; swing 0..6 = drum out to 75 degrees; eject 0..2 rounds backed out.</summary>
        public static UnityEngine.Mesh Get(bool left, int roll, int hammer, int turn, int swing, int eject, bool empty)
        {
            int key = (left ? 1 : 0) + 2 * (roll + 19 * (hammer + 5 * (turn + 4 * (swing + 7 * (eject + 3 * (empty ? 1 : 0))))));
            if (Cache.TryGetValue(key, out var have) && have != null) return have;
            if (Cache.Count >= CacheMax) { foreach (var m in Cache.Values) Object.Destroy(m); Cache.Clear(); }
            var pos = new List<Vector3>(); var uv = new List<Vector2>(); var depth = new List<float>();
            foreach (var p in _parts)
            {
                if (empty && p.Group == 4) continue;
                for (int i = 0; i < p.V.Length; i += 3)
                {
                    var a = Pose(p.V[i], p.Group, left, roll, hammer, turn, swing, eject); var b = Pose(p.V[i + 1], p.Group, left, roll, hammer, turn, swing, eject); var c = Pose(p.V[i + 2], p.Group, left, roll, hammer, turn, swing, eject);
                    if ((b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z) <= 0f) continue;                   // turned away from the camera
                    pos.Add(a); uv.Add(p.U[i]); pos.Add(c); uv.Add(p.U[i + 2]); pos.Add(b); uv.Add(p.U[i + 1]);  // clockwise on screen = Unity's front
                    depth.Add(-(a.y + b.y + c.y));
                }
            }
            var order = new int[depth.Count]; var keys = depth.ToArray(); for (int i = 0; i < order.Length; i++) order[i] = i;
            System.Array.Sort(keys, order);                                                                     // far (large y) first
            var verts = new Vector3[pos.Count]; var tex = new Vector2[pos.Count]; var tris = new int[pos.Count];
            for (int i = 0; i < order.Length; i++)
                for (int k = 0; k < 3; k++) { int to = i * 3 + k, from = order[i] * 3 + k; verts[to] = new Vector3(pos[from].x / PixelsPerTile, pos[from].z / PixelsPerTile, 0f); tex[to] = uv[from]; tris[to] = to; }
            var mesh = new UnityEngine.Mesh { vertices = verts, uv = tex, triangles = tris }; mesh.RecalculateBounds();
            return Cache[key] = mesh;
        }

        // where the gloves go, on the model itself (drawing pixels from the grip pivot, which sits on the grip's FRONT edge: x = along the gun, z = up)
        static readonly Vector3 GripAt = new Vector3(-13.5f, 0f, 1f), SupportAt = new Vector3(-2f, 0f, -11f);
        const float DrumAlong = 32f, DrumUnder = 8f;

        /// <summary>A glove's place on the posed model, in the same tiles as Get's mesh: the grip hand, the support hand, or (cylinder) under the drum, which it follows as it swings out.</summary>
        public static Vector3 Hand(bool support, bool cylinder, bool left, int roll, int swing)
        {
            var v = !support ? GripAt : cylinder ? new Vector3(DrumAlong, 0f, _piv[4] - DrumUnder) : SupportAt;
            v = Pose(v, support && cylinder ? 3 : 0, left, roll, 0, 0, swing, 0);
            return new Vector3(v.x / PixelsPerTile, v.z / PixelsPerTile, 0f);
        }

        static Vector3 Pose(Vector3 v, int group, bool left, int roll, int hammer, int turn, int swing, int eject)
        {
            if (group == 1) v = AboutY(v, _piv[0], _piv[1], -hammer * 9.5f);
            else if (group == 2) v = AboutY(v, _piv[2], _piv[3], hammer * 4.5f);
            else if (group >= 3)
            {
                if (group == 4) v.x -= eject * 8f;
                if (group == 3 || group == 4) v = AboutX(v, _piv[4], turn * 18f);
                v = AboutX(v, _piv[5], -swing * 12.5f);
            }
            if (left) { v.x = -v.x; v.y = -v.y; }
            return AboutX(v, 0f, roll * 5f);
        }
    }
}
