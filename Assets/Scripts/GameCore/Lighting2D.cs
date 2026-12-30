// The 2D lights TEST (Yan, 2026-11-17: "actual lights instead of turning the brightness up in select spots"). F6 (editor / development build) switches Unity's own URP 2D lights on
// (Assets/Scripts/Unity2D/Light2DRig.cs: a dim global light, the flashlight as a spot light, every placed lamp, campfire, ceiling and emergency light as a point light, the sprites on the lit material).
// While it is on, AtmosphereView stops darkening and brightening spots of the picture (the lights do that) and keeps only the sight mask: what is out of your line of sight is hidden/dimmed as before.
// This file is plain C# so the offline harness compiles it; the Unity-only rig reads and sets it.
namespace GameCore
{
    public static class Lighting2D
    {
        /// <summary>Graphics option (2026-12-08): 0 Low = the old CPU overlay and baked sun shadows (weak PCs); 1 Medium = URP 2D lights, shadowed flashlight + 3 lamps, GPU sun; 2 High = shadowed flashlight + 6 lamps. Saved in PlayerPrefs.</summary>
        public static int Quality = LoadQ();
        public static bool On = Quality > 0;
        /// <summary>Walls cast shadows (Stage 1); ShadowedLamps = how many of the nearest lamps cast them (the flashlight always does).</summary>
        public static bool Shadows = true; public static int ShadowedLamps = Quality >= 2 ? 6 : 3;
        public static string Status = "";
        /// <summary>Set by the Unity rig while the lights run: called for every world sprite when it is made, so it is lit at once.</summary>
        public static System.Action<UnityEngine.SpriteRenderer> OnSprite;
        /// <summary>Set by the Unity rig: makes some of the walls' and props' shadow casters round you; true while there are more. The map load calls it behind the veil.</summary>
        public static System.Func<bool> BuildShadows;
        /// <summary>The sight-blocking cells of a square as few rectangles (x, y, w, h), no cell twice: runs along a row, and single cells above each other as one column (each costs Unity ~6 ms to make in the Editor).</summary>
        public static void WallRects(int x0, int y0, int x1, int y1, System.Collections.Generic.List<(int x, int y, int w, int h)> to)
        {
            bool B(int x, int y) => x >= x0 && x <= x1 && y >= y0 && y <= y1 && TerrainMap.Tiles[y, x] is TerrainTile t && TileRules.BlocksSight(t.Type);
            bool Single(int x, int y) => B(x, y) && !B(x - 1, y) && !B(x + 1, y);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                if (!B(x, y)) continue;
                if (Single(x, y)) { if (Single(x, y - 1)) continue; int h = 1; while (Single(x, y + h)) h++; to.Add((x, y, 1, h)); continue; }
                int w = 1; while (B(x + w, y)) w++; to.Add((x, y, w, 1)); x += w;
            }
        }
        static int LoadQ() { try { return UnityEngine.PlayerPrefs.GetInt("lighting_quality", 2); } catch { return 2; } }
        public static void SetQuality(int q)
        {
            Quality = ((q % 3) + 3) % 3; On = Quality > 0; ShadowedLamps = Quality >= 2 ? 6 : 3;
            try { UnityEngine.PlayerPrefs.SetInt("lighting_quality", Quality); UnityEngine.PlayerPrefs.Save(); } catch { }
        }
        public static string QualityLabel => "Lighting: " + (Quality == 0 ? "Low (old overlay)" : Quality == 1 ? "Medium" : "High");
        /// <summary>F6 (dev): cycles the quality too.</summary>
        public static void Toggle() { SetQuality(Quality + 1); GameLog.Write("[DEV] " + QualityLabel + (string.IsNullOrEmpty(Status) ? "" : " " + Status)); }
    }
}
