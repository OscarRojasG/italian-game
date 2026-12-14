using System;
using System.Collections.Generic;
using System.Linq;

namespace ItalianGame.Core.Board
{
    /// <summary>Creates a <see cref="WordBoard"/> with a shuffled grid of tiles.</summary>
    public static class WordBoardGenerator
    {
        /// <summary>
        /// Grid = every letter of the word (accents kept) + random filler letters
        /// up to <paramref name="gridSize"/>, shuffled.
        /// </summary>
        /// <param name="fillerAlphabet">Letters used to fill the grid (the rosco letters, no accents).</param>
        public static WordBoard Generate(string word, IReadOnlyList<char> fillerAlphabet, int gridSize, Random random)
        {
            if (string.IsNullOrEmpty(word))
                throw new ArgumentException("Word cannot be empty.", nameof(word));
            if (fillerAlphabet == null) throw new ArgumentNullException(nameof(fillerAlphabet));
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (gridSize < word.Length)
                throw new ArgumentException($"Grid size {gridSize} is too small for '{word}' ({word.Length} letters).", nameof(gridSize));
            if (fillerAlphabet.Count == 0 && gridSize > word.Length)
                throw new ArgumentException("Filler alphabet cannot be empty.", nameof(fillerAlphabet));

            var tiles = word.ToUpperInvariant().ToList();
            while (tiles.Count < gridSize)
                tiles.Add(char.ToUpperInvariant(fillerAlphabet[random.Next(fillerAlphabet.Count)]));

            Shuffle(tiles, random);
            return new WordBoard(word, tiles);
        }

        /// <summary>Fisher–Yates shuffle.</summary>
        private static void Shuffle<T>(IList<T> list, Random random)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
