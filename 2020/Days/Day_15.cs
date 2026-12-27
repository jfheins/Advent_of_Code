using Core;

namespace AoC_2020.Days;

public sealed class Day_15 : BaseDay
{
    private readonly int[] _numbers;

    public Day_15()
    {
        _numbers = File.ReadAllText(InputFilePath).ParseInts();
    }

    public override async ValueTask<string> Solve_1()
    {
        var spoken = _numbers.ToList();

        for (var i = _numbers.Length; i < 2020; i++)
        {
            var mostrecent = spoken[i - 1];
            var idx = spoken.IndexWhere(x => x == mostrecent).ToList();
            var wasBefore = idx.Count > 1;
            if (wasBefore)
            {
                spoken.Add(idx[^1] - idx[^2]);
            }
            else
                spoken.Add(0);
        }
        return spoken.Last().ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var mapNumToTurn = new int[30_000_000];

        for (var i = 0; i < _numbers.Length - 1; i++)
        {
            mapNumToTurn[_numbers[i]] = i + 1;
        }
        var prevNum = _numbers[^1];

        for (var i = _numbers.Length; i < 30_000_000; i++)
        {
            var newNumber = mapNumToTurn[prevNum];
            if (newNumber > 0)
                newNumber = i - newNumber;

            mapNumToTurn[prevNum] = i;
            prevNum = newNumber;
        }
        return prevNum.ToString();
    }
}
