using UnityEngine;

public sealed class DIAndroidDisplay : MonoBehaviour
{
    void Awake()
    {
        ApplyFullscreen();
        ApplyMobilePerformanceDefaults();
    }

    void Start()
    {
        ApplyFullscreen();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            ApplyFullscreen();
    }

    static void ApplyMobilePerformanceDefaults()
    {
        // Stable defaults for entry-level Android devices; the in-game quality menu
        // remains responsible for switching visual quality presets.
        QualitySettings.vSyncCount = 0;
        // Re-apply the selected preset when StageOne loads. The menu scene is
        // destroyed during scene activation, so its frame-rate setting must be
        // restored here instead of silently forcing every device back to 30 FPS.
        int quality = Mathf.Clamp(PlayerPrefs.GetInt("DI_Quality", 0), 0, 2);
        Application.targetFrameRate = quality == 0 ? 30 : quality == 1 ? 45 : 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    static void ApplyFullscreen()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.fullScreen = true;
#else
        Screen.fullScreen = true;
#endif
    }
}
