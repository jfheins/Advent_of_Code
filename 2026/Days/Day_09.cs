using System.Drawing;
using Core;
using Spectre.Console;

namespace AoC_2026.Days;

public sealed class Day_09 : BaseDay
{
    private readonly string[] _input;

    public Day_09()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var g = new FiniteGrid2D<char>(_input);

        if (g[g.TopLeft] == '.')
            g[g.TopLeft] = 'F';

        if (g[g.TopRight] == '.')
            g[g.TopRight] = '7';

        if (g[g.BottomLeft] == '.')
            g[g.BottomLeft] = 'L';

        if (g[g.BottomRight] == '.')
            g[g.BottomRight] = 'J';

        var connects = new Dictionary<char, Direction[]>
        {
            ['-'] = new[] { Direction.Left, Direction.Right },
            ['|'] = new[] { Direction.Up, Direction.Down },
            ['F'] = new[] { Direction.Right, Direction.Down },
            ['7'] = new[] { Direction.Left, Direction.Down },
            ['L'] = new[] { Direction.Up, Direction.Right },
            ['J'] = new[] { Direction.Left, Direction.Up },
        };

        var placements = new List<(Point pos, char ch)>();

        do
        {
            placements.Clear();

            foreach (var (pos, _) in g.Where(n => n.value == '.').ToList())
            {
                var sure = new List<Direction>();   // neighbor is a trace opening toward us
                var free = new List<Direction>();   // neighbor is not a blocker (sure or '.')

                foreach (var dir in Directions.All4)
                {
                    var n = pos + dir.ToSize();
                    if (!g.Contains(n))
                        continue;                   // bound = blocker

                    var c = g[n];
                    if (c == '.')
                        free.Add(dir);              // unknown: could be anything
                    else if (connects.TryGetValue(c, out var opens) && opens.Contains(dir.Opposite()))
                    {
                        sure.Add(dir);
                        free.Add(dir);
                    }
                    // '#' or a trace pointing elsewhere = blocker
                }

                List<Direction> open;
                if (sure.Count == 2) open = sure;   // 2 connections
                else if (free.Count == 2) open = free;   // 2 blockers -> the rest must connect
                else continue;                            // ambiguous or contradictory

                var shape = connects.First(kv => open.All(d => kv.Value.Contains(d))).Key;
                placements.Add((pos, shape));
            }

            foreach (var (pos, ch) in placements)
                g[pos] = ch;

        } while (placements.Count > 0);

        return CalcTime(g).ToString();
    }


    public static long CalcTime(FiniteGrid2D<char> g)
    {
        return g.Sum(t => Cost(t.value) * (1L + t.pos.Y + 1000L * t.pos.X));

        static int Cost(char tile) => tile switch
        {
            '#' or '.' => 0,
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            _ => throw new InvalidOperationException($"Unresolved tile '{tile}'")
        };
    }

    public override async ValueTask<string> Solve_2()
    {
        return "-";
    }
}
