// Top-down grid renderer, built at runtime (no scene wiring). One marker per tile/unit; each
// loads real pixel art from Assets/Resources/Sprites/ (see PixelSpriteImporter for import
// settings) if present, tinted per type/faction via SpriteRenderer.color same as before - falls
// back automatically to a flat-colored square for any sprite that isn't dropped in yet, so this
// keeps working with zero art. This is the only view - there's no separate Overworld screen to
// hide behind (see ZoneTravel.EnterZone) - and it rebuilds itself whenever the current zone
// changes. GridToWorld/WorldToGrid is the stable contract other systems build on.
// Added automatically by GameBootstrap.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public class TacticalGridView : MonoBehaviour
    {
        private const float TileWorldSize = 1f;

        private static Sprite _whiteSprite;

        // Real art, loaded once from Assets/Resources/Sprites/ if present (see
        // PixelSpriteImporter for import settings). Any sprite that's still null just falls back
        // to the flat white square + solid color it always used - dropping the art in upgrades
        // the look automatically, nothing else has to change.
        private static bool _spritesLoaded;
        private static Sprite _spriteBeing, _spriteAnomaly, _spriteLoot, _spriteExit, _spriteGroundItem;
        // Batch 29: the project enters Play mode without a domain reload, so statics survive between
        // runs while the sprites/textures they point at are destroyed - clear the caches each run.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCaches() { _whiteSprite = _spriteBeing = _spriteAnomaly = _spriteLoot = _spriteExit = _spriteGroundItem = _shadowSprite = null; _spritesLoaded = false; _radio = null; _breath = null; }   // (review A13: _radio is an array, its null check never saw destroyed sprites)


        private static void LoadSpritesOnce()
        {
            if (_spritesLoaded) return;
            _spritesLoaded = true;
            _spriteBeing = Resources.Load<Sprite>("Sprites/unit_being");
            _spriteAnomaly = Resources.Load<Sprite>("Sprites/icon_anomaly");
            _spriteLoot = Resources.Load<Sprite>("Sprites/icon_loot");
            _spriteExit = Resources.Load<Sprite>("Sprites/icon_exit");
            // New (Batch 12): dropped items (GroundItem) - a distinct sack icon so a loose item on
            // the ground doesn't read as the same "lootable container" icon interactive objects use.
            _spriteGroundItem = Resources.Load<Sprite>("Sprites/icon_ground_item");
        }
        private GameObject _root;
        private SpriteRenderer _playerMarker;
        // New (Batch 21): gun + floating hands per human marker (HeldWeapon.cs), keyed by the body marker
        private readonly Dictionary<SpriteRenderer, HeldWeaponView> _held = new Dictionary<SpriteRenderer, HeldWeaponView>();
        private HeldWeaponView Held(SpriteRenderer body)
        {
            if (!_held.TryGetValue(body, out var h)) _held[body] = h = new HeldWeaponView(body);
            return h;
        }
        private readonly List<SpriteRenderer> _enemyMarkers = new List<SpriteRenderer>();
        private CombatFxView _fx;
        private UnitMotionView _motion;   // Batch 24: walking, ragdolls   // Batch 22: muzzle flashes, tracers, recoil, hit flashes, reloads
        public SpriteRenderer MarkerOf(ICombatant unit)
        {
            if (unit == null) return null;
            if (unit == Player.Current) return _playerMarker;
            if (unit is Player fp) return _friendMarkers.TryGetValue(fp, out var fm) ? fm : null;
            int i = unit is Mutant m ? EncounterState.Enemies.IndexOf(m) : -1;
            return i >= 0 && i < _enemyMarkers.Count ? _enemyMarkers[i] : null;
        }
        private readonly List<SpriteRenderer> _anomalyMarkers = new List<SpriteRenderer>();
        private readonly List<SpriteRenderer> _lootMarkers = new List<SpriteRenderer>();
        private readonly List<SpriteRenderer> _groundItemMarkers = new List<SpriteRenderer>();
        private readonly List<(SpriteRenderer sr, string name)> _landmarkMarkers = new List<(SpriteRenderer, string)>();
        private int _exitCount;
        private object _builtTiles;   // the TerrainMap.Tiles array the view was drawn from
        private TMPro.TextMeshProUGUI _hoverText;
        // The floor is one composed texture (WorldArt ground layer, or TerrainArt's flat tiles when
        // the world atlas is missing); the reachable area is one soft overlay sprite on top of it.
        // 2026-11-29 (Yan: the stutter): the ground used to be ONE texture, 3200 x 3200 px = 41 MB on a 200 x 200 map, copied and uploaded whole on the main thread every sun step (about every 2.4 s of
        // exploring) and whenever a tile changed. It is now eight horizontal bands (5 MB each); a change marks them dirty and ONE band is copied and uploaded per frame, so the same 41 MB is spread over eight frames.
        private const int MapBands = 8;
        private Texture2D[] _bandTex; private Sprite[] _bandSprite; private bool[] _bandDirty; private int _bandNext, _bandH, _mapW;
        readonly System.Collections.Generic.List<Texture2D> _bandNormal = new System.Collections.Generic.List<Texture2D>();
        private Color32[] _mapPx;
        private void MarkMapDirty() { if (_bandDirty != null) for (int i = 0; i < _bandDirty.Length; i++) _bandDirty[i] = true; }
        private void UploadBands(int max)
        {
            if (_bandTex == null || _mapPx == null) return; int done = 0;
            using (Perf.Sec("ground band upload"))   // [PERF] line if one band costs over 6 ms
            {
                for (int k = 0; k < MapBands && done < max; k++)
                {
                    int i = (_bandNext + k) % MapBands; if (!_bandDirty[i]) continue;
                    _bandTex[i].SetPixelData(_mapPx, 0, i * _bandH * _mapW); _bandTex[i].Apply(false, false);
                    _bandDirty[i] = false; done++; _bandNext = (i + 1) % MapBands;
                }
            }
        }
        private readonly List<SpriteRenderer> _smokePool = new List<SpriteRenderer>();
        // Batch 30: 3/4 world (WorldArt) - ground texture + y-sorted standing sprites, faded when they hide a unit
        private bool _world;
        private Transform _standingRoot;
        private readonly Dictionary<int, (WorldArt.Standing st, SpriteRenderer sr)> _standing = new Dictionary<int, (WorldArt.Standing, SpriteRenderer)>();
        private readonly HashSet<int> _grown = new HashSet<int>();   // wall cells the ground growth has crept up (WorldArt.GrownStrip)
        private readonly HashSet<int> _fires = new HashSet<int>();   // standing cells drawn with the animated bonfire
        private readonly HashSet<SpriteRenderer> _faded = new HashSet<SpriteRenderer>();
        private readonly Dictionary<SpriteRenderer, Vector3> _lifeLast = new Dictionary<SpriteRenderer, Vector3>();
        private BossBeatsView _beats;
        private readonly HashSet<SpriteRenderer> _lifeTilted = new HashSet<SpriteRenderer>();
        private readonly Dictionary<SpriteRenderer, int> _lastFoot = new Dictionary<SpriteRenderer, int>();
        float _rippleAt;   // RT fx 4: the last wading ripple (one every 0.6 s at most)
        private readonly Dictionary<SpriteRenderer, SpriteRenderer> _shadows = new Dictionary<SpriteRenderer, SpriteRenderer>();
        private static Sprite _shadowSprite;

        /// <summary>A soft ellipse under a standing unit's feet (same colour as the props' baked shadows).</summary>
        private void UnitShadow(SpriteRenderer marker, bool on, ICombatant u = null)
        {
            if (!_shadows.TryGetValue(marker, out var s) || s == null)
            {
                if (_shadowSprite == null)
                {
                    var tex = new Texture2D(12, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                    var px = new Color32[48];
                    for (int y = 0; y < 4; y++)
                        for (int x = 0; x < 12; x++)
                        {
                            float ex = (x + 0.5f - 6f) / 6f, ey = (y + 0.5f - 2f) / 2f;
                            px[y * 12 + x] = ex * ex + ey * ey <= 1f ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
                        }
                    tex.SetPixels32(px); tex.Apply();
                    _shadowSprite = Sprite.Create(tex, new Rect(0, 0, 12, 4), new Vector2(0.5f, 0.5f), TerrainArt.Px);
                }
                var go = new GameObject("Shadow");
                go.transform.SetParent(marker.transform, false);
                go.transform.localPosition = new Vector3(0f, -7f / TerrainArt.Px, 0f);
                s = go.AddComponent<SpriteRenderer>();
                s.sprite = _shadowSprite;
                s.color = new Color(0.196f, 0.129f, 0.145f, 0.55f);
                s.sortingOrder = marker.sortingOrder - 1;          // under the body inside its sorting group
                _shadows[marker] = s;
            }
            if (s.gameObject.activeSelf != on) s.gameObject.SetActive(on);
            // in clear daylight the blob leans away from the sun and stretches like the props' cast shadows
            float kx = 0f, ky = 0f; bool sun = _world && WorldArt.Sun(out kx, out ky);
            float lean = sun ? kx : 0f;
            s.transform.localPosition = new Vector3(lean * 6f / TerrainArt.Px, (-7f - (sun ? ky * 4f : 0f)) / TerrainArt.Px - MotherHollow.LiftOf(u) / Mathf.Max(0.01f, marker.transform.localScale.y), 0f);
            float bw = 1f;      // 2026-12-17 (Yan: the Orderly's shadow "is just a normal shadow"): a boss's shadow is as wide as its drawing's body, not a man's 12 px blob
            if (u != null && marker.sprite != null && (BossFrame.Is(u) || BossArt.Drawn(u))) bw = Mathf.Clamp(marker.sprite.bounds.size.x * 0.5f * TerrainArt.Px / 12f, 1f, 14f);
            if ((LiveGaunt.ShadowWidth(u) is float gw && gw > 0f ? gw : LiveMaw.ShadowWidth(u) is float mw && mw > 0f ? mw : LiveProwler.ShadowWidth(u) is float vw && vw > 0f ? vw : LiveElder.ShadowWidth(u) is float ew && ew > 0f ? ew : LivePallidElder.ShadowWidth(u) is float pw && pw > 0f ? pw : LiveOrderly.ShadowWidth(u) is float ow && ow > 0f ? ow : LiveSpecimen.ShadowWidth(u) is float sw && sw > 0f ? sw : LiveGrowths.ShadowWidth(u) is float nw && nw > 0f ? nw : LiveWeaver.ShadowWidth(u) is float vv && vv > 0f ? vv : LiveMutants.ShadowWidth(u)) is float lw && lw > 0f) { bw = lw; float ms = Mathf.Max(0.01f, marker.transform.localScale.y); s.transform.localPosition = new Vector3(s.transform.localPosition.x, (LiveGaunt.Lift(u) - LiveMutants.Ground) / ms - (sun ? ky * 4f / TerrainArt.Px : 0f), 0f); }   // under its feet
            s.transform.localScale = new Vector3((1f + Mathf.Abs(lean) * 0.9f) * bw, bw > 1f ? bw * 0.7f : 1f, 1f);
        }
        private readonly Dictionary<SpriteRenderer, float> _fadeNow = new Dictionary<SpriteRenderer, float>();   // sprite -> how opaque it should be
        // Batch 31: time of day, weather and line of sight are drawn by AtmosphereView
        private AtmosphereView _atmo;
        private AtmosphereLook _look;
        private string _lookZone;
        private RoofView _roofs;          // Batch 34
        private float _aim;
        private int _worldStamp;
        private System.Threading.Tasks.Task<Color32[]> _bake;
        private int _sunKey = -1;

        private bool _built;
        private string _builtZoneId;

        private static TacticalGridView _self;
        private void Awake() { _self = this; }
        /// <summary>Batch 129: where a unit is drawn right now (smooth walking included), for lines over its head; null when not shown.</summary>
        public static SpriteRenderer MarkerFor(ICombatant u) => _self != null ? _self.MarkerOf(u) : null;   // 2026-12-06: the frame debug HUD
        public static Vector3? UnitPos(ICombatant u)
        {
            var m = _self != null ? _self.MarkerOf(u) : null;
            return m != null && m.gameObject.activeInHierarchy ? m.transform.position : (Vector3?)null;
        } // camera is sized per-zone now, see Rebuild() -> SetupCamera()

        private int _loadWait, _loadFails; private System.Collections.IEnumerator _rebuild; private string _rebuildZone; private object _rebuildTiles; private long _heap0;
        /// <summary>A map is being built (the loading veil is up): the world stands still (PlayerController.RealTime).</summary>
        public static bool Loading;
        private void OnGUI()
        {
            if (!Loading) return;
            var prev = GUI.color; GUI.color = Color.black; GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = prev;
            GUI.Label(new Rect(0, Screen.height * 0.5f - 20f, Screen.width, 40f), "LOADING...", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 28, normal = { textColor = Color.white } });
        }
        private void Update() { using (Perf.Sec("TacticalGridView.Update")) UpdateView(); }
        private void UpdateView()
        {
            CineProps(); BeaconProps(); LampProps(); WallLampAlarm();
            bool tactical = GameState.Current.Mode == GameMode.Tactical;
            if (GameState.Current.Mode == GameMode.MainMenu && Player.Current == null) { if (Loading) { Loading = false; _rebuild = null; _loadWait = 0; _built = false; } TickBackdrop(); return; }   // Batch 123
            string zoneId = TerrainMap.ZoneId ?? MacroState.Current.CurrentZoneId;   // the map overhaul: walking into the next region of a tier map doesn't rebuild the view

            if (tactical && (_rebuild != null || !_built || zoneId != _builtZoneId || TerrainMap.Exits.Count != _exitCount
                || !ReferenceEquals(TerrainMap.Tiles, _builtTiles) || WorldArt.StaleSkin))   // a load / restart in the same zone regenerates it   // a route found mid-visit shows up right away
            {
                Loading = true;
                if (_rebuild == null && _loadWait < 2) { _loadWait++; return; }   // the loading veil is drawn for two frames before the work starts
                if (_rebuild == null) { _heap0 = System.GC.GetTotalMemory(false); _rebuild = RebuildSteps(); _rebuildZone = zoneId; _rebuildTiles = TerrainMap.Tiles; _loadWait = 0; }
                if (!ReferenceEquals(_rebuildTiles, TerrainMap.Tiles) && _rebuildTiles != null) { _rebuild = null; _loadWait = 2; return; }   // the map was swapped under a half-built view (the paint of the old one is never shown): start again
                bool more;
                try { using (Perf.Sec("TacticalGridView.Rebuild")) more = _rebuild.MoveNext(); }
                catch (System.Exception ex)
                {
                    UnityEngine.Debug.LogException(ex); _rebuild = null; _loadWait = 2;
                    if (++_loadFails < 3) return;   // tried again next frame, as before
                    UnityEngine.Debug.LogError("[LOAD] the map view failed 3 times: giving up and playing on what was built"); _loadFails = 0; Loading = false; _built = true; _builtZoneId = zoneId; return;   // never stay on the loading screen for good
                }
                _loadFails = 0;
                if (more) return;
                _rebuild = null; Loading = false;
                UnityEngine.Debug.Log("[PERF] map view rebuilt for " + zoneId + ": managed heap " + _heap0 / 1048576 + " -> " + System.GC.GetTotalMemory(false) / 1048576 + " MB (a heap that only grows across rebuilds = a leak or a big array thrown away each time)");
                _built = true;
                _builtZoneId = zoneId;
            }

            else if (Loading) { Loading = false; _rebuild = null; _loadWait = 0; _built = false; }   // left the game mid-load: start over next time
            if (_root != null) _root.SetActive(tactical);
            if (!tactical && _root != null) Sfx.StopAmbient();
            if (!tactical) return;

            var player = Player.Current;
            if (player == null) return;

            // Doors opened / cover destroyed since last frame: recompose just those spots.
            using (Perf.Sec("BakeTick")) BakeTick();

            if (TerrainMap.DirtyTiles.Count > 0 && _bandTex != null && _bake == null)   // during a re-bake they wait a frame or two
            {
                // Water rising or draining (the eel's flood: Difficult tiles with no look or "deepwater") changes neither sight nor light: no new line-of-sight pass
                // (Vision.Update redoes ~4000 rays whenever the stamp moves, and bumps Vision.Version, which makes the overlays redraw) and no light re-bake.
                bool waterOnly = true;
                foreach (var d in TerrainMap.DirtyTiles) { var dt = TerrainMap.GetTile(d.x, d.y); if (dt == null || dt.Type != TileType.Difficult || dt.Look != null && dt.Look != "deepwater") { waterOnly = false; break; } }
                if (!waterOnly) _worldStamp++;
                if (!_world) foreach (var d in TerrainMap.DirtyTiles) TerrainArt.Recompose(_mapPx, _builtZoneId, d.x, d.y);
                else
                {
                    // Batched (2026-11-06, the eel's flood froze the game for seconds: it flips hundreds of tiles, and doing 3x3 refreshes, a 5x5 ground repaint
                    // and 3x3 placements PER dirty tile did the same cells ~25 times over). Every cell is refreshed, painted and placed once; the paint goes in horizontal runs.
                    var refresh = new HashSet<(int x, int y)>(); var paint = new HashSet<(int x, int y)>();
                    foreach (var d in TerrainMap.DirtyTiles)
                    {
                        for (int y = d.y - 2; y <= d.y + 2; y++) for (int x = d.x - 2; x <= d.x + 2; x++) { paint.Add((x, y)); if (System.Math.Abs(x - d.x) <= 1 && System.Math.Abs(y - d.y) <= 1) refresh.Add((x, y)); }
                    }
                    foreach (var c in refresh) WorldArt.Refresh(c.x, c.y, !waterOnly);
                    var rows = new Dictionary<int, List<int>>();
                    foreach (var c in paint) { if (!rows.TryGetValue(c.y, out var xs)) rows[c.y] = xs = new List<int>(); xs.Add(c.x); }
                    foreach (var kv in rows)
                    {
                        var xs = kv.Value; xs.Sort(); int a = xs[0], b = a;
                        for (int i = 1; i < xs.Count; i++) { if (xs[i] == b + 1) b = xs[i]; else { WorldArt.PaintGround(_mapPx, a, kv.Key, b, kv.Key); a = b = xs[i]; } }
                        WorldArt.PaintGround(_mapPx, a, kv.Key, b, kv.Key);
                    }
                    foreach (var c in refresh) PlaceStanding(c.x, c.y);
                }
                TerrainMap.DirtyTiles.Clear();
                MarkMapDirty();
            }
            if (_world && _bandDirty != null && _mapPx != null && WorldArt.StepGrowth(_mapPx, Time.unscaledTime, out int gRow0, out int gRow1))   // the growth's loop (cosmetic, so each peer runs its own clock)
                for (int b = gRow0 / _bandH; b <= System.Math.Min(MapBands - 1, gRow1 / _bandH); b++) _bandDirty[b] = true;
            UploadBands(1);

            SlideProps(); TickDoors();
            if (Rt.On) Rt.Glide(Time.deltaTime);                                 // NPC tile jumps become slides; hitboxes ride them (also under the menu)
            _motion.DrainSteps();
            bool playerUp = DrawUnit(player, _playerMarker, new Color(0.2f, 0.6f, 1f));
            // Batch 31: time of day / weather decide how far you see; the flashlight follows your aim
            var real = Atmosphere.Look();
            var look = _lookZone != _builtZoneId ? real : Atmosphere.Ease(_look, real, 1f - Mathf.Exp(-Time.deltaTime / Atmosphere.FadeSeconds));   // Batch 67: fades, a new zone starts as it is
            _look = look; _lookZone = _builtZoneId;
            var aimAt = MouseWorld();
            if (aimAt.HasValue) _aim = Mathf.Atan2(aimAt.Value.y - _playerMarker.transform.position.y, aimAt.Value.x - _playerMarker.transform.position.x);
            float lookReach = Rt.On ? look.Vision * (1f + 0.5f * (1f - Mathf.Clamp01(look.Night / 0.8f))) : 0f;
            if (look.Vision < 4f && look.Cone > 0f) lookReach = 0f;   // 2026-12-08 (Yan: dungeons revealed the whole area whatever the flashlight did): no sky down there, so no look cone of daylight; only the radius and the flashlight beam
            if (Rt.On) lookReach *= Optics.LookMul(player.EquippedWeapon, Rt.Me.Aiming);   // 2026-11-16: aiming through a scope gives some of dusk/rain/fog back (Vision caps it at MaxRadius)   // real time: the look cone (Vision.LookReach)
            float blind = Rt.On && Growths.HoldsNow(player, out _) ? 0.35f : 1f;          // 2027-01-01: a nerveling over your eyes
            using (Perf.Sec("Vision.Update")) Vision.Update(player, _worldStamp * 131 + TerrainMap.Smoke.Count, look.Vision * (blind < 1f ? 0.6f : 1f), player.FlashlightOn ? look.Cone * blind : 0f, _aim, lookReach * blind);
            Rt.Me.LookReach = Vision.LookReach;                                  // co-op: fair shots read each player's own reach
            { var vc = Camera.main; if (vc != null && _playerMarker != null) { var cp = vc.transform.position; var pm = _playerMarker.transform.position; Rt.Me.ScreenReach = vc.orthographicSize * vc.aspect + Mathf.Sqrt((cp.x - pm.x) * (cp.x - pm.x) + (cp.y - pm.y) * (cp.y - pm.y)) + 2f; } }   // what the screen shows, in tiles (zoomed out: more)
            using (Perf.Sec("RoofView.Tick")) _roofs?.Tick(player);
            using (Perf.Sec("Atmosphere view")) _atmo?.Tick(player, look);
            ColorGrade.Apply(look);
            float muffle = RoofView.Roofed(player.X, player.Y) ? 0.4f : 1f;   // rain on the roof, not on you
            if (look.Rain > 0.75f) Sfx.Ambient("amb_storm", muffle); else if (look.Rain > 0f) Sfx.Ambient("amb_rain", muffle); else Sfx.Ambient(Sfx.AmbientFor(MacroState.Current.CurrentZoneId));   // the map overhaul: the region you stand in
            bool downNow = Body.Down(player);   // RT batch 2: down - lying on your side, gun dropped to the ground beside you
            PoseBody(_playerMarker, player, downNow);
            Held(_playerMarker).Unit = player; Held(_playerMarker).MeleeCharge = Melee.ChargeOf(player);                     // RT 7e: the player's wind-ups drive the pose
            SuitAct.Drive(Held(_playerMarker), player, downNow);
            Held(_playerMarker).Show(Execution.ShownWeapon(player, player.EquippedWeapon), player.EquippedArmor, _playerMarker.transform.position, AimPoint(player, _playerMarker), playerUp && !downNow, Away(_playerMarker), player.Gunslinging ? player.OffhandWeapon : null);
            UnitParts.Apply(_playerMarker, Held(_playerMarker).ScriptBeat, Held(_playerMarker).ScriptLeft);   // 2026-12-02: head and legs as their own pieces while a scripted pose asks for it
            EelGrip(Held(_playerMarker), player);
            using (Perf.Sec("DrawFriends")) DrawFriends();
            // Batch 123: while someone on the map talks to you, the camera frames you both (above the dialog panel) and a
            // chevron bobs over the speaker
            var speaker = ChoiceUI.Speaker; var spm = speaker != null && speaker != player ? MarkerOf(speaker) : null;
            var cut = Story.InCutscene && Story.LookAt.HasValue ? new Vector3(Story.LookAt.Value.x, -Story.LookAt.Value.y, 0f) : (Vector3?)null;   // Story 3: a cutscene frames its point
            FollowCamera(_playerMarker.transform.position - (Held(_playerMarker).LifeOn ? Held(_playerMarker).LifeOff : Vector3.zero), spm != null ? spm.transform.position : cut);
            if (spm != null && _speakerMark == null) _speakerMark = CreateMarker("Speaker", Color.white, 1f, WorldArt.SortTop, _root.transform, Chevron());
            if (_speakerMark != null)
            {
                _speakerMark.gameObject.SetActive(spm != null);
                if (spm != null) _speakerMark.transform.position = spm.transform.position + new Vector3(0f, 1.05f + 0.08f * Mathf.Sin(Time.time * 5f), 0f);
            }

            // Rebuilt against the live enemy roster every frame — cheap at "a handful of enemies
            // per encounter" scale (ponytail: revisit if encounters ever get into the hundreds).
            while (_enemyMarkers.Count < EncounterState.Enemies.Count)
            {
                var em = CreateMarker("Enemy", new Color(1f, 0.25f, 0.2f), TileWorldSize * 0.7f, 5, _root.transform, _spriteBeing);
                em.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
                _enemyMarkers.Add(em);
                _alertMarks.Add(CreateMarker("Alert", Color.white, 1f, WorldArt.SortTop, _root.transform, Bang()));
            }
            while (_enemyMarkers.Count > EncounterState.Enemies.Count)
            {
                var extra = _enemyMarkers[_enemyMarkers.Count - 1];
                _enemyMarkers.RemoveAt(_enemyMarkers.Count - 1);
                _held.Remove(extra);
                Destroy(extra.gameObject);
                Destroy(_alertMarks[_alertMarks.Count - 1].gameObject); _alertMarks.RemoveAt(_alertMarks.Count - 1);
            }
            if (_playerAlert == null) _playerAlert = CreateMarker("PlayerAlert", BangYou, 1f, WorldArt.SortTop, _root.transform, Bang());
            bool sensing = !EncounterState.InCombat && EncounterState.Enemies.Exists(e => Vision.Senses(player, e));
            _playerAlert.gameObject.SetActive(sensing);
            if (sensing) _playerAlert.transform.position = Above(_playerMarker);
            LiveMutants.Step();
            Lurker.Glows();                                                          // 2026-12-16: the Ferrymen's lanterns light the water (Vision.Glows)
            for (int i = 0; i < EncounterState.Enemies.Count; i++)
            {
                var enemy = EncounterState.Enemies[i];
                // Fix: dead enemies used to just be hidden (SetActive(false)) - that made a
                // HumanEnemy corpse invisible right when CorpseLootUI made it worth clicking on.
                // Keep the marker up so a body stays a visible thing in the world (Batch 24: as a
                // fallen ragdoll; the corpse is still clickable on its tile).
                bool shown = Vision.Shows(enemy) && !BossArt.Hitbox(enemy);                // out of sight: not drawn at all (and a boss's hit box is drawn by the fx view)
                _enemyMarkers[i].gameObject.SetActive(shown);
                bool red = Time.time - enemy.SpottedAt < 2.5f, yellow = !enemy.IsAggroed && enemy.Alert > 0f;
                bool calling = EncounterState.Caller == enemy && EncounterState.CallAt >= 0f, singing = ChoirSong.Singing(enemy);   // 2026-12-16: a singing Choir wears the caller's ring, filling with its song
                bool breath = Boss.Heaving(enemy); Boss.BreatherCues(enemy);          // 2026-12-11: a boss in his breather wears a breath cloud, so a still boss reads as resting, not bugged
                _alertMarks[i].sprite = singing ? Radio(ChoirSong.Progress(enemy)) : calling ? Radio((Time.time - EncounterState.CallAt) / Rt.RoundSeconds) : breath ? Breath() : Bang();
                _alertMarks[i].gameObject.SetActive(shown && enemy.IsAlive() && (red || yellow || calling || singing || breath));
                if (!shown) continue;
                if (red && enemy.IsAlive()) MutantVoice.Voice(enemy, MutantVoice.Say.Alert);   // 2026-12-23: the growl when it spots you (the red "!"; a client has SpottedAt from the snapshot)
                bool alive = DrawUnit(enemy, _enemyMarkers[i], Companion.Is(enemy) ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.25f, 0.2f));
                if (VergerPhase2.Ghosting(enemy)) SpawnGhost(_enemyMarkers[i]); else if (DuelStep.Dashing(enemy)) SpawnGhost(_enemyMarkers[i], 0.55f);      // 2026-12-26: the Visor's spring in and out
                if (VergerPhase2.GlowOf(enemy) is float gl && gl > 0.25f) SpawnHalo(_enemyMarkers[i], gl);                                          // 2026-11-23: the Verger's low-opacity afterimage
                if (_alertMarks[i].gameObject.activeSelf) { _alertMarks[i].color = calling || singing || breath ? Color.white : red ? BangRed : BangYellow; _alertMarks[i].transform.position = Above(_enemyMarkers[i]) + (BossFrame.Is(enemy) ? new Vector3(0f, Mathf.Max(0f, GameData.HitProfiles.Height(enemy.Name) - 0.8f), 0f) : Vector3.zero) + (breath ? new Vector3(0f, 0.06f * Mathf.Sin(Time.time * 4f), 0f) : Vector3.zero); }
                if (enemy is HumanEnemy he)   // aware enemies point at the player, the rest where they look (Batch 128); corpses and the surrendered drop it
                {
                    Held(_enemyMarkers[i]).GunStage = MarshalBoss.StageOf(he, out float gunT); Held(_enemyMarkers[i]).GunT = gunT;      // 2026-12-14 the Marshal's gunslinger pose
                    Held(_enemyMarkers[i]).Unit = he; Held(_enemyMarkers[i]).MeleeCharge = Melee.ChargeOf(he); SuitAct.Drive(Held(_enemyMarkers[i]), he, false);                 // Melee 2c: his swings and moves drive the pose
                    Held(_enemyMarkers[i]).Show(Execution.ShownWeapon(he, he.EquippedWeapon), he.EquippedArmor, _enemyMarkers[i].transform.position,
                        AimPoint(he, _enemyMarkers[i]), alive && (he.Morale != "Surrendered" || Held(_enemyMarkers[i]).SuitOn) && !BossArt.Drawn(he), Away(_enemyMarkers[i]));   // (the Verger's beast has claws, no weapon or gloves to draw)
                }
                else if (_held.TryGetValue(_enemyMarkers[i], out var stale)) stale.Show(null, null, Vector3.zero, null, false);   // slot reused by a mutant
            }
            for (int i = 0; i < EncounterState.Enemies.Count && i < _enemyMarkers.Count; i++)   // 2026-12-02: a victim in a scripted execution leans with its pose (head thrown back, hunched) - only players leaned before
            {
                if (!(EncounterState.Enemies[i] is HumanEnemy he)) continue; var mk = _enemyMarkers[i]; var sc = Melee.ChargeOf(he);
                if (sc.ScriptKind != null && sc.ScriptVictim && _held.TryGetValue(mk, out var vh)) { mk.transform.localRotation = Quaternion.Euler(0f, 0f, vh.Lean); _execTilted.Add(mk); }
                else if (_execTilted.Remove(mk)) mk.transform.localRotation = Quaternion.identity;   // (a slot is reused: put it back the frame it ends)
            }

            for (int pi = 0; pi < _enemyMarkers.Count; pi++) { var pm = _enemyMarkers[pi]; if (_held.TryGetValue(pm, out var ph)) UnitParts.Apply(pm, ph.ScriptBeat, ph.ScriptLeft); else UnitParts.Apply(pm, null, false); }   // 2026-12-02: head and legs pieces (also hides them when a slot is reused)

            // Anomalies stay invisible (per AnomalyEngine.RevealAnomaly) until something fails a
            // check stepping onto one — only draw the ones that have actually been revealed.
            _revealedBuf.Clear(); foreach (var an0 in EncounterState.Anomalies) if (an0.Revealed) _revealedBuf.Add(an0);   // 2026-11-24: reused list (was a FindAll every frame)
            var revealedAnomalies = _revealedBuf;
            while (_anomalyMarkers.Count < revealedAnomalies.Count)
                _anomalyMarkers.Add(CreateMarker("Anomaly", _spriteAnomaly != null ? Color.white : new Color(0.7f, 0.2f, 0.9f), TileWorldSize * 0.5f, 4, _root.transform, _spriteAnomaly));
            while (_anomalyMarkers.Count > revealedAnomalies.Count)
            {
                var extra = _anomalyMarkers[_anomalyMarkers.Count - 1];
                _anomalyMarkers.RemoveAt(_anomalyMarkers.Count - 1);
                Destroy(extra.gameObject);
            }
            AnimateFires();
            for (int i = 0; i < revealedAnomalies.Count; i++)
            {
                var an = revealedAnomalies[i];
                _anomalyMarkers[i].transform.position = GridToWorld(an.X, an.Y);
                _anomalyMarkers[i].sortingOrder = SortAt(_anomalyMarkers[i].transform.position.y);
                // Batch 22: each type has its own 6-frame animation (ArtSource/make_anomalies.py),
                // offset per tile so neighbouring anomalies don't pulse in lockstep
                var frames = AnomalyFrames(an.AnomalyType);
                if (frames != null)
                {
                    _anomalyMarkers[i].sprite = frames[(int)(Time.time / (frames.Length > 6 ? 1f / CombatFxView.PxFps : 0.11f) + an.X * 7 + an.Y * 3) % frames.Length];
                    _anomalyMarkers[i].transform.localScale = Vector3.one * TileWorldSize;
                }
                var baseCol = _spriteAnomaly != null || frames != null ? Color.white : new Color(0.7f, 0.2f, 0.9f);
                baseCol.a = revealedAnomalies[i].Searched ? 0.4f : 1f;   // already searched: dimmed
                _anomalyMarkers[i].color = baseCol;
            }

            // Story / legend objectives pulse gold so it's clear where E does something.
            float pulse = 0.6f + 0.4f * Mathf.Sin(Time.time * 4f);
            foreach (var (sr, name) in _landmarkMarkers)
            {
                bool goal = StorySystem.IsObjective(zoneId, name) && !(name == Tier3Annex.Arena && GauntBoss.Shown != null);      // 2026-12-24: the gold square sat under the Elder all fight; you have found him by then
                sr.color = goal ? new Color(1f, 0.8f, 0.2f, pulse) : new Color(0f, 0f, 0f, 0f);   // 2026-11-24 (Yan: yellow dots everywhere marking points of interest): only the current objective shows; the other landmarks draw nothing
                sr.transform.localScale = Vector3.one * TileWorldSize * (goal ? 0.6f : 0.4f);
            }
            UpdateHover(player);

            // Interactive objects (loot/lore) - unlike exits, these can disappear mid-visit once
            // interacted with (InteractionEngine removes them), so sync by count every frame the
            // same way enemies/anomalies do rather than only at Rebuild().
            _lootBuf.Clear(); foreach (var o0 in TerrainMap.InteractiveObjects) if (TerrainMap.GetTile(o0.X, o0.Y).Look?.StartsWith("stash_") != true) _lootBuf.Add(o0);
            var loot = _lootBuf;   // Batch 124: stashes are drawn as props
            while (_lootMarkers.Count < loot.Count)
                _lootMarkers.Add(CreateMarker("Loot", _spriteLoot != null ? Color.white : new Color(0.9f, 0.75f, 0.2f), TileWorldSize * 0.5f, 3, _root.transform, _spriteLoot));
            while (_lootMarkers.Count > loot.Count)
            {
                var extra = _lootMarkers[_lootMarkers.Count - 1];
                _lootMarkers.RemoveAt(_lootMarkers.Count - 1);
                Destroy(extra.gameObject);
            }
            for (int i = 0; i < loot.Count; i++)
            {
                _lootMarkers[i].transform.position = GridToWorld(loot[i].X, loot[i].Y);
                _lootMarkers[i].sortingOrder = SortAt(_lootMarkers[i].transform.position.y);
            }

            // New (Batch 12): dropped items - removed on pickup (PlayerController), so synced by
            // count every frame the same way interactive-object loot already is above.
            var groundItems = TerrainMap.GroundItems;
            while (_groundItemMarkers.Count < groundItems.Count)
                _groundItemMarkers.Add(CreateMarker("GroundItem", _spriteGroundItem != null ? Color.white : new Color(0.6f, 0.45f, 0.25f), TileWorldSize * 0.5f, 3, _root.transform, _spriteGroundItem));
            while (_groundItemMarkers.Count > groundItems.Count)
            {
                var extra = _groundItemMarkers[_groundItemMarkers.Count - 1];
                _groundItemMarkers.RemoveAt(_groundItemMarkers.Count - 1);
                Destroy(extra.gameObject);
            }
            for (int i = 0; i < groundItems.Count; i++)
            {
                _groundItemMarkers[i].transform.position = GridToWorld(groundItems[i].X, groundItems[i].Y);
                _groundItemMarkers[i].sortingOrder = SortAt(_groundItemMarkers[i].transform.position.y) - 1;
            }

            // smoke clouds: a grey haze over each smoked tile
            int smoked = 0;
            foreach (var cell in TerrainMap.Smoke.Keys)
            {
                if (smoked == _smokePool.Count)
                    _smokePool.Add(CreateMarker("Smoke", new Color(0.75f, 0.75f, 0.72f, 0.7f), TileWorldSize, WorldArt.SortTop, _root.transform));   // over everything
                var sr = _smokePool[smoked++];
                sr.gameObject.SetActive(true);
                sr.transform.position = GridToWorld(cell.x, cell.y);
            }
            for (int i = smoked; i < _smokePool.Count; i++) _smokePool[i].gameObject.SetActive(false);

            FrameDebug.Cursor = FrameDebug.On ? MouseWorld() : null;
            using (Perf.Sec("CombatFxView.Tick")) _fx.Tick();
            using (Perf.Sec("BossBeats.Tick")) _beats?.Tick();
            _motion.PruneGone(u => u is Player || (EncounterState.Enemies.Contains(u as Mutant) && !u.IsAlive()));   // (2026-12-10: a body the Weaver strings up stands again: its ragdoll goes)
            _motion.TickRagdolls();
            _fx.ApplyTo(player, _playerMarker);
            if (HudView.PlayerHurt > 0.01f)                                         // you were hit: the body flashes red (HudView.UpdateHurt)
                _playerMarker.color = Color.Lerp(_playerMarker.color, new Color(1f, 0.22f, 0.16f, _playerMarker.color.a), 0.6f * HudView.PlayerHurt);
            for (int i = 0; i < EncounterState.Enemies.Count && i < _enemyMarkers.Count; i++) _fx.ApplyTo(EncounterState.Enemies[i], _enemyMarkers[i]);
            if (Camera.main != null) Camera.main.transform.position += _fx.ShakeOffset;
            UpdateFades(); ShieldView.Tick(_root.transform);

            if (Rt.On) { Reticle(player); return; }   // real-time fork: no move range, no path dots; a crosshair instead
        }

        // Real-time fork: four ticks round the mouse, as far apart as the round can stray at that distance (one spread),
        // so steadying the aim visibly closes them. Red while reloading or empty; the centre dot turns red over a body.
        private readonly List<SpriteRenderer> _reticle = new List<SpriteRenderer>(), _laser = new List<SpriteRenderer>();
        // 2026-11-18: with a grenade in the hand, a ring at the landing tile as big as the blast (frag red, flashbang yellow, smoke grey), a dot in the middle and a thin line from you
        private SpriteRenderer _throwRing, _throwDot, _throwLine; private static Sprite _ringSprite;
        private static Sprite RingSprite()
        {
            if (_ringSprite != null) return _ringSprite;
            const int N = 64; var tex = new Texture2D(N, N) { filterMode = FilterMode.Point }; var clear = new Color(0, 0, 0, 0);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float d = Mathf.Sqrt((x - N / 2f + 0.5f) * (x - N / 2f + 0.5f) + (y - N / 2f + 0.5f) * (y - N / 2f + 0.5f)) / (N / 2f); tex.SetPixel(x, y, d <= 1f && d >= 0.93f ? Color.white : d < 0.93f ? new Color(1, 1, 1, 0.12f) : clear); }
            tex.Apply(); return _ringSprite = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N / 2f, 0, SpriteMeshType.FullRect);   // two world units across: scale = the radius in tiles
        }
        private void ThrowPreview(Player player)
        {
            if (_throwRing == null)
            {
                _throwRing = CreateMarker("ThrowRing", Color.white, 1f, WorldArt.SortTop, _root.transform, RingSprite());
                _throwDot = CreateMarker("ThrowDot", Color.white, 1f / 16f, WorldArt.SortTop, _root.transform, GetWhiteSprite());
                _throwLine = CreateMarker("ThrowLine", Color.white, 1f / 16f, WorldArt.SortTop, _root.transform, GetWhiteSprite());
            }
            var mt = Rt.MouseTile(UnityEngine.InputSystem.Mouse.current);
            bool show = mt.HasValue && player.IsAlive() && player.ArmedThrowable != null && GameData.ConsumableDatabase.All.TryGetValue(player.ArmedThrowable, out _);
            _throwRing.gameObject.SetActive(show); _throwDot.gameObject.SetActive(show); _throwLine.gameObject.SetActive(show);
            if (!show) return;
            var (lx, ly) = Rt.ThrowLanding(player, mt.Value); var def = GameData.ConsumableDatabase.All[player.ArmedThrowable];
            float radius = def.Throwable == "flash" ? Explosions.FlashRadius : def.Throwable == "fire" ? FirePools.Radius : Explosions.ThrowRadius + 0.5f;
            var col = def.Throwable == "fire" ? new Color(1f, 0.55f, 0.1f) : def.Throwable == "frag" ? new Color(1f, 0.3f, 0.2f) : def.Throwable == "flash" ? new Color(1f, 0.9f, 0.3f) : new Color(0.75f, 0.78f, 0.8f);
            var to = new Vector3(lx + 0.5f, -(ly + 0.5f), 0f); var (px, py) = Ballistics.Pos(player); var from = new Vector3(px, -py, 0f);
            _throwRing.transform.position = to; _throwRing.transform.localScale = new Vector3(radius, radius, 1f); _throwRing.color = new Color(col.r, col.g, col.b, 0.8f);
            _throwDot.transform.position = to; _throwDot.transform.localScale = new Vector3(4f / 16f, 4f / 16f, 1f); _throwDot.color = col;
            var d = to - from; float len = Mathf.Sqrt(d.x * d.x + d.y * d.y);
            _throwLine.transform.position = (from + to) * 0.5f; _throwLine.transform.localScale = new Vector3(Mathf.Max(0.01f, len), 1f / 24f, 1f);
            _throwLine.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg); _throwLine.color = new Color(col.r, col.g, col.b, 0.35f);
        }

        private void Reticle(Player player)
        {
            ThrowPreview(player);
            while (_reticle.Count < 6)
                _reticle.Add(CreateMarker("Reticle", Color.white, 1f / 16f, WorldArt.SortTop, _root.transform, GetWhiteSprite()));
            var mt = Rt.MouseTile(UnityEngine.InputSystem.Mouse.current);
            var w = player.EquippedWeapon;
            bool show = mt.HasValue && w != null && player.IsAlive();
            foreach (var r in _reticle) r.gameObject.SetActive(show);
            if (!show) return;
            var (mx, my) = mt.Value;
            var (px, py) = Ballistics.Pos(player);
            float dist = Mathf.Sqrt((mx - px) * (mx - px) + (my - py) * (my - py));
            var aim = Gunplay.AimOf(player);
            float spread = Gunplay.Spread(Gunplay.For(w), aim, Rt.Me.Moving, player.Sneaking);
            spread *= Optics.SpreadMul(w, aim.Steady);                                  // the ticks close the way the rounds do (Optics.cs)
            float gap = Mathf.Clamp(dist * Mathf.Sin(spread * Mathf.Deg2Rad) + 2f / 16f, 2f / 16f, 3f);
            bool dry = aim.ReloadUntil >= 0f || (!CombatRules.IsMelee(w) && w.CurrentMagazine <= 0) || w.IsJammed;
            var col = dry ? new Color(1f, 0.35f, 0.3f, 0.9f) : new Color(1f, 1f, 1f, 0.85f);
            var c = new Vector3(mx, -my, 0f);
            Vector3[] at = { c + new Vector3(gap, 0f, 0f), c + new Vector3(-gap, 0f, 0f), c + new Vector3(0f, gap, 0f), c + new Vector3(0f, -gap, 0f), c };
            Vector3[] size = { new Vector3(3f, 1f, 1f), new Vector3(3f, 1f, 1f), new Vector3(1f, 3f, 1f), new Vector3(1f, 3f, 1f), Vector3.one };
            var over = Rt.UnitUnder(mx, my, Rt.AssistFor(w));                           // (the crosshair goes red on a body, or near enough that a shot would count as aimed at it)
            bool redDot = Optics.OpticOf(w)?.Kind == "dot";                              // a red-dot sight: the centre dot is red and a little bigger
            if (redDot) size[4] = new Vector3(1.6f, 1.6f, 1f);
            for (int i = 0; i < 5; i++)
            {
                _reticle[i].transform.position = at[i];
                _reticle[i].transform.localScale = size[i] * (1f / 16f);
                _reticle[i].color = i == 4 && (over != null || redDot) ? new Color(1f, redDot ? 0.15f : 0.3f, redDot ? 0.1f : 0.25f, 1f) : col;
            }
            // a laser under the barrel: a thin red beam from the muzzle toward the crosshair (20 tiles at most; a wall or a tall cover stops it, Ballistics.Trace at gun height - in TILE space, y down: the world's y is up) and a dot where it ends
            while (_laser.Count < 2) _laser.Add(CreateMarker("LaserBeam", Color.white, 1f / 16f, WorldArt.SortTop, _root.transform, GetWhiteSprite()));
            bool beam = Optics.UnderOf(w) != null && !player.Sneaking && !dry && _playerMarker != null && Held(_playerMarker).Visible;
            foreach (var l in _laser) l.gameObject.SetActive(beam);
            if (beam)
            {
                var m0 = Held(_playerMarker).Muzzle(); float ddx = c.x - m0.x, ddy = c.y - m0.y, dl = Mathf.Sqrt(ddx * ddx + ddy * ddy), len = Mathf.Min(dl, 20f);
                if (dl > 0.05f) { var hit = Ballistics.Trace(player, m0.x, -m0.y, ddx / dl, -ddy / dl, len, 0.8f, System.Array.Empty<ICombatant>()); if (hit.Wall || hit.Cover) len = Mathf.Max(0.1f, hit.Dist); }
                if (len > 0.05f)
                {
                    var dir = new Vector3(ddx / dl, ddy / dl, 0f); var end = m0 + dir * len;
                    _laser[0].transform.position = (m0 + end) * 0.5f; _laser[0].transform.localScale = new Vector3(len, 1f / 20f, 1f);
                    _laser[0].transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg); _laser[0].color = new Color(1f, 0.15f, 0.1f, 0.5f);
                    _laser[1].transform.position = end; _laser[1].transform.localScale = new Vector3(3f / 16f, 3f / 16f, 1f); _laser[1].transform.rotation = Quaternion.identity; _laser[1].color = new Color(1f, 0.25f, 0.2f, 0.95f);
                }
                else foreach (var l in _laser) l.gameObject.SetActive(false);
            }
            // RT batch 3: in bullet time the part under the crosshair lights up (head, torso or legs band of the sprite)
            var box = _reticle[5];
            bool lit = Rt.SlowMo && over != null && Body.Human(over);
            box.gameObject.SetActive(lit);
            if (lit)
            {
                float h = Ballistics.AimHeight(over, my), sc = Ballistics.Crouched(over) ? Ballistics.CrouchScale : 1f;
                float lo = h >= Ballistics.HeadFrom * sc ? Ballistics.HeadFrom * sc : h >= Ballistics.TorsoFrom * sc ? Ballistics.TorsoFrom * sc : 0f;
                float hi = lo >= Ballistics.HeadFrom * sc ? sc : lo >= Ballistics.TorsoFrom * sc ? Ballistics.HeadFrom * sc : Ballistics.TorsoFrom * sc;
                var (ux, uy) = Ballistics.Pos(over);
                float feet = -(uy + Ballistics.FeetBelow), wide = lo >= Ballistics.HeadFrom * sc ? 0.28f : 0.4f;
                box.transform.position = new Vector3(ux, feet + (lo + hi) * 0.5f * Ballistics.BodyTiles, 0f);
                box.transform.localScale = new Vector3(wide, (hi - lo) * Ballistics.BodyTiles, 1f);
                box.color = new Color(1f, 0.9f, 0.4f, 0.35f);
            }
        }

        // Batch 116 (Yan: "a line indicating the path the character is gonna take if you click there, it could be green when in
        // range and turn to red when out of range (not enough MP)"): a dotted line along the route a click on the hovered tile would
        // walk (the same A* and smoothing). In a fight the dots are green while your MP lasts and red past it; exploring they're pale.

        /// <summary>The sun moved (or the weather cleared / clouded over): re-bake the ground off the main thread.</summary>
        private void BakeTick()
        {
            if (_world && _bake == null && WorldArt.BakeKey() != _sunKey) { _sunKey = WorldArt.BakeKey(); _bake = WorldArt.PaintAsync(WorldArt.ComposeGroundBackground); }
            if (_bake != null && _bake.IsCompleted)
            {
                if (_bake.Status == System.Threading.Tasks.TaskStatus.RanToCompletion) { _mapPx = _bake.Result; MarkMapDirty(); }
                else Debug.LogWarning($"[World] shadow re-bake failed: {_bake.Exception?.GetBaseException().Message}");
                _bake = null;
            }
        }

        // 2026-12-25 (Yan: "a little animation for the trees to simulate wind"): upright, right, upright, left; the phase comes from the tile, so neighbours are out of step
        // and a slow ripple crosses the forest. A few times a second, and only trees near the camera. Cosmetic: each machine's own clock.
        private readonly Dictionary<int, Sprite[]> _sway = new Dictionary<int, Sprite[]>();
        private float _swayAt;
        private void SwayTrees()
        {
            var cam = Camera.main;
            if (Time.time < _swayAt || cam == null) return;
            _swayAt = Time.time + 0.1f;
            var c = cam.transform.position;
            foreach (var kv in _sway)
            {
                int x = kv.Key % TerrainMap.Width, y = kv.Key / TerrainMap.Width;
                if (Mathf.Abs(x - c.x) > 40f || Mathf.Abs(y + c.y) > 30f || !_standing.TryGetValue(kv.Key, out var e) || e.sr == null) continue;
                var f = kv.Value[(int)(Time.time / (e.st.Spr.Name[0] == 'p' && e.st.Spr.Name.StartsWith("p_hive_", System.StringComparison.Ordinal) ? 0.12f : 0.55f) + x * 0.31f + y * 0.17f + (x * 7 + y * 13) % 5 * 0.2f) & 3];
                if (e.sr.sprite != f) e.sr.sprite = f;
            }
        }

        private void AnimateFires()
        {
            SwayTrees(); Creep.Tick(Time.time);
            // Batch 68: campfires burn with the Pyre's flame (ArtSource/make_bonfire.py), offset per tile
            int gf = WorldArt.GrowthFrame;   // the growth's walls pulse with the floor (cosmetic, local clock)
            foreach (int k in _grown) if (_standing.TryGetValue(k, out var gw) && gw.sr != null) { var strip = WorldArt.GrownStrip(gw.st.Spr); if (strip != null) gw.sr.sprite = strip[gf]; }
            var bf = BonfireFrames();
            if (bf == null) return;
            bool blender = WorldArt.Skinned && WorldArt.Get(BlenderFire[0]) != null;
            foreach (int k in _fires)
                if (_standing.TryGetValue(k, out var f) && f.sr != null)
                {
                    int n = (int)(Time.time / 0.11f + (k % TerrainMap.Width) * 7 + (k / TerrainMap.Width) * 3) % bf.Length;
                    f.sr.sprite = blender ? WorldArt.SpriteOf(WorldArt.Get(BlenderFire[n])) : bf[n];
                }
        }

        /// <summary>Batch 123: behind the main menu, Bonfire Village by its fire with the menu's fast clock (MenuBackdrop):
        /// the real ground, props, roofs, sky, rain and night, no units, no input.</summary>
        private void TickBackdrop()
        {
            if (!MenuBackdrop.Ready) MenuBackdrop.Prepare();
            if (!_built || _builtZoneId != "menu" || !ReferenceEquals(TerrainMap.Tiles, _builtTiles))
            {
                using (Perf.Sec("TacticalGridView.Rebuild(menu)")) Rebuild();   // 2026-12-20: was the one unmeasured rebuild (a 7.5 s hitch showed only as "Update")
                _built = true; _builtZoneId = "menu"; _lookZone = null;
            }
            if (_root == null) return;
            _root.SetActive(true);
            if (_playerMarker != null) _playerMarker.gameObject.SetActive(false);
            MenuBackdrop.Advance(Time.unscaledDeltaTime);
            BakeTick();
            AnimateFires();
            var real = Atmosphere.Look();
            var look = _lookZone != "menu" ? real : Atmosphere.Ease(_look, real, 1f - Mathf.Exp(-Time.unscaledDeltaTime / Atmosphere.FadeSeconds));
            _look = look; _lookZone = "menu";
            _atmo?.Tick(null, look);
            ColorGrade.Apply(look);
            if (look.Rain > 0.75f) Sfx.Ambient("amb_storm"); else if (look.Rain > 0f) Sfx.Ambient("amb_rain"); else Sfx.Ambient(Sfx.AmbientFor(MenuBackdrop.Region));
            var cam = Camera.main;
            if (cam == null) return;
            // a slow drift, the fire right of centre (the menu column covers the left third), the huts above it
            float t = Time.unscaledTime;
            var c = GridToWorld(MenuBackdrop.FireX - 4, MenuBackdrop.FireY - 3);
            cam.transform.position = new Vector3(c.x + 2f * Mathf.Sin(t * 0.031f), c.y + 1.2f * Mathf.Sin(t * 0.023f + 1f), -10f);
            cam.orthographicSize = 9f;
        }

        private void Rebuild() { var e = RebuildSteps(); while (e.MoveNext()) { } }   // all at once (the menu backdrop)

        // 2026-12-22 (Unity check: the map load was one 3-7 s frame, standing props 1-2.6 s, roofs up to 2.3 s, ground up to 1.8 s): the game drives this a slice per frame behind the loading veil
        // (UpdateView), the ground paint stays one step. The world stands still while it runs (PlayerController.RealTime returns on Loading), so nothing can hurt a player on a half-built map.
        private System.Collections.IEnumerator RebuildSteps()
        {
            LoadSpritesOnce();
            SetupCamera(); // grid size is per-zone now (TerrainMap.Width/Height), reframe each time

            if (_root != null) Destroy(_root);
            _bcn = null; _lampR = null;
            _root = new GameObject("TacticalGridRoot");
            _root.transform.SetParent(transform, false);
            _smokePool.Clear();
            _speakerMark = null; _playerAlert = null; _alertMarks.Clear(); _standing.Clear(); _fadeRows = 3; _sway.Clear(); _fires.Clear(); _grown.Clear(); _faded.Clear(); Creep.Clear();
            Vision.Reset(); _lastFoot.Clear(); _shadows.Clear();
            _atmo = new AtmosphereView(_root.transform);
            _enemyMarkers.Clear();
            _held.Clear(); _away.Clear();
            // everything below hung off the old root: Destroy(_root) just killed it, so drop the stale handles (a destroyed SpriteRenderer throws MissingReferenceException every frame, 2026-12-10 Taken tunnels exit)
            _reticle.Clear(); _laser.Clear(); _throwRing = _throwDot = _throwLine = null;
            _groundShadows.Clear(); _friendMarkers.Clear(); _ghosts.Clear(); _fadeNow.Clear(); _fallTilted.Clear();
            _lifeLast.Clear(); _lifeTilt.Clear(); _lifeSpd.Clear(); _lifeTilted.Clear();
            _reader = null; _glove = null; _still.Clear(); _posed.Clear(); _execTilted.Clear(); _slides.Clear();   // the door-reader props (the Taken door) were never reset: the likeliest MissingReference after a zone change
            _anomalyMarkers.Clear();
            _lootMarkers.Clear();
            _groundItemMarkers.Clear();
            _landmarkMarkers.Clear();
            _exitCount = TerrainMap.Exits.Count;
            _builtTiles = TerrainMap.Tiles;

            _world = WorldArt.Ready;
            var oldBake = _bake; _bake = null;                    // an unfinished re-bake belongs to the old map: let it finish before Begin() replaces the state it reads (a TileAt IndexOutOfRange in the Unity check)
            while (oldBake != null && !oldBake.IsCompleted) yield return null;
            string mapId = TerrainMap.ZoneId ?? MacroState.Current.CurrentZoneId;
            if (_world) while (WorldArt.LoadSkinStep(mapId)) yield return null;   // the Blender pictures, a step a frame behind the veil
            using (Perf.Sec("Rebuild.ground"))
            { if (_world) { WorldArt.Begin(mapId); _sunKey = WorldArt.BakeKey(); }
              else _mapPx = TerrainArt.Compose(mapId); }
            if (_world)   // 2026-12-22: the ground paints on the thread pool, all cores, while the veil keeps drawing. The paint calls no Unity API (grown walls and opened furniture only keep pixels, WorldArt.GrownStrip / SpriteOf make the sprites on the main thread)
            {
                var paint = WorldArt.PaintAsync(WorldArt.ComposeGround);
                while (!paint.IsCompleted) yield return null;
                _mapPx = paint.Result;   // a thrown paint rethrows here: RebuildSteps' driver logs it and retries (3 times at most)
            }
            TerrainMap.DirtyTiles.Clear();
            if (_bandTex != null) for (int i = 0; i < _bandTex.Length; i++) { if (_bandTex[i] != null) Destroy(_bandTex[i]); if (_bandSprite[i] != null) Destroy(_bandSprite[i]); }
            _mapW = TerrainMap.Width * TerrainArt.Px; int mapH = TerrainMap.Height * TerrainArt.Px; _bandH = mapH / MapBands;
            foreach (var t in _bandNormal) Destroy(t); _bandNormal.Clear();
            Color32[] normals = null;   // the Blender skin's floors answer the lamp too; painted off the main thread like the ground
            if (_world && WorldArt.SkinOn && !WorldArt.ProbeNoFloorNormals) { var np = WorldArt.PaintAsync(WorldArt.ComposeGroundNormals); while (!np.IsCompleted) yield return null; normals = np.Result; }
            _bandTex = new Texture2D[MapBands]; _bandSprite = new Sprite[MapBands]; _bandDirty = new bool[MapBands]; _bandNext = 0;
            var mapGo = new GameObject("Map");
            mapGo.transform.SetParent(_root.transform, false);
            for (int i = 0; i < MapBands; i++)
            {
                _bandTex[i] = new Texture2D(_mapW, _bandH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                _bandTex[i].SetPixelData(_mapPx, 0, i * _bandH * _mapW); _bandTex[i].Apply(false, false);   // the first draw uploads every band at once, as before
                var bandGo = new GameObject("MapBand" + i); bandGo.transform.SetParent(mapGo.transform, false);
                // pivot top-left; band i holds texture rows [i * h, (i + 1) * h), so its top edge is (H - (i + 1) * h) px below the map's top: grid (x,y) still lands exactly where GridToWorld puts it
                float ppu = TerrainArt.Px / TileWorldSize; bandGo.transform.localPosition = new Vector3(0f, -(mapH - (i + 1) * _bandH) / ppu, 0f);
                var bsr = bandGo.AddComponent<SpriteRenderer>(); var rect = new Rect(0, 0, _mapW, _bandH); var corner = new Vector2(0f, 1f);
                if (normals == null) _bandSprite[i] = Sprite.Create(_bandTex[i], rect, corner, ppu, 0, SpriteMeshType.FullRect);
                else { var nt = new Texture2D(_mapW, _bandH, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; nt.SetPixelData(normals, 0, i * _bandH * _mapW); nt.Apply(false, true); _bandNormal.Add(nt);
                    _bandSprite[i] = Sprite.Create(_bandTex[i], rect, corner, ppu, 0, SpriteMeshType.FullRect, Vector4.zero, false, new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = nt } }); }
                bsr.sprite = _bandSprite[i]; bsr.sortingOrder = 0; bsr.sortingLayerName = "Ground";   // own sorting layer: the 2D shadow casters shadow only this one (Light2DRig.ResetCaster), so a prop never shadows its own sprite
            }
            if (_world)
            {
                _standingRoot = new GameObject("Standing").transform;
                _standingRoot.SetParent(_root.transform, false);
                yield return null;
                for (int y = 0; y < TerrainMap.Height;)
                {
                    using (Perf.Sec("Rebuild.standing"))
                    {
                        float t0 = Time.realtimeSinceStartup;
                        while (y < TerrainMap.Height && Time.realtimeSinceStartup - t0 < 0.03f) { for (int x = 0; x < TerrainMap.Width; x++) PlaceStanding(x, y); y++; }
                    }
                    yield return null;
                }
                var rf = RoofView.FindSteps(); float tr = Time.realtimeSinceStartup;
                while (true)
                {
                    bool more; using (Perf.Sec("Rebuild.roofs")) more = rf.MoveNext();
                    if (!more) break;
                    if (Time.realtimeSinceStartup - tr > 0.03f) { yield return null; tr = Time.realtimeSinceStartup; }
                }
                StandingStamp++;   // the sun shadows leave out what is under a roof: built again now that the roofs are known
                _roofs = new RoofView(_root.transform, false);
                var rb = _roofs.Build();
                while (true) { bool more; using (Perf.Sec("Rebuild.roofs")) more = rb.MoveNext(); if (!more) break; yield return null; }
            }
            else _roofs = null;
            while (Lighting2D.BuildShadows != null && Lighting2D.BuildShadows()) yield return null;           // the shadow casters round you, before the veil lifts
            bool kingHere = false; if (TestingGround.NewMoves) foreach (var lm in TerrainMap.Landmarks) if (lm.Name == Tier2Jobs.King) kingHere = true;
            if (kingHere) while (!DuelBody.Warm(DuelPose.King, 30f)) yield return null;                       // the bosses' own maps: their pictures and sounds are made here, not at the first swing
            if (TestingGround.NewMoves && mapId == CathedralJob.Zone) while (!DuelBody.Warm(DuelPose.Verger, 30f)) yield return null;
            if (TestingGround.NewMoves && mapId == Boss.VisorLab) while (!DuelBody.Warm(DuelPose.Visor, 30f)) yield return null;
            foreach (string fx in CombatFxView.BlastFx) { using (Perf.Sec("FxWarm")) CombatFxView.Strip("Sprites/Fx/px_" + fx, 0, CombatFxView.PxHalf, new Vector2(0.5f, 0.5f)); yield return null; }      // a grenade's pictures (15,000 px wide) and sounds, not at the first bang (35-45 ms)
            using (Perf.Sec("FxWarm")) { Sfx.Preload("explosion"); Sfx.Preload("smoke"); }
            HideStrayTexts();

            // Exits are fixed for the duration of this visit (recomputed only on zone entry / a
            // successful Search Area), so they're drawn once here rather than synced per-frame.
            foreach (var exit in TerrainMap.Exits)
            {
                var marker = CreateMarker($"Exit_{exit.TargetZoneId}", _spriteExit != null ? Color.white : new Color(0.2f, 0.9f, 0.3f), TileWorldSize * 0.85f, 2, _root.transform, _spriteExit);
                marker.transform.position = GridToWorld(exit.X, exit.Y);
                marker.sortingOrder = SortAt(marker.transform.position.y) - 1;
            }

            // New (Batch 7): named landmarks - also fixed for the visit (never removed, unlike
            // loot), so drawn once here alongside exits rather than synced per-frame. No dedicated
            // sprite yet - falls back to a small white marker, same convention as every other
            // Resources.Load miss in this file.
            foreach (var landmark in TerrainMap.Landmarks)
            {
                var marker = CreateMarker($"Landmark_{landmark.Name}", new Color(0.85f, 0.85f, 0.6f), TileWorldSize * 0.4f, 1, _root.transform, null);
                marker.transform.position = GridToWorld(landmark.X, landmark.Y);
                marker.sortingOrder = SortAt(marker.transform.position.y) - 1;
                _landmarkMarkers.Add((marker, landmark.Name));
            }

            _playerMarker = CreateMarker("Player", new Color(0.2f, 0.6f, 1f), TileWorldSize * 0.7f, 5, _root.transform, _spriteBeing);
            _playerMarker.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            _fx = new CombatFxView(_root.transform, MarkerOf, Held); _beats = new BossBeatsView(_root.transform, MarkerOf);
            _motion = new UnitMotionView(_root.transform, _fx);
            _fx.IsMoving = _motion.IsMoving;
            _fx.OnWound = _motion.Bleed;
            _fx.BodySpot = BodySpot;
            _fx.OnKill = (u, dx, dy, gib) =>
            {
                var m = MarkerOf(u);
                (Sprite sprite, Vector3 pos, float deg, bool flipY)? embedded = null;
                if (Execution.EmbedOf(u, out var striker) && MarkerOf(striker) is SpriteRenderer sm && _held.TryGetValue(sm, out var sh) && sh.GunRenderer != null && sh.GunRenderer.sprite != null)
                    embedded = (sh.GunRenderer.sprite, sh.GunRenderer.transform.position, sh.GunRenderer.transform.eulerAngles.z, sh.GunRenderer.flipY);   // the weapon in the executor's hands at the blow stays in the victim
                (Vector3 off, float rot)? headFrom = null;                  // 2026-12-02: a head that already flew as a cut-out limb carries on as the ragdoll's head (UnitMotionView.Kill gib 3)
                if (gib == 3 && m != null && _held.TryGetValue(m, out var hk) && hk.ScriptBeat is ExecPose.Beat sb && sb.Limbs != null && sb.Lm != null)
                    for (int li = 0; li < sb.Limbs.L.Length; li++) if (sb.Limbs.L[li].Id == "head")
                    {
                        var l = sb.Limbs.L[li]; float sd = hk.ScriptLeft ? -1f : 1f, ldx = sb.Lm[li * 3], ldy = sb.Lm[li * 3 + 1], lr = sb.Lm[li * 3 + 2];
                        float vx = l.X + l.W * 0.5f - l.Px, vy = l.Y + l.H * 0.5f - l.Py, a = -sd * lr * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                        float cx = l.Px + sd * ldx + vx * cs - vy * sn, cy = l.Py + ldy + vx * sn + vy * cs;      // where its centre is now (cell px, y down)
                        headFrom = (new Vector3((cx - (l.X + l.W * 0.5f)) / 16f, -(cy - (l.Y + l.H * 0.5f)) / 16f, 0f), sd * lr);
                    }
                _motion.Kill(u, m != null && m.sprite != null && Execution.Counterpart(u) != null && m.sprite.rect.width == m.sprite.rect.height ? m.sprite : UnitSprites.For(u), m != null && _held.TryGetValue(m, out var h) ? h : null, GridToWorld(u.X, u.Y) + StandOffset(u), dx, dy, gib, false, embedded, headFrom);   // 2026-12-02: a victim of an execution falls from the pose he is in (kneeling, clutching), not from a standing sprite
            };
        }

        /// <summary>Batch 114 (free movement, look): nobody stands on the exact middle of a tile. The player stands where you
        /// clicked; everyone else has a fixed spot of their own, up to a third of a tile off. Rules still use the tile.</summary>
        public static Vector3 StandOffset(ICombatant u)
        {
            if (u is Player && !Rt.On) return PlayerController.StandAt;
            var (ox, oy) = Rt.Offset(u);                                   // real-time fork: where the body really is (tile space, y down)
            if (!(u is Player up)) return new Vector3(ox, -oy, 0f);
            var pose = Rt.PoseOf(up);                                          // RT 7z: the dive's arc; a crouch keeps the feet on the ground
            float feet = 7f / 16f * (1f - pose.SquashY) * Mathf.Cos(pose.Tilt * Mathf.Deg2Rad);
            return new Vector3(ox, -oy + Rt.Of(up).VaultLift + pose.Lift - feet, 0f);   // vaulting: up and over
        }

        /// <summary>Batch 24: positions (walking), art (walk frames) and death (ragdoll) for one unit.
        /// Returns whether it is drawn standing - a unit whose killing blow hasn't played yet still is.</summary>
        /// <summary>Batch 128: where a unit points its gun and looks - you: the mouse (the speaker while one talks to you); a
        /// human enemy: you once it's fighting you, else the way it faces (its last step, or where it turned to look). It decides
        /// the back sprite (UnitSprites.Away) and the held gun together, so the gun always points where the body faces.</summary>
        private Vector3? AimPoint(ICombatant u, SpriteRenderer m)
        {
            if (GrinderBody.Held && u is Player gp && GrinderGrind.HoldsNow(gp, out _)) { var gm = GrinderBody.Head; return new Vector3(gm.x, -gm.y, 0f); }          // 2027-01-01: his blade is against the mouth, wherever the mouse is
            var at = AimRaw(u, m); if (!at.HasValue || !SuitPose.On || !_held.TryGetValue(m, out var h)) return at;
            float dx = at.Value.x - m.transform.position.x, dy = at.Value.y - m.transform.position.y, want = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg; bool busy = h.Act != Rt.Act.None && !float.IsNaN(h.ActDeg);
            if (h.TurnFrame != Time.frameCount) { bool first = h.TurnFrame < 0; h.TurnFrame = Time.frameCount; h.Turning = !first && (busy || h.Turning && Mathf.Abs(Mathf.DeltaAngle(h.TurnDeg, want)) > 1f); h.TurnDeg = h.Turning ? h.TurnDeg + Mathf.Clamp(Mathf.DeltaAngle(h.TurnDeg, want), -1100f * Time.deltaTime, 1100f * Time.deltaTime) : want; }
            if (!h.Turning && !busy) return at; float r = Mathf.Max(1f, Mathf.Sqrt(dx * dx + dy * dy)); return m.transform.position + new Vector3(r * Mathf.Cos(h.TurnDeg * Mathf.Deg2Rad), r * Mathf.Sin(h.TurnDeg * Mathf.Deg2Rad), 0f);      // he turns to it and back over a few frames, no snap
        }
        private Vector3? AimRaw(ICombatant u, SpriteRenderer m)
        {
            if (_held.TryGetValue(m, out var ah) && ah.Act != Rt.Act.None && !float.IsNaN(ah.ActDeg)) return m.transform.position + new Vector3(3f * Mathf.Cos(ah.ActDeg * Mathf.Deg2Rad), 3f * Mathf.Sin(ah.ActDeg * Mathf.Deg2Rad), 0f);      // busy with something over there: he faces it, not the mouse
            { if (Execution.FacingFixed(u, out var fdx, out var fdy)) return m.transform.position + new Vector3(fdx * TileWorldSize, -fdy * TileWorldSize, 0f); var other = Execution.Counterpart(u); var om = other != null ? MarkerOf(other) : null; if (om != null) return om.transform.position; }   // 2026-12-02: in an execution the two face EACH OTHER (not the mouse, not the nearest player)
            if (Cine.FaceOf(u) is (float cfx, float cfy)) return new Vector3(cfx, -cfy, 0f);       // 2026-12-07: a scene's actor looks where the scene says (back to the camera at the reader)
            if (u is Player fp && fp != Player.Current)                       // a friend: their own crosshair (their Input packets / the snapshot)
                return Rt.Of(fp).AimAt is (float, float) a ? new Vector3(a.Item1, -a.Item2, 0f) : (Vector3?)null;
            if (u is Player)
            {
                var sp = ChoiceUI.Speaker; var sm = sp != null && sp != u ? MarkerOf(sp) : null;
                return sm != null ? sm.transform.position : MouseWorld();
            }
            if (u is HumanEnemy h)
            {
                if (h.IsAggroed && (h.Morale != "Surrendered" || SuitPose.On))      // (hands up, he keeps his eyes on you)
                {
                    Player best = null; int bd = int.MaxValue;                            // it aims at the NEAREST player (co-op: not always the one on this screen)
                    foreach (var q in Player.All) { if (!q.IsAlive()) continue; int d = (q.X - h.X) * (q.X - h.X) + (q.Y - h.Y) * (q.Y - h.Y); if (d < bd) { bd = d; best = q; } }
                    var tm = best != null ? (best == Player.Current ? _playerMarker : MarkerOf(best)) : _playerMarker; if (tm != null) return tm.transform.position;
                }
                return m.transform.position + new Vector3(h.Facing.x, -h.Facing.y, 0f);
            }
            return null;
        }
        private readonly Dictionary<SpriteRenderer, bool> _away = new Dictionary<SpriteRenderer, bool>();
        private bool Away(SpriteRenderer m) => _away.TryGetValue(m, out var b) && b;

        /// <summary>RT 7z: a player's body turned, squashed and lifted by the moment (Rt.PoseOf: the dive's crouch, arc, landing and
        /// get-up; down = on their side; else leaning into a swing). While posed, the shadow stays on the ground under them and
        /// shrinks with the height (a ground-level copy, since the body's own child shadow turns and lifts with it).</summary>
        private void PoseBody(SpriteRenderer marker, Player p, bool down)
        {
            var pose = Rt.PoseOf(p);
            float tilt = down ? (UnitSprites.Pose(p, "lying", false) != null ? 0f : 90f) : pose.Active ? pose.Tilt : Held(marker).Lean + (_lifeTilted.Contains(marker) && _lifeTilt.TryGetValue(marker, out var lt0) ? lt0 : 0f);   // (2026-11-23: UnitLife's lean from the frame before - this line used to overwrite it with 0 for the player) Poses: the lying frame instead of turning the body
            marker.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            if (!down && pose.Active) marker.transform.localScale = new Vector3(marker.transform.localScale.x * pose.SquashX, marker.transform.localScale.y * pose.SquashY, 1f);
            float hop = SuitPose.On && !down && !pose.Active ? Rt.Of(p).VaultLift : 0f; bool flying = !down && pose.Active || hop > 0.02f;   // 2026-12-16 (Yan: the shadow "flips with him when he jumps"): the whole dive (crouch, roll, landing) uses the ground copy, not only the airborne part - the child shadow turned with the rolling body
            if (_shadows.TryGetValue(marker, out var own) && own != null) own.enabled = !flying;
            if (!_groundShadows.TryGetValue(marker, out var g) || g == null)
            {
                if (own == null) return;
                g = new GameObject("GroundShadow").AddComponent<SpriteRenderer>();
                g.transform.SetParent(_root.transform, false);
                g.sprite = own.sprite; g.color = own.color;
                _groundShadows[marker] = g;
            }
            g.enabled = flying;
            if (!flying) return;
            var c = marker.transform.position;
            g.transform.position = new Vector3(c.x, c.y - pose.Lift - hop - 7f / TerrainArt.Px * Mathf.Abs(Mathf.Cos(pose.Tilt * Mathf.Deg2Rad)), 0f);   // (Abs: upside down mid-roll it stays under him, not above)
            g.transform.localScale = new Vector3(pose.Shadow, pose.Shadow, 1f) * (1f - 0.6f * hop);
            g.sortingOrder = SortAt(c.y - pose.Lift - hop) - 1;
        }
        private readonly Dictionary<SpriteRenderer, SpriteRenderer> _groundShadows = new Dictionary<SpriteRenderer, SpriteRenderer>();

        /// <summary>Co-op: every other player gets a body, their gun pointed at their own crosshair. (Before RT 7z only you were drawn.)</summary>
        private void DrawFriends()
        {
            foreach (var p in Player.All)
            {
                if (p == Player.Current) continue;
                if (!_friendMarkers.TryGetValue(p, out var m) || m == null)
                {
                    m = CreateMarker("Friend", new Color(0.3f, 0.85f, 1f), TileWorldSize * 0.7f, 5, _root.transform, _spriteBeing);
                    m.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
                    _friendMarkers[p] = m;
                }
                bool up = DrawUnit(p, m, new Color(0.3f, 0.85f, 1f));
                bool down = Body.Down(p);
                PoseBody(m, p, down);
                Held(m).Unit = p; SuitAct.Drive(Held(m), p, down); Held(m).MeleeCharge = Melee.ChargeOf(p);                                          // 2026-12-02: a friend's executions and swings pose too
                Held(m).Show(Execution.ShownWeapon(p, p.EquippedWeapon), p.EquippedArmor, m.transform.position, AimPoint(p, m), up && !down, Away(m), p.Gunslinging ? p.OffhandWeapon : null);
                UnitParts.Apply(m, Held(m).ScriptBeat, Held(m).ScriptLeft);
                EelGrip(Held(m), p);
            }
            foreach (var gone in System.Linq.Enumerable.ToList(System.Linq.Enumerable.Where(_friendMarkers.Keys, k => !Player.All.Contains(k))))
            {
                var m = _friendMarkers[gone]; _friendMarkers.Remove(gone);
                if (m == null) continue;
                _held.Remove(m);
                if (_groundShadows.TryGetValue(m, out var g) && g != null) Destroy(g.gameObject);
                _groundShadows.Remove(m);
                if (_xray.TryGetValue(m, out var xr) && xr != null) Destroy(xr.gameObject);
                _xray.Remove(m);
                Destroy(m.gameObject);
            }
        }
        private readonly List<Anomaly> _revealedBuf = new List<Anomaly>();
        private readonly List<InteractiveObjectInstance> _lootBuf = new List<InteractiveObjectInstance>();
        private readonly Dictionary<SpriteRenderer, float> _lifeTilt = new Dictionary<SpriteRenderer, float>();
        private readonly Dictionary<SpriteRenderer, float> _lifeSpd = new Dictionary<SpriteRenderer, float>();
        private readonly Dictionary<Player, SpriteRenderer> _friendMarkers = new Dictionary<Player, SpriteRenderer>();

        /// <summary>Boss 3: while he holds the eel's jaws his gloves are on the two jaw tips (no weapon in sight).</summary>
        private static void EelGrip(HeldWeaponView h, Player p)
        {
        }

        // ---- Poses (Yan: "keep all of them, wire them into the game"): the body's frame when no swing asks for one ----
        readonly Dictionary<SpriteRenderer, (Vector3 pos, float since)> _still = new Dictionary<SpriteRenderer, (Vector3, float)>();
        readonly Dictionary<SpriteRenderer, Vector3> _slumpBase = new Dictionary<SpriteRenderer, Vector3>();
        readonly Dictionary<SpriteRenderer, (string pose, float at)> _posed = new Dictionary<SpriteRenderer, (string, float)>();
        const float SitAfter = 20f, NpcSitAfter = 25f, HalfFrame = 0.12f;

        /// <summary>Downed: lying. Sneaking: crouched on the move, kneeling when still. Aiming with cover right beside you (between
        /// you and where you aim): leaning out of it to that side. Out of a fight and still for a while - you, or a calm NPC -
        /// sitting down, legs out to the side you face.</summary>
        string StancePose(ICombatant u, SpriteRenderer marker, bool walking)
        {
            float now = Time.time; var pos = marker.transform.position;
            if (!_still.TryGetValue(marker, out var st) || Mathf.Abs(st.pos.x - pos.x) + Mathf.Abs(st.pos.y - pos.y) > 0.02f || u is Player up && Rt.On && Rt.Of(up).UsingId != null) _still[marker] = st = (pos, now);
            float still = now - st.since;
            if (u is Player p)
            {
                if (Body.Down(p)) return _held.TryGetValue(marker, out var fh) && fh.SuitOn && !fh.WasDown ? null : "lying";      // new moves: he falls first (SuitAct)
                if (p.Sneaking) return walking || still < 0.3f ? "crouch" : "kneel";
                var aim = AimPoint(p, marker);
                if (Rt.On && Rt.Of(p).Aiming && aim.HasValue && Lean(p, aim.Value.x - pos.x, aim.Value.y - pos.y) is string lean) return lean;
                if (!EncounterState.InCombat && still > SitAfter && (!Rt.On || Rt.Of(p).UsingId == null)) return aim.HasValue && aim.Value.x < pos.x ? "sit_l" : "sit_r";
                return null;
            }
            if (u is HumanEnemy h && h.IsAlive())
            {
                if (Boss.Heaving(h)) return "kneel";                                   // 2026-12-11: a boss in his breather sinks to a knee (the weapon already hangs: the opening pose); DrawUnit adds the heave
                var aim = AimPoint(h, marker);
                if (h.IsAggroed && EncounterState.InCombat && aim.HasValue && Lean(h, aim.Value.x - pos.x, aim.Value.y - pos.y) is string lean) return lean;
                if (!h.IsAggroed && still > NpcSitAfter && h.Morale != "Surrendered" && !Tier2Story.Holds(h)) return h.Facing.x < 0 ? "sit_l" : "sit_r";   // (the squad that holds you in "Taken" stands guard)
            }
            return null;
        }

        /// <summary>Cover on the tile beside you toward where you aim (side to side, or up and down the screen): lean out of it to the
        /// side you aim at.</summary>
        static string Lean(ICombatant u, float dx, float dy)
        {
            int sx = Mathf.Abs(dx) > 0.3f ? (dx > 0 ? 1 : -1) : 0, sy = Mathf.Abs(dy) > 0.3f ? (dy > 0 ? -1 : 1) : 0;   // screen y up = map y down
            bool Cover(int x, int y) { var t = TerrainMap.GetTile(x, y).Type; return t == TileType.HardCover || t == TileType.ScatterCover || t == TileType.Solid; }
            bool covered = (sx != 0 && Cover(u.X + sx, u.Y)) || (sy != 0 && Cover(u.X, u.Y + sy));
            if (!covered) return null;
            return dx < 0 ? "lean_l" : "lean_r";
        }

        /// <summary>The in-between frame for an instant on the way into a pose that has one.</summary>
        string Entering(SpriteRenderer marker, string pose)
        {
            float now = Time.time;
            if (!_posed.TryGetValue(marker, out var was) || was.pose != pose) _posed[marker] = was = (pose, now);
            if (pose == null || now - was.at >= HalfFrame) return pose;
            string half = pose == "crouch" ? "crouch_h" : pose == "kneel" ? "kneel_h" : pose.StartsWith("sit_") ? "sit_h_" + pose.Substring(4)
                : pose.StartsWith("lean_") && !pose.StartsWith("lean_h") ? "lean_h_" + pose.Substring(5) : null;
            return half ?? pose;
        }

        private bool DrawUnit(ICombatant u, SpriteRenderer marker, Color fallback)
        {
            bool known = _motion.Known(u);
            var logical = GridToWorld(u.X, u.Y) + StandOffset(u);
            marker.transform.position = _motion.Place(u, logical) + BossArt.Lunge(u);      // (the Verger's beast leans into each blow)
            float hop = 0f; if (SuitPose.On && u.IsAlive()) { if (u is Player vp) hop = Rt.Of(vp).VaultLift; else if (_held.TryGetValue(marker, out var ch) && ch.Act == Rt.Act.Climb) { hop = ch.Lift; marker.transform.position += new Vector3(0f, hop, 0f); } }      // over low cover
            float gl = Emplacement.LiftOf(u); if (gl > 0f) marker.transform.position += new Vector3(0f, gl, 0f);   // up on the Barrier's watchtower
            float air = Boss.AirOf(u); if (air > 0f) marker.transform.position += new Vector3(0f, air, 0f);          // 2026-11-23: the Visor's ice-pick and execution leap and fall on you
            if (u.IsAlive() && _held.TryGetValue(marker, out var dh) && dh.DuelBodySprite != null) marker.transform.position += dh.DuelOff;      // 2026-12-25: a duel boss steps into his blows (DuelPose); his shadow goes with him
            else if (Boss.Heaving(u)) { float hv0 = Time.time * 2.2f, heave = Mathf.Pow(Mathf.Abs(Mathf.Sin(hv0 * Mathf.PI)), 3f); marker.transform.position += new Vector3(0.012f * Mathf.Sin(Time.time * 31f) * heave, -0.07f + 0.05f * heave, 0f); }   // 2026-12-11: he slumps and heaves, a deep breath about every 0.45 s of rhythm (code-drawn, no art), a shudder at the top of each
            float leap = MotherHollow.LiftOf(u); if (leap > 0f) { marker.transform.position += new Vector3(0f, leap, 0f); hop = leap; }      // the Pallid Elder's leap: sorted and shadowed where he stands below
            bool held = false;
            var group = marker.GetComponent<UnityEngine.Rendering.SortingGroup>();
            bool carried = false;
            if (group != null) group.sortingOrder = held || carried || gl > 0f ? 31990 : SortAt(marker.transform.position.y - hop) + (hop > 0.02f ? TerrainArt.Px : 0) + (BossArt.Drawn(u) ? 3 * TerrainArt.Px : 0);   // a giant boss draws over rocks and clutter up to 3 tiles in front of its feet (Yan: small rocks hid the big ones)
            bool up = u.IsAlive() || _fx.DeathPending(u);
            if (!up && group != null) group.sortingOrder -= 24;   // 2026-12-08 (Yan's screenshot: a dead mutant drew over the player standing on it): a corpse lies under the living, whatever its row
            ApplyUnitArt(marker, u, up, fallback);
            if (up && LiveMutants.Settle(u, out float lsx, out float lsy, out float lst)) { marker.transform.position += new Vector3(lsx * TileWorldSize, -lsy * TileWorldSize, 0f); marker.transform.localRotation = Quaternion.Euler(0f, 0f, lst); }   // the new models: the foot on the ground stays there
            if (u is Player tp && Emplacement.Elevated(tp) && Emplacement.GunOf(tp) != Emplacement.GunOf(Player.Current)) marker.color = new Color(1f, 1f, 1f, 0f);   // inside the solid tower cabin: only the one up on it sees him
            if (held) marker.transform.rotation = Quaternion.Euler(0f, 0f, 80f);   // lying in the jaws, held between the teeth (not standing up over the head)   // Boss 3: pulled under the water in the tail's grip
            var aim = AimPoint(u, marker);
            if (aim.HasValue) _away[marker] = UnitSprites.Away(marker.transform.position, aim.Value);   // no mouse: keep the last
            bool away = up && Away(marker);
            if (away && UnitSprites.Back(u) is Sprite backArt) marker.sprite = backArt;
            // standing in a cast shadow (a wall's, a tree's) dims the body; faction colours stay readable
            var foot = marker.transform.position;
            if (_world && up && WorldArt.InShade(Mathf.RoundToInt(foot.x * TerrainArt.Px), Mathf.RoundToInt(-foot.y * TerrainArt.Px + 6f)))
                marker.color *= new Color(0.64f, 0.62f, 0.68f, 1f);
            if (!up && !_motion.Ragdolled(u))                     // died without a blow to wait for (bleeding, an anomaly), or already dead on arrival
            {
                var (hx, hy) = _fx.LastHitDir(u);
                _motion.Kill(u, UnitSprites.For(u), known && _held.TryGetValue(marker, out var h) ? h : null, logical, hx, hy, 0, !known);
            }
            bool down = _motion.Ragdolled(u);
            UnitShadow(marker, !down, u);
            LiveGaunt.Show(u, marker, TileWorldSize, up && !u.IsAlive()); LiveMaw.Show(u, marker, TileWorldSize, up && !u.IsAlive()); LiveProwler.Show(u, marker, TileWorldSize, up && !u.IsAlive()); LiveElder.Show(u, marker, TileWorldSize, up && !u.IsAlive()); LivePallidElder.Show(u, marker, TileWorldSize); LiveOrderly.Show(u, marker, TileWorldSize); LiveSpecimen.Show(u, marker); LiveGrowths.Show(u, marker); LiveWeaver.Show(u, marker);          // the Gaunt that is posed, not played (it hides the picture while it stands in for it)
            if (down) { _motion.SyncStains(u, marker, false); marker.color = new Color(0f, 0f, 0f, 0f); return false; }
            int wf = up ? _motion.WalkFrame(u) : -1;
            if (wf >= 0 && UnitSprites.Walk(u, wf, away) is Sprite ws) marker.sprite = ws;
            string bodyPose = _held.TryGetValue(marker, out var hv) ? hv.BodyPose : null; if (hv != null) hv.WalkLeg = wf + 1;
            bool moving = _motion.IsMoving(u); if (bodyPose == null && up) bodyPose = StancePose(u, marker, moving);
            bodyPose = Entering(marker, bodyPose);
            if (hv != null) hv.BodyDrop = bodyPose != null && (bodyPose.StartsWith("crouch") || bodyPose.StartsWith("kneel") || bodyPose.StartsWith("sit") || bodyPose.StartsWith("stagger")) ? 1f : 0f;
            bool posedArt = false;
            if (up && UnitSprites.Pose(u, bodyPose, away) is Sprite ps) { marker.sprite = ps; posedArt = true; }   // Melee 3 / Poses: the body's frame
            bool duel = up && hv != null && hv.DuelBodySprite != null && (!(hv.SuitOn && bodyPose != null) || hv.ActBody); if (duel) { marker.sprite = hv.DuelBodySprite; posedArt = true; hv.DuelAt = Time.time; }   // 2026-12-25: the Scrap King, the Verger and the Visor mid-move (DuelPose)
            bool steps = false; if (up && hv != null)      // 2026-12-26 (Yan: "sideways and diagonal walking animations based on the shooting and melee ones"): new moves: standing, walking or crouched he is turned toward what he looks at, and crouched his feet step
            {
                hv.StepAt = -1f;
                if (hv.SuitOn && !duel && (bodyPose == null || bodyPose == "crouch" || bodyPose == "crouch_h" && moving))
                {
                    if (aim.HasValue) { float sx = aim.Value.x - marker.transform.position.x, sy = aim.Value.y - marker.transform.position.y, sn = sx / Mathf.Max(0.01f, Mathf.Sqrt(sx * sx + sy * sy)); if (Mathf.Abs(sn) > 0.34f) hv.Side = sn > 0f ? 1 : -1; else if (Mathf.Abs(sn) < 0.26f) hv.Side = 0; }
                    bool low = bodyPose != null; int crouch = low ? SuitBody.CrouchStep(moving ? _motion.Stride(u) : -1f) : 0;
                    if (SuitBody.Get(u, SuitBody.Key(away, hv.Side, hv.Side, low ? 0 : wf + 1, 0, 0, 0, 0, 0, crouch)) is Sprite turned) { marker.sprite = turned; steps = low; if (crouch > 1) hv.StepAt = _motion.Stride(u); if (crouch == 2) hv.BodyDrop = 2f; }
                }
            }
            // 2026-12-11: a boss with no kneel frame (the Verger's coat is a unique with no pose sheet) sags instead: the body squashes a tenth, wider, feet kept on the ground
            if (up && Boss.Heaving(u) && !posedArt && marker.sprite != null)
            {
                if (!_slumpBase.TryGetValue(marker, out var sb)) _slumpBase[marker] = sb = marker.transform.localScale;
                float k = 0.10f + 0.03f * Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.time * 2.2f * Mathf.PI)), 3f);
                marker.transform.localScale = new Vector3(sb.x * (1f + k * 0.4f), sb.y * (1f - k), sb.z);
                marker.transform.position -= new Vector3(0f, marker.sprite.bounds.size.y * 0.5f * sb.y * k, 0f);
            }
            else if (_slumpBase.TryGetValue(marker, out var sb0)) { marker.transform.localScale = sb0; _slumpBase.Remove(marker); }
            // 2026-11-23 (Yan: "pick 1 human sprite and do it only for it, as a test"): the Raider Jacket gets procedural life (UnitLife.cs); the marker's tilt is put back the moment it stops applying (a slot is reused)
            if (up && !held && !duel && gl <= 0f && UnitLife.Applies(u) && !(u is Player lifeP && (Rt.Of(lifeP).Diving || Time.time < Rt.Of(lifeP).ProneUntil || Body.Down(lifeP))))
            {
                var (hdx, hdy) = _fx.LastHitDir(u); float travelX = 0f, trSpeed = 0f; if (_lifeLast.TryGetValue(marker, out var lastP)) { var tv = marker.transform.position - lastP; travelX = tv.x; trSpeed = Mathf.Sqrt(tv.x * tv.x + tv.y * tv.y) / Mathf.Max(Time.deltaTime, 0.0001f); _lifeSpd.TryGetValue(marker, out float sm0); sm0 += (trSpeed - sm0) * Mathf.Min(1f, Mathf.Max(Time.deltaTime, 0.0001f) / 0.12f); _lifeSpd[marker] = sm0; trSpeed = sm0; } /* smoothed: the drawn body is snapped to 1/16 tile, so a frame's travel flickers 0 / one pixel */ var (lo, lt) = UnitLife.Pose(u, !steps && moving, !steps && wf >= 0, travelX, Time.time, hdx, 0f, trSpeed); if (hv != null && hv.SuitOn) lt *= Mathf.Clamp01((Time.time - hv.DuelAt - 0.25f) / 0.15f);      // the walk's lean snapped on and off between two swings
                // 2026-11-23 (Yan: "exactly like the preview"): the preview leans the body about its FEET (bottom centre of the cell); a sprite turns about its pivot (the armor cells are centred), so the feet would slide sideways. Moving the body by the
                // difference keeps the feet where they are and the head leaning, as drawn.
                if (Mathf.Abs(lt) > 0.01f && marker.sprite != null) { float fy = marker.sprite.bounds.min.y * marker.transform.lossyScale.y, tr = lt * Mathf.Deg2Rad; lo += new Vector3(fy * Mathf.Sin(tr), fy * (1f - Mathf.Cos(tr)), 0f); }
                _lifeLast[marker] = marker.transform.position; marker.transform.position += lo; marker.transform.rotation = Quaternion.Euler(0f, 0f, lt); _lifeTilt[marker] = lt; _lifeTilted.Add(marker); { var lh = Held(marker); lh.LifeOff = lo; lh.LifeOn = true; lh.Carry = CarryNow(u); lh.CarrySnap = u is Player sp && Time.time - Rt.Of(sp).FiredAt <= 0.8f; }
            }
            else if (_lifeTilted.Remove(marker)) { marker.transform.rotation = Quaternion.identity; var lh2 = Held(marker); lh2.LifeOn = false; lh2.LifeOff = Vector3.zero; lh2.Carry = false; }
            if (duel && hv.SuitOn) { hv.Carry = UnitLife.Applies(u) && CarryNow(u); hv.CarrySnap = u is Player gp && Time.time - Rt.Of(gp).FiredAt <= 0.8f; }      // the aimed body must not keep the gun up for ever
            // a footstep each time a foot comes down (Batch 30)
            _lastFoot.TryGetValue(marker, out int lastWf);
            if (wf >= 0 && wf != lastWf && (u is Player || u is HumanEnemy))
                Sfx.Play(Sfx.Step(TerrainMap.GetTile(u.X, u.Y).Ground), marker.transform.position, (u is Player ? 0.6f : 0.4f) * 0.2f, 0.12f);   // 2026-11-17 (Yan: "lower the walking sound effect volume by like 80%, running too"): footsteps at a fifth
            if (wf >= 0 && wf != lastWf && u is Player && TerrainMap.GetTile(u.X, u.Y).Ground == GroundType.Water && Time.time - _rippleAt > 0.6f)
            { _rippleAt = Time.time; CombatFx.PxAt("ripples", u.X, u.Y); }   // RT fx 4: wading sets the water moving
            _lastFoot[marker] = wf;
            if (FrameDebug.On && up) FrameDebug.Apply(u, marker);   // 2026-12-06: which clip and frame this is; holds a pinned frame
            _motion.SyncStains(u, marker, true, away, bodyPose == "lying");   // last: the stains go on the picture he ended up with
            return up;
        }

        /// <summary>A splat of someone else's blood on a body (Blood.OnBody): on a person it keeps its place on the drawing like his own wounds; on a mutant it changes sides when he turns. `at` = where the world puts it.</summary>
        private Vector3? BodySpot(ICombatant u, Blood.BodyStain bs, Vector3 at)
        {
            var m = u == Player.Current ? _playerMarker : MarkerOf(u);
            if (m == null || !m.gameObject.activeSelf || m.color.a <= 0f) return null;
            if (!(u is Player || u is HumanEnemy) || BossArt.Drawn(u))
            {
                if (bs.Flip == null) bs.Flip = m.flipX;
                if (m.flipX != bs.Flip) at.x -= 2f * bs.Lat * TileWorldSize;
                return at;
            }
            if (bs.Side == 0) bs.Side = (bs.South ? Away(m) : !Away(m)) ? 2 : 1;
            int x = Mathf.Clamp(8 + Mathf.RoundToInt(bs.Lat * 16f), 5, 10), y = Mathf.Clamp(15 - Mathf.RoundToInt(bs.Z * 16f), 2, 14);
            if (!_motion.Spot(u, x, y, bs.Side == 2, out int sx, out int sy)) return null;
            return m.transform.TransformPoint(new Vector3((sx - 7.5f) / 16f, (7.5f - sy) / 16f, 0f));
        }


        /// <summary>Y-sort key for something whose sprite is centred at world y (feet at its bottom edge):
        /// the lower on screen, the later it draws. Matches WorldArt.Standing.Sort.</summary>
        public static int SortAt(float worldY) => WorldArt.SortBase + Mathf.RoundToInt(-worldY * TerrainArt.Px + 7f);

        /// <summary>(Re)creates the standing sprite of one cell (wall, tree, car...), or removes it.</summary>
        // Batch 103: shoved props slide (or roll) from where they were to their new tile, easing out
        private readonly List<(SpriteRenderer sr, Vector3 home, Vector3 off, float t0, float dur)> _slides = new List<(SpriteRenderer, Vector3, Vector3, float, float)>();
        // 2026-12-14: door swing strips (DoorAnim) as an overlay over the standing sprite; the tile is already open, so nothing waits for it
        private readonly Dictionary<DoorAnim.Run, SpriteRenderer> _doorSr = new Dictionary<DoorAnim.Run, SpriteRenderer>();
        private void TickDoors()
        {
            for (int i = DoorAnim.Active.Count - 1; i >= 0; i--)
            {
                var r = DoorAnim.Active[i]; float t = (Time.time - r.T0) / DoorAnim.Dur; _doorSr.TryGetValue(r, out var sr);
                if (t >= 1f || _standingRoot == null)
                {
                    if (sr != null) Destroy(sr.gameObject); _doorSr.Remove(r); DoorAnim.Active.RemoveAt(i); continue;
                }
                if (!r.Built) { if (TerrainMap.DirtyTiles.Count > 0) continue; r.Built = true; r.Sprites = r.Box ? WorldArt.ContainerFrames(r.X, r.Y) : WorldArt.DoorFrames(r.X, r.Y, r.Face, r.Opening); }   // wait for the redraw so the overlay sits on the new base
                if (r.Sprites == null || !WorldArt.StandingAt(r.X, r.Y, out var st)) { DoorAnim.Active.RemoveAt(i); continue; }
                if (sr == null)
                {
                    var go = new GameObject("DoorSwing"); go.transform.SetParent(_standingRoot, false);
                    sr = go.AddComponent<SpriteRenderer>(); Lighting2D.OnSprite?.Invoke(sr); _doorSr[r] = sr;
                    sr.sortingOrder = st.Sort + 1; sr.transform.position = new Vector3((st.X + 0.5f) / TerrainArt.Px, -(st.Y + 1f) / TerrainArt.Px, 0f);
                }
                sr.sprite = r.Sprites[Mathf.Min(DoorAnim.Frames - 1, (int)(t * DoorAnim.Frames))];
            }
        }

        private void SlideProps()
        {
            if (Props.Slides.Count > 0 && TerrainMap.DirtyTiles.Count == 0)   // once the tiles are redrawn
            {
                foreach (var s in Props.Slides)
                    if (_standing.TryGetValue(s.y * TerrainMap.Width + s.x, out var e) && e.sr != null)
                        _slides.Add((e.sr, e.sr.transform.position, new Vector3(s.fromX - s.x, s.y - s.fromY, 0f) * TileWorldSize, Time.time,
                            Mathf.Max(Mathf.Abs(s.fromX - s.x), Mathf.Abs(s.fromY - s.y)) / 9f));
                Props.Slides.Clear();
            }
            for (int i = _slides.Count - 1; i >= 0; i--)
            {
                var s = _slides[i];
                float k = s.sr == null ? 1f : Mathf.Clamp01((Time.time - s.t0) / s.dur);
                if (s.sr != null) s.sr.transform.position = s.home + s.off * ((1f - k) * (1f - k));
                if (k >= 1f) _slides.RemoveAt(i);
            }
        }

        /// <summary>Every standing sprite placed (walls, trees, props) for SunShadowView; StandingStamp changes whenever one is added, moved or removed.</summary>
        public static IEnumerable<WorldArt.Standing> Standing { get { if (_self == null) yield break; foreach (var kv in _self._standing) yield return kv.Value.st; } }
        public static int StandingStamp;
        /// <summary>The standing sprite drawn on a cell (a dictionary lookup, no allocation). Light2DRig reads the caster window with it instead of walking every standing sprite on the map.</summary>
        public static bool StandingCell(int x, int y, out WorldArt.Standing st)
        {
            st = default;
            if (_self == null || x < 0 || y < 0 || x >= TerrainMap.Width || y >= TerrainMap.Height || !_self._standing.TryGetValue(y * TerrainMap.Width + x, out var e)) return false;
            st = e.st; return true;
        }

        private void PlaceStanding(int x, int y)
        {
            StandingStamp++;
            if (x < 0 || y < 0 || x >= TerrainMap.Width || y >= TerrainMap.Height || _standingRoot == null) return;
            int key = y * TerrainMap.Width + x;
            bool has = WorldArt.StandingAt(x, y, out var st) && !(WorldArt.ProbeNoRockWalls && WorldArt.SkinOn && st.Spr.Name.StartsWith("w_rock_")) && WorldArt.DrawnAs(ref st);
            _standing.TryGetValue(key, out var old);
            if (!has)
            {
                if (old.sr != null) { _faded.Remove(old.sr); Destroy(old.sr.gameObject); }
                _standing.Remove(key); _fires.Remove(key); _grown.Remove(key); _sway.Remove(key); Creep.Drop(key);
                return;
            }
            var sr = old.sr;
            if (sr == null)
            {
                var go = new GameObject("S");
                go.transform.SetParent(_standingRoot, false);
                sr = go.AddComponent<SpriteRenderer>(); Lighting2D.OnSprite?.Invoke(sr);
            }
            if (st.Fades && st.Spr.MH / 16 + 1 > _fadeRows) _fadeRows = st.Spr.MH / 16 + 1;
            sr.sprite = WorldArt.SpriteOf(st.Spr);
            bool floor = st.Sort <= WorldArt.SortBase - 100; sr.sortingLayerName = floor ? "Ground" : "Default"; sr.sortingOrder = floor ? st.Sort - WorldArt.SortBase + 110 : st.Sort;      // a converted room's floor lies on the painted ground and takes the lamps' shadows with it
            sr.color = Color.white;
            sr.transform.position = new Vector3((st.X + 0.5f) / TerrainArt.Px, -(st.Y + 1f) / TerrainArt.Px, 0f);
            _standing[key] = (st, sr);
            if (TerrainMap.GetTile(x, y).Look == "campfire" && BonfireFrames() != null) _fires.Add(key); else _fires.Remove(key);
            if (WorldArt.GrownStrip(st.Spr) != null) _grown.Add(key); else _grown.Remove(key);
            Creep.Place(key, st.Spr, sr);
            var w1 = WorldArt.Sway(1, st.Spr);
            if (w1 != null) _sway[key] = new[] { sr.sprite, WorldArt.SpriteOf(w1), sr.sprite, WorldArt.SpriteOf(WorldArt.Sway(2, st.Spr)) }; else _sway.Remove(key);
        }

        /// <summary>Walls, trees and other tall things in front of a unit go see-through while they hide it.</summary>
        // 2026-11-23 (Yan: "the after-image as a low opacity version of himself"): a red-tinted copy of his marker sprite every 0.05 s while he swings, fading over 0.3 s (no ghost of the held scythe yet)
        readonly System.Collections.Generic.List<(SpriteRenderer sr, float born, float life, float a0)> _ghosts = new System.Collections.Generic.List<(SpriteRenderer, float, float, float)>(); float _ghostAt;
        void SpawnGhost(SpriteRenderer src, float grey = 0f)
        {
            if (src == null || Time.time < _ghostAt) return; _ghostAt = Time.time + 0.05f;
            var go = new GameObject("Afterimage"); go.transform.SetParent(_root.transform, false); go.transform.position = src.transform.position; go.transform.rotation = src.transform.rotation; go.transform.localScale = src.transform.localScale;
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = src.sprite; sr.flipX = src.flipX; sr.flipY = src.flipY; sr.sortingOrder = src.sortingOrder - 2; sr.color = grey > 0f ? new Color(grey, grey, grey, 0.3f) : new Color(1f, 0.4f, 0.35f, 0.3f);
            _ghosts.Add((sr, Time.time, 0.3f, 0.3f));
            var hv = Held(src); var gun = hv != null && hv.Visible && grey <= 0f ? hv.GunRenderer : null;                                  // and the scythe in his hands, where it is now
            if (gun != null && gun.sprite != null)
            {
                var gg = new GameObject("AfterimageScythe"); gg.transform.SetParent(_root.transform, false); gg.transform.position = gun.transform.position; gg.transform.rotation = gun.transform.rotation; gg.transform.localScale = gun.transform.lossyScale;
                var gs = gg.AddComponent<SpriteRenderer>(); gs.sprite = gun.sprite; gs.flipX = gun.flipX; gs.flipY = gun.flipY; gs.sortingOrder = gun.sortingOrder - 2; gs.color = new Color(1f, 0.3f, 0.25f, 0.3f);
                _ghosts.Add((gs, Time.time, 0.3f, 0.3f));
            }
        }
        // the red glow round the blade (a slightly bigger red copy of the scythe behind it, renewed every frame): a multiplied tint alone only darkens steel to maroon
        // 2026-11-23 (Yan: "the weapon stays in the resting position unless aiming or shooting"): carry pose unless aiming (right mouse), shooting (trigger within 0.8 s), reloading or two guns drawn. A player; people who have not noticed you also carry.
        static bool CarryNow(ICombatant u)
        {
            if (u is Player p) { var s = Rt.Of(p); return !s.Aiming && Time.time - s.FiredAt > 0.8f && Gunplay.AimOf(p).ReloadUntil < 0f && !Body.Down(p) && !p.Gunslinging; }
            return u is HumanEnemy he && !he.IsAggroed;
        }
        void SpawnHalo(SpriteRenderer src, float glow)
        {
            var hv = Held(src); var gun = hv != null && hv.Visible ? hv.GunRenderer : null; if (gun == null || gun.sprite == null) return;
            var gg = new GameObject("ScytheGlow"); gg.transform.SetParent(_root.transform, false); gg.transform.position = gun.transform.position; gg.transform.rotation = gun.transform.rotation; gg.transform.localScale = gun.transform.lossyScale * 1.18f;
            var gs = gg.AddComponent<SpriteRenderer>(); gs.sprite = gun.sprite; gs.flipX = gun.flipX; gs.flipY = gun.flipY; gs.sortingOrder = gun.sortingOrder - 1; gs.color = new Color(1f, 0.15f, 0.08f, 0.4f * glow);
            _ghosts.Add((gs, Time.time, 0.06f, 0.4f * glow));
        }
        void TickGhosts()
        {
            for (int i = _ghosts.Count - 1; i >= 0; i--)
            {
                var (sr, born, life, a0) = _ghosts[i]; float a = 1f - (Time.time - born) / life;
                if (sr == null || a <= 0f) { if (sr != null) Destroy(sr.gameObject); _ghosts.RemoveAt(i); continue; }
                var c = sr.color; c.a = a0 * a; sr.color = c;
            }
        }
        private int _fadeRows = 3;   // tiles below a unit to look for something tall enough to cover it: the tallest fading sprite seen (the overlap test below uses each one's own height)
        private void UpdateFades()
        {
            TickGhosts();
            if (!_world) return;
            _fadeNow.Clear();
            int ux = 0, foot = 0; bool wholeRun = true;
            bool Check(SpriteRenderer m)
            {
                if (m == null || !m.gameObject.activeSelf || _held.TryGetValue(m, out var oh) && (oh.Act == Rt.Act.Vault || oh.Act == Rt.Act.Climb)) return false;      // the cover he is going over stays solid
                var p = m.transform.position;
                ux = Mathf.RoundToInt(p.x * TerrainArt.Px); foot = Mathf.RoundToInt(-p.y * TerrainArt.Px + 7f);
                _covering.Clear(); _runFrom.Clear();
                int cx = Mathf.FloorToInt(p.x), cy = Mathf.FloorToInt(-p.y);
                for (int y = cy; y <= cy + _fadeRows; y++)
                    for (int x = cx - 3; x <= cx + 3; x++)
                    {
                        if (x < 0 || y < 0 || x >= TerrainMap.Width || y >= TerrainMap.Height) continue;
                        if (!_standing.TryGetValue(y * TerrainMap.Width + x, out var e) || !e.st.Fades || e.st.Sort <= WorldArt.SortBase + foot) continue;
                        if (e.st.Left < ux + 6 && e.st.Left + e.st.Spr.MW > ux - 6 && e.st.Top < foot && e.st.Top + e.st.Spr.MH > foot - 14 && Hides(e.st, ux, foot))
                        { _covering.Add(e.sr); _runFrom.Add(y * TerrainMap.Width + x); }
                    }
                if (_covering.Count == 0) return false;
                // 2026-12-25 (Unity check: 19 canopies at 22 % add up to solid): all the layers over one unit together stay at most 35 % opaque
                float a = Mathf.Min(0.22f, 1f - Mathf.Pow(0.65f, 1f / _covering.Count));   // one layer: 0.22 as before (Yan, 2026-12-11: see into small buildings)
                if (wholeRun) WidenToRun();   // after a: the added pieces stand side by side, not one over another
                foreach (var sr in _covering)
                {
                    float to = wholeRun && _walls.Contains(sr) ? WallSeen : a;
                    if (!_fadeNow.TryGetValue(sr, out float had) || to < had) _fadeNow[sr] = to;
                }
                return true;
            }
            XRay(_playerMarker, Check(_playerMarker));
            foreach (var fm in _friendMarkers.Values) XRay(fm, Check(fm));               // 2026-12-11: a co-op friend behind a wall fades it for this view too
            wholeRun = false;   // an enemy behind a wall opens only its own spot
            for (int i = 0; i < _enemyMarkers.Count && i < EncounterState.Enemies.Count; i++)
                if (EncounterState.Enemies[i].IsAlive()) Check(_enemyMarkers[i]);
            foreach (var sr in _fadeNow.Keys) _faded.Add(sr);
            float step = Time.deltaTime * 4f;                                            // solid to see-through in about a quarter second, no snapping
            _solid.Clear();
            foreach (var sr in _faded)
            {
                if (sr == null) { _solid.Add(sr); continue; }
                float to = _fadeNow.TryGetValue(sr, out float a) ? a : 1f, at = Mathf.MoveTowards(sr.color.a, to, step);
                sr.color = new Color(1f, 1f, 1f, at);
                if (at >= 1f) _solid.Add(sr);
            }
            foreach (var sr in _solid) _faded.Remove(sr);
        }

        // 2026-12-25 (Unity check of the new trees: under 13 faded crowns you are still a dim shape): while something covers you or a friend,
        // the same body picture is drawn again over it, unlit (your own colours, not dimmed by night or shade). Only for this view; enemies never get it.
        private readonly Dictionary<SpriteRenderer, SpriteRenderer> _xray = new Dictionary<SpriteRenderer, SpriteRenderer>();
        private static UnityEngine.Material _unlit;
        private void XRay(SpriteRenderer m, bool covered)
        {
            if (m == null) return;
            if (!_xray.TryGetValue(m, out var x) || x == null)
            {
                if (!covered) return;
                x = CreateMarker("XRay", Color.clear, 1f, WorldArt.SortTop - 30, _root.transform, m.sprite);   // under fog and rain
                if (_unlit == null) _unlit = new UnityEngine.Material(Shader.Find("Sprites/Default"));
                x.sharedMaterial = _unlit; _xray[m] = x;
            }
            bool on = m.gameObject.activeSelf && m.enabled;
            float at = on ? Mathf.MoveTowards(x.color.a, covered ? 0.55f : 0f, Time.deltaTime * 2.5f) : 0f;
            x.enabled = at > 0f;
            x.color = new Color(m.color.r, m.color.g, m.color.b, at);
            XHands(m, x, at);
            if (at <= 0f) return;
            x.sprite = m.sprite; x.flipX = m.flipX;
            x.transform.position = m.transform.position; x.transform.rotation = m.transform.rotation; x.transform.localScale = m.transform.localScale;
        }

        // 2027-01-01 (Yan: behind a wall "the weapon goes see-through as well"): the ghost above was the body alone and was drawn over the gun; his hands and weapon go over it again
        private readonly Dictionary<Renderer, Renderer> _xheld = new Dictionary<Renderer, Renderer>();
        private void XHands(SpriteRenderer m, SpriteRenderer x, float at)
        {
            if (!_held.TryGetValue(m, out var h)) return;
            var hands = h.InHands;
            for (int i = 0; i < hands.Length; i++) XCopy(m, x, hands[i], at);
            if (h.Live != null) XCopy(m, x, h.Live, at);
        }

        private void XCopy(SpriteRenderer m, SpriteRenderer x, Renderer src, float at)
        {
            bool on = at > 0f && src.enabled && src.gameObject.activeSelf;
            var s = src as SpriteRenderer;
            if (!_xheld.TryGetValue(src, out var g) || g == null)
            {
                if (!on) return;
                var go = new GameObject("XRayHeld"); go.transform.SetParent(x.transform, false);      // the ghost stands where he does, so a copy sits as its original does on him
                if (s != null) { g = go.AddComponent<SpriteRenderer>(); g.sharedMaterial = _unlit; }
                else { go.AddComponent<MeshFilter>(); g = go.AddComponent<MeshRenderer>(); g.sharedMaterial = new UnityEngine.Material(Shader.Find("Sprites/Default")); }      // the live model's own material cannot fade
                _xheld[src] = g;
            }
            g.enabled = on;
            if (!on) return;
            g.sortingOrder = x.sortingOrder + (src.sortingOrder - m.sortingOrder);
            g.transform.localPosition = src.transform.localPosition; g.transform.localRotation = src.transform.localRotation; g.transform.localScale = src.transform.localScale;
            if (s != null) { var gs = (SpriteRenderer)g; gs.sprite = s.sprite; gs.flipX = s.flipX; gs.flipY = s.flipY; gs.color = new Color(s.color.r, s.color.g, s.color.b, s.color.a * at); return; }
            g.GetComponent<MeshFilter>().sharedMesh = src.GetComponent<MeshFilter>().sharedMesh;
            g.sharedMaterial.mainTexture = src.sharedMaterial.mainTexture; g.sharedMaterial.color = new Color(1f, 1f, 1f, at);
        }

        // 2026-12-31 (Yan: behind a wall "it fully reveals the full extent of the behind instead of only where the player is"): the rest of the wall or fence along that row
        private readonly List<int> _runFrom = new List<int>();
        private const float WallSeen = 0.35f;   // a wall or fence you are behind stays as visible as a see-through roof (at 0.22 and less a long fence all but vanished)
        private readonly HashSet<SpriteRenderer> _walls = new HashSet<SpriteRenderer>();
        private void WidenToRun()
        {
            int W = TerrainMap.Width;
            _walls.Clear();
            foreach (int key in _runFrom)
            {
                var from = TerrainMap.GetTile(key % W, key / W);
                if (from.Type != TileType.Solid) continue;   // a crate or a bush hides only itself
                for (int dir = -1; dir <= 1; dir += 2)
                    for (int x = key % W + dir; x >= 0 && x < W; x += dir)
                    {
                        var t = TerrainMap.GetTile(x, key / W);
                        if (t.Type != TileType.Door && t.Type != TileType.DoorOpen && (t.Type != TileType.Solid || t.Look != from.Look && !RoofView.WallAt(x, key / W))) break;
                        if (!_standing.TryGetValue(key / W * W + x, out var e) || !e.st.Fades) continue;
                        if (!_covering.Contains(e.sr)) _covering.Add(e.sr);
                        _walls.Add(e.sr);
                        if (_standing.TryGetValue(key, out var seed)) _walls.Add(seed.sr);
                    }
            }
        }

        private readonly List<SpriteRenderer> _covering = new List<SpriteRenderer>(), _solid = new List<SpriteRenderer>();
        /// <summary>Does the picture itself cover the unit's box (not only its rectangle's empty corner)?</summary>
        private static bool Hides(WorldArt.Standing st, int ux, int foot)
        {
            for (int dy = 1; dy <= 13; dy += 4)
                for (int dx = -5; dx <= 5; dx += 5)
                    if (WorldArt.SolidAt(st.Spr, ux + dx - st.Left, foot - dy - st.Top)) return true;
            return false;
        }


        /// <summary>The scene still has a few default "New Text" TMP objects from early prototyping - hide them.</summary>
        private static void HideStrayTexts()
        {
            foreach (var t in FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None))
                if (t != null && t.text == "New Text") t.gameObject.SetActive(false);
        }

        // Fixed exploration zoom (half-height, world units = tiles) instead of one derived from
        // the zone's size - an exploration-style map should reveal itself as you walk it, not sit
        // fully visible from the moment you enter. Also the whole reason finer pixel-art detail
        // is worth doing: at the old whole-map-fit zoom, a 60-tile zone squeezed every tile down
        // to a handful of screen pixels, too small for extra sprite detail to actually read.
        private const float CameraViewHalfHeightTiles = 7f;
        private const float CameraMaxHalfHeightTiles = 14f;   // Batch 65: scroll out to twice as far
        private static float _zoom = CameraViewHalfHeightTiles;

        private static void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null) return;
            cam.orthographic = true;
            cam.orthographicSize = CameraViewHalfHeightTiles; // width follows from Unity's aspect automatically
            cam.backgroundColor = Color.black;
        }

        /// <summary>Keeps the camera centered on the player every frame. Doesn't clamp to the
        /// zone's edges - near a border you'll see black past the map, same as this view already
        /// showed beyond a zone's edge before this change (backgroundColor = black).</summary>
        private SpriteRenderer _speakerMark;
        static Sprite _chevron;
        /// <summary>A 7x5 yellow chevron pointing down, dark rim (the speaker's marker).</summary>
        static Sprite Chevron()
        {
            if (_chevron != null) return _chevron;
            string[] rows = { "kkkkkkk", "kyyyyyk", ".kyyyk.", "..kyk..", "...k..." };
            var px = new Color32[7 * 5];
            for (int y = 0; y < 5; y++)
                for (int x = 0; x < 7; x++)
                {
                    char ch = rows[y][x];
                    px[(4 - y) * 7 + x] = ch == 'y' ? new Color32(232, 197, 71, 255) : ch == 'k' ? new Color32(58, 44, 18, 255) : new Color32(0, 0, 0, 0);
                }
            var tex = new Texture2D(7, 5, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixels32(px); tex.Apply();
            return _chevron = Sprite.Create(tex, new Rect(0, 0, 7, 5), new Vector2(0.5f, 0f), TerrainArt.Px);
        }

        // Batch 127c (Yan: "a small ! appears on his head, similar to the metal gear !... enemy npcs can have this as well, yellow
        // when they detect something and red when they confirm"): white over you while you sense a hostile (Vision.Senses, even
        // off screen; out of a fight), yellow over an enemy whose Alert is filling (Contact.Notice), red for a moment when it spots you.
        private readonly List<SpriteRenderer> _alertMarks = new List<SpriteRenderer>();
        private SpriteRenderer _playerAlert;
        static Sprite _breath;
        static Sprite Breath()      // a pale puff of breath (7x5), the Bang's outline
        {
            if (_breath != null) return _breath;
            string[] rows = { ".kkk...", "kwwwkk.", "kwwwwwk", "kwwwwwk", ".kkkkk." };
            var px = new Color32[7 * 5];
            for (int y = 0; y < 5; y++)
                for (int x = 0; x < 7; x++)
                    px[(4 - y) * 7 + x] = rows[y][x] == 'w' ? new Color32(200, 225, 255, 255) : rows[y][x] == 'k' ? new Color32(40, 34, 28, 255) : new Color32(0, 0, 0, 0);
            var tex = new Texture2D(7, 5, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixels32(px); tex.Apply();
            return _breath = Sprite.Create(tex, new Rect(0, 0, 7, 5), new Vector2(0.5f, 0f), TerrainArt.Px);
        }
        static Sprite _bang;
        static Sprite Bang()
        {
            if (_bang != null) return _bang;
            string[] rows = { "kkk", "kwk", "kwk", "kwk", "kwk", "kkk", "kwk", "kkk" };
            var px = new Color32[3 * 8];
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 3; x++)
                    px[(7 - y) * 3 + x] = rows[y][x] == 'w' ? new Color32(255, 255, 255, 255) : new Color32(40, 34, 28, 255);
            var tex = new Texture2D(3, 8, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixels32(px); tex.Apply();
            return _bang = Sprite.Create(tex, new Rect(0, 0, 3, 8), new Vector2(0.5f, 0f), TerrainArt.Px);
        }
        // Yan: "add a radio icon in the same style as the ! above the head of the one who is calling for reinforcements, and make it
        // slowly fill from yellow/white to red representing the 'charging up' of the call": a walkie-talkie in the !'s outline,
        // its face filling red from the bottom over the round the call takes (TurnLoop.RadioForHelp gets through, or not, then).
        static Sprite[] _radio;
        static Sprite Radio(float charge)
        {
            if (_radio == null)
            {
                string[] rows = { "kk...", "kk...", "kkkkk", "kwwwk", "kwkwk", "kwwwk", "kwkwk", "kwwwk", "kkkkk" };   // antenna, body, grille
                _radio = new Sprite[8];
                for (int f = 0; f < 8; f++)
                {
                    var px = new Color32[5 * 9];
                    for (int y = 0; y < 9; y++)
                        for (int x = 0; x < 5; x++)
                        {
                            char c = rows[y][x]; int fromBottom = 7 - y;              // the face spans rows 3-7 (5 rows)
                            px[(8 - y) * 5 + x] = c == '.' ? new Color32(0, 0, 0, 0) : c == 'k' ? new Color32(40, 34, 28, 255)
                                : fromBottom < f * 5 / 7f ? (Color32)BangRed : (Color32)Color.Lerp(BangYou, BangYellow, f / 7f);
                        }
                    var tex = new Texture2D(5, 9, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                    tex.SetPixels32(px); tex.Apply();
                    _radio[f] = Sprite.Create(tex, new Rect(0, 0, 5, 9), new Vector2(0.5f, 0f), TerrainArt.Px);
                }
            }
            return _radio[Mathf.Clamp(Mathf.FloorToInt(charge * 8f), 0, 7)];
        }
        static readonly Color BangYellow = new Color(0.91f, 0.77f, 0.28f), BangRed = new Color(0.86f, 0.24f, 0.2f), BangYou = new Color(0.95f, 0.94f, 0.86f);
        Vector3 Above(SpriteRenderer m) => m.transform.position + new Vector3(0f, 1.1f + 0.05f * Mathf.Sin(Time.time * 6f), 0f);

        static Vector3 _focus, _lookAhead;   // eased camera offset from the player (a speaker pulls it over)

        private static void FollowCamera(Vector3 target, Vector3? speaker = null)
        {
            var cam = Camera.main;
            if (cam == null) return;
            var me = target;
            var off = speaker.HasValue ? (speaker.Value - target) * 0.5f + new Vector3(0f, -cam.orthographicSize * 0.3f, 0f) : Vector3.zero;   // the dialog covers the bottom third
            bool holding = false, mine = false; float gx = 0f, gy = 0f;
            Vector3 mouthW = Vector3.zero;
            if (holding) off += mine ? (mouthW - target) : (mouthW - target) * 0.7f;
            _hl = Mathf.MoveTowards(_hl, holding && !mine ? 1f : 0f, Time.unscaledDeltaTime * 3f);
            _focus = Vector3.Lerp(_focus, off, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 6f));
            target += _focus;
            _lookAhead = Vector3.Lerp(_lookAhead, Rt.On && !speaker.HasValue ? Rt.Me.Look : Vector3.zero, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 4f));   // real-time fork: look toward the mouse
            if (Rt.On && !speaker.HasValue)
            {   // 2026-11-17: the pull is capped so the view's edge stops at the gun's reach (Rt.PullEdgeOf): hw/hh = half the view, the edge along the pull is 1 / max(|dx|/hw, |dy|/hh) from the camera centre
                float len = Mathf.Sqrt(_lookAhead.x * _lookAhead.x + _lookAhead.y * _lookAhead.y);
                if (len > 0.01f)
                {
                    float hh = cam.orthographicSize, hw = hh * cam.aspect, dx = Mathf.Abs(_lookAhead.x) / len, dy = Mathf.Abs(_lookAhead.y) / len;
                    float extent = 1f / Mathf.Max(Mathf.Max(dx / hw, dy / hh), 1e-4f);
                    float cap = Mathf.Max(4f, Rt.Me.PullEdge - extent);   // never less than 4 tiles of pull, whatever the gun (sideways the half-view is wider than a short reach)
                    if (len > cap) _lookAhead = new Vector3(_lookAhead.x * cap / len, _lookAhead.y * cap / len, 0f);
                }
            }
            target += _lookAhead;
            cam.transform.position = new Vector3(target.x, target.y, -10f);
            // Batch 65: mouse wheel zooms between the close view and twice as far (long guns reach past the close view)
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null && !GameState.Current.ModalOpen)
            {
                float wheel = mouse.scroll.ReadValue().y;
                if (wheel != 0f) _zoom = Mathf.Clamp(_zoom - Mathf.Sign(wheel), CameraViewHalfHeightTiles, CameraMaxHalfHeightTiles);
            }
            // Batch 73 (Yan: "the enemies aggro from outside of the screen"): enemies see 12 tiles, the close view shows ~7
            // up and down, so in a fight (or while a gang walks over) the view eases out until every hostile you can see
            // fits, up to the far zoom; it eases back to your own zoom afterwards.
            float need = 0f;
            var p = Player.Current;
            if (p != null)
                foreach (var e in EncounterState.Enemies)
                {
                    if (!e.IsAlive() || !(e.IsAggroed || Shakedown.Approaching(e) || Vision.Senses(p, e)) || Companion.Is(e) || !Vision.Shows(e) || CombatantUtil.Distance(p, e) > 14) continue;   // Batch 127c: and anyone you sense (2026-11-17: only within 14 tiles - the look cone now sees 30, and enemies at its far edge flickering in and out made the zoom pump while walking)
                    float dx = Mathf.Abs(e.X - p.X) + 1.5f, dy = Mathf.Abs(e.Y - p.Y) + 1.5f;
                    need = Mathf.Max(need, Mathf.Max(dy, dx / Mathf.Max(0.5f, cam.aspect)));
                }
            if (speaker.HasValue) need = Mathf.Max(need, Mathf.Max(Mathf.Abs(speaker.Value.y - me.y) * 2f + 2f, Mathf.Abs(speaker.Value.x - me.x) / Mathf.Max(0.5f, cam.aspect) + 2f));
            float want = Mathf.Clamp(Mathf.Max(_zoom, need), CameraViewHalfHeightTiles, CameraMaxHalfHeightTiles);
            _shown = _shown <= 0f ? want : Mathf.MoveTowards(_shown, want, Time.deltaTime * (want > _shown ? 4f : 1.5f));   // out quickly, back in slowly
            _close = Mathf.MoveTowards(_close, 0f, Time.unscaledDeltaTime * 4f);
            // 2026-11-21 (Yan: "the drowner parry scene also breaks depending on where you are in the arena and how zoomed in the camera is"): the jaw-hold's close-up was a share of YOUR zoom (x0.2), so a player zoomed out or pulled wide by a far
            // enemy got a different frame (too wide to read the gloves, or too tight to see the body): it now eases to one fixed framing, JawHoldHalfHeight tiles from the middle of the screen to its top, whatever your zoom.
            cam.orthographicSize = Mathf.Lerp(_shown * (1f - 0.09f * Boss.Punch) * (1f - 0.3f * _hl), JawHoldHalfHeight * (1f - 0.09f * Boss.Punch), _close);   // Boss 1: the perfect parry's little zoom-in
            // Boss 3's introduction: a cinematic camera (Story.CamLock). It glides to its point and zoom; when the lock ends it eases back to the player's own view instead of snapping.
            var lk = Story.CamLock;
            if (lk.HasValue)
            {
                var lockPos = new Vector3(lk.Value.x, -lk.Value.y, -10f);
                if (_cineBlend <= 0f || Story.CamCut) { _cinePos = _cineBlend <= 0f && !Story.CamCut ? cam.transform.position : lockPos; _cineSize = _cineBlend <= 0f && !Story.CamCut ? cam.orthographicSize : Story.CamHalf; }
                float k = Story.CamCut ? 1f : 1f - Mathf.Exp(-Time.unscaledDeltaTime * Story.CamRate);
                _cinePos = Vector3.Lerp(_cinePos, lockPos, k); _cineSize = Mathf.Lerp(_cineSize, Story.CamHalf, 1f - Mathf.Exp(-Time.unscaledDeltaTime * Mathf.Max(1.5f, Story.CamRate * 0.6f)));
                _cineBlend = Story.CamCut ? 1f : Mathf.MoveTowards(_cineBlend, 1f, Time.unscaledDeltaTime * 2.5f);
            }
            else _cineBlend = Mathf.MoveTowards(_cineBlend, 0f, Time.unscaledDeltaTime * 1.2f);
            if (_cineBlend > 0f)
            {
                float e = _cineBlend * _cineBlend * (3f - 2f * _cineBlend);
                var pos = Vector3.Lerp(cam.transform.position, new Vector3(_cinePos.x, _cinePos.y, -10f), e); cam.transform.position = pos; cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, _cineSize, e);
            }
            Story.CamCut = false;
        }
        public const float JawHoldHalfHeight = 2.8f;                          // the jaw-hold close-up: the camera's half height in tiles (the player's gloves, body and the eel's jaws fit)
        private static float _cineBlend, _cineSize; private static Vector3 _cinePos;
        private static float _shown, _close, _hl;

        /// <summary>New: draws a unit with its own pixel art (UnitSprites - humans in the armor they
        /// wear, mutants as themselves) at full tile size, untinted; a corpse is darkened. Units with
        /// no art keep the old flat marker in `fallbackColor`. Re-applied every frame, so armor swaps,
        /// cloaking and deaths show up immediately.</summary>
        static readonly HashSet<SpriteRenderer> _fallTilted = new HashSet<SpriteRenderer>();        // markers MutantDeath has turned
        readonly HashSet<SpriteRenderer> _execTilted = new HashSet<SpriteRenderer>();

        private static void ApplyUnitArt(SpriteRenderer marker, ICombatant unit, bool alive, Color fallbackColor)
        {
            var art = UnitSprites.For(unit);
            if (alive && unit is Mutant am0) MutantDeath.Mark(am0);                   // so a fall seen from the start plays, and a corpse first seen lying does not replay
            Sprite live3D = null;                                                    // 2026-12-29: the new models' pictures (LiveMutants), already turned the right way: never mirrored
            Sprite walkArt = null;                                                   // 2026-11-11: a walking mutant with a walk strip plays it (MutantWalk), same size and pivot as its stand-still sprite
            if (art != null && alive && unit is Mutant wm && !(unit is HumanEnemy) && !BrainBoss.Is(wm) && !BossFrame.Is(wm)) { string wn = wm.Db?.Name ?? wm.Name; if (art == UnitSprites.HD(wn)) walkArt = (live3D = LiveMutants.Frame(wm, wn, Time.time)) ?? Hound.Frame(wm, Time.time) ?? Lurker.Frame(wm) ?? ChoirSong.Frame(wm) ?? Gaunt.Frame(wm) ?? MutantAttack.Frame(wm, wn, Time.time) ?? MutantWalk.Frame(wm, wn, Time.time) ?? Gaunt.Idle(wm); }
            else if (art != null && !alive && Gaunt.Is(unit as Mutant)) walkArt = Gaunt.DeathFrame((Mutant)unit);
            else if (art != null && !alive && unit is Mutant dm && !(unit is HumanEnemy) && art == UnitSprites.HD(dm.Db?.Name ?? dm.Name)) walkArt = Lurker.DeathFrame(dm) ?? ChoirSong.DeathFrame(dm) ?? MutantDeath.Frame(dm, dm.Db?.Name ?? dm.Name);   // the other HD mutants' fall (MutantDeath)
            marker.sprite = walkArt != null ? walkArt : art != null ? art : (_spriteBeing != null ? _spriteBeing : GetWhiteSprite());
            marker.transform.localScale = Vector3.one * (art != null ? TileWorldSize : TileWorldSize * 0.7f) * (unit is Mutant gsc && Gaunt.Is(gsc) ? Gaunt.ArtScale : 1f) * (BossArt.Drawn(unit) ? BossArt.Scale(unit) : BossFrame.Is(unit) ? BossArt.ScaleOf(BossFrame.ArtKeyOf(unit)) : 1f);
            Color live = art != null ? Color.white : fallbackColor;
            if (unit is HumanEnemy h && h.Morale == "Surrendered" && !SuitPose.On) live = new Color(0.7f, 0.75f, 0.9f, 0.85f);   // hands up
            if (BossArt.Drawn(unit) && unit is HumanEnemy fh) live.a *= BossArt.Fade(fh) * FerrymanBoss.Alpha(fh);   // a boss that blinked or burrowed fades in where it appears
            if (unit is Mutant wmu && WeaverBoss.Is(wmu)) live.a *= WeaverBoss.DeathFade();   // 2026-12-15: she fades out as her strands snap
            if (unit is Mutant sg && BossFrame.Is(sg) && sg.Db != MotherHollow.Def) live.a *= SpecimenGrown.HopAlpha(sg);   // 2026-12-15: a frame boss gathering to hop flickers, then lands (the Pallid Elder leaps instead)
            if (BossArt.Drawn(unit) && BossArt.WindowGlow(unit) > 0f) live = Color.Lerp(live, new Color(1f, 0.78f, 0.5f), 0.4f * BossArt.WindowGlow(unit));   // 2026-12-07: a hazard boss's x2 window is lit warm while it lasts (a tint on the drawing, nothing recoloured)
            if (unit is Mutant nm && nm.Named) { live = Color.Lerp(Color.white, new Color(1f, 0.55f, 0.2f), 0.35f + 0.25f * Mathf.Sin(Time.time * 3f)); marker.transform.localScale *= 1.2f; }
            if (unit is Mutant hm && !(unit is HumanEnemy) && !BrainBoss.Is(hm) && !BossFrame.Is(hm) && art != null && art == UnitSprites.HD(hm.Db?.Name ?? hm.Name))
            {
                // they're drawn facing right: turn toward you in a fight, toward where they walk otherwise (kept between moves)
                marker.flipX = live3D == null && UnitSprites.Flipped(hm);                                              // (UnitSprites.Flipped: toward you in a fight, toward where it walks otherwise, the Brute's throw toward its target; the hit shape reads the same)
                float cloak = MutantAttack.CloakFade(hm, Time.time); live.a = 1f - 0.7f * cloak;       // the Veil Prowler's shimmer (no cloaked cell at this size), now faded in and out over 0.35 s
                int dis = MutantAttack.DissolveIndex(cloak);
                if (dis >= 0 && walkArt == null && hm.Db?.Name == "Veil Prowler") { var ds = UnitSprites.HDFx("veil_prowler_dissolve", 6, new Vector2(0.5f, 16f / 37f)); if (ds != null) marker.sprite = ds[dis]; }   // a pixel-noise dissolve on the stand pose
            }
            else marker.flipX = unit is Mutant fm && BossFrame.Is(fm) ? UnitSprites.Flipped(fm) : BossArt.Drawn(unit) && BossArt.Flip(unit);        // the beast is drawn facing right and turns toward you
            if (BossArt.Drawn(unit) && unit is HumanEnemy lh) { float ln = BossArt.Lean(lh); marker.transform.localRotation = Quaternion.Euler(0f, 0f, marker.flipX ? ln : -ln); }   // a run leans forward (drawn facing right: clockwise)
            else marker.transform.localRotation = Quaternion.identity;   // (a pooled marker must not keep a boss's lean; the Gaunt and HD-mutant tilts below set their own)
            if (unit is Mutant gx && Gaunt.Is(gx)) { float tilt = Gaunt.DeathTilt(gx); tilt += GauntBoss.Lean(gx); marker.transform.localRotation = Quaternion.Euler(0f, 0f, marker.flipX ? -tilt : tilt); if (Gaunt.Enraged(gx)) live = Color.Lerp(live, Gaunt.IsElder(gx) ? new Color(1f, 0.8f, 0.3f, live.a) : new Color(1f, 0.55f, 0.5f, live.a), 0.5f); }   // (the Elder rages amber: red made him one with the red adds round him)   // a dead Gaunt tips over backwards (no death strip: done in code)
            if (unit is Mutant tm && !(unit is HumanEnemy) && !Gaunt.Is(tm) && art != null && art == UnitSprites.HD(tm.Db?.Name ?? tm.Name))
            { float dt = alive ? 0f : MutantDeath.Tilt(tm, tm.Db?.Name ?? tm.Name); marker.transform.localRotation = Quaternion.Euler(0f, 0f, marker.flipX ? -dt : dt); if (dt != 0f) _fallTilted.Add(marker); else _fallTilted.Remove(marker); }   // a code fall's tip (the Blind Maw)
            else if (_fallTilted.Remove(marker)) marker.transform.localRotation = Quaternion.identity;                                        // the marker slot was reused by a unit that is not tipping: no stale tilt (reviewer, 2026-12-02)
            if (alive && Preacher.IsCore(unit)) live = Color.Lerp(live, Preacher.Cracked ? new Color(1f, 0.45f, 0.35f, live.a) : new Color(0.75f, 0.45f, 1f, live.a), Preacher.Glow(Preacher.Cracked));   // 2026-12-19: his core pulses violet through the sprite (whole-body tint; cracked: it stutters red)
            marker.color = alive ? live : new Color(0.35f, 0.32f, 0.3f, 0.9f);
        }

        // 16x24 frames, foot at pixel (7.5, 22) like the static p_campfire's pivot
        private static readonly string[] BlenderFire = { "p_bonfire_0", "p_bonfire_1", "p_bonfire_2", "p_bonfire_3", "p_bonfire_4", "p_bonfire_5" };   // the same six moments, Blender version
        private static Sprite[] BonfireFrames() => CombatFxView.Strip("Sprites/bonfire_strip", 6, TerrainArt.Px, new Vector2(7.5f / 16f, 1f / 24f));

        public static string AnomalyArtKey(string type) => type?.ToLowerInvariant().Replace(' ', '_');
        private static Sprite[] AnomalyFrames(string type)
        {
            string key = AnomalyArtKey(type);
            if (key == null) return null;
            return CombatFxView.Strip($"Sprites/Fx/px_anomaly_{key}", 0, CombatFxView.PxFull, new Vector2(0.5f, 0.5f))   // RT fx 3: pixelfx (Livewire)
                ?? CombatFxView.Strip($"Sprites/anomaly_{key}_strip", 6, 16, new Vector2(0.5f, 0.5f));
        }

        /// <summary>Where the player aims: the mouse over the map, or null (keep the last angle) when a
        /// panel is open or there's no mouse.</summary>
        private static Vector3? MouseWorld()
        {
            if (PlayerController.TestAt.HasValue) return PlayerController.TestAt;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse == null || Camera.main == null || GameState.Current.ModalOpen) return null;
            return Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
        }

        /// <summary>A one-line readout of whatever is under the mouse: unit (rank, morale, HP),
        /// anomaly, landmark (and whether it's a story objective), object or exit.</summary>
        private void UpdateHover(Player player)
        {
            if (_hoverText == null)
            {
                var canvas = FindAnyObjectByType<Canvas>();
                if (canvas == null) return;
                _hoverText = UIBuildUtil.CreateText(canvas.transform, "HoverInfo", new Vector2(0.25f, 0.94f), new Vector2(0.75f, 0.995f),
                    "", 15, new Color(1f, 0.95f, 0.8f), TMPro.TextAlignmentOptions.Center);
                _hoverText.raycastTarget = false;
            }
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse == null || Camera.main == null || GameState.Current.ModalOpen) { _hoverText.text = ""; return; }
            var world = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
            if (!WorldToGrid(world, out int x, out int y)) { _hoverText.text = ""; return; }
            _hoverText.text = DescribeTile(x, y, player);
        }

        public static string DescribeTile(int x, int y, Player player)
        {
            var unit = EncounterState.Enemies.Find(e => e.X == x && e.Y == y && e.IsAlive() && Vision.Shows(e)) ?? EncounterState.Enemies.Find(e => e.X == x && e.Y == y && !e.IsAlive());
            if (unit != null)
            {
                if (!unit.IsAlive()) return $"{unit.Name} (dead){(unit is HumanEnemy ? " - click to loot" : "")}";
                string extra = unit is HumanEnemy h ? $"{h.FactionName} {h.Rank}, {h.Morale}{(EnemyAI.FriendlyToPlayer(h) ? ", friendly" : "")}" : $"Tier {unit.Db?.Tier ?? 1} mutant{(unit.Named ? ", NAMED" : "")}";
                return $"{unit.Name} - {extra} - HP {unit.Hp}/{unit.MaxHp}{(unit.IsAggroed ? "" : " (unaware)")}";
            }
            var a = EncounterState.Anomalies.Find(an => an.Revealed && an.X == x && an.Y == y);
            if (a != null) return $"{a.DisplayName}{(a.Searched ? " - searched" : " - F next to it to search for an artifact")}";
            var lm = TerrainMap.Landmarks.Find(l => l.X == x && l.Y == y);
            if (lm != null) return $"{lm.Name}{(StorySystem.IsObjective(MacroState.Current.CurrentZoneId, lm.Name) ? " - [OBJECTIVE] E next to it" : "")}";
            var obj = TerrainMap.InteractiveObjects.Find(o => o.X == x && o.Y == y);
            if (obj != null) return $"{obj.Name} - E next to it";
            var exit = TerrainMap.Exits.Find(e => e.X == x && e.Y == y);
            if (exit != null) return $"To {GameData.MacroMapDatabase.Find(exit.TargetZoneId)?.Name ?? exit.TargetZoneId}";
            return "";
        }

        // 2026-12-07: the Taken door's reader, its lamp, and the hand with the card (DoorReader gives their places from the scene's time; code-drawn from flat rectangles, no art). Every machine draws it.
        SpriteRenderer[] _reader; SpriteRenderer _glove;
        private void CineProps()
        {
            bool scene = Cine.Active && Cine.CurId == "taken_door", on = scene && _root != null; var at = on ? Tier2Story.ReaderPoint : null;
            if (_reader == null)
            {
                if (!on || !at.HasValue) return;
                _reader = new SpriteRenderer[6]; for (int i = 0; i < 6; i++) _reader[i] = CreateMarker("DoorProp" + i, Color.white, 1f / 16f, WorldArt.SortTop - 8 + i, _root.transform, GetWhiteSprite());
                _glove = CreateMarker("DoorGlove", Color.white, 1f, WorldArt.SortTop - 1, _root.transform, null);
            }
            bool show = on && at.HasValue; foreach (var r in _reader) r.gameObject.SetActive(show); _glove.gameObject.SetActive(show); if (!show) return;
            float t = Cine.Elapsed; float rx = at.Value.x, ry = at.Value.y; float px = 1f / 16f;
            void Put(int i, float cx, float cy, float w, float h, Color c, float bx = 0f, float by = 0f) { var r = _reader[i]; r.gameObject.SetActive(true); r.transform.position = new Vector3(rx + bx + cx * px, -(ry + by + cy * px), 0f); r.transform.localScale = new Vector3(w * px, h * px, 1f); r.color = c; }
            var (hand, reach) = DoorReader.HandReach(t); var who = Cine.Actor ?? Player.Current; var (apx, apy) = who != null ? Ballistics.Pos(who) : (rx - 0.3f, ry + 0.72f);
            float hx = Mathf.Lerp(apx + 0.28f, rx + hand.x, reach), hy = Mathf.Lerp(apy + 0.05f, ry + hand.y, reach); bool held = reach > 0.02f;    // from his own side to the reader and back: the hand goes with him
            float W = DoorReader.W, H = DoorReader.H;
            Put(0, 0f, 0f, (W + 2 * px) / px, (H + 2 * px) / px, new Color(0.08f, 0.08f, 0.09f));                                                    // the reader: rim
            Put(1, 0f, 0f, W / px, H / px, new Color(0.50f, 0.52f, 0.52f)); Put(2, 0f, 0.3f, (W - 2 * px) / px, (H - 3 * px) / px, new Color(0.22f, 0.24f, 0.25f));   // the metal case, the face
            if (WorldArt.SkinOn) for (int k = 0; k < 3; k++) _reader[k].gameObject.SetActive(false);   // the Blender map: the case is modelled into the bulkhead's picture
            Put(3, 0f, 0f, 1f, DoorReader.SlotLen / px, Color.black);                                                                               // the swipe slot
            Put(4, 0f, (-H / 2) / px + 2.2f, 1f, 1f, DoorReader.Lamp(t));                                                                           // its own little lamp
            Put(5, (hx - rx) / px, (hy - ry) / px + 0.3f, 2f, 3f, new Color(0.86f, 0.83f, 0.72f)); _reader[5].gameObject.SetActive(held);               // the card, held between the fingers
            _glove.gameObject.SetActive(held); _glove.sprite = HeldWeaponView.Glove(who?.EquippedArmor); _glove.transform.position = new Vector3(hx, -(hy + 0.17f), 0f);   // the player's own glove
        }

        // 2026-12-07: the Taken corridor's emergency beacons: a small code-drawn lamp (dark base, red lens) at each Beacon.Spots cell while the alarm runs, and, when the 2D lights are off (F6 off), a cheap
        // red beam quad sweeping round it instead of the spot light (Light2DRig draws the real light). Every machine draws it.
        // 2026-12-07 (Yan, with a photo: "the lamp doesn't look good, one of those with the sirens below"): the lamp is a red dome on a cream base over a black horn siren, like the real warning lights; the dome brightens as the
        // beam swings past the camera and a highlight sweeps across it while it turns. Per beacon: 0 beam, 1 glow, 2 horn, 3 lens, 4 base, 5 label, 6 dome, 7 dome top, 8 highlight.
        SpriteRenderer[] _bcn; int _bcnN; const int BcnParts = 9;
        private void BeaconProps()
        {
            bool alarm = Beacon.Active, here = _root != null && TerrainMap.ZoneId == Tier2Story.Maze; var spots = here ? Beacon.Spots : null; int n = here ? spots.Count : 0;   // 2026-12-08 (Yan: they popped into existence with the siren): the lamps hang there always, dark until the alarm
            if (_bcn == null || _bcnN != n || (n > 0 && _bcn[0] == null))   // (2026-12-08: the root was rebuilt on a map change and took the old lamps with it: MissingReferenceException every frame, the view froze)
            {
                if (_bcn != null) foreach (var r in _bcn) if (r != null) Destroy(r.gameObject);
                _bcnN = n; _bcn = new SpriteRenderer[n * BcnParts];
                for (int i = 0; i < n * BcnParts; i++) _bcn[i] = CreateMarker("Beacon" + i, Color.white, 1f, WorldArt.SortTop - 40 + i % BcnParts, _root.transform, GetWhiteSprite());
            }
            float t = Time.time; float tw = TileWorldSize, px = tw / 16f;
            for (int i = 0; i < n; i++)
            {
                var p = GridToWorld(spots[i].x, spots[i].y) + new Vector3(Beacon.SkinShift * tw, 0.85f * tw, 0f); float a = Beacon.Angle(t, i); int b = i * BcnParts;      // the cell is the floor under the wall; the lamp hangs on the wall face above it
                float lens = alarm ? 0.5f + 0.5f * Mathf.Cos(a - Mathf.PI / 2f) : 0f;                                                                                                     // brightest as the beam swings past the camera
                void Part(int k, float cx, float cy, float w, float h, Color c) { var r = _bcn[b + k]; r.transform.position = p + new Vector3(cx * px, cy * px, 0f); r.transform.localScale = new Vector3(w * px, h * px, 1f); r.color = c; }
                var dome = alarm ? Color.Lerp(new Color(0.55f, 0.06f, 0.05f), new Color(1f, 0.25f, 0.18f), lens) : new Color(0.32f, 0.07f, 0.07f);
                Part(1, 0f, 2.5f, 11f, 11f, alarm ? new Color(1f, 0.1f, 0.05f, 0.08f + 0.14f * lens) : new Color(1f, 0.1f, 0.05f, 0f));                                                                               // the glow round the dome
                Part(2, 0f, -3f, 8f, 4f, new Color(0.07f, 0.07f, 0.08f)); Part(3, 0f, -3f, 2f, 2f, new Color(0.27f, 0.30f, 0.34f));                                          // the horn and its lens
                Part(4, 0f, 0f, 5f, 2f, new Color(0.86f, 0.84f, 0.78f)); Part(5, 0f, 0f, 3f, 1f, new Color(0.7f, 0.1f, 0.1f));                                               // the cream base and its red label
                Part(6, 0f, 2.5f, 4f, 3f, dome); Part(7, 0f, 4.5f, 2f, 1f, dome);                                                                                            // the dome
                Part(8, alarm ? Mathf.Round(Mathf.Cos(a)) : 0f, 3f, 1f, 1f, alarm ? new Color(1f, 0.8f, 0.7f) : new Color(0.45f, 0.2f, 0.2f));                                                                                    // the highlight sweeping round it
                var own = WorldArt.OwnSprite(alarm ? "beacon_on" : "beacon_off", 5f / 12f);   // the Blender map: one modelled lamp in place of the flat rectangles (glow and beam stay)
                if (own != null)
                {
                    for (int k = 2; k < BcnParts; k++) _bcn[b + k].gameObject.SetActive(k == 4);
                    var body = _bcn[b + 4]; body.sprite = own; Part(4, 0f, 0f, 0.5f, 0.5f, alarm ? Color.Lerp(new Color(0.72f, 0.72f, 0.72f), Color.white, lens) : Color.white);   // 2 sprite px to a map px
                }
                else { for (int k = 2; k < BcnParts; k++) _bcn[b + k].gameObject.SetActive(true); _bcn[b + 4].sprite = GetWhiteSprite(); }
                var bm = _bcn[b]; bool beam = alarm && !Lighting2D.On; bm.gameObject.SetActive(beam);
                var pc = p + new Vector3(0f, 2.5f * px, 0f);
                if (beam) { float len = 5f * tw; bm.transform.position = pc + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * len * 0.5f; bm.transform.rotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg); bm.transform.localScale = new Vector3(len, 0.7f * tw, 1f); bm.color = new Color(1f, 0.12f, 0.08f, 0.2f); }
            }
        }

        // 2026-12-07: the tripod work lights of the Taken corridor (Beacon.LampSpots): code-drawn from flat rectangles - yellow pole and two legs, a dark housing with a panel (grey while off, bright after the alarm) -
        // and, with the 2D lights off, a soft warm glow quad in place of Light2DRig's cone. 7 renderers a lamp; every machine draws them.
        SpriteRenderer[] _lampR; int _lampN;
        private void LampProps()
        {
            var spots = _root != null && Beacon.LampSpots.Count > 0 && TerrainMap.ZoneId != null ? Beacon.LampSpots : null; int n = spots?.Count ?? 0; bool on = n > 0 && Beacon.Active;
            if (_lampR == null || _lampN != n || (n > 0 && _lampR[0] == null))   // (same: rebuilt with the root)
            {
                if (_lampR != null) foreach (var r in _lampR) if (r != null) Destroy(r.gameObject);
                _lampN = n; _lampR = new SpriteRenderer[n * 7];
                for (int i = 0; i < n * 7; i++) _lampR[i] = CreateMarker("Lamp" + i, Color.white, 1f, WorldArt.SortTop - 30 + i % 7, _root.transform, GetWhiteSprite());
            }
            var yellow = new Color(0.93f, 0.76f, 0.08f); var dark = new Color(0.15f, 0.15f, 0.16f); var panel = on ? new Color(1f, 0.97f, 0.8f) : new Color(0.42f, 0.45f, 0.48f);
            for (int i = 0; i < n; i++)
            {
                var p = GridToWorld(spots[i].x, spots[i].y) + new Vector3(0f, -0.1f, 0f); float f = Mathf.Cos(Beacon.LampFacing(i)) >= 0f ? 1f : -1f; int b = i * 7;
                WorkLightArt.Pick(Beacon.LampVariant(i));
                if (WorkLightArt.Have)   // Yan's own pixel art (WorkLightArt.cs): one sprite, the code-drawn parts hidden; the glow below still applies
                {
                    var sr0 = _lampR[b]; sr0.gameObject.SetActive(true); sr0.sprite = on ? WorkLightArt.On : WorkLightArt.Off; sr0.color = Color.white; sr0.flipX = f > 0f;   // the PNG's LED faces left: flipped for the lamps that face east
                    sr0.transform.position = GridToWorld(spots[i].x, spots[i].y) + new Vector3(0f, -0.3f, 0f); sr0.transform.rotation = Quaternion.identity; sr0.transform.localScale = Vector3.one; sr0.sortingOrder = WorldArt.SortBase + Mathf.RoundToInt((spots[i].y + 0.8f) * WorldArt.Px);
                    for (int k = 1; k < 6; k++) _lampR[b + k].gameObject.SetActive(false);
                    var g2 = _lampR[b + 6]; bool glow2 = on && !Lighting2D.On; g2.gameObject.SetActive(glow2);
                    if (glow2) { g2.transform.position = sr0.transform.position + new Vector3(-WorkLightArt.Head.x * f + 2.6f * f, WorkLightArt.Head.y, 0f); g2.transform.rotation = Quaternion.identity; g2.transform.localScale = new Vector3(5.5f, 3.2f, 1f); g2.color = new Color(1f, 0.93f, 0.6f, 0.14f); }
                    continue;
                }
                void Put(int k, float cx, float cy, float w, float h, Color c, float rot = 0f) { var r = _lampR[b + k]; r.transform.position = p + new Vector3(cx * f, cy, 0f); r.transform.rotation = Quaternion.Euler(0f, 0f, rot * f); r.transform.localScale = new Vector3(w, h, 1f); r.color = c; }
                Put(0, -0.1f, -0.2f, 0.05f, 0.34f, yellow, -24f); Put(1, 0.1f, -0.2f, 0.05f, 0.34f, yellow, 24f);      // the legs
                Put(2, 0f, 0.02f, 0.06f, 0.7f, yellow);                                                                     // the pole
                Put(3, 0.04f * f, 0.4f, 0.4f, 0.3f, dark); Put(4, 0.1f * f, 0.4f, 0.28f, 0.2f, panel);                      // the housing and its panel, turned to the front
                Put(5, 0.04f * f, 0.58f, 0.3f, 0.05f, yellow);                                                              // the handle
                var gl = _lampR[b + 6]; bool glow = on && !Lighting2D.On; gl.gameObject.SetActive(glow);
                if (glow) { gl.transform.position = p + new Vector3(2.6f * f, 0.35f, 0f); gl.transform.rotation = Quaternion.identity; gl.transform.localScale = new Vector3(5.5f, 3.2f, 1f); gl.color = new Color(1f, 0.93f, 0.6f, 0.14f); }
            }
        }

        // The Blender map's wall lamps are part of the rock's picture, lit white; during the alarm a red lens is laid over each (same cells on every machine).
        SpriteRenderer[] _wall; int _wallN;
        private void WallLampAlarm()
        {
            var spots = _root != null && WorldArt.SkinOn && Beacon.Active ? WorldArt.WallLamps : null; int n = spots?.Count ?? 0;
            if (_wall == null || _wallN != n || (n > 0 && _wall[0] == null))
            {
                if (_wall != null) foreach (var r in _wall) if (r != null) Destroy(r.gameObject);
                _wallN = n; _wall = new SpriteRenderer[n];
                for (int i = 0; i < n; i++) _wall[i] = CreateMarker("WallLamp" + i, Color.white, 1f, WorldArt.SortTop - 45, _root.transform, GetWhiteSprite());
            }
            float tw = TileWorldSize;
            for (int i = 0; i < n; i++)
            {
                var r = _wall[i]; r.sprite = WorldArt.OwnSprite("walllamp_red", 0f); r.transform.localScale = Vector3.one * (tw / 32f);   // 2 sprite px to a map px
                r.transform.position = new Vector3(spots[i].x * tw, -(spots[i].y + 1.3f / 16f) * tw, 0f);
            }
        }

        private static SpriteRenderer CreateMarker(string name, Color color, float scale, int sortingOrder, Transform parent, Sprite sprite = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite != null ? sprite : GetWhiteSprite();
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            sr.transform.localScale = Vector3.one * scale;
            return sr;
        }

        private static Sprite GetWhiteSprite()
        {
            if (_whiteSprite != null) return _whiteSprite;
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            return _whiteSprite;
        }

        /// <summary>Grid (x,y), y=0 at the top (matches TerrainMap's [y,x] convention), to Unity world space.</summary>
        /// <summary>Batch 123: is the cell inside the camera's view (with a margin in tiles)? No camera (harness): yes.</summary>
        public static bool OnScreen(int x, int y, float margin = 1f)
        {
            var cam = Camera.main;
            if (cam == null || cam.orthographicSize <= 0f) return true;
            var w = GridToWorld(x, y); var c = cam.transform.position;
            float hh = cam.orthographicSize - margin, hw = cam.orthographicSize * cam.aspect - margin;
            return Mathf.Abs(w.x - c.x) <= hw && Mathf.Abs(w.y - c.y) <= hh;
        }

        public static Vector3 GridToWorld(int x, int y) =>
            new Vector3((x + 0.5f) * TileWorldSize, -(y + 0.5f) * TileWorldSize, 0f);

        /// <summary>Inverse of GridToWorld — turns a mouse click's world position into a grid cell.</summary>
        public static bool WorldToGrid(Vector3 world, out int x, out int y)
        {
            x = Mathf.FloorToInt(world.x / TileWorldSize);
            y = Mathf.FloorToInt(-world.y / TileWorldSize);
            return x >= 0 && x < TerrainMap.Width && y >= 0 && y < TerrainMap.Height;
        }
    }
}
