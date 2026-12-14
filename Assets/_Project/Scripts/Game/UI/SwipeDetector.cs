using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI
{
    /// <summary>Direction the finger moved.</summary>
    public enum SwipeDirection
    {
        Left,
        Right
    }

    /// <summary>
    /// Detects horizontal swipes anywhere over <c>target</c>, including over its
    /// buttons. Listens in the trickle-down phase, so it sees every pointer
    /// event before the buttons do. A gesture is a swipe when it moves at least
    /// <c>threshold</c> panel pixels, mostly horizontally; anything shorter is a tap.
    /// </summary>
    public sealed class SwipeDetector
    {
        private readonly float _threshold;

        private int? _pointerId;
        private Vector2 _start;

        /// <summary>
        /// True from the release of a swipe until the next press. Buttons that
        /// receive the same release must check it and ignore the tap.
        /// </summary>
        public bool LastGestureWasSwipe { get; private set; }

        public event Action<SwipeDirection> Swiped;

        public SwipeDetector(VisualElement target, float threshold)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (threshold <= 0) throw new ArgumentOutOfRangeException(nameof(threshold));

            _threshold = threshold;

            target.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerCancelEvent>(_ => _pointerId = null, TrickleDown.TrickleDown);
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (_pointerId != null) return; // ignore extra fingers

            _pointerId = evt.pointerId;
            _start = evt.position;
            LastGestureWasSwipe = false;
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _pointerId) return;
            _pointerId = null;

            var delta = (Vector2)evt.position - _start;
            if (Mathf.Abs(delta.x) < _threshold || Mathf.Abs(delta.x) <= Mathf.Abs(delta.y))
                return; // a tap, or a mostly vertical move

            LastGestureWasSwipe = true;
            Swiped?.Invoke(delta.x < 0 ? SwipeDirection.Left : SwipeDirection.Right);
        }
    }
}
