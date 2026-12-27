using UnityEngine;
public class DIHUD : MonoBehaviour {
    GUIStyle title,body,small,button; DIPlayer p; DIHealth k; DIGameManager gm;
    void Start(){p=FindObjectOfType<DIPlayer>();var c=FindObjectOfType<DIAICompanion>();if(c)k=c.health;gm=FindObjectOfType<DIGameManager>();if(!FindObjectOfType<DIMobileInput>())gameObject.AddComponent<DIMobileInput>();}
    void OnGUI(){if(!p||!p.health)return;float scale=Mathf.Clamp(Screen.width/900f,.72f,1.25f);title=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(18*scale),fontStyle=FontStyle.Bold};body=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(14*scale)};small=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(11*scale)};button=new GUIStyle(GUI.skin.button){fontSize=Mathf.RoundToInt(13*scale),fontStyle=FontStyle.Bold};
        float panelW=Mathf.Min(300,Screen.width*.48f);GUI.Box(new Rect(10,10,panelW,126),"DEAD INSIDE  |  STAGE ONE");GUI.Label(new Rect(20,35,panelW-20,20),"CASTIEL  "+Mathf.CeilToInt(p.health.health)+" / "+p.health.maxHealth,body);Bar(new Rect(20,57,panelW-35,9),p.health.health/p.health.maxHealth,new Color(.65f,.08f,.1f));GUI.Label(new Rect(20,72,panelW-20,20),"KAYAN  "+(k?Mathf.CeilToInt(k.health):0)+" / 100",body);GUI.Label(new Rect(20,94,panelW-20,20),"ENERGY  "+Mathf.CeilToInt(p.energy)+"   GOLD  "+(gm?gm.gold:0),small);GUI.Label(new Rect(20,113,panelW-20,18),"POTIONS  "+(gm?gm.potions:0)+"   MATERIALS  "+(gm?gm.materials:0),small);
        if(gm){GUI.Box(new Rect(Screen.width*.28f,10,Screen.width*.44f,54),"OBJECTIVE");GUI.Label(new Rect(Screen.width*.28f+10,34,Screen.width*.44f-20,25),gm.objective,small);}
        float bw=Mathf.Clamp(Screen.width*.19f,92,142),bh=Mathf.Clamp(Screen.height*.075f,42,58),gap=7;float x=Screen.width-bw-12,y=Screen.height-(bh+gap)*5-14;
        if(GUI.Button(new Rect(x,y,bw,bh),"SWORD\nCOMBO",button))p.Attack(false);
        if(GUI.Button(new Rect(x,y+(bh+gap),bw,bh),"HEAVY\n35 ENERGY",button))p.Attack(true);
        if(GUI.Button(new Rect(x,y+2*(bh+gap),bw,bh),"GROUND STOMP\n"+(p.StompReady?"READY":"CHARGING"),button))p.GroundStomp();
        if(GUI.Button(new Rect(x,y+3*(bh+gap),bw,bh),"DODGE",button))p.Dodge();
        if(GUI.Button(new Rect(x,y+4*(bh+gap),bw,bh),"POTION",button))p.UsePotion();
        if(GUI.Button(new Rect(12,Screen.height-54,Mathf.Min(150,Screen.width*.28f),42),"BUY POTION  25G",button)&&gm)gm.BuyPotion();
        GUI.Label(new Rect(12,Screen.height-82,240,22),"LEFT SIDE: TOUCH + DRAG TO MOVE",small);
        if(gm&&gm.stageComplete){GUI.Box(new Rect(Screen.width*.2f,Screen.height*.36f,Screen.width*.6f,100),"STAGE ONE COMPLETE");GUI.Label(new Rect(Screen.width*.2f+15,Screen.height*.36f+42,Screen.width*.6f-30,30),"The village guardians have fallen.",title);}
    }
    void Bar(Rect r,float value,Color color){GUI.color=Color.black;GUI.Box(r,GUIContent.none);GUI.color=color;GUI.Box(new Rect(r.x+1,r.y+1,(r.width-2)*Mathf.Clamp01(value),r.height-2),GUIContent.none);GUI.color=Color.white;}
}
