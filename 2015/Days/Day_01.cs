using Core;

namespace AoC_2015.Days;

public sealed class Day_01 : BaseDay
{
    private readonly int[] _steps;

    public Day_01()
    {
        _steps = File.ReadAllText(InputFilePath).Trim().Select(c => c == '(' ? 1 : -1).ToArray();
    }

    public override async ValueTask<string> Solve_1() => _steps.Sum().ToString();

    public override async ValueTask<string> Solve_2()
    {
        var firstBasementIndex = _steps.CumulativeSum().IndexWhere(floor => floor == -1).First();
        return (firstBasementIndex + 1).ToString();
    }
}
