using UnityEngine;

namespace CarRoutePuzzle.UI
{
    /// <summary>
    /// Subtle looping idle motion for UI elements that should draw the eye
    /// (primary call-to-action buttons, the hero car on the title screen).
    /// Runs on unscaled time and only touches its own RectTransform.
    /// </summary>
    [DisallowMultipleComponent]
    public class UIIdleMotion : MonoBehaviour
    {
        public enum Mode { Pulse, Bob, Spin, Drive }

        [SerializeField] private Mode mode = Mode.Pulse;
        [Tooltip("Pulse: extra scale (0.03 = 3%). Bob: vertical travel in canvas units. Spin: degrees per second. " +
                 "Drive: engine rumble in canvas units (the element also drives left to right across its parent).")]
        [SerializeField] private float amplitude = 0.03f;
        [SerializeField] private float period = 1.6f;
        [Tooltip("Drive only: horizontal speed in canvas units per second.")]
        [SerializeField] private float driveSpeed = 260f;

        private float _driveX;
        private bool _driveStarted;

        private Vector3 _baseScale;
        private Vector2 _basePos;
        private RectTransform _rt;
        private ButtonPressEffect _press;

        private void Awake()
        {
            _rt = transform as RectTransform;
            _press = GetComponent<ButtonPressEffect>();
            _baseScale = transform.localScale;
            if (_rt != null) _basePos = _rt.anchoredPosition;
        }

        private void OnDisable()
        {
            if (mode == Mode.Pulse) transform.localScale = _baseScale;
            else if (_rt != null) _rt.anchoredPosition = _basePos;
        }

        private void Update()
        {
            if (mode == Mode.Spin)
            {
                transform.Rotate(0f, 0f, -amplitude * Time.unscaledDeltaTime);
                return;
            }
            float w = Mathf.Sin(Time.unscaledTime * (Mathf.PI * 2f) / Mathf.Max(0.1f, period));
            if (mode == Mode.Drive && _rt != null)
            {
                // Drive across the parent, leave off the right edge and re-enter from the left.
                var parent = _rt.parent as RectTransform;
                float half = (parent != null ? parent.rect.width : 1080f) * 0.5f + _rt.rect.width * 0.6f;
                if (!_driveStarted) { _driveX = 0f; _driveStarted = true; } // start where the layout put it
                _driveX += driveSpeed * Time.unscaledDeltaTime;
                if (_driveX > half) _driveX = -half;
                _rt.anchoredPosition = _basePos + new Vector2(_driveX, amplitude * w);
                return;
            }
            if (mode == Mode.Pulse)
            {
                // Skip while the button press effect is squashing the element.
                if (_press != null && _press.IsPressed) return;
                transform.localScale = _baseScale * (1f + amplitude * (0.5f + 0.5f * w));
            }
            else if (_rt != null)
            {
                _rt.anchoredPosition = _basePos + new Vector2(0f, amplitude * w);
            }
        }
    }
}
