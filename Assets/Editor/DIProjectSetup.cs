using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class DIProjectSetup {
    [MenuItem("DEAD INSIDE/CREATE ORIGINAL STAGE ONE")]
    public static void Create(){
        if(!Directory.Exists("Assets/Scenes"))Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var manager=new GameObject("GAME SYSTEMS");manager.AddComponent<DIGameManager>();manager.AddComponent<DIHUD>();
        var world=new GameObject("THE FORGOTTEN VILLAGE");world.AddComponent<DIVillageBuilder>();world.AddComponent<DIAtmosphere>();
        var player=GameObject.CreatePrimitive(PrimitiveType.Capsule);player.name="CASTIEL - PLAYER";player.transform.position=new Vector3(0,1,0);player.transform.localScale=new Vector3(.88f,1.05f,.88f);
        player.GetComponent<Renderer>().material.color=new Color(.105f,.12f,.16f);Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        var cc=player.AddComponent<CharacterController>();cc.height=2.05f;cc.radius=.42f;cc.center=new Vector3(0,1,0);cc.stepOffset=.35f;cc.slopeLimit=48;
        player.AddComponent<DIHealth>();player.AddComponent<DIPlayer>();
        // Simple readable sword silhouette; replaceable by a rigged model later.
        var sword=GameObject.CreatePrimitive(PrimitiveType.Cube);sword.name="Castiel - Iron Greatsword";sword.transform.SetParent(player.transform);sword.transform.localPosition=new Vector3(.58f,.25f,.48f);sword.transform.localRotation=Quaternion.Euler(12,0,-18);sword.transform.localScale=new Vector3(.12f,.12f,1.25f);sword.GetComponent<Renderer>().material.color=new Color(.48f,.52f,.58f);Object.DestroyImmediate(sword.GetComponent<Collider>());
        var grip=GameObject.CreatePrimitive(PrimitiveType.Cube);grip.name="Sword Grip";grip.transform.SetParent(sword.transform);grip.transform.localPosition=new Vector3(0,0,-.52f);grip.transform.localScale=new Vector3(1.5f,1.5f,.22f);grip.GetComponent<Renderer>().material.color=new Color(.16f,.09f,.06f);Object.DestroyImmediate(grip.GetComponent<Collider>());
        var companion=GameObject.CreatePrimitive(PrimitiveType.Capsule);companion.name="KAYAN - COMPANION";companion.transform.position=new Vector3(-2,1,-2);companion.transform.localScale=new Vector3(.78f,1f,.78f);companion.GetComponent<Renderer>().material.color=new Color(.18f,.23f,.31f);companion.AddComponent<DIHealth>();companion.AddComponent<DIAICompanion>();
        var cam=new GameObject("MAIN CAMERA");cam.tag="MainCamera";cam.transform.position=new Vector3(0,5,-7);var camera=cam.AddComponent<Camera>();camera.fieldOfView=62;camera.nearClipPlane=.1f;camera.farClipPlane=180;cam.AddComponent<AudioListener>();var follow=cam.AddComponent<DICameraFollow>();follow.target=player.transform;
        var moon=new GameObject("COLD MOONLIGHT");var light=moon.AddComponent<Light>();light.type=LightType.Directional;light.intensity=.72f;light.color=new Color(.55f,.62f,.85f);moon.transform.rotation=Quaternion.Euler(45,-35,0);
        var gm=manager.GetComponent<DIGameManager>();gm.player=player.GetComponent<DIPlayer>();gm.companionHealth=companion.GetComponent<DIHealth>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/StageOne.unity");AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("DEAD INSIDE","Original Stage One scene created. Open Assets/Scenes/StageOne.unity and press Play.","OK");
    }
}
