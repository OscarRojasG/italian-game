using System;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI
{
    public static class VisualElementExtensions
    {
        /// <summary>
        /// Like <c>Q&lt;T&gt;(name)</c>, but fails fast with a clear message when the
        /// element is missing (e.g. renamed in the UXML) instead of returning null.
        /// </summary>
        public static T Require<T>(this VisualElement root, string name) where T : VisualElement =>
            root.Q<T>(name) ?? throw new InvalidOperationException(
                $"UI element '{name}' of type {typeof(T).Name} not found under '{root.name}'.");
    }
}
