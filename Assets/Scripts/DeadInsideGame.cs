using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeadInsideGame : MonoBehaviour
{
    public enum ScreenMode { Language, MainMenu, Loading, Playing, Pause, Shop, Skills, Death }
    public ScreenMode Mode = ScreenMode.Language;

    [Serializable] public class SaveData
    {
        public string language = "";
        public int gold = 300, potions = 3, upgradePoints = 0, weaponMaterials = 0, skillMaterials = 0;
        public int maxEnergy = 100, swordLevel = 1, powerLevel = 1;
        public float energyCharge = 8f;
        public float musicVolume = .4f, effectsVolume = .75f, cameraSensitivity = 1f;
        public float masterVolume = 1f, energyEfficiency = 1f;
        public float hudScale = 1f;
        public int shadowArcLevel = 1;
        public bool editHud;
        public int graphicsQuality = 1;
        public bool[] checkpoint = new bool[4];
        public bool[] chestOpened = new bool[4];
        public bool[] bossesDefeated = new bool[2];
        public int lastCheckpoint = 0;
        public Vector3 checkpointPos = new Vector3(0, 1, 0);
        public int castielKills;
        public bool shadowArcUnlocked;
    }

    void ToggleHudEdit()
    {
        save.editHud=!save.editHud;
        Save();
        ShowMainMenu();
    }

    void ToggleLanguage()
    {
        save.language=save.language=="Arabic"?"English":"Arabic";
        Save();
        ShowMainMenu();
    }

    public void BossEntrance(string name,string line)
    {
        bossPanel.SetActive(true);
        if(save.language=="Arabic")
        {
            bool ashen=name.Contains("Ashen");
            bossNameText.text=ashen?"حارس الرماد":"فير، ذئب الحداد";
            line=ashen?"حارس الرماد: اركع يا وريث النصل الأحمر.":"فير: سيسقط أخوك قبل الفجر.";
        }
        else bossNameText.text=name;
        bossDialogue.text=ShapeIfArabic(line);
        ShowNotice(line);
        StartCoroutine(BossResponse(name));
    }

    IEnumerator BossResponse(string bossName)
    {
        yield return new WaitForSeconds(2.2f);
        string response=save.language=="Arabic"
            ?"كاستيل: لن أسمح لك بالوصول إلى أخي."
            :"Castiel: You will not reach my brother.";
        bossDialogue.text=ShapeIfArabic(response);
        ShowNotice(response);
    }

    SaveData save = new SaveData();
    Transform player, kayan, cameraRig;
    public Transform Player { get { return player; } }
    public Transform Kayan { get { return kayan; } }
    public bool KayanDown { get { return kayanDown; } }
    public bool LayoutEditMode { get { return save.editHud; } }
    CharacterController playerCC;
    AudioSource music, effects;
    Font uiFont;
    AudioClip swingSfx, impactSfx, powerSfx, healSfx;
    Canvas canvas;
    RectTransform hud, joystickKnob;
    Image castielHp, kayanHp, swordEnergy, bossHp, enemyGuard;
    Text goldText, stageText, potionText, noticeText, bossNameText, bossDialogue, castielNameText, kayanNameText, enemyGuardName;
    GameObject noticePanel, bossPanel, enemyGuardPanel, finisherText;
    Dictionary<string, Button> buttons = new Dictionary<string, Button>();
    List<EnemyActor> enemies = new List<EnemyActor>();
    List<Transform> checkpoints = new List<Transform>();
    float energy, hp = 100, kayanHpValue = 100, movePower, attackCooldown, dodgeCooldown, specialCooldown, jumpCooldown, shieldCooldown;
    bool dead, kayanDown, gameStarted, dodgeActive, finisherAvailable;
    Vector2 joystick;
    Vector3 moveDirection;
    float bossDefeated;
    float dodgeWindow;
    float kayanAttackTimer, comboTimer;
    int comboCount;
    float cameraYaw, cameraPitch=12f;
    bool finisherReady;
    bool shieldActive;
    EnemyActor finisherTarget;

    void Awake()
    {
        Load();
        ApplyGraphicsQuality(save.graphicsQuality);
        Application.targetFrameRate=save.graphicsQuality==0?30:60;
        Screen.sleepTimeout=SleepTimeout.NeverSleep;
        bossDefeated=save.bossesDefeated[0]&&save.bossesDefeated[1]?2:save.bossesDefeated[0]||save.bossesDefeated[1]?1:0;
        BuildWorld();
        BuildUI();
        ApplyLanguage();
        if(PlayerPrefs.GetInt("DI_START_NEW",0)==1)
        {
            PlayerPrefs.DeleteKey("DI_START_NEW");
            PlayerPrefs.Save();
            StartGame(false);
        }
    }

    void Load()
    {
        if (PlayerPrefs.HasKey("DI_SAVE"))
        {
            string json=PlayerPrefs.GetString("DI_SAVE");
            save=JsonUtility.FromJson<SaveData>(json);
            if(!json.Contains("\"masterVolume\""))save.masterVolume=1f;
            if(!json.Contains("\"energyEfficiency\""))save.energyEfficiency=1f;
            if(!json.Contains("\"hudScale\""))save.hudScale=1f;
            if(!json.Contains("\"shadowArcLevel\""))save.shadowArcLevel=1;
        }
        if (save == null) save = new SaveData();
        if(save.maxEnergy<1)save.maxEnergy=100;
        if(save.energyCharge<1)save.energyCharge=8;
        if(save.energyEfficiency<.1f)save.energyEfficiency=1f;
        if(save.masterVolume<0||save.masterVolume>1)save.masterVolume=1f;
        if(save.shadowArcLevel<1)save.shadowArcLevel=1;
        if (save.checkpoint == null || save.checkpoint.Length != 4) save.checkpoint = new bool[4];
        if (save.chestOpened == null || save.chestOpened.Length != 4) save.chestOpened = new bool[4];
        if (save.bossesDefeated == null || save.bossesDefeated.Length != 2) save.bossesDefeated = new bool[2];
        energy = save.maxEnergy;
    }

    void Save()
    {
        PlayerPrefs.SetString("DI_SAVE", JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }

    void BuildWorld()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.07f,.08f,.11f);
        RenderSettings.fogDensity = .012f;
        var light = new GameObject("Moonlight").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(52,-28,0);
        light.color = new Color(.56f,.62f,.82f);
        light.intensity = .9f;

        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.volume = save.musicVolume*save.masterVolume;
        music.clip = Resources.Load<AudioClip>("Audio/ExplorationTheme");
        effects = gameObject.AddComponent<AudioSource>();
        effects.volume = save.effectsVolume*save.masterVolume;
        uiFont = Resources.Load<Font>("Fonts/DejaVuSans");
        swingSfx = BuildSfx("SwordSwing", 420, .12f);
        impactSfx = BuildSfx("SwordImpact", 120, .16f);
        powerSfx = BuildSfx("PowerStrike", 75, .32f);
        healSfx = BuildSfx("PotionChime", 680, .2f);

        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Abandoned Village Ground";
        ground.transform.localScale = new Vector3(180,.5f,180);
        ground.transform.position = new Vector3(0,-.25f,0);
        ground.GetComponent<Renderer>().material.color = new Color(.09f,.095f,.09f);

        CreateVillage();
        player = CreateHero("CASTIEL", new Color(.20f,.18f,.25f), save.checkpointPos);
        playerCC = player.gameObject.AddComponent<CharacterController>();
        playerCC.height = 2f; playerCC.center = new Vector3(0,1f,0); playerCC.radius = .42f;
        AddSword(player);

        kayan = CreateHero("KAYAN", new Color(.12f,.25f,.48f), save.checkpointPos + new Vector3(2,0,1));
        AddSword(kayan);

        cameraRig = new GameObject("ThirdPersonCamera").transform;
        cameraRig.position = player.position + new Vector3(0,4,-7);

        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.transform.SetParent(cameraRig);
        cam.transform.localPosition = new Vector3(0,1,0);
        cam.transform.localRotation = Quaternion.Euler(12,0,0);
        cam.nearClipPlane = .1f;

        CreateEnemies();
        CreateCheckpoints();
        CreateChests();
    }

    Transform CreateHero(string name, Color armor, Vector3 pos)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        bool castiel=name=="CASTIEL";
        Color scarfColor=castiel?new Color(.48f,.045f,.09f):new Color(.035f,.14f,.48f);
        Color metal=new Color(.20f,.22f,.28f);
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = name + "_Body";
        body.transform.SetParent(go.transform);
        body.transform.localPosition = new Vector3(0,1,0);
        body.transform.localScale = new Vector3(.8f,1f,.8f);
        body.GetComponent<Renderer>().material.color = armor;

        var cloak = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cloak.name = "Cloak";
        cloak.transform.SetParent(go.transform);
        cloak.transform.localPosition = new Vector3(0,.9f,-.38f);
        cloak.transform.localScale = new Vector3(1.05f,1.7f,.12f);
        cloak.GetComponent<Renderer>().material.color = scarfColor;

        var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(go.transform);
        head.transform.localPosition = new Vector3(0,2.15f,0);
        head.transform.localScale = Vector3.one * .48f;
        head.GetComponent<Renderer>().material.color = new Color(.72f,.57f,.45f);

        var hair=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hair.name="DarkHair";
        hair.transform.SetParent(go.transform);
        hair.transform.localPosition=new Vector3(0,2.38f,-.015f);
        hair.transform.localScale=new Vector3(.53f,.34f,.52f);
        hair.GetComponent<Renderer>().material.color=new Color(.025f,.022f,.035f);
        if(castiel)
        {
            var ponytail=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            ponytail.name="CastielPonytail";
            ponytail.transform.SetParent(go.transform);
            ponytail.transform.localPosition=new Vector3(0,2.03f,-.38f);
            ponytail.transform.localRotation=Quaternion.Euler(40,0,0);
            ponytail.transform.localScale=new Vector3(.18f,.55f,.18f);
            ponytail.GetComponent<Renderer>().material.color=new Color(.025f,.022f,.035f);
        }

        var scarf=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        scarf.name="BrotherScarf";
        scarf.transform.SetParent(go.transform);
        scarf.transform.localPosition=new Vector3(0,1.82f,0);
        scarf.transform.localScale=new Vector3(.48f,.12f,.48f);
        scarf.GetComponent<Renderer>().material.color=scarfColor;
        for(int side=-1;side<=1;side+=2)
        {
            var pauldron=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pauldron.name="ShoulderArmor";
            pauldron.transform.SetParent(go.transform);
            pauldron.transform.localPosition=new Vector3(side*.43f,1.56f,0);
            pauldron.transform.localScale=new Vector3(.48f,.26f,.48f);
            pauldron.GetComponent<Renderer>().material.color=metal;

            var eye=GameObject.CreatePrimitive(PrimitiveType.Cube);
            eye.name="Eye";
            eye.transform.SetParent(go.transform);
            eye.transform.localPosition=new Vector3(side*.105f,2.18f,.22f);
            eye.transform.localScale=new Vector3(.085f,.035f,.025f);
            eye.GetComponent<Renderer>().material.color=castiel?new Color(.55f,.1f,.12f):new Color(.18f,.65f,.92f);
        }
        return go.transform;
    }

    void AddSword(Transform hero)
    {
        var sword = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sword.name = hero.name + "_Sword";
        sword.transform.SetParent(hero);
        sword.transform.localPosition = new Vector3(.68f,.95f,.25f);
        sword.transform.localRotation = Quaternion.Euler(0,0,-28);
        sword.transform.localScale = new Vector3(.07f,1.55f,.08f);
        sword.GetComponent<Renderer>().material.color = hero.name == "CASTIEL" ? new Color(.9f,.12f,.12f) : new Color(.2f,.75f,1f);
        var trail=sword.AddComponent<TrailRenderer>();
        trail.time=.18f;
        trail.startWidth=.08f;
        trail.endWidth=0;
        trail.minVertexDistance=.04f;
        trail.numCapVertices=2;
        trail.material=new Material(Shader.Find("Sprites/Default"));
        trail.startColor=hero.name=="CASTIEL"?new Color(1,.12f,.08f,.75f):new Color(.2f,.7f,1,.65f);
        trail.endColor=new Color(trail.startColor.r,trail.startColor.g,trail.startColor.b,0);
    }

    void CreateVillage()
    {
        var westPath=GameObject.CreatePrimitive(PrimitiveType.Cube);
        westPath.name="Old Village Road";
        westPath.transform.position=new Vector3(0,.01f,0);
        westPath.transform.localScale=new Vector3(7,.04f,150);
        westPath.GetComponent<Renderer>().material.color=new Color(.14f,.13f,.13f);
        var crossPath=GameObject.CreatePrimitive(PrimitiveType.Cube);
        crossPath.name="Crossroad";
        crossPath.transform.position=new Vector3(0,.015f,4);
        crossPath.transform.localScale=new Vector3(125,.04f,6);
        crossPath.GetComponent<Renderer>().material.color=new Color(.13f,.12f,.12f);
        for (int i = 0; i < 28; i++)
        {
            float angle = i * 2.399963f;
            float radius = 18 + (i % 7) * 8;
            var pos = new Vector3(Mathf.Cos(angle)*radius,0,Mathf.Sin(angle)*radius);
            CreateBuilding(pos, i);
        }
        for (int i = 0; i < 24; i++)
        {
            float x = Mathf.Sin(i*1.7f)*70;
            float z = Mathf.Cos(i*1.2f)*70;
            var tree = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tree.name = "DeadTree";
            tree.transform.position = new Vector3(x,2,z);
            tree.transform.localScale = new Vector3(.7f,2f,.7f);
            tree.GetComponent<Renderer>().material.color = new Color(.12f,.09f,.07f);
        }
    }

    void CreateBuilding(Vector3 pos, int seed)
    {
        var house = new GameObject("RuinedBuilding_" + seed);
        house.transform.position = pos;
        CreateWall(house.transform,new Vector3(-3.2f,1.8f,0),new Vector3(.55f,3.6f,5),seed);
        CreateWall(house.transform,new Vector3(0,1.8f,-2.3f),new Vector3(6.5f,3.6f,.45f),seed+1);
        if(seed%3!=0)CreateWall(house.transform,new Vector3(3.2f,1.2f,1.2f),new Vector3(.5f,2.4f,2.6f),seed+2);
        if(seed%4==0)CreateWall(house.transform,new Vector3(-.2f,2.5f,2.4f),new Vector3(3.1f,2.5f,.5f),seed+3);
        var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "BrokenRoof";
        roof.transform.SetParent(house.transform);
        roof.transform.localPosition = new Vector3(0,6.2f,0);
        roof.transform.localScale = new Vector3(7.5f,.35f,5.5f);
        roof.transform.rotation = Quaternion.Euler(0,0,seed%2==0?12:-12);
        roof.GetComponent<Renderer>().material.color = new Color(.09f,.08f,.08f);
    }

    void CreateWall(Transform parent,Vector3 position,Vector3 scale,int seed)
    {
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name="BrokenStoneWall";
        wall.transform.SetParent(parent);
        wall.transform.localPosition=position;
        wall.transform.localScale=scale;
        wall.transform.localRotation=Quaternion.Euler(0,seed*37%180,seed%3==0?8:0);
        wall.GetComponent<Renderer>().material.color=new Color(.16f,.15f,.14f);
    }

    void CreateEnemies()
    {
        Vector3[] spawn =
        {
            new Vector3(12,0,8),
            new Vector3(-18,0,20), new Vector3(-24,0,14), new Vector3(-30,0,23), new Vector3(-21,0,29),
            new Vector3(34,0,26), new Vector3(41,0,31), new Vector3(46,0,23),
            new Vector3(37,0,37), new Vector3(51,0,33), new Vector3(45,0,42)
        };
        for (int i=0;i<spawn.Length;i++)
        {
            bool boss = i == 0 || i == 6;
            if(boss&&save.bossesDefeated[i==6?0:1])continue;
            string[] enemyKinds={"Dusk Reaver","Ash Hound","Ruin Archer"};
            var e = CreateEnemy(boss ? (i==6?"The Ashen Warden":"Veyr, Mourning Wolf") : enemyKinds[i%3]+" "+(i+1), spawn[i], boss);
            enemies.Add(e);
        }
    }

    EnemyActor CreateEnemy(string name, Vector3 pos, bool boss)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        bool hound=!boss&&name.Contains("Hound");
        var body = GameObject.CreatePrimitive(hound?PrimitiveType.Sphere:PrimitiveType.Capsule);
        body.transform.SetParent(go.transform); body.transform.localPosition=new Vector3(0,boss?2.4f:hound?.8f:1.1f,0);
        body.transform.localScale = boss?new Vector3(2.2f,2.3f,2.2f):hound?new Vector3(1.05f,.7f,1.35f):new Vector3(.9f,1f,.9f);
        body.GetComponent<Renderer>().material.color = boss
            ?(name.Contains("Ashen")?new Color(.32f,.06f,.05f):new Color(.05f,.20f,.22f))
            :name.Contains("Hound")?new Color(.28f,.10f,.06f)
            :name.Contains("Archer")?new Color(.18f,.24f,.20f):new Color(.28f,.15f,.12f);
        var weapon=GameObject.CreatePrimitive(PrimitiveType.Cube);
        weapon.name=name.Contains("Archer")?"Bow":"EnemyWeapon";
        weapon.transform.SetParent(go.transform);
        weapon.transform.localPosition=new Vector3(.62f,boss?1.2f:1f,.12f);
        weapon.transform.localRotation=Quaternion.Euler(0,0,-24);
        weapon.transform.localScale=name.Contains("Archer")
            ?new Vector3(.12f,1.35f,.12f):new Vector3(.13f,boss?2.3f:1.35f,.12f);
        weapon.GetComponent<Renderer>().material.color=boss
            ?(name.Contains("Ashen")?new Color(.85f,.12f,.03f):new Color(.1f,.72f,1f))
            :new Color(.55f,.5f,.42f);
        if(hound)
        {
            weapon.SetActive(false);
            for(int legX=-1;legX<=1;legX+=2)
            for(int legZ=-1;legZ<=1;legZ+=2)
            {
                var leg=GameObject.CreatePrimitive(PrimitiveType.Capsule);
                leg.name="HoundLeg";
                leg.transform.SetParent(go.transform);
                leg.transform.localPosition=new Vector3(legX*.32f,.3f,legZ*.38f);
                leg.transform.localScale=new Vector3(.2f,.4f,.2f);
                leg.GetComponent<Renderer>().material.color=new Color(.18f,.08f,.05f);
            }
        }
        var actor = go.AddComponent<EnemyActor>();
        actor.Init(name,boss?650:80+(save.castielKills/8)*8,boss);
        actor.Game = this;
        if (boss)
        {
            var ornament = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ornament.name = name.Contains("Ashen") ? "AshenWardenShoulderCrest" : "VeyrIceCrown";
            ornament.transform.SetParent(go.transform);
            ornament.transform.localPosition = new Vector3(0, 4.7f, 0);
            ornament.transform.localScale = new Vector3(1.7f, .22f, .24f);
            ornament.transform.localRotation = Quaternion.Euler(0, 0, name.Contains("Ashen") ? 18 : -18);
            ornament.GetComponent<Renderer>().material.color = name.Contains("Ashen")
                ? new Color(.8f, .12f, .04f) : new Color(.1f, .75f, 1f);
        }
        return actor;
    }

    void CreateCheckpoints()
    {
        Vector3[] positions = { new Vector3(0,0,5),new Vector3(-38,0,28),new Vector3(40,0,-25),new Vector3(58,0,53)};
        for (int i=0;i<positions.Length;i++)
        {
            var cp = new GameObject("Checkpoint "+(i+1)).transform;
            cp.position = positions[i];
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.transform.SetParent(cp); marker.transform.localPosition=new Vector3(0,1.5f,0);
            marker.transform.localScale=new Vector3(1.5f,1.5f,1.5f);
            marker.GetComponent<Renderer>().material.color = new Color(.12f,.45f,.8f);
            cp.gameObject.AddComponent<Checkpoint>().Init(this,i);
            checkpoints.Add(cp);
        }
    }

    void CreateChests()
    {
        Vector3[] positions={new Vector3(7,0,20),new Vector3(-14,0,-18),new Vector3(30,0,25),new Vector3(-38,0,40)};
        foreach(var pos in positions)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name="Treasure Chest";
            go.transform.position=pos+new Vector3(0,.45f,0); go.transform.localScale=new Vector3(1.5f,.9f,1f);
            go.GetComponent<Renderer>().material.color=new Color(.55f,.32f,.08f);
            go.AddComponent<TreasureChest>().Init(this, System.Array.IndexOf(positions,pos));
        }
    }

    void BuildUI()
    {
        var ce = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
        if (ce == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        canvas = new GameObject("Canvas").AddComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=100;
        canvas.gameObject.AddComponent<CanvasScaler>().uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        canvas.GetComponent<CanvasScaler>().referenceResolution=new Vector2(1280,720);
        hud=CreatePanel("HUD",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(0,0,0,0)).GetComponent<RectTransform>();
        castielHp=CreateBar("Castiel Health",new Vector2(310,26),new Vector2(.01f,.94f),new Color(.65f,.05f,.05f),hud);
        kayanHp=CreateBar("Kayan Health",new Vector2(310,26),new Vector2(.01f,.89f),new Color(.08f,.32f,.75f),hud);
        swordEnergy=CreateBar("Sword Energy",new Vector2(310,18),new Vector2(.01f,.84f),new Color(.15f,.65f,.95f),hud);
        castielNameText=CreateText(save.language=="Arabic"?"كاستيل":"CASTIEL",14,new Vector2(.13f,.965f),hud,TextAnchor.MiddleLeft);
        kayanNameText=CreateText(save.language=="Arabic"?"كيان":"KAYAN",14,new Vector2(.13f,.915f),hud,TextAnchor.MiddleLeft);
        goldText=CreateText("Gold: "+save.gold,18,new Vector2(.5f,.94f),hud,TextAnchor.MiddleCenter);
        stageText=CreateText("ABANDONED VILLAGE",18,new Vector2(.5f,.98f),hud,TextAnchor.MiddleCenter);
        potionText=CreateText("Potion x"+save.potions,16,new Vector2(.92f,.10f),hud,TextAnchor.MiddleRight);

        bossPanel=CreatePanel("BossPanel",new Vector2(760,100),new Vector2(.5f,.86f),new Color(.03f,.03f,.04f,.78f));
        bossPanel.transform.SetParent(hud,false); bossPanel.SetActive(false);
        bossNameText=        CreateText("",20,new Vector2(.5f,.64f),bossPanel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        bossHp=CreateBar("Boss Health",new Vector2(700,22),new Vector2(.5f,.42f),new Color(.55f,.04f,.08f),bossPanel.GetComponent<RectTransform>());
        bossDialogue=CreateText("",16,new Vector2(.5f,.16f),bossPanel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);

        enemyGuardPanel=CreatePanel("EnemyGuardPanel",new Vector2(390,55),new Vector2(.5f,.77f),new Color(.03f,.03f,.04f,.72f));
        enemyGuardPanel.transform.SetParent(hud,false);
        enemyGuardName=CreateText("",14,new Vector2(.5f,.78f),enemyGuardPanel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        enemyGuard=CreateBar("EnemyGuard",new Vector2(350,12),new Vector2(.5f,.28f),new Color(.62f,.5f,.23f),enemyGuardPanel.GetComponent<RectTransform>());
        enemyGuardPanel.SetActive(false);

        noticePanel=CreatePanel("Notice",new Vector2(540,70),new Vector2(.5f,.20f),new Color(.03f,.03f,.05f,.8f));
        noticePanel.transform.SetParent(hud,false); noticeText=CreateText("",17,new Vector2(.5f,.5f),noticePanel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);

        finisherText=CreatePanel("FINISHER",new Vector2(400,90),new Vector2(.5f,.5f),new Color(.7f,.05f,.05f,.85f)); finisherText.transform.SetParent(hud,false); finisherText.SetActive(false);
        CreateText("GUARD BROKEN — TAP POWER",19,new Vector2(.5f,.5f),finisherText.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);

        CreateJoystick();
        CreateActionButton("Normal",new Vector2(.90f,.25f),Color.red,"ATTACK");
        CreateActionButton("Power",new Vector2(.78f,.35f),new Color(.35f,.15f,.8f),"POWER");
        CreateActionButton("Special",new Vector2(.96f,.40f),new Color(.1f,.65f,.9f),"SPECIAL");
        CreateActionButton("Dodge",new Vector2(.80f,.15f),new Color(.5f,.5f,.55f),"DODGE");
        CreateActionButton("Jump",new Vector2(.68f,.18f),new Color(.15f,.55f,.25f),"JUMP");
        CreateActionButton("Skill",new Vector2(.94f,.12f),new Color(.8f,.55f,.08f),"SKILL");
        CreateActionButton("Potion",new Vector2(.60f,.40f),new Color(.55f,.05f,.25f),"POTION");
        if (string.IsNullOrEmpty(save.language)) BuildMenuLanguage();
        else ShowMainMenu();
    }

    Image CreateBar(string name,Vector2 size,Vector2 anchor,Color color,RectTransform parent)
    {
        var bg=CreatePanel(name+"BG",size,anchor,new Color(.02f,.02f,.03f,.9f)); bg.transform.SetParent(parent,false);
        var fill=CreatePanel(name,size-Vector2.zero,anchor,color); fill.transform.SetParent(bg.transform,false);
        var rt=fill.GetComponent<RectTransform>(); rt.anchorMin=new Vector2(0,.5f);rt.anchorMax=new Vector2(1,.5f);rt.pivot=new Vector2(0,.5f);rt.anchoredPosition=Vector2.zero;
        return fill.GetComponent<Image>();
    }

    GameObject CreatePanel(string name,Vector2 size,Vector2 anchor,Color color)
    {
        var go=new GameObject(name); go.transform.SetParent(canvas.transform,false);
        var rt=go.AddComponent<RectTransform>(); rt.sizeDelta=size;
        rt.anchorMin=anchor;rt.anchorMax=anchor;rt.pivot=new Vector2(.5f,.5f);
        rt.anchoredPosition=Vector2.zero;
        var img=go.AddComponent<Image>(); img.color=color;
        return go;
    }

    Text CreateText(string s,int size,Vector2 anchor,RectTransform parent,TextAnchor align)
    {
        var go=new GameObject("Text");
        go.transform.SetParent(parent,false);
        var rt=go.AddComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.pivot=new Vector2(.5f,.5f);rt.sizeDelta=new Vector2(1000,80);rt.anchoredPosition=Vector2.zero;
        var t=go.AddComponent<Text>();
        t.text=ArabicText.ContainsArabic(s)?ArabicText.Shape(s):s;
        t.font=uiFont?uiFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize=size;t.alignment=align;t.color=Color.white;
        t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }

    void CreateJoystick()
    {
        var baseGo=CreatePanel("Joystick",new Vector2(220,220),new Vector2(.12f,.18f),new Color(.15f,.15f,.18f,.55f));
        baseGo.transform.SetParent(hud,false);
        var knob=CreatePanel("JoystickKnob",new Vector2(92,92),new Vector2(.5f,.5f),new Color(.75f,.75f,.8f,.75f));
        knob.transform.SetParent(baseGo.transform,false); joystickKnob=knob.GetComponent<RectTransform>();
        baseGo.AddComponent<Joystick>().Init(this);
        baseGo.AddComponent<DraggableHudControl>().Init(this);
    }

    void CreateActionButton(string name,Vector2 anchor,Color color,string action)
    {
        var go=CreatePanel(name,new Vector2(92,92),anchor,color);
        go.transform.SetParent(hud,false);
        var b=go.AddComponent<Button>(); b.targetGraphic=go.GetComponent<Image>();
        string title=name;
        if(save.language=="Arabic")
        {
            switch(name)
            {
                case "Normal": title="هجوم"; break;
                case "Power": title="قوة"; break;
                case "Special": title="ظل"; break;
                case "Dodge": title="تفادي"; break;
                case "Jump": title="قفز"; break;
                case "Skill": title="صد"; break;
                case "Potion": title="جرعة"; break;
            }
        }
        CreateText(title,13,new Vector2(.5f,.5f),go.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        go.transform.localScale=Vector3.one*save.hudScale;
        go.AddComponent<DraggableHudControl>().Init(this);
        if(action=="POWER")go.AddComponent<PowerChargeButton>().Init(this);
        else b.onClick.AddListener(()=>PerformAction(action));
        buttons[name]=b;
    }

    void BuildMenuLanguage()
    {
        hud.gameObject.SetActive(false);
        var overlay=CreatePanel("LanguageMenu",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(.025f,.025f,.035f,.98f));
        var art=Resources.Load<Sprite>("Art/BrothersPromotional");
        if(art!=null)
        {
            var img=CreatePanel("BrothersArt",new Vector2(1000,650),new Vector2(.50f,.62f),Color.white); img.transform.SetParent(overlay.transform,false);
            img.GetComponent<Image>().sprite=art;img.GetComponent<Image>().preserveAspect=true;
        }
        CreateText("DEAD INSIDE",38,new Vector2(.5f,.90f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText("Choose language",20,new Vector2(.5f,.44f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText("اختر اللغة",20,new Vector2(.5f,.40f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("English",new Vector2(.42f,.27f),()=>SelectLanguage("English"),overlay.GetComponent<RectTransform>());
        CreateMenuButton("العربية",new Vector2(.58f,.27f),()=>SelectLanguage("Arabic"),overlay.GetComponent<RectTransform>());
    }

    void CreateMenuButton(string label,Vector2 anchor,UnityEngine.Events.UnityAction action,RectTransform parent)
    {
        label=LocalizeMenu(label);
        var go=CreatePanel(label,new Vector2(230,48),anchor,new Color(.18f,.05f,.08f,.95f));go.transform.SetParent(parent,false);
        var b=go.AddComponent<Button>();b.onClick.AddListener(action);
        CreateText(label,14,new Vector2(.5f,.5f),go.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
    }

    string LocalizeMenu(string label)
    {
        if(save.language!="Arabic")return label;
        switch(label)
        {
            case "Village Shop":return "متجر القرية";
            case "Health Potion - 35 Gold":return "جرعة صحة - 35 ذهب";
            case "Sword Upgrade - 120 Gold":return "ترقية السيف - 120 ذهب";
            case "Max Energy +20 - 150 Gold":return "طاقة قصوى +20 - 150 ذهب";
            case "Power Damage +15 - 120 Gold":return "ضرر القوة +15 - 120 ذهب";
            case "Faster Energy +2/s - 100 Gold":return "شحن أسرع +2 - 100 ذهب";
            case "Shop - Weapon materials ":return "المتجر - مواد السلاح ";
            case "Energy cost -10% - 120 Gold":return "تكلفة الطاقة -10% - 120 ذهب";
            case "Shadow Arc Upgrade - 100 Gold":return "ترقية قوس الظل - 100 ذهب";
            case "SWORD SKILLS":return "مهارات السيف";
            case "LOW":return "منخفض";
            case "MEDIUM":return "متوسط";
            case "HIGH":return "مرتفع";
            case "Music -":return "موسيقى -";
            case "Music +":return "موسيقى +";
            case "SFX -":return "مؤثرات -";
            case "SFX +":return "مؤثرات +";
            case "HUD size -":return "حجم الأزرار -";
            case "HUD size +":return "حجم الأزرار +";
            case "CHANGE LANGUAGE":return "تغيير اللغة";
            case "CAMERA -":return "كاميرا -";
            case "CAMERA +":return "كاميرا +";
            case "MASTER -":return "الصوت -";
            case "MASTER +":return "الصوت +";
            case "MOVE HUD: ON":return "تحريك الأزرار: تشغيل";
            case "MOVE HUD: OFF":return "تحريك الأزرار: إيقاف";
            case "BACK":return "رجوع";
            default:return label;
        }
    }

    void SelectLanguage(string lang)
    {
        save.language=lang;Save();
        var menu=GameObject.Find("LanguageMenu");
        if(menu) Destroy(menu);
        ShowMainMenu();
    }

    void ShowMainMenu()
    {
        Mode=ScreenMode.MainMenu;
        DestroyMenuPanels();
        var overlay=CreatePanel("MainMenu",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(.025f,.025f,.035f,.98f));
        var art=Resources.Load<Sprite>("Art/BrothersPromotional");
        if(art!=null){var img=CreatePanel("Promotion",new Vector2(900,650),new Vector2(.72f,.55f),Color.white);img.transform.SetParent(overlay.transform,false);img.GetComponent<Image>().sprite=art;img.GetComponent<Image>().preserveAspect=true;}
        CreateText("DEAD INSIDE",40,new Vector2(.18f,.82f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleLeft);
        CreateMenuButton(save.language=="Arabic"?"لعبة جديدة":"NEW GAME",new Vector2(.18f,.58f),()=>StartGame(true),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"متابعة":"CONTINUE",new Vector2(.18f,.48f),()=>StartGame(false),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"المهارات":"SKILLS",new Vector2(.18f,.38f),()=>OpenSkills(),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"المتجر":"SHOP",new Vector2(.18f,.28f),()=>OpenShop(),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"الإعدادات":"SETTINGS",new Vector2(.18f,.18f),()=>OpenSettings(),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"خروج":"EXIT",new Vector2(.18f,.08f),()=>Application.Quit(),overlay.GetComponent<RectTransform>());
    }

    void DestroyMenuPanels()
    {
        string[] names={"MainMenu","Shop","Skills","Settings","LanguageMenu"};
        foreach(var name in names){var panel=GameObject.Find(name);if(panel)Destroy(panel);}
    }

    void StartGame(bool newGame)
    {
        if(newGame)
        {
            string language=save.language;
            float musicVolume=save.musicVolume,effectsVolume=save.effectsVolume,cameraSensitivity=save.cameraSensitivity,hudScale=save.hudScale,masterVolume=save.masterVolume;
            int quality=save.graphicsQuality;
            save=new SaveData
            {
                language=language,musicVolume=musicVolume,effectsVolume=effectsVolume,
                cameraSensitivity=cameraSensitivity,hudScale=hudScale,graphicsQuality=quality,masterVolume=masterVolume
            };
            Save();
            PlayerPrefs.SetInt("DI_START_NEW",1);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
        var menu=GameObject.Find("MainMenu");if(menu)Destroy(menu);
        if(gameStarted){hud.gameObject.SetActive(true);Mode=ScreenMode.Playing;return;}
        gameStarted=true;Mode=ScreenMode.Loading;hud.gameObject.SetActive(true);
        if(music&&music.clip&&!music.isPlaying)music.Play();
        player.position=save.checkpointPos;hp=100;kayanHpValue=100;kayanDown=false;
        StartCoroutine(LoadingSequence());
    }

    IEnumerator LoadingSequence()
    {
        var overlay=CreatePanel("LoadingScreen",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(.015f,.02f,.035f,1));
        var art=Resources.Load<Sprite>("Art/BrothersPromotional");
        if(art)
        {
            var image=CreatePanel("LoadingBrothers",new Vector2(1040,590),new Vector2(.5f,.56f),Color.white);
            image.transform.SetParent(overlay.transform,false);
            image.GetComponent<Image>().sprite=art;
            image.GetComponent<Image>().preserveAspect=true;
        }
        CreateText("DEAD INSIDE",32,new Vector2(.5f,.92f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText(save.language=="Arabic"?"الفصل الأول - القرية المهجورة":"STAGE ONE — THE ABANDONED VILLAGE",17,
            new Vector2(.5f,.12f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        yield return new WaitForSeconds(1.6f);
        Destroy(overlay);
        Mode=ScreenMode.Playing;
        StartCoroutine(Introduction());
    }

    IEnumerator Introduction()
    {
        ShowNotice("The abandoned village awaits...");
        yield return new WaitForSeconds(2.5f);
        ShowDialogue("Kayan","I need your help... Castiel, fight beside me!");
        yield return new WaitForSeconds(3f);
        ShowDialogue("Castiel","Stand behind me, Kayan. I am coming.");
        if(save.editHud)ShowNotice("HUD layout: drag the controls to move them");
    }

    void OpenShop()
    {
        var existing=GameObject.Find("MainMenu");if(existing)Destroy(existing);
        var panel=CreatePanel("Shop",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(.03f,.03f,.05f,.98f));
        CreateText(save.language=="Arabic"
            ?"المتجر - مواد السلاح "+save.weaponMaterials+" - مواد المهارة "+save.skillMaterials
            :"Shop - Weapon materials "+save.weaponMaterials+" - Skill materials "+save.skillMaterials,15,new Vector2(.5f,.82f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("Health Potion - 35 Gold",new Vector2(.5f,.72f),()=>{if(save.gold>=35){save.gold-=35;save.potions++;Save();ShowMainMenu();}},panel.GetComponent<RectTransform>());
        CreateMenuButton("Sword Upgrade - 120 Gold",new Vector2(.5f,.62f),()=>BuyUpgrade(120,2,()=>save.swordLevel++),panel.GetComponent<RectTransform>());
        CreateMenuButton("Max Energy +20 - 150 Gold",new Vector2(.5f,.52f),()=>BuyUpgrade(150,3,()=>save.maxEnergy+=20),panel.GetComponent<RectTransform>());
        CreateMenuButton("Power Damage +15 - 120 Gold",new Vector2(.5f,.42f),()=>BuyUpgrade(120,1,()=>save.powerLevel++),panel.GetComponent<RectTransform>());
        CreateMenuButton("Faster Energy +2/s - 100 Gold",new Vector2(.5f,.32f),()=>BuyUpgrade(100,2,()=>save.energyCharge+=2),panel.GetComponent<RectTransform>());
        CreateMenuButton("Energy cost -10% - 120 Gold",new Vector2(.5f,.22f),()=>BuyUpgrade(120,2,()=>save.energyEfficiency=Mathf.Min(1.5f,save.energyEfficiency+.1f)),panel.GetComponent<RectTransform>());
        CreateMenuButton("Shadow Arc Upgrade - 100 Gold",new Vector2(.5f,.12f),()=>BuySkillUpgrade(),panel.GetComponent<RectTransform>());
        CreateMenuButton("BACK",new Vector2(.5f,.03f),ShowMainMenu,panel.GetComponent<RectTransform>());
    }

    void OpenSkills()
    {
        var existing=GameObject.Find("MainMenu");if(existing)Destroy(existing);
        var panel=CreatePanel("Skills",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(.03f,.03f,.05f,.98f));
        CreateText(save.language=="Arabic"?"مهارات السيف":"SWORD SKILLS",25,new Vector2(.5f,.88f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText(save.language=="Arabic"
            ?"قوس الظل - المستوى "+save.shadowArcLevel+"\nيستهلك "+Mathf.RoundToInt(30/save.energyEfficiency)+" من طاقة السيف\nمواد المهارة: "+save.skillMaterials
            :"Shadow Arc — Level "+save.shadowArcLevel+"\nCosts "+Mathf.RoundToInt(30/save.energyEfficiency)+" Sword Energy\nSkill materials: "+save.skillMaterials,18,new Vector2(.5f,.68f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText(save.language=="Arabic"
            ?"الصد المثالي - مقفل\nاجمع 4 مواد سلاح"
            :"Perfect Guard — LOCKED\nCollect 4 weapon materials",18,new Vector2(.5f,.52f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText(save.language=="Arabic"
            ?"الرد المرعب - مقفل\nاهزم حارس الرماد"
            :"Dread Counter — LOCKED\nDefeat The Ashen Warden",18,new Vector2(.5f,.42f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("BACK",new Vector2(.5f,.16f),ShowMainMenu,panel.GetComponent<RectTransform>());
    }

    void OpenSettings()
    {
        var existing=GameObject.Find("MainMenu");if(existing)Destroy(existing);
        var panel=CreatePanel("Settings",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(.03f,.03f,.05f,.98f));
        CreateText(save.language=="Arabic"?"الإعدادات":"SETTINGS",25,new Vector2(.5f,.86f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText(save.language=="Arabic"
            ?"الجودة: "+new[]{"منخفضة","متوسطة","عالية"}[Mathf.Clamp(save.graphicsQuality,0,2)]+"\nاللغة: العربية\nالموسيقى: "+Mathf.RoundToInt(save.musicVolume*100)+"%  المؤثرات: "+Mathf.RoundToInt(save.effectsVolume*100)+"%  الصوت: "+Mathf.RoundToInt(save.masterVolume*100)+"%\nحساسية الكاميرا: "+save.cameraSensitivity.ToString("0.0")+"  حجم الأزرار: "+Mathf.RoundToInt(save.hudScale*100)+"%"
            :"Graphics: "+new[]{"Low","Medium","High"}[Mathf.Clamp(save.graphicsQuality,0,2)]+"\nLanguage: English\nMusic: "+Mathf.RoundToInt(save.musicVolume*100)+"%  SFX: "+Mathf.RoundToInt(save.effectsVolume*100)+"%  Master: "+Mathf.RoundToInt(save.masterVolume*100)+"%\nCamera: "+save.cameraSensitivity.ToString("0.0")+"  HUD size: "+Mathf.RoundToInt(save.hudScale*100)+"%",16,new Vector2(.5f,.60f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("LOW",new Vector2(.30f,.42f),()=>SetGraphics(0),panel.GetComponent<RectTransform>());
        CreateMenuButton("MEDIUM",new Vector2(.50f,.42f),()=>SetGraphics(1),panel.GetComponent<RectTransform>());
        CreateMenuButton("HIGH",new Vector2(.70f,.42f),()=>SetGraphics(2),panel.GetComponent<RectTransform>());
        CreateMenuButton("Music -",new Vector2(.30f,.32f),()=>SetVolume(true,-.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("Music +",new Vector2(.43f,.32f),()=>SetVolume(true,.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("SFX -",new Vector2(.57f,.32f),()=>SetVolume(false,-.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("SFX +",new Vector2(.70f,.32f),()=>SetVolume(false,.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("MASTER -",new Vector2(.30f,.24f),()=>SetMasterVolume(-.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("MASTER +",new Vector2(.70f,.24f),()=>SetMasterVolume(.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("CAMERA -",new Vector2(.40f,.17f),()=>SetCameraSensitivity(-.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("CAMERA +",new Vector2(.60f,.17f),()=>SetCameraSensitivity(.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("HUD size -",new Vector2(.30f,.10f),()=>SetHudScale(-.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("HUD size +",new Vector2(.70f,.10f),()=>SetHudScale(.1f),panel.GetComponent<RectTransform>());
        CreateMenuButton("MOVE HUD: "+(save.editHud?"ON":"OFF"),new Vector2(.50f,.10f),ToggleHudEdit,panel.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"تغيير اللغة":"CHANGE LANGUAGE",new Vector2(.32f,.02f),ToggleLanguage,panel.GetComponent<RectTransform>());
        CreateMenuButton("BACK",new Vector2(.68f,.02f),ShowMainMenu,panel.GetComponent<RectTransform>());
    }

    void BuyUpgrade(int goldCost,int materialCost,Action apply)
    {
        if(save.gold<goldCost||save.weaponMaterials<materialCost)
        {
            ShowNotice("Needs "+goldCost+" Gold and "+materialCost+" weapon materials");
            return;
        }
        save.gold-=goldCost;
        save.weaponMaterials-=materialCost;
        apply();
        Save();
        ShowNotice("Upgrade purchased");
        ShowMainMenu();
    }

    void BuySkillUpgrade()
    {
        if(save.gold<100||save.skillMaterials<2)
        {
            ShowNotice("Needs 100 Gold and 2 skill materials");
            return;
        }
        save.gold-=100;
        save.skillMaterials-=2;
        save.shadowArcLevel++;
        Save();
        ShowNotice("Shadow Arc upgraded");
        ShowMainMenu();
    }

    void SetCameraSensitivity(float delta)
    {
        save.cameraSensitivity=Mathf.Clamp(save.cameraSensitivity+delta,.5f,2f);
        Save();
        ShowNotice("Camera sensitivity: "+save.cameraSensitivity.ToString("0.0"));
    }

    void SetVolume(bool isMusic,float delta)
    {
        if(isMusic){save.musicVolume=Mathf.Clamp01(save.musicVolume+delta);if(music)music.volume=save.musicVolume*save.masterVolume;}
        else save.effectsVolume=Mathf.Clamp01(save.effectsVolume+delta);
        Save();
        ShowNotice(isMusic?"Music volume updated":"SFX volume updated");
    }

    void SetMasterVolume(float delta)
    {
        save.masterVolume=Mathf.Clamp01(save.masterVolume+delta);
        if(music)music.volume=save.musicVolume*save.masterVolume;
        if(effects)effects.volume=save.effectsVolume*save.masterVolume;
        Save();
        ShowNotice("Master volume updated");
    }

    void SetGraphics(int level)
    {
        save.graphicsQuality=level;
        ApplyGraphicsQuality(level);
        Application.targetFrameRate=level==0?30:60;
        Save();
        ShowNotice("Graphics: "+new[]{"Low","Medium","High"}[level]);
    }

    void ApplyGraphicsQuality(int level)
    {
        int count=QualitySettings.names.Length;
        int selected=count>=6?(level==0?1:level==1?3:count-1):Mathf.RoundToInt(Mathf.Clamp01(level/2f)*(count-1));
        QualitySettings.SetQualityLevel(Mathf.Clamp(selected,0,Mathf.Max(0,count-1)),true);
        QualitySettings.antiAliasing=level==0?0:level==1?2:4;
        QualitySettings.shadowDistance=level==0?18:level==1?35:60;
        QualitySettings.lodBias=level==0?.7f:level==1?1f:1.4f;
    }

    void SetHudScale(float delta)
    {
        save.hudScale=Mathf.Clamp(save.hudScale+delta,.75f,1.3f);
        foreach(var pair in buttons)pair.Value.transform.localScale=Vector3.one*save.hudScale;
        var stick=GameObject.Find("Joystick");
        if(stick)stick.transform.localScale=Vector3.one*save.hudScale;
        Save();
        ShowNotice("HUD size updated");
    }

    void ApplyLanguage()
    {
        if(save.language=="Arabic") stageText.text=ArabicText.Shape("قرية مهجورة");
    }

    public void SetJoystick(Vector2 value)
    {
        joystick=value;
        if(joystickKnob)joystickKnob.anchoredPosition=value*70;
    }

    void Update()
    {
        if(Mode!=ScreenMode.Playing)return;
        float x=Input.GetAxis("Horizontal")+joystick.x;
        float z=Input.GetAxis("Vertical")+joystick.y;
        if(Input.GetMouseButton(1))
        {
            cameraYaw+=Input.GetAxis("Mouse X")*save.cameraSensitivity*2.5f;
            cameraPitch=Mathf.Clamp(cameraPitch-Input.GetAxis("Mouse Y")*save.cameraSensitivity*2.5f,5,35);
        }
        for(int i=0;i<Input.touchCount;i++)
        {
            var touch=Input.GetTouch(i);
            if(touch.phase==TouchPhase.Moved&&touch.position.x>Screen.width*.54f&&touch.position.y>Screen.height*.43f)
            {
                cameraYaw+=touch.deltaPosition.x*save.cameraSensitivity*.12f;
                cameraPitch=Mathf.Clamp(cameraPitch-touch.deltaPosition.y*save.cameraSensitivity*.08f,5,35);
            }
        }
        moveDirection=new Vector3(x,0,z);
        if(moveDirection.sqrMagnitude>.05f)
        {
            moveDirection.Normalize();
            if(playerCC)playerCC.SimpleMove(moveDirection*6.5f);
            player.rotation=Quaternion.Slerp(player.rotation,Quaternion.LookRotation(moveDirection),12*Time.deltaTime);
        }

        var enemy=FindNearestEnemy(18);
        if(kayan)
        {
            Vector3 pos=player.position+(Quaternion.Euler(0,90,0)*player.forward*1.5f);
            if(!kayanDown)
            {
                Vector3 side=(pos-kayan.position).normalized;
                if(Vector3.Distance(kayan.position,pos)>1.4f)kayan.position+=side*Time.deltaTime*3.2f;
                if(enemy)
                {
                    kayan.rotation=Quaternion.LookRotation(enemy.transform.position-kayan.position);
                    if(Vector3.Distance(kayan.position,enemy.transform.position)<3.1f)
                    {
                        kayanAttackTimer-=Time.deltaTime;
                        if(kayanAttackTimer<=0){kayanAttackTimer=1.65f;enemy.TakeDamage(13,1);PlaySfx(impactSfx);StartCoroutine(SwingSword(kayan,.75f));}
                    }
                }
                else if(side.sqrMagnitude>.1f)kayan.rotation=Quaternion.LookRotation(side);
            }
        }
        UpdateCamera(enemy);
        UpdateCombatTimers();
        UpdateKayan();
        UpdateBars();
        UpdateActionLabels();

        if(Input.GetKeyDown(KeyCode.J)||Input.GetKeyDown(KeyCode.Space))PerformAction("ATTACK");
        if(Input.GetKeyDown(KeyCode.K))PerformAction("POWER");
        if(Input.GetKeyDown(KeyCode.L))PerformAction("SPECIAL");
        if(Input.GetKeyDown(KeyCode.Q))PerformAction("DODGE");
        if(Input.GetKeyDown(KeyCode.P))PerformAction("POTION");
        if(Input.GetKeyDown(KeyCode.Escape))Mode=ScreenMode.Pause;
    }

    void UpdateCamera(EnemyActor enemy)
    {
        Vector3 target=player.position+new Vector3(0,2.1f,0);
        Vector3 forward=Quaternion.Euler(0,cameraYaw,0)*player.forward;
        Vector3 desired=target+Vector3.up*(cameraPitch*.18f)-forward*7;
        cameraRig.position=Vector3.Lerp(cameraRig.position,desired,Time.deltaTime*5);
        cameraRig.LookAt(target);
    }

    void UpdateCombatTimers()
    {
        attackCooldown=Mathf.Max(0,attackCooldown-Time.deltaTime);
        dodgeCooldown=Mathf.Max(0,dodgeCooldown-Time.deltaTime);
        specialCooldown=Mathf.Max(0,specialCooldown-Time.deltaTime);
        jumpCooldown=Mathf.Max(0,jumpCooldown-Time.deltaTime);
        shieldCooldown=Mathf.Max(0,shieldCooldown-Time.deltaTime);
        dodgeWindow=Mathf.Max(0,dodgeWindow-Time.deltaTime);
        comboTimer=Mathf.Max(0,comboTimer-Time.deltaTime);
        if(comboTimer<=0)comboCount=0;
        energy=Mathf.MoveTowards(energy,save.maxEnergy,save.energyCharge*Time.deltaTime);
    }

    void UpdateKayan()
    {
        if(!kayanDown&&kayanHpValue<=0)
        {
            SetKayanDown();
        }
    }

    void SetKayanDown()
    {
        kayanDown=true;
        if(kayan)kayan.rotation*=Quaternion.Euler(0,0,72);
        ShowNotice("KAYAN IS DOWN — approach and give him a potion");
    }

    public void PerformAction(string action)
    {
        if(Mode!=ScreenMode.Playing)return;
        if(save.editHud){ShowNotice("HUD layout is enabled — drag controls");return;}
        if(action=="ATTACK"&&attackCooldown<=0){attackCooldown=.38f;NormalAttack();}
        if(action=="POWER"&&attackCooldown<=0)
        {
            if(finisherReady&&finisherTarget&&Vector3.Distance(player.position,finisherTarget.transform.position)<4f)
            {attackCooldown=1.2f;PerformFinisher();return;}
            int cost=Mathf.CeilToInt(25/save.energyEfficiency);
            if(energy<cost){ShowNotice("Power Attack requires "+cost+" Sword Energy");return;}
            attackCooldown=.8f;energy-=cost;PowerAttack();
        }
        if(action=="SPECIAL"&&specialCooldown<=0)
        {
            int cost=Mathf.CeilToInt(30/save.energyEfficiency);
            if(energy<cost){ShowNotice(save.language=="Arabic"?"تتطلب مهارة قوس الظل "+cost+" من طاقة السيف":"Shadow Arc requires "+cost+" Sword Energy");return;}
            specialCooldown=8f;SpecialAttack();
        }
        if(action=="DODGE"&&dodgeCooldown<=0){dodgeCooldown=1.2f;Dodge();}
        if(action=="JUMP"&&jumpCooldown<=0){jumpCooldown=.8f;Jump();}
        if(action=="SKILL")
        {
            if(shieldCooldown>0){ShowNotice("Guard skill cooling down: "+shieldCooldown.ToString("0.0")+"s");return;}
            int cost=Mathf.CeilToInt(8/save.energyEfficiency);
            if(energy<cost){ShowNotice("Guard requires "+cost+" Sword Energy");return;}
            energy-=cost;
            shieldCooldown=9f;shieldActive=true;
            ShowNotice("PERFECT GUARD — 2 seconds");
            StartCoroutine(DisableShield());
        }
        if(action=="POTION")UsePotion();
    }

    void NormalAttack()
    {
        player.rotation=Quaternion.LookRotation(FindNearestEnemy(10)?.transform.position-player.position ?? player.forward);
        if(comboTimer>0)comboCount=Mathf.Min(comboCount+1,3);else comboCount=1;
        comboTimer=1.15f;
        foreach(var e in enemies)
        {
            if(e&&Vector3.Distance(player.position,e.transform.position)<3.2f)
            {e.TakeDamage((18+save.swordLevel*4)*(1+comboCount*.15f),1);energy=Mathf.Min(save.maxEnergy,energy+7);PlaySfx(impactSfx);}
        }
        PlaySfx(swingSfx);
        StartCoroutine(SwingSword(player,1f));
        StartCoroutine(SwordFlash(new Color(1,.12f,.12f)));
        SpawnBurst(new Color(1,.2f,.15f),5,.08f);
    }

    void PowerAttack()
    {
        PowerAttack(1f);
    }

    public void PowerAttackCharged(float heldSeconds)
    {
        if(finisherReady&&finisherTarget&&Vector3.Distance(player.position,finisherTarget.transform.position)<4f)
        {PerformFinisher();return;}
        float charge=Mathf.Clamp(heldSeconds,0,2.5f);
        int cost=Mathf.CeilToInt((25+charge*14)/save.energyEfficiency);
        if(energy<cost){ShowNotice("Charged Power Attack requires "+cost+" Sword Energy");return;}
        energy-=cost;
        attackCooldown=.9f+charge*.25f;
        PowerAttack(1f+charge*.45f);
    }

    void PowerAttack(float damageScale)
    {
        foreach(var e in enemies)
            if(e&&Vector3.Distance(player.position,e.transform.position)<6.5f)e.TakeDamage((38+save.powerLevel*8)*damageScale,2);
        PlaySfx(powerSfx);
        StartCoroutine(SwingSword(player,1.4f));
        SpawnBurst(new Color(.65f,.2f,1f),12,.14f);
        StartCoroutine(SwordFlash(new Color(.75f,.1f,1f)));
        StartCoroutine(CameraShake(.18f));
    }

    void SpecialAttack()
    {
        int cost=Mathf.CeilToInt(30/save.energyEfficiency);
        if(energy<cost){ShowNotice("Shadow Arc requires "+cost+" Sword Energy");return;}
        energy-=cost;
        foreach(var e in enemies)
            if(e&&Vector3.Distance(player.position,e.transform.position)<8)e.TakeDamage(55+15*(save.shadowArcLevel-1),3);
        ShowNotice("SHADOW ARC");
        PlaySfx(powerSfx);
        StartCoroutine(SwingSword(player,1.6f));
        SpawnBurst(new Color(.15f,.6f,1f),18,.16f);
        StartCoroutine(SwordFlash(new Color(.2f,.65f,1f)));
    }

    void Dodge()
    {
        if(playerCC)playerCC.Move(player.forward*-1.5f);
        dodgeActive=true;
        dodgeWindow=.22f;
        energy=Mathf.Min(save.maxEnergy,energy+12);
        SpawnBurst(new Color(.45f,.55f,.7f),5,.08f);
        StartCoroutine(DodgeEnd());
    }
    IEnumerator DodgeEnd(){yield return new WaitForSeconds(.45f);dodgeActive=false;}

    void Jump()
    {
        StartCoroutine(JumpRoutine());
    }
    IEnumerator JumpRoutine()
    {
        float t=0,previousHeight=0;
        while(t<.55f)
        {
            t+=Time.deltaTime;
            float height=Mathf.Sin(Mathf.Clamp01(t/.55f)*Mathf.PI)*1.1f;
            if(playerCC)playerCC.Move(Vector3.up*(height-previousHeight));
            previousHeight=height;
            yield return null;
        }
    }

    void UsePotion()
    {
        if(save.potions<=0){ShowNotice("No potions — visit a chest or shop");return;}
        if(kayanDown&&Vector3.Distance(player.position,kayan.position)>=3f)
        {ShowNotice("Get closer to Kayan before helping him");return;}
        if(!kayanDown&&hp>=100)
        {ShowNotice("Castiel's health is already full");return;}
        save.potions--;
        if(kayanDown&&Vector3.Distance(player.position,kayan.position)<3)
        {
            kayanHpValue=Mathf.Min(100,kayanHpValue+30);if(kayanHpValue>=60)kayanDown=false;
            ShowNotice("Kayan recovered — "+kayanHpValue+" HP");
            StartCoroutine(KayanRecoveryAnimation());
        }
        else
        {
            hp=Mathf.Min(100,hp+40);ShowNotice("Castiel restored +40 HP");
        }
        potionText.text="Potion x"+save.potions;Save();
        PlaySfx(healSfx);
    }

    IEnumerator DisableShield(){yield return new WaitForSeconds(2f);shieldActive=false;}

    IEnumerator KayanRecoveryAnimation()
    {
        if(!kayan)yield break;
        var body=kayan.Find("KAYAN_Body");
        Vector3 original=body?body.localScale:Vector3.one;
        float elapsed=0;
        while(elapsed<.5f)
        {
            elapsed+=Time.deltaTime;
            float pulse=Mathf.Sin(Mathf.Clamp01(elapsed/.5f)*Mathf.PI)*.15f;
            if(body)body.localScale=original*(1+pulse);
            if(!kayanDown)
                kayan.rotation=Quaternion.Slerp(kayan.rotation,Quaternion.Euler(0,kayan.eulerAngles.y,0),Time.deltaTime*6);
            yield return null;
        }
        if(body)body.localScale=original;
    }

    void PerformFinisher()
    {
        if(!finisherTarget)return;
        var target=finisherTarget;
        finisherReady=false;finisherTarget=null;
        finisherText.SetActive(false);
        StartCoroutine(FinisherSequence(target));
    }

    IEnumerator FinisherSequence(EnemyActor target)
    {
        Vector3 start=player.position;
        player.rotation=Quaternion.LookRotation(target.transform.position-player.position);
        player.position=target.transform.position-player.forward*1.6f;
        cameraRig.position=Vector3.Lerp(cameraRig.position,player.position+new Vector3(0,3,-4),.35f);
        PlaySfx(powerSfx);
        yield return new WaitForSeconds(.3f);
        target.Finish();
        StartCoroutine(CameraShake(.35f));
        player.position=start;
        ShowNotice("FINISHER");
    }

    public void SetFinisher(EnemyActor target,bool ready)
    {
        finisherReady=ready;
        finisherTarget=ready?target:null;
        if(finisherText)finisherText.SetActive(ready);
    }

    public void TakeKayanDamage(float damage)
    {
        if(kayanDown)return;
        kayanHpValue=Mathf.Max(0,kayanHpValue-damage);
        if(kayanHpValue<=0)SetKayanDown();
    }

    IEnumerator SwordFlash(Color c)
    {
        var t=FindNearestEnemy(4)?.transform;
        var renderer=t?t.GetComponentInChildren<Renderer>():null;
        if(renderer){renderer.material.EnableKeyword("_EMISSION");renderer.material.SetColor("_EmissionColor",c);}
        yield return new WaitForSeconds(.12f);
        if(renderer)renderer.material.SetColor("_EmissionColor",Color.black);
    }

    IEnumerator SwingSword(Transform hero,float strength)
    {
        if(!hero)yield break;
        var sword=hero.Find(hero.name+"_Sword");
        if(!sword)yield break;
        Quaternion start=sword.localRotation;
        float elapsed=0,duration=.24f;
        while(elapsed<duration)
        {
            elapsed+=Time.deltaTime;
            float phase=Mathf.Clamp01(elapsed/duration);
            float angle=Mathf.Sin(phase*Mathf.PI)*95f*strength;
            sword.localRotation=start*Quaternion.Euler(0,0,angle);
            yield return null;
        }
        sword.localRotation=start;
    }

    void SpawnBurst(Color color,int count,float size)
    {
        var go=new GameObject("CombatParticles");
        go.transform.position=player.position+player.forward*1.2f+Vector3.up;
        var particles=go.AddComponent<ParticleSystem>();
        var main=particles.main;
        main.duration=.25f;
        main.loop=false;
        main.startLifetime=.35f;
        main.startSpeed=2f;
        main.startSize=size;
        main.startColor=color;
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        var emission=particles.emission;
        emission.rateOverTime=0;
        particles.Emit(count);
        Destroy(go,1f);
    }

    EnemyActor FindNearestEnemy(float range)
    {
        EnemyActor nearest=null;float best=range;
        foreach(var e in enemies)if(e&&e.gameObject.activeSelf){float d=Vector3.Distance(player.position,e.transform.position);if(d<best){best=d;nearest=e;}}
        return nearest;
    }

    IEnumerator CameraShake(float duration)
    {
        var cam=Camera.main;if(!cam)yield break;
        float t=duration;while(t>0){t-=Time.deltaTime;cam.transform.localPosition+=new Vector3(UnityEngine.Random.Range(-.07f,.07f),UnityEngine.Random.Range(-.07f,.07f),0)*t;yield return null;}
        cam.transform.localPosition=new Vector3(0,1,0);
    }

    void UpdateBars()
    {
        castielHp.rectTransform.localScale=new Vector3(Mathf.Clamp01(hp/100),1,1);
        kayanHp.rectTransform.localScale=new Vector3(Mathf.Clamp01(kayanHpValue/100),1,1);
        swordEnergy.rectTransform.localScale=new Vector3(Mathf.Clamp01(energy/Mathf.Max(1,save.maxEnergy)),1,1);
        goldText.text=save.language=="Arabic"?ArabicText.Shape("ذهب")+" "+save.gold:"Gold: "+save.gold;
        potionText.text=save.language=="Arabic"?ArabicText.Shape("جرعة")+" x"+save.potions:"Potion x"+save.potions;
        if(kayanNameText)kayanNameText.text=save.language=="Arabic"
        ? ArabicText.Shape(kayanDown?"كيان - يحتاج مساعدة":"كيان")
        : kayanDown?"KAYAN — HELP":"KAYAN";
        stageText.text=save.language=="Arabic"
            ? ArabicText.Shape("القرية المهجورة")+"  "+bossDefeated+"/2"
            : "ABANDONED VILLAGE  "+bossDefeated+"/2";
        var target=FindNearestEnemy(12);
        if(target)
        {
            enemyGuardPanel.SetActive(true);
            enemyGuardName.text=ArabicText.ContainsArabic(target.name)?ArabicText.Shape(target.name):target.name;
            enemyGuard.rectTransform.localScale=new Vector3(target.GuardRatio,1,1);
        }
        else enemyGuardPanel.SetActive(false);
    }

    void UpdateActionLabels()
    {
        SetButtonText("Power",save.language=="Arabic"?"قوة 25":"POWER 25");
        SetButtonText("Normal",comboCount>1
            ?(save.language=="Arabic"?"هجوم "+comboCount:"HIT "+comboCount)
            :(save.language=="Arabic"?"هجوم":"ATTACK"));
        SetButtonText("Special",specialCooldown>0
            ?(save.language=="Arabic"?"ظل "+specialCooldown.ToString("0"):"ARC "+specialCooldown.ToString("0"))
            :(save.language=="Arabic"?"ظل 30":"ARC 30"));
        SetButtonText("Skill",shieldCooldown>0
            ?(save.language=="Arabic"?"صد "+shieldCooldown.ToString("0"):"GUARD "+shieldCooldown.ToString("0"))
            :(save.language=="Arabic"?"صد 8":"GUARD 8"));
        SetButtonText("Dodge",dodgeCooldown>0
            ?(save.language=="Arabic"?"تفادي "+dodgeCooldown.ToString("0"):"DODGE "+dodgeCooldown.ToString("0"))
            :(save.language=="Arabic"?"تفادي":"DODGE"));
        SetButtonText("Potion",save.language=="Arabic"?"جرعة "+save.potions:"POTION "+save.potions);
        SetButtonText("Jump",save.language=="Arabic"?"قفز":"JUMP");
    }

    void SetButtonText(string name,string value)
    {
        if(!buttons.TryGetValue(name,out var button))return;
        var text=button.GetComponentInChildren<Text>();
        if(text)text.text=ArabicText.ContainsArabic(value)?ArabicText.Shape(value):value;
    }

    public void TakeCastielDamage(float damage)
    {
        if(dodgeActive||dead)return;
        if(shieldActive)
        {
            energy=Mathf.Min(save.maxEnergy,energy+5);
            ShowNotice("PERFECT GUARD — Sword Energy +5");
            return;
        }
        if(dodgeWindow>0)
        {
            energy=Mathf.Min(save.maxEnergy,energy+20);
            ShowNotice("PERFECT DODGE — Sword Energy +20");
            return;
        }
        hp-=damage;
        if(hp<=0){hp=0;CastielDeath();}
        UpdateBars();
    }

    void CastielDeath()
    {
        dead=true;Mode=ScreenMode.Death;
        var panel=CreatePanel("Death",new Vector2(1280,720),new Vector2(.5f,.5f),new Color(.02f,.02f,.03f,.96f));
        CreateText(save.language=="Arabic"?"سقط كاستيل":"CASTIEL HAS FALLEN",28,new Vector2(.5f,.72f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton(save.language=="Arabic"?"العودة للقائمة":"RETURN HOME",new Vector2(.42f,.38f),()=>{Destroy(panel);dead=false;hud.gameObject.SetActive(false);ShowMainMenu();},panel.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"متابعة من نقطة الحفظ":"CONTINUE FROM LAST CHECKPOINT",new Vector2(.58f,.38f),()=>ContinueAtCheckpoint(panel),panel.GetComponent<RectTransform>());
    }

    void ContinueAtCheckpoint(GameObject panel)
    {
        Destroy(panel);dead=false;hp=100;kayanHpValue=100;kayanDown=false;energy=save.maxEnergy;
        player.position=save.checkpointPos;kayan.position=save.checkpointPos+new Vector3(2,0,1);kayan.rotation=Quaternion.identity;
        Mode=ScreenMode.Playing;
    }

    public void ActivateCheckpoint(int index)
    {
        save.lastCheckpoint=index;save.checkpoint[index]=true;save.checkpointPos=checkpoints[index].position;
        Save();ShowNotice("Checkpoint "+(index+1)+" activated");
    }

    public bool ChestAlreadyOpened(int index){return index>=0&&index<save.chestOpened.Length&&save.chestOpened[index];}
    public void MarkChestOpened(int index){if(index>=0&&index<save.chestOpened.Length){save.chestOpened[index]=true;Save();}}

    public void CollectTreasure(int gold,int potions)
    {
        save.gold+=gold;save.potions+=potions;save.castielKills++;
        save.weaponMaterials++;
        if(save.castielKills%2==0)save.skillMaterials++;
        goldText.text="Gold: "+save.gold;potionText.text="Potion x"+save.potions;Save();
        ShowNotice("Treasure: "+gold+" Gold, "+potions+" Potion");
    }

    AudioClip BuildSfx(string name,float frequency,float duration)
    {
        const int rate=22050;
        int samples=Mathf.CeilToInt(rate*duration);
        var data=new float[samples];
        for(int i=0;i<samples;i++)
        {
            float t=(float)i/rate;
            float envelope=1f-(float)i/samples;
            data[i]=Mathf.Sin(2*Mathf.PI*frequency*t)*envelope*.18f;
        }
        var clip=AudioClip.Create(name,samples,1,rate,false);
        clip.SetData(data,0);
        return clip;
    }

    void PlaySfx(AudioClip clip)
    {
        if(clip&&effects){effects.volume=save.effectsVolume*save.masterVolume;effects.PlayOneShot(clip);}
    }

    public void EnemyKilled(EnemyActor enemy)
    {
        save.castielKills++;
        save.upgradePoints+=enemy.Boss?2:1;
        var loot=new GameObject("EnemyLoot");
        loot.transform.position=enemy.transform.position+Vector3.up*.45f;
        loot.AddComponent<LootPickup>().Init(this,enemy.Boss?220:25,enemy.Boss?3:1,enemy.Boss?2:0);
        if(enemy.Boss)
        {
            int bossIndex=enemy.name.Contains("Ashen")?0:1;
            save.bossesDefeated[bossIndex]=true;
            bossDefeated=save.bossesDefeated[0]&&save.bossesDefeated[1]?2:save.bossesDefeated[0]||save.bossesDefeated[1]?1:0;
        }
        Save();
        ShowNotice(enemy.Boss?"Boss defeated — collect the dropped treasure":"Loot dropped");
    }

    public void CollectLoot(int gold,int weaponMats,int skillMats)
    {
        save.gold+=gold;
        save.weaponMaterials+=weaponMats;
        save.skillMaterials+=skillMats;
        Save();
        UpdateBars();
        ShowNotice("+"+gold+" Gold  |  Weapon "+weaponMats+"  |  Skill "+skillMats);
        if(enemy.Boss)
        {
            bossDefeated++;
            ShowDialogue(enemy.name.Contains("Ashen")?"The Ashen Warden":"Veyr",
                enemy.name.Contains("Ashen")?"The village remembers no mercy.": "A brother's oath still follows you...");
        }
    }

    public void ShowBoss(string name,float ratio,string line)
    {
        bossPanel.SetActive(true);bossNameText.text=name;bossDialogue.text=ShapeIfArabic(line);
        bossHp.rectTransform.localScale=new Vector3(ratio,1,1);
    }
    public void HideBoss(){bossPanel.SetActive(false);}

    public void ShowBossHp(float ratio){bossHp.rectTransform.localScale=new Vector3(ratio,1,1);}

    public void ShowNotice(string text)
    {
        if(save.language=="Arabic")
        {
            if(text.Contains("KAYAN IS DOWN"))text="كيان سقط - اقترب واستخدم جرعة";
            else if(text.Contains("No potions"))text="لا توجد جرعات - ابحث في الصناديق أو المتجر";
            else if(text.Contains("Treasure:"))text="كنز: "+text.Substring("Treasure:".Length);
            else if(text.Contains("Checkpoint"))text="تم تفعيل نقطة الحفظ";
            else if(text.Contains("ARMOR BROKEN"))text="تحطم الدرع - اضغط زر القوة للإنهاء";
            else if(text=="SHADOW ARC")text="قوس الظل";
            else if(text=="FINISHER")text="ضربة قاضية";
        }
        if(noticeText){noticeText.text=ShapeIfArabic(text);if(noticePanel)noticePanel.SetActive(true);}
        CancelInvoke(nameof(HideNotice));Invoke(nameof(HideNotice),3f);
    }
    void HideNotice(){if(noticePanel)noticePanel.SetActive(false);}

    public void ShowDialogue(string speaker,string text)
    {
        if(save.language=="Arabic")
        {
            if(speaker=="Kayan")ShowNotice("كيان: أحتاج مساعدتك يا كاستيل، قاتل بجانبي!");
            else if(speaker=="Castiel")ShowNotice("كاستيل: ابق خلفي يا كيان. أنا قادم.");
            else if(speaker.Contains("Ashen"))ShowNotice("كاستيل: انتهى عهدك يا حارس الرماد.");
            else ShowNotice("كاستيل: لن تنال من أخي.");
        }
        else ShowNotice(speaker+": "+text);
    }

    string ShapeIfArabic(string value)
    {
        if(save.language=="Arabic")return ArabicText.Shape(value);
        return value;
    }

    void OnGUI()
    {
        if(Mode==ScreenMode.Pause)
        {
            GUI.color=new Color(.03f,.03f,.05f,.95f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=Color.white;GUI.Label(new Rect(Screen.width/2-150,150,300,60),"PAUSED");
            if(GUI.Button(new Rect(Screen.width/2-180,260,360,70),"Resume"))Mode=ScreenMode.Playing;
            if(GUI.Button(new Rect(Screen.width/2-180,350,360,70),"Save and Main Menu")){Save();hud.gameObject.SetActive(false);Mode=ScreenMode.MainMenu;ShowMainMenu();}
        }
    }
}
