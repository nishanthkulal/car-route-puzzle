using System;
using UnityEngine;

namespace CarRoutePuzzle.Gameplay
{
    [Flags]
    public enum DirectionMask
    {
        None = 0,
        Up = 1 << 0,
        Right = 1 << 1,
        Down = 1 << 2,
        Left = 1 << 3
    }

    public enum GridDirection
    {
        Up = 0,
        Right = 1,
        Down = 2,
        Left = 3
    }

    public enum MovementAxis
    {
        None = 0,
        Horizontal = 1,
        Vertical = 2
    }

    public enum RoadShapeType
    {
        None = 0,
        StraightH = 1,
        StraightV = 2,
        CornerUR = 3,
        CornerRD = 4,
        CornerDL = 5,
        CornerLU = 6,
        TJuncULR = 7,
        TJuncURD = 8,
        TJuncDLR = 9,
        TJuncUDL = 10,
        Cross = 11
    }

    public enum SpecialTileType
    {
        None = 0,
        Start = 1,
        End = 2,
        FixedObstacle = 3,
        Locked = 4,
        OneWay = 5,
        Bridge = 6,
        MovableJunction = 7,
        RequiredSegment = 8,
        BonusSegment = 9,
        UnlockSwitch = 10
    }

    public enum CellTerrainType
    {
        Normal = 0,
        WaterGap = 1
    }

    /// <summary>
    /// Reusable road connection definitions and directional helpers.
    /// </summary>
    public static class RoadConnection
    {
        public static readonly GridDirection[] AllDirections =
        {
            GridDirection.Up,
            GridDirection.Right,
            GridDirection.Down,
            GridDirection.Left
        };

        public static DirectionMask GetMask(RoadShapeType shape)
        {
            switch (shape)
            {
                case RoadShapeType.StraightH: return DirectionMask.Left | DirectionMask.Right;
                case RoadShapeType.StraightV: return DirectionMask.Up | DirectionMask.Down;
                case RoadShapeType.CornerUR: return DirectionMask.Up | DirectionMask.Right;
                case RoadShapeType.CornerRD: return DirectionMask.Right | DirectionMask.Down;
                case RoadShapeType.CornerDL: return DirectionMask.Down | DirectionMask.Left;
                case RoadShapeType.CornerLU: return DirectionMask.Left | DirectionMask.Up;
                case RoadShapeType.TJuncULR: return DirectionMask.Up | DirectionMask.Left | DirectionMask.Right;
                case RoadShapeType.TJuncURD: return DirectionMask.Up | DirectionMask.Right | DirectionMask.Down;
                case RoadShapeType.TJuncDLR: return DirectionMask.Down | DirectionMask.Left | DirectionMask.Right;
                case RoadShapeType.TJuncUDL: return DirectionMask.Up | DirectionMask.Down | DirectionMask.Left;
                case RoadShapeType.Cross: return DirectionMask.Up | DirectionMask.Right | DirectionMask.Down | DirectionMask.Left;
                default: return DirectionMask.None;
            }
        }

        public static DirectionMask ToMask(GridDirection dir)
        {
            switch (dir)
            {
                case GridDirection.Up: return DirectionMask.Up;
                case GridDirection.Right: return DirectionMask.Right;
                case GridDirection.Down: return DirectionMask.Down;
                case GridDirection.Left: return DirectionMask.Left;
                default: return DirectionMask.None;
            }
        }

        public static GridDirection Opposite(GridDirection dir)
        {
            switch (dir)
            {
                case GridDirection.Up: return GridDirection.Down;
                case GridDirection.Right: return GridDirection.Left;
                case GridDirection.Down: return GridDirection.Up;
                case GridDirection.Left: return GridDirection.Right;
                default: return GridDirection.Up;
            }
        }

        public static Vector2Int ToOffset(GridDirection dir)
        {
            switch (dir)
            {
                case GridDirection.Up: return new Vector2Int(0, 1);
                case GridDirection.Right: return new Vector2Int(1, 0);
                case GridDirection.Down: return new Vector2Int(0, -1);
                case GridDirection.Left: return new Vector2Int(-1, 0);
                default: return Vector2Int.zero;
            }
        }

        public static float ToAngleDegrees(GridDirection dir)
        {
            switch (dir)
            {
                case GridDirection.Right: return 0f;
                case GridDirection.Up: return 90f;
                case GridDirection.Left: return 180f;
                case GridDirection.Down: return 270f;
                default: return 0f;
            }
        }

        public static bool HasDirection(DirectionMask mask, GridDirection dir)
        {
            return (mask & ToMask(dir)) != 0;
        }

        public static bool CanConnect(DirectionMask a, DirectionMask b, GridDirection dirFromAToB)
        {
            return HasDirection(a, dirFromAToB) && HasDirection(b, Opposite(dirFromAToB));
        }

        public static bool IsJunction(RoadShapeType shape)
        {
            return shape == RoadShapeType.TJuncULR
                || shape == RoadShapeType.TJuncURD
                || shape == RoadShapeType.TJuncDLR
                || shape == RoadShapeType.TJuncUDL
                || shape == RoadShapeType.Cross;
        }
    }
}
