
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 02-28-2026

using SnakesAndLadders.Utility;
using System.Collections.Generic;
using UnityEngine;

namespace SnakesAndLadders.Domain {

    // Manages all physical board tile GameObjects in the scene.
    // Provides a unified interface for accessing and commanding individual
    // tiles or all tiles in concert. Tiles are stored in order so that
    // list index 0 corresponds to tile number 1, index 99 to tile number 100.
    public class TileManager {

        // TODO : Migrate to List<BoardTile> once BoardTile is implemented in Phase 2
        private readonly List<BoardTile> _tiles;

        public TileManager(string tilesParentName)
        {
            this._tiles = RetrieveBoardTiles(tilesParentName);
        }

        // Returns the total number of tiles found in the scene
        public int TileCount => this._tiles.Count;

        // Returns the GameObject at the given tile index. (Provide a 1-based
        // tile number and it will be adjusted automatically)
        public BoardTile GetTile(byte tileNumber)
        {
            int index = tileNumber - 1;
            if (index < 0 || index >= this._tiles.Count)
            {
                Debug.LogError($"TileManager: Tile number {tileNumber} is out of range.");
                return null;
            }
            return this._tiles[index];
        }

        // Assigns logical identity and transition data to each tile after
        // the TransitionMap has been built.
        public void InitializeTiles(TransitionMap transitionMap)
        {
            for (int i = 0; i < this._tiles.Count; i++)
            {
                byte tileNumber = (byte)(i + 1);
                TileTransition transition = transitionMap.Resolve(tileNumber);
                this._tiles[i].Initialize(tileNumber, transition);
            }
        }

        public void HighlightTile(byte tileNumber)
        {
            BoardTile tile = GetTile(tileNumber);
            tile?.SetHighlight(true);
        }

        // Clears highlight from all tiles on the board
        public void ClearAllHighlights()
        {
            foreach (BoardTile tile in this._tiles)
                tile.SetHighlight(false);
        }

        // Resets all tiles to their default visual state
        public void ResetAllTiles()
        {
            foreach (BoardTile tile in this._tiles)
                tile.ResetVisualState();
        }

        // Finds the tiles parent GameObject in the scene and collects all
        // child GameObjects whose name begins with the expected tile prefix.
        // Tiles are added in scene hierarchy order.
        private static List<BoardTile> RetrieveBoardTiles(string tilesParentName)
        {
            List<BoardTile> tilesFound = new List<BoardTile>();

            GameObject tilesParent = GameObject.Find(tilesParentName);
            if ( tilesParent == null )
            {
                Debug.LogError($"TileManager: Could not find tiles parent GameObject '{tilesParentName}'. " +
                               $"Ensure it exists in the scene and matches GlobalGameRegistry.BoardTilesParentID.");
                return tilesFound;
            }

            foreach (Transform child in tilesParent.transform)
            {
                if (!child.gameObject.name.StartsWith(GlobalGameRegistry.TileNamePrefix))
                    continue;

                BoardTile tile = child.gameObject.GetComponent<BoardTile>();

                if (tile == null)
                {
                    Debug.LogWarning($"TileManager: GameObject '{child.gameObject.name}' matches the tile prefix " +
                                     $"but has no BoardTile component. Skipping.");
                    continue;
                }

                tilesFound.Add(tile);
            }

            if (tilesFound.Count == 0)
            {
                Debug.LogWarning($"TileManager: No valid BoardTile components found under '{tilesParentName}'. " +
                                 $"Ensure tile GameObjects are named with the prefix '{GlobalGameRegistry.TileNamePrefix}' " +
                                 $"and have a BoardTile component attached.");
            }

            return tilesFound;
        }
    }

}
