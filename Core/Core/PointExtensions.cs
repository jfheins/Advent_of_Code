using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Core
{

    public static class PointExtensions
    {
        private static readonly Dictionary<Direction, Size> _mapDirectionToSize = new()
        {
            { Direction.Left, new Size(-1, 0) },
            { Direction.Up, new Size(0, -1) },
            { Direction.Right, new Size(1, 0) },
            { Direction.Down, new Size(0, 1) }
        };

        private static readonly Dictionary<Direction8, Size> _mapDirection8ToSize = new()
        {
            { Direction8.UpLeft , new Size(-1, -1) },
            { Direction8.Up , new Size( 0, -1) },
            { Direction8.UpRight , new Size( 1, -1) },
            { Direction8.Left , new Size(-1,  0) },
            { Direction8.Right , new Size( 1,  0) },
            { Direction8.DownLeft , new Size(-1,  1) },
            { Direction8.Down , new Size( 0,  1) },
            { Direction8.DownRight , new Size( 1,  1) },
        };

        public static Size ToSize(this Direction8 dir) => _mapDirection8ToSize[dir];

        public static Point MoveTo(this Point p, Direction dir, int steps = 1) => p + (steps * _mapDirectionToSize[dir]);
        public static Point MoveTo(this Point p, Direction8 dir, int steps = 1) => p + (steps * _mapDirection8ToSize[dir]);
        public static Point MoveBy(this Point p, int dx, int dy) => p + new Size(dx, dy);
        public static Point Minus(this Point a, Point b) => new(a.X - b.X, a.Y - b.Y);

        public static IEnumerable<Point> MoveLURD(this Point p)
            => _mapDirectionToSize.Values.Select(s => p + s);
        public static IEnumerable<Point> MoveLURDDiag(this Point p)
             => _mapDirection8ToSize.Values.Select(s => p + s);
        public static int Manhattan(this Point p) => Math.Abs(p.X) + Math.Abs(p.Y);
        public static int MaxAbs(this Point p) => Math.Max(Math.Abs(p.X), Math.Abs(p.Y));
        public static int ManhattanDistTo(this Point p, Point other)
            => Math.Abs(p.X - other.X) + Math.Abs(p.Y - other.Y);
        public static int ManhattanDistTo(this Point3 p, Point3 other)
            => Math.Abs(p.X - other.X) + Math.Abs(p.Y - other.Y) + Math.Abs(p.Z - other.Z);

        public static double EuklidDistTo(this Point3 p, Point3 other)
        {
            return Math.Sqrt(Sqr(p.X, other.X) + Sqr(p.Y, other.Y) + Sqr(p.Z, other.Z));
            static double Sqr(double a, double b) => Math.Pow(a - b, 2);
        }

        public static Point TurnClockwise(this Point p, int degrees)
        {
            var rad = degrees * Math.PI / 180;
            var x = p.X * Math.Cos(rad) - p.Y * Math.Sin(rad);
            var y = p.X * Math.Sin(rad) + p.Y * Math.Cos(rad);
            return new Point(Convert.ToInt32(x), Convert.ToInt32(y));
        }
        public static Point TurnCounterClockwise(this Point p, int degrees) => p.TurnClockwise(-degrees);

        /// <summary>
        ///     Exact rotation by quarter turns around the origin, clockwise as seen with y pointing down
        ///     (same direction as <see cref="TurnClockwise"/>). Negative values turn counter-clockwise.
        /// </summary>
        public static Point TurnQuarterClockwise(this Point p, int quarterTurns = 1)
            => quarterTurns.Modulo(4) switch
            {
                0 => p,
                1 => new Point(-p.Y, p.X),
                2 => new Point(-p.X, -p.Y),
                _ => new Point(p.Y, -p.X),
            };

        /// <summary>Mirrors left-right across the y axis.</summary>
        public static Point FlipX(this Point p) => new(-p.X, p.Y);

        public static (Point whole, Size rem) DivMod(this Point p, int x, int y)
        {
            var rem = new Size(p.X.Modulo(x), p.Y.Modulo(y));
            return (p - rem, rem);
        }

        /// <summary>
        /// Cross product of two vectors (Point treated as vector)
        /// </summary>
        public static long Cross(this Point a, Point b)
            => (long)a.X * b.Y - (long)a.Y * b.X;
    }
}
