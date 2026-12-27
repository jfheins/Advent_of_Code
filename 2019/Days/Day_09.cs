using Core;

namespace AoC_2019.Days;

public sealed class Day_09 : BaseDay
{
    private readonly long[] _program;

    public Day_09()
    {
        _program = File.ReadAllText(InputFilePath).ParseLongs();
    }

    public override async ValueTask<string> Solve_1()
    {
        return new LongCodeComputer(_program).RunWith(1).ToString()!;
    }

    public override async ValueTask<string> Solve_2()
    {
        return new LongCodeComputer(_program).RunWith(2).ToString()!;
    }
}
