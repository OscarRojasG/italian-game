using System;
using UnityEngine;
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

        /// <summary>
        /// Keeps the element square: after every layout pass its height is set
        /// to its resolved width (USS has no aspect-ratio, and the width may
        /// come from a percentage or from flex shrinking).
        /// </summary>
        public static void KeepSquare(this VisualElement element)
        {
            element.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                var width = element.resolvedStyle.width;
                if (float.IsNaN(width) || Mathf.Abs(element.resolvedStyle.height - width) < 0.5f) return;
                element.style.height = width;
            });
        }
    }
}
