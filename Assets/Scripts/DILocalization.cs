using UnityEngine;

public class DILocalization : MonoBehaviour {
    public enum Language { English, Arabic, French }
    public static Language Current=Language.English;

    public static string Text(string english,string arabic) {
        return Current==Language.Arabic?DIArabicText.Shape(arabic):english;
    }

    public static string Objective(string value) {
        if(Current!=Language.Arabic)return value;
        switch(value) {
            case "Explore the abandoned village": return "استكشف القرية المهجورة.";
            case "Explore the abandoned village and search for the forest road.": return "استكشف القرية المهجورة وابحث عن طريق الغابة.";
            case "Cross the dark forest and reach the ancient ruins.": return "اعبر الغابة المظلمة للوصول إلى الآثار القديمة.";
            case "Search the ancient ruins. The Fallen Knight guards the northern path.": return "فتّش الآثار القديمة. الفارس الساقط يحرس الطريق الشمالي.";
            case "Enter the Abyss Castle and defeat the Abyss Lord.": return "ادخل قلعة الهاوية واهزم سيد الهاوية.";
            case "Checkpoint secured. Castiel and Kayan have recovered.": return "تم تأمين نقطة الحفظ واستعاد كاستيال وكايان عافيتهما.";
            case "Resumed at the last secured checkpoint.": return "عدت إلى آخر نقطة حفظ آمنة.";
            case "The first guardian has fallen. Find the second.": return "سقط الحارس الأول. اعثر على الحارس الثاني.";
            case "Return to the ruined shrine to finish Stage One.": return "عد إلى المزار المهدّم لإنهاء المرحلة الأولى.";
            case "Stage One complete. The village is silent.": return "اكتملت المرحلة الأولى. عاد الصمت إلى القرية.";
            case "Regroup and continue the hunt.": return "استعدّ وتابع المطاردة.";
            case "YOU DIED": return "لقد سقطت";
            default: return value;
        }
    }

    public static string BossName(string value) {
        if(Current==Language.Arabic) {
            if(value.IndexOf("Fallen",System.StringComparison.OrdinalIgnoreCase)>=0)return DIArabicText.Shape("الفارس الساقط");
            if(value.IndexOf("Abyss",System.StringComparison.OrdinalIgnoreCase)>=0)return DIArabicText.Shape("سيد الهاوية");
        }
        int suffix=value.IndexOf("#");return (suffix>=0?value.Substring(0,suffix):value).Replace("Boss - ","").Trim();
    }

    public static string LockedSkill(){switch(Current){case Language.Arabic:return DIArabicText.Shape("هذه المهارة لم تُفتح بعد.");case Language.French:return "Cette compétence n'est pas encore débloquée.";default:return "This skill is not unlocked yet.";}}
    public static string Shield(){switch(Current){case Language.Arabic:return DIArabicText.Shape("درع");case Language.French:return "BOUCLIER";default:return "SHIELD";}}
}
