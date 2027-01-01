using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class DIAtmosphere : MonoBehaviour
{
    [Header("Low-end cinematic atmosphere")]
    public Color ambientColor = new Color(.105f, .12f, .17f);
    public Color fogColor = new Color(.045f, .055f, .085f);
    public float fogDensity = .0065f;
    public float moonIntensity = .82f;

    readonly List<Material> generatedMaterials = new List<Material>();
    Material previousSkybox;
    Material generatedSkybox;
    Light moonLight;
    Light previousSun;
    AmbientMode previousAmbientMode;
    Color previousAmbientLight;
    float previousAmbientIntensity;
    bool previousFog;
    Color previousFogColor;
    FogMode previousFogMode;
    float previousFogDensity;
    Color previousMoonColor;
    float previousMoonIntensity;
    LightShadows previousMoonShadows;
    float previousMoonShadowStrength, previousMoonShadowBias, previousMoonShadowNormalBias;
    bool atmosphereSettingsCaptured;\n    float previousShadowDistance;\n    int previousShadowCascades;

    void Start()
    {
        previousAmbientMode = RenderSettings.ambientMode;
        previousAmbientLight = RenderSettings.ambientLight;
        previousAmbientIntensity = RenderSettings.ambientIntensity;
        previousFog = RenderSettings.fog;
        previousFogColor = RenderSettings.fogColor;
        previousFogMode = RenderSettings.fogMode;
        previousFogDensity = RenderSettings.fogDensity;
        previousSun = RenderSettings.sun;
        atmosphereSettingsCaptured = true;

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = fogDensity;\n\n        // Keep the moonlit silhouettes readable without paying for long-range\n        // shadow maps on entry-level phones. The High preset gets a longer range.\n        int qualityLevel = QualitySettings.GetQualityLevel();\n        QualitySettings.shadowDistance = qualityLevel <= 0 ? 0f : qualityLevel == 1 ? 35f : 55f;\n        QualitySettings.shadowCascades = qualityLevel >= 2 ? 2 : 1;

        // Keep ownership explicit so generated render resources can be released on scene unload.
        previousSkybox = RenderSettings.skybox;
        if (RenderSettings.skybox == null || RenderSettings.skybox.shader == null || RenderSettings.skybox.shader.name.Contains("Default"))
        {
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                generatedSkybox = new Material(skyShader);
                generatedSkybox.SetFloat("_SunSize", .015f);
                generatedSkybox.SetFloat("_AtmosphereThickness", .55f);
                generatedSkybox.SetColor("_SkyTint", new Color(.19f, .22f, .31f));
                generatedSkybox.SetColor("_GroundColor", new Color(.055f, .06f, .075f));
                RenderSettings.skybox = generatedSkybox;
            }
        }

        foreach (Light candidate in FindObjectsOfType<Light>())
        {
            if (candidate.type == LightType.Directional) { moonLight = candidate; break; }
        }
        if (moonLight)
        {
            previousMoonColor = moonLight.color;
            previousMoonIntensity = moonLight.intensity;
            previousMoonShadows = moonLight.shadows;
            previousMoonShadowStrength = moonLight.shadowStrength;
            previousMoonShadowBias = moonLight.shadowBias;
            previousMoonShadowNormalBias = moonLight.shadowNormalBias;
            moonLight.intensity = moonIntensity;
            moonLight.color = new Color(.58f, .66f, .88f);
            moonLight.shadows = QualitySettings.GetQualityLevel() == 0 ? LightShadows.None : LightShadows.Soft;
            moonLight.shadowStrength = .72f;
            moonLight.shadowBias = .055f;
            moonLight.shadowNormalBias = .35f;
            RenderSettings.sun = moonLight;
        }

        // Small, baked-looking warm light pools; only a few real point lights are used for mobile performance.
        Vector3[] torchPositions = {
            new Vector3(-35, 2.4f, -35), new Vector3(35, 2.4f, -24),
            new Vector3(-38, 2.4f, 22), new Vector3(38, 2.4f, 34),
            new Vector3(0, 2.4f, -39), new Vector3(112, 2.4f, 0),
            new Vector3(0, 2.4f, 112), new Vector3(122, 2.4f, 122)
        };
        int torchCount = QualitySettings.GetQualityLevel() == 0 ? 4 : torchPositions.Length;
        for (int i = 0; i < torchCount; i++) CreateEmber(torchPositions[i], i);
    }

    void CreateEmber(Vector3 position, int index)
    {
        // Timber wall-post and iron basket make the light source read as a world prop.
        var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "Torch Timber Post " + index;
        post.transform.position = position + Vector3.down * 1.05f;
        post.transform.localScale = new Vector3(.075f, 1.05f, .075f);
        var postCollider = post.GetComponent<Collider>();
        if (postCollider) Destroy(postCollider);
        var timberShader = Shader.Find("Standard");
        if (timberShader != null) {
            var timber = new Material(timberShader);
            timber.color = new Color(.105f,.062f,.038f);
            if (timber.HasProperty("_Glossiness")) timber.SetFloat("_Glossiness",.18f);
            post.GetComponent<Renderer>().sharedMaterial = timber;
            generatedMaterials.Add(timber);
        }

        var bracket = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bracket.name = "Torch Iron Bracket " + index;
        bracket.transform.position = position + new Vector3(0,-.18f,-.17f);
        bracket.transform.localScale = new Vector3(.12f,.10f,.48f);
        var bracketCollider = bracket.GetComponent<Collider>();
        if (bracketCollider) Destroy(bracketCollider);
        if (timberShader != null) {
            var iron = new Material(timberShader);
            iron.color = new Color(.12f,.13f,.15f);
            if (iron.HasProperty("_Metallic")) iron.SetFloat("_Metallic",.72f);
            bracket.GetComponent<Renderer>().sharedMaterial = iron;
            generatedMaterials.Add(iron);
        }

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
        generatedMaterials.Add(material);

        // A narrow second emissive mesh gives the ember a readable flame silhouette
        // without particles, transparency overdraw, or additional real-time lights.
        var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flame.name = "Torch Flame Tip " + index;
        flame.transform.SetParent(ember.transform, false);
        flame.transform.localPosition = new Vector3(0f, .92f, 0f);
        flame.transform.localRotation = Quaternion.Euler(0f, 0f, (index % 2 == 0) ? -8f : 8f);
        flame.transform.localScale = new Vector3(.62f, 1.55f, .62f);
        var flameCollider = flame.GetComponent<Collider>();
        if (flameCollider) Destroy(flameCollider);
        var flameRenderer = flame.GetComponent<Renderer>();
        var flameMaterial = new Material(standardShader);
        flameMaterial.color = new Color(1f, .48f, .08f);
        flameMaterial.EnableKeyword("_EMISSION");
        flameMaterial.SetColor("_EmissionColor", new Color(1f, .22f, .025f) * 1.25f);
        flameRenderer.sharedMaterial = flameMaterial;
        generatedMaterials.Add(flameMaterial);

        var light = ember.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 7.5f;
        light.intensity = .48f;
        light.color = new Color(1f, .31f, .12f);
        light.shadows = LightShadows.None;
        ember.AddComponent<DIFlicker>();
    }

    void OnDestroy()
    {
        if (generatedSkybox && RenderSettings.skybox == generatedSkybox)
            RenderSettings.skybox = previousSkybox;
        if (generatedSkybox) Destroy(generatedSkybox);
        if (atmosphereSettingsCaptured)
        {
            RenderSettings.ambientMode = previousAmbientMode;
            RenderSettings.ambientLight = previousAmbientLight;
            RenderSettings.ambientIntensity = previousAmbientIntensity;
            RenderSettings.fog = previousFog;
            RenderSettings.fogColor = previousFogColor;
            RenderSettings.fogMode = previousFogMode;
            RenderSettings.fogDensity = previousFogDensity;
            RenderSettings.sun = previousSun;\n            QualitySettings.shadowDistance = previousShadowDistance;\n            QualitySettings.shadowCascades = previousShadowCascades;
        }
        if (moonLight)
        {
            moonLight.color = previousMoonColor;
            moonLight.intensity = previousMoonIntensity;
            moonLight.shadows = previousMoonShadows;
            moonLight.shadowStrength = previousMoonShadowStrength;
            moonLight.shadowBias = previousMoonShadowBias;
            moonLight.shadowNormalBias = previousMoonShadowNormalBias;
        }
        foreach (Material material in generatedMaterials)
            if (material) Destroy(material);
        generatedMaterials.Clear();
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
