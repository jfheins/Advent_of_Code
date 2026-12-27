using Core;

namespace AoC_2019.Days;

public sealed class Day_02 : BaseDay
{
    private readonly int[] _program;

    public Day_02()
    {
        _program = File.ReadAllText(InputFilePath).ParseInts();
    }

    public override async ValueTask<string> Solve_1()
    {
        return RunProgram(12, 2).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        for (var noun = 0; noun < 100; noun++)
        {
            for (var verb = 0; verb < 100; verb++)
            {
                if (RunProgram(noun, verb) == 19690720)
                    return (100 * noun + verb).ToString();
            }
        }

        throw new InvalidOperationException("No noun and verb produce the desired output.");
    }

    private int RunProgram(int noun, int verb)
    {
        var computer = new IntCodeComputer(_program, new Dictionary<int, int> { { 1, noun }, { 2, verb } });
        computer.Run();
        return computer.Memory[0];
    }
}
