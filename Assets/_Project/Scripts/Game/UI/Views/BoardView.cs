using System;
using System.Collections.Generic;
using ItalianGame.Core.Board;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI.Views
{
    /// <summary>
    /// Slots and tile grid of one <see cref="WordBoard"/>. Taps are forwarded to
    /// the board; the view redraws itself whenever the board changes, and
    /// shakes the slots on a near miss.
    /// </summary>
    public sealed class BoardView
    {
        /// <summary>The slots were filled with an almost-right word (after the shake starts).</summary>
        public event Action NearMiss;

        private const string SlotClass = "slot";
        private const string TileCellClass = "tile-cell";
        private const string TileClass = "tile";
        private const string TilePlacedClass = "tile--placed";

        private readonly VisualElement _slotsContainer;
        private readonly VisualElement _tileGrid;
        private readonly List<Button> _slots = new List<Button>();
        private readonly List<Button> _tiles = new List<Button>();

        private readonly Func<bool> _isTapSuppressed;
        private readonly ShakeEffect _slotsShake;

        private WordBoard _board;

        /// <param name="isTapSuppressed">
        /// Checked on every tap; when true the tap is ignored (e.g. the release
        /// that ended a swipe started over a tile).
        /// </param>
        public BoardView(VisualElement slotsContainer, VisualElement tileGrid, Func<bool> isTapSuppressed)
        {
            _slotsContainer = slotsContainer ?? throw new ArgumentNullException(nameof(slotsContainer));
            _tileGrid = tileGrid ?? throw new ArgumentNullException(nameof(tileGrid));
            _isTapSuppressed = isTapSuppressed ?? throw new ArgumentNullException(nameof(isTapSuppressed));
            _slotsShake = new ShakeEffect(_slotsContainer);

            // Remove the UXML preview slots and tiles.
            _slotsContainer.Clear();
            _tileGrid.Clear();
        }

        /// <summary>Shows <paramref name="board"/> (keeps no link to the previous one).</summary>
        public void Bind(WordBoard board)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));

            if (_board != null)
            {
                _board.Changed -= Refresh;
                _board.NearMiss -= OnNearMiss;
            }

            _board = board;
            _board.Changed += Refresh;
            _board.NearMiss += OnNearMiss;

            Rebuild();
            Refresh();
        }

        private void Rebuild()
        {
            _slotsContainer.Clear();
            _slots.Clear();
            for (var i = 0; i < _board.SlotCount; i++)
            {
                var slotIndex = i;
                var slot = new Button(() => OnSlotClicked(slotIndex));
                slot.AddToClassList(SlotClass);
                slot.KeepSquare();
                _slotsContainer.Add(slot);
                _slots.Add(slot);
            }

            _tileGrid.Clear();
            _tiles.Clear();
            for (var i = 0; i < _board.Tiles.Count; i++)
            {
                var tileIndex = i;
                var tile = new Button(() => OnTileClicked(tileIndex)) { text = _board.Tiles[i].ToString() };
                tile.AddToClassList(TileClass);

                // The cell keeps the tile's place in the grid while it sits in a slot.
                var cell = new VisualElement();
                cell.AddToClassList(TileCellClass);
                cell.KeepSquare();
                cell.Add(tile);

                _tileGrid.Add(cell);
                _tiles.Add(tile);
            }
        }

        private void Refresh()
        {
            for (var i = 0; i < _slots.Count; i++)
            {
                var tile = _board.TileInSlot(i);
                _slots[i].text = tile == null ? string.Empty : _board.Tiles[tile.Value].ToString();
            }

            for (var i = 0; i < _tiles.Count; i++)
                _tiles[i].EnableInClassList(TilePlacedClass, _board.SlotOfTile(i) != null);
        }

        private void OnNearMiss()
        {
            _slotsShake.Play();
            NearMiss?.Invoke();
        }

        private void OnTileClicked(int tileIndex)
        {
            if (CanTap()) _board.PlaceTile(tileIndex);
        }

        private void OnSlotClicked(int slotIndex)
        {
            if (CanTap()) _board.RemoveFromSlot(slotIndex);
        }

        // A solved board stays on screen only after the last word (the game
        // then ends), so taps on it are ignored instead of throwing.
        private bool CanTap() => !_isTapSuppressed() && !_board.IsSolved;
    }
}
