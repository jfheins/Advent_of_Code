using Core;

namespace AoC_2019.Days;

public sealed class Day_05 : BaseDay
{
    private readonly int[] _program;

    public Day_05()
    {
        _program = File.ReadAllText(InputFilePath).ParseInts();
    }

    public override async ValueTask<string> Solve_1()
    {
        return RunDiagnostics(1).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return RunDiagnostics(5).ToString();
    }

    private int RunDiagnostics(int systemId)
    {
        var computer = new IntCodeComputer(_program, systemId);
        computer.Run();
        return computer.Outputs.Last();
    }
}
