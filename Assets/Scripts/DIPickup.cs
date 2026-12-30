using UnityEngine;
public class DIPickup : MonoBehaviour {
    public enum Kind { Gold, Potion, Material }
    public Kind kind=Kind.Gold; public int amount=10; public int persistentIndex; Vector3 basePosition; float phase; Renderer itemRenderer; MaterialPropertyBlock itemProperties;
    static readonly int EmissionColorProperty=Shader.PropertyToID("_EmissionColor");
    void Start(){basePosition=transform.position;phase=Random.Range(0f,6.28f);itemRenderer=GetComponent<Renderer>();if(itemRenderer){var mat=itemRenderer.sharedMaterial;if(mat&&mat.HasProperty("_EmissionColor")){mat.EnableKeyword("_EMISSION");itemProperties=new MaterialPropertyBlock();itemRenderer.GetPropertyBlock(itemProperties);itemProperties.SetColor(EmissionColorProperty,mat.color*.32f);itemRenderer.SetPropertyBlock(itemProperties);}}}
    void Update(){transform.Rotate(0f,55f*Time.deltaTime,0f,Space.World);Vector3 p=basePosition;p.y+=Mathf.Sin(Time.time*2f+phase)*.12f;transform.position=p;}
    void OnTriggerEnter(Collider other){
        if(amount<=0)return;
        if(!other.GetComponent<DIPlayer>())return;
        var gm=FindObjectOfType<DIGameManager>(); if(!gm)return;
        if(kind==Kind.Gold)gm.gold+=amount;
        if(kind==Kind.Potion)gm.potions+=amount;
        if(kind==Kind.Material)gm.materials+=amount;
        gm.Save();if(persistentIndex>0){PlayerPrefs.SetInt("DI_PickupDefeated_"+persistentIndex,1);PlayerPrefs.Save();}DISoundManager.Play(DISoundManager.Sound.Pickup);Destroy(gameObject);
    }
}
