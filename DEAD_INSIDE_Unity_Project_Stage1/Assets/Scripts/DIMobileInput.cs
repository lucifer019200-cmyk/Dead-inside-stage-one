using UnityEngine;
public class DIMobileInput : MonoBehaviour {
    public static Vector2 Move;
    public static bool AttackPressed, PowerPressed, SpecialPressed, DodgePressed, PotionPressed, InteractPressed, ShieldHeld, ShieldToggle;
    int moveFinger=-1; Vector2 origin;
    void Update(){
        Move=Vector2.zero;
        AttackPressed=PowerPressed=SpecialPressed=DodgePressed=PotionPressed=InteractPressed=false;ShieldHeld=ShieldToggle;
        for(int i=0;i<Input.touchCount;i++){
            Touch t=Input.GetTouch(i);
            if(t.position.x>Screen.width*.76f && t.position.y<Screen.height*.32f) ShieldHeld=true;
            if(t.position.x<Screen.width*.48f){
                if(t.phase==TouchPhase.Began && moveFinger==-1){moveFinger=t.fingerId;origin=t.position;}
                if(t.fingerId==moveFinger){
                    Move=Vector2.ClampMagnitude((t.position-origin)/85f,1f);
                    if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)moveFinger=-1;
                }
            }
        }
        if(Input.GetMouseButton(0) && Input.mousePosition.x<Screen.width*.48f){
            if(origin==Vector2.zero)origin=Input.mousePosition;
            Move=Vector2.ClampMagnitude(((Vector2)Input.mousePosition-origin)/85f,1f);
        } else if(Input.touchCount==0) origin=Vector2.zero;
    }
}
