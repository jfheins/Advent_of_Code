using System.Drawing;
using System.Numerics;
using Core;

namespace AoC_2026.Days;

public sealed class Day_10 : BaseDay
{
    private readonly FiniteGrid2D<char>[] _grids;

    private readonly Point[][] _robots;
    private readonly Point[][] _shelters;

    public Day_10()
    {
        _grids = File.ReadAllLines(InputFilePath).SplitBy("")
            .SelectArray(block => new FiniteGrid2D<char>(block));
        _robots = new Point[_grids.Length][];
        _shelters = new Point[_grids.Length][];
    }

    public override ValueTask<string> Solve_1()
    {
        return ValueTask.FromResult(_grids.Select(MinInstructions).Product().ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return ValueTask.FromResult(Enumerable.Range(0, _grids.Length).Select(MinBroadcasts).Product().ToString());
    }

    private int MinInstructions(FiniteGrid2D<char> region, int idx)
    {
        var bfs = new BreadthFirstSearch<Point>(null, Expander) { PerformParallelSearch = false };
        _robots[idx] = region.Where(kvp => kvp.value == '@').Select(kvp => kvp.pos).ToArray();
        var paths = _robots[idx].SelectArray(pos => bfs.FindFirst(pos, it => region[it] == 'S')!);
        _shelters[idx] = paths.SelectArray(p => p.Target);
        return paths.Sum(p => p.Length);

        IEnumerable<Point> Expander(Point point)
            => region.Get4NeighborsOf(point).Where(n => region[n] != '#');
    }

    private int MinBroadcasts(int g)
    {
        var region = _grids[g];
        var shelters = _shelters[g];
        var toShelter = shelters.Select(s => DistancesFrom(region, s)).ToArray();

        var astar = new AStarSearch<Point[]>(new PointArrayComparer(), Expander);
        var path = astar.FindFirst(_robots[g], state => state.AsSpan().SequenceEqual(shelters), Heuristic);
        return (int)path!.Cost;

        // maze distance of the robot that is furthest from home
        // Manhattan variant: Math.Abs(p.X - shelters[i].X) + Math.Abs(p.Y - shelters[i].Y)
        float Heuristic(Point[] state) => state.Select((p, i) => toShelter[i][p]).Max();

        // the juicy bit: yield a NEW array per instruction, never modify 'state'
        IEnumerable<(Point[] node, float edgeCost)> Expander(Point[] state)
        {
            return Directions.All4.Select(d => (state.SelectArray(p => TryMove(p, d)), 1f));
        }

        Point TryMove(Point p, Direction dir)
        {
            var neighbor = p.MoveTo(dir);
            return region[neighbor] != '#' ? neighbor : p;
        }
    }

    private static Dictionary<Point, int> DistancesFrom(FiniteGrid2D<char> region, Point start)
    {
        var distance = new Dictionary<Point, int> { [start] = 0 };
        var queue = new Queue<Point>([start]);
        while (queue.TryDequeue(out var p))
            foreach (var n in region.Get4NeighborsOf(p))
                if (region[n] != '#' && distance.TryAdd(n, distance[p] + 1))
                    queue.Enqueue(n);
        return distance;
    }

    private sealed class PointArrayComparer : IEqualityComparer<Point[]>
    {
        public bool Equals(Point[]? a, Point[]? b) => a.AsSpan().SequenceEqual(b);

        public int GetHashCode(Point[] points)
        {
            var hash = new HashCode();
            foreach (var p in points)
                hash.Add(p);
            return hash.ToHashCode();
        }
    }
}