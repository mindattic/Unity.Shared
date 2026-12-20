using System;
using Unity.Shared.Core.Glossary;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Shared.Glossary
{
    /// <summary>
    /// How one game draws its linked text: its label factory, colours, hit area and what a term resolves to and does.
    /// Make one per game and pass it to every <see cref="LinkedText.Create{T}"/>. <typeparamref name="T"/> is the game's
    /// own term entry (whatever its <see cref="TermRegistry{T}"/> holds).
    /// </summary>
    public sealed class LinkedTextStyle<T> where T : class
    {
        /// <summary>USS class prefix: the box carries <c>&lt;prefix&gt;-text</c>, a term <c>&lt;prefix&gt;-term</c>, a
        /// word's last piece <c>&lt;prefix&gt;-word</c>.</summary>
        public string ClassPrefix = "linked";
        /// <summary>Makes a label of the text in the given space-separated classes and adds it to the parent (may be null).
        /// Unset: a plain <see cref="Label"/>.</summary>
        public Func<string, string, VisualElement, Label> MakeLabel;
        /// <summary>The term to its entry; null leaves the word highlighted but inert.</summary>
        public Func<string, T> Resolve;
        /// <summary>The entry's id, naming its element <c>term-&lt;id&gt;</c>; unset or null: the shown word.</summary>
        public Func<T, string> IdOf;
        /// <summary>Called once for every resolved term drawn (a codex unlock, a telemetry count).</summary>
        public Action<T> OnShown;
        /// <summary>The game's own card for a tapped term. Unset: <see cref="TermTip"/> shows <see cref="Describe"/>,
        /// on hover too with a mouse.</summary>
        public Action<VisualElement, T> OnTap;
        /// <summary>The default card's title and body for an entry, when <see cref="OnTap"/> is unset.</summary>
        public Func<T, (string Title, string Body)> Describe;
        /// <summary>The term's colour; its underline is the same colour at <see cref="UnderlineAlpha"/>.</summary>
        public Color TermColor = new Color(0.56f, 0.82f, 1f);
        /// <summary>The underline's height in pixels and its opacity.</summary>
        public float UnderlineHeight = 2f, UnderlineAlpha = 0.45f;
        /// <summary>Hit-area bleed around a tappable term, in pixels: padding out, the same negative margin back.</summary>
        public float HitPadV = 24f, HitPadH = 16f;
        /// <summary>The font size to assume for the first frame's word gaps, before the real font is measured.</summary>
        public float FontSizeEstimate = 28f;

        internal string Class(string part) => ClassPrefix + "-" + part;
    }

    /// <summary>
    /// UI Toolkit text with hyperlinked words: "[Counterstrike]" renders as a highlighted, underlined "Counterstrike"
    /// (brackets hidden, grammar in <see cref="TermMarkup"/>) and tapping it opens its card. UI Toolkit can't hit-test
    /// words inside one Label, so text with terms becomes a wrapping row of word labels in the same classes (same font,
    /// size and line height); a term's label is padded out to a finger-sized hit area and pulled back by the same
    /// negative margin, so the layout doesn't move. Text without terms stays one plain Label.
    /// </summary>
    public static class LinkedText
    {
        /// <summary>Space advance as a fraction of font size, measured once from the real font (estimate until then).</summary>
        private static float spaceEm = 0.27f;
        private static bool spaceMeasured;

        /// <summary>
        /// Renders <paramref name="text"/> in <paramref name="classes"/>. <paramref name="tappable"/> false draws the terms
        /// highlighted but inert; <paramref name="color"/> tints the plain words.
        /// </summary>
        public static VisualElement Create<T>(string text, string classes, LinkedTextStyle<T> style, VisualElement parent = null, bool tappable = true, Color? color = null) where T : class
        {
            text ??= "";
            if (!TermMarkup.HasTerms(text))
            {
                var plain = Label(style, text, classes, parent);
                plain.style.whiteSpace = WhiteSpace.Normal;
                if (color.HasValue) plain.style.color = color.Value;
                return plain;
            }

            string boxClass = style.Class("text"), wordClass = style.Class("word");
            var box = new VisualElement { name = boxClass, pickingMode = PickingMode.Ignore };
            box.AddToClassList(boxClass);
            box.style.flexDirection = FlexDirection.Row;
            box.style.flexWrap = Wrap.Wrap;
            box.style.alignItems = Align.FlexStart;
            box.style.flexShrink = 1;
            box.userData = TermMarkup.StripTags(TermMarkup.Plain(text)).Length;

            float gap0 = style.FontSizeEstimate * spaceEm;
            foreach (var word in TermMarkup.Words(text))
            {
                if (word.Count == 0)
                {
                    var br = new VisualElement { pickingMode = PickingMode.Ignore };
                    br.style.flexBasis = Length.Percent(100);
                    br.style.height = 0;
                    box.Add(br);
                    continue;
                }
                VisualElement host = box;
                if (word.Count > 1)
                {
                    host = new VisualElement { pickingMode = PickingMode.Ignore };
                    host.style.flexDirection = FlexDirection.Row;
                    host.style.flexShrink = 0;
                    box.Add(host);
                }
                VisualElement last = null;
                foreach (var run in word)
                {
                    if (run.IsTerm)
                    {
                        var entry = style.Resolve?.Invoke(run.Text);
                        if (entry != null) style.OnShown?.Invoke(entry);
                        last = Term(style, run.Text, entry, classes, host, tappable && entry != null);
                    }
                    else
                    {
                        var l = Word(style, run.Text, classes, host);
                        if (color.HasValue) l.style.color = color.Value;
                        last = l;
                    }
                }
                var tail = word.Count > 1 ? host : last;
                tail?.AddToClassList(wordClass);
                // First-frame gap from the estimated type size; ApplyGaps corrects it to the real font once laid out.
                if (last != null) last.style.marginRight = gap0 - (last.pickingMode == PickingMode.Position ? style.HitPadH : 0f);
            }
            box.RegisterCallback<GeometryChangedEvent>(_ => ApplyGaps(box, style));
            parent?.Add(box);
            return box;
        }

        private static Label Label<T>(LinkedTextStyle<T> style, string text, string classes, VisualElement parent) where T : class
        {
            if (style.MakeLabel != null) return style.MakeLabel(text, classes, parent);
            var l = new Label(text);
            if (!string.IsNullOrEmpty(classes))
                foreach (var c in classes.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) l.AddToClassList(c);
            parent?.Add(l);
            return l;
        }

        private static Label Word<T>(LinkedTextStyle<T> style, string text, string classes, VisualElement parent) where T : class
        {
            var l = Label(style, text, classes, parent);
            l.style.whiteSpace = WhiteSpace.NoWrap;
            l.style.flexShrink = 0;
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            return l;
        }

        /// <summary>A term: a host (named <c>term-&lt;id&gt;</c>, the hit area) holding the word's label and an underline
        /// overlay. The label stays a leaf so it measures its own text; the overlay never changes the line height.</summary>
        private static VisualElement Term<T>(LinkedTextStyle<T> style, string shown, T entry, string classes, VisualElement parent, bool tappable) where T : class
        {
            string id = entry != null ? style.IdOf?.Invoke(entry) : null;
            var t = new VisualElement { name = "term-" + (id ?? shown), pickingMode = PickingMode.Ignore };
            t.AddToClassList(style.Class("term"));
            t.style.flexShrink = 0;
            parent.Add(t);
            var l = Word(style, shown, classes, t);
            l.style.color = style.TermColor;
            var u = new VisualElement { pickingMode = PickingMode.Ignore };
            u.style.position = Position.Absolute;
            u.style.height = style.UnderlineHeight;
            var under = style.TermColor;
            under.a = style.UnderlineAlpha;
            u.style.backgroundColor = under;
            t.Add(u);
            float padV = tappable ? style.HitPadV : 0f, padH = tappable ? style.HitPadH : 0f;
            // Finger-sized hit area: padding out, the same negative margin back, so the layout doesn't move.
            t.style.paddingTop = t.style.paddingBottom = padV;
            t.style.marginTop = t.style.marginBottom = -padV;
            t.style.paddingLeft = t.style.paddingRight = padH;
            t.style.marginLeft = t.style.marginRight = -padH;
            u.style.left = u.style.right = padH;
            u.style.bottom = padV + 1;
            if (!tappable) return t;
            t.pickingMode = PickingMode.Position;
            if (style.OnTap != null)
            {
                t.RegisterCallback<ClickEvent>(ev =>
                {
                    // The tap reads the word; it never also acts on the row/button around it.
                    ev.StopPropagation();
                    style.OnTap(t, entry);
                });
            }
            else if (style.Describe != null)
            {
                TermTip.Attach(t, body => TermTip.Fill(body, style.Describe(entry)));
            }
            return t;
        }

        /// <summary>Word gaps from the font's real space advance; re-run whenever the row lays out (font size may change).</summary>
        private static void ApplyGaps<T>(VisualElement box, LinkedTextStyle<T> style) where T : class
        {
            string wordClass = style.Class("word"), termClass = style.Class("term");
            foreach (var child in box.Children())
            {
                if (!child.ClassListContains(wordClass)) continue;
                var label = child as Label ?? child.Q<Label>();
                if (label == null) continue;
                float size = label.resolvedStyle.fontSize;
                if (float.IsNaN(size) || size <= 0) continue;
                if (!spaceMeasured && label.panel != null)
                {
                    float two = label.MeasureTextSize("a a", 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                    float one = label.MeasureTextSize("aa", 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                    if (two > one) { spaceEm = (two - one) / size; spaceMeasured = true; }
                }
                float gap = size * spaceEm;
                // The word's last piece carries the gap; a tappable term's own margin already pulls back its hit padding.
                bool multi = !(child is Label) && !child.ClassListContains(termClass);
                var tail = multi ? (child.childCount > 0 ? child[child.childCount - 1] : null) : child;
                if (tail == null) continue;
                float want = tail.pickingMode == PickingMode.Position ? gap - style.HitPadH : gap;
                if (Mathf.Abs(tail.resolvedStyle.marginRight - want) > 0.25f) tail.style.marginRight = want;
            }
        }
    }
}
