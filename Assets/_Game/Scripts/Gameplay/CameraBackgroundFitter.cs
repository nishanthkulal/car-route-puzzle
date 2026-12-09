using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Keeps a background SpriteRenderer (a child of the orthographic camera) covering the whole view,
    /// whatever the screen aspect or the zoom CameraBoardFitter picks for the current board.
    /// Only rescales when the camera size or aspect changes.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class CameraBackgroundFitter : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float distance = 20f;

        private SpriteRenderer _sr;
        private float _lastSize = -1f;
        private float _lastAspect = -1f;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (targetCamera == null) targetCamera = GetComponentInParent<Camera>();
        }

        private void LateUpdate()
        {
            if (targetCamera == null || _sr.sprite == null) return;
            float size = targetCamera.orthographicSize, aspect = targetCamera.aspect;
            if (Mathf.Approximately(size, _lastSize) && Mathf.Approximately(aspect, _lastAspect)) return;
            _lastSize = size;
            _lastAspect = aspect;

            Vector2 sprite = _sr.sprite.bounds.size;
            float viewH = size * 2f, viewW = viewH * aspect;
            float scale = Mathf.Max(viewW / sprite.x, viewH / sprite.y) * 1.02f;
            transform.localPosition = new Vector3(0f, 0f, distance);
            transform.localRotation = Quaternion.identity;
            transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
