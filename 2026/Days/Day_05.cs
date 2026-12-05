using System.Security.Cryptography;
using Core;
using MoreLinq.Extensions;

namespace AoC_2026.Days;

public sealed class Day_05 : BaseDay
{
    private readonly string[] _input;

    public Day_05()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    /*
    [9] [*9] [/2] [1->9] [oct] [bksp]
    */
    readonly Func<long, long>[] buttons1 = [
            x => Append(x, 9),
            x => Multiply(x, 9),
            x => Divide(x, 2),
            x => ReplaceDigit(x, '1', '9'),
            Octal,
            Backspace,
        ];

    readonly Func<long, long>[] buttons = [
        Backspace,
        x => Append(x, 9),
        x => Append(x, 2),
        x => Multiply(x, 5),
        Octal,
        x => ReplaceDigit(x, '1', '9'),
        x => ReplaceDigit(x, '0', '3'),
        x => Multiply(x, 9),
        x => Divide(x, 2)
    ];

    public override async ValueTask<string> Solve_1()
    {
        var search = new BreadthFirstSearch<long>(null, Expander);
        var res = search.FindAll2(0L, node => true, maxDepth: 3);
        return res.Select(it => it.Target).Distinct().Sum().ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var search = new BreadthFirstSearch<long>(null, Expander2);
        var res = search.FindAll2(0L, node => true);
        return res.Select(it => it.Target).Distinct().Sum().ToString();
    }

    private static long Append(long value, int param) => value * 10 + param;
    private static long Multiply(long value, int param) => value * param;
    private static long Divide(long value, int param) => value / param;
    private static long ReplaceDigit(long value, char from, char to) => long.Parse(value.ToString().Replace(from, to));
    private static long Octal(long value) => long.Parse(Convert.ToString(value, 8));
    private static long Backspace(long value) => value / 10;


    private IEnumerable<long> Expander(long arg)
    {
        return buttons.Select(b => b(arg));
    }

    private IEnumerable<long> Expander2(long arg)
    {
        return buttons.Select(b => Limit(arg, b(arg)));
        static long Limit(long argument, long result) => result > 9999 ? argument : result;
    }
}
