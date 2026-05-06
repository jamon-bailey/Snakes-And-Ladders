
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-27-2026

namespace SnakesAndLadders.Domain {

    // Immutable record of everything that happened during a
    // single player turn.
    public readonly struct PlayerTurn {
        public readonly int PlayerId;         // ID of the player who took this turn
        public readonly byte DiceResult;      // Value returned by dice roll
        public readonly byte LandedTile;      // Raw tile before snake/ladder resolution
        public readonly byte FinalPosition;   // Resolved tile after snake/ladder applied

        public PlayerTurn(int playerId, byte diceResult, byte landedTile, byte finalPosition)
        {
            this.PlayerId = playerId;
            this.DiceResult = diceResult;
            this.LandedTile = landedTile;
            this.FinalPosition = finalPosition;
        }
    }

}
