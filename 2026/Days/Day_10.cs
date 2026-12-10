using System.Drawing;
using System.Numerics;
using Core;

namespace AoC_2026.Days;

public sealed class Day_10 : BaseDay
{
    private readonly FiniteGrid2D<char>[] _grids;

    public Day_10()
    {
        _grids = File.ReadAllLines(InputFilePath).SplitBy("")
            .SelectArray(block => new FiniteGrid2D<char>(block));
    }

    public override ValueTask<string> Solve_1()
    {
        return ValueTask.FromResult(_grids.Select(MinInstructions).Product().ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return ValueTask.FromResult("not unlocked yet");
    }

    private static int MinInstructions(FiniteGrid2D<char> region)
    {
        var bfs = new BreadthFirstSearch<Point>(null, Expander) { PerformParallelSearch = false };
        var robots = region.Where(kvp => kvp.value == '@').SelectList(kvp => kvp.pos);
        return robots.Sum(pos => bfs.FindFirst(pos, it => region[it] == 'S')?.Length ?? 0);

        IEnumerable<Point> Expander(Point point)
            => region.Get4NeighborsOf(point).Where(n => region[n] != '#');
    }
}