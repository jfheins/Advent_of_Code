using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_24 : BaseDay
{
    private static readonly Point Center = new(2, 2);
    private readonly FiniteGrid2D<char> _input;

    public Day_24()
    {
        _input = Grid2D.FromFile(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var map = _input;
        var seenRatings = new HashSet<long>();
        while (seenRatings.Add(CalcBiodiversity(map)))
        {
            var current = map;
            map = new FiniteGrid2D<char>(current.Size, p => Step(current, p));
        }

        return CalcBiodiversity(map).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var maps = new Dictionary<int, FiniteGrid2D<char>> { { 0, _input } };
        for (var i = 0; i < 200; i++)
            maps = StepAllMaps(maps);

        return maps.Values.Sum(map => map.Count(t => t.value == '#')).ToString();
    }

    private static char Step(FiniteGrid2D<char> map, Point p)
    {
        var neighborCount = map.Get4NeighborsOf(p).Count(n => map[n] == '#');
        return StepChar(map[p], neighborCount);
    }

    private Dictionary<int, FiniteGrid2D<char>> StepAllMaps(Dictionary<int, FiniteGrid2D<char>> maps)
    {
        var (min, max) = maps.Keys.MinMax()!.Value;
        maps[min - 1] = new FiniteGrid2D<char>(_input.Width, _input.Height, '.');
        maps[max + 1] = new FiniteGrid2D<char>(_input.Width, _input.Height, '.');

        return maps.ToDictionary(kvp => kvp.Key, kvp => StepRecursive(maps, kvp.Key));
    }

    private static FiniteGrid2D<char> StepRecursive(Dictionary<int, FiniteGrid2D<char>> maps, int level)
    {
        var map = maps[level];
        return new FiniteGrid2D<char>(map.Size, p => p == Center ? '?' : StepChar(map[p], CountNeighbors(p)));

        int CountNeighbors(Point pos) => GetRecursiveNeighbors(map.Bounds, level, pos)
            .Count(t => maps.TryGetValue(t.level, out var neighbor) && neighbor[t.pos] == '#');
    }

    private static char StepChar(char c, int neighborCount)
    {
        if (c == '#')
            return neighborCount == 1 ? '#' : '.';
        return neighborCount is 1 or 2 ? '#' : '.';
    }

    private static long CalcBiodiversity(FiniteGrid2D<char> map)
        => map.Where(t => t.value == '#').Sum(t => 1L << (t.pos.X + t.pos.Y * map.Width));

    private static IEnumerable<(int level, Point pos)> GetRecursiveNeighbors(Rectangle bounds, int level, Point pos)
    {
        foreach (var dir in Directions.All4)
        {
            var candidate = pos.MoveTo(dir);
            if (candidate == Center)
            {
                foreach (var p in GetEdge(bounds, dir.Opposite()))
                    yield return (level + 1, p);
            }
            else if (!bounds.Contains(candidate))
                yield return (level - 1, Center.MoveTo(dir));
            else
                yield return (level, candidate);
        }
    }

    private static IEnumerable<Point> GetEdge(Rectangle bounds, Direction direction) => direction switch
    {
        Direction.Left => Enumerable.Range(0, bounds.Height).Select(y => new Point(0, y)),
        Direction.Up => Enumerable.Range(0, bounds.Width).Select(x => new Point(x, 0)),
        Direction.Right => Enumerable.Range(0, bounds.Height).Select(y => new Point(bounds.Width - 1, y)),
        Direction.Down => Enumerable.Range(0, bounds.Width).Select(x => new Point(x, bounds.Height - 1)),
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
    };
}
