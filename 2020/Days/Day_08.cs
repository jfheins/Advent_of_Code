using Core;

namespace AoC_2020.Days;

public sealed class Day_08 : BaseDay
{
    private readonly string[] _input;

    public Day_08()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    private static (TerminationReason reason, int acc) RunCpu(string[] program)
    {
        var seenIdx = new HashSet<int>();
        var current = 0;
        var acc = 0;

        while (seenIdx.Add(current) && current < program.Length)
        {
            var op = program[current];

            if (op.StartsWith("acc"))
            {
                acc += op.ParseInts(1)[0];
            }
            else if (op.StartsWith("jmp"))
            {
                current += op.ParseInts(1)[0];
                continue;
            }
            current++;
        }
        var reason = current >= program.Length ? TerminationReason.ReadOverflow : TerminationReason.LoopDetected;
        return (reason, acc);
    }

    public override async ValueTask<string> Solve_1()
    {
        var (_, acc) = RunCpu(_input);
        return acc.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        for (var i = 0; i < _input.Length; i++)
        {
            var program = _input.ToArray();
            var op1 = _input[i];
            if (op1.StartsWith("acc"))
            {
                continue;
            }
            if (op1.StartsWith("jmp"))
            {
                program[i] = program[i].Replace("jmp", "nop");
            }
            if (op1.StartsWith("nop"))
            {
                program[i] = program[i].Replace("nop", "jmp");
            }

            var (reason, acc) = RunCpu(program);
            if (reason == TerminationReason.ReadOverflow)
                return acc.ToString();
        }

        return "(?)";
    }

    private enum TerminationReason { LoopDetected, ReadOverflow }
}
