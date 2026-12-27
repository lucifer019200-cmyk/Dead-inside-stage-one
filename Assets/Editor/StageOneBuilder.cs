#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class StageOneBuilder
{
    [MenuItem("Tools/DEAD INSIDE/Build Stage One Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.12f, 0.10f, 0.16f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.12f, 0.10f, 0.17f);
        RenderSettings.fogDensity = 0.012f;

        var light = new GameObject("Moonlight").AddComponent<Light>();
        light.type = LightType.Directional; light.color = new Color(0.55f, 0.58f, 0.85f);
        light.intensity = 0.65f; light.transform.rotation = Quaternion.Euler(35, -35, 0);

        MakePrimitive("Ground_RuinedVillage", PrimitiveType.Cube, new Vector3(0,-0.5f,4), new Vector3(45,1,55), new Color(0.18f,0.17f,0.2f));
        for (int i=0;i<18;i++)
        {
            float x = (i%6-3)*6f;
            float z = (i/6)*13f + 2;
            var ruin = MakePrimitive("RuinedWall_"+i, PrimitiveType.Cube, new Vector3(x,1.2f,z), new Vector3(3.5f,2.4f,0.6f), new Color(0.22f,0.20f,0.24f));
            ruin.transform.rotation = Quaternion.Euler(0, (i*37)%90, (i%3-1)*8);
        }

        var player = MakePrimitive("Castiel_TEMP_REPLACE_WITH_APPROVED_MODEL", PrimitiveType.Capsule, new Vector3(0,1, -4), Vector3.one, new Color(0.16f,0.18f,0.25f));
        player.tag = "Player";
        var cc = player.AddComponent<CharacterController>(); cc.height=2; cc.radius=0.42f;
        var health = player.AddComponent<Health>();
        var motor = player.AddComponent<ThirdPersonMotor>();
        var combat = player.AddComponent<PlayerCombat>();
        var skills = player.AddComponent<SkillSystem>();
        var potions = player.AddComponent<PotionInventory>(); potions.health = health;
        var shop = player.AddComponent<ShopSystem>(); shop.coins = SaveSystem.LoadCoins();
        var audio = player.AddComponent<AudioSource>();
        combat.audioSource=audio; skills.audioSource=audio;

        var cameraObj = new GameObject("ThirdPersonCamera");
        var cam = cameraObj.AddComponent<Camera>(); cam.tag="MainCamera";
        var follow = cameraObj.AddComponent<ThirdPersonCamera>(); follow.target=player.transform;
        motor.cameraTransform=cameraObj.transform;

        MakeEnemy("VillageWraith_A", new Vector3(5,1,8), new Color(0.28f,0.12f,0.3f));
        MakeEnemy("VillageWraith_B", new Vector3(-6,1,15), new Color(0.28f,0.12f,0.3f));
        var boss = MakeEnemy("FrostLord_BOSS_TEMP_REPLACE_WITH_APPROVED_MODEL", new Vector3(0,1,31), new Color(0.35f,0.55f,0.75f));
        boss.transform.localScale = new Vector3(1.8f,2.5f,1.8f);
        boss.GetComponent<Health>().maxHealth = 350;

        var canvasGO = new GameObject("PrototypeHUD");
        var canvas = canvasGO.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        var hud = new GameObject("HUD_Note").AddComponent<UnityEngine.UI.Text>();
        hud.transform.SetParent(canvas.transform,false);
        hud.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        hud.text = "DEAD INSIDE  |  STAGE ONE\nPrototype controls: WASD + Space + Shift (Editor)\nConnect mobile UI buttons to MobileActionButton methods.";
        hud.fontSize=20; hud.color=Color.white;
        hud.rectTransform.anchorMin=new Vector2(0,1); hud.rectTransform.anchorMax=new Vector2(1,1);
        hud.rectTransform.pivot=new Vector2(0.5f,1); hud.rectTransform.anchoredPosition=new Vector2(0,-20);
        hud.rectTransform.sizeDelta=new Vector2(-30,100);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/StageOne.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("DEAD INSIDE Stage One greybox scene created.");
    }

    static GameObject MakeEnemy(string name, Vector3 pos, Color color)
    {
        var go=MakePrimitive(name,PrimitiveType.Capsule,pos,Vector3.one,color);
        go.AddComponent<Health>(); go.AddComponent<EnemyAI>();
        return go;
    }
    static GameObject MakePrimitive(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
    {
        var go=GameObject.CreatePrimitive(type); go.name=name; go.transform.position=pos; go.transform.localScale=scale;
        var mat=new Material(Shader.Find("Standard")); mat.color=color;
        var renderer=go.GetComponent<Renderer>(); if(renderer) renderer.sharedMaterial=mat;
        return go;
    }
}
#endif
