using System;
using System.Collections.Generic;
using System.Linq;

namespace ItalianGame.Core.Words
{
    /// <summary>
    /// An Italian word (lowercase, accents kept, e.g. "caffè") and its definitions.
    /// </summary>
    public sealed class WordEntry
    {
        public string Word { get; }
        public IReadOnlyList<Definition> Definitions { get; }

        public WordEntry(string word, IEnumerable<Definition> definitions)
        {
            if (string.IsNullOrWhiteSpace(word))
                throw new ArgumentException("Word cannot be empty.", nameof(word));
            if (definitions == null)
                throw new ArgumentNullException(nameof(definitions));

            var list = definitions.ToList();
            if (list.Count == 0)
                throw new ArgumentException($"Word '{word}' has no definitions.", nameof(definitions));
            if (list.Contains(null))
                throw new ArgumentException($"Word '{word}' has a null definition.", nameof(definitions));

            Word = word;
            Definitions = list.AsReadOnly();
        }

        public override string ToString() => Word;
    }
}
