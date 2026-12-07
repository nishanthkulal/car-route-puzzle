using System.Collections.Generic;
using UnityEngine;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Save;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Coordinates active puzzle session: loading, moves, undo, restart, hints, path validation,
    /// car animation trigger, and level completion.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private LevelLoader levelLoader;
        [SerializeField] private GridManager gridManager;
        [SerializeField] private InputController inputController;
        [SerializeField] private CarController carController;

        private readonly MoveHistory _moveHistory = new MoveHistory();
        private LevelData _currentLevel;
        private int _moveCount;
        private bool _isLevelFinished;
        private bool _isCarAnimating;
        private bool _outOfMovesTriggered;

        public LevelData CurrentLevel => _currentLevel;
        public int MoveCount => _moveCount;
        public bool CanUndo => !_isLevelFinished && !_isCarAnimating && _moveHistory.CanUndo;

        private void Start()
        {
            int levelId = GameManager.Instance != null ? GameManager.Instance.SelectedLevelId : 1;
            StartLevel(levelId);
        }

        public void StartLevel(int levelId)
        {
            _currentLevel = levelLoader.LoadLevel(levelId);
            if (_currentLevel == null)
            {
                Debug.LogError($"Failed to load Level {levelId}");
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SelectLevel(levelId);
                GameManager.Instance.SetPaused(false);
            }

            _moveCount = 0;
            _isLevelFinished = false;
            _isCarAnimating = false;
            _outOfMovesTriggered = false;
            _moveHistory.Clear();

            gridManager.BuildBoard(_currentLevel, HandleBlockMoveCommitted);
            gridManager.BoardState.EvaluateSwitchUnlocks();
            gridManager.RefreshLockVisuals();

            carController.PlaceAtStart(
                gridManager.GridToWorld(_currentLevel.startPos),
                _currentLevel.startExitDirection);

            inputController.SetInputLocked(false);

            EventManager.RaiseLevelLoaded(_currentLevel.levelId);
            EventManager.RaiseMoveCountChanged(_moveCount, _currentLevel.moveLimit);
        }

        public void RestartLevel()
        {
            if (_currentLevel == null) return;
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            StartLevel(_currentLevel.levelId);
        }

        public void UndoLastMove()
        {
            if (!CanUndo) return;
            if (!_moveHistory.TryPop(out MoveRecord rec)) return;

            var board = gridManager.BoardState;
            int idx = board.GetBlockIndexById(rec.blockId);
            if (idx < 0) return;

            // Restore exact previous position & unlock state
            board.Blocks[idx].gridPos = rec.fromPos;
            board.RebuildOccupancy();
            board.RestoreUnlockedGroups(rec.previousUnlockedGroups);

            _moveCount = Mathf.Max(0, _moveCount - 1);
            _outOfMovesTriggered = false;

            gridManager.ClearAllHighlights();
            var bm = gridManager.GetBlockMovementById(rec.blockId);
            if (bm != null) bm.AnimateToGridPos(rec.fromPos);
            gridManager.RefreshLockVisuals();

            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            EventManager.RaiseMoveCountChanged(_moveCount, _currentLevel.moveLimit);
        }

        public bool ShowHint()
        {
            if (_isLevelFinished || _isCarAnimating || gridManager.BoardState == null) return false;

            HintMove hint = HintSystem.FindNextBestMove(gridManager.BoardState);
            if (!hint.found)
            {
                EventManager.RaiseStatusMessage("Try undoing or restarting for a fresh route!");
                EventManager.RaisePlaySfx(SfxType.InvalidMove);
                return false;
            }

            gridManager.ShowHintHighlight(hint.blockId, hint.toPos);
            EventManager.RaisePlaySfx(SfxType.Hint);
            return true;
        }

        public void GrantBonusMoves(int extraMoves)
        {
            if (_currentLevel == null || _isLevelFinished || _isCarAnimating) return;
            _outOfMovesTriggered = false;
            _moveCount = Mathf.Max(0, _moveCount - extraMoves);
            inputController.SetInputLocked(false);
            EventManager.RaiseMoveCountChanged(_moveCount, _currentLevel.moveLimit);
        }

        private void HandleBlockMoveCommitted(int blockId, Vector2Int fromPos, Vector2Int toPos)
        {
            if (_isLevelFinished || _isCarAnimating || _outOfMovesTriggered) return;

            var board = gridManager.BoardState;
            int blockIndex = board.GetBlockIndexById(blockId);
            if (blockIndex < 0) return;

            // Snapshot unlocked groups BEFORE applying move so Undo restores exact prior state
            var prevUnlocked = new HashSet<int>(board.UnlockedGroups);
            if (!board.MoveBlockTo(blockIndex, toPos))
            {
                // Safety fallback snap back
                gridManager.GetBlockMovementById(blockId)?.SnapImmediate(board.Blocks[blockIndex].gridPos);
                return;
            }

            gridManager.ClearAllHighlights();
            _moveHistory.Push(blockId, fromPos, toPos, prevUnlocked);
            _moveCount++;
            EventManager.RaiseMoveCountChanged(_moveCount, _currentLevel.moveLimit);

            // Check if any UnlockSwitch became connected to Start
            var unlockedNow = board.EvaluateSwitchUnlocks();
            if (unlockedNow.Count > 0)
            {
                gridManager.RefreshLockVisuals();
                EventManager.RaisePlaySfx(SfxType.Unlock);
                foreach (int g in unlockedNow) EventManager.RaiseBlocksUnlocked(g);
            }

            // Validate Start -> End path
            PathResult pathResult = PathValidator.ValidateBoardPath(board);
            if (pathResult.isValid)
            {
                BeginCompletionSequence(pathResult);
                return;
            }

            // Check move limit
            if (_currentLevel.moveLimit > 0 && _moveCount >= _currentLevel.moveLimit)
            {
                _outOfMovesTriggered = true;
                inputController.SetInputLocked(true);
                EventManager.RaiseOutOfMoves();
            }
        }

        private void BeginCompletionSequence(PathResult pathResult)
        {
            if (_isLevelFinished || _isCarAnimating) return;

            _isCarAnimating = true;
            inputController.SetInputLocked(true);
            EventManager.RaiseValidPathDetected(true);
            EventManager.RaisePlaySfx(SfxType.RoadConnect);

            var waypoints = new List<Vector3>(pathResult.path.Count);
            for (int i = 0; i < pathResult.path.Count; i++)
            {
                waypoints.Add(gridManager.GridToWorld(pathResult.path[i]));
            }

            bool bonusCollected = pathResult.bonusCollectedCount > 0;
            carController.DriveAlongPath(waypoints, () => CompleteLevel(bonusCollected));
        }

        private void CompleteLevel(bool bonusCollected)
        {
            if (_isLevelFinished) return;
            _isLevelFinished = true;
            _isCarAnimating = false;

            int stars = StarRatingSystem.CalculateStars(_moveCount, _currentLevel);
            SaveManager.RecordLevelCompletion(_currentLevel.levelId, stars, _moveCount, bonusCollected);

            EventManager.RaisePlaySfx(SfxType.LevelComplete);
            EventManager.RaiseLevelCompleted(_currentLevel.levelId, stars, bonusCollected);
        }
    }
}
