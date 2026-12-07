using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    public struct HintMove
    {
        public bool found;
        public int blockId;
        public Vector2Int fromPos;
        public Vector2Int toPos;
        public int estimatedMovesToSolve;
    }

    /// <summary>
    /// Computes the next genuine optimal move from the current board state using state-space BFS.
    /// Also used by the Editor LevelValidator to prove solvability and optimal move counts.
    /// </summary>
    public static class HintSystem
    {
        private struct SolverNode
        {
            public PuzzleBoardState state;
            public int parentIdx;
            public int movedBlockId;
            public Vector2Int fromPos;
            public Vector2Int toPos;
            public int depth;
        }

        public static HintMove FindNextBestMove(PuzzleBoardState currentState, int maxExpandedStates = 25000)
        {
            if (currentState == null) return default;

            // Already solved?
            if (PathFinder.FindValidPath(currentState).isValid)
                return default;

            var visited = new HashSet<string>();
            var nodes = new List<SolverNode>(1024);
            var queue = new Queue<int>();

            var root = currentState.Clone();
            root.EvaluateSwitchUnlocks();
            visited.Add(root.ComputeStateHash());
            nodes.Add(new SolverNode
            {
                state = root,
                parentIdx = -1,
                depth = 0
            });
            queue.Enqueue(0);

            int expanded = 0;
            while (queue.Count > 0 && expanded < maxExpandedStates)
            {
                int idx = queue.Dequeue();
                SolverNode curr = nodes[idx];
                expanded++;

                for (int bIdx = 0; bIdx < curr.state.Blocks.Count; bIdx++)
                {
                    if (!curr.state.CanBlockMove(bIdx)) continue;
                    var block = curr.state.Blocks[bIdx];
                    curr.state.GetSlideStepRange(bIdx, out int minStep, out int maxStep);
                    if (minStep == 0 && maxStep == 0) continue;

                    Vector2Int axisVec = block.movementAxis == MovementAxis.Horizontal
                        ? Vector2Int.right
                        : Vector2Int.up;

                    for (int step = minStep; step <= maxStep; step++)
                    {
                        if (step == 0) continue;
                        Vector2Int targetPos = block.gridPos + axisVec * step;

                        var nextState = curr.state.Clone();
                        nextState.MoveBlockTo(bIdx, targetPos);
                        nextState.EvaluateSwitchUnlocks();

                        string hash = nextState.ComputeStateHash();
                        if (!visited.Add(hash)) continue;

                        int newIdx = nodes.Count;
                        nodes.Add(new SolverNode
                        {
                            state = nextState,
                            parentIdx = idx,
                            movedBlockId = block.id,
                            fromPos = block.gridPos,
                            toPos = targetPos,
                            depth = curr.depth + 1
                        });

                        if (PathFinder.FindValidPath(nextState).isValid)
                        {
                            // Backtrack to depth 1 to get the first move from root
                            int trace = newIdx;
                            while (nodes[trace].parentIdx > 0)
                            {
                                trace = nodes[trace].parentIdx;
                            }
                            return new HintMove
                            {
                                found = true,
                                blockId = nodes[trace].movedBlockId,
                                fromPos = nodes[trace].fromPos,
                                toPos = nodes[trace].toPos,
                                estimatedMovesToSolve = nodes[newIdx].depth
                            };
                        }

                        queue.Enqueue(newIdx);
                    }
                }
            }

            return default;
        }
    }
}
