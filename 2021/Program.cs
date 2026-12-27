using AoCHelper;

namespace AoC_2021;

internal static class Program
{
    private static async Task Main()
    {
        await Solver.SolveAll(c =>
        {
            c.ShowConstructorElapsedTime = true;
            c.ShowTotalElapsedTimePerDay = true;
            c.ElapsedTimeFormatSpecifier = "0.0";
            c.ClearConsole = false;
        });
    }
}
