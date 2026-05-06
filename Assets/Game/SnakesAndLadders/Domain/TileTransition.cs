
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-28-2026

namespace SnakesAndLadders.Domain {

    // Defines the type of action that occurs when a player lands on a tile
    public enum TileAction : byte {
        None,           // Standard tile, no special action
        LadderBase,     // Bottom of a ladder, player moves up to DestinationTile
        SnakeHead       // Head of a snake, player moves down to DestinationTile
    }

    // Represents the transition behaviour of a single board tile.
    // Tiles with Action == None are standard tiles with no effect.
    // Tiles with LadderBase or SnakeHead store the absolute destination
    // tile number the player should be moved to.
    public readonly struct TileTransition {
        public readonly TileAction TileEffect;
        public readonly byte DestinationTile;

        public TileTransition(TileAction effect, byte destinationTile)
        {
            this.TileEffect = effect;
            this.DestinationTile = destinationTile;
        }
    }

}
