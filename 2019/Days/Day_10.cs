using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_10 : BaseDay
{
    private readonly List<Point> _asteroids;
    private Point _laserLocation;

    public Day_10()
    {
        _asteroids = File.ReadAllLines(InputFilePath)
            .SelectMany((line, y) => line.IndexWhere(chr => chr == '#').Select(x => new Point(x, y)))
            .ToList();
    }

    public override async ValueTask<string> Solve_1()
    {
        var visibleAsteroids = _asteroids.ToDictionary(location => location, CountVisible);
        var best = visibleAsteroids.MaxBy(x => x.Value);
        _laserLocation = best.Key;
        return best.Value.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var targets = _asteroids
            .ExceptFor(_laserLocation)
            .Select(o => ToPolar(_laserLocation, o))
            .ToLookup(x => x.angle)
            .SelectMany(group => group
                .OrderBy(x => x.distance)
                .Select((x, idx) => (target: x.other, round: idx, x.angle)))
            .OrderBy(x => x.round)
            .ThenBy(x => x.angle);

        var target = targets.ElementAt(199).target;
        return (target.X * 100 + target.Y).ToString();
    }

    private int CountVisible(Point location)
        => _asteroids.ExceptFor(location).Select(o => ToPolar(location, o).angle).Distinct().Count();

    /// <summary>The angle starts at 0 for straight up and increases clockwise.</summary>
    private static (Point other, double distance, double angle) ToPolar(Point a, Point b)
    {
        var dx = b.X - a.X;
        var dy = b.Y - a.Y;
        var angle = Math.PI / 2 - Math.Atan2(-dy, dx);
        angle = (angle + 2 * Math.PI) % (2 * Math.PI);
        return (b, dx * dx + dy * dy, angle);
    }
}
