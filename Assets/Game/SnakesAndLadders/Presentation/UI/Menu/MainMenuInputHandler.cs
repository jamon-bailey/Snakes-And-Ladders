
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 2 Project)
// 03-26-2026

using SnakesAndLadders.Utility;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace SnakesAndLadders.Presentation.UI.Menu {

    // Attached to root GameObject in the MainMenu scene.
    // Owns all four UI controls and drives main menu logic.
    public class MainMenuInputHandler : MonoBehaviour {

        [Header("Player 1 Setup")]
        [SerializeField] private TMP_InputField _playerOneNameInput;
        [SerializeField] private TMP_Dropdown _playerOneColorDropdown;
        [SerializeField] private GameObject _playerOneSetupCard;

        [Header("Player 2 Setup")]
        [SerializeField] private TMP_InputField _playerTwoNameInput;
        [SerializeField] private TMP_Dropdown _playerTwoColorDropdown;
        [SerializeField] private GameObject _playerTwoSetupCard;

        [Header("Controls")]
        [SerializeField] private Toggle _singlePlayerToggle;
        [SerializeField] private Toggle _simulationModeToggle;
        [SerializeField] private Button _startButton;

        // Player token color selection data
        private readonly string[] _colorNames = { "Blue", "Red", "Green", "Yellow", "Purple" };
        private readonly Color[] _colors = {
            Color.blue,
            Color.red,
            Color.green,
            Color.yellow,
            new Color(0.6f, 0.0f, 0.8f) // Purple
        };

        private bool _isUpdatingDropdowns = false;

        private void Start()
        {
            PopulateDropdown(_playerOneColorDropdown, excludeIndex: -1);
            PopulateDropdown(_playerTwoColorDropdown, excludeIndex: 0);

            _playerOneColorDropdown.onValueChanged.AddListener(OnPlayerOneColorChanged);
            _playerTwoColorDropdown.onValueChanged.AddListener(OnPlayerTwoColorChanged);
            _singlePlayerToggle.onValueChanged.AddListener(OnSinglePlayerToggled);
            _simulationModeToggle.onValueChanged.AddListener(OnSimulationModeToggled);
            _startButton.onClick.AddListener(OnStartButtonClicked);
        }

        private void OnDestroy()
        {
            _playerOneColorDropdown.onValueChanged.RemoveListener(OnPlayerOneColorChanged);
            _playerTwoColorDropdown.onValueChanged.RemoveListener(OnPlayerTwoColorChanged);
            _singlePlayerToggle.onValueChanged.RemoveListener(OnSinglePlayerToggled);
            _simulationModeToggle.onValueChanged.RemoveListener(OnSimulationModeToggled);
            _startButton.onClick.RemoveListener(OnStartButtonClicked);
        }

        // Rebuilds a dropdown's options after a player makes selection.
        private void PopulateDropdown(TMP_Dropdown dropdown, int excludeIndex)
        {
            // Remember the currently selected color so we can restore it after rebuild
            int previousColorIndex = GetColorIndex(dropdown);

            dropdown.ClearOptions();
            List<string> options = new List<string>();

            for (int i = 0; i < _colorNames.Length; i++)
            {
                if (i != excludeIndex)
                    options.Add(_colorNames[i]);
            }

            dropdown.AddOptions(options);

            // Restore previous selection if it still exists in the rebuilt list
            RestoreDropdownSelection(dropdown, previousColorIndex, excludeIndex);
        }

        // Returns the absolute color index of the dropdown's current selection.
        // (Accounts for the fact that an excluded color shifts subsequent indices down by one)
        private int GetColorIndex(TMP_Dropdown dropdown)
        {
            // On first call the dropdown may not be populated yet
            if (dropdown.options.Count == 0) return 0;

            string selectedName = dropdown.options[dropdown.value].text;

            for (int i = 0; i < _colorNames.Length; i++)
            {
                if (_colorNames[i] == selectedName)
                    return i;
            }

            return 0;
        }

        // After rebuilding dropdown, restore the previous color selection if possible.
        private void RestoreDropdownSelection(TMP_Dropdown dropdown, int previousColorIndex, int excludeIndex)
        {
            if (previousColorIndex == excludeIndex)
            {
                dropdown.SetValueWithoutNotify(0);
                return;
            }

            int newIndex = 0;
            int optionPosition = 0;

            // Find the new position of the previously selected color
            for (int i = 0; i < _colorNames.Length; i++)
            {
                if (i == excludeIndex) continue;

                if (i == previousColorIndex)
                {
                    newIndex = optionPosition;
                    break;
                }

                optionPosition++;
            }

            dropdown.SetValueWithoutNotify(newIndex);
        }

        // When Player 1 changes color, rebuild Player 2's dropdown excluding that color
        private void OnPlayerOneColorChanged(int _)
        {
            if (_isUpdatingDropdowns) return;

            _isUpdatingDropdowns = true;
            int selectedIndex = GetColorIndex(_playerOneColorDropdown);
            PopulateDropdown(_playerTwoColorDropdown, excludeIndex: selectedIndex);
            _isUpdatingDropdowns = false;
        }

        // When Player 2 changes color, rebuild Player 1's dropdown excluding that color
        private void OnPlayerTwoColorChanged(int _)
        {
            if (_isUpdatingDropdowns) return;

            _isUpdatingDropdowns = true;
            int selectedIndex = GetColorIndex(_playerTwoColorDropdown);
            PopulateDropdown(_playerOneColorDropdown, excludeIndex: selectedIndex);
            _isUpdatingDropdowns = false;
        }

        // Shows or hides the Player 2 setup card based on the toggle state
        private void OnSinglePlayerToggled(bool isSinglePlayer)
        {
            _playerTwoSetupCard.SetActive(!isSinglePlayer);

            if (isSinglePlayer && _simulationModeToggle.isOn)
                _simulationModeToggle.SetIsOnWithoutNotify(false);

            _simulationModeToggle.interactable = !isSinglePlayer;
        }

        // Shows or hides both player setup cards for simulation mode
        private void OnSimulationModeToggled(bool isSimulationMode)
        {
            _playerOneSetupCard.SetActive(!isSimulationMode);
            _playerTwoSetupCard.SetActive(!isSimulationMode);

            if (isSimulationMode && _singlePlayerToggle.isOn)
                _singlePlayerToggle.SetIsOnWithoutNotify(false);

            _singlePlayerToggle.interactable = !isSimulationMode;
        }


        // Commits session configuration and loads the game scene
        private void OnStartButtonClicked()
        {
            string p1Name = _playerOneNameInput.text;
            string p2Name = _playerTwoNameInput.text;

            Color p1Color = _colors[GetColorIndex(_playerOneColorDropdown)];
            Color p2Color = _colors[GetColorIndex(_playerTwoColorDropdown)];

            bool isSinglePlayer = _singlePlayerToggle.isOn;
            bool isSimulationMode = _simulationModeToggle.isOn;

            SessionConfig.Commit(
                p1Name, p2Name, p1Color, p2Color, isSinglePlayer, isSimulationMode
            );
            SceneManager.LoadScene(GlobalGameRegistry.GameLevelScene);
        }
    }

}
