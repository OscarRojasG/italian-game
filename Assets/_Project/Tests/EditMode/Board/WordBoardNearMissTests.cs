using ItalianGame.Core.Board;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Board
{
    public class WordBoardNearMissTests
    {
        /// <summary>Places tiles in the given order and counts NearMiss events.</summary>
        private static int NearMissesAfterPlacing(WordBoard board, params int[] tileOrder)
        {
            var count = 0;
            board.NearMiss += () => count++;
            foreach (var tile in tileOrder) board.PlaceTile(tile);
            return count;
        }

        [TestCase(10, 8, ExpectedResult = true)]  // 10 letters: up to 2 wrong
        [TestCase(10, 7, ExpectedResult = false)]
        [TestCase(5, 4, ExpectedResult = true)]   // 5 letters: up to 1 wrong
        [TestCase(5, 3, ExpectedResult = false)]
        [TestCase(4, 3, ExpectedResult = false)]  // under 5 letters: never
        [TestCase(13, 11, ExpectedResult = true)] // 13 letters: up to 2 wrong
        [TestCase(13, 10, ExpectedResult = false)]
        [TestCase(10, 10, ExpectedResult = false)] // fully correct is not a "miss"
        public bool IsNearMiss_FollowsFormula(int length, int correct) =>
            WordBoard.IsNearMiss(correct, length);

        [Test]
        public void TwoSwappedLettersInTenLetterWord_RaisesNearMiss()
        {
            // Tiles in answer order: A R C O B A L E N O (indexes 0..9).
            var board = new WordBoard("arcobaleno", "ARCOBALENO".ToCharArray());

            // "RACOBALENO": 8 of 10 correct.
            Assert.AreEqual(1, NearMissesAfterPlacing(board, 1, 0, 2, 3, 4, 5, 6, 7, 8, 9));
            Assert.AreEqual(8, board.CorrectSlotCount());
            Assert.IsFalse(board.IsSolved);
        }

        [Test]
        public void FourMisplacedLettersInTenLetterWord_DoesNotRaiseNearMiss()
        {
            var board = new WordBoard("arcobaleno", "ARCOBALENO".ToCharArray());

            // "RAOCBALENO": 6 of 10 correct.
            Assert.AreEqual(0, NearMissesAfterPlacing(board, 1, 0, 3, 2, 4, 5, 6, 7, 8, 9));
        }

        [Test]
        public void WrongAccent_CountsAsWrongLetter()
        {
            // Tiles: C A F F E È → "CAFFE" has 4 of 5 correct.
            var board = new WordBoard("caffè", new[] { 'C', 'A', 'F', 'F', 'E', 'È' });

            Assert.AreEqual(1, NearMissesAfterPlacing(board, 0, 1, 2, 3, 4));
        }

        [Test]
        public void CorrectAnswer_DoesNotRaiseNearMiss()
        {
            var board = new WordBoard("arcobaleno", "ARCOBALENO".ToCharArray());

            Assert.AreEqual(0, NearMissesAfterPlacing(board, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9));
            Assert.IsTrue(board.IsSolved);
        }

        [Test]
        public void NearMiss_IsRaisedAgain_EachTimeTheSlotsFillUp()
        {
            var board = new WordBoard("arcobaleno", "ARCOBALENO".ToCharArray());
            var count = 0;
            board.NearMiss += () => count++;
            foreach (var tile in new[] { 1, 0, 2, 3, 4, 5, 6, 7, 8, 9 }) board.PlaceTile(tile);

            board.RemoveFromSlot(9); // not full: no event
            board.PlaceTile(9);      // full again with the same near miss

            Assert.AreEqual(2, count);
        }
    }
}
