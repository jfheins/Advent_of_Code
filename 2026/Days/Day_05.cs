using System.Text.RegularExpressions;
using Core;
using MoreLinq.Extensions;

namespace AoC_2026.Days;

public sealed partial class Day_05 : BaseDay
{
    private readonly Func<long, long>[] buttons;

    public Day_05()
    {
        var input = File.ReadAllLines(InputFilePath);
        buttons = ButtonRegex().Matches(input[0])
            .SelectArray(m => ParseButton(m.Groups[1].Value));
    }

    public override async ValueTask<string> Solve_1()
    {
        var search = new BreadthFirstSearch<long>(null, Expander) { PerformParallelSearch = false };
        var res = search.FindAll(0L, _ => true, maxDepth: 3);
        return res.Select(it => it.Target).Distinct().Sum().ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var search = new BreadthFirstSearch<long>(null, Expander2) { PerformParallelSearch = false };
        var res = search.FindAll(0L, _ => true);
        return res.Select(it => it.Target).Distinct().Sum().ToString();
    }

    // Example: [9] [*9] [/2] [1->9] [oct] [bksp]
    private static Func<long, long> ParseButton(ReadOnlySpan<char> token) => token switch
    {
        "bksp" => Backspace,
        "oct" => Octal,
        [var d] when char.IsAsciiDigit(d) => x => Append(x, d - '0'),
        ['*', .. var n] when int.TryParse(n, out var k) => x => Multiply(x, k),
        ['/', .. var n] when int.TryParse(n, out var k) => x => Divide(x, k),
        [var from, '-', '>', var to] => x => ReplaceDigit(x, from, to),
        _ => throw new FormatException($"Unknown button [{token}]"),
    };

    [GeneratedRegex(@"\[([^\]]+)\]")]
    private static partial Regex ButtonRegex();

    private static long Append(long value, int param) => value * 10 + param;
    private static long Multiply(long value, int param) => value * param;
    private static long Divide(long value, int param) => value / param;
    private static long ReplaceDigit(long value, char from, char to) => long.Parse(value.ToString().Replace(from, to));
    private static long Octal(long value) => long.Parse(Convert.ToString(value, 8));
    private static long Backspace(long value) => value / 10;

    private IEnumerable<long> Expander(long arg) => buttons.Select(func => func(arg));

    private IEnumerable<long> Expander2(long arg)
    {
        return buttons.Select(func => Limit(arg, func(arg)));
        static long Limit(long argument, long result) => result > 9999 ? argument : result;
    }
}
