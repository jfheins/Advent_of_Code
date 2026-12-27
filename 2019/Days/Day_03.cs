using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_03 : BaseDay
{
    private readonly List<Dictionary<Point, int>> _wires;
    private readonly HashSet<Point> _crossings;

    public Day_03()
    {
        _wires = File.ReadAllLines(InputFilePath).Select(WireToPoints).ToList();
        _crossings = _wires[0].Keys.Intersect(_wires[1].Keys).ToHashSet();
    }

    public override async ValueTask<string> Solve_1()
    {
        return _crossings.Min(p => p.Manhattan()).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _crossings.Min(p => _wires[0][p] + _wires[1][p]).ToString();
    }

    /// <summary>Maps every point on the wire to the number of steps needed to get there first.</summary>
    private static Dictionary<Point, int> WireToPoints(string text)
    {
        var current = Point.Empty;
        var steps = 0;
        var points = new Dictionary<Point, int>();

        foreach (var segment in text.Split(","))
        {
            var dir = ParseDirection(segment[0]);
            var count = int.Parse(segment[1..]);
            for (var i = 0; i < count; i++)
            {
                current = current.MoveTo(dir);
                steps++;
                points.TryAdd(current, steps);
            }
        }

        return points;
    }

    private static Direction ParseDirection(char c) => c switch
    {
        'L' => Direction.Left,
        'U' => Direction.Up,
        'R' => Direction.Right,
        'D' => Direction.Down,
        _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
    };
}
