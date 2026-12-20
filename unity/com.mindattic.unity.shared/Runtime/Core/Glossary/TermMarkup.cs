using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Unity.Shared.Core.Glossary
{
    /// <summary>A piece of parsed text: plain text, or a bracketed term (brackets removed).</summary>
    public readonly struct TermRun
    {
        /// <summary>The run's text; for a term, the word between the brackets, trimmed.</summary>
        public readonly string Text;
        /// <summary>True when the run was a bracketed term.</summary>
        public readonly bool IsTerm;
        /// <summary>A run of <paramref name="text"/>, a term when <paramref name="isTerm"/>.</summary>
        public TermRun(string text, bool isTerm) { Text = text; IsTerm = isTerm; }
        /// <summary>The run as it was written: a term in brackets, plain text as is.</summary>
        public override string ToString() => IsTerm ? "[" + Text + "]" : Text;
    }

    /// <summary>
    /// The bracket grammar of linked text: a word written <c>[term]</c> is a hyperlinked word, shown without its
    /// brackets. Engine-free, so a game's validation and tests can read it without Unity; the Unity package's
    /// <c>LinkedText</c> renders it.
    /// </summary>
    public static class TermMarkup
    {
        /// <summary>
        /// Splits <paramref name="text"/> into plain and term runs. A term is <c>[</c>, then at least one character that
        /// is neither bracket nor newline, then <c>]</c>; anything else (an unmatched or nested bracket, <c>[]</c>) stays
        /// literal, so "[a [b] c]" is "[a ", term "b", " c]" and "[[b]]" is "[", term "b", "]". Adjacent plain pieces merge.
        /// </summary>
        public static List<TermRun> Parse(string text)
        {
            var runs = new List<TermRun>();
            if (string.IsNullOrEmpty(text)) return runs;
            var plain = new StringBuilder();
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c == '[')
                {
                    int j = i + 1;
                    while (j < text.Length && text[j] != ']' && text[j] != '[' && text[j] != '\n') j++;
                    if (j < text.Length && text[j] == ']' && j > i + 1 && text.Substring(i + 1, j - i - 1).Trim().Length > 0)
                    {
                        if (plain.Length > 0) { runs.Add(new TermRun(plain.ToString(), false)); plain.Clear(); }
                        runs.Add(new TermRun(text.Substring(i + 1, j - i - 1).Trim(), true));
                        i = j + 1;
                        continue;
                    }
                }
                plain.Append(c);
                i++;
            }
            if (plain.Length > 0) runs.Add(new TermRun(plain.ToString(), false));
            return runs;
        }

        /// <summary>True when <paramref name="text"/> holds at least one bracketed term.</summary>
        public static bool HasTerms(string text) => !string.IsNullOrEmpty(text) && text.IndexOf('[') >= 0 && Parse(text).Exists(r => r.IsTerm);

        /// <summary>Every bracketed term in <paramref name="text"/>, in order.</summary>
        public static IEnumerable<string> Terms(string text)
        {
            foreach (var r in Parse(text)) if (r.IsTerm) yield return r.Text;
        }

        /// <summary>The text without its brackets: what the player reads.</summary>
        public static string Plain(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('[') < 0) return text ?? "";
            var sb = new StringBuilder();
            foreach (var r in Parse(text)) sb.Append(r.Text);
            return sb.ToString();
        }

        /// <summary>
        /// <paramref name="text"/> with at most <paramref name="max"/> of its terms still bracketed: the first ones not
        /// already in <paramref name="seen"/> (which records them). Every other term reads as plain text, so a list of
        /// descriptions links each word once instead of reading as a wall of links.
        /// </summary>
        public static string LimitTerms(string text, ISet<string> seen, int max = 1)
        {
            if (!HasTerms(text)) return text ?? "";
            var sb = new StringBuilder();
            int kept = 0;
            foreach (var r in Parse(text))
            {
                bool link = r.IsTerm && kept < max && (seen == null || seen.Add(r.Text));
                if (link) kept++;
                sb.Append(link ? r.ToString() : r.Text);
            }
            return sb.ToString();
        }

        private static readonly Regex Tag = new Regex(@"<(/?)([a-zA-Z]+)(=[^>]*)?>");

        /// <summary>
        /// Layout words for a wrapping row of labels: each inner list is one unbreakable word, its plain and term pieces
        /// in order ("[Counterstrike]." is a term then "."; "[healer][buffer]" is two terms), and an empty list is a
        /// forced line break (a newline). Whitespace separates words and is dropped. Rich-text tags open in a plain piece
        /// are closed at the end of every word and reopened on the next plain piece, so each piece is balanced on its own.
        /// </summary>
        public static List<List<TermRun>> Words(string text)
        {
            var words = new List<List<TermRun>>();
            var open = new List<(string Name, string Tag)>();
            List<TermRun> cur = null;
            var piece = new StringBuilder();

            void FlushPiece()
            {
                if (piece.Length == 0) return;
                string body = piece.ToString();
                piece.Clear();
                var prefix = new StringBuilder();
                foreach (var t in open) prefix.Append(t.Tag);
                foreach (Match m in Tag.Matches(body))
                {
                    if (m.Groups[1].Value == "/")
                    {
                        int k = open.FindLastIndex(t => t.Name.Equals(m.Groups[2].Value, StringComparison.OrdinalIgnoreCase));
                        if (k >= 0) open.RemoveAt(k);
                    }
                    else open.Add((m.Groups[2].Value, m.Value));
                }
                var suffix = new StringBuilder();
                for (int k = open.Count - 1; k >= 0; k--) suffix.Append("</").Append(open[k].Name).Append('>');
                (cur ??= new List<TermRun>()).Add(new TermRun(prefix.ToString() + body + suffix, false));
            }
            void EndWord()
            {
                FlushPiece();
                if (cur != null && cur.Count > 0) words.Add(cur);
                cur = null;
            }

            foreach (var r in Parse(text))
            {
                if (r.IsTerm)
                {
                    FlushPiece();
                    (cur ??= new List<TermRun>()).Add(r);
                    continue;
                }
                foreach (char c in r.Text)
                {
                    if (c == '\n') { EndWord(); words.Add(new List<TermRun>()); }
                    else if (char.IsWhiteSpace(c)) EndWord();
                    else piece.Append(c);
                }
            }
            EndWord();
            return words;
        }

        /// <summary><paramref name="text"/> without rich-text tags (<c>&lt;b&gt;</c>, <c>&lt;color=#fff&gt;</c>).</summary>
        public static string StripTags(string text) => string.IsNullOrEmpty(text) ? "" : Regex.Replace(text, "<[^>]*>", "");
    }
}
