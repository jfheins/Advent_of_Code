using Core;

namespace AoC_2026.Days;

public sealed class Day_01 : BaseDay
{
    private readonly int[] _input;

    public Day_01()
    {
        _input = File.ReadAllLines(InputFilePath).Select(int.Parse).ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        var count = _input.CountBy(it => it).OrderByDescending(it => it.Value);
        return count.Take(3).Select(it => it.Key).Product().ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var count = _input.CountBy(it => it).OrderBy(it => it.Value);
        return count.Take(3).Select(it => it.Key).Product().ToString();
    }
}
