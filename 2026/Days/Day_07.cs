using Core;

namespace AoC_2026.Days;

public sealed class Day_07 : BaseDay
{
    private readonly IReadOnlyDictionary<string, double> _x;
    private readonly IReadOnlyDictionary<string, double> _y;

    public Day_07()
    {
        var equations = File.ReadAllLines(InputFilePath).Select(ParseLine).ToList();
        _x = LinearSystem.SolveSparse(equations.Select(e => (e.Coeffs, e.RhsX))).Determined;
        _y = LinearSystem.SolveSparse(equations.Select(e => (e.Coeffs, e.RhsY))).Determined;
    }

    private static (IReadOnlyDictionary<string, double> Coeffs, double RhsX, double RhsY) ParseLine(string line)
    {
        var name = line.Split(" ", 2)[0];

        if (line.Contains("is at"))
        {
            var pos = line.ParseInts().ToPoint();
            return (new Dictionary<string, double> { [name] = 1 }, pos.X, pos.Y);
        }

        if (line.Contains(" from "))
        {
            var delta = line.ParseInts().ToSize();
            var reference = line.Split(" from ")[1];
            return (new Dictionary<string, double> { [name] = 1, [reference] = -1 }, delta.Width, delta.Height);
        }

        var parts = line.Split([" between ", " and "], 3, StringSplitOptions.TrimEntries);
        var coeffs = new Dictionary<string, double> { [name] = 2 };
        coeffs[parts[1]] = coeffs.GetValueOrDefault(parts[1]) - 1;
        coeffs[parts[2]] = coeffs.GetValueOrDefault(parts[2]) - 1;
        return (coeffs, 0, 0);
    }

    public override async ValueTask<string> Solve_1() => $"{_x["SHOVEL"]},{_y["SHOVEL"]}";

    public override async ValueTask<string> Solve_2() => $"{_x["X"]},{_y["X"]}";
}
