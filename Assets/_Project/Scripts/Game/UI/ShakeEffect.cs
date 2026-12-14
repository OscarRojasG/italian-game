using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI
{
    /// <summary>
    /// Shakes an element horizontally: every frame it gets a random X offset
    /// (via style.translate, so layout is not affected), and when the time is
    /// up it returns to its place. Starting a new shake cancels the previous one.
    /// </summary>
    public sealed class ShakeEffect
    {
        private const long FrameIntervalMs = 16;

        private readonly VisualElement _target;
        private readonly float _durationSeconds;
        private readonly float _magnitude;

        private IVisualElementScheduledItem _running;

        /// <param name="magnitude">Maximum offset, in reference pixels (1080 wide).</param>
        public ShakeEffect(VisualElement target, float durationSeconds = 0.5f, float magnitude = 10f)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            if (durationSeconds <= 0) throw new ArgumentOutOfRangeException(nameof(durationSeconds));
            if (magnitude <= 0) throw new ArgumentOutOfRangeException(nameof(magnitude));

            _durationSeconds = durationSeconds;
            _magnitude = magnitude;
        }

        public void Play()
        {
            Stop();

            var endTime = Time.realtimeSinceStartup + _durationSeconds;
            _running = _target.schedule.Execute(() =>
            {
                if (Time.realtimeSinceStartup >= endTime)
                {
                    Stop();
                    return;
                }

                var x = UnityEngine.Random.Range(-1f, 1f) * _magnitude;
                _target.style.translate = new Translate(x, 0f);
            }).Every(FrameIntervalMs);
        }

        private void Stop()
        {
            _running?.Pause();
            _running = null;
            _target.style.translate = StyleKeyword.Null; // back to the original position
        }
    }
}
