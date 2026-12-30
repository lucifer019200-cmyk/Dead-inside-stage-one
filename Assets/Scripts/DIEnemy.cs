using UnityEngine;

public class DIEnemy : MonoBehaviour {
    public float health=65, maxHealth=65, damage=8, speed=2.2f;
    public bool boss=false; public float activationRadius=18f;
    Transform target, companionTarget, activeTarget; DIHealth targetHealth, companionHealth, activeHealth; DIGameManager gameManager; float timer, slowTimer, slowFactor=1f, staggerTimer, windupTimer;
    bool dead, windingUp, enraged; Renderer body; Color baseColor; Vector3 home;
    public bool IsDead=>dead;
    void Start(){gameManager=FindObjectOfType<DIGameManager>();var p=FindObjectOfType<DIPlayer>();if(p){target=p.transform;targetHealth=p.GetComponent<DIHealth>();}var companion=FindObjectOfType<DIAICompanion>();if(companion){companionTarget=companion.transform;companionHealth=companion.GetComponent<DIHealth>();}body=GetComponent<Renderer>();if(body)baseColor=body.material.color;maxHealth=health;home=transform.position;timer=Random.Range(.5f,1.5f);}
    void Update(){
        if(dead||!target)return;
        activeTarget=target;activeHealth=targetHealth;
        float playerDistance=Vector3.Distance(transform.position,target.position);
        if(companionTarget&&companionHealth&&!companionHealth.IsDown){
            float companionDistance=Vector3.Distance(transform.position,companionTarget.position);
            if(companionDistance<playerDistance*.9f){activeTarget=companionTarget;activeHealth=companionHealth;}
        }
        float d=Vector3.Distance(transform.position,activeTarget.position);
        if(targetHealth && targetHealth.IsDown){windingUp=false;if(body)body.material.color=baseColor;if(d<8f){Vector3 away=transform.position-target.position;away.y=0;if(away.sqrMagnitude<0.01f)away=-target.forward;away.Normalize();transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(away),8f*Time.deltaTime);transform.position+=away*speed*1.5f*Time.deltaTime;}return;}
        if(d>activationRadius){if(body)body.material.color=baseColor;return;}
        if(slowTimer>0){slowTimer-=Time.deltaTime;if(slowTimer<=0)slowFactor=1f;}
        if(staggerTimer>0){staggerTimer-=Time.deltaTime;if(staggerTimer<=0&&body)body.material.color=baseColor;return;}
        if(boss&&!enraged&&health<=maxHealth*.45f){enraged=true;speed*=1.28f;damage*=1.2f;}
        if(windingUp){windupTimer-=Time.deltaTime;if(body)body.material.color=Color.Lerp(baseColor,new Color(1f,.12f,.06f),Mathf.PingPong(Time.time*5f,1f));if(windupTimer<=0){windingUp=false;if(body)body.material.color=baseColor;PerformAttack();timer=boss?1.9f:1.25f;}return;}
        float range=boss?3.5f:1.8f;
        if(d>range){Vector3 dest=activeTarget.position;dest.y=transform.position.y;Vector3 dir=dest-transform.position;if(dir.sqrMagnitude>.02f){transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),8f*Time.deltaTime);transform.position=Vector3.MoveTowards(transform.position,dest,speed*slowFactor*Time.deltaTime);}}
        else{timer-=Time.deltaTime;if(timer<=0){windingUp=true;windupTimer=boss?(enraged?.48f:.78f):.38f;}}
    }
    void PerformAttack(){if(!activeTarget)return;float d=Vector3.Distance(transform.position,activeTarget.position);if(d>(boss?4.5f:2.2f))return;var hp=activeHealth;var player=activeTarget.GetComponent<DIPlayer>();if(player&&player.IsInvulnerable())return;if(player&&player.TryParry(this))return;if(hp){float dealt=player?player.FilterIncomingDamage(damage):damage;hp.Damage(dealt);}}
    public void OnParried(){if(dead)return;windingUp=false;windupTimer=0;staggerTimer=Mathf.Max(staggerTimer,1.05f);if(body)body.material.color=new Color(.35f,.75f,1f);}
    public void ApplyGroundShockwave(float amount,float slowSeconds,float factor,float staggerSeconds){if(dead)return;TakeDamage(amount);if(dead)return;slowTimer=Mathf.Max(slowTimer,slowSeconds);slowFactor=Mathf.Min(slowFactor,factor);staggerTimer=Mathf.Max(staggerTimer,staggerSeconds);}
    public void TakeDamage(float n){if(dead)return;health=Mathf.Max(0,health-n);if(body)body.material.color=new Color(1f,.72f,.62f);CancelInvoke(nameof(RestoreColor));Invoke(nameof(RestoreColor),.12f);if(health<=0)Die();}
    void RestoreColor(){if(body&&!dead)body.material.color=baseColor;}
    void Die(){dead=true;var dialogue=GetComponent<DIBossDialogue>();if(dialogue)dialogue.Defeated();if(gameManager)gameManager.OnEnemyKilled(this);if(DIProgression.I)DIProgression.I.AwardSouls(boss?(name.Contains("Fallen")?250:350):name.Contains("Guard")?25:name.Contains("Hound")?10:15);Destroy(gameObject, boss?7.2f:.12f);}
    void OnGUI(){if(!boss||dead||!target||Vector3.Distance(transform.position,target.position)>activationRadius+8)return;Vector3 p=Camera.main?Camera.main.WorldToScreenPoint(transform.position+Vector3.up*3.4f):Vector3.zero;if(p.z<0)return;float w=180;Rect r=new Rect(p.x-w/2,Screen.height-p.y,w,9);GUI.color=Color.black;GUI.Box(r,GUIContent.none);GUI.color=new Color(.72f,.08f,.1f);GUI.Box(new Rect(r.x+1,r.y+1,(w-2)*Mathf.Clamp01(health/maxHealth),7),GUIContent.none);GUI.color=Color.white;}
}
