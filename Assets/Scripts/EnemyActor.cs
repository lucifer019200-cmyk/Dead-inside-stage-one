using UnityEngine;
using System.Collections;

public class EnemyActor : MonoBehaviour
{
    public DeadInsideGame Game;
    public bool Boss;
    public float MaxHealth;
    float health, guard;
    float attackTimer;
    string displayName;

    public void Init(string name, float hp, bool boss)
    {
        displayName=name;MaxHealth=hp;health=hp;guard=boss?180:100;Boss=boss;
    }

    void Update()
    {
        if(!Game||!gameObject.activeSelf)return;
        if(health<=0)return;
        var player=GameObject.Find("CASTIEL")?.transform;
        if(!player)return;
        float distance=Vector3.Distance(transform.position,player.position);
        if(distance<18)
        {
            var dir=(player.position-transform.position).normalized;
            dir.y=0;
            if(dir.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*5);
            if(distance>2.2f&&distance<14)transform.position+=dir*Time.deltaTime*(Boss?2.2f:2.8f);
            if(Boss&&distance<10)Game.ShowBoss(displayName,health/MaxHealth,
                displayName.Contains("Ashen")?"Ashen Warden: Kneel, heir of the red blade.":"Veyr: Your brother will fall before dawn.");
            if(distance<2.4f)
            {
                attackTimer-=Time.deltaTime;
                if(attackTimer<=0){attackTimer=Boss?1.4f:1.8f;Game.TakeCastielDamage(Boss?14:7);}
            }
        }
    }

    public void TakeDamage(float damage,int attackType)
    {
        guard-=damage*(attackType==2?1.8f:1f);
        health-=damage*(guard<0?1.45f:.75f);
        StartCoroutine(HitReaction());
        if(guard<=0&&health>0)
        {
            guard=Boss?180:100;
            StartCoroutine(BreakGuard());
        }
        if(Boss)Game.ShowBossHp(health/MaxHealth);
        if(health<=0)Die();
    }

    IEnumerator HitReaction()
    {
        var original=transform.position;
        transform.position+=transform.forward*-0.15f;
        yield return new WaitForSeconds(.08f);
        transform.position=original;
    }

    IEnumerator BreakGuard()
    {
        Game.ShowNotice("ARMOR BROKEN — FINISHER READY");
        var finisher=GameObject.Find("FINISHER");
        if(finisher)finisher.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        if(finisher)finisher.SetActive(false);
    }

    void Die()
    {
        if(Boss)Game.HideBoss();
        Game.EnemyKilled(this);
        StartCoroutine(DeathEffect());
    }

    IEnumerator DeathEffect()
    {
        float t=0;
        while(t<.7f){t+=Time.deltaTime;transform.Rotate(0,0,220*Time.deltaTime);yield return null;}
        gameObject.SetActive(false);
    }
}
