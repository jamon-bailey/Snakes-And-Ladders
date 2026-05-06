
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 03-04-2026

using SnakesAndLadders.Domain;
using System.Collections;
using UnityEngine;

namespace SnakesAndLadders.Domain {

    // Attached to each player token GameObject in the scene.
    // Represents a physical player piece on the board.
    // Handles tile-by-tile animated movement across the board,
    // including snake and ladder resolution sequences.
    public class PlayerToken : MonoBehaviour {

        // The Player this token represents.
        public Player Owner { get; private set; }

        // The tile this token currently occupies
        private BoardTile _currentTile;

        public bool IsMoving { get; private set; }

        // How long (in seconds) each single tile-to-tile hop takes
        [SerializeField] private float _hopDuration = 0.15f;

        // How long the token pauses on a snake head or ladder base
        // before the transition animation begins
        [SerializeField] private float _transitionPauseDuration = 0.4f;

        // How high above the tile anchor the token rises during each hop
        [SerializeField] private float _hopHeight = 0.4f;

        // Scale the token animates to when it first enters the board.
        [SerializeField] private Vector3 _spawnTargetScale = new Vector3(0.5f, 0.5f, 0.5f);
        // Starting player token scale.
        private readonly Vector3 _spawnFromScale = Vector3.zero;
        [SerializeField] private float _spawnScaleDuration = 0.25f;

        // Called by GameCoordinator to bind this token to its owning player.
        public void Initialize(Player owner)
        {
            this.Owner = owner;
            this.IsMoving = false;

            // Token starts scaled to zero and off the board until the first roll
            this.transform.localScale = Vector3.zero;
            this.gameObject.SetActive(true);
        }

        // Applies a color to all child renderers on this token.
        public void SetColor(Color color)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();

            foreach (Renderer r in renderers)
                r.material.color = color;
        }

        // Moves the token tile by tile from its current position to the destination.
        // On the first move the token spawns onto the board at tile 1 first,
        // then travels normally from there.
        public void MoveTo(BoardTile landedTile, BoardTile finalDestination, TileManager tileManager)
        {
            if (IsMoving)
            {
                Debug.LogWarning(
                    $"PlayerToken [{Owner.PlayerName}]: MoveTo() called while " +
                    $"already moving. Ignoring."
                );
                return;
            }

            StartCoroutine(MoveSequence(landedTile, finalDestination, tileManager));
        }

        // Instantly places the token on the given tile without animation.
        public void SnapToTile(BoardTile tile)
        {
            transform.position = tile.GetTokenAnchor();
            _currentTile = tile;

            // Ensure token is visible if it wasn't yet
            if (transform.localScale == Vector3.zero)
                transform.localScale = _spawnTargetScale;
        }

        // Drives the full tile-by-tile movement sequence from current tile to destination.
        // Handles both normal movement and snake/ladder transition animations.
        private IEnumerator MoveSequence(BoardTile landedTile, BoardTile finalDestination, TileManager tileManager)
        {
            IsMoving = true;

            // First Entry (spawn onto board)
            if (_currentTile == null)
            {
                BoardTile spawnTile = tileManager.GetTile(1);
                yield return StartCoroutine(SpawnOnTile(spawnTile));
                _currentTile = spawnTile;
            }

            // Step through each tile from current to landed tile
            // (this covers the raw dice movement before any snake/
            // ladder resolution. We walk tile by tile so the token
            // visibly travels its path.
            for (byte i = (byte)(_currentTile.TileNumber + 1); i <= landedTile.TileNumber; i++)
            {
                BoardTile nextTile = tileManager.GetTile(i);

                if (nextTile == null)
                    break;

                yield return StartCoroutine(HopToTile(nextTile));
                _currentTile = nextTile;
            }

            // If the destination involves a transition (snake or ladder),
            // the landed tile is the snake head or ladder base, walk there
            // first, then animate the transition separately.
            if (landedTile.TileNumber != finalDestination.TileNumber)
            {
                yield return new WaitForSeconds(_transitionPauseDuration);
                yield return StartCoroutine(HopToTile(finalDestination));
                _currentTile = finalDestination;
            }

            IsMoving = false;
        }

        // Lerp the token from its current position to the target tile anchor.
        private IEnumerator HopToTile(BoardTile tile)
        {
            Vector3 startPos = transform.position;
            Vector3 endPos = tile.GetTokenAnchor();
            float elapsed = 0f;

            while (elapsed < _hopDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed/_hopDuration);

                // Lerp horizontally between start and end
                Vector3 flatPos = Vector3.Lerp(startPos, endPos, t);

                // Add a vertical arc using a sine curve so the hop feels natural
                float arc = Mathf.Sin(t * Mathf.PI) * _hopHeight;
                transform.position = flatPos + Vector3.up * arc;

                yield return null;
            }

            // Snap to exact anchor position once the hop completes
            transform.position = endPos;
        }

        // Scales the token from zero to full size on the first tile it enters.
        private IEnumerator SpawnOnTile(BoardTile tile)
        {
            transform.position = tile.GetTokenAnchor();
            float elapsed = 0f;

            while (elapsed < _spawnScaleDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed/_spawnScaleDuration);
                transform.localScale = Vector3.Lerp(_spawnFromScale, _spawnTargetScale, t);
                yield return null;
            }

            transform.localScale = _spawnTargetScale;
        }
    }

}
