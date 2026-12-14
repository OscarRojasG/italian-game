using System;
using System.Linq;
using ItalianGame.Core.Words;

namespace ItalianGame.Core.Rosco
{
    /// <summary>How the clue is introduced: "Empieza por la X" or "Contiene la X".</summary>
    public enum ClueKind
    {
        StartsWith,
        Contains
    }

    /// <summary>
    /// One position of the rosco: the letter, the chosen word and definition,
    /// and whether the player has already solved it. Holds everything the
    /// review screen needs.
    /// </summary>
    public sealed class RoscoItem
    {
        /// <summary>Uppercase letter of the rosco.</summary>
        public char Letter { get; }

        /// <summary>Depends on the chosen word, not only on the letter's mode
        /// (e.g. Q may yield "quaderno" → StartsWith or "acqua" → Contains).</summary>
        public ClueKind Kind { get; }

        public WordEntry Word { get; }

        /// <summary>The definition shown as the clue (one of <see cref="WordEntry.Definitions"/>).</summary>
        public Definition Definition { get; }

        public bool IsCompleted { get; internal set; }

        public RoscoItem(char letter, ClueKind kind, WordEntry word, Definition definition)
        {
            Word = word ?? throw new ArgumentNullException(nameof(word));
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            if (!word.Definitions.Contains(definition))
                throw new ArgumentException($"Definition does not belong to '{word.Word}'.", nameof(definition));
            if (!Enum.IsDefined(typeof(ClueKind), kind))
                throw new ArgumentOutOfRangeException(nameof(kind));

            Letter = char.ToUpperInvariant(letter);
            Kind = kind;
        }

        public override string ToString() => $"{Letter}: {Word} ({Kind}){(IsCompleted ? " ✓" : "")}";
    }
}
