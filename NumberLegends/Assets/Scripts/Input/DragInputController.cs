using NumberLegends.Core;
using UnityEngine;

namespace NumberLegends.Input
{
    /// <summary>
    /// One-finger control (PDR §7): the player drags anywhere on the screen and
    /// the hero follows the drag direction. Uses relative drag deltas rather than
    /// tap-to-move so small hands never need to touch the character itself.
    /// Falls back to the mouse in the editor for testing.
    /// </summary>
    public class DragInputController : MonoBehaviour
    {
        [Tooltip("Screen-space drag distance (in inches) for full movement speed.")]
        [SerializeField] private float fullSpeedDragInches = 0.5f;

        /// <summary>Normalized movement direction with magnitude 0..1.</summary>
        public Vector2 MoveInput { get; private set; }

        public bool IsDragging { get; private set; }

        private Vector2 dragOrigin;

        private void Update()
        {
            if (GameManager.Instance != null &&
                GameManager.Instance.State is not (GameState.Playing or GameState.BossBattle))
            {
                StopDrag();
                return;
            }

            if (UnityEngine.Input.touchCount > 0)
                ReadTouch(UnityEngine.Input.GetTouch(0));
            else
                ReadMouse();
        }

        private void ReadTouch(Touch touch)
        {
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    BeginDrag(touch.position);
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    UpdateDrag(touch.position);
                    break;
                default:
                    StopDrag();
                    break;
            }
        }

        private void ReadMouse()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
                BeginDrag(UnityEngine.Input.mousePosition);
            else if (UnityEngine.Input.GetMouseButton(0))
                UpdateDrag(UnityEngine.Input.mousePosition);
            else
                StopDrag();
        }

        private void BeginDrag(Vector2 position)
        {
            IsDragging = true;
            dragOrigin = position;
        }

        private void UpdateDrag(Vector2 position)
        {
            if (!IsDragging)
            {
                BeginDrag(position);
                return;
            }

            float dpi = Screen.dpi > 0f ? Screen.dpi : 160f;
            float fullSpeedPixels = fullSpeedDragInches * dpi;

            Vector2 delta = position - dragOrigin;
            MoveInput = Vector2.ClampMagnitude(delta / fullSpeedPixels, 1f);

            // Floating origin: keep the virtual joystick near the finger so
            // reversing direction responds instantly.
            if (delta.magnitude > fullSpeedPixels)
                dragOrigin = position - delta.normalized * fullSpeedPixels;
        }

        private void StopDrag()
        {
            IsDragging = false;
            MoveInput = Vector2.zero;
        }
    }
}
