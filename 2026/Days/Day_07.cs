using System.Globalization;
using Core;

namespace AoC_2026.Days;

public sealed class Day_07 : BaseDay
{
    private readonly (IEnumerable<(string, double)> Terms, double[] Rhs)[] _equations;
    private (IReadOnlyDictionary<string, double> X, IReadOnlyDictionary<string, double> Y)? _coords;

    public Day_07()
    {
        _equations = File.ReadLines(InputFilePath).Select(ParseLine).ToArray();
    }

    public override void Clear() => _coords = null;

    // "A is at x,y" → A = (x,y);  "A is dx,dy from B" → A − B = (dx,dy);  "A is between B and C" → 2A − B − C = 0
    private static (IEnumerable<(string, double)> Terms, double[] Rhs) ParseLine(string line) =>
        line.Split(' ') switch
        {
            [var name, "is", "at", var coords] =>
                ([(name, 1)], Coordinates(coords)),
            [var name, "is", var delta, "from", var reference] =>
                ([(name, 1), (reference, -1)], Coordinates(delta)),
            [var name, "is", "between", var a, "and", var b] =>
                ([(name, 2), (a, -1), (b, -1)], [0, 0]),
            _ => throw new FormatException($"Unexpected line: {line}"),
        };

    private static double[] Coordinates(string pair) =>
        Array.ConvertAll(pair.Split(','), s => double.Parse(s, CultureInfo.InvariantCulture));

    public override ValueTask<string> Solve_1()
    {
        var solutions = LinearSystem.SolveSparse(_equations);
        _coords = (solutions[0].Determined, solutions[1].Determined);
        return ValueTask.FromResult($"{_coords.Value.X["SHOVEL"]},{_coords.Value.Y["SHOVEL"]}");
    }

    public override ValueTask<string> Solve_2()
    {
        var (x, y) = _coords ?? throw new InvalidOperationException("Solve_1 must run before Solve_2.");
        return ValueTask.FromResult($"{x["X"]},{y["X"]}");
    }
}
