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
                playButtonLabel.text = $"PLAY  (LV. {nextLevel})";
            }

            if (soundToggleLabel != null)
            {
                soundToggleLabel.text = SaveManager.Data.sfxMuted ? "SFX: OFF" : "SFX: ON";
            }

            if (musicToggleLabel != null)
            {
                musicToggleLabel.text = SaveManager.Data.musicMuted ? "MUSIC: OFF" : "MUSIC: ON";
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
