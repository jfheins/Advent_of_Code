using Core;
using Core.Combinatorics;

namespace AoC_2020.Days;

public sealed class Day_09 : BaseDay
{
    private readonly long[] _input;
    private long _xmasNumber;

    public Day_09()
    {
        _input = File.ReadAllLines(InputFilePath).Select(long.Parse).ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        var window = new HashSet<long>(_input.Take(25));
        for (var i = 25; i < _input.Length; i++)
        {
            var isSum = new TupleCombinations2<long>(window.ToList()).Any(x => x.Sum() == _input[i]);
            if (!isSum)
            {
                _xmasNumber = _input[i];
                return _xmasNumber.ToString();
            }
            _ = window.Remove(_input[i - 25]);
            _ = window.Add(_input[i]);
        }
        return "?";
    }

    public override async ValueTask<string> Solve_2()
    {
        for (var lower = 0; lower < _input.Length; lower++)
        {
            for (var len = 1; len < 100; len++)
            {
                var sum = _input.Skip(lower).Take(len).Sum();
                if (sum == _xmasNumber)
                {
                    var (min, max) = _input.Skip(lower).Take(len).MinMax()!.Value;
                    return (min + max).ToString();
                }
            }
        }

        return "?";
    }
}
