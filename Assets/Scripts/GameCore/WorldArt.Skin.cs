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
        public const string SkinZone = "taken_tunnels";
        /// <summary>True while the map being drawn wears it (set by Begin).</summary>
        public static bool SkinOn { get; private set; }
        /// <summary>Harness only: every sprite and the ground come out as their normals (flat for today's art).</summary>
        public static bool NormalsPass;
        /// <summary>Test switches, never set by the game: the Unity check turns ONE on before the first entry, to find what makes graphics memory grow while walking.</summary>
        public static bool ProbeNoNormalLights, ProbeNoSecondary, ProbeNoRockWalls, ProbeNoFloorNormals;

        private static Dictionary<string, Spr> _skin;
        private static bool _skinTried;
        public static Texture2D SkinTexture { get; private set; }
        public static Texture2D SkinNormals { get; private set; }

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

        // Reading the skin's two big pictures takes ~300 ms in one go (the first-entry hitch, 2026-12-29), so the loading screen does it a step a frame.
        // Whoever needs it at once (LoadSkin) finishes the same steps in place.
        private static System.Collections.IEnumerator _skinSteps;
        /// <summary>One step of loading the skin; false once there is nothing left to do.</summary>
        public static bool LoadSkinStep()
        {
            if (_skinTried) return false;
            if (_skinSteps == null) _skinSteps = SkinSteps();
            if (_skinSteps.MoveNext()) return true;
            _skinTried = true; _skinSteps = null; return false;
        }
        private static void LoadSkin() { while (LoadSkinStep()) { } }

        private static System.Collections.IEnumerator SkinSteps()
        {
            var png = Resources.Load<TextAsset>("Sprites/skin_blender"); var npng = Resources.Load<TextAsset>("Sprites/skin_blender_n"); var meta = Resources.Load<TextAsset>("Sprites/skin_blender_meta");
            if (png == null || npng == null || meta == null) yield break;
            SkinTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false); SkinTexture.LoadImage(png.bytes); SkinTexture.filterMode = FilterMode.Point; SkinTexture.wrapMode = TextureWrapMode.Clamp;
            yield return null;
            SkinNormals = new Texture2D(2, 2, TextureFormat.RGBA32, false, true); SkinNormals.LoadImage(npng.bytes); SkinNormals.filterMode = FilterMode.Point; SkinNormals.wrapMode = TextureWrapMode.Clamp;   // linear: they are directions, not colours
            yield return null;
            var px = SkinTexture.GetPixels32(); var npx = SkinNormals.GetPixels32(); int w = SkinTexture.width, h = SkinTexture.height;
            SkinTexture.Apply(false, true); SkinNormals.Apply(false, true);   // px/npx are the copies we read: drop Unity's own
            yield return null;
            var skin = new Dictionary<string, Spr>();
            foreach (var raw in meta.text.Split('\n'))
                if (Parse(raw) is Spr s) { s.Src = px; s.NSrc = npx; s.SrcW = w; s.SrcH = h; skin[s.Name] = s; }
            _rockTail.Clear();
            foreach (var s in skin.Values)
                if (s.Name.StartsWith("r_rock_"))
                    for (int k = 1; k < s.W / 32; k++) { var p = s.Name.Split('_'); _rockTail.Add($"w_rock_{int.Parse(p[2]) + k}_{p[3]}"); }
            _skin = skin;   // last: a half-read skin is never worn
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

        /// <summary>Called by Begin: on or off for this map. The sprites made so far are dropped when it changes (same names, other pictures).</summary>
        private static void ChooseSkin(string zoneId)
        {
            bool on = Blender && zoneId == SkinZone;
            if (on) { LoadSkin(); on = _skin != null; }
            if (on == SkinOn) return;
            SkinOn = on; _sprites.Clear(); _doorFrames.Clear(); _boxFrames.Clear();
        }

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
