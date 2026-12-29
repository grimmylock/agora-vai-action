// Unity-only (left out of the offline harness, like Net/ and Editor/): URP 2D lights for the lights test (GameCore/Lighting2D.cs). F6 toggles it.
// What it makes while on: one Global light (the ambient: bright by day, ~10% at night and underground), a Spot light for the flashlight (follows the aim, only when the flashlight is on),
// a Point light for each of the map's placed lights near you (WorldArt.PlacedLights through Lighting.Placed: colour, radius, flicker), and every world SpriteRenderer switched to the lit
// sprite material (the overlays and effects drawn over everything keep theirs). No shadow casters yet: underground the sight mask hides what a light would leak into; outdoors it is a first look.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace GameCore
{
    public sealed class Light2DRig : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { var go = new GameObject("Light2DRig"); DontDestroyOnLoad(go); go.AddComponent<Light2DRig>(); }

        Light2D _global; readonly List<Light2D> _points = new List<Light2D>(); readonly List<float> _flicker = new List<float>(), _base = new List<float>(), _height = new List<float>();
        readonly Dictionary<SpriteRenderer, UnityEngine.Material> _orig = new Dictionary<SpriteRenderer, UnityEngine.Material>();
        UnityEngine.Material _lit; float _scanAt, _lightsAt; object _lastList;
        readonly List<Light2D> _beams = new List<Light2D>(), _lamps = new List<Light2D>(), _fx = new List<Light2D>();
        // wall shadow casters
        Transform _casterRoot; Sprite _unit, _oval; readonly List<GameObject> _casters = new List<GameObject>(); object _tilesRef; int _stamp = -1;
        sealed class CChunk { public GameObject root; public int hash; }
        readonly Dictionary<long, CChunk> _chunks = new Dictionary<long, CChunk>(); readonly List<long> _dirty = new List<long>(); readonly List<GameObject> _unitCasters = new List<GameObject>();

        void Update()
        {
            var k = Keyboard.current; if (k != null && k.f6Key.wasPressedThisFrame) Lighting2D.Toggle();
            if (!_sceneFixed) { _sceneFixed = true; var all = AllLayers(); foreach (var l in FindObjectsByType<Light2D>(FindObjectsSortMode.None)) if (l.lightType == Light2D.LightType.Global) l.targetSortingLayers = all; }   // 2026-12-15 (black ground on the menu): the scene's own Global Light 2D was made before the "Ground" sorting layer existed, so it lights Default only; the menu (no rig) showed the ground band unlit = black
            if (!Lighting2D.On || Player.Current == null) { Release(); return; }
            if (_lit == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
                if (sh == null) { Lighting2D.Status = "(no Sprite-Lit-Default shader found: is the URP 2D renderer on?)"; Lighting2D.On = false; GameLog.Write("[DEV] 2D lights: " + Lighting2D.Status); return; }
                _lit = new UnityEngine.Material(sh);
            }
            var look = Atmosphere.Look(); var p = Player.Current;
            if (_global == null) { _global = Make("GlobalLight", Light2D.LightType.Global); }
            if (!_muteDone) Mute();
            float dark = Mathf.Clamp01(look.Night / 0.85f);
            _global.intensity = Mathf.Lerp(1f, 0.10f, dark); _global.color = Color.Lerp(Color.white, new Color(0.62f, 0.70f, 1f), dark);
            _global.gameObject.SetActive(true); Lighting2D.OnSprite = ApplyLit;
            using (Perf.Sec("Light2DRig.Flashlight")) Flashlight(p, look);
            if (Time.unscaledTime >= _lightsAt) { _lightsAt = Time.unscaledTime + 0.3f; using (Perf.Sec("Light2DRig.Points")) Points(p); }
            using (Perf.Sec("Light2DRig.Flicker")) Flicker();
            using (Perf.Sec("Light2DRig.Beacons")) { Beacons(p); WorkLights(p); FxPoints(); }
            using (Perf.Sec("Light2DRig.Casters")) { Casters(p); UnitCasters(p); }
            ListShadowLights(p, dark);
            Report();
            Normals(WorldArt.SkinOn);
            if (Time.unscaledTime >= _scanAt) { _scanAt = Time.unscaledTime + 3f; using (Perf.Sec("Light2DRig.Lit scan")) Lit(); }
        }

        // The Blender skin ships normal maps: the lamps and flashlights read them while it is drawn. shortcut: URP keeps these two private; if the names change, the lights stay flat.
        static readonly System.Reflection.FieldInfo _nmQuality = typeof(Light2D).GetField("m_NormalMapQuality", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        static readonly System.Reflection.FieldInfo _nmDistance = typeof(Light2D).GetField("m_NormalMapDistance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        void Normals(bool on)
        {
            if (_nmQuality == null || _nmDistance == null) return;
            var want = System.Enum.Parse(_nmQuality.FieldType, on ? "Fast" : "Disabled");
            void Set(List<Light2D> ls) { for (int i = 0; i < ls.Count; i++) if (ls[i] != null && !want.Equals(_nmQuality.GetValue(ls[i]))) { _nmQuality.SetValue(ls[i], want); _nmDistance.SetValue(ls[i], 4f * TileUnits()); } }
            Set(_flashes); Set(_points);
        }

        // 2026-12-08 (Yan: "the lights do not work, with F6 on and off"; Console: "More than one global light on layer Default for light blend style index 0"): the scene has its own Global Light 2D, and two of them make URP
        // pick one at random / drop the lit pass. While ours runs the scene's are switched off; F6 off gives them back.
        readonly List<Light2D> _muted = new List<Light2D>(); bool _muteDone, _sceneFixed;
        void Mute()
        {
            _muteDone = true;
            foreach (var l in FindObjectsByType<Light2D>(FindObjectsSortMode.None)) if (l != _global && l.lightType == Light2D.LightType.Global && l.enabled) { l.enabled = false; _muted.Add(l); }
        }

        Light2D Make(string name, Light2D.LightType type)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false);
            var l = go.AddComponent<Light2D>(); l.lightType = type; l.targetSortingLayers = AllLayers(); return l;   // a light made from script targets only the layers it was given: all of them (a sprite on any layer is lit)
        }
        static int[] AllLayers() { var ls = SortingLayer.layers; var r = new int[ls.Length]; for (int i = 0; i < ls.Length; i++) r[i] = ls[i].id; return r; }

        static Vector3 PlayerWorld(Player p) { var w = TacticalGridView.GridToWorld(p.X, p.Y); var o = Rt.Offset(p); return new Vector3(w.x + o.x, w.y - o.y, 0f); }
        static float TileUnits() => (TacticalGridView.GridToWorld(1, 0) - TacticalGridView.GridToWorld(0, 0)).magnitude;

        // One spot per player (co-op: friends' flashlight state and aim arrive in the host snapshot, Net.cs); the first is the local player and takes the shadow cost.
        readonly List<Light2D> _flashes = new List<Light2D>(), _spills = new List<Light2D>();
        void Flashlight(Player me, AtmosphereLook look)
        {
            float u = TileUnits(); int n = Player.All.Count;
            while (_flashes.Count < n) _flashes.Add(Make("Flashlight" + _flashes.Count, Light2D.LightType.Point));
            for (int i = 0; i < _flashes.Count; i++)
            {
                var L = _flashes[i]; var p = i < n ? Player.All[i] : null;
                bool on = p != null && p.FlashlightOn && look.Cone > 0f && p.Hp > 0;
                L.gameObject.SetActive(on); if (!on) continue;
                float aim = p == me ? Vision.Aim : FriendAim(p);
                L.transform.position = PlayerWorld(p) + new Vector3(Mathf.Cos(aim), Mathf.Sin(aim), 0f) * (MuzzleAhead * u); L.transform.rotation = Quaternion.Euler(0f, 0f, aim * Mathf.Rad2Deg - 90f);
                L.pointLightOuterRadius = look.Cone * u; L.pointLightInnerRadius = 1f * u;
                L.pointLightOuterAngle = 101f; L.pointLightInnerAngle = 31f;   // 2026-12-25 (Yan: "30% wider"): was 78 / 24
                L.shadowsEnabled = Lighting2D.Shadows && (p == me || i < 3); L.shadowIntensity = 0.85f;
                L.falloffIntensity = 0.55f; L.intensity = 1.35f; L.color = new Color(1f, 0.96f, 0.85f);
            }
            // 2026-12-25 (Yan: wider "including the base", and "illuminates the player just a bit"): the spill round whoever holds it. No shadows: a light inside the body's own caster lights nothing with them on.
            while (_spills.Count < n) _spills.Add(Make("FlashSpill" + _spills.Count, Light2D.LightType.Point));
            for (int i = 0; i < _spills.Count; i++)
            {
                var L = _spills[i]; bool on = i < n && _flashes[i].gameObject.activeSelf;
                L.gameObject.SetActive(on); if (!on) continue;
                L.transform.position = PlayerWorld(Player.All[i]) + new Vector3(0f, 0.3f * u, 0f); L.pointLightOuterRadius = 2.2f * u; L.pointLightInnerRadius = 0.6f * u;
                L.pointLightOuterAngle = 360f; L.pointLightInnerAngle = 360f; L.shadowsEnabled = false; L.falloffIntensity = 0.7f; L.intensity = 0.45f; L.color = new Color(1f, 0.94f, 0.82f);
            }
        }
        const float MuzzleAhead = 0.4f;   // tiles in front of the body: past the 0.5x0.3 player caster (UnitCasters), so the beam starts outside it
        static float FriendAim(Player p) { var a = Rt.Of(p).AimAt; return a.HasValue ? Mathf.Atan2(-(a.Value.y - p.Y), a.Value.x - p.X) : 0f; }   // AimAt is tile space, y down

        void Points(Player p)
        {
            var src = Lighting.Placed(); float u = TileUnits(); var near = new List<(float d, WorldArt.PointLight l)>();
            foreach (var l in src) { if (l.Dir != 0f) continue;   // the floodlights have their own spot (WorkLights)
                float tx = l.X / WorldArt.Px, ty = l.Y / WorldArt.Px, d = Mathf.Sqrt((tx - p.X) * (tx - p.X) + (ty - p.Y) * (ty - p.Y)); if (d <= 36f) near.Add((d, l)); }
            near.Sort((a, b) => a.d.CompareTo(b.d));
            int n = Mathf.Min(near.Count, 32);
            while (_points.Count < n) { _points.Add(Make("Point" + _points.Count, Light2D.LightType.Point)); _flicker.Add(0f); _base.Add(1f); _height.Add(30f); }
            for (int i = 0; i < _points.Count; i++)
            {
                var L = _points[i]; if (i >= n) { L.gameObject.SetActive(false); continue; }
                var l = near[i].l; L.gameObject.SetActive(true);
                L.transform.position = TacticalGridView.GridToWorld(Mathf.RoundToInt(l.X / WorldArt.Px), Mathf.RoundToInt(l.Y / WorldArt.Px));
                L.pointLightOuterRadius = l.R / WorldArt.Px * u; L.pointLightInnerRadius = 0.12f * L.pointLightOuterRadius; L.pointLightOuterAngle = 360f; L.pointLightInnerAngle = 360f;
                L.shadowsEnabled = Lighting2D.Shadows && i < Lighting2D.ShadowedLamps; L.shadowIntensity = 0.8f;   // near[] is sorted by distance: only the closest lamps pay for shadows
                L.falloffIntensity = 0.6f; L.color = new Color(l.Cr, l.Cg, l.Cb); _base[i] = 0.9f * l.Power; L.intensity = _base[i]; _flicker[i] = l.Flicker; _height[i] = l.H;
            }
        }

        // The lights the height shadows test (HeightShadowView): the flashlights, then the nearest of the rest, eight in all. How high each is held, in map px: a torch at the chest, a lamp its own head.
        readonly List<(float d, WorldArt.ShadowLight l)> _shadowed = new List<(float, WorldArt.ShadowLight)>();
        void ListShadowLights(Player p, float dark)
        {
            WorldArt.ShadowLights.Clear(); if (!WorldArt.HeightShadows) return;
            WorldArt.ShadowAmbient = _global.intensity; var at = PlayerWorld(p); _shadowed.Clear();
            void Take(Light2D L, float height, bool mine)
            {
                if (L == null || !L.gameObject.activeSelf) return;
                L.shadowsEnabled = mine && Lighting2D.Shadows;   // a flashlight keeps URP's shadow for the people; the rest is drawn by the height shadows
                var q = L.transform.position; var up = L.transform.up; float u = WorldArt.Px;
                _shadowed.Add((mine ? -1f : (q - at).sqrMagnitude, new WorldArt.ShadowLight { X = q.x * u, Y = -q.y * u, H = height, Inner = L.pointLightInnerRadius * u, Outer = L.pointLightOuterRadius * u, Power = L.intensity,
                    DirX = up.x, DirY = -up.y, CosOuter = L.pointLightOuterAngle >= 359f ? -1f : Mathf.Cos(L.pointLightOuterAngle * 0.5f * Mathf.Deg2Rad), CosInner = L.pointLightOuterAngle >= 359f ? -1f : Mathf.Cos(L.pointLightInnerAngle * 0.5f * Mathf.Deg2Rad) }));
            }
            foreach (var L in _flashes) Take(L, TorchHeight, true);
            for (int i = 0; i < _points.Count; i++) Take(_points[i], _height[i], false);
            foreach (var L in _lamps) Take(L, 30f, false);
            foreach (var L in _beams) Take(L, 30f, false);
            _shadowed.Sort((a, b) => a.d.CompareTo(b.d));
            for (int i = 0; i < _shadowed.Count && i < 8; i++) WorldArt.ShadowLights.Add(_shadowed[i].l);
        }
        const float TorchHeight = 22f;

        // Walls and closed doors within CasterReach tiles of you become shadow casters: horizontal runs merged into one rectangle each (a unit square sprite, scaled), all under one composite caster.
        // The sprite only gives the caster its outline (the SpriteRenderer stays disabled). Rebuilt only when the set of blocking cells in the window changes (hash), at most twice a second.
        // 2026-12-08 (Yan: a pillar cast a shadow but rubble and mutants did not; 400 ms hitch): casters are built per 16x16 chunk, one chunk per frame, and only rebuilt when that chunk's walls/props changed
        // (the old window followed you and rebuilt every ~200 casters whenever you walked). Walls = sight-blocking cells (runs merged); props = the footprint of every standing prop with a ground shadow (rubble, crates, trees...).
        // Units get a small caster each (UnitCasters). A light inside a caster lights nothing: players get one too, and the flashlight starts just ahead of the body (MuzzleAhead).
        const int CasterReach = 34, Chunk = 16;
        static long CKey(int cx, int cy) => ((long)cx << 32) | (uint)cy;
        void EnsureRoot()
        {
            if (_casterRoot != null) return;
            var go = new GameObject("Casters"); go.transform.SetParent(transform, false); _casterRoot = go.transform;
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false); tex.SetPixel(0, 0, Color.white); tex.Apply();
            _unit = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);   // 1 x 1 unit, so a transform scale is the size in world units
            const int O = 16; var ot = new Texture2D(O, O, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };   // the round footprint: a 1 x 1 unit ellipse (tight mesh = its outline is the shape)
            for (int y = 0; y < O; y++) for (int x = 0; x < O; x++) { float dx = (x + 0.5f - O / 2f) / (O / 2f), dy = (y + 0.5f - O / 2f) / (O / 2f); ot.SetPixel(x, y, dx * dx + dy * dy <= 1f ? Color.white : Color.clear); }
            ot.Apply(); _oval = Sprite.Create(ot, new Rect(0, 0, O, O), new Vector2(0.5f, 0.5f), O, 0, SpriteMeshType.Tight);
        }
        // 2026-12-08 (Yan's [PERF]: Light2DRig.Casters 60-160 ms a call): the stamp changes with every sprite streamed in as you walk, and each change used to re-scan ALL standing sprites once per dirty chunk
        // (and allocate an enumerator each time). Now one pass per change (at most 4 a second) sorts the standing sprites into per-chunk lists, a chunk is rebuilt only if its hash really differs, and a
        // rebuilt chunk's children are made while its root is inactive, so the composite caster regenerates once and not once per child.
        readonly Dictionary<long, List<WorldArt.Standing>> _bucket = new Dictionary<long, List<WorldArt.Standing>>(); readonly HashSet<int> _lampCells = new HashSet<int>(); float _stampAt;
        static readonly List<WorldArt.Standing> NoProps = new List<WorldArt.Standing>();
        void Rebucket(int cx0, int cy0, int cx1, int cy1)   // only the chunks in the caster window (+1): the old pass walked every standing sprite of the whole map (Casters 100 ms+ on big maps)
        {
            foreach (var l in _bucket.Values) l.Clear();
            _lampCells.Clear(); int w = TerrainMap.Width;
            var placed = Lighting.Placed(); for (int i = 0; i < placed.Count; i++) _lampCells.Add(Mathf.FloorToInt(placed[i].Y / WorldArt.Px) * w + Mathf.FloorToInt(placed[i].X / WorldArt.Px));   // a light inside a caster lights nothing: lamps, fires and ceiling lights stay out
            int x0 = Mathf.Max(0, (cx0 - 1) * Chunk), x1 = Mathf.Min(w - 1, (cx1 + 2) * Chunk - 1), y0 = Mathf.Max(0, (cy0 - 1) * Chunk), y1 = Mathf.Min(TerrainMap.Height - 1, (cy1 + 2) * Chunk - 1);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                if (!TacticalGridView.StandingCell(x, y, out var st) || _lampCells.Contains(y * w + x)) continue;
                var sp = st.Spr; if (sp == null || sp.Name.StartsWith("w_", System.StringComparison.Ordinal) || !(sp.ShW > 0 || sp.Tall)) continue;
                var t = TerrainMap.Tiles[y, x]; if (t != null && TileRules.BlocksSight(t.Type)) continue;   // a wall cell already casts
                long k = CKey(x / Chunk, y / Chunk); if (!_bucket.TryGetValue(k, out var list)) _bucket[k] = list = new List<WorldArt.Standing>(); list.Add(st);
            }
        }
        int ChunkHash(int cx, int cy)
        {
            int w = TerrainMap.Width, x0 = cx * Chunk, y0 = cy * Chunk, x1 = Mathf.Min(w - 1, x0 + Chunk - 1), y1 = Mathf.Min(TerrainMap.Height - 1, y0 + Chunk - 1), hash = 17;
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { var t = TerrainMap.Tiles[y, x]; if (t != null && TileRules.BlocksSight(t.Type)) hash = hash * 31 + (y * w + x); }
            if (_bucket.TryGetValue(CKey(cx, cy), out var props)) for (int i = 0; i < props.Count; i++) { var st = props[i]; hash = hash * 31 + st.X * 7 + st.Y * 13 + st.Spr.Name.GetHashCode(); }
            return hash;
        }
        void Casters(Player p)
        {
            if (!Lighting2D.Shadows || TerrainMap.Tiles == null) { ClearCasters(); return; }
            EnsureRoot();
            if (!ReferenceEquals(_tilesRef, TerrainMap.Tiles)) { ClearCasters(); EnsureRoot(); _tilesRef = TerrainMap.Tiles; }
            if (WorldArt.HeightShadows) { if (_chunks.Count > 0) { ClearCasters(); EnsureRoot(); } return; }   // height shadows take over walls and props; people keep their casters (UnitCasters)
            int cx0 = Mathf.Max(0, (p.X - CasterReach) / Chunk), cx1 = Mathf.Min((TerrainMap.Width - 1) / Chunk, (p.X + CasterReach) / Chunk);
            int cy0 = Mathf.Max(0, (p.Y - CasterReach) / Chunk), cy1 = Mathf.Min((TerrainMap.Height - 1) / Chunk, (p.Y + CasterReach) / Chunk);
            bool added = false;
            for (int cy = cy0; cy <= cy1; cy++) for (int cx = cx0; cx <= cx1; cx++) { long k = CKey(cx, cy); if (!_chunks.ContainsKey(k)) { _chunks[k] = new CChunk { hash = int.MinValue }; _dirty.Add(k); added = true; } }
            if (_stamp != TacticalGridView.StandingStamp && (added || Time.unscaledTime >= _stampAt))
            {
                _stamp = TacticalGridView.StandingStamp; _stampAt = Time.unscaledTime + 0.25f;
                using (Perf.Sec("Light2DRig.Casters.scan")) { Rebucket(cx0, cy0, cx1, cy1); foreach (var kv in _chunks) if (kv.Value.hash != ChunkHash((int)(kv.Key >> 32), (int)(kv.Key & 0xffffffff)) && !_dirty.Contains(kv.Key)) _dirty.Add(kv.Key); }
            }
            var far = new List<long>(); foreach (var kv in _chunks) { int cx = (int)(kv.Key >> 32), cy = (int)(kv.Key & 0xffffffff); if (cx < cx0 - 1 || cx > cx1 + 1 || cy < cy0 - 1 || cy > cy1 + 1) far.Add(kv.Key); }
            foreach (var k in far) { var c = _chunks[k]; if (c.root != null) Destroy(c.root); _chunks.Remove(k); _dirty.Remove(k); }
            if (_job != null) { using (Perf.Sec("Light2DRig.Casters.build")) StepJob(); return; }   // a chunk in the making: a few casters a frame
            if (_dirty.Count == 0) return;
            long key = _dirty[_dirty.Count - 1]; _dirty.RemoveAt(_dirty.Count - 1);   // one chunk per frame
            if (_chunks.TryGetValue(key, out var ch)) using (Perf.Sec("Light2DRig.Casters.build")) BuildChunk((int)(key >> 32), (int)(key & 0xffffffff), ch);
            Lighting2D.Status = _chunks.Count + " caster chunks";
        }

        void BuildChunk(int cx, int cy, CChunk ch)
        {
            int w = TerrainMap.Width, x0 = cx * Chunk, y0 = cy * Chunk, x1 = Mathf.Min(w - 1, x0 + Chunk - 1), y1 = Mathf.Min(TerrainMap.Height - 1, y0 + Chunk - 1);
            var props = _bucket.TryGetValue(CKey(cx, cy), out var pl) ? pl : NoProps;
            int hash = ChunkHash(cx, cy);
            if (hash == ch.hash) return;
            ch.hash = hash; if (ch.root != null) { Destroy(ch.root); ch.root = null; }
            if (hash == 17 && props.Count == 0) return;
            var root = new GameObject("chunk" + cx + "_" + cy); root.SetActive(false); root.transform.SetParent(_casterRoot, false); root.AddComponent<CompositeShadowCaster2D>(); ch.root = root;
            float u = TileUnits(); _specs.Clear();
            for (int y = y0; y <= y1; y++)
            {
                int x = x0;
                while (x <= x1)
                {
                    var t = TerrainMap.Tiles[y, x];
                    if (t == null || !TileRules.BlocksSight(t.Type)) { x++; continue; }
                    int xs = x; while (x <= x1 && TerrainMap.Tiles[y, x] != null && TileRules.BlocksSight(TerrainMap.Tiles[y, x].Type)) x++;
                    var a = TacticalGridView.GridToWorld(xs, y); var b = TacticalGridView.GridToWorld(x - 1, y);
                    _specs.Add((new Vector3((a.x + b.x) * 0.5f, a.y, 0f), new Vector3((x - xs) * u, u, 1f), false));
                }
            }
            for (int i = 0; i < props.Count; i++)
            {
                var st = props[i];
                float wpx = Mathf.Clamp(st.Spr.MW, 6, Px16), pw = wpx / 16f * u;   // the footprint: the sprite's width (a tree's trunk is not its crown), a third of a tile deep
                _specs.Add((new Vector3((st.X + 0.5f) / 16f * u, -(st.Y + 1f) / 16f * u + 0.17f * u, 0f), new Vector3(pw, 0.34f * u, 1f), RoundProp(st.Spr.Name)));
            }
            _job = new Job { ch = ch, root = root, key = CKey(cx, cy) };
            StepJob();
        }

        // 2026-12-08 (Yan's [PERF]: Casters.build 40-120 ms a chunk, 656 casters): a ShadowCaster2D costs ~0.5 ms to make in the Editor, so a chunk is made 8 casters a frame under its inactive root and switched on at the end.
        sealed class Job { public CChunk ch; public GameObject root; public long key; public int n; }
        Job _job; readonly List<(Vector3 pos, Vector3 scale, bool round)> _specs = new List<(Vector3, Vector3, bool)>(); const int CastersPerFrame = 8;
        void StepJob()
        {
            var j = _job;
            if (j.root == null || !_chunks.TryGetValue(j.key, out var cur) || cur != j.ch) { if (j.root != null) Destroy(j.root); _job = null; return; }   // the chunk left the window meanwhile
            for (int i = 0; i < CastersPerFrame && j.n < _specs.Count; i++, j.n++) MakeCaster(j.root.transform, _specs[j.n].pos, _specs[j.n].scale, _specs[j.n].round);
            if (j.n >= _specs.Count) { j.root.SetActive(true); _job = null; }
        }
        const int Px16 = 16;

        // Two possible shape sources on purpose (the caster picks the one it supports): a disabled sprite and a trigger collider, both 1 x 1 under the scale. Layer 2 (Ignore Raycast).
        // round (Yan, 2026-12-10, SHADOW_FEASIBILITY (c)): trees, rocks, barrels and people get an ellipse sprite and a capsule instead of the box, so their shadow starts rounded.
        GameObject MakeCaster(Transform parent, Vector3 pos, Vector3 scale, bool round = false)
        {
            var c = new GameObject("c"); c.transform.SetParent(parent, false); c.transform.position = pos; c.transform.localScale = scale;
            c.layer = 2; var sr = c.AddComponent<SpriteRenderer>(); sr.sprite = round ? _oval : _unit; sr.enabled = false;
            if (round) { var cc = c.AddComponent<CapsuleCollider2D>(); cc.direction = CapsuleDirection2D.Horizontal; cc.size = Vector2.one; cc.isTrigger = true; }
            else { var bc = c.AddComponent<BoxCollider2D>(); bc.size = Vector2.one; bc.isTrigger = true; }
            var sc = c.AddComponent<ShadowCaster2D>(); ResetCaster(sc); sc.selfShadows = false; sc.castsShadows = true; return c;
        }
        static readonly string[] RoundKinds = { "tree", "pine", "bush", "rock", "boulder", "barrel", "drum", "stump", "brush", "reed", "birch", "log" };
        static bool RoundProp(string name) { for (int i = 0; i < RoundKinds.Length; i++) if (name.Contains(RoundKinds[i])) return true; return false; }

        // Units within 22 tiles get a small box caster each: every player first (co-op: friends too, positions already in the snapshot; Yan 2026-12-10 agreed the order in SHADOW_FEASIBILITY.md), then up to 14 enemies.
        // A player's own flashlight starts in front of the body (Flashlight: MuzzleAhead), so the body never shadows its own beam; a friend's beam does meet you.
        void UnitCasters(Player p)
        {
            var en = EncounterState.Enemies; float u = TileUnits(); int n = 0; var pw = PlayerWorld(p);
            void Put(Vector3 q)
            {
                if ((q.x - pw.x) * (q.x - pw.x) + (q.y - pw.y) * (q.y - pw.y) > 22f * 22f * u * u) return;
                while (_unitCasters.Count <= n) _unitCasters.Add(MakeCaster(_casterRoot, Vector3.zero, Vector3.one, true));   // people are capsules (SHADOW_FEASIBILITY (c))
                var go = _unitCasters[n++]; go.SetActive(true); go.transform.position = new Vector3(q.x, q.y - 0.05f * u, 0f); go.transform.localScale = new Vector3(0.5f * u, 0.3f * u, 1f);
            }
            if (Lighting2D.Shadows && _casterRoot != null)
            {
                for (int i = 0; i < Player.All.Count; i++) { var pl = Player.All[i]; if (pl != null && pl.Hp > 0) Put(PlayerWorld(pl)); }
                int cap = n + 14;
                for (int i = 0; i < en.Count && n < cap; i++) { var m = en[i]; if (m == null || !m.IsAlive()) continue; var pos = TacticalGridView.UnitPos(m); if (pos.HasValue) Put(pos.Value); }
            }
            for (int i = n; i < _unitCasters.Count; i++) if (_unitCasters[i] != null) _unitCasters[i].SetActive(false);
        }

        // A ShadowCaster2D made from script never ran its Reset (it picks the shape source and the sorting layers it shadows there), so it casts nothing: run it by hand.
        static readonly System.Reflection.MethodInfo _reset = typeof(ShadowCaster2D).GetMethod("Reset", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        static string _resetNote;
        // Ground-only shadows (SHADOW_FEASIBILITY (a)): a caster shadows just the "Ground" sorting layer (the map bands), never the props/people drawn on Default, so lit from below a prop no longer shadows its own sprite.
        // shortcut: private URP field via reflection; if it is missing the caster keeps shadowing every layer (the old look), upgrade when URP exposes it.
        static readonly System.Reflection.FieldInfo _applyLayers = typeof(ShadowCaster2D).GetField("m_ApplyToSortingLayers", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        static void GroundOnly(ShadowCaster2D sc)
        {
            int id = SortingLayer.NameToID("Ground");
            if (_applyLayers == null || id == 0) { _resetNote += "; Ground layer/field missing, shadows hit all layers"; return; }
            _applyLayers.SetValue(sc, new[] { id });
        }
        static void ResetCaster(ShadowCaster2D sc)
        {
            if (_reset == null) { _resetNote = "ShadowCaster2D.Reset not found"; return; }
            try { _reset.Invoke(sc, null); _resetNote = "Reset ok"; GroundOnly(sc); } catch (System.Exception e) { _resetNote = "Reset threw " + (e.InnerException ?? e).Message; }
        }

        // ---- the self-check: one [LIGHTS] line every 3 s while F6 is on (Perf-style, Console only). It says whether the 2D renderer is on, how many sprites are really lit, which lights exist, whether the casters have a shape.
        float _reportAt;
        void Report()
        {
            if (Time.unscaledTime < _reportAt) return; _reportAt = Time.unscaledTime + 10f;   // it scans every sprite: rarely
            var cam = Camera.main; string rp = GraphicsSettingsName(), rend = "no camera";
            if (cam != null) { var ad = cam.GetUniversalAdditionalCameraData(); rend = ad == null ? "no URP camera data" : (ad.scriptableRenderer == null ? "no renderer" : ad.scriptableRenderer.GetType().Name); }
            int spr = 0, lit = 0; var unlit = new Dictionary<string, int>();
            foreach (var sr in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)) { if (!sr.enabled || !sr.gameObject.activeInHierarchy) continue; spr++; var m = sr.sharedMaterial; string sn = m != null && m.shader != null ? m.shader.name : "none"; if (sn.Contains("Lit")) lit++; else { unlit.TryGetValue(sn, out int c); unlit[sn] = c + 1; } }
            int g = 0, pt = 0, sh = 0, badLayers = 0; float gi = -1f;
            foreach (var l in FindObjectsByType<Light2D>(FindObjectsSortMode.None)) { if (!l.enabled || !l.gameObject.activeInHierarchy) continue; if (l.lightType == Light2D.LightType.Global) { g++; gi = l.intensity; } else { pt++; if (l.shadowsEnabled) sh++; } var tl = l.targetSortingLayers; if (tl == null || tl.Length == 0) badLayers++; }
            int cs = 0, withShape = 0; if (_casterRoot != null) foreach (var sc in _casterRoot.GetComponentsInChildren<ShadowCaster2D>()) { cs++; if (sc.mesh != null && sc.mesh.vertexCount > 0) withShape++; }
            string un = ""; foreach (var kv in unlit) un += " " + kv.Key + "=" + kv.Value;
            string line = $"[LIGHTS] pipeline={rp} renderer={rend} | sprites {spr}, lit {lit}, unlit by shader:{(un == "" ? " none" : un)} | global lights {g} (intensity {gi:0.00}), other lights {pt} (shadowed {sh}), lights with no target layer {badLayers} | wall casters {cs}, with a shape {withShape} ({_resetNote}) | caster layer mask ok";
            bool bad = rend != "Renderer2D" || (spr > 0 && lit == 0) || g != 1 || (cs > 0 && withShape == 0);
            if (bad) Debug.LogWarning(line + "  <-- PROBLEM: " + (rend != "Renderer2D" ? "the 2D renderer is not the active one. " : "") + (spr > 0 && lit == 0 ? "no sprite uses a Lit shader. " : "") + (g != 1 ? "need exactly one global light. " : "") + (cs > 0 && withShape == 0 ? "no shadow caster has a shape. " : ""));
            else Debug.Log(line);
            Lighting2D.Status = $"{lit}/{spr} sprites lit, {pt} lights, {withShape}/{cs} casters with a shape";
        }
        static string GraphicsSettingsName() { var a = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline; return a == null ? "NONE (built-in renderer!)" : a.name; }

        void ClearCasters() { foreach (var kv in _chunks) if (kv.Value.root != null) Destroy(kv.Value.root); _chunks.Clear(); _dirty.Clear(); foreach (var g in _unitCasters) if (g != null) Destroy(g); _unitCasters.Clear(); _tilesRef = null; _stamp = -1; _bucket.Clear(); _job = null; }

        // The Taken corridor's emergency beacons (Beacon.cs): a red spot per beacon near you, turning at Beacon.Turn; the nearest three cast shadows. TacticalGridView.BeaconProps draws the lamp itself.
        void Beacons(Player p)
        {
            var near = new List<(float d, int i)>();
            if (Beacon.Active) { var sp = Beacon.Spots; for (int i = 0; i < sp.Count; i++) { float d = Mathf.Sqrt((sp[i].x - p.X) * (sp[i].x - p.X) + (sp[i].y - p.Y) * (sp[i].y - p.Y)); if (d <= 30f) near.Add((d, i)); } near.Sort((a, b) => a.d.CompareTo(b.d)); }
            int n = Mathf.Min(near.Count, 8); float u = TileUnits();
            while (_beams.Count < n) _beams.Add(Make("Beacon" + _beams.Count, Light2D.LightType.Point));
            for (int k = 0; k < _beams.Count; k++)
            {
                var L = _beams[k]; if (k >= n) { L.gameObject.SetActive(false); continue; }
                int i = near[k].i; var s = Beacon.Spots[i]; L.gameObject.SetActive(true);
                L.transform.position = TacticalGridView.GridToWorld(s.x, s.y) + new Vector3(Beacon.SkinShift * u, 0.4f * u, 0f); L.transform.rotation = Quaternion.Euler(0f, 0f, Beacon.Angle(Time.time, i) * Mathf.Rad2Deg - 90f);   // a spot points up at rotation 0
                L.pointLightOuterRadius = 9f * u; L.pointLightInnerRadius = 0.4f * u; L.pointLightOuterAngle = 38f; L.pointLightInnerAngle = 8f;
                L.falloffIntensity = 0.5f; L.intensity = 1.8f; L.color = new Color(1f, 0.1f, 0.06f); L.shadowsEnabled = Lighting2D.Shadows && k < 3; L.shadowIntensity = 0.85f;
            }
        }

        // The tripod work lights (Beacon.LampSpots) once the alarm is on: a wide white-yellow spot facing east or west from the housing, the nearest two with shadows.
        void WorkLights(Player p)
        {
            var near = new List<(float d, int i)>();
            if (Beacon.Active) { var sp = Beacon.LampSpots; for (int i = 0; i < sp.Count; i++) { float d = Mathf.Sqrt((sp[i].x - p.X) * (sp[i].x - p.X) + (sp[i].y - p.Y) * (sp[i].y - p.Y)); if (d <= 34f) near.Add((d, i)); } near.Sort((a, b) => a.d.CompareTo(b.d)); }
            int n = Mathf.Min(near.Count, 6); float u = TileUnits();
            while (_lamps.Count < n) _lamps.Add(Make("WorkLight" + _lamps.Count, Light2D.LightType.Point));
            for (int k = 0; k < _lamps.Count; k++)
            {
                var L = _lamps[k]; if (k >= n) { L.gameObject.SetActive(false); continue; }
                int i = near[k].i; var s = Beacon.LampSpots[i]; L.gameObject.SetActive(true);
                var w = TacticalGridView.GridToWorld(s.x, s.y); float fs = Mathf.Cos(Beacon.LampFacing(i)) >= 0f ? 1f : -1f;
                WorkLightArt.Pick(Beacon.LampVariant(i));
                L.transform.position = WorkLightArt.Have ? new Vector3(w.x - WorkLightArt.Head.x * fs * u, w.y + Mathf.Min(WorkLightArt.Head.y - 0.3f, 0.4f) * u, 0f)   // the lamp head found in Yan's sprite (feet = cell centre - 0.3), but kept inside the lamp's own cell: the head is drawn ~1.1 tiles up, which is inside the wall's shadow caster, and a light inside a caster lights nothing
                                                         : new Vector3(w.x + 0.15f * fs * u, w.y + 0.3f * u, 0f);
                L.transform.rotation = Quaternion.Euler(0f, 0f, Beacon.LampFacing(i) * Mathf.Rad2Deg - 90f);
                L.pointLightOuterRadius = 11f * u; L.pointLightInnerRadius = 0.5f * u; L.pointLightOuterAngle = 110f; L.pointLightInnerAngle = 40f;
                L.falloffIntensity = 0.5f; L.intensity = 1.5f; L.color = new Color(1f, 0.95f, 0.78f); L.shadowsEnabled = Lighting2D.Shadows && k < 2; L.shadowIntensity = 0.85f;
            }
        }

        // Effect lights (GameCore/FxLights.cs: the Elder's acid jet and blobs; Frame = steady glows: the brightest hazards, heart strands, eel poles, Choir lamps): pooled points, 4 on Medium, 8 on High, no shadows (they flash and move; a shadowed light costs a pass each).
        void FxPoints()
        {
            float now = Time.time, u = TileUnits(); FxLights.Prune(now); int cap = Lighting2D.Quality >= 2 ? 8 : 4, k = 0;
            k = FxPool(FxLights.All, now, u, cap, k); k = FxPool(FxLights.Frame, now, u, cap, k);   // the short effects first, then the steady glows the views rebuilt this frame
            k = FxPool(FxLights.Scene, now, u, k + FxLights.SceneMax, k);   // a boss's own light, on top of the effect cap
            for (; k < _fx.Count; k++) _fx[k].gameObject.SetActive(false);
        }
        int FxPool(List<FxLights.L> all, float now, float u, int cap, int k)
        {
            for (int i = 0; i < all.Count && k < cap; i++)
            {
                var f = all[i]; float I = FxLights.At(f, now); if (I <= 0f) continue;
                if (_fx.Count <= k) _fx.Add(Make("FxLight" + _fx.Count, Light2D.LightType.Point));
                var L = _fx[k++]; L.gameObject.SetActive(true);
                L.transform.position = f.Follow != null ? f.Follow.position : new Vector3(f.X, f.Y, 0f);
                if (f.Flicker > 0f) I *= 1f + f.Flicker * (Mathf.PerlinNoise(now * 11f, i * 2.7f) - 0.5f) * 2f;
                L.pointLightOuterRadius = f.R * u; L.pointLightInnerRadius = 0.15f * f.R * u; L.pointLightOuterAngle = 360f; L.pointLightInnerAngle = 360f;
                L.falloffIntensity = 0.6f; L.intensity = I; L.color = new Color(f.Cr, f.Cg, f.Cb); L.shadowsEnabled = false;
            }
            return k;
        }

        void Flicker()
        {
            for (int i = 0; i < _points.Count; i++)
                if (_flicker[i] > 0f && _points[i].gameObject.activeSelf) _points[i].intensity = _base[i] * (1f + _flicker[i] * (Mathf.PerlinNoise(Time.time * 7f, i * 3.1f) - 0.5f) * 2.4f);
        }

        // New world sprites are lit the moment they are made (Lighting2D.OnSprite, called by TacticalGridView.PlaceStanding); this scan is only the safety net for everything else, every 3 s.
        void ApplyLit(SpriteRenderer sr)
        {
            if (sr == null || _lit == null || _orig.ContainsKey(sr) || sr.sortingOrder >= WorldArt.SortTop - 40 || sr.name == "HazardFloor" || sr.name == "HazardGlow") return;   // the overlays (wash, fog, rain, the night/sight mask) and the effects over everything stay unlit
            _orig[sr] = sr.sharedMaterial; sr.sharedMaterial = _lit;
        }
        void Lit()
        {
            var dead = new List<SpriteRenderer>(); foreach (var k in _orig.Keys) if (k == null) dead.Add(k); foreach (var k in dead) _orig.Remove(k);   // destroyed sprites (a map change) must not stay in the table
            try { foreach (var sr in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)) ApplyLit(sr); }
            catch (MissingReferenceException) { }   // a sprite destroyed while we looked: the next scan gets the rest
        }

        void Release()
        {
            Lighting2D.OnSprite = null;
            if (_orig.Count > 0) { foreach (var kv in _orig) if (kv.Key != null) kv.Key.sharedMaterial = kv.Value; _orig.Clear(); }
            if (_global != null) _global.gameObject.SetActive(false);
            foreach (var l in _muted) if (l != null) l.enabled = true;
            _muted.Clear(); _muteDone = false;
            foreach (var l in _flashes) if (l != null) l.gameObject.SetActive(false);
            foreach (var l in _spills) if (l != null) l.gameObject.SetActive(false);
            foreach (var l in _beams) if (l != null) l.gameObject.SetActive(false);
            foreach (var l in _lamps) if (l != null) l.gameObject.SetActive(false);
            foreach (var l in _fx) if (l != null) l.gameObject.SetActive(false);
            ClearCasters();
            foreach (var l in _points) if (l != null) l.gameObject.SetActive(false);
        }
    }
}
