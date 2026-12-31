using UnityEngine;

// Lightweight procedural character rig motion for the generated Castiel/Kayan meshes.
// Pivots are authored by DIProjectSetup, so no Animator Controller or imported clips are required.
public sealed class DICharacterRigMotion : MonoBehaviour
{
    Transform leftArm, rightArm, leftElbow, rightElbow, leftLeg, rightLeg, leftKnee, rightKnee, head;
    Quaternion la0, ra0, le0, re0, ll0, rl0, lk0, rk0, h0;
    Vector3 previousPosition;
    float gait;
    bool companion;

    void Awake()
    {
        leftArm=Find("Left Arm Pivot"); rightArm=Find("Right Arm Pivot");
        leftElbow=Find("Left Elbow Pivot"); rightElbow=Find("Right Elbow Pivot");
        leftLeg=Find("Left Leg Pivot"); rightLeg=Find("Right Leg Pivot");
        leftKnee=Find("Left Knee Pivot"); rightKnee=Find("Right Knee Pivot");
        head=Find("Human head");
        la0=Rot(leftArm); ra0=Rot(rightArm); le0=Rot(leftElbow); re0=Rot(rightElbow);
        ll0=Rot(leftLeg); rl0=Rot(rightLeg); lk0=Rot(leftKnee); rk0=Rot(rightKnee); h0=Rot(head);
        previousPosition=transform.position;
        companion=GetComponent<DIAICompanion>()!=null;
    }

    Transform Find(string objectName)
    {
        Transform[] all=GetComponentsInChildren<Transform>(true);
        for(int i=0;i<all.Length;i++) if(all[i].name==objectName) return all[i];
        return null;
    }
    static Quaternion Rot(Transform t){return t?t.localRotation:Quaternion.identity;}

    void LateUpdate()
    {
        float dt=Mathf.Max(Time.deltaTime,.0001f);
        Vector3 delta=transform.position-previousPosition; delta.y=0f;
        float speed=delta.magnitude/dt;
        previousPosition=transform.position;
        float amount=Mathf.Clamp01(speed/(companion?2.8f:3.4f));
        float frequency=Mathf.Lerp(2.2f,8.5f,amount);
        gait+=dt*frequency;
        float swing=Mathf.Sin(gait)*amount;
        float opposite=Mathf.Sin(gait+Mathf.PI)*amount;
        float bob=Mathf.Abs(Mathf.Sin(gait*2f))*.025f*amount;

        Blend(leftLeg,ll0,Quaternion.Euler(swing*30f,0,0),1f);
        Blend(rightLeg,rl0,Quaternion.Euler(opposite*30f,0,0),1f);
        Blend(leftKnee,lk0,Quaternion.Euler(Mathf.Max(0,-swing)*38f,0,0),1f);
        Blend(rightKnee,rk0,Quaternion.Euler(Mathf.Max(0,-opposite)*38f,0,0),1f);
        Blend(leftArm,la0,Quaternion.Euler(opposite*24f,0,0),1f);
        Blend(rightArm,ra0,Quaternion.Euler(swing*24f,0,0),1f);
        Blend(leftElbow,le0,Quaternion.Euler(8f+Mathf.Max(0,swing)*14f,0,0),1f);
        Blend(rightElbow,re0,Quaternion.Euler(8f+Mathf.Max(0,opposite)*14f,0,0),1f);
        if(head) head.localRotation=h0*Quaternion.Euler(Mathf.Sin(gait*.5f)*1.8f*amount,0,Mathf.Sin(gait)*1.1f*amount);
        if(amount>.03f) transform.localPosition+=Vector3.up*(bob*dt*8f);
    }

    static void Blend(Transform t,Quaternion rest,Quaternion motion,float weight)
    {
        if(t)t.localRotation=rest*Quaternion.Slerp(Quaternion.identity,motion,weight);
    }
}