using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aetheria.EditorTools
{
    /// <summary>
    /// One-shot command to create the Inn interior scene alongside SmokeTest.
    /// Creates <c>Assets/Scenes/Inn.unity</c> with a Bootstrap GameObject
    /// carrying <c>Aetheria.Bootstrap.InnSceneBootstrap</c>. Adds the scene
    /// to EditorBuildSettings so SceneManager.LoadScene("Inn") works at runtime.
    /// </summary>
    public static class InnSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/Inn.unity";

        [MenuItem("Aetheria/Create Inn Interior Scene")]
        public static void CreateInnScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject bootstrap = new GameObject("Bootstrap");
            bootstrap.AddComponent<Aetheria.Bootstrap.InnSceneBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            // Add to build settings, preserving SmokeTest as the first scene.
            List<EditorBuildSettingsScene> existing = new(EditorBuildSettings.scenes);
            bool already = false;
            foreach (var s in existing)
            {
                if (s.path == ScenePath) { already = true; break; }
            }
            if (!already)
            {
                existing.Add(new EditorBuildSettingsScene(ScenePath, enabled: true));
                EditorBuildSettings.scenes = existing.ToArray();
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[Aetheria] Inn interior scene created at {ScenePath}.");
        }
    }
}
