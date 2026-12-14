using System;
using System.Collections.Generic;
using ItalianGame.Core.Rosco;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI.Views
{
    /// <summary>
    /// The rosco letters in two rows (first half on top), colored by state:
    /// pending, completed, and the current one highlighted.
    /// </summary>
    public sealed class LetterStripView
    {
        private const string LetterClass = "strip-letter";
        private const string PendingClass = "strip-letter--pending";
        private const string CompletedClass = "strip-letter--completed";
        private const string CurrentClass = "strip-letter--current";

        private readonly VisualElement _topRow;
        private readonly VisualElement _bottomRow;
        private readonly Dictionary<RoscoItem, Label> _labels = new Dictionary<RoscoItem, Label>();

        public LetterStripView(VisualElement root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));

            _topRow = root.Require<VisualElement>("letter-strip-row-1");
            _bottomRow = root.Require<VisualElement>("letter-strip-row-2");

            // Remove the UXML preview letters.
            _topRow.Clear();
            _bottomRow.Clear();
        }

        /// <summary>Creates one label per item (call once per game).</summary>
        public void Build(IReadOnlyList<RoscoItem> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));

            _topRow.Clear();
            _bottomRow.Clear();
            _labels.Clear();

            var topRowCount = (items.Count + 1) / 2; // 21 → 11 + 10
            for (var i = 0; i < items.Count; i++)
            {
                var label = new Label(items[i].Letter.ToString());
                label.AddToClassList(LetterClass);
                (i < topRowCount ? _topRow : _bottomRow).Add(label);
                _labels[items[i]] = label;
            }
        }

        /// <summary>Updates every letter's state classes.</summary>
        public void Refresh(RoscoGame game)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));

            foreach (var item in game.Items)
            {
                var label = _labels[item];
                label.EnableInClassList(PendingClass, !item.IsCompleted);
                label.EnableInClassList(CompletedClass, item.IsCompleted);
                label.EnableInClassList(CurrentClass, item == game.Current && !game.IsFinished);
            }
        }
    }
}
