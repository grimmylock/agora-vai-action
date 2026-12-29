// Batch 31: draws Atmosphere.Look() over the world, every frame, around the camera:
//   wash      - one full-view quad tinting everything (overcast grey, golden dusk, night blue)
//   fog       - two soft noise layers drifting across, under the light layer
//   rain      - two streak layers falling at different speeds + splashes on the ground; storms add
//               lightning flashes (and thunder a moment later)
//   light     - a small texture over the view, two texels per tile, bilinear so edges are soft:
//               darkness outside your light (night, underground) and outside your line of sight
// All textures are generated here; nothing to import. Order: world < wash < fog < rain < light < fx.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public class AtmosphereView
    {
        const int TexelsPerTile = 2;
        readonly Transform _root;
        SpriteRenderer _wash, _light, _flash;
        readonly SpriteRenderer[] _fog = new SpriteRenderer[2], _rain = new SpriteRenderer[2];
        readonly List<SpriteRenderer> _splash = new List<SpriteRenderer>();
        Texture2D _lightTex;
        Color32[] _px;
        int _tw, _th;
        float _nextBolt = -1f, _boltAt = -10f, _thunderAt = -1f;
        static Sprite _white, _fogSprite, _rainSprite, _dropSprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCaches() { _white = _fogSprite = _rainSprite = _dropSprite = null; }

        public AtmosphereView(Transform root)
        {
            _root = root;
            _wash = Make("Wash", White(), WorldArt.SortTop - 30);
            _flash = Make("Lightning", White(), WorldArt.SortTop - 5);
            for (int i = 0; i < 2; i++)
            {
                _fog[i] = Make("Fog" + i, FogSprite(), WorldArt.SortTop - 25); _fog[i].drawMode = SpriteDrawMode.Tiled;
                _rain[i] = Make("Rain" + i, RainSprite(), WorldArt.SortTop - 20); _rain[i].drawMode = SpriteDrawMode.Tiled;
            }
            for (int i = 0; i < 40; i++) { var s = Make("Splash", DropSprite(), WorldArt.SortTop - 21); s.gameObject.SetActive(false); _splash.Add(s); }
            _light = Make("Light", null, WorldArt.SortTop - 10);
            _dry = new GameObject("DryIndoors").AddComponent<SpriteMask>();
            _dry.transform.SetParent(_root, false);
            _dry.isCustomRangeActive = true;                     // only the weather's own orders: the sun shadows' stencil further down is left alone
            _dry.frontSortingLayerID = _dry.backSortingLayerID = _flash.sortingLayerID;
            _dry.frontSortingOrder = WorldArt.SortTop - 4; _dry.backSortingOrder = WorldArt.SortTop - 22;
            foreach (var w in new[] { _flash, _rain[0], _rain[1] }) w.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
            foreach (var w in _splash) w.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        }

        // 2026-12-29 (Yan: "im inside a building and it's raining on me"): rain, splashes and the lightning flash are drawn over the whole screen, so a mask holds them off what shows the inside of a building.
        const int DryPx = 4;                                    // map px per mask texel
        readonly SpriteMask _dry; Texture2D _dryTex; Color32[] _dryBuf, _dryShown;

        void Shelter(Vector3 c, float vw, float vh)
        {
            int x0 = Mathf.FloorToInt(c.x - vw / 2f) - 1, y0 = Mathf.FloorToInt(-c.y - vh / 2f) - 1;   // view's top-left tile (y down)
            int n = TerrainArt.Px / DryPx, w = (Mathf.CeilToInt(vw) + 3) * n, h = (Mathf.CeilToInt(vh) + 3) * n;
            bool fresh = _dryTex == null || _dryTex.width != w || _dryTex.height != h;
            if (fresh)
            {
                if (_dryTex != null) { Object.Destroy(_dry.sprite); Object.Destroy(_dryTex); }
                _dryTex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                _dry.sprite = Sprite.Create(_dryTex, new Rect(0, 0, w, h), new Vector2(0f, 1f), n, 0, SpriteMeshType.FullRect);
                _dryBuf = new Color32[w * h]; _dryShown = new Color32[w * h];
            }
            bool changed = fresh;
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    int k = (h - 1 - j) * w + i;
                    byte v = RoofView.Dry(x0 * TerrainArt.Px + i * DryPx + DryPx / 2, y0 * TerrainArt.Px + j * DryPx + DryPx / 2) ? (byte)255 : (byte)0;
                    _dryBuf[k] = new Color32(255, 255, 255, v);
                    if (_dryShown[k].a != v) changed = true;
                }
            _dry.transform.position = new Vector3(x0, -y0, 0f);
            if (!changed) return;
            System.Array.Copy(_dryBuf, _dryShown, _dryBuf.Length);
            _dryTex.SetPixels32(_dryShown); _dryTex.Apply();
        }

        SpriteRenderer Make(string name, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite; sr.sortingOrder = order;
            return sr;
        }

        bool _backdrop;

        public void Tick(Player p, AtmosphereLook l)
        {
            var cam = Camera.main;
            if (cam == null) return;
            _backdrop = p == null;   // Batch 123: the main menu's view - no player, so nothing is "out of sight"; the night still falls
            float vh = cam.orthographicSize * 2f, vw = vh * cam.aspect;
            var c = cam.transform.position; c.z = 0f;
            float t = Time.time;

            // wash + lightning
            _wash.transform.position = c; _wash.transform.localScale = new Vector3(vw + 2f, vh + 2f, 1f);
            _wash.color = new Color(l.Wash.r, l.Wash.g, l.Wash.b, Mathf.Clamp01(l.WashA * (ColorGrade.Active ? 0.5f : 1f)));
            if (l.Lightning)
            {
                if (_nextBolt < 0f) _nextBolt = t + Random.Range(6f, 16f);
                if (t >= _nextBolt) { _boltAt = t; _nextBolt = t + Random.Range(7f, 20f); _thunderAt = t + Random.Range(0.4f, 1.8f); }
                if (_thunderAt > 0f && t >= _thunderAt) { Sfx.Play("thunder", null, 0.9f, 0.1f); _thunderAt = -1f; }
            }
            else _nextBolt = -1f;
            float bolt = t - _boltAt < 0.35f ? (1f - (t - _boltAt) / 0.35f) * (((int)((t - _boltAt) * 20f) % 2 == 0) ? 0.55f : 0.3f) : 0f;
            _flash.gameObject.SetActive(bolt > 0f);
            if (bolt > 0f) { _flash.transform.position = c; _flash.transform.localScale = _wash.transform.localScale; _flash.color = new Color(0.85f, 0.88f, 1f, bolt); }

            // fog: two layers drifting slowly at different speeds
            for (int i = 0; i < 2; i++)
            {
                var f = _fog[i];
                f.gameObject.SetActive(l.Fog > 0.01f);
                if (l.Fog <= 0.01f) continue;
                float period = 8f;                                  // the fog tile is 8 world units
                float ox = Mathf.Repeat(t * (0.12f + i * 0.07f), period), oy = Mathf.Repeat(t * (0.03f + i * 0.02f), period);
                f.size = new Vector2(vw + period * 2f, vh + period * 2f);
                f.transform.position = new Vector3(Mathf.Floor(c.x / period) * period + ox, Mathf.Floor(c.y / period) * period - oy, 0f);
                f.color = new Color(0.72f, 0.74f, 0.7f, l.Fog * (i == 0 ? 0.42f : 0.28f));
            }

            if (l.Rain > 0.01f || bolt > 0f) Shelter(c, vw, vh);

            // rain
            for (int i = 0; i < 2; i++)
            {
                var r = _rain[i];
                r.gameObject.SetActive(l.Rain > 0.01f);
                if (l.Rain <= 0.01f) continue;
                float period = 4f, speed = i == 0 ? 14f : 9f;
                float fall = Mathf.Repeat(t * speed, period), drift = Mathf.Repeat(t * speed * 0.25f, period);
                r.size = new Vector2(vw + period * 2f, vh + period * 2f);
                r.transform.position = new Vector3(Mathf.Floor(c.x / period) * period - drift, Mathf.Floor(c.y / period) * period - fall, 0f);
                r.color = new Color(0.75f, 0.8f, 0.9f, (i == 0 ? 0.34f : 0.2f) * Mathf.Clamp01(l.Rain * 1.4f));
            }
            int live = Mathf.RoundToInt(_splash.Count * l.Rain);
            for (int i = 0; i < _splash.Count; i++)
            {
                var s = _splash[i];
                bool on = i < live;
                if (s.gameObject.activeSelf != on) s.gameObject.SetActive(on);
                if (!on) continue;
                float phase = Mathf.Repeat(t * 3f + i * 0.37f, 1f);
                if (phase < 0.08f)                                   // a new drop lands somewhere in view
                    s.transform.position = new Vector3(c.x + Random.Range(-vw / 2, vw / 2), c.y + Random.Range(-vh / 2, vh / 2), 0f);
                s.color = new Color(0.8f, 0.85f, 0.95f, (1f - phase) * 0.6f);
                s.transform.localScale = Vector3.one * (0.6f + phase);
            }

            DrawLight(c, vw, vh, l);
        }

        // ---- the sight mask, soft (2026-11-18, Yan: "the wall hiding feature also goes over monsters and npcs, also it looks way too hard ... a gradual reveal instead of black squares") ----
        // What Vision says is seen is a yes or no per cell; drawn straight it was hard-edged squares, and it covered units that the game itself shows. Now each cell has an EASED value (`_seen`, 0..1, about a
        // tenth of a second to follow the target: a corner reveals and hides gradually), the overlay reads it bilinearly (soft edges inside a tile), and every unit the game shows (Vision.Shows) reveals the
        // cells round it so nothing standing there is blacked out.
        float[] _seen; int _sw, _sh; object _seenTiles; float _seenAt = -1f, _lastDraw = -9f; bool _easing; readonly HashSet<int> _reveal = new HashSet<int>(); int _unitHash;
        float SeenCell(int x, int y) => x < 0 || y < 0 || x >= _sw || y >= _sh || _seen == null ? 0f : _seen[y * _sw + x];
        float SeenAt(float gx, float gy)
        {
            int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy); float fx = gx - x0, fy = gy - y0;
            return (SeenCell(x0, y0) * (1f - fx) + SeenCell(x0 + 1, y0) * fx) * (1f - fy) + (SeenCell(x0, y0 + 1) * (1f - fx) + SeenCell(x0 + 1, y0 + 1) * fx) * fy;
        }
        /// <summary>Every frame (cheap): which cells the shown units stand in, and a hash of them for the redraw key.</summary>
        void GatherReveal()
        {
            _reveal.Clear(); int h = 17; int W = TerrainMap.Width;
            void Add(int x, int y) { h = h * 31 + x * 7 + y; for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) _reveal.Add((y + dy) * W + x + dx); }
            foreach (var p in Player.All) if (p != null && p.IsAlive()) Add(p.X, p.Y);
            foreach (var e in EncounterState.Enemies) if (e != null && e.IsAlive() && Vision.Shows(e)) Add(e.X, e.Y);
            _unitHash = h;
        }
        /// <summary>Eases the cells under the drawn area toward what Vision says now (or 1 under a shown unit).</summary>
        void UpdateSeen(float left, float top, int tw, int th, int ppt)
        {
            int W = TerrainMap.Width, H = TerrainMap.Height; bool fresh = false;
            if (_seen == null || _sw != W || _sh != H || !ReferenceEquals(_seenTiles, TerrainMap.Tiles)) { _seen = new float[W * H]; _sw = W; _sh = H; _seenTiles = TerrainMap.Tiles; fresh = true; }
            float dt = fresh ? 1f : Mathf.Clamp(Time.time - _seenAt, 0f, 0.1f); _seenAt = Time.time; float k = 1f - Mathf.Exp(-dt * 10f); bool easing = false;
            int cx0 = Mathf.Max(0, Mathf.FloorToInt(left) - 1), cx1 = Mathf.Min(W - 1, Mathf.CeilToInt(left + tw / (float)ppt) + 1), cy0 = Mathf.Max(0, Mathf.FloorToInt(-top) - 1), cy1 = Mathf.Min(H - 1, Mathf.CeilToInt(-top + th / (float)ppt) + 1);
            for (int y = cy0; y <= cy1; y++)
                for (int x = cx0; x <= cx1; x++)
                {
                    float target = _backdrop || Vision.InSight(x, y) || RoofView.Covered(x, y) || RoofView.Covered(x, y + 1) || _reveal.Contains(y * W + x) ? 1f : 0f;
                    int i = y * W + x; float v = _seen[i], nv = v + (target - v) * k;
                    if (Mathf.Abs(target - nv) < 0.01f) nv = target; else easing = true;
                    _seen[i] = nv;
                }
            _easing = easing;
        }

        /// <summary>Darkness outside your light and outside your line of sight, two texels per tile - or, with Lighting v2 and a lamp in
        /// view, eight, with the lamps' own light and shadows merged in (DrawLightFine).</summary>
        void DrawLight(Vector3 c, float vw, float vh, AtmosphereLook l)
        {
            using (Perf.Sec("Atmo.reveal")) GatherReveal();
            if (!Lighting2D.On && Lighting.Enabled && !Lighting.Failed && (l.Night > 0.02f || _fineHold > 0))
            {
                try { var swo = System.Diagnostics.Stopwatch.StartNew(); long k0 = _fineKey; bool done = DrawLightFine(c, vw, vh, l); if (done && _fineKey != k0) { Lighting.OverlayMs += swo.Elapsed.TotalMilliseconds; Lighting.OverlayN++; } Lighting.Report(); if (done) return; }
                catch (System.Exception e) { Lighting.Fail(e); }
            }
            int tw = Mathf.CeilToInt(vw) * TexelsPerTile + 6, th = Mathf.CeilToInt(vh) * TexelsPerTile + 6;
            float cLeft = Mathf.Floor((c.x - vw / 2f) * TexelsPerTile) / TexelsPerTile - 1.5f, cTop = Mathf.Ceil((c.y + vh / 2f) * TexelsPerTile) / TexelsPerTile + 1.5f;
            long ckey = OverlayKey(cLeft, cTop, tw, th, l, TexelsPerTile);
            if (_lightTex != null && _ppu == TexelsPerTile && (ckey == _coarseKey || Time.time - _lastDraw < 0.04f)) return;   // unchanged since the last draw, or drawn a moment ago (at most 25 a second)
            _coarseKey = ckey; _fineKey = long.MinValue; _lastDraw = Time.time;
            if (_lightTex == null || tw != _tw || th != _th || _ppu != TexelsPerTile)
            {
                if (_lightTex != null) { if (_light.sprite != null) UnityEngine.Object.Destroy(_light.sprite); UnityEngine.Object.Destroy(_lightTex); }   // the view size changes while the camera zooms: the old texture and sprite were never freed
                _tw = tw; _th = th; _ppu = TexelsPerTile;
                _lightTex = new Texture2D(tw, th, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                _px = new Color32[tw * th];
                _light.sprite = Sprite.Create(_lightTex, new Rect(0, 0, tw, th), new Vector2(0f, 1f), TexelsPerTile);
            }
            // top-left of the texture snapped to the texel grid, so texels sit still as the camera moves
            float left = Mathf.Floor((c.x - vw / 2f) * TexelsPerTile) / TexelsPerTile - 1.5f;
            float top = Mathf.Ceil((c.y + vh / 2f) * TexelsPerTile) / TexelsPerTile + 1.5f;
            _light.transform.position = new Vector3(left, top, 0f);
            using (Perf.Sec("Atmo.seen")) UpdateSeen(left, top, tw, th, TexelsPerTile);
            // in daytime fog what you can't see fades into grey mist, not into darkness
            float mist = Mathf.Clamp01(l.Fog * (1f - l.Night * 2f));
            var night = new Color32((byte)(5 + 145 * mist), (byte)(7 + 149 * mist), (byte)(13 + 137 * mist), 255);
            float unseenK = UnseenK(); bool l2d = Lighting2D.On && !_backdrop; float nightK = l2d ? 0f : l.Night;   // the menu has no 2D light rig: its night comes from this overlay   // 2026-12-08: UnseenK() (culture-aware StartsWith x3 + a lookup) ran for every texel: ~270 ms a draw in the Editor
            for (int j = 0; j < th; j++)
                for (int i = 0; i < tw; i++)
                {
                    // texel centre in world, then in grid cells (y down). Batch 67: j counts from the top but texture rows count
                    // from the bottom - it was written upside down, so the flashlight and the seen area were mirrored top to bottom
                    // (Yan: "the flashlight seems to be inverted")
                    float wx = left + (i + 0.5f) / TexelsPerTile, wy = top - (j + 0.5f) / TexelsPerTile;
                    float gx = wx - 0.5f, gy = -wy - 0.5f;
                    int cx = Mathf.FloorToInt(wx), cy = Mathf.FloorToInt(-wy);
                    float sight = _backdrop ? 1f : SeenAt(gx, gy);                       // 0..1, eased and bilinear (a roof is seen from outside, a shown unit reveals its cells)
                    float lit = _backdrop ? LightMap.At(Mathf.RoundToInt(gx), Mathf.RoundToInt(gy)) : l2d ? sight : Mathf.Max(sight > 0.001f ? sight * Vision.Light(gx, gy, true, true) : 0f, Vision.GlowAt(gx, gy));   // a glow (the eel) shows even where your line of sight does not reach; with the 2D lights (F6) Unity does the lighting and this is only the sight mask               // the 2D lights test (F6): Unity's lights darken and light the world; this overlay is only the sight mask
                    float unseen = _backdrop ? 0f : unseenK * (1f - lit);               // unseen is dimmed in the open, hidden underground (Yan, 2026-11-17)
                    float dark = nightK * (1f - lit);              // night: unlit is black
                    float a = 1f - (1f - unseen) * (1f - dark);
                    var col = night;
                    // Batch 92: a lamp's pool is tinted (warm work light, red emergency light) where the dark would be
                    float lamp = !l2d && sight > 0.5f && l.Night > 0.3f ? LightMap.At(Mathf.RoundToInt(gx), Mathf.RoundToInt(gy)) : 0f;
                    if (lamp > 0.02f)
                    {
                        var t = LightMap.Tint(Mathf.RoundToInt(gx), Mathf.RoundToInt(gy));
                        float ta = lamp * (1f - a) * (t.r > t.g * 2 ? 0.30f : 0.14f), oa = 1f - (1f - a) * (1f - ta);   // tint over the dark
                        if (oa > 0.001f) col = new Color32((byte)((col.r * a * (1f - ta) + t.r * ta) / oa), (byte)((col.g * a * (1f - ta) + t.g * ta) / oa), (byte)((col.b * a * (1f - ta) + t.b * ta) / oa), 255);
                        a = oa;
                    }
                    _px[(th - 1 - j) * tw + i] = new Color32(col.r, col.g, col.b, (byte)(Mathf.Clamp01(a) * 255f));
                }
            using (Perf.Sec("Atmo.upload")) { _lightTex.SetPixels32(_px); _lightTex.Apply(); }
        }

        // ------------------------------------------------------------------ Lighting v2
        const int FineTexels = 4, FineTexelsWide = 2, Coarse = TexelsPerTile;   // 8 texels a tile for the lamp field (4 when the view is big: the cost goes with the AREA, 2026-11-18 Yan: the Gaunt cave ran very badly), the vision work stays at 2
        const float WideView = 600f;                                                // tiles in view above which the fine field drops to 4 a tile
        long _fineKey = long.MinValue, _coarseKey = long.MinValue;                  // what the overlay was last drawn for: it is only redrawn when one of these changes (position in texels, size, Vision.Version, the hour's darkness, fog, 12 times a second for the lamps' flicker)
        int _ppu = TexelsPerTile, _fineHold;
        float[] _cLit, _cSight; Color32[] _fpx;

        /// <summary>The night overlay with Lighting v2: your own light and line of sight as before (at two texels a tile), plus the placed lights' field
        /// from WorldArt's bake (eight a tile): where a lamp reaches the dark lifts, in its shadows it stays, round a flame it warms.
        /// False (the caller draws the old overlay) when no placed light reaches the view and it's day.</summary>
        bool DrawLightFine(Vector3 c, float vw, float vh, AtmosphereLook l)
        {
            int FineT = vw * vh > WideView ? FineTexelsWide : FineTexels, Ratio = FineT / Coarse;
            int tw = Mathf.CeilToInt(vw) * Coarse + 6, th = Mathf.CeilToInt(vh) * Coarse + 6;
            float left = Mathf.Floor((c.x - vw / 2f) * Coarse) / Coarse - 1.5f, top = Mathf.Ceil((c.y + vh / 2f) * Coarse) / Coarse + 1.5f;
            long key = OverlayKey(left, top, tw, th, l, FineT);
            if (_lightTex != null && _ppu == FineT && _fineHold > 0 && (key == _fineKey || Time.time - _lastDraw < 0.04f)) return true;   // nothing that shows has changed, or drawn a moment ago (at most 25 a second): the texture on the sprite is still right
            int gx0 = Mathf.RoundToInt(left * WorldArt.Px), gy0 = Mathf.RoundToInt(-top * WorldArt.Px), rw = tw * (WorldArt.Px / Coarse), rh = th * (WorldArt.Px / Coarse);
            bool lamps = Lighting.Field(gx0, gy0, rw, rh, WorldArt.Px / FineT, Time.time, out var lr, out var lg, out var lb);
            if (!lamps && l.Night <= 0.02f) { _fineHold = 0; return false; }      // day and no lamp in view: the cheap overlay
            _fineHold = lamps ? 60 : _fineHold - 1;                              // stay fine a second after the last lamp leaves (no flicker between the two)
            int fw = tw * Ratio, fh = th * Ratio;
            if (_lightTex == null || fw != _tw || fh != _th || _ppu != FineT)
            {
                if (_lightTex != null) { if (_light.sprite != null) UnityEngine.Object.Destroy(_light.sprite); UnityEngine.Object.Destroy(_lightTex); }   // the view size changes while the camera zooms: the old texture and sprite were never freed
                _tw = fw; _th = fh; _ppu = FineT;
                _lightTex = new Texture2D(fw, fh, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                _fpx = new Color32[fw * fh];
                _light.sprite = Sprite.Create(_lightTex, new Rect(0, 0, fw, fh), new Vector2(0f, 1f), FineT);
            }
            if (_cLit == null || _cLit.Length < tw * th) { _cLit = new float[tw * th]; _cSight = new float[tw * th]; }
            _light.transform.position = new Vector3(left, top, 0f); _lastDraw = Time.time;
            UpdateSeen(left, top, tw, th, Coarse);
            float mist = Mathf.Clamp01(l.Fog * (1f - l.Night * 2f));
            var night = new Color32((byte)(5 + 145 * mist), (byte)(7 + 149 * mist), (byte)(13 + 137 * mist), 255);
            // 1. the coarse part, as before: line of sight and your own light (the placed lamps are the field's now)
            for (int j = 0; j < th; j++)
                for (int i = 0; i < tw; i++)
                {
                    float wx = left + (i + 0.5f) / Coarse, wy = top - (j + 0.5f) / Coarse, gx = wx - 0.5f, gy = -wy - 0.5f;
                    int cx = Mathf.FloorToInt(wx), cy = Mathf.FloorToInt(-wy);
                    float sight = _backdrop ? 1f : SeenAt(gx, gy);
                    _cSight[j * tw + i] = sight;
                    _cLit[j * tw + i] = _backdrop ? 0f : Mathf.Max(sight > 0.001f ? sight * Vision.Light(gx, gy, false, true) : 0f, Vision.GlowAt(gx, gy));   // a glow (the eel) shows even where your line of sight does not reach
                }
            // 2. the fine part: each texel looks its coarse neighbours up (bilinear) and adds the lamp field
            float unseenK = UnseenK();
            for (int j = 0; j < fh; j++)
            {
                float cj = (j + 0.5f) / Ratio - 0.5f; int j0 = Mathf.Clamp(Mathf.FloorToInt(cj), 0, th - 1), j1 = Mathf.Min(j0 + 1, th - 1); float fy = Mathf.Clamp01(cj - j0);
                for (int i = 0; i < fw; i++)
                {
                    float ci = (i + 0.5f) / Ratio - 0.5f; int i0 = Mathf.Clamp(Mathf.FloorToInt(ci), 0, tw - 1), i1 = Mathf.Min(i0 + 1, tw - 1); float fx = Mathf.Clamp01(ci - i0);
                    int a = j0 * tw + i0, b = j0 * tw + i1, d = j1 * tw + i0, e = j1 * tw + i1;
                    float sight = (_cSight[a] * (1 - fx) + _cSight[b] * fx) * (1 - fy) + (_cSight[d] * (1 - fx) + _cSight[e] * fx) * fy;
                    float litV = (_cLit[a] * (1 - fx) + _cLit[b] * fx) * (1 - fy) + (_cLit[d] * (1 - fx) + _cLit[e] * fx) * fy;
                    int k = j * fw + i;
                    _fpx[(fh - 1 - j) * fw + i] = FineTexel(sight, litV, lamps, lamps ? lr[k] : 0f, lamps ? lg[k] : 0f, lamps ? lb[k] : 0f, _backdrop, l.Night, night, unseenK);
                }
            }
            _lightTex.SetPixels32(_fpx);
            _lightTex.Apply();
            _fineKey = key; _coarseKey = long.MinValue;
            return true;
        }

        /// <summary>A cheap fingerprint of everything the overlay depends on: where the view sits (in texels), its size, what Vision says is seen, the hour's darkness, fog, and the time in 1/6 s (the lamps flicker).</summary>
        long OverlayKey(float left, float top, int tw, int th, AtmosphereLook l, int texels)
        {
            long k = Mathf.RoundToInt(left * 8f) * 1000003L + Mathf.RoundToInt(top * 8f);
            k = k * 31 + tw; k = k * 31 + th; k = k * 31 + Vision.Version; k = k * 31 + (int)(Time.time * 6f); k = k * 31 + Mathf.RoundToInt(l.Night * 200f); k = k * 31 + Mathf.RoundToInt(l.Fog * 100f);
            k = k * 31 + _unitHash; if (_easing) k = k * 31 + Time.frameCount / 2;   // units moving, a reveal still easing: a new key every other frame (the 25 a second cap above)
            return k * 31 + texels * 2 + (_backdrop ? 1 : 0) + (Lighting2D.On ? 64 : 0);
        }

        static float LightingShoulder(float v) => WorldArt.ShoulderOf(v);

        /// <summary>One texel of the Lighting v2 night overlay (alpha-blended over the picture: out = picture * (1 - alpha) + colour * alpha). `sight` 0..1 is
        /// whether it's in your line of sight, `litV` your own light there, (lr, lg, lb) the placed lights' summed light (WorldArt.AddLight); `night` the
        /// hour's darkness and `nightCol` the colour of the dark. Shared with the offline render (Tools/render, LIGHTS=.. GAME=1) so what it shows is what
        /// the game draws.</summary>
        /// <summary>How much of what is out of your sight the dark covers: all of it in caves and dungeons (Yan: the way through the caverns showed when he zoomed out), 60% in the open.</summary>
        static float UnseenK() => ZoneLayoutRecipes.IsInterior(MacroState.Current?.CurrentZoneId) ? 1f : 0.6f;

        public static Color32 FineTexel(float sight, float litV, bool lamps, float rr, float gg, float bb, bool backdrop, float nightAmount, Color32 nightCol, float unseenK = 0.6f)
        {
            float lampE = lamps ? Mathf.Clamp01(0.30f * LightingShoulder(rr) + 0.59f * LightingShoulder(gg) + 0.11f * LightingShoulder(bb)) * (backdrop ? 1f : sight) : 0f;
            float lit = Mathf.Max(litV, lampE);
            float unseen = backdrop ? 0f : unseenK * (1f - lit);   // Yan, 2026-11-17: in caves and dungeons what is out of sight is hidden (1); in the open it stays dimmed (0.6): fully hiding it there bugged the outdoors
            float dark = nightAmount * (1f - lit);
            float al = 1f - (1f - unseen) * (1f - dark);
            var col = nightCol;
            if (lampE > 0.02f && nightAmount > 0.3f)                          // the lamp's pool is tinted by its light (warm work light, red emergency light)
            {
                float m = Mathf.Max(rr, Mathf.Max(gg, bb)) + 0.0001f; var tc = new Color32((byte)(255 * rr / m), (byte)(255 * gg / m), (byte)(255 * bb / m), 255);
                float ta = lampE * (1f - al) * (tc.r > tc.g * 2 ? 0.30f : 0.20f), oa = 1f - (1f - al) * (1f - ta);
                if (oa > 0.001f) col = new Color32((byte)((col.r * al * (1f - ta) + tc.r * ta) / oa), (byte)((col.g * al * (1f - ta) + tc.g * ta) / oa), (byte)((col.b * al * (1f - ta) + tc.b * ta) / oa), 255);
                al = oa;
            }
            return new Color32(col.r, col.g, col.b, (byte)(Mathf.Clamp01(al) * 255f));
        }

        // ------------------------------------------------------------------ generated textures
        static Sprite White()
        {
            if (_white != null) return _white;
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixels32(new[] { new Color32(255, 255, 255, 255) }); tex.Apply();
            return _white = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        /// <summary>Soft tileable fog: 128 px = 8 world units, value noise folded to wrap.</summary>
        static Sprite FogSprite()
        {
            if (_fogSprite != null) return _fogSprite;
            const int N = 128; var px = new Color32[N * N]; var rnd = new System.Random(5);
            var g = new float[8, 8]; for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) g[y, x] = (float)rnd.NextDouble();
            var g2 = new float[16, 16]; for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) g2[y, x] = (float)rnd.NextDouble();
            float Sample(float[,] a, int n, float x, float y)
            {
                int ix = (int)x, iy = (int)y; float tx = x - ix, ty = y - iy;
                tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty);
                float v00 = a[iy % n, ix % n], v10 = a[iy % n, (ix + 1) % n], v01 = a[(iy + 1) % n, ix % n], v11 = a[(iy + 1) % n, (ix + 1) % n];
                return Mathf.Lerp(Mathf.Lerp(v00, v10, tx), Mathf.Lerp(v01, v11, tx), ty);
            }
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float v = Sample(g, 8, x * 8f / N, y * 8f / N) * 0.7f + Sample(g2, 16, x * 16f / N, y * 16f / N) * 0.3f;
                    v = Mathf.Clamp01((v - 0.35f) / 0.45f);
                    px[y * N + x] = new Color32(255, 255, 255, (byte)(v * v * 255));
                }
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Repeat };
            tex.SetPixels32(px); tex.Apply();
            return _fogSprite = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 16f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>Tileable rain streaks: 64 px = 4 world units, slanted 1 px across per 4 down.</summary>
        static Sprite RainSprite()
        {
            if (_rainSprite != null) return _rainSprite;
            const int N = 64; var px = new Color32[N * N]; var rnd = new System.Random(9);
            for (int k = 0; k < 40; k++)   // Batch 34: was 70, too dense in Unity
            {
                int x0 = rnd.Next(N), y0 = rnd.Next(N), len = rnd.Next(4, 9);
                for (int s = 0; s < len; s++)
                {
                    int x = (x0 + s / 4) % N, y = (y0 + s) % N;
                    px[y * N + x] = new Color32(255, 255, 255, (byte)(120 + 100 * s / len));
                }
            }
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            tex.SetPixels32(px); tex.Apply();
            return _rainSprite = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 16f, 0, SpriteMeshType.FullRect);
        }

        static Sprite DropSprite()
        {
            if (_dropSprite != null) return _dropSprite;
            string[] rows = { ".x.x.", "x...x", ".x.x." };
            var tex = new Texture2D(5, 3, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color32[15];
            for (int y = 0; y < 3; y++) for (int x = 0; x < 5; x++) px[(2 - y) * 5 + x] = rows[y][x] == 'x' ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
            tex.SetPixels32(px); tex.Apply();
            return _dropSprite = Sprite.Create(tex, new Rect(0, 0, 5, 3), new Vector2(0.5f, 0.5f), 16f);
        }
    }
}
