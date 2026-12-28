using UnityEngine;
public class DIBossBar : MonoBehaviour {
    void OnGUI(){
        var bosses=FindObjectsOfType<DIEnemy>();
        foreach(var b in bosses) if(b.boss){
            float w=Mathf.Min(420,Screen.width*.62f), x=(Screen.width-w)/2;
            GUI.Box(new Rect(x,Screen.height-45,w,25),b.name+"  "+Mathf.CeilToInt(b.health)+" HP");
            GUI.Box(new Rect(x,Screen.height-20,w*Mathf.Clamp01(b.health/450f),8),"");
            break;
        }
    }
}
