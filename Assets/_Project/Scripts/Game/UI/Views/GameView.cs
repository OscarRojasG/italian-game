using System;
using ItalianGame.Core.Rosco;
using ItalianGame.Core.Session;
using UnityEngine.UIElements;

namespace ItalianGame.Game.UI.Views
{
    /// <summary>
    /// Game screen (GameScreen.uxml). Shows a <see cref="GameSession"/> through
    /// its sub-views and handles the give-up confirmation dialog.
    /// </summary>
    public sealed class GameView
    {
        private const string HiddenClass = "hidden";

        /// <summary>Minimum horizontal travel for a swipe, in reference pixels (1080 wide).</summary>
        private const float SwipeThreshold = 120f;

        private readonly VisualElement _giveUpDialog;
        private readonly LetterStripView _letterStrip;
        private readonly ClueView _clue;
        private readonly BoardView _board;
        private readonly SwipeDetector _swipe;

        private GameSession _session;

        /// <summary>The player tapped "Rendirse" and then confirmed with "Sí".</summary>
        public event Action GiveUpConfirmed;

        public GameView(VisualElement root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));

            var screen = root.Require<VisualElement>("game-screen");
            _swipe = new SwipeDetector(screen, SwipeThreshold);
            _swipe.Swiped += OnSwiped;

            _letterStrip = new LetterStripView(root.Require<VisualElement>("letter-strip"));
            _clue = new ClueView(root.Require<VisualElement>("clue-area"));
            _board = new BoardView(root.Require<VisualElement>("slots"), root.Require<VisualElement>("tile-grid"),
                isTapSuppressed: () => _swipe.LastGestureWasSwipe);
            _board.NearMiss += () => AndroidToast.Show("¡Casi!");

            _giveUpDialog = root.Require<VisualElement>("give-up-dialog");
            root.Require<Button>("give-up-button").clicked += ShowGiveUpDialog;
            root.Require<Button>("give-up-cancel-button").clicked += HideGiveUpDialog;
            root.Require<Button>("give-up-confirm-button").clicked += () =>
            {
                HideGiveUpDialog();
                GiveUpConfirmed?.Invoke();
            };

            HideGiveUpDialog();
        }

        /// <summary>Starts showing a new game (detaches from the previous one).</summary>
        public void Bind(GameSession session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));

            if (_session != null)
            {
                _session.Rosco.CurrentChanged -= OnCurrentChanged;
                _session.Rosco.Finished -= OnFinished;
            }

            _session = session;
            _session.Rosco.CurrentChanged += OnCurrentChanged;
            _session.Rosco.Finished += OnFinished;

            HideGiveUpDialog();
            _letterStrip.Build(session.Rosco.Items);
            ShowCurrent();
        }

        /// <summary>
        /// Android back button: opens the give-up dialog, or closes it (same as
        /// "No") if it is already open.
        /// </summary>
        public void HandleBack()
        {
            if (IsGiveUpDialogOpen)
                HideGiveUpDialog();
            else
                ShowGiveUpDialog();
        }

        private void OnCurrentChanged(RoscoItem _) => ShowCurrent();

        // Finger moving left = next letter (like turning a page); right = previous.
        // Navigation is circular and skips completed letters (see RoscoGame).
        private void OnSwiped(SwipeDirection direction)
        {
            if (_session == null || _session.Rosco.IsFinished || IsGiveUpDialogOpen) return;

            if (direction == SwipeDirection.Left)
                _session.Rosco.MoveNext();
            else
                _session.Rosco.MovePrevious();
        }

        // The last solved word doesn't change Current, so refresh the strip
        // to show it completed.
        private void OnFinished() => _letterStrip.Refresh(_session.Rosco);

        private void ShowCurrent()
        {
            _letterStrip.Refresh(_session.Rosco);
            _clue.Show(_session.Rosco.Current);
            _board.Bind(_session.CurrentBoard);
        }

        private bool IsGiveUpDialogOpen => !_giveUpDialog.ClassListContains(HiddenClass);

        private void ShowGiveUpDialog() => _giveUpDialog.RemoveFromClassList(HiddenClass);

        private void HideGiveUpDialog() => _giveUpDialog.AddToClassList(HiddenClass);
    }
}
