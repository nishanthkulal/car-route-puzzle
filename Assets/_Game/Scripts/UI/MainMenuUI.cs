using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Save;

namespace CarRoutePuzzle.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private TMP_Text playButtonLabel;
        [SerializeField] private Button levelSelectButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button soundToggleButton;
        [SerializeField] private TMP_Text soundToggleLabel;
        [SerializeField] private Button musicToggleButton;
        [SerializeField] private TMP_Text musicToggleLabel;
        [SerializeField] private Button exitButton;

        [Header("Toggle Icons (optional)")]
        [SerializeField] private Image soundToggleIcon;
        [SerializeField] private Sprite soundOnSprite;
        [SerializeField] private Sprite soundOffSprite;
        [SerializeField] private Image musicToggleIcon;
        [SerializeField] private Sprite musicOnSprite;
        [SerializeField] private Sprite musicOffSprite;

        [Header("Panels")]
        [SerializeField] private LevelSelectionUI levelSelectionPanel;
        [SerializeField] private SettingsUI settingsPanel;

        private void Start()
        {
            if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
            if (levelSelectButton != null) levelSelectButton.onClick.AddListener(OnLevelSelectClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
            if (soundToggleButton != null) soundToggleButton.onClick.AddListener(OnSoundToggleClicked);
            if (musicToggleButton != null) musicToggleButton.onClick.AddListener(OnMusicToggleClicked);
            if (exitButton != null)
            {
#if UNITY_IOS || UNITY_WEBGL
                exitButton.gameObject.SetActive(false);
#else
                exitButton.onClick.AddListener(OnExitClicked);
#endif
            }

            if (levelSelectionPanel != null) levelSelectionPanel.Hide();
            if (settingsPanel != null) settingsPanel.Hide();

            EventManager.OnSettingsChanged += RefreshUI;
            RefreshUI();
        }

        private void OnDestroy()
        {
            EventManager.OnSettingsChanged -= RefreshUI;
        }

        public void RefreshUI()
        {
            int nextLevel = Mathf.Clamp(SaveManager.Data.highestUnlockedLevel, 1, 50);
            if (playButtonLabel != null)
            {
                playButtonLabel.text = $"PLAY\n<size=52%><color=#E4F7E8>LEVEL {nextLevel}</color></size>";
            }

            if (soundToggleLabel != null)
            {
                soundToggleLabel.text = SaveManager.Data.sfxMuted ? "SFX  <color=#B04848>OFF</color>" : "SFX  <color=#2E9E50>ON</color>";
            }

            if (musicToggleLabel != null)
            {
                musicToggleLabel.text = SaveManager.Data.musicMuted ? "MUSIC  <color=#B04848>OFF</color>" : "MUSIC  <color=#2E9E50>ON</color>";
            }

            if (soundToggleIcon != null)
            {
                var s = SaveManager.Data.sfxMuted ? soundOffSprite : soundOnSprite;
                if (s != null) soundToggleIcon.sprite = s;
            }

            if (musicToggleIcon != null)
            {
                var s = SaveManager.Data.musicMuted ? musicOffSprite : musicOnSprite;
                if (s != null) musicToggleIcon.sprite = s;
            }
        }

        private void OnPlayClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartLatestUnlockedLevel();
            }
            else
            {
                SceneLoader.LoadGameScene();
            }
        }

        private void OnLevelSelectClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            if (levelSelectionPanel != null) levelSelectionPanel.Show();
        }

        private void OnSettingsClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            if (settingsPanel != null) settingsPanel.Show();
        }

        private void OnSoundToggleClicked()
        {
            bool nextMute = !SaveManager.Data.sfxMuted;
            SaveManager.SetSfxSettings(SaveManager.Data.sfxVolume, nextMute);
            if (!nextMute) EventManager.RaisePlaySfx(SfxType.ButtonClick);
        }

        private void OnMusicToggleClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            bool nextMute = !SaveManager.Data.musicMuted;
            SaveManager.SetMusicSettings(SaveManager.Data.musicVolume, nextMute);
        }

        private void OnExitClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            SaveManager.Save();
            Application.Quit();
        }
    }
}
