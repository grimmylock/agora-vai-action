using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameCore
{
    /// <summary>2026-12-28 TEST (Yan: "isn't it a 3d model?"): guns as real models instead of pictures, one of each kind so far. Resources/Models/*_mesh.bytes (ArtSource/weapons/model3d/live_export.py the RK-12, live_hand.py the rest) is posed, turned
    /// and flattened here into an ordinary 2D mesh, far triangles first, so it draws and sorts like a sprite: no depth buffer, no special renderer features. View only; off by default (Testing Ground).</summary>
    public static class LiveGun
    {
        public const string Key = "RK12Kuvalda";
        public static readonly string[] Others = { "SteppeEagle", "VK74", "Kaban12", "M91Trekhlineyka",      // hand-modelled, beside the RK-12
            "BlackHarrier", "PSh18Pchela", "WaldenP9", "Halden45Service", "SR21Gadyuka", "Corvan57", "SperlingS96", "HaldenServiceRevolver", "RinaldiR6", "VargaRevolver",
            "VosaVz62", "PPZZubr", "CorvanWasp9", "CorvanHornet45", "CorvanGnatPDW",
            "VKS74U", "VK103", "VK74Obelisk", "VKM", "Smerch3", "TS9Tishina", "TR30", "HaldenHR36K", "BR86Bulldog", "NA94Yenisei", "CorvanBullpup", "CorvanBattleRifle",
            "SKNKarabin", "FrontierLeverRifle", "VSNShepot", "Nightwalker4570", "CorvanMarksman", "SV2Strela", "Sever98", "VK127Grom", "HaldenAM50Sledge", "G7RailPrototype",
            "Obrez66", "HaldenLeverShotgun", "Hound13", "TrintaEDoze", "RangerP8", "Karusel5", "MorgueTorch", "BayouPump", "Sever34", "Tambour12", "SP14Warden", "Sayan12",
            "PL62Kobza", "CorvanLMG", "RL44", "PL74", "PL74PPolovets", "PL74PPolovetsZulu" };
        /// <summary>The melee weapons modelled so far (2026-12-28, the first three, on trial).</summary>
        public const string VisorKnife = "VisorKnife", KingHammerNew = "KingHammer";      // the King's new-moves hammer: thick head, black rim, as the baked one      // his longer blade in the new moves
        public static readonly string[] Blades = { "FireAxe", "Sledgehammer", "HuntingKnife", "SpetsnazSwitchblade", "SteppeMachete", "SerratedTrenchKnife",
            "ObeliskRitualBlade", "Hatchet", "WoodenBaseballBat", "Hammer", "BarbedWireBat", "TacticalHatchet", "VergerScythe" };
        public static bool Has(string key) => key == Key || key == VisorKnife || key == KingHammerNew || System.Array.IndexOf(Others, key) >= 0 || System.Array.IndexOf(Blades, key) >= 0;
        static float PixelsPerTile(string key) => key == "VergerScythe" ? 32f * 2f / 1.4f : key == VisorKnife ? 32f * 2.86f / 1.15f : key == KingHammerNew ? 32f * 1.94f / 1.15f : 32f * WeaponArt.Density(key) / WeaponArt.Scale(key);      // a model is in its big drawing's pixels (WeaponArt.PixelsPerUnit x Dense)

        /// <summary>Where one of the gun's moving pieces is, from its seat: drawing pixels along and up, and a turn in 5 degree steps.</summary>
        public struct Move { public short X, Y; public sbyte Turn; public bool Gone; }
        public static bool On = true;      // on by default (Yan, 2026-12-28); Testing Ground switch

        sealed class Part { public int Group; public Vector3[] V; public Vector2[] U; }
        sealed class Model { public float Barrel, Front; public Part[] Parts; public float[] Piv; public UnityEngine.Material Lit, Flat; public float PerTile; }
        static readonly Dictionary<string, Model> Models = new Dictionary<string, Model>();      // null = tried and missing
        static float[] _piv;                                                                     // the hinges of the model being posed
        /// <summary>One held weapon's own mesh and the pose it shows. It is written over when the pose changes: a mesh per pose (as it was) made 100+ KB of garbage a frame with a few soldiers swinging.</summary>
        public sealed class Shape
        {
            public UnityEngine.Mesh Mesh; string _key; int _pose; Move _a, _b, _c;
            public bool Shows(string key, int pose, Move a, Move b, Move c)
            {
                if (Mesh != null && _pose == pose && _key == key && Same(_a, a) && Same(_b, b) && Same(_c, c)) return true;
                _key = key; _pose = pose; _a = a; _b = b; _c = c; return false;
            }
            static bool Same(Move a, Move b) => a.X == b.X && a.Y == b.Y && a.Turn == b.Turn && a.Gone == b.Gone;
        }
        /// <summary>A mesh made at run time outlives its object: this takes it along.</summary>
        public sealed class OwnMesh : MonoBehaviour { public UnityEngine.Mesh Mesh; void OnDestroy() { if (Mesh != null) Destroy(Mesh); } }
        // the triangles being built, shared by every weapon (main thread only)
        static readonly List<Vector3> Pos = new List<Vector3>(), Verts = new List<Vector3>(); static readonly List<Vector2> Uvs = new List<Vector2>(), Tex = new List<Vector2>(); static readonly List<float> Depth = new List<float>(); static readonly List<int> Tris = new List<int>();
        static float[] _keys = new float[4096]; static int[] _order = new int[4096];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { On = true; _piv = null; Models.Clear(); }

        public static bool Ready => For(Key) != null;
        public static bool Loaded(string key) => Has(key) && For(key) != null;
        public static UnityEngine.Material Material(string key, bool lit) { var m = For(key); return lit && m.Lit != null ? m.Lit : m.Flat; }

        static Model For(string key)
        {
            if (Models.TryGetValue(key, out var have)) return have;
            var file = key == Key ? "Models/rk12" : "Models/live_" + key;
            var mesh = Resources.Load<TextAsset>(file + "_mesh"); var atlas = Resources.Load<TextAsset>(file + "_atlas");
            var lit = Shader.Find("Universal Render Pipeline/2D/Mesh2D-Lit-Default"); var flat = Shader.Find("Universal Render Pipeline/Unlit");
            if (mesh == null || atlas == null || flat == null) return Models[key] = null;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(atlas.bytes); tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp;
            var m = new Model { Flat = new UnityEngine.Material(flat) { mainTexture = tex }, PerTile = PixelsPerTile(key) };
            if (lit != null) m.Lit = new UnityEngine.Material(lit) { mainTexture = tex };
            m.Parts = Read(mesh.bytes, out m.Piv);
            m.Front = 1f; foreach (var p in m.Parts) foreach (var v in p.V) m.Front = Mathf.Max(m.Front, v.x);
            float lo = 0f, hi = 0f; foreach (var p in m.Parts) foreach (var v in p.V) if (v.x > m.Front * 0.75f) { lo = Mathf.Min(lo, v.y); hi = Mathf.Max(hi, v.y); }
            m.Barrel = hi - lo;
            return Models[key] = m;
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

        /// <summary>The RK-12 flattened for one pose, in tiles, the grip at (0,0), muzzle to +x (to -x facing left: that side of the model shows, not a mirror).
        /// roll 0..18 = 5 degrees each, top toward the camera; hammer 0..4 (trigger with it); turn 0..3 = 18 degrees of drum; swing 0..6 = drum out to 75 degrees; eject 0..2 rounds backed out.</summary>
        /// <summary>2026-12-28 (first Unity run: "a gun aimed straight down or up is a thin line"): the models are a third as wide as the painted from-above pictures, and shorter.
        /// So as a gun turns to the from-above view (Step 0..8, ShowTop's own blend; 0 = untouched) every part gets the same extra width, enough to bring its BARREL to TopWide tiles (at most 2.4 times its own)
        /// (scaling instead left the revolvers' barrels as lines beside a fat drum), and it stretches in front of the grip until its muzzle is the picture's.</summary>
        public struct Top { public int Step; public bool Up; public float Muzzle, Width; }      // Muzzle and Width in the mesh's own tiles (before the holder's scale)
        public const float TopWide = 0.17f;
        static float _wide, _long = 1f;
        static int TopKey(Top t) => t.Step == 0 ? 0 : 100000 * t.Step + (t.Up ? 50000 : 0);
        static void Widen(Model m, string key, Top t)
        {
            _wide = 0f; _long = 1f; if (t.Step == 0) return;
            float k = t.Step / 8f, per = PixelsPerTile(key);
            _wide = k * Mathf.Max(0f, Mathf.Min(t.Width * per, m.Barrel * 2.4f) - m.Barrel) * 0.5f;      // (a long thin barrel at full width read as a plank)
            _long = Mathf.Lerp(1f, Mathf.Clamp(t.Muzzle * per / m.Front, 1f, 1.4f), k);
        }

        public static UnityEngine.Mesh Get(bool left, int roll, int hammer, int turn, int swing, int eject, bool empty, Top top = default, Shape into = null)
        {
            int pose = TopKey(top) + (left ? 1 : 0) + 2 * (roll + 19 * (hammer + 5 * (turn + 4 * (swing + 7 * (eject + 3 * (empty ? 1 : 0))))));
            return Build(Key, pose, default, default, default, left, roll, hammer, turn, swing, eject, empty, top, into);
        }

        /// <summary>One of the other guns: its moving piece (slide or bolt), magazine and charging handle where the flat gun has its own.</summary>
        public static UnityEngine.Mesh Get(string key, bool left, int roll, int hammer, Move part, Move mag, Move handle, int turn = 0, Top top = default, Shape into = null)
            => Build(key, TopKey(top) + (left ? 1 : 0) + 2 * (roll + 19 * (hammer + 5 * turn)), part, mag, handle, left, roll, hammer, turn, 0, 0, false, top, into);
        /// <summary>It has a cylinder (the file gives its axis): it turns, and on a reload goes where the flat gun's cylinder goes.</summary>
        public static bool Revolver(string key) => Loaded(key) && For(key).Piv[4] != 0f;

        static UnityEngine.Mesh Build(string key, int pose, Move part, Move mag, Move handle, bool left, int roll, int hammer, int turn, int swing, int eject, bool empty, Top top, Shape into)
        {
            into ??= new Shape(); if (into.Shows(key, pose, part, mag, handle)) return into.Mesh;
            var model = For(key); _piv = model.Piv; Widen(model, key, top); Pos.Clear(); Uvs.Clear(); Depth.Clear();
            foreach (var p in model.Parts)
            {
                if (empty && p.Group == 4) continue;
                bool slides = p.Group >= 10 || p.Group == 3 && key != Key;      // the RK-12 swings its drum on its crane instead
                var move = p.Group == 10 ? part : p.Group == 11 || slides && p.Group == 3 ? mag : p.Group == 12 ? handle : default;
                if (move.Gone) continue;
                bool carried = p.Group == 11 && (left ? move.X > 12 : move.X < -12);      // a magazine on its way from the belt passes in front of the grip, not through it
                float turned = move.Turn * 5f * Mathf.Deg2Rad, cos = Mathf.Cos(turned), sin = Mathf.Sin(turned);
                for (int i = 0; i < p.V.Length; i += 3)
                {
                    var a = Pose(p.V[i], p.Group, left, roll, hammer, turn, swing, eject); var b = Pose(p.V[i + 1], p.Group, left, roll, hammer, turn, swing, eject); var c = Pose(p.V[i + 2], p.Group, left, roll, hammer, turn, swing, eject);
                    if ((b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z) <= 0f) continue;                   // turned away from the camera
                    if (slides) { a = Slid(a); b = Slid(b); c = Slid(c); }
                    Pos.Add(a); Uvs.Add(p.U[i]); Pos.Add(c); Uvs.Add(p.U[i + 2]); Pos.Add(b); Uvs.Add(p.U[i + 1]);  // clockwise on screen = Unity's front
                    Depth.Add(-(a.y + b.y + c.y) + (carried ? 1000f : 0f));
                }
                Vector3 Slid(Vector3 v) => new Vector3(v.x * cos - v.z * sin + move.X, v.y, v.x * sin + v.z * cos + move.Y);
            }
            return Flatten(into, model);
        }

        /// <summary>Where a melee weapon's head ends along the shaft and toward the edge, in tiles from the grip (for the band it leaves behind it: SwingBand).</summary>
        public static (float tip, float edge) Head(string key)
        {
            if (Heads.TryGetValue(key, out var h)) return h; var m = For(key);
            foreach (var p in m.Parts) foreach (var v in p.V) { h.tip = Mathf.Max(h.tip, v.x); h.edge = Mathf.Max(h.edge, -v.z); }
            return Heads[key] = (h.tip / m.PerTile, h.edge / m.PerTile);
        }
        static readonly Dictionary<string, (float tip, float edge)> Heads = new Dictionary<string, (float, float)>();

        /// <summary>A melee weapon turned as its flat picture is: the same euler turn (6 degree steps), shortened along its length by `length`, mirrored top to bottom by `flip`,
        /// and rolled a little toward the camera where it points up or down, so its thickness shows.</summary>
        public static UnityEngine.Mesh Swung(string key, Vector3 euler, float length, bool flip, bool rolled = true, Shape into = null)
        {
            int Step(float a) => (Mathf.RoundToInt(a / 6f) % 60 + 60) % 60;
            int ex = Step(euler.x), ey = Step(euler.y), ez = Step(euler.z), len = Mathf.Clamp(Mathf.RoundToInt(length * 10f), -20, 20);
            into ??= new Shape(); if (into.Shows(key, ex + 60 * (ey + 60 * (ez + 60 * (len + 20 + 41 * ((flip ? 1 : 0) + (rolled ? 0 : 2))))), default, default, default)) return into.Mesh;
            var model = For(key); Pos.Clear(); Uvs.Clear(); Depth.Clear();
            float rx = ex * 6f * Mathf.Deg2Rad, ry = ey * 6f * Mathf.Deg2Rad, rz = ez * 6f * Mathf.Deg2Rad, sin = Mathf.Sin(rz);
            float cx = Mathf.Cos(rx), sx = Mathf.Sin(rx), cy = Mathf.Cos(ry), sy = Mathf.Sin(ry), cz = Mathf.Cos(rz), sz = sin, roll = rolled ? BladeRoll * sin * sin : 0f, along = len / 10f, up = flip ? -1f : 1f;
            bool mirrored = flip ^ (len < 0);
            // model (along, depth, up) -> the screen's (right, up, away), then Unity's turn: z first, then x, then y
            Vector3 See(Vector3 v)
            {
                v = AboutX(v, 0f, roll);
                float x = v.x * along, y = v.z * up, z = v.y;
                float x1 = x * cz - y * sz, y1 = x * sz + y * cz, y2 = y1 * cx - z * sx, z2 = y1 * sx + z * cx;
                return new Vector3(x1 * cy + z2 * sy, z2 * cy - x1 * sy, y2);        // back to (right, depth, up)
            }
            foreach (var p in model.Parts)
                for (int i = 0; i < p.V.Length; i += 3)
                {
                    var a = See(p.V[i]); var b = See(p.V[i + 1]); var c = See(p.V[i + 2]);
                    float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
                    if (mirrored ? area >= 0f : area <= 0f) continue;                       // turned away from the camera
                    int u1 = i + 1, u2 = i + 2; if (mirrored) { (b, c) = (c, b); (u1, u2) = (u2, u1); }
                    Pos.Add(a); Uvs.Add(p.U[i]); Pos.Add(c); Uvs.Add(p.U[u2]); Pos.Add(b); Uvs.Add(p.U[u1]); Depth.Add(-(a.y + b.y + c.y));
                }
            return Flatten(into, model);
        }
        public const float BladeRoll = 35f;

        static UnityEngine.Mesh Flatten(Shape into, Model model)
        {
            int n = Depth.Count; if (n > _order.Length) { _order = new int[n * 2]; _keys = new float[n * 2]; }
            for (int i = 0; i < n; i++) { _order[i] = i; _keys[i] = Depth[i]; }
            System.Array.Sort(_keys, _order, 0, n);                                                             // far (large y) first
            Verts.Clear(); Tex.Clear(); Tris.Clear();
            for (int i = 0; i < n; i++)
                for (int k = 0; k < 3; k++) { int from = _order[i] * 3 + k; var v = Pos[from]; Tris.Add(Verts.Count); Verts.Add(new Vector3(v.x / model.PerTile, v.z / model.PerTile, 0f)); Tex.Add(Uvs[from]); }
            var mesh = into.Mesh; if (mesh == null) { mesh = into.Mesh = new UnityEngine.Mesh(); mesh.MarkDynamic(); } else mesh.Clear();
            mesh.SetVertices(Verts); mesh.SetUVs(0, Tex); mesh.SetTriangles(Tris, 0); mesh.RecalculateBounds();
            return mesh;
        }

        static Vector3 Pose(Vector3 v, int group, bool left, int roll, int hammer, int turn, int swing, int eject)
        {
            if (group == 1) v = AboutY(v, _piv[0], _piv[1], -hammer * 9.5f);
            else if (group == 2) v = AboutY(v, _piv[2], _piv[3], hammer * 4.5f);
            else if (group >= 3 && group < 10)
            {
                if (group == 4) v.x -= eject * 8f;
                if (group == 3 || group == 4) v = AboutX(v, _piv[4], turn * 18f);
                v = AboutX(v, _piv[5], -swing * 12.5f);
            }
            if (v.y != 0f) v.y += v.y > 0f ? _wide : -_wide; if (v.x > 0f) v.x *= _long;
            if (left) { v.x = -v.x; v.y = -v.y; }
            return AboutX(v, 0f, roll * 5f);
        }

        // where the gloves go, on the model itself (drawing pixels from the grip pivot, which sits on the grip's FRONT edge: x = along the gun, z = up)
        static readonly Vector3 GripAt = new Vector3(-13.5f, 0f, 1f), SupportAt = new Vector3(-2f, 0f, -11f);
        const float DrumAlong = 32f, DrumUnder = 8f;

        /// <summary>A glove's place on the posed model, in the same tiles as Get's mesh: the grip hand, the support hand, or (cylinder) under the drum, which it follows as it swings out.</summary>
        public static Vector3 Hand(bool support, bool cylinder, bool left, int roll, int swing)
        {
            _piv = For(Key).Piv; var v = !support ? GripAt : cylinder ? new Vector3(DrumAlong, 0f, _piv[4] - DrumUnder) : SupportAt;
            v = Pose(v, support && cylinder ? 3 : 0, left, roll, 0, 0, swing, 0);
            return new Vector3(v.x / PixelsPerTile(Key), v.z / PixelsPerTile(Key), 0f);
        }
    }
}
