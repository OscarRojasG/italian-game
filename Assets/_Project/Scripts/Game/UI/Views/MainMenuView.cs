using System;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI.Views
{
    /// <summary>Main menu screen (MainMenuScreen.uxml).</summary>
    public sealed class MainMenuView
    {
        public event Action PlayRequested;

        public MainMenuView(VisualElement root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));

            root.Require<Button>("play-button").clicked += () => PlayRequested?.Invoke();
        }
    }
}
