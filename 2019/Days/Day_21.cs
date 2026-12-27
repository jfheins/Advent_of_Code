using Core;

namespace AoC_2019.Days;

public sealed class Day_21 : BaseDay
{
    private readonly long[] _program;

    public Day_21()
    {
        _program = File.ReadAllText(InputFilePath).ParseLongs();
    }

    public override async ValueTask<string> Solve_1()
    {
        return RunSpringdroid(
            "NOT A J",
            "NOT B T",
            "OR T J",
            "NOT C T",
            "OR T J",
            "AND D J",
            "WALK");
    }

    public override async ValueTask<string> Solve_2()
    {
        return RunSpringdroid(
            "NOT A J",
            "NOT B T",
            "OR T J",
            "NOT C T",
            "OR T J",
            "AND D J",
            "NOT E T",
            "NOT T T",
            "OR H T",
            "AND T J",
            "RUN");
    }

    private string RunSpringdroid(params IEnumerable<string> instructions)
    {
        var computer = new LongCodeComputer(_program);
        foreach (var instruction in instructions)
            computer.QueueInput(instruction);

        computer.Run();

        var hullDamage = computer.Outputs.Last();
        if (hullDamage < 256) // The droid fell into a hole and the output shows how
            throw new InvalidOperationException(string.Concat(computer.Outputs.Select(o => (char)o)));

        return hullDamage.ToString();
    }
}
