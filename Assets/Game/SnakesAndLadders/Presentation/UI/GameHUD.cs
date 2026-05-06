
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 03-03-2026

using SnakesAndLadders.Application;
using SnakesAndLadders.Domain;
using TMPro;
using UnityEngine;

namespace SnakesAndLadders.Presentation.UI {

    // Attached to the game UI canvas in the scene.
    // Reflects current game state to both players via on-screen text.
    // Subscribes to GameCoordinator events and updates displays reactively.
    public class GameHUD : MonoBehaviour {

        [Header("Score Panel")]
        [SerializeField] private TMP_Text _player1Label;
        [SerializeField] private TMP_Text _player1Score;
        [SerializeField] private TMP_Text _player2Label;
        [SerializeField] private TMP_Text _player2Score;

        [Header("Tile Info Panel")]
        [SerializeField] private GameObject _tileInfoPanel;
        [SerializeField] private TMP_Text _tileInfoText;

        [Header("References")]
        [SerializeField] private GameCoordinator _gameCoordinator;
        [SerializeField] private TMP_Text _timerDisplay;

        // Cached player references.
        private Player[] _players;

        private void Start()
        {
            // Validate that all references are assigned in the Inspector
            if (_player1Score == null)
                Debug.LogError("GameHUD: No TMP_Text reference assigned for Player 1 score.");
            if (_player2Score == null)
                Debug.LogError("GameHUD: No TMP_Text reference assigned for Player 2 score.");
            if (_tileInfoPanel == null)
                Debug.LogWarning("GameHUD: No tile info panel assigned. Tile hover info will not display.");
            if (_tileInfoText == null)
                Debug.LogWarning("GameHUD: No TMP_Text assigned for tile info. Tile hover info will not display.");
            if (_gameCoordinator == null)
                Debug.LogError("GameHUD: No GameCoordinator reference assigned in the Inspector.");

            // Ensure tile info panel and timer start hidden
            HideTileInfo();
            HideTimer();

            // Subscribe to coordinator events
            _gameCoordinator.OnPlayerMoved += HandlePlayerMoved;
            _gameCoordinator.OnTurnChanged += HandleTurnChanged;
            _gameCoordinator.OnGameWon += HandleGameWon;
            _gameCoordinator.OnTimerTick += HandleTimerTick;
            _gameCoordinator.OnTimerEnded += HandleTimerEnded;
        }

        private void OnDestroy()
        {
            if (_gameCoordinator == null)
                return;

            _gameCoordinator.OnPlayerMoved -= HandlePlayerMoved;
            _gameCoordinator.OnTurnChanged -= HandleTurnChanged;
            _gameCoordinator.OnGameWon -= HandleGameWon;
            _gameCoordinator.OnTimerTick -= HandleTimerTick;
            _gameCoordinator.OnTimerEnded -= HandleTimerEnded;
        }

        // Caches player references so the HUD can access player
        // information.
        public void Initialize(Player[] players)
        {
            _players = players;

            // Set the initial score display for each player before any roll is made
            _player1Score.text = "0";
            _player2Score.text = "0";

            _player1Label.text = players[0].PlayerName;
            _player2Label.text = players[1].PlayerName;

            UpdateTurnIndicators(0);
        }

        // Displays the tile number and its action type on the HUD.
        public void ShowTileInfo(BoardTile tile)
        {
            if (_tileInfoPanel == null || _tileInfoText == null)
                return;

            _tileInfoText.text = FormatTileInfo(tile);
            _tileInfoPanel.SetActive(true);
        }

        // Hides the tile info panel.
        public void HideTileInfo()
        {
            if (_tileInfoPanel == null)
                return;

            _tileInfoPanel.SetActive(false);
        }

        // After a player moves, refresh both score displays to reflect
        // the latest positions.
        private void HandlePlayerMoved(PlayerTurn turnRecord)
        {
            if (_players == null)
                return;

            TMP_Text display = GetScoreDisplayForPlayer(turnRecord.PlayerId);
            Player player = _players[turnRecord.PlayerId];

            if (display != null)
                display.text = $"{turnRecord.FinalPosition}";
        }

        // When the turn changes, highlight the active player's label
        // by appending a turn indicator to their score display.
        private void HandleTurnChanged(Player activePlayer)
        {
            if (_players == null)
                return;

            UpdateTurnIndicators(activePlayer.PlayerId);
        }

        // When the game is won, update the winner's display to show victory
        private void HandleGameWon(Player winner)
        {
            TMP_Text display = GetLabelDisplayForPlayer(winner.PlayerId);
            if (display != null)
                display.text = $"{winner.PlayerName} WON!";
        }

        // Updates the timer display with remaining seconds
        private void HandleTimerTick(int remainingSeconds)
        {
            if (_timerDisplay == null)
                return;

            _timerDisplay.gameObject.SetActive(true);
            _timerDisplay.text = $"Time: {remainingSeconds}s";
        }

        // Hides the timer display when the timer ends or is cancelled
        private void HandleTimerEnded()
        {
            HideTimer();
        }

        private void HideTimer()
        {
            if (_timerDisplay != null)
                _timerDisplay.gameObject.SetActive(false);
        }

        // Formats tile hover info into readable description.
        private string FormatTileInfo(BoardTile tile)
        {
            string actionDescription = tile.Transition.TileEffect switch
            {
                TileAction.LadderBase => $"Ladder -> Tile {tile.Transition.DestinationTile}",
                TileAction.SnakeHead => $"Snake -> Tile {tile.Transition.DestinationTile}",
                _ => "Normal Tile"
            };

            return $"Tile {tile.TileNumber}\n{actionDescription}";
        }

        // Returns the TMP_Text display associated with the given player ID
        private TMP_Text GetLabelDisplayForPlayer(int playerId)
        {
            return playerId == 0 ? _player1Label : _player2Label;
        }

        // Returns the TMP_Text display associated with the given player ID
        private TMP_Text GetScoreDisplayForPlayer(int playerId)
        {
            return playerId == 0 ? _player1Score : _player2Score;
        }

        // Appends a turn indicator to the active player's label and
        // strips it from the inactive player's label
        private void UpdateTurnIndicators(int activePlayerId)
        {
            if (_player1Label != null)
                _player1Label.text = activePlayerId == 0
                    ? $"> {_player1Label.text}"
                    : _player1Label.text.Replace("> ", "");

            if (_player2Label != null)
                _player2Label.text = activePlayerId == 1
                    ? $"> {_player2Label.text}"
                    : _player2Label.text.Replace("> ", "");
        }
    }

}
