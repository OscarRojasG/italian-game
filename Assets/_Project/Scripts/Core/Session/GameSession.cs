using System;
using System.Collections.Generic;
using System.Linq;
using ItalianGame.Core.Board;
using ItalianGame.Core.Rosco;
using ItalianGame.Core.Words;

namespace ItalianGame.Core.Session
{
    /// <summary>
    /// One complete game: the rosco plus one board per letter. Boards are
    /// created up front and kept for the whole game, so partially filled slots
    /// survive swiping away and back. Solving the current board completes its
    /// rosco item (which auto-advances).
    /// </summary>
    public sealed class GameSession
    {
        public const int GridSize = 16;

        private readonly Dictionary<RoscoItem, WordBoard> _boards;

        public RoscoGame Rosco { get; }
        public WordBoard CurrentBoard => _boards[Rosco.Current];

        public GameSession(RoscoGame rosco, IReadOnlyDictionary<RoscoItem, WordBoard> boards)
        {
            Rosco = rosco ?? throw new ArgumentNullException(nameof(rosco));
            if (boards == null) throw new ArgumentNullException(nameof(boards));

            _boards = new Dictionary<RoscoItem, WordBoard>();
            foreach (var item in rosco.Items)
            {
                if (!boards.TryGetValue(item, out var board) || board == null)
                    throw new ArgumentException($"Missing board for letter '{item.Letter}'.", nameof(boards));
                if (board.Answer != item.Word.Word.ToUpperInvariant())
                    throw new ArgumentException($"Board for '{item.Letter}' does not match '{item.Word}'.", nameof(boards));

                _boards[item] = board;
                board.Solved += () => OnBoardSolved(item);
            }
        }

        /// <summary>Starts a new random game.</summary>
        /// <param name="rules">Rosco letters; also used as the filler alphabet for the grids.</param>
        public static GameSession Create(WordDatabase database, IReadOnlyList<LetterRule> rules, Random random)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));

            var rosco = RoscoGenerator.Generate(database, rules, random);
            var alphabet = rules.Select(r => r.Letter).ToList();
            var boards = rosco.Items.ToDictionary(
                item => item,
                item => WordBoardGenerator.Generate(item.Word.Word, alphabet, GridSize, random));

            return new GameSession(rosco, boards);
        }

        public WordBoard BoardFor(RoscoItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            return _boards.TryGetValue(item, out var board)
                ? board
                : throw new ArgumentException("Item is not part of this game.", nameof(item));
        }

        private void OnBoardSolved(RoscoItem item)
        {
            if (Rosco.Current != item)
                throw new InvalidOperationException($"Board '{item.Letter}' was solved while not current.");

            Rosco.CompleteCurrent();
        }
    }
}
