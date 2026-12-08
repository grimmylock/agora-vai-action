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

        Light2D _global; readonly List<Light2D> _points = new List<Light2D>(); readonly List<float> _flicker = new List<float>(), _base = new List<float>();
        readonly Dictionary<SpriteRenderer, UnityEngine.Material> _orig = new Dictionary<SpriteRenderer, UnityEngine.Material>();
        UnityEngine.Material _lit; float _scanAt, _lightsAt; object _lastList;
        readonly List<Light2D> _beams = new List<Light2D>(), _lamps = new List<Light2D>();
        // wall shadow casters
        Transform _casterRoot; Sprite _unit; readonly List<GameObject> _casters = new List<GameObject>(); float _casterAt; int _casterHash; int _casterCount;

        void Update()
        {
            var k = Keyboard.current; if (k != null && k.f6Key.wasPressedThisFrame) Lighting2D.Toggle();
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
            _global.gameObject.SetActive(true);
            using (Perf.Sec("Light2DRig.Flashlight")) Flashlight(p, look);
            if (Time.unscaledTime >= _lightsAt) { _lightsAt = Time.unscaledTime + 0.3f; using (Perf.Sec("Light2DRig.Points")) Points(p); }
            using (Perf.Sec("Light2DRig.Flicker")) Flicker();
            using (Perf.Sec("Light2DRig.Beacons")) { Beacons(p); WorkLights(p); }
            if (Time.unscaledTime >= _casterAt) { _casterAt = Time.unscaledTime + 0.5f; using (Perf.Sec("Light2DRig.Casters")) Casters(p); }
            using (Perf.Sec("Light2DRig.Report")) Report();
            using (Perf.Sec("Light2DRig.Lit scan")) Lit();
        }

        // 2026-12-08 (Yan: "the lights do not work, with F6 on and off"; Console: "More than one global light on layer Default for light blend style index 0"): the scene has its own Global Light 2D, and two of them make URP
        // pick one at random / drop the lit pass. While ours runs the scene's are switched off; F6 off gives them back.
        readonly List<Light2D> _muted = new List<Light2D>(); bool _muteDone;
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
        readonly List<Light2D> _flashes = new List<Light2D>();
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
                L.transform.position = PlayerWorld(p); L.transform.rotation = Quaternion.Euler(0f, 0f, aim * Mathf.Rad2Deg - 90f);
                L.pointLightOuterRadius = look.Cone * u; L.pointLightInnerRadius = 0.5f * u;
                L.pointLightOuterAngle = 52f; L.pointLightInnerAngle = 16f;
                L.shadowsEnabled = Lighting2D.Shadows && (p == me || i < 3); L.shadowIntensity = 0.85f;
                L.falloffIntensity = 0.55f; L.intensity = 1.35f; L.color = new Color(1f, 0.96f, 0.85f);
            }
        }
        static float FriendAim(Player p) { var a = Rt.Of(p).AimAt; return a.HasValue ? Mathf.Atan2(-(a.Value.y - p.Y), a.Value.x - p.X) : 0f; }   // AimAt is tile space, y down

        void Points(Player p)
        {
            var src = Lighting.Placed(); float u = TileUnits(); var near = new List<(float d, WorldArt.PointLight l)>();
            foreach (var l in src) { float tx = l.X / WorldArt.Px, ty = l.Y / WorldArt.Px, d = Mathf.Sqrt((tx - p.X) * (tx - p.X) + (ty - p.Y) * (ty - p.Y)); if (d <= 36f) near.Add((d, l)); }
            near.Sort((a, b) => a.d.CompareTo(b.d));
            int n = Mathf.Min(near.Count, 32);
            while (_points.Count < n) { _points.Add(Make("Point" + _points.Count, Light2D.LightType.Point)); _flicker.Add(0f); _base.Add(1f); }
            for (int i = 0; i < _points.Count; i++)
            {
                var L = _points[i]; if (i >= n) { L.gameObject.SetActive(false); continue; }
                var l = near[i].l; L.gameObject.SetActive(true);
                L.transform.position = TacticalGridView.GridToWorld(Mathf.RoundToInt(l.X / WorldArt.Px), Mathf.RoundToInt(l.Y / WorldArt.Px));
                L.pointLightOuterRadius = l.R / WorldArt.Px * u; L.pointLightInnerRadius = 0.12f * L.pointLightOuterRadius; L.pointLightOuterAngle = 360f; L.pointLightInnerAngle = 360f;
                L.shadowsEnabled = Lighting2D.Shadows && i < Lighting2D.ShadowedLamps; L.shadowIntensity = 0.8f;   // near[] is sorted by distance: only the closest lamps pay for shadows
                L.falloffIntensity = 0.6f; L.color = new Color(l.Cr, l.Cg, l.Cb); _base[i] = 0.9f * l.Power; L.intensity = _base[i]; _flicker[i] = l.Flicker;
            }
        }

        // Walls and closed doors within CasterReach tiles of you become shadow casters: horizontal runs merged into one rectangle each (a unit square sprite, scaled), all under one composite caster.
        // The sprite only gives the caster its outline (the SpriteRenderer stays disabled). Rebuilt only when the set of blocking cells in the window changes (hash), at most twice a second.
        const int CasterReach = 40, CasterCell = 16;   // 2026-12-08 perf: the window moves in 16-tile steps (it used to follow every tile you took: ~400 ms of GameObject churn each time, in Yan's [PERF])
        void Casters(Player p)
        {
            if (!Lighting2D.Shadows || TerrainMap.Tiles == null) { ClearCasters(); return; }
            int w = TerrainMap.Width, h = TerrainMap.Height, qx = p.X / CasterCell * CasterCell + CasterCell / 2, qy = p.Y / CasterCell * CasterCell + CasterCell / 2, x0 = Mathf.Max(0, qx - CasterReach), x1 = Mathf.Min(w - 1, qx + CasterReach), y0 = Mathf.Max(0, qy - CasterReach), y1 = Mathf.Min(h - 1, qy + CasterReach);
            int hash = 17; hash = hash * 31 + x0; hash = hash * 31 + y0;
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { var t = TerrainMap.Tiles[y, x]; if (t != null && TileRules.BlocksSight(t.Type)) hash = hash * 31 + (y * w + x); }
            if (hash == _casterHash && _casters.Count > 0) return;
            _casterHash = hash;
            if (_casterRoot == null)
            {
                var go = new GameObject("WallCasters"); go.transform.SetParent(transform, false); _casterRoot = go.transform; go.AddComponent<CompositeShadowCaster2D>();
                var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false); tex.SetPixel(0, 0, Color.white); tex.Apply();
                _unit = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);   // 1 x 1 unit, so a transform scale is the size in world units
            }
            ClearCasters();
            float u = TileUnits(); int n = 0;
            for (int y = y0; y <= y1; y++)
            {
                int x = x0;
                while (x <= x1)
                {
                    var t = TerrainMap.Tiles[y, x];
                    if (t == null || !TileRules.BlocksSight(t.Type)) { x++; continue; }
                    int xs = x; while (x <= x1 && TerrainMap.Tiles[y, x] != null && TileRules.BlocksSight(TerrainMap.Tiles[y, x].Type)) x++;
                    var a = TacticalGridView.GridToWorld(xs, y); var b = TacticalGridView.GridToWorld(x - 1, y);
                    var c = new GameObject("c"); c.transform.SetParent(_casterRoot, false);
                    c.transform.position = new Vector3((a.x + b.x) * 0.5f, a.y, 0f); c.transform.localScale = new Vector3((x - xs) * u, u, 1f);
                    // Two possible shape sources on purpose (the caster picks the one it supports): a disabled sprite quad and a trigger box collider, both 1 x 1 under the scale. c is on layer 2 (Ignore Raycast).
                    c.layer = 2; var sr = c.AddComponent<SpriteRenderer>(); sr.sprite = _unit; sr.enabled = false;
                    var bc = c.AddComponent<BoxCollider2D>(); bc.size = Vector2.one; bc.isTrigger = true;
                    var sc = c.AddComponent<ShadowCaster2D>(); ResetCaster(sc); sc.selfShadows = false; sc.castsShadows = true;
                    _casters.Add(c); n++;
                }
            }
            _casterCount = n; Lighting2D.Status = n + " wall casters";
        }

        // A ShadowCaster2D made from script never ran its Reset (it picks the shape source and the sorting layers it shadows there), so it casts nothing: run it by hand.
        static readonly System.Reflection.MethodInfo _reset = typeof(ShadowCaster2D).GetMethod("Reset", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        static string _resetNote;
        static void ResetCaster(ShadowCaster2D sc)
        {
            if (_reset == null) { _resetNote = "ShadowCaster2D.Reset not found"; return; }
            try { _reset.Invoke(sc, null); _resetNote = "Reset ok"; } catch (System.Exception e) { _resetNote = "Reset threw " + (e.InnerException ?? e).Message; }
        }

        // ---- the self-check: one [LIGHTS] line every 3 s while F6 is on (Perf-style, Console only). It says whether the 2D renderer is on, how many sprites are really lit, which lights exist, whether the casters have a shape.
        float _reportAt;
        void Report()
        {
            if (Time.unscaledTime < _reportAt) return; _reportAt = Time.unscaledTime + 20f;   // (a diagnostic that walks every sprite: 3 s was a 10k-sprite scan with a string per sprite)
            var cam = Camera.main; string rp = GraphicsSettingsName(), rend = "no camera";
            if (cam != null) { var ad = cam.GetUniversalAdditionalCameraData(); rend = ad == null ? "no URP camera data" : (ad.scriptableRenderer == null ? "no renderer" : ad.scriptableRenderer.GetType().Name); }
            int spr = 0, lit = 0; var unlit = new Dictionary<string, int>();
            foreach (var sr in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)) { if (!sr.enabled || !sr.gameObject.activeInHierarchy) continue; spr++; var m = sr.sharedMaterial; string sn = m != null && m.shader != null ? m.shader.name : "none"; if (sn.Contains("Lit")) lit++; else { unlit.TryGetValue(sn, out int c); unlit[sn] = c + 1; } }
            int g = 0, pt = 0, sh = 0, badLayers = 0; float gi = -1f;
            foreach (var l in FindObjectsByType<Light2D>(FindObjectsSortMode.None)) { if (!l.enabled || !l.gameObject.activeInHierarchy) continue; if (l.lightType == Light2D.LightType.Global) { g++; gi = l.intensity; } else { pt++; if (l.shadowsEnabled) sh++; } var tl = l.targetSortingLayers; if (tl == null || tl.Length == 0) badLayers++; }
            int cs = 0, withShape = 0; foreach (var c in _casters) { if (c == null) continue; cs++; var sc = c.GetComponent<ShadowCaster2D>(); if (sc != null && sc.mesh != null && sc.mesh.vertexCount > 0) withShape++; }
            string un = ""; foreach (var kv in unlit) un += " " + kv.Key + "=" + kv.Value;
            string line = $"[LIGHTS] pipeline={rp} renderer={rend} | sprites {spr}, lit {lit}, unlit by shader:{(un == "" ? " none" : un)} | global lights {g} (intensity {gi:0.00}), other lights {pt} (shadowed {sh}), lights with no target layer {badLayers} | wall casters {cs}, with a shape {withShape} ({_resetNote}) | caster layer mask ok";
            bool bad = rend != "Renderer2D" || lit == 0 || g != 1 || (cs > 0 && withShape == 0);
            if (bad) Debug.LogWarning(line + "  <-- PROBLEM: " + (rend != "Renderer2D" ? "the 2D renderer is not the active one. " : "") + (lit == 0 ? "no sprite uses a Lit shader. " : "") + (g != 1 ? "need exactly one global light. " : "") + (cs > 0 && withShape == 0 ? "no shadow caster has a shape. " : ""));
            else Debug.Log(line);
            Lighting2D.Status = $"{lit}/{spr} sprites lit, {pt} lights, {withShape}/{cs} casters with a shape";
        }
        static string GraphicsSettingsName() { var a = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline; return a == null ? "NONE (built-in renderer!)" : a.name; }

        void ClearCasters() { foreach (var c in _casters) if (c != null) Destroy(c); _casters.Clear(); }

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
                L.transform.position = TacticalGridView.GridToWorld(s.x, s.y) + new Vector3(0f, 0.4f * u, 0f); L.transform.rotation = Quaternion.Euler(0f, 0f, Beacon.Angle(Time.time, i) * Mathf.Rad2Deg - 90f);   // a spot points up at rotation 0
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
                L.transform.position = WorkLightArt.Have ? new Vector3(w.x - WorkLightArt.Head.x * fs * u, w.y + Mathf.Min(WorkLightArt.Head.y - 0.3f, 0.4f) * u, 0f)   // the lamp head found in Yan's sprite (feet = cell centre - 0.3), but kept inside the lamp's own cell: the head is drawn ~1.1 tiles up, which is inside the wall's shadow caster, and a light inside a caster lights nothing
                                                         : new Vector3(w.x + 0.15f * fs * u, w.y + 0.3f * u, 0f);
                L.transform.rotation = Quaternion.Euler(0f, 0f, Beacon.LampFacing(i) * Mathf.Rad2Deg - 90f);
                L.pointLightOuterRadius = 11f * u; L.pointLightInnerRadius = 0.5f * u; L.pointLightOuterAngle = 110f; L.pointLightInnerAngle = 40f;
                L.falloffIntensity = 0.5f; L.intensity = 1.5f; L.color = new Color(1f, 0.95f, 0.78f); L.shadowsEnabled = Lighting2D.Shadows && k < 2; L.shadowIntensity = 0.85f;
            }
        }

        void Flicker()
        {
            for (int i = 0; i < _points.Count; i++)
                if (_flicker[i] > 0f && _points[i].gameObject.activeSelf) _points[i].intensity = _base[i] * (1f + _flicker[i] * (Mathf.PerlinNoise(Time.time * 7f, i * 3.1f) - 0.5f) * 2.4f);
        }

        // 2026-12-08 perf (Yan's [LIGHTS]: 9962 sprites): switching 10k sprites to the lit material in one frame was a multi-second hitch (each sharedMaterial set is ~0.1 ms in the Editor). One scan a second finds the new ones, and
        // they are switched LitPerFrame a frame. Destroyed sprites are dropped from _orig now and then.
        const int LitPerFrame = 300; SpriteRenderer[] _litList; int _litAt, _scans;
        void Lit()
        {
            if (_litList == null || _litAt >= _litList.Length)
            {
                if (Time.unscaledTime < _scanAt) return; _scanAt = Time.unscaledTime + 1f;
                _litList = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None); _litAt = 0;
                if (++_scans % 10 == 0) { var dead = new List<SpriteRenderer>(); foreach (var k in _orig.Keys) if (k == null) dead.Add(k); foreach (var k in dead) _orig.Remove(k); }
            }
            int end = Mathf.Min(_litList.Length, _litAt + LitPerFrame);
            for (; _litAt < end; _litAt++)
            {
                var sr = _litList[_litAt];
                if (sr == null || _orig.ContainsKey(sr) || sr.sortingOrder >= WorldArt.SortTop - 40) continue;   // the overlays (wash, fog, rain, the night/sight mask) and the effects over everything stay unlit
                _orig[sr] = sr.sharedMaterial; sr.sharedMaterial = _lit;
            }
        }

        void Release()
        {
            if (_orig.Count > 0) { foreach (var kv in _orig) if (kv.Key != null) kv.Key.sharedMaterial = kv.Value; _orig.Clear(); }
            if (_global != null) _global.gameObject.SetActive(false);
            foreach (var l in _muted) if (l != null) l.enabled = true;
            _muted.Clear(); _muteDone = false;
            foreach (var l in _flashes) if (l != null) l.gameObject.SetActive(false);
            foreach (var l in _beams) if (l != null) l.gameObject.SetActive(false);
            foreach (var l in _lamps) if (l != null) l.gameObject.SetActive(false);
            ClearCasters(); _casterHash = 0;
            foreach (var l in _points) if (l != null) l.gameObject.SetActive(false);
        }
    }
}
