using Core;

namespace AoC_2026.Days;

public sealed class Day_02 : BaseDay
{
    private readonly string _input;

    public Day_02()
    {
        _input = File.ReadAllText(InputFilePath).Trim();
    }

    public override async ValueTask<string> Solve_1()
    {
        var land = "roygbvroygbv".AsSpan();
        var pos = 0;
        foreach (var x in _input)
        {
            var next = land[(pos % 6)..];
            var jump = next.IndexOf(x, 1);
            pos += jump;
        }
        return pos.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var c = _input.CountBy(x => x).ToDictionary();
        var program = string.Concat("rvbgyo".Select(it => new string(it, c.GetValueOrDefault(it))));

        var land = "roygbvroygbv".AsSpan();
        var pos = 0;
        foreach (var x in program)
        {
            var next = land[(pos % 6)..];
            var jump = next.IndexOf(x, 1);
            pos += jump;
        }
        return pos.ToString();
    }
}
