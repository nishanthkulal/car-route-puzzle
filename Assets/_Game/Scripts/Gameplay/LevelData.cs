using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    [Serializable]
    public class BlockDefinition
    {
        public int id;
        public Vector2Int gridPos;
        public List<Vector2Int> shapeOffsets = new List<Vector2Int> { Vector2Int.zero };
        public RoadShapeType roadShape = RoadShapeType.StraightH;
        public MovementAxis movementAxis = MovementAxis.Horizontal;
        public SpecialTileType specialType = SpecialTileType.None;
        public GridDirection oneWayDirection = GridDirection.Right;
        public int lockGroupId = 0;

        public BlockDefinition Clone()
        {
            return new BlockDefinition
            {
                id = id,
                gridPos = gridPos,
                shapeOffsets = shapeOffsets != null && shapeOffsets.Count > 0
                    ? new List<Vector2Int>(shapeOffsets)
                    : new List<Vector2Int> { Vector2Int.zero },
                roadShape = roadShape,
                movementAxis = movementAxis,
                specialType = specialType,
                oneWayDirection = oneWayDirection,
                lockGroupId = lockGroupId
            };
        }
    }

    /// <summary>
    /// Configurable ScriptableObject describing a complete puzzle level.
    /// </summary>
    [CreateAssetMenu(fileName = "Level_01", menuName = "Car Route Puzzle/Level Data", order = 1)]
    public class LevelData : ScriptableObject
    {
        [Header("Identity")]
        public int levelId = 1;
        public string levelTitle = "Level 1";

        [Header("Grid Dimensions")]
        [Range(4, 8)] public int gridWidth = 4;
        [Range(4, 8)] public int gridHeight = 4;

        [Header("Start & End Points")]
        public Vector2Int startPos = new Vector2Int(0, 2);
        public GridDirection startExitDirection = GridDirection.Right;
        public Vector2Int endPos = new Vector2Int(3, 1);
        public GridDirection endEntryDirection = GridDirection.Left;

        [Header("Challenge & Rating")]
        [Tooltip("0 means unlimited moves.")]
        public int moveLimit = 0;
        public int star3Moves = 3;
        public int star2Moves = 6;
        public int star1Moves = 10;

        [Header("Terrain & Blocks")]
        public List<Vector2Int> waterCells = new List<Vector2Int>();
        public List<BlockDefinition> blocks = new List<BlockDefinition>();

        [Header("Tutorial")]
        [TextArea(2, 4)]
        public string tutorialText;
    }
}
