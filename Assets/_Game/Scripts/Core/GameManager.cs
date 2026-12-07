using UnityEngine;
using CarRoutePuzzle.Save;
using CarRoutePuzzle.Audio;
using CarRoutePuzzle.Ads;

namespace CarRoutePuzzle.Core
{
    /// <summary>
    /// Lightweight application coordinator that persists across scenes, tracks selected level,
    /// manages pause state, and ensures core services (Save, Audio, Ads) are initialized.
    /// Gameplay rules and board state live in LevelManager/GridManager, not here.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public int SelectedLevelId { get; private set; } = 1;
        public bool IsPaused { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;

            SaveManager.Initialize();
            SelectedLevelId = Mathf.Clamp(SaveManager.Data.highestUnlockedLevel, 1, 50);
        }

        private void Start()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ApplySavedSettings();
                AudioManager.Instance.PlayBackgroundMusic();
            }

            if (AdManager.Instance != null)
            {
                AdManager.Instance.Initialize();
            }
        }

        public void SelectLevel(int levelId)
        {
            SelectedLevelId = Mathf.Clamp(levelId, 1, 50);
        }

        public void StartLatestUnlockedLevel()
        {
            SelectedLevelId = Mathf.Clamp(SaveManager.Data.highestUnlockedLevel, 1, 50);
            SceneLoader.LoadGameScene();
        }

        public void StartLevel(int levelId)
        {
            SelectLevel(levelId);
            SceneLoader.LoadGameScene();
        }

        public void SetPaused(bool paused)
        {
            if (IsPaused == paused) return;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            EventManager.RaisePauseChanged(paused);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveManager.Save();
            }
        }

        private void OnApplicationQuit()
        {
            SaveManager.Save();
        }
    }
}
