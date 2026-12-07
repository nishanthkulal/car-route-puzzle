using UnityEngine;
using UnityEngine.UI;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Gameplay;
using CarRoutePuzzle.Ads;

namespace CarRoutePuzzle.UI
{
    public class PauseUI : MonoBehaviour
    {
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private SettingsUI settingsUI;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button mainMenuButton;

        private void Awake()
        {
            if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
            if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        public void Show()
        {
            GameObject target = panelRoot != null ? panelRoot : gameObject;
            target.SetActive(true);
            target.transform.SetAsLastSibling();
            GameManager.Instance?.SetPaused(true);
        }

        public void Hide()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            else gameObject.SetActive(false);
            GameManager.Instance?.SetPaused(false);
        }

        private void OnResumeClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            Hide();
        }

        private void OnRestartClicked()
        {
            Hide();
            levelManager?.RestartLevel();
        }

        private void OnSettingsClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            settingsUI?.Show();
        }

        private void OnMainMenuClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            GameManager.Instance?.SetPaused(false);
            AdManager.Instance?.HideBannerAd();
            SceneLoader.LoadMainMenu();
        }
    }
}
