using System;
using System.Collections.Generic;

namespace CarRoutePuzzle.Save
{
    [Serializable]
    public class LevelProgressRecord
    {
        public int levelId;
        public bool completed;
        public int stars;
        public int bestMoves;
        public bool bonusCollected;
    }

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int highestUnlockedLevel = 1;
        public List<LevelProgressRecord> levelRecords = new List<LevelProgressRecord>();

        public float musicVolume = 0.75f;
        public float sfxVolume = 0.90f;
        public bool musicMuted = false;
        public bool sfxMuted = false;

        public bool tutorialCompleted = false;
        public int totalBonusGems = 0;
        public int completedLevelsSinceAd = 0;

        public LevelProgressRecord GetOrCreateRecord(int levelId)
        {
            for (int i = 0; i < levelRecords.Count; i++)
            {
                if (levelRecords[i].levelId == levelId) return levelRecords[i];
            }
            var rec = new LevelProgressRecord { levelId = levelId };
            levelRecords.Add(rec);
            return rec;
        }

        public LevelProgressRecord FindRecord(int levelId)
        {
            for (int i = 0; i < levelRecords.Count; i++)
            {
                if (levelRecords[i].levelId == levelId) return levelRecords[i];
            }
            return null;
        }
    }
}
