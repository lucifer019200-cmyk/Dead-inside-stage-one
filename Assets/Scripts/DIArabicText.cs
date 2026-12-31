using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Small Arabic presentation-form shaper for Unity IMGUI, which does not
/// perform Arabic contextual shaping or right-to-left layout on its own.
/// Keep source strings in normal Unicode for Android TTS and game logic.
/// </summary>
public static class DIArabicText
{
    struct Forms
    {
        public int isolated, final, initial, medial;
        public Forms(int i, int f, int n, int m = 0)
        { isolated=i; final=f; initial=n; medial=m; }
        public bool JoinsPrevious { get { return final != 0; } }
        public bool JoinsNext { get { return initial != 0; } }
    }

    static readonly Dictionary<char, Forms> Map = new Dictionary<char, Forms>
    {
        {'ء',new Forms(0xFE80,0,0)}, {'آ',new Forms(0xFE81,0xFE82,0)},
        {'أ',new Forms(0xFE83,0xFE84,0)}, {'ؤ',new Forms(0xFE85,0xFE86,0)},
        {'إ',new Forms(0xFE87,0xFE88,0)}, {'ئ',new Forms(0xFE89,0xFE8A,0xFE8B,0xFE8C)},
        {'ا',new Forms(0xFE8D,0xFE8E,0)}, {'ب',new Forms(0xFE8F,0xFE90,0xFE91,0xFE92)},
        {'ة',new Forms(0xFE93,0xFE94,0)}, {'ت',new Forms(0xFE95,0xFE96,0xFE97,0xFE98)},
        {'ث',new Forms(0xFE99,0xFE9A,0xFE9B,0xFE9C)}, {'ج',new Forms(0xFE9D,0xFE9E,0xFE9F,0xFEA0)},
        {'ح',new Forms(0xFEA1,0xFEA2,0xFEA3,0xFEA4)}, {'خ',new Forms(0xFEA5,0xFEA6,0xFEA7,0xFEA8)},
        {'د',new Forms(0xFEA9,0xFEAA,0)}, {'ذ',new Forms(0xFEAB,0xFEAC,0)},
        {'ر',new Forms(0xFEAD,0xFEAE,0)}, {'ز',new Forms(0xFEAF,0xFEB0,0)},
        {'س',new Forms(0xFEB1,0xFEB2,0xFEB3,0xFEB4)}, {'ش',new Forms(0xFEB5,0xFEB6,0xFEB7,0xFEB8)},
        {'ص',new Forms(0xFEB9,0xFEBA,0xFEBB,0xFEBC)}, {'ض',new Forms(0xFEBD,0xFEBE,0xFEBF,0xFEC0)},
        {'ط',new Forms(0xFEC1,0xFEC2,0xFEC3,0xFEC4)}, {'ظ',new Forms(0xFEC5,0xFEC6,0xFEC7,0xFEC8)},
        {'ع',new Forms(0xFEC9,0xFECA,0xFECB,0xFECC)}, {'غ',new Forms(0xFECD,0xFECE,0xFECF,0xFED0)},
        {'ف',new Forms(0xFED1,0xFED2,0xFED3,0xFED4)}, {'ق',new Forms(0xFED5,0xFED6,0xFED7,0xFED8)},
        {'ك',new Forms(0xFED9,0xFEDA,0xFEDB,0xFEDC)}, {'ل',new Forms(0xFEDD,0xFEDE,0xFEDF,0xFEE0)},
        {'م',new Forms(0xFEE1,0xFEE2,0xFEE3,0xFEE4)}, {'ن',new Forms(0xFEE5,0xFEE6,0xFEE7,0xFEE8)},
        {'ه',new Forms(0xFEE9,0xFEEA,0xFEEB,0xFEEC)}, {'و',new Forms(0xFEED,0xFEEE,0)},
        {'ى',new Forms(0xFEEF,0xFEF0,0)}, {'ي',new Forms(0xFEF1,0xFEF2,0xFEF3,0xFEF4)}
    };

    public static string Shape(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;
        string[] lines=value.Split('\\n');
        StringBuilder result=new StringBuilder(value.Length);
        for(int line=0;line<lines.Length;line++)
        {
            if(line>0) result.Append('\\n');
            string[] words=lines[line].Split(' ');
            for(int w=words.Length-1;w>=0;w--)
            {
                if(w<words.Length-1) result.Append(' ');
                char[] chars=ShapeWord(words[w]);
                bool containsArabic=false;
                for(int i=0;i<words[w].Length;i++)
                    if(IsArabic(words[w][i])) { containsArabic=true; break; }
                if(containsArabic)
                    for(int i=chars.Length-1;i>=0;i--) result.Append(chars[i]);
                else
                    result.Append(chars);
            }
        }
        return result.ToString();
    }

    static char[] ShapeWord(string word)
    {
        char[] source=word.ToCharArray();
        char[] shaped=new char[source.Length];
        for(int i=0;i<source.Length;i++)
        {
            Forms current;
            if(!Map.TryGetValue(source[i],out current)) { shaped[i]=source[i]; continue; }
            Forms previous,next;
            bool joinsPrevious=i>0 && Map.TryGetValue(source[i-1],out previous) && previous.JoinsNext && current.JoinsPrevious;
            bool joinsNext=i+1<source.Length && Map.TryGetValue(source[i+1],out next) && current.JoinsNext && next.JoinsPrevious;
            int code=joinsPrevious && joinsNext && current.medial!=0 ? current.medial :
                     joinsPrevious ? current.final :
                     joinsNext && current.initial!=0 ? current.initial : current.isolated;
            shaped[i]=(char)code;
        }
        return shaped;
    }

    static bool IsArabic(char c) { return c>='\u0600' && c<='\u06FF'; }
    static bool IsArabicForm(char c) { return c>='\uFB50' && c<='\uFEFF'; }
}