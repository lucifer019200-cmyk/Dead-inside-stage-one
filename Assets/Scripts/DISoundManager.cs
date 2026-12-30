using UnityEngine;

[DisallowMultipleComponent]
public sealed class DISoundManager : MonoBehaviour
{
    public enum Sound { SwordSwing, Impact, GroundStomp, Parry, Pickup }
    public static DISoundManager Instance { get; private set; }

    const int SampleRate=22050;
    AudioSource effectsSource;
    AudioSource ambienceSource;
    AudioClip swingClip,impactClip,stompClip,parryClip,pickupClip,ambienceClip;

    void Awake()
    {
        if(Instance && Instance!=this){Destroy(gameObject);return;}
        Instance=this;
        BuildClips();
        effectsSource=gameObject.AddComponent<AudioSource>();
        effectsSource.playOnAwake=false;
        effectsSource.loop=false;
        effectsSource.spatialBlend=0f;
        effectsSource.volume=.72f;

        ambienceSource=gameObject.AddComponent<AudioSource>();
        ambienceSource.clip=ambienceClip;
        ambienceSource.loop=true;
        ambienceSource.playOnAwake=false;
        ambienceSource.spatialBlend=0f;
        ambienceSource.volume=.11f;
        ambienceSource.Play();
    }

    public static void Play(Sound sound,float volume=1f)
    {
        if(!Instance || !Instance.effectsSource)return;
        AudioClip clip=null;
        switch(sound)
        {
            case Sound.SwordSwing:clip=Instance.swingClip;break;
            case Sound.Impact:clip=Instance.impactClip;break;
            case Sound.GroundStomp:clip=Instance.stompClip;break;
            case Sound.Parry:clip=Instance.parryClip;break;
            case Sound.Pickup:clip=Instance.pickupClip;break;
        }
        if(clip)Instance.effectsSource.PlayOneShot(clip,Mathf.Clamp01(volume));
    }

    void BuildClips()
    {
        swingClip=MakeEffect("Original Sword Air Sweep",.24f,(t,d)=>{
            float x=t/d,env=Mathf.Sin(Mathf.PI*x);
            float freq=Mathf.Lerp(1050f,210f,x);
            return (Mathf.Sin(2f*Mathf.PI*freq*t)*.22f+Noise(t)*.20f)*env;
        });
        impactClip=MakeEffect("Original Steel Impact",.19f,(t,d)=>{
            float env=Mathf.Exp(-t*24f);
            return (Mathf.Sin(2f*Mathf.PI*92f*t)*.48f+Noise(t)*.28f)*env;
        });
        stompClip=MakeEffect("Original Heavy Ground Stomp",.42f,(t,d)=>{
            float env=Mathf.Exp(-t*9f);
            float low=Mathf.Sin(2f*Mathf.PI*(48f-18f*t)*t)*.68f;
            return (low+Noise(t)*.32f)*env;
        });
        parryClip=MakeEffect("Original Iron Parry Ring",.34f,(t,d)=>{
            float env=Mathf.Exp(-t*7.5f);
            return (Mathf.Sin(2f*Mathf.PI*1320f*t)*.36f+
                    Mathf.Sin(2f*Mathf.PI*1980f*t)*.16f)*env;
        });
        pickupClip=MakeEffect("Original Relic Pickup",.42f,(t,d)=>{
            float env=Mathf.Clamp01(t*28f)*Mathf.Exp(-t*4f);
            return (Mathf.Sin(2f*Mathf.PI*880f*t)*.20f+
                    Mathf.Sin(2f*Mathf.PI*1320f*t)*.13f)*env;
        });

        int count=SampleRate*8;
        float[] data=new float[count];
        for(int i=0;i<count;i++)
        {
            float t=(float)i/SampleRate;
            float swell=1f+.13f*Mathf.Sin(2f*Mathf.PI*t/8f);
            data[i]=(.45f*Mathf.Sin(2f*Mathf.PI*55f*t)+
                     .22f*Mathf.Sin(2f*Mathf.PI*82.5f*t)+
                     .10f*Mathf.Sin(2f*Mathf.PI*110f*t))*.025f*swell;
        }
        ambienceClip=AudioClip.Create("Original Forgotten Village Drone",count,1,SampleRate,false);
        ambienceClip.SetData(data,0);
    }

    delegate float SampleFunction(float time,float duration);

    AudioClip MakeEffect(string clipName,float duration,SampleFunction sample)
    {
        int count=Mathf.CeilToInt(SampleRate*duration);
        float[] data=new float[count];
        for(int i=0;i<count;i++)
        {
            float t=(float)i/SampleRate;
            data[i]=Mathf.Clamp(sample(t,duration),-1f,1f)*.72f;
        }
        var clip=AudioClip.Create(clipName,count,1,SampleRate,false);
        clip.SetData(data,0);
        return clip;
    }

    static float Noise(float time)
    {
        return Mathf.PerlinNoise(time*1900f,17.3f)*2f-1f;
    }

    void OnDestroy()
    {
        if(Instance==this)Instance=null;
        if(swingClip)Destroy(swingClip);
        if(impactClip)Destroy(impactClip);
        if(stompClip)Destroy(stompClip);
        if(parryClip)Destroy(parryClip);
        if(pickupClip)Destroy(pickupClip);
        if(ambienceClip)Destroy(ambienceClip);
        swingClip=impactClip=stompClip=parryClip=pickupClip=ambienceClip=null;
    }
}
