
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-27-2026

namespace SnakesAndLadders.Domain {

    // Represents a single player in the game.
    // Tracks identity and current board position.
    // Position is always an absolute tile number.
    public class Player {
        public readonly int PlayerId;                 // Unique player identifier
        public readonly string PlayerName;            // Player display name
        public readonly bool isCpuPlayer;             // Indicates if player is CPU
        public byte Position { get; private set; }    // Player current tile index

        public Player(int id, string name)
        {
            this.PlayerId = id;
            this.PlayerName = name;
            this.isCpuPlayer = false;
            this.Position = 0;
        }

        public Player(int id, string name, bool isCpu)
        {
            this.PlayerId = id;
            this.PlayerName = name;
            this.isCpuPlayer = isCpu;
            this.Position = 0;
        }

        // Moves the player to an absolute tile number.
        public void SetPosition(byte tile)
        {
            this.Position = tile;
        }
    }

}
