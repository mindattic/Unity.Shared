using System;
using System.Collections.Generic;
using System.Text;

namespace Unity.Shared.Core.Glossary
{
    /// <summary>One term found in running text: where it starts, how long it is, and the key it matched.</summary>
    public readonly struct TermMatch
    {
        /// <summary>Index of the first character in the searched text.</summary>
        public readonly int Start;
        /// <summary>Length of the matched text (a plural is longer than its key).</summary>
        public readonly int Length;
        /// <summary>The registered key the text matched, as registered.</summary>
        public readonly string Key;
        /// <summary>A match of <paramref name="key"/> at <paramref name="start"/>, <paramref name="length"/> long.</summary>
        public TermMatch(int start, int length, string key) { Start = start; Length = length; Key = key; }
    }

    /// <summary>
    /// Finds known terms in text nobody bracketed: any case, a plural form ("burns", "lashes", "allies") counts as its
    /// key, the longest term wins where two start at one place ("Holy Fire" over "Holy"), and a term only matches a
    /// whole word (never "ash" inside "flash"). Text already bracketed and rich-text tags are skipped, so
    /// <see cref="Bracket"/> can run over authored text safely.
    /// </summary>
    public sealed class TermMatcher
    {
        private readonly List<(string Form, string Key)> forms = new List<(string, string)>();

        /// <summary>A matcher for <paramref name="keys"/> (blank keys are ignored).</summary>
        public TermMatcher(IEnumerable<string> keys)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (keys != null)
                foreach (var raw in keys)
                {
                    if (string.IsNullOrWhiteSpace(raw)) continue;
                    string key = raw.Trim();
                    foreach (var f in Plurals(key))
                        if (seen.Add(f)) forms.Add((f, key));
                }
            forms.Sort((a, b) => b.Form.Length.CompareTo(a.Form.Length));
        }

        /// <summary>Every term in <paramref name="text"/>, in order, none overlapping.</summary>
        public List<TermMatch> Find(string text)
        {
            var found = new List<TermMatch>();
            if (string.IsNullOrEmpty(text) || forms.Count == 0) return found;
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c == '[' || c == '<')
                {
                    int close = text.IndexOf(c == '[' ? ']' : '>', i + 1);
                    if (close > i) { i = close + 1; continue; }
                }
                if (IsWordChar(c) && (i == 0 || !IsWordChar(text[i - 1])))
                {
                    var m = MatchAt(text, i);
                    if (m.HasValue) { found.Add(m.Value); i += m.Value.Length; continue; }
                }
                i++;
            }
            return found;
        }

        /// <summary><paramref name="text"/> with every found term bracketed, ready for <see cref="TermMarkup"/>.</summary>
        public string Bracket(string text)
        {
            var found = Find(text);
            if (found.Count == 0) return text ?? "";
            var sb = new StringBuilder(text.Length + found.Count * 2);
            int at = 0;
            foreach (var m in found)
            {
                sb.Append(text, at, m.Start - at).Append('[').Append(text, m.Start, m.Length).Append(']');
                at = m.Start + m.Length;
            }
            return sb.Append(text, at, text.Length - at).ToString();
        }

        private TermMatch? MatchAt(string text, int i)
        {
            foreach (var (form, key) in forms)
            {
                int end = i + form.Length;
                if (end > text.Length) continue;
                if (end < text.Length && IsWordChar(text[end])) continue;
                if (string.Compare(text, i, form, 0, form.Length, StringComparison.OrdinalIgnoreCase) == 0)
                    return new TermMatch(i, form.Length, key);
            }
            return null;
        }

        private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '\'';

        /// <summary><paramref name="key"/> and its English plurals: +s, +es after s/x/z/ch/sh, y to ies after a consonant.</summary>
        public static IEnumerable<string> Plurals(string key)
        {
            yield return key;
            if (key.Length == 0 || !char.IsLetter(key[key.Length - 1])) yield break;
            string low = key.ToLowerInvariant();
            if (low.EndsWith("s") || low.EndsWith("x") || low.EndsWith("z") || low.EndsWith("ch") || low.EndsWith("sh"))
                yield return key + "es";
            else if (low.EndsWith("y") && low.Length > 1 && "aeiou".IndexOf(low[low.Length - 2]) < 0)
                yield return key.Substring(0, key.Length - 1) + "ies";
            else yield return key + "s";
        }

        /// <summary>The forms <paramref name="word"/> could be the plural of, most likely first (not including itself).</summary>
        public static IEnumerable<string> Singulars(string word)
        {
            if (string.IsNullOrEmpty(word)) yield break;
            string low = word.ToLowerInvariant();
            if (low.EndsWith("ies") && word.Length > 3) yield return word.Substring(0, word.Length - 3) + "y";
            if (low.EndsWith("es") && word.Length > 2) yield return word.Substring(0, word.Length - 2);
            if (low.EndsWith("s") && !low.EndsWith("ss") && word.Length > 1) yield return word.Substring(0, word.Length - 1);
        }
    }
}
