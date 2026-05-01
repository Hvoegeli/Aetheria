using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Aetheria.EditorTools
{
    /// <summary>
    /// Applies the Aetheria Reborn canonical Player Settings (TASK-0002 step 4).
    /// Run via: Unity -batchmode -quit -executeMethod
    ///         Aetheria.EditorTools.PlayerSettingsBootstrap.Apply
    ///         -projectPath <client path>
    /// Or from the Editor menu: Aetheria → Apply Player Settings.
    /// Values mirror docs/TASKS.md TASK-0002 step 4 and WORLD_BIBLE.md "Mobile build targets".
    /// </summary>
    public static class PlayerSettingsBootstrap
    {
        [MenuItem("Aetheria/Apply Player Settings")]
        public static void Apply()
        {
            PlayerSettings.companyName = "Voegeli Studio";
            PlayerSettings.productName = "Aetheria Reborn";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.voegelistudio.aetheria");

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.useAnimatedAutorotation = true;

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Standard);

            AssetDatabase.SaveAssets();
            Debug.Log("[Aetheria] PlayerSettings applied: company=Voegeli Studio, product=Aetheria Reborn, " +
                      "bundle=com.voegelistudio.aetheria, orientation=Landscape, " +
                      "minSdk=26, IL2CPP, ARMv7+ARM64.");
        }
    }
}
