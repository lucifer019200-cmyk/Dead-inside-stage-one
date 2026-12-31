using UnityEngine;
using UnityEngine.SceneManagement;

public class DIMainMenu : MonoBehaviour
{
    enum Page { Language, Main, Settings, Intro }
    Page page;
    bool initialized;
    bool loadingScene;
    string menuStatus = "";
    int introPage;
    int quality = 0;
    DILocalization.Language language = DILocalization.Language.English;
    GUIStyle menuTitleStyle, menuBodyStyle, menuButtonStyle, menuPanelStyle;
    Texture2D panelTexture, buttonTexture, buttonHoverTexture, buttonActiveTexture;
    int menuStyleWidth=-1;
    int lastTouchFrame=-1;
    int pendingTouchFrame=-1;
    Vector2 pendingTouchGuiPoint;
    bool waitingForNarrator;
    float narrationWaitTimer;

    Texture2D MakeUiTexture(Color color)
    {
        var texture=new Texture2D(1,1,TextureFormat.RGBA32,false);
        texture.name="DEAD INSIDE Menu UI Texture";
        texture.hideFlags=HideFlags.HideAndDontSave;
        texture.SetPixel(0,0,color);
        texture.Apply(false,true);
        return texture;
    }

    void Update()
    {
        if (waitingForNarrator)
        {
            narrationWaitTimer+=Time.unscaledDeltaTime;
            var voice=FindObjectOfType<DIAndroidNarrator>();
            if (!voice || voice.IsReady || voice.InitializationFailed) waitingForNarrator=false;
            else if (narrationWaitTimer>=4f)
            {
                voice.Stop();
                waitingForNarrator=false;
            }
        }
        if (loadingScene) return;
        // Read Android touch in Update rather than from OnGUI, where Unity may
        // invoke several layout/repaint passes for one physical tap.
        for (int i=0; i<Input.touchCount; i++)
        {
            Touch touch=Input.GetTouch(i);
            if (touch.phase==TouchPhase.Ended)
            {
                pendingTouchGuiPoint=new Vector2(touch.position.x,Screen.height-touch.position.y);
                pendingTouchFrame=Time.frameCount;
                break;
            }
        }
    }

    bool MenuButton(Rect rect, string label, GUIStyle style)
    {
        if (GUI.Button(rect, label, style)) { lastTouchFrame=Time.frameCount; return true; }
        if (lastTouchFrame==Time.frameCount || pendingTouchFrame!=Time.frameCount) return false;
        if (!rect.Contains(pendingTouchGuiPoint)) return false;
        lastTouchFrame=Time.frameCount;
        return true;
    }

    readonly string[] introEnglish = {
        "The village has fallen silent. Its homes stand broken, and something moves beyond the ruined roads.",
        "Castiel enters the forgotten village with his younger brother Kayan. Their path leads through the dark forest and the ancient ruins.",
        "Two guardians remain: the Fallen Knight and the Abyss Lord. Find the truth buried beneath the darkness."
    };
    readonly string[] introArabic = {
        "خيّم الصمت على القرية. البيوت مهدّمة، وشيء ما يتحرّك خلف الطرقات المحطّمة.",
        "يدخل كاستيال القرية المنسيّة برفقة أخيه الأصغر كايان. طريقهما يمتد عبر الغابة المظلمة والآثار القديمة.",
        "ما زال حارسان يقفان في الطريق: الفارس الساقط وسيّد الهاوية. اكشف الحقيقة المدفونة تحت الظلام."
    };

    void Start()
    {
        if (PlayerPrefs.GetInt("DI_LanguageChosen", 0) == 1)
        {
            language = (DILocalization.Language)Mathf.Clamp(PlayerPrefs.GetInt("DI_MenuLanguage", 0), 0, 1);
            DILocalization.Current = language;
            page = Page.Main;
        }
        else page = Page.Language;

        quality = PlayerPrefs.GetInt("DI_Quality", 0);
        ApplyQuality();
        initialized = true;
    }

