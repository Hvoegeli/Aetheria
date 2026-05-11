using UnityEditor;
using UnityEngine;

namespace Aetheria.EditorTools
{
    /// <summary>
    /// AssetPostprocessor that auto-configures imported textures under
    /// <c>Assets/Resources/Art/</c> for HD pixel art: Point filter, no compression,
    /// Sprite mode, 32 PPU, alpha enabled, mesh type Tight, no MipMaps.
    /// Drop a freshly-unzipped itch.io pack into <c>Assets/Resources/Art/&lt;packname&gt;/</c>
    /// and every PNG in that tree imports with the correct settings on the
    /// first refresh — no per-file clicks.
    ///
    /// Per-pack overrides: if a pack uses a different PPU (e.g., 16), put a
    /// file named <c>.ppu</c> in the pack's root folder containing just the
    /// number (e.g., "16"). The importer reads it for files in that subtree.
    /// </summary>
    public class PixelArtImportPreset : AssetPostprocessor
    {
        private const string ArtRoot = "Assets/Resources/Art/";
        private const int DefaultPpu = 32;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot)) return;

            TextureImporter importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ResolvePpuForPath(assetPath);
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.Tight;
            settings.spriteExtrude = 1;
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            importer.SetTextureSettings(settings);

            TextureImporterPlatformSettings platform = importer.GetDefaultPlatformTextureSettings();
            platform.format = TextureImporterFormat.RGBA32;
            platform.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SetPlatformTextureSettings(platform);
        }

        private static int ResolvePpuForPath(string assetPath)
        {
            // Walk upward from the asset's directory looking for a `.ppu` marker.
            string dir = System.IO.Path.GetDirectoryName(assetPath);
            while (!string.IsNullOrEmpty(dir) && dir.StartsWith(ArtRoot.TrimEnd('/')))
            {
                string ppuMarker = System.IO.Path.Combine(dir, ".ppu");
                if (System.IO.File.Exists(ppuMarker))
                {
                    string raw = System.IO.File.ReadAllText(ppuMarker).Trim();
                    if (int.TryParse(raw, out int parsed) && parsed > 0) return parsed;
                }
                dir = System.IO.Path.GetDirectoryName(dir);
            }
            return DefaultPpu;
        }
    }
}
