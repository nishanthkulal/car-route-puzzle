using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    public struct PathResult
    {
        public bool isValid;
        public List<Vector2Int> path;
        public int bonusCollectedCount;
    }

    /// <summary>
    /// Reusable BFS pathfinder operating on PuzzleBoardState.
    /// Guarantees cycle safety, validates neighbor connection symmetry,
    /// enforces One-Way directional flow, and verifies all Required segments are visited.
    /// </summary>
    public static class PathFinder
    {
        private struct SearchNode
        {
            public int x;
            public int y;
            public int enterDir; // -1 for start, 0..3 for direction entered from
            public int reqMask;
            public int bonusMask;
            public int parentIndex;
        }

        public static bool CanTraverseStep(PuzzleBoardState board, Vector2Int from, Vector2Int to, GridDirection dir)
        {
            if (!board.InBounds(from) || !board.InBounds(to)) return false;

            DirectionMask fromMask = board.GetCellConnections(from);
            DirectionMask toMask = board.GetCellConnections(to);
            if (!RoadConnection.CanConnect(fromMask, toMask, dir)) return false;

            var fromBlock = board.GetBlockAt(from);
            if (fromBlock != null && fromBlock.specialType == SpecialTileType.OneWay)
            {
                if (dir != fromBlock.oneWayDirection) return false;
            }

            var toBlock = board.GetBlockAt(to);
            if (toBlock != null && toBlock.specialType == SpecialTileType.OneWay)
            {
                // Cannot enter a One-Way tile from its exit mouth
                if (RoadConnection.Opposite(dir) == toBlock.oneWayDirection) return false;
            }

            return true;
        }

        public static PathResult FindValidPath(PuzzleBoardState board)
        {
            var result = new PathResult
            {
                isValid = false,
                path = new List<Vector2Int>(),
                bonusCollectedCount = 0
            };

            if (board == null || !board.InBounds(board.StartPos) || !board.InBounds(board.EndPos))
                return result;

            // Index required and bonus blocks (up to 8 each for bitmasking)
            var requiredIndexMap = new Dictionary<int, int>();
            var bonusIndexMap = new Dictionary<int, int>();
            int reqCount = 0;
            int bonusCount = 0;

            for (int i = 0; i < board.Blocks.Count; i++)
            {
                var b = board.Blocks[i];
                if (b.specialType == SpecialTileType.RequiredSegment && reqCount < 8)
                {
                    requiredIndexMap[i] = reqCount++;
                }
                else if (b.specialType == SpecialTileType.BonusSegment && bonusCount < 6)
                {
                    bonusIndexMap[i] = bonusCount++;
                }
            }

            int targetReqMask = (1 << reqCount) - 1;

            // BFS over (x, y, reqMask, bonusMask) -> guaranteed finite, avoids cycles cleanly
            var nodes = new List<SearchNode>(256);
            var visited = new HashSet<long>();
            var queue = new Queue<int>();

            int startReq = 0;
            int startBonus = 0;
            long startKey = PackKey(board.StartPos.x, board.StartPos.y, 4, startReq, startBonus);
            visited.Add(startKey);
            nodes.Add(new SearchNode
            {
                x = board.StartPos.x,
                y = board.StartPos.y,
                enterDir = -1,
                reqMask = startReq,
                bonusMask = startBonus,
                parentIndex = -1
            });
            queue.Enqueue(0);

            int bestGoalNodeIdx = -1;
            int bestBonusBits = -1;

            while (queue.Count > 0)
            {
                int currIdx = queue.Dequeue();
                SearchNode curr = nodes[currIdx];
                Vector2Int currPos = new Vector2Int(curr.x, curr.y);

                if (currPos == board.EndPos && curr.reqMask == targetReqMask)
                {
                    int bits = CountBits(curr.bonusMask);
                    if (bits > bestBonusBits)
                    {
                        bestBonusBits = bits;
                        bestGoalNodeIdx = currIdx;
                        // If no bonus segments exist or all collected, shortest path found
                        if (bestBonusBits == bonusCount) break;
                    }
                    continue;
                }

                // Do not traverse past EndPos (End is destination)
                if (currPos == board.EndPos) continue;

                for (int d = 0; d < 4; d++)
                {
                    GridDirection dir = RoadConnection.AllDirections[d];
                    // Prevent immediate 180-degree U-turn back to the cell just entered from
                    if (curr.enterDir >= 0 && d == (int)RoadConnection.Opposite((GridDirection)curr.enterDir))
                        continue;

                    Vector2Int nextPos = currPos + RoadConnection.ToOffset(dir);
                    if (!CanTraverseStep(board, currPos, nextPos, dir)) continue;

                    int nextReq = curr.reqMask;
                    int nextBonus = curr.bonusMask;
                    int occ = board.CellToBlockIndex[nextPos.x, nextPos.y];
                    if (occ >= 0)
                    {
                        if (requiredIndexMap.TryGetValue(occ, out int rBit))
                            nextReq |= (1 << rBit);
                        if (bonusIndexMap.TryGetValue(occ, out int bBit))
                            nextBonus |= (1 << bBit);
                    }

                    long key = PackKey(nextPos.x, nextPos.y, d, nextReq, nextBonus);
                    if (visited.Add(key))
                    {
                        int newIdx = nodes.Count;
                        nodes.Add(new SearchNode
                        {
                            x = nextPos.x,
                            y = nextPos.y,
                            enterDir = d,
                            reqMask = nextReq,
                            bonusMask = nextBonus,
                            parentIndex = currIdx
                        });
                        queue.Enqueue(newIdx);
                    }
                }
            }

            if (bestGoalNodeIdx >= 0)
            {
                result.isValid = true;
                result.bonusCollectedCount = bestBonusBits;
                int trace = bestGoalNodeIdx;
                while (trace >= 0)
                {
                    result.path.Add(new Vector2Int(nodes[trace].x, nodes[trace].y));
                    trace = nodes[trace].parentIndex;
                }
                result.path.Reverse();
            }

            return result;
        }

        public static HashSet<int> FindReachableSwitchGroups(PuzzleBoardState board)
        {
            var groups = new HashSet<int>();
            if (board == null || !board.InBounds(board.StartPos)) return groups;

            bool[,] visited = new bool[board.Width, board.Height];
            var queue = new Queue<Vector2Int>();
            visited[board.StartPos.x, board.StartPos.y] = true;
            queue.Enqueue(board.StartPos);

            while (queue.Count > 0)
            {
                Vector2Int curr = queue.Dequeue();
                var b = board.GetBlockAt(curr);
                if (b != null && b.specialType == SpecialTileType.UnlockSwitch)
                {
                    groups.Add(b.lockGroupId);
                }

                for (int d = 0; d < 4; d++)
                {
                    GridDirection dir = RoadConnection.AllDirections[d];
                    Vector2Int next = curr + RoadConnection.ToOffset(dir);
                    if (!board.InBounds(next) || visited[next.x, next.y]) continue;
                    if (CanTraverseStep(board, curr, next, dir))
                    {
                        visited[next.x, next.y] = true;
                        queue.Enqueue(next);
                    }
                }
            }

            return groups;
        }

        private static long PackKey(int x, int y, int enterDir, int reqMask, int bonusMask)
        {
            return ((long)x) | ((long)y << 4) | ((long)enterDir << 8) | ((long)reqMask << 12) | ((long)bonusMask << 20);
        }

        private static int CountBits(int v)
        {
            int c = 0;
            while (v != 0)
            {
                v &= v - 1;
                c++;
            }
            return c;
        }
    }
}
