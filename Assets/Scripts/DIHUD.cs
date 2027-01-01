using UnityEngine;
using UnityEngine.SceneManagement;
public class DIHUD : MonoBehaviour {
    GUIStyle title,body,small,button,deathStyle,completeStyle; DIPlayer p;
    int pendingTouchFrame=-1,lastTouchFrame=-1;
    Vector2 pendingTouchGuiPoint; DIHealth k; DIGameManager gm; DIAICompanion companion; bool upgradesOpen=false, paused=false; string notice=""; float noticeTimer=0; int styleWidth=-1; float styleScale=1f;
    void Start(){p=FindObjectOfType<DIPlayer>();companion=FindObjectOfType<DIAICompanion>();if(companion)k=companion.GetComponent<DIHealth>();gm=FindObjectOfType<DIGameManager>();if(!FindObjectOfType<DIMobileInput>())gameObject.AddComponent<DIMobileInput>();}
    void Update(){
#if UNITY_ANDROID && !UNITY_EDITOR
        for(int i=0;i<Input.touchCount;i++){
            Touch touch=Input.GetTouch(i);
            if(touch.phase==TouchPhase.Ended){
                pendingTouchGuiPoint=new Vector2(touch.position.x,Screen.height-touch.position.y);
                pendingTouchFrame=Time.frameCount;
                break;
            }
        }
#endif
        if(Input.GetKeyDown(KeyCode.Escape))SetPaused(!paused);
        if(noticeTimer>0f)noticeTimer-=Time.deltaTime;
    }
    bool TouchButton(Rect rect,string label,GUIStyle style){
        if(GUI.Button(rect,label,style)){lastTouchFrame=Time.frameCount;return true;}
#if UNITY_ANDROID && !UNITY_EDITOR
        if(lastTouchFrame==Time.frameCount||pendingTouchFrame!=Time.frameCount||!rect.Contains(pendingTouchGuiPoint))return false;
        lastTouchFrame=Time.frameCount;
        return true;
#else
        return false;
#endif
    }
    bool TouchButton(Rect rect,string label){
        if(GUI.Button(rect,label)){lastTouchFrame=Time.frameCount;return true;}
#if UNITY_ANDROID && !UNITY_EDITOR
        if(lastTouchFrame==Time.frameCount||pendingTouchFrame!=Time.frameCount||!rect.Contains(pendingTouchGuiPoint))return false;
        lastTouchFrame=Time.frameCount;
        return true;
#else
        return false;
#endif
    }
    void SetPaused(bool value){paused=value;if(paused)DIMobileInput.ResetAll();Time.timeScale=paused?0f:1f;}
    void OnDestroy(){Time.timeScale=1f;}
    void OnGUI(){if(!p||!p.health)return;if(styleWidth!=Screen.width){styleScale=Mathf.Clamp(Screen.width/900f,.72f,1.25f);title=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(18*styleScale),fontStyle=FontStyle.Bold};body=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(14*styleScale)};small=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(11*styleScale)};button=new GUIStyle(GUI.skin.button){fontSize=Mathf.RoundToInt(13*styleScale),fontStyle=FontStyle.Bold};styleWidth=Screen.width;}if(gm&&gm.showDeathScreen){DrawDeathScreen();return;}float scale=styleScale;
        if(gm&&gm.stageComplete){Time.timeScale=0f;DrawCompleteScreen();return;}
        if(TouchButton(new Rect(Screen.width-78,10,66,38),DILocalization.Text("PAUSE","إيقاف"),button))SetPaused(true);
        if(paused){DrawPause();return;}
        float panelW=Mathf.Min(300,Screen.width*.48f);GUI.Box(new Rect(10,10,panelW,Screen.width<600?158:126),DILocalization.Text("DEAD INSIDE  |  STAGE ONE","DEAD INSIDE  |  المرحلة الأولى"));GUI.Label(new Rect(20,35,panelW-20,20),DILocalization.Text("CASTIEL  ","كاستيال  ")+Mathf.CeilToInt(p.health.health)+" / "+p.health.maxHealth,body);Bar(new Rect(20,57,panelW-35,9),p.health.health/p.health.maxHealth,new Color(.65f,.08f,.1f));GUI.Label(new Rect(20,72,panelW-20,20),DILocalization.Text("KAYAN  ","كايان  ")+(k?Mathf.CeilToInt(k.health):0)+" / "+(k?Mathf.CeilToInt(k.maxHealth):0),body);GUI.Label(new Rect(20,94,panelW-20,20),DILocalization.Text("ENERGY  ","الطاقة  ")+Mathf.CeilToInt(p.energy)+"   "+DILocalization.Text("GOLD  ","الذهب  ")+(gm?gm.gold:0),small);GUI.Label(new Rect(20,113,panelW-20,18),DILocalization.Text("POTIONS  ","جرعات  ")+(gm?gm.potions:0)+"   "+DILocalization.Text("MATERIALS  ","مواد  ")+(gm?gm.materials:0),small);
        if(gm){float ox=Screen.width<600?10f:Mathf.Max(panelW+10f,Screen.width*.40f);float oy=Screen.width<600?170f:10f;float ow=Screen.width<600?Screen.width-20f:Mathf.Min(Screen.width*.46f,Screen.width-ox-90f);float oh=Screen.width<600?50f:44f;GUI.Box(new Rect(ox,oy,ow,oh),DILocalization.Text("OBJECTIVE","الهدف"));GUI.Label(new Rect(ox+10,oy+20,ow-20,oh-20),DIArabicText.Shape(DILocalization.Objective(gm.objective)),small);}
        float bw=Mathf.Clamp(Screen.width*.19f,92,142),bh=Screen.height<500?36f:Mathf.Clamp(Screen.height*.075f,42,58),gap=Screen.height<500?4f:7f;int actionCount=p.CanFinisher?7:6;float x=Screen.width-bw-12,y=Screen.height-(bh+gap)*actionCount-14;int actionOffset=0;
        if(p.CanFinisher){if(TouchButton(new Rect(x,y,bw,bh),DILocalization.Text("FINISHER","ضربة قاضية"),button))p.TryFinisher();actionOffset=1;}
        if(TouchButton(new Rect(x,y+actionOffset*(bh+gap),bw,bh),DILocalization.Text("SWORD\nCOMBO","ضربات\nالسيف"),button))p.Attack(false);
        if(TouchButton(new Rect(x,y+(actionOffset+1)*(bh+gap),bw,bh),DILocalization.Text("HEAVY\n35 ENERGY","ضربة ثقيلة\n35 طاقة"),button))p.Attack(true);
        if(TouchButton(new Rect(x,y+(actionOffset+2)*(bh+gap),bw,bh),DILocalization.Text("GROUND STOMP","ضربة الأرض")+"\n"+(p.StompReady?DILocalization.Text("READY","جاهزة"):DILocalization.Text("CHARGING","تشحن")),button))p.GroundStomp();
        if(TouchButton(new Rect(x,y+(actionOffset+3)*(bh+gap),bw,bh),DILocalization.Text("DASH / DODGE","اندفاع / مراوغة"),button))p.Dodge();
        if(TouchButton(new Rect(x,y+(actionOffset+4)*(bh+gap),bw,bh),DILocalization.Shield()+"  (C)",button)){var mobileShield=p.GetComponent<DIShield>();if(mobileShield)mobileShield.MobileToggle=!mobileShield.MobileToggle;}
        if(TouchButton(new Rect(x,y+(actionOffset+5)*(bh+gap),bw,bh),DILocalization.Text("POTION","جرعة"),button))p.UsePotion();
        if(companion && k && gm && gm.potions>0 && Vector3.Distance(p.transform.position,companion.transform.position)<=3f && (companion.IsDown || k.health<k.maxHealth)){string action=companion.IsDown?DILocalization.Text("REVIVE KAYAN","إنعاش كايان"):DILocalization.Text("GIVE POTION","إعطاء جرعة");if(TouchButton(new Rect(12,Screen.height-204,Mathf.Min(150,Screen.width*.28f),42),action,button))p.GivePotionToKayan();}
        if(TouchButton(new Rect(12,Screen.height-104,Mathf.Min(150,Screen.width*.28f),42),DILocalization.Text("UPGRADES","الترقيات"),button))upgradesOpen=!upgradesOpen;
        if(TouchButton(new Rect(12,Screen.height-154,Mathf.Min(150,Screen.width*.28f),42),DILocalization.Text("LANG: ","اللغة: ")+(DILocalization.Current==DILocalization.Language.Arabic?DIArabicText.Shape("العربية"):"ENGLISH"),button)){DILocalization.Current=DILocalization.Current==DILocalization.Language.Arabic?DILocalization.Language.English:DILocalization.Language.Arabic;PlayerPrefs.SetInt("DI_MenuLanguage",(int)DILocalization.Current);PlayerPrefs.Save();}
        if(TouchButton(new Rect(12,Screen.height-54,Mathf.Min(150,Screen.width*.28f),42),DILocalization.Text("BUY POTION  25G","شراء جرعة 25 ذهب"),button)&&gm)gm.BuyPotion();
        if(upgradesOpen)DrawUpgrades(scale);
        if(Screen.width>=600){float skillW=Mathf.Clamp(Screen.width*.14f,66,100);for(int i=0;i<3;i++){if(TouchButton(new Rect(Screen.width*.30f+i*(skillW+5),Screen.height-58,skillW,42),DILocalization.Text("SKILL ","مهارة ")+(i+2)+"\n"+DILocalization.Text("LOCKED","مغلقة"),button)){notice=DILocalization.LockedSkill();noticeTimer=2.4f;}}}
        if(noticeTimer>0){GUI.Box(new Rect(Screen.width*.28f,Screen.height*.72f,Screen.width*.44f,42),notice);}
        var prog=DIProgression.I;if(prog)GUI.Label(new Rect(20,136,panelW-20,20),DILocalization.Text("SOULS  ","الأرواح  ")+prog.souls,body);var sh=p.GetComponent<DIShield>();if(sh&&sh.IsBlocking)GUI.Label(new Rect(Screen.width*.72f,10,150,22),DILocalization.Text("SHIELD ACTIVE","الدرع نشط"),body);
        if(gm&&gm.stageComplete){GUI.Box(new Rect(Screen.width*.2f,Screen.height*.36f,Screen.width*.6f,100),DILocalization.Text("STAGE ONE COMPLETE","اكتملت المرحلة الأولى"));GUI.Label(new Rect(Screen.width*.2f+15,Screen.height*.36f+42,Screen.width*.6f-30,30),DILocalization.Text("The village guardians have fallen.","سقط حارسا القرية."),title);}
    }
    void DrawCompleteScreen(){if(completeStyle==null)completeStyle=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true,alignment=TextAnchor.MiddleCenter};float w=Mathf.Min(420,Screen.width*.84f),x=(Screen.width-w)/2f,y=(Screen.height-220)/2f;GUI.Box(new Rect(x,y,w,220),DILocalization.Text("STAGE ONE COMPLETE","اكتملت المرحلة الأولى"));GUI.Label(new Rect(x+18,y+48,w-36,55),DILocalization.Text("The two guardians have fallen. The village is silent.","سقط الحارسان وعاد الصمت إلى القرية."),completeStyle);if(TouchButton(new Rect(x+28,y+132,w-56,48),DILocalization.Text("RETURN TO MAIN MENU","العودة للقائمة الرئيسية"),button)){Time.timeScale=1f;SceneManager.LoadScene("MainMenu");}}
    void DrawPause(){float w=Mathf.Min(340,Screen.width*.82f),x=(Screen.width-w)/2f,y=(Screen.height-190)/2f;GUI.Box(new Rect(x,y,w,190),DILocalization.Text("GAME PAUSED","اللعبة متوقفة"));if(TouchButton(new Rect(x+24,y+55,w-48,46),DILocalization.Text("RESUME","متابعة"),button))SetPaused(false);if(TouchButton(new Rect(x+24,y+112,w-48,42),DILocalization.Text("MAIN MENU","القائمة الرئيسية"),button)){SetPaused(false);SceneManager.LoadScene("MainMenu");}}
    void DrawDeathScreen(){if(deathStyle==null)deathStyle=new GUIStyle(GUI.skin.label){fontSize=42,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};float w=Mathf.Min(360,Screen.width*.8f);GUI.Box(new Rect((Screen.width-w)/2,Screen.height*.3f,w,220),"");GUI.Label(new Rect((Screen.width-w)/2,Screen.height*.34f,w,65),DILocalization.Text("YOU DIED","لقد سقطت"),deathStyle);if(TouchButton(new Rect((Screen.width-w)/2+30,Screen.height*.49f,w-60,48),DILocalization.Text("RETRY","إعادة المحاولة")))gm.Respawn();if(TouchButton(new Rect((Screen.width-w)/2+30,Screen.height*.61f,w-60,48),DILocalization.Text("MAIN MENU","القائمة الرئيسية")))SceneManager.LoadScene("MainMenu");}
    void DrawUpgrades(float scale){var pr=DIProgression.I;if(!pr)return;float w=Mathf.Min(360,Screen.width*.78f),h=270,x=(Screen.width-w)/2,y=(Screen.height-h)/2;GUI.Box(new Rect(x,y,w,h),DILocalization.Text("HERO UPGRADES  |  SOULS: ","ترقيات البطل  |  الأرواح: ")+pr.souls);string[] names={"HP","Physical","Magic","Ground","Sword"};string[] labels={DILocalization.Text("Health +15","صحة +15"),DILocalization.Text("Physical attack +3","هجوم جسدي +3"),DILocalization.Text("Energy +5","طاقة +5"),DILocalization.Text("Ground skill damage +5","ضرر ضربة الأرض +5"),DILocalization.Text("Sword damage +3","ضرر السيف +3")};for(int i=0;i<names.Length;i++){int level=names[i]=="HP"?pr.hpLevel:names[i]=="Physical"?pr.physicalLevel:names[i]=="Magic"?pr.magicalLevel:names[i]=="Ground"?pr.groundSkillLevel:pr.swordLevel;int cost=pr.Cost(level);if(TouchButton(new Rect(x+12,y+38+i*39,w-24,34),labels[i]+"  Lv."+level+"  |  "+cost+" Souls")){if(!pr.Upgrade(names[i])){notice=DILocalization.Text("Not enough Souls or maximum level reached.","الأرواح غير كافية أو وصلت للحد الأقصى.");noticeTimer=2.2f;}else{notice=DILocalization.Text("Upgrade purchased.","تم شراء الترقية.");noticeTimer=1.5f;}}}if(TouchButton(new Rect(x+w-90,y+h-34,78,26),DILocalization.Text("CLOSE","إغلاق")))upgradesOpen=false;}
    void Bar(Rect r,float value,Color color){GUI.color=Color.black;GUI.Box(r,GUIContent.none);GUI.color=color;GUI.Box(new Rect(r.x+1,r.y+1,(r.width-2)*Mathf.Clamp01(value),r.height-2),GUIContent.none);GUI.color=Color.white;}
}
