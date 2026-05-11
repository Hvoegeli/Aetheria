using UnityEditor;
using UnityEngine;

namespace Aetheria.EditorTools
{
    /// <summary>
    /// Marks the dankey44 Miniature World building textures as Readable so
    /// BuildingRecolorer.GetPixels() works at runtime. Auto-runs on every
    /// editor load via [InitializeOnLoad]; idempotent (skips already-readable
    /// textures), so it's a one-time reimport cost the first time and
    /// silent thereafter. Also exposes a manual menu item.
    /// </summary>
    [InitializeOnLoad]
    public static class EnableDankeyBuildingReadability
    {
        private const string HousesFolder = "Assets/Resources/Art/miniature-world/Outline/Houses";

        static EnableDankeyBuildingReadability()
        {
            EditorApplication.delayCall += EnsureReadable;
        }

        [MenuItem("Aetheria/Make Building Textures Readable")]
        public static void EnsureReadable()
        {
            if (!AssetDatabase.IsValidFolder(HousesFolder))
            {
                Debug.LogWarning($"[Aetheria] Building folder not found: {HousesFolder}");
                return;
            }

            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { HousesFolder });
            int updated = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null) continue;
                if (ti.isReadable) continue;
                ti.isReadable = true;
                EditorUtility.SetDirty(ti);
                ti.SaveAndReimport();
                updated++;
            }
            if (updated > 0)
                Debug.Log($"[Aetheria] Marked {updated} building texture(s) as readable for runtime recolor.");
        }
    }
}
