using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_20 : BaseDay
{
    private readonly FiniteGrid2D<char> _maze;
    private readonly Dictionary<Point, Point> _portals = new();
    private readonly Rectangle _innerRegion;
    private readonly Point _entrance;
    private readonly Point _exit;

    public Day_20()
    {
        _maze = Grid2D.FromFile(InputFilePath);
        _innerRegion = _maze.Bounds.InflatedCopy(-3, -3);

        var labels = ReadLabels().ToLookup(x => x.name, x => x.pos);
        _entrance = labels["AA"].Single();
        _exit = labels["ZZ"].Single();

        foreach (var label in labels.Where(l => l.Key is not ("AA" or "ZZ")))
        {
            var (a, b) = label.ToTuple2();
            _portals.Add(a, b);
            _portals.Add(b, a);
        }
    }

    public override async ValueTask<string> Solve_1()
    {
        var search = new BreadthFirstSearch<Point>(null, Expander) { PerformParallelSearch = false };
        return search.FindFirst(_entrance, p => p == _exit)!.Length.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var search = new BreadthFirstSearch<(Point, int)>(null, RecursiveExpander) { PerformParallelSearch = false };
        return search.FindFirst((_entrance, 0), node => node == (_exit, 0))!.Length.ToString();
    }

    private IEnumerable<Point> Expander(Point position)
    {
        foreach (var neighbor in OpenNeighbors(position))
            yield return neighbor;

        if (_portals.TryGetValue(position, out var destination))
            yield return destination;
    }

    private IEnumerable<(Point, int)> RecursiveExpander((Point position, int level) node)
    {
        var (position, level) = node;
        foreach (var neighbor in OpenNeighbors(position))
            yield return (neighbor, level);

        if (_portals.TryGetValue(position, out var destination))
        {
            if (_innerRegion.Contains(position))
                yield return (destination, level + 1);
            else if (level > 0)
                yield return (destination, level - 1);
        }
    }

    private IEnumerable<Point> OpenNeighbors(Point position)
        => _maze.Get4NeighborsOf(position).Where(n => _maze.GetValueOrDefault(n, ' ') == '.');

    private IEnumerable<(Point pos, string name)> ReadLabels()
    {
        foreach (var (pos, _) in _maze.Where(t => t.value == '.'))
        {
            foreach (var dir in Directions.All4)
            {
                var near = _maze.GetValueOrDefault(pos.MoveTo(dir), ' ');
                if (!char.IsUpper(near))
                    continue;

                // Labels are always read from left to right or top to bottom
                var far = _maze[pos.MoveTo(dir, 2)];
                yield return (pos, Directions.Reading.Contains(dir) ? $"{near}{far}" : $"{far}{near}");
            }
        }
    }
}
