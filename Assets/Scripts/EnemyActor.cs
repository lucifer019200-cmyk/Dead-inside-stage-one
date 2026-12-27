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
    bool guardBroken, introPlayed, defeated;

    public bool GuardBroken { get { return guardBroken; } }
    public float GuardRatio { get { return Mathf.Clamp01(guard/(Boss?180f:100f)); } }

    public void Init(string name, float hp, bool boss)
    {
        displayName=name;MaxHealth=hp;health=hp;guard=boss?180:100;Boss=boss;
    }

    void Update()
    {
        if(!Game||!gameObject.activeSelf)return;
        if(health<=0||defeated)return;
        var player=Game.Player;
        if(!player)return;
        float distance=Vector3.Distance(transform.position,player.position);
        if(distance<18)
        {
            var dir=(player.position-transform.position).normalized;
            dir.y=0;
            if(dir.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*5);
            if(displayName.Contains("Archer"))
            {
                if(distance>8&&distance<14)transform.position+=dir*Time.deltaTime*1.6f;
            }
            else if(distance>2.2f&&distance<14)
                transform.position+=dir*Time.deltaTime*(displayName.Contains("Hound")?3.5f:Boss?2.2f:2.8f);
            if(Boss&&distance<12)
            {
                if(!introPlayed)
                {
                    introPlayed=true;
                    Game.BossEntrance(displayName,displayName.Contains("Ashen")
                        ?"Ashen Warden: Kneel, heir of the red blade."
                        :"Veyr: Your brother will fall before dawn.");
                    Game.ShowBoss(displayName,health/MaxHealth,
                        displayName.Contains("Ashen")?"Break your blade upon my guard.":"The cold will silence your oath.");
                }
            }
            float strikeRange=displayName.Contains("Archer")?10f:displayName.Contains("Veyr")?6.5f:2.4f;
            if(distance<strikeRange)
            {
                attackTimer-=Time.deltaTime;
                if(attackTimer<=0)
                {
                    attackTimer=Boss?1.4f:displayName.Contains("Archer")?2.3f:1.8f;
                    var companion=Game.Kayan;
                    if(companion&&!Game.KayanDown&&Vector3.Distance(transform.position,companion.position)<2.8f&&distance>1.5f)
                        Game.TakeKayanDamage(Boss?12:6);
                    else Game.TakeCastielDamage(displayName.Contains("Ashen")?18:Boss?14:displayName.Contains("Archer")?5:7);
                }
            }
            if(displayName.Contains("Veyr")&&distance<8&&attackTimer<.15f)
                transform.position+=dir*Time.deltaTime*2.4f;
        }
    }

    public void TakeDamage(float damage,int attackType)
    {
        if(defeated)return;
        guard-=damage*(attackType==2?1.8f:1f);
        health-=damage*(guardBroken?1.45f:.75f);
        StartCoroutine(HitReaction());
        if(guard<=0&&health>0&&!guardBroken)
        {
            guardBroken=true;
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
        Game.SetFinisher(this,true);
        yield return new WaitForSeconds(4f);
        if(!defeated)
        {
            guardBroken=false;
            guard=Boss?180:100;
            Game.SetFinisher(this,false);
        }
    }

    void Die()
    {
        if(defeated)return;
        defeated=true;
        if(Boss)Game.HideBoss();
        Game.SetFinisher(this,false);
        Game.EnemyKilled(this);
        StartCoroutine(DeathEffect());
    }

    public void Finish()
    {
        if(defeated)return;
        health=0;
        Die();
    }

    IEnumerator DeathEffect()
    {
        float t=0;
        while(t<.7f){t+=Time.deltaTime;transform.Rotate(0,0,220*Time.deltaTime);yield return null;}
        gameObject.SetActive(false);
    }
}
