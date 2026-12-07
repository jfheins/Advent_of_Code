using System.Drawing;
using Core;

namespace AoC_2026.Days;

public sealed class Day_07 : BaseDay
{
    private readonly Dictionary<string, object> _locations;

    public Day_07()
    {
        var input = File.ReadAllLines(InputFilePath);
        _locations = input.Select(ParseLine).DistinctBy(kvp => kvp.Key).ToDictionary();
    }

    private KeyValuePair<string, object> ParseLine(string x)
    {
        var name = x.Split(" ", 2)[0];

        if (x.Contains("is at"))
            return new(name, new AbsoluteLocation(x.ParseInts().ToPoint()));
        if (x.Contains(" from "))
            return new(name, new RelativeLocation(x.ParseInts().ToSize(), x.Split(" from ")[1]));

        var parts = x.Split([" between ", " and "], 3, StringSplitOptions.TrimEntries);
        return new(name, new MidwayLocation(parts[1], parts[2]));
    }

    public override async ValueTask<string> Solve_1()
    {
        var absCache = new Dictionary<string, Point>();

        var shovel = Resolve("SHOVEL");

        return $"{shovel.X},{shovel.Y}";

        Point Resolve(string v)
        {
            return absCache.GetOrAdd(v, val => _locations[val] switch
            {
                AbsoluteLocation a => a.Pos,
                RelativeLocation r => Resolve(r.Reference) + r.Delta,
                MidwayLocation m => Midway(Resolve(m.A), Resolve(m.B)),
                _ => throw new Exception("Unknown location " + val)
            });
        }
    }

    private static Point Midway(Point a, Point b) => new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2);

    public override async ValueTask<string> Solve_2()
    {
        return "-";
    }

    private record AbsoluteLocation(Point Pos);
    private record RelativeLocation(Size Delta, string Reference);
    private record MidwayLocation(string A, string B);
}
