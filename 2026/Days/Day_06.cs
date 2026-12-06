using System.Security.Cryptography;
using Core;
using Google.OrTools.Sat;

namespace AoC_2026.Days;

public sealed class Day_06 : BaseDay
{
    private readonly Dictionary<int, HashSet<int>> adj = new();
    private readonly List<int> corners;

    public Day_06()
    {
        foreach (var l in File.ReadAllLines(InputFilePath))
        {
            var nodes = l.ParseNNInts();
            adj.AddOrModifyAction(nodes[0], () => [.. nodes[1..]], l => l.AddRange(nodes[1..]));
            foreach (var n in nodes.Skip(1))
            {
                adj.AddToSet(n, nodes[0]);
            }
        }

        corners = adj.Where(kvp => kvp.Value.Count == 2).SelectList(kvp => kvp.Key);
    }

    public override async ValueTask<string> Solve_1()
    {
        var bfs = new BreadthFirstSearch<int>(null, Expander);
        var paths = bfs.FindAll(-1, _ => true);

        var center = paths.MaxBy(p => p.Length);

        return center!.Target.ToString();

        IEnumerable<int> Expander(int node) => node == -1 ? corners : adj[node];
    }


    public override async ValueTask<string> Solve_2()
    {


        var corner = corners[0];
        var cornerNeighbors = adj[corner].ToArray();

        // The two neighbor orders are mirror images; the four rotations of each cover all 8 orientations.
        foreach (var (xNeighbor, yNeighbor) in new[] { (cornerNeighbors[0], cornerNeighbors[1]), (cornerNeighbors[1], cornerNeighbors[0]) })
        {
            var grid = BuildGrid(corner, xNeighbor, yNeighbor);
            for (var i = 0; i < 4; i++)
            {
                if (TryGetOffset(grid, out var offset))
                    return Solution(grid, offset);
                grid = Rotate(grid);
            }
        }

        return "-";

        // returns the coords of the 2026 node, e.g. 12,22
        string Solution(int[,] grid, (int dx, int dy) offset)
        {
            var (x, y, _) = grid.WithXY().First(cell => cell.value == 2026);
            return $"{x + offset.dx},{y + offset.dy}";
        }
    }

    private int[,] Rotate(int[,] grid)
    {
        var side = grid.GetLength(0);
        var result = new int[side, side];
        for (var x = 0; x < side; x++)
            for (var y = 0; y < side; y++)
                result[y, side - x - 1] = grid[x, y];
        return result;
    }

    private static readonly (int id, int x, int y)[] Anchors = [(1, 47, 30), (2, 29, 59), (3, 56, 35)];

    /// <summary>
    ///     The puzzle's coordinates need not start at 0,0. Anchor light 1 to its coordinates and check
    ///     that lights 2 and 3 then land on theirs. The offset maps array indices to puzzle coordinates.
    /// </summary>
    private static bool TryGetOffset(int[,] grid, out (int dx, int dy) offset)
    {
        var positions = grid.WithXY()
            .Where(cell => Anchors.Any(a => a.id == cell.value))
            .ToDictionary(cell => cell.value, cell => (cell.x, cell.y));

        var first = Anchors[0];
        offset = (first.x - positions[first.id].x, first.y - positions[first.id].y);
        var (dx, dy) = offset;
        return Anchors.All(a => positions[a.id] == (a.x - dx, a.y - dy));
    }

    /// <summary>
    ///     Lays the square graph out as grid[x, y], with <paramref name="corner"/> at (0,0),
    ///     <paramref name="xNeighbor"/> at (1,0) and <paramref name="yNeighbor"/> at (0,1).
    /// </summary>
    private int[,] BuildGrid(int corner, int xNeighbor, int yNeighbor)
    {
        var n = (int)Math.Round(Math.Sqrt(adj.Count));
        if (n * n != adj.Count)
            throw new InvalidOperationException($"{adj.Count} nodes do not form a square.");

        var grid = new int[n, n];
        grid[0, 0] = corner;
        WalkBorder(xNeighbor, (i, node) => grid[i, 0] = node);
        WalkBorder(yNeighbor, (i, node) => grid[0, i] = node);

        // Every inner cell is the one common neighbor of its left and upper cell besides their diagonal.
        for (var x = 1; x < n; x++)
            for (var y = 1; y < n; y++)
            {
                var diagonal = grid[x - 1, y - 1];
                grid[x, y] = adj[grid[x - 1, y]].Intersect(adj[grid[x, y - 1]]).Single(c => c != diagonal);
            }

        return grid;

        // Follows the border away from the corner: each step goes to the neighbor that is
        // not where we came from and is not an inner node (inner nodes have 4 neighbors).
        void WalkBorder(int first, Action<int, int> set)
        {
            var (prev, cur) = (corner, first);
            for (var i = 1; ; i++)
            {
                set(i, cur);
                if (i == n - 1)
                    break;
                var next = adj[cur].Single(nb => nb != prev && adj[nb].Count < 4);
                (prev, cur) = (cur, next);
            }
        }
    }
}
