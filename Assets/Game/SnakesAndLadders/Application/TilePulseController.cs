
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 3 Project)
// 04-25-2026

using SnakesAndLadders.Domain;
using SnakesAndLadders.Utility;
using UnityEngine;

namespace SnakesAndLadders.Application {

    // Attached to GameManager GameObject alongside GameCoordinator and BoardInputHandler.
    public class TilePulseController : MonoBehaviour {

        private void Start()
        {
            PulseTilesByTag(GlobalGameRegistry.SnakeTileTag);
            PulseTilesByTag(GlobalGameRegistry.LadderTileTag);
        }

        // Finds all GameObjects with the given tag, retrieves their BoardTile
        // component, and starts a pulse using the tile's existing default color.
        private void PulseTilesByTag(string tag)
        {
            GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag(tag);

            foreach (GameObject obj in taggedObjects)
            {
                // The tag may be on the root or a child
                BoardTile tile = obj.GetComponentInParent<BoardTile>();

                if (tile == null)
                {
                    Debug.LogWarning(
                        $"TilePulseController: GameObject '{obj.name}' is tagged '{tag}' " +
                        $"but no BoardTile component was found in its hierarchy. Skipping."
                    );
                    continue;
                }

                // Use the tile's own default color as the pulse base so no color is overridden
                tile.StartPulse(tile.GetDefaultColor());
            }
        }
    }

}
