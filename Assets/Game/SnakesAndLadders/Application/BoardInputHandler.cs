
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 03-04-2026

using SnakesAndLadders.Domain;
using SnakesAndLadders.Presentation.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SnakesAndLadders.Application {

    // Attached to the GameManager GameObject alongside GameCoordinator.
    // Handles secondary mouse interaction (raycasting against board tiles)
    public class BoardInputHandler : MonoBehaviour {

        [Header("References")]
        [SerializeField] private Camera _camera;
        [SerializeField] private GameHUD _gameHUD;

        [Header("Settings")]
        // Only GameObjects on this layer will be detected by the raycast.
        [SerializeField] private LayerMask _tileMask;

        // The tile the mouse is currently hovering over (null if none)
        private BoardTile _hoveredTile;

        private void Start()
        {
            // Fall back to Camera.main if no camera was assigned in the Inspector
            if (_camera == null)
            {
                _camera = Camera.main;

                if ( _camera == null )
                {
                    Debug.LogError(
                        "BoardInputHandler: No camera assigned and Camera.main " +
                        "is null. Assign a camera in the Inspector."
                    );
                }
            }

            if (_gameHUD == null)
            {
                Debug.LogError(
                    "BoardInputHandler: No GameHUD reference assigned in the Inspector."
                );
            }
        }

        private void Update()
        {
            DetectHoveredTile();
        }

        // Casts a ray from the camera through the current mouse position each frame.
        private void DetectHoveredTile()
        {
            if (_camera == null || _gameHUD == null)
                return;

            Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
            Ray ray = _camera.ScreenPointToRay(mouseScreenPosition);
            BoardTile hitTile = null;

            // Raycast against only the tile layer to avoid false hits on other things
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _tileMask))
            {
                // The ray might hit a child cube rather than the root tile GameObject.
                // Walk up the hierarchy to find the BoardTile component.
                hitTile = hit.collider.GetComponentInParent<BoardTile>();
            }

            // Nothing has changed
            if (hitTile == _hoveredTile)
                return;

            // Mouse left the previous tile
            if (_hoveredTile != null)
            {
                _hoveredTile.OnHoverExit();
                _gameHUD.HideTileInfo();
            }

            // Mouse entered a new tile
            if (hitTile != null)
            {
                hitTile.OnHoverEnter();
                _gameHUD.ShowTileInfo(hitTile);
            }

            _hoveredTile = hitTile;
        }
    }

}