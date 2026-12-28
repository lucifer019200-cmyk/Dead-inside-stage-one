#if UNITY_EDITOR
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public class StageOneBuildSetup : IPreprocessBuildWithReport
{
    static StageOneBuildSetup()
    {
        EditorApplication.delayCall += EnsureStageOneReady;
    }

    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureStageOneReady();
    }

    private static void EnsureStageOneReady()
    {
        const string scenePath = "Assets/DeadInside/Scenes/StageOne_Test.unity";

        if (!File.Exists(scenePath))
        {
            StageOneSceneBuilder.CreateScene();
            AssetDatabase.Refresh();
        }

        if (!File.Exists(scenePath))
        {
            throw new BuildFailedException(
                "Stage One scene could not be created."
            );
        }

        List<EditorBuildSettingsScene> scenes =
            new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        int index = scenes.FindIndex(s => s.path == scenePath);

        if (index < 0)
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        else
            scenes[index] = new EditorBuildSettingsScene(scenePath, true);

        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();

        Debug.Log("DEAD INSIDE: Stage One scene is ready.");
    }
}
#endif
