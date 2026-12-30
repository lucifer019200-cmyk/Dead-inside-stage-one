using UnityEngine;

public sealed class DIAndroidDisplay : MonoBehaviour
{
    void Awake()
    {
        ApplyFullscreen();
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

    static void ApplyFullscreen()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.fullScreen = true;
#else
        Screen.fullScreen = true;
#endif
    }
}
