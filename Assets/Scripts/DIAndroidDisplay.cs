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
        Application.targetFrameRate = 30;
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
