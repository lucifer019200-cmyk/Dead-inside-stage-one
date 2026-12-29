using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;
using System.IO;

[InitializeOnLoad]
public class DIBuildScenesFix : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    const string MenuPath = "Assets/Scenes/MainMenu.unity";
    const string StagePath = "Assets/Scenes/StageOne.unity";

    static DIBuildScenesFix()
    {
        EditorApplication.delayCall += EnsureBuildScenes;
    }

    [MenuItem("DEAD INSIDE/FIX ANDROID BUILD SCENES")]
    public static void EnsureBuildScenes()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        bool missing =
            !File.Exists(MenuPath) ||
            !File.Exists(StagePath);

        if (missing)
        {
            UnityEngine.Debug.LogWarning(
                "DEAD INSIDE: Generating missing scenes."
            );

            DIProjectSetup.CreateForBuild();
        }

        AssetDatabase.Refresh(
            ImportAssetOptions.ForceSynchronousImport
        );

        var scenes = new List<EditorBuildSettingsScene>();

        string[] paths = { MenuPath, StagePath };

        foreach (string path in paths)
        {
            var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);

            if (asset == null || !File.Exists(path))
            {
                UnityEngine.Debug.LogError(
                    "DEAD INSIDE: Missing scene: " + path
                );
                return;
            }

            scenes.Add(new EditorBuildSettingsScene(path, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();

        UnityEngine.Debug.Log(
            "DEAD INSIDE: BUILD SCENES READY: " + scenes.Count
        );
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureBuildScenes();

        if (EditorBuildSettings.scenes == null ||
            EditorBuildSettings.scenes.Length != 2)
        {
            throw new BuildFailedException(
                "DEAD INSIDE: MainMenu and StageOne are required."
            );
        }
    }
}
