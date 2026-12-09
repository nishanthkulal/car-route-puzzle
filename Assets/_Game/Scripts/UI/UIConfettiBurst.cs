using UnityEngine;
using UnityEngine.UI;

namespace CarRoutePuzzle.UI
{
    /// <summary>
    /// Lightweight confetti for Screen Space - Overlay UI (where ParticleSystems cannot render).
    /// A fixed pool of Images is created once; each time the object is enabled the pieces burst from the top
    /// of the rect, fall with sway and spin, and fade out. No allocations after Awake; unscaled time.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class UIConfettiBurst : MonoBehaviour
    {
        [SerializeField] private Sprite[] pieces;
        [SerializeField] private Color[] palette =
        {
            new Color(0.24f, 0.73f, 0.36f), new Color(0.23f, 0.56f, 0.88f), new Color(0.96f, 0.65f, 0.14f),
            new Color(0.89f, 0.27f, 0.24f), new Color(0.58f, 0.26f, 0.82f), new Color(1f, 0.85f, 0.30f)
        };
        [SerializeField] private int count = 40;
        [SerializeField] private float duration = 2.8f;
        [SerializeField] private float pieceSize = 70f;

        private RectTransform _rt;
        private RectTransform[] _items;
        private Image[] _images;
        private Vector2[] _vel;
        private float[] _spin;
        private float[] _phase;
        private float _t;
        private bool _running;

        private void Awake()
        {
            _rt = (RectTransform)transform;
            _items = new RectTransform[count];
            _images = new Image[count];
            _vel = new Vector2[count];
            _spin = new float[count];
            _phase = new float[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Confetti", typeof(RectTransform), typeof(Image));
                var rt = (RectTransform)go.transform;
                rt.SetParent(_rt, false);
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
                var img = go.GetComponent<Image>();
                img.raycastTarget = false;
                img.preserveAspect = true;
                _items[i] = rt;
                _images[i] = img;
                go.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (_items == null || pieces == null || pieces.Length == 0) return;
            float w = _rt.rect.width;
            for (int i = 0; i < count; i++)
            {
                var img = _images[i];
                img.sprite = pieces[Random.Range(0, pieces.Length)];
                img.color = palette[Random.Range(0, palette.Length)];
                float s = pieceSize * Random.Range(0.7f, 1.25f);
                _items[i].sizeDelta = new Vector2(s, s);
                _items[i].anchoredPosition = new Vector2(Random.Range(-0.5f, 0.5f) * w, Random.Range(20f, 260f));
                _items[i].localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                _vel[i] = new Vector2(Random.Range(-120f, 120f), -Random.Range(380f, 760f));
                _spin[i] = Random.Range(-360f, 360f);
                _phase[i] = Random.Range(0f, 6.28f);
                _items[i].gameObject.SetActive(true);
            }
            _t = 0f;
            _running = true;
        }

        private void OnDisable()
        {
            _running = false;
            if (_items == null) return;
            for (int i = 0; i < count; i++) _items[i].gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_running) return;
            float dt = Time.unscaledDeltaTime;
            _t += dt;
            float fade = Mathf.Clamp01((duration - _t) / 0.6f);
            for (int i = 0; i < count; i++)
            {
                var rt = _items[i];
                float sway = Mathf.Sin(_t * 4f + _phase[i]) * 60f;
                rt.anchoredPosition += new Vector2((_vel[i].x + sway) * dt, _vel[i].y * dt);
                rt.Rotate(0f, 0f, _spin[i] * dt);
                var c = _images[i].color;
                c.a = fade;
                _images[i].color = c;
            }
            if (_t >= duration)
            {
                _running = false;
                for (int i = 0; i < count; i++) _items[i].gameObject.SetActive(false);
            }
        }
    }
}
