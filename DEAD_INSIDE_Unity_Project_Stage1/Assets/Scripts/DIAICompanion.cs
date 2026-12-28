using UnityEngine;
public class DIAICompanion : MonoBehaviour {
    public Transform player; public DIHealth health; float hitTimer; Vector3 followOffset=new Vector3(-1.6f,0,-1.5f);
    void Start(){if(!player){var p=FindObjectOfType<DIPlayer>();if(p)player=p.transform;}health=GetComponent<DIHealth>();}
    void Update(){if(!player||!health||health.IsDown)return;Vector3 goal=player.position+player.TransformDirection(followOffset);float d=Vector3.Distance(transform.position,goal);if(d>1.3f)transform.position=Vector3.MoveTowards(transform.position,goal,4.1f*Time.deltaTime);var enemies=FindObjectsOfType<DIEnemy>();DIEnemy nearest=null;float best=4.2f;foreach(var e in enemies){float ed=Vector3.Distance(transform.position,e.transform.position);if(ed<best){best=ed;nearest=e;}}if(nearest){transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(nearest.transform.position-transform.position),8*Time.deltaTime);hitTimer-=Time.deltaTime;if(hitTimer<=0){nearest.TakeDamage(12);hitTimer=1.35f;}}}
}
