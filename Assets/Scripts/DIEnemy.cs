using System.Collections.Generic;
using UnityEngine;

public class DIEnemy : MonoBehaviour {
    public static readonly List<DIEnemy> ActiveEnemies=new List<DIEnemy>(64);
    void OnEnable(){if(!ActiveEnemies.Contains(this))ActiveEnemies.Add(this);}
    void OnDisable(){ActiveEnemies.Remove(this);}
    public float health=65, maxHealth=65, damage=8, speed=2.2f;
    public bool boss=false; public float activationRadius=18f; public int persistentIndex;
    Transform target, companionTarget, activeTarget; DIHealth targetHealth, companionHealth, activeHealth; DIGameManager gameManager; float timer, slowTimer, slowFactor=1f, staggerTimer, windupTimer;
    bool dead, windingUp, enraged; Renderer body; Color baseColor; Vector3 home;
    MaterialPropertyBlock bodyProperties;
    Transform visualTorso, visualHead, visualArmLeft, visualArmRight, visualLegLeft, visualLegRight;
    Transform houndFrontLeft, houndFrontRight, houndRearLeft, houndRearRight, houndTail;
    Vector3 visualPreviousPosition, visualTorsoRest, visualHeadRest;
    Quaternion visualArmLeftRest, visualArmRightRest, visualLegLeftRest, visualLegRightRest;
    Quaternion houndFrontLeftRest, houndFrontRightRest, houndRearLeftRest, houndRearRightRest, houndTailRest;
    float visualClock;
    static readonly int ColorProperty = Shader.PropertyToID("_Color");
    static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
    void SetBodyColor(Color color){if(!body)return;if(bodyProperties==null)bodyProperties=new MaterialPropertyBlock();body.GetPropertyBlock(bodyProperties);bodyProperties.SetColor(ColorProperty,color);bodyProperties.SetColor(BaseColorProperty,color);body.SetPropertyBlock(bodyProperties);}
    public bool IsDead=>dead;
    void Start(){gameManager=FindObjectOfType<DIGameManager>();var p=FindObjectOfType<DIPlayer>();if(p){target=p.transform;targetHealth=p.GetComponent<DIHealth>();}var companion=FindObjectOfType<DIAICompanion>();if(companion){companionTarget=companion.transform;companionHealth=companion.GetComponent<DIHealth>();}body=GetComponent<Renderer>();if(body){baseColor=body.sharedMaterial?body.sharedMaterial.color:Color.white;SetBodyColor(baseColor);}visualTorso=transform.Find("Enemy Torso");if(!visualTorso)visualTorso=transform.Find("Hound Muscular Body");visualHead=transform.Find("Enemy Head");if(!visualHead)visualHead=transform.Find("Hound Skull");visualArmLeft=transform.Find("Enemy Upper Arm Left");visualArmRight=transform.Find("Enemy Upper Arm Right");visualLegLeft=transform.Find("Enemy Leg Left");visualLegRight=transform.Find("Enemy Leg Right");houndFrontLeft=transform.Find("Hound Front Leg Left");houndFrontRight=transform.Find("Hound Front Leg Right");houndRearLeft=transform.Find("Hound Rear Leg Left");houndRearRight=transform.Find("Hound Rear Leg Right");houndTail=transform.Find("Hound Tail");visualPreviousPosition=transform.position;if(houndTail)houndTailRest=houndTail.localRotation;if(houndFrontLeft)houndFrontLeftRest=houndFrontLeft.localRotation;if(houndFrontRight)houndFrontRightRest=houndFrontRight.localRotation;if(houndRearLeft)houndRearLeftRest=houndRearLeft.localRotation;if(houndRearRight)houndRearRightRest=houndRearRight.localRotation;if(visualTorso)visualTorsoRest=visualTorso.localPosition;if(visualHead)visualHeadRest=visualHead.localPosition;if(visualArmLeft)visualArmLeftRest=visualArmLeft.localRotation;if(visualArmRight)visualArmRightRest=visualArmRight.localRotation;if(visualLegLeft)visualLegLeftRest=visualLegLeft.localRotation;if(visualLegRight)visualLegRightRest=visualLegRight.localRotation;maxHealth=health;home=transform.position;timer=Random.Range(.5f,1.5f);}
    void Update(){
        if(dead||!target)return;
        activeTarget=target;activeHealth=targetHealth;
        float playerDistance=Vector3.Distance(transform.position,target.position);
        if(companionTarget&&companionHealth&&!companionHealth.IsDown){
            float companionDistance=Vector3.Distance(transform.position,companionTarget.position);
            if((targetHealth && targetHealth.IsDown) || companionDistance<playerDistance*.9f){activeTarget=companionTarget;activeHealth=companionHealth;}
        }
        float d=Vector3.Distance(transform.position,activeTarget.position);
        if(targetHealth && targetHealth.IsDown && (!companionTarget || !companionHealth || companionHealth.IsDown)){
            if(windingUp){windingUp=false;SetBodyColor(baseColor);}
            if(d<8f){Vector3 away=transform.position-target.position;away.y=0;if(away.sqrMagnitude<0.01f)away=-target.forward;away.Normalize();transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(away),8f*Time.deltaTime);transform.position+=away*speed*1.5f*Time.deltaTime;}
            return;
        }
        if(d>activationRadius){if(windingUp){windingUp=false;SetBodyColor(baseColor);}return;}
        if(slowTimer>0){slowTimer-=Time.deltaTime;if(slowTimer<=0)slowFactor=1f;}
        if(staggerTimer>0){staggerTimer-=Time.deltaTime;if(staggerTimer<=0)SetBodyColor(baseColor);return;}
        if(boss&&!enraged&&health<=maxHealth*.45f){enraged=true;speed*=1.28f;damage*=1.2f;}
        if(windingUp){windupTimer-=Time.deltaTime;SetBodyColor(Color.Lerp(baseColor,new Color(1f,.12f,.06f),Mathf.PingPong(Time.time*5f,1f)));if(windupTimer<=0){windingUp=false;SetBodyColor(baseColor);PerformAttack();timer=boss?1.9f:1.25f;}return;}
        float range=boss?3.5f:1.8f;
        if(d>range){Vector3 dest=activeTarget.position;dest.y=transform.position.y;Vector3 dir=dest-transform.position;if(dir.sqrMagnitude>.02f){transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),8f*Time.deltaTime);transform.position=Vector3.MoveTowards(transform.position,dest,speed*slowFactor*Time.deltaTime);}}
        else{timer-=Time.deltaTime;if(timer<=0){windingUp=true;windupTimer=boss?(enraged ? .48f : .78f):.38f;}}
    }
    void LateUpdate(){
        if(dead)return;
        visualClock+=Time.deltaTime;
        Vector3 delta=transform.position-visualPreviousPosition;
        visualPreviousPosition=transform.position;
        float movement=Mathf.Clamp01(delta.magnitude/Mathf.Max(Time.deltaTime,.001f)/Mathf.Max(speed,.1f));
        float gait=visualClock*(boss?7f:9f);
        float stride=Mathf.Sin(gait)*movement;
        float breathe=Mathf.Sin(visualClock*2.1f)*.018f;
        if(visualTorso)visualTorso.localPosition=visualTorsoRest+Vector3.up*breathe;
        if(visualHead)visualHead.localPosition=visualHeadRest+Vector3.up*(Mathf.Sin(visualClock*1.7f)*.012f);
        if(visualArmLeft)visualArmLeft.localRotation=visualArmLeftRest*Quaternion.Euler(stride*24f,0f,stride*12f);
        if(visualArmRight)visualArmRight.localRotation=visualArmRightRest*Quaternion.Euler(-stride*24f,0f,-stride*12f);
        if(visualLegLeft)visualLegLeft.localRotation=visualLegLeftRest*Quaternion.Euler(-stride*30f,0f,0f);
        if(visualLegRight)visualLegRight.localRotation=visualLegRightRest*Quaternion.Euler(stride*30f,0f,0f);
        if(houndFrontLeft)houndFrontLeft.localRotation=houndFrontLeftRest*Quaternion.Euler(stride*25f,0f,0f);
        if(houndRearRight)houndRearRight.localRotation=houndRearRightRest*Quaternion.Euler(stride*25f,0f,0f);
        if(houndFrontRight)houndFrontRight.localRotation=houndFrontRightRest*Quaternion.Euler(-stride*25f,0f,0f);
        if(houndRearLeft)houndRearLeft.localRotation=houndRearLeftRest*Quaternion.Euler(-stride*25f,0f,0f);
        if(houndTail)houndTail.localRotation=houndTailRest*Quaternion.Euler(Mathf.Sin(visualClock*4.2f)*7f+stride*8f,0f,Mathf.Sin(visualClock*3.1f)*9f);
    }

    void PerformAttack(){if(!activeTarget)return;float d=Vector3.Distance(transform.position,activeTarget.position);if(d>(boss?4.5f:2.2f))return;var hp=activeHealth;var player=activeTarget.GetComponent<DIPlayer>();if(player&&player.IsInvulnerable())return;if(player&&player.TryParry(this))return;if(hp){float dealt=player?player.FilterIncomingDamage(damage):damage;hp.Damage(dealt);}}
    public void OnParried(){if(dead)return;windingUp=false;windupTimer=0;staggerTimer=Mathf.Max(staggerTimer,1.05f);SetBodyColor(new Color(.35f,.75f,1f));}
    public void ApplyGroundShockwave(float amount,float slowSeconds,float factor,float staggerSeconds){if(dead)return;TakeDamage(amount);if(dead)return;slowTimer=Mathf.Max(slowTimer,slowSeconds);slowFactor=Mathf.Min(slowFactor,factor);staggerTimer=Mathf.Max(staggerTimer,staggerSeconds);}
    public void TakeDamage(float n){if(dead)return;DISoundManager.Play(DISoundManager.Sound.Impact,.7f);health=Mathf.Max(0,health-n);SetBodyColor(new Color(1f,.72f,.62f));CancelInvoke(nameof(RestoreColor));Invoke(nameof(RestoreColor),.12f);if(health<=0)Die();}
    void RestoreColor(){if(body&&!dead)SetBodyColor(baseColor);}
    void Die(){if(dead)return;dead=true;windingUp=false;CancelInvoke();var colliders=GetComponentsInChildren<Collider>();foreach(var col in colliders)if(col)col.enabled=false;var dialogue=GetComponent<DIBossDialogue>();if(dialogue)dialogue.Defeated();if(gameManager)gameManager.OnEnemyKilled(this);if(persistentIndex>0){PlayerPrefs.SetInt("DI_EnemyDefeated_"+persistentIndex,1);PlayerPrefs.Save();}if(DIProgression.I)DIProgression.I.AwardSouls(boss?(name.Contains("Fallen")?250:350):name.Contains("Guard")?25:name.Contains("Hound")?10:15);Destroy(gameObject, boss?7.2f:.12f);}

}
