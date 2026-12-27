using Core;

namespace AoC_2020.Days;

public sealed class Day_17 : BaseDay
{
    private readonly (int x, int y, char value)[] _points;

    public Day_17()
    {
        var input = File.ReadAllLines(InputFilePath);
        _points = input.WithXY().Where(x => x.value == '#').ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        var grid = new HashSet<Point3>(_points.Select(p => new Point3(p.x, p.y, 0)));

        for (var i = 0; i < 6; i++)
            grid = Iterate(grid);

        return grid.Count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var grid = new HashSet<Point4>(_points.Select(p => new Point4(p.x, p.y, 0, 0)));

        for (var i = 0; i < 6; i++)
            grid = Iterate(grid);

        return grid.Count.ToString();
    }

    private static HashSet<T> Iterate<T>(HashSet<T> state) where T : ICanEnumerateNeighbors<T>
    {
        var relevantPoints = new HashSet<T>(state);
        foreach (var point in state)
            relevantPoints.UnionWith(point.GetNeighborsDiag());

        return new HashSet<T>(relevantPoints.AsParallel().Where(p => Life(p, state)));
    }

    private static bool Life<T>(T point, HashSet<T> grid) where T : ICanEnumerateNeighbors<T>
    {
        var activeNeighbors = point.GetNeighborsDiag().Count(grid.Contains);
        return grid.Contains(point) ? activeNeighbors is 2 or 3 : activeNeighbors == 3;
    }
}
