using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;
using System.IO;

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
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        string[] guids = AssetDatabase.FindAssets("t:Scene");

        bool hasMenu = FindScene(guids, "MainMenu");
        bool hasStage = FindScene(guids, "StageOne");

        if (!hasMenu || !hasStage)
        {
            Debug.LogWarning(
                "DEAD INSIDE: Creating missing game scenes automatically."
            );

            DIProjectSetup.CreateForBuild();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        guids = AssetDatabase.FindAssets("t:Scene");

        List<EditorBuildSettingsScene> scenes =
            new List<EditorBuildSettingsScene>();

        AddScene(guids, "MainMenu", scenes);
        AddScene(guids, "StageOne", scenes);

        if (scenes.Count != 2)
        {
            Debug.LogError(
                "DEAD INSIDE: Required scenes are missing."
            );
            return;
        }

        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();

        Debug.Log(
            "DEAD INSIDE: BUILD SCENES READY: " + scenes.Count
        );
    }

    static bool FindScene(string[] guids, string sceneName)
    {
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (Path.GetFileNameWithoutExtension(path) == sceneName)
                return true;
        }

        return false;
    }

    static void AddScene(
        string[] guids,
        string sceneName,
        List<EditorBuildSettingsScene> scenes)
    {
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (Path.GetFileNameWithoutExtension(path) == sceneName)
            {
                scenes.Add(
                    new EditorBuildSettingsScene(path, true)
                );

                Debug.Log("Added build scene: " + path);
                return;
            }
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        FixScenes();

        if (EditorBuildSettings.scenes.Length != 2)
            throw new BuildFailedException(
                "DEAD INSIDE: MainMenu and StageOne are required."
            );
    }
}
