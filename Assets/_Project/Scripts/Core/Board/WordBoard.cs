using System;
using System.Collections.Generic;
using System.Linq;

namespace ItalianGame.Core.Board
{
    /// <summary>
    /// The puzzle for one word: a grid of letter tiles and a row of empty slots.
    /// Tiles keep a fixed position in the grid (identified by index); placing a
    /// tile puts it in the first empty slot, and removing it sends it back to
    /// its grid position. A wrong full answer does nothing (except raising
    /// <see cref="NearMiss"/> when it was close): the player removes tiles and
    /// retries. All letters are uppercase.
    /// </summary>
    public sealed class WordBoard
    {
        private readonly int?[] _slotTiles; // slot index → tile index (null = empty)
        private readonly int?[] _tileSlots; // tile index → slot index (null = in the grid)

        /// <summary>The correct word, uppercase (e.g. "CAFFÈ").</summary>
        public string Answer { get; }

        /// <summary>Letter of each tile, in grid order.</summary>
        public IReadOnlyList<char> Tiles { get; }

        public int SlotCount => _slotTiles.Length;
        public bool IsFull => _slotTiles.All(t => t != null);
        public bool IsSolved { get; private set; }

        /// <summary>Raised after any tile is placed or removed.</summary>
        public event Action Changed;

        /// <summary>Raised once, when the slots spell <see cref="Answer"/>.</summary>
        public event Action Solved;

        /// <summary>
        /// Raised each time the slots become full with a wrong answer that is
        /// close to the right one (see <see cref="IsNearMiss"/>).
        /// </summary>
        public event Action NearMiss;

        /// <param name="answer">The word to build (converted to uppercase).</param>
        /// <param name="tiles">Grid letters; must include every letter of the answer.</param>
        public WordBoard(string answer, IEnumerable<char> tiles)
        {
            if (string.IsNullOrEmpty(answer))
                throw new ArgumentException("Answer cannot be empty.", nameof(answer));
            if (tiles == null) throw new ArgumentNullException(nameof(tiles));

            Answer = answer.ToUpperInvariant();
            Tiles = tiles.Select(char.ToUpperInvariant).ToList().AsReadOnly();

            if (!CanSpell(Tiles, Answer))
                throw new ArgumentException($"Tiles cannot spell '{Answer}'.", nameof(tiles));

            _slotTiles = new int?[Answer.Length];
            _tileSlots = new int?[Tiles.Count];
        }

        /// <summary>Tile in the slot, or null if the slot is empty.</summary>
        public int? TileInSlot(int slotIndex)
        {
            CheckIndex(slotIndex, SlotCount, nameof(slotIndex));
            return _slotTiles[slotIndex];
        }

        /// <summary>Slot holding the tile, or null if the tile is in the grid.</summary>
        public int? SlotOfTile(int tileIndex)
        {
            CheckIndex(tileIndex, Tiles.Count, nameof(tileIndex));
            return _tileSlots[tileIndex];
        }

        /// <summary>Moves a grid tile to the first empty slot (tap on the grid).</summary>
        /// <returns>False if the tile is already placed or every slot is full.</returns>
        public bool PlaceTile(int tileIndex)
        {
            CheckIndex(tileIndex, Tiles.Count, nameof(tileIndex));
            EnsureNotSolved();

            if (_tileSlots[tileIndex] != null) return false;

            var slot = Array.FindIndex(_slotTiles, t => t == null);
            if (slot < 0) return false;

            _slotTiles[slot] = tileIndex;
            _tileSlots[tileIndex] = slot;
            Changed?.Invoke();

            if (IsFull)
            {
                if (CurrentAttempt() == Answer)
                {
                    IsSolved = true;
                    Solved?.Invoke();
                }
                else if (IsNearMiss(CorrectSlotCount(), Answer.Length))
                {
                    NearMiss?.Invoke();
                }
            }
            return true;
        }

        /// <summary>Sends the tile in a slot back to the grid (tap on a slot).</summary>
        /// <returns>False if the slot was already empty.</returns>
        public bool RemoveFromSlot(int slotIndex)
        {
            CheckIndex(slotIndex, SlotCount, nameof(slotIndex));
            EnsureNotSolved();

            var tile = _slotTiles[slotIndex];
            if (tile == null) return false;

            _slotTiles[slotIndex] = null;
            _tileSlots[tile.Value] = null;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Letters currently in the slots; empty slots shown as '_'.</summary>
        public string CurrentAttempt() =>
            new string(_slotTiles.Select(t => t == null ? '_' : Tiles[t.Value]).ToArray());

        /// <summary>Slots holding the right letter in the right position.</summary>
        public int CorrectSlotCount()
        {
            var count = 0;
            for (var i = 0; i < _slotTiles.Length; i++)
            {
                var tile = _slotTiles[i];
                if (tile != null && Tiles[tile.Value] == Answer[i]) count++;
            }
            return count;
        }

        /// <summary>
        /// A wrong answer is "almost right" when at most ⌊length / 5⌋ letters are
        /// misplaced (e.g. 10 letters → at least 8 correct). Words shorter than
        /// 5 letters never qualify: any mistake there is a big one.
        /// </summary>
        public static bool IsNearMiss(int correctSlots, int wordLength) =>
            correctSlots < wordLength && correctSlots >= wordLength - wordLength / 5;

        private static bool CanSpell(IEnumerable<char> tiles, string word)
        {
            var available = tiles.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            return word.GroupBy(c => c).All(g => available.TryGetValue(g.Key, out var n) && n >= g.Count());
        }

        private static void CheckIndex(int index, int count, string name)
        {
            if (index < 0 || index >= count)
                throw new ArgumentOutOfRangeException(name, index, $"Must be between 0 and {count - 1}.");
        }

        private void EnsureNotSolved()
        {
            if (IsSolved)
                throw new InvalidOperationException("The board is already solved.");
        }
    }
}
