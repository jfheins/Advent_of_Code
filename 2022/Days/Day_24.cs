using System.Drawing;
using Core;

namespace AoC_2022.Days;

public sealed class Day_24 : BaseDay
{
    private readonly FiniteGrid2D<char> _map;
    private List<(Point pos, Direction d)> _blizzards;
    private int _steps;
    private readonly int _gridInnerWidth;
    private readonly int _gridInnerHeight;
    private readonly Point _startPoint;
    private readonly Point _goalPoint;

    public Day_24()
    {
        _map = Grid2D.FromFile(InputFilePath);
        _blizzards = _map.Where(it => "^v<>".Contains(it.value)).SelectList(x => (x.pos, x.value.Parse()));
        _gridInnerWidth = _map.Width - 2;
        _gridInnerHeight = _map.Height - 2;

        _startPoint = new Point(1, 0);
        var goalY = _map.GetRowIndices().Last();
        var goalX = _map.GetRow(goalY, ' ').IndexWhere(x => x == '.').First();
        _goalPoint = new Point(goalX, goalY);
    }

    public override async ValueTask<string> Solve_1()
    {
        var nodes = new HashSet<Point> { _startPoint };
        while (!nodes.Contains(_goalPoint))
        {
            StepBlizzards(ref _blizzards, _map);
            nodes = nodes.SelectMany(Expander).ToHashSet();
            _steps++;
        }

        return _steps.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var nodes = new HashSet<Point> { _goalPoint };
        while (!nodes.Contains(_startPoint))
        {
            StepBlizzards(ref _blizzards, _map);
            nodes = nodes.SelectMany(Expander).ToHashSet();
            _steps++;
        }
        nodes = new HashSet<Point> { _startPoint };
        while (!nodes.Contains(_goalPoint))
        {
            StepBlizzards(ref _blizzards, _map);
            nodes = nodes.SelectMany(Expander).ToHashSet();
            _steps++;
        }

        return _steps.ToString();
    }

    private IEnumerable<Point> Expander(Point arg)
    {
        var n = _map.Get4NeighborsOf(arg);
        foreach (var n2 in n)
        {
            if (_map.GetValueOrDefault(n2, '.') == '.')
            {
                yield return n2;
            }
        }
        if (_map.GetValueOrDefault(arg, '.') == '.')
            yield return arg; // Wait
    }

    private void StepBlizzards(ref List<(Point pos, Direction d)> blizzards, FiniteGrid2D<char> map)
    {
        foreach (var b in blizzards)
        {
            map.RemoveAt(b.pos);
        }

        blizzards = blizzards.SelectList(b =>
        {
            var pos = b.pos.MoveTo(b.d);
            if (map.GetValueOrDefault(pos, ' ') == '#')
            {
                pos = new Point(pos.X.OneBasedModulo(_gridInnerWidth),
                    pos.Y.OneBasedModulo(_gridInnerHeight));
            }
            return b with { pos = pos };
        });

        foreach (var (pos, _) in blizzards)
        {
            map[pos] = 'x';
        }
    }
}
