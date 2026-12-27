using System.Diagnostics;
using Core;

namespace AoC_2026.Days;

public sealed class Day_11 : BaseDay
{
    private const long PiItemNumber = 2026;

    private enum Op : byte { Add, SubtractFrom }

    private enum Condition : byte { None, GreaterThan, LessThan }

    private readonly record struct Instruction(Op Op, long X, Condition Condition, long Y)
    {
        public bool ConditionMatches(long acc) => Condition switch
        {
            Condition.None => true,
            Condition.GreaterThan => acc > Y,
            Condition.LessThan => acc < Y,
            _ => throw new UnreachableException()
        };

        public long Execute(long acc) => Op == Op.SubtractFrom ? X - acc : acc + X;

        public LongInterval Invert(LongInterval accRange) => Op == Op.SubtractFrom
            ? new LongInterval(X - accRange.End + 1, X - accRange.Start + 1)
            : new LongInterval(accRange.Start - X, accRange.End - X);

        public LongInterval? FilterByCondition(LongInterval accRange, bool match) => (Condition, match) switch
        {
            (Condition.GreaterThan, true) => LongInterval.Create(Math.Max(accRange.Start, Y + 1), accRange.End),
            (Condition.GreaterThan, false) => LongInterval.Create(accRange.Start, Math.Min(accRange.End, Y + 1)),
            (Condition.LessThan, true) => LongInterval.Create(accRange.Start, Math.Min(accRange.End, Y)),
            (Condition.LessThan, false) => LongInterval.Create(Math.Max(accRange.Start, Y), accRange.End),
            _ => throw new UnreachableException()
        };
    }

    private readonly Instruction[] _program;

    public Day_11()
    {
        _program = File.ReadAllLines(InputFilePath).SelectArray(ParseInstruction);
    }

    public override async ValueTask<string> Solve_1()
    {
        var acc = PiItemNumber;

        foreach (var instruction in _program)
        {
            if (instruction.ConditionMatches(acc))
                acc = instruction.Execute(acc);
        }

        return acc.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var accRanges = new List<LongInterval> { LongInterval.FromStartAndLength(PiItemNumber, 1) };
        var previousRanges = new List<LongInterval>();

        for (var i = _program.Length - 1; i >= 0; i--)
        {
            var instruction = _program[i];
            previousRanges.Clear();
            previousRanges.EnsureCapacity(accRanges.Count);

            if (instruction.Condition == Condition.None)
            {
                if (instruction.Op == Op.SubtractFrom)
                {
                    for (var j = accRanges.Count - 1; j >= 0; j--)
                        previousRanges.Add(instruction.Invert(accRanges[j]));
                }
                else
                {
                    foreach (var range in accRanges)
                        previousRanges.Add(instruction.Invert(range));
                }
            }
            else
            {
                ReverseConditional(instruction, accRanges, previousRanges);
            }

            (accRanges, previousRanges) = (previousRanges, accRanges);
        }

        return accRanges.Sum(range => range.Length).ToString();
    }

    private static void ReverseConditional(Instruction instruction, List<LongInterval> accRanges, List<LongInterval> output)
    {
        var notTakenIdx = 0;
        var takenIdx = instruction.Op == Op.SubtractFrom ? accRanges.Count - 1 : 0;
        var takenStep = instruction.Op == Op.SubtractFrom ? -1 : 1;

        var notTaken = NextNotTaken(instruction, accRanges, ref notTakenIdx);
        var taken = NextTaken(instruction, accRanges, ref takenIdx, takenStep);

        while (notTaken.HasValue && taken.HasValue)
        {
            if (notTaken.Value.Start <= taken.Value.Start)
            {
                AddOrMerge(output, notTaken.Value);
                notTaken = NextNotTaken(instruction, accRanges, ref notTakenIdx);
            }
            else
            {
                AddOrMerge(output, taken.Value);
                taken = NextTaken(instruction, accRanges, ref takenIdx, takenStep);
            }
        }

        while (notTaken.HasValue)
        {
            AddOrMerge(output, notTaken.Value);
            notTaken = NextNotTaken(instruction, accRanges, ref notTakenIdx);
        }

        while (taken.HasValue)
        {
            AddOrMerge(output, taken.Value);
            taken = NextTaken(instruction, accRanges, ref takenIdx, takenStep);
        }
    }

    private static LongInterval? NextNotTaken(Instruction instruction, List<LongInterval> accRanges, ref int index)
    {
        while (index < accRanges.Count)
        {
            if (instruction.FilterByCondition(accRanges[index++], match: false) is { } range)
                return range;
        }
        return null;
    }

    private static LongInterval? NextTaken(Instruction instruction, List<LongInterval> accRanges, ref int index, int step)
    {
        while (index >= 0 && index < accRanges.Count)
        {
            var inverted = instruction.Invert(accRanges[index]);
            index += step;
            if (instruction.FilterByCondition(inverted, match: true) is { } range)
                return range;
        }
        return null;
    }

    private static void AddOrMerge(List<LongInterval> merged, LongInterval range)
    {
        if (merged.Count > 0 && merged[^1].Merge(range) is { } combined)
            merged[^1] = combined;
        else
            merged.Add(range);
    }

    private static Instruction ParseInstruction(string line)
    {
        var parts = line.Split(" if ");
        var expr = parts[0].Split(' ').AsSpan();
        Debug.Assert(expr.Length == 5 && expr[0] == "acc" && expr[1] == "=");

        var (op, x) = expr[2..] switch
        {
            ["acc", "+", var lit] => (Op.Add, long.Parse(lit)),
            [var lit, "-", "acc"] => (Op.SubtractFrom, long.Parse(lit)),
            _ => throw new NotImplementedException()
        };

        if (parts.Length == 1)
            return new Instruction(op, x, Condition.None, 0);

        var cond = parts[1].Split(' ');
        Debug.Assert(cond.Length == 3 && cond[0] == "acc");
        var condition = cond[1] switch
        {
            ">" => Condition.GreaterThan,
            "<" => Condition.LessThan,
            _ => throw new NotImplementedException()
        };
        return new Instruction(op, x, condition, long.Parse(cond[2]));
    }
}
