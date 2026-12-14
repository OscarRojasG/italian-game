using System;
using System.Collections.Generic;
using System.Linq;

namespace ItalianGame.Core.Rosco
{
    /// <summary>
    /// State of one game: the rosco items, which one is current, and the rules
    /// for moving between them. Navigation is circular in both directions and
    /// skips completed items.
    /// </summary>
    public sealed class RoscoGame
    {
        public IReadOnlyList<RoscoItem> Items { get; }
        public int CurrentIndex { get; private set; }
        public RoscoItem Current => Items[CurrentIndex];

        public bool GaveUp { get; private set; }
        public bool AllCompleted => Items.All(i => i.IsCompleted);
        public bool IsFinished => GaveUp || AllCompleted;
        public int PendingCount => Items.Count(i => !i.IsCompleted);

        /// <summary>Raised when <see cref="Current"/> changes to another item.</summary>
        public event Action<RoscoItem> CurrentChanged;

        /// <summary>Raised once, when every item is completed or the player gives up.</summary>
        public event Action Finished;

        public RoscoGame(IEnumerable<RoscoItem> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));

            var list = items.ToList();
            if (list.Count == 0)
                throw new ArgumentException("A rosco needs at least one item.", nameof(items));
            if (list.Contains(null))
                throw new ArgumentException("Items cannot contain null.", nameof(items));
            if (list.Any(i => i.IsCompleted))
                throw new ArgumentException("Items must start pending.", nameof(items));

            Items = list.AsReadOnly();
            CurrentIndex = 0;
        }

        /// <summary>Moves to the next pending item (wrapping Z → A).</summary>
        /// <returns>False if there is no other pending item to move to.</returns>
        public bool MoveNext() => Move(+1);

        /// <summary>Moves to the previous pending item (wrapping A → Z).</summary>
        /// <returns>False if there is no other pending item to move to.</returns>
        public bool MovePrevious() => Move(-1);

        /// <summary>
        /// Marks the current item as solved, then auto-advances to the next
        /// pending item, or finishes the game if none is left.
        /// </summary>
        public void CompleteCurrent()
        {
            EnsureNotFinished();

            Current.IsCompleted = true;

            if (AllCompleted)
                Finished?.Invoke();
            else
                Move(+1);
        }

        public void GiveUp()
        {
            EnsureNotFinished();

            GaveUp = true;
            Finished?.Invoke();
        }

        private bool Move(int direction)
        {
            EnsureNotFinished();

            var target = FindPending(direction);
            if (target == null || target == CurrentIndex)
                return false;

            CurrentIndex = target.Value;
            CurrentChanged?.Invoke(Current);
            return true;
        }

        /// <summary>First pending index walking from the current one in
        /// <paramref name="direction"/> (the current item itself is checked last).</summary>
        private int? FindPending(int direction)
        {
            var count = Items.Count;
            for (var step = 1; step <= count; step++)
            {
                var index = ((CurrentIndex + direction * step) % count + count) % count;
                if (!Items[index].IsCompleted)
                    return index;
            }
            return null;
        }

        private void EnsureNotFinished()
        {
            if (IsFinished)
                throw new InvalidOperationException("The game is already finished.");
        }
    }
}
