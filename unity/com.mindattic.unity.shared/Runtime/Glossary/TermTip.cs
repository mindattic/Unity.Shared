using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Shared.Glossary
{
    /// <summary>
    /// The default card for a linked word or any element that explains itself: with a mouse it shows on hover and a
    /// click pins it; on touch a tap pins it and a hold shows it until release. A pinned card closes on the next press
    /// outside it. The card sits under its target (above when there is no room), clamped inside the panel. One card is
    /// open at a time. Style it with the USS classes <see cref="CardClass"/>, <see cref="TitleClass"/> and
    /// <see cref="BodyClass"/>; a game with its own card sets <see cref="LinkedTextStyle{T}.OnTap"/> instead.
    /// </summary>
    public static class TermTip
    {
        /// <summary>USS class of the card, its title and its body.</summary>
        public const string CardClass = "term-tip", TitleClass = "term-tip__title", BodyClass = "term-tip__body";
        /// <summary>How long a touch press is held before it counts as a hold, in milliseconds.</summary>
        public static long HoldMs = 400;
        /// <summary>The card's distance from its target and from the panel's edges, in pixels.</summary>
        public static float Margin = 8f;

        private static VisualElement card, owner;
        private static bool pinned;

        /// <summary><paramref name="target"/> opens the card that <paramref name="fill"/> builds (it returns false when
        /// there is nothing to show). Marks the target pickable.</summary>
        public static void Attach(VisualElement target, Func<VisualElement, bool> fill)
        {
            if (target == null || fill == null) return;
            if (target.pickingMode == PickingMode.Ignore) target.pickingMode = PickingMode.Position;
            IVisualElementScheduledItem hold = null;
            bool held = false;
            target.RegisterCallback<PointerEnterEvent>(ev => { if (ev.pointerType == UnityEngine.UIElements.PointerType.mouse && !pinned) Show(target, fill); });
            target.RegisterCallback<PointerLeaveEvent>(ev => { if (ev.pointerType == UnityEngine.UIElements.PointerType.mouse && !pinned && owner == target) Hide(); });
            target.RegisterCallback<PointerDownEvent>(ev =>
            {
                ev.StopPropagation();
                held = false;
                if (ev.pointerType == UnityEngine.UIElements.PointerType.mouse) return;
                hold?.Pause();
                hold = target.schedule.Execute(() => { held = true; Show(target, fill); }).StartingIn(HoldMs);
            });
            target.RegisterCallback<PointerUpEvent>(ev =>
            {
                ev.StopPropagation();
                hold?.Pause();
                if (held) { held = false; Hide(); return; }
                if (pinned && owner == target) { Hide(); return; }
                if (Show(target, fill)) pinned = true;
            });
            target.RegisterCallback<ClickEvent>(ev => ev.StopPropagation());
        }

        /// <summary>Opens the card for <paramref name="target"/>, replacing any open one. False when nothing was shown.</summary>
        public static bool Show(VisualElement target, Func<VisualElement, bool> fill)
        {
            var root = target?.panel?.visualTree;
            if (root == null) return false;
            Hide();
            var c = new VisualElement { name = CardClass, pickingMode = PickingMode.Position };
            c.AddToClassList(CardClass);
            c.style.position = Position.Absolute;
            c.style.maxWidth = Length.Percent(80);
            bool any;
            try { any = fill(c); }
            catch (Exception ex) { Debug.LogException(ex); any = false; }
            if (!any) return false;
            card = c;
            owner = target;
            pinned = false;
            c.style.visibility = Visibility.Hidden;
            root.Add(c);
            c.RegisterCallback<GeometryChangedEvent>(_ => Place(c, target, root));
            root.RegisterCallback<PointerDownEvent>(OutsidePress, TrickleDown.TrickleDown);
            return true;
        }

        /// <summary>Closes the open card, if any.</summary>
        public static void Hide()
        {
            if (card == null) return;
            card.parent?.UnregisterCallback<PointerDownEvent>(OutsidePress, TrickleDown.TrickleDown);
            card.RemoveFromHierarchy();
            card = owner = null;
            pinned = false;
        }

        /// <summary>Fills <paramref name="body"/> with a title and body text, for <see cref="LinkedTextStyle{T}.Describe"/>.
        /// False when both are empty.</summary>
        public static bool Fill(VisualElement body, (string Title, string Body) text)
        {
            if (string.IsNullOrEmpty(text.Title) && string.IsNullOrEmpty(text.Body)) return false;
            if (!string.IsNullOrEmpty(text.Title)) Add(body, text.Title, TitleClass);
            if (!string.IsNullOrEmpty(text.Body)) Add(body, text.Body, BodyClass);
            return true;
        }

        private static void Add(VisualElement body, string text, string cls)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore };
            l.AddToClassList(cls);
            l.style.whiteSpace = WhiteSpace.Normal;
            body.Add(l);
        }

        private static void OutsidePress(PointerDownEvent ev)
        {
            if (card == null) return;
            var hit = ev.target as VisualElement;
            if (hit != null && (card.Contains(hit) || (owner != null && owner.Contains(hit)))) return;
            Hide();
        }

        /// <summary>Under the target, centred on it; above it when it would leave the panel; never past an edge.</summary>
        private static void Place(VisualElement c, VisualElement target, VisualElement root)
        {
            Rect t = target.worldBound, r = root.worldBound;
            float w = c.resolvedStyle.width, h = c.resolvedStyle.height;
            if (float.IsNaN(w) || float.IsNaN(h)) return;
            float x = Mathf.Clamp(t.center.x - w / 2f, r.xMin + Margin, Mathf.Max(r.xMin + Margin, r.xMax - w - Margin));
            float y = t.yMax + Margin;
            if (y + h > r.yMax - Margin) y = t.yMin - Margin - h;
            y = Mathf.Clamp(y, r.yMin + Margin, Mathf.Max(r.yMin + Margin, r.yMax - h - Margin));
            c.style.left = x - r.xMin;
            c.style.top = y - r.yMin;
            c.style.visibility = Visibility.Visible;
        }
    }
}
