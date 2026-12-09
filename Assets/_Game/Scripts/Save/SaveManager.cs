using System;
using System.IO;
using UnityEngine;
using CarRoutePuzzle.Core;

namespace CarRoutePuzzle.Save
{
    /// <summary>
    /// Persistent local JSON save manager using Application.persistentDataPath.
    /// Safely handles missing or corrupted files and immediately commits progress and settings.
    /// </summary>
    public static class SaveManager
    {
        private const string SaveFileName = "car_route_puzzle_save.json";
        private static SaveData _data;
        private static string _customPathOverride;
        private static bool _initialized;

        public static SaveData Data
        {
            get
            {
                if (!_initialized) Initialize();
                return _data;
            }
        }

        public static string SaveFilePath =>
            !string.IsNullOrEmpty(_customPathOverride)
                ? _customPathOverride
                : Path.Combine(Application.persistentDataPath, SaveFileName);

        public static void SetCustomSavePathForTests(string path)
        {
            _customPathOverride = path;
            _initialized = false;
            // Drop the in-memory data too: it belongs to the previous path. Without this, a later Save()
            // (e.g. GameManager.OnApplicationQuit after a test run) wrote test data over the player's real save.
            _data = null;
        }

        public static void Initialize()
        {
            Load();
            _initialized = true;
        }

        public static void Load()
        {
            string path = SaveFilePath;
            if (!File.Exists(path))
            {
                _data = CreateDefaultSave();
                WriteToDisk();
                return;
            }

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                {
                    _data = CreateDefaultSave();
                    WriteToDisk();
                    return;
                }

                var parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed == null || parsed.highestUnlockedLevel < 1)
                {
                    throw new Exception("Parsed SaveData invalid.");
                }
                if (parsed.levelRecords == null) parsed.levelRecords = new System.Collections.Generic.List<LevelProgressRecord>();
                _data = parsed;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Save file corrupted or unreadable ({ex.Message}). Creating default save.");
                _data = CreateDefaultSave();
                WriteToDisk();
            }
        }

        /// <summary>
        /// Persists the current data. Does nothing until data has been loaded for the current save path,
        /// so a stray Save() can never overwrite a save file with data that did not come from it.
        /// </summary>
        public static void Save()
        {
            if (!_initialized || _data == null) return;
            WriteToDisk();
        }

        private static void WriteToDisk()
        {
            try
            {
                string dir = Path.GetDirectoryName(SaveFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string json = JsonUtility.ToJson(_data, true);
                string tempPath = SaveFilePath + ".tmp";
                File.WriteAllText(tempPath, json);
                if (File.Exists(SaveFilePath)) File.Delete(SaveFilePath);
                File.Move(tempPath, SaveFilePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save JSON data: {ex.Message}");
            }
        }

        public static void ResetSaveData()
        {
            _data = CreateDefaultSave();
            _initialized = true;
            WriteToDisk();
            EventManager.RaiseSettingsChanged();
        }

        public static void RecordLevelCompletion(int levelId, int starsEarned, int movesUsed, bool bonusCollected)
        {
            var data = Data;
            var rec = data.GetOrCreateRecord(levelId);
            rec.completed = true;
            rec.stars = Mathf.Max(rec.stars, Mathf.Clamp(starsEarned, 1, 3));
            if (rec.bestMoves <= 0 || movesUsed < rec.bestMoves)
            {
                rec.bestMoves = movesUsed;
            }
            if (bonusCollected && !rec.bonusCollected)
            {
                rec.bonusCollected = true;
                data.totalBonusGems++;
            }

            if (levelId >= data.highestUnlockedLevel && levelId < 50)
            {
                data.highestUnlockedLevel = levelId + 1;
            }
            data.completedLevelsSinceAd++;
            Save();
        }

        public static bool IsLevelUnlocked(int levelId)
        {
            return levelId >= 1 && levelId <= Data.highestUnlockedLevel;
        }

        public static void SetMusicSettings(float volume, bool muted)
        {
            Data.musicVolume = Mathf.Clamp01(volume);
            Data.musicMuted = muted;
            Save();
            EventManager.RaiseSettingsChanged();
        }

        public static void SetSfxSettings(float volume, bool muted)
        {
            Data.sfxVolume = Mathf.Clamp01(volume);
            Data.sfxMuted = muted;
            Save();
            EventManager.RaiseSettingsChanged();
        }

        public static void MarkTutorialCompleted()
        {
            if (!Data.tutorialCompleted)
            {
                Data.tutorialCompleted = true;
                Save();
            }
        }

        private static SaveData CreateDefaultSave()
        {
            return new SaveData
            {
                version = 1,
                highestUnlockedLevel = 1,
                musicVolume = 0.75f,
                sfxVolume = 0.90f,
                musicMuted = false,
                sfxMuted = false,
                tutorialCompleted = false
            };
        }
    }
}
