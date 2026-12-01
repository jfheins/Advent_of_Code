using System;
using System.Collections.Generic;
using System.Drawing;

namespace Core
{
    public enum Direction
    {
        Left,
        Up,
        Right,
        Down
    }
    public enum Direction8
    {
        UpLeft,
        Up,
        UpRight,
        Left,
        Right,
        DownLeft,
        Down,
        DownRight
    }

    public static class Directions
    {
        public static Direction[] Vertical => new Direction[] { Direction.Up, Direction.Down };
        public static Direction[] Horizontal => new Direction[] { Direction.Left, Direction.Right };

        public static Direction[] AntiReading => new Direction[] { Direction.Left, Direction.Up };
        public static Direction[] Reading => new Direction[] { Direction.Right, Direction.Down };
        public static Direction[] All4 => new Direction[] { Direction.Left, Direction.Up, Direction.Right, Direction.Down };
        public static Direction8[] All8 => new Direction8[] { Direction8.UpLeft, Direction8.Up, Direction8.UpRight,
            Direction8.Left, Direction8.Right, Direction8.DownLeft, Direction8.Down, Direction8.DownRight };

        public static Direction8[] Diagonal => [Direction8.UpLeft, Direction8.UpRight,
            Direction8.DownLeft, Direction8.DownRight];


        public static Direction Parse(this char s) => s switch
        {
            '<' => Direction.Left,
            '^' => Direction.Up,
            '>' => Direction.Right,
            'v' => Direction.Down,
            _ => throw new NotImplementedException()
        };
    }

    public static class DirectionExtensions
    {
        private static readonly Dictionary<Direction, Size> _mapDirectionToSize = new()
        {
            { Direction.Left, new Size(-1, 0) },
            { Direction.Up, new Size(0, -1) },
            { Direction.Right, new Size(1, 0) },
            { Direction.Down, new Size(0, 1) }
        };

        public static Size ToSize(this Direction dir) => _mapDirectionToSize[dir];

        public static Direction TurnClockwise(this Direction dir, int times = 1) => (Direction)(((int)dir + times) % 4);
        public static Direction TurnCounterClockwise(this Direction dir, int times = 1) => (Direction)(((int)dir + (3 * times)) % 4);
        public static Direction Opposite(this Direction dir) => (Direction)(((int)dir + 2) % 4);
        public static Direction8 Opposite(this Direction8 dir) => dir switch
        {
            Direction8.UpLeft => Direction8.DownRight,
            Direction8.Up => Direction8.Down,
            Direction8.UpRight => Direction8.DownLeft,
            Direction8.Left => Direction8.Right,
            Direction8.Right => Direction8.Left,
            Direction8.DownLeft => Direction8.UpRight,
            Direction8.Down => Direction8.Up,
            Direction8.DownRight => Direction8.UpLeft,
            _ => throw new System.ArgumentOutOfRangeException(nameof(dir), dir, null),
        };

        public static Direction8 TurnClockwise(this Direction8 dir) => dir switch
        {
            Direction8.UpLeft => Direction8.UpRight,
            Direction8.Up => Direction8.Right,
            Direction8.UpRight => Direction8.DownRight,
            Direction8.Left => Direction8.Up,
            Direction8.Right => Direction8.Down,
            Direction8.DownLeft => Direction8.UpLeft,
            Direction8.Down => Direction8.Left,
            Direction8.DownRight => Direction8.DownLeft,
            _ => throw new System.ArgumentOutOfRangeException(nameof(dir), dir, null),
        };
        public static Direction8 TurnCounterClockwise(this Direction8 dir) => TurnClockwise(dir.Opposite());

        public static IReadOnlyList<Direction> Perpendicular(this Direction dir)
            => [(Direction)(((int)dir + 1) % 4), (Direction)(((int)dir + 3) % 4)];

        public static Direction ToDirection(this ConsoleKeyInfo key) => (Direction)(key.Key - 37);
    }
}
