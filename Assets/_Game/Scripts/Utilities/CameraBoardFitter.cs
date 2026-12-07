using UnityEngine;

namespace CarRoutePuzzle.Utilities
{
    /// <summary>
    /// Automatically fits the puzzle board centered inside the available safe gameplay viewport
    /// (between the top HUD and the bottom controls + AdMob banner) across all portrait aspect ratios.
    /// </summary>
    public class CameraBoardFitter : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [Tooltip("Fraction of viewport height reserved at the top for HUD.")]
        [SerializeField] private float topReservedRatio = 0.16f;
        [Tooltip("Fraction of viewport height reserved at the bottom for action buttons + AdMob banner.")]
        [SerializeField] private float bottomReservedRatio = 0.22f;
        [Tooltip("Horizontal padding in world units on each side of the board.")]
        [SerializeField] private float horizontalMargin = 0.55f;
        [SerializeField] private float verticalMargin = 0.45f;

        private int _boardWidth = 4;
        private int _boardHeight = 4;
        private float _cellSize = 1f;
        private Vector2Int _lastScreenSize;

        private void Awake()
        {
            if (targetCamera == null) targetCamera = Camera.main;
        }

        private void Update()
        {
            if (Screen.width != _lastScreenSize.x || Screen.height != _lastScreenSize.y)
            {
                FitBoard(_boardWidth, _boardHeight, _cellSize);
            }
        }

        public void FitBoard(int gridWidth, int gridHeight, float cellSize)
        {
            _boardWidth = Mathf.Max(1, gridWidth);
            _boardHeight = Mathf.Max(1, gridHeight);
            _cellSize = Mathf.Max(0.1f, cellSize);
            _lastScreenSize = new Vector2Int(Screen.width, Screen.height);

            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera == null || Screen.height <= 0) return;

            float aspect = (float)Screen.width / Screen.height;
            float boardWorldW = _boardWidth * _cellSize + horizontalMargin * 2f;
            float boardWorldH = _boardHeight * _cellSize + verticalMargin * 2f;

            // Account for safe area notch / nav bar ratios
            Rect safe = Screen.safeArea;
            float safeTopExtra = 1f - (safe.yMax / Screen.height);
            float safeBottomExtra = safe.yMin / Screen.height;

            float effectiveTop = topReservedRatio + safeTopExtra;
            float effectiveBottom = bottomReservedRatio + safeBottomExtra;
            float availableHeightFraction = Mathf.Clamp(1f - effectiveTop - effectiveBottom, 0.35f, 0.85f);

            float sizeForWidth = (boardWorldW / Mathf.Max(0.3f, aspect)) * 0.5f;
            float sizeForHeight = (boardWorldH / availableHeightFraction) * 0.5f;

            float orthoSize = Mathf.Max(sizeForWidth, sizeForHeight);
            targetCamera.orthographic = true;
            targetCamera.orthographicSize = orthoSize;

            // Shift camera Y opposite to the center of the available gameplay region so the board sits centered in that region
            float availableCenterViewportY = effectiveBottom + availableHeightFraction * 0.5f;
            float offsetFromScreenCenter = (0.5f - availableCenterViewportY) * (orthoSize * 2f);
            targetCamera.transform.position = new Vector3(0f, offsetFromScreenCenter, -10f);
        }
    }
}
