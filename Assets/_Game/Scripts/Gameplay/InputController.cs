using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Handles touch and mouse pointer input via Unity's Input System for dragging puzzle blocks.
    /// </summary>
    public class InputController : MonoBehaviour
    {
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private GridManager gridManager;

        private BlockMovement _activeBlock;
        private bool _inputLocked;

        public void SetInputLocked(bool locked)
        {
            _inputLocked = locked;
            if (locked && _activeBlock != null)
            {
                _activeBlock.EndDrag();
                _activeBlock = null;
            }
        }

        private void Awake()
        {
            if (gameplayCamera == null) gameplayCamera = Camera.main;
        }

        private void Update()
        {
            if (_inputLocked || Time.timeScale <= 0f) return;

            var pointer = Pointer.current;
            if (pointer == null) return;

            if (pointer.press.wasPressedThisFrame)
            {
                if (IsPointerOverUI()) return;
                Vector3 world = ScreenToWorld(pointer.position.ReadValue());
                TryStartDrag(world);
            }
            else if (pointer.press.isPressed && _activeBlock != null)
            {
                Vector3 world = ScreenToWorld(pointer.position.ReadValue());
                _activeBlock.UpdateDrag(world);
            }
            else if (pointer.press.wasReleasedThisFrame && _activeBlock != null)
            {
                _activeBlock.EndDrag();
                _activeBlock = null;
            }
        }

        private void TryStartDrag(Vector3 worldPos)
        {
            if (gridManager == null) return;
            if (!gridManager.TryWorldToGrid(worldPos, out Vector2Int gridPos)) return;

            var block = gridManager.GetBlockMovementAt(gridPos);
            if (block != null && block.BeginDrag(worldPos))
            {
                _activeBlock = block;
            }
        }

        private Vector3 ScreenToWorld(Vector2 screenPos)
        {
            if (gameplayCamera == null) gameplayCamera = Camera.main;
            if (gameplayCamera == null) return Vector3.zero;
            Vector3 pos = new Vector3(screenPos.x, screenPos.y, -gameplayCamera.transform.position.z);
            Vector3 world = gameplayCamera.ScreenToWorldPoint(pos);
            world.z = 0f;
            return world;
        }

        private static bool IsPointerOverUI()
        {
            if (EventSystem.current == null) return false;
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
