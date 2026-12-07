using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Save;

namespace CarRoutePuzzle.UI
{
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Toggle musicMuteToggle;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Toggle sfxMuteToggle;
        [SerializeField] private Button resetProgressButton;
        [SerializeField] private TMP_Text resetStatusText;
        [SerializeField] private Button closeButton;

        [Header("Toggle Visuals (ON / OFF state)")]
        [SerializeField] private Sprite toggleOnSprite;
        [SerializeField] private Sprite toggleOffSprite;
        [SerializeField] private Color toggleOnTextColor = Color.white;
        [SerializeField] private Color toggleOffTextColor = new Color(0.36f, 0.44f, 0.54f, 1f);

        private bool _suppressCallbacks;
        private bool _confirmResetPending;

        private void Awake()
        {
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
            if (musicMuteToggle != null) musicMuteToggle.onValueChanged.AddListener(OnMusicMuteChanged);
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
            if (sfxMuteToggle != null) sfxMuteToggle.onValueChanged.AddListener(OnSfxMuteChanged);
            if (resetProgressButton != null) resetProgressButton.onClick.AddListener(OnResetClicked);
            if (closeButton != null) closeButton.onClick.AddListener(() =>
            {
                EventManager.RaisePlaySfx(SfxType.ButtonClick);
                Hide();
            });
        }

        public void Show()
        {
            _confirmResetPending = false;
            if (resetStatusText != null) resetStatusText.text = "RESET PROGRESS";
            SyncFromSave();

            GameObject target = panelRoot != null ? panelRoot : gameObject;
            target.SetActive(true);
            target.transform.SetAsLastSibling();
        }

        public void Hide()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            else gameObject.SetActive(false);
        }

        private void SyncFromSave()
        {
            _suppressCallbacks = true;
            var d = SaveManager.Data;
            if (musicSlider != null) musicSlider.value = d.musicVolume;
            if (musicMuteToggle != null) musicMuteToggle.isOn = !d.musicMuted;
            if (sfxSlider != null) sfxSlider.value = d.sfxVolume;
            if (sfxMuteToggle != null) sfxMuteToggle.isOn = !d.sfxMuted;
            _suppressCallbacks = false;
            RefreshToggleVisual(musicMuteToggle);
            RefreshToggleVisual(sfxMuteToggle);
        }

        private void RefreshToggleVisual(Toggle toggle)
        {
            if (toggle == null) return;
            bool on = toggle.isOn;
            var label = toggle.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.text = on ? "ON" : "OFF";
                label.color = on ? toggleOnTextColor : toggleOffTextColor;
                label.gameObject.SetActive(true);
            }
            if (toggle.targetGraphic is Image img)
            {
                Sprite s = on ? toggleOnSprite : toggleOffSprite;
                if (s != null) img.sprite = s;
            }
            // The slider next to a muted channel reads as inactive.
            var slider = toggle == musicMuteToggle ? musicSlider : sfxSlider;
            if (slider != null) slider.interactable = on;
        }

        private void OnMusicSliderChanged(float val)
        {
            if (_suppressCallbacks) return;
            SaveManager.SetMusicSettings(val, SaveManager.Data.musicMuted);
        }

        private void OnMusicMuteChanged(bool isOn)
        {
            RefreshToggleVisual(musicMuteToggle);
            if (_suppressCallbacks) return;
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            SaveManager.SetMusicSettings(SaveManager.Data.musicVolume, !isOn);
        }

        private void OnSfxSliderChanged(float val)
        {
            if (_suppressCallbacks) return;
            SaveManager.SetSfxSettings(val, SaveManager.Data.sfxMuted);
        }

        private void OnSfxMuteChanged(bool isOn)
        {
            RefreshToggleVisual(sfxMuteToggle);
            if (_suppressCallbacks) return;
            SaveManager.SetSfxSettings(SaveManager.Data.sfxVolume, !isOn);
            if (isOn) EventManager.RaisePlaySfx(SfxType.ButtonClick);
        }

        private void OnResetClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            if (!_confirmResetPending)
            {
                _confirmResetPending = true;
                if (resetStatusText != null) resetStatusText.text = "TAP AGAIN TO CONFIRM";
                return;
            }

            _confirmResetPending = false;
            SaveManager.ResetSaveData();
            if (resetStatusText != null) resetStatusText.text = "PROGRESS RESET!";
            SyncFromSave();
        }
    }
}
