using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class DIAICompanion : MonoBehaviour
{
    public Transform player;
    public DIHealth health;
    public Transform sword;
    Transform swordParent;

    public float followSpeed = 4.1f;
    public float attackDamage = 12f;
    public float attackInterval = 1.35f;
    public float reviveHealth = 45f;

    public bool IsDown { get; private set; }
    public bool IsBusy { get; private set; }
    public bool IsAttacking => swordSwinging;

    float hitTimer;
    Vector3 downPosition;
    Quaternion standingRotation;
    Vector3 standingScale;
    Vector3 swordLocalPosition;
    Quaternion swordLocalRotation;
    Vector3 swordLocalScale;
    DIHealth castielHealth;
    CharacterController controller;
    float verticalVelocity=-1.5f;
    string deathLine="";
    float deathLineTimer;
    int lastDeathLine=-1;
    bool swordSwinging;
    List<DIEnemy> cachedEnemies;
    GUIStyle deathLineStyle;
    int deathLineStyleWidth=-1;

    Transform FindSwordPart(Transform root)
    {
        if (!root) return null;
        if (root.name == "Kayan - Fallen Sword") return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindSwordPart(root.GetChild(i));
            if (found) return found;
        }
        return null;
    }

    void Start()
    {
        if (!player)
        {
            var p = FindObjectOfType<DIPlayer>();
            if (p) player = p.transform;
        }

        health = GetComponent<DIHealth>();
        cachedEnemies=DIEnemy.ActiveEnemies;
        controller = GetComponent<CharacterController>();
        var castiel = FindObjectOfType<DIPlayer>();
        if(castiel){castielHealth=castiel.GetComponent<DIHealth>();if(castielHealth)castielHealth.OnDeath+=CastielDown;}
        if (!sword)
            sword = FindSwordPart(transform);



        standingRotation = transform.rotation;
        standingScale = transform.localScale;

        if (sword)
        {
            swordParent = sword.parent;
            swordLocalPosition = sword.localPosition;
            swordLocalRotation = sword.localRotation;
            swordLocalScale = sword.localScale;
        }

        if (health) health.OnDeath += GoDown;
    }

    void Update()
    {
        if(deathLineTimer>0)deathLineTimer-=Time.deltaTime;
        if (!player || !health || IsDown || IsBusy)
            return;

        Vector3 goal = player.position +
            player.TransformDirection(new Vector3(-1.6f, 0, -1.5f));

        DIEnemy nearest = null;
        float best = 5.5f;

        foreach (var enemy in cachedEnemies)
        {
            if (!enemy || enemy.health <= 0) continue;

            float distance = Vector3.Distance(
                transform.position, enemy.transform.position);

            if (distance < best)
            {
                best = distance;
                nearest = enemy;
            }
        }

        if (nearest)
        {
            Vector3 away = transform.position - nearest.transform.position;
            away.y = 0;

            Vector3 side = Vector3.Cross(Vector3.up, away.normalized);
            Vector3 combatPosition = nearest.transform.position +
                away.normalized * 2.1f + side * 1.1f;

            MoveCompanionTowards(combatPosition);

            Vector3 look = nearest.transform.position - transform.position;
            look.y = 0;

            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(look),
                    8f * Time.deltaTime
                );

            hitTimer -= Time.deltaTime;

            if (hitTimer <= 0 &&
                Vector3.Distance(transform.position, nearest.transform.position) < 3.2f)
            {
                nearest.TakeDamage(attackDamage);
                if(sword && !swordSwinging) StartCoroutine(SwordAttackRoutine());
                hitTimer = attackInterval;
            }
        }
        else
        {
            float distance = Vector3.Distance(transform.position, goal);

            if (distance > 1.5f)
            {
                MoveCompanionTowards(goal);
            }
        }
    }


    IEnumerator SwordAttackRoutine()
    {
        swordSwinging=true;
        Quaternion rest=swordLocalRotation;
        Quaternion windup=rest*Quaternion.Euler(-18f,-12f,-28f);
        Quaternion slash=rest*Quaternion.Euler(72f,14f,42f);
        float elapsed=0f;
        while(elapsed<.11f)
        {
            elapsed+=Time.deltaTime;
            sword.localRotation=Quaternion.Slerp(rest,windup,Mathf.Clamp01(elapsed/.11f));
            yield return null;
        }
        elapsed=0f;
        while(elapsed<.13f)
        {
            elapsed+=Time.deltaTime;
            sword.localRotation=Quaternion.Slerp(windup,slash,Mathf.Clamp01(elapsed/.13f));
            yield return null;
        }
        elapsed=0f;
        while(elapsed<.12f)
        {
            elapsed+=Time.deltaTime;
            sword.localRotation=Quaternion.Slerp(slash,rest,Mathf.Clamp01(elapsed/.12f));
            yield return null;
        }
        sword.localRotation=rest;
        swordSwinging=false;
    }

    void MoveCompanionTowards(Vector3 destination)
    {
        Vector3 delta=destination-transform.position;
        delta.y=0;
        Vector3 motion=Vector3.ClampMagnitude(delta,followSpeed*Time.deltaTime);
        if(controller && controller.enabled)
        {
            if(controller.isGrounded) verticalVelocity=-1.5f;
            else verticalVelocity-=18f*Time.deltaTime;
            motion.y=verticalVelocity*Time.deltaTime;
            controller.Move(motion);
        }
        else transform.position+=motion;
    }

    void GoDown()
    {
        if (IsDown) return;

        IsDown = true;
        if(controller) controller.enabled=false;
        downPosition = transform.position;

        if (sword)
        {
            sword.SetParent(null, true);
            sword.position = new Vector3(
                transform.position.x + transform.right.x * 0.8f,
                Mathf.Max(0.08f, transform.position.y - 0.85f),
                transform.position.z + transform.right.z * 0.8f
            );
            sword.rotation = Quaternion.Euler(90f, 0f, 35f);
        }

        StartCoroutine(DownAnimation());
    }

    IEnumerator DownAnimation()
    {
        float elapsed = 0;
        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation =
            startRotation * Quaternion.Euler(65, 0, 0);

        while (elapsed < 0.7f)
        {
            elapsed += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                elapsed / 0.7f
            );
            yield return null;
        }

        transform.position = downPosition;
    }

    public IEnumerator Revive()
    {
        if (!IsDown || IsBusy || !health)
            yield break;

        IsBusy = true;

        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.rotation;

        Vector3 swordStartPosition = sword ? sword.position : Vector3.zero;
        Quaternion swordStartRotation = sword ? sword.rotation : Quaternion.identity;

        float elapsed = 0;

        while (elapsed < 0.9f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / 0.9f);

            transform.rotation = Quaternion.Slerp(
                startRotation, standingRotation, t);

            transform.localScale = Vector3.Lerp(
                startScale, standingScale, t);

            if (sword)
            {
                Transform hand = swordParent ? swordParent : transform;
                Vector3 handPosition = hand.TransformPoint(swordLocalPosition);
                Quaternion handRotation = hand.rotation * swordLocalRotation;

                sword.position = Vector3.Lerp(
                    swordStartPosition, handPosition, t);

                sword.rotation = Quaternion.Slerp(
                    swordStartRotation, handRotation, t);
            }

            yield return null;
        }

        if (sword)
        {
            sword.SetParent(swordParent ? swordParent : transform, false);
            sword.localPosition = swordLocalPosition;
            sword.localRotation = swordLocalRotation;
            sword.localScale = swordLocalScale;
        }

        health.Heal(reviveHealth);
        if(controller){verticalVelocity=-1.5f;controller.enabled=true;}
        IsDown = false;
        IsBusy = false;
        hitTimer = 0;
    }

    void CastielDown(){
        int n=Random.Range(0,4);
        while(n==lastDeathLine)n=(n+1)%4;
        lastDeathLine=n;
        string[] ar={"كاستيال! لا تستسلم!","انهض يا كاستيال! ما زال الطريق أمامنا!","لا تتركني وحدي هنا!","كاستيال! أرجوك، اصمد!"};
        string[] en={"Castiel! Dont give up!","Get up, Castiel! Our journey isnt over!","Dont leave me alone here!","Castiel! Please, hold on!"};
        deathLine=DILocalization.Current==DILocalization.Language.Arabic?ar[n]:en[n];
        deathLineTimer=4f;
    }

    void OnGUI(){
        if(deathLineTimer<=0 || string.IsNullOrEmpty(deathLine))return;
        float w=Mathf.Min(650,Screen.width*.84f);
        GUI.Box(new Rect((Screen.width-w)/2,Screen.height-112,w,82),"KAYAN");
        if(deathLineStyle==null||deathLineStyleWidth!=Screen.width){deathLineStyle=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.width/42,13,20),wordWrap=true,alignment=TextAnchor.MiddleCenter};deathLineStyleWidth=Screen.width;}GUI.Label(new Rect((Screen.width-w)/2+16,Screen.height-80,w-32,52),deathLine,deathLineStyle);
    }

    public void ResetAfterRespawn(){
        StopAllCoroutines();
        swordSwinging=false;
        if(controller)controller.enabled=false;
        transform.position=player?player.position+player.right*1.5f:downPosition;
        if(player){Vector3 grounded=transform.position;grounded.y=.58f;transform.position=grounded;}
        transform.rotation=standingRotation;
        transform.localScale=standingScale;
        if(sword){
            sword.SetParent(swordParent ? swordParent : transform,false);
            sword.localPosition=swordLocalPosition;
            sword.localRotation=swordLocalRotation;
            sword.localScale=swordLocalScale;
        }
        if(health)health.health=health.maxHealth;
        if(controller){verticalVelocity=-1.5f;controller.enabled=true;}
        IsDown=false;
        IsBusy=false;
        hitTimer=0;
        deathLine="";
        deathLineTimer=0;
    }

    void OnDestroy(){
        if(health)health.OnDeath-=GoDown;
        if(castielHealth)castielHealth.OnDeath-=CastielDown;
    }
}
