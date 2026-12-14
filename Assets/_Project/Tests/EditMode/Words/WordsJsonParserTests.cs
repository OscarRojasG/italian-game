using System.IO;
using System.Linq;
using ItalianGame.Core.Words;
using NUnit.Framework;

namespace ItalianGame.Core.Tests.Words
{
    public class WordsJsonParserTests
    {
        private const string ValidJson = @"{
          ""buildId"": ""2026-12-12T18:39:51"",
          ""words"": {
            ""accendere"": {
              ""word"": ""accendere"",
              ""categories"": [""acciones""],
              ""definitions"": [
                { ""text"": ""far bruciare"", ""word_es"": ""encender"", ""text_es"": ""hacer arder"", ""pos"": ""v.tr."", ""usage"": ""FO"" },
                { ""text"": ""mettere in funzione"", ""word_es"": ""encender"", ""text_es"": ""poner en funcionamiento"" }
              ]
            },
            ""caffè"": {
              ""word"": ""caffè"",
              ""definitions"": [ { ""text"": ""bevanda"", ""word_es"": ""café"", ""text_es"": ""bebida"" } ]
            }
          }
        }";

        [Test]
        public void Parse_ValidJson_ReadsAllWords()
        {
            var db = WordsJsonParser.Parse(ValidJson);

            CollectionAssert.AreEquivalent(new[] { "accendere", "caffè" }, db.All.Select(w => w.Word));
        }

        [Test]
        public void Parse_ValidJson_ReadsDefinitionFields()
        {
            var db = WordsJsonParser.Parse(ValidJson);
            var accendere = db.All.Single(w => w.Word == "accendere");

            Assert.AreEqual(2, accendere.Definitions.Count);
            Assert.AreEqual("far bruciare", accendere.Definitions[0].Text);
            Assert.AreEqual("encender", accendere.Definitions[0].WordEs);
            Assert.AreEqual("hacer arder", accendere.Definitions[0].TextEs);
        }

        [Test]
        public void Parse_KeepsAccents()
        {
            var db = WordsJsonParser.Parse(ValidJson);

            Assert.IsTrue(db.All.Any(w => w.Word == "caffè"));
        }

        [TestCase("")]
        [TestCase("not json")]
        [TestCase("{}")]
        [TestCase(@"{ ""words"": [] }")]
        [TestCase(@"{ ""words"": { ""a"": { ""word"": ""a"", ""definitions"": [] } } }")]
        [TestCase(@"{ ""words"": { ""a"": { ""word"": ""b"", ""definitions"": [ { ""text"": ""t"", ""word_es"": ""w"", ""text_es"": ""e"" } ] } } }")]
        [TestCase(@"{ ""words"": { ""a"": { ""word"": ""a"", ""definitions"": [ { ""text"": ""t"", ""word_es"": ""w"" } ] } } }")]
        [TestCase(@"{ ""words"": { ""a"": { ""word"": ""a"", ""definitions"": [ { ""text"": """", ""word_es"": ""w"", ""text_es"": ""e"" } ] } } }")]
        public void Parse_InvalidJson_ThrowsFormatException(string json)
        {
            Assert.Throws<WordDataFormatException>(() => WordsJsonParser.Parse(json));
        }

        /// <summary>
        /// Smoke test over the real data file shipped with the game: if words.json
        /// is replaced by a broken version, this test fails.
        /// </summary>
        [Test]
        public void Parse_RealWordsFile_Succeeds()
        {
            var path = Path.Combine("Assets", "_Project", "Data", "words.json");
            var db = WordsJsonParser.Parse(File.ReadAllText(path));

            Assert.Greater(db.All.Count, 0);
        }
    }
}
