using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Validates complete road connections from Start to End and checks structural board integrity.
    /// </summary>
    public static class PathValidator
    {
        public static PathResult ValidateBoardPath(PuzzleBoardState board)
        {
            return PathFinder.FindValidPath(board);
        }

        public static bool AreNeighborsConnected(PuzzleBoardState board, Vector2Int a, Vector2Int b)
        {
            Vector2Int diff = b - a;
            if (Mathf.Abs(diff.x) + Mathf.Abs(diff.y) != 1) return false;

            GridDirection dir;
            if (diff == Vector2Int.up) dir = GridDirection.Up;
            else if (diff == Vector2Int.right) dir = GridDirection.Right;
            else if (diff == Vector2Int.down) dir = GridDirection.Down;
            else dir = GridDirection.Left;

            return PathFinder.CanTraverseStep(board, a, b, dir);
        }

        public static bool ValidateLevelStructure(LevelData level, out List<string> errors)
        {
            errors = new List<string>();
            if (level == null)
            {
                errors.Add("LevelData is null.");
                return false;
            }

            if (level.gridWidth < 4 || level.gridWidth > 8 || level.gridHeight < 4 || level.gridHeight > 8)
            {
                errors.Add($"Invalid grid dimensions {level.gridWidth}x{level.gridHeight}. Expected 4..8.");
            }

            bool InBounds(Vector2Int p) => p.x >= 0 && p.x < level.gridWidth && p.y >= 0 && p.y < level.gridHeight;

            if (!InBounds(level.startPos)) errors.Add($"StartPos {level.startPos} out of bounds.");
            if (!InBounds(level.endPos)) errors.Add($"EndPos {level.endPos} out of bounds.");
            if (level.startPos == level.endPos) errors.Add("StartPos and EndPos cannot overlap.");

            if (level.star3Moves <= 0 || level.star2Moves < level.star3Moves || level.star1Moves < level.star2Moves)
            {
                errors.Add($"Invalid star thresholds: 3★={level.star3Moves}, 2★={level.star2Moves}, 1★={level.star1Moves}.");
            }

            if (level.moveLimit > 0 && level.moveLimit < level.star3Moves)
            {
                errors.Add($"Move limit ({level.moveLimit}) is less than 3-star threshold ({level.star3Moves}).");
            }

            var occupied = new HashSet<Vector2Int> { level.startPos, level.endPos };
            var waterSet = new HashSet<Vector2Int>(level.waterCells ?? new List<Vector2Int>());

            if (level.blocks != null)
            {
                var ids = new HashSet<int>();
                foreach (var b in level.blocks)
                {
                    if (!ids.Add(b.id)) errors.Add($"Duplicate block ID {b.id}.");
                    var offsets = (b.shapeOffsets != null && b.shapeOffsets.Count > 0)
                        ? b.shapeOffsets
                        : new List<Vector2Int> { Vector2Int.zero };

                    foreach (var off in offsets)
                    {
                        Vector2Int cell = b.gridPos + off;
                        if (!InBounds(cell))
                        {
                            errors.Add($"Block {b.id} cell {cell} is out of grid bounds.");
                        }
                        if (!occupied.Add(cell))
                        {
                            errors.Add($"Block {b.id} overlaps another tile or Start/End at {cell}.");
                        }
                        if (waterSet.Contains(cell) && b.specialType != SpecialTileType.Bridge)
                        {
                            errors.Add($"Non-bridge block {b.id} placed on water cell {cell}.");
                        }
                    }
                }
            }

            return errors.Count == 0;
        }
    }
}
