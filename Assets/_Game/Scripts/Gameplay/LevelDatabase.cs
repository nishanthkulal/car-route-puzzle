using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "Car Route Puzzle/Level Database", order = 0)]
    public class LevelDatabase : ScriptableObject
    {
        public List<LevelData> levels = new List<LevelData>();

        public LevelData GetLevel(int levelId)
        {
            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i] != null && levels[i].levelId == levelId)
                {
                    return levels[i];
                }
            }
            return null;
        }

        public int TotalLevels => levels.Count;
    }
}
