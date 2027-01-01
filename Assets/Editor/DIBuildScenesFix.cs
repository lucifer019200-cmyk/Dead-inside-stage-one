using UnityEditor;
using UnityEditor.SceneManagement;

public static class DIBuildScenesFix
{
    // Entry point configured in Unity Cloud Build > Pre-export method.
    public static void EnsureBuildScenes()
    {
        const string mainScenePath = "Assets/Main.unity";
        var mainScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(mainScenePath);

        if (mainScene != null)
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(mainScenePath, true)
            };
            return;
        }

        // Preserve the existing project setup path when the generated scene
        // is not present in the repository yet.
        Build.Setup();
    }
}
