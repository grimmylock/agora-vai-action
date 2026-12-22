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
