
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-28-2026

using System.Collections.Generic;

namespace SnakesAndLadders.Domain {

    // Holds all tile transitions for the board. Only special tiles are
    // stored, all other tiles are implicitly normal.
    public class TransitionMap {
        private readonly Dictionary<byte, TileTransition> _transitions;

        // Expects a dictionary keyed by tile number (1-100),
        // containing only tiles that have a special effect (snake or ladder)
        public TransitionMap(Dictionary<byte, TileTransition> transitions)
        {
            this._transitions = transitions;
        }

        // Returns the TileTransition for the given tile number.
        // If the tile has no special effect, returns a default None transition.
        public TileTransition Resolve(byte tileNumber)
        {
            if (this._transitions.ContainsKey(tileNumber))
                return this._transitions[tileNumber];

            return new TileTransition(TileAction.None, tileNumber);
        }

        // Returns the number of special tiles registered in the map
        public int SpecialTileCount => this._transitions.Count;
    }

}
