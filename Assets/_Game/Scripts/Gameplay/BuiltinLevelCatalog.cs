using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    public struct BuiltinLevelSpec
    {
        public int id;
        public string title;
        public int width;
        public int height;
        public Vector2Int startPos;
        public GridDirection startDir;
        public Vector2Int endPos;
        public GridDirection endDir;
        public int moveLimit;
        public int star3;
        public int star2;
        public int star1;
        public string tip;
        public Vector2Int[] waterCells;
        public BlockDefinition[] blocks;
    }

    /// <summary>
    /// Verified 50-level catalog used by the Editor generator to create Level_01..Level_50 ScriptableObjects.
    /// </summary>
    public static class BuiltinLevelCatalog
    {
        public static List<BuiltinLevelSpec> GetAllLevels()
        {
            var list = new List<BuiltinLevelSpec>(50);
            list.Add(new BuiltinLevelSpec {
                id = 1, title = "First Drive", width = 4, height = 4,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(3, 2), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 1, star2 = 4, star1 = 9,
                tip = "Slide the road tile UP to complete the path!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 2, title = "City Corner", width = 4, height = 4,
                startPos = new Vector2Int(0, 3), startDir = GridDirection.Right,
                endPos = new Vector2Int(2, 0), endDir = GridDirection.Up,
                moveLimit = 0, star3 = 2, star2 = 5, star1 = 10,
                tip = "Connect corners carefully — both ends must match!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 3, title = "Zigzag Alley", width = 4, height = 4,
                startPos = new Vector2Int(0, 1), startDir = GridDirection.Right,
                endPos = new Vector2Int(3, 3), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 2, star2 = 5, star1 = 10,
                tip = "Plan ahead so blocks don't trap each other.",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 4, title = "Detour Lane", width = 4, height = 4,
                startPos = new Vector2Int(0, 0), startDir = GridDirection.Right,
                endPos = new Vector2Int(3, 2), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 5, title = "Downhill Run", width = 4, height = 4,
                startPos = new Vector2Int(1, 3), startDir = GridDirection.Down,
                endPos = new Vector2Int(3, 0), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 6, title = "Suburban Loop", width = 5, height = 5,
                startPos = new Vector2Int(0, 4), startDir = GridDirection.Right,
                endPos = new Vector2Int(4, 0), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 7, title = "Parkway Shift", width = 5, height = 5,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(4, 4), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(0, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 8, title = "Traffic Jam", width = 5, height = 5,
                startPos = new Vector2Int(2, 4), startDir = GridDirection.Down,
                endPos = new Vector2Int(0, 0), endDir = GridDirection.Right,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 9, title = "Crossroads Block", width = 5, height = 5,
                startPos = new Vector2Int(0, 0), startDir = GridDirection.Up,
                endPos = new Vector2Int(4, 4), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 10, title = "Metro Gridlock", width = 5, height = 5,
                startPos = new Vector2Int(4, 2), startDir = GridDirection.Left,
                endPos = new Vector2Int(0, 4), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 5, star2 = 8, star1 = 13,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(0, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(0, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 11, title = "T-Split Plaza", width = 5, height = 5,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(4, 3), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 2, star2 = 5, star1 = 10,
                tip = "Junction tiles connect 3 or 4 directions!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(0, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 12, title = "Four-Way Hub", width = 5, height = 5,
                startPos = new Vector2Int(2, 0), startDir = GridDirection.Up,
                endPos = new Vector2Int(4, 3), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.Cross, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(0, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 13, title = "Clover Bend", width = 6, height = 6,
                startPos = new Vector2Int(0, 5), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 1), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(0, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncURD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 14, title = "Switchback Junction", width = 6, height = 6,
                startPos = new Vector2Int(0, 1), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 5), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncURD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(0, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 15, title = "Roundabout Grid", width = 6, height = 6,
                startPos = new Vector2Int(5, 2), startDir = GridDirection.Left,
                endPos = new Vector2Int(1, 5), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.Cross, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(0, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 16, title = "Key to the Road", width = 5, height = 5,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(4, 2), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "Connect Start to the Key tile to unlock padlocked blocks!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 17, title = "Security Gate", width = 5, height = 5,
                startPos = new Vector2Int(0, 3), startDir = GridDirection.Right,
                endPos = new Vector2Int(4, 1), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 6, star2 = 9, star1 = 14,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncDLR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 18, title = "Vault Corridor", width = 6, height = 6,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 4), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 6, star2 = 9, star1 = 14,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 19, title = "Twin Padlocks", width = 6, height = 6,
                startPos = new Vector2Int(0, 4), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 1), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 6, star2 = 9, star1 = 14,
                tip = "Unlock chains one step at a time!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncURD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 2 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(4, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 2 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 20, title = "Master Key", width = 6, height = 6,
                startPos = new Vector2Int(0, 1), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 5), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 6, star2 = 9, star1 = 14,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncDLR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 21, title = "One-Way Express", width = 6, height = 6,
                startPos = new Vector2Int(0, 3), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 3), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "Follow the green One-Way arrows — you cannot drive against them!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Left, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 22, title = "Downstream Ramp", width = 6, height = 6,
                startPos = new Vector2Int(1, 5), startDir = GridDirection.Down,
                endPos = new Vector2Int(4, 0), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 5, star2 = 8, star1 = 13,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 23, title = "Directional Bypass", width = 6, height = 6,
                startPos = new Vector2Int(0, 1), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 5), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Up, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 24, title = "Uphill Switchback", width = 6, height = 6,
                startPos = new Vector2Int(5, 0), startDir = GridDirection.Left,
                endPos = new Vector2Int(0, 5), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Left, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Up, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Left, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Up, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(0, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 25, title = "Junction Flow", width = 6, height = 6,
                startPos = new Vector2Int(0, 3), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 1), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Left, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 26, title = "River Crossing", width = 6, height = 6,
                startPos = new Vector2Int(0, 3), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 3), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "Only Bridge tiles can cross blue water channels!",
                waterCells = new Vector2Int[] { new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(2, 3), new Vector2Int(2, 4), new Vector2Int(2, 5), new Vector2Int(3, 3) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 27, title = "Twin Canals", width = 6, height = 6,
                startPos = new Vector2Int(0, 1), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 4), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 5, star2 = 8, star1 = 13,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(2, 3), new Vector2Int(2, 4), new Vector2Int(2, 5), new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(3, 2), new Vector2Int(4, 2), new Vector2Int(5, 2) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 28, title = "Drawbridge Bend", width = 6, height = 6,
                startPos = new Vector2Int(0, 4), startDir = GridDirection.Right,
                endPos = new Vector2Int(4, 0), endDir = GridDirection.Up,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(0, 3), new Vector2Int(1, 3), new Vector2Int(2, 3), new Vector2Int(2, 2), new Vector2Int(2, 1), new Vector2Int(2, 0), new Vector2Int(3, 1), new Vector2Int(4, 1), new Vector2Int(5, 1) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 29, title = "Island Hopping", width = 6, height = 6,
                startPos = new Vector2Int(0, 0), startDir = GridDirection.Up,
                endPos = new Vector2Int(5, 5), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(2, 3), new Vector2Int(3, 3), new Vector2Int(4, 3), new Vector2Int(5, 3) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 30, title = "Grand Viaduct", width = 6, height = 6,
                startPos = new Vector2Int(5, 2), startDir = GridDirection.Left,
                endPos = new Vector2Int(0, 5), endDir = GridDirection.Right,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(4, 0), new Vector2Int(4, 1), new Vector2Int(4, 2), new Vector2Int(4, 3), new Vector2Int(3, 3), new Vector2Int(2, 3), new Vector2Int(2, 4), new Vector2Int(2, 5) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 31, title = "Precision Drive", width = 6, height = 6,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(5, 4), endDir = GridDirection.Left,
                moveLimit = 5, star3 = 4, star2 = 5, star1 = 5,
                tip = "Watch the move counter — solve within the move limit!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(0, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 32, title = "Fuel Saver", width = 6, height = 6,
                startPos = new Vector2Int(1, 0), startDir = GridDirection.Up,
                endPos = new Vector2Int(4, 5), endDir = GridDirection.Down,
                moveLimit = 6, star3 = 5, star2 = 6, star1 = 6,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(0, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 33, title = "Tight Schedule", width = 7, height = 7,
                startPos = new Vector2Int(0, 5), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 1), endDir = GridDirection.Left,
                moveLimit = 6, star3 = 5, star2 = 6, star1 = 6,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 34, title = "Express Lane", width = 7, height = 7,
                startPos = new Vector2Int(0, 1), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 6), endDir = GridDirection.Down,
                moveLimit = 5, star3 = 4, star2 = 5, star1 = 5,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(6, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(6, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(0, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 13, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 35, title = "Minimum Moves", width = 7, height = 7,
                startPos = new Vector2Int(6, 3), startDir = GridDirection.Left,
                endPos = new Vector2Int(0, 0), endDir = GridDirection.Right,
                moveLimit = 5, star3 = 4, star2 = 5, star1 = 5,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(0, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(5, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 13, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 36, title = "Delivery Route", width = 7, height = 7,
                startPos = new Vector2Int(0, 3), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 3), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "Pass through ALL golden checkpoint tiles before the finish!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(5, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(6, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 37, title = "Double Pickup", width = 7, height = 7,
                startPos = new Vector2Int(0, 6), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 0), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(6, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(4, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(5, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(5, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 13, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 14, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 38, title = "Triple Courier", width = 7, height = 7,
                startPos = new Vector2Int(0, 0), startDir = GridDirection.Up,
                endPos = new Vector2Int(6, 6), endDir = GridDirection.Down,
                moveLimit = 0, star3 = 2, star2 = 5, star1 = 10,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(0, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(3, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(6, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 13, gridPos = new Vector2Int(6, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 14, gridPos = new Vector2Int(0, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 15, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 39, title = "Cargo Loop", width = 7, height = 7,
                startPos = new Vector2Int(3, 6), startDir = GridDirection.Down,
                endPos = new Vector2Int(3, 0), endDir = GridDirection.Up,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(0, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(6, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 40, title = "City Circuit", width = 7, height = 7,
                startPos = new Vector2Int(0, 4), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 4), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 5, star2 = 8, star1 = 13,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(6, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 41, title = "One-Way Bridge", width = 7, height = 7,
                startPos = new Vector2Int(0, 3), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 5), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "Combine Bridges and One-Way roads!",
                waterCells = new Vector2Int[] { new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(2, 3), new Vector2Int(2, 4), new Vector2Int(2, 5), new Vector2Int(2, 6), new Vector2Int(4, 4), new Vector2Int(4, 5), new Vector2Int(4, 6) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Up, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(5, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(1, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.None, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 42, title = "Gem Detour", width = 7, height = 7,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 2), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 3, star2 = 6, star1 = 11,
                tip = "Optional Purple Gems grant bonus rewards if routed through them!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.BonusSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.Cross, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 43, title = "Canal Lock", width = 7, height = 7,
                startPos = new Vector2Int(0, 4), startDir = GridDirection.Right,
                endPos = new Vector2Int(6, 2), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 6, star2 = 9, star1 = 14,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(3, 0), new Vector2Int(3, 1), new Vector2Int(3, 2), new Vector2Int(3, 3), new Vector2Int(3, 4), new Vector2Int(3, 5), new Vector2Int(3, 6) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 44, title = "Checkpoint Sprint", width = 8, height = 8,
                startPos = new Vector2Int(0, 5), startDir = GridDirection.Right,
                endPos = new Vector2Int(7, 1), endDir = GridDirection.Left,
                moveLimit = 5, star3 = 4, star2 = 5, star1 = 5,
                tip = "",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(6, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(6, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 45, title = "Harbor Logistics", width = 8, height = 8,
                startPos = new Vector2Int(0, 2), startDir = GridDirection.Right,
                endPos = new Vector2Int(7, 6), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 5, star2 = 8, star1 = 13,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(2, 3), new Vector2Int(2, 4), new Vector2Int(4, 3), new Vector2Int(4, 4), new Vector2Int(4, 5), new Vector2Int(4, 6), new Vector2Int(4, 7) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 7), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(6, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.BonusSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 46, title = "Cyber Lockway", width = 8, height = 8,
                startPos = new Vector2Int(0, 6), startDir = GridDirection.Right,
                endPos = new Vector2Int(7, 2), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 6, star2 = 9, star1 = 14,
                tip = "Master Challenge: Locks, One-Ways, and Checkpoints!",
                waterCells = new Vector2Int[] {  },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 7), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(3, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(6, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 47, title = "Overpass Network", width = 8, height = 8,
                startPos = new Vector2Int(0, 1), startDir = GridDirection.Right,
                endPos = new Vector2Int(7, 7), endDir = GridDirection.Down,
                moveLimit = 5, star3 = 4, star2 = 5, star1 = 5,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(2, 3), new Vector2Int(4, 2), new Vector2Int(4, 3), new Vector2Int(4, 4), new Vector2Int(4, 5) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(3, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(6, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Up, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(6, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(6, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(7, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 48, title = "Double Gate Canal", width = 8, height = 8,
                startPos = new Vector2Int(0, 5), startDir = GridDirection.Right,
                endPos = new Vector2Int(7, 1), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 8, star2 = 11, star1 = 16,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(3, 0), new Vector2Int(3, 1), new Vector2Int(3, 2), new Vector2Int(3, 3), new Vector2Int(3, 4), new Vector2Int(3, 5), new Vector2Int(3, 6), new Vector2Int(3, 7) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(4, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(5, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncURD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 2 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(6, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 2 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 49, title = "Grand Central", width = 8, height = 8,
                startPos = new Vector2Int(0, 7), startDir = GridDirection.Right,
                endPos = new Vector2Int(7, 0), endDir = GridDirection.Left,
                moveLimit = 6, star3 = 4, star2 = 6, star1 = 6,
                tip = "",
                waterCells = new Vector2Int[] { new Vector2Int(3, 4), new Vector2Int(3, 5), new Vector2Int(3, 6), new Vector2Int(3, 7), new Vector2Int(4, 2), new Vector2Int(5, 2), new Vector2Int(6, 2), new Vector2Int(7, 2) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 7), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(2, 7), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(0, 6), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(2, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(3, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncDLR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(6, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Down, lockGroupId = 0 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(5, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(5, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 12, gridPos = new Vector2Int(6, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.None, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 13, gridPos = new Vector2Int(6, 0), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.BonusSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            list.Add(new BuiltinLevelSpec {
                id = 50, title = "Final Highway", width = 8, height = 8,
                startPos = new Vector2Int(0, 4), startDir = GridDirection.Right,
                endPos = new Vector2Int(7, 4), endDir = GridDirection.Left,
                moveLimit = 0, star3 = 7, star2 = 10, star1 = 15,
                tip = "The Grand Finale! Combine every skill to reach the finish!",
                waterCells = new Vector2Int[] { new Vector2Int(3, 0), new Vector2Int(3, 1), new Vector2Int(3, 2), new Vector2Int(3, 3), new Vector2Int(3, 4), new Vector2Int(3, 5), new Vector2Int(3, 6), new Vector2Int(3, 7) },
                blocks = new BlockDefinition[] {
                    new BlockDefinition { id = 1, gridPos = new Vector2Int(2, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.TJuncULR, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.MovableJunction, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 2, gridPos = new Vector2Int(1, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.UnlockSwitch, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 3, gridPos = new Vector2Int(2, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 4, gridPos = new Vector2Int(3, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Bridge, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 5, gridPos = new Vector2Int(4, 4), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerDL, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 6, gridPos = new Vector2Int(4, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.None, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 7, gridPos = new Vector2Int(4, 1), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerUR, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.Locked, oneWayDirection = GridDirection.Right, lockGroupId = 1 },
                    new BlockDefinition { id = 8, gridPos = new Vector2Int(5, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.None, specialType = SpecialTileType.OneWay, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 9, gridPos = new Vector2Int(6, 2), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerLU, movementAxis = MovementAxis.None, specialType = SpecialTileType.FixedObstacle, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 10, gridPos = new Vector2Int(7, 3), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.StraightV, movementAxis = MovementAxis.Horizontal, specialType = SpecialTileType.RequiredSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                    new BlockDefinition { id = 11, gridPos = new Vector2Int(6, 5), shapeOffsets = new List<Vector2Int> { Vector2Int.zero }, roadShape = RoadShapeType.CornerRD, movementAxis = MovementAxis.Vertical, specialType = SpecialTileType.BonusSegment, oneWayDirection = GridDirection.Right, lockGroupId = 0 },
                }
            });
            return list;
        }
    }
}
