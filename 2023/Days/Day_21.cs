using System.Drawing;
using Core;

namespace AoC_2023.Days;

public sealed class Day_21 : BaseDay
{
    private readonly FiniteGrid2D<char> _grid;

    public Day_21()
    {
        _grid = Grid2D.FromFile(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var start = _grid.FindFirst('S');
        var places = new HashSet<Point> { start };
        for (var i = 0; i < 64; i++)
            places = places.SelectMany(_grid.Get4NeighborsOf).Where(p => _grid[p] != '#').ToHashSet();
        return places.Count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var start = _grid.FindFirst('S');

        const int goalIter = 26501365;
        var gridSize = _grid.Width;
        var places = new HashSet<Point> { start };
        var points = new List<Point>();
        for (var i = 1; i <= goalIter; i++)
        {
            places = places.SelectMany(p => p.MoveLURD()).ToHashSet();
            places.RemoveWhere(p => _grid[_grid.Wrap(p)] == '#');

            if (i > gridSize && (goalIter - i) % gridSize == 0)
            {
                points.Add(new(i, places.Count));
                if (points.Count == 3)
                {
                    break;
                }
            }
        }
        if (points.Count < 3)
            return places.Count.ToString();

        // Find the parabola
        var matrix = new long[3, 3];
        SetRow(points[0], 0);
        SetRow(points[1], 1);
        SetRow(points[2], 2);
        var y = points.SelectArray(p => (long)p.Y);
        var solution = LinearSystem.Solve(matrix, y);
        var polynom = solution.Numerators;

        var result = (polynom[0] * goalIter * goalIter)
                     + (polynom[1] * goalIter)
                     + polynom[2];

        return (result / solution.Denominator).ToString();

        void SetRow(Point p, int r)
        {
            matrix[r, 0] = (long)p.X * p.X;
            matrix[r, 1] = p.X;
            matrix[r, 2] = 1;
        }
    }
}
