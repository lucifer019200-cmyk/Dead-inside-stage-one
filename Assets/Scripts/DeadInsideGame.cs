using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeadInsideGame : MonoBehaviour
{
    public enum ScreenMode { Language, MainMenu, Loading, Playing, Pause, Shop, Skills, Death }
    public ScreenMode Mode = ScreenMode.Language;

    [Serializable] public class SaveData
    {
        public string language = "English";
        public int gold = 300, potions = 3, upgradePoints = 0;
        public int maxEnergy = 100, swordLevel = 1, powerLevel = 1;
        public float energyCharge = 8f;
        public bool[] checkpoint = new bool[4];
        public int lastCheckpoint = 0;
        public Vector3 checkpointPos = new Vector3(0, 1, 0);
        public int castielKills;
        public bool shadowArcUnlocked;
    }

    SaveData save = new SaveData();
    Transform player, kayan, cameraRig;
    CharacterController playerCC;
    AudioSource ambience;
    Canvas canvas;
    RectTransform hud, joystickKnob;
    Image castielHp, kayanHp, swordEnergy, bossHp;
    Text goldText, stageText, potionText, noticeText, bossNameText, bossDialogue;
    GameObject noticePanel, bossPanel, finisherText;
    Dictionary<string, Button> buttons = new Dictionary<string, Button>();
    List<EnemyActor> enemies = new List<EnemyActor>();
    List<Transform> checkpoints = new List<Transform>();
    float energy, hp = 100, kayanHpValue = 100, movePower, attackCooldown, dodgeCooldown, specialCooldown, jumpCooldown, shieldCooldown;
    bool dead, kayanDown, gameStarted, dodgeActive, finisherAvailable;
    Vector2 joystick;
    Vector3 moveDirection;
    float bossDefeated;

    void Awake()
    {
        Load();
        DontDestroyOnLoad(gameObject);
        BuildWorld();
        BuildUI();
        ApplyLanguage();
    }

    void Load()
    {
        if (PlayerPrefs.HasKey("DI_SAVE")) save = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString("DI_SAVE"));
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

        ambience = gameObject.AddComponent<AudioSource>();
        ambience.loop = true;
        ambience.volume = .18f;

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
        cloak.GetComponent<Renderer>().material.color = name == "CASTIEL" ? new Color(.38f,.06f,.08f) : new Color(.05f,.12f,.38f);

        var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(go.transform);
        head.transform.localPosition = new Vector3(0,2.15f,0);
        head.transform.localScale = Vector3.one * .48f;
        head.GetComponent<Renderer>().material.color = new Color(.72f,.57f,.45f);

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
    }

    void CreateVillage()
    {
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
        var walls = GameObject.CreatePrimitive(PrimitiveType.Cube);
        walls.name = "Walls";
        walls.transform.SetParent(house.transform);
        walls.transform.localPosition = new Vector3(0,3,0);
        walls.transform.localScale = new Vector3(7,6,5);
        walls.GetComponent<Renderer>().material.color = new Color(.16f,.15f,.14f);
        walls.transform.rotation = Quaternion.Euler(0, seed*37%180, seed%3==0?8:0);
        var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "BrokenRoof";
        roof.transform.SetParent(house.transform);
        roof.transform.localPosition = new Vector3(0,6.2f,0);
        roof.transform.localScale = new Vector3(7.5f,.35f,5.5f);
        roof.transform.rotation = Quaternion.Euler(0,0,seed%2==0?12:-12);
        roof.GetComponent<Renderer>().material.color = new Color(.09f,.08f,.08f);
    }

    void CreateEnemies()
    {
        Vector3[] spawn =
        {
            new Vector3(12,0,8), new Vector3(18,0,12), new Vector3(26,0,-5),
            new Vector3(-18,0,20), new Vector3(-24,0,14), new Vector3(-30,0,-10),
            new Vector3(38,0,30), new Vector3(42,0,34), new Vector3(46,0,28),
            new Vector3(-45,0,-38), new Vector3(-49,0,-34)
        };
        for (int i=0;i<spawn.Length;i++)
        {
            bool boss = i == 7 || i == 10;
            var e = CreateEnemy(boss ? (i==7?"The Ashen Warden":"Veyr, Mourning Wolf") : "Dusk Reaver "+(i+1), spawn[i], boss);
            enemies.Add(e);
        }
    }

    EnemyActor CreateEnemy(string name, Vector3 pos, bool boss)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(go.transform); body.transform.localPosition=new Vector3(0,boss?2.4f:1.1f,0);
        body.transform.localScale = boss?new Vector3(2.2f,2.3f,2.2f):new Vector3(.9f,1f,.9f);
        body.GetComponent<Renderer>().material.color = boss?(name.Contains("Ashen")?new Color(.32f,.06f,.05f):new Color(.05f,.20f,.22f)):new Color(.28f,.15f,.12f);
        var actor = go.AddComponent<EnemyActor>();
        actor.Init(name,boss?650:80+(save.castielKills/8)*8,boss);
        actor.Game = this;
        return actor;
    }

    void CreateCheckpoints()
    {
        Vector3[] positions = { new Vector3(0,0,5),new Vector3(-34,0,22),new Vector3(38,0,-28),new Vector3(-48,0,-48)};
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
            go.AddComponent<TreasureChest>().Init(this);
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
        canvas.GetComponent<CanvasScaler>().referenceResolution=new Vector2(1920,1080);
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        hud=CreatePanel("HUD",new Vector2(1920,1080),new Vector2(.5f,.5f),new Color(0,0,0,0)).GetComponent<RectTransform>();
        castielHp=CreateBar("Castiel Health",new Vector2(310,26),new Vector2(.01f,.94f),new Color(.65f,.05f,.05f),hud);
        kayanHp=CreateBar("Kayan Health",new Vector2(310,26),new Vector2(.01f,.89f),new Color(.08f,.32f,.75f),hud);
        swordEnergy=CreateBar("Sword Energy",new Vector2(310,18),new Vector2(.01f,.84f),new Color(.15f,.65f,.95f),hud);
        goldText=CreateText("Gold: "+save.gold,24,new Vector2(.5f,.94f),hud,TextAnchor.MiddleCenter);
        stageText=CreateText("ABANDONED VILLAGE",22,new Vector2(.5f,.98f),hud,TextAnchor.MiddleCenter);
        potionText=CreateText("Potion x"+save.potions,20,new Vector2(.92f,.10f),hud,TextAnchor.MiddleRight);

        bossPanel=CreatePanel("BossPanel",new Vector2(760,100),new Vector2(.5f,.86f),new Color(.03f,.03f,.04f,.78f));
        bossPanel.transform.SetParent(hud,false); bossPanel.SetActive(false);
        bossNameText=CreateText("",28,new Vector2(.5f,.64f),bossPanel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        bossHp=CreateBar("Boss Health",new Vector2(700,22),new Vector2(.5f,.42f),new Color(.55f,.04f,.08f),bossPanel.GetComponent<RectTransform>());
        bossDialogue=CreateText("",21,new Vector2(.5f,.16f),bossPanel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);

        noticePanel=CreatePanel("Notice",new Vector2(540,70),new Vector2(.5f,.20f),new Color(.03f,.03f,.05f,.8f));
        noticePanel.transform.SetParent(hud,false); noticeText=CreateText("",24,new Vector2(.5f,.5f),noticePanel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);

        finisherText=CreatePanel("FINISHER",new Vector2(400,90),new Vector2(.5f,.5f),new Color(.7f,.05f,.05f,.85f)); finisherText.transform.SetParent(hud,false); finisherText.SetActive(false);
        CreateText("GUARD BROKEN — HOLD POWER",28,new Vector2(.5f,.5f),finisherText.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);

        CreateJoystick();
        CreateActionButton("Normal",new Vector2(.88f,.20f),Color.red,"ATTACK");
        CreateActionButton("Power",new Vector2(.78f,.32f),new Color(.35f,.15f,.8f),"POWER");
        CreateActionButton("Special",new Vector2(.92f,.38f),new Color(.1f,.65f,.9f),"SPECIAL");
        CreateActionButton("Dodge",new Vector2(.82f,.12f),new Color(.5f,.5f,.55f),"DODGE");
        CreateActionButton("Jump",new Vector2(.70f,.15f),new Color(.15f,.55f,.25f),"JUMP");
        CreateActionButton("Skill",new Vector2(.94f,.20f),new Color(.8f,.55f,.08f),"SKILL");
        CreateActionButton("Potion",new Vector2(.62f,.10f),new Color(.55f,.05f,.25f),"POTION");
        BuildMenuLanguage();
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
        var t=go.AddComponent<Text>();t.text=s;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=size;t.alignment=align;t.color=Color.white;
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
    }

    void CreateActionButton(string name,Vector2 anchor,Color color,string action)
    {
        var go=CreatePanel(name,new Vector2(150,150),anchor,color);
        go.transform.SetParent(hud,false);
        var b=go.AddComponent<Button>(); b.targetGraphic=go.GetComponent<Image>();
        CreateText(name,22,new Vector2(.5f,.5f),go.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        b.onClick.AddListener(()=>PerformAction(action));
        buttons[name]=b;
    }

    void BuildMenuLanguage()
    {
        hud.gameObject.SetActive(false);
        var overlay=CreatePanel("LanguageMenu",new Vector2(1920,1080),new Vector2(.5f,.5f),new Color(.025f,.025f,.035f,.98f));
        var art=Resources.Load<Sprite>("Art/BrothersPromotional");
        if(art!=null)
        {
            var img=CreatePanel("BrothersArt",new Vector2(1000,650),new Vector2(.50f,.62f),Color.white); img.transform.SetParent(overlay.transform,false);
            img.GetComponent<Image>().sprite=art;img.GetComponent<Image>().preserveAspect=true;
        }
        CreateText("DEAD INSIDE",64,new Vector2(.5f,.90f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText("Choose Language / اختر اللغة",34,new Vector2(.5f,.42f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("English",new Vector2(.42f,.27f),()=>SelectLanguage("English"),overlay.GetComponent<RectTransform>());
        CreateMenuButton("العربية",new Vector2(.58f,.27f),()=>SelectLanguage("Arabic"),overlay.GetComponent<RectTransform>());
    }

    void CreateMenuButton(string label,Vector2 anchor,UnityEngine.Events.UnityAction action,RectTransform parent)
    {
        var go=CreatePanel(label,new Vector2(280,90),anchor,new Color(.18f,.05f,.08f,.95f));go.transform.SetParent(parent,false);
        var b=go.AddComponent<Button>();b.onClick.AddListener(action);
        CreateText(label,30,new Vector2(.5f,.5f),go.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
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
        var overlay=CreatePanel("MainMenu",new Vector2(1920,1080),new Vector2(.5f,.5f),new Color(.025f,.025f,.035f,.98f));
        var art=Resources.Load<Sprite>("Art/BrothersPromotional");
        if(art!=null){var img=CreatePanel("Promotion",new Vector2(900,650),new Vector2(.72f,.55f),Color.white);img.transform.SetParent(overlay.transform,false);img.GetComponent<Image>().sprite=art;img.GetComponent<Image>().preserveAspect=true;}
        CreateText("DEAD INSIDE",68,new Vector2(.18f,.82f),overlay.GetComponent<RectTransform>(),TextAnchor.MiddleLeft);
        CreateMenuButton(save.language=="Arabic"?"لعبة جديدة":"NEW GAME",new Vector2(.18f,.58f),()=>StartGame(true),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"متابعة":"CONTINUE",new Vector2(.18f,.48f),()=>StartGame(false),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"المهارات":"SKILLS",new Vector2(.18f,.38f),()=>OpenSkills(),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"المتجر":"SHOP",new Vector2(.18f,.28f),()=>OpenShop(),overlay.GetComponent<RectTransform>());
        CreateMenuButton(save.language=="Arabic"?"الإعدادات":"SETTINGS",new Vector2(.18f,.18f),()=>OpenSettings(),overlay.GetComponent<RectTransform>());
    }

    void StartGame(bool newGame)
    {
        if(newGame){save.gold=300;save.potions=3;save.lastCheckpoint=0;save.checkpointPos=Vector3.zero;Save();}
        var menu=GameObject.Find("MainMenu");if(menu)Destroy(menu);
        if(gameStarted){hud.gameObject.SetActive(true);Mode=ScreenMode.Playing;return;}
        gameStarted=true;Mode=ScreenMode.Playing;hud.gameObject.SetActive(true);
        player.position=save.checkpointPos;hp=100;kayanHpValue=100;kayanDown=false;
        StartCoroutine(Introduction());
    }

    IEnumerator Introduction()
    {
        ShowNotice("The abandoned village awaits...");
        yield return new WaitForSeconds(2.5f);
        ShowDialogue("Kayan","I need your help... Castiel, fight beside me!");
        yield return new WaitForSeconds(3f);
        ShowDialogue("Castiel","Stand behind me, Kayan. I am coming.");
    }

    void OpenShop()
    {
        var existing=GameObject.Find("MainMenu");if(existing)Destroy(existing);
        var panel=CreatePanel("Shop",new Vector2(1920,1080),new Vector2(.5f,.5f),new Color(.03f,.03f,.05f,.98f));
        CreateText(save.language=="Arabic"?"المتجر":"Village Shop",48,new Vector2(.5f,.85f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("Health Potion - 35 Gold",new Vector2(.5f,.65f),()=>{if(save.gold>=35){save.gold-=35;save.potions++;Save();ShowMainMenu();}},panel.GetComponent<RectTransform>());
        CreateMenuButton("Sword Upgrade - 120 Gold",new Vector2(.5f,.52f),()=>{if(save.gold>=120){save.gold-=120;save.swordLevel++;Save();ShowMainMenu();}},panel.GetComponent<RectTransform>());
        CreateMenuButton("Max Energy +20 - 150 Gold",new Vector2(.5f,.39f),()=>{if(save.gold>=150){save.gold-=150;save.maxEnergy+=20;Save();ShowMainMenu();}},panel.GetComponent<RectTransform>());
        CreateMenuButton("BACK",new Vector2(.5f,.16f),ShowMainMenu,panel.GetComponent<RectTransform>());
    }

    void OpenSkills()
    {
        var existing=GameObject.Find("MainMenu");if(existing)Destroy(existing);
        var panel=CreatePanel("Skills",new Vector2(1920,1080),new Vector2(.5f,.5f),new Color(.03f,.03f,.05f,.98f));
        CreateText(save.language=="Arabic"?"مهارات السيف":"SWORD SKILLS",48,new Vector2(.5f,.88f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText("Shadow Arc — Original Castiel Skill: UNLOCKED\nDrag the red moon across enemies. 30 Energy",27,new Vector2(.5f,.68f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText("Perfect Guard — LOCKED\nRequire 4 weapon upgrade materials",27,new Vector2(.5f,.52f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText("Dread Counter — LOCKED\nDefeat The Ashen Warden",27,new Vector2(.5f,.42f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("BACK",new Vector2(.5f,.16f),ShowMainMenu,panel.GetComponent<RectTransform>());
    }

    void OpenSettings()
    {
        var existing=GameObject.Find("MainMenu");if(existing)Destroy(existing);
        var panel=CreatePanel("Settings",new Vector2(1920,1080),new Vector2(.5f,.5f),new Color(.03f,.03f,.05f,.98f));
        CreateText(save.language=="Arabic"?"الإعدادات":"SETTINGS",48,new Vector2(.5f,.86f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateText("Graphics: Low / Medium / High\nLanguage: "+save.language+"\nAuto-save: ON\nHUD: Customizable during gameplay",28,new Vector2(.5f,.55f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("BACK",new Vector2(.5f,.16f),ShowMainMenu,panel.GetComponent<RectTransform>());
    }

    void ApplyLanguage()
    {
        if(save.language=="Arabic") stageText.text="قرية مهجورة";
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
        moveDirection=new Vector3(x,0,z);
        if(moveDirection.sqrMagnitude>.05f)
        {
            moveDirection.Normalize();
            if(playerCC)playerCC.SimpleMove(moveDirection*6.5f);
            player.rotation=Quaternion.Slerp(player.rotation,Quaternion.LookRotation(moveDirection),12*Time.deltaTime);
        }

        var enemy=FindNearestEnemy(18);
        if(kayan&&enemy)
        {
            Vector3 pos=player.position+(Quaternion.Euler(0,90,0)*player.forward*1.5f);
            if(!kayanDown){Vector3 side=(pos-kayan.position).normalized;if(side.sqrMagnitude>.1f)kayan.position+=side*Time.deltaTime*3.2f;kayan.rotation=Quaternion.LookRotation(enemy.transform.position-kayan.position);}
        }
        UpdateCamera(enemy);
        UpdateCombatTimers();
        UpdateKayan();
        UpdateBars();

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
        Vector3 desired=target-new Vector3(0,-3.2f,0)-player.forward*7;
        cameraRig.position=Vector3.Lerp(cameraRig.position,desired,Time.deltaTime*5);
        cameraRig.LookAt(target);
    }

    void UpdateCombatTimers()
    {
        attackCooldown=Mathf.Max(0,attackCooldown-Time.deltaTime);
        dodgeCooldown=Mathf.Max(0,dodgeCooldown-Time.deltaTime);
        specialCooldown=Mathf.Max(0,specialCooldown-Time.deltaTime);
        jumpCooldown=Mathf.Max(0,jumpCooldown-Time.deltaTime);
        energy=Mathf.MoveTowards(energy,save.maxEnergy,save.energyCharge*Time.deltaTime);
    }

    void UpdateKayan()
    {
        if(kayanDown)return;
        if(kayanHpValue<=0)
        {
            kayanDown=true;ShowNotice("KAYAN IS DOWN — approach and give him a potion");
        }
        if(kayanDown)
        {
            float d=Vector3.Distance(player.position,kayan.position);
            if(d<2.2f&&save.potions>0)PerformAction("POTION");
        }
    }

    public void PerformAction(string action)
    {
        if(Mode!=ScreenMode.Playing)return;
        if(action=="ATTACK"&&attackCooldown<=0){attackCooldown=.38f;NormalAttack();}
        if(action=="POWER"&&attackCooldown<=0&&energy>=25){attackCooldown=.8f;energy-=25;PowerAttack();}
        if(action=="SPECIAL"&&specialCooldown<=0&&energy>=30){specialCooldown=8f;energy-=30;SpecialAttack();}
        if(action=="DODGE"&&dodgeCooldown<=0){dodgeCooldown=1.2f;Dodge();}
        if(action=="JUMP"&&jumpCooldown<=0){jumpCooldown=.8f;Jump();}
        if(action=="SKILL"){SpecialAttack();}
        if(action=="POTION")UsePotion();
    }

    void NormalAttack()
    {
        player.rotation=Quaternion.LookRotation(FindNearestEnemy(10)?.transform.position-player.position ?? player.forward);
        foreach(var e in enemies)
        {
            if(e&&Vector3.Distance(player.position,e.transform.position)<3.2f)
            {e.TakeDamage(18+save.swordLevel*4,1);energy=Mathf.Min(save.maxEnergy,energy+7);}
        }
        StartCoroutine(SwordFlash(new Color(1,.12f,.12f)));
    }

    void PowerAttack()
    {
        foreach(var e in enemies)
            if(e&&Vector3.Distance(player.position,e.transform.position)<6.5f)e.TakeDamage(38+save.powerLevel*8,2);
        StartCoroutine(SwordFlash(new Color(.75f,.1f,1f)));
        StartCoroutine(CameraShake(.18f));
    }

    void SpecialAttack()
    {
        if(specialCooldown>0)return;
        specialCooldown=8f;
        if(energy<30){ShowNotice("Shadow Arc requires 30 Sword Energy");return;}
        energy-=30;
        foreach(var e in enemies)
            if(e&&Vector3.Distance(player.position,e.transform.position)<8)e.TakeDamage(55,3);
        ShowNotice("SHADOW ARC");
        StartCoroutine(SwordFlash(new Color(.2f,.65f,1f)));
    }

    void Dodge()
    {
        if(playerCC)playerCC.Move(player.forward*-1.5f);
        dodgeActive=true;
        energy=Mathf.Min(save.maxEnergy,energy+12);
        StartCoroutine(DodgeEnd());
    }
    IEnumerator DodgeEnd(){yield return new WaitForSeconds(.45f);dodgeActive=false;}

    void Jump()
    {
        StartCoroutine(JumpRoutine());
    }
    IEnumerator JumpRoutine()
    {
        float t=0;
        while(t<.55f){t+=Time.deltaTime;player.position+=Vector3.up*Mathf.Sin(t/.55f*Mathf.PI)*.12f;yield return null;}
    }

    void UsePotion()
    {
        if(save.potions<=0){ShowNotice("No potions — visit a chest or shop");return;}
        save.potions--;
        if(kayanDown&&Vector3.Distance(player.position,kayan.position)<3)
        {
            kayanHpValue=Mathf.Min(100,kayanHpValue+35);if(kayanHpValue>=100)kayanDown=false;
            ShowNotice("Kayan recovered — "+kayanHpValue+" HP");
        }
        else
        {
            hp=Mathf.Min(100,hp+40);ShowNotice("Castiel restored +40 HP");
        }
        potionText.text="Potion x"+save.potions;Save();
    }

    IEnumerator SwordFlash(Color c)
    {
        var t=FindNearestEnemy(4)?.transform;
        if(t){t.GetComponent<Renderer>().material.EnableKeyword("_EMISSION");t.GetComponent<Renderer>().material.SetColor("_EmissionColor",c);}
        yield return new WaitForSeconds(.12f);
        if(t)t.GetComponent<Renderer>().material.SetColor("_EmissionColor",Color.black);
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
        swordEnergy.rectTransform.localScale=new Vector3(Mathf.Clamp01(energy/save.maxEnergy),1,1);
        goldText.text="Gold: "+save.gold; potionText.text="Potion x"+save.potions;
    }

    public void TakeCastielDamage(float damage)
    {
        if(dodgeActive||dead)return;
        hp-=damage;
        if(hp<=0){hp=0;CastielDeath();}
        UpdateBars();
    }

    void CastielDeath()
    {
        dead=true;Mode=ScreenMode.Death;
        var panel=CreatePanel("Death",new Vector2(1920,1080),new Vector2(.5f,.5f),new Color(.02f,.02f,.03f,.96f));
        CreateText("CASTIEL HAS FALLEN",52,new Vector2(.5f,.72f),panel.GetComponent<RectTransform>(),TextAnchor.MiddleCenter);
        CreateMenuButton("RETURN HOME",new Vector2(.42f,.38f),()=>{Destroy(panel);dead=false;hud.gameObject.SetActive(false);ShowMainMenu();},panel.GetComponent<RectTransform>());
        CreateMenuButton("CONTINUE FROM LAST CHECKPOINT",new Vector2(.58f,.38f),()=>ContinueAtCheckpoint(panel),panel.GetComponent<RectTransform>());
    }

    void ContinueAtCheckpoint(GameObject panel)
    {
        Destroy(panel);dead=false;hp=100;kayanHpValue=100;kayanDown=false;energy=save.maxEnergy;
        player.position=save.checkpointPos;kayan.position=save.checkpointPos+new Vector3(2,0,1);
        Mode=ScreenMode.Playing;
    }

    public void ActivateCheckpoint(int index)
    {
        save.lastCheckpoint=index;save.checkpoint[index]=true;save.checkpointPos=checkpoints[index].position;
        Save();ShowNotice("Checkpoint "+(index+1)+" activated");
    }

    public void CollectTreasure(int gold,int potions)
    {
        save.gold+=gold;save.potions+=potions;save.castielKills++;
        goldText.text="Gold: "+save.gold;potionText.text="Potion x"+save.potions;Save();
        ShowNotice("Treasure: "+gold+" Gold, "+potions+" Potion");
    }

    public void EnemyKilled(EnemyActor enemy)
    {
        save.castielKills++;
        save.gold+=enemy.Boss?220:25;
        save.upgradePoints+=enemy.Boss?2:1;
        Save();
        if(enemy.Boss)
        {
            bossDefeated++;
            ShowDialogue(enemy.name.Contains("Ashen")?"The Ashen Warden":"Veyr",
                enemy.name.Contains("Ashen")?"The village remembers no mercy.": "A brother's oath still follows you...");
        }
    }

    public void ShowBoss(string name,float ratio,string line)
    {
        bossPanel.SetActive(true);bossNameText.text=name;bossDialogue.text=line;
        bossHp.rectTransform.localScale=new Vector3(ratio,1,1);
    }
    public void HideBoss(){bossPanel.SetActive(false);}

    public void ShowBossHp(float ratio){bossHp.rectTransform.localScale=new Vector3(ratio,1,1);}

    public void ShowNotice(string text)
    {
        if(noticeText){noticeText.text=text;if(noticePanel)noticePanel.SetActive(true);}
        CancelInvoke(nameof(HideNotice));Invoke(nameof(HideNotice),3f);
    }
    void HideNotice(){if(noticePanel)noticePanel.SetActive(false);}

    public void ShowDialogue(string speaker,string text)
    {
        ShowNotice(speaker+": "+text);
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
