using UnityEngine;
public class DILocalization : MonoBehaviour {
    public enum Language { English, Arabic, French }
    public static Language Current=Language.English;
    public static string LockedSkill(){switch(Current){case Language.Arabic:return "هذه المهارة لم تُفتح بعد.";case Language.French:return "Cette compétence n'est pas encore débloquée.";default:return "This skill is not unlocked yet.";}}
    public static string Shield(){switch(Current){case Language.Arabic:return "درع";case Language.French:return "BOUCLIER";default:return "SHIELD";}}
}
