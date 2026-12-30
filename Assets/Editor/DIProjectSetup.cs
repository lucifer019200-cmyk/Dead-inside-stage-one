using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class DIProjectSetup {
    static bool suppressBuildDialog = false;
    public static void CreateForBuild() {
        suppressBuildDialog = true;
        try { Create(); }
        finally { suppressBuildDialog = false; }
    }

    static void AddHumanDetails(Transform root,bool castiel){
        Color armor=new Color(.055f,.065f,.085f), cloth=castiel?new Color(.55f,.055f,.07f):new Color(.06f,.22f,.48f), hair=new Color(.025f,.02f,.025f);
        GameObject Make(string n,Vector3 pos,Vector3 scale,Color color,PrimitiveType type=PrimitiveType.Cube){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(root);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().material.color=color;var c=o.GetComponent<Collider>();if(c)Object.DestroyImmediate(c);return o;}
        GameObject MakeOn(Transform parent,string n,Vector3 pos,Vector3 scale,Color color){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().material.color=color;var c=o.GetComponent<Collider>();if(c)Object.DestroyImmediate(c);return o;}
        Color skin=new Color(.68f,.52f,.42f);
        Make("Human head",new Vector3(0,.92f,.02f),new Vector3(.42f,.48f,.4f),skin,PrimitiveType.Sphere);
        Make("Black hair",new Vector3(0,1.16f,-.04f),new Vector3(.46f,.25f,.44f),hair,PrimitiveType.Sphere);
        Make("Hair Fringe",new Vector3(0,1.105f,.17f),new Vector3(.34f,.14f,.18f),hair,PrimitiveType.Sphere);
        Make("Left Ear",new Vector3(-.205f,.92f,.025f),new Vector3(.09f,.13f,.10f),skin,PrimitiveType.Sphere);
        Make("Right Ear",new Vector3(.205f,.92f,.025f),new Vector3(.09f,.13f,.10f),skin,PrimitiveType.Sphere);
        Color eyeWhite=new Color(.88f,.85f,.78f);
        Color pupil=new Color(.025f,.022f,.025f);
        Make("Left Eye",new Vector3(-.092f,.99f,.207f),new Vector3(.075f,.064f,.035f),eyeWhite,PrimitiveType.Sphere);
        Make("Right Eye",new Vector3(.092f,.99f,.207f),new Vector3(.075f,.064f,.035f),eyeWhite,PrimitiveType.Sphere);
        Make("Left Pupil",new Vector3(-.092f,.99f,.235f),new Vector3(.027f,.046f,.018f),pupil,PrimitiveType.Sphere);
        Make("Right Pupil",new Vector3(.092f,.99f,.235f),new Vector3(.027f,.046f,.018f),pupil,PrimitiveType.Sphere);
        Make("Left Eyebrow",new Vector3(-.092f,1.075f,.218f),new Vector3(.105f,.025f,.035f),hair);
        Make("Right Eyebrow",new Vector3(.092f,1.075f,.218f),new Vector3(.105f,.025f,.035f),hair);
        Make("Nose",new Vector3(0,.91f,.245f),new Vector3(.065f,.095f,.065f),skin,PrimitiveType.Sphere);
        Make("Mouth",new Vector3(0,.815f,.224f),new Vector3(.09f,.018f,.018f),new Color(.19f,.075f,.07f));
        if(castiel){
            Make("Long tied hair",new Vector3(0,.91f,-.30f),new Vector3(.18f,.70f,.18f),hair);
            Make("Left Loose Hair Strand",new Vector3(-.17f,.75f,-.20f),new Vector3(.09f,.42f,.10f),hair,PrimitiveType.Capsule);
            Make("Right Loose Hair Strand",new Vector3(.17f,.75f,-.20f),new Vector3(.09f,.42f,.10f),hair,PrimitiveType.Capsule);
            Make("Hair Tie",new Vector3(0,.72f,-.39f),new Vector3(.19f,.10f,.19f),new Color(.16f,.035f,.035f),PrimitiveType.Sphere);
            Make("Red Scarf",new Vector3(0,.62f,-.05f),new Vector3(.72f,.18f,.34f),cloth);
        }
        else {
            Make("Blue Scarf",new Vector3(0,.62f,-.05f),new Vector3(.68f,.16f,.3f),cloth);
            Make("Short Side Hair Left",new Vector3(-.19f,1.02f,-.015f),new Vector3(.10f,.25f,.18f),hair,PrimitiveType.Sphere);
            Make("Short Side Hair Right",new Vector3(.19f,1.02f,-.015f),new Vector3(.10f,.25f,.18f),hair,PrimitiveType.Sphere);
        }
        Make("Black chest armor",new Vector3(0,.38f,.02f),new Vector3(.78f,.62f,.48f),armor);
        Make("Lower Torso Armor",new Vector3(0,-.12f,.015f),new Vector3(.66f,.30f,.43f),armor);
        Make("Left shoulder armor",new Vector3(-.48f,.55f,0),new Vector3(.34f,.30f,.38f),armor,PrimitiveType.Sphere);
        Make("Right shoulder armor",new Vector3(.48f,.55f,0),new Vector3(.34f,.30f,.38f),armor,PrimitiveType.Sphere);
        // Layered torso and arm silhouette; deliberately primitive until rigged character assets are imported.
        Make("Leather Waist Belt",new Vector3(0,.08f,.015f),new Vector3(.72f,.16f,.49f),new Color(.12f,.075f,.045f));
        Make("Iron Belt Buckle",new Vector3(0,.08f,.27f),new Vector3(.16f,.14f,.045f),new Color(.34f,.31f,.25f));
        Make("Diagonal Chest Strap",new Vector3(-.08f,.39f,.265f),new Vector3(.12f,.66f,.055f),new Color(.14f,.095f,.065f));
        Make("Brotherhood Chest Crest",new Vector3(0,.40f,.285f),new Vector3(.14f,.20f,.055f),castiel?new Color(.62f,.12f,.09f):new Color(.12f,.34f,.68f),PrimitiveType.Sphere);
        var leftArmPivot=new GameObject("Left Arm Pivot");leftArmPivot.transform.SetParent(root,false);leftArmPivot.transform.localPosition=new Vector3(-.48f,.55f,0);
        MakeOn(leftArmPivot.transform,"Left Upper Arm",new Vector3(0,-.2f,0),new Vector3(.22f,.48f,.24f),armor);
        MakeOn(leftArmPivot.transform,"Left Forearm Guard",new Vector3(-.05f,-.53f,.04f),new Vector3(.25f,.36f,.29f),new Color(.085f,.095f,.12f));
        MakeOn(leftArmPivot.transform,"Left Glove",new Vector3(-.05f,-.74f,.07f),new Vector3(.22f,.18f,.23f),new Color(.12f,.085f,.065f));
        var rightArmPivot=new GameObject("Right Arm Pivot");rightArmPivot.transform.SetParent(root,false);rightArmPivot.transform.localPosition=new Vector3(.48f,.55f,0);
        MakeOn(rightArmPivot.transform,"Right Upper Arm",new Vector3(0,-.2f,0),new Vector3(.22f,.48f,.24f),armor);
        MakeOn(rightArmPivot.transform,"Right Forearm Guard",new Vector3(.05f,-.53f,.12f),new Vector3(.25f,.36f,.29f),new Color(.085f,.095f,.12f));
        MakeOn(rightArmPivot.transform,"Right Glove",new Vector3(.05f,-.74f,.16f),new Vector3(.22f,.18f,.23f),new Color(.12f,.085f,.065f));
        Make("Scarf Tail Left",new Vector3(-.24f,.42f,-.32f),new Vector3(.16f,.52f,.09f),cloth);
        Make("Scarf Tail Right",new Vector3(.24f,.39f,-.34f),new Vector3(.16f,castiel ? .72f : .38f,.09f),cloth);
        var legPivot=new GameObject("Right Leg Pivot");
        legPivot.transform.SetParent(root,false);
        legPivot.transform.localPosition=new Vector3(.22f,-.02f,.02f);
        var leg=GameObject.CreatePrimitive(PrimitiveType.Cube);
        leg.name="Right Upper Leg";leg.transform.SetParent(legPivot.transform,false);
        leg.transform.localPosition=new Vector3(0,-.25f,0);
        leg.transform.localScale=new Vector3(.23f,.55f,.25f);
        leg.GetComponent<Renderer>().material.color=armor;
        Object.DestroyImmediate(leg.GetComponent<Collider>());
        var boot=GameObject.CreatePrimitive(PrimitiveType.Cube);
        boot.name="Right Boot";boot.transform.SetParent(legPivot.transform,false);
        boot.transform.localPosition=new Vector3(0,castiel?-.59f:-.51f,.12f);
        boot.transform.localScale=new Vector3(.25f,.14f,.43f);
        boot.GetComponent<Renderer>().material.color=armor;
        Object.DestroyImmediate(boot.GetComponent<Collider>());
        var leftLegPivot=new GameObject("Left Leg Pivot");leftLegPivot.transform.SetParent(root,false);leftLegPivot.transform.localPosition=new Vector3(-.22f,-.02f,.02f);
        MakeOn(leftLegPivot.transform,"Left Leg",new Vector3(0,-.25f,0),new Vector3(.23f,.55f,.25f),armor);
        MakeOn(leftLegPivot.transform,"Left Boot",new Vector3(0,castiel?-.59f:-.51f,.12f),new Vector3(.25f,.14f,.43f),armor);
    }

    static GameObject CreateSword(Transform parent,string objectName,Vector3 localPosition,Quaternion localRotation,float scale)
    {
        var sword=new GameObject(objectName);
        sword.transform.SetParent(parent,false);
        sword.transform.localPosition=localPosition;
        sword.transform.localRotation=localRotation;
        sword.transform.localScale=Vector3.one*scale;

        var bladeMesh=new Mesh();
        bladeMesh.name=objectName+" Blade Mesh";
        bladeMesh.vertices=new Vector3[] {
            new Vector3(-.12f,-.022f,0),new Vector3(0,-.035f,0),
            new Vector3(.12f,-.022f,0),new Vector3(0,.035f,0),
            new Vector3(-.075f,-.016f,1.02f),new Vector3(0,-.024f,1.02f),
            new Vector3(.075f,-.016f,1.02f),new Vector3(0,.024f,1.02f),
            new Vector3(0,0,1.28f)
        };
        bladeMesh.triangles=new int[] {
            0,1,5,0,5,4, 1,2,6,1,6,5, 2,3,7,2,7,6, 3,0,4,3,4,7,
            4,5,8,5,6,8,6,7,8,7,4,8,
            0,3,2,0,2,1
        };
        bladeMesh.RecalculateNormals();
        var filter=sword.AddComponent<MeshFilter>();
        filter.sharedMesh=bladeMesh;
        var renderer=sword.AddComponent<MeshRenderer>();
        var bladeMaterial=new Material(Shader.Find("Standard"));
        bladeMaterial.color=new Color(.62f,.67f,.74f);
        bladeMaterial.SetFloat("_Metallic",.78f);
        bladeMaterial.SetFloat("_Glossiness",.72f);
        renderer.sharedMaterial=bladeMaterial;

        var guard=GameObject.CreatePrimitive(PrimitiveType.Cube);
        guard.name="Iron Crossguard";
        guard.transform.SetParent(sword.transform,false);
        guard.transform.localPosition=new Vector3(0,0,.045f);
        guard.transform.localScale=new Vector3(.56f,.075f,.13f);
        guard.transform.localRotation=Quaternion.Euler(0,0,-4f);
        guard.GetComponent<Renderer>().material.color=new Color(.24f,.27f,.32f);
        Object.DestroyImmediate(guard.GetComponent<Collider>());

        var grip=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        grip.name="Leather Sword Grip";
        grip.transform.SetParent(sword.transform,false);
        grip.transform.localPosition=new Vector3(0,0,-.17f);
        grip.transform.localRotation=Quaternion.Euler(90,0,0);
        grip.transform.localScale=new Vector3(.052f,.13f,.052f);
        grip.GetComponent<Renderer>().material.color=new Color(.12f,.075f,.05f);
        Object.DestroyImmediate(grip.GetComponent<Collider>());

        var pommel=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pommel.name="Iron Pommel";
        pommel.transform.SetParent(sword.transform,false);
        pommel.transform.localPosition=new Vector3(0,0,-.31f);
        pommel.transform.localScale=new Vector3(.13f,.13f,.13f);
        pommel.GetComponent<Renderer>().material.color=new Color(.31f,.33f,.37f);
        Object.DestroyImmediate(pommel.GetComponent<Collider>());

        var trailAnchor=new GameObject("Blade Trail Anchor");
        trailAnchor.transform.SetParent(sword.transform,false);
        trailAnchor.transform.localPosition=new Vector3(0,0,1.12f);
        var trail=trailAnchor.AddComponent<TrailRenderer>();
        trail.time=.14f;
        trail.startWidth=.075f;
        trail.endWidth=.005f;
        trail.startColor=new Color(.78f,.86f,.96f,.72f);
        trail.endColor=new Color(.78f,.86f,.96f,0f);
        Shader trailShader=Shader.Find("Sprites/Default");
        if(trailShader)trail.material=new Material(trailShader);
        trail.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.receiveShadows=false;
        return sword;
    }

    static GameObject MenuProp(Transform parent,string name,PrimitiveType type,Vector3 position,Vector3 scale,Color color)
    {
        var obj=GameObject.CreatePrimitive(type);
        obj.name=name;
        obj.transform.SetParent(parent,false);
        obj.transform.localPosition=position;
        obj.transform.localScale=scale;
        var renderer=obj.GetComponent<Renderer>();
        if(renderer)
        {
            var material=new Material(Shader.Find("Standard"));
            material.color=color;
            material.SetFloat("_Glossiness",.12f);
            renderer.sharedMaterial=material;
        }
        var collider=obj.GetComponent<Collider>();
        if(collider)Object.DestroyImmediate(collider);
        return obj;
    }


    static void ConfigureAndroidPlayerSettings()
    {
        PlayerSettings.productName="DEAD INSIDE";
        PlayerSettings.bundleVersion="0.1.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.deadinside.stageone");
        PlayerSettings.Android.bundleVersionCode=1;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.startInFullscreen=true;
        PlayerSettings.Android.optimizedFramePacing=true;
        PlayerSettings.Android.androidIsGame=true;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait=true;
        PlayerSettings.allowedAutorotateToLandscapeLeft=true;
        PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.colorSpace=ColorSpace.Gamma;
        PlayerSettings.stripEngineCode=true;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android,ManagedStrippingLevel.Low);
    }

    static void CreateMainMenu(){

        var menu=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("MAIN MENU").AddComponent<DIMainMenu>();
        new GameObject("DISPLAY SETTINGS").AddComponent<DIAndroidDisplay>();
        new GameObject("ANDROID NARRATOR").AddComponent<DIAndroidNarrator>();
        new GameObject("MENU AMBIENT AUDIO").AddComponent<DISoundManager>();

        var backdrop=new GameObject("RUINED VILLAGE MENU BACKDROP");
        Color stone=new Color(.105f,.115f,.14f),wood=new Color(.075f,.052f,.04f);
        MenuProp(backdrop.transform,"Dark Ground",PrimitiveType.Cube,new Vector3(0,-1.1f,15),new Vector3(42,.8f,44),new Color(.055f,.065f,.08f));
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*8f,z=17f+(side>0?3f:0f);
            MenuProp(backdrop.transform,"Ruined House Wall",PrimitiveType.Cube,new Vector3(x,1.2f,z),new Vector3(5.4f,4.6f,.5f),stone);
            MenuProp(backdrop.transform,"Broken Side Wall",PrimitiveType.Cube,new Vector3(x+side*2.45f,.7f,z-1.6f),new Vector3(.45f,3.2f,4.2f),stone);
            var beam=MenuProp(backdrop.transform,"Collapsed Roof Beam",PrimitiveType.Cube,new Vector3(x-side*.5f,3.7f,z-.5f),new Vector3(6f,.22f,.28f),wood);
            beam.transform.localRotation=Quaternion.Euler(0,0,side*13f);
            MenuProp(backdrop.transform,"Dark Window",PrimitiveType.Cube,new Vector3(x,1.9f,z-.27f),new Vector3(1.1f,1.4f,.06f),new Color(.018f,.022f,.032f));
        }
        var tree=MenuProp(backdrop.transform,"Old Dead Tree Trunk",PrimitiveType.Cylinder,new Vector3(-3.8f,2.4f,12f),new Vector3(.34f,2.5f,.34f),wood);
        tree.transform.localRotation=Quaternion.Euler(0,0,-8f);
        var branchA=MenuProp(backdrop.transform,"Dead Tree Branch A",PrimitiveType.Cube,new Vector3(-4.8f,4.1f,12f),new Vector3(2.5f,.18f,.2f),wood);
        branchA.transform.localRotation=Quaternion.Euler(0,0,-32f);
        var branchB=MenuProp(backdrop.transform,"Dead Tree Branch B",PrimitiveType.Cube,new Vector3(-2.8f,4.5f,12.2f),new Vector3(2.2f,.16f,.18f),wood);
        branchB.transform.localRotation=Quaternion.Euler(0,0,27f);
        var moon=MenuProp(backdrop.transform,"Pale Moon",PrimitiveType.Sphere,new Vector3(1.5f,8.2f,26f),new Vector3(4.5f,4.5f,.35f),new Color(.58f,.65f,.78f));
        var moonRenderer=moon.GetComponent<Renderer>();
        if(moonRenderer && moonRenderer.sharedMaterial.HasProperty("_EmissionColor"))
        {
            moonRenderer.sharedMaterial.EnableKeyword("_EMISSION");
            moonRenderer.sharedMaterial.SetColor("_EmissionColor",new Color(.34f,.42f,.62f)*.7f);
        }
        for(int i=0;i<5;i++)
        {
            float x=-12f+i*6f;
            var rubble=MenuProp(backdrop.transform,"Silhouette Rubble",PrimitiveType.Cube,new Vector3(x,-.45f,8f+(i%2)*2f),new Vector3(2.2f,.55f,1.4f),new Color(.09f,.095f,.11f));
            rubble.transform.localRotation=Quaternion.Euler(0,i*17f,(i%2==0)?8f:-7f);
        }

        var moonlight=new GameObject("MENU MOONLIGHT");
        var light=moonlight.AddComponent<Light>();
        light.type=LightType.Directional;
        light.intensity=.72f;
        light.color=new Color(.54f,.63f,.86f);
        moonlight.transform.rotation=Quaternion.Euler(36f,-28f,0f);
        RenderSettings.ambientLight=new Color(.12f,.13f,.18f);
        RenderSettings.fog=true;
        RenderSettings.fogColor=new Color(.035f,.045f,.07f);
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=16f;
        RenderSettings.fogEndDistance=42f;

        var cam=new GameObject("MENU CAMERA");
        cam.tag="MainCamera";
        cam.transform.position=new Vector3(0,2.2f,-8.5f);
        cam.transform.rotation=Quaternion.Euler(4f,0f,0f);
        var menuCamera=cam.AddComponent<Camera>();
        menuCamera.fieldOfView=54f;
        menuCamera.farClipPlane=100f;
        cam.AddComponent<AudioListener>();
        EditorSceneManager.SaveScene(menu,"Assets/Scenes/MainMenu.unity");
    }

    [MenuItem("DEAD INSIDE/CREATE ORIGINAL STAGE ONE")]
    public static void Create(){
        ConfigureAndroidPlayerSettings();
        if(!Directory.Exists("Assets/Scenes"))Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var manager=new GameObject("GAME SYSTEMS");manager.AddComponent<DIGameManager>();manager.AddComponent<DIHUD>();manager.AddComponent<DIBossBar>();manager.AddComponent<DIProgression>();manager.AddComponent<DIAndroidDisplay>();manager.AddComponent<DISoundManager>();
        var world=new GameObject("THE FORGOTTEN VILLAGE");world.AddComponent<DIVillageBuilder>();world.AddComponent<DIAtmosphere>();
        var player=GameObject.CreatePrimitive(PrimitiveType.Capsule);player.name="CASTIEL - PLAYER (TALLER / BROADER)";player.transform.position=new Vector3(0,.73f,0);player.transform.localScale=new Vector3(1.02f,1.10f,1.02f);
        player.GetComponent<Renderer>().material.color=new Color(.105f,.12f,.16f);Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        var cc=player.AddComponent<CharacterController>();cc.height=2.05f;cc.radius=.42f;cc.center=new Vector3(0,.36f,0);cc.stepOffset=.35f;cc.slopeLimit=48;
        player.AddComponent<DIHealth>();player.AddComponent<DIPlayer>();
        AddHumanDetails(player.transform,true);player.GetComponent<Renderer>().enabled=false;player.AddComponent<DIProceduralAnimation>();
        // Simple readable sword silhouette; replaceable by a rigged model later.
        var sword=CreateSword(player.transform,"Castiel - Iron Greatsword",new Vector3(.58f,-.12f,.48f),Quaternion.Euler(12,0,-18),1f);
        var companion=GameObject.CreatePrimitive(PrimitiveType.Capsule);companion.name="KAYAN - COMPANION (SHORTER / SLIMMER)";companion.transform.position=new Vector3(-2,.58f,-2);companion.transform.localScale=new Vector3(.82f,.88f,.82f);companion.GetComponent<Renderer>().material.color=new Color(.18f,.23f,.31f);Object.DestroyImmediate(companion.GetComponent<CapsuleCollider>());var kayanController=companion.AddComponent<CharacterController>();kayanController.height=2.0f;kayanController.radius=.32f;kayanController.center=new Vector3(0,.34f,0);kayanController.stepOffset=.3f;kayanController.slopeLimit=45;companion.AddComponent<DIHealth>();companion.AddComponent<DIAICompanion>();AddHumanDetails(companion.transform,false);companion.GetComponent<Renderer>().enabled=false;companion.AddComponent<DIProceduralAnimation>();
        var kayanSword=CreateSword(companion.transform,"Kayan - Fallen Sword",new Vector3(.58f,-.12f,.48f),Quaternion.Euler(12,0,-18),.84f);
        var cam=new GameObject("MAIN CAMERA");cam.tag="MainCamera";cam.transform.position=new Vector3(0,5,-7);var camera=cam.AddComponent<Camera>();camera.fieldOfView=62;camera.nearClipPlane=.1f;camera.farClipPlane=320;cam.AddComponent<AudioListener>();var follow=cam.AddComponent<DICameraFollow>();follow.target=player.transform;
        var moon=new GameObject("COLD MOONLIGHT");var light=moon.AddComponent<Light>();light.type=LightType.Directional;light.intensity=.72f;light.color=new Color(.55f,.62f,.85f);moon.transform.rotation=Quaternion.Euler(45,-35,0);
        var gm=manager.GetComponent<DIGameManager>();gm.player=player.GetComponent<DIPlayer>();gm.companionHealth=companion.GetComponent<DIHealth>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/StageOne.unity");
        CreateMainMenu();
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/StageOne.unity", true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (!suppressBuildDialog) EditorUtility.DisplayDialog("DEAD INSIDE","Main Menu and Stage One scenes created. Open Assets/Scenes/MainMenu.unity to test the menu.","OK");
    }
}
