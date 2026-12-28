using System.Collections.Generic;
using System.Text;

namespace GateRush.Util
{
    /// <summary>
    /// Unity's UI text draws left to right with no Arabic shaping, so Arabic words come out
    /// as disconnected letters in the wrong order. This turns a logical Arabic string into the
    /// visual string (joined presentation forms, reversed run order) that renders correctly.
    /// </summary>
    public static class ArabicText
    {
        private struct Glyph
        {
            public char Iso, Fin, Ini, Med;
            public bool Dual;
        }

        private static Glyph G(char iso, char fin, char ini, char med, bool dual)
        {
            return new Glyph { Iso = iso, Fin = fin, Ini = ini, Med = med, Dual = dual };
        }

        private static readonly Dictionary<char, Glyph> Map = new Dictionary<char, Glyph>
        {
            { '\u0621', G('\uFE80', '\uFE80', '\uFE80', '\uFE80', false) },
            { '\u0622', G('\uFE81', '\uFE82', '\uFE81', '\uFE82', false) },
            { '\u0623', G('\uFE83', '\uFE84', '\uFE83', '\uFE84', false) },
            { '\u0624', G('\uFE85', '\uFE86', '\uFE85', '\uFE86', false) },
            { '\u0625', G('\uFE87', '\uFE88', '\uFE87', '\uFE88', false) },
            { '\u0626', G('\uFE89', '\uFE8A', '\uFE8B', '\uFE8C', true) },
            { '\u0627', G('\uFE8D', '\uFE8E', '\uFE8D', '\uFE8E', false) },
            { '\u0628', G('\uFE8F', '\uFE90', '\uFE91', '\uFE92', true) },
            { '\u0629', G('\uFE93', '\uFE94', '\uFE93', '\uFE94', false) },
            { '\u062A', G('\uFE95', '\uFE96', '\uFE97', '\uFE98', true) },
            { '\u062B', G('\uFE99', '\uFE9A', '\uFE9B', '\uFE9C', true) },
            { '\u062C', G('\uFE9D', '\uFE9E', '\uFE9F', '\uFEA0', true) },
            { '\u062D', G('\uFEA1', '\uFEA2', '\uFEA3', '\uFEA4', true) },
            { '\u062E', G('\uFEA5', '\uFEA6', '\uFEA7', '\uFEA8', true) },
            { '\u062F', G('\uFEA9', '\uFEAA', '\uFEA9', '\uFEAA', false) },
            { '\u0630', G('\uFEAB', '\uFEAC', '\uFEAB', '\uFEAC', false) },
            { '\u0631', G('\uFEAD', '\uFEAE', '\uFEAD', '\uFEAE', false) },
            { '\u0632', G('\uFEAF', '\uFEB0', '\uFEAF', '\uFEB0', false) },
            { '\u0633', G('\uFEB1', '\uFEB2', '\uFEB3', '\uFEB4', true) },
            { '\u0634', G('\uFEB5', '\uFEB6', '\uFEB7', '\uFEB8', true) },
            { '\u0635', G('\uFEB9', '\uFEBA', '\uFEBB', '\uFEBC', true) },
            { '\u0636', G('\uFEBD', '\uFEBE', '\uFEBF', '\uFEC0', true) },
            { '\u0637', G('\uFEC1', '\uFEC2', '\uFEC3', '\uFEC4', true) },
            { '\u0638', G('\uFEC5', '\uFEC6', '\uFEC7', '\uFEC8', true) },
            { '\u0639', G('\uFEC9', '\uFECA', '\uFECB', '\uFECC', true) },
            { '\u063A', G('\uFECD', '\uFECE', '\uFECF', '\uFED0', true) },
            { '\u0641', G('\uFED1', '\uFED2', '\uFED3', '\uFED4', true) },
            { '\u0642', G('\uFED5', '\uFED6', '\uFED7', '\uFED8', true) },
            { '\u0643', G('\uFED9', '\uFEDA', '\uFEDB', '\uFEDC', true) },
            { '\u0644', G('\uFEDD', '\uFEDE', '\uFEDF', '\uFEE0', true) },
            { '\u0645', G('\uFEE1', '\uFEE2', '\uFEE3', '\uFEE4', true) },
            { '\u0646', G('\uFEE5', '\uFEE6', '\uFEE7', '\uFEE8', true) },
            { '\u0647', G('\uFEE9', '\uFEEA', '\uFEEB', '\uFEEC', true) },
            { '\u0648', G('\uFEED', '\uFEEE', '\uFEED', '\uFEEE', false) },
            { '\u0649', G('\uFEEF', '\uFEF0', '\uFEEF', '\uFEF0', false) },
            { '\u064A', G('\uFEF1', '\uFEF2', '\uFEF3', '\uFEF4', true) },
            { '\u0640', G('\u0640', '\u0640', '\u0640', '\u0640', true) }
        };

