using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI
{
    public enum AppScreen
    {
        MainMenu,
        Game,
        Review
    }

    /// <summary>
    /// Shows one screen at a time. Knows nothing about the game: it only
    /// toggles USS classes; the fade itself is a USS transition (Layout.uss).
    /// </summary>
    public sealed class ScreenNavigator
    {
        private const string HiddenClass = "screen-host--hidden";
        private const string EnteringClass = "screen-host--entering";

        private readonly IReadOnlyDictionary<AppScreen, VisualElement> _screens;

        public AppScreen? Current { get; private set; }

        public ScreenNavigator(IReadOnlyDictionary<AppScreen, VisualElement> screens)
        {
            _screens = screens ?? throw new ArgumentNullException(nameof(screens));

            foreach (AppScreen screen in Enum.GetValues(typeof(AppScreen)))
            {
                if (!_screens.TryGetValue(screen, out var element) || element == null)
                    throw new ArgumentException($"Missing element for screen {screen}.", nameof(screens));
                element.AddToClassList(HiddenClass);
            }
        }

        public void Show(AppScreen screen)
        {
            if (Current == screen) return;

            foreach (var pair in _screens)
            {
                if (pair.Key != screen)
                    pair.Value.AddToClassList(HiddenClass);
            }

            var target = _screens[screen];
            target.AddToClassList(EnteringClass);
            target.RemoveFromClassList(HiddenClass);

            // USS transitions only run between two styles that were actually
            // drawn: let one frame pass with opacity 0, then remove the class
            // so the opacity transition fades the screen in.
            target.schedule.Execute(() => target.RemoveFromClassList(EnteringClass));

            Current = screen;
        }
    }
}
