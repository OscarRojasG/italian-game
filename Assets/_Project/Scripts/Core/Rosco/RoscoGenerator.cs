using System;
using System.Collections.Generic;
using System.Linq;
using ItalianGame.Core.Words;

namespace ItalianGame.Core.Rosco
{
    /// <summary>Builds a new random <see cref="RoscoGame"/> from the word database.</summary>
    public static class RoscoGenerator
    {
        /// <param name="random">Injected so tests (or a future "daily rosco") can use a fixed seed.</param>
        /// <exception cref="InvalidOperationException">A letter has no available word.</exception>
        public static RoscoGame Generate(WordDatabase database, IReadOnlyList<LetterRule> rules, Random random)
        {
            if (database == null) throw new ArgumentNullException(nameof(database));
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (rules.Count == 0)
                throw new ArgumentException("At least one letter rule is required.", nameof(rules));
            if (rules.Contains(null))
                throw new ArgumentException("Rules cannot contain null.", nameof(rules));

            var repeated = rules.GroupBy(r => r.Letter).FirstOrDefault(g => g.Count() > 1);
            if (repeated != null)
                throw new ArgumentException($"Letter '{repeated.Key}' appears more than once.", nameof(rules));

            // Letters with fewer candidates pick first, so they are not left
            // without options when another letter takes a shared word
            // (e.g. "pizza" is valid for both P and Z). OrderBy is stable.
            var byScarcity = rules
                .Select(rule => (rule, candidates: CandidatesFor(database, rule)))
                .OrderBy(x => x.candidates.Count)
                .ToList();

            var usedWords = new HashSet<string>();
            var chosen = new Dictionary<char, RoscoItem>();

            foreach (var (rule, candidates) in byScarcity)
            {
                var available = candidates.Where(c => !usedWords.Contains(c.word.Word)).ToList();
                if (available.Count == 0)
                    throw new InvalidOperationException($"No available word for letter '{rule.Letter}' ({rule.Mode}).");

                var (word, kind) = available[random.Next(available.Count)];
                var definition = word.Definitions[random.Next(word.Definitions.Count)];

                usedWords.Add(word.Word);
                chosen[rule.Letter] = new RoscoItem(rule.Letter, kind, word, definition);
            }

            // Back to the configured rosco order.
            return new RoscoGame(rules.Select(r => chosen[r.Letter]));
        }

        private static List<(WordEntry word, ClueKind kind)> CandidatesFor(WordDatabase database, LetterRule rule)
        {
            var candidates = database.StartingWith(rule.Letter)
                .Select(w => (w, ClueKind.StartsWith))
                .ToList();

            if (rule.Mode == LetterMode.StartsWithOrContains)
                candidates.AddRange(database.Containing(rule.Letter).Select(w => (w, ClueKind.Contains)));

            return candidates;
        }
    }
}
