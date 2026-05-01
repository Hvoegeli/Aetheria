using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aetheria.EditorTools
{
    /// <summary>
    /// Sets up the URP 2D Renderer for Aetheria Reborn (TASK-0002b).
    /// Reflection-based so this script compiles even when the URP package is
    /// not yet imported. Auto-triggers via [InitializeOnLoad] after URP lands;
    /// also exposed as a menu item for manual re-runs.
    ///
    /// Creates:
    ///   - Assets/Settings/URP-2D-Renderer.asset (Renderer2DData)
    ///   - Assets/Settings/URP-2D.asset (UniversalRenderPipelineAsset, with the renderer assigned)
    /// Assigns the URP asset to GraphicsSettings.defaultRenderPipeline and to
    /// every quality level's renderPipeline.
    /// </summary>
    [InitializeOnLoad]
    public static class URPSetup
    {
        private const string Renderer2DPath = "Assets/Settings/URP-2D-Renderer.asset";
        private const string URPAssetPath = "Assets/Settings/URP-2D.asset";

        static URPSetup()
        {
            EditorApplication.delayCall += MaybeApply;
        }

        private static void MaybeApply()
        {
            if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(URPAssetPath)))
            {
                // Already set up. Make sure GraphicsSettings still points at it.
                RenderPipelineAsset existing = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(URPAssetPath);
                if (existing != null && GraphicsSettings.defaultRenderPipeline != existing)
                {
                    GraphicsSettings.defaultRenderPipeline = existing;
                    AssignToAllQualityLevels(existing);
                }
                return;
            }

            if (!UrpTypesAvailable())
            {
                // URP not imported yet; bail. Will retry next compile.
                return;
            }

            Apply();
        }

        [MenuItem("Aetheria/Setup URP 2D Renderer")]
        public static void Apply()
        {
            System.Type renderer2DType = ResolveType("UnityEngine.Rendering.Universal.Renderer2DData");
            System.Type urpAssetType = ResolveType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset");

            if (renderer2DType == null || urpAssetType == null)
            {
                Debug.LogError("[Aetheria] URP types not found. Open Window → Package Manager and confirm 'Universal RP' and '2D Feature' are imported.");
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/Settings"))
            {
                AssetDatabase.CreateFolder("Assets", "Settings");
            }

            ScriptableObject rendererData = ScriptableObject.CreateInstance(renderer2DType);
            rendererData.name = "URP-2D-Renderer";
            AssetDatabase.CreateAsset(rendererData, Renderer2DPath);

            ScriptableObject urpAsset = ScriptableObject.CreateInstance(urpAssetType);
            urpAsset.name = "URP-2D";

            SerializedObject so = new SerializedObject(urpAsset);
            SerializedProperty rendererList = so.FindProperty("m_RendererDataList");
            if (rendererList != null)
            {
                rendererList.arraySize = 1;
                rendererList.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
                so.ApplyModifiedProperties();
            }

            AssetDatabase.CreateAsset(urpAsset, URPAssetPath);

            RenderPipelineAsset urpAssetTyped = urpAsset as RenderPipelineAsset;
            if (urpAssetTyped != null)
            {
                GraphicsSettings.defaultRenderPipeline = urpAssetTyped;
                AssignToAllQualityLevels(urpAssetTyped);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[Aetheria] URP 2D Renderer set up. URP Asset at " + URPAssetPath +
                      "; 2D Renderer Data at " + Renderer2DPath +
                      ". Assigned to GraphicsSettings + all QualitySettings levels.");
        }

        private static void AssignToAllQualityLevels(RenderPipelineAsset asset)
        {
            int prevLevel = QualitySettings.GetQualityLevel();
            int qualityCount = QualitySettings.names.Length;
            for (int i = 0; i < qualityCount; i++)
            {
                QualitySettings.SetQualityLevel(i, applyExpensiveChanges: false);
                QualitySettings.renderPipeline = asset;
            }
            QualitySettings.SetQualityLevel(prevLevel, applyExpensiveChanges: false);
        }

        private static bool UrpTypesAvailable()
        {
            return ResolveType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset") != null;
        }

        private static System.Type ResolveType(string fullName)
        {
            foreach (Assembly asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                System.Type t = asm.GetType(fullName);
                if (t != null) return t;
            }
            return null;
        }
    }
}
