using System;

namespace ItalianGame.Core.Words
{
    /// <summary>
    /// One meaning of an Italian word, with its Spanish translation.
    /// </summary>
    public sealed class Definition
    {
        /// <summary>Definition in Italian (the clue shown to the player).</summary>
        public string Text { get; }

        /// <summary>Spanish translation of the word itself (e.g. "abrazar").</summary>
        public string WordEs { get; }

        /// <summary>Definition translated to Spanish.</summary>
        public string TextEs { get; }

        public Definition(string text, string wordEs, string textEs)
        {
            Text = text ?? throw new ArgumentNullException(nameof(text));
            WordEs = wordEs ?? throw new ArgumentNullException(nameof(wordEs));
            TextEs = textEs ?? throw new ArgumentNullException(nameof(textEs));
        }
    }
}
