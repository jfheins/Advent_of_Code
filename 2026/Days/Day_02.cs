using Core;

namespace AoC_2026.Days;

public sealed class Day_02 : BaseDay
{
    private readonly string _input;
    private static readonly string _waypoints = "roygbvroygbv";

    public Day_02()
    {
        _input = File.ReadAllText(InputFilePath).Trim();
    }

    public override async ValueTask<string> Solve_1()
    {
        return _input.Aggregate(0, (pos, i) => pos + DistanceToNext(pos, i)).ToString();
    }

    private static int DistanceToNext(int position, char next)
    {
        var searchWindow = _waypoints.AsSpan()[(position % 6)..];
        return searchWindow.IndexOf(next, 1);
    }

    public override async ValueTask<string> Solve_2()
    {
        var c = _input.CountBy(x => x).ToDictionary();
        var program = string.Concat("rvbgyo".Select(it => new string(it, c.GetValueOrDefault(it))));

        return program.Aggregate(0, (pos, i) => pos + DistanceToNext(pos, i)).ToString();
    }
}
