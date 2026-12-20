using System;
using System.Collections.Generic;

namespace Unity.Shared.Core.Glossary
{
    /// <summary>
    /// The terms a game links, keyed case-insensitively: the game fills it from any source (a JSON file, a database,
    /// code), giving each of its own entries one or more keys (an id, a headword, aliases). The first entry to claim a
    /// key keeps it. <typeparamref name="T"/> is the game's own entry type; the registry never looks inside it.
    /// </summary>
    public sealed class TermRegistry<T> where T : class
    {
        private readonly Dictionary<string, T> index = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);

        /// <summary>How many keys are registered.</summary>
        public int Count => index.Count;

        /// <summary>Every registered key, in no set order.</summary>
        public IEnumerable<string> Keys => index.Keys;

        /// <summary>Registers <paramref name="key"/> (trimmed) for <paramref name="entry"/>. False when the key is blank,
        /// the entry null, or the key already belongs to an entry (the first keeps it).</summary>
        public bool Add(string key, T entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(key)) return false;
            key = key.Trim();
            if (index.ContainsKey(key)) return false;
            index[key] = entry;
            return true;
        }

        /// <summary>Registers every one of <paramref name="keys"/> for <paramref name="entry"/>.</summary>
        public void Add(T entry, IEnumerable<string> keys)
        {
            if (keys == null) return;
            foreach (var k in keys) Add(k, entry);
        }

        /// <summary>True when <paramref name="key"/> (trimmed, any case) is registered.</summary>
        public bool ContainsKey(string key) => key != null && index.ContainsKey(key.Trim());

        /// <summary>The entry for <paramref name="key"/> (trimmed, any case), exactly as registered.</summary>
        public bool TryGetValue(string key, out T entry)
        {
            entry = null;
            return key != null && index.TryGetValue(key.Trim(), out entry);
        }

        /// <summary>The entry for <paramref name="key"/> exactly as registered, or null.</summary>
        public T TryGet(string key) => TryGetValue(key, out var e) ? e : null;

        /// <summary>The entry for <paramref name="word"/> as read in running text: an exact key, else the key it is a
        /// plural of (<see cref="TermMatcher.Singulars"/>: "burns", "lashes", "allies"), or null.</summary>
        public T Resolve(string word)
        {
            if (TryGetValue(word, out var e)) return e;
            if (word == null) return null;
            foreach (var s in TermMatcher.Singulars(word.Trim()))
                if (index.TryGetValue(s, out e)) return e;
            return null;
        }

        /// <summary>Forgets every key.</summary>
        public void Clear() => index.Clear();
    }
}
