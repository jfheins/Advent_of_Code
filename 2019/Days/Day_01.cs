namespace AoC_2019.Days;

public sealed class Day_01 : BaseDay
{
    private readonly int[] _masses;

    public Day_01()
    {
        _masses = File.ReadAllLines(InputFilePath).Select(int.Parse).ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        return _masses.Sum(FuelFor).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _masses.Sum(TotalFuelFor).ToString();
    }

    private static int FuelFor(int mass) => Math.Max(0, mass / 3 - 2);

    // The fuel itself needs fuel, too
    private static int TotalFuelFor(int mass)
    {
        var fuel = FuelFor(mass);
        return fuel == 0 ? 0 : fuel + TotalFuelFor(fuel);
    }
}
