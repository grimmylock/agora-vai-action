// 2026-12-28 (Yan: "recreate the 'taken' dungeon in blender ... as an alternative version i can go to through the testing grounds"):
// a second, small atlas of Blender renders (ArtSource/blender/skin.py) holding the Hatch Tunnels' walls, props, door and floors under
// the SAME sprite names, canvas sizes and pivots, plus a normal map for the 2D lights. While it is on, Get() hands these out instead:
// layout, collision, loot and encounters are untouched. View only; the host's choice rides the snapshot (Net.cs).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        /// <summary>The choice: the Testing Ground's Blender entry (or, on a joined friend's machine, the host's snapshot).</summary>
        public static bool Blender;
        /// <summary>The look a new game, a load and the Testing Ground start with: the Blender one unless switched in the pause menu, remembered on this machine (2026-12-31, Yan started a new game and it was "still on the old sprite-based stuff"). The harness leaves it off.</summary>
        public static bool Wish;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void LoadWish() { try { Wish = PlayerPrefs.GetInt("blender_art", 1) == 1; } catch { Wish = true; } }
        /// <summary>Pause menu. A joined friend sees the host's look: his own choice counts in his own games.</summary>
        public static void SwitchLook() { Wish = !Wish; try { PlayerPrefs.SetInt("blender_art", Wish ? 1 : 0); PlayerPrefs.Save(); } catch { } if (!Net.Client) Blender = Wish; }
        public const string SkinZone = "taken_tunnels";
        /// <summary>While Blender is on, every map wears the props and furniture (ArtSource/blender/props, packed by pack_game.py); these have an atlas of their own on top: Taken, a whole dungeon, and the Tier 1 map with the Medic's House (clinic.py) and Bonfire Village (maps/).</summary>
        const string Furniture = "skin_furniture";
        static readonly (string Zone, string Atlas)[] Skins = { (SkinZone, "skin_blender"), ("perimeter", OverSheet + "+skin_clinic+skin_village"), 
            ("scrapyard", OverSheet), ("scavengers_hub", OverSheet), ("vanguard_barracks", OverSheet), ("quarry_basin", OverSheet), ("abandoned_city", OverSheet), ("testing_ground", OverSheet), ("hub_rail_test", OverSheet), ("perimeter_test", OverSheet + "+skin_village+skin_roofs_perimeter_test" + LaySheet("perimeter_test")), ("valley_basin_test", OverSheet + "+skin_roofs_valley_basin_test" + LaySheet("valley_basin_test")) };   // several sheets: joined with a +
        static readonly string[] RockStyles = { "smuggler", "cave", "mine", "cavern", "cut" };
        /// <summary>What a map should wear now: its own atlas's name, "" = the furniture alone, null = today's art.</summary>
        static string Wanted(string zone) { if (!Blender) return null; foreach (var s in Skins) if (s.Zone == zone) return s.Atlas; return ""; }
        private static string _worn, _asked;                             // what the map being drawn wears (set by Begin), and what it wanted (its files may be missing)
        public static bool Skinned => _worn != null;
        /// <summary>The version was switched since the map was drawn: the view draws it again (a map visited before keeps its tiles, so they do not tell).</summary>
        public static bool StaleSkin => _asked != Wanted(TerrainMap.ZoneId);
        /// <summary>True while the map being drawn is Taken's Blender version: its rock, lamps and slabs have rules of their own. Any Blender map: Skinned.</summary>
        public static bool SkinOn { get; private set; }
        /// <summary>Harness only: every sprite and the ground come out as their normals (flat for today's art).</summary>
        public static bool NormalsPass;
        /// <summary>Test switches, never set by the game: the Unity check turns ONE on before the first entry, to find what makes graphics memory grow while walking.</summary>
        public static bool ProbeNoNormalLights, ProbeNoSecondary, ProbeNoRockWalls, ProbeNoFloorNormals;

        private static Dictionary<string, Spr> _skin;
        private static readonly Dictionary<string, Dictionary<string, Spr>> _skins = new Dictionary<string, Dictionary<string, Spr>>();   // each atlas read so far; a map's own are dropped when the next map is chosen

        // the pictures the VIEW draws itself (the corridor's lamps, the card reader), Blender version: Resources/Sprites/Props/blender_<name>.bytes
        public static Texture2D OwnTexture(string name)
        {
            var png = Resources.Load<TextAsset>("Sprites/Props/blender_" + name); if (png == null) return null;
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(png.bytes); t.filterMode = FilterMode.Point; t.wrapMode = TextureWrapMode.Clamp; return t;
        }
        static readonly System.Collections.Generic.Dictionary<string, Sprite> _own = new System.Collections.Generic.Dictionary<string, Sprite>();
        /// <summary>One sprite pixel = one world unit (the caller scales it). Null when the map is not wearing the skin.</summary>
        public static Sprite OwnSprite(string name, float pivotY = 0.5f)
        {
            if (!SkinOn) return null;
            if (_own.TryGetValue(name, out var s) && s != null) return s;
            var t = OwnTexture(name); if (t == null) return null;
            return _own[name] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, pivotY), 1f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>The Blender map: the door's row is one concrete bulkhead, three tiles wide (the door's tile and the wall tile each side of it).</summary>
        public static bool Bulkhead(int x, int y)
        {
            var t = TerrainMap.GetTile(x, y); if (t == null || t.Type != TileType.Solid) return false;
            return IsDoorTile(x - 1, y) || IsDoorTile(x + 1, y);
        }
        static bool IsDoorTile(int x, int y) { var t = TerrainMap.GetTile(x, y); return t != null && (t.Type == TileType.Door || t.Type == TileType.DoorOpen); }

        /// <summary>The Blender map: where the lamp hangs that throws the pool of light marked on tile (x, y), in tiles. On the wall up to three tiles north (over a door: the bulkhead's own lamp), else on the wall to the west.
        /// ArtSource/blender/skin.py places the drawn lamp by the same rule.</summary>
        public static bool SkinLamp(int x, int y, out float lx, out float ly)
        {
            for (int k = 1; k <= 3; k++)
            {
                var t = TerrainMap.GetTile(x, y - k); if (t == null) break;
                if (t.Type == TileType.Solid || IsDoorTile(x, y - k)) { lx = x + 0.5f; ly = y - k + 1.3f; return true; }
            }
            for (int k = 1; k <= 3; k++) { var t = TerrainMap.GetTile(x - k, y); if (t == null) break; if (t.Type == TileType.Solid) { lx = x - k + 1.1f; ly = y + 0.5f; return true; } }
            lx = x + 0.5f; ly = y + 0.5f; return false;
        }

        static object _wallTiles; static readonly System.Collections.Generic.List<(float x, float y)> _walls = new System.Collections.Generic.List<(float x, float y)>();
        /// <summary>Every caged lamp of the Blender map, for the red lens of the alarm: x = its middle, y = 1.3 map px above the lens's lower edge, in tiles. Listed once a map (before the alarm turns "light" into "redlight" both count).</summary>
        public static System.Collections.Generic.IReadOnlyList<(float x, float y)> WallLamps
        {
            get
            {
                if (ReferenceEquals(_wallTiles, TerrainMap.Tiles)) return _walls;
                _wallTiles = TerrainMap.Tiles; _walls.Clear();
                for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++)
                {
                    var l = TerrainMap.GetTile(x, y).Look; if (l != "light" && l != "redlight") continue;
                    if (!SkinLamp(x, y, out float lx, out float ly)) continue;
                    if (ly % 1f > 0.4f) _walls.Add(((int)lx + 2f / 16f, y - 8.6f / 16f));          // the bracket lamp over a side wall
                    else if (IsDoorTile(x, (int)ly - 1)) _walls.Add((lx, (int)ly - 23.8f / 16f));   // the lamp over the door
                    else _walls.Add((lx, (int)ly));
                }
                return _walls;
            }
        }

        /// <summary>An open tile with something standing on it (crate, barrel, stash...): it draws that, so no rock may reach onto it. taken_rock.txt marks the same tiles 'P'.</summary>
        public static bool HoldsProp(int x, int y)
        {
            var t = TerrainMap.GetTile(x, y);
            return t != null && t.Type != TileType.Solid && t.Type != TileType.Door && t.Type != TileType.DoorOpen && t.Look != null && t.Look != "light" && t.Look != "redlight" && !IsDecal(t.Look);
        }

        // Reading an atlas's two big pictures takes up to ~300 ms in one go (the first-entry hitch, 2026-12-29), so the loading screen does it a step a frame.
        // Whoever needs it at once (LoadSkin) finishes the same steps in place.
        private static System.Collections.IEnumerator _skinSteps; private static string _loading;
        /// <summary>One step of loading what this map wears (the props, then its own atlas); false once there is nothing left to do.</summary>
        public static bool LoadSkinStep(string zone)
        {
            string want = Wanted(zone), next = want == null || _skins.ContainsKey(Furniture) ? null : Furniture; if (!string.IsNullOrEmpty(want)) foreach (var a in want.Split('+')) if (next == null && !_skins.ContainsKey(a)) next = a;
            foreach (var room in RoomSheetsOf(zone)) if (next == null && !_skins.ContainsKey(room)) next = room;      // a converted map's own sheets, whichever look is on
            if (next == null) return false;
            Step(next); return true;
        }
        private static void Step(string atlas)
        {
            if (_loading != atlas) { _loading = atlas; _skinSteps = SkinSteps(atlas); }
            if (_skinSteps.MoveNext()) return;
            _loading = null; _skinSteps = null; if (!_skins.ContainsKey(atlas)) _skins[atlas] = null;   // its files are missing: asked once
        }
        /// <summary>The pictures of one Blender atlas by name, read once; null when its files are missing.</summary>
        private static Dictionary<string, Spr> LoadSkin(string atlas) { Dictionary<string, Spr> had; while (!_skins.TryGetValue(atlas, out had)) Step(atlas); return had; }

        /// <summary>2027-01-02 (Yan likes the lighter look, and day, night and weather are to do the darkening): the open-air sheets are painted darker than today's art, so they are lifted as they load. 1 puts the paint back.</summary>
        internal const float OutdoorLift = 1.5f;
        static bool Outdoor(string atlas) => atlas.StartsWith("skin_over", System.StringComparison.Ordinal) || atlas.StartsWith("skin_lay_", System.StringComparison.Ordinal) || atlas.StartsWith("skin_roofs", System.StringComparison.Ordinal) || atlas == "skin_village";
        /// <summary>One colour value lifted: the darks by nearly OutdoorLift, the lights by less, white stays white.</summary>
        internal static byte Lifted(int v) => (byte)(v * OutdoorLift / (1f + (OutdoorLift - 1f) * v / 255f) + .5f);
        static void Lift(Texture2D tex)
        {
            var t = new byte[256]; for (int v = 0; v < 256; v++) t[v] = Lifted(v);
#if UNITY_5_3_OR_NEWER
            var raw = tex.GetRawTextureData<byte>(); int first = tex.format == TextureFormat.ARGB32 ? 1 : 0;      // in place, no copy of a big sheet; alpha is left alone
            for (int i = first; i < raw.Length; i += 4) { raw[i] = t[raw[i]]; raw[i + 1] = t[raw[i + 1]]; raw[i + 2] = t[raw[i + 2]]; }
#else
            var p = tex.GetPixels32(); for (int i = 0; i < p.Length; i++) { p[i].r = t[p[i].r]; p[i].g = t[p[i].g]; p[i].b = t[p[i].b]; } tex.SetPixels32(p);
#endif
        }

        private static System.Collections.IEnumerator SkinSteps(string atlas)
        {
            Load();   // today's pictures first: each Blender one is tied to the one it stands in for
            var png = Resources.Load<TextAsset>("Sprites/" + atlas); var npng = Resources.Load<TextAsset>("Sprites/" + atlas + "_n"); var meta = Resources.Load<TextAsset>("Sprites/" + atlas + "_meta");
            if (png == null || npng == null || meta == null) yield break;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(png.bytes); tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp;
            yield return null;
            if (Outdoor(atlas)) { Lift(tex); yield return null; }
            var nrm = new Texture2D(2, 2, TextureFormat.RGBA32, false, true); nrm.LoadImage(npng.bytes); nrm.filterMode = FilterMode.Point; nrm.wrapMode = TextureWrapMode.Clamp;   // linear: they are directions, not colours
            yield return null;
            int w = tex.width, h = tex.height; Color32[] px, npx; bool[] solid = null;      // solid: where a room's pictures cover what is behind them, one entry a 4 x 4 pixels, rows from the top
#if UNITY_5_3_OR_NEWER
            if (IsRoomSheet(atlas))                                       // a big sheet nobody reads pixel by pixel: no copies of it in memory, and a quarter of the size on the card
            {
                var raw = tex.GetRawTextureData<byte>(); int a = tex.format == TextureFormat.ARGB32 ? 0 : 3; solid = new bool[(w / 4) * (h / 4)];
                for (int j = 0; j < h / 4; j++) for (int i = 0; i < w / 4; i++) solid[j * (w / 4) + i] = raw[((h - 1 - (j * 4 + 2)) * w + i * 4 + 2) * 4 + a] >= 128;
                yield return null;
                px = npx = new Color32[0]; tex.filterMode = nrm.filterMode = FilterMode.Bilinear; tex.Compress(true); yield return null; nrm.Compress(true); yield return null;
            }
            else
#endif
            { px = tex.GetPixels32(); npx = nrm.GetPixels32(); if (nrm.width * 2 == w) { var full = new Color32[w * h]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) full[j * w + i] = npx[j / 2 * (w / 2) + i / 2]; npx = full; } }      // (a room's normal map is half as fine)
            if (IsRoomSheet(atlas) && solid == null) { solid = new bool[(w / 4) * (h / 4)]; for (int j = 0; j < h / 4; j++) for (int i = 0; i < w / 4; i++) solid[j * (w / 4) + i] = px[(h - 1 - (j * 4 + 2)) * w + i * 4 + 2].a >= 128; }
            tex.Apply(false, true); nrm.Apply(false, true);   // px/npx are the copies we read: drop Unity's own
            yield return null;
            var skin = new Dictionary<string, Spr>();
            foreach (var raw in meta.text.Split('\n'))
                if (Parse(raw) is Spr s) { s.Src = px; s.NSrc = npx; s.SrcW = w; s.SrcH = h; s.Solid = solid; s.Tex = tex; s.Nrm = nrm; s.Like = _spr.TryGetValue(s.Name, out var like) ? like : null; skin[s.Name] = s; }
            foreach (var s in skin.Values)   // Taken's rock only
                if (s.Name.StartsWith("r_rock_"))
                    for (int k = 1; k < s.W / 32; k++) { var p = s.Name.Split('_'); _rockTail.Add($"w_rock_{int.Parse(p[2]) + k}_{p[3]}"); }
            _skins[atlas] = skin;   // last: a half-read skin is never worn
        }

        // The rock walls are DRAWN a run of tiles at a time (skin.py: one r_rock_ picture per run), so Unity holds ~1,000 wall sprites instead of 4,300.
        private static readonly HashSet<string> _rockTail = new HashSet<string>();
        /// <summary>What the view draws for a tile's standing picture: a run's head draws the whole run, the tiles after it draw nothing. Everything else is left alone.</summary>
        public static bool DrawnAs(ref Standing st)
        {
            if (!SkinOn || !st.Spr.Name.StartsWith("w_rock_")) return true;
            if (_rockTail.Contains(st.Spr.Name)) return false;
            if (Get("r" + st.Spr.Name.Substring(1)) is Spr run) { st.Spr = run; st.SortOff = run.ShDy; }
            return true;
        }

        /// <summary>Called by Begin: what this map wears. The sprites made so far are dropped when it changes (same names, other pictures).</summary>
        private static void ChooseSkin(string zoneId)
        {
            string want = _asked = Wanted(zoneId); foreach (var room in RoomSheetsOf(zoneId)) LoadSkin(room);      // here, on the main thread: RoomPic is asked from the paint thread too
            Dictionary<string, Spr> own = null; var all = want == null ? null : LoadSkin(Furniture);
            if (!string.IsNullOrEmpty(want)) foreach (var a in want.Split('+')) if (LoadSkin(a) is Dictionary<string, Spr> sheet) { own ??= new Dictionary<string, Spr>(); foreach (var kv in sheet) own[kv.Key] = kv.Value; }
            if (want != null && own == null) want = all == null ? null : "";
            if (want == _worn) return;
            _worn = want; SkinOn = want == Skins[0].Atlas; _sprites.Clear(); lock (_joined) _joined.Clear(); _doorFrames.Clear(); _boxFrames.Clear();
            var skin = new Dictionary<string, Spr>();
            foreach (var set in new[] { all, own }) if (set != null) foreach (var kv in set) skin[kv.Key] = kv.Value;   // the map's own pictures over the furniture's
            _skin = skin; _over = skin.ContainsKey("k_cap_0_0"); _kit.Clear(); _conc = skin.ContainsKey("w_concrete_10_0~0"); _style = !_conc ? "" : want.Substring(want.IndexOf("skin_concrete_") + 14).Split('+')[0]; _wear = 0f; if (Places.TryGetValue(_style, out var place)) (_style, _wear) = place; _rock = System.Array.IndexOf(RockStyles, _style) >= 0; _placeFloors = new PlacedFloor[32];
            var gone = new List<string>(); foreach (var a in _skins.Keys) if (a != Furniture && System.Array.IndexOf(RoomSheetsOf(zoneId), a) < 0 && System.Array.IndexOf((want ?? "").Split('+'), a) < 0) gone.Add(a);
            foreach (var a in gone) { if (_skins[a] != null) foreach (var s in _skins[a].Values) { Object.Destroy(s.Tex); Object.Destroy(s.Nrm); break; } _skins.Remove(a); }   // the last map's own sheets: up to 25 MB each on the card
            if (own != null) foreach (var kv in own) if (kv.Key.StartsWith("g_") && kv.Key.Contains("_at_") && (zoneId == "perimeter" || !kv.Key.Contains("_at_100_240_")))      // (the old map's village ground stays there; the new one has its own copy, pack_roofs.py)
            {
                var q = kv.Key.Split('_'); int n = q.Length; int I(int k) => int.Parse(q[n - k]);   // g_<ground>_at_<x>_<y>_<w>_<h>
                int g = System.Array.IndexOf(GroundName, kv.Key.Substring(2, kv.Key.IndexOf("_at_") - 2));
                _placeFloors[g] = new PlacedFloor { S = kv.Value, X = I(4) * Px, Y = I(3) * Px, X1 = (I(4) + I(2)) * Px, Y1 = (I(3) + I(1)) * Px, Ragged = !GroundKinds.Indoor((GroundType)g) };
            }
        }

        // A floor modelled for one place, named g_<ground>_at_<x>_<y>_<w>_<h> (tiles): that ground wears it inside those tiles and nowhere else on the map. A room's floor (the medic's kitchen tiles) ends at its
        // walls; open ground (the village's dirt and grass) gives way to today's over the last few tiles in ragged patches, so there is no straight seam.
        struct PlacedFloor { public Spr S; public int X, Y, X1, Y1; public bool Ragged; }
        private static PlacedFloor[] _placeFloors = new PlacedFloor[32];   // by GroundType (there are 14)
        /// <summary>How much of the place's own floor shows at a map pixel, 0..1.</summary>
        static float PlacedAt(in PlacedFloor f, int gx, int gy, Lat ragged)
        {
            if (f.S == null || gx < f.X || gy < f.Y || gx >= f.X1 || gy >= f.Y1) return 0f;
            if (!f.Ragged) return 1f;
            int d = System.Math.Min(System.Math.Min(gx - f.X, f.X1 - 1 - gx), System.Math.Min(gy - f.Y, f.Y1 - 1 - gy));
            return d >= 64 ? 1f : Mathf.Clamp01((d - 54f * ragged.At(gx, gy)) / 10f);
        }

        // ---- walls from a kit (ArtSource/blender/maps/kit.py): a few interchangeable pieces a shape, w_<set>_<key>_<kind>~<n>, instead of a picture a tile. Only Bonfire Village has been looked over so far.
        static bool InKit(int x, int y) { string z = TerrainMap.ZoneId; return z == "perimeter" && x >= 106 && y >= 244 && x <= 152 && y <= 290 || z == TierMaps.PerimeterTestZone && x >= 22 && y >= 236 && x <= 66 && y <= 270; }      // the village on the old Tier 1 map and on the new Perimeter
        private static readonly Dictionary<(string, bool), Spr[]> _kit = new Dictionary<(string, bool), Spr[]>();   // today's picture (and whether it is a house's wall) -> the pieces that can stand for it; null = none
        /// <summary>The kit's piece for a wall or door drawn today as s, or null. The game's plank wall is two things: a house of logs, and round the village a palisade.</summary>
        static Spr KitSpr(Spr s, int x, int y)
        {
            if (_worn == null) return null;
            if (s.Name.StartsWith("w_plaster_", System.StringComparison.Ordinal)) return PlasterSpr(s, x, y);           // rendered houses, on every map that has them
            if (!InKit(x, y)) return null;
            bool house = false;
            if (_outside != null && s.Name.StartsWith("w_plank", System.StringComparison.Ordinal)) for (int dy = -1; dy <= 1 && !house; dy++) for (int dx = -1; dx <= 1; dx++) { var t = TileAt(x + dx, y + dy).Type; if (t != TileType.Solid && t != TileType.Door && t != TileType.DoorOpen && !_outside[(y + dy) * _w + x + dx]) { house = true; break; } }
            Spr[] of; lock (_kit) if (!_kit.TryGetValue((s.Name, house), out of)) _kit[(s.Name, house)] = of = KitPieces(s.Name, house);
            if (of == null) return null;
            int n = of.Length, pick = (int)(H01(x, y, 77) * n); if (n > 2 && ((x + y) & 1) == 0 && pick == (int)(H01(x - 1, y, 77) * n)) pick = (pick + 1) % n;   // two alike side by side now and then, never three
            return of[pick];
        }
        /// <summary>The plaster set (maps/plaster.py) for one of today's w_plaster_ pictures: the same height, thickness and shape, so roofs, sight and collision stay. Null when the map did not load it.</summary>
        static Spr PlasterSpr(Spr s, int x, int y)
        {
            string half = s.Name.EndsWith("_dooropen", System.StringComparison.Ordinal) && _look[y * _w + x] is string l && l.StartsWith("dx_", System.StringComparison.Ordinal) ? DoorFace(l) : null;     // today's art has one open picture for every door; a pair needs its two halves
            string name = half != null && (half.EndsWith("_l") || half.EndsWith("_r")) ? half.EndsWith("_l") ? s.Name + "_l" : s.Name + "_r" : s.Name;
            if (name.EndsWith("_worn", System.StringComparison.Ordinal) && H01(x, y, 79) < 0.55f) name = name.Substring(0, name.Length - 4) + "0";      // render comes off here and there, not on every other tile
            Spr[] of; lock (_kit) if (!_kit.TryGetValue((name, false), out of)) _kit[(name, false)] = of = PlasterPieces(name, half);
            if (of == null) return null; if (of.Length == 36) return of[(int)(H01(x / 4, y / 3, 81) * 3f) * 12 + y % 3 * 4 + x % 4];      // the open attic of a big ruin: a scene of 4 x 3 tiles, three layouts
            bool down = s.Name.StartsWith("w_plaster_5_", System.StringComparison.Ordinal); int at = down ? y + (int)(H01(x, 0, 77) * 11f) : x + (int)(H01(0, y, 77) * 11f), p = Row[at % 11] % of.Length;
            return of[of.Length > 3 && p == 0 && H01(x, y, 78) < 0.3f ? 3 : p];
        }
        static Spr[] PlasterPieces(string name, string half)
        {
            var q = name.Split('_'); string key = q[2], kind = string.Join("_", q, 3, q.Length - 3); int m = int.Parse(key.Split('c')[0]); if (!_skin.ContainsKey("w_plaster_10_0~0")) return null;
            Spr[] All(string k, string kd) { var l = new List<Spr>(); while (_skin.TryGetValue($"w_plaster_{k}_{kd}~{l.Count}", out var p)) l.Add(p); return l.Count > 0 ? l.ToArray() : null; }
            string plain = (m & 10) == 0 && m != 0 ? "5" : (m & 1) != 0 ? "11c9" : "10";
            if (kind.StartsWith("dooropen_")) kind = half + "_open"; else if (kind == "worn") return All(key, "flaked") ?? All(key, "0");
            return All(key, kind) ?? (kind == "0" || kind == "ruin" || kind == "crack" ? null : All(plain, kind)) ?? (kind.Contains("door") || kind.StartsWith("x_") ? kind.EndsWith("_open") ? All(plain, "dooropen") : All(plain, "door") : null) ?? All(key, "0");
        }
        static Spr[] KitPieces(string name, bool house)
        {
            var q = name.Split('_'); if (q.Length < 4) return null; string kind = string.Join("_", q, 3, q.Length - 3);
            string set = q[1] == "plank" ? house ? "house" : "fence" : q[1] == "metal" ? "shack" : q[1] == "slab" || q[1] == "container" ? q[1] : null; if (set == null) return null;
            kind = kind == "window" || kind == "crack" || kind == "dooropen" ? kind : kind.Contains("door") || kind.StartsWith("x_") ? "door" : "0";
            Spr[] All(string stem) { var l = new List<Spr>(); while (_skin.TryGetValue(stem + "~" + l.Count, out var p)) l.Add(p); return l.Count > 0 ? l.ToArray() : null; }
            int mask = int.Parse(q[2].Split('c')[0]);
            return All($"w_{set}_{q[2]}_{kind}") ?? (kind == "crack" ? null : kind == "0" ? null : All($"w_{set}_{((mask & 10) != 0 || mask == 0 ? 10 : 5)}_{kind}")) ?? All($"w_{set}_{q[2]}_0");   // openings and holes are modelled in straight walls
        }

        /// <summary>The roof modelled for a building (its outer walls' north-west tile and size), or null. Its pivot is that corner on the ground.</summary>
        public static Spr RoofPic(int x, int y, int w, int h) => _worn != null && _skin.TryGetValue($"roof_at_{x}_{y}_{w}_{h}", out var s) ? s : null;
        /// <summary>A roof picture's pixels, bottom row first (Unity's order).</summary>
        public static Color32[] RoofPixels(Spr s) { var c = new Color32[s.W * s.H]; for (int j = 0; j < s.H; j++) for (int i = 0; i < s.W; i++) c[(s.H - 1 - j) * s.W + i] = At(s, i, j); return c; }

        /// <summary>A built wall or door modelled for its own place on the map (a house made as one model and cut a picture a tile), or null.</summary>
        static Spr PlaceSpr(int x, int y, bool open) => _worn != null && _skin.TryGetValue($"w_at_{x}_{y}" + (open ? "_open" : ""), out var s) ? s : null;
        /// <summary>A piece of furniture with a picture for this one place (the medic's chest with its cross), only while that same piece stands there; or null.</summary>
        static Spr PlaceProp(Spr s, int x, int y) => _worn != null && _skin.TryGetValue($"{s.Name}_at_{x}_{y}", out var own) ? own : null;

        /// <summary>The ground's normal map, same size and row order as ComposeGround: per pixel, the floor's tile normal (flat where there is none). Null when the skin is off.</summary>
        public static Color32[] ComposeGroundNormals()
        {
            if (!SkinOn) return null;
            lock (Gate)
            {
                var tiles = new Spr[GroundName.Length];
                for (int i = 0; i < tiles.Length; i++) _skin.TryGetValue("g_" + GroundName[i] + "_pl", out tiles[i]);
                int W = _w * Px, H = _h * Px; var px = new Color32[W * H]; var flat = new Color32(128, 128, 255, 255);
                System.Threading.Tasks.Parallel.For(0, H, gy =>
                {
                    for (int gx = 0; gx < W; gx++)
                    {
                        int cell = gy / Px * _w + gx / Px; var t = _buried[cell] || _core[cell] ? null : tiles[(int)(_uniform[cell] ? _ground[cell] : GroundPx(gx, gy))];
                        px[(H - 1 - gy) * W + gx] = t == null ? flat : NormalAt(t, gx % t.W, gy % t.H);
                    }
                });
                return px;
            }
        }
        private static Color32 NormalAt(Spr s, int x, int y) => s.NSrc[(s.SrcH - 1 - (s.Y + y)) * s.SrcW + s.X + x];

        // ---- the rock as it is DRAWN in the Blender version: curved, so walking and bullets ask this and not only the tile. Same numbers as ArtSource/blender/skin.py rock_field.
        const float RockSoft = 11f, RockWarp = 3f, RockLap = 5f;
        public static bool RockOn => Blender && TerrainMap.ZoneId == SkinZone;
        static bool Rocky(int x, int y)
        {
            if (x < 0 || y < 0 || x >= TerrainMap.Width || y >= TerrainMap.Height) return true;
            var t = TerrainMap.Tiles[y, x];
            return t != null && (t.Type == TileType.Solid && t.Look == "cliff" || t.Type == TileType.Door || t.Type == TileType.DoorOpen);
        }
        static float Ramp01(float u) { float k = Mathf.Clamp01(0.5f + u / (2f * RockSoft)); return k * k * (3f - 2f * k); }
        /// <summary>Is the point (in tiles; y grows south) inside the drawn rock?</summary>
        public static bool RockAt(float tx, float ty)
        {
            if (HoldsProp((int)Mathf.Floor(tx), (int)Mathf.Floor(ty))) return false;   // the rock never laps onto a tile with something standing on it
            if (Bulkhead((int)Mathf.Floor(tx), (int)Mathf.Floor(ty))) return true;   // the concrete collar is square: its whole tile is solid, as drawn
            float x = tx * 16f, y = ty * 16f;
            float x2 = x + RockWarp * (Mathf.Sin(y / 23f) + 0.6f * Mathf.Sin(y / 9f + x / 31f)), y2 = y + RockWarp * (Mathf.Sin(x / 27f) + 0.6f * Mathf.Sin(x / 11f + y / 29f));
            int ti = Mathf.FloorToInt(x2 / 16f), tj = Mathf.FloorToInt(y2 / 16f); float f = 0f;
            for (int j = tj - 1; j <= tj + 1; j++)
                for (int i = ti - 1; i <= ti + 1; i++)
                    if (Rocky(i, j)) f += (Ramp01(16f * (i + 1) - x2) - Ramp01(16f * i - x2)) * (Ramp01(16f * (j + 1) - y2) - Ramp01(16f * j - y2));
            if (f < 0.5f) return false;
            int cx = Mathf.FloorToInt(tx), cy = Mathf.FloorToInt(ty);
            if (Rocky(cx, cy)) return !(cx >= 0 && cy >= 0 && cx < TerrainMap.Width && cy < TerrainMap.Height && TerrainMap.Tiles[cy, cx]?.Type == TileType.DoorOpen);   // an open door is a way through
            for (int j = cy - 1; j <= cy + 1; j++)                          // on an open tile: only RockLap px in from a rock neighbour, so no way through is pinched
                for (int i = cx - 1; i <= cx + 1; i++)
                {
                    if (!Rocky(i, j)) continue;
                    float dx = x - Mathf.Clamp(x, 16f * i, 16f * (i + 1)), dy = y - Mathf.Clamp(y, 16f * j, 16f * (j + 1));
                    if (dx * dx + dy * dy <= RockLap * RockLap) return true;
                }
            return false;
        }
    }
}
