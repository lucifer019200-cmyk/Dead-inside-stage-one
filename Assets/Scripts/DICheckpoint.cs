using UnityEngine;
public class DICheckpoint : MonoBehaviour {
    public int index=1; bool active;
    void Start(){var gm=FindObjectOfType<DIGameManager>();active=gm&&gm.checkpoint>=index;if(active){var r=GetComponent<Renderer>();if(r)r.material.color=new Color(.15f,1f,.55f);}}
    void OnTriggerEnter(Collider other){if(!other.GetComponent<DIPlayer>()||active)return;active=true;var gm=FindObjectOfType<DIGameManager>();if(gm)gm.ActivateCheckpoint(index);var r=GetComponent<Renderer>();if(r)r.material.color=new Color(.15f,1f,.55f);}
}
