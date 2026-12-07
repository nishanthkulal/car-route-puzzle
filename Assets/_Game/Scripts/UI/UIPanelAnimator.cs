using UnityEngine;
using UnityEngine.UI;

namespace CarRoutePuzzle.UI
{
    /// <summary>
    /// Plays a short open animation on a modal overlay whenever it is activated:
    /// the dimmed backdrop fades in and the card scales up with a soft overshoot.
    /// Uses unscaled time so it also animates while the game is paused.
    /// Hiding stays instant so existing Show/Hide logic is untouched.
    /// </summary>
    [DisallowMultipleComponent]
    public class UIPanelAnimator : MonoBehaviour
    {
        [SerializeField] private RectTransform card;
        [SerializeField] private Graphic backdrop;
        [SerializeField] private float duration = 0.28f;
        [SerializeField] private float startScale = 0.86f;

        private float _backdropAlpha = -1f;
        private float _t;
        private bool _playing;

        private void Awake()
        {
            if (card == null)
            {
                var found = transform.Find("Card");
                if (found != null) card = found as RectTransform;
            }
            if (backdrop == null) backdrop = GetComponent<Graphic>();
            if (backdrop != null) _backdropAlpha = backdrop.color.a;
        }

        private void OnEnable()
        {
            _t = 0f;
            _playing = true;
            Apply(0f);
        }

        private void OnDisable()
        {
            if (_playing) Apply(1f);
            _playing = false;
        }

        private void Update()
        {
            if (!_playing) return;
            _t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(_t / Mathf.Max(0.01f, duration));
            Apply(p);
            if (p >= 1f) _playing = false;
        }

        private void Apply(float p)
        {
            if (card != null)
            {
                float s = Mathf.LerpUnclamped(startScale, 1f, EaseOutBack(p));
                card.localScale = new Vector3(s, s, 1f);
            }
            if (backdrop != null && _backdropAlpha >= 0f)
            {
                var c = backdrop.color;
                c.a = _backdropAlpha * Mathf.Clamp01(p * 1.6f);
                backdrop.color = c;
            }
        }

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float k = x - 1f;
            return 1f + c3 * k * k * k + c1 * k * k;
        }
    }
}
