using UnityEngine;
using UnityEngine.UI;

namespace CarRoutePuzzle.UI
{
    /// <summary>
    /// Fades a button's icon and label while it is not interactable. The Selectable colour tint only
    /// reaches its target graphic (the background), so without this a disabled button keeps a bright icon.
    /// Uses CanvasRenderer alpha, so it never touches the graphics' authored colours.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class DisabledStateFader : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.45f;

        private Selectable _selectable;
        private Graphic[] _content;
        private bool _last = true;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
            var all = GetComponentsInChildren<Graphic>(true);
            int n = 0;
            foreach (var g in all) if (g != _selectable.targetGraphic) n++;
            _content = new Graphic[n];
            n = 0;
            foreach (var g in all) if (g != _selectable.targetGraphic) _content[n++] = g;
        }

        private void OnEnable() => Apply(_selectable.IsInteractable());

        private void LateUpdate()
        {
            bool on = _selectable.IsInteractable();
            if (on != _last) Apply(on);
        }

        private void Apply(bool interactable)
        {
            _last = interactable;
            float a = interactable ? 1f : disabledAlpha;
            foreach (var g in _content)
            {
                if (g != null) g.canvasRenderer.SetAlpha(a);
            }
        }
    }
}
