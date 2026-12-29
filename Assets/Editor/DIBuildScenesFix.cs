using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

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
            Debug.Log("DEAD INSIDE: Generating complete game scenes.");

            DIProjectSetup.CreateForBuild();

            AssetDatabase.Refresh(
                ImportAssetOptions.ForceSynchronousImport
            );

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

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureBuildScenes();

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
