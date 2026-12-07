using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Pure C# representation of a puzzle board state.
    /// Shared identically by runtime GridManager, HintSystem solver, and Editor LevelValidator.
    /// </summary>
    public class PuzzleBoardState
    {
        public int Width { get; }
        public int Height { get; }
        public Vector2Int StartPos { get; }
        public GridDirection StartExitDirection { get; }
        public Vector2Int EndPos { get; }
        public GridDirection EndEntryDirection { get; }

        public CellTerrainType[,] Terrain { get; }
        public int[,] CellToBlockIndex { get; } // -1 = empty, -2 = start, -3 = end, >=0 = index in Blocks
        public List<BlockRuntimeState> Blocks { get; }
        public HashSet<int> UnlockedGroups { get; }

        public class BlockRuntimeState
        {
            public int id;
            public Vector2Int gridPos;
            public List<Vector2Int> shapeOffsets;
            public RoadShapeType roadShape;
            public MovementAxis movementAxis;
            public SpecialTileType specialType;
            public GridDirection oneWayDirection;
            public int lockGroupId;
            public bool isLocked;

            public BlockRuntimeState Clone()
            {
                return new BlockRuntimeState
                {
                    id = id,
                    gridPos = gridPos,
                    shapeOffsets = new List<Vector2Int>(shapeOffsets),
                    roadShape = roadShape,
                    movementAxis = movementAxis,
                    specialType = specialType,
                    oneWayDirection = oneWayDirection,
                    lockGroupId = lockGroupId,
                    isLocked = isLocked
                };
            }
        }

        public PuzzleBoardState(LevelData level)
        {
            Width = Mathf.Clamp(level.gridWidth, 4, 8);
            Height = Mathf.Clamp(level.gridHeight, 4, 8);
            StartPos = level.startPos;
            StartExitDirection = level.startExitDirection;
            EndPos = level.endPos;
            EndEntryDirection = level.endEntryDirection;

            Terrain = new CellTerrainType[Width, Height];
            if (level.waterCells != null)
            {
                foreach (var w in level.waterCells)
                {
                    if (InBounds(w)) Terrain[w.x, w.y] = CellTerrainType.WaterGap;
                }
            }

            CellToBlockIndex = new int[Width, Height];
            Blocks = new List<BlockRuntimeState>(level.blocks != null ? level.blocks.Count : 0);
            UnlockedGroups = new HashSet<int>();

            if (level.blocks != null)
            {
                foreach (var def in level.blocks)
                {
                    var offsets = def.shapeOffsets != null && def.shapeOffsets.Count > 0
                        ? new List<Vector2Int>(def.shapeOffsets)
                        : new List<Vector2Int> { Vector2Int.zero };

                    Blocks.Add(new BlockRuntimeState
                    {
                        id = def.id,
                        gridPos = def.gridPos,
                        shapeOffsets = offsets,
                        roadShape = def.roadShape,
                        movementAxis = def.movementAxis,
                        specialType = def.specialType,
                        oneWayDirection = def.oneWayDirection,
                        lockGroupId = def.lockGroupId,
                        isLocked = def.specialType == SpecialTileType.Locked
                    });
                }
            }

            RebuildOccupancy();
        }

        private PuzzleBoardState(PuzzleBoardState other)
        {
            Width = other.Width;
            Height = other.Height;
            StartPos = other.StartPos;
            StartExitDirection = other.StartExitDirection;
            EndPos = other.EndPos;
            EndEntryDirection = other.EndEntryDirection;

            Terrain = (CellTerrainType[,])other.Terrain.Clone();
            CellToBlockIndex = new int[Width, Height];
            Blocks = new List<BlockRuntimeState>(other.Blocks.Count);
            for (int i = 0; i < other.Blocks.Count; i++)
            {
                Blocks.Add(other.Blocks[i].Clone());
            }
            UnlockedGroups = new HashSet<int>(other.UnlockedGroups);
            RebuildOccupancy();
        }

        public PuzzleBoardState Clone() => new PuzzleBoardState(this);

        public bool InBounds(Vector2Int p)
        {
            return p.x >= 0 && p.x < Width && p.y >= 0 && p.y < Height;
        }

        public void RebuildOccupancy()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    CellToBlockIndex[x, y] = -1;

            if (InBounds(StartPos)) CellToBlockIndex[StartPos.x, StartPos.y] = -2;
            if (InBounds(EndPos)) CellToBlockIndex[EndPos.x, EndPos.y] = -3;

            for (int i = 0; i < Blocks.Count; i++)
            {
                var b = Blocks[i];
                for (int j = 0; j < b.shapeOffsets.Count; j++)
                {
                    Vector2Int cell = b.gridPos + b.shapeOffsets[j];
                    if (InBounds(cell))
                    {
                        CellToBlockIndex[cell.x, cell.y] = i;
                    }
                }
            }
        }

        public int GetBlockIndexById(int blockId)
        {
            for (int i = 0; i < Blocks.Count; i++)
            {
                if (Blocks[i].id == blockId) return i;
            }
            return -1;
        }

        public bool CanBlockMove(int blockIndex)
        {
            if (blockIndex < 0 || blockIndex >= Blocks.Count) return false;
            var b = Blocks[blockIndex];
            if (b.movementAxis == MovementAxis.None) return false;
            if (b.isLocked) return false;
            if (b.specialType == SpecialTileType.Start || b.specialType == SpecialTileType.End || b.specialType == SpecialTileType.FixedObstacle)
                return false;
            return true;
        }

        public bool CanBlockOccupyCell(BlockRuntimeState block, Vector2Int cell, int selfIndex)
        {
            if (!InBounds(cell)) return false;
            if (Terrain[cell.x, cell.y] == CellTerrainType.WaterGap && block.specialType != SpecialTileType.Bridge)
                return false;
            int occ = CellToBlockIndex[cell.x, cell.y];
            return occ == -1 || occ == selfIndex;
        }

        public bool CanBlockStandAt(int blockIndex, Vector2Int candidateAnchor)
        {
            var block = Blocks[blockIndex];
            for (int j = 0; j < block.shapeOffsets.Count; j++)
            {
                if (!CanBlockOccupyCell(block, candidateAnchor + block.shapeOffsets[j], blockIndex))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Computes minimum and maximum step offsets along the block's permitted axis without overlapping or passing obstacles.
        /// </summary>
        public void GetSlideStepRange(int blockIndex, out int minStep, out int maxStep)
        {
            minStep = 0;
            maxStep = 0;
            if (!CanBlockMove(blockIndex)) return;

            var b = Blocks[blockIndex];
            Vector2Int stepDir = b.movementAxis == MovementAxis.Horizontal ? Vector2Int.right : Vector2Int.up;

            int s = -1;
            while (CanBlockStandAt(blockIndex, b.gridPos + stepDir * s))
            {
                minStep = s;
                s--;
            }

            s = 1;
            while (CanBlockStandAt(blockIndex, b.gridPos + stepDir * s))
            {
                maxStep = s;
                s++;
            }
        }

        public bool MoveBlockTo(int blockIndex, Vector2Int targetPos)
        {
            if (!CanBlockMove(blockIndex)) return false;
            var b = Blocks[blockIndex];
            if (b.gridPos == targetPos) return false;

            GetSlideStepRange(blockIndex, out int minStep, out int maxStep);
            Vector2Int delta = targetPos - b.gridPos;
            int step;
            if (b.movementAxis == MovementAxis.Horizontal)
            {
                if (delta.y != 0) return false;
                step = delta.x;
            }
            else
            {
                if (delta.x != 0) return false;
                step = delta.y;
            }

            if (step < minStep || step > maxStep) return false;

            b.gridPos = targetPos;
            RebuildOccupancy();
            return true;
        }

        public DirectionMask GetCellConnections(Vector2Int pos)
        {
            if (!InBounds(pos)) return DirectionMask.None;
            int occ = CellToBlockIndex[pos.x, pos.y];
            if (occ == -2) return RoadConnection.ToMask(StartExitDirection);
            if (occ == -3) return RoadConnection.ToMask(EndEntryDirection);
            if (occ >= 0) return RoadConnection.GetMask(Blocks[occ].roadShape);
            return DirectionMask.None;
        }

        public BlockRuntimeState GetBlockAt(Vector2Int pos)
        {
            if (!InBounds(pos)) return null;
            int occ = CellToBlockIndex[pos.x, pos.y];
            return occ >= 0 ? Blocks[occ] : null;
        }

        public List<int> EvaluateSwitchUnlocks()
        {
            var newlyUnlocked = new List<int>();
            var reachableSwitches = PathFinder.FindReachableSwitchGroups(this);
            foreach (int groupId in reachableSwitches)
            {
                if (UnlockedGroups.Add(groupId))
                {
                    newlyUnlocked.Add(groupId);
                }
            }

            if (newlyUnlocked.Count > 0)
            {
                for (int i = 0; i < Blocks.Count; i++)
                {
                    if (Blocks[i].isLocked && UnlockedGroups.Contains(Blocks[i].lockGroupId))
                    {
                        Blocks[i].isLocked = false;
                    }
                }
            }
            return newlyUnlocked;
        }

        public void RestoreUnlockedGroups(IEnumerable<int> groups)
        {
            UnlockedGroups.Clear();
            if (groups != null)
            {
                foreach (int g in groups) UnlockedGroups.Add(g);
            }

            for (int i = 0; i < Blocks.Count; i++)
            {
                if (Blocks[i].specialType == SpecialTileType.Locked)
                {
                    Blocks[i].isLocked = !UnlockedGroups.Contains(Blocks[i].lockGroupId);
                }
            }
        }

        public string ComputeStateHash()
        {
            // Fast deterministic key for BFS puzzle solver
            System.Text.StringBuilder sb = new System.Text.StringBuilder(Blocks.Count * 4 + 16);
            for (int i = 0; i < Blocks.Count; i++)
            {
                sb.Append(Blocks[i].gridPos.x).Append(',').Append(Blocks[i].gridPos.y).Append('|');
            }
            if (UnlockedGroups.Count > 0)
            {
                var sorted = new List<int>(UnlockedGroups);
                sorted.Sort();
                sb.Append('U');
                for (int i = 0; i < sorted.Count; i++) sb.Append(sorted[i]).Append(',');
            }
            return sb.ToString();
        }
    }
}
