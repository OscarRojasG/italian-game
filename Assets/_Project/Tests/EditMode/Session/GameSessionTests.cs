using System;
using System.IO;
using System.Linq;
using ItalianGame.Core.Board;
using ItalianGame.Core.Rosco;
using ItalianGame.Core.Session;
using ItalianGame.Core.Words;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Session
{
    public class GameSessionTests
    {
        private static WordEntry Word(string word) =>
            new WordEntry(word, new[] { new Definition("it", "es", "es") });

        private static GameSession NewSession() =>
            GameSession.Create(
                new WordDatabase(new[] { Word("acqua"), Word("bar"), Word("casa") }),
                new[] { new LetterRule('A', LetterMode.StartsWith), new LetterRule('B', LetterMode.StartsWith), new LetterRule('C', LetterMode.StartsWith) },
                new Random(1));

        /// <summary>Taps the grid tiles that spell the answer, in order.</summary>
        private static void Solve(WordBoard board)
        {
            foreach (var letter in board.Answer)
            {
                var tile = Enumerable.Range(0, board.Tiles.Count)
                    .First(i => board.Tiles[i] == letter && board.SlotOfTile(i) == null);
                board.PlaceTile(tile);
            }
        }

        [Test]
        public void EachItem_HasItsOwnBoard_ForItsWord()
        {
            var session = NewSession();

            foreach (var item in session.Rosco.Items)
            {
                var board = session.BoardFor(item);
                Assert.AreEqual(item.Word.Word.ToUpperInvariant(), board.Answer);
                Assert.AreEqual(GameSession.GridSize, board.Tiles.Count);
            }
        }

        [Test]
        public void PartialBoard_IsKept_WhenSwipingAwayAndBack()
        {
            var session = NewSession();
            session.CurrentBoard.PlaceTile(0);
            var attempt = session.CurrentBoard.CurrentAttempt();

            session.Rosco.MoveNext();
            session.Rosco.MovePrevious();

            Assert.AreEqual(attempt, session.CurrentBoard.CurrentAttempt());
        }

        [Test]
        public void SolvingCurrentBoard_CompletesItem_AndAdvances()
        {
            var session = NewSession();

            Solve(session.CurrentBoard);

            Assert.IsTrue(session.Rosco.Items[0].IsCompleted);
            Assert.AreEqual('B', session.Rosco.Current.Letter);
        }

        [Test]
        public void SolvingEveryBoard_FinishesGame()
        {
            var session = NewSession();
            var finished = false;
            session.Rosco.Finished += () => finished = true;

            for (var i = 0; i < 3; i++)
                Solve(session.CurrentBoard);

            Assert.IsTrue(finished);
            Assert.IsTrue(session.Rosco.AllCompleted);
        }

        [Test]
        public void FillerLetters_ComeFromRoscoLetters()
        {
            var session = NewSession();

            foreach (var item in session.Rosco.Items)
            {
                var board = session.BoardFor(item);
                var fillers = board.Tiles.ToList();
                foreach (var c in board.Answer) fillers.Remove(c);
                Assert.IsTrue(fillers.All(c => "ABC".Contains(c)), $"board {item.Letter}: {new string(fillers.ToArray())}");
            }
        }

        [Test]
        public void RealData_AllBoardsFitTheGrid()
        {
            var db = WordsJsonParser.Parse(File.ReadAllText(Path.Combine("Assets", "_Project", "Data", "words.json")));

            var tooLong = db.All.Where(w => w.Word.Length > GameSession.GridSize).Select(w => w.Word).ToList();

            CollectionAssert.IsEmpty(tooLong);
        }
    }
}
