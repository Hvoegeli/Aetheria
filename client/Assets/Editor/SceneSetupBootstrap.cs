using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aetheria.EditorTools
{
    /// <summary>
    /// One-shot scene-creation command for TASK-0002 smoke test. Creates
    /// `Assets/Scenes/SmokeTest.unity` containing a single `Bootstrap`
    /// GameObject with SceneBootstrap attached. Saves the scene and adds it to
    /// EditorBuildSettings as the first scene so Play-button-from-anywhere works.
    /// Run once via: Unity -batchmode -quit -projectPath ... -executeMethod
    ///   Aetheria.EditorTools.SceneSetupBootstrap.CreateSmokeTestScene
    /// </summary>
    public static class SceneSetupBootstrap
    {
        private const string ScenePath = "Assets/Scenes/SmokeTest.unity";
        private const string ScenesFolder = "Assets/Scenes";

        [MenuItem("Aetheria/Create Smoke-Test Scene")]
        public static void CreateSmokeTestScene()
        {
            if (!AssetDatabase.IsValidFolder(ScenesFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject bootstrap = new GameObject("Bootstrap");
            bootstrap.AddComponent<Aetheria.Bootstrap.SceneBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, enabled: true)
            };
            AssetDatabase.SaveAssets();

            Debug.Log($"[Aetheria] SmokeTest scene created at {ScenePath} with Bootstrap GameObject. " +
                      "Open the scene and press Play to see procedural Stonecradle-ish placeholder.");
        }
    }
}
