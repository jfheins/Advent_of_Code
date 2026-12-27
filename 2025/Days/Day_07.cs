using System.Drawing;
using Core;

namespace AoC_2025.Days;

public sealed class Day_07 : BaseDay
{
    private readonly string[] _input;

    public Day_07()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var totalSplits = 0;
        var grid = new FiniteGrid2D<char>(_input);
        var s = grid.FindFirst('S');
        var beams = new List<Point> { s.MoveTo(Direction.Down) };

        while (beams.Count > 0)
        {
            foreach (var p in beams) grid[p] = '|';

            var newBeams = new HashSet<Point>(beams.Capacity);

            var next = beams.Select(it => it.MoveTo(Direction.Down))
                .SelectList(p => (pos: p, value: grid.GetValueOrDefault(p, 'x')));

            foreach (var (pos, _) in next.Where(it => it.value == '.'))
                newBeams.Add(pos);

            foreach (var (pos, _) in next.Where(it => it.value == '^'))
            {
                newBeams.Add(pos.MoveBy(1, 0));
                newBeams.Add(pos.MoveBy(-1, 0));
                totalSplits++;
            }

            beams = newBeams.ToList();
        }

        return totalSplits.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var totalSplits = 0L;
        var grid = new FiniteGrid2D<char>(_input);
        var s = grid.FindFirst('S');
        var beams = new List<(Point pos, long timelines)> { (s.MoveTo(Direction.Down), 1) };

        while (beams.Count > 0)
        {
            foreach (var beam in beams) grid[beam.pos] = '|';

            var newBeams = new Dictionary<Point, long>();
            foreach (var (pos, timelines) in beams)
            {
                var next = grid.GetValueOrDefault(pos.MoveTo(Direction.Down), 'x');
                if (next == '.')
                {
                    newBeams.AddOrModify(pos.MoveTo(Direction.Down), 0, count => count + timelines);
                }

                if (next == '^')
                {
                    var left = pos.MoveBy(-1, 1);
                    newBeams.AddOrModify(left, 0, count => count + timelines);
                    var right = pos.MoveBy(1, 1);
                    newBeams.AddOrModify(right, 0, count => count + timelines);
                }

                if (next == 'x') // bottom
                {
                    totalSplits += timelines;
                }
            }

            // Console.WriteLine(grid.ToString());
            // Console.WriteLine($"Beams: {newBeams.Count}, timelines: {newBeams.Values.Sum()}");
            beams = newBeams.Select(kvp => (kvp.Key, kvp.Value)).ToList();
        }

        return totalSplits.ToString(); // 13181222377
    }
}
