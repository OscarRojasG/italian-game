using System;
using System.Collections.Generic;
using ItalianGame.Core.Rosco;
using ItalianGame.Core.Session;
using ItalianGame.Core.Words;
using ItalianGame.Game.Config;
using ItalianGame.Game.UI;
using ItalianGame.Game.UI.Views;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ItalianGame.Game.App
{
    /// <summary>
    /// Entry point and composition root: the only MonoBehaviour in the scene.
    /// Loads the data, builds the views from the UIDocument and drives the
    /// app flow: menu → game → review → menu.
    /// Views don't know each other; they only raise events.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class AppController : MonoBehaviour
    {
        [SerializeField] private TextAsset wordsJson;
        [SerializeField] private RoscoConfig roscoConfig;
        [SerializeField] private VisualTreeAsset reviewItemTemplate;

        private WordDatabase _database;
        private IReadOnlyList<LetterRule> _rules;

        private ScreenNavigator _navigator;
        private SafeAreaFitter _safeAreaFitter;
        private GameView _gameView;
        private ReviewView _reviewView;

        private GameSession _session;

        private void Awake()
        {
            if (wordsJson == null) throw new InvalidOperationException($"{nameof(AppController)}: assign 'Words Json' (words.json).");
            if (roscoConfig == null) throw new InvalidOperationException($"{nameof(AppController)}: assign 'Rosco Config'.");
            if (reviewItemTemplate == null) throw new InvalidOperationException($"{nameof(AppController)}: assign 'Review Item Template' (ReviewItem.uxml).");

            // Mobile platforms default to 30 FPS, which makes scrolling look
            // choppy. Match the display's refresh rate (at least 60).
            Application.targetFrameRate = Mathf.Max(60, Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value));

            _database = WordsJsonParser.Parse(wordsJson.text);
            _rules = roscoConfig.ToRules();
        }

        // UIDocument rebuilds its visual tree when enabled, so the UI is
        // (re)wired here rather than in Awake/Start.
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            _safeAreaFitter = new SafeAreaFitter(root.Require<VisualElement>("safe-area"));

            var mainMenuHost = root.Require<VisualElement>("main-menu-host");
            var gameHost = root.Require<VisualElement>("game-host");
            var reviewHost = root.Require<VisualElement>("review-host");

            _navigator = new ScreenNavigator(new Dictionary<AppScreen, VisualElement>
            {
                [AppScreen.MainMenu] = mainMenuHost,
                [AppScreen.Game] = gameHost,
                [AppScreen.Review] = reviewHost
            });

            var mainMenu = new MainMenuView(mainMenuHost);
            _gameView = new GameView(gameHost);
            _reviewView = new ReviewView(reviewHost, reviewItemTemplate);

            mainMenu.PlayRequested += StartNewGame;
            _gameView.GiveUpConfirmed += () => _session.Rosco.GiveUp(); // raises Finished
            _reviewView.MenuRequested += () => _navigator.Show(AppScreen.MainMenu);

            _navigator.Show(AppScreen.MainMenu);
        }

        private void Update()
        {
            _safeAreaFitter.Refresh();

            // Android's back button arrives as the Escape key in the Input System.
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                HandleBack();
        }

        private void HandleBack()
        {
            switch (_navigator.Current)
            {
                case AppScreen.MainMenu:
                    Application.Quit(); // no effect in the Editor
                    break;
                case AppScreen.Game:
                    _gameView.HandleBack();
                    break;
                case AppScreen.Review:
                    _navigator.Show(AppScreen.MainMenu);
                    break;
            }
        }

        private void StartNewGame()
        {
            if (_session != null) _session.Rosco.Finished -= OnGameFinished;

            _session = GameSession.Create(_database, _rules, new System.Random());
            _session.Rosco.Finished += OnGameFinished;

            _gameView.Bind(_session);
            _navigator.Show(AppScreen.Game);
        }

        // Both ways a game ends (all letters solved, or giving up) arrive here.
        private void OnGameFinished()
        {
            _reviewView.Show(_session.Rosco);
            _navigator.Show(AppScreen.Review);
        }
    }
}
