using System.Drawing;
using Core;

namespace AoC_2026.Days;

public sealed class Day_03 : BaseDay
{
    private readonly Core.FiniteGrid2D<char> _input;

    public Day_03()
    {
        _input = Grid2D.FromFile(InputFilePath);
        _input.RemoveAll('.');
    }

    public override async ValueTask<string> Solve_1()
    {
        var rows = _input.AllRows('.').Where(it => it.cells.Count('#') > 1).Select(it => it.y).ToHashSet();
        var cols = _input.AllCols('.').Where(it => it.cells.Count('#') > 1).Select(it => it.x).ToHashSet();

        var squares = new List<Rectangle2D>();

        foreach (var p in _input.Keys.Where(p => rows.Contains(p.Y) && cols.Contains(p.X)))
        {
            // can this be a top left corner?
            var maxSize = _input.Width - p.X;
            for (var size = 2; size <= maxSize; size++)
            {
                var sq = new Rectangle2D(p, size, size);
                if (sq.Corners.All(it => _input.GetValueOrDefault(it, '.') == '#'))
                    squares.Add(sq);
            }
        }

        return squares.Count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var allPoints = _input.Keys.ToList();
        var squares = new List<Point[]>();

        foreach (var topPoint in _input.Keys)
        {
            foreach (var p2 in allPoints.Where(it => it.X > topPoint.X && it.Y >= topPoint.Y))
            {
                var oneSide = new Size(p2.Minus(topPoint));
                var secondSide = new Size(-oneSide.Height, oneSide.Width);
                var p3 = topPoint + secondSide; // the other adjacent corner

                if (_input.GetValueOrDefault(p3, '.') != '#') continue;
                var p4 = topPoint + oneSide + secondSide;
                if (_input.GetValueOrDefault(p4, '.') != '#') continue;
                squares.Add([topPoint, p2, p3, p4]);
            }
        }

        return squares.Count.ToString();
    }
}
