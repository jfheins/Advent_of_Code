using Core;

namespace AoC_2024.Days;

public sealed partial class Day_01 : BaseDay
{
    [ColumnList]
    private readonly record struct LocationPair(int Left, int Right);

    private readonly LocationPairColumnList _input;

    public Day_01()
    {
        _input = new LocationPairColumnList(File.ReadLines(InputFilePath)
            .Select(line => line.ParseInts(2))
            .Select(ids => new LocationPair(ids[0], ids[1])));
    }

    public override async ValueTask<string> Solve_1()
    {
        var left = _input.Lefts.Order();
        var right = _input.Rights.Order();
        return left.Zip(right).Sum(it => Math.Abs(it.First - it.Second)).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var rightFrequencies = _input.Rights.CountBy(x => x).ToDictionary();
        return _input.Lefts.Sum(x => x * rightFrequencies.GetValueOrDefault(x)).ToString();
    }
}
