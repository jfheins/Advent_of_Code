

using AoC_2023.Days;

using AoCHelper;

using System.Reflection;

namespace AoC_2023;

static class Program
{
    static async Task Main()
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
