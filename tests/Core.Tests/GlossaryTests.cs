using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Unity.Shared.Core.Glossary;

namespace Unity.Shared.Core.Tests
{
    public class TermMarkupTests
    {
        private static string Show(IEnumerable<TermRun> runs) => string.Join("|", runs.Select(r => r.ToString()));

        [Test]
        public void Parse_SplitsPlainAndTerms()
        {
            Assert.That(Show(TermMarkup.Parse("Gain [Counterstrike] now.")), Is.EqualTo("Gain |[Counterstrike]| now."));
        }

        [Test]
        public void Parse_KeepsBadBracketsLiteral()
        {
            Assert.That(Show(TermMarkup.Parse("[a [b] c]")), Is.EqualTo("[a |[b]| c]"));
            Assert.That(Show(TermMarkup.Parse("[[b]]")), Is.EqualTo("[|[b]|]"));
            Assert.That(Show(TermMarkup.Parse("[] and [ ]")), Is.EqualTo("[] and [ ]"));
            Assert.That(TermMarkup.HasTerms("a [b\nc] d"), Is.False);
        }

        [Test]
        public void Plain_DropsBrackets()
        {
            Assert.That(TermMarkup.Plain("Apply [Burn] twice."), Is.EqualTo("Apply Burn twice."));
            Assert.That(TermMarkup.Plain(null), Is.EqualTo(""));
        }

        [Test]
        public void LimitTerms_LinksEachTermOnce()
        {
            var seen = new HashSet<string>();
            Assert.That(TermMarkup.LimitTerms("[Burn] and [Chill]", seen), Is.EqualTo("[Burn] and Chill"));
            Assert.That(TermMarkup.LimitTerms("[Burn] or [Chill]", seen), Is.EqualTo("Burn or [Chill]"));
        }

        [Test]
        public void Words_GroupsPiecesAndBreaksLines()
        {
            var words = TermMarkup.Words("Use [Counterstrike].\n[healer][buffer]");
            Assert.That(words.Select(w => Show(w)), Is.EqualTo(new[] { "Use", "[Counterstrike]|.", "", "[healer]|[buffer]" }));
        }

        [Test]
        public void Words_BalancesRichTextTagsPerPiece()
        {
            var words = TermMarkup.Words("<b>two words</b> [x]");
            Assert.That(words.Select(w => Show(w)), Is.EqualTo(new[] { "<b>two</b>", "<b>words</b>", "[x]" }));
        }
    }

    public class TermRegistryTests
    {
        private sealed class Entry { public string Id; }

        [Test]
        public void Lookup_IgnoresCaseAndSpace_FirstEntryKeepsKey()
        {
            var r = new TermRegistry<Entry>();
            var burn = new Entry { Id = "burn" };
            r.Add(burn, new[] { "burn", "Burning", " " });
            Assert.That(r.Add("BURN", new Entry { Id = "other" }), Is.False);
            Assert.That(r.Count, Is.EqualTo(2));
            Assert.That(r.TryGet(" burning "), Is.SameAs(burn));
            Assert.That(r.TryGet("burns"), Is.Null);
        }

        [Test]
        public void Resolve_FindsTheSingular()
        {
            var r = new TermRegistry<Entry>();
            var ally = new Entry { Id = "ally" };
            var lash = new Entry { Id = "lash" };
            r.Add("ally", ally);
            r.Add("lash", lash);
            Assert.That(r.Resolve("Allies"), Is.SameAs(ally));
            Assert.That(r.Resolve("lashes"), Is.SameAs(lash));
            Assert.That(r.Resolve("lashs"), Is.SameAs(lash));
            Assert.That(r.Resolve("glass"), Is.Null);
        }
    }

    public class TermMatcherTests
    {
        private static string Keys(TermMatcher m, string text) => string.Join("|", m.Find(text).Select(x => x.Key + "@" + x.Start + "+" + x.Length));

        [Test]
        public void Find_AnyCaseAndPlurals()
        {
            var m = new TermMatcher(new[] { "Burn", "Ally", "Lash" });
            Assert.That(Keys(m, "burns hit allies; LASHES too"), Is.EqualTo("Burn@0+5|Ally@10+6|Lash@18+6"));
        }

        [Test]
        public void Find_LongestMatchWins()
        {
            var m = new TermMatcher(new[] { "Holy", "Holy Fire" });
            Assert.That(Keys(m, "Cast holy fire."), Is.EqualTo("Holy Fire@5+9"));
        }

        [Test]
        public void Find_NeverInsideAWord()
        {
            var m = new TermMatcher(new[] { "ash" });
            Assert.That(m.Find("flash ashen dash"), Is.Empty);
            Assert.That(Keys(m, "ash, ash."), Is.EqualTo("ash@0+3|ash@5+3"));
        }

        [Test]
        public void Bracket_SkipsBracketsAndTags()
        {
            var m = new TermMatcher(new[] { "Burn", "b" });
            Assert.That(m.Bracket("<b>Burn</b> and [Burn] burns"), Is.EqualTo("<b>[Burn]</b> and [Burn] [burns]"));
            Assert.That(m.Bracket(null), Is.EqualTo(""));
        }
    }
}
