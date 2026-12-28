using UnityEngine;
public class DIShield : MonoBehaviour {
    public bool IsBlocking {get;private set;} public bool MobileToggle; public float damageReduction=.72f; public float energyDrain=13f;
    DIPlayer player; Renderer[] renderers; float pulse;
    void Awake(){player=GetComponent<DIPlayer>();renderers=GetComponentsInChildren<Renderer>();}
    void Update(){if(DIMobileInput.ShieldHeld)MobileToggle=true; bool wants=Input.GetKey(KeyCode.C)||MobileToggle;IsBlocking=wants&&player&&player.energy>0&&!player.IsDodging;if(IsBlocking){player.energy=Mathf.Max(0,player.energy-energyDrain*Time.deltaTime);pulse+=Time.deltaTime*7f;} }
    public float ReduceDamage(float damage){return IsBlocking?damage*(1f-damageReduction):damage;}
}
