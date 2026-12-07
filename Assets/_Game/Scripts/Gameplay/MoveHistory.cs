using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    public struct MoveRecord
    {
        public int blockId;
        public Vector2Int fromPos;
        public Vector2Int toPos;
        public int[] previousUnlockedGroups;
    }

    /// <summary>
    /// Reusable move history stack supporting deterministic Undo of block positions and unlock states.
    /// </summary>
    public class MoveHistory
    {
        private readonly Stack<MoveRecord> _history = new Stack<MoveRecord>();

        public int Count => _history.Count;
        public bool CanUndo => _history.Count > 0;

        public void Clear()
        {
            _history.Clear();
        }

        public void Push(int blockId, Vector2Int fromPos, Vector2Int toPos, HashSet<int> previousUnlockedGroups)
        {
            int[] snapshot = new int[previousUnlockedGroups.Count];
            previousUnlockedGroups.CopyTo(snapshot);
            _history.Push(new MoveRecord
            {
                blockId = blockId,
                fromPos = fromPos,
                toPos = toPos,
                previousUnlockedGroups = snapshot
            });
        }

        public bool TryPop(out MoveRecord record)
        {
            if (_history.Count == 0)
            {
                record = default;
                return false;
            }
            record = _history.Pop();
            return true;
        }
    }
}
