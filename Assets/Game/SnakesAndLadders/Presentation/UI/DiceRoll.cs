
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 03-03-2026

using SnakesAndLadders.Application;
using SnakesAndLadders.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SnakesAndLadders.Presentation.UI {

    // Attached to the dice roll button in the scene.
    // Handles the primary player interaction: clicking the button to roll the dice.
    // Subscribes to GameCoordinator events to keep the button state and label up to date.
    public class DiceRoll : MonoBehaviour {

        [Header("References")]
        [SerializeField] private Button _diceRollButton;
        [SerializeField] private TMP_Text _buttonText;
        [SerializeField] private GameCoordinator _gameCoordinator;

        // How long the dice result is displayed before the label resets (in seconds)
        [Header("Settings")]
        [SerializeField] private float _resultDisplayDuration = 1.5f;

        private string _defaultButtonLabel = "Roll Dice";
        private Coroutine _resetLabelCoroutine;

        private void Start()
        {
            // Validate that all required references are assigned in the Inspector
            if (_diceRollButton == null)
                Debug.LogError("DiceRoll: No Button reference assigned in the Inspector.");
            if (_buttonText == null)
                Debug.LogError("DiceRoll: No TMP_Text reference assigned for button text.");
            if (_gameCoordinator == null)
                Debug.LogError("DiceRoll: No GameCoordinator reference assigned in the Inspector.");

            // Wire the button click to GameCoordinator.ExecuteTurn()
            //_diceRollButton.onClick.AddListener(OnRollButtonClicked);

            // Subscribe to coordinator events
            _gameCoordinator.OnPlayerMoved += HandlePlayerMoved;
            _gameCoordinator.OnTurnChanged += HandleTurnChanged;
            _gameCoordinator.OnGameWon += HandleGameWon;

            // Set the initial button label
            SetButtonLabel(_defaultButtonLabel);
        }

        private void OnDestroy()
        {
            if (_gameCoordinator == null)
                return;

            _gameCoordinator.OnPlayerMoved -= HandlePlayerMoved;
            _gameCoordinator.OnTurnChanged -= HandleTurnChanged;
            _gameCoordinator.OnGameWon -= HandleGameWon;
        }

        private void OnRollButtonClicked()
        {
            // Disable the button immediately to prevent double clicks
            // while the turn is being processed
            SetButtonInteractable(false);
            _gameCoordinator.ExecuteTurn();
        }

        // After a player moves, display the dice result on the button label
        // then reset it after the display duration
        private void HandlePlayerMoved(PlayerTurn turnRecord)
        {
            if (_resetLabelCoroutine != null)
                StopCoroutine(_resetLabelCoroutine);

            SetButtonLabel(turnRecord.DiceResult.ToString());
            _resetLabelCoroutine = StartCoroutine(ResetLabelAfterDelay());
        }

        // When the turn changes, re-enable the button so the next player can roll
        private void HandleTurnChanged(Player activePlayer)
        {
            SetButtonInteractable(true);
            SetButtonLabel(_defaultButtonLabel);

            if ( activePlayer.isCpuPlayer)
                SetButtonVisible(false);
            else
                SetButtonVisible(true);
        }

        // When the game is won hide the button indefinietly
        private void HandleGameWon(Player winner)
        {
            SetButtonInteractable(false);
            SetButtonVisible(false);
        }

        private void SetButtonLabel(string label)
        {
            if (_buttonText != null)
                _buttonText.text = label;
        }

        private void SetButtonInteractable(bool interactable)
        {
            if (_diceRollButton != null)
                _diceRollButton.interactable = interactable;
        }

        // Hide or reveal dice roll button rather than disabling
        private void SetButtonVisible(bool visible)
        {
            if (_diceRollButton != null)
                _diceRollButton.gameObject.SetActive(visible);
        }

        // Waits for the display duration then resets the button label to default
        private System.Collections.IEnumerator ResetLabelAfterDelay()
        {
            yield return new WaitForSeconds(_resultDisplayDuration);
            SetButtonLabel(_defaultButtonLabel);
        }
    }

}
