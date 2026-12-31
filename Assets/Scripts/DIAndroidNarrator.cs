using UnityEngine;

public class DIAndroidNarrator : MonoBehaviour
{
    public bool IsReady { get; private set; }
    public bool InitializationFailed { get; private set; }
#if UNITY_ANDROID && !UNITY_EDITOR
    AndroidJavaObject textToSpeech;
    bool ready;
    const float NarratorPitch = 0.90f;
    const float NarratorSpeechRate = 0.95f;
    string pendingText;
    string pendingLanguage = "en";

    sealed class InitListener : AndroidJavaProxy
    {
        readonly DIAndroidNarrator owner;
        public InitListener(DIAndroidNarrator owner) : base("android.speech.tts.TextToSpeech$OnInitListener")
        {
            this.owner = owner;
        }
        public void onInit(int status)
        {
            owner.OnInitialized(status);
        }
    }
#endif

    void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        IsReady=false;
        InitializationFailed=false;
        try
        {
            var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            textToSpeech = new AndroidJavaObject("android.speech.tts.TextToSpeech", activity, new InitListener(this));
        }
        catch (System.Exception)
        {
            textToSpeech = null;
            InitializationFailed=true;
        }
#else
        IsReady=true;
#endif
    }

    public void Speak(string text, bool arabic)
    {
        if (string.IsNullOrEmpty(text)) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        pendingText = text;
        pendingLanguage = arabic ? "ar" : "en";
        if (ready) SpeakPending();
#endif
    }

    public void Stop()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (textToSpeech != null) textToSpeech.Call("stop");
        pendingText = null;
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    void OnInitialized(int status)
    {
        ready = status == 0;
        IsReady=ready;
        InitializationFailed=!ready;
        if (ready) SpeakPending();
    }

    void SpeakPending()
    {
        if (!ready || textToSpeech == null || string.IsNullOrEmpty(pendingText)) return;
        try
        {
            var localeClass = new AndroidJavaClass("java.util.Locale");
            var locale = localeClass.CallStatic<AndroidJavaObject>("forLanguageTag", pendingLanguage);
            int languageResult = textToSpeech.Call<int>("setLanguage", locale);
            if (languageResult >= 0)
            {
                // A lower pitch and measured pace give the system narrator a darker,
                // more deliberate delivery without requiring a heavy audio package.
                textToSpeech.Call<int>("setPitch", NarratorPitch);
                textToSpeech.Call<int>("setSpeechRate", NarratorSpeechRate);
                textToSpeech.Call<int>("speak", pendingText, 0, (AndroidJavaObject)null, "DEAD_INSIDE_INTRO");
            }
        }
        catch (System.Exception)
        {
            // Text narration is optional; the written intro remains available.
        }
    }
#endif

    void OnDestroy()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        ready = false;
        IsReady=false;
        pendingText = null;
        if (textToSpeech != null)
        {
            try { textToSpeech.Call("stop"); } catch (System.Exception) { }
            try { textToSpeech.Call("shutdown"); } catch (System.Exception) { }
            try { textToSpeech.Dispose(); } catch (System.Exception) { }
            textToSpeech = null;
        }
#endif
    }
}
