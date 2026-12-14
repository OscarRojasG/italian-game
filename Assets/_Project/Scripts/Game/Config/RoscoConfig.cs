using System;
using System.Collections.Generic;
using System.Linq;
using ItalianGame.Core.Rosco;
using UnityEngine;

namespace ItalianGame.Game.Config
{
    /// <summary>
    /// Editable list of the rosco letters (in play order) and how each one picks
    /// its word. Create it with Assets → Create → Italian Game → Rosco Config;
    /// a new asset already holds the default 21-letter Italian rosco.
    /// </summary>
    [CreateAssetMenu(fileName = "RoscoConfig", menuName = "Italian Game/Rosco Config")]
    public sealed class RoscoConfig : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            [Tooltip("A single letter, e.g. \"A\".")]
            public string letter;
            public LetterMode mode;

            public Entry(string letter, LetterMode mode)
            {
                this.letter = letter;
                this.mode = mode;
            }
        }

        [SerializeField] private Entry[] letters = DefaultLetters();

        /// <summary>Converts the asset into Core rules (throws if an entry is invalid).</summary>
        public IReadOnlyList<LetterRule> ToRules() =>
            letters.Select(e => new LetterRule(ParseLetter(e.letter), e.mode)).ToList();

        private static char ParseLetter(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length != 1)
                throw new InvalidOperationException($"Rosco letter '{text}' must be exactly one character.");
            return text[0];
        }

        private static Entry[] DefaultLetters()
        {
            const string rosco = "ABCDEFGHILMNOPQRSTUVZ"; // Italian alphabet: no J, K, W, X, Y
            const string withContains = "HQZ";
            return rosco
                .Select(c => new Entry(c.ToString(),
                    withContains.Contains(c) ? LetterMode.StartsWithOrContains : LetterMode.StartsWith))
                .ToArray();
        }

        private void OnValidate()
        {
            try
            {
                var rules = ToRules();
                var repeated = rules.GroupBy(r => r.Letter).FirstOrDefault(g => g.Count() > 1);
                if (repeated != null)
                    Debug.LogWarning($"{name}: letter '{repeated.Key}' appears more than once.", this);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"{name}: {e.Message}", this);
            }
        }
    }
}
