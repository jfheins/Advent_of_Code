using Core;

namespace AoC_2026.Days;

public sealed class Day_01 : BaseDay
{
    private readonly Dictionary<int, int> _counts;

    public Day_01()
    {
        _counts = File.ReadAllLines(InputFilePath)
            .Select(int.Parse)
            .CountBy(it => it)
            .ToDictionary();
    }

    public override async ValueTask<string> Solve_1()
    {
        return _counts
            .OrderByDescending(it => it.Value)
            .Take(3)
            .Select(it => it.Key)
            .Product()
            .ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _counts.OrderBy(it => it.Value).Take(3).Select(it => it.Key).Product().ToString();
    }
}
