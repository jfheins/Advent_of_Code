using Core;
using Core.Combinatorics;

namespace AoC_2020.Days;

public sealed class Day_01 : BaseDay
{
    private readonly int[] _input;

    public Day_01()
    {
        _input = File.ReadAllLines(InputFilePath).Select(int.Parse).ToArray();
    }

    public override async ValueTask<string> Solve_1() => new TupleCombinations2<int>(_input)
        .Where(x => x.Sum() == 2020)
        .Select(x => x.Product())
        .First().ToString();

    public override async ValueTask<string> Solve_2() => new TupleCombinations3<int>(_input)
        .Where(x => x.Sum() == 2020)
        .Select(x => x.Product())
        .First().ToString();
}