        public static bool IsArabic(char c)
        {
            return (c >= '\u0600' && c <= '\u06FF') || (c >= '\uFE70' && c <= '\uFEFF');
        }

        private static bool IsDiacritic(char c)
        {
            return (c >= '\u064B' && c <= '\u065F') || c == '\u0670' || (c >= '\u06D6' && c <= '\u06ED');
        }

        private static bool JoinsBack(char c)
        {
            return c != '\u0621' && Map.ContainsKey(c);
        }

        private static bool ConnectsForward(char c)
        {
            return Map.TryGetValue(c, out Glyph g) && g.Dual;
        }

        private static char AlefLigature(char alef)
        {
            switch (alef)
            {
                case '\u0622': return '\uFEF5';
                case '\u0623': return '\uFEF7';
                case '\u0625': return '\uFEF9';
                default: return '\uFEFB';
            }
        }

        private static bool IsAlef(char c)
        {
            return c == '\u0627' || c == '\u0622' || c == '\u0623' || c == '\u0625';
        }

        /// <summary>Logical string in, visual string out (already reversed for a left-to-right renderer).</summary>
        public static string Shape(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var visual = new StringBuilder(text.Length + 8);
            int i = 0;
            while (i < text.Length)
            {
                if (IsArabic(text[i]))
                {
                    int start = i;
                    while (i < text.Length && (IsArabic(text[i]) || IsDiacritic(text[i]))) i++;
                    visual.Insert(0, ShapeRun(text, start, i));
                }
                else
                {
                    int start = i;
                    while (i < text.Length && !IsArabic(text[i])) i++;
                    visual.Insert(0, text.Substring(start, i - start));
                }
            }
            return visual.ToString();
        }

        private static string ShapeRun(string s, int start, int end)
        {
            var sb = new StringBuilder(end - start + 4);
            for (int i = start; i < end; i++)
            {
                char c = s[i];
                if (IsDiacritic(c)) continue;

                bool prevJoin = false;
                if (i > start)
                {
                    char before = s[i - 1];
                    if (IsDiacritic(before))
                    {
                        if (i - 2 >= start) prevJoin = ConnectsForward(s[i - 2]);
                    }
                    else
                    {
                        prevJoin = ConnectsForward(before);
                    }
                }
                bool nextJoin = false;
                int n = i + 1;
                while (n < end && IsDiacritic(s[n])) n++;
                if (n < end) nextJoin = JoinsBack(s[n]);

                if (c == '\u0644' && n < end && IsAlef(s[n]))
                {
                    char lig = AlefLigature(s[n]);
                    sb.Append(prevJoin ? (char)(lig + 1) : lig);
                    i = n;
                    continue;
                }

                if (!Map.TryGetValue(c, out Glyph g))
                {
                    sb.Append(c);
                    continue;
                }

                if (g.Dual)
                {
                    if (prevJoin && nextJoin) sb.Append(g.Med);
                    else if (prevJoin) sb.Append(g.Fin);
                    else if (nextJoin) sb.Append(g.Ini);
                    else sb.Append(g.Iso);
                }
                else
                {
                    sb.Append(prevJoin ? g.Fin : g.Iso);
                }
            }
            // Unity draws left to right, so the run itself must be mirrored: the first logical
            // letter has to end up rightmost for the word to read correctly.
            var chars = sb.ToString().ToCharArray();
            System.Array.Reverse(chars);
            return new string(chars);
        }

        /// <summary>Numbers with thousands separators, western digits, as the design uses.</summary>
        public static string Number(int value)
        {
            return value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
