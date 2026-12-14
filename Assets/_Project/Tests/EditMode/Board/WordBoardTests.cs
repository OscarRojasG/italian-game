using System;
using ItalianGame.Core.Board;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Board
{
    public class WordBoardTests
    {
        // Tile indexes:          0    1    2    3    4    5
        private static readonly char[] SoleTiles = { 'E', 'X', 'S', 'L', 'O', 'S' };

        private static WordBoard SoleBoard() => new WordBoard("sole", SoleTiles);

        [Test]
        public void NewBoard_HasEmptySlots_AndUppercaseAnswer()
        {
            var board = SoleBoard();

            Assert.AreEqual("SOLE", board.Answer);
            Assert.AreEqual(4, board.SlotCount);
            Assert.AreEqual("____", board.CurrentAttempt());
            Assert.IsFalse(board.IsFull);
        }

        [Test]
        public void PlaceTile_FillsFirstEmptySlot()
        {
            var board = SoleBoard();

            Assert.IsTrue(board.PlaceTile(2)); // S
            Assert.IsTrue(board.PlaceTile(4)); // O

            Assert.AreEqual("SO__", board.CurrentAttempt());
            Assert.AreEqual(2, board.TileInSlot(0));
            Assert.AreEqual(1, board.SlotOfTile(4));
            Assert.IsNull(board.SlotOfTile(0));
        }

        [Test]
        public void PlaceTile_AlreadyPlaced_ReturnsFalse()
        {
            var board = SoleBoard();
            board.PlaceTile(2);

            Assert.IsFalse(board.PlaceTile(2));
            Assert.AreEqual("S___", board.CurrentAttempt());
        }

        [Test]
        public void PlaceTile_WhenFull_ReturnsFalse()
        {
            var board = SoleBoard();
            board.PlaceTile(0); board.PlaceTile(1); board.PlaceTile(2); board.PlaceTile(3); // EXSL (wrong)

            Assert.IsFalse(board.PlaceTile(4));
        }

        [Test]
        public void RemoveFromSlot_ReturnsTileToGrid_AndNextTileFillsTheGap()
        {
            var board = SoleBoard();
            board.PlaceTile(2); board.PlaceTile(1); board.PlaceTile(3); // S X L

            Assert.IsTrue(board.RemoveFromSlot(1));
            Assert.AreEqual("S_L_", board.CurrentAttempt());
            Assert.IsNull(board.SlotOfTile(1));

            board.PlaceTile(4); // O goes to the gap
            Assert.AreEqual("SOL_", board.CurrentAttempt());
        }

        [Test]
        public void RemoveFromSlot_EmptySlot_ReturnsFalse()
        {
            Assert.IsFalse(SoleBoard().RemoveFromSlot(0));
        }

        [Test]
        public void CorrectAnswer_SolvesBoard_OnlyOnce()
        {
            var board = SoleBoard();
            var solvedCount = 0;
            board.Solved += () => solvedCount++;

            board.PlaceTile(5); board.PlaceTile(4); board.PlaceTile(3); board.PlaceTile(0); // S O L E

            Assert.IsTrue(board.IsSolved);
            Assert.AreEqual(1, solvedCount);
        }

        [Test]
        public void DuplicateLetters_AreInterchangeable()
        {
            var board = new WordBoard("ss", new[] { 'S', 'S', 'A' });

            board.PlaceTile(1); board.PlaceTile(0);

            Assert.IsTrue(board.IsSolved);
        }

        [Test]
        public void WrongFullAnswer_DoesNothing_AndCanBeCorrected()
        {
            var board = SoleBoard();
            var solved = false;
            board.Solved += () => solved = true;
            board.PlaceTile(2); board.PlaceTile(4); board.PlaceTile(3); board.PlaceTile(1); // S O L X

            Assert.IsTrue(board.IsFull);
            Assert.IsFalse(board.IsSolved);

            board.RemoveFromSlot(3);
            board.PlaceTile(0);

            Assert.IsTrue(solved);
        }

        [Test]
        public void AccentedLetters_AreKept()
        {
            var board = new WordBoard("caffè", new[] { 'C', 'A', 'F', 'F', 'È', 'E' });

            Assert.AreEqual("CAFFÈ", board.Answer);
            board.PlaceTile(0); board.PlaceTile(1); board.PlaceTile(2); board.PlaceTile(3); board.PlaceTile(5); // CAFFE
            Assert.IsFalse(board.IsSolved);

            board.RemoveFromSlot(4);
            board.PlaceTile(4); // È
            Assert.IsTrue(board.IsSolved);
        }

        [Test]
        public void Changed_IsRaisedOnPlaceAndRemove()
        {
            var board = SoleBoard();
            var changes = 0;
            board.Changed += () => changes++;

            board.PlaceTile(2);
            board.RemoveFromSlot(0);
            board.RemoveFromSlot(0); // nothing to remove

            Assert.AreEqual(2, changes);
        }

        [Test]
        public void ActionsOnSolvedBoard_Throw()
        {
            var board = new WordBoard("a", new[] { 'A', 'B' });
            board.PlaceTile(0);

            Assert.Throws<InvalidOperationException>(() => board.PlaceTile(1));
            Assert.Throws<InvalidOperationException>(() => board.RemoveFromSlot(0));
        }

        [Test]
        public void Constructor_RejectsTilesThatCannotSpellTheAnswer()
        {
            Assert.Throws<ArgumentException>(() => new WordBoard("sole", new[] { 'S', 'O', 'L' }));
            Assert.Throws<ArgumentException>(() => new WordBoard("caffè", new[] { 'C', 'A', 'F', 'F', 'E' }));
        }

        [Test]
        public void InvalidIndex_Throws()
        {
            var board = SoleBoard();

            Assert.Throws<ArgumentOutOfRangeException>(() => board.PlaceTile(6));
            Assert.Throws<ArgumentOutOfRangeException>(() => board.RemoveFromSlot(-1));
        }
    }
}
