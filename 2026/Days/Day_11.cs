using System.Diagnostics;
using Core;
using JetBrains.Annotations;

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
                [var instruction, var condition] when Test(condition) => Eval(instruction),
                [var instruction] => Eval(instruction),
                _ => accumulator
            };
        }

        return accumulator.ToString();


        bool Test(string condition)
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

        long Eval(string instruction)
        {
            var p = instruction.Split(' ');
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
    }

    public override async ValueTask<string> Solve_2()
    {
        return "-";
    }
}