using System.IO;
using UnityEditor;
using UnityEngine;

namespace CarRoutePuzzle.EditorTools
{
    /// <summary>
    /// Automatically builds the scenes, prefabs, ScriptableObjects, and optimized assets on first Editor compile
    /// if MainMenu.unity / GameScene.unity have not yet been generated.
    /// </summary>
    [InitializeOnLoad]
    public static class AutoProjectSetup
    {
        private const string SessionKey = "CarRoutePuzzle_AutoBuilt";

        static AutoProjectSetup()
        {
            if (SessionState.GetBool(SessionKey, false)) return;

            bool needsBuild = !File.Exists("Assets/_Game/Scenes/MainMenu.unity")
                           || !File.Exists("Assets/_Game/Scenes/GameScene.unity")
                           || !File.Exists("Assets/_Game/Resources/LevelDatabase.asset");

            if (needsBuild)
            {
                SessionState.SetBool(SessionKey, true);
                EditorApplication.delayCall += () =>
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    Debug.Log("[AutoProjectSetup] Building Car Route Puzzle scenes, prefabs, levels, and optimized assets...");
                    ProjectBuilder.BuildAll();
                };
            }
        }
    }
}
