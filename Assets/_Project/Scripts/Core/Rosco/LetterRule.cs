using System;

namespace ItalianGame.Core.Rosco
{
    /// <summary>Which words are valid candidates for a letter of the rosco.</summary>
    public enum LetterMode
    {
        /// <summary>Only words starting with the letter.</summary>
        StartsWith,

        /// <summary>Words starting with the letter OR containing it ("contiene la…").</summary>
        StartsWithOrContains
    }

    /// <summary>One letter of the rosco and how its word is chosen.</summary>
    public sealed class LetterRule
    {
        /// <summary>Uppercase letter.</summary>
        public char Letter { get; }
        public LetterMode Mode { get; }

        public LetterRule(char letter, LetterMode mode)
        {
            if (!char.IsLetter(letter))
                throw new ArgumentException($"'{letter}' is not a letter.", nameof(letter));
            if (!Enum.IsDefined(typeof(LetterMode), mode))
                throw new ArgumentOutOfRangeException(nameof(mode));

            Letter = char.ToUpperInvariant(letter);
            Mode = mode;
        }

        public override string ToString() => $"{Letter} ({Mode})";
    }
}
