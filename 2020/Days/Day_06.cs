using Core;

namespace AoC_2020.Days;

public sealed class Day_06 : BaseDay
{
    private readonly IReadOnlyList<ArraySegment<string>> _input;

    public Day_06()
    {
        _input = File.ReadAllLines(InputFilePath).SplitBy("");
    }

    public override async ValueTask<string> Solve_1()
    {
        return _input.Select(block => string.Concat(block.AsEnumerable()).Distinct().Count()).Sum().ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _input.Select(block => block.Aggregate((set, elem) => string.Concat(set.Intersect(elem))).Length).Sum().ToString();
    }
}
