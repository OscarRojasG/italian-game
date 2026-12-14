using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI
{
    /// <summary>
    /// Keeps the UI inside the device's safe area (away from notches, camera
    /// cutouts, rounded corners and system bars). The given element must be
    /// absolutely positioned (".safe-area" in Layout.uss); its left/top/right/
    /// bottom offsets are set to the safe-area insets. Whatever is behind it
    /// (the app background) still covers the whole screen.
    ///
    /// Call <see cref="Refresh"/> every frame: it only recalculates when the
    /// safe area or the screen size changes.
    /// </summary>
    public sealed class SafeAreaFitter
    {
        private readonly VisualElement _safeArea;

        private Rect _lastSafeArea;
        private Vector2Int _lastScreenSize;

        public SafeAreaFitter(VisualElement safeArea)
        {
            _safeArea = safeArea ?? throw new ArgumentNullException(nameof(safeArea));
        }

        public void Refresh()
        {
            var panel = _safeArea.panel;
            if (panel == null) return; // not attached yet

            var safeArea = Screen.safeArea;
            var screenSize = new Vector2Int(Screen.width, Screen.height);
            if (safeArea == _lastSafeArea && screenSize == _lastScreenSize) return;

            _lastSafeArea = safeArea;
            _lastScreenSize = screenSize;

            // Screen.safeArea uses screen pixels with the origin at the bottom-left;
            // panel coordinates start at the top-left and follow the PanelSettings
            // scaling, so convert each inset with ScreenToPanel.
            var topLeft = RuntimePanelUtils.ScreenToPanel(panel,
                new Vector2(safeArea.xMin, Screen.height - safeArea.yMax));
            var bottomRight = RuntimePanelUtils.ScreenToPanel(panel,
                new Vector2(Screen.width - safeArea.xMax, safeArea.yMin));

            _safeArea.style.left = topLeft.x;
            _safeArea.style.top = topLeft.y;
            _safeArea.style.right = bottomRight.x;
            _safeArea.style.bottom = bottomRight.y;
        }
    }
}