    void OnGUI()
    {
        if (!initialized) return;
        float w = Mathf.Min(520, Screen.width * .88f);
        float h = Mathf.Min(500, Screen.height * .88f);
        float x = (Screen.width - w) / 2f;
        float y = (Screen.height - h) / 2f;
        float buttonHeight = Mathf.Clamp(h * .12f, 38f, 55f);
        if(menuStyleWidth!=Screen.width)
        {
            if(!panelTexture) panelTexture=MakeUiTexture(new Color(.025f,.035f,.055f,.94f));
            if(!buttonTexture) buttonTexture=MakeUiTexture(new Color(.075f,.085f,.11f,.98f));
            if(!buttonHoverTexture) buttonHoverTexture=MakeUiTexture(new Color(.20f,.075f,.085f,1f));
            if(!buttonActiveTexture) buttonActiveTexture=MakeUiTexture(new Color(.34f,.12f,.10f,1f));
            menuPanelStyle=new GUIStyle(GUI.skin.box);
            menuPanelStyle.normal.background=panelTexture;
            menuPanelStyle.border=new RectOffset(18,18,18,18);
            menuPanelStyle.padding=new RectOffset(14,14,14,14);
            menuTitleStyle = new GUIStyle(GUI.skin.label) {
                fontSize = Mathf.Clamp(Screen.width / 18, 26, 44),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            menuTitleStyle.normal.textColor=new Color(.91f,.89f,.84f,1f);
            menuBodyStyle = new GUIStyle(GUI.skin.label) {
                fontSize = Mathf.Clamp(Screen.width / 42, 15, 21),
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
            menuBodyStyle.normal.textColor=new Color(.78f,.81f,.86f,1f);
            menuButtonStyle = new GUIStyle(GUI.skin.button) {
                fontSize = Mathf.Clamp(Screen.width / 42, 15, 21),
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(12,12,8,8)
            };
            menuButtonStyle.normal.background=buttonTexture;
            menuButtonStyle.hover.background=buttonHoverTexture;
            menuButtonStyle.active.background=buttonActiveTexture;
            menuButtonStyle.normal.textColor=new Color(.92f,.90f,.86f,1f);
            menuButtonStyle.hover.textColor=Color.white;
            menuButtonStyle.active.textColor=Color.white;
            menuButtonStyle.border=new RectOffset(10,10,10,10);
            menuStyleWidth=Screen.width;
        }
        GUI.Box(new Rect(x, y, w, h), "", menuPanelStyle);
        GUI.Label(new Rect(x + 12, y + 18, w - 24, 65), "DEAD INSIDE", menuTitleStyle);

        if (page == Page.Language)
        {
            GUI.Label(new Rect(x + 24, y + h * .25f, w - 48, 40), "CHOOSE LANGUAGE  /  اختر اللغة", menuBodyStyle);
            if (MenuButton(new Rect(x + 40, y + h * .44f, w - 80, buttonHeight), "ENGLISH", menuButtonStyle)) ChooseLanguage(DILocalization.Language.English);
            if (MenuButton(new Rect(x + 40, y + h * .63f, w - 80, buttonHeight), DIArabicText.Shape("العربية"), menuButtonStyle)) ChooseLanguage(DILocalization.Language.Arabic);
            return;
        }

        if (page == Page.Main)
        {
            if (MenuButton(new Rect(x + 45, y + h * .28f, w - 90, buttonHeight), Text("CONTINUE", "مواصلة"), menuButtonStyle)) { if(PlayerPrefs.GetInt("DI_Started",0)==1) StartCoroutine(LoadStageOne()); else { menuStatus = Text("No saved journey found. Starting the story.", "لا يوجد تقدم محفوظ. ستبدأ القصة."); introPage = 0; page = Page.Intro; SpeakIntroPage(); } }
            if (MenuButton(new Rect(x + 45, y + h * .42f, w - 90, buttonHeight), Text("NEW GAME", "لعبة جديدة"), menuButtonStyle)) StartNewGame();
            if (MenuButton(new Rect(x + 45, y + h * .56f, w - 90, buttonHeight), Text("SETTINGS", "الإعدادات"), menuButtonStyle)) page = Page.Settings;
            if (MenuButton(new Rect(x + 45, y + h * .70f, w - 90, buttonHeight), Text("QUIT", "خروج"), menuButtonStyle)) Application.Quit();
            if (!string.IsNullOrEmpty(menuStatus)) GUI.Label(new Rect(x + 18, y + h * .86f, w - 36, 34), menuStatus, menuBodyStyle);
            if (loadingScene) GUI.Label(new Rect(x + 18, y + h * .92f, w - 36, 28), Text("LOADING STAGE ONE...", "جاري تحميل المرحلة الأولى..."), menuBodyStyle);
            return;
        }

        if (page == Page.Settings)
        {
            GUI.Label(new Rect(x + 25, y + h * .25f, w - 50, 42), Text("GRAPHICS QUALITY", "جودة الرسومات"), menuBodyStyle);
            string[] levels = { "LOW", "MEDIUM", "HIGH" };
            string[] arLevels = { "منخفض", "متوسط", "مرتفع" };
            for (int i = 0; i < 3; i++)
            {
                if (MenuButton(new Rect(x + 35 + i * ((w - 70) / 3f), y + h * .45f, (w - 80) / 3f, buttonHeight),
                    DIArabicText.Shape((language == DILocalization.Language.Arabic ? arLevels[i] : levels[i]) + (quality == i ? "  ✓" : "")), menuButtonStyle))
                {
                    quality = i;
                    PlayerPrefs.SetInt("DI_Quality", quality);
                    PlayerPrefs.Save();
                    ApplyQuality();
                }
            }
            if (MenuButton(new Rect(x + 45, y + h * .65f, w - 90, buttonHeight), Text("BACK", "رجوع"), menuButtonStyle)) page = Page.Main;
            return;
        }

        if (page == Page.Intro)
        {
            string[] lines = language == DILocalization.Language.Arabic ? introArabic : introEnglish;
            string introText=waitingForNarrator?Text("PREPARING NARRATION...", "جاري تجهيز صوت الراوي..."):DIArabicText.Shape(lines[introPage]);
            GUI.Label(new Rect(x + 28, y + h * .20f, w - 56, h * .34f), introText, menuBodyStyle);
            GUI.Label(new Rect(x + 20, y + h * .60f, w - 40, 30), (introPage + 1) + " / 3", menuBodyStyle);
            string next = introPage < 2 ? Text("NEXT", "التالي") : Text("ENTER THE VILLAGE", "ادخل القرية");
            if (MenuButton(new Rect(x + 45, y + h * .70f, w - 90, buttonHeight), next, menuButtonStyle))
            {
                if (introPage < 2) { introPage++; SpeakIntroPage(); }
                else { var narrator=FindObjectOfType<DIAndroidNarrator>();if(narrator)narrator.Stop(); StartCoroutine(LoadStageOne()); }
            }
            if (MenuButton(new Rect(x + 45, y + h * .84f, w - 90, 34), Text("BACK TO MENU", "العودة للقائمة"), menuButtonStyle)) { var narrator=FindObjectOfType<DIAndroidNarrator>();if(narrator)narrator.Stop();page = Page.Main; }
        }
    }


    void OnDestroy()
    {
        if(panelTexture) Destroy(panelTexture);
        if(buttonTexture) Destroy(buttonTexture);
        if(buttonHoverTexture) Destroy(buttonHoverTexture);
        if(buttonActiveTexture) Destroy(buttonActiveTexture);
    }

    void SpeakIntroPage()
    {
        string[] lines = language == DILocalization.Language.Arabic ? introArabic : introEnglish;
        var narrator = FindObjectOfType<DIAndroidNarrator>();
        if (narrator)
        {
            narrator.Speak(lines[introPage], language == DILocalization.Language.Arabic);
            waitingForNarrator=!narrator.IsReady&&!narrator.InitializationFailed;
            narrationWaitTimer=0f;
        }
        else waitingForNarrator=false;
    }

    System.Collections.IEnumerator LoadStageOne()
    {
        if (loadingScene) yield break;
        int stageBuildIndex = SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/StageOne.unity");
        if (stageBuildIndex < 0)
        {
            menuStatus = Text("Stage One is missing from the Android build scenes.", "المرحلة الأولى غير موجودة في قائمة مشاهد نسخة Android.");
            Debug.LogError("DEAD INSIDE: Assets/Scenes/StageOne.unity is not enabled in Build Settings.");
            yield break;
        }

        loadingScene = true;
        menuStatus = Text("Loading the village...", "جاري تحميل القرية...");
        PlayerPrefs.SetInt("DI_Started", 1);
        PlayerPrefs.Save();

        AsyncOperation operation = SceneManager.LoadSceneAsync(stageBuildIndex, LoadSceneMode.Single);
        if (operation == null)
        {
            loadingScene = false;
            menuStatus = Text("Could not start Stage One. Check the build scenes.", "تعذّر تشغيل المرحلة الأولى. راجع مشاهد البناء.");
            Debug.LogError("DEAD INSIDE: LoadSceneAsync returned null for StageOne.");
            yield break;
        }
        while (!operation.isDone) yield return null;
    }

    void StartNewGame()
    {
        string[] progressKeys = {
            "DI_Gold", "DI_Potions", "DI_Materials", "DI_Checkpoint",
            "DI_Kills", "DI_Bosses", "DI_Complete", "DI_Souls",
            "DI_HPLevel", "DI_PhysicalLevel", "DI_MagicLevel",
            "DI_SwordLevel", "DI_GroundLevel", "DI_FallenKnightDefeated", "DI_AbyssLordDefeated", "DI_Started"
        };
        foreach (string key in progressKeys) PlayerPrefs.DeleteKey(key);
        for(int i=1;i<=128;i++)PlayerPrefs.DeleteKey("DI_EnemyDefeated_"+i);
        for(int i=1;i<=64;i++)PlayerPrefs.DeleteKey("DI_PickupDefeated_"+i);
        PlayerPrefs.SetInt("DI_Started", 0);
        PlayerPrefs.Save();
        menuStatus = Text("New journey started.", "بدأت رحلة جديدة.");
        introPage = 0;
        page = Page.Intro;
        SpeakIntroPage();
    }

    void ChooseLanguage(DILocalization.Language chosen)
    {
        language = chosen;
        DILocalization.Current = chosen;
        PlayerPrefs.SetInt("DI_MenuLanguage", (int)chosen);
        PlayerPrefs.SetInt("DI_LanguageChosen", 1);
        PlayerPrefs.Save();
        page = Page.Main;
    }

    string Text(string english, string arabic)
    {
        return language == DILocalization.Language.Arabic ? DIArabicText.Shape(arabic) : english;
    }

    void ApplyQuality()
    {
        quality=Mathf.Clamp(quality,0,2);
        int availableLevels=Mathf.Max(1,QualitySettings.names.Length);
        int unityQualityIndex=quality==0?0:quality==1?Mathf.Max(0,(availableLevels-1)/2):availableLevels-1;
        QualitySettings.SetQualityLevel(unityQualityIndex,true);
        Application.targetFrameRate=quality==0?30:quality==1?45:60;
        QualitySettings.softParticles=false;
        QualitySettings.realtimeReflectionProbes=false;
        if (quality == 0)
        {
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.antiAliasing = 0;
            QualitySettings.pixelLightCount = 1;
            QualitySettings.shadowDistance = 0f;
            QualitySettings.lodBias = .65f;
            QualitySettings.maximumLODLevel = 1;
            QualitySettings.vSyncCount = 0;
            QualitySettings.anisotropicFiltering=AnisotropicFiltering.Disable;
            QualitySettings.shadowResolution=ShadowResolution.Low;
        }
        else if (quality == 1)
        {
            QualitySettings.shadows = ShadowQuality.HardOnly;
            QualitySettings.antiAliasing = 0;
            QualitySettings.pixelLightCount = 2;
            QualitySettings.shadowDistance = 25f;
            QualitySettings.lodBias = 1f;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.vSyncCount = 0;
            QualitySettings.anisotropicFiltering=AnisotropicFiltering.Enable;
            QualitySettings.shadowResolution=ShadowResolution.Medium;
        }
        else
        {
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.antiAliasing = 2;
            QualitySettings.pixelLightCount = 4;
            QualitySettings.shadowDistance = 45f;
            QualitySettings.lodBias = 1.35f;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.vSyncCount = 1;
            QualitySettings.anisotropicFiltering=AnisotropicFiltering.ForceEnable;
            QualitySettings.shadowResolution=ShadowResolution.High;
        }
    }
}
