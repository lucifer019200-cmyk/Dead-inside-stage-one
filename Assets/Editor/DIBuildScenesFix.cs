using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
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


    static void ValidateGeneratedSceneLinks()
    {
        Scene stageScene=EditorSceneManager.OpenScene(StagePath,OpenSceneMode.Single);
        DIGameManager manager=null;
        DIHUD hud=null;
        DIVillageBuilder village=null;
        DIPlayer player=null;
        DIHealth playerHealth=null;
        DIAICompanion companion=null;
        DIHealth companionHealth=null;
        DICameraFollow cameraFollow=null;
        foreach(GameObject root in stageScene.GetRootGameObjects())
        {
            if(!manager)manager=root.GetComponent<DIGameManager>();
            if(!hud)hud=root.GetComponent<DIHUD>();
            if(!village)village=root.GetComponent<DIVillageBuilder>();
            if(!player)player=root.GetComponent<DIPlayer>();
            if(!companion)companion=root.GetComponent<DIAICompanion>();
            if(!cameraFollow)cameraFollow=root.GetComponent<DICameraFollow>();
            foreach(var child in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if(!child)continue;
                if(!manager)manager=child.GetComponent<DIGameManager>();
                if(!hud)hud=child.GetComponent<DIHUD>();
                if(!village)village=child.GetComponent<DIVillageBuilder>();
                if(!player)player=child.GetComponent<DIPlayer>();
                if(!companion)companion=child.GetComponent<DIAICompanion>();
                if(!cameraFollow)cameraFollow=child.GetComponent<DICameraFollow>();
            }
        }
        if(player)playerHealth=player.GetComponent<DIHealth>();
        if(companion)companionHealth=companion.GetComponent<DIHealth>();
        if(!manager||!hud||!village||!player||!playerHealth||!companion||!companionHealth||!cameraFollow)
            throw new BuildFailedException("DEAD INSIDE: StageOne is missing one or more required gameplay systems, characters, health components, or camera follow.");
        if(manager.player!=player || manager.companionHealth!=companionHealth || cameraFollow.target!=player.transform)
            throw new BuildFailedException("DEAD INSIDE: StageOne gameplay references are not connected (manager/player/companion/camera).");

        // Do not accept a menu-only or 2D-like scene as a playable 3D stage.
        Camera gameplayCamera=cameraFollow.GetComponent<Camera>();
        if(!gameplayCamera || gameplayCamera.orthographic || gameplayCamera.farClipPlane<100f)
            throw new BuildFailedException("DEAD INSIDE: StageOne requires a perspective 3D gameplay camera.");

        int playerRenderers=player.GetComponentsInChildren<Renderer>(true).Length;
        int companionRenderers=companion.GetComponentsInChildren<Renderer>(true).Length;
        int playerMeshes=player.GetComponentsInChildren<MeshFilter>(true).Length;
        int companionMeshes=companion.GetComponentsInChildren<MeshFilter>(true).Length;
        if(playerRenderers<15 || companionRenderers<15 || playerMeshes<15 || companionMeshes<15)
            throw new BuildFailedException("DEAD INSIDE: Castiel and Kayan 3D character geometry is incomplete.");

        if(village.GetType()!=typeof(DIVillageBuilder))
            throw new BuildFailedException("DEAD INSIDE: The 3D village environment builder is missing.");

        Scene menuScene=EditorSceneManager.OpenScene(MenuPath,OpenSceneMode.Single);
        bool menu=false,narrator=false,display=false,audio=false,menuCamera=false;
        foreach(GameObject root in menuScene.GetRootGameObjects())
        {
            if(root.GetComponent<DIMainMenu>())menu=true;
            if(root.GetComponent<DIAndroidNarrator>())narrator=true;
            if(root.GetComponent<DIAndroidDisplay>())display=true;
            if(root.GetComponent<DISoundManager>())audio=true;
            Camera rootCamera=root.GetComponent<Camera>();
            if(rootCamera && root.CompareTag("MainCamera"))menuCamera=true;
        }
        if(!menu||!narrator||!display||!audio||!menuCamera)
            throw new BuildFailedException("DEAD INSIDE: MainMenu is missing its menu controller, narrator, display settings, sound manager, or Main Camera.");
        EditorSceneManager.OpenScene(StagePath,OpenSceneMode.Single);
        Debug.Log("DEAD INSIDE: Scene links validated: menu, player, companion, HUD, village, camera and audio systems.");
    }

    static void ValidateAndroidConfiguration()
    {
        if(PlayerSettings.productName!="DEAD INSIDE")
            throw new BuildFailedException("DEAD INSIDE: Android product name is not configured.");
        if(PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)!="com.deadinside.stageone")
            throw new BuildFailedException("DEAD INSIDE: Android application identifier is incorrect.");
        if(!PlayerSettings.Android.startInFullscreen)
            throw new BuildFailedException("DEAD INSIDE: Android fullscreen launch is disabled.");
        if(PlayerSettings.defaultInterfaceOrientation!=UIOrientation.LandscapeLeft)
            throw new BuildFailedException("DEAD INSIDE: Default Android orientation must be landscape.");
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
           !manifest.Contains("android.intent.action.TTS_SERVICE") ||
           !manifest.Contains("android:screenOrientation=\"landscape\""))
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
        ValidateGeneratedSceneLinks();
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
