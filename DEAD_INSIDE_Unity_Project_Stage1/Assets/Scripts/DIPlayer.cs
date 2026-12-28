using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class DIPlayer : MonoBehaviour {
    [Header("Movement")]
    public float moveSpeed=5.2f, turnSpeed=13f, dodgeDistance=3.2f, dodgeCooldown=1.1f;
    [Header("Combat")]
    public float attackRange=2.5f, attackDamage=60f, energy=35f, maxEnergy=100f;
    public float stompEnergyCost=45f, stompCooldown=8f;
    public float groundDamageBonus=0f;
    public bool IsDodging => dodging;
    DIShield shield;
    public DIHealth health;
    CharacterController cc; Transform cam; float attackCooldown, stompTimer, dodgeTimer, comboTimer; int comboStep;
    bool dodging; float invulnerableTimer; Vector3 lastMove;
    public bool StompReady => stompTimer<=0 && energy>=stompEnergyCost;
    public float StompCooldown01 => stompCooldown<=0?0:Mathf.Clamp01(stompTimer/stompCooldown);
    void Awake(){cc=GetComponent<CharacterController>();health=GetComponent<DIHealth>();shield=GetComponent<DIShield>();if(!shield)shield=gameObject.AddComponent<DIShield>();}
    void Start(){if(Camera.main)cam=Camera.main.transform;}
    void Update(){
        if(health && health.IsDown)return;
        attackCooldown-=Time.deltaTime;stompTimer-=Time.deltaTime;dodgeTimer-=Time.deltaTime;comboTimer-=Time.deltaTime;invulnerableTimer-=Time.deltaTime;
        if(comboTimer<=0)comboStep=0;
        if(!cam && Camera.main)cam=Camera.main.transform;
        float h=Input.GetAxisRaw("Horizontal"),v=Input.GetAxisRaw("Vertical");
        if(DIMobileInput.Move.sqrMagnitude>.01f){h=DIMobileInput.Move.x;v=DIMobileInput.Move.y;}
        Vector3 forward=cam?Vector3.ProjectOnPlane(cam.forward,Vector3.up).normalized:Vector3.forward;
        Vector3 right=cam?Vector3.ProjectOnPlane(cam.right,Vector3.up).normalized:Vector3.right;
        Vector3 move=Vector3.ClampMagnitude(forward*v+right*h,1f);
        if(move.sqrMagnitude>.01f){lastMove=move;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),turnSpeed*Time.deltaTime);}
        if(!dodging)cc.SimpleMove(move*moveSpeed);
        if(Input.GetKeyDown(KeyCode.LeftShift)||DIMobileInput.DodgePressed)Dodge();
        if(Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.J)||DIMobileInput.AttackPressed)Attack(false);
        if(Input.GetKeyDown(KeyCode.K)||DIMobileInput.PowerPressed)Attack(true);
        if(Input.GetKeyDown(KeyCode.L)||DIMobileInput.SpecialPressed)GroundStomp();
        if(Input.GetKeyDown(KeyCode.H)||DIMobileInput.PotionPressed)UsePotion();
        energy=Mathf.Min(maxEnergy,energy+Time.deltaTime*2.0f);
    }
    public void Attack(bool power){
        if(attackCooldown>0||!health||health.IsDown)return;
        if(power&&energy<35)return;
        if(power){energy-=35;attackCooldown=.9f;comboStep=0;comboTimer=0;}
        else{comboStep=comboTimer>0?(comboStep%3)+1:1;comboTimer=1.0f;attackCooldown=.34f;}
        float mult=power?2.15f:(comboStep==3?1.7f:comboStep==2?1.18f:1f);
        var all=Physics.OverlapSphere(transform.position+transform.forward*1.35f,power?attackRange+.6f:attackRange);
        HashSet<DIEnemy> hit=new HashSet<DIEnemy>();
        foreach(var c in all){var e=c.GetComponentInParent<DIEnemy>();if(e&&hit.Add(e)){e.TakeDamage(attackDamage*mult);}}
        if(hit.Count>0)energy=Mathf.Min(maxEnergy,energy+10f);
    }
    public void Dodge(){if(dodgeTimer>0||dodging||!cc)return;StartCoroutine(DodgeRoutine());}
    IEnumerator DodgeRoutine(){dodging=true;dodgeTimer=dodgeCooldown;invulnerableTimer=.42f;Vector3 dir=lastMove.sqrMagnitude>.01f?lastMove:transform.forward;float t=0;while(t<.22f){cc.Move(dir.normalized*(dodgeDistance/.22f)*Time.deltaTime);t+=Time.deltaTime;yield return null;}dodging=false;}
    public bool IsInvulnerable(){return invulnerableTimer>0;}
    public void GroundStomp(){if(!StompReady||!health||health.IsDown)return;energy-=stompEnergyCost;stompTimer=stompCooldown;comboStep=0;StartCoroutine(StompRoutine());}
    IEnumerator StompRoutine(){
        Vector3 s=transform.localScale;transform.localScale=new Vector3(s.x,s.y*.78f,s.z);
        yield return new WaitForSeconds(.18f);transform.localScale=s;
        var rig=FindObjectOfType<DICameraFollow>();if(rig)rig.Shake(.25f,.32f);
        FracturePulse(2.8f,24f,7);yield return new WaitForSeconds(.34f);FracturePulse(4.25f,31f,11);
    }
    void FracturePulse(float radius,float damage,int count){
        Vector3 center=transform.position;
        for(int i=0;i<count;i++){
            float a=360f/count*i+Random.Range(-8f,8f),len=Random.Range(radius*.58f,radius);
            var crack=GameObject.CreatePrimitive(PrimitiveType.Cube);crack.name="Castiel - Physical Ground Fracture";
            crack.transform.position=center+Quaternion.Euler(0,a,0)*Vector3.forward*(len*.5f)+Vector3.up*.045f;
            crack.transform.rotation=Quaternion.Euler(0,a,Random.Range(-3f,3f));crack.transform.localScale=new Vector3(Random.Range(.045f,.085f),.025f,len);
            var col=crack.GetComponent<Collider>();if(col)Destroy(col);var r=crack.GetComponent<Renderer>();r.material.color=new Color(.045f,.035f,.03f);Destroy(crack,1.15f);
        }
        HashSet<DIEnemy> hit=new HashSet<DIEnemy>();foreach(var c in Physics.OverlapSphere(center,radius)){var e=c.GetComponentInParent<DIEnemy>();if(e&&hit.Add(e))e.ApplyGroundShockwave(damage+groundDamageBonus,3.5f,.42f,.4f);}
    }
    public void UsePotion(){var g=FindObjectOfType<DIGameManager>();if(g&&g.potions>0&&health&&health.health<health.maxHealth){g.potions--;health.Heal(45);g.Save();}}
    public float FilterIncomingDamage(float amount){if(IsInvulnerable())return 0;return shield?shield.ReduceDamage(amount):amount;}
    public void OnBossImpact(){if(IsInvulnerable())return;}
}
