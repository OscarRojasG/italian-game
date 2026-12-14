using System;
using System.Linq;
using ItalianGame.Core.Board;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Board
{
    public class WordBoardGeneratorTests
    {
        private static readonly char[] Alphabet = "ABCDEFGHILMNOPQRSTUVZ".ToCharArray();

        [Test]
        public void Grid_HasRequestedSize_AndContainsTheWord()
        {
            for (var seed = 0; seed < 50; seed++)
            {
                var board = WordBoardGenerator.Generate("caffè", Alphabet, 16, new Random(seed));

                Assert.AreEqual(16, board.Tiles.Count);
                foreach (var group in "CAFFÈ".GroupBy(c => c))
                    Assert.GreaterOrEqual(board.Tiles.Count(t => t == group.Key), group.Count(), $"seed {seed}, letter {group.Key}");
            }
        }

        [Test]
        public void Fillers_ComeOnlyFromTheAlphabet()
        {
            // "z" fills its own slot; the other 15 tiles must be fillers from {A, B}.
            var board = WordBoardGenerator.Generate("z", new[] { 'a', 'b' }, 16, new Random(3));

            Assert.AreEqual(1, board.Tiles.Count(t => t == 'Z'));
            Assert.IsTrue(board.Tiles.Where(t => t != 'Z').All(t => t == 'A' || t == 'B'));
        }

        [Test]
        public void WordAsLongAsGrid_HasNoFillers()
        {
            var board = WordBoardGenerator.Generate("sole", Alphabet, 4, new Random(1));

            CollectionAssert.AreEquivalent("SOLE".ToCharArray(), board.Tiles);
        }

        [Test]
        public void Grid_IsShuffled()
        {
            // With 16 tiles, at least one seed out of 10 must not leave the word at the start.
            var anyShuffled = Enumerable.Range(0, 10).Any(seed =>
                new string(WordBoardGenerator.Generate("arcobaleno", Alphabet, 16, new Random(seed)).Tiles.Take(10).ToArray()) != "ARCOBALENO");

            Assert.IsTrue(anyShuffled);
        }

        [Test]
        public void SameSeed_GeneratesSameGrid()
        {
            var first = WordBoardGenerator.Generate("acqua", Alphabet, 16, new Random(7));
            var second = WordBoardGenerator.Generate("acqua", Alphabet, 16, new Random(7));

            CollectionAssert.AreEqual(first.Tiles, second.Tiles);
        }

        [Test]
        public void WordLongerThanGrid_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                WordBoardGenerator.Generate("aspirapolvere", Alphabet, 12, new Random(1)));
        }
    }
}
