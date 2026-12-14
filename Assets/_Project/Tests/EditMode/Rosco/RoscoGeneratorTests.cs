using System;
using System.IO;
using System.Linq;
using ItalianGame.Core.Rosco;
using ItalianGame.Core.Words;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Rosco
{
    public class RoscoGeneratorTests
    {
        private static WordEntry Word(string word, int definitions = 1) =>
            new WordEntry(word, Enumerable.Range(0, definitions).Select(i => new Definition($"it{i}", "es", $"es{i}")));

        private static LetterRule Starts(char c) => new LetterRule(c, LetterMode.StartsWith);
        private static LetterRule StartsOrContains(char c) => new LetterRule(c, LetterMode.StartsWithOrContains);

        [Test]
        public void Generate_CreatesOneItemPerRule_InConfiguredOrder()
        {
            var db = new WordDatabase(new[] { Word("acqua"), Word("banana"), Word("casa") });

            var game = RoscoGenerator.Generate(db, new[] { Starts('A'), Starts('B'), Starts('C') }, new Random(1));

            CollectionAssert.AreEqual(new[] { 'A', 'B', 'C' }, game.Items.Select(i => i.Letter));
            CollectionAssert.AreEqual(new[] { "acqua", "banana", "casa" }, game.Items.Select(i => i.Word.Word));
            Assert.IsTrue(game.Items.All(i => i.Kind == ClueKind.StartsWith));
        }

        [Test]
        public void StartsWithMode_NeverUsesContainedWords()
        {
            // "pizza" contains Z but there is no word starting with Z.
            var db = new WordDatabase(new[] { Word("pizza") });

            Assert.Throws<InvalidOperationException>(() =>
                RoscoGenerator.Generate(db, new[] { Starts('Z') }, new Random(1)));
        }

        [Test]
        public void StartsWithOrContainsMode_UsesContainedWords_WithContainsKind()
        {
            var db = new WordDatabase(new[] { Word("ghiaccio") });

            var game = RoscoGenerator.Generate(db, new[] { StartsOrContains('H') }, new Random(1));

            Assert.AreEqual("ghiaccio", game.Items[0].Word.Word);
            Assert.AreEqual(ClueKind.Contains, game.Items[0].Kind);
        }

        [Test]
        public void StartsWithOrContainsMode_StartingWord_HasStartsWithKind()
        {
            var db = new WordDatabase(new[] { Word("zucchero") });

            var game = RoscoGenerator.Generate(db, new[] { StartsOrContains('Z') }, new Random(1));

            Assert.AreEqual(ClueKind.StartsWith, game.Items[0].Kind);
        }

        [Test]
        public void SharedWord_IsUsedOnlyOnce_ScarceLetterChoosesFirst()
        {
            // Z can only be "pizza"; P could be "pizza" or "pane".
            var db = new WordDatabase(new[] { Word("pizza"), Word("pane") });

            for (var seed = 0; seed < 20; seed++)
            {
                var game = RoscoGenerator.Generate(db, new[] { Starts('P'), StartsOrContains('Z') }, new Random(seed));

                Assert.AreEqual("pane", game.Items[0].Word.Word, $"seed {seed}");
                Assert.AreEqual("pizza", game.Items[1].Word.Word, $"seed {seed}");
            }
        }

        [Test]
        public void ChosenDefinition_BelongsToChosenWord()
        {
            var db = new WordDatabase(new[] { Word("accendere", definitions: 2) });

            for (var seed = 0; seed < 20; seed++)
            {
                var item = RoscoGenerator.Generate(db, new[] { Starts('A') }, new Random(seed)).Items[0];
                CollectionAssert.Contains(item.Word.Definitions, item.Definition);
            }
        }

        [Test]
        public void SameSeed_GeneratesSameRosco()
        {
            var db = new WordDatabase(new[] { Word("acqua"), Word("aceto"), Word("alba"), Word("bagno"), Word("birra") });
            var rules = new[] { Starts('A'), Starts('B') };

            var first = RoscoGenerator.Generate(db, rules, new Random(42));
            var second = RoscoGenerator.Generate(db, rules, new Random(42));

            CollectionAssert.AreEqual(first.Items.Select(i => i.Word.Word), second.Items.Select(i => i.Word.Word));
        }

        [Test]
        public void RepeatedLetterInRules_Throws()
        {
            var db = new WordDatabase(new[] { Word("acqua") });

            Assert.Throws<ArgumentException>(() =>
                RoscoGenerator.Generate(db, new[] { Starts('A'), Starts('a') }, new Random(1)));
        }

        /// <summary>
        /// The real words.json with the default 21-letter rosco must always
        /// produce a valid game without repeated words.
        /// </summary>
        [Test]
        public void RealData_DefaultRosco_GeneratesValidGames()
        {
            var db = WordsJsonParser.Parse(File.ReadAllText(Path.Combine("Assets", "_Project", "Data", "words.json")));
            var rules = "ABCDEFGHILMNOPQRSTUVZ"
                .Select(c => "HQZ".Contains(c) ? StartsOrContains(c) : Starts(c))
                .ToList();

            for (var seed = 0; seed < 100; seed++)
            {
                var game = RoscoGenerator.Generate(db, rules, new Random(seed));

                Assert.AreEqual(21, game.Items.Count);
                Assert.AreEqual(21, game.Items.Select(i => i.Word.Word).Distinct().Count(), $"repeated word, seed {seed}");
            }
        }
    }
}
