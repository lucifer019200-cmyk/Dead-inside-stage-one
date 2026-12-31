using UnityEngine;
using System.Collections;

public class DICameraFollow : MonoBehaviour {
    public Transform target;
    public Vector3 offset=new Vector3(.55f,4.5f,-6.5f);
    public float smooth=7f;
    public float collisionRadius=.22f;
    Vector3 shakeOffset;
    Coroutine shakeRoutine;
    float orbitYaw, orbitPitch;
    float previousTargetYaw;
    bool orbitInitialized;
    readonly RaycastHit[] collisionHits=new RaycastHit[16];

    void LateUpdate(){
        if(!target)return;
        Vector3 focus=target.position+Vector3.up*1.25f;
        if(!orbitInitialized){orbitYaw=target.eulerAngles.y;previousTargetYaw=orbitYaw;orbitPitch=Mathf.Atan2(offset.y,-offset.z)*Mathf.Rad2Deg;orbitInitialized=true;}
        float targetYaw=target.eulerAngles.y;
        orbitYaw+=Mathf.DeltaAngle(previousTargetYaw,targetYaw);
        previousTargetYaw=targetYaw;
        Vector2 look=DIMobileInput.Look;
        orbitYaw+=look.x*.18f;
        orbitPitch=Mathf.Clamp(orbitPitch-look.y*.16f,18f,58f);
        Vector3 desired=focus+Quaternion.Euler(orbitPitch,orbitYaw,0f)*offset;
        Vector3 origin=focus;
        Vector3 toCamera=desired-origin;
        float distance=toCamera.magnitude;
        if(distance>.01f){
            int hitCount=Physics.SphereCastNonAlloc(origin,collisionRadius,toCamera.normalized,collisionHits,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float nearest=distance;
            for(int i=0;i<hitCount;i++){
                var hit=collisionHits[i];
                if(hit.transform==target || hit.transform.IsChildOf(target))continue;
                if(hit.distance<nearest)nearest=hit.distance;
            }
            desired=origin+toCamera.normalized*Mathf.Max(.65f,nearest-.12f);
        }
        Vector3 finalPosition=desired+shakeOffset;
        float damping=1f-Mathf.Exp(-smooth*Time.deltaTime);\n        transform.position=Vector3.Lerp(transform.position,finalPosition,damping);
        transform.LookAt(focus);
    }

    public void Shake(float duration,float strength){
        if(shakeRoutine!=null)StopCoroutine(shakeRoutine);
        shakeRoutine=StartCoroutine(ShakeRoutine(duration,strength));
    }
    IEnumerator ShakeRoutine(float duration,float strength){
        float elapsed=0;
        while(elapsed<duration){
            elapsed+=Time.deltaTime;
            shakeOffset=Random.insideUnitSphere*strength*(1f-elapsed/duration);
            yield return null;
        }
        shakeOffset=Vector3.zero; shakeRoutine=null;
    }
}
