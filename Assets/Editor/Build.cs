using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Build {
    [MenuItem("Dead Inside/Setup")]
    public static void Setup() {
        if (!Resources.Load<Material>("Base")) AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), "Assets/Resources/Base.mat");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var c = new GameObject("Main Camera"); c.tag = "MainCamera"; c.AddComponent<Camera>(); c.AddComponent<AudioListener>();
        new GameObject("Game").AddComponent<Game>();
        EditorSceneManager.SaveScene(scene, "Assets/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Main.unity", true) };
        PlayerSettings.productName = "Dead Inside";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.deadinside.game");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
    }
    public static void Android() {
        Setup();
        var r = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "build/Android/DeadInside.apk", BuildTarget.Android, BuildOptions.None);
        if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
