
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-28-2026

using SnakesAndLadders.Utility;
using System.Collections.Generic;

namespace SnakesAndLadders.Domain {

    // Represents the Snakes and Ladders game board.
    // Owns the transition map (snakes and ladders logic) and the
    // tile manager (physical tiles). Responsible for resolving a
    // player's final position after a dice roll.
    public class GameBoard {
        private readonly TransitionMap _transitions;    // Special tile indicators
        private readonly TileManager _tiles;            // Game board tile models
        private readonly byte _finalTile;               // Winning board tile index

        public TileManager Tiles => this._tiles;        // Game board tile model manager

        public GameBoard(Dictionary<byte, TileTransition> transitions)
        {
            this._transitions = new TransitionMap(transitions);
            this._tiles = new TileManager(GlobalGameRegistry.BoardTilesParentID);

            // Tile numbers are 1-based so the final tile equals the tile count.
            this._finalTile = (byte)this._tiles.TileCount;

            // Initialize all BoardTile components with their logical identity
            // and transition data with both systems constructed.
            this._tiles.InitializeTiles(this._transitions);

            ValidateTransitions();
        }

        // Returns the raw tile number a player would land on after a dice roll,
        // clamped to the final tile if the roll would exceed the board boundary.
        public byte GetLandedTile(byte currentPosition, byte roll)
        {
            byte landedTile = (byte)(currentPosition + roll);

            // If the roll would take the player past the final tile
            // return current position (player doesnt move)
            if (landedTile > this._finalTile)
                return currentPosition;

            return landedTile;
        }

        // Resolves a player's final board position after rolling the dice.
        // Accounts for board boundary and any snake or ladder on the landed tile.
        // Returns the absolute tile number the player should be moved to.
        public byte ResolveMove(byte currentPosition, byte roll)
        {
            byte landedTile = GetLandedTile(currentPosition, roll);

            // Player exceeded boundary; return early
            if (landedTile == currentPosition)
                return currentPosition;

            // Check if the landed tile has a special effect (snake or ladder)
            TileTransition transition = this._transitions.Resolve(landedTile);

            return transition.TileEffect == TileAction.None
                ? landedTile
                : transition.DestinationTile;
        }

        // Validates that all special tile destinations fall within board bounds.
        private void ValidateTransitions()
        {
            // Validation logic will be implemented once BoardTile and
            // TileManager are fully realized in Phase 2.
            // At that point we can cross-reference transition destinations
            // against the actual tile list from TileManager.
            // Log a warning for any transition that references an out-of-range tile.
            // TODO : IMPLEMENTATION INCOMPLETE!!!
        }
    }

}
