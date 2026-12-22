// Import settings for the tripod work light PNGs (GameCore/WorkLightArt.cs): point filter, readable (the light finds the lamp head from them), no compression, WorkLightArt.Ppu pixels per unit.
#if UNITY_EDITOR
using UnityEditor;
namespace GameCore
{
    public class WorkLightImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("Resources/Sprites/Props/worklight_")) return;
            var t = (TextureImporter)assetImporter; t.textureType = TextureImporterType.Sprite; t.spritePixelsPerUnit = WorkLightArt.Ppu; t.filterMode = UnityEngine.FilterMode.Point;
            t.textureCompression = TextureImporterCompression.Uncompressed; t.isReadable = true; t.mipmapEnabled = false; t.alphaIsTransparency = true;
        }
    }
}
#endif
