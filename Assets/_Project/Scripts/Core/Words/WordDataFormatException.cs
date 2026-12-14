using System;

namespace ItalianGame.Core.Words
{
    /// <summary>Thrown when words.json does not have the expected structure.</summary>
    public sealed class WordDataFormatException : Exception
    {
        public WordDataFormatException(string message, Exception inner = null)
            : base(message, inner) { }
    }
}
