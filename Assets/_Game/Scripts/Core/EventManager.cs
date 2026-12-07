using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Core
{
    public enum SfxType
    {
        BlockMove,
        BlockSnap,
        RoadConnect,
        InvalidMove,
        CarEngine,
        CarDrive,
        LevelComplete,
        StarReward,
        ButtonClick,
        Hint,
        Unlock
    }

    /// <summary>
    /// Centralized lightweight event bus for decoupled communication between gameplay, UI, audio, save, and ad systems.
    /// </summary>
    public static class EventManager
    {
        public static event Action<int> OnLevelLoaded;
        public static event Action<int, int> OnMoveCountChanged; // currentMoves, moveLimit (0 = unlimited)
        public static event Action<bool> OnValidPathDetected;
        public static event Action OnCarStartedMoving;
        public static event Action<int, int, bool> OnLevelCompleted; // levelId, starsEarned, bonusCollected
        public static event Action OnOutOfMoves;
        public static event Action<int> OnBlocksUnlocked; // lockGroupId
        public static event Action<SfxType> OnPlaySfx;
        public static event Action OnSettingsChanged;
        public static event Action<bool> OnPauseChanged;
        public static event Action<string> OnStatusMessage;

        public static void RaiseLevelLoaded(int levelId) => OnLevelLoaded?.Invoke(levelId);
        public static void RaiseMoveCountChanged(int moves, int moveLimit) => OnMoveCountChanged?.Invoke(moves, moveLimit);
        public static void RaiseValidPathDetected(bool isValid) => OnValidPathDetected?.Invoke(isValid);
        public static void RaiseCarStartedMoving() => OnCarStartedMoving?.Invoke();
        public static void RaiseLevelCompleted(int levelId, int stars, bool bonus) => OnLevelCompleted?.Invoke(levelId, stars, bonus);
        public static void RaiseOutOfMoves() => OnOutOfMoves?.Invoke();
        public static void RaiseBlocksUnlocked(int groupId) => OnBlocksUnlocked?.Invoke(groupId);
        public static void RaisePlaySfx(SfxType sfx) => OnPlaySfx?.Invoke(sfx);
        public static void RaiseSettingsChanged() => OnSettingsChanged?.Invoke();
        public static void RaisePauseChanged(bool isPaused) => OnPauseChanged?.Invoke(isPaused);
        public static void RaiseStatusMessage(string message) => OnStatusMessage?.Invoke(message);

        public static void ClearAllListeners()
        {
            OnLevelLoaded = null;
            OnMoveCountChanged = null;
            OnValidPathDetected = null;
            OnCarStartedMoving = null;
            OnLevelCompleted = null;
            OnOutOfMoves = null;
            OnBlocksUnlocked = null;
            OnPlaySfx = null;
            OnSettingsChanged = null;
            OnPauseChanged = null;
            OnStatusMessage = null;
        }
    }
}
