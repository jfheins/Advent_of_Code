using System.Security.Cryptography;
using System.Drawing;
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
        var grid = BuildGrid();

        // One scan finds every node we care about; from here on only these points get transformed.
        var (id, pos) = Anchors[0];
        var positions = grid.WithXY()
            .Where(cell => cell.value == TargetId || Anchors.Any(a => a.id == cell.value))
            .ToDictionary(cell => cell.value, cell => new Point(cell.x, cell.y));

        // Only differences between points are compared, so where the grid sits never matters.
        var orientation = Orientations.Single(t => Anchors.All(a =>
            t(positions[a.id]).Minus(t(positions[id])) == a.pos.Minus(pos)));

        var target = pos + (Size)orientation(positions[TargetId]).Minus(orientation(positions[id]));
        return $"{target.X},{target.Y}";
    }

    private const int TargetId = 2026;
    private static readonly (int id, Point pos)[] Anchors = [(1, new(47, 30)), (2, new(29, 59)), (3, new(56, 35))];

    /// <summary>The 8 symmetries of a square: the four rotations of the grid as built, then of its mirror image.</summary>
    private static readonly Func<Point, Point>[] Orientations =
        [.. FourRotations(p => p), .. FourRotations(p => p.FlipX())];

    private static IEnumerable<Func<Point, Point>> FourRotations(Func<Point, Point> start)
    {
        return Enumerable.Range(0, 4).Select(finalTransformFactory);

        Func<Point, Point> finalTransformFactory(int turns)
            => p => start(p).TurnQuarterClockwise(turns);
    }

    /// <summary>
    ///     Lays the square graph out as grid[x, y], with the first corner at (0,0)
    ///     and its two neighbors at (1,0) and (0,1).
    /// </summary>
    private int[,] BuildGrid()
    {
        var n = (int)Math.Round(Math.Sqrt(adj.Count));
        if (n * n != adj.Count)
            throw new InvalidOperationException($"{adj.Count} nodes do not form a square.");

        var corner = corners[0];
        var (xNeighbor, yNeighbor) = adj[corner].ToTuple2();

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
