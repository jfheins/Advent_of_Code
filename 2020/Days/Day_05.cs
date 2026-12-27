namespace AoC_2020.Days;

public sealed class Day_05 : BaseDay
{
    private readonly string[] _input;

    public Day_05()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    private static int GetSeatId(string pass)
    {
        var binary = pass.Replace('R', '1').Replace('B', '1').Replace('F', '0').Replace('L', '0');
        return Convert.ToInt32(binary, 2);
    }

    public override async ValueTask<string> Solve_1()
    {
        return _input.Max(GetSeatId).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var seatIds = _input.Select(GetSeatId).OrderBy(x => x).ToList();
        var offset = seatIds.First();
        return (seatIds.Where((seatId, idx) => idx + offset != seatId).First() - 1).ToString();
    }
}
