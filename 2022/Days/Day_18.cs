using System.Diagnostics;
using Core;
using Core.Combinatorics;

namespace AoC_2022.Days;

public sealed class Day_18 : BaseDay
{
    private readonly IReadOnlyList<int[]> _input;
    private int _rockSides;

    public Day_18()
    {
        _input = File.ReadAllLines(InputFilePath).SelectList(l => l.ParseInts(3));
    }

    public override async ValueTask<string> Solve_1()
    {
        _rockSides = _input.Count * 6;
        foreach (var (a, b) in new TupleCombinations2<int[]>(_input))
        {
            var dx = a[0] - b[0];
            var dy = a[1] - b[1];
            var dz = a[2] - b[2];
            if (dx * dx + dy * dy + dz * dz == 1)
            {
                _rockSides -= 2;
            }
        }

        return _rockSides.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var rockCubes = _input.SelectList(it => it.ToPoint3());

        var xrange = rockCubes.MinMax(c => c.X)!.Value;
        var yrange = rockCubes.MinMax(c => c.Y)!.Value;
        var zrange = rockCubes.MinMax(c => c.Z)!.Value;
        var xlen = xrange.max - xrange.min + 2;
        var ylen = yrange.max - yrange.min + 2;
        var zlen = zrange.max - zrange.min + 2;

        var cubes = new bool[xlen + xrange.min, ylen + yrange.min, zlen + zrange.min]; // true = rock or outside, false = unknown
        foreach (var c in rockCubes)
        {
            cubes[c.X, c.Y, c.Z] = true;
        }
        Debug.Assert(!cubes[xrange.min, yrange.min, zrange.min]);

        var bfs = new BreadthFirstSearch<Point3>(null, p =>
            {
                cubes[p.X, p.Y, p.Z] = true;
                return Get6N(p).Where(InRange).Where(n => !cubes[n.X, n.Y, n.Z]);
            })
            { PerformParallelSearch = false };
        _ = bfs.FindReachable(new Point3(0, 0, 0));

        var inner = new List<Point3>();
        for (var x = xrange.min; x <= xrange.max; x++)
            for (var y = yrange.min; y <= yrange.max; y++)
                for (var z = zrange.min; z <= zrange.max; z++)
                {
                    if (!cubes[x, y, z])
                        inner.Add(new Point3(x, y, z));
                }
        var innerFaces = inner.Count * 6;
        if (inner.Count >= 2)
            foreach (var (a, b) in new TupleCombinations2<Point3>(inner))
            {
                var dx = a.X - b.X;
                var dy = a.Y - b.Y;
                var dz = a.Z - b.Z;
                if (dx * dx + dy * dy + dz * dz == 1)
                {
                    innerFaces -= 2;
                }
            }

        return (_rockSides - innerFaces).ToString();

        bool InRange(Point3 p)
        {
            return p is { X: >= 0, Y: >= 0, Z: >= 0 }
                   && p.X <= xrange.max + 1 && p.Y <= yrange.max + 1 && p.Z <= zrange.max + 1;
        }
    }

    private IEnumerable<Point3> Get6N(Point3 p)
    {
        yield return p.TranslateBy(1, 0, 0);
        yield return p.TranslateBy(-1, 0, 0);
        yield return p.TranslateBy(0, 1, 0);
        yield return p.TranslateBy(0, -1, 0);
        yield return p.TranslateBy(0, 0, 1);
        yield return p.TranslateBy(0, 0, -1);
    }
}
