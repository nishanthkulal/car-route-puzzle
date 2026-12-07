using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CarRoutePuzzle.UI
{
    /// <summary>
    /// Adds tactile scale feedback to UI buttons: a quick squash on press, a gentle lift on hover (mouse),
    /// and a springy release. Ignores input while the attached Selectable is not interactable.
    /// </summary>
    public class ButtonPressEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float pressedScale = 0.93f;
        [SerializeField] private float hoverScale = 1.03f;
        [SerializeField] private float sharpness = 22f;

        private Vector3 _baseScale = Vector3.one;
        private float _target = 1f;
        private float _current = 1f;
        private bool _hovered;
        private Selectable _selectable;

        public bool IsPressed { get; private set; }

        private void Awake()
        {
            _baseScale = transform.localScale;
            _selectable = GetComponent<Selectable>();
        }

        private void OnDisable()
        {
            IsPressed = false;
            _hovered = false;
            _target = _current = 1f;
            transform.localScale = _baseScale;
        }

        private bool CanReact => _selectable == null || _selectable.IsInteractable();

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!CanReact) return;
            IsPressed = true;
            _target = pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsPressed = false;
            _target = _hovered && CanReact ? hoverScale : 1f;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // Touch input sends enter on press; only lift for a real mouse pointer.
            if (eventData.pointerId < 0 && CanReact)
            {
                _hovered = true;
                if (!IsPressed) _target = hoverScale;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            IsPressed = false;
            _target = 1f;
        }

        private void Update()
        {
            if (Mathf.Approximately(_current, _target)) return;
            _current = Mathf.Lerp(_current, _target, 1f - Mathf.Exp(-sharpness * Time.unscaledDeltaTime));
            if (Mathf.Abs(_current - _target) < 0.001f) _current = _target;
            transform.localScale = _baseScale * _current;
        }
    }
}
