using UnityEngine;

public class LootPickup : MonoBehaviour
{
    DeadInsideGame game;
    int gold, weaponMaterials, skillMaterials;
    float spin;

    public void Init(DeadInsideGame owner,int goldAmount,int weaponAmount,int skillAmount)
    {
        game=owner;
        gold=goldAmount;
        weaponMaterials=weaponAmount;
        skillMaterials=skillAmount;
        CreateToken("Gold",new Color(1f,.68f,.08f),new Vector3(-.25f,0,0));
        if(weaponAmount>0)CreateToken("WeaponMaterial",new Color(.85f,.12f,.1f),new Vector3(.2f,0,0));
        if(skillAmount>0)CreateToken("SkillMaterial",new Color(.15f,.7f,1f),new Vector3(.3f,.25f,0));
    }

    void CreateToken(string tokenName,Color tint,Vector3 offset)
    {
        var token=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        token.name=tokenName;
        token.transform.SetParent(transform,false);
        token.transform.localPosition=offset;
        token.transform.localScale=Vector3.one*.28f;
        token.GetComponent<Renderer>().material.color=tint;
        token.GetComponent<Collider>().enabled=false;
    }

    void Update()
    {
        if(!game)return;
        spin+=Time.deltaTime*90f;
        transform.rotation=Quaternion.Euler(0,spin,0);
        transform.position+=Vector3.up*Mathf.Sin(Time.time*2f)*Time.deltaTime*.12f;
        var player=game.Player;
        if(player&&Vector3.Distance(player.position,transform.position)<1.8f)
        {
            game.CollectLoot(gold,weaponMaterials,skillMaterials);
            Destroy(gameObject);
        }
    }
}
