using System;
using System.Collections;
using UnityEngine;
using CarRoutePuzzle.Core;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Handles smooth axis-constrained dragging, boundary clamping, and grid-snapping for a road block.
    /// </summary>
    [RequireComponent(typeof(RoadTile))]
    public class BlockMovement : MonoBehaviour
    {
        [SerializeField] private float snapDuration = 0.12f;

        private GridManager _gridManager;
        private RoadTile _roadTile;
        private int _blockIndex;

        private bool _isDragging;
        private Vector3 _dragStartWorld;
        private Vector3 _pointerStartWorld;
        private Vector2Int _startGridPos;
        private float _minAxisLocal;
        private float _maxAxisLocal;
        private int _minStep;
        private int _maxStep;
        private Coroutine _animRoutine;
        private Action<int, Vector2Int, Vector2Int> _onMoveCommitted;

        public RoadTile Tile => _roadTile;
        public int BlockIndex => _blockIndex;

        private void Awake()
        {
            _roadTile = GetComponent<RoadTile>();
        }

        public void Initialize(GridManager gridManager, int blockIndex, Action<int, Vector2Int, Vector2Int> onMoveCommitted)
        {
            _gridManager = gridManager;
            _blockIndex = blockIndex;
            _onMoveCommitted = onMoveCommitted;
            _isDragging = false;
            if (_animRoutine != null)
            {
                StopCoroutine(_animRoutine);
                _animRoutine = null;
            }
        }

        public bool BeginDrag(Vector3 pointerWorldPos)
        {
            if (_gridManager == null || _gridManager.BoardState == null) return false;
            var board = _gridManager.BoardState;

            if (!board.CanBlockMove(_blockIndex))
            {
                PlayInvalidShake();
                return false;
            }

            board.GetSlideStepRange(_blockIndex, out _minStep, out _maxStep);
            if (_minStep == 0 && _maxStep == 0)
            {
                PlayInvalidShake();
                return false;
            }

            if (_animRoutine != null)
            {
                StopCoroutine(_animRoutine);
                _animRoutine = null;
            }

            var block = board.Blocks[_blockIndex];
            _startGridPos = block.gridPos;
            _dragStartWorld = _gridManager.GridToLocal(_startGridPos);
            transform.localPosition = _dragStartWorld;
            _pointerStartWorld = pointerWorldPos;

            float cellSize = _gridManager.CellSize;
            if (block.movementAxis == MovementAxis.Horizontal)
            {
                _minAxisLocal = _dragStartWorld.x + _minStep * cellSize;
                _maxAxisLocal = _dragStartWorld.x + _maxStep * cellSize;
            }
            else
            {
                _minAxisLocal = _dragStartWorld.y + _minStep * cellSize;
                _maxAxisLocal = _dragStartWorld.y + _maxStep * cellSize;
            }

            _isDragging = true;
            EventManager.RaisePlaySfx(SfxType.BlockMove);
            return true;
        }

        public void UpdateDrag(Vector3 pointerWorldPos)
        {
            if (!_isDragging || _gridManager == null) return;
            var block = _gridManager.BoardState.Blocks[_blockIndex];
            Vector3 delta = pointerWorldPos - _pointerStartWorld;

            Vector3 nextLocal = _dragStartWorld;
            if (block.movementAxis == MovementAxis.Horizontal)
            {
                nextLocal.x = Mathf.Clamp(_dragStartWorld.x + delta.x, _minAxisLocal, _maxAxisLocal);
            }
            else
            {
                nextLocal.y = Mathf.Clamp(_dragStartWorld.y + delta.y, _minAxisLocal, _maxAxisLocal);
            }

            transform.localPosition = nextLocal;
        }

        public void EndDrag()
        {
            if (!_isDragging || _gridManager == null) return;
            _isDragging = false;

            var block = _gridManager.BoardState.Blocks[_blockIndex];
            float cellSize = _gridManager.CellSize;
            int chosenStep;

            if (block.movementAxis == MovementAxis.Horizontal)
            {
                float rawStep = (transform.localPosition.x - _dragStartWorld.x) / cellSize;
                chosenStep = Mathf.Clamp(Mathf.RoundToInt(rawStep), _minStep, _maxStep);
            }
            else
            {
                float rawStep = (transform.localPosition.y - _dragStartWorld.y) / cellSize;
                chosenStep = Mathf.Clamp(Mathf.RoundToInt(rawStep), _minStep, _maxStep);
            }

            Vector2Int offset = block.movementAxis == MovementAxis.Horizontal
                ? new Vector2Int(chosenStep, 0)
                : new Vector2Int(0, chosenStep);

            Vector2Int targetPos = _startGridPos + offset;
            Vector3 snapLocal = _gridManager.GridToLocal(targetPos);

            _animRoutine = StartCoroutine(SnapToPosition(snapLocal, targetPos));
        }

        public void SnapImmediate(Vector2Int gridPos)
        {
            if (_animRoutine != null)
            {
                StopCoroutine(_animRoutine);
                _animRoutine = null;
            }
            _isDragging = false;
            transform.localPosition = _gridManager.GridToLocal(gridPos);
        }

        public void AnimateToGridPos(Vector2Int gridPos)
        {
            if (_animRoutine != null) StopCoroutine(_animRoutine);
            _animRoutine = StartCoroutine(SmoothMoveRoutine(_gridManager.GridToLocal(gridPos)));
        }

        private IEnumerator SnapToPosition(Vector3 targetLocal, Vector2Int targetGridPos)
        {
            yield return SmoothMoveRoutine(targetLocal);

            if (targetGridPos != _startGridPos)
            {
                EventManager.RaisePlaySfx(SfxType.BlockSnap);
                _onMoveCommitted?.Invoke(Tile.BlockId, _startGridPos, targetGridPos);
            }
        }

        private IEnumerator SmoothMoveRoutine(Vector3 targetLocal)
        {
            Vector3 from = transform.localPosition;
            float elapsed = 0f;
            while (elapsed < snapDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / snapDuration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                transform.localPosition = Vector3.Lerp(from, targetLocal, eased);
                yield return null;
            }
            transform.localPosition = targetLocal;
            _animRoutine = null;
        }

        private void PlayInvalidShake()
        {
            EventManager.RaisePlaySfx(SfxType.InvalidMove);
            if (_animRoutine == null && gameObject.activeInHierarchy)
            {
                _animRoutine = StartCoroutine(ShakeRoutine());
            }
        }

        private IEnumerator ShakeRoutine()
        {
            Vector3 origin = _gridManager.GridToLocal(_gridManager.BoardState.Blocks[_blockIndex].gridPos);
            float duration = 0.16f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float xOff = Mathf.Sin(elapsed * 70f) * 0.05f * (1f - elapsed / duration);
                transform.localPosition = origin + new Vector3(xOff, 0f, 0f);
                yield return null;
            }
            transform.localPosition = origin;
            _animRoutine = null;
        }
    }
}
