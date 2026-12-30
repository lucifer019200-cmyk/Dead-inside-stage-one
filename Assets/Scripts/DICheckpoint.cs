using UnityEngine;
public class DICheckpoint : MonoBehaviour {
    public int index=1;
    bool active;
    Renderer checkpointRenderer;
    Color idleColor=new Color(.12f,.65f,.85f);
    Color activeColor=new Color(.15f,1f,.55f);
    void Start(){
        var gm=FindObjectOfType<DIGameManager>();
        active=gm&&gm.checkpoint>=index;
        checkpointRenderer=GetComponent<Renderer>();
        if(checkpointRenderer)checkpointRenderer.material.color=active?activeColor:idleColor;
    }
    void Update(){
        transform.Rotate(0f,active?52f:34f,0f,Space.World);
        if(checkpointRenderer&&!active){
            float pulse=.82f+Mathf.Sin(Time.time*2.2f+index)*.18f;
            checkpointRenderer.material.color=idleColor*pulse;
        }
    }
    void OnTriggerEnter(Collider other){
        if(!other.GetComponent<DIPlayer>()||active)return;
        active=true;
        var gm=FindObjectOfType<DIGameManager>();
        if(gm)gm.ActivateCheckpoint(index);
        if(checkpointRenderer)checkpointRenderer.material.color=activeColor;
    }
}