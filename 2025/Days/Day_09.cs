using System.Drawing;
using Core;
using Core.Combinatorics;

namespace AoC_2025.Days;

public sealed class Day_09 : BaseDay
{
    private readonly Point[] _input;

    public Day_09()
    {
        _input = File.ReadAllLines(InputFilePath).SelectArray(l => l.ParseInts().ToPoint());
    }

    public override async ValueTask<string> Solve_1()
    {
        var rects = new TupleCombinations2<Point>(_input).Select(RectArea);
        return rects.Max().ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        // Compress the grid: all tiles strictly between two neighboring red coordinates behave the same
        var xs = CompressAxis(_input.Select(p => p.X));
        var ys = CompressAxis(_input.Select(p => p.Y));
        var forbiddenTiles = CountForbiddenTiles(xs, ys);

        var xIndex = xs.Index().ToDictionary(it => it.Item, it => it.Index);
        var yIndex = ys.Index().ToDictionary(it => it.Item, it => it.Index);

        var maxArea = 0L;
        foreach (var (a, b) in new TupleCombinations2<Point>(_input))
        {
            var area = RectArea(a, b);
            if (area > maxArea && IsAllowed(a, b))
                maxArea = area;
        }

        return maxArea.ToString();

        bool IsAllowed(Point a, Point b)
        {
            var (left, right) = (xIndex[Math.Min(a.X, b.X)], xIndex[Math.Max(a.X, b.X)] + 1);
            var (top, bottom) = (yIndex[Math.Min(a.Y, b.Y)], yIndex[Math.Max(a.Y, b.Y)] + 1);
            return forbiddenTiles[right, bottom] - forbiddenTiles[left, bottom]
                - forbiddenTiles[right, top] + forbiddenTiles[left, top] == 0;
        }
    }

    /// <summary>
    /// Every red coordinate, plus one representative for each non-empty gap between them
    /// </summary>
    private static int[] CompressAxis(IEnumerable<int> redCoordinates)
    {
        var red = redCoordinates.Distinct().Order().ToArray();
        var gaps = red.Zip(red.Skip(1)).Where(it => it.Second - it.First > 1).Select(it => it.First + 1);
        return red.Concat(gaps).Order().ToArray();
    }

    /// <summary>
    /// 2D prefix sum: [x, y] is the number of compressed tiles left of x and above y that are neither red nor green
    /// </summary>
    private int[,] CountForbiddenTiles(int[] xs, int[] ys)
    {
        var count = new int[xs.Length + 1, ys.Length + 1];
        Parallel.For(0, xs.Length, x =>
        {
            for (var y = 0; y < ys.Length; y++)
                count[x + 1, y + 1] = AlgebraHelpers.IsPointInPolygon(new Point(xs[x], ys[y]), _input) ? 0 : 1;
        });

        for (var x = 1; x <= xs.Length; x++)
            for (var y = 1; y <= ys.Length; y++)
                count[x, y] += count[x - 1, y] + count[x, y - 1] - count[x - 1, y - 1];

        return count;
    }

    private static long RectArea(Point p1, Point p2)
    {
        var width = Math.Abs(p1.X - p2.X) + 1;
        var height = Math.Abs(p1.Y - p2.Y) + 1;
        return width * (long)height;
    }
}
