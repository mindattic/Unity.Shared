# Hyperlinked words (glossary)

Any game's text can carry hyperlinked words: a keyword the player taps (or hovers, with a mouse) to read what it
means. Convergence was the first game to use it; the component lives here so every MindAttic game shares it.

## Pieces

| Piece | Assembly | What it does |
|---|---|---|
| `TermMarkup` | `Unity.Shared.Core.Glossary` (engine-free) | The bracket grammar: `[Counterstrike]` is a linked word, shown without brackets. `Parse`, `HasTerms`, `Terms`, `Plain`, `LimitTerms` (link each term once in a list), `Words` (layout words with rich-text tags balanced per piece), `StripTags`. |
| `TermRegistry<T>` | `Unity.Shared.Core.Glossary` | The game's terms, keyed case-insensitively and trimmed; the first entry to claim a key keeps it. `T` is the game's own entry type, filled from any source. `TryGet` is exact; `Resolve` also accepts a plural ("allies" finds "ally"). |
| `TermMatcher` | `Unity.Shared.Core.Glossary` | Finds known terms in text nobody bracketed: any case, plurals (+s, +es after s/x/z/ch/sh, y to ies), the longest term wins where two start together, whole words only. Skips text already bracketed and rich-text tags. `Find` returns `TermMatch`es; `Bracket` writes the brackets in. |
| `LinkedText` | `Unity.Shared.Glossary` (UI Toolkit) | `LinkedText.Create(text, classes, style, parent, tappable, color)`: text without terms is one wrapping `Label`; text with terms is a wrapping row of word labels in the same classes, each term tinted, underlined and padded to a finger-sized hit area pulled back by the same negative margin, so the layout never moves. Word gaps are measured from the real font once it lays out. |
| `LinkedTextStyle<T>` | `Unity.Shared.Glossary` | One per game: `ClassPrefix` (USS classes `<prefix>-text`, `<prefix>-term`, `<prefix>-word`; default `linked`), `MakeLabel`, `Resolve`, `IdOf` (names a term `term-<id>`), `OnShown`, `OnTap` (the game's own card), `Describe` (the default card's title and body), `TermColor`, `UnderlineHeight`/`UnderlineAlpha`, `HitPadV`/`HitPadH`, `FontSizeEstimate`. |
| `TermTip` | `Unity.Shared.Glossary` | The default card: hover shows it with a mouse and a click pins it; on touch a tap pins it and a hold (`HoldMs`, 400) shows it until release. A press outside closes a pinned card. It sits under its target, above when there is no room, clamped inside the panel. USS classes `term-tip`, `term-tip__title`, `term-tip__body`. `TermTip.Attach(el, fill)` works on any element, not only linked words. |

## Using it

```csharp
var terms = new TermRegistry<MyTerm>();
foreach (var t in myTerms) terms.Add(t, new[] { t.Id, t.Name });

var style = new LinkedTextStyle<MyTerm>
{
    Resolve = terms.Resolve,
    IdOf = t => t.Id,
    Describe = t => (t.Name, t.Text),   // default TermTip card
    // OnTap = (el, t) => MyCard.Show(el, t),   // or the game's own card instead
};

LinkedText.Create("Strikes back with [Counterstrike].", "body-text", style, parent);
```

Text written without brackets can be linked automatically: `new TermMatcher(terms.Keys).Bracket(text)`.

## Why it is built this way

- **Brackets, not auto-matching, by default.** Authors choose which words link, so a description does not read as a
  wall of links; `TermMatcher` is there for text no one wrote by hand (names, generated lines).
- **Word labels, not one label.** UI Toolkit cannot hit-test a word inside one `Label`, so linked text is split into
  words that wrap like a paragraph.
- **The hit area bleeds, the layout does not.** A term is padded out (24 px up and down, 16 px either side by default)
  and pulled back by the same negative margin, so a finger finds it without moving a line.
- **The game owns the card.** `OnTap` lets a game show its own card (Convergence opens its InspectCard and never uses
  hover); the default `TermTip` is there for a game that has none.

Tests: `tests/Core.Tests/GlossaryTests.cs` covers the grammar, the registry and the matcher.
