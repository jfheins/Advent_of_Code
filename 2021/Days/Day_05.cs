using System.Drawing;
using Core;

namespace AoC_2021.Days;

public sealed class Day_05 : BaseDay
{
    private readonly ILookup<bool, Line> _lines;
    private readonly byte[] _grid = new byte[1000 * 1000];

    public Day_05()
    {
        _lines = File.ReadAllLines(InputFilePath)
            .Select(Line.FromString).ToLookup(l => l.IsStraight);
    }

    public override async ValueTask<string> Solve_1()
    {
        foreach (var line in _lines[true])
            foreach (var p in line.AllPoints)
                _grid[p.X + p.Y * 1000]++;

        return _grid.Count(x => x > 1).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        foreach (var line in _lines[false])
            foreach (var p in line.AllPoints)
                _grid[p.X + p.Y * 1000]++;

        return _grid.Count(x => x > 1).ToString();
    }

    public sealed record Line
    {
        public Point A { get; }
        public Point B { get; }
        public IReadOnlyList<Point> AllPoints { get; }

        public bool IsStraight => A.X == B.X || A.Y == B.Y;

        public Line(int ax, int ay, int bx, int by)
        {
            A = new Point(ax, ay);
            B = new Point(bx, by);

            AllPoints = CalcPoints().ToList();
        }

        private IEnumerable<Point> CalcPoints()
        {
            var dx = Math.Sign(B.X - A.X);
            var dy = Math.Sign(B.Y - A.Y);
            var steps = B.Minus(A).MaxAbs();

            yield return A;
            for (var i = 1; i <= steps; i++)
            {
                yield return A + new Size(dx * i, dy * i);
            }
        }

        internal static Line FromString(string line)
        {
            // 767,159 -> 180,159
            var parts = line.ParseNNInts(4);
            return new Line(parts[0], parts[1], parts[2], parts[3]);
        }
    }
}
