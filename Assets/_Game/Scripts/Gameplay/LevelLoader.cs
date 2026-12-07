using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Dynamically loads LevelData assets from the LevelDatabase without per-level scenes.
    /// </summary>
    public class LevelLoader : MonoBehaviour
    {
        [SerializeField] private LevelDatabase levelDatabase;

        public LevelDatabase Database => levelDatabase;

        public LevelData LoadLevel(int levelId)
        {
            if (levelDatabase == null)
            {
                levelDatabase = Resources.Load<LevelDatabase>("LevelDatabase");
            }
            if (levelDatabase == null)
            {
                Debug.LogError("LevelDatabase is missing! Assign it on LevelLoader or place it in Resources.");
                return null;
            }
            return levelDatabase.GetLevel(levelId);
        }

        public int TotalLevels => levelDatabase != null ? levelDatabase.TotalLevels : 50;
    }
}
