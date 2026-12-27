using System.Diagnostics;
using Core;
using Core.Combinatorics;

namespace AoC_2019.Days;

public sealed class Day_07 : BaseDay
{
    private readonly int[] _program;

    public Day_07()
    {
        _program = File.ReadAllText(InputFilePath).ParseInts();
    }

    public override async ValueTask<string> Solve_1()
    {
        return new Permutations<int>([0, 1, 2, 3, 4]).Max(TryPhaseSetting).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return new Permutations<int>([5, 6, 7, 8, 9]).Max(TryPhaseSettingFeedback).ToString();
    }

    private int TryPhaseSetting(IList<int> phases)
    {
        Debug.Assert(phases.Count == 5);
        return phases.Aggregate(0, (signal, phase) => new IntCodeComputer(_program, phase).RunWith(signal)!.Value);
    }

    private int TryPhaseSettingFeedback(IList<int> phases)
    {
        Debug.Assert(phases.Count == 5);
        var output = 0;
        var computers = phases.Select(p => new IntCodeComputer(_program, p)).ToList();

        while (true)
        {
            foreach (var computer in computers)
            {
                if (computer.RunWith(output) is not { } newOutput)
                    return output;

                output = newOutput;
            }
        }
    }
}
