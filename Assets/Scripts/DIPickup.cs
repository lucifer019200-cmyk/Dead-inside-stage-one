using UnityEngine;
public class DIPickup : MonoBehaviour {
    public enum Kind { Gold, Potion, Material }
    public Kind kind=Kind.Gold; public int amount=10;
    void OnTriggerEnter(Collider other){
        if(amount<=0)return;
        if(!other.GetComponent<DIPlayer>())return;
        var gm=FindObjectOfType<DIGameManager>(); if(!gm)return;
        if(kind==Kind.Gold)gm.gold+=amount;
        if(kind==Kind.Potion)gm.potions+=amount;
        if(kind==Kind.Material)gm.materials+=amount;
        gm.Save(); DISoundManager.Play(DISoundManager.Sound.Pickup); Destroy(gameObject);
    }
}
