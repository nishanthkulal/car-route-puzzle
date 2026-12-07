using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    public static class StarRatingSystem
    {
        public static int CalculateStars(int moveCount, LevelData level)
        {
            if (level == null) return 1;
            if (moveCount <= level.star3Moves) return 3;
            if (moveCount <= level.star2Moves) return 2;
            return 1;
        }
    }
}
