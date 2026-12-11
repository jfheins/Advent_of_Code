using System.Diagnostics;

namespace AoC_2026.Days;

public sealed class Day_11 : BaseDay
{
    private readonly string[] _input;

    public Day_11()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        long accumulator = 2026;

        foreach (var cmd in _input)
        {
            accumulator = cmd.Split(" if ") switch {
                [var instruction, var condition] when Test(condition, accumulator) => Eval(instruction, accumulator),
                [var instruction] => Eval(instruction, accumulator),
                _ => accumulator
            };
        }

        return accumulator.ToString();
    }

    public override ValueTask<string> Solve_2()
    {
        HashSet<long> candidates = [2026];

        for (var i = _input.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(i + " _ " + candidates.Count);
            var predecessors = new HashSet<long>();

            if (_input[i].Split(" if ") is [var instruction1, var condition])
            {
                foreach (var after in candidates)
                {
                    if (!Test(condition, after)) // condition did not hit, pred = after
                        predecessors.Add(after);

                    var before = InverseEval(instruction1, after);
                    if (Test(condition, before)) // condition hit, pred = before
                        predecessors.Add(before);
                }
            }
            else if (_input[i].Split(" if ") is [var instruction2])
            {
                foreach (var after in candidates)
                {
                    predecessors.Add(InverseEval(instruction2, after));
                }
            }

            candidates = predecessors;
        }

        return ValueTask.FromResult(candidates.Count.ToString());
    }

    private static bool Test(string condition, long accumulator)
    {
        var p = condition.Split(' ');
        Debug.Assert(p.Length == 3);
        Debug.Assert(p[0] == "acc");
        return p[1] switch {
            ">" => accumulator > long.Parse(p[2]),
            "<" => accumulator < long.Parse(p[2]),
            _ => throw new NotImplementedException()
        };
    }

    private static long Eval(string instruction, long accumulator)
    {
        var p = instruction.Split(' ').AsSpan();
        Debug.Assert(p.Length == 5); // one literal, one op and acc, both orders possible
        Debug.Assert(p[0] == "acc" && p[1] == "=");
        Debug.Assert(p[2] == "acc" || p[4] == "acc");
        return p[2..] switch {
            ["acc", "+", var literal] => accumulator + long.Parse(literal),
            [var literal, "+", "acc"] => long.Parse(literal) + accumulator,
            ["acc", "-", var literal] => accumulator - long.Parse(literal),
            [var literal, "-", "acc"] => long.Parse(literal) - accumulator,
            _ => throw new NotImplementedException()
        };
    }

    private static long InverseEval(string instruction, long after)
    {
        var p = instruction.Split(' ').AsSpan();

        return p[2..] switch {
            ["acc", "+", var literal] => after - long.Parse(literal),
            [var literal, "+", "acc"] => after - long.Parse(literal),
            ["acc", "-", var literal] => after + long.Parse(literal),
            [var literal, "-", "acc"] => long.Parse(literal) - after,
            _ => throw new NotImplementedException()
        };
    }
}