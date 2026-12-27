using System.Drawing;
using Core;

namespace AoC_2021.Days;

public sealed class Day_13 : BaseDay
{
    private readonly List<Point> _numbers;
    private readonly List<(string coord, int amount)> _instr;

    public Day_13()
    {
        var input = File.ReadAllLines(InputFilePath).SplitBy("");

        _numbers = input[0].SelectList(line => line.ParseInts(2).ToPoint());
        _instr = input[1].SelectList(l => l[11..].Split("=").ToTuple2<string, int>());
    }

    public override async ValueTask<string> Solve_1()
    {
        var clone = _numbers.Select(p =>
        {
            if (p.X > 655)
            {
                var d = p.X - 655;
                return p with { X = 655 - d };
            }
            return p;
        });
        return clone.ToHashSet().Count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var clone = _numbers.ToList();

        foreach (var (coord, amount) in _instr)
        {
            if (coord == "x")
            {
                for (var i = 0; i < clone.Count; i++)
                {
                    if (clone[i].X > amount)
                    {
                        var p = clone[i];
                        clone[i] = p with { X = 2 * amount - p.X };
                    }
                }
            }
            if (coord == "y")
            {
                for (var i = 0; i < clone.Count; i++)
                {
                    if (clone[i].Y > amount)
                    {
                        var p = clone[i];
                        clone[i] = p with { Y = 2 * amount - p.Y };
                    }
                }
            }
        }

        foreach (var line in clone.PointsInBoundingRect())
        {
            foreach (var p in line)
            {
                Console.Write(clone.Contains(p) ? "◼" : " ");
            }
            Console.WriteLine();
        }

        return "";
    }
}
