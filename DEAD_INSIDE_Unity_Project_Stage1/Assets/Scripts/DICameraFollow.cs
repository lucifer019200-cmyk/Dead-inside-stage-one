using UnityEngine;
using System.Collections;

public class DICameraFollow : MonoBehaviour {
    public Transform target;
    public Vector3 offset=new Vector3(0,5,-7);
    public float smooth=7f;
    public float collisionRadius=.22f;
    Vector3 shakeOffset;
    Coroutine shakeRoutine;

    void LateUpdate(){
        if(!target)return;
        Vector3 focus=target.position+Vector3.up*1.25f;
        Vector3 desired=target.position+target.TransformDirection(offset);
        Vector3 origin=focus;
        Vector3 toCamera=desired-origin;
        float distance=toCamera.magnitude;
        if(distance>.01f){
            RaycastHit[] hits=Physics.SphereCastAll(origin,collisionRadius,toCamera.normalized,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float nearest=distance;
            foreach(var hit in hits){
                if(hit.transform==target || hit.transform.IsChildOf(target))continue;
                if(hit.distance<nearest)nearest=hit.distance;
            }
            desired=origin+toCamera.normalized*Mathf.Max(.65f,nearest-.12f);
        }
        Vector3 finalPosition=desired+shakeOffset;
        transform.position=Vector3.Lerp(transform.position,finalPosition,smooth*Time.deltaTime);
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
