using System;
using ArchitectApp.Core;
using ArchitectApp.Infrastracture;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace ArchitectApp.Ui.Menu
{
    [DisallowMultipleComponent]
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _startGameButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exitButton;
        [SerializeField] private Text _playerNameText;
        [SerializeField] private Text _playerMoneyText;
        [SerializeField] private Text _playerLevelText;
        [SerializeField] private Text _playerExperienceText;


        [Inject]
        private void TestInitialize(PlayerService playerService)
        {
            SetPlayerProfile(playerService.CurrentPlayerData);
        }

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

        public void SetPlayerProfile(PlayerProfileData profile)
        {
            if (_playerNameText != null)
            {
                _playerNameText.text = profile.Name;
            }

            if (_playerMoneyText != null)
            {
                _playerMoneyText.text = $"Money: {profile.Money}";
            }

            if (_playerLevelText != null)
            {
                _playerLevelText.text = $"Level: {profile.Level}";
            }

            if (_playerExperienceText != null)
            {
                _playerExperienceText.text = $"Experience: {profile.Experience}";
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
