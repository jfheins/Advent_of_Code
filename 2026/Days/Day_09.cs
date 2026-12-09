using System.Drawing;
using Core;
using Spectre.Console;

namespace AoC_2026.Days;

public sealed class Day_09 : BaseDay
{
    private readonly FiniteGrid2D<char> _grid;

    public Day_09()
    {
        var input = File.ReadAllLines(InputFilePath);
        _grid = new FiniteGrid2D<char>(input);
    }

    private static readonly Dictionary<char, Direction[]> Connects = new()
    {
        ['-'] = [Direction.Left, Direction.Right],
        ['|'] = [Direction.Up, Direction.Down],
        ['F'] = [Direction.Right, Direction.Down],
        ['7'] = [Direction.Left, Direction.Down],
        ['L'] = [Direction.Up, Direction.Right],
        ['J'] = [Direction.Left, Direction.Up],
    };

    public override async ValueTask<string> Solve_1()
    {

        // if (g[g.TopLeft] == '.')
        //     g[g.TopLeft] = 'F';

        // if (g[g.TopRight] == '.')
        //     g[g.TopRight] = '7';

        // if (g[g.BottomLeft] == '.')
        //     g[g.BottomLeft] = 'L';

        // if (g[g.BottomRight] == '.')
        //     g[g.BottomRight] = 'J';

        var placements = new List<(Point pos, char ch)>();
        do
        {
            placements.Clear();

            foreach (var (pos, _) in _grid.Where(n => n.value == '.').ToList())
            {
                var sure = new List<Direction>();   // neighbor is a trace opening toward us
                var free = new List<Direction>();   // neighbor is not a blocker (sure or '.')

                foreach (var dir in Directions.All4)
                {
                    var n = pos + dir.ToSize();
                    if (!_grid.Contains(n))
                        continue;                   // bound = blocker

                    var c = _grid[n];
                    if (c == '.')
                        free.Add(dir);              // unknown: could be anything
                    else if (Connects.TryGetValue(c, out var opens) && opens.Contains(dir.Opposite()))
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

                var shape = Connects.First(kv => open.All(d => kv.Value.Contains(d))).Key;
                placements.Add((pos, shape));
            }

            foreach (var (pos, ch) in placements)
                _grid[pos] = ch;

        } while (placements.Count > 0);

        return CalcTime(_grid).ToString();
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
        var solved = Solve(_grid) ?? throw new InvalidOperationException("no solution");
        return CalcTime(solved).ToString();
    }

    public static FiniteGrid2D<char>? Solve(FiniteGrid2D<char> input)
    {
        var g = new FiniteGrid2D<char>(input);          // work on a copy
        if (!Propagate(g)) return null;

        var dots = g.Where(t => t.value == '.').Select(t => t.pos)
                    .OrderBy(p => p.Y).ThenBy(p => p.X).ToList();
        if (dots.Count == 0) return g;                  // solved

        var pos = dots[0];
        var (sure, free) = Look(g, pos);

        foreach (var (shape, dirs) in Connects)
        {
            // must include every sure connection and use only non-blocked sides
            if (!sure.All(d => dirs.Contains(d)) || !dirs.All(d => free.Contains(d)))
                continue;

            g[pos] = shape;
            var solved = Solve(g);                      // copies g itself
            if (solved != null) return solved;
        }
        return null;                                    // dead end -> backtrack
    }

    /// sure = neighbors that are traces opening toward pos; free = sure + damaged neighbors.
    private static (List<Direction> sure, List<Direction> free) Look(FiniteGrid2D<char> g, Point pos)
    {
        var sure = new List<Direction>();
        var free = new List<Direction>();

        foreach (var dir in Directions.All4)
        {
            var n = pos + dir.ToSize();
            if (!g.Contains(n)) continue;               // bound = blocker

            var c = g[n];
            if (c == '.')
                free.Add(dir);
            else if (Connects.TryGetValue(c, out var opens) && opens.Contains(dir.Opposite()))
            {
                sure.Add(dir);
                free.Add(dir);
            }
            // '#' or a trace pointing elsewhere = blocker
        }
        return (sure, free);
    }

    /// Your part 1 rule, repeated until stable. False = contradiction.
    private static bool Propagate(FiniteGrid2D<char> g)
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var pos in g.Where(t => t.value == '.').Select(t => t.pos).ToList())
            {
                var (sure, free) = Look(g, pos);
                if (sure.Count > 2 || free.Count < 2) return false;

                var open = sure.Count == 2 ? sure : free.Count == 2 ? free : null;
                if (open is null) continue;

                g[pos] = Connects.First(kv => open.All(d => kv.Value.Contains(d))).Key;
                changed = true;
            }
        } while (changed);

        return LoopsAreValid(g);
    }

    /// Rejects any closed loop that doesn't cover every non-'#' tile.
    private static bool LoopsAreValid(FiniteGrid2D<char> g)
    {
        int total = g.Count(t => t.value != '#');
        var seen = new HashSet<Point>();

        foreach (var (start, value) in g)
        {
            if (!Connects.ContainsKey(value) || seen.Contains(start)) continue;

            var length = LoopLength(g, start, seen);
            if (length > 0 && length < total) return false;
        }
        return true;
    }

    /// Walks from start; returns the loop length, or -1 if the chain ends at a damaged tile.
    private static int LoopLength(FiniteGrid2D<char> g, Point start, HashSet<Point> seen)
    {
        var pos = start;
        Direction? back = null;
        int length = 0;

        while (true)
        {
            seen.Add(pos);
            length++;

            var dir = Connects[g[pos]].First(d => d != back);
            var next = pos + dir.ToSize();
            var from = dir.Opposite();

            if (!g.Contains(next) || !Connects.TryGetValue(g[next], out var opens) || !opens.Contains(from))
                return -1;                              // open end: bound, '#', or '.'

            if (next == start) return length;
            pos = next;
            back = from;
        }
    }
}
