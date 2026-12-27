using Core;

namespace AoC_2020.Days;

public sealed class Day_10 : BaseDay
{
    private readonly int[] _input;
    private List<int> _diffs = new();

    public Day_10()
    {
        _input = File.ReadAllLines(InputFilePath).Select(int.Parse).ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        var device = _input.Max() + 3;
        _diffs = _input
            .Append(device)
            .Append(0)
            .OrderBy(x => x)
            .Diff()
            .ToList();

        return (_diffs.Count(x => x == 1) * _diffs.Count(x => x == 3)).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _diffs
            .Runs()
            .Where(run => run.Element == 1)
            .Select(run => NumberOfCompositionsOfN(run.Count))
            .Select(x => (long)x)
            .Product()
            .ToString();
    }

    private int NumberOfCompositionsOfN(int n) => Tribonacci(n);

    private readonly List<int> _tribonacciCache = new() { 1, 1, 2 };

    private int Tribonacci(int x)
    {
        if (_tribonacciCache.Count <= x)
            _tribonacciCache.Add(Tribonacci(x - 1) + Tribonacci(x - 2) + Tribonacci(x - 3));

        return _tribonacciCache[x];
    }
}
