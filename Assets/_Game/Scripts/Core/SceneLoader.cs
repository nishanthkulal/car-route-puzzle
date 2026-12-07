using UnityEngine;
using UnityEngine.SceneManagement;

namespace CarRoutePuzzle.Core
{
    /// <summary>
    /// Handles scene transitions cleanly between the two primary scenes: MainMenu and GameScene.
    /// </summary>
    public static class SceneLoader
    {
        public const string MainMenuSceneName = "MainMenu";
        public const string GameSceneName = "GameScene";

        public static void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuSceneName);
        }

        public static void LoadGameScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(GameSceneName);
        }
    }
}
