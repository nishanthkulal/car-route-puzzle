using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using CarRoutePuzzle.Gameplay;
using CarRoutePuzzle.Save;

namespace CarRoutePuzzle.Tests
{
    public class PuzzleCoreTests
    {
        [Test]
        public void RoadConnection_ValidatesSymmetryCorrectly()
        {
            var rightMask = RoadConnection.GetMask(RoadShapeType.StraightH);
            var upMask = RoadConnection.GetMask(RoadShapeType.StraightV);
            var cornerUr = RoadConnection.GetMask(RoadShapeType.CornerUR);

            Assert.IsTrue(RoadConnection.CanConnect(rightMask, rightMask, GridDirection.Right));
            Assert.IsFalse(RoadConnection.CanConnect(rightMask, upMask, GridDirection.Right));
            Assert.IsTrue(RoadConnection.CanConnect(rightMask, cornerUr, GridDirection.Left));
        }

        [Test]
        public void PathFinder_AvoidsCycles_AndEnforcesOneWayDirection()
        {
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.gridWidth = 4;
            level.gridHeight = 4;
            level.startPos = new Vector2Int(0, 1);
            level.startExitDirection = GridDirection.Right;
            level.endPos = new Vector2Int(3, 1);
            level.endEntryDirection = GridDirection.Left;
            level.blocks = new List<BlockDefinition>
            {
                // 2x2 cycle + OneWay pointing right
                new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), roadShape = RoadShapeType.Cross, movementAxis = MovementAxis.None },
                new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 2), roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.None },
                new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 2), roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.None },
                new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 1), roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.None, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right },
            };

            var board = new PuzzleBoardState(level);
            var res = PathFinder.FindValidPath(board);
            Assert.IsTrue(res.isValid);
            Assert.AreEqual(new Vector2Int(0, 1), res.path[0]);
            Assert.AreEqual(new Vector2Int(3, 1), res.path[res.path.Count - 1]);

            // Reverse one-way direction -> should fail!
            level.blocks[3].oneWayDirection = GridDirection.Left;
            var boardBlocked = new PuzzleBoardState(level);
            Assert.IsFalse(PathFinder.FindValidPath(boardBlocked).isValid);

            Object.DestroyImmediate(level);
        }

        [Test]
        public void PathFinder_EnforcesRequiredSegments()
        {
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.gridWidth = 4;
            level.gridHeight = 4;
            level.startPos = new Vector2Int(0, 1);
            level.startExitDirection = GridDirection.Right;
            level.endPos = new Vector2Int(3, 1);
            level.endEntryDirection = GridDirection.Left;
            level.blocks = new List<BlockDefinition>
            {
                // Direct bottom shortcut vs top detour with RequiredSegment
                new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.None },
                new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 1), roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.None },
                new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 2), roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.None, specialType = SpecialTileType.RequiredSegment },
                new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 2), roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.None },
            };

            var board = new PuzzleBoardState(level);
            var res = PathFinder.FindValidPath(board);
            Assert.IsTrue(res.isValid);
            Assert.IsTrue(res.path.Contains(new Vector2Int(1, 2)), "Route must pass through RequiredSegment");

            // Break top connection -> shortcut alone should NOT satisfy RequiredSegment
            level.blocks[3].roadShape = RoadShapeType.None;
            var boardMissing = new PuzzleBoardState(level);
            Assert.IsFalse(PathFinder.FindValidPath(boardMissing).isValid);

            Object.DestroyImmediate(level);
        }

        [Test]
        public void BoardState_SlideRange_RespectsAxisObstaclesAndWater()
        {
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.gridWidth = 5;
            level.gridHeight = 5;
            level.startPos = new Vector2Int(0, 0);
            level.endPos = new Vector2Int(4, 4);
            level.waterCells = new List<Vector2Int> { new Vector2Int(3, 2) };
            level.blocks = new List<BlockDefinition>
            {
                new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 2), roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal },
                new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 1), roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge },
            };

            var board = new PuzzleBoardState(level);
            board.GetSlideStepRange(0, out int minH, out int maxH);
            // Can slide left to x=0 (-1), and right to x=2 (+1) before hitting water at x=3
            Assert.AreEqual(-1, minH);
            Assert.AreEqual(1, maxH);

            // Bridge block CAN slide onto water at (3,2)
            board.GetSlideStepRange(1, out int minV, out int maxV);
            Assert.AreEqual(-1, minV);
            Assert.AreEqual(3, maxV);
            Assert.IsTrue(board.MoveBlockTo(1, new Vector2Int(3, 2)));

            Object.DestroyImmediate(level);
        }

        [Test]
        public void UnlockSwitch_And_MoveHistoryUndo_RestoresExactState()
        {
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.gridWidth = 5;
            level.gridHeight = 5;
            level.startPos = new Vector2Int(0, 2);
            level.startExitDirection = GridDirection.Right;
            level.endPos = new Vector2Int(4, 2);
            level.endEntryDirection = GridDirection.Left;
            level.blocks = new List<BlockDefinition>
            {
                new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 2), roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal },
                new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 3), roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, lockGroupId = 1 },
                new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 1), roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, lockGroupId = 1 },
            };

            var board = new PuzzleBoardState(level);
            var history = new MoveHistory();

            Assert.IsTrue(board.Blocks[2].isLocked);
            var prevUnl = new HashSet<int>(board.UnlockedGroups);
            Assert.IsTrue(board.MoveBlockTo(0, new Vector2Int(1, 2)));
            history.Push(1, new Vector2Int(2, 2), new Vector2Int(1, 2), prevUnl);

            var unlocked = board.EvaluateSwitchUnlocks();
            Assert.Contains(1, unlocked);
            Assert.IsFalse(board.Blocks[2].isLocked);

            // Undo must restore position AND re-lock block 3
            Assert.IsTrue(history.TryPop(out var rec));
            board.Blocks[0].gridPos = rec.fromPos;
            board.RebuildOccupancy();
            board.RestoreUnlockedGroups(rec.previousUnlockedGroups);

            Assert.AreEqual(new Vector2Int(2, 2), board.Blocks[0].gridPos);
            Assert.IsTrue(board.Blocks[2].isLocked);

            Object.DestroyImmediate(level);
        }

        [Test]
        public void SaveManager_HandlesCorruptedJson_AndPersistsProgress()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "car_route_puzzle_test_save.json");
            if (File.Exists(tempPath)) File.Delete(tempPath);

            try
            {
                SaveManager.SetCustomSavePathForTests(tempPath);
                File.WriteAllText(tempPath, "{ corrupted json !!!");
                SaveManager.Initialize();

                Assert.AreEqual(1, SaveManager.Data.highestUnlockedLevel);

                SaveManager.RecordLevelCompletion(1, 3, 2, false);
                SaveManager.SetMusicSettings(0.4f, true);

                // Reload from disk
                SaveManager.SetCustomSavePathForTests(tempPath);
                SaveManager.Initialize();

                Assert.AreEqual(2, SaveManager.Data.highestUnlockedLevel);
                Assert.AreEqual(3, SaveManager.Data.FindRecord(1).stars);
                Assert.AreEqual(2, SaveManager.Data.FindRecord(1).bestMoves);
                Assert.AreEqual(0.4f, SaveManager.Data.musicVolume, 0.001f);
                Assert.IsTrue(SaveManager.Data.musicMuted);
            }
            finally
            {
                SaveManager.SetCustomSavePathForTests(null);
                if (File.Exists(tempPath)) File.Delete(tempPath);
            }
        }

        [Test]
        public void All50BuiltinLevels_AreStructurallyValid_NonTrivial_AndSolvable()
        {
            var specs = BuiltinLevelCatalog.GetAllLevels();
            Assert.AreEqual(50, specs.Count, "Expected exactly 50 levels.");

            foreach (var spec in specs)
            {
                var lv = ScriptableObject.CreateInstance<LevelData>();
                lv.levelId = spec.id;
                lv.levelTitle = spec.title;
                lv.gridWidth = spec.width;
                lv.gridHeight = spec.height;
                lv.startPos = spec.startPos;
                lv.startExitDirection = spec.startDir;
                lv.endPos = spec.endPos;
                lv.endEntryDirection = spec.endDir;
                lv.moveLimit = spec.moveLimit;
                lv.star3Moves = spec.star3;
                lv.star2Moves = spec.star2;
                lv.star1Moves = spec.star1;
                lv.waterCells = new List<Vector2Int>(spec.waterCells ?? new Vector2Int[0]);
                lv.blocks = new List<BlockDefinition>(spec.blocks);

                bool validStruct = PathValidator.ValidateLevelStructure(lv, out var errors);
                Assert.IsTrue(validStruct, $"Level {spec.id} structure failed: {string.Join("; ", errors)}");

                var board = new PuzzleBoardState(lv);
                Assert.IsFalse(PathFinder.FindValidPath(board).isValid, $"Level {spec.id} is already solved initially.");

                var hint = HintSystem.FindNextBestMove(board, 30000);
                Assert.IsTrue(hint.found, $"Level {spec.id} ({spec.title}) could not be solved by BFS.");

                if (lv.moveLimit > 0)
                {
                    Assert.LessOrEqual(hint.estimatedMovesToSolve, lv.moveLimit,
                        $"Level {spec.id} optimal moves {hint.estimatedMovesToSolve} exceeds moveLimit {lv.moveLimit}");
                }

                Object.DestroyImmediate(lv);
            }
        }
    }
}
