using Core;

namespace AoC_2020.Days;

public sealed class Day_13 : BaseDay
{
    private readonly string[] _input;
    private readonly int[] _ids;

    public Day_13()
    {
        _input = File.ReadAllLines(InputFilePath);
        _ids = _input[1].ParseInts();
    }

    public override async ValueTask<string> Solve_1()
    {
        var time = int.Parse(_input[0]);

        for (var i = time; i < int.MaxValue; i++)
        {
            if (_ids.Any(id => i % id == 0))
            {
                return (_ids.First(id => i % id == 0) * (i - time)).ToString();
            }
        }

        return "_";
    }

    public override async ValueTask<string> Solve_2()
    {
        var busses = _input[1].Split(",")
            .Select((busid, idx) => (idx, busid))
            .Where(t => t.busid != "x")
            .Select(t => (t.idx, busid: long.Parse(t.busid)))
            .ToList();

        var moduli = busses.Select(x => x.busid).ToArray();
        var remainders = busses.Select(x => x.busid - x.idx).ToArray();

        var bestTime = ChineseRemainderTheorem.Solve(moduli, remainders);

        return bestTime.ToString();
    }
}
