using System;
using System.Linq;
using ItalianGame.Core.Words;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Words
{
    public class WordDatabaseTests
    {
        private static WordEntry Word(string word) =>
            new WordEntry(word, new[] { new Definition("it", "es-word", "es-text") });

        private static string[] Words(System.Collections.Generic.IEnumerable<WordEntry> entries) =>
            entries.Select(w => w.Word).ToArray();

        private WordDatabase _db;

        [SetUp]
        public void SetUp()
        {
            _db = new WordDatabase(new[] { Word("acqua"), Word("banana"), Word("ghiaccio"), Word("zucchero"), Word("pizza"), Word("caffè") });
        }

        [Test]
        public void StartingWith_ReturnsWordsWithThatFirstLetter()
        {
            CollectionAssert.AreEquivalent(new[] { "acqua" }, Words(_db.StartingWith('A')));
        }

        [Test]
        public void StartingWith_IsCaseInsensitive()
        {
            CollectionAssert.AreEquivalent(Words(_db.StartingWith('Z')), Words(_db.StartingWith('z')));
        }

        [Test]
        public void Containing_ExcludesWordsStartingWithTheLetter()
        {
            // "zucchero" starts with Z, so it is not a "contiene la Z" word.
            CollectionAssert.AreEquivalent(new[] { "pizza" }, Words(_db.Containing('Z')));
        }

        [Test]
        public void Containing_ListsEachWordOnce_EvenWithRepeatedLetter()
        {
            // "banana" has three A's.
            CollectionAssert.AreEquivalent(new[] { "banana", "ghiaccio", "pizza", "caffè" }, Words(_db.Containing('A')));
        }

        [Test]
        public void Containing_TreatsAccentedLettersAsDistinct()
        {
            CollectionAssert.AreEquivalent(new[] { "caffè" }, Words(_db.Containing('è')));
            CollectionAssert.DoesNotContain(Words(_db.Containing('E')), "caffè");
        }

        [Test]
        public void UnknownLetter_ReturnsEmpty()
        {
            Assert.IsEmpty(_db.StartingWith('K'));
            Assert.IsEmpty(_db.Containing('K'));
        }

        [Test]
        public void Constructor_RejectsDuplicateWords()
        {
            Assert.Throws<ArgumentException>(() => new WordDatabase(new[] { Word("acqua"), Word("acqua") }));
        }

        [Test]
        public void WordEntry_RejectsEmptyDefinitions()
        {
            Assert.Throws<ArgumentException>(() => new WordEntry("acqua", Array.Empty<Definition>()));
        }
    }
}
