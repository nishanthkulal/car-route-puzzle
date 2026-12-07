using System;
using System.Collections.Generic;
using UnityEngine;
using CarRoutePuzzle.Utilities;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Builds and manages the visual puzzle board using pooled GridCells and RoadTiles,
    /// backed by a deterministic PuzzleBoardState.
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        [Header("Prefabs & Hierarchy")]
        [SerializeField] private GridCell cellPrefab;
        [SerializeField] private RoadTile roadTilePrefab;
        [SerializeField] private Transform cellsRoot;
        [SerializeField] private Transform blocksRoot;
        [SerializeField] private SpriteRenderer boardFrameRenderer;
        [SerializeField] private CameraBoardFitter cameraFitter;

        [Header("Board Sprites")]
        [SerializeField] private Sprite normalCellSprite;
        [SerializeField] private Sprite waterCellSprite;
        [SerializeField] private Sprite startBadgeSprite;
        [SerializeField] private Sprite endBadgeSprite;
        [SerializeField] private RoadVisualSet roadVisuals;

        [Header("Layout")]
        [SerializeField] private float cellSize = 1.0f;
        [SerializeField] private float framePadding = 0.28f;

        private ObjectPool<GridCell> _cellPool;
        private ObjectPool<RoadTile> _tilePool;
        private readonly Dictionary<int, BlockMovement> _blockViewsById = new Dictionary<int, BlockMovement>();
        private readonly Dictionary<Vector2Int, GridCell> _cellViews = new Dictionary<Vector2Int, GridCell>();

        public PuzzleBoardState BoardState { get; private set; }
        public float CellSize => cellSize;

        private void Awake()
        {
            if (cellPrefab != null)
            {
                _cellPool = new ObjectPool<GridCell>(cellPrefab, cellsRoot != null ? cellsRoot : transform, 64);
            }
            if (roadTilePrefab != null)
            {
                _tilePool = new ObjectPool<RoadTile>(roadTilePrefab, blocksRoot != null ? blocksRoot : transform, 40);
            }
        }

        public void BuildBoard(LevelData level, Action<int, Vector2Int, Vector2Int> onBlockMoveCommitted)
        {
            ClearBoard();
            BoardState = new PuzzleBoardState(level);

            if (boardFrameRenderer != null)
            {
                boardFrameRenderer.size = new Vector2(
                    BoardState.Width * cellSize + framePadding * 2f,
                    BoardState.Height * cellSize + framePadding * 2f);
            }

            // Build grid cells
            for (int x = 0; x < BoardState.Width; x++)
            {
                for (int y = 0; y < BoardState.Height; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    GridCell cell = _cellPool.Get();
                    cell.ConfigureSprites(normalCellSprite, waterCellSprite, startBadgeSprite, endBadgeSprite);
                    bool isStart = pos == BoardState.StartPos;
                    bool isEnd = pos == BoardState.EndPos;
                    GridDirection dir = isStart ? BoardState.StartExitDirection : BoardState.EndEntryDirection;
                    cell.Setup(pos, BoardState.Terrain[x, y], isStart, isEnd, dir);
                    cell.transform.localPosition = GridToLocal(pos);
                    cell.transform.localScale = Vector3.one * cellSize;
                    _cellViews[pos] = cell;
                }
            }

            // Build road block views
            for (int i = 0; i < BoardState.Blocks.Count; i++)
            {
                var blockState = BoardState.Blocks[i];
                RoadTile tile = _tilePool.Get();
                tile.Setup(blockState, roadVisuals);
                tile.transform.localPosition = GridToLocal(blockState.gridPos);
                tile.transform.localScale = Vector3.one * cellSize;

                BlockMovement movement = tile.GetComponent<BlockMovement>();
                movement.Initialize(this, i, onBlockMoveCommitted);
                _blockViewsById[blockState.id] = movement;
            }

            if (cameraFitter != null)
            {
                cameraFitter.FitBoard(BoardState.Width, BoardState.Height, cellSize);
            }
        }

        public void ClearBoard()
        {
            _cellPool?.ReleaseAll();
            _tilePool?.ReleaseAll();
            _blockViewsById.Clear();
            _cellViews.Clear();
        }

        public Vector3 GridToLocal(Vector2Int gridPos)
        {
            if (BoardState == null) return Vector3.zero;
            float originX = -(BoardState.Width - 1) * 0.5f * cellSize;
            float originY = -(BoardState.Height - 1) * 0.5f * cellSize;
            return new Vector3(originX + gridPos.x * cellSize, originY + gridPos.y * cellSize, 0f);
        }

        public Vector3 GridToWorld(Vector2Int gridPos)
        {
            Transform space = blocksRoot != null ? blocksRoot : transform;
            return space.TransformPoint(GridToLocal(gridPos));
        }

        public bool TryWorldToGrid(Vector3 worldPos, out Vector2Int gridPos)
        {
            gridPos = Vector2Int.zero;
            if (BoardState == null) return false;

            Transform space = blocksRoot != null ? blocksRoot : transform;
            Vector3 local = space.InverseTransformPoint(worldPos);
            float originX = -(BoardState.Width - 1) * 0.5f * cellSize;
            float originY = -(BoardState.Height - 1) * 0.5f * cellSize;

            int gx = Mathf.RoundToInt((local.x - originX) / cellSize);
            int gy = Mathf.RoundToInt((local.y - originY) / cellSize);
            gridPos = new Vector2Int(gx, gy);
            return BoardState.InBounds(gridPos);
        }

        public BlockMovement GetBlockMovementAt(Vector2Int gridPos)
        {
            if (BoardState == null || !BoardState.InBounds(gridPos)) return null;
            int idx = BoardState.CellToBlockIndex[gridPos.x, gridPos.y];
            if (idx < 0 || idx >= BoardState.Blocks.Count) return null;
            int id = BoardState.Blocks[idx].id;
            return _blockViewsById.TryGetValue(id, out var bm) ? bm : null;
        }

        public BlockMovement GetBlockMovementById(int blockId)
        {
            return _blockViewsById.TryGetValue(blockId, out var bm) ? bm : null;
        }

        public void SyncAllBlockVisuals()
        {
            if (BoardState == null) return;
            for (int i = 0; i < BoardState.Blocks.Count; i++)
            {
                var state = BoardState.Blocks[i];
                if (_blockViewsById.TryGetValue(state.id, out var bm))
                {
                    bm.SnapImmediate(state.gridPos);
                    bm.Tile.RefreshLockVisual(state.isLocked);
                }
            }
        }

        public void RefreshLockVisuals()
        {
            if (BoardState == null) return;
            for (int i = 0; i < BoardState.Blocks.Count; i++)
            {
                var state = BoardState.Blocks[i];
                if (_blockViewsById.TryGetValue(state.id, out var bm))
                {
                    if (bm.Tile.RuntimeState.isLocked != state.isLocked)
                    {
                        bm.Tile.RefreshLockVisual(state.isLocked);
                    }
                }
            }
        }

        public void ClearAllHighlights()
        {
            foreach (var kvp in _blockViewsById)
            {
                kvp.Value.Tile.SetHighlight(false);
            }
            foreach (var kvp in _cellViews)
            {
                kvp.Value.SetHintHighlight(false);
            }
        }

        public void ShowHintHighlight(int blockId, Vector2Int targetCell)
        {
            ClearAllHighlights();
            if (_blockViewsById.TryGetValue(blockId, out var bm))
            {
                bm.Tile.SetHighlight(true, new Color(0.22f, 0.92f, 0.52f, 1f));
            }
            if (_cellViews.TryGetValue(targetCell, out var cell))
            {
                cell.SetHintHighlight(true);
            }
        }
    }
}
