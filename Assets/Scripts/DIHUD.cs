using UnityEngine;
using UnityEngine.SceneManagement;
public class DIHUD : MonoBehaviour {
    GUIStyle title,body,small,button; DIPlayer p; DIHealth k; DIGameManager gm; bool upgradesOpen=false, paused=false; string notice=""; float noticeTimer=0;
    void Start(){p=FindObjectOfType<DIPlayer>();var c=FindObjectOfType<DIAICompanion>();if(c)k=c.GetComponent<DIHealth>();gm=FindObjectOfType<DIGameManager>();if(!FindObjectOfType<DIMobileInput>())gameObject.AddComponent<DIMobileInput>();}
    void Update(){if(Input.GetKeyDown(KeyCode.Escape))SetPaused(!paused);}
    void SetPaused(bool value){paused=value;Time.timeScale=paused?0f:1f;}
    void OnDestroy(){Time.timeScale=1f;}
    void OnGUI(){if(!p||!p.health)return;if(gm&&gm.showDeathScreen){DrawDeathScreen();return;}float scale=Mathf.Clamp(Screen.width/900f,.72f,1.25f);title=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(18*scale),fontStyle=FontStyle.Bold};body=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(14*scale)};small=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(11*scale)};button=new GUIStyle(GUI.skin.button){fontSize=Mathf.RoundToInt(13*scale),fontStyle=FontStyle.Bold};
        if(GUI.Button(new Rect(Screen.width-78,10,66,38),"PAUSE",button))SetPaused(true);
        if(paused){DrawPause();return;}
        float panelW=Mathf.Min(300,Screen.width*.48f);GUI.Box(new Rect(10,10,panelW,126),"DEAD INSIDE  |  STAGE ONE");GUI.Label(new Rect(20,35,panelW-20,20),"CASTIEL  "+Mathf.CeilToInt(p.health.health)+" / "+p.health.maxHealth,body);Bar(new Rect(20,57,panelW-35,9),p.health.health/p.health.maxHealth,new Color(.65f,.08f,.1f));GUI.Label(new Rect(20,72,panelW-20,20),"KAYAN  "+(k?Mathf.CeilToInt(k.health):0)+" / "+(k?Mathf.CeilToInt(k.maxHealth):0),body);GUI.Label(new Rect(20,94,panelW-20,20),"ENERGY  "+Mathf.CeilToInt(p.energy)+"   GOLD  "+(gm?gm.gold:0),small);GUI.Label(new Rect(20,113,panelW-20,18),"POTIONS  "+(gm?gm.potions:0)+"   MATERIALS  "+(gm?gm.materials:0),small);
        if(gm){GUI.Box(new Rect(Screen.width*.28f,10,Screen.width*.44f,54),"OBJECTIVE");GUI.Label(new Rect(Screen.width*.28f+10,34,Screen.width*.44f-20,25),gm.objective,small);}
        var companion=FindObjectOfType<DIAICompanion>();
        float bw=Mathf.Clamp(Screen.width*.19f,92,142),bh=Mathf.Clamp(Screen.height*.075f,42,58),gap=7;float x=Screen.width-bw-12,y=Screen.height-(bh+gap)*6-14;
        if(GUI.Button(new Rect(x,y,bw,bh),"SWORD\nCOMBO",button))p.Attack(false);
        if(GUI.Button(new Rect(x,y+(bh+gap),bw,bh),"HEAVY\n35 ENERGY",button))p.Attack(true);
        if(GUI.Button(new Rect(x,y+2*(bh+gap),bw,bh),"GROUND STOMP\n"+(p.StompReady?"READY":"CHARGING"),button))p.GroundStomp();
        if(GUI.Button(new Rect(x,y+3*(bh+gap),bw,bh),"DASH / DODGE",button))p.Dodge();
        if(GUI.Button(new Rect(x,y+4*(bh+gap),bw,bh),DILocalization.Shield()+"  (C)",button)){var mobileShield=p.GetComponent<DIShield>();if(mobileShield)mobileShield.MobileToggle=!mobileShield.MobileToggle;}
        if(GUI.Button(new Rect(x,y+5*(bh+gap),bw,bh),"POTION",button))p.UsePotion();
        if(companion && k && gm && gm.potions>0 && Vector3.Distance(p.transform.position,companion.transform.position)<=3f && (companion.IsDown || k.health<k.maxHealth)){string action=companion.IsDown?"REVIVE KAYAN":"GIVE POTION";if(GUI.Button(new Rect(12,Screen.height-204,Mathf.Min(150,Screen.width*.28f),42),action,button))p.GivePotionToKayan();}
        if(GUI.Button(new Rect(12,Screen.height-104,Mathf.Min(150,Screen.width*.28f),42),"UPGRADES",button))upgradesOpen=!upgradesOpen;
        if(GUI.Button(new Rect(12,Screen.height-154,Mathf.Min(150,Screen.width*.28f),42),"LANG: "+DILocalization.Current,button)){DILocalization.Current=DILocalization.Current==DILocalization.Language.Arabic?DILocalization.Language.English:DILocalization.Language.Arabic;PlayerPrefs.SetInt("DI_MenuLanguage",(int)DILocalization.Current);PlayerPrefs.Save();}
        if(GUI.Button(new Rect(12,Screen.height-54,Mathf.Min(150,Screen.width*.28f),42),"BUY POTION  25G",button)&&gm)gm.BuyPotion();
        if(upgradesOpen)DrawUpgrades(scale);
        float skillW=Mathf.Clamp(Screen.width*.14f,66,100);for(int i=0;i<3;i++){if(GUI.Button(new Rect(Screen.width*.30f+i*(skillW+5),Screen.height-58,skillW,42),"SKILL "+(i+2)+"\nLOCKED",button)){notice=DILocalization.LockedSkill();noticeTimer=2.4f;}}
        if(noticeTimer>0){noticeTimer-=Time.deltaTime;GUI.Box(new Rect(Screen.width*.28f,Screen.height*.72f,Screen.width*.44f,42),notice);}
        var prog=DIProgression.I;if(prog)GUI.Label(new Rect(20,132,panelW-20,20),"SOULS  "+prog.souls,body);var sh=p.GetComponent<DIShield>();if(sh&&sh.IsBlocking)GUI.Label(new Rect(Screen.width*.72f,10,150,22),"SHIELD ACTIVE",body);
        GUI.Label(new Rect(12,Screen.height-82,240,22),"LEFT SIDE: TOUCH + DRAG TO MOVE",small);
        if(gm&&gm.stageComplete){GUI.Box(new Rect(Screen.width*.2f,Screen.height*.36f,Screen.width*.6f,100),"STAGE ONE COMPLETE");GUI.Label(new Rect(Screen.width*.2f+15,Screen.height*.36f+42,Screen.width*.6f-30,30),"The village guardians have fallen.",title);}
    }
    void DrawPause(){float w=Mathf.Min(340,Screen.width*.82f),x=(Screen.width-w)/2f,y=(Screen.height-190)/2f;GUI.Box(new Rect(x,y,w,190),"GAME PAUSED");if(GUI.Button(new Rect(x+24,y+55,w-48,46),"RESUME",button))SetPaused(false);if(GUI.Button(new Rect(x+24,y+112,w-48,42),"MAIN MENU",button)){SetPaused(false);SceneManager.LoadScene("MainMenu");}}
    void DrawDeathScreen(){float w=Mathf.Min(360,Screen.width*.8f);GUIStyle s=new GUIStyle(GUI.skin.label){fontSize=42,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};GUI.Box(new Rect((Screen.width-w)/2,Screen.height*.3f,w,220),"");GUI.Label(new Rect((Screen.width-w)/2,Screen.height*.34f,w,65),"YOU DIED",s);if(GUI.Button(new Rect((Screen.width-w)/2+30,Screen.height*.49f,w-60,48),"RETRY"))gm.Respawn();if(GUI.Button(new Rect((Screen.width-w)/2+30,Screen.height*.61f,w-60,48),"MAIN MENU"))SceneManager.LoadScene("MainMenu");}
    void DrawUpgrades(float scale){var pr=DIProgression.I;if(!pr)return;float w=Mathf.Min(360,Screen.width*.78f),h=270,x=(Screen.width-w)/2,y=(Screen.height-h)/2;GUI.Box(new Rect(x,y,w,h),"HERO UPGRADES  |  SOULS: "+pr.souls);string[] names={"HP","Physical","Magic","Ground","Sword"};string[] labels={"Health +15","Physical attack +3","Energy +5","Ground skill damage +5","Sword damage +3"};for(int i=0;i<names.Length;i++){int level=names[i]=="HP"?pr.hpLevel:names[i]=="Physical"?pr.physicalLevel:names[i]=="Magic"?pr.magicalLevel:names[i]=="Ground"?pr.groundSkillLevel:pr.swordLevel;int cost=pr.Cost(level);if(GUI.Button(new Rect(x+12,y+38+i*39,w-24,34),labels[i]+"  Lv."+level+"  |  "+cost+" Souls")){if(!pr.Upgrade(names[i])){notice="Not enough Souls or maximum level reached.";noticeTimer=2.2f;}else{notice="Upgrade purchased.";noticeTimer=1.5f;}}}if(GUI.Button(new Rect(x+w-90,y+h-34,78,26),"CLOSE"))upgradesOpen=false;}
    void Bar(Rect r,float value,Color color){GUI.color=Color.black;GUI.Box(r,GUIContent.none);GUI.color=color;GUI.Box(new Rect(r.x+1,r.y+1,(r.width-2)*Mathf.Clamp01(value),r.height-2),GUIContent.none);GUI.color=Color.white;}
}
