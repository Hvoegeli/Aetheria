using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aetheria.EditorTools
{
    public static class ShrineSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/Shrine.unity";

        [MenuItem("Aetheria/Create Shrine Interior Scene")]
        public static void CreateShrineScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject bootstrap = new GameObject("Bootstrap");
            bootstrap.AddComponent<Aetheria.Bootstrap.ShrineSceneBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            List<EditorBuildSettingsScene> existing = new(EditorBuildSettings.scenes);
            bool already = false;
            foreach (var s in existing) if (s.path == ScenePath) { already = true; break; }
            if (!already)
            {
                existing.Add(new EditorBuildSettingsScene(ScenePath, enabled: true));
                EditorBuildSettings.scenes = existing.ToArray();
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[Aetheria] Shrine interior scene created at {ScenePath}.");
        }
    }
}
