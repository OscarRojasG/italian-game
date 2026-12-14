using System;
using System.Collections.Generic;
using System.Linq;
using ItalianGame.Core.Rosco;
using ItalianGame.Core.Words;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Rosco
{
    public class RoscoGameTests
    {
        /// <summary>A game with one item per letter, e.g. "ABCD".</summary>
        private static RoscoGame Game(string letters) =>
            new RoscoGame(letters.Select(c =>
            {
                var definition = new Definition("it", "es-word", "es-text");
                var word = new WordEntry(char.ToLowerInvariant(c) + "word", new[] { definition });
                return new RoscoItem(c, ClueKind.StartsWith, word, definition);
            }));

        private static void Complete(RoscoGame game, char letter)
        {
            while (game.Current.Letter != letter) game.MoveNext();
            game.CompleteCurrent();
        }

        [Test]
        public void StartsAtFirstLetter()
        {
            Assert.AreEqual('A', Game("ABCD").Current.Letter);
        }

        [Test]
        public void MoveNext_AdvancesInOrder()
        {
            var game = Game("ABCD");

            Assert.IsTrue(game.MoveNext());
            Assert.AreEqual('B', game.Current.Letter);
        }

        [Test]
        public void MoveNext_FromLast_WrapsToFirst()
        {
            var game = Game("ABC");
            game.MoveNext();
            game.MoveNext();

            game.MoveNext();

            Assert.AreEqual('A', game.Current.Letter);
        }

        [Test]
        public void MovePrevious_FromFirst_WrapsToLast()
        {
            var game = Game("ABC");

            game.MovePrevious();

            Assert.AreEqual('C', game.Current.Letter);
        }

        [Test]
        public void Navigation_SkipsCompletedItems()
        {
            var game = Game("ABCD");
            Complete(game, 'B'); // now at C
            Complete(game, 'D'); // wraps, now at A

            Assert.AreEqual('A', game.Current.Letter);
            game.MoveNext();
            Assert.AreEqual('C', game.Current.Letter);
            game.MovePrevious();
            Assert.AreEqual('A', game.Current.Letter);
        }

        [Test]
        public void Move_WithSinglePendingItem_ReturnsFalseAndStays()
        {
            var game = Game("AB");
            game.CompleteCurrent(); // A done, now at B
            var raised = false;
            game.CurrentChanged += _ => raised = true;

            Assert.IsFalse(game.MoveNext());
            Assert.IsFalse(game.MovePrevious());
            Assert.AreEqual('B', game.Current.Letter);
            Assert.IsFalse(raised);
        }

        [Test]
        public void CompleteCurrent_MarksItemAndAutoAdvances()
        {
            var game = Game("ABC");
            RoscoItem changedTo = null;
            game.CurrentChanged += item => changedTo = item;

            game.CompleteCurrent();

            Assert.IsTrue(game.Items[0].IsCompleted);
            Assert.AreEqual('B', game.Current.Letter);
            Assert.AreSame(game.Current, changedTo);
            Assert.AreEqual(2, game.PendingCount);
        }

        [Test]
        public void CompletingLastPendingItem_FinishesGame()
        {
            var game = Game("AB");
            var finishedCount = 0;
            game.Finished += () => finishedCount++;

            game.CompleteCurrent();
            game.CompleteCurrent();

            Assert.AreEqual(1, finishedCount);
            Assert.IsTrue(game.IsFinished);
            Assert.IsTrue(game.AllCompleted);
            Assert.IsFalse(game.GaveUp);
        }

        [Test]
        public void GiveUp_FinishesGame_KeepingItemStatus()
        {
            var game = Game("ABC");
            var finished = false;
            game.Finished += () => finished = true;
            game.CompleteCurrent();

            game.GiveUp();

            Assert.IsTrue(finished);
            Assert.IsTrue(game.IsFinished);
            Assert.IsTrue(game.GaveUp);
            CollectionAssert.AreEqual(new[] { true, false, false }, game.Items.Select(i => i.IsCompleted));
        }

        [Test]
        public void ActionsAfterFinish_Throw()
        {
            var game = Game("AB");
            game.GiveUp();

            Assert.Throws<InvalidOperationException>(() => game.MoveNext());
            Assert.Throws<InvalidOperationException>(() => game.MovePrevious());
            Assert.Throws<InvalidOperationException>(() => game.CompleteCurrent());
            Assert.Throws<InvalidOperationException>(() => game.GiveUp());
        }

        [Test]
        public void Constructor_RejectsEmptyList()
        {
            Assert.Throws<ArgumentException>(() => new RoscoGame(new List<RoscoItem>()));
        }
    }
}
