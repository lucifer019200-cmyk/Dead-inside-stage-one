using UnityEngine;
public class DICheckpoint : MonoBehaviour {
    public int index=1;
    bool active;
    Renderer checkpointRenderer,ringRenderer;
    Transform ring;
    Mesh ringMesh;
    MaterialPropertyBlock properties;
    static readonly int ColorProperty=Shader.PropertyToID("_Color");
    static readonly int BaseColorProperty=Shader.PropertyToID("_BaseColor");
    void SetColor(Color color){if(properties==null)properties=new MaterialPropertyBlock();if(checkpointRenderer){checkpointRenderer.GetPropertyBlock(properties);properties.SetColor(ColorProperty,color);properties.SetColor(BaseColorProperty,color);checkpointRenderer.SetPropertyBlock(properties);}if(ringRenderer){ringRenderer.GetPropertyBlock(properties);properties.SetColor(ColorProperty,color);properties.SetColor(BaseColorProperty,color);ringRenderer.SetPropertyBlock(properties);}}
    Color idleColor=new Color(.12f,.65f,.85f);
    Color activeColor=new Color(.15f,1f,.55f);
    void Start(){
        var gm=FindObjectOfType<DIGameManager>();
        active=gm&&gm.checkpoint>=index;
        checkpointRenderer=GetComponent<Renderer>();
        BuildEnergyRing();
        SetColor(active?activeColor:idleColor);
    }
    void BuildEnergyRing(){
        var ringObject=new GameObject("Checkpoint Energy Ring");
        ringObject.transform.SetParent(transform,false);
        ringObject.transform.localPosition=new Vector3(0,.72f,0);
        ring=ringObject.transform;
        const int segments=40;
        const float inner=.86f,outer=1.08f;
        Vector3[] vertices=new Vector3[segments*2];
        int[] triangles=new int[segments*6];
        for(int i=0;i<segments;i++){
            float angle=i*Mathf.PI*2f/segments;
            Vector3 direction=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
            vertices[i*2]=direction*inner;
            vertices[i*2+1]=direction*outer;
            int next=(i+1)%segments;
            int t=i*6;
            triangles[t]=i*2;triangles[t+1]=next*2+1;triangles[t+2]=i*2+1;
            triangles[t+3]=i*2;triangles[t+4]=next*2;triangles[t+5]=next*2+1;
        }
        ringMesh=new Mesh();ringMesh.name="Checkpoint Energy Ring Mesh";
        ringMesh.vertices=vertices;ringMesh.triangles=triangles;ringMesh.RecalculateNormals();
        ringObject.AddComponent<MeshFilter>().sharedMesh=ringMesh;
        ringRenderer=ringObject.AddComponent<MeshRenderer>();
        if(checkpointRenderer)ringRenderer.sharedMaterial=checkpointRenderer.sharedMaterial;
    }
    void OnDestroy(){if(ringMesh)Destroy(ringMesh);}
    void Update(){
        transform.Rotate(0f,active?52f:34f,0f,Space.World);
        if(ring)ring.Rotate(0f,active?-48f:-28f,0f,Space.Self);
        if(checkpointRenderer&&!active){
            float pulse=.82f+Mathf.Sin(Time.time*2.2f+index)*.18f;
            SetColor(idleColor*pulse);
        }
    }
    void OnTriggerEnter(Collider other){
        if(!other.GetComponent<DIPlayer>()||active)return;
        active=true;
        var gm=FindObjectOfType<DIGameManager>();
        if(gm)gm.ActivateCheckpoint(index);
        SetColor(activeColor);
    }
}