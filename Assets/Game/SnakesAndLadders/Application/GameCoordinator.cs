
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 03-02-2026

using SnakesAndLadders.Domain;
using SnakesAndLadders.Presentation.UI;
using SnakesAndLadders.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SnakesAndLadders.Application {

    // Central game orchestrator. Attached to GameManager GameObject in the scene.
    // Owns all top-level game state and coordinates the flow between domain logic
    // and presentation.
    public class GameCoordinator : MonoBehaviour {

        [Header("Player Tokens")]
        // Assign player token GameObjects in Inspector.
        [SerializeField] private PlayerToken _playerOneToken;
        [SerializeField] private PlayerToken _playerTwoToken;

        [Header("CPU Settings")]
        // Delay in seconds before the CPU automatically rolls on its turn
        [SerializeField] private float _cpuRollDelay = 1.2f;

        [Header("HUD")]
        // Assign game HUD Canvas in Inspector.
        [SerializeField] private GameHUD _gameHUD;

        [Header("Turn Timer")]
        // Seconds player has to roll before the turn auto-advances
        [SerializeField] private float _turnTimeLimit = 10f;


        // Fired when the turn passes to the next player. Passes the newly active player.
        public event Action<Player> OnTurnChanged;
        // Fired after a player has moved. Passes the turn record containing roll and final position.
        public event Action<PlayerTurn> OnPlayerMoved;
        // Fired when a player reaches the final tile and wins. Passes the winning player.
        public event Action<Player> OnGameWon;
        // Fired when player token movement begins.
        public event Action OnMovementStarted;
        // Fired when player token movement completes.
        public event Action OnMovementEnded;
        // Fired each second while a player turn timer is active.
        public event Action<int> OnTimerTick;
        // Fired when timer is cancelled or expired (hide countdown)
        public event Action OnTimerEnded;
        // Fired after a turn is appended or history is truncated by a rewind.
        public event Action<List<PlayerTurn>> OnHistoryChanged;

        private GameBoard _gameBoard;
        private Player[] _players;
        private PlayerToken[] _playerTokens;
        private byte _playerTurnIndex;
        private bool _gameOver;
        private bool _isTurnInProgress;
        private Coroutine _turnTimerCoroutine;
        private List<PlayerTurn> _turnHistory;
        private List<(byte p1Position, byte p2Position)> _positionSnapshots;

        private void Awake()
        {
            // Awake is called the instant the GameObject is created.
            // All game systems are initialized here before anything else runs.
            InitializeGame();
        }

        private void Start()
        {
            // Called once before the first frame after Awake.
            // Used here to push initial state to the HUD once all objects are ready.

            // Fire the initial turn event so the HUD reflects the starting state
            // before any roll has been made.
            OnTurnChanged?.Invoke(_players[_playerTurnIndex]);

            // Bootsrap player gameplay if simulation mode
            if (_players[_playerTurnIndex].isCpuPlayer)
                StartCoroutine(CpuRoll());
        }

        private void InitializeGame()
        {
            _gameOver = false;
            _isTurnInProgress = false;
            _playerTurnIndex = 0;
            _turnHistory = new List<PlayerTurn>();
            _positionSnapshots = new List<(byte, byte)>();

            // Initialize players with unique IDs and their display names
            _players = new Player[] {
                new Player(
                    0,
                    SessionConfig.PlayerOneName,
                    isCpu: SessionConfig.IsSimulationMode
                ),
                new Player(
                    1,
                    SessionConfig.PlayerTwoName,
                    isCpu: SessionConfig.IsSinglePlayer || SessionConfig.IsSimulationMode
                )
            };

            // Bind tokens to their respective players
            _playerTokens = new PlayerToken[] {_playerOneToken, _playerTwoToken};
            _playerOneToken.Initialize(_players[0]);
            _playerOneToken.SetColor(SessionConfig.PlayerOneColor);
            _playerTwoToken.Initialize(_players[1]);
            _playerTwoToken.SetColor(SessionConfig.PlayerTwoColor);

            // Define all snakes and ladders on the board.
            // Key: tile number the player lands on.
            // Value: TileTransition describing the action and absolute destination.
            Dictionary<byte, TileTransition> transitions = new Dictionary<byte, TileTransition>
            {
                // Ladders (player moves up)
                {3,  new TileTransition(TileAction.LadderBase, 9)},
                {12,  new TileTransition(TileAction.LadderBase, 18)},
                {16,  new TileTransition(TileAction.LadderBase, 21)},

                // Snakes (player moves down)
                {8, new TileTransition(TileAction.SnakeHead, 4)},
                {14, new TileTransition(TileAction.SnakeHead, 7)},
                {20, new TileTransition(TileAction.SnakeHead, 13)},
                {23, new TileTransition(TileAction.SnakeHead, 10)},
            };

            _gameBoard = new GameBoard(transitions);

            // Pass player references to the HUD so it can display names
            if (_gameHUD != null)
                _gameHUD.Initialize(_players);

            Debug.Log(
                $"\nGame initialized: " +
                $"{SessionConfig.PlayerOneName} vs {SessionConfig.PlayerTwoName}"
            );
        }

        // Triggered by dice roll when the roll button is clicked.
        public void ExecuteTurn()
        {
            if (_gameOver)
            {
                Debug.LogWarning(
                    $"{GlobalGameRegistry.GameLogPrefix} ExecuteTurn called but " +
                    $"game is already over."
                );
                return;
            }

            // Guard against re-entry while a turn sequence is already running
            if (_isTurnInProgress)
            {
                Debug.LogWarning(
                    $"{GlobalGameRegistry.GameLogPrefix} ExecuteTurn called while a " +
                    "turn is already in progress. Ignoring."
                );
                return;
            }

            // Cancel running timer if player rolled before it expired
            CancelTurnTimer();

            StartCoroutine(ExecuteTurnSequence());
        }

        // Drives the full turn sequence as a coroutine so we can wait
        // for token movement to complete before advancing next turn.
        private IEnumerator ExecuteTurnSequence()
        {
            _isTurnInProgress = true;
            Player currentPlayer = _players[_playerTurnIndex];
            PlayerToken currentToken = _playerTokens[_playerTurnIndex];

            // Roll the dice
            byte roll = Dice.Roll();

            Debug.Log(
                $"{GlobalGameRegistry.GameLogPrefix} {currentPlayer.PlayerName} " +
                $"rolled a {roll}."
            );

            // raw tile before resolution
            byte landedTileNumber = _gameBoard.GetLandedTile(currentPlayer.Position, roll);
            // Resolve final position accounting for snakes and ladders
            byte finalPosition = _gameBoard.ResolveMove(currentPlayer.Position, roll);

            // Apply resolved position to the player
            currentPlayer.SetPosition(finalPosition);

            Debug.Log(
                $"{GlobalGameRegistry.GameLogPrefix} {currentPlayer.PlayerName} " +
                $"moves to tile {finalPosition}."
            );

            // Build a turn record and notify the HUD of the roll result
            PlayerTurn turnRecord = new PlayerTurn(
                currentPlayer.PlayerId,
                roll,
                landedTileNumber,
                finalPosition
            );

            // Record turn and snapshot both player positions after this move
            _turnHistory.Add(turnRecord);
            _positionSnapshots.Add((_players[0].Position, _players[1].Position));
            OnHistoryChanged?.Invoke(_turnHistory);

            // Signal that player turn occured
            OnPlayerMoved?.Invoke(turnRecord);
            // Signal that token movement is beginning
            OnMovementStarted?.Invoke();

            // Move the token tile by tile and wait for it to finish
            BoardTile landedTile = _gameBoard.Tiles.GetTile(landedTileNumber);
            BoardTile destination = _gameBoard.Tiles.GetTile(finalPosition);
            currentToken.MoveTo(landedTile, destination, _gameBoard.Tiles);

            // Wait for the token to finish its full movement sequence
            yield return new WaitUntil(() => !currentToken.IsMoving);

            // Signal that token movement has ended
            OnMovementEnded?.Invoke();

            _isTurnInProgress = false;

            // Check if this move won the game (if so stop here dont advance turn)
            if (CheckWinCondition(currentPlayer))
                yield break;

            // Pass the turn to the next player
            AdvanceTurn();
        }

        // Restores both players and tokens to the state at the given history index.
        public void RewindToTurn(int index)
        {
            if (index < 0 || index >= _positionSnapshots.Count)
            {
                Debug.LogWarning(
                    $"{GlobalGameRegistry.GameLogPrefix} RewindToTurn: " +
                    "index {index} is out of range."
                );
                return;
            }

            // Restore player positions from snapshot
            (byte p1Pos, byte p2Pos) = _positionSnapshots[index];
            _players[0].SetPosition(p1Pos);
            _players[1].SetPosition(p2Pos);

            // Snap tokens instantly to their restored positions
            BoardTile p1Tile = _gameBoard.Tiles.GetTile(p1Pos);
            BoardTile p2Tile = _gameBoard.Tiles.GetTile(p2Pos);

            if (p1Tile != null)
                _playerTokens[0].SnapToTile(p1Tile);

            if (p2Tile != null)
                _playerTokens[1].SnapToTile(p2Tile);

            int truncateFrom = index + 1;

            // Truncate history
            if (truncateFrom < _turnHistory.Count)
            {
                _turnHistory.RemoveRange(truncateFrom, _turnHistory.Count - truncateFrom);
                _positionSnapshots.RemoveRange(truncateFrom, _positionSnapshots.Count - truncateFrom);
            }

            // Determine whose turn it is after the rewind.
            _playerTurnIndex = _turnHistory[index].PlayerId == 0 ? (byte)1 : (byte)0;

            // Notify listeners that history has changed after truncation
            OnHistoryChanged?.Invoke(_turnHistory);
            OnTurnChanged?.Invoke(_players[_playerTurnIndex]);

            Debug.Log($"{GlobalGameRegistry.GameLogPrefix} Rewound to turn {index + 1}. " +
                      $"It is now {_players[_playerTurnIndex].PlayerName}'s turn.");
        }

        // Starts a countdown for real player turns.
        private IEnumerator TurnTimerCoroutine()
        {
            int remaining = Mathf.RoundToInt(_turnTimeLimit);

            while (remaining > 0)
            {
                OnTimerTick?.Invoke(remaining);
                yield return new WaitForSeconds(1f);
                remaining--;
            }

            OnTimerEnded?.Invoke();

            Debug.Log(
                $"{GlobalGameRegistry.GameLogPrefix} Player ran out of time. Turn skipped."
            );

            // Timer expired (GET SKIPPED DAWG)
            AdvanceTurn();
        }

        // Cancels the active turn timer and notifies the HUD to hide the countdown
        private void CancelTurnTimer()
        {
            if (_turnTimerCoroutine != null)
            {
                StopCoroutine(_turnTimerCoroutine);
                _turnTimerCoroutine = null;
                OnTimerEnded?.Invoke();
            }
        }

        // Checks whether the given player has reached or passed the final tile.
        private bool CheckWinCondition(Player player)
        {
            if (player.Position < (byte)_gameBoard.Tiles.TileCount)
                return false;

            _gameOver = true;

            Debug.Log(
                $"{GlobalGameRegistry.GameLogPrefix} {player.PlayerName} wins!"
            );

            OnGameWon?.Invoke(player);

            return true;
        }

        // Advances the turn index to the next player
        private void AdvanceTurn()
        {
            _playerTurnIndex = (byte)((_playerTurnIndex + 1) % _players.Length);

            Debug.Log(
                $"{GlobalGameRegistry.GameLogPrefix} It's now " +
                $"{_players[_playerTurnIndex].PlayerName}'s turn."
            );

            OnTurnChanged?.Invoke(_players[_playerTurnIndex]);

            // Check if this is single-player and it's the CPU's turn
            if (SessionConfig.IsSinglePlayer && _playerTurnIndex == 1)
                StartCoroutine(CpuRoll());

            // Auto-roll if the incoming player is CPU-controlled,
            // otherwise start the turn timer for real player
            if (_players[_playerTurnIndex].isCpuPlayer)
                StartCoroutine(CpuRoll());
            else
                _turnTimerCoroutine = StartCoroutine(TurnTimerCoroutine());
        }

        // Waits for the configured delay then executes the CPU's turn automatically
        private IEnumerator CpuRoll()
        {
            yield return new WaitForSeconds(_cpuRollDelay);
            ExecuteTurn(); // This is really coroutine 'ExecuteTurnSequence()'
        }
    }

}
