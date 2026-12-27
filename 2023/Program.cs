using AoCHelper;

namespace AoC_2023;

internal static class Program
{
    private static async Task Main()
    {
        await Solver.SolveAll(c =>
        {
            c.ShowConstructorElapsedTime = true;
            c.ShowTotalElapsedTimePerDay = true;
            c.ElapsedTimeFormatSpecifier = "0.000";
            c.ClearConsole = false;
        });
    }
}
