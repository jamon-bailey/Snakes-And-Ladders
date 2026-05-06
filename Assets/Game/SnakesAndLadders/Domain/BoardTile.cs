
// Jamon Bailey <jtb66@njit.edu>
// (Cesar Garrido, John DeHuff)
// IT-201-020 (Sprint 1 Project)
// 03-02-2026

using UnityEngine;
using System.Collections;

namespace SnakesAndLadders.Domain {

    // Attached to each tile GameObject in the scene.
    // Represents a single physical tile on the Snakes and Ladders board.
    public class BoardTile : MonoBehaviour {

        // The 1-based tile number this GameObject represents on the board.
        public byte TileNumber { get; private set; }

        // The transition data associated with this tile (None, LadderBase, or SnakeHead).
        public TileTransition Transition { get; private set; }

        // All Renderers belonging to the child cubes that compose the tile.
        private Renderer[] _childRenderers;
        private Color _defaultColor;
        private bool _isHighlighted;
        private bool _isPulsing;
        private Color _pulseBaseColor;
        private Coroutine _pulseCoroutine;

        // How fast the tile pulse oscillates
        private const float PulseSpeed = 2.5f;
        // How much brighter the pulse peaks relative to base color
        private const float PulseIntensity = 0.45f;

        // The world position where a player token should be placed on this tile.
        // Defaults to slightly above the tile surface if no anchor child is found.
        private Vector3 _tokenAnchor;

        // Returns the tile's default color.
        public Color GetDefaultColor() => _defaultColor;

        private void Awake()
        {
            // Cache all child Renderers the tile is composed of
            _childRenderers = GetComponentsInChildren<Renderer>();

            if (_childRenderers == null || _childRenderers.Length == 0)
            {
                Debug.LogWarning(
                    $"BoardTile [{name}]: No child Renderers found. " +
                    $"Visual state changes will have no effect."
                );
            }
            else
            {
                // All child cubes share the same color
                _defaultColor = _childRenderers[0].material.color;
            }

            // Default token anchor sits above the tile root center
            _tokenAnchor = transform.position + Vector3.up * 0.6f;
        }

        // Called by TileManager after scene retrieval to assign this tile's
        // logical identity and transition data.
        public void Initialize(byte tileNumber, TileTransition transition)
        {
            this.TileNumber = tileNumber;
            this.Transition = transition;
        }

        // Starts a looping sine-driven color pulse between the base color and a brightened variant.
        public void StartPulse(Color baseColor)
        {
            _pulseBaseColor = baseColor;
            _isPulsing = true;

            if (_pulseCoroutine != null)
                StopCoroutine(_pulseCoroutine);

            _pulseCoroutine = StartCoroutine(PulseCoroutine());
        }

        // Stops the pulse and restores the tile to its default color
        public void StopPulse()
        {
            _isPulsing = false;

            if (_pulseCoroutine != null)
            {
                StopCoroutine(_pulseCoroutine);
                _pulseCoroutine = null;
            }

            ApplyColor(_defaultColor);
        }

        // Loops indefinitely, oscillating tile color using a sine wave
        private IEnumerator PulseCoroutine()
        {
            while (_isPulsing)
            {
                // Sine wave oscillates between 0 and 1
                float t = (Mathf.Sin(Time.time * PulseSpeed) + 1f) / 2f;
                Color pulsedColor = Color.Lerp(_pulseBaseColor, _pulseBaseColor + Color.white * PulseIntensity, t);
                ApplyColor(pulsedColor);
                yield return null;
            }
        }

        // Highlights or unhighlights this tile.
        public void SetHighlight(bool highlighted)
        {
            if (_childRenderers == null || _childRenderers.Length == 0)
                return;

            _isHighlighted = highlighted;

            if (highlighted)
            {
                // Suspend pulse while hovered
                if (_pulseCoroutine != null)
                {
                    StopCoroutine(_pulseCoroutine);
                    _pulseCoroutine = null;
                }

                ApplyColor(Color.yellow);
            }
            else
            {
                // Resume pulse if this tile was pulsing before hover
                if (_isPulsing)
                    _pulseCoroutine = StartCoroutine(PulseCoroutine());
                else
                    ApplyColor(_defaultColor);
            }
        }

        // Resets this tile to its default visual appearance.
        public void ResetVisualState()
        {
            StopPulse();
            _isHighlighted = false;
            ApplyColor(_defaultColor);
        }

        // Applies a color to all child Renderers uniformly
        private void ApplyColor(Color color)
        {
            foreach (Renderer r in _childRenderers)
                r.material.color = color;
        }

        // Returns the world position where a player token should be placed on this tile.
        public Vector3 GetTokenAnchor()
        {
            return _tokenAnchor;
        }

        // Called when this tile is hovered over by the mouse.
        public void OnHoverEnter()
        {
            if (!_isHighlighted)
                SetHighlight(true);
        }

        // Called when the mouse stops hovering over this tile.
        public void OnHoverExit()
        {
            if (_isHighlighted)
                SetHighlight(false);
        }

        // Displays tile info in the Unity Inspector when selected.
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(transform.position + Vector3.up * 0.6f, 0.1f);
        }
    }

}