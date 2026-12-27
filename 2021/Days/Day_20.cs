using System.Drawing;
using Core;

namespace AoC_2021.Days;

public sealed class Day_20 : BaseDay
{
    private readonly string _algo;
    private readonly FiniteGrid2D<char> _img;

    public Day_20()
    {
        var input = File.ReadAllLines(InputFilePath);
        _algo = input[0];
        _img = Grid2D.FromArray(input, 2.., ..);
    }

    public override async ValueTask<string> Solve_1()
    {
        var grid = _img;
        var infChar = '.';
        var infCharToggle = _algo[0] == '#';
        for (var i = 0; i < 2; i++)
        {
            grid = Enhance(grid, infChar);
            if (infCharToggle)
                infChar = infChar == '.' ? '#' : '.';
        }

        return grid.Count(cell => cell.value == '#').ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var grid = _img;
        var infChar = '.';
        var infCharToggle = _algo[0] == '#';
        for (var i = 0; i < 50; i++)
        {
            grid = Enhance(grid, infChar);
            if (infCharToggle)
                infChar = infChar == '.' ? '#' : '.';
        }

        return grid.Count(cell => cell.value == '#').ToString();
    }

    private FiniteGrid2D<char> Enhance(FiniteGrid2D<char> grid, char infChar)
    {
        var inflated = grid.Bounds.InflatedCopy(1, 1);
        return new FiniteGrid2D<char>(inflated, Step);

        char Step(Point p)
        {
            var area = grid.GetPointWith8Neighbors(p, infChar);
            return _algo[AreaToIndex(area)];
        }
    }

    private static int AreaToIndex(IEnumerable<char> pixels)
    {
        var idx = 0;
        foreach (var chr in pixels)
        {
            idx = idx << 1 | (chr == '#' ? 1 : 0);
        }
        return idx;
    }
}
