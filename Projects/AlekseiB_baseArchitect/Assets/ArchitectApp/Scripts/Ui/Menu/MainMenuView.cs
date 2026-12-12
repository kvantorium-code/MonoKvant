using System;
using UnityEngine;
using UnityEngine.UI;

namespace ArchitectApp.Ui.Menu
{
    [DisallowMultipleComponent]
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _startGameButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exitButton;

        public event Action ContinueRequested;

        public event Action StartGameRequested;

        public event Action SettingsRequested;

        public event Action ExitRequested;

        private void Awake()
        {
            if (_continueButton != null)
            {
                _continueButton.onClick.AddListener(OnContinueClicked);
            }

            if (_startGameButton != null)
            {
                _startGameButton.onClick.AddListener(OnStartGameClicked);
            }

            if (_settingsButton != null)
            {
                _settingsButton.onClick.AddListener(OnSettingsClicked);
            }

            if (_exitButton != null)
            {
                _exitButton.onClick.AddListener(OnExitClicked);
            }
        }

        private void OnDestroy()
        {
            if (_continueButton != null)
            {
                _continueButton.onClick.RemoveListener(OnContinueClicked);
            }

            if (_startGameButton != null)
            {
                _startGameButton.onClick.RemoveListener(OnStartGameClicked);
            }

            if (_settingsButton != null)
            {
                _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            }

            if (_exitButton != null)
            {
                _exitButton.onClick.RemoveListener(OnExitClicked);
            }
        }

        private void OnContinueClicked()
        {
            ContinueRequested?.Invoke();
        }

        private void OnStartGameClicked()
        {
            StartGameRequested?.Invoke();
        }

        private void OnSettingsClicked()
        {
            SettingsRequested?.Invoke();
        }

        private void OnExitClicked()
        {
            ExitRequested?.Invoke();
            Application.Quit();
        }
    }
}
