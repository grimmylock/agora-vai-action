// Batch 30: the 3/4 world renderer's art side. Replaces TerrainArt's "one 16x16 sprite per tile,
// all baked flat" with two layers:
//   - GROUND: one composed texture per zone - 64x64 tileable floors blended with a domain-warped
//     border (no straight tile edges between grass/dirt/asphalt), water banks, line flats (rails,
//     road paint, trenches), scattered decals, and the baked shadows of everything standing;
//   - STANDING: walls, masses, trees, cars, crates... as separate sprites (Standing) that the view
//     y-sorts with the units, so you walk behind a tree or a wall and in front of it.
// Walls are per-cell autotiles in 3/4 (cap + front face, ArtSource/world/walls.py); a wall's front
// face sits on its own cell and its cap rises H px above, over the cell behind it.
// Art: Resources/Sprites/world_atlas.bytes (png) + world_atlas_meta.txt (ArtSource/world/pack.py).
// No atlas = TacticalGridView keeps the old TerrainArt path.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class WorldArt
    {
        public const int Px = 16;
        public const int SortBase = 100;      // ground stuff below this; standing things = SortBase + foot pixel row
        public const int SortTop = 32000;     // smoke, tracers, muzzle flashes: over everything

        public sealed class Spr { public string Name; public bool[] Solid; public int X, Y, W, H, PvX, PvY, ShW, ShH, ShDx, ShDy; public bool Tall;
            /// <summary>Double-density art: S = 2 means each sprite pixel is half a map pixel (W, H, PvX, PvY are in sprite pixels; ShW.. stay in map pixels). MW/MH = size in map pixels.</summary>
            public int S = 1; public int MW => W / S; public int MH => H / S; internal FloorMat Mat; internal Color32[] Src, NSrc; internal int SrcW, SrcH; internal Spr Like; internal Texture2D Tex, Nrm; }   // Like: of a Blender picture, the atlas sprite it stands in for (its sun shadow is cut from the atlas)
              // Mat: its continuous-floor recipe (WorldArt.Floors.cs), set by PrimeFloors

        /// <summary>One standing sprite: its pivot (ground contact) in map pixels, y down.</summary>
        public struct Standing
        {
            public Spr Spr; public int X, Y; public int CellX, CellY; public bool Fades; public int SortOff;   // SortOff: draws as if its foot were that many px higher (flat things you walk on: units stand over them)
            public int Sort => SortBase + Y + SortOff;
            public int Left => X - Spr.PvX / Spr.S;
            public int Top => Y - Spr.PvY / Spr.S;
        }

        private static bool _loaded;
        private static Color32[] _atlas;
        private static int _aw, _ah;
        private static readonly Dictionary<string, Spr> _spr = new Dictionary<string, Spr>();
        private static readonly Dictionary<string, int> _variants = new Dictionary<string, int>();   // "p_tree" -> 4
        public static Texture2D AtlasTexture { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCaches() { _loaded = false; _atlas = null; AtlasTexture = null; _spr.Clear(); _variants.Clear(); _sprites.Clear(); lock (_joined) _joined.Clear(); _doorFrames.Clear(); _synth.Clear(); _boxFrames.Clear(); _skin = null; _skins.Clear(); _worn = _asked = _loading = null; _skinSteps = null; _rockTail.Clear(); _kit.Clear(); _conc = false; _concTiles = null; _placeFloors = new PlacedFloor[32]; SkinOn = false; Blender = false; NormalsPass = false; }

        public static bool Ready { get { Load(); return _atlas != null; } }

        private static void Load()
        {
            if (_loaded) return;
            _loaded = true;
            var png = Resources.Load<TextAsset>("Sprites/world_atlas");
            var meta = Resources.Load<TextAsset>("Sprites/world_atlas_meta");
            if (png == null || meta == null) { Debug.LogError($"[WorldArt] world art OFF (flat fallback): Resources/Sprites/world_atlas{(png == null ? ".bytes" : "_meta.txt")} did not load - reimport Assets/Resources/Sprites"); return; }   // 2026-12-16 (Yan's flat-looking menu): say why, once
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(png.bytes)) { Debug.LogError($"[WorldArt] world art OFF (flat fallback): world_atlas.bytes ({png.bytes.Length} bytes) is not a readable PNG - reimport Assets/Resources/Sprites"); return; }
            tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp;
            _atlas = tex.GetPixels32(); _aw = tex.width; _ah = tex.height;
            AtlasTexture = tex;
            foreach (var raw in meta.text.Split('\n'))
            {
                if (!(Parse(raw) is Spr s)) continue;
                _spr[s.Name] = s;
                int us = s.Name.LastIndexOf('_');
                if (us > 0 && int.TryParse(s.Name.Substring(us + 1), out int v))
                {
                    string b = s.Name.Substring(0, us);
                    _variants[b] = System.Math.Max(_variants.TryGetValue(b, out int n) ? n : 0, v + 1);
                }
            }
        }

        private static Spr Parse(string line)
        {
            var f = line.Trim().Split(' ');
            if (f.Length < 12) return null;
            int I(int k) => int.Parse(f[k]);
            return new Spr { Name = f[0], X = I(1), Y = I(2), W = I(3), H = I(4), PvX = I(5), PvY = I(6), ShW = I(7), ShH = I(8), ShDx = I(9), ShDy = I(10), Tall = f[11] == "1", S = f.Length > 12 && int.TryParse(f[12], out int sc) && sc > 1 ? sc : 1 };
        }

        public static Spr Get(string name) { Load(); if (name == null) return null; if (_worn != null && _skin.TryGetValue(name, out var k)) return k; return _spr.TryGetValue(name, out var s) ? s : null; }
        /// <summary>The two other pictures of something that moves in place (a tree in the wind, a flame), or null.</summary>
        public static Spr Sway(int k, Spr s) => Get("sway" + k + "_" + s.Name) ?? (s.Name.StartsWith("p_hive_", StringComparison.Ordinal) ? RoomPic("sway" + k + "_" + s.Name) : null);

        /// <summary>variant k of "p_tree" style families (k wraps), or the exact name.</summary>
        private static Spr Pick(string family, float roll)
        {
            if (family == null) return null;
            if (_variants.TryGetValue(family, out int n)) return Get(family + "_" + System.Math.Min(n - 1, (int)(roll * n)));
            return Get(family);
        }

        /// <summary>Loose props that lie in heaps and fields: their drawing comes from the tile's position, not a dice roll, so it never clumps and is the same for every player and after a reload.</summary>
        public static readonly string[] SpreadProps = { "rubble", "rock", "stones", "tires", "bush", "redbush", "brush", "debris", "reeds", "pillar", "lamp", "rockfall", "rockfall_on", "roots", "cables", "trash", "engine", "machine", "rustbarrel", "pipe", "pipepost", "floorpipe", "pipes", "jersey", "jersey_v", "jersey_c", "block", "block_v", "block_c", "pine", "tree", "redtree", "sandbags", "sandbags_v", "sandbags_c", "logs", "logs_v", "logs_c", "fence", "fence_torn", "fence_end", "fence_v" };
        /// <summary>A lattice: with 13 or more drawings, any 5x5 tiles hold each at most twice.</summary>
        public static int TilesWide(int spriteWidth) => System.Math.Max(1, (spriteWidth + 16) / 32);   // of a double-density prop: a tile more than half covered counts
        private static Spr WreckOfWidth(int tiles, float roll)
        {
            // Like: a Blender wreck counts as wide as today's drawing of it; its own picture is wider by its shadow
            if (!_variants.TryGetValue("p_wreck", out int n)) return null;
            int count = 0; for (int i = 0; i < n; i++) if (Get("p_wreck_" + i) is Spr c && TilesWide((c.Like ?? c).W) == tiles) count++;
            int pick = (int)(roll * count);
            for (int i = 0; i < n; i++) if (Get("p_wreck_" + i) is Spr c && TilesWide((c.Like ?? c).W) == tiles && pick-- == 0) return c;
            return null;
        }
        public static int SpreadIndex(int x, int y, int n) => ((x + 5 * y) % n + n) % n;
        private static Spr PickAt(string family, string look, int x, int y)
            => System.Array.IndexOf(SpreadProps, look) >= 0 && _variants.TryGetValue(family, out int n) ? Get(family + "_" + SpreadIndex(x, y, n)) : Pick(family, H01(x, y, 3));

        // sprite px, y counted from the sprite's top
        private static Color32 At(Spr s, int x, int y)
        {
            if (s.Src != null && s.Src.Length == 0) return default;      // a room's sheet in Unity: its pixels are on the card only (s.Solid says where it covers)
            var c = s.Src == null ? _atlas[(_ah - 1 - (s.Y + y)) * _aw + s.X + x] : s.Src[(s.SrcH - 1 - (s.Y + y)) * s.SrcW + s.X + x];
            if (!NormalsPass || c.a == 0) return c;
            if (s.NSrc == null) return new Color32(128, 128, 255, c.a);
            var n = NormalAt(s, x, y); n.a = c.a; return n;
        }
        /// <summary>The sprite as seen on the 16 px map grid (masks, lights, harness blits): a double-density sprite is sampled one pixel in S.</summary>
        private static Color32 AtM(Spr s, int x, int y) => s.S == 1 ? At(s, x, y) : At(s, x * s.S + s.S / 2, y * s.S + s.S / 2);

        /// <summary>Is the sprite drawn at (x, y), in map pixels from its top-left? (Sprites built at run time, "o:", count as filled.)</summary>
        public static bool SolidAt(Spr s, int x, int y)
            => s.Solid != null ? x >= 0 && y >= 0 && x < s.MW && y < s.MH && s.Solid[(s.Y + y * s.S + s.S / 2) / 4 * (s.SrcW / 4) + (s.X + x * s.S + s.S / 2) / 4]
               : x >= 0 && y >= 0 && x < s.MW && y < s.MH && (s.Name.StartsWith("o:", StringComparison.Ordinal) || AtM(s, x, y).a >= 128);

        private static readonly Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
        /// <summary>Unity sprite for an atlas entry, pivot at its ground contact point (cached).</summary>
        public static Sprite SpriteOf(Spr s)
        {
            if (s == null || AtlasTexture == null) return null;
            if (_sprites.TryGetValue(s.Name, out var sp) && sp != null) return sp;
            if (s.Name.StartsWith("o:", StringComparison.Ordinal)) { (Spr spr, Color32[] px) o; bool have; lock (_grownLock) have = _synth.TryGetValue(s.Name, out o); if (have) return _sprites[s.Name] = Bake(o.px, o.spr); }
            if (s.Name.StartsWith("g:", StringComparison.Ordinal)) { var gs = GrownStrip(s); if (gs != null) return gs[Math.Min(_growthFrame, gs.Length - 1)]; }   // a grown wall: its pictures are made here, on the main thread
            var rect = new Rect(s.X, (s.Src == null ? _ah : s.SrcH) - s.Y - s.H, s.W, s.H);
            var pivot = new Vector2((s.PvX + 0.5f) / s.W, (s.H - s.PvY - 1f) / s.H);
            sp = s.Src == null || ProbeNoSecondary ? Sprite.Create(s.Src == null ? AtlasTexture : s.Tex, rect, pivot, Px * s.S, 0, SpriteMeshType.FullRect)
                : Sprite.Create(s.Tex, rect, pivot, Px * s.S, 0, SpriteMeshType.FullRect, Vector4.zero, false, new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = s.Nrm } });
            _sprites[s.Name] = sp;
            return sp;
        }

        // ------------------------------------------------------------------ classification
        private static readonly HashSet<string> BuiltWall = new HashSet<string> { "wall", "plaster", "stucco", "slab", "brick", "concrete", "gothic", "hull", "metal", "plank", "driftwood", "container" };   // Batch 101: containers fill their rectangle like a wall block
        private static readonly HashSet<string> Mass = new HashSet<string> { "cliff", "sandstone", "foliage", "redfoliage", "junk" };
        private static readonly HashSet<string> Lines = new HashSet<string> { "cablerun", "piperun", "rail", "rail_v", "roadline", "trench", "boardwalk" };
        // 2026-12-25 (Yan: "not have more than 2 repeat itself near each other"): marks that lie in fields take their drawing from the tile, not a dice roll. The same rule and name as the props' (claude/project-thread-0j8ll5).
        static readonly string[] SpreadDecals = { "clawmarks", "oldblood", "oldbones" };
        static readonly HashSet<string> Wired = new HashSet<string> { "genset", "part", "jbox", "serverrack", "gunmount", "switchgear", "battery", "transformer", "pumpset", "mimic", "turbine3" }, Piped = new HashSet<string> { "genset", "part", "nutrient", "tank", "vatsmall", "pumpset", "valve", "turbine0" };
        /// <summary>The sides (1 north, 2 east, 4 south, 8 west) on which a cable channel or a pipe goes on past its own tiles: into a machine it feeds, or straight on into a wall, under a door, into deep water.</summary>
        public static int RunMask(int x, int y, string run)
        {
            int m = 0; for (int k = 0; k < 4; k++)
            {
                int dx = k == 1 ? 1 : k == 3 ? -1 : 0, dy = k == 0 ? -1 : k == 2 ? 1 : 0; var t = TileAt(x + dx, y + dy);
                if ((run == "cablerun" ? Wired : Piped).Contains(t.Look ?? "") || (t.Type == TileType.Solid || t.Type == TileType.Door || t.Type == TileType.DoorOpen || t.Look == "deepwater") && TileAt(x - dx, y - dy).Look == run) m |= 1 << k;
            }
            return m;
        }
        /// <summary>How a cable channel or a pipe goes on under the machine standing on (x, y): to the middle of the machine's own tile, right through the tiles it merely covers ("part"), two deep. So no gap shows round a picture smaller than the tiles it blocks.</summary>
        public static int UnderMask(int x, int y, string run)
        {
            string look = TileAt(x, y).Look; if (look == null || !(run == "cablerun" ? Wired : Piped).Contains(look)) return 0;
            int m = 0; for (int k = 0; k < 4; k++)
            {
                int dx = k == 1 ? 1 : k == 3 ? -1 : 0, dy = k == 0 ? -1 : k == 2 ? 1 : 0; string next = TileAt(x + dx, y + dy).Look;
                if (next == run || look == "part" && next == "part" && TileAt(x + 2 * dx, y + 2 * dy).Look == run) m |= 1 << k | (look == "part" ? 1 << (k + 2) % 4 : 0);
            }
            return m;
        }
        public static bool IsDecal(string l) => l != null && Decal.Contains(l);   // Batch 103: props roll over decals
        private static readonly HashSet<string> Decal = new HashSet<string> { "cablerun", "piperun", "floordrain", "puddle", "bones", "tallgrass", "flowers", "blood", "splat", "bloodtrail", "grime", "scorch", "papers", "glass", "oil", "litter", "clawmarks", "oldblood", "oldbones", "skygrate" };
        private static readonly HashSet<string> Natural = new HashSet<string> { "tree", "pine", "deadtree", "redtree", "bush", "redbush", "rock", "reeds", "brush", "stones", "debris", "rubble", "scrap", "logs", "tires" };

        private static string _zone;
        private static bool _interior;          // caves, labs, tunnels: solid rock beyond the walls is darkness
        private static ZoneTheme _theme;
        private static int _seed, _w, _h;
        private static string[] _look;          // per cell: ObjectLook
        private static GroundType[] _ground;
        private static bool[] _uniform, _buried, _core;

        // a steel catwalk standing in the water (the Depths' flooded levels; Yan: "walk in platforms ... all rusted up and maybe with some
        // moss", "without the guard-rails for better scare factor"): under the deck's south edge its frame beam, legs every two tiles going
        // down into the water with X-bracing between them and rust at the waterline, the deck's shadow on the water
        static readonly Color32 StL = new Color32(0x7a, 0x81, 0x84, 255), StM = new Color32(0x5c, 0x62, 0x65, 255), StD = new Color32(0x45, 0x4a, 0x4d, 255),
                                StK = new Color32(0x26, 0x29, 0x2b, 255), RuD = new Color32(0x3e, 0x25, 0x19, 255), RuM = new Color32(0x5a, 0x35, 0x24, 255),
                                Glint = new Color32(0x4f, 0x64, 0x58, 255);
        static Color32 UnderDeck(Color32 water, int gx, int py)
        {
            if (py == 0) return StM; if (py == 1) return StD; if (py == 2) return StK;               // the frame beam's face
            if (py > 12) return py == 13 && (gx & 31) is >= 3 and <= 7 ? Glint : water;           // a ripple round each leg
            int lx = gx & 31;
            if (lx >= 4 && lx <= 6) return py > 9 ? (lx == 4 ? RuM : RuD) : lx == 4 ? StM : lx == 5 ? StD : StK;   // a leg, rusted at the waterline
            float t = (py - 3) / 9f; int a = 7 + (int)(t * 23), b = 30 - (int)(t * 23);            // the X-brace between this leg and the next
            if (Mathf.Abs(lx - a) <= 0 || Mathf.Abs(lx - b) <= 0) return py > 9 ? RuD : StK;
            return Mul(water, 0.6f);                                                               // the deck's shadow
        }
        static readonly Color32 Ru0 = new Color32(0x3e, 0x25, 0x19, 255), Ru1 = new Color32(0x5a, 0x35, 0x24, 255), Ru2 = new Color32(0x77, 0x48, 0x2e, 255),
                                Mo0 = new Color32(0x3a, 0x44, 0x28, 255), Mo1 = new Color32(0x4c, 0x58, 0x33, 255);
        /// <summary>Rust in patches and moss where it stays wet, on the steel (never on the slots, where the water shows through).</summary>
        static Color32 Rusty(Color32 c, float rust, float moss, float speck)
        {
            int lum = c.r + c.g + c.b; if (lum < 90) return c;                                     // a slot: the water below
            if (moss > 0.74f) return moss > 0.82f || lum < 200 ? Mo0 : Mo1;
            if (rust > 0.68f || rust > 0.62f && speck < 0.4f) return rust > 0.8f ? Ru0 : lum > 250 ? Ru2 : Ru1;
            return c;
        }
        static Color32 DeckEdge(Color32 c, int cx, int cy, int pxl, int py)
        {
            bool W(int x, int y) => x >= 0 && y >= 0 && x < _w && y < _h && _ground[y * _w + x] == GroundType.Water;
            if (py == 0 && W(cx, cy - 1)) return StL;                                              // the lit back edge
            if ((pxl == 0 && W(cx - 1, cy)) || (pxl == Px - 1 && W(cx + 1, cy))) return StK;      // the side rails of the frame
            return c;
        }

        // the face of a raised platform over deep water (the Depths' flooded levels)
        static readonly Color32 PlatTop = new Color32(0x7a, 0x7d, 0x78, 255), PlatFace = new Color32(0x4a, 0x4d, 0x49, 255), PlatFoot = new Color32(0x14, 0x1a, 0x18, 255);
        private static string LookAt(int x, int y) => x < 0 || y < 0 || x >= _w || y >= _h ? null : _look[y * _w + x];
        private static TerrainTile TileAt(int x, int y) => x < 0 || y < 0 || x >= _w || y >= _h ? new TerrainTile() : TerrainMap.Tiles[y, x] ?? new TerrainTile();   // (a "part" on the map edge asks past it)

        /// <summary>A wall/mass cell, or a closed door (they join walls). Open doors break the wall line.</summary>
        /// <summary>2026-11-10 (Yan: "every object is placed facing the camera, it doesn't look natural"): furniture whose look has back and side sprites (`p_<look>_fn / _fe / _fw`, ArtSource/world/props_v2.py
        /// FACINGS). Its back goes against the wall beside it: a wall to the north = the drawn front faces the camera (the default sprite, null); a wall to the south = it faces north ("n": we see its back);
        /// a wall to the west = it faces east ("e": its side); a wall to the east = "w". Free-standing pieces (no wall beside them) get a stable pick by position.</summary>
        static readonly HashSet<string> FacingProps = new HashSet<string> { "lockers", "desk", "cabinet", "console", "machine", "odesk", "opc", "ochair", "ofile", "oshelf", "osofa" };
        static readonly HashSet<string> SideFacing = new HashSet<string> { "lockers", "desk", "cabinet" };   // pieces with side views; the console and the lathe only have a back view (their sides did not read)
        private static string Facing(int x, int y, string look)
        {
            if (Wallish(x, y - 1)) return null;
            if (Wallish(x, y + 1)) return "n";
            bool side = SideFacing.Contains(look); int row = y * _w;
            if (!side) while (x > 0 && _look[row + x - 1] == look) x--;      // a row faces one way, as its west end does (2026-12-31: one bank of consoles showed fronts and backs mixed) ...
            for (int e = x; !side && e < _w && _look[row + e] == look; e++) if (y + 1 < _h && _look[row + _w + e] == "ochair_fn") return null;      // ... and towards the chairs in front of it
            if (Wallish(x - 1, y)) return side ? "e" : (H01(x, y, 62) < 0.5f ? null : "n");   // a piece with no side view turns its front or its back to the room
            if (Wallish(x + 1, y)) return side ? "w" : (H01(x, y, 62) < 0.5f ? null : "n");
            float r = H01(x, y, 61);
            return r < 0.5f ? null : (!side || r < 0.75f) ? "n" : r < 0.88f ? "e" : "w";   // mostly front or back: a slim side view in open floor reads oddly
        }

        private static bool Wallish(int x, int y)
        {
            if (x < 0 || y < 0 || x >= _w || y >= _h) return true;
            var t = TerrainMap.Tiles[y, x];
            if (t == null) return false;
            if (t.Type == TileType.Door) return true;
            string l = _look[y * _w + x];
            if (t.Type == TileType.DoorOpen) return l != "door_broken";   // 2026-12-05 (Yan: "when opening doors the walls bug-out"): an opened door still holds its wall (its _dooropen piece), so the walls beside it must not turn into end caps
            return t.Type == TileType.Solid && l != null && (BuiltWall.Contains(l) || Mass.Contains(l) || l == "window" || l == "metaldoor");
        }

        private static int WallMask(int x, int y) =>
            (Wallish(x, y - 1) ? 1 : 0) | (Wallish(x + 1, y) ? 2 : 0) | (Wallish(x, y + 1) ? 4 : 0) | (Wallish(x - 1, y) ? 8 : 0);

        /// <summary>Batch 127 (Yan: "we need some natural shapes"): a mass cell's mask, open towards a core cell too (drawn as forest
        /// floor with trees), so the canopy's edge round a wood is wavy and rounded there, not a straight line along the cells.</summary>
        private static int MassMask(int x, int y)
        {
            bool Core(int a, int b) => a >= 0 && b >= 0 && a < _w && b < _h && _core[b * _w + a];
            int m = WallMask(x, y);
            if (_look[y * _w + x] != "foliage" && _look[y * _w + x] != "redfoliage") return m;   // a cliff's or scrap heap's top is the same surface as its core
            if (Core(x, y - 1)) m &= ~1;
            if (Core(x + 1, y)) m &= ~2;
            if (Core(x, y + 1)) m &= ~4;
            if (Core(x - 1, y)) m &= ~8;
            return m;
        }

        /// <summary>Built walls: the NESW mask plus, for solid blocks, which corners are filled
        /// ("15c15" = a cell inside a block, drawn as roof) - names match ArtSource/world/walls.py.</summary>
        private static string WallKey(int x, int y)
        {
            int m = WallMask(x, y), c = 0;
            if ((m & 3) == 3 && Wallish(x + 1, y - 1)) c |= 1;
            if ((m & 6) == 6 && Wallish(x + 1, y + 1)) c |= 2;
            if ((m & 12) == 12 && Wallish(x - 1, y + 1)) c |= 4;
            if ((m & 9) == 9 && Wallish(x - 1, y - 1)) c |= 8;
            return c == 0 ? m.ToString() : m + "c" + c;
        }

        /// <summary>Interior zones: a wall cell with wall all around - deep rock, drawn as darkness.</summary>
        /// <summary>Batch 98: underground, the inside of a thick wall between rooms - a plain concrete top, no wall piece.</summary>
        private static bool[] _slab, _earth;
        private static readonly HashSet<string> SlabWall = new HashSet<string> { "concrete", "gothic", "metal", "hull", "plaster" };   // built labs; brick-lined tunnels and rock stay dark
        private static bool Slab(int x, int y)
        {
            if (_conc || !_interior || Buried(x, y) || TerrainMap.Tiles[y, x]?.Type != TileType.Solid || !SlabWall.Contains(_look[y * _w + x] ?? "")) return false;
            return WallMask(x, y) == 15;   // walled on all four sides: no face shows, only the top (not a tar roof underground)
        }

        private static bool Buried(int x, int y)
        {
            if (!_interior) return false;
            for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (!Wallish(x + dx, y + dy)) return false;
            // Batch 98: a thick wall between two rooms (open within 6 tiles on both sides) is a partition, drawn as wall top;
            // only rock beyond the building stays dark (the Foundry's walls between rooms were black voids)
            // 2026-11-10 (Yan: "some of the created dungeons have weird out of place blocks, like the generation got confused"; then "the right still has problems"):
            // the old rule (open floor within 2-6 tiles on BOTH opposite sides) flipped cell by cell, so thick wall masses showed as grey chunks with stair-step edges and
            // black squares inside; a band of fixed reach (tried 4, then 2) still left diagonal stair-steps where it ends. Built walls (concrete, metal, hull, plaster) are
            // now ALWAYS a plain slab top, however thick, never dark: no edge to be ragged. Brick-lined tunnels and rock stay dark rock.
            if (SlabWall.Contains(_look[y * _w + x] ?? "")) return false;
            var t = TerrainMap.Tiles[y, x];
            return t != null && t.Type == TileType.Solid;
        }

        /// <summary>Overworld: a cliff / hedge / scrap cell deep inside its mass. Drawn as ground (rock top,
        /// forest floor, scrap) with trees, boulders or scrap standing on it, instead of one flat cap.</summary>
        private static bool MassCore(int x, int y)
        {
            if (_interior) return false;
            string l = LookAt(x, y);
            if (l == null || !Mass.Contains(l) || TerrainMap.Tiles[y, x]?.Type != TileType.Solid || _laid != null && l == "foliage") return false;
            for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (!Wallish(x + dx, y + dy)) return false;
            return true;
        }

        private static readonly Style SandTop = new Style { Ramp = Ramp("4a3926", "57442d", "654f34", "745c3b"), Cuts = new[] { 0.36f, 0.5f, 0.64f }, Big = 20, Mid = 6, SpeckA = Hex("9a7b4b"), SpeckB = Hex("2e2218"), DensA = .04f, DensB = .04f };   // 2026-12-08: the sand cave's rock mass (the Labyrinth)
        private static readonly Style RockTop = new Style { Ramp = Ramp("3d3e3f", "4a4b4b", "525353", "5c5d5c"), Cuts = new[] { 0.36f, 0.5f, 0.64f }, Big = 20, Mid = 6, SpeckA = Hex("6a6a68"), SpeckB = Hex("2c2d2e"), DensA = .04f, DensB = .04f };
        private static readonly Style ForestFloor = new Style { Ramp = Ramp("1E2A1C", "232f20", "283524", "2E3D26"), Cuts = new[] { 0.36f, 0.5f, 0.64f }, Big = 18, Mid = 6, SpeckA = Hex("3d3229"), SpeckB = Hex("18231d"), DensA = .05f, DensB = .04f };
        private static readonly Style RedFloor = new Style { Ramp = Ramp("2a1416", "321a19", "3a1f1c", "4a1e1e"), Cuts = new[] { 0.36f, 0.5f, 0.64f }, Big = 18, Mid = 6, SpeckA = Hex("524436"), SpeckB = Hex("1e1012"), DensA = .05f, DensB = .04f };
        private static readonly Style ScrapTop = new Style { Ramp = Ramp("3A2219", "4a2e20", "5E3524", "525C5E"), Cuts = new[] { 0.36f, 0.5f, 0.64f }, Big = 7, Mid = 3, SpeckA = Hex("86502E"), SpeckB = Hex("26292b"), DensA = .08f, DensB = .08f };

        /// <summary>The built material a window/door sits in: a neighbouring wall's, else plain brick.</summary>
        private static string HostMaterial(int x, int y)
        {
            foreach (var (dx, dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                string l = LookAt(x + dx, y + dy);
                if (l != null && BuiltWall.Contains(l)) return l;
            }
            if (_worn != null) for (int d = 2; d < 5; d++) foreach (int dx in new[] { -d, d }) { string far = LookAt(x + dx, y); if (far != null && BuiltWall.Contains(far)) return far; }      // Blender version: the middle one of three doors side by side stands in the same wall as its neighbours, not in brick
            return "wall";
        }

        private static float H01(int x, int y, int k) => ZoneThemes.Hash01(x, y, _seed + k);

        // ------------------------------------------------------------------ zone setup
        private static readonly object Gate = new object();   // a background sun re-bake vs. Begin / repaints

        public static void Begin(string zoneId) { lock (Gate) BeginLocked(zoneId); }
        private static void BeginLocked(string zoneId)
        {
            Load();
            _zone = zoneId; ChooseSkin(zoneId); _theme = ZoneThemes.For(zoneId); _interior = ZoneLayoutRecipes.IsInterior(zoneId); _seed = TerrainCanvas.Seed(zoneId ?? "x");
            _w = TerrainMap.Width; _h = TerrainMap.Height; _lat.Clear(); _wx1 = null; _gen++; _shade = null; SetSun();
            _look = new string[_w * _h]; _ground = new GroundType[_w * _h]; _uniform = new bool[_w * _h]; _buried = null; _core = null;
            LayBegin(zoneId); _held = null; for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) Refresh(x, y);
            if (_conc) ConcBegin();
            WoodShade();
            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                {
                    bool u = true; var g = _ground[y * _w + x];
                    for (int dy = -1; dy <= 1 && u; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = Mathf.Clamp(x + dx, 0, _w - 1), ny = Mathf.Clamp(y + dy, 0, _h - 1);
                            if (_ground[ny * _w + nx] != g) { u = false; break; }
                        }
                    _uniform[y * _w + x] = u;   // warp can't reach a different floor from here: skip it
                }
            _buried = new bool[_w * _h]; _core = new bool[_w * _h]; _slab = new bool[_w * _h];
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) { _buried[y * _w + x] = Buried(x, y); _core[y * _w + x] = MassCore(x, y); _slab[y * _w + x] = Slab(x, y); }
            FindOutside();
            _growth = null; _growthRes = null; var gp = GroundGrowth.For(zoneId);   // 2026-12-16: procedural ground growth (GroundGrowth.cs), a pure function of the map so every co-op peer bakes the same
            if (gp != null)
            {
                var gs = new bool[_w * _h]; var gl = new string[_w * _h]; var gf = new bool[_w * _h];
                for (int i = 0; i < gs.Length; i++) { var t = TileAt(i % _w, i / _w); gs[i] = t.Type == TileType.Solid; gl[i] = t.Look; gf[i] = _ground[i] != GroundType.Water && !_buried[i]; }
                _growthRes = GroundGrowth.Build(gp, _w, _h, gs, gl, gf, Px, _seed); _growth = _growthRes.Px; _growthFrame = 0; FreeGrownWalls(); _grownPx.Clear();
                if (ForceGrowthFrame > 0) { _growthRes.SetFrame(ForceGrowthFrame, _growth); _growthFrame = ForceGrowthFrame; }   // the harness renders one loop frame at a time
            }
        }
        private static uint[] _growth; private static GroundGrowth.Result _growthRes; private static int _growthFrame;
        public static int GrowthFrame => _growthFrame; public static int ForceGrowthFrame = -1;
        private static readonly Dictionary<string, Color32[][]> _grownPx = new Dictionary<string, Color32[][]>();   // top-down pixels per frame, for the harness Blit
        /// <summary>Harness render only (Tools/render): keep each grown wall's pixels for Blit. Off in the game.</summary>
        public static bool KeepGrownPx;
        // 2026-12-22: the old map's grown wall sprites and textures were just dropped (a leak on every visit to a grown dungeon)
        private static void FreeGrownWalls()
        {
            foreach (var strip in _grownWalls.Values) foreach (var sp in strip) if (sp != null) { if (sp.texture != null) UnityEngine.Object.Destroy(sp.texture); UnityEngine.Object.Destroy(sp); }
            _grownWalls.Clear(); lock (_grownLock) _grownData.Clear();
        }
        private static readonly Dictionary<string, Sprite[]> _grownWalls = new Dictionary<string, Sprite[]>();
        /// <summary>The animation strip of a wall tile the growth has crept up (null for any other sprite): the view swaps it with GrowthFrame.</summary>
        public static Sprite[] GrownStrip(Spr s)
        {
            if (s == null) return null;
            if (_grownWalls.TryGetValue(s.Name, out var a)) return a;
            Color32[][] frames; Spr like;
            lock (_grownLock) { if (!_grownData.TryGetValue(s.Name, out var d)) return null; frames = d.frames; like = d.like; }
            var strip = new Sprite[frames.Length];   // 2026-12-22: the Texture2Ds are made here (main thread only), from pixels the paint thread left behind
            for (int k = 0; k < strip.Length; k++) strip[k] = Bake(frames[k], like);
            lock (_grownLock) _grownData.Remove(s.Name);
            _grownWalls[s.Name] = strip; _sprites[s.Name] = strip[Math.Min(_growthFrame, strip.Length - 1)]; return strip;
        }
        private static readonly object _grownLock = new object();
        private static readonly Dictionary<string, (Color32[][] frames, Spr like)> _grownData = new Dictionary<string, (Color32[][], Spr)>();   // grown walls whose sprites are not made yet: pure data, safe to fill from a pool thread
        /// <summary>A plain wall in the growth's reach becomes a synthetic sprite "g:x,y:name" with one picture per loop frame; the original is returned when the growth does not touch it.</summary>
        private static Spr GrownWall(Spr s, int x, int y, bool prop = false)
        {
            var r = _growthRes; if (r == null || s.S != 1 || s.H <= (prop ? 4 : Px) || AtlasTexture == null) return s;
            float f = r.Field[y * _w + x]; if (f < (prop ? 0.2f : 0.12f)) return s;
            string key = (prop ? "g:p" : "g:") + x + "," + y + ":" + s.Name; var spr = new Spr { Name = key, X = s.X, Y = s.Y, W = s.W, H = s.H, PvX = s.PvX, PvY = s.PvY, ShW = s.ShW, ShH = s.ShH, ShDx = s.ShDx, ShDy = s.ShDy, Tall = s.Tall, S = s.S };
            lock (_grownLock)
            {
                if (_grownWalls.ContainsKey(key) || _grownData.ContainsKey(key)) return spr;
                var basePx = Pixels(s); var frames = new Color32[GroundGrowth.Frames][]; int face = prop ? s.H : s.H - Px;   // the cap (top 16 rows) stays bare
                for (int k = 0; k < frames.Length; k++)
                {
                    var px = (Color32[])basePx.Clone();   // no Unity call in here (it runs on pool threads too): the sprites come later, in GrownStrip
                    for (int j = s.H - face; j < s.H; j++) for (int i = 0; i < s.W; i++)
                    {
                        if (px[j * s.W + i].a == 0 && (prop || j < s.H - 3)) continue;   // a wall sprite may leave its last 3 rows clear: the grey ground showed as a line, so the growth fills them
                        uint u = GroundGrowth.WallPx(r.Look, prop ? Math.Min(1f, f * 1.3f) : f, x * Px + i, s.H - 1 - j, face, _seed, k);
                        if (u != 0) px[j * s.W + i] = new Color32((byte)(u >> 16), (byte)(u >> 8), (byte)u, 255);
                    }
                    frames[k] = px;
                }
                if (KeepGrownPx) _grownPx[key] = frames;
                _grownData[key] = (frames, s);
            }
            return spr;
        }
        /// <summary>2026-12-16: the growth's 3-frame loop. Rewrites only the animated pixels of the baked ground in place (and in the layer a re-bake reads), and only where a later pass (shadow, flat) has not changed them since the last frame. Returns the buffer rows touched so the caller re-uploads those bands.</summary>
        public static bool StepGrowth(Color32[] px, float time, out int rowLo, out int rowHi)
        {
            rowLo = rowHi = 0; var r = _growthRes; if (r == null || px == null || r.AnimIdx.Length == 0 || px.Length != r.Px.Length) return false;
            int k = (int)(time / GroundGrowth.FrameTime) % GroundGrowth.Frames; if (k < 0) k += GroundGrowth.Frames; if (k == _growthFrame) return false;
            int W = r.W, H = r.H, prev = _growthFrame; _growthFrame = k;
            for (int i = 0; i < r.AnimIdx.Length; i++)
            {
                int ix = r.AnimIdx[i], row = (H - 1 - ix / W) * W + ix % W; uint o = r.AnimCol[i * GroundGrowth.Frames + prev], n = r.AnimCol[i * GroundGrowth.Frames + k];
                _growth[ix] = n;
                var c = px[row]; if (c.r == (byte)(o >> 16) && c.g == (byte)(o >> 8) && c.b == (byte)o) px[row] = new Color32((byte)(n >> 16), (byte)(n >> 8), (byte)n, 255);
            }
            rowLo = H - 1 - r.RowHi; rowHi = H - 1 - r.RowLo; return true;
        }

        // Batch 97 (Yan: "walls look too neat for a decaying building"): the open air, flooded from outdoor ground through
        // gaps (not through walls or doors, open or shut). A house wall with no closed room on either side stands in a
        // roofless ruin and draws broken (w_<mat>_<key>_ruin). Underground there is no open air, so nothing is a ruin.
        private static bool[] _outside;
        private static readonly HashSet<string> Ruinable = new HashSet<string> { "wall", "plaster", "plank" };
        private static void FindOutside()
        {
            _outside = new bool[_w * _h];
            if (_interior) return;
            bool Open(int i) { var ty = TerrainMap.Tiles[i / _w, i % _w]?.Type ?? TileType.Empty; return ty != TileType.Solid && ty != TileType.Door && ty != TileType.DoorOpen; }
            var q = new Queue<int>();
            for (int i = 0; i < _w * _h; i++)
                if (Open(i) && !GroundKinds.Indoor(_ground[i])) { _outside[i] = true; q.Enqueue(i); }
            while (q.Count > 0)
            {
                int i = q.Dequeue(), x = i % _w, y = i / _w;
                foreach (int n in new[] { x > 0 ? i - 1 : -1, x < _w - 1 ? i + 1 : -1, y > 0 ? i - _w : -1, y < _h - 1 ? i + _w : -1 })
                    if (n >= 0 && !_outside[n] && Open(n)) { _outside[n] = true; q.Enqueue(n); }
            }
        }
        private static bool Ruined(int x, int y, string l)
        {
            if (_outside == null || _interior || !Ruinable.Contains(l)) return false;
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int nx = x + dx, ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= _w || ny >= _h) continue;
                var ty = TileAt(nx, ny).Type;
                if (ty != TileType.Solid && ty != TileType.Door && ty != TileType.DoorOpen && !_outside[ny * _w + nx]) return false;   // a closed room beside it
            }
            return true;
        }

        /// <summary>Re-reads one cell after it changed (door opened, cover destroyed).</summary>
        public static void Refresh(int x, int y, bool relight = true)
        {
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            _look[y * _w + x] = TerrainArt.ObjectLook(x, y, _theme);
            if (relight) Lighting.Invalidate(x, y);   // a prop moved, a wall broke: the lights round it must look again (not for water rising: it blocks no light)
            _ground[y * _w + x] = SkinOn && x > 0 && (_look[y * _w + x] == "light" || _look[y * _w + x] == "redlight") ? TileAt(x - 1, y).Ground : TileAt(x, y).Ground;   // a lamp's mark is not a hole in the slab
            if (_conc) _ground[y * _w + x] = ConcGround(x, y);
            if (_laid != null) LayRefresh(y * _w + x);
            if (PlaceSpr(x, y, true) != null && y > 0) _ground[y * _w + x] = TileAt(x, y - 1).Ground;   // a Blender house's open door is see-through: the room's floor runs on under it (the map has bare dirt there)
            if (SkinOn && _ground[y * _w + x] == GroundType.CaveFloor && DirtSpeck(x, y)) _ground[y * _w + x] = GroundType.Concrete;   // Blender map: a tile or three of dirt in a slab reads as a square patch
            if (_buried != null)
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        if (x + dx >= 0 && y + dy >= 0 && x + dx < _w && y + dy < _h)
                        {
                            _buried[(y + dy) * _w + x + dx] = Buried(x + dx, y + dy);
                            _core[(y + dy) * _w + x + dx] = MassCore(x + dx, y + dy);
                        }
        }

        /// <summary>A patch of 4 cave-floor tiles or fewer (walls not counted), so it is a speck in a slab and not a dirt floor.</summary>
        private static bool DirtSpeck(int x, int y)
        {
            var seen = new List<(int x, int y)> { (x, y) };
            for (int i = 0; i < seen.Count; i++)
                foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    var n = (x: seen[i].x + dx, y: seen[i].y + dy); var t = TerrainMap.GetTile(n.x, n.y);
                    if (t == null || t.Type == TileType.Solid || t.Ground != GroundType.CaveFloor || seen.Contains(n)) continue;
                    seen.Add(n); if (seen.Count > 4) return false;
                }
            return true;
        }

        // Batch 95 (Yan: "cover like this needs to be drawn sideways too"): a wall-like prop in a north-south run (same kind above
        // or below, none beside it) uses its _v sprite: the top running up the screen, a face only at the south end.
        private static readonly HashSet<string> Runs = new HashSet<string> { "sandbags", "jersey", "block", "logs", "fence", "fence_torn" };
        private static string RunFamily(string l) => l == "fence_torn" || l == "fence_v" ? "fence" : l;
        /// <summary>Furniture a little wider than its tile that stands in rows. Side by side the pictures cut into each other (Yan, 2026-12-31), so where a neighbour joins on, each is cut clean at the tile's edge: a row reads as one bank, its two ends keep their sides.</summary>
        static readonly HashSet<string> Rowed = new HashSet<string> { "console", "labbench", "labtable", "microscope", "goodsshelf", "jars", "kfridge_s", "ksink_s", "kstove_s", "kcounter_s" }, TwoWide = new HashSet<string> { "bench", "workbench", "boxstack" };
        /// <summary>For Tools/render (CLIP=1): how far a picture's solid part reaches left and right of its tile's middle, in map pixels.</summary>
        internal static (float left, float right) Reach(Spr s)
        {
            var src = s.Src ?? _atlas; int sw = s.Src == null ? _aw : s.SrcW, sh = s.Src == null ? _ah : s.SrcH, lo = int.MaxValue, hi = -1;
            for (int py = 0; py < s.H; py++) for (int px = 0; px < s.W; px++) if (src[(sh - 1 - (s.Y + py)) * sw + s.X + px].a > 250) { if (px < lo) lo = px; if (px > hi) hi = px; }
            return hi < 0 ? (0f, 0f) : ((lo - s.PvX) / (float)s.S, (hi + 1 - s.PvX) / (float)s.S);
        }
        internal static bool InRow(int x, int y) => _look[y * _w + x] is string l && Rowed.Contains(l);
        /// <summary>The Autopsy Theatre's pieces (maps/theatre_fit.py): hung on the wall to the north, standing on the wall's foot line, so whoever walks along it is in front; and those as wide as their tile and the next.</summary>
        static readonly HashSet<string> WallHung = new HashSet<string> { "duct_n", "duct_nw", "duct_ne", "duct_n_burst", "vent_n", "vent_n_open" }, PairWide = new HashSet<string> { "vent_n", "vent_n_open", "steeltable", "steeltable_tipped", "steeltable_bent" };
        static bool RowMate(int x, int y) => x >= 0 && x < _w && _look[y * _w + x] is string l && (Rowed.Contains(l) || l == "lockers" || l == "fridge_lab" || l == "cabinet");
        private static readonly Dictionary<(Spr, int), Spr> _joined = new Dictionary<(Spr, int), Spr>();
        static Spr Joined(Spr s, bool west, bool east)
        {
            if (!west && !east) return s;
            lock (_joined)
            {
                var key = (s, (west ? 1 : 0) | (east ? 2 : 0)); if (_joined.TryGetValue(key, out var j)) return j;
                int a = west ? System.Math.Max(0, s.PvX - Px / 2 * s.S) : 0, b = east ? System.Math.Min(s.W, s.PvX + Px / 2 * s.S) : s.W;
                return _joined[key] = new Spr { Name = s.Name + "~j" + key.Item2, X = s.X + a, Y = s.Y, W = b - a, H = s.H, PvX = s.PvX - a, PvY = s.PvY, ShW = s.ShW, ShH = s.ShH, ShDx = s.ShDx, ShDy = s.ShDy, Tall = s.Tall, S = s.S, Src = s.Src, NSrc = s.NSrc, SrcW = s.SrcW, SrcH = s.SrcH, Like = s.Like, Tex = s.Tex, Nrm = s.Nrm };
            }
        }
        private static string RunLook(int x, int y, string l)
        {
            if (!Runs.Contains(l)) return l;
            string f = RunFamily(l);
            bool Same(int ax, int ay) => ax >= 0 && ay >= 0 && ax < _w && ay < _h && RunFamily(_look[ay * _w + ax]) == f;
            bool north = Same(x, y - 1), vert = north || Same(x, y + 1), horiz = Same(x - 1, y) || Same(x + 1, y);
            if (vert && !horiz) return f == "fence" ? "fence_v" : l + "_v";
            if (l == "fence" && !Same(x + 1, y)) return "fence_end";                  // 2026-12-07: the run's last tile gets its right-hand post
            return north && horiz && f != "fence" ? l + "_c" : l;   // Batch 96: a run from the north joins an east-west one (a south arm draws over it anyway)
        }

        private static bool InRun(int x, int y, string l)
        {
            if (!Runs.Contains(l)) return false;
            string f = RunFamily(l);
            bool Same(int ax, int ay) => ax >= 0 && ay >= 0 && ax < _w && ay < _h && RunFamily(_look[ay * _w + ax]) == f;
            return Same(x, y - 1) || Same(x, y + 1) || Same(x - 1, y) || Same(x + 1, y);
        }

        /// <summary>Which face a door wears: an ordinary one, a blast door, or Boss 2's lab locks (blue badge readers, hazard-striped power doors,
        /// each lit green once unlocked - LabLocks).</summary>
        static string DoorFace(string look) => look != null && look.StartsWith("dx_") ? "x_" + look.Substring(3) : look == "blast" ? "blastdoor" : look == "metaldoor" ? "metaldoor" : look == "door_badge" ? "badgedoor" : look == "door_badge_on" ? "badgedoor_on"
            : look == "door_power" || look == "door_hive_shut" || look == "door_hive_hold" ? "powerdoor" : look == "door_power_on" ? "powerdoor_on"
            : look == "door_keypad" ? "keypaddoor" : look == "door_keypad_on" ? "keypaddoor_on" : look == "door_steam" ? "steamdoor" : look == "door_steam_on" ? "steamdoor_on" : "door";

        static readonly Dictionary<string, Sprite[]> _doorFrames = new Dictionary<string, Sprite[]>();
        /// <summary>The six sprites of a door swinging open (or shut) at a cell; null when the art is missing or not 1x (the door then just swaps).</summary>
        public static Sprite[] DoorFrames(int x, int y, string look, bool opening)
        {
            if (_atlas == null || AtlasTexture == null) return null;
            if (InRoom(x, y)) return TileAt(x, y).Type == TileType.Door || TileAt(x, y).Type == TileType.DoorOpen ? RoomDoorFrames(x, y, opening) : null;
            if (_conc) return ConcDoorFrames(x, y, look, opening);
            string pre = $"w_{HostMaterial(x, y)}_{WallKey(x, y)}_", face = DoorFace(look);
            var closed = Get(pre + face) ?? (face.StartsWith("x_") ? Get(pre + "door") : null) ?? Get(pre + "metaldoor"); var open = Get(pre + "dooropen");
            if (PlaceSpr(x, y, false) is Spr pc && PlaceSpr(x, y, true) is Spr po) { closed = pc; open = po; }
            else if (closed != null && open != null && KitSpr(closed, x, y) is Spr kc && KitSpr(open, x, y) is Spr ko) { closed = kc; open = ko; }
            if (_over && closed != null && closed.Src == null && OverWall(x, y, TileAt(x, y), look, false) is Spr oc && OverWall(x, y, TileAt(x, y), look, true) is Spr oo) { closed = oc; open = oo; }
            if (closed == null || open == null || closed.S != open.S || closed.W != open.W || closed.H != open.H) return null;
            string key = closed.Name + "|" + opening; if (_doorFrames.TryGetValue(key, out var have)) return have;
            int w = closed.W, h = closed.H; var c = new Color32[w * h]; var o = new Color32[w * h];
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { c[j * w + i] = At(closed, i, j); o[j * w + i] = At(open, i, j); }
            if (closed.Name.StartsWith("w_plaster_") && closed.Src != null) { var slid = new Sprite[DoorAnim.Frames]; for (int k = 0; k < slid.Length; k++) { float at = DoorAnim.Progress(opening, k); slid[k] = Bake(ConcSlide(closed, open, at, false), closed, ConcSlide(closed, open, at, true)); } return _doorFrames[key] = slid; }
            string kind = DoorAnim.KindOf(closed.Name.StartsWith(pre) ? closed.Name.Substring(pre.Length) : face); var res = new Sprite[DoorAnim.Frames];
            for (int k = 0; k < res.Length; k++)
            {
                Color32[] n = null;
                if (closed.Src != null) { n = new Color32[w * h]; var other = k < res.Length / 2 == opening ? closed : open; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) n[j * w + i] = NormalAt(other, i, j); }
                res[k] = Bake(DoorAnim.Frame(c, o, w, h, kind, DoorAnim.Progress(opening, k)), closed, n);
            }
            return _doorFrames[key] = res;
        }

        /// <summary>A Unity sprite from top-down pixels, with the pivot of `like` (same size).</summary>
        static Sprite Bake(Color32[] top, Spr like, Color32[] normals = null)
        {
            int w = like.W, h = like.H;
            Texture2D Tex(Color32[] src, bool linear)
            {
                var bottomUp = new Color32[w * h];
                for (int j = 0; j < h; j++) System.Array.Copy(src, j * w, bottomUp, (h - 1 - j) * w, w);
                var t = new Texture2D(w, h, TextureFormat.RGBA32, false, linear) { filterMode = FilterMode.Point }; t.SetPixels32(bottomUp); t.Apply(); return t;
            }
            var pivot = new Vector2((like.PvX + 0.5f) / w, (h - like.PvY - 1f) / h);
            return normals == null ? Sprite.Create(Tex(top, false), new Rect(0, 0, w, h), pivot, Px * like.S, 0, SpriteMeshType.FullRect)
                : Sprite.Create(Tex(top, false), new Rect(0, 0, w, h), pivot, Px * like.S, 0, SpriteMeshType.FullRect, Vector4.zero, false, new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = Tex(normals, true) } });
        }

        static Color32[] Pixels(Spr s) { var c = new Color32[s.W * s.H]; for (int j = 0; j < s.H; j++) for (int i = 0; i < s.W; i++) c[j * s.W + i] = At(s, i, j); return c; }

        // 2026-12-14 containers: furniture with no open picture gets one drawn from its own pixels (DoorAnim.Synth); named "o:" + the closed sprite
        static readonly Dictionary<string, (Spr spr, Color32[] px)> _synth = new Dictionary<string, (Spr, Color32[])>();
        static readonly Dictionary<string, Sprite[]> _boxFrames = new Dictionary<string, Sprite[]>();
        /// <summary>The open version of a closed furniture sprite, or null when the table has none for it (back views stay shut).</summary>
        static Spr OpenOf(Spr s)
        {
            string fam = DoorAnim.FamilyOf(s.Name); if (fam == null || s.S != 1 || AtlasTexture == null) return null;
            string key = "o:" + s.Name; lock (_grownLock) if (_synth.TryGetValue(key, out var have)) return have.spr;
            var f = DoorAnim.Furniture[fam]; if (f.x1 >= s.W || f.y1 + 4 >= s.H) return null;
            var px = DoorAnim.Synth(Pixels(s), s.W, s.H, f.kind, f.x0, f.y0, f.x1, f.y1);
            var spr = new Spr { Name = key, X = s.X, Y = s.Y, W = s.W, H = s.H, PvX = s.PvX, PvY = s.PvY, ShW = s.ShW, ShH = s.ShH, ShDx = s.ShDx, ShDy = s.ShDy, Tall = s.Tall, S = s.S };
            lock (_grownLock) _synth[key] = (spr, px);   // the Sprite is made later by SpriteOf (main thread): this runs from the ground paint too
            return spr;
        }

        /// <summary>The six sprites of the container on a cell opening (lid up, door swung, drawer out); null when it has no strip (the picture just swaps).</summary>
        public static Sprite[] ContainerFrames(int x, int y)
        {
            if (!StandingAt(x, y, out var st)) return null;
            var open = st.Spr; Spr closed; Color32[] o; string kind;
            if (open.Name.StartsWith("o:") && _synth.TryGetValue(open.Name, out var sy)) { closed = Get(open.Name.Substring(2)); o = sy.px; kind = DoorAnim.Furniture[DoorAnim.FamilyOf(open.Name.Substring(2))].kind; }
            else if (open.Name.Contains("_open_")) { closed = Get(open.Name.Replace("_open_", "_")); o = Pixels(open); kind = DoorAnim.StashKind(open.Name); }
            else return null;
            if (closed == null || closed.S != 1 || open.S != 1 || closed.W != open.W || closed.H != open.H) return null;
            if (_boxFrames.TryGetValue(open.Name, out var have)) return have;
            var c = Pixels(closed); var res = new Sprite[DoorAnim.Frames];
            for (int k = 0; k < res.Length; k++) res[k] = Bake(DoorAnim.Frame(c, o, closed.W, closed.H, kind, DoorAnim.Progress(true, k), true), closed);
            return _boxFrames[open.Name] = res;
        }

        /// <summary>What stands on a cell (0 or 1 sprite).</summary>
        public static bool StandingAt(int x, int y, out Standing st)
        {
            st = default;
            if (_atlas == null || x < 0 || y < 0 || x >= _w || y >= _h) return false;
            var t = TileAt(x, y);
            if (SkinOn)
            {
                if (Get($"w_rock_{x}_{y}") is Spr face) { st = new Standing { Spr = face, CellX = x, CellY = y, X = x * Px + 8, Y = y * Px + 15, SortOff = face.ShDy }; return true; }   // the curved rock, a tile's slice (it may lap onto floor tiles)
                if (t.Type == TileType.Solid && _look[y * _w + x] == "cliff") return false;
            }
            string l = _look[y * _w + x];
            if (InRoom(x, y)) return RoomAt(x, y, t, l, out st);
            if (_laid != null && _laid[y * _w + x] >= 'A' && (l == null || IsDecal(l)) && t.Type != TileType.Barrel) return LayAt(x, y, l, out st);
            if (_laid != null && t.Type == TileType.Solid && l != null && Woods(l)) return WoodAt(x, y, l, out st);
            if (l == null && t.Type == TileType.Barrel) l = "barrel";   // Batch 96: explosive barrels were placed with no look and drawn as nothing
            Spr s = null; int ox = 0, oy = 0; bool wall = false;
            if (_conc && t.Type == TileType.Solid && l == WallLook && !ConcDrawn(x, y)) return false;
            if (_conc && ConcWall(x, y)) { var cw = ConcreteAt(x, y, t, l); st = new Standing { Spr = cw, CellX = x, CellY = y, Fades = !Earth(x, y), X = x * Px + 8, Y = y * Px + Px - 1 }; return cw != null; }
            if (Cove(x, y) is string cove) { st = new Standing { Spr = Get("w_concrete_" + cove + "_0~0"), CellX = x, CellY = y, Fades = cove[0] == 's', X = x * Px + 8, Y = y * Px + Px - 1, SortOff = cove[0] == 'n' ? -Px + 1 : 0 }; return st.Spr != null; }
            if (_conc && (l == "light" || l == "redlight") && !(y > 0 && ConcWall(x, y - 1) && !IsDoorTile(x, y - 1)) && Get(l == "light" ? "p_light_0" : "p_redlight_0") is Spr hung) { st = new Standing { Spr = hung, CellX = x, CellY = y, X = x * Px + (y > 1 && (IsDoorTile(x, y - 1) || IsDoorTile(x, y - 2)) ? 22 : 8), Y = y * Px + 13 }; return true; }
            if (Buried(x, y) || _slab != null && _slab[y * _w + x]) return false;
            if (_core[y * _w + x])
            {
                float roll = H01(x, y, 15);
                if (l == "foliage") { string k = H01(x, y, 16) < 0.35f ? "pine" : "tree"; s = roll < 0.6f ? PickAt("p_" + k, k, x, y) : null; }
                else if (l == "redfoliage") { string k = H01(x, y, 16) < 0.2f ? "deadtree" : "redtree"; s = roll < 0.6f ? PickAt("p_" + k, k, x, y) : null; }
                else if (l == "cliff") s = roll < 0.06f ? PickAt("p_rock", "rock", x, y) : roll < 0.09f ? PickAt("p_bush", "bush", x, y) : roll < 0.12f ? PickAt("p_stones", "stones", x, y) : null;   // Batch 127: scrub and pebbles too (a bare top read as a road)
                else if (l == "junk") s = roll < 0.35f ? Pick(roll < 0.12f ? "p_wreck" : "p_scrap", H01(x, y, 3)) : null;
                if (s == null) return false;
                st = new Standing { Spr = s, CellX = x, CellY = y, Fades = true, X = x * Px + 8 + (int)((H01(x, y, 4) - 0.5f) * 10), Y = y * Px + 13 - (int)(H01(x, y, 5) * 6) };
                return true;
            }
            if (t.Type == TileType.DoorOpen && l != "door_broken" && Get($"w_{HostMaterial(x, y)}_{WallKey(x, y)}_dooropen") is Spr opened) { s = opened; wall = true; }   // 2026-11-29: an opened door in a wall keeps the wall over it (it used to be a flat floor piece: the whole wall cell turned into a gap)
            else if (t.Type == TileType.Door)
            {
                string hm = HostMaterial(x, y), wk = WallKey(x, y), face = DoorFace(l);   // Boss 2: staff-badge and power doors have their own faces
                s = Get($"w_{hm}_{wk}_{face}") ?? (face.StartsWith("x_") ? Get($"w_{hm}_{wk}_door") : null) ?? Get($"w_{hm}_{wk}_metaldoor"); wall = true;   // 2026-11-20: a door of a new kind falls back to the plain door where its face was not built
            }
            else if (t.Type == TileType.Solid && l != null && (BuiltWall.Contains(l) || Mass.Contains(l) || l == "window" || l == "metaldoor"))
            {
                if (l == "window" || l == "metaldoor") s = Get($"w_{HostMaterial(x, y)}_{WallKey(x, y)}_{l}");   // metaldoor on a Solid: a sealed blast door
                else if (Mass.Contains(l)) s = Get($"w_{l}_{MassMask(x, y)}_{(int)(H01(x, y, 9) * 3) % 3}");
                else s = (Ruined(x, y, l) ? Get($"w_{l}_{WallKey(x, y)}_ruin") : null)
                         ?? (!_interior && t.Damage == 0 && x % 2 == 0 && H01(x, y, 44) < 0.75f ? Get($"w_{l}_{WallKey(x, y)}_uwin") : null)   // Batch 119: upper windows in a rhythm
                         ?? (t.Damage == 0 && H01(x, y, 43) < 0.4f ? Get($"w_{l}_{WallKey(x, y)}_worn") : null)   // Batch 98: weathered
                         ?? Get($"w_{l}_{WallKey(x, y)}_{(t.Damage > 0 ? "crack" : "0")}") ?? Get($"w_{l}_{WallKey(x, y)}_0");
                wall = true;
            }
            else if (l != null && !Lines.Contains(l) && !Decal.Contains(l) && l != "platform" && l != "door_open" && l != "door_broken")
            {
                string rl = RunLook(x, y, l);
                s = PickAt("p_" + rl, rl, x, y) ?? PickAt("p_" + l, l, x, y);
                if (l == "tower_conc" && Emplacement.ViewerUp(x, y)) s = Pick("p_tower_conc_open", H01(x, y, 3)) ?? s;   // the Barrier's watchtower seen from up on it: no roof, no front wall (Emplacement.ViewerUp)
                if (l == "machine")                                                 // 2026-11-11: a lathe is nearly two tiles wide and maps place machines as blocks of adjacent tiles: a west-east run draws ONE lathe per pair of tiles, centred on the pair (the old way drew one per tile, overlapping)
                {
                    int k = 0; while (x - k - 1 >= 0 && _look[y * _w + x - k - 1] == "machine") k++;
                    if (k % 2 == 1) return false;                                   // the second tile of a pair: the first one's lathe covers it
                    bool pair = x + 1 < _w && _look[y * _w + x + 1] == "machine";
                    s = Pick("p_machine", H01(x - k, y, 3)) ?? s;                   // one look along the whole run
                    if (pair) ox = 8; else s = Get("p_machine1_" + SpreadIndex(x, y, 16)) ?? s;   // alone on its tile: the one-tile drawing (2026-12-25)
                    int kv = 0; while (y - kv - 1 >= 0 && _look[(y - kv - 1) * _w + x - k] == "machine") kv++;      // and a block several tiles deep: one lathe per two rows, centred on them
                    if (kv % 2 == 1) return false;
                    if (y + 1 < _h && _look[(y + 1) * _w + x - k] == "machine") oy = 8;
                }
                else if (TwoWide.Contains(l))                                       // wider than a tile: a west-east row draws one per two tiles, centred on them
                {
                    int k = 0; while (x - k - 1 >= 0 && _look[y * _w + x - k - 1] == l) k++;
                    if (k % 2 == 1) return false;
                    if (x + 1 < _w && _look[y * _w + x + 1] == l) ox = 8;
                }
                else
                if (l == "wreck" || l == "apc" || l == "van")                       // 2026-12-25: drawn exactly as wide as the tiles it blocks (Grit.Widen)
                {
                    bool left = x > 0 && _look[y * _w + x - 1] == "carpart", right = x + 1 < _w && _look[y * _w + x + 1] == "carpart";
                    ox = (right ? 8 : 0) - (left ? 8 : 0);
                    if (l == "wreck") s = WreckOfWidth(1 + (left ? 1 : 0) + (right ? 1 : 0), H01(x, y, 3)) ?? s;
                }
                if (s != null && FacingProps.Contains(l)) { var fc = Facing(x, y, l); if (fc != null) s = Pick("p_" + l + "_f" + fc, H01(x, y, 3)) ?? s; }   // 2026-11-10: furniture turns with the wall it stands against
                if (s != null && Natural.Contains(l) && !InRun(x, y, l))         // pieces of a run stay in line
                {
                    bool patch = t.Type == TileType.Difficult;          // reeds/brush/rubble fields: break the rows up
                    if (patch && H01(x, y, 14) < 0.3f) return false;
                    ox = (int)((H01(x, y, 4) - 0.5f) * (patch ? 12 : 8)); oy = -(int)(H01(x, y, 5) * (patch ? 5 : 3));
                    if (l == "rubble") { ox = (int)((H01(x, y, 4) - 0.5f) * 14); oy = 2 - (int)(H01(x, y, 5) * 10); }   // flat litter: scatter it wider so the tile rows don't show (drawing only)
                }
            }
            if (s != null && wall && PlaceSpr(x, y, t.Type == TileType.DoorOpen) is Spr own) { own.Like = s; s = own; }   // the Blender version's own picture of this place
            if (_over && wall && (s == null || s.Src == null) && OverWall(x, y, t, l, t.Type == TileType.DoorOpen) is Spr ow) { ow.Like = s; s = ow; }      // the converted open maps (WorldArt.Over.cs)
            if (s != null && wall && s.Src == null && KitSpr(s, x, y) is Spr kit) { kit.Like = s; s = kit; }
            if (l != null && !wall && WallHung.Contains(l)) oy = -13; if (l != null && PairWide.Contains(l)) ox = 8;
            if (_worn != null && l == "ochair_fn" && y > 0 && _look[(y - 1) * _w + x] is string at && (at == "console" || at == "officedesk")) oy = 5;      // drawn up to the desk, not in it: the Blender chair is taller
            if (s != null && !wall && PlaceProp(s, x, y) is Spr mine) { mine.Like = s.Like ?? s; s = mine; }
            if (s != null && !wall && l != null && Rowed.Contains(l)) s = Joined(s, RowMate(x - 1, y), RowMate(x + 1, y));
            if (s != null && !wall && _growthRes != null && l != null && !Decal.Contains(l) && !Lines.Contains(l) && l != "platform" && t.Type != TileType.Door && t.Type != TileType.DoorOpen) s = GrownWall(s, x, y, true);   // furniture standing in the growth is overgrown from its foot
            if (s != null && wall && t.Type == TileType.Solid && l != null && BuiltWall.Contains(l)) s = GrownWall(s, x, y);   // 2026-12-16: growth creeping up the wall
            if (s != null && t.Opened) s = OpenOf(s) ?? s;   // 2026-12-14: opened furniture
            if (s == null) return false;
            st = new Standing
            {
                Spr = s, CellX = x, CellY = y, Fades = wall || s.Tall,
                X = x * Px + 8 + ox,
                Y = wall ? y * Px + Px - 1 : y * Px + 13 + oy,
                SortOff = l == "deck_steps" || l == "deck_face" || l == "deck_rail" || l == "vent_floor" || l == "vent_floor_open" ? -13 : 0,   // the Barrier's steps, skirt and rail are flat: you walk over them, never behind them
            };
            return true;
        }

        // ------------------------------------------------------------------ ground layer
        private static bool Crisp(GroundType g) => GroundKinds.Indoor(g) || g == GroundType.Grate || g == GroundType.Boards;
        private static bool Paved(GroundType g) => g == GroundType.Concrete || g == GroundType.Asphalt;
        private static bool Soft(GroundType g) => g == GroundType.Grass || g == GroundType.DarkGrass || g == GroundType.Dirt || g == GroundType.Mud || g == GroundType.Sand || g == GroundType.Gravel || g == GroundType.CaveFloor || g == GroundType.SandCave || g == GroundType.DampCave;   // loose ground: its borders fray into each other
        private const float Warp = 11f;

        // Value noise on a hashed lattice. The lattices are cached per zone (Begin clears them): composing a
        // 200x200-tile ground samples them tens of millions of times, so no hashing in the inner loop,
        // and the hot loop holds the Lat objects directly (no dictionary lookups per pixel).
        internal sealed class Lat
        {
            public float[] G; public int W, H, Cell;
            public float At(float x, float y)
            {
                float fx = x / Cell, fy = y / Cell;
                int ix = (int)fx, iy = (int)fy;             // x, y >= 0 here
                if (ix < 0 || iy < 0 || ix + 1 >= W || iy + 1 >= H) return 0.5f;
                float tx = fx - ix, ty = fy - iy;
                tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty);
                int o = iy * W + ix;
                float a = G[o], b = G[o + 1], c = G[o + W], d = G[o + W + 1];
                float top = a + (b - a) * tx, bot = c + (d - c) * tx;
                return top + (bot - top) * ty;
            }
        }
        private static readonly Dictionary<long, Lat> _lat = new Dictionary<long, Lat>();
        private static Lat GetLat(int cell, int k)
        {
            long key = ((long)cell << 32) | (uint)k;
            if (_lat.TryGetValue(key, out var l)) return l;
            l = new Lat { Cell = cell, W = _w * Px / cell + 3, H = _h * Px / cell + 3 };
            l.G = new float[l.W * l.H];
            for (int j = 0; j < l.H; j++) for (int i = 0; i < l.W; i++) l.G[j * l.W + i] = H01(i, j, k);
            return _lat[key] = l;
        }
        private static float VNoise(float x, float y, int cell, int k) => GetLat(cell, k).At(x, y);
        private static Lat _wx1, _wx2, _wy1, _wy2;          // warp lattices for the zone being painted
        private static int _gen;                             // bumps on every Begin

        private static GroundType GroundPx(int gx, int gy)
        {
            int cx = Mathf.Clamp(gx / Px, 0, _w - 1), cy = Mathf.Clamp(gy / Px, 0, _h - 1);
            var own = _ground[cy * _w + cx];
            if (Crisp(own) && !(SkinOn && own == GroundType.Concrete)) return CrispEdge(gx, gy, own, out var edge) ? edge : own;     // 2026-12-16: two built floors meet on a wandering line (WorldArt.Floors.cs)
            if (_uniform[cy * _w + cx]) return own;
            if (_wx1 == null) { _wx1 = GetLat(23, 21); _wx2 = GetLat(7, 23); _wy1 = GetLat(23, 22); _wy2 = GetLat(7, 24); }
            float ox = (_wx1.At(gx, gy) * 0.65f + _wx2.At(gx, gy) * 0.35f - 0.5f) * 2f * Warp;
            float oy = (_wy1.At(gx, gy) * 0.65f + _wy2.At(gx, gy) * 0.35f - 0.5f) * 2f * Warp;
            int sx = Mathf.Clamp(Mathf.FloorToInt((gx + ox) / Px), 0, _w - 1), sy = Mathf.Clamp(Mathf.FloorToInt((gy + oy) / Px), 0, _h - 1);
            var g = _ground[sy * _w + sx];
            return Crisp(g) && !(SkinOn && g == GroundType.Concrete) || Paved(g) && Paved(own) ? own : g;     // pavement meets road in a straight kerb
        }

        // Natural floors are generated per pixel in world space (no repeating texture tile): a tone
        // field from two noise octaves picks a colour off the ramp, plus hashed speckles and grass blades.
        // Colours = ArtSource/world/worldlib.py palettes. Built floors (planks, tiles, slabs) use the atlas.
        private sealed class Style
        {
            public Color32[] Ramp; public float[] Cuts; public int Big, Mid; public Color32 SpeckA, SpeckB; public float DensA, DensB; public Color32? Blade, Blade2;
            public Color32[] Dry;                                   // Batch 31: straw mixed in pixel by pixel
            public Lat BigLat, MidLat, DryLat, DryLat2; public int Gen = -1;        // lattices of the zone (Begin generation) they were made for
        }
        private static Color32 Hex(string h) => new Color32(System.Convert.ToByte(h.Substring(0, 2), 16), System.Convert.ToByte(h.Substring(2, 2), 16), System.Convert.ToByte(h.Substring(4, 2), 16), 255);
        private static Color32[] Ramp(params string[] h) { var r = new Color32[h.Length]; for (int i = 0; i < h.Length; i++) r[i] = Hex(h[i]); return r; }
        private static readonly float[] Cuts3 = { 0.36f, 0.5f, 0.64f };
        private static readonly Style[] Styles =
        {
            /* Grass     */ new Style { Ramp = Ramp("2f3524", "3a4130", "454d37", "535a40", "656a4a"), Dry = Ramp("5c5638", "6f6745", "857b52", "9a8f61"), Cuts = new[] { 0.24f, 0.4f, 0.56f, 0.72f }, Big = 28, Mid = 9, SpeckA = Hex("656a4a"), SpeckB = Hex("262b20"), DensA = .015f, DensB = .015f, Blade = Hex("6f744d"), Blade2 = Hex("535a40") },
            /* DarkGrass */ new Style { Ramp = Ramp("262b20", "2e3427", "373e2e", "424a36"), Dry = Ramp("4a4632", "5c5638", "6f6745", "857b52"), Cuts = Cuts3, Big = 28, Mid = 9, SpeckA = Hex("535a40"), SpeckB = Hex("1f231a"), DensA = .015f, DensB = .02f, Blade = Hex("535a40"), Blade2 = Hex("454d37") },
            /* Dirt      */ new Style { Ramp = Ramp("332b22", "40372b", "4e4434", "5d5240"), Cuts = Cuts3, Big = 24, Mid = 7, SpeckA = Hex("6b5e48"), SpeckB = Hex("2a241c"), DensA = .025f, DensB = .02f },
            /* Mud       */ new Style { Ramp = Ramp("34291f", "3a2e23", "3f3226", "45372b"), Cuts = Cuts3, Big = 22, Mid = 8, SpeckA = Hex("5A4838"), SpeckB = Hex("25332F"), DensA = .015f, DensB = .01f },
            /* Asphalt   */ new Style { Ramp = Ramp("313336", "36393c", "3a3d40", "3e4144"), Cuts = Cuts3, Big = 30, Mid = 6, SpeckA = Hex("4c4f53"), SpeckB = Hex("25272A"), DensA = .04f, DensB = .02f },
            /* Concrete  */ new Style { Ramp = Ramp("5a5c5d", "616362", "666867", "6b6c6b"), Cuts = Cuts3, Big = 30, Mid = 8, SpeckA = Hex("7f7f7c"), SpeckB = Hex("4d4f51"), DensA = .03f, DensB = .03f },
            /* Floor     */ null,
            /* LabTile   */ null,
            /* Sand      */ new Style { Ramp = Ramp("6b5f45", "7d7052", "8e8160", "958866"), Cuts = Cuts3, Big = 30, Mid = 10, SpeckA = Hex("a0936f"), SpeckB = Hex("605c55"), DensA = .02f, DensB = .015f },
            /* Gravel    */ new Style { Ramp = Ramp("3f3d3a", "4f4c47", "57534d", "605c55"), Cuts = Cuts3, Big = 18, Mid = 4, SpeckA = Hex("757067"), SpeckB = Hex("2c2d2e"), DensA = .07f, DensB = .05f },
            /* Water     */ new Style { Ramp = Ramp("1d2624", "212b28", "24302c", "283430"), Cuts = Cuts3, Big = 34, Mid = 12, SpeckA = Hex("4F6458"), SpeckB = Hex("1B2422"), DensA = .004f, DensB = .01f },
            /* CaveFloor */ new Style { Ramp = Ramp("232220", "2c2a27", "322f2b", "36332f"), Cuts = Cuts3, Big = 22, Mid = 7, SpeckA = Hex("423e39"), SpeckB = Hex("1a1918"), DensA = .03f, DensB = .02f },
            /* Grate     */ null,                                   // a texture (g_grate), like Floor and LabTile
            /* KitchenTile */ null,                                 // a texture (g_kitchentile)
            /* Boards    */ null,                                   // a texture (g_boards)
            /* SandCave  */ new Style { Ramp = Ramp("7a6240", "836a45", "8c714a", "967a50"), Cuts = Cuts3, Big = 40, Mid = 12, SpeckA = Hex("b08d57"), SpeckB = Hex("3f2f1f"), DensA = .03f, DensB = .015f },
            /* DampCave  */ new Style { Ramp = Ramp("1c2321", "222b28", "28322f", "2e3835"), Cuts = Cuts3, Big = 20, Mid = 6, SpeckA = Hex("4f6a60"), SpeckB = Hex("141917"), DensA = .035f, DensB = .02f },
        };

        private static void Prime(Style st, int gi)
        {
            if (st.Gen == _gen) return;
            st.BigLat = GetLat(st.Big, 40 + gi); st.MidLat = GetLat(st.Mid, 50 + gi);
            if (st.Dry != null) { st.DryLat = GetLat(40, 60); st.DryLat2 = GetLat(7, 61); }
            st.Gen = _gen;
        }

        private static Color32 Procedural(Style st, int gi, int gx, int gy)
        {
            Prime(st, gi);
            float n = st.BigLat.At(gx, gy) * 0.65f + st.MidLat.At(gx, gy) * 0.35f;
            var ramp = st.Ramp;
            if (st.Dry != null)
            {
                n += (ZoneThemes.Hash01(gx, gy, _seed + 77) - 0.5f) * 0.18f;            // fine grain: blades, not blotches
                float dry = st.DryLat.At(gx, gy) * 0.7f + st.DryLat2.At(gx, gy) * 0.3f;
                float pDry = Mathf.Clamp01((dry - 0.45f) / 0.2f) * 0.85f;
                if (ZoneThemes.Hash01(gx, gy, _seed + 78) < pDry) ramp = st.Dry;
            }
            int i = 0; while (i < st.Cuts.Length && n > st.Cuts[i]) i++;
            var c = ramp[Mathf.Min(i, ramp.Length - 1)];
            float h = ZoneThemes.Hash01(gx, gy, _seed + 70 + gi);
            if (h < st.DensA) c = st.SpeckA; else if (h < st.DensA + st.DensB) c = st.SpeckB;
            if (st.Blade.HasValue)
            {
                // 2-3 px blades leaning a little: a blade root at (gx, gy+1) or (gx, gy+2) reaches up here
                float b1 = ZoneThemes.Hash01(gx, gy + 1, _seed + 81), b2 = ZoneThemes.Hash01(gx, gy, _seed + 81);
                if (b2 < 0.035f || b1 < 0.035f) c = (b2 < 0.012f || b1 < 0.012f) ? st.Blade.Value : st.Blade2.Value;
            }
            if (gi == (int)GroundType.Water && ZoneThemes.Hash01(gx / 3, gy, _seed + 90) < 0.004f) c = st.SpeckA;   // a glint
            return c;
        }

        private static readonly string[] GroundName = { "grass", "darkgrass", "dirt", "mud", "asphalt", "concrete", "floor", "labtile", "sand", "gravel", "water", "cavefloor", "grate", "kitchentile", "boards", "sandcave", "dampcave" };
        private static readonly Color32 KerbLight = new Color32(0x8f, 0x8c, 0x83, 255), KerbDark = new Color32(0x4a, 0x48, 0x44, 255);
        private static readonly Color32 ShadowCol = new Color32(0x32, 0x21, 0x25, 255);
        private static readonly Color32 Black = new Color32(0, 0, 0, 255), White = new Color32(255, 255, 255, 255);

        /// <summary>The whole ground layer (Unity row order: row 0 = bottom). Call Begin first.</summary>
        static bool Walled(int x, int y) => x < 0 || y < 0 || x >= _w || y >= _h || TileAt(x, y).Type == TileType.Solid;

        static volatile System.Threading.Tasks.Task _paintTask;
        /// <summary>Start a ground paint on the thread pool. WaitPaint (called before TerrainMap swaps its tiles) lets it finish first: the paint reads the live map.</summary>
        public static void TrackPaint(System.Threading.Tasks.Task t) { _paintTask = t; }
        public static System.Threading.Tasks.Task<Color32[]> PaintAsync(System.Func<Color32[]> paint) { var t = System.Threading.Tasks.Task.Run(paint); _paintTask = t; return t; }
        /// <summary>Block until a running ground paint is done (no-op when none): call before replacing the map the paint reads.</summary>
        public static void WaitPaint() { var t = _paintTask; if (t != null && !t.IsCompleted) { try { t.Wait(); } catch (System.Exception) { } } }
        public static Color32[] ComposeGround()
        {
            lock (Gate)
            {
                SetSun();                     // the hour may have moved since Begin: re-bakes pick up the new sun
                // Perf (2026-12-06, Yan: "a LOT of stuttering just walking around"; his video froze for ~0.2 s about every 2.4 s = one sun step): this used to allocate a NEW 41 MB array each time
                // (a large-object allocation per step: the garbage collector stops the game to deal with it) and paint with every core. Now two buffers take turns (the one on screen is never the one being painted).
                int n = _w * Px * _h * Px;
                if (_groundBuf[_groundNext] == null || _groundBuf[_groundNext].Length != n) _groundBuf[_groundNext] = new Color32[n];
                var px = _groundBuf[_groundNext]; _groundNext ^= 1;
                PaintGround(px, 0, 0, _w - 1, _h - 1);
                return px;
            }
        }
        static readonly Color32[][] _groundBuf = new Color32[2][]; static int _groundNext;

        /// <summary>The sun re-bake runs behind the game: a few threads at most, so the main and render threads keep their cores.</summary>
        public static Color32[] ComposeGroundBackground()
        {
            _background = true;
            try { return ComposeGround(); } finally { _background = false; }
        }
        [System.ThreadStatic] static bool _background;
        static readonly System.Threading.Tasks.ParallelOptions BgPar = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = System.Math.Max(1, System.Environment.ProcessorCount / 4) };
        static void ForRows(int from, int to, System.Action<int> body)
        {
            if (_background) System.Threading.Tasks.Parallel.For(from, to, BgPar, body); else System.Threading.Tasks.Parallel.For(from, to, body);
        }

        /// <summary>Clear daylight shear for unit shadows (see CastShadows); false when there is no sun.</summary>
        public static bool Sun(out float kx, out float ky) { if (GpuSun) return SunNow(out kx, out ky, out float a) && a > 0f; kx = _sunKx; ky = _sunKy; return _sunA > 0f; }

        /// <summary>Which of the four lab floors (ArtSource/world/lab_floors.py) a map's LabTile ground shows: concrete slabs, steel tread plate, pale linoleum, dark grating. Unlisted maps (a clinic or lab room inside a town) get the linoleum.</summary>
        public static string LabFloorFor(string zone)
        {
            switch (zone)
            {
                case "lattice_foundry_lower": case "secret_lab_beta": return "labconcrete";   // the Coil Hall, the Beta lab
                case "lattice_foundry": case "secret_lab_gamma": return "labsteel";           // the Foundry works, the Gamma vault
                case "loading_annex": return "labgrate";                                      // utility / machinery
                default: return "lablino";                                                    // Alpha, the morgue, clinics
            }
        }

        /// <summary>Repaints cells x0..x1, y0..y1 (inclusive) of the ground layer.</summary>
        public static void PaintGround(Color32[] px, int x0, int y0, int x1, int y1) { lock (Gate) PaintGroundLocked(px, x0, y0, x1, y1); }
        private static void PaintGroundLocked(Color32[] px, int x0, int y0, int x1, int y1)
        {
            x0 = System.Math.Max(0, x0); y0 = System.Math.Max(0, y0); x1 = System.Math.Min(_w - 1, x1); y1 = System.Math.Min(_h - 1, y1);
            int W = _w * Px, H = _h * Px;
            var tex = new Spr[GroundName.Length];
            var rockTex = Get("g_rocktop_pl");
            var texFirst = new bool[GroundName.Length];   // 2026-11-21 (Yan: "try the 16px pixel lab tilesets"): a Pixel Lab ground texture (g_<name>_pl, ArtSource/world/tiles_pl) replaces the procedural look of that ground
            for (int i = 0; i < tex.Length; i++) { var pl = Get("g_" + GroundName[i] + "_pl"); if (pl != null) { tex[i] = pl; texFirst[i] = true; } else tex[i] = Get("g_" + GroundName[i]); }
            { var lf = Get("g_" + LabFloorFor(TerrainMap.ZoneId)); if (lf != null) { tex[(int)GroundType.LabTile] = lf; texFirst[(int)GroundType.LabTile] = true; } }   // 2026-12-07 (Yan: the green lab tile "does not fit a lab"): four lab floors, one per kind of place
            if (TerrainMap.ZoneId == "abandoned_cathedral") { var fl = Get("g_flagstone"); if (fl != null) tex[(int)GroundType.LabTile] = fl; }   // 2026-11-20: the cathedral's floor is a checker of flagstones (indoor logic stays LabTile's)
            int gx0 = x0 * Px, gy0 = y0 * Px, gx1 = (x1 + 1) * Px, gy1 = (y1 + 1) * Px;

            // 1. floors, warped borders, water banks, elevation tint - cell by cell, so per-cell facts are read once
            var dark = new Color32(18, 18, 19, 255);
            var macroLat = GetLat(80, 31); var rustLat = GetLat(12, 41); var mossLat = GetLat(20, 43);
            var stainLat = GetLat(40, 92); var stainLat2 = GetLat(11, 93); var Grime = new Color32(34, 30, 24, 255);   // Batch 92
            // every lattice the loop can touch is made up front, so the rows can be painted in parallel
            if (_wx1 == null) { _wx1 = GetLat(23, 21); _wx2 = GetLat(7, 23); _wy1 = GetLat(23, 22); _wy2 = GetLat(7, 24); }
            for (int i = 0; i < Styles.Length; i++) if (Styles[i] != null) Prime(Styles[i], i);
            foreach (var cs in new[] { SandTop, RockTop, ForestFloor, RedFloor, ScrapTop }) Prime(cs, 20);
            PrimeFloors(tex, rockTex);
            var worn = _conc ? Get("g_concworn") : null; Spr Own(string n) => _conc && Get(n) is Spr o && o.Src != null ? o : null; var own_ = new Spr[GroundName.Length]; for (int i = 0; i < own_.Length; i++) own_[i] = Own("g_" + GroundName[i]);        // floors only some of its looks bring
            Color32 Bare(int g, int gx, int gy)                                 // a ground's own colour, before dirt, height and light; a place's own floor over today's
            {
                float k = PlacedAt(_placeFloors[g], gx, gy, stainLat2); Color32 Here() { var f = TexFloor(_placeFloors[g].S, gx, gy); return _over ? Mul(f, 0.8f) : f; }   // the village's own earth, no lighter than what lies round it
                if (k >= 1f) return Here();
                if (_conc && g == (int)GroundType.Concrete) return TexFloor(worn != null && stainLat.At(gx + 700, gy) * 0.75f + stainLat2.At(gx, gy) * 0.35f > 0.56f ? worn : tex[g], gx, gy);
                if (_conc && g == (int)GroundType.Grate) return TexFloor(GrateAt(tex[g], gx, gy, stainLat, stainLat2), gx, gy);
                if (own_[g] != null) return TexFloor(own_[g], gx, gy);
                var c = Styles[g] != null && !texFirst[g] ? Procedural(Styles[g], g, gx, gy) : tex[g] != null ? TexFloor(tex[g], gx, gy) : new Color32(60, 60, 56, 255);
                return k > 0f ? Lerp(c, Here(), k) : c;
            }
            if (_conc) { _earth = new bool[_w * _h]; for (int ey = y0; ey <= y1; ey++) for (int ex = x0; ex <= x1; ex++) _earth[ey * _w + ex] = ConcWall(ex, ey) && (WallMask(ex, ey) & 4) != 0; }                       // ground under a wall with more wall in front of it is never floor
            System.Action<int> paintRow = cy =>
            {
                for (int cx = x0; cx <= x1; cx++)
                {
                    int ci = cy * _w + cx;
                    bool buried = _buried[ci], core = _core[ci], uni = _uniform[ci];
                    var own = _ground[ci];
                    string ml = _look[ci];
                    var coreStyle = !core ? null : ml == "sandstone" ? SandTop : ml == "cliff" ? RockTop : ml == "foliage" ? ForestFloor : ml == "redfoliage" ? RedFloor : ScrapTop;
                    int hgt = _laid != null && _laid[ci] >= 'A' ? 0 : TileAt(cx, cy).Height;
                    bool deep = TileAt(cx, cy).Look == "deepwater";
                    // a kerb where pavement meets the road (N, E, S, W)
                    bool kerb = own == GroundType.Concrete && !core && !buried;
                    bool kN = kerb && cy > 0 && _ground[ci - _w] == GroundType.Asphalt, kS = kerb && cy < _h - 1 && _ground[ci + _w] == GroundType.Asphalt;
                    bool kW = kerb && cx > 0 && _ground[ci - 1] == GroundType.Asphalt, kE = kerb && cx < _w - 1 && _ground[ci + 1] == GroundType.Asphalt;
                    kerb = kN || kS || kW || kE;
                    float hShade = _over && core ? 0f : Mathf.Min(0.15f, Mathf.Abs(hgt) * 0.025f);
                    // Batch 92 (Yan: "dark, gritty, dirty"): indoor floors carry water stains and dirt banked against the walls
                    bool indoor = !core && !buried && (GroundKinds.Indoor(own) || _interior && own == GroundType.Concrete);
                    bool wN = indoor && Walled(cx, cy - 1), wS = indoor && Walled(cx, cy + 1), wW = indoor && Walled(cx - 1, cy), wE = indoor && Walled(cx + 1, cy);
                    var hCol = hgt > 0 ? White : Black;
                    for (int py = 0; py < Px; py++)
                    {
                        int gy = cy * Px + py, row = (H - 1 - gy) * W;
                        for (int pxl = 0; pxl < Px; pxl++)
                        {
                            int gx = cx * Px + pxl;
                            if (_conc && _rock && (_earth[ci] || buried)) { px[row + gx] = new Color32(0x16, 0x17, 0x16, 255); continue; }
                            if (buried) { px[row + gx] = dark; continue; }
                            if (_conc && _earth[ci]) { { byte ev = (byte)(H01(gx >> 1, gy >> 1, 41) > 0.5f ? 0x17 : 0x15); px[row + gx] = new Color32(ev, (byte)(ev + 1), ev, 255); } continue; }
                            if (_slab != null && _slab[ci]) { float n = H01(gx >> 1, gy >> 1, 41); px[row + gx] = Lerp(SlabA, SlabB, n * 0.6f); continue; }
                            Color32 c;
                            var g = own;
                            if (core) c = _over && coreStyle != RockTop && coreStyle != SandTop ? Mul(Bare((int)(coreStyle == ScrapTop ? GroundType.Dirt : GroundType.DarkGrass), gx, gy), 0.7f) : (_over || coreStyle == RockTop) && rockTex != null ? TexFloor(rockTex, gx, gy) : Procedural(coreStyle, 20, gx, gy);   // (the cliff / cave rock mass: a Pixel Lab texture when there is one)
                            else
                            {
                                if (!uni) g = GroundPx(gx, gy);
                                c = Bare((int)g, gx, gy);
                                if (!uni && Soft(g))                            // 2026-11-11 (the world look-over: dark mud on pale sand met in a hard stair-step line): where two kinds of loose ground meet, a ragged fringe a few pixels wide of half-and-half pixels
                                {
                                    int jx = (int)((H01(gx, gy, 71) - 0.5f) * 9f), jy = (int)((H01(gx, gy, 72) - 0.5f) * 9f);
                                    var g2 = GroundPx(gx + jx, gy + jy);
                                    if (g2 != g && Soft(g2))
                                    {
                                        var c2 = Bare((int)g2, gx, gy);
                                        c = Lerp(c, c2, H01(gx, gy, 73) < 0.5f ? 0.5f : 0.8f);
                                    }
                                }
                                if (g == GroundType.Water && !uni)
                                {
                                    if (gy > 0 && GroundPx(gx, gy - 1) != GroundType.Water) c = Lerp(c, new Color32(0x5A, 0x48, 0x38, 255), 0.85f);       // muddy lip
                                    else if (gy > 2 && (GroundPx(gx, gy - 2) != GroundType.Water || GroundPx(gx, gy - 3) != GroundType.Water)) c = Mul(c, 0.72f);   // bank shadow
                                }
                                if (deep && g == GroundType.Water) c = Mul(c, 0.55f);   // LabLocks' deep water: black until it's drained
                                if (g == GroundType.Water && cy > 0 && _ground[ci - _w] == GroundType.Grate) c = UnderDeck(c, gx, py);   // a catwalk's frame and legs
                                else if (deep && g == GroundType.Water && cy > 0 && _ground[ci - _w] != GroundType.Water && py < 6)   // a raised platform's face over it
                                    c = py == 0 ? PlatTop : py == 5 ? PlatFoot : Lerp(PlatFace, Black, 0.04f * py);
                                if (g == GroundType.Grate) c = _conc ? c : DeckEdge(_over ? c : Rusty(c, rustLat.At(gx, gy), mossLat.At(gx, gy), H01(gx, gy, 47)), cx, cy, pxl, py);
                            }
                            if (!GroundKinds.Indoor(g))
                            {
                                float macro = macroLat.At(gx, gy) - 0.5f;                     // big soft light/dark patches
                                c = Lerp(c, macro > 0 ? White : Black, Mathf.Abs(macro) * 0.07f);
                            }
                            if (g == GroundType.Concrete && !_conc && !core && ConcreteJoint(gx, gy)) c = Mul(c, 0.84f);   // slab joints
                            if (kerb)
                            {
                                int e = System.Math.Min(System.Math.Min(kN ? py : 99, kS ? Px - 1 - py : 99), System.Math.Min(kW ? pxl : 99, kE ? Px - 1 - pxl : 99));
                                if (e <= 1) { c = e == 0 ? KerbDark : KerbLight; if (_over) c = Mul(c, 0.6f); }
                            }
                            if (g == GroundType.Floor && _outside != null && _outside[ci])   // Batch 97: a roofless floor is overgrown
                            {
                                var gs = Styles[(int)GroundType.Grass];
                                if (gs != null)
                                {
                                    float k = Mathf.Clamp01((stainLat2.At(gx * 1.5f, gy * 1.5f) - 0.3f) * 2.6f);
                                    c = Lerp(c, _over ? Bare((int)GroundType.DarkGrass, gx, gy) : Procedural(gs, (int)GroundType.Grass, gx, gy), k);
                                }
                            }
                            if (indoor)
                            {
                                float st = stainLat.At(gx, gy) * 0.65f + stainLat2.At(gx, gy) * 0.35f;
                                float k = Mathf.Clamp01((st - 0.45f) * 2.2f) * (_interior ? 0.6f : 0.4f);
                                int e = System.Math.Min(System.Math.Min(wN ? py : 99, wS ? Px - 1 - py : 99), System.Math.Min(wW ? pxl : 99, wE ? Px - 1 - pxl : 99));
                                if (e < 5) k = Mathf.Max(k, (5 - e) * 0.09f * (0.6f + 0.8f * stainLat2.At(gx * 2, gy * 2)));
                                c = Lerp(Mul(c, _conc && own == GroundType.Concrete ? 1f : _interior ? 0.78f : 0.88f), Grime, _conc ? k * 0.6f : k);
                            }
                            if (hgt != 0) c = Lerp(c, hCol, hShade);
                            if (_growth != null) { uint gv = _growth[gy * W + gx]; if (gv != 0) c = new Color32((byte)(gv >> 16), (byte)(gv >> 8), (byte)gv, 255); }
                            if (_shadeWood != null && _shadeWood[ci] > 0f) c = Mul(c, WoodShadeAt(gx, gy));
                            px[row + gx] = c;
                        }
                    }
                }
            };
            if (y1 - y0 > 16) ForRows(y0, y1 + 1, paintRow);
            else for (int cy = y0; cy <= y1; cy++) paintRow(cy);

            // 2. flats and decals per cell (a cell's decal may spill a few px; repaint keeps it inside the region)
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    PaintFlats(px, x, y, gx0, gy0, gx1, gy1);

            // 3. shadows from walls and standing things near the region
            bool sun = _sunA > 0f;
            if (sun && !GpuSun) CastShadows(px, x0, y0, x1, y1, gx0, gy0, gx1, gy1);
            for (int y = y0 - 3; y <= y1 + 1; y++)
                for (int x = x0 - 3; x <= x1 + 3; x++)
                {
                    if (x < 0 || y < 0 || x >= _w || y >= _h) continue;
                    if (!StandingAt(x, y, out var st)) continue;
                    if (st.Spr.Name.StartsWith("w_")) { if (!sun) WallShadow(px, x, y, gx0, gy0, gx1, gy1); }   // Batch 94: in sun the contact blobs stay, under the cast shadow
                    else if (st.Spr.ShW > 0) Ellipse(px, st.X + st.Spr.ShDx, st.Y + st.Spr.ShDy, st.Spr.ShW, st.Spr.ShH, gx0, gy0, gx1, gy1);
                }
            DrawWires(px, gx0, gy0, gx1, gy1);   // Batch 96: power lines, over the ground and its shadows
        }

        // ------------------------------------------------------------------ power lines (Batch 96, Yan said yes: the concept's wires)
        // Each pole is joined to its nearest pole within 15 tiles by two wires from the crossbar ends, sagging between them.
        // ponytail: painted with the ground, so a tree north of the line can draw over a wire; an overlay layer if it shows.
        private static List<(int ax, int ay, int bx, int by)> _wires;
        private static string[] _wiresFor;
        private static void DrawWires(Color32[] px, int gx0, int gy0, int gx1, int gy1)
        {
            if (!ReferenceEquals(_wiresFor, _look))
            {
                _wiresFor = _look; _wires = new List<(int, int, int, int)>();
                var poles = new List<(int x, int y)>();
                for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) if (_look[y * _w + x] == "pole") poles.Add((x, y));
                foreach (var a in poles)
                {
                    (int x, int y) best = (-1, -1); int bd = 15 * 15 + 1;
                    foreach (var b in poles)
                    {
                        int d = (a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y);
                        if (d > 0 && d < bd && (b.y > a.y || b.y == a.y && b.x > a.x)) { bd = d; best = b; }   // each pair once
                    }
                    if (best.x >= 0) _wires.Add((a.x, a.y, best.x, best.y));
                }
            }
            int W = _w * Px, H = _h * Px;
            var col = new Color32(28, 28, 30, 255);
            foreach (var (ax, ay, bx, by) in _wires)
                foreach (int off in new[] { -7, 6 })                        // the crossbar's two ends
                {
                    float x0 = ax * Px + 8 + off, y0 = ay * Px + 13 - 54, x1 = bx * Px + 8 + off, y1 = by * Px + 13 - 54;
                    float len = Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)), sag = 4f + len * 0.05f;
                    int n = (int)len + 1, lastX = int.MinValue, lastY = int.MinValue;
                    for (int i = 0; i <= n; i++)
                    {
                        float t = i / (float)n;
                        int x = Mathf.RoundToInt(x0 + (x1 - x0) * t), y = Mathf.RoundToInt(y0 + (y1 - y0) * t + sag * 4f * t * (1f - t));
                        if (x == lastX && y == lastY) continue; lastX = x; lastY = y;
                        if (x < gx0 || x >= gx1 || y < gy0 || y >= gy1 || x < 0 || y < 0 || x >= W || y >= H) continue;
                        int k = (H - 1 - y) * W + x; px[k] = Lerp(px[k], col, 0.85f);
                    }
                }
        }

        // ------------------------------------------------------------------ sun
        // Clear daytime: every standing sprite's silhouette is sheared onto the ground - a pixel `up` px
        // above its foot lands up*Kx right and up*Ky down. Morning shadows run west, noon short, evening east.
        // Batch 94 (Yan: "real lighting, shadows affected by the sun, gradual passage of time"): soft-edged, darkest at the
        // foot and lighter higher up, moving every 10 game minutes; overcast skies give faint diffuse ones. Fog, rain,
        // storm, night and indoors keep only the contact blobs.
        private static float _sunKx, _sunKy, _sunA;
        private static int _sunKey = -1;
        private static readonly Color32 SunShadowCol = new Color32(26, 24, 40, 255);   // cool, as in the concept
        public static float SunStrength = 0.85f, OvercastStrength = 0.3f;             // tuning knobs
        private static float[] _maskBuf;
        private static int _soft = 1;
        private static readonly Color32 SlabA = new Color32(120, 117, 108, 255), SlabB = new Color32(98, 96, 89, 255);   // concrete wall top           // blur passes: overcast shadows are softer
        private static byte[] _shade;           // 1 = in cast shadow, map px (y down); read by units

        /// <summary>Changes when the cast shadows need a re-bake: 10-minute steps of daylight, +1000 when overcast; -1 = none.
        /// A re-bake costs ~0.45 s on a 200x200 map, off the main thread; a step comes every ~2.4 s of exploring.</summary>
        public static int SunKey()
        {
            var w = Atmosphere.Current;
            if (_interior || w != Weather.Clear && w != Weather.Overcast) return -1;
            float h = MacroState.Current.Hour;
            return Mathf.Abs(h - 12f) > 7f ? -1 : (int)(h * 6f) + (w == Weather.Overcast ? 1000 : 0);
        }

        private static void SetSun()
        {
            _sunKey = SunKey(); _sunA = 0f;
            if (_sunKey < 0) return;
            bool overcast = _sunKey >= 1000;
            float d = (_sunKey % 1000 + 0.5f) / 6f - 12f, t = Mathf.Clamp(d / 6f, -1f, 1f);
            _sunKx = 1.7f * t; _sunKy = 0.22f + 0.12f * Mathf.Abs(t);   // the golden concept: (1.6, 0.32)
            _sunA = (overcast ? OvercastStrength : SunStrength) * Mathf.Clamp01(7f - Mathf.Abs(d));
            _soft = overcast ? 2 : 1;
        }

        /// <summary>Is map pixel (gx, gy) (y down) inside a baked cast shadow?</summary>
        public static bool InShade(int gx, int gy)
        {
            if (GpuSun) return ShadeRay(gx, gy);   // the GPU path bakes nothing: ask the tile map
            var s = _shade; int W = _w * Px;
            return s != null && gx >= 0 && gy >= 0 && gx < W && gy < _h * Px && s[gy * W + gx] != 0;
        }

        /// <summary>Is map pixel (gx, gy) in a wall's sun shadow? Walks toward the sun: a wall (32 px of face) at distance t shades it when t <= its height. Trees and props do not shade (units only dim behind walls).</summary>
        static bool ShadeRay(int gx, int gy)
        {
            if (!SunNow(out float kx, out float ky, out float a) || a < 0.2f) return false;
            for (int t = 4; t <= 32; t += 4)
            {
                int cx = Mathf.FloorToInt((gx - kx * t) / Px), cy = Mathf.FloorToInt((gy - ky * t) / Px);
                if (cx < 0 || cy < 0 || cx >= _w || cy >= _h) return false;
                if (TileAt(cx, cy).Type == TileType.Solid) return true;
            }
            return false;
        }

        private static void CastShadows(Color32[] px, int x0, int y0, int x1, int y1, int gx0, int gy0, int gx1, int gy1)
        {
            int W = _w * Px, H = _h * Px, rw = gx1 - gx0, rh = gy1 - gy0;
            if (_maskBuf == null || _maskBuf.Length < rw * rh) _maskBuf = new float[rw * rh]; else System.Array.Clear(_maskBuf, 0, rw * rh);
            var mask = _maskBuf;
            if (_shade == null || _shade.Length != W * H) _shade = new byte[W * H];
            for (int gy = gy0; gy < gy1; gy++) System.Array.Clear(_shade, gy * W + gx0, rw);
            void Mark(int wx, int groundY, int up)
            {
                int ty = groundY + Mathf.RoundToInt(up * _sunKy) - gy0, tx = wx + Mathf.RoundToInt(up * _sunKx) - gx0;
                if (ty < 0 || ty >= rh || tx < 0 || tx >= rw) return;
                float v = 1f - 0.35f * Mathf.Min(1f, up / 64f);        // darkest at the foot, lighter where the top lands
                if (mask[ty * rw + tx] < v) mask[ty * rw + tx] = v;
                if (tx + 1 < rw && mask[ty * rw + tx + 1] < v) mask[ty * rw + tx + 1] = v;     // the shear spreads rows apart: fill the gap
            }
            // reach: the tallest sprites are ~48 px, so a shadow travels at most ~70 px sideways and ~22 down
            int rx = 6, ryUp = 2;
            for (int y = y0 - ryUp; y <= y1 + 1; y++)
                for (int x = x0 - rx; x <= x1 + rx; x++)
                {
                    if (x < 0 || y < 0 || x >= _w || y >= _h || !StandingAt(x, y, out var st)) continue;
                    var s = st.Spr; int left = st.Left, top = st.Top;
                    // a 3/4 wall sprite is a face (H - 16 px tall) plus its top surface: the top's rows are depth, not height
                    int hw = WallPic(s) ? s.MH - Px : int.MaxValue;
                    for (int sy = 0; sy < s.MH; sy++)
                    {
                        int up = st.Y - (top + sy);
                        if (up < 0) continue;
                        for (int sx = 0; sx < s.MW; sx++)
                        {
                            if (!Covers(s, sx, sy)) continue;
                            if (up <= hw) Mark(left + sx, st.Y, up);
                            else for (int u = 0; u <= hw; u++) Mark(left + sx, st.Y - (up - hw), u);   // the wall's whole height stands on this spot
                        }
                    }
                }
            for (int pass = 0; pass < _soft; pass++) mask = Blur3(mask, rw, rh);   // soft edges
            for (int j = 0; j < rh; j++)
                for (int i = 0; i < rw; i++)
                {
                    float m = mask[j * rw + i];
                    if (m < 0.02f) continue;
                    int gx = gx0 + i, gy = gy0 + j;
                    var fl = _ground[(gy / Px) * _w + gx / Px];
                    if (GroundKinds.Indoor(fl)) continue;   // indoors: under a roof, no sun
                    if (m > 0.5f) _shade[gy * W + gx] = 1;
                    int k = (H - 1 - gy) * W + gx;
                    px[k] = Lerp(px[k], SunShadowCol, _sunA * m);
                }
        }

        /// <summary>3x3 box blur of a shadow mask, in place: a horizontal then a vertical pass, rows in parallel.</summary>
        private static float[] _blurTmp;
        private static float[] Blur3(float[] a, int w, int h)
        {
            if (_blurTmp == null || _blurTmp.Length < a.Length) _blurTmp = new float[a.Length];
            var t = _blurTmp;
            ForRows(0, h, y =>
            {
                int r = y * w;
                for (int x = 0; x < w; x++)
                {
                    float l = x > 0 ? a[r + x - 1] : a[r + x], rr = x < w - 1 ? a[r + x + 1] : a[r + x];
                    t[r + x] = (l + a[r + x] + rr) / 3f;
                }
            });
            ForRows(0, h, y =>
            {
                int up = y > 0 ? y - 1 : y, dn = y < h - 1 ? y + 1 : y;
                for (int x = 0; x < w; x++) a[y * w + x] = (t[up * w + x] + t[y * w + x] + t[dn * w + x]) / 3f;
            });
            return a;
        }

        private static void PaintFlats(Color32[] px, int x, int y, int gx0, int gy0, int gx1, int gy1)
        {
            var t = TileAt(x, y);
            string l = _look[y * _w + x];
            Spr s = null; int dx = 0, dy = 0;
            if (_laid != null && _laid[y * _w + x] >= 'A') return;            // (covered: WorldArt.Lay.cs)
            if (_conc && ConcDrain(x, y) is Spr gully) { Blit(px, gully, x * Px - 8, y * Px - 5, gx0, gy0, gx1, gy1); return; }
            if (l != null && Lines.Contains(l))
            {
                string b = l == "rail_v" ? "rail" : l;
                int m = 0;
                string L(int ax, int ay) { var k = LookAt(ax, ay); return k == "rail_v" ? "rail" : k; }
                if (L(x, y - 1) == b) m |= 1; if (L(x + 1, y) == b) m |= 2; if (L(x, y + 1) == b) m |= 4; if (L(x - 1, y) == b) m |= 8;
                if (l == "cablerun" || l == "piperun") m |= RunMask(x, y, l);
                if (m == 0 && l == "rail_v") m = 5;
                s = null;
                if (b == "boardwalk") { float wr = H01(x, y, 31); s = Get($"f_boardwalk_{m}_w{(wr < 0.30f ? 1 : wr < 0.46f ? 2 : 0)}".Replace("_w0", "")); }   // 2026-11-26: a third of the planks are worn, some broken
                if (s == null) s = Get($"f_{b}_{m}");
            }
            else if (l == "floordrain") s = Get("f_floordrain");
            else if (UnderMask(x, y, "cablerun") is int uc && uc != 0) s = Get($"f_cablerun_{uc}");
            else if (UnderMask(x, y, "piperun") is int up && up != 0) s = Get($"f_piperun_{up}");
            else if (l == "platform") s = Pick("f_platform", H01(x, y, 6));
            else if (t.Type == TileType.DoorOpen) s = Get(l == "door_broken" ? "f_door_broken_0" : "f_door_open_0");
            else if (l != null && Decal.Contains(l))
            {
                s = Array.IndexOf(SpreadDecals, l) >= 0 && _variants.TryGetValue("d_" + l, out int dn) ? Get("d_" + l + "_" + SpreadIndex(x, y, dn)) : Pick("d_" + l, H01(x, y, 7));
                dx = (int)((H01(x, y, 8) - 0.5f) * 6); dy = (int)((H01(x, y, 10) - 0.5f) * 6); if (Strewn(x, y, l)) { dx = (dx * 5) >> 1; dy = (dy * 5) >> 1; } else if (_laid != null && Wild(l)) return;
            }
            else if (l == null && t.Look != "deepwater" && (t.Type == TileType.Empty || t.Type == TileType.Difficult && (_ground[y * _w + x] == GroundType.Water || _ground[y * _w + x] == GroundType.Mud)) && H01(x, y, 11) < (_ground[y * _w + x] == GroundType.Grass || _ground[y * _w + x] == GroundType.DarkGrass || _ground[y * _w + x] == GroundType.Mud ? 0.24f : 0.1f))
            {
                s = Pick(ScatterDecal(_ground[y * _w + x], H01(x, y, 12)), H01(x, y, 13));
                dx = (int)((H01(x, y, 8) - 0.5f) * 8); dy = (int)((H01(x, y, 10) - 0.5f) * 8); if (_laid != null) { if (!Strewn(x, y, "tallgrass")) return; dx *= 2; dy *= 2; }
            }
            if (s == null) return;
            // flats are 16x16 and cover their cell; decals centre on it
            int left = s.W == Px && s.H == Px ? x * Px : x * Px + 8 - s.W / 2 + dx;
            int top = s.W == Px && s.H == Px ? y * Px : y * Px + 8 - s.H / 2 + dy;
            Blit(px, s, left, top, gx0, gy0, gx1, gy1);
        }

        private static string ScatterDecal(GroundType g, float r)
        {
            switch (g)
            {
                case GroundType.Grate: case GroundType.Boards: return null;                                  // nothing lies on a grate
                case GroundType.Grass: case GroundType.DarkGrass:
                    return r < 0.45f ? "d_tallgrass" : r < 0.72f ? "d_tallgrass_dry" : r < 0.8f ? "d_tuft" : r < 0.86f ? "d_flowers" : r < 0.93f ? "d_pebbles" : "d_leaves";
                case GroundType.Dirt: return r < 0.4f ? "d_pebbles" : r < 0.65f ? "d_tallgrass_dry" : r < 0.85f ? "d_leaves" : "d_litter";
                case GroundType.Mud: return r < 0.3f ? "d_puddle" : r < 0.65f ? "d_tallgrass_dry" : r < 0.9f ? "d_tallgrass" : "d_pebbles";   // sedge in the mud
                case GroundType.Asphalt: case GroundType.Concrete: return r < 0.45f ? "d_crack" : r < 0.7f ? "d_oil" : "d_litter";
                case GroundType.Floor: case GroundType.LabTile: case GroundType.KitchenTile: return r < 0.6f ? "d_litter" : "d_crack";
                case GroundType.Sand: case GroundType.Gravel: return r < 0.6f ? "d_pebbles" : "d_tallgrass_dry";
                case GroundType.CaveFloor: return r < 0.85f ? "d_pebbles" : "d_bones";
                case GroundType.SandCave: return r < 0.8f ? "d_pebbles" : "d_bones";
                case GroundType.DampCave: return r < 0.9f ? "d_pebbles" : "d_litter";
                case GroundType.Water: return r < 0.45f ? "d_lily" : null;          // pads on still water
                default: return null;
            }
        }

        private static void Blit(Color32[] px, Spr s, int left, int top, int gx0, int gy0, int gx1, int gy1)
        {
            int W = _w * Px, H = _h * Px;
            Color32[] gpx = s.Name.StartsWith("g:") && _grownPx.TryGetValue(s.Name, out var gp) ? gp[_growthFrame] : null;   // a wall the growth crept up
            for (int y = 0; y < s.MH; y++)
            {
                int gy = top + y; if (gy < gy0 || gy >= gy1) continue;
                for (int x = 0; x < s.MW; x++)
                {
                    int gx = left + x; if (gx < gx0 || gx >= gx1) continue;
                    var c = gpx != null ? gpx[y * s.W + x] : AtM(s, x, y); if (c.a == 0) continue;
                    int i = (H - 1 - gy) * W + gx;
                    px[i] = Over(px[i], c);
                }
            }
        }

        private static void Darken(Color32[] px, int gx, int gy, float a, int gx0, int gy0, int gx1, int gy1)
        {
            if (gx < gx0 || gy < gy0 || gx >= gx1 || gy >= gy1) return;
            int i = (_h * Px - 1 - gy) * _w * Px + gx;
            px[i] = Lerp(px[i], ShadowCol, a);
        }

        private static void Ellipse(Color32[] px, int cx, int cy, int w, int h, int gx0, int gy0, int gx1, int gy1)
        {
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float ex = (x + 0.5f - w / 2f) / (w / 2f), ey = (y + 0.5f - h / 2f) / (h / 2f);
                    if (ex * ex + ey * ey <= 1f) Darken(px, cx - w / 2 + x, cy - h / 2 + y, 0.5f, gx0, gy0, gx1, gy1);
                }
        }

        /// <summary>Light from the top-left: a wall darkens the strip of ground just south and east of its face.</summary>
        private static void WallShadow(Color32[] px, int x, int y, int gx0, int gy0, int gx1, int gy1)
        {
            if (_rock) return;                                                                    // the kit's stones bring their own, along their own foot
            int m = WallMask(x, y);
            bool thin = !Mass.Contains(LookAt(x, y) ?? "");
            int xa = thin && (m & 10) == 0 ? 3 : 0, xb = thin && (m & 10) == 0 ? 13 : 16;
            if ((m & 4) == 0)
                for (int k = 0; k < 4; k++)
                    for (int i = xa + k; i < xb + (k < 2 ? 1 : 0); i++) Darken(px, x * Px + i, (y + 1) * Px + k, 0.45f - k * 0.08f, gx0, gy0, gx1, gy1);
            if ((m & 2) == 0)
                for (int k = 0; k < 2; k++)
                    for (int j = 4; j < Px + 2; j++) Darken(px, (x + 1) * Px - (thin ? 3 : 0) + k, y * Px + j, 0.35f, gx0, gy0, gx1, gy1);
        }

        /// <summary>Tests: looks in the current zone (after Begin) with no art to draw them.</summary>
        public static HashSet<string> MissingArt()
        {
            var miss = new HashSet<string>();
            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                {
                    string l = _look[y * _w + x];
                    if (l == null || l == "part" || l == "carpart" || Lines.Contains(l) || Decal.Contains(l) || l == "platform" || l == "door_open" || l == "door_broken") continue;
                    var t = TileAt(x, y);
                    bool wall = t.Type == TileType.Door || t.Type == TileType.Solid && (BuiltWall.Contains(l) || Mass.Contains(l) || l == "window" || l == "metaldoor");
                    if (wall) { if (!StandingAt(x, y, out _) && !_buried[y * _w + x] && !_core[y * _w + x]) miss.Add($"wall {l} {WallKey(x, y)}"); }
                    else if (Pick("p_" + l, 0f) == null) miss.Add(l);
                }
            return miss;
        }

        /// <summary>Harness / debugging: ground + every standing sprite painted in sort order.</summary>
        public static bool NoRoofs;   // Batch 92: render harness (NOROOF=1) shows every building's insides

        /// <summary>Harness: ComposePreview at 2x (nearest), then every double-density sprite painted again at its own resolution, so x2 art can be judged in a real map. Sort order of the x2 sprites among themselves only.</summary>
        public static Color32[] ComposePreviewX2(string zoneId)
        {
            var px = ComposePreview(zoneId);
            if (px == null) return null;
            int W = _w * Px, H = _h * Px, W2 = W * 2, H2 = H * 2;
            var o = new Color32[W2 * H2];
            for (int y = 0; y < H2; y++) { int sr = (y / 2) * W; for (int x = 0; x < W2; x++) o[y * W2 + x] = px[sr + x / 2]; }
            var all = new List<Standing>();
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) if (StandingAt(x, y, out var st)) all.Add(st);   // every sprite again, in sort order, so a wall still hides what stands behind it
            all.Sort((a, b) => a.Sort != b.Sort ? a.Sort.CompareTo(b.Sort) : a.X.CompareTo(b.X));
            foreach (var st in all)
            {
                var sp = st.Spr; int k = 2 / sp.S, left = st.X * 2 - sp.PvX * k, top = st.Y * 2 - sp.PvY * k;
                for (int y = 0; y < sp.H * k; y++)
                {
                    int gy = top + y; if (gy < 0 || gy >= H2) continue;
                    for (int x = 0; x < sp.W * k; x++)
                    {
                        int gx = left + x; if (gx < 0 || gx >= W2) continue;
                        var c = At(sp, x / k, y / k); if (c.a == 0) continue;
                        int i = (H2 - 1 - gy) * W2 + gx; o[i] = Over(o[i], c);
                    }
                }
            }
            return o;
        }

        public static Color32[] ComposePreview(string zoneId)
        {
            Begin(zoneId);
            if (_atlas == null) return null;
            var px = ComposeGround();
            if (NormalsPass) px = ComposeGroundNormals() ?? System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Repeat(new Color32(128, 128, 255, 255), px.Length));
            var all = new List<Standing>();
            for (int y = 0; y < _h; y++) for (int x = 0; x < _w; x++) if (StandingAt(x, y, out var st)) all.Add(st);
            all.Sort((a, b) => a.Sort != b.Sort ? a.Sort.CompareTo(b.Sort) : a.X.CompareTo(b.X));
            // roofs (Batch 34) go in at their sort position: over what's inside, under what's in front
            RoofView.Find();
            var roofs = new List<RoofView.Building>();
            int inside = Vision.PlayerX >= 0 && Vision.PlayerX < _w && Vision.PlayerY >= 0 && Vision.PlayerY < _h ? RoofView.IdMap[Vision.PlayerY * _w + Vision.PlayerX] : -1;
            foreach (var b in RoofView.Buildings)
            {
                if (b.Id == inside || NoRoofs) continue;              // the player's own roof is off (NoRoofs: a harness floor-plan view)
                if (Vision.PlayerX != int.MinValue && RoofView.Cut(b)) RoofView.Animate(b, 1f);   // a harness view from a player: cutaways as in game, already faded
                roofs.Add(b);
            }
            roofs.Sort((a, b) => RoofView.SortOf(a).CompareTo(RoofView.SortOf(b)));
            int r = 0;
            foreach (var st in all)
            {
                while (r < roofs.Count && RoofView.SortOf(roofs[r]) < st.Sort) RoofView.PaintInto(px, roofs[r++]);
                Blit(px, st.Spr, st.Left, st.Top, 0, 0, _w * Px, _h * Px);
            }
            while (r < roofs.Count) RoofView.PaintInto(px, roofs[r++]);
            return px;
        }

        private static Color32 Over(Color32 dst, Color32 src)
        {
            if (src.a == 255) return src;
            float a = src.a / 255f;
            return new Color32((byte)(src.r * a + dst.r * (1 - a)), (byte)(src.g * a + dst.g * (1 - a)), (byte)(src.b * a + dst.b * (1 - a)), 255);
        }
        private static Color32 Mul(Color32 c, float f) => new Color32((byte)(c.r * f), (byte)(c.g * f), (byte)(c.b * f), 255);
        private static Color32 Lerp(Color32 a, Color32 b, float t) =>
            new Color32((byte)(a.r + (b.r - a.r) * t), (byte)(a.g + (b.g - a.g) * t), (byte)(a.b + (b.b - a.b) * t), 255);
    }
}
