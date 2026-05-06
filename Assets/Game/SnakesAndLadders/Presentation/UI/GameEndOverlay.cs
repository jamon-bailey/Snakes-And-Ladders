
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 2 Project)
// 03-27-2026

using SnakesAndLadders.Application;
using SnakesAndLadders.Domain;
using SnakesAndLadders.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SnakesAndLadders.Presentation.UI {

    // Attached to Game_End_Overlay panel in the GameLevel scene.
    public class GameEndOverlay : MonoBehaviour {

        [Header("References")]
        [SerializeField] private GameCoordinator _gameCoordinator;
        [SerializeField] private GameObject _overlayPanel;
        [SerializeField] private GameObject _overlayBackgroundPanel;
        [SerializeField] private TMP_Text _winnerLabel;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _mainMenuButton;

        private void Start()
        {
            if (_gameCoordinator == null)
                Debug.LogError("GameEndOverlay: No GameCoordinator reference assigned in the Inspector.");
            if (_overlayPanel == null)
                Debug.LogError("GameEndOverlay: No overlay panel reference assigned in the Inspector.");
            if (_winnerLabel == null)
                Debug.LogError("GameEndOverlay: No winner label reference assigned in the Inspector.");
            if (_restartButton == null)
                Debug.LogError("GameEndOverlay: No restart button reference assigned in the Inspector.");
            if (_mainMenuButton == null)
                Debug.LogError("GameEndOverlay: No main menu button reference assigned in the Inspector.");

            HideOverlay();

            _gameCoordinator.OnGameWon += HandleGameWon;
            _restartButton.onClick.AddListener(OnRestartClicked);
            _mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void OnDestroy()
        {
            if (_gameCoordinator == null) return;

            _gameCoordinator.OnGameWon -= HandleGameWon;
            _restartButton.onClick.RemoveListener(OnRestartClicked);
            _mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }

        // Shows the overlay and displays the winner's name when the game ends
        private void HandleGameWon(Player winner)
        {
            _winnerLabel.text = $"{winner.PlayerName} Wins!";
            ShowOverlay();
        }

        // Reload the game scene
        private void OnRestartClicked()
        {
            SceneManager.LoadScene(GlobalGameRegistry.GameLevelScene);
        }

        // Return to the main menu
        private void OnMainMenuClicked()
        {
            SceneManager.LoadScene(GlobalGameRegistry.MainMenuScene);
        }

        private void ShowOverlay()
        {
            if (_overlayPanel != null && _overlayBackgroundPanel != null)
            {
                _overlayBackgroundPanel.SetActive(true);
                _overlayPanel.SetActive(true);
            }
        }

        private void HideOverlay()
        {
            if (_overlayPanel != null && _overlayBackgroundPanel != null)
            {
                _overlayBackgroundPanel.SetActive(false);
                _overlayPanel.SetActive(false);
            }
        }

    }

}
