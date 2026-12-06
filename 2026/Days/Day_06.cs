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
            adj.AddOrModifyAction(nodes[0], () => nodes[1..].ToHashSet(), l => l.AddRange(nodes[1..]));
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
    ///     Lays the square graph out row by row as grid[y][x]. Row 0 runs from the first corner
    ///     along one of its neighbors; each further row is derived from the two rows before it.
    /// </summary>
    private int[][] BuildGrid()
    {
        var n = (int)Math.Round(Math.Sqrt(adj.Count));
        if (n * n != adj.Count)
            throw new InvalidOperationException($"{adj.Count} nodes do not form a square.");

        // Cells along the top border and rows down the grid follow the same pattern:
        // each one comes from the one before it, excluding the one before that.
        var corner = corners[0];

        // Along the border, step to the neighbor that is not where we came from and is not an inner node
        // (inner nodes have 4 neighbors). Coming "from" the corner's other neighbor picks the direction.
        var firstRow = Walk(adj[corner].Last(), corner, (cur, prev) => adj[cur].Single(nb => nb != prev && adj[nb].Count < 4)).ToArray();

        return Walk([], firstRow, NextRow).ToArray();

        // Yields start and the n - 1 values after it, each computed from the previous two.
        IEnumerable<T> Walk<T>(T before, T start, Func<T, T, T> step)
            => Enumerable.Range(1, n - 1)
                .RunningFoldWithSeed((prev: before, cur: start), (s, _) => (s.cur, step(s.cur, s.prev)))
                .Select(s => s.cur);

        // A node's neighbors sit left and right of it, above it and below it.
        // Removing the ones in its own row and the row above leaves exactly the one below.
        int[] NextRow(int[] currentRow, int[] above)
        {
            var known = currentRow.Concat(above).ToHashSet();
            return currentRow.SelectArray(node => adj[node].Single(nb => !known.Contains(nb)));
        }
    }
}
