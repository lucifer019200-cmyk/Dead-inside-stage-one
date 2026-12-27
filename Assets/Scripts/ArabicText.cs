using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class ArabicText
{
    struct Forms
    {
        public readonly char Isolated, Final, Initial, Medial;
        public readonly bool JoinsLeft;
        public Forms(int isolated, int final, int initial, int medial, bool joinsLeft = true)
        {
            Isolated = (char)isolated;
            Final = (char)final;
            Initial = (char)initial;
            Medial = (char)medial;
            JoinsLeft = joinsLeft;
        }
    }

    static readonly Dictionary<char, Forms> FormsByLetter = new Dictionary<char, Forms>
    {
        ['ء'] = new Forms(0xFE80,0xFE80,0xFE80,0xFE80,false),
        ['آ'] = new Forms(0xFE81,0xFE82,0,0,false),
        ['أ'] = new Forms(0xFE83,0xFE84,0,0,false),
        ['ؤ'] = new Forms(0xFE85,0xFE86,0,0,false),
        ['إ'] = new Forms(0xFE87,0xFE88,0,0,false),
        ['ئ'] = new Forms(0xFE89,0xFE8A,0xFE8B,0xFE8C),
        ['ا'] = new Forms(0xFE8D,0xFE8E,0,0,false),
        ['ب'] = new Forms(0xFE8F,0xFE90,0xFE91,0xFE92),
        ['ة'] = new Forms(0xFE93,0xFE94,0,0,false),
        ['ت'] = new Forms(0xFE95,0xFE96,0xFE97,0xFE98),
        ['ث'] = new Forms(0xFE99,0xFE9A,0xFE9B,0xFE9C),
        ['ج'] = new Forms(0xFE9D,0xFE9E,0xFE9F,0xFEA0),
        ['ح'] = new Forms(0xFEA1,0xFEA2,0xFEA3,0xFEA4),
        ['خ'] = new Forms(0xFEA5,0xFEA6,0xFEA7,0xFEA8),
        ['د'] = new Forms(0xFEA9,0xFEAA,0,0,false),
        ['ذ'] = new Forms(0xFEAB,0xFEAC,0,0,false),
        ['ر'] = new Forms(0xFEAD,0xFEAE,0,0,false),
        ['ز'] = new Forms(0xFEAF,0xFEB0,0,0,false),
        ['س'] = new Forms(0xFEB1,0xFEB2,0xFEB3,0xFEB4),
        ['ش'] = new Forms(0xFEB5,0xFEB6,0xFEB7,0xFEB8),
        ['ص'] = new Forms(0xFEB9,0xFEBA,0xFEBB,0xFEBC),
        ['ض'] = new Forms(0xFEBD,0xFEBE,0xFEBF,0xFEC0),
        ['ط'] = new Forms(0xFEC1,0xFEC2,0xFEC3,0xFEC4),
        ['ظ'] = new Forms(0xFEC5,0xFEC6,0xFEC7,0xFEC8),
        ['ع'] = new Forms(0xFEC9,0xFECA,0xFECB,0xFECC),
        ['غ'] = new Forms(0xFECD,0xFECE,0xFECF,0xFED0),
        ['ف'] = new Forms(0xFED1,0xFED2,0xFED3,0xFED4),
        ['ق'] = new Forms(0xFED5,0xFED6,0xFED7,0xFED8),
        ['ك'] = new Forms(0xFED9,0xFEDA,0xFEDB,0xFEDC),
        ['ل'] = new Forms(0xFEDD,0xFEDE,0xFEDF,0xFEE0),
        ['م'] = new Forms(0xFEE1,0xFEE2,0xFEE3,0xFEE4),
        ['ن'] = new Forms(0xFEE5,0xFEE6,0xFEE7,0xFEE8),
        ['ه'] = new Forms(0xFEE9,0xFEEA,0xFEEB,0xFEEC),
        ['و'] = new Forms(0xFEED,0xFEEE,0,0,false),
        ['ى'] = new Forms(0xFEEF,0xFEF0,0,0,false),
        ['ي'] = new Forms(0xFEF1,0xFEF2,0xFEF3,0xFEF4)
    };

    public static bool ContainsArabic(string input)
    {
        if (string.IsNullOrEmpty(input)) return false;
        foreach (char c in input)
            if (FormsByLetter.ContainsKey(c)) return true;
        return false;
    }

    public static string Shape(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var result = new StringBuilder(input.Length);
        var lines=input.Split('\n');
        for(int lineIndex=0;lineIndex<lines.Length;lineIndex++)
        {
            if(lineIndex>0)result.Append('\n');
            var words=lines[lineIndex].Split(' ');
            for(int w=words.Length-1;w>=0;w--)
            {
                if(w<words.Length-1)result.Append(' ');
                var word=words[w];
                var shapedCharacters = new char[word.Length];
                for (int i = 0; i < word.Length; i++)
                {
                    if (!FormsByLetter.TryGetValue(word[i], out var current))
                    {
                        shapedCharacters[i] = word[i];
                        continue;
                    }

                    bool joinsPrevious = i > 0 &&
                        FormsByLetter.TryGetValue(word[i - 1], out var previous) &&
                        previous.JoinsLeft;
                    bool joinsNext = i + 1 < word.Length &&
                        FormsByLetter.TryGetValue(word[i + 1], out var next) &&
                        current.JoinsLeft && next.Final != 0 && next.Final != next.Isolated;

                    char glyph = joinsPrevious && joinsNext && current.Medial != 0
                        ? current.Medial
                        : joinsPrevious && current.Final != 0
                            ? current.Final
                            : joinsNext && current.Initial != 0
                                ? current.Initial
                                : current.Isolated;
                    shapedCharacters[i] = glyph;
                }

                for (int i = word.Length - 1; i >= 0;)
                {
                    if (FormsByLetter.ContainsKey(word[i]))
                    {
                        result.Append(shapedCharacters[i--]);
                        continue;
                    }

                    int runEnd = i;
                    while (i >= 0 && !FormsByLetter.ContainsKey(word[i])) i--;
                    for (int j = i + 1; j <= runEnd; j++)
                        result.Append(word[j]);
                }
            }
        }
        return result.ToString();
    }
}
