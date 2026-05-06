
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 3 Project)
// 04-25-2026

using SnakesAndLadders.Application;
using SnakesAndLadders.Domain;
using SnakesAndLadders.Utility;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SnakesAndLadders.Presentation.UI {

    // Attached to the move history dropdown GameObject in the GameLevel scene.
    public class MoveHistoryDropdown : MonoBehaviour {

        [Header("References")]
        [SerializeField] private TMP_Dropdown _dropdown;
        [SerializeField] private GameCoordinator _gameCoordinator;

        // Tracks whether the dropdown is being rebuilt programmatically
        private bool _isUpdating = false;

        private void Start()
        {
            // Start with an empty disabled dropdown
            _dropdown.ClearOptions();
            _dropdown.interactable = false;

            _dropdown.onValueChanged.AddListener(OnDropdownSelectionChanged);
            _gameCoordinator.OnHistoryChanged += HandleHistoryChanged;
            _gameCoordinator.OnMovementStarted += HandleMovementStarted;
            _gameCoordinator.OnMovementEnded += HandleMovementEnded;
            _gameCoordinator.OnGameWon += HandleGameWon;
        }

        private void OnDestroy()
        {
            if (_gameCoordinator == null)
                return;

            _dropdown.onValueChanged.RemoveListener(OnDropdownSelectionChanged);
            _gameCoordinator.OnHistoryChanged -= HandleHistoryChanged;
            _gameCoordinator.OnMovementStarted -= HandleMovementStarted;
            _gameCoordinator.OnMovementEnded -= HandleMovementEnded;
            _gameCoordinator.OnGameWon -= HandleGameWon;
        }

        // Rebuilds the dropdown options to reflect the current turn history.
        private void HandleHistoryChanged(List<PlayerTurn> history)
        {
            _isUpdating = true;

            _dropdown.ClearOptions();
            List<string> options = new List<string>();

            for (int i = 0; i < history.Count; i++)
            {
                PlayerTurn turn = history[i];
                string playerLabel = turn.PlayerId == 0 ? "P1" : "P2";
                options.Add(
                    $"Turn {i + 1}: {playerLabel} rolled {turn.DiceResult} " +
                    $"-> Tile {turn.FinalPosition}"
                );
            }

            _dropdown.AddOptions(options);

            // Always show the most recent turn as selected after rebuild
            if (_dropdown.options.Count > 0)
            {
                _dropdown.SetValueWithoutNotify(_dropdown.options.Count - 1);

                if (!SessionConfig.IsSimulationMode)
                {
                    _dropdown.interactable = true;
                }
            }
            else
            {
                _dropdown.interactable = false;
            }

            _isUpdating = false;
        }

        // Locks the dropdown while tokens are moving
        private void HandleMovementStarted()
        {
            _dropdown.interactable = false;
        }

        // Restores dropdown interactability once movement has finished
        private void HandleMovementEnded()
        {
            _dropdown.interactable = (_dropdown.options.Count > 0 &&
                !SessionConfig.IsSimulationMode);
        }

        // Locks the dropdown permanently once the game is over
        private void HandleGameWon(Player winner)
        {
            _dropdown.interactable = false;
        }

        // Called when the player selects a history entry.
        private void OnDropdownSelectionChanged(int index)
        {
            if (_isUpdating)
                return;

            _gameCoordinator.RewindToTurn(index);
        }
    }

}
