using System;
using System.Collections.Generic;
using System.Linq;

namespace ItalianGame.Core.Words
{
    /// <summary>
    /// Immutable, in-memory collection of words, indexed by letter.
    /// Letter lookups are case-insensitive; accented letters are distinct
    /// letters ('è' is not 'e').
    /// </summary>
    public sealed class WordDatabase
    {
        private static readonly IReadOnlyList<WordEntry> Empty = Array.Empty<WordEntry>();

        private readonly Dictionary<char, IReadOnlyList<WordEntry>> _startingWith;
        private readonly Dictionary<char, IReadOnlyList<WordEntry>> _containing;

        public IReadOnlyList<WordEntry> All { get; }

        public WordDatabase(IEnumerable<WordEntry> words)
        {
            if (words == null) throw new ArgumentNullException(nameof(words));

            var all = words.ToList();
            if (all.Contains(null))
                throw new ArgumentException("Word list contains a null entry.", nameof(words));

            var duplicate = all.GroupBy(w => w.Word).FirstOrDefault(g => g.Count() > 1);
            if (duplicate != null)
                throw new ArgumentException($"Duplicate word '{duplicate.Key}'.", nameof(words));

            All = all.AsReadOnly();

            _startingWith = all
                .GroupBy(w => Normalize(w.Word[0]))
                .ToDictionary(g => g.Key, g => (IReadOnlyList<WordEntry>)g.ToList().AsReadOnly());

            _containing = all
                .SelectMany(w => w.Word.Skip(1).Select(Normalize).Distinct().Select(c => (c, w)))
                .Where(pair => pair.c != Normalize(pair.w.Word[0]))
                .GroupBy(pair => pair.c, pair => pair.w)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<WordEntry>)g.ToList().AsReadOnly());
        }

        /// <summary>Words whose first letter is <paramref name="letter"/>.</summary>
        public IReadOnlyList<WordEntry> StartingWith(char letter) =>
            _startingWith.TryGetValue(Normalize(letter), out var list) ? list : Empty;

        /// <summary>
        /// Words that contain <paramref name="letter"/> but do NOT start with it
        /// (Pasapalabra's "contiene la…"). Disjoint from <see cref="StartingWith"/>.
        /// </summary>
        public IReadOnlyList<WordEntry> Containing(char letter) =>
            _containing.TryGetValue(Normalize(letter), out var list) ? list : Empty;

        private static char Normalize(char c) => char.ToUpperInvariant(c);
    }
}
