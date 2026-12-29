using UnityEngine;

public class DIAtmosphere : MonoBehaviour {
    void Start(){
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.16f,.18f,.24f);
        RenderSettings.fog=true; RenderSettings.fogColor=new Color(.075f,.085f,.12f); RenderSettings.fogMode=FogMode.Exponential; RenderSettings.fogDensity=.012f;
        var moon=FindObjectOfType<Light>(); if(moon){moon.intensity=.72f;moon.color=new Color(.55f,.62f,.82f);}
        for(int i=0;i<7;i++){
            float a=i*Mathf.PI*2f/7f; Vector3 p=new Vector3(Mathf.Cos(a)*35f,2.2f,Mathf.Sin(a)*35f);
            var flame=GameObject.CreatePrimitive(PrimitiveType.Sphere);flame.name="Village Ember Lantern";flame.transform.position=p;flame.transform.localScale=Vector3.one*.22f;
            var col=flame.GetComponent<Collider>();if(col)Destroy(col);
            var mr=flame.GetComponent<Renderer>();mr.material=new Material(Shader.Find("Standard"));mr.material.color=new Color(1f,.34f,.08f);mr.material.EnableKeyword("_EMISSION");mr.material.SetColor("_EmissionColor",new Color(1f,.18f,.025f)*1.8f);
            var light=flame.AddComponent<Light>();light.type=LightType.Point;light.range=9;light.intensity=0.55f;light.color=new Color(1f,.32f,.12f);
            flame.AddComponent<DIFlicker>();
        }
    }
}

public class DIFlicker : MonoBehaviour {
    Light lamp; float seed;
    void Start(){lamp=GetComponent<Light>();seed=Random.value*20f;}
    void Update(){if(lamp)lamp.intensity=0.45f+Mathf.PerlinNoise(seed,Time.time*3.2f)*0.25f;}
}
