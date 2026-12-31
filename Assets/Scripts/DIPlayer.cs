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
    public bool IsStomping => stomping;
    public bool IsAttacking => swordSwinging;
    public bool IsFinishing => finisherBusy;
    bool stomping;
    DIShield shield;
    Transform stompLeg, sword;
    Quaternion swordRestRotation;
    bool swordSwinging;
    public DIHealth health;
    CharacterController cc; Transform cam; float attackCooldown, stompTimer, dodgeTimer, comboTimer; int comboStep;
    bool dodging, deathPlaying, finisherBusy; float invulnerableTimer, finisherTimer, finisherScanTimer; Vector3 lastMove;
    DIEnemy finisherTarget;
    readonly Collider[] finisherHits=new Collider[16];
    readonly Collider[] attackHits=new Collider[48];
    readonly DIEnemy[] attackEnemies=new DIEnemy[48];
    readonly Collider[] stompHits=new Collider[128];
    readonly DIEnemy[] stompEnemies=new DIEnemy[64];
    static MaterialPropertyBlock crackProperties;
    static readonly int CrackColorProperty=Shader.PropertyToID("_Color");
    static readonly int CrackBaseColorProperty=Shader.PropertyToID("_BaseColor");
    Transform deathSword, deathSwordParent, deathHead;
    Vector3 deathStartPosition, deathStartScale, deathSwordLocalPosition, deathSwordLocalScale;
    Quaternion deathStartRotation, deathHeadRotation, deathSwordLocalRotation;
    bool deathPoseSaved; Vector3 normalScale;
    Transform FindCharacterPart(string partName){
        Transform[] parts=GetComponentsInChildren<Transform>(true);
        for(int i=0;i<parts.Length;i++)if(parts[i].name==partName)return parts[i];
        return null;
    }
    public bool StompReady => stompTimer<=0 && energy>=stompEnergyCost;
    public bool CanFinisher => finisherTarget && !finisherTarget.IsDead && finisherTarget.health<=finisherTarget.maxHealth*.25f && Vector3.Distance(transform.position,finisherTarget.transform.position)<=3.5f && finisherTimer<=0f && energy>=20f && !finisherBusy;
    public float StompCooldown01 => stompCooldown<=0?0:Mathf.Clamp01(stompTimer/stompCooldown);
    void Awake(){normalScale=transform.localScale;cc=GetComponent<CharacterController>();health=GetComponent<DIHealth>();shield=GetComponent<DIShield>();stompLeg=transform.Find("Right Leg Pivot");sword=FindCharacterPart("Castiel - Iron Greatsword");if(sword)swordRestRotation=sword.localRotation;
        if(!shield)shield=gameObject.AddComponent<DIShield>();
        if(health)health.OnDeath+=PlayDeathAnimation;}
    void Start(){if(!sword)sword=FindCharacterPart("Castiel - Iron Greatsword");if(sword)swordRestRotation=sword.localRotation;if(Camera.main)cam=Camera.main.transform;}
    void Update(){
        if(health && health.IsDown)return;
        attackCooldown-=Time.deltaTime;stompTimer-=Time.deltaTime;dodgeTimer-=Time.deltaTime;comboTimer-=Time.deltaTime;invulnerableTimer-=Time.deltaTime;finisherTimer-=Time.deltaTime;finisherScanTimer-=Time.deltaTime;
        if(finisherScanTimer<=0f){RefreshFinisherTarget();finisherScanTimer=.18f;}
        if(comboTimer<=0)comboStep=0;
        if(finisherBusy){energy=Mathf.Min(maxEnergy,energy+Time.deltaTime*2f);return;}
        if(!cam && Camera.main)cam=Camera.main.transform;
        float h=Input.GetAxisRaw("Horizontal"),v=Input.GetAxisRaw("Vertical");
        if(DIMobileInput.Move.sqrMagnitude>.01f){h=DIMobileInput.Move.x;v=DIMobileInput.Move.y;}
        Vector3 forward=cam?Vector3.ProjectOnPlane(cam.forward,Vector3.up).normalized:Vector3.forward;
        Vector3 right=cam?Vector3.ProjectOnPlane(cam.right,Vector3.up).normalized:Vector3.right;
        Vector3 move=Vector3.ClampMagnitude(forward*v+right*h,1f);
        if(move.sqrMagnitude>.01f){lastMove=move;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),turnSpeed*Time.deltaTime);}
        if(!dodging)cc.SimpleMove(move*moveSpeed);
        if(Input.GetKeyDown(KeyCode.LeftShift)||DIMobileInput.DodgePressed)Dodge();
        if(Input.GetKeyDown(KeyCode.F))TryFinisher();
        if((Input.GetMouseButtonDown(0)&&Input.touchCount==0)||Input.GetKeyDown(KeyCode.J)||DIMobileInput.AttackPressed)Attack(false);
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
        int count=Physics.OverlapSphereNonAlloc(transform.position+transform.forward*1.35f,power?attackRange+.6f:attackRange,attackHits,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        int uniqueHits=0;
        for(int i=0;i<count;i++){
            var collider=attackHits[i];
            if(!collider)continue;
            var enemy=collider.GetComponentInParent<DIEnemy>();
            if(!enemy)continue;
            bool alreadyHit=false;
            for(int j=0;j<uniqueHits;j++)if(attackEnemies[j]==enemy){alreadyHit=true;break;}
            if(alreadyHit||uniqueHits>=attackEnemies.Length)continue;
            attackEnemies[uniqueHits++]=enemy;
            enemy.TakeDamage(attackDamage*mult);
        }
        for(int i=0;i<uniqueHits;i++)attackEnemies[i]=null;
        DISoundManager.Play(DISoundManager.Sound.SwordSwing,power ? .9f : .65f);
        if(uniqueHits>0){energy=Mathf.Min(maxEnergy,energy+10f);var cameraRig=FindObjectOfType<DICameraFollow>();if(cameraRig)cameraRig.Shake(.10f,.08f);}
        if(sword && !swordSwinging)StartCoroutine(SwordSwingRoutine(power,comboStep));
    }

    IEnumerator SwordSwingRoutine(bool heavy,int step){
        swordSwinging=true;
        Quaternion start=sword.localRotation;
        Quaternion windup=swordRestRotation*Quaternion.Euler(heavy?-32f:-18f,heavy?-12f:-8f,heavy?-34f:-22f);
        Quaternion slash=swordRestRotation*Quaternion.Euler(heavy?92f:(step==3?78f:58f),heavy?18f:8f,heavy?68f:(step==2?48f:35f));
        float t=0;
        while(t<.09f){t+=Time.deltaTime;sword.localRotation=Quaternion.Slerp(start,windup,Mathf.Clamp01(t/.09f));yield return null;}
        t=0;
        while(t<.13f){t+=Time.deltaTime;sword.localRotation=Quaternion.Slerp(windup,slash,Mathf.Clamp01(t/.13f));yield return null;}
        t=0;
        while(t<.12f){t+=Time.deltaTime;sword.localRotation=Quaternion.Slerp(slash,swordRestRotation,Mathf.Clamp01(t/.12f));yield return null;}
        sword.localRotation=swordRestRotation;
        swordSwinging=false;
    }

    void RefreshFinisherTarget()
    {
        finisherTarget=null;
        if(finisherTimer>0f || energy<20f || !health || health.IsDown)return;
        int count=Physics.OverlapSphereNonAlloc(transform.position+transform.forward*.8f,2.9f,finisherHits,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        float nearest=3.1f;
        for(int i=0;i<count;i++)
        {
            var hit=finisherHits[i];
            if(!hit)continue;
            var enemy=hit.GetComponentInParent<DIEnemy>();
            if(!enemy || enemy.IsDead || enemy.health>enemy.maxHealth*.25f)continue;
            float distance=Vector3.Distance(transform.position,enemy.transform.position);
            if(distance<nearest){nearest=distance;finisherTarget=enemy;}
        }
    }

    public void TryFinisher()
    {
        if(!CanFinisher)return;
        StartCoroutine(FinisherRoutine(finisherTarget));
    }

    IEnumerator FinisherRoutine(DIEnemy enemy)
    {
        finisherBusy=true;
        finisherTimer=10f;
        energy-=20f;
        attackCooldown=1f;
        comboStep=0;
        if(enemy)
        {
            Vector3 direction=enemy.transform.position-transform.position;
            direction.y=0f;
            if(direction.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(direction);
        }
        if(sword && !swordSwinging)StartCoroutine(SwordSwingRoutine(true,3));
        DISoundManager.Play(DISoundManager.Sound.SwordSwing,1f);
        yield return new WaitForSeconds(.24f);
        if(enemy && !enemy.IsDead && Vector3.Distance(transform.position,enemy.transform.position)<3.5f)
        {
            enemy.TakeDamage(enemy.health);
            var rig=FindObjectOfType<DICameraFollow>();
            if(rig)rig.Shake(.32f,.28f);
        }
        yield return new WaitForSeconds(.28f);
        finisherTarget=null;
        finisherBusy=false;
    }

    public void Dodge(){if(dodgeTimer>0||dodging||!cc)return;StartCoroutine(DodgeRoutine());}
    IEnumerator DodgeRoutine(){dodging=true;dodgeTimer=dodgeCooldown;invulnerableTimer=.42f;Vector3 dir=lastMove.sqrMagnitude>.01f?lastMove:transform.forward;float t=0;while(t<.22f){cc.Move(dir.normalized*(dodgeDistance/.22f)*Time.deltaTime);t+=Time.deltaTime;yield return null;}dodging=false;}
    public bool IsInvulnerable(){return invulnerableTimer>0;}
    public bool TryParry(DIEnemy attacker){
        if(!shield||!shield.TryParry())return false;
        energy=Mathf.Min(maxEnergy,energy+15f);
        DISoundManager.Play(DISoundManager.Sound.Parry);
        if(attacker)attacker.OnParried();
        var rig=FindObjectOfType<DICameraFollow>();
        if(rig)rig.Shake(.16f,.18f);
        return true;
    }
    public void GroundStomp(){if(!StompReady||!health||health.IsDown)return;energy-=stompEnergyCost;stompTimer=stompCooldown;comboStep=0;StartCoroutine(StompRoutine());}
    IEnumerator StompRoutine(){
        stomping=true;
        DISoundManager.Play(DISoundManager.Sound.GroundStomp);
        if(!stompLeg)stompLeg=transform.Find("Right Leg Pivot");
        if(stompLeg){
            Quaternion rest=stompLeg.localRotation;
            Quaternion lift=rest*Quaternion.Euler(-48f,0f,0f);
            float t=0;
            while(t<.16f){t+=Time.deltaTime;stompLeg.localRotation=Quaternion.Slerp(rest,lift,Mathf.Clamp01(t/.16f));yield return null;}
            t=0;
            while(t<.10f){t+=Time.deltaTime;stompLeg.localRotation=Quaternion.Slerp(lift,rest,Mathf.Clamp01(t/.10f));yield return null;}
            stompLeg.localRotation=rest;
        } else {
            Vector3 s=transform.localScale;
            transform.localScale=new Vector3(s.x,s.y*.88f,s.z);
            yield return new WaitForSeconds(.12f);
            transform.localScale=s;
        }
        var rig=FindObjectOfType<DICameraFollow>();
        if(rig)rig.Shake(.25f,.32f);
        FracturePulse(2.8f,24f,7);yield return new WaitForSeconds(.34f);FracturePulse(4.25f,31f,11);
        stomping=false;
    }
    void FracturePulse(float radius,float damage,int count){
        Vector3 center=transform.position;center.y=0f;
        for(int i=0;i<count;i++){
            float a=360f/count*i+Random.Range(-8f,8f),len=Random.Range(radius*.58f,radius);
            var crack=GameObject.CreatePrimitive(PrimitiveType.Cube);crack.name="Castiel - Physical Ground Fracture";
            crack.transform.position=center+Quaternion.Euler(0,a,0)*Vector3.forward*(len*.5f)+Vector3.up*.045f;
            crack.transform.rotation=Quaternion.Euler(0,a,Random.Range(-3f,3f));crack.transform.localScale=new Vector3(Random.Range(.045f,.085f),.025f,len);
            var col=crack.GetComponent<Collider>();
        if(col)Destroy(col);
        var r=crack.GetComponent<Renderer>();
        if(r){
            if(crackProperties==null)crackProperties=new MaterialPropertyBlock();
            crackProperties.Clear();
            crackProperties.SetColor(CrackColorProperty,new Color(.045f,.035f,.03f));
            crackProperties.SetColor(CrackBaseColorProperty,new Color(.045f,.035f,.03f));
            r.SetPropertyBlock(crackProperties);
        }
        Destroy(crack,1.15f);
        }
        int hitCount=Physics.OverlapSphereNonAlloc(center,radius,stompHits,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        int uniqueCount=0;
        for(int i=0;i<hitCount;i++){
            Collider hit=stompHits[i];
            if(!hit)continue;
            DIEnemy enemy=hit.GetComponentInParent<DIEnemy>();
            if(!enemy)continue;
            bool alreadyHit=false;
            for(int j=0;j<uniqueCount;j++)if(stompEnemies[j]==enemy){alreadyHit=true;break;}
            if(!alreadyHit&&uniqueCount<stompEnemies.Length){
                stompEnemies[uniqueCount++]=enemy;
                enemy.ApplyGroundShockwave(damage+groundDamageBonus,3.5f,.42f,.4f);
            }
            stompHits[i]=null;
        }
        for(int i=0;i<uniqueCount;i++)stompEnemies[i]=null;
    }
    bool potionBusy;
    public void UsePotion(){if(!potionBusy)StartCoroutine(DrinkPotionRoutine());}
    IEnumerator DrinkPotionRoutine(){
        if(!health||health.IsDown)yield break;
        var g=FindObjectOfType<DIGameManager>();
        if(!g||g.potions<=0||!health||health.health>=health.maxHealth)yield break;
        potionBusy=true;g.potions--;g.Save();
        Transform head=transform.Find("Human head");
        Quaternion original=head?head.localRotation:Quaternion.identity;
        if(head)head.localRotation=Quaternion.Euler(35,0,0);
        yield return new WaitForSeconds(.8f);
        if(head)head.localRotation=original;
        health.Heal(45);
        potionBusy=false;
    }
    public void GivePotionToKayan(){
        if(potionBusy)return;
        var g=FindObjectOfType<DIGameManager>();
        var companion=FindObjectOfType<DIAICompanion>();
        if(!g||g.potions<=0||!companion||!companion.health)return;
        if(Vector3.Distance(transform.position,companion.transform.position)>3f)return;
        if(!companion.IsDown&&companion.health.health>=companion.health.maxHealth)return;
        StartCoroutine(GivePotionRoutine(companion,g));
    }
    IEnumerator GivePotionRoutine(DIAICompanion companion,DIGameManager g){
        potionBusy=true;g.potions--;g.Save();
        yield return new WaitForSeconds(.8f);
        if(companion){
            if(companion.IsDown)yield return StartCoroutine(companion.Revive());
            else companion.health.Heal(45);
        }
        potionBusy=false;
    }
    public float FilterIncomingDamage(float amount){if(IsInvulnerable())return 0;return shield?shield.ReduceDamage(amount):amount;}
    public void OnBossImpact(){if(IsInvulnerable())return;}
    void PlayDeathAnimation(){
        if(deathPlaying)return;
        deathPlaying=true;
        stomping=false;
        finisherBusy=false;
        StopAllCoroutines();
        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine(){
        transform.localScale=normalScale;
        if(cc)cc.enabled=false;

        Transform head=transform.Find("Human head");
        Transform sword=FindCharacterPart("Castiel - Iron Greatsword");

        Quaternion startRotation=transform.rotation;
        Vector3 startPosition=transform.position;
        Vector3 startScale=transform.localScale;
        Quaternion headStart=head?head.localRotation:Quaternion.identity;
        Vector3 swordStart=sword?sword.position:Vector3.zero;
        Quaternion swordRotation=sword?sword.rotation:Quaternion.identity;
        deathSword=sword; deathHead=head;
        deathStartPosition=startPosition; deathStartScale=startScale;
        deathStartRotation=transform.rotation;
        deathHeadRotation=head?head.localRotation:Quaternion.identity;
        deathPoseSaved=true;
        if(sword){deathSwordParent=sword.parent;deathSwordLocalPosition=sword.localPosition;deathSwordLocalRotation=sword.localRotation;deathSwordLocalScale=sword.localScale;}

        if(sword)sword.SetParent(null,true);

        float t=0;
        while(t<1){
            t+=Time.deltaTime/0.8f;
            float a=Mathf.SmoothStep(0,1,Mathf.Clamp01(t));
            transform.localScale=Vector3.Lerp(startScale,Vector3.Scale(startScale,new Vector3(1,.78f,1)),a);
            transform.position=startPosition+Vector3.down*(.25f*a);
            if(head)head.localRotation=Quaternion.Slerp(headStart,Quaternion.Euler(35,0,0),a);
            yield return null;
        }

        t=0;
        Quaternion kneelRotation=transform.rotation;
        Vector3 kneelPosition=transform.position;

        while(t<1){
            t+=Time.deltaTime/.9f;
            float a=Mathf.SmoothStep(0,1,Mathf.Clamp01(t));
            transform.rotation=Quaternion.Slerp(kneelRotation,kneelRotation*Quaternion.Euler(0,0,78),a);
            transform.position=kneelPosition+Vector3.down*(.5f*a);
            if(sword){
                sword.position=Vector3.Lerp(swordStart,swordStart+Vector3.down*.8f,a);
                sword.rotation=Quaternion.Slerp(swordRotation,Quaternion.Euler(90,0,35),a);
            }
            yield return null;
        }
        t=0; Quaternion fallRotation=transform.rotation; Vector3 fallPosition=transform.position; Vector3 swordKneelPosition=sword?sword.position:Vector3.zero; Quaternion swordKneelRotation=sword?sword.rotation:Quaternion.identity; while(t<1){ t+=Time.deltaTime/.45f; float a=Mathf.SmoothStep(0,1,Mathf.Clamp01(t)); transform.rotation=Quaternion.Slerp(fallRotation,fallRotation*Quaternion.Euler(0,0,12),a); transform.position=fallPosition+Vector3.down*(.18f*a); if(sword){ sword.position=Vector3.Lerp(swordKneelPosition,swordKneelPosition+Vector3.down*.35f,a); sword.rotation=Quaternion.Slerp(swordKneelRotation,Quaternion.Euler(90,0,75),a); } yield return null; }
    }
    public void ResetAfterRespawn(){
        DIMobileInput.ResetAll();
        potionBusy=false;
        swordSwinging=false;
        finisherBusy=false;
        finisherTarget=null;
        stomping=false;
        attackCooldown=0f;
        stompTimer=0f;
        dodgeTimer=0f;
        comboTimer=0f;
        comboStep=0;
        finisherTimer=0f;
        finisherScanTimer=0f;
        lastMove=Vector3.zero;
        if(shield){shield.MobileToggle=false;}
        if(sword)sword.localRotation=swordRestRotation;
        StopAllCoroutines();
        if(cc)cc.enabled=false;
        if(deathPoseSaved){
            transform.localScale=deathStartScale;
            transform.rotation=deathStartRotation;
            if(deathHead)deathHead.localRotation=deathHeadRotation;
            if(deathSword){
                deathSword.SetParent(deathSwordParent?deathSwordParent:transform,false);
                deathSword.localPosition=deathSwordLocalPosition;
                deathSword.localRotation=deathSwordLocalRotation;
                deathSword.localScale=deathSwordLocalScale;
            }
        }
        if(health)health.health=health.maxHealth;
        deathPlaying=false;
        deathPoseSaved=false;
        dodging=false;
        invulnerableTimer=0;
        if(cc)cc.enabled=true;
    }
}
