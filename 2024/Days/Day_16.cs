using Core;

namespace AoC_2024.Days;

public sealed class Day_16 : BaseDay
{
    private const int TurnCost = 1000;

    private readonly string _map;
    private readonly int _start;
    private readonly int _dest;
    private readonly int[] _offsets; // Right, Down, Left, Up

    public Day_16()
    {
        var input = File.ReadAllLines(InputFilePath);
        var width = input[0].Length;
        _map = string.Concat(input);
        _start = _map.IndexOf('S');
        _dest = _map.IndexOf('E');
        _offsets = [1, width, -1, -width];
    }

    public override async ValueTask<string> Solve_1()
    {
        return FindCosts().Best.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var (costs, best) = FindCosts();

        // Walk backwards from the destination along all edges that are part of an optimal path
        var search = new BreadthFirstSearch<int>(null, Predecessors);
        return Enumerable.Range(0, 4)
            .Select(dir => State(_dest, dir))
            .Where(state => costs[state] == best)
            .SelectMany(state => search.FindReachable(state))
            .Select(state => state / 4)
            .Distinct()
            .Count()
            .ToString();

        IEnumerable<int> Predecessors(int state)
        {
            var (tile, dir) = (state / 4, state % 4);
            (int state, int cost)[] candidates =
            [
                (State(tile - _offsets[dir], dir), 1),
                (State(tile, dir + 1), TurnCost),
                (State(tile, dir + 3), TurnCost)
            ];
            return candidates
                .Where(c => costs[c.state] == costs[state] - c.cost)
                .Select(c => c.state);
        }
    }

    private static int State(int tile, int dir) => tile * 4 + dir % 4;

    /// <summary>Dijkstra from the start. All costs up to and including the best one are final.</summary>
    private (int[] Costs, int Best) FindCosts()
    {
        var costs = new int[_map.Length * 4];
        Array.Fill(costs, int.MaxValue);
        var queue = new PriorityQueue<int, int>();
        var best = int.MaxValue;
        Relax(State(_start, 0), 0);

        while (queue.TryDequeue(out var state, out var cost) && cost <= best)
        {
            if (cost > costs[state])
                continue; // outdated entry

            var (tile, dir) = (state / 4, state % 4);
            if (tile == _dest)
                best = cost;

            var next = tile + _offsets[dir];
            if (_map[next] != '#')
                Relax(State(next, dir), cost + 1);
            Relax(State(tile, dir + 1), cost + TurnCost);
            Relax(State(tile, dir + 3), cost + TurnCost);
        }

        return (costs, best);

        void Relax(int state, int cost)
        {
            if (cost >= costs[state])
                return;
            costs[state] = cost;
            queue.Enqueue(state, cost);
        }
    }
}
