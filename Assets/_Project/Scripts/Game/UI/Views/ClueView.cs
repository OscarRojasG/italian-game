using System;
using ItalianGame.Core.Rosco;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI.Views
{
    /// <summary>The instruction ("Empieza por la A") and the Italian definition.</summary>
    public sealed class ClueView
    {
        private readonly Label _instruction;
        private readonly Label _definition;

        public ClueView(VisualElement root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));

            _instruction = root.Require<Label>("clue-instruction");
            _definition = root.Require<Label>("clue-definition");
        }

        public void Show(RoscoItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            _instruction.text = ClueTexts.Instruction(item);
            _definition.text = item.Definition.Text;
        }
    }
}
