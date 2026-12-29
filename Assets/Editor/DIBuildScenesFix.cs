using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;

[InitializeOnLoad]
public class DIBuildScenesFix : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    static DIBuildScenesFix()
    {
        EditorApplication.delayCall += FixScenes;
    }

    [MenuItem("DEAD INSIDE/FIX ANDROID BUILD SCENES")]
    public static void FixScenes()
    {
        string[] guids = AssetDatabase.FindAssets("t:Scene");
        List<EditorBuildSettingsScene> scenes =
            new List<EditorBuildSettingsScene>();

        AddScene(guids, "MainMenu", scenes);
        AddScene(guids, "StageOne", scenes);

        if (scenes.Count == 0)
        {
            Debug.LogError("DEAD INSIDE: NO SCENES FOUND!");
            return;
        }

        EditorBuildSettings.scenes = scenes.ToArray();

        Debug.Log("DEAD INSIDE: BUILD SCENES FIXED. Total: "
                  + scenes.Count);
    }

    static void AddScene(
        string[] guids,
        string sceneName,
        List<EditorBuildSettingsScene> scenes)
    {
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (System.IO.Path.GetFileNameWithoutExtension(path)
                == sceneName)
            {
                scenes.Add(
                    new EditorBuildSettingsScene(path, true)
                );

                Debug.Log("Added build scene: " + path);
                return;
            }
        }

        Debug.LogWarning("Scene not found: " + sceneName);
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        FixScenes();

        if (EditorBuildSettings.scenes.Length == 0)
            throw new BuildFailedException(
                "DEAD INSIDE: No scenes configured!"
            );
    }
}
