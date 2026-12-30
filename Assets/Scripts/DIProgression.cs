using UnityEngine;

[System.Serializable]
public class DIProgressionSave {
    public int souls, hpLevel, physicalLevel, magicalLevel, swordLevel, groundSkillLevel, checkpoint;
    public float maxHP=150f, physicalAttack=27f, magicalAttack=35f;
}

public class DIProgression : MonoBehaviour {
    public static DIProgression I;
    public int souls, hpLevel, physicalLevel, magicalLevel, swordLevel, groundSkillLevel;
    public const int MaxSwordLevel=6, MaxGroundLevel=5;
    public bool[] futureSkillsUnlocked=new bool[3];
    void Awake(){I=this;Load();}
    void Start(){var p=FindObjectOfType<DIPlayer>();if(p){p.attackDamage+=physicalLevel*3+swordLevel*3;p.groundDamageBonus=groundSkillLevel*5;p.maxEnergy+=magicalLevel*5;p.energy=p.maxEnergy;}var hero=FindObjectOfType<DIPlayer>();if(hero&&hero.health){hero.health.maxHealth+=hpLevel*15;hero.health.health=hero.health.maxHealth;}}
    public void AwardSouls(int amount){souls+=Mathf.Max(0,amount);Save();}
    public int Cost(int level){return 60+level*55;}
    public bool Upgrade(string stat){int level=0;switch(stat){case "HP":level=hpLevel;break;case "Physical":level=physicalLevel;break;case "Magic":level=magicalLevel;break;case "Ground":level=groundSkillLevel;break;case "Sword":level=swordLevel;break;default:return false;}
        int max=stat=="Ground"?MaxGroundLevel:stat=="Sword"?MaxSwordLevel:10;if(level>=max)return false;int cost=Cost(level);if(souls<cost)return false;souls-=cost;
        switch(stat){case "HP":hpLevel++;var hero=FindObjectOfType<DIPlayer>();if(hero&&hero.health){hero.health.maxHealth+=15;hero.health.Heal(15);}break;case "Physical":physicalLevel++;var p=FindObjectOfType<DIPlayer>();if(p)p.attackDamage+=3;break;case "Magic":magicalLevel++;var mp=FindObjectOfType<DIPlayer>();if(mp){mp.maxEnergy+=5;mp.energy=mp.maxEnergy;}break;case "Ground":groundSkillLevel++;var gp=FindObjectOfType<DIPlayer>();if(gp)gp.groundDamageBonus+=5;break;case "Sword":swordLevel++;var sp=FindObjectOfType<DIPlayer>();if(sp)sp.attackDamage+=3;break;}
        Save();return true;
    }
    public void Save(){PlayerPrefs.SetInt("DI_Souls",souls);PlayerPrefs.SetInt("DI_HPLevel",hpLevel);PlayerPrefs.SetInt("DI_PhysicalLevel",physicalLevel);PlayerPrefs.SetInt("DI_MagicLevel",magicalLevel);PlayerPrefs.SetInt("DI_SwordLevel",swordLevel);PlayerPrefs.SetInt("DI_GroundLevel",groundSkillLevel);PlayerPrefs.Save();}
    public void Load(){souls=Mathf.Max(0,PlayerPrefs.GetInt("DI_Souls",0));hpLevel=Mathf.Clamp(PlayerPrefs.GetInt("DI_HPLevel",0),0,10);physicalLevel=Mathf.Clamp(PlayerPrefs.GetInt("DI_PhysicalLevel",0),0,10);magicalLevel=Mathf.Clamp(PlayerPrefs.GetInt("DI_MagicLevel",0),0,10);swordLevel=Mathf.Clamp(PlayerPrefs.GetInt("DI_SwordLevel",0),0,MaxSwordLevel);groundSkillLevel=Mathf.Clamp(PlayerPrefs.GetInt("DI_GroundLevel",0),0,MaxGroundLevel);}
}
