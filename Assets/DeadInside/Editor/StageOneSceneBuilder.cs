#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using DeadInside;

public static class StageOneSceneBuilder
{
    [MenuItem("Dead Inside/Create Stage One Test Scene")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject light = new GameObject("Moonlight");
        Light sun = light.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 0.65f;
        light.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

        RenderSettings.ambientLight = new Color(0.12f, 0.14f, 0.2f);
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Village_Ground";
        floor.transform.localScale = new Vector3(8f, 1f, 8f);

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Castiel_Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.32f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        player.AddComponent<PlayerVitals>();
        PlayerMotor motor = player.AddComponent<PlayerMotor>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 60f;
        cameraObject.AddComponent<AudioListener>();
        ThirdPersonCamera follow = cameraObject.AddComponent<ThirdPersonCamera>();
        follow.target = player.transform;
        motor.cameraTransform = cameraObject.transform;

        for (int i = 0; i < 4; i++)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = "Test_Enemy_" + (i + 1);
            enemy.transform.position = new Vector3((i - 1.5f) * 2.1f, 1f, 5f);
            enemy.AddComponent<Rigidbody>().isKinematic = true;
            enemy.AddComponent<EnemyHealth>();
        }

        GameObject input = new GameObject("MobileInput");
        input.AddComponent<MobileInput>();

        EditorSceneManager.MarkSceneDirty(scene);
        string folder = "Assets/DeadInside/Scenes";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/DeadInside", "Scenes");
        EditorSceneManager.SaveScene(scene, folder + "/StageOne_Test.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("DEAD INSIDE Stage One test scene created. Replace capsule placeholders with your Humanoid character and enemy models.");
    }
}
#endif
