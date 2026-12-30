using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

[InitializeOnLoad]
public class DIBuildScenesFix : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    const string MenuPath = "Assets/Scenes/MainMenu.unity";
    const string StagePath = "Assets/Scenes/StageOne.unity";

    static bool generated;

    static DIBuildScenesFix()
    {
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(MenuPath, true),
            new EditorBuildSettingsScene(StagePath, true)
        };

        EditorApplication.delayCall += EnsureBuildScenes;
    }

    [MenuItem("DEAD INSIDE/FIX ANDROID BUILD SCENES")]
    public static void EnsureBuildScenes()
    {
        if (!generated)
        {
            bool scenesExist =
                AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuPath) != null &&
                AssetDatabase.LoadAssetAtPath<SceneAsset>(StagePath) != null;

            if (!scenesExist)
            {
                Debug.Log("DEAD INSIDE: Generating missing game scenes.");

                DIProjectSetup.CreateForBuild();

                AssetDatabase.Refresh(
                    ImportAssetOptions.ForceSynchronousImport
                );
            }

            generated = true;
        }

        var menu = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuPath);
        var stage = AssetDatabase.LoadAssetAtPath<SceneAsset>(StagePath);

        if (menu == null || stage == null)
        {
            generated = false;
            throw new BuildFailedException(
                "DEAD INSIDE: Scene generation failed."
            );
        }

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(MenuPath, true),
            new EditorBuildSettingsScene(StagePath, true)
        };

        AssetDatabase.SaveAssets();

        Debug.Log("DEAD INSIDE: BUILD SCENES READY: 2");
    }


    static void ValidateAndroidConfiguration()
    {
        if(PlayerSettings.productName!="DEAD INSIDE")
            throw new BuildFailedException("DEAD INSIDE: Android product name is not configured.");
        if(PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)!="com.deadinside.stageone")
            throw new BuildFailedException("DEAD INSIDE: Android application identifier is incorrect.");
        if(!PlayerSettings.Android.startInFullscreen)
            throw new BuildFailedException("DEAD INSIDE: Android fullscreen launch is disabled.");
        if((int)PlayerSettings.Android.minSdkVersion<(int)AndroidSdkVersions.AndroidApiLevel23)
            throw new BuildFailedException("DEAD INSIDE: Android minimum SDK must be API 23 or newer.");
        AndroidArchitecture architectures=PlayerSettings.Android.targetArchitectures;
        if((architectures&AndroidArchitecture.ARM64)==0)
            throw new BuildFailedException("DEAD INSIDE: ARM64 Android architecture is required.");

        const string manifestPath="Assets/Plugins/Android/AndroidManifest.xml";
        if(!File.Exists(manifestPath))
            throw new BuildFailedException("DEAD INSIDE: Android manifest is missing.");
        string manifest=File.ReadAllText(manifestPath);
        if(!manifest.Contains("UnityPlayerActivity") ||
           !manifest.Contains("android:exported=\"true\"") ||
           !manifest.Contains("android.intent.action.MAIN") ||
           !manifest.Contains("android.intent.category.LAUNCHER") ||
           !manifest.Contains("android.intent.action.TTS_SERVICE"))
            throw new BuildFailedException("DEAD INSIDE: Android launcher or text-to-speech entries are incomplete.");

        string[] requiredFiles={
            "Assets/Scripts/DIMobileInput.cs",
            "Assets/Scripts/DICameraFollow.cs",
            "Assets/Scripts/DIAndroidNarrator.cs",
            "Assets/Scripts/DISoundManager.cs",
            "Assets/Scripts/DIGameManager.cs",
            "Assets/Scripts/DIVillageBuilder.cs"
        };
        foreach(string path in requiredFiles)
            if(!File.Exists(path))
                throw new BuildFailedException("DEAD INSIDE: Required source file is missing: "+path);

        Debug.Log("DEAD INSIDE: Android settings and required files validated.");
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        // Regenerate from the current source before every build so character,
        // environment and gameplay setup changes cannot be hidden by cached scenes.
        DIProjectSetup.CreateForBuild();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        generated = true;

        EnsureBuildScenes();
        ValidateAndroidConfiguration();

        if (EditorBuildSettings.scenes == null ||
            EditorBuildSettings.scenes.Length != 2 ||
            !EditorBuildSettings.scenes[0].enabled ||
            !EditorBuildSettings.scenes[1].enabled)
        {
            throw new BuildFailedException(
                "DEAD INSIDE: MainMenu and StageOne are required."
            );
        }
    }
}
