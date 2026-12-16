using System;
using System.Linq;
using ItalianGame.Core.Rosco;
using UnityEngine;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI.Views
{
    /// <summary>
    /// Review screen (ReviewScreen.uxml): a summary and one card per rosco
    /// letter (ReviewItem.uxml) with the instruction, the Italian word and
    /// definition, their Spanish translation, and whether it was solved.
    /// Cards show Italian by default; tapping a card toggles it to Spanish.
    /// </summary>
    public sealed class ReviewView
    {
        private const string CompletedClass = "review-item--completed";
        private const string MissedClass = "review-item--missed";
        private const string SpanishClass = "review-item--spanish";

        private readonly Label _summary;
        private readonly ScrollView _list;
        private readonly VisualTreeAsset _itemTemplate;

        public event Action MenuRequested;

        public ReviewView(VisualElement root, VisualTreeAsset itemTemplate)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            _itemTemplate = itemTemplate ? itemTemplate : throw new ArgumentNullException(nameof(itemTemplate));

            _summary = root.Require<Label>("summary");
            _list = root.Require<ScrollView>("review-list");
            root.Require<Button>("menu-button").clicked += () => MenuRequested?.Invoke();

            // Remove the UXML preview cards.
            _list.Clear();
        }

        /// <summary>Fills the screen with the results of a finished game.</summary>
        public void Show(RoscoGame game)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));

            var completed = game.Items.Count(i => i.IsCompleted);
            _summary.text = $"{completed} / {game.Items.Count} completadas";

            _list.Clear();
            foreach (var item in game.Items)
            {
                var card = _itemTemplate.Instantiate();
                Fill(card, item);
                _list.Add(card);
            }

            _list.scrollOffset = Vector2.zero;
        }

        private static void Fill(VisualElement card, RoscoItem item)
        {
            var box = card.Require<VisualElement>("review-item");
            box.EnableInClassList(CompletedClass, item.IsCompleted);
            box.EnableInClassList(MissedClass, !item.IsCompleted);
            box.RegisterCallback<ClickEvent>(_ => box.ToggleInClassList(SpanishClass));

            card.Require<Label>("letter").text = item.Letter.ToString();
            card.Require<Label>("status").text = item.IsCompleted ? "Completada" : "No completada";
            card.Require<Label>("instruction").text = ClueTexts.Instruction(item);
            card.Require<Label>("word-it").text = item.Word.Word.ToUpperInvariant();
            card.Require<Label>("definition-it").text = item.Definition.Text;
            card.Require<Label>("word-es").text = item.Definition.WordEs.ToUpperInvariant();
            card.Require<Label>("definition-es").text = item.Definition.TextEs;
        }
    }
}
