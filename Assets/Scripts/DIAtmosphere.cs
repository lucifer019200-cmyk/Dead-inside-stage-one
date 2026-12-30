using UnityEngine;
using UnityEngine.Rendering;

public class DIAtmosphere : MonoBehaviour
{
    [Header("Low-end cinematic atmosphere")]
    public Color ambientColor = new Color(.105f, .12f, .17f);
    public Color fogColor = new Color(.045f, .055f, .085f);
    public float fogDensity = .009f;
    public float moonIntensity = .82f;

    void Start()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = fogDensity;

        // A procedural skybox gives the scene a night-sky gradient without a large texture.
        if (RenderSettings.skybox == null || RenderSettings.skybox.shader == null || RenderSettings.skybox.shader.name.Contains("Default"))
        {
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                var sky = new Material(skyShader);
                sky.SetFloat("_SunSize", .015f);
                sky.SetFloat("_AtmosphereThickness", .55f);
                sky.SetColor("_SkyTint", new Color(.19f, .22f, .31f));
                sky.SetColor("_GroundColor", new Color(.055f, .06f, .075f));
                RenderSettings.skybox = sky;
            }
        }

        Light moon = null;
        foreach (Light candidate in FindObjectsOfType<Light>())
        {
            if (candidate.type == LightType.Directional) { moon = candidate; break; }
        }
        if (moon)
        {
            moon.intensity = moonIntensity;
            moon.color = new Color(.58f, .66f, .88f);
            moon.shadows = QualitySettings.GetQualityLevel() == 0 ? LightShadows.None : LightShadows.Soft;
            moon.shadowStrength = .72f;
            moon.shadowBias = .055f;
            moon.shadowNormalBias = .35f;
            RenderSettings.sun = moon;
        }

        // Small, baked-looking warm light pools; only a few real point lights are used for mobile performance.
        Vector3[] torchPositions = {
            new Vector3(-35, 2.4f, -35), new Vector3(35, 2.4f, -24),
            new Vector3(-38, 2.4f, 22), new Vector3(38, 2.4f, 34),
            new Vector3(0, 2.4f, -39), new Vector3(112, 2.4f, 0),
            new Vector3(0, 2.4f, 112), new Vector3(122, 2.4f, 122)
        };
        int torchCount=QualitySettings.GetQualityLevel()==0?4:torchPositions.Length;
        for (int i = 0; i < torchCount; i++) CreateEmber(torchPositions[i], i);
    }

    void CreateEmber(Vector3 position, int index)
    {
        var ember = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ember.name = "Warm Ember Torch " + index;
        ember.transform.position = position;
        ember.transform.localScale = Vector3.one * .16f;
        var collider = ember.GetComponent<Collider>();
        if (collider) Destroy(collider);

        var renderer = ember.GetComponent<Renderer>();
        Shader standardShader = Shader.Find("Standard");
        if (standardShader == null) standardShader = Shader.Find("Universal Render Pipeline/Lit");
        if (standardShader == null) return;
        var material = new Material(standardShader);
        material.color = new Color(1f, .24f, .045f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(1f, .11f, .018f) * 1.7f);
        renderer.sharedMaterial = material;

        var light = ember.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 7.5f;
        light.intensity = .48f;
        light.color = new Color(1f, .31f, .12f);
        light.shadows = LightShadows.None;
        ember.AddComponent<DIFlicker>();
    }
}

public class DIFlicker : MonoBehaviour
{
    Light lamp;
    float seed;

    void Start()
    {
        lamp = GetComponent<Light>();
        seed = Random.value * 20f;
    }

    void Update()
    {
        if (lamp)
            lamp.intensity = .38f + Mathf.PerlinNoise(seed, Time.time * 2.7f) * .22f;
    }
}
